// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Progreso del loop de la estación. Sólo showcase: mueve la barra de la ficha.</summary>
    public readonly struct StationProgressCue : ICue
    {
        /// <summary>Progreso del loop (0..1).</summary>
        public readonly float Loop01;

        /// <summary>Duración del loop.</summary>
        public readonly float LoopSeconds;

        public StationProgressCue(float loop01, float loopSeconds)
        {
            Loop01 = loop01;
            LoopSeconds = loopSeconds;
        }
    }
}
