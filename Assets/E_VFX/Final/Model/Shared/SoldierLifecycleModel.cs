// VFXFinal · WP-13A · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>
    /// Ajustes de <see cref="SoldierLifecycleModel"/>. Para valores iniciales usar <see cref="CreateDefault"/>. Un
    /// campo que llega en 0 (o negativo, o NaN) se reemplaza por su valor por defecto al construir el modelo.
    /// Los valores por defecto reproducen la estación EC-04 (muerte de soldado: el disparo letal a los 2,2 s cae
    /// 0,9 s, muere a los 3,1 s, se disuelve de 6,5 a 9,5 s). La estación SH-EL-03 usa caída 0,8, sangrado 0,8 y
    /// disolución 3,0.
    /// </summary>
    [Serializable]
    public struct SoldierLifecycleSettings
    {
        public const float DefaultHitSeconds = 0.25f;
        public const float DefaultFallSeconds = 0.9f;
        public const float DefaultBleedSeconds = 3.4f;
        public const float DefaultDissolveSeconds = 3f;

        [Tooltip("Segundos en estado Golpeado tras un daño que no mata; después vuelve a Vivo.")]
        [Min(0.01f)]
        public float HitSeconds;

        [Tooltip("Segundos del estado Cayendo (de la muerte a quedar en el piso).")]
        [Min(0.01f)]
        public float FallSeconds;

        [Tooltip("Segundos del estado Muerto, tendido y sangrando, antes de empezar a disolverse.")]
        [Min(0.01f)]
        public float BleedSeconds;

        [Tooltip("Segundos del estado Disolviendo; al terminar pasa a Retirado y se da de baja la entidad.")]
        [Min(0.01f)]
        public float DissolveSeconds;

        /// <summary>Golpe 0,25 s, caída 0,9 s, sangrado 3,4 s, disolución 3 s.</summary>
        public static SoldierLifecycleSettings CreateDefault()
        {
            return new SoldierLifecycleSettings
            {
                HitSeconds = DefaultHitSeconds,
                FallSeconds = DefaultFallSeconds,
                BleedSeconds = DefaultBleedSeconds,
                DissolveSeconds = DefaultDissolveSeconds,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public SoldierLifecycleSettings Resolved()
        {
            SoldierLifecycleSettings result = this;
            if (!IsPositive(result.HitSeconds)) { result.HitSeconds = DefaultHitSeconds; }
            if (!IsPositive(result.FallSeconds)) { result.FallSeconds = DefaultFallSeconds; }
            if (!IsPositive(result.BleedSeconds)) { result.BleedSeconds = DefaultBleedSeconds; }
            if (!IsPositive(result.DissolveSeconds)) { result.DissolveSeconds = DefaultDissolveSeconds; }
            return result;
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }
    }

    /// <summary>
    /// Ciclo de vida de los soldados (entidades Soldier, Enemy o Ally). Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Vivo -> Golpeado (<c>HitSeconds</c>) -> Vivo ante un daño que no mata; un nuevo golpe durante el
    /// estado Golpeado lo reinicia (vuelve a publicar Golpeado).</item>
    /// <item>Al morir (<see cref="EntityDied"/>): Cayendo (<c>FallSeconds</c>) -> Muerto (<c>BleedSeconds</c>) ->
    /// Disolviendo (<c>DissolveSeconds</c>) -> Retirado, y entonces publica <see cref="EntityDespawned"/>.</item>
    /// <item>Un soldado que ya está cayendo, muerto, disolviéndose o retirado ignora todo daño.</item>
    /// <item>Todos los tiempos salen del <see cref="IScheduler"/> del ámbito; las cadenas de estados no acumulan
    /// deriva aunque un cuadro llegue tarde.</item>
    /// <item>Cada <see cref="SoldierStateChanged"/> lleva la posición, la dirección y la causa del daño que lo
    /// originó; la duración del estado es <c>StateSeconds</c> (0 en Vivo y Retirado). Al registrar no publica nada.</item>
    /// </list>
    /// Escucha <see cref="EntitySpawned"/>, <see cref="DamageApplied"/>, <see cref="EntityDied"/> (y
    /// <see cref="EntityDespawned"/> para dar de baja); publica <see cref="SoldierStateChanged"/> y
    /// <see cref="EntityDespawned"/>.
    /// </summary>
    public sealed class SoldierLifecycleModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IScheduler _scheduler;
        private readonly SoldierLifecycleSettings _settings;
        private readonly Dictionary<EntityId, Entry> _entries = new Dictionary<EntityId, Entry>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public SoldierLifecycleModel(IDomainBus domain, IScheduler scheduler, SoldierLifecycleSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<EntitySpawned>(OnSpawned));
            _subscriptions.Add(_domain.Subscribe<DamageApplied>(OnDamageApplied));
            _subscriptions.Add(_domain.Subscribe<EntityDied>(OnDied));
            _subscriptions.Add(_domain.Subscribe<EntityDespawned>(OnDespawned));
        }

        /// <summary>Ajustes efectivos (con los ceros ya reemplazados por los valores por defecto).</summary>
        public SoldierLifecycleSettings Settings => _settings;

        /// <summary>Soldados en seguimiento (los Retirados ya no cuentan).</summary>
        public int Count => _entries.Count;

        /// <summary>Estado de un soldado en seguimiento; false si no lo está.</summary>
        public bool TryGetState(EntityId id, out SoldierState state)
        {
            if (_entries.TryGetValue(id, out Entry entry))
            {
                state = entry.State;
                return true;
            }

            state = SoldierState.Gone;
            return false;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            foreach (KeyValuePair<EntityId, Entry> pair in _entries)
            {
                pair.Value.CancelPending();
            }

            _entries.Clear();
        }

        private static bool IsSoldierKind(EntityKind kind)
        {
            return kind == EntityKind.Soldier || kind == EntityKind.Enemy || kind == EntityKind.Ally;
        }

        private void OnSpawned(in EntitySpawned command)
        {
            if (command.Id.IsNone || !IsSoldierKind(command.Kind))
            {
                return;
            }

            if (_entries.TryGetValue(command.Id, out Entry previous))
            {
                previous.CancelPending();
            }

            _entries[command.Id] = new Entry(command.Position);
        }

        private void OnDespawned(in EntityDespawned command)
        {
            if (_entries.TryGetValue(command.Id, out Entry entry))
            {
                entry.CancelPending();
                _entries.Remove(command.Id);
            }
        }

        private void OnDamageApplied(in DamageApplied fact)
        {
            if (!_entries.TryGetValue(fact.Target, out Entry entry))
            {
                return;
            }

            if (entry.State != SoldierState.Alive && entry.State != SoldierState.Hit)
            {
                return;   // cayendo, muerto, disolviéndose: ignora el daño
            }

            if (!(fact.Health01After > 0f))
            {
                return;   // el daño mató: lo resuelve EntityDied, sin pasar por Golpeado
            }

            EntityId id = fact.Target;
            entry.CancelPending();
            entry.State = SoldierState.Hit;
            entry.Direction = fact.Direction;
            entry.Cause = fact.Kind;
            Publish(id, entry, _settings.HitSeconds);
            entry.Pending = _scheduler.After(_settings.HitSeconds, () => OnHitEnded(id));
        }

        private void OnHitEnded(EntityId id)
        {
            if (!_entries.TryGetValue(id, out Entry entry) || entry.State != SoldierState.Hit)
            {
                return;
            }

            entry.Pending = null;
            entry.State = SoldierState.Alive;
            Publish(id, entry, 0f);
        }

        private void OnDied(in EntityDied fact)
        {
            if (!_entries.TryGetValue(fact.Id, out Entry entry))
            {
                return;
            }

            if (entry.State != SoldierState.Alive && entry.State != SoldierState.Hit)
            {
                return;   // ya estaba muriendo
            }

            EntityId id = fact.Id;
            entry.CancelPending();
            entry.State = SoldierState.Falling;
            entry.Position = fact.Position;
            entry.Direction = fact.Direction;
            entry.Cause = fact.Cause;
            Publish(id, entry, _settings.FallSeconds);
            entry.Pending = _scheduler.After(_settings.FallSeconds, () => OnFallEnded(id));
        }

        private void OnFallEnded(EntityId id)
        {
            if (!_entries.TryGetValue(id, out Entry entry) || entry.State != SoldierState.Falling)
            {
                return;
            }

            entry.State = SoldierState.Dead;
            Publish(id, entry, _settings.BleedSeconds);
            entry.Pending = _scheduler.After(_settings.BleedSeconds, () => OnBleedEnded(id));
        }

        private void OnBleedEnded(EntityId id)
        {
            if (!_entries.TryGetValue(id, out Entry entry) || entry.State != SoldierState.Dead)
            {
                return;
            }

            entry.State = SoldierState.Dissolving;
            Publish(id, entry, _settings.DissolveSeconds);
            entry.Pending = _scheduler.After(_settings.DissolveSeconds, () => OnDissolveEnded(id));
        }

        private void OnDissolveEnded(EntityId id)
        {
            if (!_entries.TryGetValue(id, out Entry entry) || entry.State != SoldierState.Dissolving)
            {
                return;
            }

            entry.Pending = null;
            entry.State = SoldierState.Gone;
            _entries.Remove(id);   // primero se da de baja, así el EntityDespawned propio no lo encuentra
            Publish(id, entry, 0f);
            _domain.Publish(new EntityDespawned(id));
        }

        private void Publish(EntityId id, Entry entry, float stateSeconds)
        {
            _domain.Publish(new SoldierStateChanged(
                id, entry.State, stateSeconds, entry.Position, entry.Direction, entry.Cause));
        }

        private sealed class Entry
        {
            public SoldierState State = SoldierState.Alive;
            public Vector3 Position;
            public Vector3 Direction;
            public DamageKind Cause;
            public IScheduledCall Pending;

            public Entry(Vector3 position)
            {
                Position = position;
            }

            public void CancelPending()
            {
                if (Pending != null)
                {
                    Pending.Cancel();
                    Pending = null;
                }
            }
        }
    }
}
