// VFXFinal · WP-17 · contrato v2-SP
// Pruebas de la forja F2. Las de mallas y tablas son puras (no usan el AssetDatabase). La de subgrafos genera los siete .shadersubgraph
// y necesita el Editor: categoría "NecesitaEditor".
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode.F2
{
    [TestFixture]
    public sealed class F2ForjaTests
    {
        private const double Eps = 1e-6;

        private static RawMesh Mesh(string name)
        {
            return F2MeshForge.BuildRaw(name);
        }

        // ------------------------------------------------------------------ mallas

        [Test]
        public void Names_AreTheSevenOfThePlan_AndBuildAllFollowsTheOrder()
        {
            CollectionAssert.AreEqual(
                new[] { "M_Quad_Camara", "M_Anillo_Suelo", "M_Columna_Baliza", "M_Cinta_Banner", "M_Medalla", "M_Estandarte", "M_Mastil" },
                F2MeshNames.All);
            List<RawMesh> all = F2MeshForge.BuildAll();
            Assert.AreEqual(7, all.Count);
            for (int i = 0; i < all.Count; i++)
            {
                Assert.AreEqual(F2MeshNames.All[i], all[i].Name);
            }
        }

        [Test]
        public void UnknownName_Throws()
        {
            Assert.Throws<ArgumentException>(() => F2MeshForge.BuildRaw("M_Inexistente"));
        }

        [Test]
        public void EveryMesh_IsValid_WindingMatchesNormals_AndFitsUInt16()
        {
            foreach (string name in F2MeshNames.All)
            {
                RawMesh m = Mesh(name);
                Assert.IsNull(m.Validate(), name);
                Assert.AreEqual(0.0, m.InconsistentWindingFraction(), name + ": giro de triángulos");
                Assert.Less(m.Vertices.Count, 65000, name);
                Assert.Greater(m.TriangleCount, 0, name);
                for (int i = 0; i < m.Vertices.Count; i++)
                {
                    Assert.IsTrue(Math.Abs(m.Vertices[i].T.Length - 1.0) < 1e-4, name + " tangente " + i);
                }
            }
        }

        [Test]
        public void Build_IsDeterministic()
        {
            foreach (string name in F2MeshNames.All)
            {
                RawMesh a = Mesh(name);
                RawMesh b = Mesh(name);
                Assert.AreEqual(a.Vertices.Count, b.Vertices.Count, name);
                for (int i = 0; i < a.Vertices.Count; i++)
                {
                    Assert.AreEqual(a.Vertices[i].P.X, b.Vertices[i].P.X, 0.0, name);
                    Assert.AreEqual(a.Vertices[i].P.Y, b.Vertices[i].P.Y, 0.0, name);
                    Assert.AreEqual(a.Vertices[i].P.Z, b.Vertices[i].P.Z, 0.0, name);
                    Assert.AreEqual(a.Vertices[i].Uv0.X, b.Vertices[i].Uv0.X, 0.0, name);
                }

                CollectionAssert.AreEqual(a.Indices(0), b.Indices(0), name);
            }
        }

        [Test]
        public void QuadCamara_IsUnitQuadFacingMinusZ_WithCenteredUv1()
        {
            RawMesh m = Mesh(F2MeshNames.QuadCamara);
            Assert.AreEqual(4, m.Vertices.Count);
            Assert.AreEqual(2, m.TriangleCount);
            Assert.IsTrue(m.HasUv1);
            m.GetBounds(out Vec3d min, out Vec3d max);
            Assert.AreEqual(-0.5, min.X, Eps);
            Assert.AreEqual(0.5, max.Y, Eps);
            Assert.AreEqual(0.0, max.Z - min.Z, Eps);
            for (int i = 0; i < 4; i++)
            {
                Assert.AreEqual(-1.0, m.Vertices[i].N.Z, Eps);
                Assert.AreEqual((2.0 * m.Vertices[i].Uv0.X) - 1.0, m.Vertices[i].Uv1.X, Eps);
                Assert.AreEqual((2.0 * m.Vertices[i].Uv0.Y) - 1.0, m.Vertices[i].Uv1.Y, Eps);
                Assert.AreEqual(m.Vertices[i].P.X, 0.5 * m.Vertices[i].Uv1.X, Eps);
            }
        }

        [Test]
        public void AnilloSuelo_Has64Segments_FlatOnY_FacingUp_BetweenRadii()
        {
            RawMesh m = Mesh(F2MeshNames.AnilloSuelo);
            Assert.AreEqual((F2MeshSpecs.RingSegments + 1) * (F2MeshSpecs.RingBands + 1), m.Vertices.Count);
            Assert.AreEqual(2 * F2MeshSpecs.RingSegments * F2MeshSpecs.RingBands, m.TriangleCount);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                Assert.AreEqual(0.0, v.P.Y, Eps);
                Assert.AreEqual(1.0, v.N.Y, Eps);
                double r = Math.Sqrt((v.P.X * v.P.X) + (v.P.Z * v.P.Z));
                Assert.GreaterOrEqual(r, F2MeshSpecs.RingInnerRadius - Eps);
                Assert.LessOrEqual(r, F2MeshSpecs.RingOuterRadius + Eps);
                Assert.AreEqual(F2MeshSpecs.RingInnerRadius + ((F2MeshSpecs.RingOuterRadius - F2MeshSpecs.RingInnerRadius) * v.Uv0.Y), r, 1e-9);
            }

            // Un solo lado: el área es la de la corona.
            double area = Math.PI * ((F2MeshSpecs.RingOuterRadius * F2MeshSpecs.RingOuterRadius) - (F2MeshSpecs.RingInnerRadius * F2MeshSpecs.RingInnerRadius));
            Assert.AreEqual(area, m.SurfaceArea(), area * 0.01);
        }

        [Test]
        public void ColumnaBaliza_IsAnOpenTube_UnitHeight_NormalsRadial()
        {
            RawMesh m = Mesh(F2MeshNames.ColumnaBaliza);
            Assert.AreEqual((F2MeshSpecs.ColumnSegments + 1) * (F2MeshSpecs.ColumnRows + 1), m.Vertices.Count);
            m.GetBounds(out Vec3d min, out Vec3d max);
            Assert.AreEqual(0.0, min.Y, Eps);
            Assert.AreEqual(1.0, max.Y, Eps);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                Assert.AreEqual(F2MeshSpecs.ColumnRadius, Math.Sqrt((v.P.X * v.P.X) + (v.P.Z * v.P.Z)), 1e-9);
                Assert.AreEqual(0.0, v.N.Y, Eps);
                Assert.AreEqual(v.P.X / F2MeshSpecs.ColumnRadius, v.N.X, 1e-9);
                Assert.AreEqual(v.P.Y, v.Uv0.Y, Eps);
            }

            Assert.AreEqual(2.0 * Math.PI * F2MeshSpecs.ColumnRadius, m.SurfaceArea(), 2.0 * Math.PI * F2MeshSpecs.ColumnRadius * 0.01);
        }

        [Test]
        public void CintaYEstandarte_FixedEdgeIsUZero_AndTheyFaceMinusZ()
        {
            RawMesh ribbon = Mesh(F2MeshNames.CintaBanner);
            ribbon.GetBounds(out Vec3d rmin, out Vec3d rmax);
            Assert.AreEqual(0.0, rmin.X, Eps);
            Assert.AreEqual(4.0, rmax.X, Eps);
            Assert.AreEqual(-0.5, rmin.Y, Eps);
            Assert.AreEqual(0.5, rmax.Y, Eps);
            Assert.AreEqual((F2MeshSpecs.RibbonColumns + 1) * (F2MeshSpecs.RibbonRows + 1), ribbon.Vertices.Count);

            RawMesh flag = Mesh(F2MeshNames.Estandarte);
            flag.GetBounds(out Vec3d fmin, out Vec3d fmax);
            Assert.AreEqual(0.0, fmin.X, Eps);
            Assert.AreEqual(1.5, fmax.X, Eps);
            Assert.AreEqual(0.0, fmin.Y, Eps);
            Assert.AreEqual(1.0, fmax.Y, Eps);
            Assert.AreEqual((F2MeshSpecs.FlagColumns + 1) * (F2MeshSpecs.FlagRows + 1), flag.Vertices.Count);

            foreach (RawMesh m in new[] { ribbon, flag })
            {
                double width = m == ribbon ? 4.0 : 1.5;
                for (int i = 0; i < m.Vertices.Count; i++)
                {
                    RawVertex v = m.Vertices[i];
                    Assert.AreEqual(-1.0, v.N.Z, Eps);
                    Assert.AreEqual(0.0, v.P.Z, Eps);
                    Assert.AreEqual(v.P.X / width, v.Uv0.X, 1e-9, "u = 0 en el borde fijo");
                }
            }
        }

        [Test]
        public void Medalla_IsACoinAroundZ_FrontFacesMinusZ_PlanarUv_MirroredBack()
        {
            RawMesh m = Mesh(F2MeshNames.Medalla);
            m.GetBounds(out Vec3d min, out Vec3d max);
            Assert.AreEqual(-0.5, min.X, 1e-6);
            Assert.AreEqual(0.5, max.X, 1e-6);
            Assert.AreEqual(-F2MeshSpecs.MedalHalfThickness, min.Z, 1e-9);
            Assert.AreEqual(F2MeshSpecs.MedalHalfThickness, max.Z, 1e-9);
            Assert.IsTrue(m.HasUv1);

            int frontPoints = 0;
            int backPoints = 0;
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                Assert.GreaterOrEqual(v.Uv0.X, -1e-9);
                Assert.LessOrEqual(v.Uv0.X, 1.0 + 1e-9);
                Assert.GreaterOrEqual(v.Uv0.Y, -1e-9);
                Assert.LessOrEqual(v.Uv0.Y, 1.0 + 1e-9);
                Assert.GreaterOrEqual(v.Uv1.Y, -1e-9);
                Assert.LessOrEqual(v.Uv1.Y, 1.0 + 1e-9);
                if (v.N.Z < -0.999)
                {
                    frontPoints++;
                    Assert.AreEqual(-F2MeshSpecs.MedalHalfThickness, v.P.Z, 1e-9);
                    Assert.AreEqual(0.5 + v.P.X, v.Uv0.X, 1e-9, "frente: U crece con +X");
                }
                else if (v.N.Z > 0.999)
                {
                    backPoints++;
                    Assert.AreEqual(F2MeshSpecs.MedalHalfThickness, v.P.Z, 1e-9);
                    Assert.AreEqual(0.5 - v.P.X, v.Uv0.X, 1e-9, "dorso: U espejada");
                }
            }

            Assert.Greater(frontPoints, 0);
            Assert.AreEqual(frontPoints, backPoints);
            // Dos caras de area pi R^2 mas el canto: un poco mas de 2 pi R^2.
            double faces = 2.0 * Math.PI * 0.25;
            Assert.Greater(m.SurfaceArea(), faces * 0.98);
            Assert.Less(m.SurfaceArea(), faces * 1.2);
            Assert.AreEqual(1, Mathf_Sign(m.SignedVolume()), "volumen positivo: normales hacia afuera");
        }

        private static int Mathf_Sign(double v)
        {
            return v > 0.0 ? 1 : (v < 0.0 ? -1 : 0);
        }

        [Test]
        public void Mastil_IsSevenMetersPlusBall_PivotAtTheBase()
        {
            RawMesh m = Mesh(F2MeshNames.Mastil);
            m.GetBounds(out Vec3d min, out Vec3d max);
            Assert.AreEqual(0.0, min.Y, 1e-9);
            Assert.AreEqual(F2MeshSpecs.MastTotalHeight, max.Y, 1e-6);
            Assert.AreEqual(0.3, max.X, 1e-6);
            Assert.AreEqual(-0.3, min.Z, 1e-6);
            Assert.AreEqual(1, Mathf_Sign(m.SignedVolume()), "volumen positivo: normales hacia afuera");
        }

        // ------------------------------------------------------------------ tabla de siete segmentos

        [Test]
        public void SegmentTable_MatchesTheStandardDisplay()
        {
            int[] expectedBars = { 6, 2, 5, 5, 4, 5, 6, 3, 7, 6 };
            for (int d = 0; d <= 9; d++)
            {
                int count = 0;
                for (int s = 0; s < 7; s++)
                {
                    if (F2SegmentTable.IsOn(d, s))
                    {
                        count++;
                    }
                }

                Assert.AreEqual(expectedBars[d], count, "barras de la cifra " + d);
            }

            CollectionAssert.AreEqual(new[] { 0, 2, 3, 5, 6, 7, 8, 9 }, F2SegmentTable.DigitsWithSegment(0), "a");
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4, 7, 8, 9 }, F2SegmentTable.DigitsWithSegment(1), "b");
            CollectionAssert.AreEqual(new[] { 0, 1, 3, 4, 5, 6, 7, 8, 9 }, F2SegmentTable.DigitsWithSegment(2), "c");
            CollectionAssert.AreEqual(new[] { 0, 2, 3, 5, 6, 8, 9 }, F2SegmentTable.DigitsWithSegment(3), "d");
            CollectionAssert.AreEqual(new[] { 0, 2, 6, 8 }, F2SegmentTable.DigitsWithSegment(4), "e");
            CollectionAssert.AreEqual(new[] { 0, 4, 5, 6, 8, 9 }, F2SegmentTable.DigitsWithSegment(5), "f");
            CollectionAssert.AreEqual(new[] { 2, 3, 4, 5, 6, 8, 9 }, F2SegmentTable.DigitsWithSegment(6), "g");
        }

        [Test]
        public void SegmentTable_AllDigitsAreDistinct()
        {
            var seen = new HashSet<int>(F2SegmentTable.DigitMasks);
            Assert.AreEqual(10, seen.Count);
        }

        [TestCase(0.05)]
        [TestCase(0.12)]
        [TestCase(0.25)]
        public void SegmentGeometry_FitsTheCell_AndBarsDoNotOverlap(double thickness)
        {
            F2SegmentTable.Bar[] bars = F2SegmentTable.Geometry(thickness);
            Assert.AreEqual(7, bars.Length);
            for (int i = 0; i < bars.Length; i++)
            {
                Assert.GreaterOrEqual(bars[i].Cx - bars[i].Hx, F2SegmentTable.CellLeft - 1e-9, "barra " + i);
                Assert.LessOrEqual(bars[i].Cx + bars[i].Hx, F2SegmentTable.CellRight + 1e-9, "barra " + i);
                Assert.GreaterOrEqual(bars[i].Cy - bars[i].Hy, F2SegmentTable.CellBottom - 1e-9, "barra " + i);
                Assert.LessOrEqual(bars[i].Cy + bars[i].Hy, F2SegmentTable.CellTop + 1e-9, "barra " + i);
                Assert.Greater(bars[i].Hx, 0.0);
                Assert.Greater(bars[i].Hy, 0.0);
                for (int j = i + 1; j < bars.Length; j++)
                {
                    bool overlapX = Math.Abs(bars[i].Cx - bars[j].Cx) < bars[i].Hx + bars[j].Hx;
                    bool overlapY = Math.Abs(bars[i].Cy - bars[j].Cy) < bars[i].Hy + bars[j].Hy;
                    Assert.IsFalse(overlapX && overlapY, "las barras " + i + " y " + j + " se pisan");
                }
            }
        }

        // ------------------------------------------------------------------ subgrafos

        [Test]
        public void SubGraphNames_AreSevenUniqueSgsNames_InTheSharedFolder()
        {
            Assert.AreEqual(7, F2SubGraphs.All.Length);
            var unique = new HashSet<string>(F2SubGraphs.All);
            Assert.AreEqual(7, unique.Count);
            var rule = new Regex(@"^SGS_[A-Z][A-Za-z0-9_]*$");
            foreach (string name in F2SubGraphs.All)
            {
                Assert.IsTrue(rule.IsMatch(name), name);
                Assert.IsTrue(GraphValidator.FileNameOk(F2SubGraphs.PathOf(name), GraphValidator.KindSubGraph), name);
                Assert.AreEqual("Assets/E_VFX/Final/Shaders/SubGraphs/" + name + ".shadersubgraph", F2SubGraphs.PathOf(name));
            }
        }

        [Test]
        public void SubGraphNames_DoNotCollideWithPhase1()
        {
            var phase1 = new HashSet<string>(SharedSubGraphs.All);
            foreach (string name in F2SubGraphs.All)
            {
                Assert.IsFalse(phase1.Contains(name), name);
            }
        }

        private sealed class CountingLog : ILog
        {
            public int Errors;
            public void Info(string message) { }
            public void Warn(string message) { }
            public void Error(string message) { Errors++; }
        }

        [Test, Category("NecesitaEditor")]
        public void BuildAll_GeneratesTheSevenSubGraphs_ValidatorPasses_AndIsIdempotent()
        {
            var log = new CountingLog();
            F2SubGraphs.BuildAll(log);
            string[] guids = new string[F2SubGraphs.All.Length];
            string[] texts = new string[F2SubGraphs.All.Length];   // G2b (Integrador, PED-G2a-02)
            var inspector = new DslGraphInspector();
            for (int i = 0; i < F2SubGraphs.All.Length; i++)
            {
                string path = F2SubGraphs.PathOf(F2SubGraphs.All[i]);
                guids[i] = UnityEditor.AssetDatabase.AssetPathToGUID(path);
                texts[i] = System.IO.File.ReadAllText(path);
                Assert.AreEqual(F2StableIds.WithStableGuids(texts[i], F2SubGraphs.All[i]), texts[i], path + ": GUID de propiedad fijos");
                Assert.IsNotEmpty(guids[i], path);
                SgReport sg = Sg.Inspect(path);
                Assert.AreEqual(0, sg.Errors, path + ": " + string.Join(" | ", sg.ErrorMessages));
                Assert.AreEqual(0, sg.NamingViolations.Length, path);
                Assert.Greater(sg.Outputs.Length, 0, path);
                Assert.Greater(sg.Groups, 0, path);
                Assert.GreaterOrEqual(sg.StickyNotes, sg.Groups, path + ": una nota por grupo");
                Assert.AreEqual(0, sg.NonCursadaNodesWithoutNote.Length, path);
                GraphMetrics metrics = inspector.Inspect(path);
                Assert.IsTrue(metrics.ok, path + ": " + string.Join(" | ", metrics.faults));
            }

            F2SubGraphs.BuildAll(log);
            for (int i = 0; i < F2SubGraphs.All.Length; i++)
            {
                Assert.AreEqual(guids[i], UnityEditor.AssetDatabase.AssetPathToGUID(F2SubGraphs.PathOf(F2SubGraphs.All[i])), "el GUID no cambia al regenerar");
                Assert.AreEqual(texts[i], System.IO.File.ReadAllText(F2SubGraphs.PathOf(F2SubGraphs.All[i])),
                    F2SubGraphs.All[i] + ": regenerar no cambia el archivo (los grafos LG no pierden conexiones, git queda limpio)");
            }

            Assert.AreEqual(0, log.Errors);
        }
    }
}
