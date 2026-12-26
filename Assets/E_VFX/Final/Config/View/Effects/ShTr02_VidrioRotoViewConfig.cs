// VFXFinal · A4 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista del vidrio roto (SH-TR-02). Todo número de la vista sale de acá.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-TR-02 Vidrio roto", fileName = "ShTr02_VidrioRotoViewConfig")]
    public sealed class ShTr02_VidrioRotoViewConfig : ScriptableObject
    {
        [Tooltip("Segundos en que la fractura llega a su valor nuevo después de cada cue.")]
        [Min(0.01f)]
        public float CrackSeconds = 0.15f;

        [Tooltip("Segundos que dura el estallido (Estallido de 0 a 1). Al terminar, la vista apaga el renderer del paño.")]
        [Min(0.05f)]
        public float ShatterSeconds = 0.8f;

        [Tooltip("Ancho del paño en espacio objeto (M_Vidrio_Esquirlas: 2 m, x de -1 a 1).")]
        [Min(0.01f)]
        public float PaneWidth = 2f;

        [Tooltip("Alto del paño en espacio objeto (M_Vidrio_Esquirlas: 1,5 m, y de -0,75 a 0,75).")]
        [Min(0.01f)]
        public float PaneHeight = 1.5f;

        [Tooltip("Punto de impacto (UV del paño) antes del primer golpe; el shader no lo usa mientras Fractura vale 0.")]
        public Vector2 NeutralImpactUv = new Vector2(0.5f, 0.5f);
    }
}
