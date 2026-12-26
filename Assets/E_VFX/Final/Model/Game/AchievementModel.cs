// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Los doce logros (anexo E SP, 2): una regla con contador por logro y cada logro una sola vez. Reglas:
    /// <list type="bullet">
    /// <item>Primera sangre: la primera <see cref="KillConfirmed"/>. Tirador: <c>TiradorHeadshots</c> bajas en la
    /// cabeza.</item>
    /// <item>Furia: un <see cref="StreakChanged"/> con furia. Doble y Triple baja: <see cref="MultiKill"/> de
    /// <c>DobleBajaCount</c> y <c>TripleBajaCount</c> o más (una triple también da la doble si faltaba).</item>
    /// <item>Granadero: <c>GranaderoKills</c> bajas por explosión dentro del radio (+ margen) y de la ventana de una
    /// misma granada de mano (<see cref="ExplosionObserved"/> de origen <see cref="ExplosionSource.HandGrenade"/>, el
    /// hecho v1 no trae el origen); vale en cualquier orden.</item>
    /// <item>Demoledor: <c>DemoledorCount</c> <see cref="DestructibleDestroyed"/>. Apagón, Derribatorres y Médico:
    /// <see cref="SubObjectiveCompleted"/> de generador, torres y reanimaciones (del jugador o sin autor).</item>
    /// <item>Cazatanques: una explosión de origen <see cref="ExplosionSource.Vehicle"/> causada por el jugador (o sin
    /// autor, salvo <c>RequireKnownInstigator</c>). Veterano: <see cref="GameWon"/> de la Operación.</item>
    /// <item><see cref="AchievementProfileLoaded"/> reemplaza la máscara de desbloqueados (así "Reiniciar logros"
    /// vuelve a habilitarlos). Con <see cref="IAchievementStore"/>, cada desbloqueo se guarda y, si el archivo ya lo
    /// tenía, no se vuelve a anunciar.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte (partida restaurada, salto de fase): los contadores vuelven a 0;
    /// lo desbloqueado queda. La carga de un sector no reinicia nada.</item>
    /// </list>
    /// </summary>
    public sealed class AchievementModel : IDisposable
    {
        /// <summary>Cantidad de logros (valores 0..11 de <see cref="AchievementId"/>).</summary>
        public const int AchievementCount = 12;

        /// <summary>Máscara con los doce bits.</summary>
        public const int AllMask = (1 << AchievementCount) - 1;

        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly IAchievementStore _store;
        private readonly AchievementSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private readonly List<Blast> _blasts = new List<Blast>();
        private readonly List<ExplosiveKill> _pendingKills = new List<ExplosiveKill>();
        private int _mask;
        private EntityId _player;
        private bool _hasTrack;
        private MissionTrack _track;
        private int _headshotKills;
        private int _destroyed;
        private int _towers;
        private int _revives;
        private bool _disposed;

        /// <param name="store">Opcional: dónde se guardan los desbloqueos (WP-14).</param>
        public AchievementModel(IDomainBus domain, IClock clock, IAchievementStore store, AchievementSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _store = store;
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<AchievementProfileLoaded>(OnProfileLoaded));
            _subscriptions.Add(_domain.Subscribe<PlayerEntityChanged>(OnPlayerChanged));
            _subscriptions.Add(_domain.Subscribe<ObjectivePhaseObserved>(OnPhaseObserved));
            _subscriptions.Add(_domain.Subscribe<KillConfirmed>(OnKillConfirmed));
            _subscriptions.Add(_domain.Subscribe<StreakChanged>(OnStreakChanged));
            _subscriptions.Add(_domain.Subscribe<MultiKill>(OnMultiKill));
            _subscriptions.Add(_domain.Subscribe<ExplosionObserved>(OnExplosionObserved));
            _subscriptions.Add(_domain.Subscribe<DestructibleDestroyed>(OnDestructibleDestroyed));
            _subscriptions.Add(_domain.Subscribe<SubObjectiveCompleted>(OnSubObjectiveCompleted));
            _subscriptions.Add(_domain.Subscribe<GameWon>(OnGameWon));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public AchievementSettings Settings => _settings;

        /// <summary>Bit i = <see cref="AchievementId"/> i desbloqueado.</summary>
        public int UnlockedMask => _mask;

        /// <summary>true si el logro está desbloqueado.</summary>
        public bool IsUnlocked(AchievementId id)
        {
            return (_mask & Bit(id)) != 0;
        }

        /// <summary>Nivel de la medalla de cada logro (anexo E SP, 2).</summary>
        public static MedalTier TierOf(AchievementId id)
        {
            switch (id)
            {
                case AchievementId.TripleBaja:
                case AchievementId.Cazatanques:
                case AchievementId.Veterano:
                    return MedalTier.Gold;
                case AchievementId.Tirador:
                case AchievementId.Granadero:
                case AchievementId.Apagon:
                case AchievementId.Derribatorres:
                case AchievementId.Medico:
                    return MedalTier.Silver;
                default:
                    return MedalTier.Bronze;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            ResetCounters();
        }

        private static int Bit(AchievementId id)
        {
            int index = (int)id;
            return index >= 0 && index < AchievementCount ? 1 << index : 0;
        }

        private void Unlock(AchievementId id)
        {
            int bit = Bit(id);
            if (bit == 0 || (_mask & bit) != 0)
            {
                return;
            }

            _mask |= bit;
            if (_store != null && !_store.MarkUnlocked(id))
            {
                return;   // el archivo ya lo tenía: no se anuncia otra vez
            }

            _domain.Publish(new AchievementUnlocked(id, TierOf(id)));
        }

        private bool IsPlayerOrUnknown(EntityId id)
        {
            return _player.IsNone || id.IsNone || id == _player;
        }

        private bool InstigatorCounts(EntityId instigator)
        {
            if (instigator.IsNone || _player.IsNone)
            {
                return !_settings.RequireKnownInstigator;
            }

            return instigator == _player;
        }

        // ---------------------------------------------------------------- entradas

        private void OnProfileLoaded(in AchievementProfileLoaded command)
        {
            _mask = command.UnlockedMask & AllMask;
        }

        private void OnPlayerChanged(in PlayerEntityChanged command)
        {
            _player = command.Current;
        }

        private void OnPhaseObserved(in ObjectivePhaseObserved command)
        {
            _hasTrack = true;
            _track = command.Track;
        }

        private void OnKillConfirmed(in KillConfirmed fact)
        {
            if (!IsPlayerOrUnknown(fact.Killer))
            {
                return;
            }

            Unlock(AchievementId.PrimeraSangre);
            if (fact.Zone == HitZone.Head && ++_headshotKills >= _settings.TiradorHeadshots)
            {
                Unlock(AchievementId.Tirador);
            }

            if (fact.Cause == DamageKind.Explosion)
            {
                CountExplosiveKill(fact.Position);
            }
        }

        private void OnStreakChanged(in StreakChanged fact)
        {
            if (fact.FuryActive && IsPlayerOrUnknown(fact.Player))
            {
                Unlock(AchievementId.Furia);
            }
        }

        private void OnMultiKill(in MultiKill fact)
        {
            if (!IsPlayerOrUnknown(fact.Player))
            {
                return;
            }

            if (fact.Count >= _settings.DobleBajaCount)
            {
                Unlock(AchievementId.DobleBaja);
            }

            if (fact.Count >= _settings.TripleBajaCount)
            {
                Unlock(AchievementId.TripleBaja);
            }
        }

        private void OnExplosionObserved(in ExplosionObserved command)
        {
            if (!InstigatorCounts(command.Instigator))
            {
                return;
            }

            if (command.Source == ExplosionSource.Vehicle)
            {
                Unlock(AchievementId.Cazatanques);
            }
            else if (command.Source == ExplosionSource.HandGrenade && MirrorMath.IsFinite(command.Position))
            {
                AddBlast(command.Position, MirrorMath.PositiveOr(command.Radius, 0f));
            }
        }

        private void OnDestructibleDestroyed(in DestructibleDestroyed fact)
        {
            if (++_destroyed >= _settings.DemoledorCount)
            {
                Unlock(AchievementId.Demoledor);
            }
        }

        private void OnSubObjectiveCompleted(in SubObjectiveCompleted fact)
        {
            switch (fact.Kind)
            {
                case SubObjectiveKind.Generator:
                    Unlock(AchievementId.Apagon);
                    break;
                case SubObjectiveKind.Tower:
                    if (++_towers >= _settings.DerribatorresCount)
                    {
                        Unlock(AchievementId.Derribatorres);
                    }

                    break;
                case SubObjectiveKind.Revive:
                    if (IsPlayerOrUnknown(fact.Instigator) && ++_revives >= _settings.MedicoRevives)
                    {
                        Unlock(AchievementId.Medico);
                    }

                    break;
            }
        }

        private void OnGameWon(in GameWon fact)
        {
            if (_settings.VeteranoAnyTrack || !_hasTrack || _track == MissionTrack.Operation)
            {
                Unlock(AchievementId.Veterano);
            }
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (ResyncPolicy.IsHard(request.Reason))
            {
                ResetCounters();
            }
        }

        private void ResetCounters()
        {
            _headshotKills = 0;
            _destroyed = 0;
            _towers = 0;
            _revives = 0;
            _blasts.Clear();
            _pendingKills.Clear();
        }

        // ---------------------------------------------------------------- Granadero

        private void AddBlast(Vector3 position, float radius)
        {
            float now = _clock.Time;
            Prune(now);
            var blast = new Blast(now, position, radius);
            for (int i = _pendingKills.Count - 1; i >= 0; i--)
            {
                if (blast.Covers(_pendingKills[i].Position, _settings.GranaderoRadiusMargin))
                {
                    blast.Kills++;
                    _pendingKills.RemoveAt(i);
                }
            }

            _blasts.Add(blast);
            if (blast.Kills >= _settings.GranaderoKills)
            {
                Unlock(AchievementId.Granadero);
            }
        }

        private void CountExplosiveKill(Vector3 position)
        {
            float now = _clock.Time;
            Prune(now);
            for (int i = _blasts.Count - 1; i >= 0; i--)
            {
                Blast blast = _blasts[i];
                if (blast.Covers(position, _settings.GranaderoRadiusMargin))
                {
                    if (++blast.Kills >= _settings.GranaderoKills)
                    {
                        Unlock(AchievementId.Granadero);
                    }

                    return;
                }
            }

            _pendingKills.Add(new ExplosiveKill(now, position));
        }

        private void Prune(float now)
        {
            float window = _settings.GranaderoWindowSeconds;
            _blasts.RemoveAll(b => now - b.Time > window);
            _pendingKills.RemoveAll(k => now - k.Time > window);
        }

        private sealed class Blast
        {
            public readonly float Time;
            public readonly Vector3 Position;
            public readonly float Radius;
            public int Kills;

            public Blast(float time, Vector3 position, float radius)
            {
                Time = time;
                Position = position;
                Radius = radius;
            }

            public bool Covers(Vector3 point, float margin)
            {
                float reach = Radius + margin;
                return (point - Position).sqrMagnitude <= reach * reach;
            }
        }

        private readonly struct ExplosiveKill
        {
            public readonly float Time;
            public readonly Vector3 Position;

            public ExplosiveKill(float time, Vector3 position)
            {
                Time = time;
                Position = position;
            }
        }
    }
}
