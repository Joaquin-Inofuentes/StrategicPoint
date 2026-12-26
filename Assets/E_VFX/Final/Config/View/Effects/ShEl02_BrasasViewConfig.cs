// VFXFinal · A1 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de SH-EL-02 (Brasas y escombros calientes).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-EL-02 Brasas", fileName = "ShEl02_BrasasViewConfig")]
    public sealed class ShEl02_BrasasViewConfig : ScriptableObject
    {
        [Tooltip("Potencia de la curva de enfriado: calor = inicial x (1 - t / duración) ^ potencia. Más de 1 enfría rápido al principio y deja una cola tibia larga.")]
        [Min(0.1f)]
        public float CoolCurvePower = 1.6f;

        [Tooltip("Cambio mínimo de calor (0..1) para volver a escribir _Calor en los renderers.")]
        [Min(0f)]
        public float MinStepToWrite = 0.005f;

        /// <summary>Potencia efectiva (nunca menor a 0,1).</summary>
        public float EffectiveCoolCurvePower => Mathf.Max(0.1f, CoolCurvePower);

        /// <summary>Paso efectivo (nunca negativo).</summary>
        public float EffectiveMinStepToWrite => Mathf.Max(0f, MinStepToWrite);
    }
}
