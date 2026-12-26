// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Escucha <c>LevelSegmentChanged</c> (hecho del <c>LevelSegmentModel</c> de WP-11) y lo reparte: el tramo a la capa de
    /// ajuste y el perfil del tramo a las partes que lo usan (filtro de outline). Como sonda lenta (1 Hz) vuelve a mirar si
    /// el pipeline es Mobile, porque el jugador puede cambiar la calidad en las opciones del juego.
    /// </summary>
    public sealed class SpLevelSegmentListener : ISpProbe, IDisposable
    {
        private readonly SpLevelEffectTuning _tuning;
        private readonly SpSubscriptionBag _subscriptions = new SpSubscriptionBag();
        private readonly List<ISpSegmentAware> _aware = new List<ISpSegmentAware>(4);
        private readonly Func<SegmentMask, TramoProfile> _profiles;

        public SpLevelSegmentListener(IDomainBus domain, SpLevelEffectTuning tuning, Func<SegmentMask, TramoProfile> profiles)
        {
            if (domain == null)
            {
                throw new ArgumentNullException(nameof(domain));
            }

            _tuning = tuning;
            _profiles = profiles ?? TramoProfiles.ForSegment;
            _subscriptions.Add(domain.Subscribe<LevelSegmentChanged>(OnSegmentChanged));
        }

        /// <summary>Tramo del último hecho recibido.</summary>
        public SegmentMask Current { get; private set; }

        public void Add(ISpSegmentAware part)
        {
            if (part != null && !_aware.Contains(part))
            {
                _aware.Add(part);
            }
        }

        public void Sample(float now)
        {
            _tuning?.SetMobile(SpRenderPipelineProbe.LacksSceneTextures());
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
            _aware.Clear();
        }

        private void OnSegmentChanged(in LevelSegmentChanged fact)
        {
            SegmentMask segment = SegmentMasks.FromTheme(fact.Current);
            Current = segment;
            _tuning?.SetSegment(segment);
            TramoProfile profile = _profiles(segment);
            for (int i = 0; i < _aware.Count; i++)
            {
                _aware[i].OnSegmentChanged(segment, in profile);
            }
        }
    }
}
