// VFXFinal · WP-16c · contrato v1
// Primitivas geométricas puras (sin UnityEngine) sobre RawMesh: superficies paramétricas, grillas, tornos (superficies de
// revolución), cajas redondeadas, cápsulas y extrusiones de polígonos. Todas orientan los triángulos según los normales
// que se les dan, así que la cara frontal queda siempre del lado del normal.
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    public static class ShapeBuilders
    {
        /// <summary>
        /// Superficie paramétrica de (nu + 1) x (nv + 1) vértices; <paramref name="sample"/> devuelve cada vértice con
        /// su normal. Los triángulos degenerados (polos) se descartan.
        /// </summary>
        public static void AddSurface(RawMesh mesh, int nu, int nv, Func<int, int, RawVertex> sample, int submesh = 0)
        {
            int stride = nu + 1;
            int first = mesh.Vertices.Count;
            for (int j = 0; j <= nv; j++)
            {
                for (int i = 0; i <= nu; i++)
                {
                    mesh.AddVertex(sample(i, j));
                }
            }

            for (int j = 0; j < nv; j++)
            {
                for (int i = 0; i < nu; i++)
                {
                    int a = first + (j * stride) + i;
                    int b = a + 1;
                    int c = a + stride;
                    int d = c + 1;
                    mesh.AddTriangleOriented(a, b, d, submesh);
                    mesh.AddTriangleOriented(a, d, c, submesh);
                }
            }
        }

        /// <summary>Grilla plana: parte de <paramref name="origin"/> y avanza <paramref name="du"/> y <paramref name="dv"/> (vectores completos). UV0 = 0..1.</summary>
        public static void AddGrid(RawMesh mesh, Vec3d origin, Vec3d du, Vec3d dv, int nu, int nv, Vec3d normal, int submesh = 0)
        {
            AddSurface(mesh, nu, nv, (i, j) =>
            {
                double s = (double)i / nu;
                double t = (double)j / nv;
                return RawVertex.At(origin + (du * s) + (dv * t), normal, new Vec2d(s, t));
            }, submesh);
        }

        /// <summary>
        /// Superficie de revolución alrededor del eje Y. El perfil son puntos (x = radio, y = altura) de abajo hacia arriba;
        /// los normales salen de la tangente del perfil (suaves dentro de una misma llamada: para aristas duras, llamar
        /// varias veces). UV0: u alrededor (0..1 por <paramref name="uRepeat"/>), v por longitud de arco del perfil (0..1).
        /// </summary>
        public static void AddLathe(RawMesh mesh, IReadOnlyList<Vec2d> profile, int segments, double uRepeat = 1.0, int submesh = 0)
        {
            int n = profile.Count;
            if (n < 2)
            {
                return;
            }

            var normals = new Vec2d[n];
            var vCoord = new double[n];
            double total = 0.0;
            for (int k = 1; k < n; k++)
            {
                total += Vec2d.Distance(profile[k], profile[k - 1]);
            }

            double run = 0.0;
            for (int k = 0; k < n; k++)
            {
                Vec2d prev = profile[Math.Max(k - 1, 0)];
                Vec2d next = profile[Math.Min(k + 1, n - 1)];
                Vec2d tangent = next - prev;
                normals[k] = new Vec2d(tangent.Y, -tangent.X).Normalized();
                if (k > 0)
                {
                    run += Vec2d.Distance(profile[k], profile[k - 1]);
                }

                vCoord[k] = total > 1e-12 ? run / total : 0.0;
            }

            AddSurface(mesh, segments, n - 1, (i, j) =>
            {
                double angle = 2.0 * Math.PI * i / segments;
                double c = Math.Cos(angle);
                double s = Math.Sin(angle);
                Vec2d p = profile[j];
                Vec2d nr = normals[j];
                return RawVertex.At(new Vec3d(p.X * c, p.Y, p.X * s), new Vec3d(nr.X * c, nr.Y, nr.X * s),
                    new Vec2d(uRepeat * i / segments, vCoord[j]));
            }, submesh);
        }

        /// <summary>
        /// Perfil de una cápsula (o cápsula cónica) sobre el eje Y entre <paramref name="yBottom"/> y <paramref name="yTop"/>,
        /// con casquetes semiesféricos de radio <paramref name="rBottom"/> y <paramref name="rTop"/>.
        /// </summary>
        public static List<Vec2d> CapsuleProfile(double yBottom, double yTop, double rBottom, double rTop, int capSegments)
        {
            var p = new List<Vec2d>();
            for (int k = 0; k <= capSegments; k++)
            {
                double a = -0.5 * Math.PI * (1.0 - ((double)k / capSegments));
                p.Add(new Vec2d(rBottom * Math.Cos(a), yBottom + rBottom + (rBottom * Math.Sin(a))));
            }

            for (int k = 0; k <= capSegments; k++)
            {
                double a = 0.5 * Math.PI * ((double)k / capSegments);
                p.Add(new Vec2d(rTop * Math.Cos(a), yTop - rTop + (rTop * Math.Sin(a))));
            }

            // los extremos del casquete deben caer exactamente en el eje
            p[0] = new Vec2d(0.0, p[0].Y);
            p[p.Count - 1] = new Vec2d(0.0, p[p.Count - 1].Y);
            return p;
        }

        /// <summary>Esfera (o elipsoide, con <paramref name="radii"/>) centrada en <paramref name="center"/>.</summary>
        public static void AddEllipsoid(RawMesh mesh, Vec3d center, Vec3d radii, int segments, int rings, int submesh = 0)
        {
            var profile = new List<Vec2d>();
            for (int k = 0; k <= rings; k++)
            {
                double a = -0.5 * Math.PI + (Math.PI * k / rings);
                profile.Add(new Vec2d(k == 0 || k == rings ? 0.0 : Math.Cos(a), Math.Sin(a)));
            }

            int first = mesh.Vertices.Count;
            AddLathe(mesh, profile, segments, 1.0, submesh);
            for (int i = first; i < mesh.Vertices.Count; i++)
            {
                RawVertex v = mesh.Vertices[i];
                v.N = Vec3d.Multiply(v.N, new Vec3d(1.0 / radii.X, 1.0 / radii.Y, 1.0 / radii.Z)).Normalized();
                v.P = center + Vec3d.Multiply(v.P, radii);
                mesh.Vertices[i] = v;
            }
        }

        /// <summary>
        /// Caja de aristas redondeadas centrada en <paramref name="center"/> (semiejes <paramref name="half"/>), radio
        /// <paramref name="radius"/> y <paramref name="segments"/> divisiones por esquina de 45 grados. Con radio 0 es una caja.
        /// UV0 por cara: 0..1 (en la cara -Z, u crece con +X y v con +Y).
        /// </summary>
        public static void AddRoundedBox(RawMesh mesh, Vec3d center, Vec3d half, double radius, int segments, int submesh = 0)
        {
            double maxRadius = Math.Min(half.X, Math.Min(half.Y, half.Z)) * 0.999;
            double r = Math.Min(radius, maxRadius);
            int seg = r > 1e-9 ? Math.Max(1, segments) : 0;
            for (int axis = 0; axis < 3; axis++)
            {
                int ua = (axis + 1) % 3;
                int va = (axis + 2) % 3;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    double[] cu = RoundedCoords(half.Get(ua), r, seg);
                    double[] cv = RoundedCoords(half.Get(va), r, seg);
                    int ax = axis;
                    int sg = sign;
                    AddSurface(mesh, cu.Length - 1, cv.Length - 1, (i, j) =>
                    {
                        Vec3d p = Vec3d.Zero.With(ax, sg * half.Get(ax)).With(ua, cu[i]).With(va, cv[j]);
                        Vec3d normal;
                        Vec3d pos;
                        if (r > 1e-9)
                        {
                            Vec3d q = new Vec3d(
                                Clamp(p.X, half.X - r),
                                Clamp(p.Y, half.Y - r),
                                Clamp(p.Z, half.Z - r));
                            Vec3d d = p - q;
                            normal = d.Normalized();
                            pos = q + (normal * r);
                        }
                        else
                        {
                            normal = Vec3d.Zero.With(ax, sg);
                            pos = p;
                        }

                        var uv = new Vec2d((p.Get(ua) + half.Get(ua)) / (2.0 * half.Get(ua)), (p.Get(va) + half.Get(va)) / (2.0 * half.Get(va)));
                        return RawVertex.At(center + pos, normal, uv);
                    }, submesh);
                }
            }
        }

        private static double Clamp(double v, double limit) => v < -limit ? -limit : (v > limit ? limit : v);

        private static double[] RoundedCoords(double half, double r, int seg)
        {
            if (seg == 0)
            {
                return new[] { -half, half };
            }

            var c = new double[(seg + 1) * 2];
            for (int i = 0; i <= seg; i++)
            {
                c[i] = -half + (r * i / seg);
                c[seg + 1 + i] = (half - r) + (r * i / seg);
            }

            return c;
        }

        /// <summary>
        /// Prisma recto de un polígono antihorario del plano XY: tapa frontal en z = <paramref name="zNear"/> (normal -Z),
        /// tapa trasera en z = <paramref name="zFar"/> (normal +Z) y paredes con normales planos. UV0 de las tapas:
        /// <paramref name="uvOf"/> (por defecto la posición XY); de las paredes: (largo recorrido, z).
        /// </summary>
        public static void AddExtrudedPolygon(RawMesh mesh, IReadOnlyList<Vec2d> poly, double zNear, double zFar,
            Func<Vec2d, Vec2d> uvOf = null, int submesh = 0)
        {
            Func<Vec2d, Vec2d> uv = uvOf ?? (p => p);
            List<int> tris = Polygon2D.Triangulate(poly);
            int n = poly.Count;

            int front = mesh.Vertices.Count;
            for (int i = 0; i < n; i++)
            {
                mesh.AddVertex(RawVertex.At(new Vec3d(poly[i].X, poly[i].Y, zNear), new Vec3d(0.0, 0.0, -1.0), uv(poly[i])));
            }

            int back = mesh.Vertices.Count;
            for (int i = 0; i < n; i++)
            {
                mesh.AddVertex(RawVertex.At(new Vec3d(poly[i].X, poly[i].Y, zFar), new Vec3d(0.0, 0.0, 1.0), uv(poly[i])));
            }

            for (int t = 0; t + 2 < tris.Count; t += 3)
            {
                mesh.AddTriangleOriented(front + tris[t], front + tris[t + 1], front + tris[t + 2], submesh);
                mesh.AddTriangleOriented(back + tris[t], back + tris[t + 1], back + tris[t + 2], submesh);
            }

            bool ccw = Polygon2D.SignedArea(poly) >= 0.0;
            double run = 0.0;
            for (int i = 0; i < n; i++)
            {
                Vec2d a = poly[i];
                Vec2d b = poly[(i + 1) % n];
                Vec2d e = b - a;
                double len = e.Length;
                if (len < 1e-12)
                {
                    continue;
                }

                Vec2d outward = ccw ? new Vec2d(e.Y, -e.X).Normalized() : new Vec2d(-e.Y, e.X).Normalized();
                var normal = new Vec3d(outward.X, outward.Y, 0.0);
                int v0 = mesh.AddVertex(RawVertex.At(new Vec3d(a.X, a.Y, zNear), normal, new Vec2d(run, zNear)));
                int v1 = mesh.AddVertex(RawVertex.At(new Vec3d(b.X, b.Y, zNear), normal, new Vec2d(run + len, zNear)));
                int v2 = mesh.AddVertex(RawVertex.At(new Vec3d(b.X, b.Y, zFar), normal, new Vec2d(run + len, zFar)));
                int v3 = mesh.AddVertex(RawVertex.At(new Vec3d(a.X, a.Y, zFar), normal, new Vec2d(run, zFar)));
                mesh.AddTriangleOriented(v0, v1, v2, submesh);
                mesh.AddTriangleOriented(v0, v2, v3, submesh);
                run += len;
            }
        }

        /// <summary>Abanico desde el centro: un polígono convexo plano con un vértice extra en su centroide. Devuelve el índice del centro.</summary>
        public static int AddPolygonFan(RawMesh mesh, IReadOnlyList<Vec2d> poly, double z, Vec3d normal, Func<Vec2d, RawVertex, RawVertex> decorate = null)
        {
            Vec2d c = Polygon2D.Centroid(poly);
            int center = mesh.Vertices.Count;
            RawVertex cv = RawVertex.At(new Vec3d(c.X, c.Y, z), normal, new Vec2d(c.X, c.Y));
            mesh.AddVertex(decorate != null ? decorate(c, cv) : cv);
            for (int i = 0; i < poly.Count; i++)
            {
                RawVertex v = RawVertex.At(new Vec3d(poly[i].X, poly[i].Y, z), normal, new Vec2d(poly[i].X, poly[i].Y));
                mesh.AddVertex(decorate != null ? decorate(poly[i], v) : v);
            }

            for (int i = 0; i < poly.Count; i++)
            {
                mesh.AddTriangleOriented(center, center + 1 + i, center + 1 + ((i + 1) % poly.Count));
            }

            return center;
        }
    }
}
