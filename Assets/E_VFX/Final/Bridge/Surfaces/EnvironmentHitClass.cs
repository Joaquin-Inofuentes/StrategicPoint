// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Clase de impacto contra el mundo, en términos nuestros. El adaptador la traduce de
    /// <c>SP.Core.EnvironmentHitKind</c> (Vehicle, Obstacle, Ground); el puente no ve los tipos del juego.
    /// </summary>
    public enum EnvironmentHitClass
    {
        Unknown = 0,

        /// <summary>Suelo, o "suelo" que en realidad es el eco de una explosión (ver EnvironmentHitCorrelator).</summary>
        Ground = 1,

        /// <summary>Algo con ObstacleMarker (cobertura destructible).</summary>
        Obstacle = 2,

        /// <summary>Un vehículo.</summary>
        Vehicle = 3,
    }
}
