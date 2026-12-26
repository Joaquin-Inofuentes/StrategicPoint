// VFXFinal · A4 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-TR-02 aislado: el prefab de vista generado (<c>Prefabs/Views/ShTr02_VidrioRotoView.prefab</c>) dirigido a un paño
    /// con M_Vidrio_Esquirlas y el material generado, delante de franjas de colores. Los 6 casos estándar (plan 6.3) más
    /// el estallido (apaga el paño) y el requisito de Opaque Texture.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr02_VidrioRotoPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/ShTr02_VidrioRotoView.prefab";
        private const string MaterialPath = Root + "Materials/SH-TR-02_VidrioRoto.mat";
        private const string MeshPath = Root + "Meshes/M_Vidrio_Esquirlas.asset";
        private const float MinChanged = 0.02f;   // capture.minChangedVsNeutral del seed

        private static readonly int FracturaId = Shader.PropertyToID("_Fractura");
        private static readonly int EstallidoId = Shader.PropertyToID("_Estallido");
        private static readonly int PuntoImpactoId = Shader.PropertyToID("_PuntoImpacto");

        private TestScope _scope;
        private CaptureRig _rig;
        private ShTr02_VidrioRotoView _view;
        private MeshRenderer _pane;
        private GameObject _backdrop;
        private readonly EntityId _glass = new EntityId(5);

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
            Material material = null;
            Mesh mesh = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
#endif
            if (prefab == null || material == null || mesh == null)
            {
                Assert.Ignore("Faltan assets generados de SH-TR-02 (correr GenerateOnly -vfxOnly SH-TR-02).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.Camera.GetUniversalAdditionalCameraData().requiresColorOption = CameraOverrideOption.On;
            _rig.LookAt(new Vector3(0f, 0f, -3.2f), Vector3.zero, 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _backdrop = BuildBackdrop();
            var paneObject = new GameObject("Vidrio");
            paneObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            _pane = paneObject.AddComponent<MeshRenderer>();
            _pane.sharedMaterial = material;
            EntityLink link = paneObject.AddComponent<EntityLink>();
            link.SetKey("Vidrio");
            link.Assign(_glass);

            _view = _scope.Instantiate(prefab).GetComponent<ShTr02_VidrioRotoView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene ShTr02_VidrioRotoView");
            _view.AddTarget(paneObject);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_pane != null)
            {
                Object.DestroyImmediate(_pane.gameObject);
            }

            if (_backdrop != null)
            {
                Object.DestroyImmediate(_backdrop);
            }
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            Assert.That(_pane.HasPropertyBlock(), Is.False, "sin cues la vista no escribe nada");
            Assert.That(_pane.enabled, Is.True);
            Assert.That(_view.CurrentCrack(0), Is.EqualTo(0f));
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            Texture2D before = _rig.Capture();
            _scope.Publish(new GlassCrackCue(_glass, new Vector3(0.3f, 0.2f, 0f), 0.8f, false, Vector3.forward));
            _scope.Advance(0.3f);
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
            _scope.Publish(new GlassCrackCue(_glass, new Vector3(0.5f, -0.375f, 0f), 0.6f, false, Vector3.forward));
            _scope.Advance(0.3f);
            yield return null;

            var block = new MaterialPropertyBlock();
            _pane.GetPropertyBlock(block);
            Assert.That(block.GetFloat(FracturaId), Is.EqualTo(0.6f).Within(1e-3f));
            Assert.That(block.GetFloat(EstallidoId), Is.EqualTo(0f));
            Vector4 impact = block.GetVector(PuntoImpactoId);
            Assert.That(impact.x, Is.EqualTo(0.75f).Within(1e-3f));
            Assert.That(impact.y, Is.EqualTo(0.25f).Within(1e-3f));

            _scope.Publish(new GlassCrackCue(_glass, Vector3.zero, 1f, true, Vector3.forward));
            _scope.Advance(0.4f);
            yield return null;
            _pane.GetPropertyBlock(block);
            Assert.That(block.GetFloat(EstallidoId), Is.GreaterThan(0f).And.LessThan(1f));

            _scope.Advance(1f);
            yield return null;
            _pane.GetPropertyBlock(block);
            Assert.That(block.GetFloat(EstallidoId), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(_pane.enabled, Is.False, "al terminar el estallido no queda vidrio en el marco");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new GlassCrackCue(_glass, Vector3.zero, 1f, true, Vector3.forward));
            _scope.Advance(2f);
            yield return null;
            _scope.Publish(new ResetCue());
            yield return null;
            Texture2D reset = _rig.Capture();

            Assert.That(_pane.enabled, Is.True);
            Assert.That(_pane.HasPropertyBlock(), Is.False);
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(new GlassCrackCue(_glass, Vector3.zero, 0.4f, false, Vector3.forward));
            _scope.Publish(new GlassCrackCue(new EntityId(99), Vector3.zero, 1f, true, Vector3.forward));   // otro vidrio: se ignora
            _scope.Advance(1f);
            yield return null;
            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_pane.enabled, Is.True);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new GlassCrackCue(_glass, Vector3.zero, 0.5f, false, Vector3.forward));
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_pane.HasPropertyBlock(), Is.False);
        }

        [Test]
        public void Camera_HasOpaqueTexture()
        {
            // La refracción lee Scene Color: la cámara del showcase pide la Opaque Texture (ConfigureCamera) y acá también.
            UniversalAdditionalCameraData data = _rig.Camera.GetUniversalAdditionalCameraData();
            Assert.That(data.requiresColorOption, Is.EqualTo(CameraOverrideOption.On));
            Assert.That(data.requiresColorTexture, Is.True);
        }

        private static GameObject BuildBackdrop()
        {
            var root = new GameObject("Franjas");
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            Color[] colors = { Color.red, Color.yellow, Color.blue, Color.green, Color.white, Color.black };
            for (int i = 0; i < colors.Length; i++)
            {
                GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Quad);
                stripe.transform.SetParent(root.transform, false);
                stripe.transform.localPosition = new Vector3(-1.5f + 0.6f * i, 0f, 1.5f);
                stripe.transform.localScale = new Vector3(0.6f, 3f, 1f);
                var material = new Material(shader);
                material.SetColor("_BaseColor", colors[i]);
                stripe.GetComponent<MeshRenderer>().sharedMaterial = material;
            }

            return root;
        }
    }
}
