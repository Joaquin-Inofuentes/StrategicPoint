// VFXFinal · WP-20 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Ajustes del controller del marcador de impacto (LG-01). Los serializa el instalador; para valores iniciales usar
    /// <see cref="CreateDefault"/> (un struct en cero se reemplaza por los valores por defecto, con aviso).
    /// </summary>
    [Serializable]
    public struct Lg01_MarcadorImpactoControllerSettings
    {
        [Tooltip("Daño que da el marcador más grande (Strength01 = 1). Los rifles del juego sacan entre 20 y 50.")]
        [Min(1f)] public float ReferenceDamage;

        [Tooltip("Tamaño relativo mínimo (un roce también se tiene que ver).")]
        [Range(0f, 1f)] public float MinStrength01;

        [Tooltip("Volumen del sonido de acierto (0 = sin sonido).")]
        [Range(0f, 1f)] public float HitVolume01;

        [Tooltip("Volumen del sonido de golpe letal (0 = sin sonido).")]
        [Range(0f, 1f)] public float KillVolume01;

        [Tooltip("Tiempo mínimo entre dos sonidos de acierto (s): una ráfaga no satura. El letal suena siempre.")]
        [Min(0f)] public float SoundCooldownSeconds;

        public Lg01_MarcadorImpactoControllerSettings(
            float referenceDamage, float minStrength01, float hitVolume01, float killVolume01, float soundCooldownSeconds)
        {
            ReferenceDamage = referenceDamage;
            MinStrength01 = minStrength01;
            HitVolume01 = hitVolume01;
            KillVolume01 = killVolume01;
            SoundCooldownSeconds = soundCooldownSeconds;
        }

        /// <summary>Daño de referencia 50, mínimo 0,15, volúmenes 0,8 y 1, enfriamiento 0,05 s.</summary>
        public static Lg01_MarcadorImpactoControllerSettings CreateDefault()
        {
            return new Lg01_MarcadorImpactoControllerSettings(50f, 0.15f, 0.8f, 1f, 0.05f);
        }

        /// <summary>true si todo está en cero (struct sin inicializar).</summary>
        public bool IsUnset => ReferenceDamage == 0f && MinStrength01 == 0f && HitVolume01 == 0f && KillVolume01 == 0f
            && SoundCooldownSeconds == 0f;
    }
}
