// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Puntaje para mostrar (no afecta al juego). Lo publica ScoreModel (P1). Hecho del contrato v2-SP: un solo dueño
    /// por ámbito (regla I-10).
    /// </summary>
    public readonly struct ScoreChanged : IDomainEvent
    {
        /// <summary>Soldado del jugador.</summary>
        public readonly EntityId Player;

        /// <summary>Puntaje total.</summary>
        public readonly int Total;

        /// <summary>Lo que sumó este cambio.</summary>
        public readonly int Delta;

        public ScoreChanged(EntityId player, int total, int delta)
        {
            Player = player;
            Total = total;
            Delta = delta;
        }
    }
}
