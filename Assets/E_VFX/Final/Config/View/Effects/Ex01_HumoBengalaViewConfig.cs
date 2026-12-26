// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista del humo de bengala (EX-01, efecto 24): color del humo por <see cref="SignalColor"/>, emisión,
    /// subida y viento, tope de altura, luz chica con parpadeo y el pool de emisores (una instancia del VFX por bengala).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/EX-01 Humo de bengala", fileName = "Ex01_HumoBengalaViewConfig")]
    public sealed class Ex01_HumoBengalaViewConfig : ScriptableObject
    {
        [Header("Colores (índice = SignalColor: Red, Green, Yellow, Violet; sin bloom: valores <= 1,2)")]
        public Color[] Colors = DefaultColors();

        [Tooltip("Cuánto se acerca al blanco el color de la chispa y del resplandor (0 = color del humo).")]
        [Range(0f, 1f)] public float SparkWhiteness = 0.55f;

        [Header("Emisión")]
        [Tooltip("Partículas de humo por segundo con densidad 1 (ficha: 30).")]
        [Min(0f)] public float SmokeRate = 30f;

        [Tooltip("Densidad del humo (multiplica la emisión).")]
        [Range(0f, 2f)] public float Density = 1f;

        [Tooltip("Chispas por segundo en la base (ficha: 60).")]
        [Min(0f)] public float SparkRate = 60f;

        [Tooltip("Vida máxima del humo (s); debe coincidir con el tope del grafo (7 s).")]
        [Min(0.5f)] public float SmokeLifetimeMax = 7f;

        [Tooltip("Edad del humo mientras la bengala está encendida (lava un poco el color); al apagar sube a 1.")]
        [Range(0f, 1f)] public float ActiveSmokeAge = 0.2f;

        [Header("Subida y viento")]
        [Tooltip("Velocidad de subida del humo (m/s); se suma al viento en la propiedad Viento.")]
        [Min(0f)] public float Buoyancy = 1.6f;

        [Tooltip("Velocidad del viento (m/s) con fuerza 1 en el WindCue; la ráfaga suma hasta un 50 %.")]
        [Min(0f)] public float WindSpeedMax = 4f;

        [Tooltip("Altura (m sobre la bengala) donde el humo se corta (Altura Tope).")]
        [Min(1f)] public float TopHeight = 9f;

        [Header("Luz chica con parpadeo")]
        [Min(0f)] public float LightIntensity = 3f;
        [Min(0.1f)] public float LightRange = 3f;
        [Range(0f, 1f)] public float FlickerAmount = 0.35f;
        [Min(0.1f)] public float FlickerHz = 9f;

        [Tooltip("Brillo del resplandor de la base (multiplica el Shader Graph).")]
        [Min(0f)] public float GlowIntensity = 1f;

        [Header("Pool de emisores (una instancia del VFX por bengala; ficha: 4)")]
        public PoolSettings Pool = new PoolSettings(2, 4, OverflowPolicy.RecycleOldest, 80f);

        [Tooltip("Cuadros seguidos sin que avance el reloj del ámbito para pausar el VFX.")]
        [Min(1)] public int StillFramesToPause = 4;

        /// <summary>Color del humo de una bengala.</summary>
        public Color ColorFor(SignalColor color)
        {
            int index = (int)color;
            return Colors != null && index >= 0 && index < Colors.Length ? Colors[index] : DefaultColors()[0];
        }

        public static Color[] DefaultColors()
        {
            return new[]
            {
                new Color(0.88f, 0.12f, 0.1f, 0.9f),    // Red
                new Color(0.16f, 0.72f, 0.22f, 0.9f),   // Green
                new Color(0.95f, 0.8f, 0.14f, 0.9f),    // Yellow
                new Color(0.55f, 0.2f, 0.85f, 0.9f),    // Violet
            };
        }

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            Colors = DefaultColors();
            SparkWhiteness = 0.55f;
            SmokeRate = 30f;
            Density = 1f;
            SparkRate = 60f;
            SmokeLifetimeMax = 7f;
            ActiveSmokeAge = 0.2f;
            Buoyancy = 1.6f;
            WindSpeedMax = 4f;
            TopHeight = 9f;
            LightIntensity = 3f;
            LightRange = 3f;
            FlickerAmount = 0.35f;
            FlickerHz = 9f;
            GlowIntensity = 1f;
            Pool = new PoolSettings(2, 4, OverflowPolicy.RecycleOldest, 80f);
            StillFramesToPause = 4;
        }
    }
}
