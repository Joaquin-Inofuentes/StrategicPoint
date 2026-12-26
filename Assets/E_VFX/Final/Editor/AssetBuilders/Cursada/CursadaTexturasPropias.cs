// VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios
// Texturas procedurales (sin UnityEngine) que reemplazan, en rol y dimensiones, a los PNG/JPEG de origen no confirmado.
// Todo es función pura de (semilla, tamaño): mismo resultado en cualquier PC. Se apoya en ForgeNoise/ForgeRandom/TextureForge
// de Fase 1 (namespace DaVinci.VFXFinal.Editor.Shared).
using System;
using DaVinci.VFXFinal.Editor.Shared;

namespace DaVinci.VFXFinal.Editor.Cursada
{
    public static class CursadaTexturasPropias
    {
        private static readonly ColorD[] RampaNaranja =
        {
            new ColorD(0.0, 0.0, 0.0, 1.0), new ColorD(0.30, 0.04, 0.0, 1.0), new ColorD(0.85, 0.30, 0.04, 1.0),
            new ColorD(1.0, 0.72, 0.25, 1.0), new ColorD(1.0, 0.96, 0.82, 1.0),
        };

        private static readonly ColorD[] RampaDorada =
        {
            new ColorD(0.0, 0.0, 0.0, 1.0), new ColorD(0.22, 0.15, 0.04, 1.0), new ColorD(0.70, 0.54, 0.20, 1.0),
            new ColorD(1.0, 0.90, 0.58, 1.0), new ColorD(1.0, 0.99, 0.92, 1.0),
        };

        /// <summary>Fogonazo naranja en columna con dos lóbulos arriba. 256x256, opaco, fondo negro (se usa aditivo).</summary>
        public static ImagenRgba ImpactoNaranja(int tam = 256, int semilla = 181)
        {
            return Pintar(tam, tam, (u, v) =>
            {
                double cx = u - 0.5;
                double ancho = 0.05 + (0.17 * ForgeNoise.SmoothStep(0.30, 0.88, v));
                double columna = Math.Exp(-(cx * cx) / (ancho * ancho));
                double largo = ForgeNoise.SmoothStep(0.0, 0.45, v) * (1.0 - ForgeNoise.SmoothStep(0.90, 1.0, v));
                double lobulos = Gauss(u, v, 0.30, 0.84, 0.09, 0.07) + Gauss(u, v, 0.70, 0.84, 0.09, 0.07);
                double vetas = ForgeNoise.Fbm2(u * 22.0, v * 2.2, semilla, 4);
                double e = (columna * largo * (0.45 + vetas)) + (0.9 * lobulos * (0.6 + (0.8 * vetas)));
                ColorD c = Rampa(RampaNaranja, ForgeNoise.Clamp01(e * 1.15));
                return new ColorD(c.R, c.G, c.B, 1.0);
            });
        }

        /// <summary>Fogonazo dorado de espinas hacia abajo. 256x256, opaco, fondo negro.</summary>
        public static ImagenRgba ImpactoDorado(int tam = 256, int semilla = 65)
        {
            return Pintar(tam, tam, (u, v) =>
            {
                double e = Espinas(u, v, semilla, 0.8);
                ColorD c = Rampa(RampaDorada, e);
                return new ColorD(c.R, c.G, c.B, 1.0);
            });
        }

        /// <summary>Fogonazo dorado con alfa (cutout/aditivo). 256x256; fuera de las espinas el alfa es 0.</summary>
        public static ImagenRgba Fogonazo(int tam = 256, int semilla = 1490)
        {
            return Pintar(tam, tam, (u, v) =>
            {
                double e = Espinas(u, v, semilla, 0.75);
                ColorD c = Rampa(RampaDorada, ForgeNoise.Clamp01((e * 0.9) + 0.18));
                return new ColorD(c.R, c.G, c.B, ForgeNoise.Clamp01((e - 0.06) * 3.2));
            });
        }

