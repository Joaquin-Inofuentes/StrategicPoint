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
    /// SH-OP-01 · vista aislada (plan 6.3): prefab de vista generado + muro M_Muro_Panel con el material generado,
    /// cámara de captura a 4 m y una luz direccional. Necesita haber corrido GenerateOnly -vfxOnly SH-OP-01.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp01_DegradacionPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string PrefabPath = Root + "Prefabs/Views/ShOp01_DegradacionView.prefab";
        private const string MaterialPath = Root + "Materials/SH-OP-01_Degradacion.mat";
        private const string MeshPath = Root + "Meshes/M_Muro_Panel.asset";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int IntegrityId = Shader.PropertyToID("_Integridad");
        private static readonly int BurnId = Shader.PropertyToID("_Quemado");
        private static readonly int Impact0Id = Shader.PropertyToID("_Impacto0");

        private readonly EntityId _wallId = new EntityId(7);

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _wall;
        private GameObject _light;
        private MeshRenderer _renderer;
        private ShOp01_DegradacionView _view;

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
                Assert.Fail("Faltan assets generados (" + PrefabPath + ", " + MaterialPath + ", " + MeshPath + "): correr GenerateOnly -vfxOnly SH-OP-01.");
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

            _wall = new GameObject("Muro");
            _wall.AddComponent<MeshFilter>().sharedMesh = mesh;
            _renderer = _wall.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = material;
            _wall.AddComponent<EntityLink>().Assign(_wallId);

            _view = _scope.Instantiate(prefab).GetComponent<ShOp01_DegradacionView>();
            Assert.That(_view, Is.Not.Null, "el prefab tiene ShOp01_DegradacionView");
            Assert.That(_view.Config, Is.Not.Null, "el prefab trae su config asignada");
            _view.AddTarget(_wall);
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_wall != null)
            {
                Object.DestroyImmediate(_wall);
            }

            if (_light != null)
            {
                Object.DestroyImmediate(_light);
            }
        }

        private IEnumerator Settle(float seconds)
        {
            _scope.Advance(seconds);
            yield return null;
            yield return null;
        }

        private void Damage(float integrity, float burn, float radius)
        {
            _scope.Publish(new SurfaceDamageCue(_wallId, integrity, 2, new Vector3(0.2f, 1.0f, 0f), radius, burn));
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            // INT-3: en batch ninguna cámara dibuja sola: la PRIMERA Render() de la escena recién armada sale distinta
            // (26 % de píxeles; luz/sombras recién creadas). Se descarta una captura de calentamiento.
            yield return null;
            Object.DestroyImmediate(_rig.Capture());
            Texture2D before = _rig.Capture();
            _scope.Bind();
            yield return Settle(1f);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.005f));
            Assert.That(_renderer.HasPropertyBlock(), Is.False, "sin cues la vista no escribe nada");
            Assert.That(ImageProbe.IsUniform(after), Is.False, "el muro se ve");
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            Damage(0.3f, 0f, 1f);
            yield return Settle(1f);
            Texture2D damaged = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, damaged), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(damaged), Is.EqualTo(0f));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(damaged);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            Damage(0.4f, 0.6f, 0.8f);
            yield return Settle(1f);

            var block = new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(IntegrityId), Is.EqualTo(0.4f).Within(1e-3f));
            Assert.That(block.GetFloat(BurnId), Is.EqualTo(0.6f).Within(1e-3f));
            Vector4 impact = block.GetVector(Impact0Id);
            Assert.That(impact.w, Is.EqualTo(0.8f).Within(1e-3f), "radio en espacio objeto (escala 1)");
            Assert.That(new Vector3(impact.x, impact.y, impact.z), Is.EqualTo(new Vector3(0.2f, 1.0f, 0f)), "punto en espacio objeto");
        }

        [UnityTest]
        public IEnumerator Integrity0_ShowsTheBackground_AndBurn1_Darkens()
        {
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            _wall.SetActive(false);
            Texture2D empty = _rig.Capture();
            _wall.SetActive(true);
            RectInt wallRect = WallRect(neutral, empty);
            float neutralLuma = ImageProbe.MeanLuminance(neutral, wallRect);

            Damage(1f, 1f, 0f);
            yield return Settle(1f);
            Texture2D burnt = _rig.Capture();
            float burntLuma = ImageProbe.MeanLuminance(burnt, wallRect);
            Assert.That(burntLuma, Is.LessThan(neutralLuma * 0.7f), "quemado 1: la luminancia baja 30 % o más");

            Damage(0f, 0f, 0f);
            yield return Settle(1f);
            Texture2D broken = _rig.Capture();
            float changedVsEmpty = ImageProbe.ChangedFraction(broken, empty, wallRect);
            Assert.That(1f - changedVsEmpty, Is.GreaterThan(0.05f), "integridad 0: al menos 5 % del muro deja ver el fondo");
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(empty);
            Object.DestroyImmediate(burnt);
            Object.DestroyImmediate(broken);
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            Damage(0.2f, 0.5f, 1f);
            yield return Settle(1f);

            _scope.Publish(new ResetCue());
            yield return Settle(0.1f);
            Texture2D reset = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Assert.That(_renderer.HasPropertyBlock(), Is.False, "ResetCue quita todo lo que escribió la vista");
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Bind();
            Damage(0.5f, 0.2f, 0.6f);
            yield return Settle(0.5f);
            _scope.Publish(new SurfaceDamageCue(new EntityId(99), 0f, 3, Vector3.zero, 1f, 1f));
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
            Damage(0.5f, 0.2f, 0.6f);
            yield return Settle(0.5f);

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
        }

        /// <summary>Rectángulo del muro en la captura: píxeles que cambian entre la captura con muro y sin él.</summary>
        private static RectInt WallRect(Texture2D withWall, Texture2D without)
        {
            int minX = withWall.width, minY = withWall.height, maxX = -1, maxY = -1;
            Color32[] a = withWall.GetPixels32();
            Color32[] b = without.GetPixels32();
            for (int y = 0; y < withWall.height; y++)
            {
                for (int x = 0; x < withWall.width; x++)
                {
                    int i = y * withWall.width + x;
                    if (Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b) > 12)
                    {
                        minX = Mathf.Min(minX, x);
                        minY = Mathf.Min(minY, y);
                        maxX = Mathf.Max(maxX, x);
                        maxY = Mathf.Max(maxY, y);
                    }
                }
            }

            Assert.That(maxX, Is.GreaterThan(minX), "el muro tiene que verse en la captura");
            return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }
    }
}
