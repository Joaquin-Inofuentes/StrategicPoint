// VFXFinal · WP-15 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Componente que registra los puertos del ámbito (Fase 1: MockWorld de la estación; Fase 2: adaptadores legacy).
    /// Registrar siempre por interfaz: <c>registry.Register&lt;ISpatialQuery&gt;(this)</c>.
    /// </summary>
    public abstract class PortsProviderBehaviour : MonoBehaviour, IPortSource
    {
        public abstract void Register(IPortRegistry registry);
    }
}
