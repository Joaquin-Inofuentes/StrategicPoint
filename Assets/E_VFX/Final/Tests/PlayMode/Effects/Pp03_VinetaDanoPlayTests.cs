// VFXFinal · A5 · contrato v1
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
    /// PP-03 · Viñeta roja de daño, vista aislada (plan 6.3): globals por cámara con <c>CameraShaderGlobals</c> y la
    /// feature "PP-03 Vineta" del renderer 2 (necesita <c>Materials/PP-03_Vineta.mat</c> generado). La vista se avanza
    /// con <see cref="Pp03_VinetaDanoView.ApplyNow"/> después de mover el reloj del ámbito.
    /// </summary>
    [Category("Effects")]
    public sealed class Pp03_VinetaDanoPlayTests
    {
        private const float MinChangedVsNeutral = 0.01f;   // seed: capture.minChangedVsNeutral
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Pp03_VinetaDanoView.prefab";

        private static readonly int HitId = Shader.PropertyToID("_VFX_VinetaGolpe");
        private static readonly int LowHealthId = Shader.PropertyToID("_VFX_VinetaVidaBaja");
        private static readonly int BurningId = Shader.PropertyToID("_VFX_VinetaQuemando");
        private static readonly int DirectionId = Shader.PropertyToID("_VFX_VinetaDireccion");

        private TestScope _scope;
        private CaptureRig _rig;
        private Pp03_VinetaDanoViewConfig _config;
        private Pp03_VinetaDanoView _view;

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope(15);
            _rig = new CaptureRig(480, 270);
            _rig.LookAt(new Vector3(0f, 1.5f, -6f), new Vector3(0f, 1f, 0f), 50f);
            _rig.Camera.clearFlags = CameraClearFlags.SolidColor;
            _rig.Camera.backgroundColor = new Color(0.45f, 0.45f, 0.45f, 1f);
            _scope.Cameras.Set(new[] { _rig.Camera });
            _config = ScriptableObject.CreateInstance<Pp03_VinetaDanoViewConfig>();
            _view = _scope.AddView<Pp03_VinetaDanoView>("VinetaDano");
            _view.Configure(_config);
        }

        [TearDown]
        public void TearDown()
        {
            _scope.Dispose();
            _rig.Dispose();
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

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.002f), "sin cues la imagen no cambia");
            Assert.That(_rig.Globals.Contains(HitId), Is.False, "en reposo no carga globals");
            Destroy(before, after);
        }

        [Test]
        public void Cue_ChangesPixels()
        {
            RequireUrp();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();

            _scope.Publish(new DamageVignetteCue(1f, 0f, 0f, Vector3.zero));
            Advance(0.05f);
            Texture2D hit = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, hit), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(hit), Is.EqualTo(0f));
            RectInt center = CenterRegion(hit, 0.2f);
            Assert.That(ImageProbe.ChangedFraction(neutral, hit, center), Is.LessThan(0.03f), "el centro no cambia con el golpe");
            Destroy(neutral, hit);
        }

        [Test]
        public void Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            _scope.Publish(new DamageVignetteCue(0.75f, 0.4f, 1f, Vector3.left));
            Advance(0.3f);

            Assert.That(_rig.Globals.TryGetValue(HitId, out Vector4 hit), Is.True);
            Assert.That(hit.x, Is.EqualTo(0.75f * 0.25f).Within(0.02f), "decae en HitDecaySeconds con exponente 2");
            Assert.That(_rig.Globals.TryGetValue(LowHealthId, out Vector4 low) && low.x > 0.2f && low.x <= 0.4f, Is.True);
            Assert.That(_rig.Globals.TryGetValue(BurningId, out Vector4 burning) && burning.x > 0.5f, Is.True);
            Assert.That(_rig.Globals.TryGetValue(DirectionId, out Vector4 direction), Is.True);
            Assert.That(direction.x, Is.LessThan(-0.9f), "golpe desde la izquierda: lado izquierdo de la pantalla");

            Advance(3f);
            Assert.That(_rig.Globals.TryGetValue(HitId, out hit) && hit.x == 0f, Is.True, "el golpe se apagó");
            Assert.That(_rig.Globals.TryGetValue(LowHealthId, out low) && low.x == 0.4f, Is.True, "la vida baja llega al objetivo");
        }

        [Test]
        public void Reset_RestoresInitialState()
        {
            RequireUrp();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new DamageVignetteCue(1f, 1f, 1f, Vector3.right));
            Advance(0.5f);

            _scope.Publish(new ResetCue());
            Advance(0.1f);
            Texture2D reset = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.002f));
            Assert.That(_rig.Globals.Contains(HitId) || _rig.Globals.Contains(LowHealthId) || _rig.Globals.Contains(BurningId), Is.False);
            Assert.That(_view.Hit, Is.EqualTo(0f));
            Assert.That(_view.LowHealth, Is.EqualTo(0f));
            Assert.That(_view.Burning, Is.EqualTo(0f));
            Destroy(neutral, reset);
        }

        [Test]
        public void NoErrorsInLog()
        {
            _scope.Bind();
            _scope.Publish(new DamageVignetteCue(0.5f, 0.5f, 0f, Vector3.forward));
            Advance(1f);
            _scope.Publish(new ResetCue());
            Advance(0.1f);
            _scope.Unbind();

            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Bind();
            _scope.Publish(new DamageVignetteCue(1f, 0.5f, 1f, Vector3.right));
            Advance(0.1f);
            Assert.That(_rig.Globals.Contains(HitId), Is.True);

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_rig.Globals.Contains(HitId) || _rig.Globals.Contains(DirectionId), Is.False, "no deja valores cargados");
        }

        [Test]
        public void View_DirectionIsPerCamera()
        {
            using var back = new CaptureRig(64, 36);
            back.LookAt(new Vector3(0f, 1.5f, 6f), new Vector3(0f, 1f, 0f), 50f);   // mira al revés: su derecha es -X
            _scope.Cameras.Set(new[] { _rig.Camera, back.Camera });
            _scope.Bind();

            _scope.Publish(new DamageVignetteCue(1f, 0f, 0f, Vector3.left));
            Advance(0.05f);

            Assert.That(_rig.Globals.TryGetValue(DirectionId, out Vector4 front), Is.True);
            Assert.That(back.Globals.TryGetValue(DirectionId, out Vector4 rear), Is.True);
            Assert.That(front.x, Is.LessThan(-0.9f));
            Assert.That(rear.x, Is.GreaterThan(0.9f), "la otra cámara ve el golpe del otro lado");
        }

        [Test]
        public void Globals_OnlyForListedCameras_AndRemovedWhenACameraLeaves()
        {
            using var other = new CaptureRig(64, 36);
            _scope.Cameras.Set(new[] { _rig.Camera, other.Camera });
            _scope.Bind();
            _scope.Publish(new DamageVignetteCue(1f, 0.6f, 0f, Vector3.left));
            Advance(0.05f);
            Assert.That(other.Globals.Contains(HitId), Is.True);

            _scope.Cameras.Set(new[] { _rig.Camera });   // la cámara principal pierde el foco
            Advance(0.05f);

            Assert.That(other.Globals.Contains(HitId) || other.Globals.Contains(LowHealthId), Is.False, "a la que salió se le quitan");
            Assert.That(_rig.Globals.Contains(HitId), Is.True);
        }

        [Test]
        public void Hit_FromLeft_RedderOnTheLeft()
        {
            RequireUrp();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new DamageVignetteCue(0.8f, 0f, 0f, Vector3.left));
            Advance(0.02f);
            Texture2D hit = _rig.Capture();

            int half = hit.width / 2;
            float left = MeanRedGain(neutral, hit, new RectInt(0, 0, half, hit.height));
            float right = MeanRedGain(neutral, hit, new RectInt(half, 0, hit.width - half, hit.height));
            Assert.That(left, Is.GreaterThan(0.01f));
            Assert.That(left, Is.GreaterThanOrEqualTo(right * 1.5f), "el lado del impacto tiene 1,5 veces o más de rojo");
            Destroy(neutral, hit);
        }

        [Test]
        public void Burning_StaysAtTheBorder()
        {
            // Ola 5 (EC-02, REV-B §21): la quemadura tiñe los bordes y las esquinas, no el centro. El cuadrado central de
            // 53 % x 53 % del cuadro (radio polar < 0,75 en todos sus píxeles) no cambia; la esquina sí. Con la quemadura
            // vieja (borde desde la mitad del radio) el centro cambiaba en buena parte.
            RequireUrp();
            // L25: lejos del showcase (en la corrida completa puede seguir cargado detrás); el fondo es el gris del rig.
            _rig.LookAt(new Vector3(0f, 1.5f, -4006f), new Vector3(0f, 1f, -4000f), 50f);
            _scope.Bind();
            Object.DestroyImmediate(_rig.Capture());   // L16: captura de descarte antes de la referencia
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new DamageVignetteCue(0f, 0f, 1f, Vector3.zero));
            Advance(1f);   // SmoothSeconds 0,3: la quemadura llega a ~0,96
            Texture2D burning = _rig.Capture();

            int w = burning.width;
            int h = burning.height;
            var center = new RectInt(Mathf.RoundToInt(w * 0.235f), Mathf.RoundToInt(h * 0.235f),
                Mathf.RoundToInt(w * 0.53f), Mathf.RoundToInt(h * 0.53f));
            var corner = new RectInt(0, 0, w / 10, h / 10);
            Assert.That(ImageProbe.ChangedFraction(neutral, burning, center), Is.LessThan(0.03f), "el centro queda libre");
            Assert.That(ImageProbe.ChangedFraction(neutral, burning, corner), Is.GreaterThan(0.5f), "la esquina se tiñe");
            Destroy(neutral, burning);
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

            var view = prefab.GetComponentInChildren<Pp03_VinetaDanoView>(true);
            Assert.That(view, Is.Not.Null);
            Assert.That(view.Config, Is.Not.Null, "la config queda asignada en el prefab");
#else
            Assert.Ignore("Sólo en el editor.");
#endif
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

        private static RectInt CenterRegion(Texture2D t, float fraction)
        {
            int w = Mathf.Max(1, (int)(t.width * fraction));
            int h = Mathf.Max(1, (int)(t.height * fraction));
            return new RectInt((t.width - w) / 2, (t.height - h) / 2, w, h);
        }

        private static float MeanRedGain(Texture2D before, Texture2D after, RectInt region)
        {
            Color[] a = before.GetPixels(region.x, region.y, region.width, region.height);
            Color[] b = after.GetPixels(region.x, region.y, region.width, region.height);
            double sum = 0d;
            for (int i = 0; i < a.Length; i++)
            {
                sum += Mathf.Max(0f, b[i].r - a[i].r);
            }

            return a.Length > 0 ? (float)(sum / a.Length) : 0f;
        }

        private static void Destroy(Texture2D a, Texture2D b)
        {
            Object.DestroyImmediate(a);
            Object.DestroyImmediate(b);
        }
    }
}
