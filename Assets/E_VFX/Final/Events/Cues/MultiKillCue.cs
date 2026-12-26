// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Cartel y estallido de multibaja (LG-05).</summary>
    public readonly struct MultiKillCue : ICue
    {
        /// <summary>Bajas (2 = doble, 3 o más = triple).</summary>
        public readonly int Count;

        public MultiKillCue(int count)
        {
            Count = count;
        }
    }
}
