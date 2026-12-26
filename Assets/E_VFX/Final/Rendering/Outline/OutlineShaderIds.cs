// VFXFinal · WP-17 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Identificadores de los globals <c>_VFX_Outline*</c> que fija <see cref="SilhouetteOutlineFeature"/> por cámara,
    /// con <c>CommandBuffer.SetGlobal*</c>, antes de dibujar. Los cuatro Shader Graph del outline los declaran como
    /// propiedades NO expuestas con esta misma referencia (así Unity las toma como globals). Semántica en
    /// <c>Docs/OUTLINE.md</c>.
    /// </summary>
    public static class OutlineShaderIds
    {
        public const string MaskName = "_VFX_OutlineMask";
        public const string TexelName = "_VFX_OutlineTexel";
        public const string ColorName = "_VFX_OutlineColor";
        public const string IndexName = "_VFX_OutlineIndex";
        public const string FadeName = "_VFX_OutlineFade";
        public const string FillName = "_VFX_OutlineFill";
        public const string PulseName = "_VFX_OutlinePulse";
        public const string PaletteColorPrefix = "_VFX_OutlineColor";

        /// <summary>Textura de máscara (RGBA8): R = fundido por distancia, G = 0, B = índice / 8, A = 1 (cobertura).</summary>
        public static readonly int Mask = Shader.PropertyToID(MaskName);

        /// <summary>xy = radio del halo en UV (x horizontal, y vertical); zw = borde suave en UV.</summary>
        public static readonly int Texel = Shader.PropertyToID(TexelName);

        /// <summary>Color de la categoría que se está dibujando en la pasada de relleno (P2).</summary>
        public static readonly int Color = Shader.PropertyToID(ColorName);

        /// <summary>Float: índice de la categoría (1..6) que se está dibujando en la pasada de máscara (P3).</summary>
        public static readonly int Index = Shader.PropertyToID(IndexName);

        /// <summary>x = metros de inicio del fundido, y = metros de fin del fundido.</summary>
        public static readonly int Fade = Shader.PropertyToID(FadeName);

        /// <summary>x = alfa del relleno de lo oculto, y = alfa del velo de lo visible.</summary>
        public static readonly int Fill = Shader.PropertyToID(FillName);

        /// <summary>Float: multiplicador del pulso ya evaluado para este cuadro (1 = sin pulso).</summary>
        public static readonly int Pulse = Shader.PropertyToID(PulseName);

        public static readonly int Color1 = Shader.PropertyToID(PaletteColorPrefix + "1");
        public static readonly int Color2 = Shader.PropertyToID(PaletteColorPrefix + "2");
        public static readonly int Color3 = Shader.PropertyToID(PaletteColorPrefix + "3");
        public static readonly int Color4 = Shader.PropertyToID(PaletteColorPrefix + "4");
        public static readonly int Color5 = Shader.PropertyToID(PaletteColorPrefix + "5");
        public static readonly int Color6 = Shader.PropertyToID(PaletteColorPrefix + "6");

        /// <summary>Id del color de paleta de la categoría (1..6); -1 si el índice está fuera de rango.</summary>
        public static int PaletteColorOf(int categoryIndex)
        {
            switch (categoryIndex)
            {
                case 1: return Color1;
                case 2: return Color2;
                case 3: return Color3;
                case 4: return Color4;
                case 5: return Color5;
                case 6: return Color6;
                default: return -1;
            }
        }
    }
}
