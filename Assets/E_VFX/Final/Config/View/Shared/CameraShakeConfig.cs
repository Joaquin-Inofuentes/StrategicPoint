// VFXFinal · WP-14 · contrato v1
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Cómo traduce <c>CameraShakeView</c> un <c>CameraShakeCue</c> en sacudida para cada cámara: fuerza atenuada por
    /// la distancia entre la cámara y el origen. Para valores iniciales usar <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct CameraShakeSettings
    {
        [Tooltip("Multiplicador de la fuerza del cue.")]
        [Min(0f)]
        public float StrengthScale;

        [Tooltip("Hasta esta distancia (m) la sacudida llega con toda la fuerza.")]
        [Min(0f)]
        public float FullStrengthRadius;

        [Tooltip("A partir de esta distancia (m) la sacudida ya no llega.")]
        [Min(0.01f)]
        public float ZeroStrengthRadius;

        [Tooltip("Forma de la caída entre los dos radios (1 = lineal, 2 = cuadrática, más rápida al principio).")]
        [Min(0.1f)]
        public float FalloffExponent;

        [Tooltip("Multiplicador de la duración del cue.")]
        [Min(0f)]
        public float DurationScale;

        [Tooltip("Por debajo de esta fuerza (0..1, ya atenuada) no se pide sacudida.")]
        [Range(0f, 1f)]
        public float MinStrength;

        public CameraShakeSettings(float strengthScale, float fullStrengthRadius, float zeroStrengthRadius, float falloffExponent, float durationScale, float minStrength)
        {
            StrengthScale = strengthScale;
            FullStrengthRadius = fullStrengthRadius;
            ZeroStrengthRadius = zeroStrengthRadius;
            FalloffExponent = falloffExponent;
            DurationScale = durationScale;
            MinStrength = minStrength;
        }

        /// <summary>Escala 1, fuerza plena hasta 6 m, nada desde 40 m, caída cuadrática, duración 1, mínimo 0,02.</summary>
        public static CameraShakeSettings CreateDefault()
        {
            return new CameraShakeSettings(1f, 6f, 40f, 2f, 1f, 0.02f);
        }

        /// <summary>Atenuación 0..1 a esa distancia.</summary>
        public float AttenuationAt(float distance)
        {
            float full = FullStrengthRadius > 0f ? FullStrengthRadius : 0f;
            float zero = ZeroStrengthRadius > full ? ZeroStrengthRadius : full + 0.01f;
            if (!(distance > full))
            {
                return 1f;   // también NaN
            }

            if (distance >= zero)
            {
                return 0f;
            }

            float t = 1f - (distance - full) / (zero - full);
            float exponent = FalloffExponent > 0.1f ? FalloffExponent : 0.1f;
            return Mathf.Pow(t, exponent);
        }

        /// <summary>Fuerza final 0..1 para una cámara a esa distancia (0 si queda bajo <see cref="MinStrength"/>).</summary>
        public float StrengthAt(float cueStrength01, float distance)
        {
            float strength = Mathf.Clamp01(cueStrength01) * StrengthScale * AttenuationAt(distance);
            strength = strength < 1f ? strength : 1f;
            return strength >= MinStrength && strength > 0f ? strength : 0f;
        }
    }

    /// <summary>Asset con los ajustes de <c>CameraShakeView</c>.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Config/Sacudida de cámara", fileName = "CameraShakeConfig")]
    public sealed class CameraShakeConfig : ScriptableObject
    {
        [Tooltip("Atenuación por distancia y escalas.")]
        public CameraShakeSettings Settings = CameraShakeSettings.CreateDefault();
    }
}
