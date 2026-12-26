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
    /// Ajustes de <see cref="VitalsModel"/>. Para valores iniciales usar <see cref="CreateDefault"/>. Un campo que
    /// llega en 0 (o negativo, o NaN) se reemplaza por su valor por defecto al construir el modelo; para "casi
    /// inmune" a un tipo de daño usar un multiplicador mínimo (por ejemplo 0,0001).
    /// </summary>
    [Serializable]
    public struct VitalsSettings
    {
        /// <summary>Vida máxima por defecto.</summary>
        public const float DefaultMaxHealthValue = 100f;

        [Tooltip("Vida máxima que se usa cuando EntitySpawned llega con vida máxima 0 o negativa.")]
        [Min(1f)]
        public float DefaultMaxHealth;

        [Tooltip("Multiplicador del daño por bala (1 = daño tal cual). 0 usa el valor por defecto.")]
        [Min(0f)]
        public float BulletMultiplier;

        [Tooltip("Multiplicador del daño por explosión (1 = daño tal cual). 0 usa el valor por defecto.")]
        [Min(0f)]
        public float ExplosionMultiplier;

        [Tooltip("Multiplicador del daño por fuego (1 = daño tal cual). 0 usa el valor por defecto.")]
        [Min(0f)]
        public float FireMultiplier;

        [Tooltip("Multiplicador del daño cuerpo a cuerpo (1 = daño tal cual). 0 usa el valor por defecto.")]
        [Min(0f)]
        public float MeleeMultiplier;

        [Tooltip("Multiplicador del daño por caída (1 = daño tal cual). 0 usa el valor por defecto.")]
        [Min(0f)]
        public float FallMultiplier;

        /// <summary>Vida máxima 100 y todos los multiplicadores en 1.</summary>
        public static VitalsSettings CreateDefault()
        {
            return new VitalsSettings
            {
                DefaultMaxHealth = DefaultMaxHealthValue,
                BulletMultiplier = 1f,
                ExplosionMultiplier = 1f,
                FireMultiplier = 1f,
                MeleeMultiplier = 1f,
                FallMultiplier = 1f,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public VitalsSettings Resolved()
        {
            VitalsSettings defaults = CreateDefault();
            VitalsSettings result = this;
            if (!IsPositive(result.DefaultMaxHealth)) { result.DefaultMaxHealth = defaults.DefaultMaxHealth; }
            if (!IsPositive(result.BulletMultiplier)) { result.BulletMultiplier = defaults.BulletMultiplier; }
            if (!IsPositive(result.ExplosionMultiplier)) { result.ExplosionMultiplier = defaults.ExplosionMultiplier; }
            if (!IsPositive(result.FireMultiplier)) { result.FireMultiplier = defaults.FireMultiplier; }
            if (!IsPositive(result.MeleeMultiplier)) { result.MeleeMultiplier = defaults.MeleeMultiplier; }
            if (!IsPositive(result.FallMultiplier)) { result.FallMultiplier = defaults.FallMultiplier; }
            return result;
        }

        /// <summary>Multiplicador de este tipo de daño (los ajustes ya resueltos).</summary>
        public float MultiplierOf(DamageKind kind)
        {
            switch (kind)
            {
                case DamageKind.Bullet: return BulletMultiplier;
                case DamageKind.Explosion: return ExplosionMultiplier;
                case DamageKind.Fire: return FireMultiplier;
                case DamageKind.Melee: return MeleeMultiplier;
                case DamageKind.Fall: return FallMultiplier;
                default: return 1f;
            }
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }
    }

    /// <summary>
    /// Vida de las entidades registradas con <see cref="EntitySpawned"/>. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Resta el daño y DESPUÉS evalúa la muerte (el legacy lo hacía al revés).</item>
    /// <item>Ignora el daño sobre entidades desconocidas (nunca registradas, o ya dadas de baja) o muertas.</item>
    /// <item>Publica un solo <see cref="EntityDied"/> por entidad, siempre después del <see cref="DamageApplied"/>
    /// que la mató.</item>
    /// <item>El daño efectivo es la cantidad pedida por el multiplicador de su <see cref="DamageKind"/>;
    /// <see cref="DamageApplied"/> informa ese valor y la vida normalizada antes y después.</item>
    /// <item>Un <see cref="EntitySpawned"/> con un id ya registrado lo reinicia (vida llena, vivo).</item>
    /// </list>
    /// Escucha <see cref="EntitySpawned"/>, <see cref="EntityDespawned"/> y <see cref="DamageRequested"/>; publica
    /// <see cref="DamageApplied"/> y <see cref="EntityDied"/>.
    /// </summary>
    public sealed class VitalsModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly VitalsSettings _settings;
        private readonly Dictionary<EntityId, Entry> _entries = new Dictionary<EntityId, Entry>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public VitalsModel(IDomainBus domain, VitalsSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<EntitySpawned>(OnSpawned));
            _subscriptions.Add(_domain.Subscribe<EntityDespawned>(OnDespawned));
            _subscriptions.Add(_domain.Subscribe<DamageRequested>(OnDamageRequested));
        }

        /// <summary>Ajustes efectivos (con los ceros ya reemplazados por los valores por defecto).</summary>
        public VitalsSettings Settings => _settings;

        /// <summary>Entidades registradas (vivas o muertas, mientras no se den de baja).</summary>
        public int Count => _entries.Count;

        public bool IsKnown(EntityId id)
        {
            return _entries.ContainsKey(id);
        }

        /// <summary>true si la entidad está registrada y no murió.</summary>
        public bool IsAlive(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) && !entry.Dead;
        }

        /// <summary>Vida normalizada 0..1 (0 si la entidad no está registrada).</summary>
        public float Health01Of(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) ? entry.Health / entry.MaxHealth : 0f;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            _entries.Clear();
        }

        private void OnSpawned(in EntitySpawned command)
        {
            if (command.Id.IsNone)
            {
                return;
            }

            float maxHealth = command.MaxHealth > 0f && !float.IsInfinity(command.MaxHealth)
                ? command.MaxHealth
                : _settings.DefaultMaxHealth;
            _entries[command.Id] = new Entry(command.Kind, maxHealth, command.Position);
        }

        private void OnDespawned(in EntityDespawned command)
        {
            _entries.Remove(command.Id);
        }

        private void OnDamageRequested(in DamageRequested request)
        {
            if (!_entries.TryGetValue(request.Target, out Entry entry) || entry.Dead)
            {
                return;
            }

            if (!(request.Amount > 0f) || float.IsInfinity(request.Amount))
            {
                return;
            }

            float amount = request.Amount * _settings.MultiplierOf(request.Kind);
            if (request.TargetPosition != Vector3.zero)
            {
                entry.Position = request.TargetPosition;
            }

            // 1) restar; 2) recién después evaluar la muerte.
            float before = entry.Health / entry.MaxHealth;
            entry.Health = Mathf.Max(0f, entry.Health - amount);
            float after = entry.Health / entry.MaxHealth;
            bool dies = entry.Health <= 0f;
            if (dies)
            {
                entry.Dead = true;
            }

            _domain.Publish(new DamageApplied(
                request.Target, entry.Kind, amount, before, after, request.Kind, request.Point, request.Direction));

            if (dies)
            {
                _domain.Publish(new EntityDied(
                    request.Target, entry.Kind, request.Kind, entry.Position, request.Direction));
            }
        }

        private sealed class Entry
        {
            public readonly EntityKind Kind;
            public readonly float MaxHealth;
            public float Health;
            public bool Dead;
            public Vector3 Position;

            public Entry(EntityKind kind, float maxHealth, Vector3 position)
            {
                Kind = kind;
                MaxHealth = maxHealth;
                Health = maxHealth;
                Position = position;
            }
        }
    }
}
