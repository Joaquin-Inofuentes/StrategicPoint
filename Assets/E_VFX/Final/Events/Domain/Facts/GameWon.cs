// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Se ganó el juego (la Operación entró en Victoria). Lo publica ObjectiveMirrorModel. Hecho del contrato v2-SP:
    /// un solo dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct GameWon : IDomainEvent
    {
        /// <summary>Puntaje total (0 sin puntaje instalado).</summary>
        public readonly int TotalScore;

        /// <summary>Duración de la partida, en segundos.</summary>
        public readonly float Seconds;

        /// <summary>Dónde festejar (la extracción, de ObjetivoDelAnillo).</summary>
        public readonly Vector3 Position;

        /// <summary>false si el juego no dio un punto.</summary>
        public readonly bool HasPosition;

        public GameWon(int totalScore, float seconds, Vector3 position, bool hasPosition)
        {
            TotalScore = totalScore;
            Seconds = seconds;
            Position = position;
            HasPosition = hasPosition;
        }
    }
}
