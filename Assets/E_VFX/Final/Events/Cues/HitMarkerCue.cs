// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Marcador de impacto: halo exterior alrededor del marcador nativo del juego (LG-01).</summary>
    public readonly struct HitMarkerCue : ICue
    {
        /// <summary>Cuerpo o cabeza (cambia el color).</summary>
        public readonly HitZone Zone;

        /// <summary>true si el golpe mató (rojo y más grande).</summary>
        public readonly bool Lethal;

        /// <summary>Tamaño relativo, según el daño (0..1).</summary>
        public readonly float Strength01;

        public HitMarkerCue(HitZone zone, bool lethal, float strength01)
        {
            Zone = zone;
            Lethal = lethal;
            Strength01 = strength01;
        }
    }
}
