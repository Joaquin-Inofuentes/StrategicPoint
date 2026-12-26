// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Atmósfera del nivel: niebla y polvo (PP-02).</summary>
    public readonly struct AtmosphereCue : ICue
    {
        /// <summary>Tema del nivel.</summary>
        public readonly LevelTheme Theme;

        /// <summary>Densidad de la niebla (0..1).</summary>
        public readonly float Density01;

        /// <summary>Polvo en suspensión (0..1).</summary>
        public readonly float Dust01;

        /// <summary>Tiempo de mezcla hacia estos valores.</summary>
        public readonly float BlendSeconds;

        public AtmosphereCue(LevelTheme theme, float density01, float dust01, float blendSeconds)
        {
            Theme = theme;
            Density01 = density01;
            Dust01 = dust01;
            BlendSeconds = blendSeconds;
        }
    }
}
