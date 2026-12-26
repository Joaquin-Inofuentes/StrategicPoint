// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Final de victoria alrededor de la extracción (LG-10); respeta la toma final del juego.</summary>
    public readonly struct VictoryFinaleCue : ICue
    {
        /// <summary>Dónde (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Puntaje total (0 sin puntaje instalado).</summary>
        public readonly int Score;

        public VictoryFinaleCue(Vector3 position, int score)
        {
            Position = position;
            Score = score;
        }
    }
}