        /// <summary>Mancha de sangre alargada con gotas sueltas. 445x280 con alfa.</summary>
        public static ImagenRgba Sangre(int ancho = 445, int alto = 280, int semilla = 2704)
        {
            double asp = (double)ancho / alto;
            var a = new Vec2d(0.07 * asp, 0.14);
            var b = new Vec2d(0.90 * asp, 0.84);
            Vec2d ab = b - a;
            double abLen2 = (ab.X * ab.X) + (ab.Y * ab.Y);
            var rnd = new ForgeRandom(semilla);
            const int gotas = 34;
            var gx = new double[gotas];
            var gy = new double[gotas];
            var gr = new double[gotas];
            Vec2d dir = ab.Normalized();
            var normal = new Vec2d(-dir.Y, dir.X);
            for (int i = 0; i < gotas; i++)
            {
                double t = rnd.Range(0.0, 1.12);
                double lado = (rnd.NextDouble() + rnd.NextDouble() - 1.0) * (0.08 + (0.30 * t));
                Vec2d p = a + (ab * t) + (normal * lado);
                gx[i] = p.X;
                gy[i] = p.Y;
                gr[i] = rnd.Range(0.005, 0.024) * (1.0 - (0.5 * Math.Min(1.0, Math.Abs(lado) / 0.35)));
            }

            return Pintar(ancho, alto, (u, v) =>
            {
                double px = u * asp;
                double py = v;
                double t = ForgeNoise.Clamp01((((px - a.X) * ab.X) + ((py - a.Y) * ab.Y)) / abLen2);
                double cx = a.X + (ab.X * t);
                double cy = a.Y + (ab.Y * t);
                double dist = Math.Sqrt(((px - cx) * (px - cx)) + ((py - cy) * (py - cy)));
                double ruido = ForgeNoise.Fbm2(px * 11.0, py * 11.0, semilla, 4);
                double radio = (0.012 + (0.088 * Math.Pow(t, 1.3))) * (0.65 + (0.7 * ForgeNoise.Fbm2(t * 7.0, 0.5, semilla + 3, 3)));
                double sdf = dist - radio + (0.020 * (ruido - 0.5) * (0.5 + (0.5 * (1.0 - t))));
                for (int i = 0; i < gotas; i++)
                {
                    double dx = px - gx[i];
                    double dy = py - gy[i];
                    double d = Math.Sqrt((dx * dx) + (dy * dy)) - gr[i];
                    if (d < sdf)
                    {
                        sdf = d;
                    }
                }

                double alfa = 1.0 - ForgeNoise.SmoothStep(-0.003, 0.003, sdf);
                double prof = ForgeNoise.Clamp01(-sdf / 0.06);
                double mezcla = ForgeNoise.Clamp01((0.35 * prof) + (0.65 * ruido));
                double r = 0.40 + (0.40 * mezcla);
                double g = 0.02 + (0.05 * mezcla);
                double bl = 0.03 + (0.06 * mezcla);
                double brillo = (sdf < -0.008 && sdf > -0.03 && ruido > 0.58) ? 0.16 : 0.0;
                return new ColorD(Math.Min(1.0, r + brillo), Math.Min(1.0, g + brillo), Math.Min(1.0, bl + brillo), alfa);
            });
        }

        /// <summary>Bola de nieve facetada, borde suave. 168x155 con alfa.</summary>
        public static ImagenRgba Nieve(int ancho = 168, int alto = 155, int semilla = 8510)
        {
            return Pintar(ancho, alto, (u, v) =>
            {
                double dx = (u - 0.5) / 0.47;
                double dy = (v - 0.5) / 0.47;
                double e = Math.Sqrt((dx * dx) + (dy * dy));
                double alfa = 1.0 - ForgeNoise.SmoothStep(0.90, 1.0, e);
                double faceta = Math.Floor(ForgeNoise.Value2(u * 6.0, v * 6.0, semilla) * 5.0) / 5.0;
                double g = 0.70 + (0.30 * (1.0 - (e * e))) - (0.10 * faceta);
                g = ForgeNoise.Clamp01(g);
                return new ColorD(g, g, Math.Min(1.0, g + 0.02), alfa);
            });
        }

        /// <summary>Copo de seis brazos con ramas. 187x232 con alfa.</summary>
        public static ImagenRgba Copo(int ancho = 187, int alto = 232)
        {
            double radio = Math.Min(ancho, alto) * 0.5 * 0.93;
            double sx = 1.0 / radio;
            double sector = Math.PI / 3.0;
            double c60 = Math.Cos(sector);
            double s60 = Math.Sin(sector);
            return Pintar(ancho, alto, (u, v) =>
            {
                double x = ((u * ancho) - (ancho * 0.5)) * sx;
                double y = ((v * alto) - (alto * 0.5)) * sx;
                double r = Math.Sqrt((x * x) + (y * y));
                double ang = Math.Atan2(y, x);
                ang = ang - (Math.Floor(ang / sector) * sector); // 0..60 grados
                if (ang > sector * 0.5)
                {
                    ang = sector - ang; // espejo: 0..30 grados
                }

                double fx = r * Math.Cos(ang);
                double fy = r * Math.Sin(ang);
                double d = DistSeg(fx, fy, 0.0, 0.0, 1.0, 0.0) - 0.045;
                d = Math.Min(d, DistSeg(fx, fy, 0.38, 0.0, 0.38 + (0.30 * c60), 0.30 * s60) - 0.032);
                d = Math.Min(d, DistSeg(fx, fy, 0.64, 0.0, 0.64 + (0.24 * c60), 0.24 * s60) - 0.030);
                d = Math.Min(d, r - 0.16);
                double alfa = 1.0 - ForgeNoise.SmoothStep(-0.012, 0.012, d);
                double hielo = 0.93 + (0.07 * ForgeNoise.Value2(x * 5.0, y * 5.0, 6));
                return new ColorD(hielo * 0.94, hielo * 0.98, hielo, alfa);
            });
        }

