// VFXFinal · A5 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de <c>Pp01_ShockExplosionView</c> (PP-01 · Shock de explosión). Los nombres de los globals tienen que
    /// coincidir con los del grafo <c>Shaders/PP-01_ShockExplosion.shadergraph</c>. La distancia máxima, la fuerza mínima
    /// y la duración por fuerza las decide el controller (sus ajustes van en el instalador).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/PP-01 Shock de explosión", fileName = "Pp01_ShockExplosionViewConfig")]
    public sealed class Pp01_ShockExplosionViewConfig : ScriptableObject
    {
        [Header("Globals del shader (por cámara)")]
        [Tooltip("Centro de la onda: punto de mundo que CameraShaderGlobals convierte (xy viewport, z delante, w distancia).")]
        public string CenterGlobal = "_VFX_ShockCenter";

        [Tooltip("Progreso de la onda (0..1).")]
        public string ProgressGlobal = "_VFX_ShockProgress";

        [Tooltip("Fuerza del shock (0..1); 0 = sin efecto.")]
        public string StrengthGlobal = "_VFX_ShockStrength";

        [Header("Reemplazo")]
        [Tooltip("Exponente de la fuerza restante de un shock en curso (2 = la misma caída que la atenuación del grafo).")]
        [Min(0.1f)]
        public float RemainingExponent = 2f;

        [Tooltip("Duración mínima (s) que se acepta de un cue (protege de duraciones 0).")]
        [Min(0.01f)]
        public float MinDurationSeconds = 0.05f;
    }
}
