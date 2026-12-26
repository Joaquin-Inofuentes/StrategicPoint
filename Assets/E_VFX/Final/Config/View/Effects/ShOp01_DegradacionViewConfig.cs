// VFXFinal · A1 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de SH-OP-01 (Degradación de destruibles).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-OP-01 Degradación", fileName = "ShOp01_DegradacionViewConfig")]
    public sealed class ShOp01_DegradacionViewConfig : ScriptableObject
    {
        /// <summary>Lugares de impacto que tiene el shader (_Impacto0.._Impacto3).</summary>
        public const int ShaderImpactSlots = 4;

        [Tooltip("Segundos que tarda la integridad y el quemado mostrados en llegar al valor del cue; también lo que tarda en abrirse una marca nueva.")]
        [Min(0.01f)]
        public float SmoothSeconds = 0.25f;

        [Tooltip("Cuántas marcas de impacto recuerda (anillo: la más vieja se pisa). Máximo 4, los lugares del shader.")]
        [Range(1, ShaderImpactSlots)]
        public int MaxImpacts = ShaderImpactSlots;

        [Tooltip("Radio mínimo (m) de una marca: una marca más chica se agranda hasta este valor para que se lea a 7 m.")]
        [Min(0f)]
        public float ImpactRadius = 0.45f;

        /// <summary>Marcas efectivas (1..4).</summary>
        public int EffectiveMaxImpacts => Mathf.Clamp(MaxImpacts, 1, ShaderImpactSlots);

        /// <summary>Suavizado efectivo (nunca 0).</summary>
        public float EffectiveSmoothSeconds => Mathf.Max(0.01f, SmoothSeconds);
    }
}
