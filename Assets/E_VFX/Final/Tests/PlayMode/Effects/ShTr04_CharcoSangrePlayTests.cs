// VFXFinal · A2 · contrato v1
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-TR-04 aislado (plan 6.3): el prefab de la vista generado (con su prefab de decal) sobre un piso, en un ámbito
    /// de prueba con cámara URP propia mirando hacia abajo. Necesita los assets generados (C2 o C2b -vfxOnly SH-TR-04) y
    /// la Decal feature en el renderer.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr04_CharcoSangrePlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/ShTr04_CharcoSangreView.prefab";
        private const string TemplatePath = "Assets/E_VFX/Final/Materials/SH-TR-04_Charco.mat";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly Vector3 PoolCenter = new Vector3(0f, 0f, 2f);

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _floor;
        private GameObject _light;
        private Material _template;
        private ShTr04_CharcoSangreView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
            Material template = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            template = AssetDatabase.LoadAssetAtPath<Material>(TemplatePath);
#endif
            _template = template;
            if (prefab == null || _template == null)
            {
                Assert.Ignore("Faltan " + ViewPrefabPath + " o " + TemplatePath + " (los genera el builder de SH-TR-04).");
            }

            _scope = new TestScope(1);
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _rig.LookAt(PoolCenter + new Vector3(0f, 2.2f, -1.6f), PoolCenter, 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _light = new GameObject("Luz");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            _light.transform.rotation = Quaternion.LookRotation(new Vector3(0.3f, -1f, 0.5f));

            _floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            _floor.name = "Piso";
            _floor.transform.position = PoolCenter;
            _floor.transform.localScale = new Vector3(0.6f, 1f, 0.6f);

            _view = _scope.Instantiate(prefab).GetComponent<ShTr04_CharcoSangreView>();
            Assert.That(_view, Is.Not.Null, "El prefab no tiene ShTr04_CharcoSangreView.");
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_floor != null)
            {
                Object.Destroy(_floor);
            }

            if (_light != null)
            {
                Object.Destroy(_light);
            }
        }

        [Test]
        public void Renderer_HasDecalFeature()
        {
            var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(asset, Is.Not.Null, "URP activo");
            FieldInfo field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(field, Is.Not.Null, "URP 14: m_RendererDataList");
            var list = field.GetValue(asset) as ScriptableRendererData[];
            bool found = false;
            for (int i = 0; list != null && i < list.Length && !found; i++)
            {
                if (list[i] == null)
                {
                    continue;
                }

                foreach (ScriptableRendererFeature feature in list[i].rendererFeatures)
                {
                    if (feature != null && feature.GetType().Name == "DecalRendererFeature" && feature.isActive)
                    {
                        found = true;
                        break;
                    }
                }
            }

            Assert.That(found, Is.True, "algún renderer del pipeline tiene la Decal feature activa");
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return null;   // L6
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Advance(2f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.005f), "aceptación (a)");
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(new BloodPoolCue(1, PoolCenter, Vector3.up, 0.7f, 2f, true));
            _scope.Advance(2f);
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
            _scope.Publish(new BloodPoolCue(4, PoolCenter, Vector3.up, 0.6f, 4f, true));
            _scope.Advance(2f);
            yield return null;

            BloodPoolDecalView decal = _view.DecalOf(4);
            Assert.That(decal, Is.Not.Null);
            Material owned = decal.OwnedMaterial;
            Assert.That(owned.GetFloat("_Crecimiento"), Is.EqualTo(0.75f).Within(0.03f), "salida suave: a mitad de tiempo, 75 %");
            Assert.That(owned.GetFloat("_Secado"), Is.EqualTo(0f));
            Assert.That(decal.Projector.size.x, Is.EqualTo(2f * 0.6f / 0.92f).Within(1e-3f));
            Assert.That(Vector3.Dot(decal.transform.forward, Vector3.down), Is.GreaterThan(0.999f), "proyecta hacia el piso");

            _scope.Advance(2f + _view.Config.DrySeconds);
            yield return null;
            Assert.That(owned.GetFloat("_Crecimiento"), Is.EqualTo(1f));
            Assert.That(owned.GetFloat("_Secado"), Is.EqualTo(1f));
            Assert.That(_template.GetFloat("_Crecimiento"), Is.EqualTo(0f), "la plantilla no se toca");
        }

        [UnityTest]
        public IEnumerator Pool_OwnsOneMaterialPerInstance()
        {
            for (int i = 1; i <= 3; i++)
            {
                _scope.Publish(new BloodPoolCue(i, PoolCenter + new Vector3(i - 2, 0f, 0f), Vector3.up, 0.4f, 1f, true));
            }

            _scope.Advance(0.5f);
            yield return null;
            var owned = new HashSet<Material>();
            for (int i = 1; i <= 3; i++)
            {
                BloodPoolDecalView decal = _view.DecalOf(i);
                Assert.That(decal, Is.Not.Null);
                Assert.That(decal.OwnedMaterial, Is.Not.Null.And.Not.EqualTo(_template));
                Assert.That(decal.Projector.material, Is.SameAs(decal.OwnedMaterial));
                owned.Add(decal.OwnedMaterial);
            }

            Assert.That(owned.Count, Is.EqualTo(3), "una instancia de material por decal");
        }

        [UnityTest]
        public IEnumerator Scope_Dispose_DestroysMaterials()
        {
            _scope.Publish(new BloodPoolCue(1, PoolCenter, Vector3.up, 0.5f, 1f, true));
            _scope.Advance(0.2f);
            yield return null;
            Material owned = _view.DecalOf(1).OwnedMaterial;
            Assert.That(owned != null, Is.True);
            _scope.Dispose();
            yield return null;
            Assert.That(owned == null, Is.True, "al cerrar el ámbito el material propio se destruye");
        }

        [UnityTest]
        public IEnumerator InactiveCue_FadesAndReturnsToPool()
        {
            _scope.Publish(new BloodPoolCue(2, PoolCenter, Vector3.up, 0.5f, 1f, true));
            _scope.Advance(1f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            _scope.Publish(new BloodPoolCue(2, PoolCenter, Vector3.up, 0.5f, 0f, false));
            _scope.Advance(_view.Config.FadeSeconds + 0.2f);
            yield return null;
            _scope.Advance(0.1f);
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_view.ActiveCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new BloodPoolCue(1, PoolCenter, Vector3.up, 0.7f, 1f, true));
            _scope.Advance(1.5f);
            yield return null;
            _scope.Publish(new ResetCue());
            _scope.Advance(0.1f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, after), Is.LessThan(0.002f));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "los decals cortados vuelven al pool");
            Object.Destroy(neutral);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            for (int i = 0; i < 15; i++)
            {
                _scope.Publish(new BloodPoolCue(i + 1, PoolCenter + new Vector3((i % 5) * 0.3f, 0f, 0f), Vector3.up, 0.3f, 0.5f, true));
            }

            _scope.Publish(new BloodPoolCue(99, PoolCenter, Vector3.zero, 0f, 0f, false));
            _scope.Advance(4f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.LessThanOrEqualTo(12), "tope del pool");
            _scope.Publish(new ResetCue());
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new BloodPoolCue(1, PoolCenter, Vector3.up, 0.5f, 1f, true));
            _scope.Advance(0.05f, 1);
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }
    }
}
