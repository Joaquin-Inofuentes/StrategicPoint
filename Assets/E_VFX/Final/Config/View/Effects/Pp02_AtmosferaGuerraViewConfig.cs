// VFXFinal · A5 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de <c>Pp02_AtmosferaGuerraView</c> (PP-02 · Humo, polvo y niebla de guerra). Los nombres de los globals
    /// tienen que coincidir con los del grafo <c>Shaders/PP-02_AtmosferaGuerra.shadergraph</c>. Las densidades base por
    /// tema las decide el controller (sus ajustes van en el instalador).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/PP-02 Atmósfera de guerra", fileName = "Pp02_AtmosferaGuerraViewConfig")]
    public sealed class Pp02_AtmosferaGuerraViewConfig : ScriptableObject
    {
        [Header("Globals del shader (por cámara)")]
        [Tooltip("Tema mezclado: 0 bosque, 1 ciudad.")]
        public string ThemeGlobal = "_VFX_AtmosTema";

        [Tooltip("Densidad de la niebla (0..1); 0 = sin niebla.")]
        public string DensityGlobal = "_VFX_AtmosDensidad";

        [Tooltip("Polvo de explosión en suspensión (0..1).")]
        public string DustGlobal = "_VFX_AtmosPolvo";

        [Tooltip("Viento para el humo: xy = dirección XZ de mundo por la fuerza.")]
        public string WindGlobal = "_VFX_AtmosViento";

        [Header("Tiempos")]
        [Tooltip("Constante de tiempo (s) del decaimiento exponencial del polvo: en 3 veces este valor queda el 5 %.")]
        [Min(0.01f)]
        public float DustDecaySeconds = 6f;

        [Tooltip("Constante de tiempo (s) con la que el viento del humo sigue al WindCue.")]
        [Min(0.01f)]
        public float WindSmoothSeconds = 1f;

        [Tooltip("Mezcla mínima (s) que se acepta de un cue (0 = salto inmediato).")]
        [Min(0f)]
        public float MinBlendSeconds = 0.05f;

        [Tooltip("El primer AtmosphereCue del ámbito se aplica de inmediato (la atmósfera es el ambiente, no un evento).")]
        public bool SnapFirstCue = true;

        [Header("Límites")]
        [Tooltip("Por debajo de este valor densidad y polvo se consideran apagados (la vista deja de cargar los globals).")]
        [Range(0f, 0.05f)]
        public float Epsilon = 0.001f;
    }
}
