// VFXFinal · WP-16c · contrato v1
// Tests de la forja con Unity: las mallas de verdad (UnityEngine.Mesh) salen válidas y con los canales prometidos. La geometría
// en sí (convexidad, áreas, volúmenes, alturas, audio) la cubren los tests puros de ForjasPurasTests.cs.
using System.Collections.Generic;
using DaVinci.VFXFinal.Editor.Shared;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode.Shared
{
    [TestFixture]
    public sealed class MeshForgeTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void DestroyCreated()
        {
            for (int i = 0; i < _created.Count; i++)
            {
                if (_created[i] != null)
                {
                    Object.DestroyImmediate(_created[i]);
                }
            }

            _created.Clear();
        }

        private Mesh Make(string name)
        {
            Mesh mesh = MeshForge.Create(name);
            _created.Add(mesh);
            return mesh;
        }

        [Test]
        public void EveryMesh_IsValid_WithUnitNormalsAndIndicesInRange()
        {
            IReadOnlyList<string> names = MeshForge.AllNames();
            Assert.AreEqual(36 + MeshForge.WallPieceCount, names.Count);
            for (int n = 0; n < names.Count; n++)
            {
                Mesh mesh = Make(names[n]);
                int count = mesh.vertexCount;
                Assert.Greater(count, 0, names[n]);
                Assert.AreEqual(names[n], mesh.name);
                Assert.AreEqual(count, mesh.normals.Length, names[n] + " normales");
                Assert.AreEqual(count, mesh.tangents.Length, names[n] + " tangentes");
                Assert.AreEqual(count, mesh.uv.Length, names[n] + " UV0");

                Vector3[] normals = mesh.normals;
                for (int i = 0; i < count; i++)
                {
                    Assert.AreEqual(1.0f, normals[i].magnitude, 1e-3f, names[n] + " normal " + i);
                }

                int triangles = 0;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    int[] idx = mesh.GetTriangles(s);
                    Assert.AreEqual(0, idx.Length % 3, names[n]);
                    triangles += idx.Length / 3;
                    for (int k = 0; k < idx.Length; k++)
                    {
                        Assert.IsTrue(idx[k] >= 0 && idx[k] < count, names[n] + " índice fuera de rango: " + idx[k]);
                    }
                }

                Assert.Greater(triangles, 0, names[n]);
                Assert.IsTrue(mesh.bounds.size.sqrMagnitude > 0.0f, names[n] + " bounds vacíos");
            }
        }

        [Test]
        public void Bounds_MatchTheDocumentedSizes()
        {
            AssertBounds("M_Muro_Panel", new Vector3(3.0f, 2.2f, 0.0f), 1e-4f);
            AssertBounds("M_Tarima", new Vector3(6.0f, 0.3f, 6.0f), 1e-4f);
            AssertBounds("M_Fondo", new Vector3(6.0f, 3.5f, 0.06f), 1e-4f);
            AssertBounds("M_Placa", new Vector3(1.6f, 1.0f, 0.05f), 1e-4f);
            AssertBounds("M_Vidrio_Esquirlas", new Vector3(2.0f, 1.5f, 0.0f), 1e-4f);
            AssertBounds("M_Muro_Prefracturado", new Vector3(4.0f, 3.0f, 0.3f), 1e-4f);
            AssertBounds("M_Terreno_Parche", new Vector3(6.0f, 1.2f, 6.0f), 0.2f);
            AssertBounds("M_Crater", new Vector3(2.0f, 0.15f, 2.0f), 0.05f);
            AssertBounds("M_Trazadora", new Vector3(0.06f, 0.06f, 1.0f), 1e-4f);
        }

        private void AssertBounds(string name, Vector3 size, float tolerance)
        {
            Mesh mesh = Make(name);
            Assert.AreEqual(size.x, mesh.bounds.size.x, tolerance, name + " X");
            Assert.AreEqual(size.y, mesh.bounds.size.y, tolerance, name + " Y");
            Assert.AreEqual(size.z, mesh.bounds.size.z, tolerance, name + " Z");
        }

        [Test]
        public void GlassShards_CarryTheCrackChannels()
        {
            Mesh mesh = Make("M_Vidrio_Esquirlas");
            int count = mesh.vertexCount;
            var uv2 = new List<Vector2>();
            var uv3 = new List<Vector2>();
            mesh.GetUVs(1, uv2);
            mesh.GetUVs(2, uv3);
            Assert.AreEqual(count, uv2.Count, "UV1 (mesh.uv2) = centro de la esquirla");
            Assert.AreEqual(count, uv3.Count, "UV2 (mesh.uv3) = distancia al borde");
            Assert.AreEqual(count, mesh.colors.Length, "color por esquirla");
            for (int i = 0; i < count; i++)
            {
                Assert.IsTrue(uv3[i].x >= 0.0f && uv3[i].x <= 1.0f, "distancia normalizada fuera de [0, 1]");
                Assert.IsTrue(uv2[i].x > 0.0f && uv2[i].x < 1.0f && uv2[i].y > 0.0f && uv2[i].y < 1.0f, "centro fuera del paño");
            }
        }

        [Test]
        public void Vegetation_HasVertexColorAndTheConiferHasTwoSubmeshes()
        {
            string[] names = { "M_Pasto_Mata", "M_Arbusto", "M_Arbol_Conifera" };
            for (int n = 0; n < names.Length; n++)
            {
                Mesh mesh = Make(names[n]);
                Color[] colors = mesh.colors;
                Assert.AreEqual(mesh.vertexCount, colors.Length, names[n]);
                float min = 1.0f;
                float max = 0.0f;
                for (int i = 0; i < colors.Length; i++)
                {
                    min = Mathf.Min(min, colors[i].r);
                    max = Mathf.Max(max, colors[i].r);
                }

                Assert.AreEqual(0.0f, min, 1e-4f, names[n]);
                Assert.AreEqual(1.0f, max, 1e-4f, names[n]);
            }

            Assert.AreEqual(2, Make("M_Arbol_Conifera").subMeshCount);
            Assert.AreEqual(1, Make("M_Pasto_Mata").subMeshCount);
        }

        [Test]
        public void Terrain_Uses16BitIndicesAndKeepsTheFlatBase()
        {
            Mesh terrain = Make("M_Terreno_Parche");
            Assert.AreEqual(129 * 129, terrain.vertexCount);
            Assert.AreEqual(UnityEngine.Rendering.IndexFormat.UInt16, terrain.indexFormat);
            Assert.GreaterOrEqual(terrain.bounds.min.y, -1e-4f);
            Assert.LessOrEqual(terrain.bounds.max.y, 1.2f + 1e-4f);
        }

        [Test]
        public void Fill_ReusesTheSameMeshObject_SoTheGuidSurvivesRegeneration()
        {
            var mesh = new Mesh();
            _created.Add(mesh);
            MeshForge.Fill(mesh, MeshForge.BuildRaw("M_Cajon"));
            int first = mesh.vertexCount;
            Bounds firstBounds = mesh.bounds;
            MeshForge.Fill(mesh, MeshForge.BuildRaw("M_Vidrio_Esquirlas"));
            Assert.AreNotEqual(first, mesh.vertexCount, "debe reemplazar los datos");
            MeshForge.Fill(mesh, MeshForge.BuildRaw("M_Cajon"));
            Assert.AreEqual(first, mesh.vertexCount);
            Assert.AreEqual(firstBounds.size.x, mesh.bounds.size.x, 1e-6f);
            Assert.AreEqual(0, mesh.colors.Length, "al volver a una malla sin color no deben quedar colores viejos");
            var uv2 = new List<Vector2>();
            mesh.GetUVs(1, uv2);
            Assert.AreEqual(0, uv2.Count, "ni UV2 viejos");
        }

        [Test]
        public void SharedAssets_ExposesTheContractConstants()
        {
            Assert.AreEqual("Assets/E_VFX/Final/Meshes", SharedAssets.MeshFolder);
            Assert.AreEqual("Assets/E_VFX/Final/Audio", SharedAssets.AudioFolder);
        }

        [Test]
        public void Audio_GeneratedSamplesAreAcceptedByUnity()
        {
            float[] samples = AudioForge.Synthesize(AudioNames.Impacto);
            AudioClip clip = AudioClip.Create("test_impacto", samples.Length, 1, AudioForge.SampleRate, false);
            _created.Add(clip);
            Assert.IsTrue(clip.SetData(samples, 0));
            var back = new float[samples.Length];
            Assert.IsTrue(clip.GetData(back, 0));
            for (int i = 0; i < samples.Length; i += 997)
            {
                Assert.AreEqual(samples[i], back[i], 1e-6f);
            }

            Assert.AreEqual(0.7f, clip.length, 0.01f);
        }
    }
}
