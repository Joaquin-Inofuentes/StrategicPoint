// VFXFinal · WP-13 · contrato v2-SP
using global::SP.Presentation;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>Un barril que se sigue en <see cref="SpFireWatch"/>: desde cuándo y si ya se anunció su encendido.</summary>
    public sealed class SpFireBarrel
    {
        public SpFireBarrel(ObstacleMarker marker, float since, bool visual = false)
        {
            Marker = marker;
            Since = since;
            Visual = visual;
        }

        /// <summary>true: barril sin explosivo que arde sólo a la vista (G4, PED-G3-14).</summary>
        public bool Visual { get; }

        public ObstacleMarker Marker { get; }

        /// <summary>Segundos del reloj del ámbito al primer golpe.</summary>
        public float Since { get; }

        /// <summary>true cuando la sonda ya publicó el encendido.</summary>
        public bool Announced { get; set; }
    }
}
