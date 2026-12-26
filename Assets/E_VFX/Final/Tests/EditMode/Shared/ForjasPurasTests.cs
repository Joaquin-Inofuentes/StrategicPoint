// VFXFinal · WP-16c · contrato v1
// Tests de la matemática pura de las forjas (geometría 2D y 3D, mallas crudas, escritor WAV y síntesis de audio). No tocan
// UnityEngine: corren dentro de Unity (EditMode) y también sin Unity con el VfxTestRunner contra el proyecto sombra Pure.
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Editor.Shared;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode.Shared
{
    [TestFixture]
    public sealed class ForjasGeometria2DTests
    {
        [Test]
        public void Random_IsDeterministicAndInRange()
        {
            var a = new ForgeRandom(42);
            var b = new ForgeRandom(42);
            var c = new ForgeRandom(43);
            bool differs = false;
            for (int i = 0; i < 1000; i++)
            {
                double x = a.NextDouble();
                Assert.AreEqual(x, b.NextDouble(), 0.0);
                Assert.IsTrue(x >= 0.0 && x < 1.0, "fuera de [0, 1): " + x);
                if (x != c.NextDouble())
                {
                    differs = true;
                }
            }

            Assert.IsTrue(differs, "semillas distintas dieron la misma secuencia");
            var r = new ForgeRandom(7);
            for (int i = 0; i < 500; i++)
            {
                int v = r.Range(3, 9);
                Assert.IsTrue(v >= 3 && v < 9, "entero fuera de rango: " + v);
            }
        }

        [Test]
        public void Noise_IsDeterministicBoundedAndSmooth()
        {
            double min = 1.0;
            double max = 0.0;
            for (int i = 0; i < 400; i++)
            {
                double x = i * 0.137;
                double y = i * 0.071;
                double v = ForgeNoise.Value2(x, y, 5);
                Assert.AreEqual(v, ForgeNoise.Value2(x, y, 5), 0.0);
                min = Math.Min(min, v);
                max = Math.Max(max, v);
                double f = ForgeNoise.Fbm3(x, y, 0.5, 9, 4);
                Assert.IsTrue(f >= 0.0 && f <= 1.0, "fbm fuera de [0, 1]: " + f);
                double step = Math.Abs(ForgeNoise.Value2(x + 1e-4, y, 5) - v);
                Assert.Less(step, 0.01, "el ruido no es continuo");
            }

            Assert.Less(min, 0.2);
            Assert.Greater(max, 0.8);
            Assert.AreNotEqual(ForgeNoise.Value2(0.3, 0.3, 1), ForgeNoise.Value2(0.3, 0.3, 2));
        }

        [Test]
        public void Polygon_AreaCentroidAndConvexity()
        {
            List<Vec2d> rect = Polygon2D.Rect(-2.0, 0.0, 2.0, 3.0);
            Assert.AreEqual(12.0, Polygon2D.Area(rect), 1e-12);
            Assert.AreEqual(12.0, Polygon2D.SignedArea(rect), 1e-12);
            Vec2d c = Polygon2D.Centroid(rect);
            Assert.AreEqual(0.0, c.X, 1e-12);
            Assert.AreEqual(1.5, c.Y, 1e-12);
            Assert.IsTrue(Polygon2D.IsConvex(rect));
            Assert.IsFalse(Polygon2D.IsConvex(Polygon2D.PolylineOutline(new List<Vec2d> { new Vec2d(0, 0), new Vec2d(1, -1), new Vec2d(2, 1) }, 0.1)));
            Assert.Greater(Polygon2D.Compactness(rect), 0.5);
        }

        [Test]
        public void Split_KeepsAreaAndSharesCutPoints()
        {
            List<Vec2d> rect = Polygon2D.Rect(0.0, 0.0, 4.0, 2.0);
            List<Vec2d> pos;
            List<Vec2d> neg;
            bool ok = Polygon2D.Split(rect, new Vec2d(1.3, 0.7), new Vec2d(0.6, 0.8), 1e-6, out pos, out neg);
            Assert.IsTrue(ok);
            Assert.AreEqual(8.0, Polygon2D.Area(pos) + Polygon2D.Area(neg), 1e-9);
            Assert.IsTrue(Polygon2D.IsConvex(pos));
            Assert.IsTrue(Polygon2D.IsConvex(neg));
            int shared = 0;
            for (int i = 0; i < pos.Count; i++)
            {
                for (int j = 0; j < neg.Count; j++)
                {
                    if (pos[i].X == neg[j].X && pos[i].Y == neg[j].Y)
                    {
                        shared++;
                    }
                }
            }

            Assert.AreEqual(2, shared, "las dos mitades deben compartir exactamente los dos puntos de corte");
            Assert.IsFalse(Polygon2D.Split(rect, new Vec2d(10.0, 10.0), new Vec2d(1.0, 0.0), 1e-6, out pos, out neg), "una recta fuera no corta");
        }

        [TestCase(40, 11)]
        [TestCase(24, 12)]
        [TestCase(8, 13)]
        public void Subdivide_GivesExactCountConvexAndCoversOutline(int pieces, int seed)
        {
            List<Vec2d> rect = Polygon2D.Rect(-1.0, -0.75, 1.0, 0.75);
            List<List<Vec2d>> polys = Polygon2D.SubdivideRandom(rect, pieces, new ForgeRandom(seed));
            Assert.AreEqual(pieces, polys.Count);
            double total = 0.0;
            for (int i = 0; i < polys.Count; i++)
            {
                Assert.IsTrue(Polygon2D.IsConvex(polys[i]), "polígono " + i + " no es convexo");
                total += Polygon2D.Area(polys[i]);
            }

            Assert.AreEqual(Polygon2D.Area(rect), total, 1e-9);

            List<List<Vec2d>> again = Polygon2D.SubdivideRandom(rect, pieces, new ForgeRandom(seed));
            Assert.AreEqual(polys.Count, again.Count);
            for (int i = 0; i < polys.Count; i++)
            {
                Assert.AreEqual(polys[i].Count, again[i].Count);
                for (int k = 0; k < polys[i].Count; k++)
                {
                    Assert.AreEqual(polys[i][k].X, again[i][k].X, 0.0);
                    Assert.AreEqual(polys[i][k].Y, again[i][k].Y, 0.0);
                }
            }
        }

        [Test]
        public void TJunctions_AreResolvedSoNeighboursShareEdges()
        {
            var rect = Polygon2D.Rect(-1.0, -0.75, 1.0, 0.75);
            List<List<Vec2d>> polys = Polygon2D.SubdivideRandom(rect, 40, new ForgeRandom(5), 0.2, 0.35);
            Polygon2D.FixTJunctions(polys);
            double total = 0.0;
            var edges = new Dictionary<string, int>();
            Func<Vec2d, string> key = p => Math.Round(p.X * 1e6) + "," + Math.Round(p.Y * 1e6);
            for (int i = 0; i < polys.Count; i++)
            {
                total += Polygon2D.Area(polys[i]);
                Assert.IsTrue(Polygon2D.IsConvex(polys[i]), "el polígono " + i + " dejó de ser convexo");
                for (int k = 0; k < polys[i].Count; k++)
                {
                    Vec2d a = polys[i][k];
                    Vec2d b = polys[i][(k + 1) % polys[i].Count];
                    string e = key(a) + ">" + key(b);
                    edges[e] = edges.TryGetValue(e, out int n) ? n + 1 : 1;
                }
            }

            Assert.AreEqual(3.0, total, 1e-9);
            foreach (KeyValuePair<string, int> e in edges)
            {
                string[] parts = e.Key.Split('>');
                bool onBoundary = OnOutline(parts[0]) && OnOutline(parts[1]) && SameSide(parts[0], parts[1]);
                if (!onBoundary)
                {
                    Assert.IsTrue(edges.ContainsKey(parts[1] + ">" + parts[0]), "la arista " + e.Key + " no tiene la contraria en el vecino (unión en T)");
                }
            }
        }

        private static bool OnOutline(string key)
        {
            string[] xy = key.Split(',');
            double x = double.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture) / 1e6;
            double y = double.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture) / 1e6;
            return Math.Abs(Math.Abs(x) - 1.0) < 1e-5 || Math.Abs(Math.Abs(y) - 0.75) < 1e-5;
        }

        private static bool SameSide(string a, string b)
        {
            string[] pa = a.Split(',');
            string[] pb = b.Split(',');
            return pa[0] == pb[0] || pa[1] == pb[1];
        }

        [Test]
        public void Triangulate_CoversConcavePolygonsExactly()
        {
            var shapes = new List<List<Vec2d>>
            {
                MeshForge.TildeOutline(),
                MeshForge.CruzOutline(),
                MeshForge.GuionOutline(),
                new List<Vec2d> { new Vec2d(0, 0), new Vec2d(2, 0), new Vec2d(2, 1), new Vec2d(1, 1), new Vec2d(1, 2), new Vec2d(0, 2) },
                new List<Vec2d> { new Vec2d(0, 0), new Vec2d(1, 0), new Vec2d(2, 0), new Vec2d(2, 1), new Vec2d(0, 1) },
            };
            for (int s = 0; s < shapes.Count; s++)
            {
                List<Vec2d> poly = shapes[s];
                List<int> tris = Polygon2D.Triangulate(poly);
                Assert.AreEqual((poly.Count - 2) * 3, tris.Count, "forma " + s + ": cantidad de triángulos");
                double area = 0.0;
                for (int t = 0; t < tris.Count; t += 3)
                {
                    Vec2d a = poly[tris[t]];
                    Vec2d b = poly[tris[t + 1]];
                    Vec2d c = poly[tris[t + 2]];
                    double signed = (b - a).Cross(c - a) * 0.5;
                    Assert.Greater(signed, 0.0, "forma " + s + ": triángulo con giro invertido");
                    area += signed;
                }

                Assert.AreEqual(Polygon2D.Area(poly), area, 1e-9, "forma " + s);
            }
        }

        [Test]
        public void PolylineOutline_IsCounterClockwiseWithRightArea()
        {
            List<Vec2d> bar = Polygon2D.PolylineOutline(new List<Vec2d> { new Vec2d(0, 0), new Vec2d(3, 0) }, 0.25);
            Assert.AreEqual(4, bar.Count);
            Assert.AreEqual(1.5, Polygon2D.SignedArea(bar), 1e-12);
            List<Vec2d> bent = Polygon2D.PolylineOutline(new List<Vec2d> { new Vec2d(0, 0), new Vec2d(1, 0), new Vec2d(1, 1) }, 0.1);
            Assert.Greater(Polygon2D.SignedArea(bent), 0.0);
            Assert.AreEqual(6, bent.Count);
        }
    }

    [TestFixture]
    public sealed class ForjasMallasPurasTests
    {
        private readonly Dictionary<string, RawMesh> _meshes = new Dictionary<string, RawMesh>();
        private IReadOnlyList<WallPiece> _pieces;

        [OneTimeSetUp]
        public void BuildEverything()
        {
            List<RawMesh> all = MeshForge.BuildAll();
            for (int i = 0; i < all.Count; i++)
            {
                _meshes[all[i].Name] = all[i];
            }

            _pieces = MeshForge.WallPieces();
        }

        private RawMesh M(string name)
        {
            RawMesh m;
            Assert.IsTrue(_meshes.TryGetValue(name, out m), "no existe la malla " + name);
            return m;
        }

        private static void AssertSize(RawMesh m, double sx, double sy, double sz, double tolerance, string label)
        {
            Vec3d s = m.Size;
            Assert.AreEqual(sx, s.X, tolerance, label + " ancho");
            Assert.AreEqual(sy, s.Y, tolerance, label + " alto");
            Assert.AreEqual(sz, s.Z, tolerance, label + " profundidad");
        }

        // ------------------------------------------------------------------ catálogo y validez

        [Test]
        public void Catalog_HasEveryRequiredMeshAndNoDuplicates()
        {
            string[] required =
            {
                "M_Tarima", "M_Fondo", "M_Placa", "M_Icono_Tilde", "M_Icono_Cruz", "M_Icono_Guion", "M_Muro_Panel",
                "M_Muro_Prefracturado", "M_Vidrio_Esquirlas", "M_Terreno_Parche", "M_Pasto_Mata", "M_Arbusto",
                "M_Arbol_Conifera", "M_Llama_Cruz", "M_Escombro_Concreto_A", "M_Escombro_Concreto_B", "M_Escombro_Concreto_C",
                "M_Astilla_Madera", "M_Terron_Tierra", "M_Esquirla_Metal", "M_Soldado_Maniqui_Cabeza", "M_Soldado_Maniqui_Torso",
                "M_Soldado_Maniqui_Pelvis", "M_Soldado_Maniqui_Brazo", "M_Soldado_Maniqui_Antebrazo", "M_Soldado_Maniqui_Muslo",
                "M_Soldado_Maniqui_Pierna", "M_Soldado_Maniqui_Casco", "M_Granada", "M_Proyectil", "M_Crater", "M_Trazadora",
                "M_Barril", "M_Cajon", "M_Saco_Arena", "M_Quad", "M_Muro_Prefracturado_E1_03",
            };
            for (int i = 0; i < required.Length; i++)
            {
                Assert.IsTrue(_meshes.ContainsKey(required[i]), "falta " + required[i]);
            }

            IReadOnlyList<string> names = MeshForge.AllNames();
            Assert.AreEqual(36 + MeshForge.WallPieceCount, names.Count);
            var set = new HashSet<string>(names);
            Assert.AreEqual(names.Count, set.Count, "nombres repetidos");
            Assert.AreEqual(names.Count, _meshes.Count);
            Assert.Throws<ArgumentException>(() => MeshForge.BuildRaw("M_NoExiste"));
        }

        [Test]
        public void EveryMesh_IsValidWithUnitNormalsFiniteTangentsAndConsistentWinding()
        {
            foreach (KeyValuePair<string, RawMesh> kv in _meshes)
            {
                RawMesh m = kv.Value;
                Assert.IsNull(m.Validate(), kv.Key + ": " + m.Validate());
                Assert.Greater(m.TriangleCount, 0, kv.Key);
                Assert.AreEqual(0.0, m.InconsistentWindingFraction(), 0.0, kv.Key + ": triángulos con giro contrario al normal");
                for (int i = 0; i < m.Vertices.Count; i++)
                {
                    RawVertex v = m.Vertices[i];
                    Assert.AreEqual(1.0, v.T.Length, 1e-4, kv.Key + " tangente " + i);
                    Assert.AreEqual(0.0, v.T.Dot(v.N), 1e-3, kv.Key + " tangente no ortogonal al normal " + i);
                    Assert.IsTrue(v.TW == 1.0 || v.TW == -1.0, kv.Key + " signo de tangente");
                    Assert.IsTrue(!double.IsNaN(v.Uv0.X + v.Uv0.Y), kv.Key + " UV0 NaN");
                    Assert.IsTrue(!double.IsNaN(v.Uv1.X + v.Uv1.Y + v.Uv2.X + v.Uv2.Y), kv.Key + " UV NaN");
                    Assert.IsTrue(v.Color.R >= 0.0 && v.Color.R <= 1.0 && v.Color.A >= 0.0 && v.Color.A <= 1.0, kv.Key + " color fuera de rango");
                }
            }
        }

        [Test]
        public void Meshes_AreDeterministic()
        {
            string[] names = { "M_Vidrio_Esquirlas", "M_Terreno_Parche", "M_Arbol_Conifera", "M_Escombro_Concreto_B", "M_Muro_Prefracturado_E2_05" };
            for (int n = 0; n < names.Length; n++)
            {
                RawMesh a = M(names[n]);
                RawMesh b = MeshForge.BuildRaw(names[n]);
                Assert.AreEqual(a.Vertices.Count, b.Vertices.Count, names[n]);
                Assert.AreEqual(a.TriangleCount, b.TriangleCount, names[n]);
                for (int i = 0; i < a.Vertices.Count; i++)
                {
                    Assert.AreEqual(a.Vertices[i].P.X, b.Vertices[i].P.X, 0.0, names[n]);
                    Assert.AreEqual(a.Vertices[i].P.Y, b.Vertices[i].P.Y, 0.0, names[n]);
                    Assert.AreEqual(a.Vertices[i].P.Z, b.Vertices[i].P.Z, 0.0, names[n]);
                }
            }
        }

        [Test]
        public void ClosedMeshes_AreWatertightWithPositiveVolume()
        {
            var closed = new List<string>
            {
                "M_Tarima", "M_Fondo", "M_Placa", "M_Cajon", "M_Escombro_Concreto_A", "M_Escombro_Concreto_B", "M_Escombro_Concreto_C",
                "M_Astilla_Madera", "M_Esquirla_Metal", "M_Terron_Tierra", "M_Saco_Arena", "M_Barril", "M_Proyectil",
                "M_Icono_Tilde", "M_Icono_Cruz", "M_Icono_Guion", "M_Soldado_Maniqui_Pelvis", "M_Soldado_Maniqui_Torso",
                "M_Soldado_Maniqui_Cabeza", "M_Soldado_Maniqui_Brazo", "M_Soldado_Maniqui_Antebrazo", "M_Soldado_Maniqui_Muslo",
                "M_Soldado_Maniqui_Pierna",
            };
            for (int i = 0; i < _pieces.Count; i++)
            {
                closed.Add(_pieces[i].Name);
            }

            for (int i = 0; i < closed.Count; i++)
            {
                RawMesh m = M(closed[i]);
                string why;
                Assert.IsTrue(IsWatertight(m, out why), closed[i] + ": " + why);
                Assert.Greater(m.SignedVolume(), 1e-9, closed[i] + ": volumen no positivo (caras hacia adentro)");
            }
        }

        private static bool IsWatertight(RawMesh m, out string why)
        {
            var ids = new Dictionary<string, int>();
            Func<Vec3d, int> id = p =>
            {
                string key = (long)Math.Round(p.X * 1e5) + "," + (long)Math.Round(p.Y * 1e5) + "," + (long)Math.Round(p.Z * 1e5);
                int v;
                if (!ids.TryGetValue(key, out v))
                {
                    v = ids.Count;
                    ids[key] = v;
                }

                return v;
            };
            var edges = new Dictionary<long, int>();
            for (int s = 0; s < m.SubmeshCount; s++)
            {
                IReadOnlyList<int> idx = m.Indices(s);
                for (int t = 0; t + 2 < idx.Count; t += 3)
                {
                    int a = id(m.Vertices[idx[t]].P);
                    int b = id(m.Vertices[idx[t + 1]].P);
                    int c = id(m.Vertices[idx[t + 2]].P);
                    if (a == b || b == c || a == c)
                    {
                        continue;
                    }

                    AddEdge(edges, a, b);
                    AddEdge(edges, b, c);
                    AddEdge(edges, c, a);
                }
            }

            foreach (KeyValuePair<long, int> e in edges)
            {
                if (e.Value != 2)
                {
                    why = "arista " + (e.Key >> 32) + "-" + (e.Key & 0xFFFFFFFF) + " usada " + e.Value + " veces (abierta o repetida)";
                    return false;
                }
            }

            why = string.Empty;
            return true;
        }

        private static void AddEdge(Dictionary<long, int> edges, int a, int b)
        {
            long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
            edges[key] = edges.TryGetValue(key, out int n) ? n + 1 : 1;
        }

        // ------------------------------------------------------------------ medidas de utilería

        [Test]
        public void Props_HaveTheExpectedSizesAndPivots()
        {
            AssertSize(M("M_Quad"), 1.0, 1.0, 0.0, 1e-6, "M_Quad");
            AssertSize(M("M_Tarima"), 6.0, 0.3, 6.0, 1e-6, "M_Tarima");
            Assert.AreEqual(0.0, MinOf(M("M_Tarima")).Y, 1e-9);
            Assert.AreEqual(0.3, MaxOf(M("M_Tarima")).Y, 1e-9);
            AssertSize(M("M_Fondo"), 6.0, 3.5, 0.06, 1e-6, "M_Fondo");
            Assert.AreEqual(0.0, MinOf(M("M_Fondo")).Y, 1e-9);
            AssertSize(M("M_Placa"), 1.6, 1.0, 0.05, 1e-6, "M_Placa");
            AssertSize(M("M_Cajon"), 0.7, 0.5, 0.5, 1e-6, "M_Cajon");
            Assert.AreEqual(0.0, MinOf(M("M_Cajon")).Y, 1e-9);
            AssertSize(M("M_Barril"), 0.65, 0.9, 0.65, 0.02, "M_Barril");
            Assert.AreEqual(0.0, MinOf(M("M_Barril")).Y, 1e-9);
            AssertSize(M("M_Saco_Arena"), 0.6, 0.155, 0.34, 0.03, "M_Saco_Arena");
            Assert.AreEqual(0.0, MinOf(M("M_Saco_Arena")).Y, 1e-6);
            AssertSize(M("M_Granada"), 0.087, 0.11, 0.08, 0.02, "M_Granada");
            AssertSize(M("M_Proyectil"), 0.42, 0.42, 0.9, 0.02, "M_Proyectil");
            Assert.AreEqual(0.45, MaxOf(M("M_Proyectil")).Z, 1e-6, "la punta del proyectil debe estar en +Z");
        }

        [Test]
        public void Icons_AreFlatInXyAndAboutOneCentimetreThick()
        {
            string[] names = { "M_Icono_Tilde", "M_Icono_Cruz", "M_Icono_Guion" };
            for (int i = 0; i < names.Length; i++)
            {
                RawMesh m = M(names[i]);
                Vec3d s = m.Size;
                Assert.AreEqual(0.01, s.Z, 1e-9, names[i] + " espesor");
                Assert.IsTrue(s.X > 0.05 && s.X <= 0.1 + 1e-9, names[i] + " ancho " + s.X);
                Assert.IsTrue(s.Y > 0.015 && s.Y <= 0.1 + 1e-9, names[i] + " alto " + s.Y);
                Vec3d c = m.BoundsCenter;
                Assert.AreEqual(0.0, c.Z, 1e-9);
                int front = 0;
                for (int v = 0; v < m.Vertices.Count; v++)
                {
                    if (m.Vertices[v].N.Z < -0.99)
                    {
                        front++;
                    }
                }

                Assert.Greater(front, 2, names[i] + " sin cara frontal hacia -Z");
            }
        }

        [Test]
        public void WallPanel_Is3By2Point2With32By24Divisions()
        {
            RawMesh m = M("M_Muro_Panel");
            AssertSize(m, 3.0, 2.2, 0.0, 1e-9, "M_Muro_Panel");
            Assert.AreEqual(33 * 25, m.Vertices.Count);
            Assert.AreEqual(32 * 24 * 2, m.TriangleCount);
            Assert.AreEqual(-1.5, MinOf(m).X, 1e-9);
            Assert.AreEqual(0.0, MinOf(m).Y, 1e-9);
            Assert.AreEqual(3.0 * 2.2, m.SurfaceArea(), 1e-9);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                Assert.AreEqual(-1.0, m.Vertices[i].N.Z, 1e-12);
                Assert.IsTrue(m.Vertices[i].Uv0.X >= 0.0 && m.Vertices[i].Uv0.X <= 1.0 && m.Vertices[i].Uv0.Y >= 0.0 && m.Vertices[i].Uv0.Y <= 1.0);
            }
        }

        [Test]
        public void Flame_IsThreeCrossedQuadsWithVUp()
        {
            RawMesh m = M("M_Llama_Cruz");
            Assert.AreEqual(3 * 5 * 13, m.Vertices.Count);
            Assert.AreEqual(3 * 4 * 12 * 2, m.TriangleCount);
            AssertSize(m, 0.5, 1.0, 0.5 * Math.Sin(Math.PI / 3.0), 1e-9, "M_Llama_Cruz");
            Assert.AreEqual(0.0, MinOf(m).Y, 1e-9);
            Assert.AreEqual(1.0, MaxOf(m).Y, 1e-9);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                Assert.AreEqual(v.P.Y, v.Uv0.Y, 1e-9, "v debe crecer hacia arriba");
                Assert.AreEqual(0.0, v.N.Y, 1e-12);
            }
        }

        [Test]
        public void Tracer_IsTwoCrossedQuadsAlongPlusZ()
        {
            RawMesh m = M("M_Trazadora");
            Assert.AreEqual(0.0, MinOf(m).Z, 1e-12);
            Assert.AreEqual(1.0, MaxOf(m).Z, 1e-12);
            Assert.AreEqual(0.06, m.Size.X, 1e-9);
            Assert.AreEqual(0.06, m.Size.Y, 1e-9);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                Assert.AreEqual(m.Vertices[i].P.Z, m.Vertices[i].Uv0.X, 1e-12, "UV.x debe ir a lo largo (z)");
            }
        }

        // ------------------------------------------------------------------ terreno y cráter

        [Test]
        public void Terrain_Is6By6WithHillsUpTo1Point2AndCorrectNormals()
        {
            RawMesh m = M("M_Terreno_Parche");
            Assert.AreEqual(6.0, m.Size.X, 1e-9);
            Assert.AreEqual(6.0, m.Size.Z, 1e-9);
            Assert.AreEqual(129 * 129, m.Vertices.Count);
            Assert.AreEqual(128 * 128 * 2, m.TriangleCount);
            double max = MaxOf(m).Y;
            Assert.IsTrue(max > 1.05 && max <= 1.2 + 1e-9, "altura máxima " + max);
            Assert.GreaterOrEqual(MinOf(m).Y, -1e-9);
            double steepest = 1.0;
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                Assert.AreEqual(MeshForge.TerrainHeight(v.P.X, v.P.Z), v.P.Y, 1e-9);
                Assert.Greater(v.N.Y, 0.0, "normal hacia abajo");
                steepest = Math.Min(steepest, v.N.Y);
            }

            Assert.Less(steepest, 0.7, "debe haber una pendiente de más de 45 grados para la capa de roca");

            // los normales coinciden con los de las caras vecinas (promedio de las caras que tocan cada vértice interior)
            IReadOnlyList<int> idx = m.Indices(0);
            var sum = new Vec3d[m.Vertices.Count];
            for (int t = 0; t + 2 < idx.Count; t += 3)
            {
                Vec3d a = m.Vertices[idx[t]].P;
                Vec3d face = (m.Vertices[idx[t + 1]].P - a).Cross(m.Vertices[idx[t + 2]].P - a);
                for (int k = 0; k < 3; k++)
                {
                    sum[idx[t + k]] = sum[idx[t + k]] + face;
                }
            }

            for (int i = 0; i < m.Vertices.Count; i++)
            {
                double dot = sum[i].Normalized().Dot(m.Vertices[i].N);
                Assert.Greater(dot, 0.995, "normal del vértice " + i + " lejos de las caras que lo rodean (" + dot + ")");
            }

            Assert.AreEqual(0.0, MeshForge.TerrainHeight(3.0, 0.0), 1e-9);
            Assert.AreEqual(0.0, MeshForge.TerrainHeight(-3.0, 2.0), 1e-9);
        }

        [Test]
        public void Crater_IsADiscWithA12CentimetreRimAtThreeQuarters()
        {
            RawMesh m = M("M_Crater");
            Assert.AreEqual(2.0, m.Size.X, 1e-6);
            Assert.AreEqual(2.0, m.Size.Z, 1e-6);
            Assert.AreEqual(MeshForge.CraterRimHeight, MaxOf(m).Y, 0.004);
            Assert.AreEqual(MeshForge.CraterRimHeight, MeshForge.CraterHeight(0.75), 0.002);
            Assert.AreEqual(0.0, MeshForge.CraterHeight(1.0), 1e-12);
            double best = 0.0;
            double bestR = 0.0;
            for (int i = 0; i <= 1000; i++)
            {
                double r = i / 1000.0;
                double h = MeshForge.CraterHeight(r);
                if (h > best)
                {
                    best = h;
                    bestR = r;
                }
            }

            Assert.AreEqual(0.75, bestR, 0.02, "el máximo del anillo debe estar en r = 0,75");
            Assert.Less(MeshForge.CraterHeight(0.0), 0.0, "el centro debe estar apenas hundido");
            Assert.IsTrue(m.HasUv1);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                double r = Math.Sqrt((v.P.X * v.P.X) + (v.P.Z * v.P.Z));
                Assert.AreEqual(r, v.Uv1.X, 1e-9, "UV1.x = radio");
                Assert.AreEqual(0.5 + (0.5 * v.P.X), v.Uv0.X, 1e-9, "UV0 planar centrada en 0,5");
                Assert.Greater(v.N.Y, 0.5);
            }
        }

        // ------------------------------------------------------------------ vidrio

        [Test]
        public void GlassShards_AreFortyConvexPolygonsThatCoverThePane()
        {
            List<List<Vec2d>> polys = MeshForge.GlassShardPolygons();
            Assert.AreEqual(40, polys.Count);
            double area = 0.0;
            for (int i = 0; i < polys.Count; i++)
            {
                Assert.IsTrue(Polygon2D.IsConvex(polys[i]), "esquirla " + i + " no convexa");
                area += Polygon2D.Area(polys[i]);
            }

            Assert.AreEqual(2.0 * 1.5, area, 3.0 * 0.01, "las esquirlas deben cubrir el paño (1 % de tolerancia)");

            RawMesh m = M("M_Vidrio_Esquirlas");
            Assert.AreEqual(3.0, m.SurfaceArea(), 3.0 * 0.01, "área de los triángulos");
            AssertSize(m, 2.0, 1.5, 0.0, 1e-9, "M_Vidrio_Esquirlas");
            Assert.IsTrue(m.HasUv1 && m.HasUv2 && m.HasColor);
        }

        [Test]
        public void GlassShards_CarryCentreEdgeDistanceAndPerShardColour()
        {
            RawMesh m = M("M_Vidrio_Esquirlas");
            var shardOf = new Dictionary<string, int>();
            int centres = 0;
            int borders = 0;
            var colours = new HashSet<string>();
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                Assert.AreEqual(-1.0, v.N.Z, 1e-12);
                Assert.IsTrue(v.Uv2.X >= 0.0 && v.Uv2.X <= 1.0, "UV3.x fuera de [0, 1]");
                Assert.IsTrue(v.Uv1.X > 0.0 && v.Uv1.X < 1.0 && v.Uv1.Y > 0.0 && v.Uv1.Y < 1.0, "centro fuera del paño");
                Assert.AreEqual((v.P.X / 2.0) + 0.5, v.Uv0.X, 1e-9);
                Assert.AreEqual((v.P.Y / 1.5) + 0.5, v.Uv0.Y, 1e-9);
                if (v.Uv2.X > 0.999)
                {
                    centres++;
                    Assert.AreEqual((v.P.X / 2.0) + 0.5, v.Uv1.X, 1e-9, "el vértice central debe estar en el centro que guarda UV2");
                }
                else if (v.Uv2.X < 1e-9)
                {
                    borders++;
                }

                colours.Add(v.Color.R.ToString("R") + v.Color.G.ToString("R"));
                string key = v.Uv1.X.ToString("R") + "," + v.Uv1.Y.ToString("R");
                int id;
                if (!shardOf.TryGetValue(key, out id))
                {
                    shardOf[key] = shardOf.Count;
                }
            }

            Assert.AreEqual(40, shardOf.Count, "40 esquirlas, cada una con su centro");
            Assert.AreEqual(40, centres);
            Assert.Greater(borders, 40 * 3);
            Assert.AreEqual(40, colours.Count, "un color por esquirla");
        }

        // ------------------------------------------------------------------ muro prefracturado

        [Test]
        public void PrefracturedWall_Has24PiecesInThreeStagesThatSumTheVolume()
        {
            Assert.AreEqual(24, _pieces.Count);
            int e1 = 0;
            int e2 = 0;
            int e3 = 0;
            double volume = 0.0;
            double area = 0.0;
            var names = new HashSet<string>();
            for (int i = 0; i < _pieces.Count; i++)
            {
                WallPiece p = _pieces[i];
                Assert.AreEqual(i, p.Index);
                Assert.IsTrue(names.Add(p.Name), "nombre repetido " + p.Name);
                Assert.IsTrue(p.Name.StartsWith("M_Muro_Prefracturado_E" + p.Stage + "_"), p.Name);
                Assert.IsTrue(p.Name.EndsWith("_" + i.ToString("00")), p.Name);
                Assert.IsTrue(Polygon2D.IsConvex(p.Polygon), p.Name + " no es convexa");
                if (i > 0)
                {
                    Assert.GreaterOrEqual(p.Stage, _pieces[i - 1].Stage, "las piezas van ordenadas por etapa");
                }

                if (p.Stage == 1)
                {
                    e1++;
                }
                else if (p.Stage == 2)
                {
                    e2++;
                }
                else
                {
                    e3++;
                }

                RawMesh m = M(p.Name);
                volume += m.SignedVolume();
                area += p.Area;
                Vec3d c = m.BoundsCenter;
                Assert.AreEqual(0.3, m.Size.Z, 1e-9, p.Name + " espesor");
                Assert.AreEqual(0.0, c.Z, 1e-9);
            }

            Assert.AreEqual(4, e1);
            Assert.AreEqual(8, e2);
            Assert.AreEqual(12, e3);
            Assert.GreaterOrEqual(e1 / 24.0, 0.10, "etapa 1: al menos 10 % de las piezas");
            Assert.AreEqual(4.0 * 3.0 * 0.3, volume, 3.6 * 0.01, "las piezas deben sumar el volumen del muro");
            Assert.AreEqual(12.0, area, 0.12);
        }

        [Test]
        public void PrefracturedWall_FirstStageIsEdgeOrTopAndCentresMatchTheMeshes()
        {
            Func<WallPiece, double> edge = p => Math.Min(2.0 - Math.Abs(p.Center.X), 3.0 - p.Center.Y);
            double worstFirst = 0.0;
            double bestLast = double.MaxValue;
            for (int i = 0; i < _pieces.Count; i++)
            {
                if (_pieces[i].Stage == 1)
                {
                    worstFirst = Math.Max(worstFirst, edge(_pieces[i]));
                }
                else if (_pieces[i].Stage == 3)
                {
                    bestLast = Math.Min(bestLast, edge(_pieces[i]));
                }
            }

            Assert.LessOrEqual(worstFirst, bestLast, "las piezas de etapa 1 deben estar más cerca del borde o de lo alto que las de etapa 3");

            // la malla de cada pieza está centrada en su centroide; el muro entero es la unión de todas
            RawMesh whole = M("M_Muro_Prefracturado");
            AssertSize(whole, 4.0, 3.0, 0.3, 1e-9, "M_Muro_Prefracturado");
            Assert.AreEqual(-2.0, MinOf(whole).X, 1e-9);
            Assert.AreEqual(0.0, MinOf(whole).Y, 1e-9);
            double v = 0.0;
            for (int i = 0; i < _pieces.Count; i++)
            {
                v += M(_pieces[i].Name).Vertices.Count;
            }

            Assert.AreEqual((int)v, whole.Vertices.Count);
            Assert.AreEqual(3.6, whole.SignedVolume(), 3.6 * 0.01);
        }

        [Test]
        public void PrefracturedWall_JsonDescribesEveryPiece()
        {
            string json = MeshForge.WallPiecesJson();
            Assert.IsTrue(json.StartsWith("{"));
            Assert.IsTrue(json.Contains("\"pieces\""));
            for (int i = 0; i < _pieces.Count; i++)
            {
                Assert.IsTrue(json.Contains("\"name\": \"" + _pieces[i].Name + "\""), "falta " + _pieces[i].Name);
            }

            for (int i = 1; i + 1 < json.Length; i++)
            {
                Assert.IsFalse(json[i] == ',' && char.IsDigit(json[i - 1]) && char.IsDigit(json[i + 1]), "coma decimal en el JSON (posición " + i + ")");
            }
        }

        // ------------------------------------------------------------------ escombros

        [Test]
        public void Debris_AreConvexChunksOfTheRightSize()
        {
            for (int v = 0; v < 3; v++)
            {
                ConvexPolyhedron poly = MeshForge.ConcreteChunk(v);
                Assert.IsTrue(poly.IsConvex(), "escombro " + v + " no convexo");
                Assert.Greater(poly.Volume(), 0.001);
                RawMesh m = M("M_Escombro_Concreto_" + (char)('A' + v));
                Assert.AreEqual(poly.Volume(), m.SignedVolume(), poly.Volume() * 0.01);
                Vec3d s = m.Size;
                Assert.IsTrue(s.X > 0.1 && s.X < 0.45 && s.Y > 0.08 && s.Y < 0.45 && s.Z > 0.08 && s.Z < 0.45, "tamaño " + s);
                Assert.AreEqual(0.0, poly.VertexAverage().Length, 1e-9);
            }

            ConvexPolyhedron splinter = MeshForge.WoodSplinter();
            Assert.IsTrue(splinter.IsConvex());
            Vec3d ss = M("M_Astilla_Madera").Size;
            Assert.IsTrue(ss.X > 0.25 && ss.X < 0.4 && ss.Y < 0.06 && ss.Z < 0.04, "astilla " + ss);
            ConvexPolyhedron metal = MeshForge.MetalShard();
            Assert.IsTrue(metal.IsConvex());
            Vec3d ms = M("M_Esquirla_Metal").Size;
            Assert.AreEqual(0.012, ms.Z, 1e-9);
            Assert.IsTrue(ms.X > 0.08 && ms.X < 0.22 && ms.Y > 0.05 && ms.Y < 0.12, "esquirla " + ms);
            Vec3d ts = M("M_Terron_Tierra").Size;
            Assert.IsTrue(ts.X > 0.15 && ts.X < 0.34 && ts.Y > 0.12 && ts.Y < 0.27, "terrón " + ts);
        }

        [Test]
        public void ConvexPolyhedron_ClipKeepsTheCorrectHalf()
        {
            ConvexPolyhedron cube = ConvexPolyhedron.Box(new Vec3d(1.0, 1.0, 1.0));
            Assert.AreEqual(8.0, cube.Volume(), 1e-9);
            cube.Clip(new Vec3d(1.0, 0.0, 0.0), 0.0);
            Assert.AreEqual(4.0, cube.Volume(), 1e-9);
            Assert.IsTrue(cube.IsConvex());
            Assert.AreEqual(6, cube.Faces.Count);
            cube.Clip(new Vec3d(1.0, 1.0, 1.0), 0.0);
            Assert.Less(cube.Volume(), 4.0);
            Assert.Greater(cube.Volume(), 0.5);
            Assert.IsTrue(cube.IsConvex());
        }

        // ------------------------------------------------------------------ maniquí

        [Test]
        public void Mannequin_StandsAbout1Point8MetresWithFeetOnTheGround()
        {
            double top = MaxOf(M("M_Soldado_Maniqui_Casco")).Y + MannequinLayout.NeckHeight;
            Assert.IsTrue(top > 1.72 && top < 1.88, "altura con casco " + top);
            double headTop = MaxOf(M("M_Soldado_Maniqui_Cabeza")).Y + MannequinLayout.NeckHeight;
            Assert.Less(headTop, top, "el casco debe sobresalir de la cabeza");
            double soleY = MannequinLayout.KneeHeight + MinOf(M("M_Soldado_Maniqui_Pierna")).Y;
            Assert.AreEqual(0.0, soleY, 0.005, "la suela debe tocar el piso");
            double hipJoint = MannequinLayout.HipHeight + MannequinLayout.HipOffsetY;
            Assert.AreEqual(hipJoint - MannequinLayout.ThighLength, MannequinLayout.KneeHeight, 1e-12);
            Assert.AreEqual(MannequinLayout.KneeHeight, MannequinLayout.ShinLength, 1e-9, "la pierna llega justo al piso");
            double shoulderY = MannequinLayout.HipHeight + MannequinLayout.WaistOffset + MannequinLayout.ShoulderY;
            double handY = shoulderY - MannequinLayout.UpperArmLength + MinOf(M("M_Soldado_Maniqui_Antebrazo")).Y;
            Assert.IsTrue(handY > 0.6 && handY < 1.0, "la mano cuelga a " + handY);
            double torsoWidth = M("M_Soldado_Maniqui_Torso").Size.X;
            Assert.AreEqual(0.36, torsoWidth, 1e-6);
            Assert.Less(MannequinLayout.ShoulderX - 0.06, torsoWidth * 0.5, "el brazo debe apoyar en el torso");
        }

        [Test]
        public void Mannequin_PivotsAreAtTheJoints()
        {
            // piezas colgantes: el pivote es el extremo superior (apenas por encima del origen) y el cuerpo cuelga hacia -Y
            string[] hanging = { "M_Soldado_Maniqui_Brazo", "M_Soldado_Maniqui_Antebrazo", "M_Soldado_Maniqui_Muslo", "M_Soldado_Maniqui_Pierna" };
            for (int i = 0; i < hanging.Length; i++)
            {
                RawMesh m = M(hanging[i]);
                Vec3d min = MinOf(m);
                Vec3d max = MaxOf(m);
                Assert.IsTrue(max.Y > 0.0 && max.Y <= 0.1, hanging[i] + " extremo superior " + max.Y);
                Assert.Less(min.Y, -0.25, hanging[i] + " debe colgar hacia abajo");
                Assert.AreEqual(0.0, (min.X + max.X) * 0.5, 1e-6, hanging[i] + " centrada en X");
            }

            // torso y cabeza se apoyan sobre su articulación: el pivote está en su base
            Assert.AreEqual(0.0, MinOf(M("M_Soldado_Maniqui_Torso")).Y, 1e-9);
            Assert.AreEqual(0.0, MinOf(M("M_Soldado_Maniqui_Cabeza")).Y, 1e-9);
            Assert.Greater(MinOf(M("M_Soldado_Maniqui_Casco")).Y, 0.1, "el casco cubre sólo la parte alta de la cabeza");
            double noseZ = MaxOf(M("M_Soldado_Maniqui_Cabeza")).Z;
            Assert.Greater(noseZ, 0.12, "la nariz marca el frente hacia +Z");
        }

        // ------------------------------------------------------------------ vegetación

        [Test]
        public void Vegetation_HasFlexibilityZeroAtTheBaseAndOneAtTheTip()
        {
            string[] names = { "M_Pasto_Mata", "M_Arbusto", "M_Arbol_Conifera" };
            for (int n = 0; n < names.Length; n++)
            {
                RawMesh m = M(names[n]);
                Assert.IsTrue(m.HasColor, names[n]);
                double minF = 1.0;
                double maxF = 0.0;
                for (int i = 0; i < m.Vertices.Count; i++)
                {
                    RawVertex v = m.Vertices[i];
                    Assert.AreEqual(v.Color.R, v.Color.G, 0.0);
                    Assert.AreEqual(v.Color.R, v.Color.B, 0.0);
                    Assert.IsTrue(v.Color.A >= 0.0 && v.Color.A <= 1.0);
                    minF = Math.Min(minF, v.Color.R);
                    maxF = Math.Max(maxF, v.Color.R);
                    Assert.IsTrue(v.Uv0.X >= -1e-9 && v.Uv0.X <= 1.0 + 1e-9 && v.Uv0.Y >= -1e-9 && v.Uv0.Y <= 1.0 + 1e-9, names[n] + " UV de hoja fuera de 0..1");
                }

                Assert.AreEqual(0.0, minF, 1e-9, names[n] + " base");
                Assert.AreEqual(1.0, maxF, 1e-9, names[n] + " punta");
            }

            double grass = MaxOf(M("M_Pasto_Mata")).Y;
            Assert.IsTrue(grass > 0.3 && grass < 0.6, "pasto " + grass);
            double bush = MaxOf(M("M_Arbusto")).Y;
            Assert.IsTrue(bush > 0.7 && bush < 1.1, "arbusto " + bush);
            Assert.IsTrue(M("M_Arbusto").Size.X > 0.8 && M("M_Arbusto").Size.X < 1.5, "diámetro del arbusto");
            RawMesh tree = M("M_Arbol_Conifera");
            Assert.AreEqual(2, tree.SubmeshCount, "follaje y tronco");
            Assert.AreEqual(MeshForge.ConiferHeight, MaxOf(tree).Y, 1e-9);
            Assert.AreEqual(0.0, MinOf(tree).Y, 1e-9);
            Assert.IsTrue(tree.Size.X > 1.5 && tree.Size.X < 2.2, "diámetro del árbol " + tree.Size.X);
            // el tronco (submesh 1) no se mece
            IReadOnlyList<int> trunk = tree.Indices(1);
            Assert.Greater(trunk.Count, 0);
            for (int i = 0; i < trunk.Count; i++)
            {
                Assert.AreEqual(0.0, tree.Vertices[trunk[i]].Color.R, 0.0);
            }
        }

        // ------------------------------------------------------------------ ayudas

        private static Vec3d MinOf(RawMesh m)
        {
            Vec3d min;
            Vec3d max;
            m.GetBounds(out min, out max);
            return min;
        }

        private static Vec3d MaxOf(RawMesh m)
        {
            Vec3d min;
            Vec3d max;
            m.GetBounds(out min, out max);
            return max;
        }
    }

    [TestFixture]
    public sealed class ForjasAudioTests
    {
        private readonly Dictionary<string, float[]> _clips = new Dictionary<string, float[]>();

        [OneTimeSetUp]
        public void SynthesizeEverything()
        {
            IReadOnlyList<string> names = AudioForge.AllNames();
            for (int i = 0; i < names.Count; i++)
            {
                _clips[names[i]] = AudioForge.Synthesize(names[i]);
            }
        }

        // ------------------------------------------------------------------ WavWriter

        [Test]
        public void Wav_HeaderIsCanonicalPcm16Mono()
        {
            var samples = new float[441];
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = (float)Math.Sin(i * 0.1);
            }

            byte[] wav = WavWriter.ToBytes(samples, 44100);
            Assert.AreEqual(44 + (441 * 2), wav.Length);
            Assert.AreEqual((byte)'R', wav[0]);
            Assert.AreEqual((byte)'I', wav[1]);
            Assert.AreEqual((byte)'F', wav[2]);
            Assert.AreEqual((byte)'F', wav[3]);
            Assert.AreEqual((byte)'W', wav[8]);
            Assert.AreEqual((byte)'f', wav[12]);
            Assert.AreEqual((byte)'d', wav[36]);
            WavInfo info;
            Assert.IsTrue(WavWriter.TryReadHeader(wav, out info));
            Assert.AreEqual(1, info.FormatTag);
            Assert.AreEqual(1, info.Channels);
            Assert.AreEqual(44100, info.SampleRate);
            Assert.AreEqual(88200, info.ByteRate);
            Assert.AreEqual(2, info.BlockAlign);
            Assert.AreEqual(16, info.BitsPerSample);
            Assert.AreEqual(882, info.DataBytes);
            Assert.AreEqual(441, info.Frames);
            Assert.AreEqual(wav.Length - 8, wav[4] | (wav[5] << 8) | (wav[6] << 16) | (wav[7] << 24));
            Assert.IsFalse(WavWriter.TryReadHeader(new byte[10], out info));
            var broken = (byte[])wav.Clone();
            broken[0] = (byte)'X';
            Assert.IsFalse(WavWriter.TryReadHeader(broken, out info));
        }

        [Test]
        public void Wav_SamplesRoundTripAndClip()
        {
            Assert.AreEqual((short)32767, WavWriter.ToPcm16(1.0));
            Assert.AreEqual((short)-32767, WavWriter.ToPcm16(-1.0));
            Assert.AreEqual((short)32767, WavWriter.ToPcm16(5.0));
            Assert.AreEqual((short)-32767, WavWriter.ToPcm16(-5.0));
            Assert.AreEqual((short)0, WavWriter.ToPcm16(0.0));
            Assert.AreEqual((short)0, WavWriter.ToPcm16(double.NaN));
            var samples = new float[] { 0.0f, 0.5f, -0.5f, 0.123f, -0.987f };
            byte[] wav = WavWriter.ToBytes(samples, 44100);
            for (int i = 0; i < samples.Length; i++)
            {
                Assert.AreEqual(samples[i], WavWriter.ReadSample(wav, i), 1.0 / 32767.0, "muestra " + i);
            }
        }

        // ------------------------------------------------------------------ síntesis

        [Test]
        public void AllClips_HaveTheRightLengthLevelAndAreDeterministic()
        {
            Assert.AreEqual(8, AudioForge.AllNames().Count);
            foreach (KeyValuePair<string, float[]> kv in _clips)
            {
                float[] x = kv.Value;
                Assert.AreEqual((int)Math.Round(AudioForge.DurationSeconds(kv.Key) * 44100), x.Length, kv.Key + " duración");
                double peak = AudioForge.Peak(x);
                Assert.IsTrue(peak > 0.5 && peak <= 0.99, kv.Key + " pico " + peak);
                Assert.Greater(Rms(x, 0, x.Length), 0.02, kv.Key + " casi silencioso");
                for (int i = 0; i < x.Length; i++)
                {
                    Assert.IsTrue(!float.IsNaN(x[i]) && !float.IsInfinity(x[i]), kv.Key + " muestra no finita " + i);
                }

                byte[] a = AudioForge.SynthesizeWav(kv.Key);
                byte[] b = AudioForge.SynthesizeWav(kv.Key);
                Assert.AreEqual(a.Length, b.Length);
                for (int i = 0; i < a.Length; i++)
                {
                    Assert.AreEqual(a[i], b[i], kv.Key + " byte " + i + ": no es determinista");
                }

                WavInfo info;
                Assert.IsTrue(WavWriter.TryReadHeader(a, out info), kv.Key);
                Assert.AreEqual(44100, info.SampleRate);
                Assert.AreEqual(1, info.Channels);
                Assert.AreEqual(16, info.BitsPerSample);
                Assert.AreEqual(x.Length, info.Frames);
            }
        }

        [Test]
        public void OneShots_StartAndEndAtSilenceWithoutClicks()
        {
            foreach (KeyValuePair<string, float[]> kv in _clips)
            {
                if (AudioNames.IsLoop(kv.Key))
                {
                    continue;
                }

                float[] x = kv.Value;
                Assert.Less(Math.Abs(x[0]), 0.02, kv.Key + " arranca con un salto");
                Assert.Less(Math.Abs(x[x.Length - 1]), 0.005, kv.Key + " termina con un salto");
            }
        }

        [Test]
        public void Whistle_SweepsDownwardOverTwoSeconds()
        {
            float[] x = _clips[AudioNames.Silbido];
            Assert.AreEqual(2.0 * 44100, x.Length);
            double early = DominantFrequency(x, (int)(0.3 * 44100), (int)(0.5 * 44100));
            double late = DominantFrequency(x, (int)(1.5 * 44100), (int)(1.7 * 44100));
            Assert.Greater(early, late * 1.8, "el tono debe bajar: " + early + " Hz -> " + late + " Hz");
            Assert.IsTrue(early > 1500.0 && early < 2300.0, "a 0,4 s debería rondar los 1900 Hz: " + early);
            Assert.IsTrue(late > 600.0 && late < 900.0, "a 1,6 s debería rondar los 700 Hz: " + late);
        }

        [Test]
        public void Explosion_IsLoudAtTheStartDecaysAndIsMostlyBass()
        {
            float[] x = _clips[AudioNames.Explosion];
            double first = Rms(x, 0, 4410);
            double last = Rms(x, x.Length - 22050, x.Length);
            Assert.Greater(first, last * 8.0, "debe caer: " + first + " -> " + last);
            var lp = new AudioForge.OnePole(250.0);
            double low = 0.0;
            double total = 0.0;
            for (int i = 0; i < x.Length; i++)
            {
                double l = lp.Lp(x[i]);
                low += l * l;
                total += x[i] * (double)x[i];
            }

            Assert.Greater(low / total, 0.3, "la energía grave (< 250 Hz) es " + (low / total));
        }

        [Test]
        public void Glass_IsMostlyHighFrequency()
        {
            float[] x = _clips[AudioNames.Vidrio];
            var hp = new AudioForge.OnePole(2000.0);
            double high = 0.0;
            double total = 0.0;
            for (int i = 0; i < x.Length; i++)
            {
                double h = hp.Hp(x[i]);
                high += h * h;
                total += x[i] * (double)x[i];
            }

            Assert.Greater(high / total, 0.5, "energía sobre 2 kHz: " + (high / total));
        }

        [TestCase("A_Fuego_Loop")]
        [TestCase("A_Lluvia_Loop")]
        public void Loops_JoinWithoutAClick(string name)
        {
            float[] x = _clips[name];
            Assert.IsTrue(AudioNames.IsLoop(name));
            double maxStep = 0.0;
            for (int i = 1; i < x.Length; i++)
            {
                maxStep = Math.Max(maxStep, Math.Abs(x[i] - x[i - 1]));
            }

            double seam = Math.Abs(x[0] - x[x.Length - 1]);
            Assert.LessOrEqual(seam, maxStep, name + ": el salto del empalme (" + seam + ") supera al mayor paso interno (" + maxStep + ")");
            double head = Rms(x, 0, 4410);
            double tail = Rms(x, x.Length - 4410, x.Length);
            Assert.AreEqual(1.0, head / tail, 0.35, name + ": el volumen del comienzo y del final deben ser parecidos");
            Assert.Greater(Rms(x, 0, 4410), 0.03);
        }

        [Test]
        public void Fire_CracklesWithPeaksAboveItsBody()
        {
            float[] x = _clips[AudioNames.FuegoLoop];
            double crest = AudioForge.Peak(x) / Rms(x, 0, x.Length);
            Assert.Greater(crest, 4.0, "factor de cresta " + crest);
        }

        [Test]
        public void Collapse_IsLowAndFadesOut()
        {
            float[] x = _clips[AudioNames.Derrumbe];
            var lp = new AudioForge.OnePole(400.0);
            double low = 0.0;
            double total = 0.0;
            for (int i = 0; i < x.Length; i++)
            {
                double l = lp.Lp(x[i]);
                low += l * l;
                total += x[i] * (double)x[i];
            }

            Assert.Greater(low / total, 0.5, "energía grave " + (low / total));
            Assert.Greater(Rms(x, 22050, 66150), Rms(x, x.Length - 22050, x.Length) * 3.0, "debe apagarse");
        }

        [Test]
        public void Filters_AndLoopHelperBehave()
        {
            var lp = new AudioForge.OnePole(200.0);
            double y = 0.0;
            for (int i = 0; i < 44100; i++)
            {
                y = lp.Lp(1.0);
            }

            Assert.AreEqual(1.0, y, 1e-6, "un pasa bajos deja pasar la continua");
            var hp = new AudioForge.OnePole(200.0);
            for (int i = 0; i < 44100; i++)
            {
                y = hp.Hp(1.0);
            }

            Assert.AreEqual(0.0, y, 1e-6, "un pasa altos corta la continua");

            var src = new float[110];
            for (int i = 0; i < src.Length; i++)
            {
                src[i] = i;
            }

            float[] loop = AudioForge.MakeLoop(src, 100, 10);
            Assert.AreEqual(100, loop.Length);
            Assert.AreEqual(100.0f, loop[0], 1e-4, "la primera muestra es la continuación del final");
            Assert.AreEqual(50.0f, loop[50], 0.0);
            Assert.Throws<ArgumentException>(() => AudioForge.Synthesize("A_NoExiste"));
        }

        private static double Rms(float[] x, int from, int to)
        {
            double sum = 0.0;
            for (int i = from; i < to; i++)
            {
                sum += x[i] * (double)x[i];
            }

            return Math.Sqrt(sum / Math.Max(1, to - from));
        }

        /// <summary>Frecuencia (Hz) de mayor energía entre 300 y 4000 Hz en una ventana, con el algoritmo de Goertzel (paso de 10 Hz).</summary>
        private static double DominantFrequency(float[] x, int from, int to)
        {
            double bestFreq = 0.0;
            double best = -1.0;
            for (double f = 300.0; f <= 4000.0; f += 10.0)
            {
                double w = 2.0 * Math.PI * f / 44100.0;
                double coeff = 2.0 * Math.Cos(w);
                double s1 = 0.0;
                double s2 = 0.0;
                for (int i = from; i < to; i++)
                {
                    double window = 0.5 - (0.5 * Math.Cos(2.0 * Math.PI * (i - from) / (to - from)));
                    double s0 = (x[i] * window) + (coeff * s1) - s2;
                    s2 = s1;
                    s1 = s0;
                }

                double power = (s1 * s1) + (s2 * s2) - (coeff * s1 * s2);
                if (power > best)
                {
                    best = power;
                    bestFreq = f;
                }
            }

            return bestFreq;
        }
    }

    [TestFixture]
    public sealed class ForjasTexturasTests
    {
        [Test]
        public void NoiseGray_IsDeterministicTilesAndUsesTheRange()
        {
            byte[] a = TextureForge.NoiseGray(64, 4, 3, 3);
            byte[] b = TextureForge.NoiseGray(64, 4, 3, 3);
            Assert.AreEqual(64 * 64, a.Length);
            int min = 255;
            int max = 0;
            for (int i = 0; i < a.Length; i++)
            {
                Assert.AreEqual(a[i], b[i]);
                min = Math.Min(min, a[i]);
                max = Math.Max(max, a[i]);
            }

            Assert.Less(min, 90);
            Assert.Greater(max, 165);
            for (int i = 0; i < 64; i++)
            {
                Assert.Less(Math.Abs(a[i * 64] - a[(i * 64) + 63]), 80, "borde izquierdo y derecho deben empalmar (fila " + i + ")");
            }
        }

        [Test]
        public void Checker_AlternatesAndGrayToRgbaExpands()
        {
            byte[] c = TextureForge.Checker(8, 2, new byte[] { 255, 0, 0, 255 }, new byte[] { 0, 0, 255, 255 });
            Assert.AreEqual(8 * 8 * 4, c.Length);
            Assert.AreEqual(255, c[0]);
            Assert.AreEqual(255, c[((0 * 8) + 2) * 4 + 2]);
            byte[] rgba = TextureForge.GrayToRgba(new byte[] { 10, 200 });
            Assert.AreEqual(new byte[] { 10, 10, 10, 255, 200, 200, 200, 255 }, rgba);
        }
    }
    [TestFixture]
    public sealed class ForjasHigieneTests
    {
        [Test]
        public void Forges_HaveNoMutableStaticState()
        {
            const System.Reflection.BindingFlags Statics = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly;
            var violations = new List<string>();
            foreach (Type type in typeof(MeshForge).Assembly.GetTypes())
            {
                if (type.Namespace != "DaVinci.VFXFinal.Editor.Shared" || type.Name.IndexOf('<') >= 0)
                {
                    continue;
                }

                foreach (System.Reflection.FieldInfo field in type.GetFields(Statics))
                {
                    if (!field.IsLiteral && !field.IsInitOnly && field.Name.IndexOf('<') < 0)
                    {
                        violations.Add(type.Name + "." + field.Name + ": campo estático mutable");
                    }
                }

                foreach (System.Reflection.PropertyInfo property in type.GetProperties(Statics))
                {
                    if (property.GetSetMethod(true) != null)
                    {
                        violations.Add(type.Name + "." + property.Name + ": propiedad estática con setter");
                    }
                }

                foreach (System.Reflection.EventInfo e in type.GetEvents(Statics))
                {
                    violations.Add(type.Name + "." + e.Name + ": evento estático");
                }
            }

            Assert.AreEqual(0, violations.Count, string.Join(", ", violations.ToArray()));
        }
    }
}
