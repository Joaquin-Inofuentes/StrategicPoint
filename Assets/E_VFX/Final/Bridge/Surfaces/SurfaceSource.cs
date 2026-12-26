// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>De dónde salió la superficie que devolvió SurfaceClassifier (de menos a más confiable).</summary>
    public enum SurfaceSource
    {
        /// <summary>No hubo ningún dato: valor por defecto.</summary>
        Default = 0,

        /// <summary>Suelo sin nombre reconocible: se usa el tramo del nivel.</summary>
        Theme = 1,

        /// <summary>Sólo la clase del impacto (un vehículo es metal).</summary>
        HitClass = 2,

        /// <summary>El ObstacleMarker del objeto (barril explosivo, o cobertura sin nombre reconocible).</summary>
        Marker = 3,

        /// <summary>Una regla de la tabla por nombre de prefab, de raíz o del collider.</summary>
        Rule = 4,
    }
}
