// VFXFinal · WP-21 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Ajustes del controller de la multibaja (LG-05, efecto 34). La ventana que decide si hubo multibaja es la del juego
    /// (<c>RachaDeBajas.VentanaMultikill</c>, llega como <c>MultiKill</c>); acá sólo está cuánto tiempo se recuerda dónde
    /// cayó cada enemigo para sacar de ahí su estela.
    /// </summary>
    [Serializable]
    public struct Lg05MultibajaSettings
    {
        [Tooltip("Segundos que se recuerda la posición de cada baja para usarla como origen de su estela. Tiene que cubrir la ventana del juego (1,5 s) más el retraso del sondeo.")]
        [Min(0.1f)]
        public float KillMemorySeconds;

        [Tooltip("Máximo de estelas por multibaja (una por caído).")]
        [Range(1, 8)]
        public int MaxTrails;

        [Tooltip("Publicar MultiKill2 / MultiKill3 junto con el cue.")]
        public bool PlaySound;

        [Tooltip("Volumen del sonido (0..1); la intensidad del efecto lo escala en la compuerta.")]
        [Range(0f, 1f)]
        public float Volume01;

        public static Lg05MultibajaSettings CreateDefault()
        {
            return new Lg05MultibajaSettings
            {
                KillMemorySeconds = 2.5f,
                MaxTrails = 6,
                PlaySound = true,
                Volume01 = 1f,
            };
        }

        /// <summary>Copia con los valores inválidos reemplazados por los de <see cref="CreateDefault"/>.</summary>
        public Lg05MultibajaSettings Resolved()
        {
            Lg05MultibajaSettings d = CreateDefault();
            Lg05MultibajaSettings s = this;
            if (!(s.KillMemorySeconds > 0f) || float.IsInfinity(s.KillMemorySeconds)) s.KillMemorySeconds = d.KillMemorySeconds;
            if (s.MaxTrails <= 0) s.MaxTrails = d.MaxTrails;
            if (s.MaxTrails > Lg05MultibajaController.KillMemoryCapacity) s.MaxTrails = Lg05MultibajaController.KillMemoryCapacity;
            if (!(s.Volume01 >= 0f)) s.Volume01 = d.Volume01;
            s.Volume01 = s.Volume01 > 1f ? 1f : s.Volume01;
            return s;
        }
    }
}
