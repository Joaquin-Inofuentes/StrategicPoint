// VFXFinal · WP-14 · contrato v1
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Mediciones de imagen para los criterios de aceptación de las 29 rebanadas. Todas leen los píxeles una sola vez
    /// (<c>GetPixels32</c>) y recorren el arreglo con bucles (nada de LINQ por píxel). Convenciones:
    /// <list type="bullet">
    /// <item>Canales en 0..1 tal como se leyeron de la captura (sin conversión de espacio de color).</item>
    /// <item>"Diferencia RGB" de un píxel = la mayor diferencia absoluta entre sus canales R, G y B.</item>
    /// <item>Coordenadas en píxeles con origen abajo a la izquierda (como <c>Texture2D</c>). Las regiones se recortan a la
    /// imagen; una región vacía da 0.</item>
    /// <item>Luminancia = 0,2126 R + 0,7152 G + 0,0722 B.</item>
    /// </list>
    /// Cada medición tiene además una versión sobre <c>Color32[]</c> + ancho y alto (sin Unity), para probar la
    /// cuenta en sí.
    /// </summary>
    public static class ImageProbe
    {
        private const float Inverse255 = 1f / 255f;

        /// <summary>Fracción (0..1) de píxeles cuya diferencia RGB supera <paramref name="threshold"/>.</summary>
        public static float ChangedFraction(Texture2D a, Texture2D b, float threshold = 0.04f)
        {
            return ChangedFraction(a, b, Full(a), threshold);
        }

        public static float ChangedFraction(Texture2D a, Texture2D b, RectInt region, float threshold = 0.04f)
        {
            if (a == null || b == null)
            {
                throw new ArgumentNullException(a == null ? nameof(a) : nameof(b));
            }

            if (a.width != b.width || a.height != b.height)
            {
                throw new ArgumentException("ImageProbe: las imágenes tienen tamaños distintos (" + a.width + "x" + a.height
                    + " y " + b.width + "x" + b.height + ").");
            }

            return ChangedFraction(a.GetPixels32(), b.GetPixels32(), a.width, a.height, region, threshold);
        }

        public static float MeanLuminance(Texture2D t, RectInt region)
        {
            Check(t);
            return MeanLuminance(t.GetPixels32(), t.width, t.height, region);
        }

        public static float FractionWhere(Texture2D t, RectInt region, Func<Color, bool> predicate)
        {
            Check(t);
            return FractionWhere(t.GetPixels32(), t.width, t.height, region, predicate);
        }

        /// <summary>Centro de masa (en píxeles) de los que cumplen el predicado; (-1, -1) si no hay ninguno.</summary>
        public static Vector2 Centroid(Texture2D t, Func<Color, bool> predicate)
        {
            Check(t);
            return Centroid(t.GetPixels32(), t.width, t.height, predicate);
        }

        /// <summary>true si la desviación estándar de cada canal RGB es menor que el umbral (captura negra o plana).</summary>
        public static bool IsUniform(Texture2D t, float stdDevThreshold = 0.01f)
        {
            Check(t);
            return IsUniform(t.GetPixels32(), stdDevThreshold);
        }

        /// <summary>Fracción de píxeles magenta (R y B &gt; 0,8, G &lt; 0,2): el color de un shader roto.</summary>
        public static float MagentaFraction(Texture2D t)
        {
            Check(t);
            return MagentaFraction(t.GetPixels32());
        }

        public static RectInt Full(Texture2D t)
        {
            Check(t);
            return new RectInt(0, 0, t.width, t.height);
        }

        // ------------------------------------------------------------------ sobre arreglos (sin Unity)

        public static float ChangedFraction(Color32[] a, Color32[] b, int width, int height, RectInt region, float threshold)
        {
            CheckPixels(a, width, height);
            CheckPixels(b, width, height);
            if (!Clip(region, width, height, out int x0, out int y0, out int x1, out int y1))
            {
                return 0f;
            }

            int limit = Mathf.Clamp(Mathf.FloorToInt(threshold * 255f), 0, 255);
            int changed = 0;
            for (int y = y0; y < y1; y++)
            {
                int row = y * width;
                for (int x = x0; x < x1; x++)
                {
                    Color32 p = a[row + x];
                    Color32 q = b[row + x];
                    int d = Math.Abs(p.r - q.r);
                    int dg = Math.Abs(p.g - q.g);
                    int db = Math.Abs(p.b - q.b);
                    if (dg > d)
                    {
                        d = dg;
                    }

                    if (db > d)
                    {
                        d = db;
                    }

                    if (d > limit)
                    {
                        changed++;
                    }
                }
            }

            return changed / (float)((x1 - x0) * (y1 - y0));
        }

        public static float MeanLuminance(Color32[] pixels, int width, int height, RectInt region)
        {
            CheckPixels(pixels, width, height);
            if (!Clip(region, width, height, out int x0, out int y0, out int x1, out int y1))
            {
                return 0f;
            }

            double sum = 0d;
            for (int y = y0; y < y1; y++)
            {
                int row = y * width;
                for (int x = x0; x < x1; x++)
                {
                    sum += Luminance(pixels[row + x]);
                }
            }

            return (float)(sum / ((x1 - x0) * (double)(y1 - y0)));
        }

        public static float FractionWhere(Color32[] pixels, int width, int height, RectInt region, Func<Color, bool> predicate)
        {
            CheckPixels(pixels, width, height);
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            if (!Clip(region, width, height, out int x0, out int y0, out int x1, out int y1))
            {
                return 0f;
            }

            int count = 0;
            for (int y = y0; y < y1; y++)
            {
                int row = y * width;
                for (int x = x0; x < x1; x++)
                {
                    if (predicate(ToColor(pixels[row + x])))
                    {
                        count++;
                    }
                }
            }

            return count / (float)((x1 - x0) * (y1 - y0));
        }

        public static Vector2 Centroid(Color32[] pixels, int width, int height, Func<Color, bool> predicate)
        {
            CheckPixels(pixels, width, height);
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            double sumX = 0d;
            double sumY = 0d;
            long count = 0;
            for (int y = 0; y < height; y++)
            {
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    if (predicate(ToColor(pixels[row + x])))
                    {
                        sumX += x;
                        sumY += y;
                        count++;
                    }
                }
            }

            return count == 0 ? new Vector2(-1f, -1f) : new Vector2((float)(sumX / count), (float)(sumY / count));
        }

        public static bool IsUniform(Color32[] pixels, float stdDevThreshold)
        {
            if (pixels == null || pixels.Length == 0)
            {
                return true;
            }

            double sr = 0d, sg = 0d, sb = 0d, qr = 0d, qg = 0d, qb = 0d;
            for (int i = 0; i < pixels.Length; i++)
            {
                double r = pixels[i].r * (double)Inverse255;
                double g = pixels[i].g * (double)Inverse255;
                double b = pixels[i].b * (double)Inverse255;
                sr += r;
                sg += g;
                sb += b;
                qr += r * r;
                qg += g * g;
                qb += b * b;
            }

            double n = pixels.Length;
            double limit = stdDevThreshold * (double)stdDevThreshold;
            return Variance(sr, qr, n) < limit && Variance(sg, qg, n) < limit && Variance(sb, qb, n) < limit;
        }

        public static float MagentaFraction(Color32[] pixels)
        {
            if (pixels == null || pixels.Length == 0)
            {
                return 0f;
            }

            const byte High = 204;   // 0,8
            const byte Low = 51;     // 0,2
            int count = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                Color32 p = pixels[i];
                if (p.r > High && p.b > High && p.g < Low)
                {
                    count++;
                }
            }

            return count / (float)pixels.Length;
        }

        // ------------------------------------------------------------------ ayudas

        private static double Variance(double sum, double sumSquares, double n)
        {
            double mean = sum / n;
            double variance = sumSquares / n - mean * mean;
            return variance > 0d ? variance : 0d;
        }

        private static float Luminance(Color32 p)
        {
            return (0.2126f * p.r + 0.7152f * p.g + 0.0722f * p.b) * Inverse255;
        }

        private static Color ToColor(Color32 p)
        {
            return new Color(p.r * Inverse255, p.g * Inverse255, p.b * Inverse255, p.a * Inverse255);
        }

        private static bool Clip(RectInt region, int width, int height, out int x0, out int y0, out int x1, out int y1)
        {
            x0 = Math.Max(region.xMin, 0);
            y0 = Math.Max(region.yMin, 0);
            x1 = Math.Min(region.xMax, width);
            y1 = Math.Min(region.yMax, height);
            return x1 > x0 && y1 > y0;
        }

        private static void Check(Texture2D t)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }
        }

        private static void CheckPixels(Color32[] pixels, int width, int height)
        {
            if (pixels == null)
            {
                throw new ArgumentNullException(nameof(pixels));
            }

            if (width < 0 || height < 0 || pixels.Length != width * height)
            {
                throw new ArgumentException("ImageProbe: el arreglo tiene " + pixels.Length + " píxeles y se esperaban " + width + "x" + height + ".");
            }
        }
    }
}