        /// <summary>Bocanada de humo blanca y suave. 128x128; el alfa máximo es medio (~0,49).</summary>
        public static ImagenRgba Humo(int tam = 128, int semilla = 8)
        {
            var alfa = new double[tam * tam];
            double max = 0.0;
            for (int y = 0; y < tam; y++)
            {
                for (int x = 0; x < tam; x++)
                {
                    double u = (x + 0.5) / tam;
                    double v = (y + 0.5) / tam;
                    double e = Math.Sqrt(((u - 0.5) * (u - 0.5)) + ((v - 0.5) * (v - 0.5))) / 0.5;
                    double bola = Math.Exp(-3.2 * e * e);
                    double n = ForgeNoise.Fbm2(u * 5.0, v * 5.0, semilla, 5);
                    double a = ForgeNoise.Clamp01(bola * (0.25 + (1.5 * n))) * (1.0 - ForgeNoise.SmoothStep(0.80, 1.0, e));
                    alfa[(y * tam) + x] = a;
                    if (a > max)
                    {
                        max = a;
                    }
                }
            }

            double k = max > 1e-9 ? 0.49 / max : 0.0;
            return Pintar(tam, tam, (u, v) =>
            {
                int ix = Math.Min(tam - 1, (int)(u * tam));
                int iy = Math.Min(tam - 1, (int)(v * tam));
                double n = ForgeNoise.Fbm2(u * 5.0, v * 5.0, semilla, 5);
                double g = 0.82 + (0.18 * n);
                return new ColorD(g, g, g, alfa[(iy * tam) + ix] * k);
            });
        }

        /// <summary>Nubes grises que repiten (1024x1024, 1 byte por píxel, fila 0 = arriba) para el desplazamiento de la niebla.</summary>
        public static byte[] NieblaGris(int tam = 1024, int semilla = 28)
        {
            byte[] ruido = TextureForge.NoiseGray(tam, 4, semilla, 6);
            var gris = new byte[ruido.Length];
            for (int i = 0; i < ruido.Length; i++)
            {
                double c = ForgeNoise.SmoothStep(0.22, 0.80, ruido[i] / 255.0);
                gris[i] = (byte)Math.Round((0.06 + (0.78 * c)) * 255.0);
            }

            return gris;
        }

        // ------------------------------------------------------------------ utilidades

        private static double Espinas(double u, double v, int semilla, double alcance)
        {
            double dx = u - 0.5;
            double dy = v - 0.80;
            double r = Math.Sqrt((dx * dx) + (dy * dy));
            double ang = Math.Atan2(dy, dx);
            double abajo = r > 1e-6 ? -dy / r : 0.0;
            double espina = Math.Pow(ForgeNoise.Fbm3(Math.Cos(ang) * 5.0, Math.Sin(ang) * 5.0, 0.0, semilla, 3), 2.2) * 2.1;
            double alc = (0.05 + (alcance * espina)) * (0.35 + (0.65 * Math.Max(0.0, abajo)));
            double borde = Math.Pow(ForgeNoise.Clamp01(1.0 - (r / Math.Max(alc, 1e-6))), 1.2);
            double nucleo = Math.Exp(-(r / 0.09) * (r / 0.09));
            double marco = (1.0 - ForgeNoise.SmoothStep(0.40, 0.49, Math.Abs(dx))) * (1.0 - ForgeNoise.SmoothStep(0.40, 0.49, Math.Abs(v - 0.5)));
            return ForgeNoise.Clamp01(borde + (0.8 * nucleo)) * marco;
        }

        private static double Gauss(double u, double v, double cx, double cy, double sx, double sy)
        {
            double a = (u - cx) / sx;
            double b = (v - cy) / sy;
            return Math.Exp(-((a * a) + (b * b)));
        }

        private static double DistSeg(double px, double py, double ax, double ay, double bx, double by)
        {
            double abx = bx - ax;
            double aby = by - ay;
            double l2 = (abx * abx) + (aby * aby);
            double t = l2 > 1e-12 ? ForgeNoise.Clamp01((((px - ax) * abx) + ((py - ay) * aby)) / l2) : 0.0;
            double qx = ax + (abx * t) - px;
            double qy = ay + (aby * t) - py;
            return Math.Sqrt((qx * qx) + (qy * qy));
        }

        private static ColorD Rampa(ColorD[] paradas, double t)
        {
            double s = ForgeNoise.Clamp01(t) * (paradas.Length - 1);
            int i = Math.Min(paradas.Length - 2, (int)s);
            double f = s - i;
            ColorD a = paradas[i];
            ColorD b = paradas[i + 1];
            return new ColorD(a.R + ((b.R - a.R) * f), a.G + ((b.G - a.G) * f), a.B + ((b.B - a.B) * f), 1.0);
        }

        private static ImagenRgba Pintar(int ancho, int alto, Func<double, double, ColorD> sombrear)
        {
            var img = new ImagenRgba(ancho, alto);
            for (int y = 0; y < alto; y++)
            {
                for (int x = 0; x < ancho; x++)
                {
                    ColorD c = sombrear((x + 0.5) / ancho, (y + 0.5) / alto);
                    img.Poner(x, y, A8(c.R), A8(c.G), A8(c.B), A8(c.A));
                }
            }

            return img;
        }

        private static byte A8(double v) => (byte)Math.Round(ForgeNoise.Clamp01(v) * 255.0);
    }
}
