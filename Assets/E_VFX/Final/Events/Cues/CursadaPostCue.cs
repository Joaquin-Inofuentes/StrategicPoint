// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Encendido de una pasada de los efectos de cursada en el renderer del juego (U-03, WP-28).</summary>
    public readonly struct CursadaPostCue : ICue
    {
        /// <summary>Qué pasada.</summary>
        public readonly CursadaPass Pass;

        /// <summary>Encendida.</summary>
        public readonly bool On;

        /// <summary>Cantidad (0..1).</summary>
        public readonly float Amount01;

        public CursadaPostCue(CursadaPass pass, bool on, float amount01)
        {
            Pass = pass;
            On = on;
            Amount01 = amount01;
        }
    }
}
