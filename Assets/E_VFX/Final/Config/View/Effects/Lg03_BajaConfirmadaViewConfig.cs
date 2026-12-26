// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de la baja confirmada (LG-03, efecto 32): tiempos y tamaños del anillo y del puntaje, colores
    /// (rojo = baja, dorado = cabeza; plan2 anexo D, 2), cómo se busca el suelo y el pool de instancias. Todo número que
    /// usa la vista sale de acá; la forma fina del anillo (ondas, ruido) son propiedades del material.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-03 Baja confirmada", fileName = "Lg03_BajaConfirmadaViewConfig")]
    public sealed class Lg03_BajaConfirmadaViewConfig : ScriptableObject
    {
        [Header("Anillo en el suelo")]
        [Tooltip("Segundos que tarda el anillo en abrirse y deshacerse (_Avance de 0 a 1).")]
        [Min(0.1f)] public float RingSeconds = 0.9f;

        [Tooltip("Radio exterior del anillo al empezar (m). El shader lo usa como _RadioInicial.")]
        [Min(0.05f)] public float RingStartRadius = 0.35f;

        [Tooltip("Radio exterior del anillo al terminar (m). El shader lo usa como _RadioFinal.")]
        [Min(0.1f)] public float RingEndRadius = 1.6f;

        [Tooltip("Color del anillo (HDR: más de 1 brilla con el bloom).")]
        [ColorUsage(true, true)] public Color RingColor = new Color(2.2f, 0.12f, 0.08f, 1f);

        [Tooltip("Color del anillo cuando la baja fue con tiro a la cabeza.")]
        [ColorUsage(true, true)] public Color HeadshotRingColor = new Color(2.4f, 1.4f, 0.25f, 1f);

        [Header("Puntaje flotante")]
        [Tooltip("Segundos que vive el puntaje (sube y se desvanece).")]
        [Min(0.1f)] public float ScoreSeconds = 1.2f;

        [Tooltip("Cuánto sube el puntaje en toda su vida (m). Es _Altura del shader al final.")]
        [Min(0f)] public float ScoreRiseMeters = 1.2f;

        [Tooltip("Altura del puntaje sobre el suelo al aparecer (m).")]
        [Min(0f)] public float ScoreBaseHeight = 1.1f;

        [Tooltip("Alto de los dígitos (m). El ancho sale de las cuatro celdas (signo + tres dígitos).")]
        [Min(0.05f)] public float ScoreGlyphHeight = 0.34f;

        [Tooltip("Color del puntaje (puntos).")]
        [ColorUsage(true, true)] public Color ScoreColor = new Color(2.0f, 0.18f, 0.12f, 1f);

        [Tooltip("Color del puntaje cuando muestra metros (no hay puntos).")]
        [ColorUsage(true, true)] public Color MetersColor = new Color(1.6f, 1.6f, 1.6f, 1f);

        [Tooltip("Color del puntaje con tiro a la cabeza (dorado).")]
        [ColorUsage(true, true)] public Color HeadshotScoreColor = new Color(2.4f, 1.5f, 0.3f, 1f);

        [Header("Suelo")]
        [Tooltip("Alinear el anillo con la pendiente del suelo (rayo hacia abajo). Sin esto queda horizontal a la altura del cue.")]
        public bool AlignToGround = true;

        [Tooltip("Desde cuánto más arriba del cue sale el rayo (m).")]
        [Min(0f)] public float GroundProbeUp = 0.6f;

        [Tooltip("Largo del rayo hacia abajo (m).")]
        [Min(0.1f)] public float GroundProbeDistance = 3f;

        [Tooltip("Capas que cuentan como suelo.")]
        public LayerMask GroundLayers = ~0;

        [Tooltip("Pendiente máxima que se acepta como suelo (grados); un golpe contra el cuerpo o una pared no cuenta.")]
        [Range(0f, 89f)] public float MaxSlopeDegrees = 55f;

        [Tooltip("Separación del anillo sobre el suelo (m), para que no pelee con el piso.")]
        [Min(0f)] public float GroundLift = 0.03f;

        [Header("Pool de instancias (una por baja)")]
        public PoolSettings Pool = new PoolSettings(2, 8, OverflowPolicy.RecycleOldest, 3f);

        /// <summary>Segundos totales de una instancia (lo que dura lo más largo).</summary>
        public float TotalSeconds => Mathf.Max(RingSeconds, ScoreSeconds);

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            RingSeconds = 0.9f;
            RingStartRadius = 0.35f;
            RingEndRadius = 1.6f;
            RingColor = new Color(2.2f, 0.12f, 0.08f, 1f);
            HeadshotRingColor = new Color(2.4f, 1.4f, 0.25f, 1f);
            ScoreSeconds = 1.2f;
            ScoreRiseMeters = 1.2f;
            ScoreBaseHeight = 1.1f;
            ScoreGlyphHeight = 0.34f;
            ScoreColor = new Color(2.0f, 0.18f, 0.12f, 1f);
            MetersColor = new Color(1.6f, 1.6f, 1.6f, 1f);
            HeadshotScoreColor = new Color(2.4f, 1.5f, 0.3f, 1f);
            AlignToGround = true;
            GroundProbeUp = 0.6f;
            GroundProbeDistance = 3f;
            GroundLayers = ~0;
            MaxSlopeDegrees = 55f;
            GroundLift = 0.03f;
            Pool = new PoolSettings(2, 8, OverflowPolicy.RecycleOldest, 3f);
        }
    }
}
