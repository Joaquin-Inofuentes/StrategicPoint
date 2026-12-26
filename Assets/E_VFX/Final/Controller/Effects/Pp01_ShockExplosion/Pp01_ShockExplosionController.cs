// VFXFinal · A5 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Pp01_ShockExplosionController"/> (los serializa el instalador). Para valores
    /// iniciales usar <see cref="CreateDefault"/>. La ficha los lista en la ViewConfig, pero quien los usa es el
    /// controller (la vista no ve al controller): por eso viven acá.
    /// </summary>
    [Serializable]
    public struct Pp01_ShockExplosionControllerSettings
    {
        public const float DefaultMaxDistance = 60f;
        public const float DefaultMinStrength = 0.05f;
        public const float DefaultMinDuration = 0.6f;
        public const float DefaultMaxDuration = 1.2f;

        [Tooltip("Distancia (m) al observador a partir de la cual la explosión ya no sacude la pantalla.")]
        [Min(0.1f)]
        public float MaxDistance;

        [Tooltip("Por debajo de esta fuerza (0..1, ya atenuada) no se publica el shock.")]
        [Range(0f, 1f)]
        public float MinStrength;

        [Tooltip("Duración (s) del shock más débil.")]
        [Min(0.05f)]
        public float MinDuration;

        [Tooltip("Duración (s) del shock de fuerza 1.")]
        [Min(0.05f)]
        public float MaxDuration;

        public Pp01_ShockExplosionControllerSettings(float maxDistance, float minStrength, float minDuration, float maxDuration)
        {
            MaxDistance = maxDistance;
            MinStrength = minStrength;
            MinDuration = minDuration;
            MaxDuration = maxDuration;
        }

        /// <summary>60 m, fuerza mínima 0,05, duración de 0,6 a 1,2 s según la fuerza.</summary>
        public static Pp01_ShockExplosionControllerSettings CreateDefault()
        {
            return new Pp01_ShockExplosionControllerSettings(DefaultMaxDistance, DefaultMinStrength, DefaultMinDuration, DefaultMaxDuration);
        }
    }

    /// <summary>
    /// PP-01 · Shock de explosión. <see cref="ExplosionOccurred"/> -> <see cref="ScreenShockCue"/>:
    /// fuerza = potencia x saturate(1 - distancia al observador / MaxDistance), con el observador de
    /// <see cref="IViewerProbe"/>; se descartan las fuerzas menores a <c>MinStrength</c>; duración = Lerp(MinDuration,
    /// MaxDuration, fuerza). Cada explosión es un evento distinto: no hay limitación de frecuencia.
    /// </summary>
    public sealed class Pp01_ShockExplosionController : ControllerBase
    {
        private readonly IViewerProbe _viewer;
        private readonly Pp01_ShockExplosionControllerSettings _settings;

        public Pp01_ShockExplosionController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, IViewerProbe viewer,
            Pp01_ShockExplosionControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _viewer = viewer ?? throw new ArgumentNullException(nameof(viewer));
            _settings = Resolve(settings, log);
            On<ExplosionOccurred>(OnExplosion);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Pp01_ShockExplosionControllerSettings Settings => _settings;

        /// <summary>Fuerza que tendría el shock de una explosión de esa potencia a esa distancia (antes del mínimo).</summary>
        public float StrengthFor(float power01, float distance)
        {
            return Saturate(power01) * Saturate(1f - distance / _settings.MaxDistance);
        }

        private void OnExplosion(in ExplosionOccurred fact)
        {
            float distance = Vector3.Distance(_viewer.Position, fact.Position);
            float strength = StrengthFor(fact.Power01, distance);
            if (strength < _settings.MinStrength || strength <= 0f)
            {
                return;
            }

            float duration = Mathf.Lerp(_settings.MinDuration, _settings.MaxDuration, strength);
            Cues.Publish(new ScreenShockCue(fact.Position, strength, duration));
        }

        private static Pp01_ShockExplosionControllerSettings Resolve(Pp01_ShockExplosionControllerSettings settings, ILog log)
        {
            Pp01_ShockExplosionControllerSettings defaults = Pp01_ShockExplosionControllerSettings.CreateDefault();
            Pp01_ShockExplosionControllerSettings result = settings;
            bool fixedAny = false;
            if (!IsPositive(result.MaxDistance)) { result.MaxDistance = defaults.MaxDistance; fixedAny = true; }
            if (float.IsNaN(result.MinStrength) || result.MinStrength < 0f || result.MinStrength > 1f) { result.MinStrength = defaults.MinStrength; fixedAny = true; }
            if (!IsPositive(result.MinDuration)) { result.MinDuration = defaults.MinDuration; fixedAny = true; }
            if (!IsPositive(result.MaxDuration)) { result.MaxDuration = defaults.MaxDuration; fixedAny = true; }
            if (fixedAny)
            {
                log.Warn("Pp01_ShockExplosionController: ajustes inválidos reemplazados por los valores por defecto. Inicializar con CreateDefault().");
            }

            return result;
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }

        private static float Saturate(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
