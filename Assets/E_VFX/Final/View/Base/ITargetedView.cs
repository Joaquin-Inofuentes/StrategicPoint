// VFXFinal · INT · contrato v1.2
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Vista dirigida a objetos concretos de la estación (un muro, un soldado, un vidrio). El builder de la rebanada, o
    /// el de un complejo que reutiliza el prefab de vista de un atómico, le agrega objetivos sin conocer su tipo
    /// concreto (<c>StationBuilder.AddTargets</c>). El objetivo es el GameObject de utilería con su
    /// <see cref="EntityLink"/> y sus renderers; la vista compara <c>cue.Target</c> con <c>EntityLink.Id</c>.
    /// Se llama sólo en editor (builders); lo agregado tiene que quedar serializado en la vista.
    /// </summary>
    public interface ITargetedView
    {
        /// <summary>Agrega un objetivo (agregar dos veces el mismo no lo duplica).</summary>
        void AddTarget(GameObject target);

        /// <summary>Quita todos los objetivos.</summary>
        void ClearTargets();
    }
}
