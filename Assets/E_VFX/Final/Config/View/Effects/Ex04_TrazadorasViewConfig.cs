// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de la vista de EX-04 (Ex04_TrazadorasView y sus TracerStreakView en pool). Todo número visual de la
    /// vista sale de acá.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Config/Efectos/EX-04 Trazadoras", fileName = "Ex04_TrazadorasViewConfig")]
    public sealed class Ex04_TrazadorasViewConfig : ScriptableObject
    {
        [Tooltip("Pool de trazos: precalentar 16, máximo 32, con el tope lleno se descarta la nueva.")]
        public PoolSettings Pool = new PoolSettings(16, 32, OverflowPolicy.DropNew, 4f);

        [Tooltip("Largo máximo del trazo (m): mientras vuela, largo = mínimo entre esto y lo recorrido.")]
        [Min(0.05f)]
        public float MaxLength = 6f;

        [Tooltip("Segundos en que la cola alcanza a la cabeza cuando el trazo llega al fin.")]
        [Min(0f)]
        public float TailRetractSeconds = 0.05f;

        [Tooltip("Escala del ancho de la malla M_Trazadora (6 cm de ancho a escala 1).")]
        [Min(0.01f)]
        public float WidthScale = 1.5f;

        [Tooltip("Trazos más cortos que esto (m) no se alquilan.")]
        [Min(0f)]
        public float MinVisibleLength = 0.05f;

        [Tooltip("Largo mínimo de la escala Z mientras el trazo existe (evita una escala 0 en el primer cuadro).")]
        [Min(0.0001f)]
        public float MinScaleLength = 0.01f;

        [Tooltip("Rango de la semilla del parpadeo por trazo (desfase del ruido en el shader).")]
        [Min(0f)]
        public float SeedRange = 100f;
    }
}
