// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Una palabra de nombre de prefab (en minúsculas, sin tildes) y la superficie que indica.</summary>
    public readonly struct SurfaceRule
    {
        public readonly string Token;
        public readonly SurfaceKind Kind;
        public readonly SurfaceRuleTier Tier;

        public SurfaceRule(string token, SurfaceKind kind, SurfaceRuleTier tier)
        {
            Token = token;
            Kind = kind;
            Tier = tier;
        }
    }
}
