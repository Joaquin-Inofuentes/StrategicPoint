// VFXFinal · WP-28 · efectos de cursada (U-03)
namespace DaVinci.VFXFinal.Cursada.Model
{
    /// <summary>Traduce una intensidad 0..1 a los valores de propiedad de cada pasada. Puro: sin motor.</summary>
    public static class CursadaPassMapping
    {
        /// <summary>Nombre de propiedad del PixelShader (_pixels).</summary>
        public const string PixelsProperty = "_pixels";

        /// <summary>Nombre de propiedad del Dither (_ColorResolucion).</summary>
        public const string DitherResolutionProperty = "_ColorResolucion";

        /// <summary>Nombre de propiedad del Dither (_DhiterSpread).</summary>
        public const string DitherSpreadProperty = "_DhiterSpread";

        /// <summary>Lleva a 0..1; un valor que no es número cuenta como 0.</summary>
        public static float Clamp01(float value)
        {
            if (float.IsNaN(value) || value < 0f)
            {
                return 0f;
            }

            return value > 1f ? 1f : value;
        }

        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * Clamp01(t);
        }

        public static float PixelCount(float amount01, CursadaPassSettings settings)
        {
            float cells = (float)System.Math.Round(Lerp(settings.PixelsOff, settings.PixelsFull, amount01));
            return cells < 1f ? 1f : cells;
        }

        public static float DitherResolution(float amount01, CursadaPassSettings settings)
        {
            return Lerp(settings.DitherResolutionOff, settings.DitherResolutionFull, amount01);
        }

        public static float DitherSpread(float amount01, CursadaPassSettings settings)
        {
            return Lerp(0f, settings.DitherSpreadFull, amount01);
        }
    }
}
