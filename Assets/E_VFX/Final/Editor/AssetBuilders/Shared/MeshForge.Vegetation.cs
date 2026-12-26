// VFXFinal · WP-16c · contrato v1
// Forja de mallas: terreno, vegetación (tarjetas y conos con UV de hoja y color de vértice = flexibilidad) y llamas.
// Color de vértice de la vegetación: R = G = B = flexibilidad (0 en lo más bajo de la planta, 1 en lo más alto),
// A = número aleatorio fijo por tarjeta en [0, 1] (variación y fase).
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    public static partial class MeshForge
    {
        public const double TerrainSize = 6.0;
        public const double TerrainMaxHeight = 1.2;
        public const int TerrainCells = 128;
        public const double ConiferHeight = 2.4;

        // cx, cz, altura, sigma x, sigma z
        private static readonly double[][] TerrainHills =
        {
            new[] { -1.2, 0.8, 1.40, 0.75, 0.85 },
            new[] { 1.4, -0.9, 0.90, 0.80, 0.70 },
            new[] { 0.3, 1.9, 0.55, 0.50, 0.60 },
            new[] { -1.7, -1.5, 0.50, 0.60, 0.50 },
            new[] { 2.0, 1.6, 0.35, 0.45, 0.50 },
            new[] { 0.0, -0.2, 0.25, 0.90, 0.90 },
        };

        /// <summary>
        /// Altura del parche de terreno en (x, z) (x y z entre -3 y 3): lomas gaussianas y un ruido bajo, con un tope suave en 1,2 m
        /// y 0 en el borde del parche. Es la misma función que usa la malla: sirve para apoyar objetos sobre el terreno.
        /// </summary>
        public static double TerrainHeight(double x, double z)
        {
            double h = 0.0;
            for (int i = 0; i < TerrainHills.Length; i++)
            {
                double[] hill = TerrainHills[i];
                double dx = (x - hill[0]) / hill[3];
                double dz = (z - hill[1]) / hill[4];
                h += hill[2] * Math.Exp(-0.5 * ((dx * dx) + (dz * dz)));
            }

            h += 0.04 * ForgeNoise.Fbm2((x * 1.7) + 10.0, (z * 1.7) + 3.0, 77, 3);
            double edge = Math.Max(Math.Abs(x), Math.Abs(z));
            h *= 1.0 - ForgeNoise.SmoothStep(2.55, 3.0, edge);
            if (h > 1.0)
            {
                h = 1.0 + (0.2 * (1.0 - Math.Exp(-(h - 1.0) / 0.2)));
            }

            return h;
        }

        /// <summary>
        /// M_Terreno_Parche: 6 x 6 m con 128 x 128 celdas (unos 4,7 cm), lomas de hasta 1,2 m y normales analíticas de la
        /// función de altura. Cara hacia +Y; y = 0 en el borde. UV0 = 0..1 sobre el parche. Pivote: centro.
        /// </summary>
        private static RawMesh TerrenoParche()
        {
            var m = new RawMesh();
            const double E = 1e-3;
            ShapeBuilders.AddSurface(m, TerrainCells, TerrainCells, (i, j) =>
            {
                double x = (((double)i / TerrainCells) - 0.5) * TerrainSize;
                double z = (((double)j / TerrainCells) - 0.5) * TerrainSize;
                double dhdx = (TerrainHeight(x + E, z) - TerrainHeight(x - E, z)) / (2.0 * E);
                double dhdz = (TerrainHeight(x, z + E) - TerrainHeight(x, z - E)) / (2.0 * E);
                Vec3d n = new Vec3d(-dhdx, 1.0, -dhdz).Normalized();
                return RawVertex.At(new Vec3d(x, TerrainHeight(x, z), z), n, new Vec2d((double)i / TerrainCells, (double)j / TerrainCells));
            });
            return m;
        }

        // ------------------------------------------------------------------ tarjetas de hoja

        /// <summary>
        /// Una tarjeta de hoja: (nu + 1) x (nv + 1) vértices. UV0: u a lo ancho, v (0 base, 1 punta) a lo largo. El color queda con
        /// la variación en A; la flexibilidad se escribe después con <see cref="SetFlexibilityByHeight"/>.
        /// </summary>
        private static void AddLeafCard(RawMesh m, Vec3d baseP, Vec3d right, Vec3d axis, Vec3d bend, double width, double length,
            int nu, int nv, double random, Func<Vec3d, Vec3d, Vec3d> shade)
        {
            ShapeBuilders.AddSurface(m, nu, nv, (i, j) =>
            {
                double u = (double)i / nu;
                double t = (double)j / nv;
                Vec3d p = baseP + (right * (width * (u - 0.5))) + (axis * (length * t)) + (bend * (t * t));
                Vec3d tangent = (axis * length) + (bend * (2.0 * t));
                Vec3d faceNormal = right.Cross(tangent).Normalized();
                RawVertex v = RawVertex.At(p, shade(p, faceNormal), new Vec2d(u, t));
                v.Color = new ColorD(0.0, 0.0, 0.0, random);
                return v;
            });
        }

        /// <summary>Escribe en R, G y B la altura normalizada ((y - minY) / (maxY - minY), 0 en la base y 1 en lo más alto) de los vértices desde <paramref name="firstVertex"/>; conserva A.</summary>
        private static void SetFlexibilityByHeight(RawMesh m, int firstVertex, double minY, double maxY)
        {
            m.HasColor = true;
            double range = Math.Max(maxY - minY, 1e-9);
            for (int i = firstVertex; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                double f = ForgeNoise.Clamp01((v.P.Y - minY) / range);
                v.Color = new ColorD(f, f, f, v.Color.A);
                m.Vertices[i] = v;
            }
        }

        /// <summary>M_Pasto_Mata: mata de 9 tarjetas de 0,35 a 0,55 m (curvadas hacia afuera). Normales mezclados con +Y. Pivote: base. La forma de la hoja la da el shader desde UV.</summary>
        private static RawMesh PastoMata()
        {
            var rng = new ForgeRandom(16101);
            var m = new RawMesh();
            const int Cards = 9;
            for (int k = 0; k < Cards; k++)
            {
                double yaw = ((k + rng.Range(-0.3, 0.3)) * 2.0 * Math.PI) / Cards;
                Vec3d forward = new Vec3d(Math.Cos(yaw), 0.0, Math.Sin(yaw));
                Vec3d right = new Vec3d(-Math.Sin(yaw), 0.0, Math.Cos(yaw));
                double offset = rng.Range(0.0, 0.07);
                double phi = rng.Range(0.0, 2.0 * Math.PI);
                Vec3d baseP = new Vec3d(offset * Math.Cos(phi), 0.0, offset * Math.Sin(phi));
                double lean = rng.Range(0.05, 0.35);
                Vec3d axis = ((Vec3d.Up * Math.Cos(lean)) + (forward * Math.Sin(lean))).Normalized();
                double length = rng.Range(0.35, 0.55);
                double width = rng.Range(0.16, 0.24);
                Vec3d bend = forward * (length * rng.Range(0.15, 0.4));
                Vec3d fwd = forward;
                AddLeafCard(m, baseP, right, axis, bend, width, length, 2, 4, rng.NextDouble(), (p, n) =>
                {
                    Vec3d oriented = n.Dot(fwd) < 0.0 ? -n : n;
                    return ((oriented * 0.55) + (Vec3d.Up * 0.45)).Normalized();
                });
            }

            SetFlexibilityByHeight(m, 0, MinY(m), MaxY(m));
            return m;
        }

        /// <summary>M_Arbusto: arbusto de 28 tarjetas de hoja que irradian desde un centro bajo (unos 0,9 m de alto, 1,1 m de diámetro). Normales abombados hacia afuera. Pivote: base.</summary>
        private static RawMesh Arbusto()
        {
            var rng = new ForgeRandom(16102);
            var m = new RawMesh();
            const int Cards = 28;
            Vec3d heart = new Vec3d(0.0, 0.12, 0.0);
            for (int k = 0; k < Cards; k++)
            {
                double phi = ((k + rng.Range(-0.35, 0.35)) * 2.0 * Math.PI * 0.618033988) % (2.0 * Math.PI);
                double elevation = rng.Range(0.6, 1.45);
                Vec3d axis = new Vec3d(Math.Cos(elevation) * Math.Cos(phi), Math.Sin(elevation), Math.Cos(elevation) * Math.Sin(phi));
                Vec3d right = new Vec3d(-Math.Sin(phi), 0.0, Math.Cos(phi));
                Vec3d baseP = heart + new Vec3d(rng.Range(-0.08, 0.08), rng.Range(0.0, 0.06), rng.Range(-0.08, 0.08));
                double length = rng.Range(0.55, 0.8);
                double width = rng.Range(0.34, 0.5);
                Vec3d bend = new Vec3d(0.0, -length * 0.12, 0.0);
                Vec3d center = heart;
                AddLeafCard(m, baseP, right, axis, bend, width, length, 2, 3, rng.NextDouble(), (p, n) =>
                {
                    Vec3d radial = (p - center).Normalized();
                    Vec3d oriented = n.Dot(radial) < 0.0 ? -n : n;
                    return ((oriented * 0.35) + (radial * 0.65)).Normalized();
                });
            }

            SetFlexibilityByHeight(m, 0, MinY(m), MaxY(m));
            return m;
        }

        private static double MinY(RawMesh m)
        {
            double min = double.MaxValue;
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                min = Math.Min(min, m.Vertices[i].P.Y);
            }

            return min;
        }

        private static double MaxY(RawMesh m)
        {
            double max = 1e-9;
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                max = Math.Max(max, m.Vertices[i].P.Y);
            }

            return max;
        }

        /// <summary>
        /// M_Arbol_Conifera: 5 faldas cónicas (submesh 0, follaje) y un tronco (submesh 1) de 2,4 m de alto y 1,9 m de diámetro en la
        /// base. Cada gajo de la falda es una tarjeta con su propia UV (u 0..1 de lado a lado, v 0 en el borde y 1 en la punta).
        /// Color del follaje: flexibilidad por altura; el tronco, 0. Pivote: base del tronco.
        /// </summary>
        private static RawMesh ArbolConifera()
        {
            var rng = new ForgeRandom(16103);
            var m = new RawMesh();
            double[] baseY = { 0.55, 0.95, 1.32, 1.66, 1.96 };
            double[] tipY = { 1.25, 1.55, 1.85, 2.12, ConiferHeight };
            double[] radius = { 0.95, 0.78, 0.60, 0.42, 0.26 };
            const int Gajos = 14;
            for (int tier = 0; tier < baseY.Length; tier++)
            {
                double twist = rng.Range(0.0, 2.0 * Math.PI);
                var jitter = new double[Gajos + 1];
                for (int s = 0; s < Gajos; s++)
                {
                    jitter[s] = rng.Range(0.88, 1.08);
                }

                jitter[Gajos] = jitter[0];
                double height = tipY[tier] - baseY[tier];
                for (int s = 0; s < Gajos; s++)
                {
                    double a0 = twist + (2.0 * Math.PI * s / Gajos);
                    double a1 = twist + (2.0 * Math.PI * (s + 1) / Gajos);
                    double random = rng.NextDouble();
                    int tierIndex = tier;
                    int segment = s;
                    ShapeBuilders.AddSurface(m, 1, 3, (i, j) =>
                    {
                        double t = j / 3.0;
                        double angle = i == 0 ? a0 : a1;
                        double r = radius[tierIndex] * jitter[segment + i] * (1.0 - t);
                        double y = baseY[tierIndex] + (height * Math.Pow(t, 1.3));
                        double dy = height * 1.3 * Math.Pow(Math.Max(t, 1e-3), 0.3);
                        Vec2d profileNormal = new Vec2d(dy, radius[tierIndex]).Normalized();
                        Vec3d n = new Vec3d(profileNormal.X * Math.Cos(angle), profileNormal.Y, profileNormal.X * Math.Sin(angle));
                        n = ((n * 0.6) + (Vec3d.Up * 0.4)).Normalized();
                        RawVertex v = RawVertex.At(new Vec3d(r * Math.Cos(angle), y, r * Math.Sin(angle)), n, new Vec2d(i, t));
                        v.Color = new ColorD(0.0, 0.0, 0.0, random);
                        return v;
                    });
                }
            }

            int foliageEnd = m.Vertices.Count;
            SetFlexibilityByHeight(m, 0, 0.0, ConiferHeight);
            var trunk = new List<Vec2d>
            {
                new Vec2d(0.10, 0.0), new Vec2d(0.08, 0.30), new Vec2d(0.06, 1.0), new Vec2d(0.035, 1.8), new Vec2d(0.015, 2.35), new Vec2d(0.0, ConiferHeight),
            };
            m.EnsureSubmesh(1);
            ShapeBuilders.AddLathe(m, trunk, 8, 1.0, 1);
            for (int i = foliageEnd; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                v.Color = new ColorD(0.0, 0.0, 0.0, 1.0);
                m.Vertices[i] = v;
            }

            return m;
        }

        /// <summary>
        /// M_Llama_Cruz: 3 cuadros verticales cruzados (a 0, 60 y 120 grados) de 0,5 m de ancho y 1 m de alto, de 4 x 12 divisiones.
        /// UV0 = 0..1 con v hacia arriba; UV1.x = índice del cuadro / 3. Pivote: centro de la base.
        /// </summary>
        private static RawMesh LlamaCruz()
        {
            const double Width = 0.5;
            const double Height = 1.0;
            var m = new RawMesh();
            m.HasUv1 = true;
            for (int k = 0; k < 3; k++)
            {
                double yaw = k * Math.PI / 3.0;
                Vec3d dir = new Vec3d(Math.Cos(yaw), 0.0, Math.Sin(yaw));
                Vec3d normal = new Vec3d(-Math.Sin(yaw), 0.0, Math.Cos(yaw));
                double id = k / 3.0;
                ShapeBuilders.AddSurface(m, 4, 12, (i, j) =>
                {
                    double u = i / 4.0;
                    double t = j / 12.0;
                    RawVertex v = RawVertex.At((dir * (Width * (u - 0.5))) + new Vec3d(0.0, Height * t, 0.0), normal, new Vec2d(u, t));
                    v.Uv1 = new Vec2d(id, 0.0);
                    return v;
                });
            }

            return m;
        }
    }
}
