// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Tramo del nivel a partir de la fase observada (anexo B SP, 1; anexo D SP, 5.1). Sin reglas propias: el tramo lo
    /// trae la fase y no depende de la posición del jugador. Reglas:
    /// <list type="bullet">
    /// <item>Primera fase: <see cref="LevelSegmentChanged"/> con <c>Previous</c> = <c>Current</c> (no hay tramo
    /// anterior), más <see cref="WeatherChangeRequested"/> y <see cref="WindChangeRequested"/> del perfil.</item>
    /// <item>Cambio de tramo: <see cref="LevelSegmentChanged"/> y los dos pedidos. La misma fase o el mismo tramo
    /// repetidos no publican nada.</item>
    /// <item><c>IsJumpBack</c> de la fase pasa al hecho. Después de un reinicio fuerte, la primera fase dentro de
    /// <c>ResyncAdoptSeconds</c> se marca como salto y vuelve a pedir clima y viento aunque el tramo no cambie (el
    /// mundo pudo quedar en otro estado).</item>
    /// <item>Victoria y derrota no cambian el tramo (cierran el que está en curso).</item>
    /// </list>
    /// </summary>
    public sealed class LevelSegmentModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly LevelSegmentSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _hasSegment;
        private LevelTheme _segment;
        private float _adoptUntil = float.NegativeInfinity;
        private bool _disposed;

        public LevelSegmentModel(IDomainBus domain, IClock clock, LevelSegmentSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<ObjectivePhaseObserved>(OnPhaseObserved));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public LevelSegmentSettings Settings => _settings;

        /// <summary>true si ya hay un tramo.</summary>
        public bool HasSegment => _hasSegment;

        /// <summary>Tramo actual (Forest si todavía no hay).</summary>
        public LevelTheme Segment => _segment;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
        }

        private void OnPhaseObserved(in ObjectivePhaseObserved observed)
        {
            bool adopting = _clock.Time <= _adoptUntil;
            bool changed = !_hasSegment || observed.Segment != _segment;
            if (!changed && !adopting)
            {
                return;
            }

            _adoptUntil = float.NegativeInfinity;
            LevelTheme previous = _hasSegment ? _segment : observed.Segment;
            _hasSegment = true;
            _segment = observed.Segment;
            if (changed)
            {
                _domain.Publish(new LevelSegmentChanged(previous, observed.Segment, observed.MissionId,
                    observed.IsJumpBack || adopting));
            }

            SegmentProfile profile = _settings.ProfileOf(observed.Segment);
            _domain.Publish(new WeatherChangeRequested(
                observed.Segment, profile.Precipitation, profile.Intensity01, _settings.BlendSeconds));
            _domain.Publish(new WindChangeRequested(profile.WindDirection, profile.WindSpeed, profile.Gustiness01));
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (ResyncPolicy.IsHard(request.Reason))
            {
                _adoptUntil = _clock.Time + _settings.ResyncAdoptSeconds;
            }
        }
    }
}
