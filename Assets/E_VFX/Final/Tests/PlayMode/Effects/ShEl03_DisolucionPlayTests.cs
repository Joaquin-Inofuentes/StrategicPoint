// VFXFinal · A2 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-EL-03 aislado (plan 6.3): el prefab de vista generado, dirigido a un "cuerpo" de dos piezas (cápsula y cabeza)
    /// con el material del soldado, en un ámbito de prueba con cámara URP propia. Necesita los assets generados (C2 o
    /// C2b -vfxOnly SH-EL-03).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl03_DisolucionPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/ShEl03_DisolucionView.prefab";
        private const string MaterialPath = "Assets/E_VFX/Final/Materials/SH-EL-03_Soldado.mat";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly EntityId BodyId = new EntityId(7);
        private static readonly Vector3 BodyFeet = new Vector3(0f, 0f, 1.5f);

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _body;
        private GameObject _light;
        private Renderer[] _renderers;
        private ShEl03_DisolucionView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
            Material material = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
#endif
            if (prefab == null || material == null)
            {
                Assert.Ignore("Faltan " + ViewPrefabPath + " o " + MaterialPath + " (los genera el builder de SH-EL-03).");
            }

            _scope = new TestScope(1);
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _rig.LookAt(new Vector3(0f, 1.0f, -1.2f), BodyFeet + new Vector3(0f, 0.95f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _light = new GameObject("Luz");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            _light.transform.rotation = Quaternion.LookRotation(new Vector3(0.3f, -0.6f, 1f));

            _body = new GameObject("Cuerpo");
            _body.transform.position = BodyFeet;
            _body.AddComponent<EntityLink>().Assign(BodyId);
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            trunk.name = "Tronco";
            trunk.transform.SetParent(_body.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            trunk.transform.localScale = new Vector3(0.5f, 0.8f, 0.35f);
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Cabeza";
            head.transform.SetParent(_body.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.75f, 0f);
            head.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            _renderers = _body.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].sharedMaterial = material;
                _renderers[i].shadowCastingMode = ShadowCastingMode.On;
            }

            _view = _scope.Instantiate(prefab).GetComponent<ShEl03_DisolucionView>();
            Assert.That(_view, Is.Not.Null, "El prefab no tiene ShEl03_DisolucionView.");
            _view.AddTarget(_body);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_body != null)
            {
                Object.Destroy(_body);
            }

            if (_light != null)
            {
                Object.Destroy(_light);
            }
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return null;   // L6
            yield return null;
            Object.Destroy(_rig.Capture());   // INT-3: la PRIMERA Render() sale distinta aun tras dos cuadros (6,6 %)
            Texture2D before = _rig.Capture();
            _scope.Advance(2f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.001f));
            Assert.That(_renderers[0].HasPropertyBlock(), Is.False);
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(new DissolveCue(BodyId, 2f, Vector3.up, false));
            _scope.Advance(1.2f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Publish(new DissolveCue(BodyId, 2f, new Vector3(0f, 2f, 0f), false));
            _scope.Advance(1f);
            yield return null;

            var block = new MaterialPropertyBlock();
            _renderers[0].GetPropertyBlock(block);
            float expected = Mathf.Pow(0.5f, _view.Config.Ease);
            Assert.That(block.GetFloat("_Disolucion"), Is.EqualTo(expected).Within(0.03f));
            Vector4 dir = block.GetVector("_DireccionDisolucion");
            Assert.That(new Vector3(dir.x, dir.y, dir.z), Is.EqualTo(Vector3.up), "dirección normalizada, en mundo");
            Vector4 center = block.GetVector("_CentroDisolucion");
            Assert.That(center.y, Is.GreaterThan(BodyFeet.y + 0.5f).And.LessThan(BodyFeet.y + 1.5f), "centro del cuerpo entero");
            Assert.That(_view.DissolveOf(0), Is.EqualTo(expected).Within(0.03f));
        }

        [UnityTest]
        public IEnumerator Dissolve_AtOne_HidesBodyAndShadows()
        {
            _scope.Publish(new DissolveCue(BodyId, 1f, Vector3.up, false));
            _scope.Advance(0.97f);
            yield return null;
            Assert.That(_renderers[0].shadowCastingMode, Is.EqualTo(ShadowCastingMode.Off), "DisableShadowsAt 0,9");
            Assert.That(_renderers[0].enabled, Is.True);
            _scope.Advance(0.1f);
            yield return null;
            Assert.That(_renderers[0].enabled, Is.False, "en 1 se apagan los renderers");
            Assert.That(_renderers[1].enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new DissolveCue(BodyId, 1f, Vector3.up, false));
            _scope.Advance(2f);
            yield return null;
            _scope.Publish(new ResetCue());
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, after), Is.LessThan(0.002f));
            Assert.That(_renderers[0].HasPropertyBlock(), Is.False, "Clear quita el bloque");
            Object.Destroy(neutral);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator View_RestoresShadowsOnReset()
        {
            _scope.Publish(new DissolveCue(BodyId, 1f, Vector3.up, false));
            _scope.Advance(2f);
            yield return null;
            Assert.That(_renderers[0].enabled, Is.False);
            _scope.Publish(new ResetCue());
            yield return null;
            for (int i = 0; i < _renderers.Length; i++)
            {
                Assert.That(_renderers[i].enabled, Is.True);
                Assert.That(_renderers[i].shadowCastingMode, Is.EqualTo(ShadowCastingMode.On));
            }
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(new DissolveCue(BodyId, 1f, Vector3.zero, false));
            _scope.Publish(new DissolveCue(new EntityId(99), 1f, Vector3.up, false));
            _scope.Publish(new DissolveCue(BodyId, 0f, Vector3.up, true));
            _scope.Advance(4f);
            yield return null;
            _scope.Publish(new ResetCue());
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new DissolveCue(BodyId, 1f, Vector3.up, false));
            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_renderers[0].HasPropertyBlock(), Is.False);
        }
    }
}
