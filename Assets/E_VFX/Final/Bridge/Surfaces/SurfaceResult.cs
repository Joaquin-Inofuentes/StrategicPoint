// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Superficie resuelta, con el motivo (para pruebas y diagnóstico).</summary>
    public readonly struct SurfaceResult
    {
        public readonly SurfaceKind Kind;
        public readonly SurfaceSource Source;

        /// <summary>Nivel de la palabra que decidió (sólo vale si <see cref="Source"/> es Rule).</summary>
        public readonly SurfaceRuleTier Tier;

        /// <summary>Palabra que decidió (null si no fue una regla).</summary>
        public readonly string MatchedToken;

        public SurfaceResult(SurfaceKind kind, SurfaceSource source, SurfaceRuleTier tier, string matchedToken)
        {
            Kind = kind;
            Source = source;
            Tier = tier;
            MatchedToken = matchedToken;
        }

        /// <summary>true si salió de una regla de la tabla.</summary>
        public bool IsRule => Source == SurfaceSource.Rule;
    }
}
