// VFXFinal · A2 · contrato v1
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
    /// SH-OP-04 aislado (plan 6.3): el prefab de vista generado, dirigido a un panel con el material de pared, en un
    /// ámbito de prueba con cámara URP propia. Necesita los assets generados (C2 o C2b -vfxOnly SH-OP-04).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp04_SangreEscurridaPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/ShOp04_SangreEscurridaView.prefab";
        private const string WallMaterialPath = "Assets/E_VFX/Final/Materials/SH-OP-04_Pared.mat";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly EntityId WallId = new EntityId(5);
        private static readonly Vector3 WallCenter = new Vector3(0f, 1.1f, 2f);

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _wall;
        private GameObject _light;
        private ShOp04_SangreEscurridaView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
            Material material = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            material = AssetDatabase.LoadAssetAtPath<Material>(WallMaterialPath);
#endif
            if (prefab == null || material == null)
            {
                Assert.Ignore("Faltan " + ViewPrefabPath + " o " + WallMaterialPath + " (los genera el builder de SH-OP-04).");
            }

            _scope = new TestScope(1);
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _rig.LookAt(new Vector3(0f, 1.2f, -1.2f), WallCenter, 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _light = new GameObject("Luz");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            _light.transform.rotation = Quaternion.LookRotation(new Vector3(0.3f, -0.6f, 1f));

            _wall = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _wall.name = "Pared";
            _wall.transform.position = WallCenter;
            _wall.transform.localScale = new Vector3(3f, 2.2f, 1f);
            _wall.GetComponent<Renderer>().sharedMaterial = material;
            _wall.AddComponent<EntityLink>().Assign(WallId);

            _view = _scope.Instantiate(prefab).GetComponent<ShOp04_SangreEscurridaView>();
            Assert.That(_view, Is.Not.Null, "El prefab no tiene ShOp04_SangreEscurridaView.");
            _view.AddTarget(_wall);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_wall != null)
            {
                Object.Destroy(_wall);
            }

            if (_light != null)
            {
                Object.Destroy(_light);
            }
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return null;   // L6: la primera captura del cuadro en que se crean luces/objetos sale distinta
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Advance(2f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.001f));
            Assert.That(ImageProbe.FractionWhere(after, ImageProbe.Full(after), IsBloodRed), Is.EqualTo(0f), "aceptación (e): sin cue, 0 píxeles rojos");
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6: la primera captura del cuadro en que se crean luces/objetos sale distinta
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(new BloodDripCue(WallId, WallCenter + new Vector3(0f, 0.6f, 0f), Vector3.back, 1f));
            _scope.Advance(3f);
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
            Vector3 point = WallCenter + new Vector3(0.2f, 0.5f, 0f);
            _scope.Publish(new BloodDripCue(WallId, point, Vector3.back, 0.8f));
            float drip = _view.Config.DripSeconds;
            _scope.Advance(drip * 0.5f);
            yield return null;

            var block = new MaterialPropertyBlock();
            _wall.GetComponent<Renderer>().GetPropertyBlock(block);
            Vector4 local = block.GetVector("_PuntoImpacto");
            Vector3 expected = _wall.transform.InverseTransformPoint(point);
            Assert.That(Vector3.Distance(new Vector3(local.x, local.y, local.z), expected), Is.LessThan(1e-4f), "punto en espacio objeto");
            Assert.That(block.GetFloat("_Cantidad"), Is.EqualTo(0.8f).Within(1e-4f));
            Assert.That(block.GetFloat("_Escurrido"), Is.EqualTo(0.5f).Within(0.05f));
            Assert.That(block.GetFloat("_Secado"), Is.EqualTo(0f));

            _scope.Advance(drip * 0.5f + _view.Config.DrySeconds);
            yield return null;
            _wall.GetComponent<Renderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat("_Escurrido"), Is.EqualTo(1f));
            Assert.That(block.GetFloat("_Secado"), Is.EqualTo(1f), "View_DripGrowsThenDries: después del escurrido, seca");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new BloodDripCue(WallId, WallCenter, Vector3.back, 1f));
            _scope.Advance(2f);
            yield return null;
            _scope.Publish(new ResetCue());
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, after), Is.LessThan(0.002f));
            Assert.That(_wall.GetComponent<Renderer>().HasPropertyBlock(), Is.False, "Clear quita el bloque");
            Object.Destroy(neutral);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(new BloodDripCue(WallId, WallCenter, Vector3.back, 1f));
            _scope.Publish(new BloodDripCue(new EntityId(99), WallCenter, Vector3.back, 1f));
            _scope.Advance(8f);
            yield return null;
            _scope.Publish(new ResetCue());
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new BloodDripCue(WallId, WallCenter, Vector3.back, 1f));
            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        private static bool IsBloodRed(Color c)
        {
            return c.r > 0.15f && c.r > c.g * 3f && c.r > c.b * 3f;
        }
    }
}
