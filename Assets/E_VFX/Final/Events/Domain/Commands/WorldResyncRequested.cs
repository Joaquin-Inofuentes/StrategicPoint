// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// El mundo del juego cambió de golpe (partida restaurada, salto de fase, sector cargado): los espejos olvidan lo
    /// que llevaban y esperan los próximos datos, sin festejar nada. Comando del contrato v2-SP: lo publica sólo el
    /// puente (SpSaveAdapter, arranque).
    /// </summary>
    public readonly struct WorldResyncRequested : IDomainCommand
    {
        /// <summary>Por qué.</summary>
        public readonly ResyncReason Reason;

        public WorldResyncRequested(ResyncReason reason)
        {
            Reason = reason;
        }
    }
}
