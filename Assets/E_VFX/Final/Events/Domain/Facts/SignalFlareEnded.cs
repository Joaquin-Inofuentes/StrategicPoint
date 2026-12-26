// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Terminó una bengala de humo de señal.</summary>
    public readonly struct SignalFlareEnded : IDomainEvent
    {
        /// <summary>Identificador de la bengala.</summary>
        public readonly int FlareId;

        public SignalFlareEnded(int flareId)
        {
            FlareId = flareId;
        }
    }
}
