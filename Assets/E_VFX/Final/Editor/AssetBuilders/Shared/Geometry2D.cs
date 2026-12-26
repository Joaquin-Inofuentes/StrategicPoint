// VFXFinal · WP-16c · contrato v1
// Matemática pura de las forjas (sin UnityEngine): vectores 2D, azar y ruido deterministas por semilla, y polígonos
// (recortes por recta, subdivisión aleatoria en convexos, uniones en T, triangulación). Se compila también en un
// proyecto sombra sin Unity para poder testearla con el runner offline.
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>Vector 2D de doble precisión.</summary>
    public readonly struct Vec2d
    {
        public readonly double X;
        public readonly double Y;

        public Vec2d(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static Vec2d operator +(Vec2d a, Vec2d b) => new Vec2d(a.X + b.X, a.Y + b.Y);

        public static Vec2d operator -(Vec2d a, Vec2d b) => new Vec2d(a.X - b.X, a.Y - b.Y);

        public static Vec2d operator -(Vec2d a) => new Vec2d(-a.X, -a.Y);

        public static Vec2d operator *(Vec2d a, double s) => new Vec2d(a.X * s, a.Y * s);

        public static Vec2d operator *(double s, Vec2d a) => new Vec2d(a.X * s, a.Y * s);

        public static Vec2d operator /(Vec2d a, double s) => new Vec2d(a.X / s, a.Y / s);

        public double Dot(Vec2d o) => (X * o.X) + (Y * o.Y);

        /// <summary>Producto vectorial 2D (componente z): positivo si <paramref name="o"/> está a la izquierda.</summary>
        public double Cross(Vec2d o) => (X * o.Y) - (Y * o.X);

        public double SqrLength => (X * X) + (Y * Y);

        public double Length => Math.Sqrt((X * X) + (Y * Y));

        /// <summary>Perpendicular a la izquierda (giro de +90 grados).</summary>
        public Vec2d Perp => new Vec2d(-Y, X);

        public Vec2d Normalized()
        {
            double l = Length;
            return l > 1e-15 ? new Vec2d(X / l, Y / l) : new Vec2d(0.0, 0.0);
        }

        public static Vec2d Lerp(Vec2d a, Vec2d b, double t) => new Vec2d(a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t));

        public static double Distance(Vec2d a, Vec2d b) => (a - b).Length;

        public override string ToString() => "(" + X.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)
            + ", " + Y.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture) + ")";
    }

    /// <summary>
    /// Generador de números pseudoaleatorios propio (SplitMix64): idéntico en cualquier plataforma y versión de Unity.
    /// Cada forja crea el suyo con una semilla fija; no hay estado compartido.
    /// </summary>
    public sealed class ForgeRandom
    {
        private ulong _state;

        public ForgeRandom(int seed)
        {
            unchecked
            {
                _state = ((ulong)(uint)seed * 0x9E3779B97F4A7C15UL) + 0x2545F4914F6CDD1DUL;
            }

            Next64();
        }

        public ulong Next64()
        {
            unchecked
            {
                _state += 0x9E3779B97F4A7C15UL;
                ulong z = _state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        /// <summary>Número en [0, 1).</summary>
        public double NextDouble() => (Next64() >> 11) * (1.0 / 9007199254740992.0);

        public double Range(double min, double max) => min + ((max - min) * NextDouble());

        /// <summary>Entero en [min, max) (el máximo no entra).</summary>
        public int Range(int min, int max)
        {
            if (max <= min)
            {
                return min;
            }

            return min + (int)(Next64() % (ulong)(max - min));
        }

        /// <summary>Distribución normal estándar (Box-Muller).</summary>
        public double Gaussian()
        {
            double u1 = Math.Max(NextDouble(), 1e-12);
            double u2 = NextDouble();
            return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        }

        public bool Chance(double probability) => NextDouble() < probability;
    }

    /// <summary>Ruido de valor determinista (sin tablas): suma de octavas para relieve y deformaciones.</summary>
    public static class ForgeNoise
    {
        private static uint Hash(int x, int y, int z, int seed)
        {
            unchecked
            {
                uint h = ((uint)seed * 374761393u) + ((uint)x * 668265263u) + ((uint)y * 2246822519u) + ((uint)z * 3266489917u);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                h *= 2246822519u;
                h ^= h >> 13;
                return h;
            }
        }

        private static double Cell(int x, int y, int z, int seed) => Hash(x, y, z, seed) / 4294967296.0;

        private static double Smooth(double t) => t * t * (3.0 - (2.0 * t));

        private static double Lerp(double a, double b, double t) => a + ((b - a) * t);

        /// <summary>Ruido de valor 2D en [0, 1].</summary>
        public static double Value2(double x, double y, int seed) => Value3(x, y, 0.0, seed);

        /// <summary>Ruido de valor 3D en [0, 1].</summary>
        public static double Value3(double x, double y, double z, int seed)
        {
            double fx = Math.Floor(x);
            double fy = Math.Floor(y);
            double fz = Math.Floor(z);
            int ix = (int)fx;
            int iy = (int)fy;
            int iz = (int)fz;
            double tx = Smooth(x - fx);
            double ty = Smooth(y - fy);
            double tz = Smooth(z - fz);

            double c000 = Cell(ix, iy, iz, seed);
            double c100 = Cell(ix + 1, iy, iz, seed);
            double c010 = Cell(ix, iy + 1, iz, seed);
            double c110 = Cell(ix + 1, iy + 1, iz, seed);
            double c001 = Cell(ix, iy, iz + 1, seed);
            double c101 = Cell(ix + 1, iy, iz + 1, seed);
            double c011 = Cell(ix, iy + 1, iz + 1, seed);
            double c111 = Cell(ix + 1, iy + 1, iz + 1, seed);

            double x00 = Lerp(c000, c100, tx);
            double x10 = Lerp(c010, c110, tx);
            double x01 = Lerp(c001, c101, tx);
            double x11 = Lerp(c011, c111, tx);
            return Lerp(Lerp(x00, x10, ty), Lerp(x01, x11, ty), tz);
        }

        /// <summary>Suma de octavas de <see cref="Value3"/>, normalizada a [0, 1].</summary>
        public static double Fbm3(double x, double y, double z, int seed, int octaves)
        {
            double sum = 0.0;
            double amp = 1.0;
            double norm = 0.0;
            double freq = 1.0;
            for (int o = 0; o < octaves; o++)
            {
                sum += amp * Value3(x * freq, y * freq, z * freq, seed + (o * 101));
                norm += amp;
                amp *= 0.5;
                freq *= 2.0;
            }

            return norm > 0.0 ? sum / norm : 0.0;
        }

        public static double Fbm2(double x, double y, int seed, int octaves) => Fbm3(x, y, 0.0, seed, octaves);

        public static double SmoothStep(double edge0, double edge1, double x)
        {
            if (Math.Abs(edge1 - edge0) < 1e-15)
            {
                return x < edge0 ? 0.0 : 1.0;
            }

            double t = Clamp01((x - edge0) / (edge1 - edge0));
            return t * t * (3.0 - (2.0 * t));
        }

        public static double Clamp01(double v) => v < 0.0 ? 0.0 : (v > 1.0 ? 1.0 : v);
    }

    /// <summary>Operaciones sobre polígonos 2D. Convención: lista de vértices en sentido antihorario (área con signo positiva).</summary>
    public static class Polygon2D
    {
        public const double Eps = 1e-9;

        public static double SignedArea(IReadOnlyList<Vec2d> p)
        {
            double a = 0.0;
            int n = p.Count;
            for (int i = 0; i < n; i++)
            {
                a += p[i].Cross(p[(i + 1) % n]);
            }

            return a * 0.5;
        }

        public static double Area(IReadOnlyList<Vec2d> p) => Math.Abs(SignedArea(p));

        public static double Perimeter(IReadOnlyList<Vec2d> p)
        {
            double l = 0.0;
            int n = p.Count;
            for (int i = 0; i < n; i++)
            {
                l += Vec2d.Distance(p[i], p[(i + 1) % n]);
            }

            return l;
        }

        /// <summary>Centroide por área (si el polígono es degenerado, el promedio de los vértices).</summary>
        public static Vec2d Centroid(IReadOnlyList<Vec2d> p)
        {
            double a = 0.0;
            double cx = 0.0;
            double cy = 0.0;
            int n = p.Count;
            for (int i = 0; i < n; i++)
            {
                Vec2d u = p[i];
                Vec2d v = p[(i + 1) % n];
                double c = u.Cross(v);
                a += c;
                cx += (u.X + v.X) * c;
                cy += (u.Y + v.Y) * c;
            }

            if (Math.Abs(a) < 1e-18)
            {
                return Average(p);
            }

            return new Vec2d(cx / (3.0 * a), cy / (3.0 * a));
        }

        public static Vec2d Average(IReadOnlyList<Vec2d> p)
        {
            double x = 0.0;
            double y = 0.0;
            for (int i = 0; i < p.Count; i++)
            {
                x += p[i].X;
                y += p[i].Y;
            }

            return p.Count > 0 ? new Vec2d(x / p.Count, y / p.Count) : new Vec2d(0.0, 0.0);
        }

        /// <summary>true si no hay giros a la derecha (se aceptan vértices alineados). Espera antihorario.</summary>
        public static bool IsConvex(IReadOnlyList<Vec2d> p, double tolerance = 1e-9)
        {
            int n = p.Count;
            if (n < 3)
            {
                return false;
            }

            for (int i = 0; i < n; i++)
            {
                Vec2d a = p[i];
                Vec2d b = p[(i + 1) % n];
                Vec2d c = p[(i + 2) % n];
                if ((b - a).Cross(c - b) < -tolerance)
                {
                    return false;
                }
            }

            return true;
        }

        public static void GetBounds(IReadOnlyList<Vec2d> p, out Vec2d min, out Vec2d max)
        {
            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;
            for (int i = 0; i < p.Count; i++)
            {
                minX = Math.Min(minX, p[i].X);
                minY = Math.Min(minY, p[i].Y);
                maxX = Math.Max(maxX, p[i].X);
                maxY = Math.Max(maxY, p[i].Y);
            }

            min = new Vec2d(minX, minY);
            max = new Vec2d(maxX, maxY);
        }

        public static List<Vec2d> Rect(double minX, double minY, double maxX, double maxY)
        {
            return new List<Vec2d> { new Vec2d(minX, minY), new Vec2d(maxX, minY), new Vec2d(maxX, maxY), new Vec2d(minX, maxY) };
        }

        public static List<Vec2d> Rotated(IReadOnlyList<Vec2d> p, double radians)
        {
            double c = Math.Cos(radians);
            double s = Math.Sin(radians);
            var result = new List<Vec2d>(p.Count);
            for (int i = 0; i < p.Count; i++)
            {
                result.Add(new Vec2d((p[i].X * c) - (p[i].Y * s), (p[i].X * s) + (p[i].Y * c)));
            }

            return result;
        }

        public static double DistanceToSegment(Vec2d p, Vec2d a, Vec2d b)
        {
            Vec2d ab = b - a;
            double l2 = ab.SqrLength;
            if (l2 < 1e-30)
            {
                return Vec2d.Distance(p, a);
            }

            double t = NoiseClamp((p - a).Dot(ab) / l2);
            return Vec2d.Distance(p, a + (ab * t));
        }

        private static double NoiseClamp(double t) => t < 0.0 ? 0.0 : (t > 1.0 ? 1.0 : t);

        /// <summary>Distancia mínima de un punto a los bordes de un polígono.</summary>
        public static double DistanceToEdges(Vec2d p, IReadOnlyList<Vec2d> poly)
        {
            double best = double.MaxValue;
            int n = poly.Count;
            for (int i = 0; i < n; i++)
            {
                best = Math.Min(best, DistanceToSegment(p, poly[i], poly[(i + 1) % n]));
            }

            return best;
        }

        /// <summary>
        /// Parte un polígono con la recta que pasa por <paramref name="point"/> con normal <paramref name="normal"/>.
        /// Los puntos de corte se calculan una sola vez y los comparten las dos mitades (sin costuras).
        /// Devuelve false si alguna mitad queda degenerada (menos de 3 vértices o área menor a <paramref name="minArea"/>).
        /// </summary>
        public static bool Split(IReadOnlyList<Vec2d> poly, Vec2d point, Vec2d normal, double minArea,
            out List<Vec2d> positive, out List<Vec2d> negative)
        {
            positive = new List<Vec2d>();
            negative = new List<Vec2d>();
            int n = poly.Count;
            var side = new double[n];
            for (int i = 0; i < n; i++)
            {
                side[i] = normal.Dot(poly[i] - point);
            }

            for (int i = 0; i < n; i++)
            {
                Vec2d a = poly[i];
                Vec2d b = poly[(i + 1) % n];
                double sa = side[i];
                double sb = side[(i + 1) % n];

                if (sa > Eps)
                {
                    positive.Add(a);
                }
                else if (sa < -Eps)
                {
                    negative.Add(a);
                }
                else
                {
                    positive.Add(a);
                    negative.Add(a);
                }

                bool crosses = (sa > Eps && sb < -Eps) || (sa < -Eps && sb > Eps);
                if (crosses)
                {
                    Vec2d cut = Vec2d.Lerp(a, b, sa / (sa - sb));
                    positive.Add(cut);
                    negative.Add(cut);
                }
            }

            if (positive.Count < 3 || negative.Count < 3)
            {
                return false;
            }

            return Area(positive) >= minArea && Area(negative) >= minArea;
        }

        /// <summary>
        /// Corta un contorno en <paramref name="pieces"/> polígonos convexos con rectas aleatorias (semilla fija en
        /// <paramref name="rng"/>): en cada paso elige un polígono (más probable cuanto más grande) y lo parte con una
        /// recta que pasa cerca de su centroide, rechazando cortes que dejen astillas.
        /// </summary>
        public static List<List<Vec2d>> SubdivideRandom(IReadOnlyList<Vec2d> outline, int pieces, ForgeRandom rng,
            double minAreaFraction = 0.16, double centroidJitter = 0.3)
        {
            var list = new List<List<Vec2d>> { new List<Vec2d>(outline) };
            int guard = 0;
            while (list.Count < pieces && guard < pieces * 400)
            {
                guard++;
                double relax = Math.Min(1.0, guard / (pieces * 200.0));
                int index = PickByArea(list, rng);
                List<Vec2d> poly = list[index];
                double parentArea = Area(poly);
                Vec2d centroid = Centroid(poly);
                Vec2d min;
                Vec2d max;
                GetBounds(poly, out min, out max);
                Vec2d size = max - min;

                for (int attempt = 0; attempt < 24; attempt++)
                {
                    double angle = rng.Range(0.0, Math.PI);
                    Vec2d normal = new Vec2d(Math.Cos(angle), Math.Sin(angle));
                    Vec2d point = centroid + new Vec2d(rng.Range(-centroidJitter, centroidJitter) * size.X,
                        rng.Range(-centroidJitter, centroidJitter) * size.Y);
                    List<Vec2d> pos;
                    List<Vec2d> neg;
                    if (!Split(poly, point, normal, parentArea * 1e-4, out pos, out neg))
                    {
                        continue;
                    }

                    double minFraction = minAreaFraction * (1.0 - (0.8 * relax));
                    double smaller = Math.Min(Area(pos), Area(neg));
                    if (smaller < parentArea * minFraction)
                    {
                        continue;
                    }

                    double compact = 0.3 * (1.0 - (0.7 * relax));
                    if (Compactness(pos) < compact || Compactness(neg) < compact)
                    {
                        continue;
                    }

                    list[index] = pos;
                    list.Add(neg);
                    break;
                }
            }

            return list;
        }

        /// <summary>4 pi A / P^2: 1 para un círculo, 0,78 para un cuadrado, cerca de 0 para una astilla.</summary>
        public static double Compactness(IReadOnlyList<Vec2d> p)
        {
            double per = Perimeter(p);
            return per < 1e-12 ? 0.0 : (4.0 * Math.PI * Area(p)) / (per * per);
        }

        private static int PickByArea(List<List<Vec2d>> list, ForgeRandom rng)
        {
            double total = 0.0;
            var weights = new double[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                weights[i] = Math.Pow(Area(list[i]), 1.5);
                total += weights[i];
            }

            double r = rng.NextDouble() * total;
            for (int i = 0; i < list.Count; i++)
            {
                r -= weights[i];
                if (r <= 0.0)
                {
                    return i;
                }
            }

            return list.Count - 1;
        }

        /// <summary>
        /// Inserta en cada polígono los vértices de los demás que caen sobre sus aristas (uniones en T): así piezas
        /// vecinas comparten exactamente los mismos vértices en el borde común y no se abren grietas al rasterizar.
        /// </summary>
        public static void FixTJunctions(List<List<Vec2d>> polys, double eps = 1e-7)
        {
            var all = new List<Vec2d>();
            for (int p = 0; p < polys.Count; p++)
            {
                all.AddRange(polys[p]);
            }

            for (int p = 0; p < polys.Count; p++)
            {
                List<Vec2d> src = polys[p];
                var result = new List<Vec2d>(src.Count + 4);
                int n = src.Count;
                for (int i = 0; i < n; i++)
                {
                    Vec2d a = src[i];
                    Vec2d b = src[(i + 1) % n];
                    result.Add(a);
                    Vec2d dir = b - a;
                    double len2 = dir.SqrLength;
                    if (len2 < 1e-24)
                    {
                        continue;
                    }

                    var found = new List<KeyValuePair<double, Vec2d>>();
                    for (int k = 0; k < all.Count; k++)
                    {
                        Vec2d v = all[k];
                        double t = (v - a).Dot(dir) / len2;
                        if (t <= 1e-9 || t >= 1.0 - 1e-9)
                        {
                            continue;
                        }

                        if ((v - (a + (dir * t))).Length > eps)
                        {
                            continue;
                        }

                        if (Vec2d.Distance(v, a) <= eps || Vec2d.Distance(v, b) <= eps)
                        {
                            continue;
                        }

                        found.Add(new KeyValuePair<double, Vec2d>(t, v));
                    }

                    found.Sort((l, r) => l.Key.CompareTo(r.Key));
                    Vec2d last = a;
                    for (int k = 0; k < found.Count; k++)
                    {
                        if (Vec2d.Distance(found[k].Value, last) <= eps)
                        {
                            continue;
                        }

                        result.Add(found[k].Value);
                        last = found[k].Value;
                    }
                }

                polys[p] = result;
            }
        }

        /// <summary>Triangulación por recorte de orejas de un polígono simple. Devuelve tríos de índices del arreglo original.</summary>
        public static List<int> Triangulate(IReadOnlyList<Vec2d> poly)
        {
            int n = poly.Count;
            var tris = new List<int>();
            if (n < 3)
            {
                return tris;
            }

            var idx = new List<int>(n);
            for (int i = 0; i < n; i++)
            {
                idx.Add(i);
            }

            if (SignedArea(poly) < 0.0)
            {
                idx.Reverse();
            }

            int guard = 0;
            while (idx.Count > 3 && guard < 100000)
            {
                guard++;
                bool clipped = false;
                int m = idx.Count;
                for (int k = 0; k < m; k++)
                {
                    int ia = idx[(k + m - 1) % m];
                    int ib = idx[k];
                    int ic = idx[(k + 1) % m];
                    Vec2d a = poly[ia];
                    Vec2d b = poly[ib];
                    Vec2d c = poly[ic];
                    if ((b - a).Cross(c - b) <= 1e-12)
                    {
                        continue;
                    }

                    bool blocked = false;
                    for (int j = 0; j < m; j++)
                    {
                        int im = idx[j];
                        if (im == ia || im == ib || im == ic)
                        {
                            continue;
                        }

                        if (InsideTriangle(poly[im], a, b, c))
                        {
                            blocked = true;
                            break;
                        }
                    }

                    if (blocked)
                    {
                        continue;
                    }

                    tris.Add(ia);
                    tris.Add(ib);
                    tris.Add(ic);
                    idx.RemoveAt(k);
                    clipped = true;
                    break;
                }

                if (!clipped)
                {
                    // polígono degenerado (vértices alineados): se descarta el vértice de menor área local
                    int worst = 0;
                    double best = double.MaxValue;
                    for (int k = 0; k < idx.Count; k++)
                    {
                        Vec2d a = poly[idx[(k + idx.Count - 1) % idx.Count]];
                        Vec2d b = poly[idx[k]];
                        Vec2d c = poly[idx[(k + 1) % idx.Count]];
                        double area = Math.Abs((b - a).Cross(c - b));
                        if (area < best)
                        {
                            best = area;
                            worst = k;
                        }
                    }

                    idx.RemoveAt(worst);
                }
            }

            if (idx.Count == 3)
            {
                tris.Add(idx[0]);
                tris.Add(idx[1]);
                tris.Add(idx[2]);
            }

            return tris;
        }

        private static bool InsideTriangle(Vec2d p, Vec2d a, Vec2d b, Vec2d c)
        {
            // inclusivo: un vértice sobre el borde del triángulo también lo bloquea (así un vértice alineado nunca queda
            // en el medio de una arista de la triangulación y no se abren uniones en T en las tapas)
            const double Margin = 1e-12;
            double d1 = (b - a).Cross(p - a);
            double d2 = (c - b).Cross(p - b);
            double d3 = (a - c).Cross(p - c);
            return d1 >= -Margin && d2 >= -Margin && d3 >= -Margin;
        }

        /// <summary>
        /// Contorno antihorario de una polilínea abierta con grosor (esquinas en inglete, extremos planos).
        /// </summary>
        public static List<Vec2d> PolylineOutline(IReadOnlyList<Vec2d> pts, double halfWidth)
        {
            int n = pts.Count;
            var left = new List<Vec2d>(n);
            var right = new List<Vec2d>(n);
            for (int i = 0; i < n; i++)
            {
                if (i == 0 || i == n - 1)
                {
                    Vec2d d = i == 0 ? (pts[1] - pts[0]).Normalized() : (pts[n - 1] - pts[n - 2]).Normalized();
                    Vec2d off = d.Perp * halfWidth;
                    left.Add(pts[i] + off);
                    right.Add(pts[i] - off);
                }
                else
                {
                    Vec2d d0 = (pts[i] - pts[i - 1]).Normalized();
                    Vec2d d1 = (pts[i + 1] - pts[i]).Normalized();
                    Vec2d n0 = d0.Perp;
                    Vec2d m = (n0 + d1.Perp).Normalized();
                    double k = m.Dot(n0);
                    double scale = Math.Abs(k) < 1e-6 ? halfWidth : halfWidth / k;
                    left.Add(pts[i] + (m * scale));
                    right.Add(pts[i] - (m * scale));
                }
            }

            var outline = new List<Vec2d>(n * 2);
            outline.AddRange(right);
            for (int i = n - 1; i >= 0; i--)
            {
                outline.Add(left[i]);
            }

            return outline;
        }
    }
}
