// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Valores de respaldo del clasificador y tamaño de su caché de nombres.</summary>
    public readonly struct SurfaceClassifierSettings
    {
        /// <summary>Sin ningún dato.</summary>
        public readonly SurfaceKind DefaultKind;

        /// <summary>Suelo sin nombre reconocible en el Bosque (Cuarteles: <c>M_Op_Suelo_*</c>, tierra).</summary>
        public readonly SurfaceKind ForestGround;

        /// <summary>Suelo sin nombre en la Ruta (arena del desierto).</summary>
        public readonly SurfaceKind RoadGround;

        /// <summary>Suelo sin nombre en la Ciudad (veredas y calles).</summary>
        public readonly SurfaceKind CityGround;

        /// <summary>Cobertura con ObstacleMarker y sin nombre reconocible.</summary>
        public readonly SurfaceKind CoverFallback;

        /// <summary>Nombres distintos que se recuerdan; al llenarse se vacía la caché.</summary>
        public readonly int CacheCapacity;

        public SurfaceClassifierSettings(
            SurfaceKind defaultKind, SurfaceKind forestGround, SurfaceKind roadGround, SurfaceKind cityGround,
            SurfaceKind coverFallback, int cacheCapacity)
        {
            DefaultKind = defaultKind;
            ForestGround = forestGround;
            RoadGround = roadGround;
            CityGround = cityGround;
            CoverFallback = coverFallback;
            CacheCapacity = cacheCapacity;
        }

        /// <summary>Los valores de StrategicPoint.</summary>
        public static SurfaceClassifierSettings Standard()
        {
            return new SurfaceClassifierSettings(
                SurfaceKind.Dirt, SurfaceKind.Dirt, SurfaceKind.Dirt, SurfaceKind.Concrete, SurfaceKind.Concrete, 2048);
        }
    }
}
