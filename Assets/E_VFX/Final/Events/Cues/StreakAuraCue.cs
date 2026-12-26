// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Aura de racha en los bordes de la pantalla (LG-04). Level = 0 la apaga.</summary>
    public readonly struct StreakAuraCue : ICue
    {
        /// <summary>Bajas seguidas.</summary>
        public readonly int Level;

        /// <summary>Nivel normalizado (0..1).</summary>
        public readonly float Level01;

        /// <summary>Latido de la baja nueva (1 al publicar).</summary>
        public readonly float Pulse01;

        /// <summary>Furia del juego activa.</summary>
        public readonly bool Fury;

        public StreakAuraCue(int level, float level01, float pulse01, bool fury)
        {
            Level = level;
            Level01 = level01;
            Pulse01 = pulse01;
            Fury = fury;
        }
    }
}
