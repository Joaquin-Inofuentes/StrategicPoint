// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Espejo de la racha del juego (<c>RachaDeBajas</c>, anexo D SP, 5.1). La racha, la furia y la ventana de
    /// multibaja son las del juego; el modelo sólo convierte muestras en cambios. Reglas:
    /// <list type="bullet">
    /// <item><see cref="StreakObserved"/> -> <see cref="StreakChanged"/> cuando cambia el nivel o la furia (no por el
    /// paso de los segundos de furia: la sonda muestrea a 10 Hz). <c>Best</c> es el máximo visto.</item>
    /// <item>Si el nivel baja: <see cref="StreakEnded"/> con el nivel que tenía; si además ya hay bajas nuevas (corte y
    /// baja entre dos muestras), sigue un <see cref="StreakChanged"/> con el nivel nuevo.</item>
    /// <item>Cambio de soldado del jugador con racha en curso: <see cref="StreakEnded"/> del anterior.</item>
    /// <item><see cref="MultiKillObserved"/> (2 o más) -> <see cref="MultiKill"/>; el mismo conteo del mismo jugador
    /// dentro de <c>MultiKillDedupeSeconds</c> es la misma multibaja. 2 y después 3 publican las dos.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: vuelve a nivel 0 sin publicar; la muestra siguiente se compara
    /// contra 0 (el aura muestra el estado real, sin festejar un corte que no hubo).</item>
    /// </list>
    /// </summary>
    public sealed class StreakMirrorModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly StreakMirrorSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private EntityId _player;
        private int _level;
        private bool _fury;
        private int _best;
        private bool _multiKillSeen;
        private EntityId _multiKillPlayer;
        private int _multiKillCount;
        private float _multiKillTime;
        private bool _disposed;

        public StreakMirrorModel(IDomainBus domain, IClock clock, StreakMirrorSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<StreakObserved>(OnStreakObserved));
            _subscriptions.Add(_domain.Subscribe<MultiKillObserved>(OnMultiKillObserved));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public StreakMirrorSettings Settings => _settings;

        /// <summary>Nivel publicado.</summary>
        public int Level => _level;

        /// <summary>Furia publicada.</summary>
        public bool FuryActive => _fury;

        /// <summary>Mejor nivel visto.</summary>
        public int Best => _best;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
        }

        private void OnStreakObserved(in StreakObserved observed)
        {
            int level = Math.Max(0, observed.Level);
            bool fury = observed.FuryActive;
            float secondsLeft = fury ? MirrorMath.NonNegative(observed.FurySecondsLeft) : 0f;

            if (observed.Player != _player)
            {
                if (_level > 0)
                {
                    _domain.Publish(new StreakEnded(_player, _level));
                }

                _player = observed.Player;
                _level = 0;
                _fury = false;
            }

            bool ended = level < _level && _level > 0;
            bool changed = level != _level || fury != _fury;
            if (ended)
            {
                _domain.Publish(new StreakEnded(_player, _level));
            }

            _level = level;
            _fury = fury;
            if (level > _best)
            {
                _best = level;
            }

            if (changed && !(ended && level == 0 && !fury))
            {
                _domain.Publish(new StreakChanged(_player, level, _best, fury, secondsLeft));
            }
        }

        private void OnMultiKillObserved(in MultiKillObserved observed)
        {
            if (observed.Count < 2)
            {
                return;
            }

            float now = _clock.Time;
            if (_multiKillSeen && _multiKillPlayer == observed.Player && _multiKillCount == observed.Count
                && now >= _multiKillTime && now - _multiKillTime <= _settings.MultiKillDedupeSeconds)
            {
                return;
            }

            _multiKillSeen = true;
            _multiKillPlayer = observed.Player;
            _multiKillCount = observed.Count;
            _multiKillTime = now;
            _domain.Publish(new MultiKill(observed.Player, observed.Count, observed.Position));
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (!ResyncPolicy.IsHard(request.Reason))
            {
                return;
            }

            _level = 0;
            _fury = false;
            _multiKillSeen = false;
            if (_settings.ResetBestOnResync)
            {
                _best = 0;
            }
        }
    }
}
