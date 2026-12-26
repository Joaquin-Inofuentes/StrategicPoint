// VFXFinal · A1 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de SH-OP-02 (Terreno de bosque).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-OP-02 Terreno de bosque", fileName = "ShOp02_TerrenoBosqueViewConfig")]
    public sealed class ShOp02_TerrenoBosqueViewConfig : ScriptableObject
    {
        [Tooltip("Segundos que tardan humedad, lluvia y ceniza mostradas en llegar al valor del cue.")]
        [Min(0.01f)]
        public float BlendSeconds = 1f;

        /// <summary>Mezcla efectiva (nunca 0).</summary>
        public float EffectiveBlendSeconds => Mathf.Max(0.01f, BlendSeconds);
    }
}
