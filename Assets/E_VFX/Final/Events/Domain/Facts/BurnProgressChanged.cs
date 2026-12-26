// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Progreso de la combustión de un nodo (se publica con cambios de 0,02 o más).</summary>
    public readonly struct BurnProgressChanged : IDomainEvent
    {
        /// <summary>Nodo.</summary>
        public readonly EntityId Id;

        /// <summary>Cuánto se quemó (0..1).</summary>
        public readonly float Burn01;

        /// <summary>Calor actual (0..1).</summary>
        public readonly float Heat01;

        public BurnProgressChanged(EntityId id, float burn01, float heat01)
        {
            Id = id;
            Burn01 = burn01;
            Heat01 = heat01;
        }
    }
}
