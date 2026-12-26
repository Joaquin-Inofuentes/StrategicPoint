// VFXFinal · A5 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// PP-01 · Shock de explosión, vista aislada (plan 6.3 + tests de la ficha): globals por cámara y la feature
    /// "PP-01 Shock" del renderer 2 (necesita <c>Materials/PP-01_Shock.mat</c> generado). Escena de prueba: cubos
    /// iluminados sobre fondo liso, para que la distorsión y la aberración tengan bordes que mover.
    /// </summary>
    [Category("Effects")]
    public sealed class Pp01_ShockExplosionPlayTests
    {
        private const float MinChangedVsNeutral = 0.01f;   // seed: capture.minChangedVsNeutral
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Pp01_ShockExplosionView.prefab";

        private static readonly int CenterId = Shader.PropertyToID("_VFX_ShockCenter");
        private static readonly int ProgressId = Shader.PropertyToID("_VFX_ShockProgress");
        private static readonly int StrengthId = Shader.PropertyToID("_VFX_ShockStrength");

        private readonly List<GameObject> _props = new List<GameObject>();
        private TestScope _scope;
        private CaptureRig _rig;
        private Pp01_ShockExplosionViewConfig _config;
        private Pp01_ShockExplosionView _view;

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope(13);
            _rig = new CaptureRig(480, 270);
            _rig.LookAt(new Vector3(0f, 1.5f, -6f), new Vector3(0f, 1f, 0f), 50f);
            _rig.Camera.clearFlags = CameraClearFlags.SolidColor;
            _rig.Camera.backgroundColor = new Color(0.25f, 0.3f, 0.4f, 1f);
            _scope.Cameras.Set(new[] { _rig.Camera });
            BuildScene();
            _config = ScriptableObject.CreateInstance<Pp01_ShockExplosionViewConfig>();
            _view = _scope.AddView<Pp01_ShockExplosionView>("Shock");
            _view.Configure(_config);
        }

        [TearDown]
        public void TearDown()
        {
            _scope.Dispose();
            _rig.Dispose();
            for (int i = 0; i < _props.Count; i++)
            {
                Object.DestroyImmediate(_props[i]);
            }

            _props.Clear();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            RequireUrp();
            Texture2D before = _rig.Capture();
            _scope.Bind();
            Advance(0.5f);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.002f), "fuerza 0: imagen idéntica");
            Assert.That(_rig.Globals.Contains(StrengthId), Is.False);
            Destroy(before, after);
        }

        [Test]
        public void Cue_ChangesPixels()
        {
            RequireUrp();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();

            _scope.Publish(new ScreenShockCue(new Vector3(0f, 1f, 0f), 1f, 1.2f));
            Advance(0.3f);
            Texture2D shocked = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, shocked), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(shocked), Is.EqualTo(0f));
            Destroy(neutral, shocked);
        }

        [Test]
        public void Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            _scope.Publish(new ScreenShockCue(new Vector3(0f, 1f, 0f), 0.8f, 1f));
            Advance(0.25f);

            Assert.That(_rig.Globals.TryGetValue(StrengthId, out Vector4 strength), Is.True);
            Assert.That(strength.x, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(_rig.Globals.TryGetValue(ProgressId, out Vector4 progress), Is.True);
            Assert.That(progress.x, Is.EqualTo(0.25f).Within(1e-4f));
            Assert.That(_rig.Globals.TryGetValue(CenterId, out Vector4 center), Is.True);
            Assert.That(center.x, Is.EqualTo(0.5f).Within(0.05f), "el punto mirado queda cerca del centro de la pantalla");
            Assert.That(center.z, Is.EqualTo(1f), "delante de la cámara");
            Assert.That(center.w, Is.GreaterThan(5f), "distancia en metros");

            Advance(1f);
            Assert.That(_rig.Globals.Contains(StrengthId), Is.False, "al terminar deja la fuerza en 0");
            Assert.That(_view.IsActive, Is.False);
        }

        [Test]
        public void View_KeepsStrongestShock()
        {
            _scope.Bind();
            _scope.Publish(new ScreenShockCue(new Vector3(1f, 0f, 0f), 0.9f, 1.2f));
            Advance(0.2f);
            _scope.Publish(new ScreenShockCue(new Vector3(-1f, 0f, 0f), 0.3f, 0.7f));

            Assert.That(_view.Strength, Is.EqualTo(0.9f), "el débil no reemplaza al fuerte en curso");
            Assert.That(_view.Origin.x, Is.EqualTo(1f));

            Advance(0.8f);   // progreso 0,83: restante 0,9 x 0,17^2 = 0,026
            _scope.Publish(new ScreenShockCue(new Vector3(-1f, 0f, 0f), 0.3f, 0.7f));
            Assert.That(_view.Strength, Is.EqualTo(0.3f), "ahora sí lo reemplaza");
            Assert.That(_view.Origin.x, Is.EqualTo(-1f));
            Assert.That(_view.Progress, Is.EqualTo(0f).Within(1e-4f));
        }

        [Test]
        public void Globals_ArePerCamera()
        {
            using var outside = new CaptureRig(64, 36);
            outside.LookAt(new Vector3(0f, 1.5f, -6f), Vector3.zero, 50f);
            _scope.Bind();
            _scope.Publish(new ScreenShockCue(Vector3.zero, 1f, 1f));
            Advance(0.1f);

            Assert.That(_rig.Globals.TryGetValue(StrengthId, out Vector4 inScope) && inScope.x > 0f, Is.True);
            Assert.That(outside.Globals.Contains(StrengthId), Is.False, "una cámara fuera del ámbito no recibe fuerza");

            if (CaptureRig.UrpActive)
            {
                Texture2D outsideImage = outside.Capture();
                Assert.That(Shader.GetGlobalFloat(StrengthId), Is.EqualTo(0f), "después de dibujar, el global queda en 0");
                Object.DestroyImmediate(outsideImage);
            }
        }

        [Test]
        public void Reset_RestoresInitialState()
        {
            RequireUrp();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new ScreenShockCue(Vector3.zero, 1f, 1.2f));
            Advance(0.2f);

            _scope.Publish(new ResetCue());
            Advance(0.05f);
            Texture2D reset = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.002f));
            Assert.That(_rig.Globals.Contains(StrengthId), Is.False);
            Assert.That(_view.IsActive, Is.False);
            Destroy(neutral, reset);
        }

        [Test]
        public void NoErrorsInLog()
        {
            _scope.Bind();
            _scope.Publish(new ScreenShockCue(Vector3.zero, 0.7f, 0.9f));
            Advance(1.5f);
            _scope.Publish(new ResetCue());
            _scope.Unbind();

            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Bind();
            _scope.Publish(new ScreenShockCue(Vector3.zero, 1f, 1f));
            Advance(0.1f);
            Assert.That(_rig.Globals.Contains(StrengthId), Is.True);

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_rig.Globals.Contains(StrengthId) || _rig.Globals.Contains(CenterId), Is.False);
        }

        [Test]
        public void Prefab_HasConfiguredView()
        {
#if UNITY_EDITOR
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            if (prefab == null)
            {
                Assert.Ignore("Todavía no se generó " + ViewPrefabPath + ".");
            }

            var view = prefab.GetComponentInChildren<Pp01_ShockExplosionView>(true);
            Assert.That(view, Is.Not.Null);
            Assert.That(view.Config, Is.Not.Null);
#else
            Assert.Ignore("Sólo en el editor.");
#endif
        }

        private void BuildScene()
        {
            var light = new GameObject("Luz");
            light.AddComponent<Light>().type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            _props.Add(light);
            for (int x = -2; x <= 2; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.position = new Vector3(x * 1.1f, 0.2f + y * 0.9f, (x + y) % 2 == 0 ? 0f : 1f);
                    cube.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                    _props.Add(cube);
                }
            }
        }

        private void Advance(float seconds)
        {
            _scope.Advance(seconds);
            _view.ApplyNow();
        }

        private static void RequireUrp()
        {
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo no hay pasada de pantalla completa que probar.");
            }
        }

        private static void Destroy(Texture2D a, Texture2D b)
        {
            Object.DestroyImmediate(a);
            Object.DestroyImmediate(b);
        }
    }
}
