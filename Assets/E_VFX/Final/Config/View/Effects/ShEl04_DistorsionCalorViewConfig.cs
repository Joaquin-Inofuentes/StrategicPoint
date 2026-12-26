// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de SH-EL-04 (distorsión de calor) y de cada cuadro del pool.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-EL-04 Distorsión de calor", fileName = "ShEl04_DistorsionCalorViewConfig")]
    public sealed class ShEl04_DistorsionCalorViewConfig : ScriptableObject
    {
        [Header("Pool de cuadros")]
        [Tooltip("Cuadros creados al iniciar el ámbito.")]
        [Min(0)]
        public int PoolPrewarm = 2;

        [Tooltip("Tope de cuadros (ficha: 8). Lleno, se recicla el más viejo.")]
        [Min(1)]
        public int PoolMax = 8;

        [Header("Cuadro")]
        [Tooltip("Segundos de fundido al aparecer y al apagarse.")]
        [Min(0.01f)]
        public float FadeSeconds = 0.5f;

        [Tooltip("Altura (m) del centro del cuadro sobre la fuente de calor.")]
        public float HeightOffset = 1.2f;

        [Tooltip("Ancho del cuadro por metro de radio de la fuente.")]
        [Min(0.1f)]
        public float WidthPerRadius = 2f;

        [Tooltip("Alto del cuadro por metro de radio de la fuente.")]
        [Min(0.1f)]
        public float HeightPerRadius = 2.2f;

        [Tooltip("Lado mínimo (m) del cuadro.")]
        [Min(0.05f)]
        public float MinSize = 0.6f;

        [Tooltip("Lado máximo (m) del cuadro (INT-3: en EC-01 el radio de la explosión daba un cuadro enorme que barría el cielo).")]
        [Min(0.1f)]
        public float MaxSize = 3.6f;

        [Tooltip("Constante de tiempo (s) con la que la fuerza dibujada sigue a la pedida.")]
        [Min(0.01f)]
        public float StrengthSmoothSeconds = 0.2f;

        [Tooltip("Cambio mínimo de la intensidad para volver a escribir el cuadro.")]
        [Min(0f)]
        public float MinWriteStep = 0.002f;

        /// <summary>Ajustes del pool.</summary>
        public PoolSettings Pool => new PoolSettings(PoolPrewarm, PoolMax, OverflowPolicy.RecycleOldest, 0f);
    }
}
