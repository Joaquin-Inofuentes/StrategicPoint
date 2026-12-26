// VFXFinal · A1 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de SH-OP-03 (Quemado y carbonización).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-OP-03 Carbonización", fileName = "ShOp03_CarbonizacionViewConfig")]
    public sealed class ShOp03_CarbonizacionViewConfig : ScriptableObject
    {
        [Tooltip("Segundos que tardan el quemado y el calor mostrados en llegar al valor del cue (suaviza los saltos de 0,02 del modelo).")]
        [Min(0.01f)]
        public float SmoothSeconds = 0.15f;

        /// <summary>Suavizado efectivo (nunca 0).</summary>
        public float EffectiveSmoothSeconds => Mathf.Max(0.01f, SmoothSeconds);
    }
}
