// VFXFinal · WP-17 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Estilo del outline para un cuadro y una cámara. Lo llena <c>OutlineRigView</c> (desde <c>OutlineStyleConfig</c>)
    /// y lo entrega con <see cref="OutlineCameraSettings.Report"/>; la feature lo convierte en globals <c>_VFX_Outline*</c>.
    /// </summary>
    [System.Serializable]
    public struct OutlineFrameData
    {
        public float ThicknessPx, EdgeSoftnessPx, HiddenFillAlpha, VisibleFillAlpha;
        public float Pulse;                    // ya evaluado por la vista para este cuadro
        public float FadeStartMeters, FadeEndMeters;
        public int MaskMaxHeight;
        public Color Category1, Category2, Category3, Category4, Category5, Category6;

        /// <summary>Alto de referencia de <see cref="ThicknessPx"/> y <see cref="EdgeSoftnessPx"/> (píxeles a 1080p).</summary>
        public const float ReferenceHeightPx = 1080f;

        public const float DefaultThicknessPx = 3f;
        public const float DefaultEdgeSoftnessPx = 1f;
        public const float DefaultHiddenFillAlpha = 0.28f;
        public const float DefaultVisibleFillAlpha = 0.06f;
        public const float DefaultFadeStartMeters = 35f;
        public const float DefaultFadeEndMeters = 60f;
        public const int DefaultMaskMaxHeight = 1080;
        public const int MinMaskHeight = 64;
        public const int MaxMaskHeight = 4320;

        /// <summary>Valores iniciales del plan (9.4) con la paleta de la tabla 9.2 y pulso neutro (1).</summary>
        public static OutlineFrameData CreateDefault()
        {
            return new OutlineFrameData
            {
                ThicknessPx = DefaultThicknessPx,
                EdgeSoftnessPx = DefaultEdgeSoftnessPx,
                HiddenFillAlpha = DefaultHiddenFillAlpha,
                VisibleFillAlpha = DefaultVisibleFillAlpha,
                Pulse = 1f,
                FadeStartMeters = DefaultFadeStartMeters,
                FadeEndMeters = DefaultFadeEndMeters,
                MaskMaxHeight = DefaultMaskMaxHeight,
                Category1 = DefaultCategoryColor(1),
                Category2 = DefaultCategoryColor(2),
                Category3 = DefaultCategoryColor(3),
                Category4 = DefaultCategoryColor(4),
                Category5 = DefaultCategoryColor(5),
                Category6 = DefaultCategoryColor(6),
            };
        }

        /// <summary>Color de la tabla 9.2 (sRGB) para la categoría 1..6; transparente fuera de rango.</summary>
        public static Color DefaultCategoryColor(int categoryIndex)
        {
            switch (categoryIndex)
            {
                case 1: return new Color32(0x4C, 0xFF, 0x6A, 0xFF);   // Aliado
                case 2: return new Color32(0x3D, 0x7B, 0xFF, 0xFF);   // Ítem
                case 3: return new Color32(0x35, 0xC8, 0xFF, 0xFF);   // Arma
                case 4: return new Color32(0xFF, 0xC8, 0x3D, 0xFF);   // Objetivo
                case 5: return new Color32(0xFF, 0x3B, 0x30, 0xFF);   // Enemigo
                case 6: return new Color32(0xFF, 0x8A, 0x1F, 0xFF);   // Enemigo especial
                default: return new Color(0f, 0f, 0f, 0f);
            }
        }

        /// <summary>Color de esta paleta para la categoría 1..6; transparente fuera de rango.</summary>
        public Color CategoryColor(int categoryIndex)
        {
            switch (categoryIndex)
            {
                case 1: return Category1;
                case 2: return Category2;
                case 3: return Category3;
                case 4: return Category4;
                case 5: return Category5;
                case 6: return Category6;
                default: return new Color(0f, 0f, 0f, 0f);
            }
        }

        /// <summary>
        /// Copia con valores utilizables: un struct sin llenar (todo en 0) vuelve a <see cref="CreateDefault"/>;
        /// si no, cada campo inválido toma su valor inicial (pulso &lt;= 0 -> 1, fundido invertido -> 35/60,
        /// alto de máscara fuera de [64, 4320] -> acotado, color en 0 -> color de la tabla).
        /// </summary>
        public OutlineFrameData Sanitized()
        {
            if (ThicknessPx == 0f && MaskMaxHeight == 0 && FadeEndMeters == 0f && Pulse == 0f)
            {
                return CreateDefault();
            }

            OutlineFrameData d = this;
            if (!(d.ThicknessPx > 0f))
            {
                d.ThicknessPx = DefaultThicknessPx;
            }

            if (!(d.EdgeSoftnessPx >= 0f))
            {
                d.EdgeSoftnessPx = DefaultEdgeSoftnessPx;
            }

            d.HiddenFillAlpha = Mathf.Clamp01(d.HiddenFillAlpha);
            d.VisibleFillAlpha = Mathf.Clamp01(d.VisibleFillAlpha);
            if (!(d.Pulse > 0f))
            {
                d.Pulse = 1f;
            }

            if (!(d.FadeStartMeters >= 0f) || !(d.FadeEndMeters > d.FadeStartMeters))
            {
                d.FadeStartMeters = DefaultFadeStartMeters;
                d.FadeEndMeters = DefaultFadeEndMeters;
            }

            d.MaskMaxHeight = d.MaskMaxHeight <= 0 ? DefaultMaskMaxHeight : Mathf.Clamp(d.MaskMaxHeight, MinMaskHeight, MaxMaskHeight);
            d.Category1 = OrDefault(d.Category1, 1);
            d.Category2 = OrDefault(d.Category2, 2);
            d.Category3 = OrDefault(d.Category3, 3);
            d.Category4 = OrDefault(d.Category4, 4);
            d.Category5 = OrDefault(d.Category5, 5);
            d.Category6 = OrDefault(d.Category6, 6);
            return d;
        }

        private static Color OrDefault(Color color, int categoryIndex)
        {
            if (color.r == 0f && color.g == 0f && color.b == 0f && color.a == 0f)
            {
                return DefaultCategoryColor(categoryIndex);
            }

            color.a = 1f;
            return color;
        }
    }
}
