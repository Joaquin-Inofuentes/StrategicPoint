// VFXFinal · A2 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista propia de EC-04 (poses del maniquí en la muerte del soldado). Las poses y los tiempos de la
    /// caída están en <see cref="Ec04_SoldierPoseSet"/>; las cuentas, en <see cref="Ec04_PoseMath"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/EC-04 Muerte de soldado", fileName = "Ec04_MuerteSoldadoViewConfig")]
    public sealed class Ec04_MuerteSoldadoViewConfig : ScriptableObject
    {
        [Tooltip("Poses (golpe, caído) y tiempos de la caída.")]
        public Ec04_SoldierPoseSet Poses = Ec04_SoldierPoseSet.CreateDefault();

        [Tooltip("Segundos en que el uniforme se quema (Quemado 0 -> 1) si la muerte es por fuego.")]
        [Min(0.01f)]
        public float BurnSeconds = 1.5f;
    }
}
