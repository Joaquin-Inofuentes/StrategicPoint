// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de la multibaja (LG-05, efecto 34): vuelo de las estelas (atracción hacia el contador), dónde
    /// está el contador en la pantalla, el estallido al llegar, el cartel y el pool de emisores (una instancia del VFX por
    /// estela).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-05 Multibaja", fileName = "Lg05_MultibajaViewConfig")]
    public sealed class Lg05_MultibajaViewConfig : ScriptableObject
    {
        [Header("Contador (destino de las estelas)")]
        [Tooltip("Posición del contador en la pantalla (0..1). Lejos del centro: un logro no tapa la mira.")]
        public Vector2 CounterViewport = new Vector2(0.82f, 0.78f);

        [Tooltip("Distancia del contador delante de la cámara (m).")]
        [Min(0.3f)] public float CounterDepth = 2.5f;

        [Header("Vuelo de la estela")]
        [Tooltip("Velocidad inicial (m/s) con la que sale del caído, hacia arriba y un poco al costado.")]
        [Min(0f)] public float LaunchSpeed = 5f;

        [Tooltip("Cuánto de la salida es hacia arriba (0 = horizontal, 1 = vertical).")]
        [Range(0f, 1f)] public float LaunchUp = 0.75f;

        [Tooltip("Fuerza de atracción al empezar (m/s²).")]
        [Min(0f)] public float AttractionStart = 30f;

        [Tooltip("Fuerza de atracción al final del vuelo (m/s²): crece con el cuadrado del tiempo.")]
        [Min(0f)] public float AttractionEnd = 220f;

        [Tooltip("Freno del vuelo (1/s); evita que la estela orbite el destino.")]
        [Min(0f)] public float Damping = 2.5f;

        [Tooltip("Tope del vuelo (s): llegado este tiempo la estela está en el destino sí o sí. Aceptación: menos de 0,8 s.")]
        [Range(0.2f, 0.8f)] public float MaxFlightSeconds = 0.7f;

        [Tooltip("Distancia al destino que cuenta como llegada (m).")]
        [Min(0.01f)] public float ArriveRadius = 0.12f;

        [Header("Partículas")]
        [Tooltip("Color de la estela (HDR).")]
        [ColorUsage(true, true)] public Color TrailColor = new Color(2.4f, 0.25f, 0.12f, 1f);

        [Tooltip("Color del estallido al llegar (HDR).")]
        [ColorUsage(true, true)] public Color BurstColor = new Color(3f, 1.5f, 0.4f, 1f);

        [Tooltip("Partículas de estela por segundo mientras vuela.")]
        [Min(0f)] public float TrailRate = 160f;

        [Tooltip("Largo de la estela en segundos (vida de cada partícula de la estela).")]
        [Range(0.05f, 1f)] public float TrailSeconds = 0.28f;

        [Tooltip("Chispas del estallido al llegar.")]
        [Min(0)] public int BurstCount = 28;

        [Tooltip("Segundos que se espera después del estallido antes de devolver el emisor al pool.")]
        [Min(0.1f)] public float BurstSeconds = 0.6f;

        [Header("Cartel")]
        [Tooltip("Falso cuando el juego ya anuncia la racha con su cartel: queda sólo la estela.")]
        public bool ShowBanner = true;

        [Tooltip("Texto para 2 bajas.")]
        public string DoubleText = "DOBLE BAJA";

        [Tooltip("Texto para 3 bajas.")]
        public string TripleText = "TRIPLE BAJA";

        [Tooltip("Texto para 4 o más ({0} = cantidad).")]
        public string ManyText = "MULTIBAJA x{0}";

        [Tooltip("Segundos que se ve el cartel.")]
        [Min(0.2f)] public float BannerSeconds = 1.6f;

        [Tooltip("Color del cartel.")]
        public Color BannerColor = new Color(1f, 0.32f, 0.22f, 1f);

        [Tooltip("Alto del texto del cartel a la distancia del contador (m).")]
        [Min(0.01f)] public float BannerHeight = 0.11f;

        [Tooltip("Pulso del contador al llegar cada estela (escala extra).")]
        [Range(0f, 1f)] public float ArrivalPulse = 0.3f;

        [Header("Pool de emisores (una instancia del VFX por estela)")]
        public PoolSettings Pool = new PoolSettings(3, 8, OverflowPolicy.RecycleOldest, 3f);

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            CounterViewport = new Vector2(0.82f, 0.78f);
            CounterDepth = 2.5f;
            LaunchSpeed = 5f;
            LaunchUp = 0.75f;
            AttractionStart = 30f;
            AttractionEnd = 220f;
            Damping = 2.5f;
            MaxFlightSeconds = 0.7f;
            ArriveRadius = 0.12f;
            TrailColor = new Color(2.4f, 0.25f, 0.12f, 1f);
            BurstColor = new Color(3f, 1.5f, 0.4f, 1f);
            TrailRate = 160f;
            TrailSeconds = 0.28f;
            BurstCount = 28;
            BurstSeconds = 0.6f;
            DoubleText = "DOBLE BAJA";
            TripleText = "TRIPLE BAJA";
            ManyText = "MULTIBAJA x{0}";
            BannerSeconds = 1.6f;
            BannerColor = new Color(1f, 0.32f, 0.22f, 1f);
            BannerHeight = 0.11f;
            ArrivalPulse = 0.3f;
            Pool = new PoolSettings(3, 8, OverflowPolicy.RecycleOldest, 3f);
        }
    }
}
