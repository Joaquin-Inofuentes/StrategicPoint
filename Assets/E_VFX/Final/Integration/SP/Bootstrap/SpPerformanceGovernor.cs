// VFXFinal · WP-29 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// La degradación escalonada automática dentro del juego: una sonda (sin bucle propio, la corre
    /// <see cref="SpBridgeParts"/> cada cuadro) que alimenta a un <see cref="DegradationGovernor"/> con el tiempo de cuadro
    /// sin escala y, dos veces por segundo, con lo nuestro vivo (<see cref="SpVfxCounters"/>). Los cupos base salen del perfil
    /// efectivo del servicio de ajustes (WP-14) limitado por los ajustes del jugador (<see cref="QualityQuotaTable.Resolve"/>)
    /// y se releen si cambia el perfil. Sólo lee el juego.
    /// <para>Cómo se engancha (PED-W29-02, lo hace quien posee <c>SpBridgeParts</c>/<c>SpPortsProvider</c>): crearla con la
    /// raíz del puente y el servicio; envolver el <c>IEffectTuning</c> con <see cref="Wrap"/> <b>sólo</b> cuando los efectos
    /// siguen los ajustes del jugador (no en los modos "todos"/"ninguno" de los checks); sumarla como sonda de período 0; y
    /// que <c>SpOutlineProbe</c> tome como cupo el menor entre el del jugador y <c>EffectiveQuotas.OutlineTargets</c>.</para>
    /// </summary>
    public sealed class SpPerformanceGovernor : ISpProbe
    {
        private const float UsagePeriodSeconds = 0.5f;

        private readonly SettingsService _settings;
        private readonly SpVfxCounters _counters = new SpVfxCounters();
        private readonly PerformanceSettingsData _playerCopy = new PerformanceSettingsData();
        private QualityProfile _profile;
        private float _nextUsage = float.NegativeInfinity;

        public SpPerformanceGovernor(Transform bridgeRoot, SettingsService settings)
        {
            _settings = settings;
            _counters.SetRoot(bridgeRoot);
            _profile = CurrentProfile();
            Governor = new DegradationGovernor(DegradationGovernorSettings.ForProfile(_profile), CurrentQuotas());
        }

        public DegradationGovernor Governor { get; }

        /// <summary>Cupos con el nivel actual aplicado (los lee el outline).</summary>
        public QualityQuotas EffectiveQuotas => Governor.EffectiveQuotas;

        /// <summary>El <c>IEffectTuning</c> que degrada sobre <paramref name="inner"/>.</summary>
        public IEffectTuning Wrap(IEffectTuning inner) => new DegradedEffectTuning(inner, Governor);

        public void Sample(float now)
        {
            Governor.AddFrame(Time.unscaledDeltaTime * 1000f);
            float real = Time.realtimeSinceStartup;   // el reloj del ámbito se congela en pausa; el conteo no
            if (real < _nextUsage)
            {
                return;
            }

            _nextUsage = real + UsagePeriodSeconds;
            QualityProfile profile = CurrentProfile();
            if (profile != _profile)
            {
                _profile = profile;
                Governor.SetSettings(DegradationGovernorSettings.ForProfile(profile));
            }

            Governor.SetBaseQuotas(CurrentQuotas());
            Governor.ObserveUsage(_counters.Count(real));
        }

        private QualityProfile CurrentProfile()
        {
            return _settings != null ? _settings.EffectiveQuality : QualityProfile.High;
        }

        private QualityQuotas CurrentQuotas()
        {
            if (_settings == null)
            {
                return QualityQuotaTable.For(_profile);
            }

            _playerCopy.particleBudget = _settings.ParticleBudget;
            _playerCopy.maxDecals = _settings.MaxDecals;
            _playerCopy.outlineBudget = _settings.OutlineBudget;
            _playerCopy.precipitationDensity = _settings.PrecipitationDensity;
            return QualityQuotaTable.Resolve(_profile, _playerCopy);
        }
    }
}
