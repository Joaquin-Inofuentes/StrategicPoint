// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista del destello de tiro a la cabeza (LG-02, efecto 31): cantidad y velocidad de las chispas,
    /// apertura del cono, vida, colores, tamaños de la estrella y del anillo, y el pool de emisores (cada destello es una
    /// instancia del VFX en el punto del impacto; hasta 8 a la vez, todas creadas de antemano).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-02 Destello de tiro a la cabeza", fileName = "Lg02_DestelloCabezaViewConfig")]
    public sealed class Lg02_DestelloCabezaViewConfig : ScriptableObject
    {
        [Header("Chispas")]
        [Tooltip("Chispas por destello (el grafo tiene lugar para 48).")]
        [Range(0, 48)] public int SparkCount = 30;

        [Tooltip("Velocidad mínima de salida (m/s).")]
        [Min(0f)] public float SpeedMin = 2.2f;

        [Tooltip("Velocidad máxima de salida (m/s).")]
        [Min(0f)] public float SpeedMax = 5.5f;

        [Tooltip("Apertura total del cono de chispas (grados). 0 = todas en la misma dirección.")]
        [Range(0f, 180f)] public float ConeDegrees = 70f;

        [Tooltip("Cuánto se inclina hacia arriba la dirección de salida (0 = contra el disparo, 1 = hacia arriba).")]
        [Range(0f, 1f)] public float UpBias = 0.35f;

        [Tooltip("Vida máxima de una chispa (s); debe coincidir con el tope del grafo (0,6 s).")]
        [Range(0.1f, 0.6f)] public float SparkLifetimeMax = 0.6f;

        [Tooltip("Gravedad (m/s², hacia abajo).")]
        [Min(0f)] public float Gravity = 9.81f;

        [Header("Estrella y anillo")]
        [Tooltip("Duración de la estrella de cuatro puntas (s).")]
        [Range(0.05f, 0.25f)] public float StarSeconds = 0.12f;

        [Tooltip("Duración del anillo que se abre (s).")]
        [Range(0.1f, 0.6f)] public float RingSeconds = 0.3f;

        [Tooltip("Tamaño de la estrella (m).")]
        [Min(0.01f)] public float StarSize = 0.45f;

        [Tooltip("Tamaño final del anillo (m).")]
        [Min(0.01f)] public float RingSize = 0.7f;

        [Tooltip("Escala general del destello (multiplica tamaños de chispa, estrella y anillo).")]
        [Range(0.25f, 3f)] public float Scale = 1f;

        [Header("Colores (HDR: salidas aditivas)")]
        [ColorUsage(true, true)] public Color SparkColor = new Color(3.2f, 1.9f, 0.35f, 1f);
        [ColorUsage(true, true)] public Color StarColor = new Color(4f, 2.8f, 0.9f, 1f);
        [ColorUsage(true, true)] public Color RingColor = new Color(2.2f, 1.4f, 0.3f, 1f);

        [Header("Pool de emisores (una instancia del VFX por destello)")]
        public PoolSettings Pool = new PoolSettings(8, 8, OverflowPolicy.RecycleOldest, 2f);

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            SparkCount = 30;
            SpeedMin = 2.2f;
            SpeedMax = 5.5f;
            ConeDegrees = 70f;
            UpBias = 0.35f;
            SparkLifetimeMax = 0.6f;
            Gravity = 9.81f;
            StarSeconds = 0.12f;
            RingSeconds = 0.3f;
            StarSize = 0.45f;
            RingSize = 0.7f;
            Scale = 1f;
            SparkColor = new Color(3.2f, 1.9f, 0.35f, 1f);
            StarColor = new Color(4f, 2.8f, 0.9f, 1f);
            RingColor = new Color(2.2f, 1.4f, 0.3f, 1f);
            Pool = new PoolSettings(8, 8, OverflowPolicy.RecycleOldest, 2f);
        }
    }
}
