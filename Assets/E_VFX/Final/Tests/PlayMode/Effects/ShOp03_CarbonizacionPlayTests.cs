// VFXFinal · A1 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-OP-03 · vista aislada (plan 6.3): prefab de vista generado + panel M_Muro_Panel con el material del panel,
    /// cámara de captura a 4 m y luz direccional. Necesita GenerateOnly -vfxOnly SH-OP-03.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp03_CarbonizacionPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string PrefabPath = Root + "Prefabs/Views/ShOp03_CarbonizacionView.prefab";
        private const string MaterialPath = Root + "Materials/SH-OP-03_Panel.mat";
        private const string MeshPath = Root + "Meshes/M_Muro_Panel.asset";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int BurnId = Shader.PropertyToID("_Quemado");
        private static readonly int HeatId = Shader.PropertyToID("_Calor");
        private static readonly int OriginId = Shader.PropertyToID("_OrigenQuemado");

        private readonly EntityId _panelId = new EntityId(5);
        private readonly Vector3 _cornerWorld = new Vector3(-1.35f, 0.15f, 0f);

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _panel;
        private GameObject _light;
        private MeshRenderer _renderer;
        private ShOp03_CarbonizacionView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
            Material material = null;
            Mesh mesh = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
#endif
            if (prefab == null || material == null || mesh == null)
            {
                Assert.Fail("Faltan assets generados (" + PrefabPath + ", " + MaterialPath + ", " + MeshPath + "): correr GenerateOnly -vfxOnly SH-OP-03.");
            }

            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            _scope.Cameras.Set(new[] { _rig.Camera });
            _rig.LookAt(new Vector3(0f, 1.1f, -4f), new Vector3(0f, 1.1f, 0f));

            _light = new GameObject("Luz");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            _light.transform.rotation = Quaternion.Euler(35f, 20f, 0f);

            _panel = new GameObject("Panel");
            _panel.AddComponent<MeshFilter>().sharedMesh = mesh;
            _renderer = _panel.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = material;
            _panel.AddComponent<EntityLink>().Assign(_panelId);

            _view = _scope.Instantiate(prefab).GetComponent<ShOp03_CarbonizacionView>();
            Assert.That(_view, Is.Not.Null);
            Assert.That(_view.Config, Is.Not.Null, "el prefab trae su config asignada");
            _view.AddTarget(_panel);
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_panel != null)
            {
                Object.DestroyImmediate(_panel);
            }

            if (_light != null)
            {
                Object.DestroyImmediate(_light);
            }
        }

        /// <summary>LECCIONES L6: la primera captura en el cuadro en que se crean luz y objetos sale distinta; dos cuadros reales antes.</summary>
        private static IEnumerator Warmup()
        {
            yield return null;
            yield return null;
        }

        private IEnumerator Settle(float seconds)
        {
            _scope.Advance(seconds);
            yield return null;
            yield return null;
        }

        private void Burn(float burn, float heat)
        {
            _scope.Publish(new BurnVisualCue(_panelId, burn, heat, _cornerWorld));
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return Warmup();
            Texture2D before = _rig.Capture();
            _scope.Bind();
            yield return Settle(1f);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.005f));
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return Warmup();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            Burn(0.5f, 1f);
            yield return Settle(1f);
            Texture2D burnt = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, burnt), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(burnt), Is.EqualTo(0f));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(burnt);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            Burn(0.6f, 0.8f);
            yield return Settle(1f);

            var block = new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(BurnId), Is.EqualTo(0.6f).Within(1e-3f));
            Assert.That(block.GetFloat(HeatId), Is.EqualTo(0.8f).Within(1e-3f));
            Vector4 origin = block.GetVector(OriginId);
            Assert.That(Vector3.Distance(new Vector3(origin.x, origin.y, origin.z), _cornerWorld), Is.LessThan(1e-4f));
        }

        [UnityTest]
        public IEnumerator View_ConvertsOriginToObjectSpace()
        {
            _panel.transform.SetPositionAndRotation(new Vector3(2f, 0.5f, 1f), Quaternion.Euler(0f, 30f, 0f));
            _panel.transform.localScale = Vector3.one * 2f;
            _scope.Bind();
            Burn(0.3f, 1f);
            yield return Settle(1f);

            var block = new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(block);
            Vector4 written = block.GetVector(OriginId);
            Vector3 expected = _panel.transform.InverseTransformPoint(_cornerWorld);
            Assert.That(Vector3.Distance(new Vector3(written.x, written.y, written.z), expected), Is.LessThan(1e-4f));
            Assert.That(ShOp03_CarbonizacionView.ToObjectSpace(_panel.transform, _cornerWorld), Is.EqualTo(expected));
        }

        [UnityTest]
        public IEnumerator Burn1_Heat0_HasNoEmissivePixels()
        {
            yield return Warmup();
            _scope.Bind();
            Burn(1f, 0f);
            yield return Settle(1f);
            // INT-3: captura de descarte (L16).
            Object.DestroyImmediate(_rig.Capture());
            Texture2D image = _rig.Capture();

            // INT-3: sólo el muro (centro del cuadro). En la corrida completa la escena del showcase queda cargada de tests
            // anteriores y el terreno naranja de SH-OP-02 entraba por el borde (0,98 % "emisivo" sin ninguna brasa).
            var wall = new RectInt(image.width * 3 / 10, image.height / 4, image.width * 4 / 10, image.height / 2);
            float emissive = ImageProbe.FractionWhere(image, wall, c => c.r > 0.8f && c.r > 2f * c.b);
            Assert.That(emissive, Is.EqualTo(0f), "quemado 1 y calor 0: carbón apagado");
            Object.DestroyImmediate(image);
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return Warmup();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            Burn(0.7f, 1f);
            yield return Settle(1f);

            _scope.Publish(new ResetCue());
            yield return Settle(0.1f);
            Texture2D reset = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Bind();
            Burn(0.4f, 1f);
            yield return Settle(0.5f);
            _scope.Publish(new BurnVisualCue(new EntityId(77), 1f, 1f, Vector3.zero));
            yield return Settle(0.5f);
            _scope.Publish(new ResetCue());
            yield return Settle(0.1f);

            Assert.That(_scope.Log.Errors, Is.Empty);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            _scope.Bind();
            Burn(0.4f, 1f);
            yield return Settle(0.5f);

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
        }
    }
}
