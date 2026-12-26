// VFXFinal · A9 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// EX-04 · Vista aislada (plan 6.3): Ex04_TrazadorasView + pool de TracerStreakView con el shader generado
    /// (<c>Shader Graphs/EX-04_Trazadora</c>) sobre una copia procedural de M_Trazadora. Sin el shader generado o sin
    /// URP, los casos de imagen se ignoran.
    /// </summary>
    [Category("Ex04_Trazadoras")]
    public sealed class Ex04_TrazadorasPlayTests
    {
        private const string ShaderName = "Shader Graphs/EX-04_Trazadora";
        private const float MinChanged = 0.003f;   // capture.minChangedVsNeutral del seed

        private static readonly int LengthId = Shader.PropertyToID("_Largo");
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _template;
        private Material _material;
        private Mesh _mesh;
        private Ex04_TrazadorasViewConfig _config;
        private Ex04_TrazadorasView _view;
        private bool _ownsMaterial;
        private bool _ownsMesh;

        private const string MaterialPath = "Assets/E_VFX/Final/Materials/EX-04_Trazadora.mat";
        private const string MeshPath = "Assets/E_VFX/Final/Meshes/M_Trazadora.asset";

        private static T LoadGenerated<T>(string path) where T : Object
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
#else
            return null;
#endif
        }

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope(27);
            _rig = new CaptureRig();
            _rig.LookAt(new Vector3(0f, 1.6f, -6f), new Vector3(0f, 1.3f, 1f));
            _scope.Cameras.Set(new[] { _rig.Camera });

            // LECCIONES 1: en PlayMode se carga por ruta lo generado (material y malla de la forja); si todavía no
            // existe, se arma una copia (shader por nombre y malla procedural).
            _material = LoadGenerated<Material>(MaterialPath);
            _ownsMaterial = false;
            if (_material == null)
            {
                Shader shader = Shader.Find(ShaderName);
                _material = shader != null ? new Material(shader) : null;
                _ownsMaterial = _material != null;
            }

            _mesh = LoadGenerated<Mesh>(MeshPath);
            _ownsMesh = _mesh == null;
            if (_ownsMesh)
            {
                _mesh = CrossedQuads();
            }
            _config = ScriptableObject.CreateInstance<Ex04_TrazadorasViewConfig>();
            _config.MaxLength = 2.5f;
            _config.WidthScale = 3.5f;   // INT-3: el mismo ancho que la config generada (a 6 m, 1,5 era un hilo)

            _template = new GameObject("TrazoPlantilla");
            _template.SetActive(false);
            _template.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var renderer = _template.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            TracerStreakView prefab = _template.AddComponent<TracerStreakView>();
            prefab.Configure(renderer);

            _view = _scope.AddView<Ex04_TrazadorasView>("Trazadoras");
            _view.Configure(_config, prefab);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope.Dispose();
            _rig.Dispose();
            Object.DestroyImmediate(_template);
            Object.DestroyImmediate(_config);
            if (_ownsMesh)
            {
                Object.DestroyImmediate(_mesh);
            }

            if (_ownsMaterial)
            {
                Object.DestroyImmediate(_material);
            }
        }

        private void RequireImage()
        {
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            if (_material == null)
            {
                Assert.Ignore("Falta el material o el shader generado " + ShaderName + " (correr GenerateOnly -vfxOnly EX-04).");
            }
        }

        private static TracerCue Shot(float speed = 20f)
        {
            return new TracerCue(new Vector3(-3f, 1.4f, 0f), new Vector3(3f, 1.3f, 2f), speed);
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            RequireImage();
            Texture2D before = _rig.Capture();
            _scope.Advance(0.5f);
            yield return null;
            Texture2D after = _rig.Capture();
            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.0005f));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            RequireImage();
            Texture2D before = _rig.Capture();
            _scope.Publish(Shot());
            _scope.Advance(0.2f);
            yield return null;
            Texture2D after = _rig.Capture();
            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Publish(Shot());
            _scope.Advance(0.1f);   // 2 m recorridos a 20 m/s
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            TracerStreakView streak = _scope.Root.GetComponentsInChildren<TracerStreakView>(false)[0];
            streak.Refresh();
            Assert.That(streak.IsRunning, Is.True);
            Assert.That(streak.CurrentLength, Is.EqualTo(2f).Within(0.05f));
            Assert.That(streak.transform.localScale.z, Is.EqualTo(streak.CurrentLength).Within(1e-3f), "Largo por transform");

            var block = new MaterialPropertyBlock();
            streak.StreakRenderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(LengthId), Is.EqualTo(streak.CurrentLength).Within(1e-3f));
            Assert.That(block.GetFloat(IntensityId), Is.EqualTo(1f).Within(1e-4f));

            Vector3 axis = streak.transform.forward;
            Vector3 expected = (Shot().End - Shot().Origin).normalized;
            Assert.That(Vector3.Angle(axis, expected), Is.LessThan(3f), "el eje del trazo sigue la dirección (aceptación c)");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            RequireImage();
            Texture2D neutral = _rig.Capture();
            _scope.Publish(Shot());
            _scope.Advance(0.15f);
            yield return null;
            _scope.Publish(new ResetCue());
            _scope.Advance(0.05f, 2);
            yield return null;
            Texture2D after = _rig.Capture();
            Assert.That(ImageProbe.ChangedFraction(neutral, after), Is.LessThan(0.0005f));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Streak_ReturnsToPoolAfterArrival()
        {
            _scope.Publish(Shot(40f));   // ~6,4 m a 40 m/s: 0,16 s + 0,05 de cola
            _scope.Advance(0.1f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            _scope.Advance(0.2f, 4);
            yield return null;
            _scope.Advance(0.05f, 1);   // el pool devuelve en su Tick lo que terminó en el cuadro
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "al terminar: todas devueltas (aceptación e)");
        }

        [Test]
        public void HundredShots_AtMost32Active_NoExceptions()
        {
            for (int i = 0; i < 100; i++)
            {
                _scope.Publish(Shot(30f + i));
            }

            Assert.That(_scope.RentedCount, Is.LessThanOrEqualTo(32));
            Assert.That(_view.ActiveCount, Is.LessThanOrEqualTo(32));
            Assert.That(_view.DroppedCount, Is.EqualTo(100 - _view.LaunchedCount));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(Shot());
            _scope.Advance(0.5f);
            yield return null;
            _scope.Publish(new ResetCue());
            yield return null;
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(Shot());
            _scope.Advance(0.05f, 1);
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        /// <summary>Copia de M_Trazadora: dos cuadros cruzados de 6 cm, z de 0 a 1, UV0.x a lo largo (1 en la cabeza).</summary>
        private static Mesh CrossedQuads()
        {
            const float h = 0.03f;
            var mesh = new Mesh { name = "TrazadoraPrueba" };
            mesh.vertices = new[]
            {
                new Vector3(-h, 0f, 0f), new Vector3(h, 0f, 0f), new Vector3(-h, 0f, 1f), new Vector3(h, 0f, 1f),
                new Vector3(0f, -h, 0f), new Vector3(0f, h, 0f), new Vector3(0f, -h, 1f), new Vector3(0f, h, 1f),
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(1f, 1f),
            };
            mesh.triangles = new[] { 0, 2, 1, 1, 2, 3, 4, 6, 5, 5, 6, 7 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
