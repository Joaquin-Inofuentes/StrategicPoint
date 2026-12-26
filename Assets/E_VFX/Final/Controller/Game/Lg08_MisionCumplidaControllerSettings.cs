// VFXFinal · WP-24 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Ajustes de <see cref="Lg08_MisionCumplidaController"/> (LG-08 · Misión cumplida). Los serializa el instalador. Para
    /// valores iniciales usar <see cref="CreateDefault"/>: un struct en cero no es una configuración válida (lo corrige
    /// <see cref="Sanitized"/>).
    /// </summary>
    [Serializable]
    public struct Lg08_MisionCumplidaControllerSettings
    {
        public const float DefaultFlareSeconds = 12f;
        public const int DefaultFlareIdBase = 0x4C470800;   // "LG" 08 00: lejos de los ids de las bengalas del juego
        public const float DefaultBannerVolume = 0.9f;
        public const float DefaultFlareVolume = 0.8f;
        public const float DefaultFlareLoopVolume = 0.45f;

        [Tooltip("Publicar el cartel de inicio de cada misión (MissionStarted).")]
        public bool BannerOnStart;

        [Tooltip("Al cumplir la misión, pedir a EX-01 una bengala de humo verde en el punto del último objetivo (si se conoce).")]
        public bool GreenFlare;

        [Tooltip("Segundos que queda prendida la bengala verde.")]
        [Range(1f, 60f)]
        public float FlareSeconds;

        [Tooltip("Primer id de bengala reservado para LG-08 (se le suma el id de la misión).")]
        public int FlareIdBase;

        [Tooltip("Volumen del sonido de misión cumplida o fallida (0..1).")]
        [Range(0f, 1f)]
        public float BannerVolume;

        [Tooltip("Volumen del encendido de la bengala (0..1).")]
        [Range(0f, 1f)]
        public float FlareVolume;

        [Tooltip("Volumen del siseo en bucle de la bengala (0..1).")]
        [Range(0f, 1f)]
        public float FlareLoopVolume;

        [Tooltip("Si la victoria (GameWon) llega en el mismo cuadro que la misión cumplida, el sonido de misión cumplida no "
            + "sale y suena sólo el de LG-10 (el sonido de cumplida espera un tic del planificador).")]
        public bool YieldSoundToVictory;

        public Lg08_MisionCumplidaControllerSettings(bool bannerOnStart, bool greenFlare, float flareSeconds, int flareIdBase,
            float bannerVolume, float flareVolume, float flareLoopVolume, bool yieldSoundToVictory)
        {
            BannerOnStart = bannerOnStart;
            GreenFlare = greenFlare;
            FlareSeconds = flareSeconds;
            FlareIdBase = flareIdBase;
            BannerVolume = bannerVolume;
            FlareVolume = flareVolume;
            FlareLoopVolume = flareLoopVolume;
            YieldSoundToVictory = yieldSoundToVictory;
        }

        /// <summary>Cartel de inicio, bengala verde de 12 s, volúmenes de la ficha y el sonido cede ante la victoria.</summary>
        public static Lg08_MisionCumplidaControllerSettings CreateDefault()
        {
            return new Lg08_MisionCumplidaControllerSettings(true, true, DefaultFlareSeconds, DefaultFlareIdBase, DefaultBannerVolume,
                DefaultFlareVolume, DefaultFlareLoopVolume, true);
        }

        /// <summary>Copia con tiempos y volúmenes dentro de rango (NaN o fuera de rango: el valor por defecto).</summary>
        public Lg08_MisionCumplidaControllerSettings Sanitized()
        {
            return new Lg08_MisionCumplidaControllerSettings(
                BannerOnStart,
                GreenFlare,
                FlareSeconds > 0f ? InRange(FlareSeconds, 1f, 60f, DefaultFlareSeconds) : DefaultFlareSeconds,
                FlareIdBase != 0 ? FlareIdBase : DefaultFlareIdBase,
                InRange(BannerVolume, 0f, 1f, DefaultBannerVolume),
                InRange(FlareVolume, 0f, 1f, DefaultFlareVolume),
                InRange(FlareLoopVolume, 0f, 1f, DefaultFlareLoopVolume),
                YieldSoundToVictory);
        }

        private static float InRange(float value, float min, float max, float fallback)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return fallback;
            }

            return value < min ? min : (value > max ? max : value);
        }
    }
}
