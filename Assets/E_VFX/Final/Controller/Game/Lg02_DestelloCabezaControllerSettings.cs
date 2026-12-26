// VFXFinal · WP-20 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Ajustes del controller del destello de tiro a la cabeza (LG-02). Los serializa el instalador; para valores
    /// iniciales usar <see cref="CreateDefault"/> (un struct en cero se reemplaza por los valores por defecto, con aviso).
    /// </summary>
    [Serializable]
    public struct Lg02_DestelloCabezaControllerSettings
    {
        [Tooltip("Volumen del sonido de tiro a la cabeza (0 = sin sonido).")]
        [Range(0f, 1f)] public float Volume01;

        [Tooltip("Tiempo mínimo entre dos destellos (s). Dos balas en la misma cabeza en el mismo cuadro dan uno solo.")]
        [Min(0f)] public float MinIntervalSeconds;

        [Tooltip("true: también destella un golpe en la cabeza que no mató.")]
        public bool IncludeNonLethal;

        public Lg02_DestelloCabezaControllerSettings(float volume01, float minIntervalSeconds, bool includeNonLethal)
        {
            Volume01 = volume01;
            MinIntervalSeconds = minIntervalSeconds;
            IncludeNonLethal = includeNonLethal;
        }

        /// <summary>Volumen 0,9, intervalo mínimo 0,03 s, también los no letales.</summary>
        public static Lg02_DestelloCabezaControllerSettings CreateDefault()
        {
            return new Lg02_DestelloCabezaControllerSettings(0.9f, 0.03f, true);
        }

        /// <summary>true si todo está en cero (struct sin inicializar).</summary>
        public bool IsUnset => Volume01 == 0f && MinIntervalSeconds == 0f && !IncludeNonLethal;
    }
}
