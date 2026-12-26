// VFXFinal · A3 · contrato v1 · ola 5 (W5_H2): tablero de 24 franjas como la estación
using System.Collections;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-EL-04 aislado: el prefab de vista generado (<c>Prefabs/Views/ShEl04_DistorsionCalorView.prefab</c>) delante de
    /// franjas de colores. Los 6 casos estándar (plan 6.3), la Opaque Texture, el billboard y la devolución al pool.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl04_DistorsionCalorPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/ShEl04_DistorsionCalorView.prefab";
        private const float MinChanged = 0.01f;   // capture.minChangedVsNeutral del seed

        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");

        private TestScope _scope;
        private CaptureRig _rig;
        private ShEl04_DistorsionCalorView _view;
        private GameObject _backdrop;
        private GameObject _prefab = null;

        [SetUp]
        public void SetUp()
        {
#if UNITY_EDITOR
            _prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (_prefab == null)
            {
                Assert.Ignore("Faltan assets generados de SH-EL-04 (correr GenerateOnly -vfxOnly SH-EL-04).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.Camera.GetUniversalAdditionalCameraData().requiresColorOption = CameraOverrideOption.On;
            _rig.Camera.GetUniversalAdditionalCameraData().requiresDepthOption = CameraOverrideOption.On;
            _rig.LookAt(new Vector3(0f, 1.2f, -3.5f), new Vector3(0f, 1.2f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });
            _backdrop = BuildBackdrop();
            _view = _scope.Instantiate(_prefab).GetComponent<ShEl04_DistorsionCalorView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene ShEl04_DistorsionCalorView");
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_backdrop != null)
            {
                Object.DestroyImmediate(_backdrop);
            }
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            Assert.That(_view.ActiveSourceCount, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6
            yield return null;
            Texture2D before = _rig.Capture();
            Haze(1, new Vector3(0f, 0f, 0f), 0.8f, 1f);
            Step(1f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            Haze(2, new Vector3(0.3f, 0f, 0f), 0.7f, 0.8f);
            HeatHazeQuadView quad = _view.QuadOf(2);
            Assert.That(quad, Is.Not.Null);
            Assert.That(quad.transform.position, Is.EqualTo(new Vector3(0.3f, _view.Config.HeightOffset, 0f)));
            Assert.That(quad.transform.localScale.x, Is.EqualTo(0.7f * _view.Config.WidthPerRadius).Within(1e-4f));

            Step(_view.Config.FadeSeconds * 0.5f);
            yield return null;
            Assert.That(quad.CurrentIntensity, Is.GreaterThan(0f).And.LessThan(0.8f), "fundido de entrada");

            Step(_view.Config.FadeSeconds + 1f);
            yield return null;
            var block = new MaterialPropertyBlock();
            quad.GetComponent<MeshRenderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat(IntensityId), Is.EqualTo(0.8f).Within(0.02f));
            Vector3 toCamera = _rig.Camera.transform.position - quad.transform.position;
            toCamera.y = 0f;
            Assert.That(Vector3.Dot(quad.transform.forward, toCamera.normalized), Is.LessThan(-0.99f), "BillboardY: la cara -Z mira a la cámara");
        }

        [UnityTest]
        public IEnumerator Pool_ReturnsAfterFade()
        {
            Haze(3, Vector3.zero, 0.6f, 1f);
            Step(1f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1));

            _scope.Publish(new HeatHazeCue(3, Vector3.zero, 0f, 0f, false));
            Step(_view.Config.FadeSeconds * 0.5f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1), "a mitad del fundido sigue alquilado");
            Step(_view.Config.FadeSeconds);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6
            yield return null;
            Texture2D neutral = _rig.Capture();
            Haze(1, Vector3.zero, 0.8f, 1f);
            Step(1f);
            yield return null;
            _scope.Publish(new ResetCue());
            _scope.Advance(0.02f, 1);
            yield return null;
            Texture2D reset = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(new HeatHazeCue(9, Vector3.zero, 0f, 0f, false));   // apagar una que no existe
            Haze(10, Vector3.zero, -1f, 4f);                                  // fuera de rango
            Haze(10, Vector3.one, 0.5f, 0.5f);                                // misma fuente: se mueve
            Step(1f);
            yield return null;

            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_view.ActiveSourceCount, Is.EqualTo(1));
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            Haze(1, Vector3.zero, 0.8f, 1f);
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [Test]
        public void Camera_HasOpaqueTexture()
        {
            // La refracción lee Scene Color: la cámara del showcase pide la Opaque Texture (ConfigureCamera) y acá también.
            UniversalAdditionalCameraData data = _rig.Camera.GetUniversalAdditionalCameraData();
            Assert.That(data.requiresColorOption, Is.EqualTo(CameraOverrideOption.On));
            Assert.That(data.requiresColorTexture, Is.True);
        }

        [Test]
        public void Material_SubtleAndDrawnBeforeFlames()
        {
            // Ola 5 (REV-A §12): fuerza sutil dentro del rango declarado y cola Transparent-1, para que el cuadro (que copia
            // la escena opaca) no tape las llamas ni el humo de la cola 3000 que quedan detrás de él.
            Haze(4, Vector3.zero, 0.7f, 1f);
            HeatHazeQuadView quad = _view.QuadOf(4);
            Assert.That(quad, Is.Not.Null);
            Material material = quad.GetComponent<MeshRenderer>().sharedMaterial;
            Assert.That(material.GetFloat("_FuerzaDistorsion"), Is.InRange(0.03f, 0.05f));
            Assert.That(material.renderQueue, Is.LessThan((int)UnityEngine.Rendering.RenderQueue.Transparent));
            Assert.That(material.renderQueue, Is.GreaterThan((int)UnityEngine.Rendering.RenderQueue.GeometryLast));
        }

        private void Haze(int id, Vector3 position, float radius, float strength)
        {
            _scope.Publish(new HeatHazeCue(id, position, radius, strength, true));
        }

        /// <summary>Avanza el reloj, el pool y los cuadros de forma determinista.</summary>
        private void Step(float seconds)
        {
            const int steps = 20;
            float dt = seconds / steps;
            HeatHazeQuadView[] quads = _scope.Root.GetComponentsInChildren<HeatHazeQuadView>(false);
            BillboardY[] boards = _scope.Root.GetComponentsInChildren<BillboardY>(false);
            for (int i = 0; i < steps; i++)
            {
                _scope.Advance(dt, 1);
                for (int q = 0; q < quads.Length; q++)
                {
                    quads[q].Advance(dt);
                    quads[q].ApplyFrame();
                }
            }

            for (int b = 0; b < boards.Length; b++)
            {
                boards[b].Face();
            }

            _scope.Advance(0f, 1);
        }

        /// <summary>
        /// Tablero de 3,2 m como el de la estación (L18): ola 5, 24 franjas de 13,3 cm (antes 8 de 40 cm) con los mismos
        /// 8 colores repetidos; con la fuerza sutil (0,03) el cambio sale de los bordes.
        /// </summary>
        private static GameObject BuildBackdrop()
        {
            var root = new GameObject("Franjas");
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            Color[] colors = { Color.black, Color.white, Color.red, Color.white, Color.blue, Color.white, Color.black, Color.yellow };
            var materials = new Material[colors.Length];
            for (int c = 0; c < colors.Length; c++)
            {
                materials[c] = new Material(shader);
                materials[c].SetColor("_BaseColor", colors[c]);
            }

            const int count = 24;
            const float width = 3.2f / count;
            for (int i = 0; i < count; i++)
            {
                GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Quad);
                stripe.transform.SetParent(root.transform, false);
                stripe.transform.localPosition = new Vector3(-1.6f + width * (i + 0.5f), 1.2f, 1.5f);
                stripe.transform.localScale = new Vector3(width, 3f, 1f);
                stripe.GetComponent<MeshRenderer>().sharedMaterial = materials[i % colors.Length];
            }

            return root;
        }
    }
}
