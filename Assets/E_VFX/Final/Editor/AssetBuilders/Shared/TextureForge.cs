// VFXFinal · WP-16c · contrato v1
// Utilidades de textura procedural (sin UnityEngine). El plan no prevé ninguna textura: los nodos procedurales de los grafos
// reemplazan a las imágenes. Quedan estas funciones puras por si una rebanada necesitara una; devuelven bytes en escala
// de grises o RGBA32 (fila 0 abajo, como Texture2D.SetPixels32), listos para Texture2D.LoadRawTextureData.
using System;

namespace DaVinci.VFXFinal.Editor.Shared
{
    public static class TextureForge
    {
        /// <summary>Ruido de valor en escala de grises (<paramref name="size"/> x <paramref name="size"/>, 1 byte por píxel), que repite cada <paramref name="cells"/> celdas.</summary>
        public static byte[] NoiseGray(int size, int cells, int seed, int octaves)
        {
            var data = new byte[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    double v = TileableFbm((double)x / size * cells, (double)y / size * cells, cells, seed, octaves);
                    data[(y * size) + x] = (byte)Math.Round(ForgeNoise.Clamp01(v) * 255.0);
                }
            }

            return data;
        }

        /// <summary>Tablero de ajedrez RGBA32 de dos colores.</summary>
        public static byte[] Checker(int size, int cellSize, byte[] colorA, byte[] colorB)
        {
            var data = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    byte[] c = (((x / cellSize) + (y / cellSize)) & 1) == 0 ? colorA : colorB;
                    int o = ((y * size) + x) * 4;
                    data[o] = c[0];
                    data[o + 1] = c[1];
                    data[o + 2] = c[2];
                    data[o + 3] = c[3];
                }
            }

            return data;
        }

        /// <summary>Convierte escala de grises en RGBA32 (gris, gris, gris, 255).</summary>
        public static byte[] GrayToRgba(byte[] gray)
        {
            var data = new byte[gray.Length * 4];
            for (int i = 0; i < gray.Length; i++)
            {
                data[i * 4] = gray[i];
                data[(i * 4) + 1] = gray[i];
                data[(i * 4) + 2] = gray[i];
                data[(i * 4) + 3] = 255;
            }

            return data;
        }

        // ruido que repite con el período 'cells' (las celdas se envuelven)
        private static double TileableFbm(double x, double y, int cells, int seed, int octaves)
        {
            double sum = 0.0;
            double amp = 1.0;
            double norm = 0.0;
            int period = Math.Max(1, cells);
            for (int o = 0; o < octaves; o++)
            {
                sum += amp * WrappedValue(x, y, period, seed + (o * 101));
                norm += amp;
                amp *= 0.5;
                period *= 2;
                x *= 2.0;
                y *= 2.0;
            }

            return norm > 0.0 ? sum / norm : 0.0;
        }

        private static double WrappedValue(double x, double y, int period, int seed)
        {
            double fx = Math.Floor(x);
            double fy = Math.Floor(y);
            int ix = (int)fx;
            int iy = (int)fy;
            double tx = x - fx;
            double ty = y - fy;
            tx = tx * tx * (3.0 - (2.0 * tx));
            ty = ty * ty * (3.0 - (2.0 * ty));
            int x0 = Mod(ix, period);
            int x1 = Mod(ix + 1, period);
            int y0 = Mod(iy, period);
            int y1 = Mod(iy + 1, period);
            double c00 = Cell(x0, y0, seed);
            double c10 = Cell(x1, y0, seed);
            double c01 = Cell(x0, y1, seed);
            double c11 = Cell(x1, y1, seed);
            double a = c00 + ((c10 - c00) * tx);
            double b = c01 + ((c11 - c01) * tx);
            return a + ((b - a) * ty);
        }

        private static double Cell(int x, int y, int seed)
        {
            // valor de la esquina (x, y) del ruido: Value2 en un punto entero devuelve exactamente el valor de esa esquina
            return ForgeNoise.Value2(x, y, seed);
        }

        private static int Mod(int a, int m)
        {
            int r = a % m;
            return r < 0 ? r + m : r;
        }
    }
}
