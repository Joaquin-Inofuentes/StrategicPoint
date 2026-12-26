// VFXFinal · A5 · contrato v1
using System.Collections;
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// PP-02 · Humo, polvo y niebla de guerra, vista aislada (plan 6.3 + tests de la ficha): mezcla de tema y densidad,
    /// decaimiento del polvo, viento suavizado, globals por cámara y la feature "PP-02 Atmosfera" del renderer 2
    /// (necesita <c>Materials/PP-02_Atmosfera.mat</c> generado). Escena de prueba: un pasillo de cubos a profundidad
    /// creciente sobre un piso, para que la niebla tenga distancia que leer. Ola 5 (W5_H1): viñeta del criterio (d) de la
    /// ficha y cielo sin rayas verticales del humo.
    /// </summary>
    [Category("Effects")]
    public sealed class Pp02_AtmosferaGuerraPlayTests
    {
        private const float MinChangedVsNeutral = 0.01f;   // seed: capture.minChangedVsNeutral
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Pp02_AtmosferaGuerraView.prefab";

        /// <summary>Ficha A2, criterio (d): esquinas con 70 % o menos de la luz media del centro (esperado ~0,56).</summary>
        private const float MaxCornerToCenter = 0.70f;

        /// <summary>
        /// Segunda diferencia media entre columnas de la banda de cielo (luminancia 0-1). Sin humo en el cielo da ~0,0005
        /// (cuantización y la curva suave de la viñeta); el humo viejo sobre el plano lejano daba rayas de 0,01 a 0,02.
        /// </summary>
        private const float MaxSkyColumnRipple = 0.004f;

        /// <summary>L25: lejos de cualquier estación del showcase, por si su escena sigue cargada detrás del test.</summary>
        private static readonly Vector3 AwayFromShowcase = new Vector3(0f, 0f, -4000f);

        private static readonly int ThemeId = Shader.PropertyToID("_VFX_AtmosTema");
        private static readonly int DensityId = Shader.PropertyToID("_VFX_AtmosDensidad");
        private static readonly int DustId = Shader.PropertyToID("_VFX_AtmosPolvo");
        private static readonly int WindId = Shader.PropertyToID("_VFX_AtmosViento");

        private readonly List<GameObject> _props = new List<GameObject>();
        private TestScope _scope;
        private CaptureRig _rig;
        private Pp02_AtmosferaGuerraViewConfig _config;
        private Pp02_AtmosferaGuerraView _view;

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope(14);
            _rig = new CaptureRig(480, 270);
            _rig.LookAt(new Vector3(0f, 1.7f, -7f), new Vector3(0f, 1.2f, 0f), 50f);
            _rig.Camera.clearFlags = CameraClearFlags.SolidColor;
            _rig.Camera.backgroundColor = new Color(0.45f, 0.55f, 0.7f, 1f);
            _rig.Camera.farClipPlane = 40f;
            _scope.Cameras.Set(new[] { _rig.Camera });
            BuildScene();
            _config = ScriptableObject.CreateInstance<Pp02_AtmosferaGuerraViewConfig>();
            _view = _scope.AddView<Pp02_AtmosferaGuerraView>("Atmosfera");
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

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            RequireUrp();
            yield return null;   // LECCIONES L6: la primera captura tras crear la escena sale distinta
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Bind();
            Advance(0.5f);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.002f), "densidad y polvo en 0: imagen idéntica");
            Assert.That(_rig.Globals.Contains(DensityId), Is.False);
            Destroy(before, after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            RequireUrp();
            _scope.Bind();
            yield return null;
            yield return null;
            Texture2D neutral = _rig.Capture();

            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.7f, 0.3f, 2f));
            Advance(0.1f);
            Texture2D foggy = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, foggy), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(foggy), Is.EqualTo(0f));
            Destroy(neutral, foggy);
        }

        [Test]
        public void Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.City, 0.6f, 0f, 2f));
            Advance(0.1f);

            Assert.That(_rig.Globals.TryGetValue(ThemeId, out Vector4 theme), Is.True);
            Assert.That(theme.x, Is.EqualTo(1f), "el primer cue se aplica de golpe: ciudad");
            Assert.That(_rig.Globals.TryGetValue(DensityId, out Vector4 density), Is.True);
            Assert.That(density.x, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(_rig.Globals.Contains(DustId), Is.True);
            Assert.That(_rig.Globals.Contains(WindId), Is.True);
        }

        [Test]
        public void View_BlendsThemeAndDensity()
        {
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.4f, 0f, 2f));
            Advance(0.1f);
            _scope.Publish(new AtmosphereCue(LevelTheme.City, 0.8f, 0f, 2f));

            Advance(1f);
            Assert.That(_view.Theme, Is.EqualTo(0.5f).Within(0.02f), "a mitad de la mezcla");
            Assert.That(_view.Density, Is.EqualTo(0.6f).Within(0.02f));

            Advance(1.2f);
            Assert.That(_view.Theme, Is.EqualTo(1f));
            Assert.That(_view.Density, Is.EqualTo(0.8f).Within(1e-5f));
        }

        [Test]
        public void View_DustDecays()
        {
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0f, 0.4f, 2f));
            Advance(0.01f);
            float peak = _view.Dust;

            Advance(6f);   // una constante de tiempo: queda ~37 %
            Assert.That(_view.Dust, Is.EqualTo(peak * Mathf.Exp(-1f)).Within(0.01f));

            Advance(40f);
            Assert.That(_view.Dust, Is.EqualTo(0f), "por debajo de Epsilon vuelve a 0");
            Assert.That(_rig.Globals.Contains(DustId), Is.False, "sin densidad ni polvo deja de cargar los globals");
        }

        [Test]
        public void View_LaterDustNeverLowersAPeak()
        {
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.5f, 0.4f, 2f));
            Advance(0.1f);
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.5f, 0.1f, 2f));

            Assert.That(_view.Dust, Is.GreaterThan(0.35f));
        }

        [Test]
        public void View_SmoothsWind()
        {
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.5f, 0f, 2f));
            _scope.Publish(new WindCue(new Vector3(0f, 0f, 1f), 0.8f, 0.2f));

            Advance(1f);   // una constante de tiempo
            Assert.That(_view.Wind.y, Is.EqualTo(0.8f * (1f - Mathf.Exp(-1f))).Within(0.01f));
            Assert.That(_view.Wind.x, Is.EqualTo(0f).Within(1e-5f));

            Advance(10f);
            Assert.That(_rig.Globals.TryGetValue(WindId, out Vector4 wind), Is.True);
            Assert.That(wind.y, Is.EqualTo(0.8f).Within(0.01f));
        }

        [Test]
        public void Globals_ArePerCamera()
        {
            using var outside = new CaptureRig(64, 36);
            outside.LookAt(new Vector3(0f, 1.7f, -7f), Vector3.zero, 50f);
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.7f, 0f, 2f));
            Advance(0.1f);

            Assert.That(_rig.Globals.TryGetValue(DensityId, out Vector4 inScope) && inScope.x > 0f, Is.True);
            Assert.That(outside.Globals.Contains(DensityId), Is.False, "una cámara fuera del ámbito no recibe niebla");

            if (CaptureRig.UrpActive)
            {
                Texture2D outsideImage = outside.Capture();
                Assert.That(Shader.GetGlobalFloat(DensityId), Is.EqualTo(0f), "después de dibujar, el global queda en 0");
                Object.DestroyImmediate(outsideImage);
            }
        }

        [Test]
        public void CameraLeavingTheList_LosesItsValues()
        {
            using var second = new CaptureRig(64, 36);
            second.LookAt(new Vector3(0f, 1.7f, -7f), Vector3.zero, 50f);
            _scope.Cameras.Set(new[] { _rig.Camera, second.Camera });
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.7f, 0f, 2f));
            Advance(0.1f);
            Assert.That(second.Globals.Contains(DensityId), Is.True);

            _scope.Cameras.Set(new[] { _rig.Camera });
            Advance(0.1f);

            Assert.That(second.Globals.Contains(DensityId), Is.False);
            Assert.That(_rig.Globals.Contains(DensityId), Is.True);
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            RequireUrp();
            _scope.Bind();
            yield return null;
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new AtmosphereCue(LevelTheme.City, 0.8f, 0.4f, 2f));
            Advance(0.2f);

            _scope.Publish(new ResetCue());
            Advance(0.05f);
            Texture2D reset = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.002f));
            Assert.That(_rig.Globals.Contains(DensityId), Is.False);
            Assert.That(_view.Density, Is.EqualTo(0f));
            Assert.That(_view.Dust, Is.EqualTo(0f));
            Destroy(neutral, reset);
        }

        [UnityTest]
        public IEnumerator Vineta_CornersAtMost70PercentOfCenter()
        {
            RequireUrp();
            MoveAwayFromShowcase();
            _scope.Bind();
            yield return null;   // L6
            yield return null;
            Object.DestroyImmediate(_rig.Capture());   // L16: captura de descarte
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.7f, 0f, 2f));
            Advance(0.1f);
            Texture2D image = _rig.Capture();

            // Banda de arriba (10 % del alto): es cielo con niebla lisa (el humo no se dibuja en el plano lejano), así de
            // la esquina al centro sólo cambia la viñeta. Cajas de 10 % x 10 %; el origen de la textura está abajo.
            int boxW = image.width / 10;
            int boxH = image.height / 10;
            int top = image.height - boxH;
            float center = ImageProbe.MeanLuminance(image, new RectInt((image.width - boxW) / 2, top, boxW, boxH));
            float left = ImageProbe.MeanLuminance(image, new RectInt(0, top, boxW, boxH));
            float right = ImageProbe.MeanLuminance(image, new RectInt(image.width - boxW, top, boxW, boxH));

            Assert.That(center, Is.GreaterThan(0.1f), "hay luz en el centro para comparar");
            Assert.That(left / center, Is.LessThanOrEqualTo(MaxCornerToCenter), "esquina superior izquierda");
            Assert.That(right / center, Is.LessThanOrEqualTo(MaxCornerToCenter), "esquina superior derecha");
            Object.DestroyImmediate(image);
        }

        [UnityTest]
        public IEnumerator Sky_FarPlaneHasNoColumnStripes()
        {
            RequireUrp();
            MoveAwayFromShowcase();
            // Plano lejano como el de la cámara principal (300 m: ahí las rayas eran finas y marcadas) y fondo oscuro,
            // para que el humo, si se dibujara sobre el cielo, contraste con él.
            _rig.Camera.farClipPlane = 300f;
            _rig.Camera.backgroundColor = new Color(0.05f, 0.05f, 0.08f, 1f);
            _scope.Bind();
            yield return null;   // L6
            yield return null;
            Object.DestroyImmediate(_rig.Capture());   // L16: captura de descarte
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.7f, 0f, 2f));
            Advance(0.1f);
            Texture2D image = _rig.Capture();

            float ripple = SkyColumnRipple(image);
            Assert.That(ripple, Is.LessThan(MaxSkyColumnRipple), "sin humo sobre el cielo: ninguna raya vertical");
            Object.DestroyImmediate(image);
        }

        [Test]
        public void NoErrorsInLog()
        {
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.6f, 0.3f, 2f));
            _scope.Publish(new WindCue(Vector3.right, 0.5f, 0.1f));
            Advance(1.5f);
            _scope.Publish(new ResetCue());
            _scope.Unbind();

            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Bind();
            _scope.Publish(new AtmosphereCue(LevelTheme.Forest, 0.6f, 0.3f, 2f));
            Advance(0.1f);
            Assert.That(_rig.Globals.Contains(DensityId), Is.True);

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_rig.Globals.Contains(DensityId) || _rig.Globals.Contains(ThemeId) || _rig.Globals.Contains(DustId)
                || _rig.Globals.Contains(WindId), Is.False);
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

            var view = prefab.GetComponentInChildren<Pp02_AtmosferaGuerraView>(true);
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
            light.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
            _props.Add(light);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.transform.localScale = new Vector3(1.2f, 1f, 2.5f);
            floor.transform.position = new Vector3(0f, 0f, 4f);
            _props.Add(floor);
            for (int i = 0; i < 6; i++)
            {
                GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pillar.transform.position = new Vector3(i % 2 == 0 ? -1.5f : 1.5f, 1.5f, -3f + i * 3f);
                pillar.transform.localScale = new Vector3(0.6f, 3f, 0.6f);
                _props.Add(pillar);
            }
        }

        private void Advance(float seconds)
        {
            _scope.Advance(seconds);
            _view.ApplyNow();
        }

        /// <summary>Corre el pasillo y la cámara lejos del showcase (L25): la banda de cielo tiene que ser sólo cielo.</summary>
        private void MoveAwayFromShowcase()
        {
            for (int i = 0; i < _props.Count; i++)
            {
                _props[i].transform.position += AwayFromShowcase;
            }

            _rig.LookAt(new Vector3(0f, 1.7f, -7f) + AwayFromShowcase, new Vector3(0f, 1.2f, 0f) + AwayFromShowcase, 50f);
        }

        /// <summary>
        /// Rayas verticales en el cielo: media de |c[x] - (c[x-1] + c[x+1]) / 2| sobre la luminancia media de cada columna,
        /// en la banda de 2 % a 10 % desde arriba y las columnas de 35 % a 65 % (ahí no llega ningún pilar). La segunda
        /// diferencia no ve la curva suave de la viñeta y sí las rayas de pocas columnas de ancho.
        /// </summary>
        private static float SkyColumnRipple(Texture2D image)
        {
            Color32[] pixels = image.GetPixels32();
            int width = image.width;
            int height = image.height;
            int y0 = Mathf.RoundToInt(height * 0.90f);
            int y1 = Mathf.RoundToInt(height * 0.98f);
            int x0 = Mathf.RoundToInt(width * 0.35f);
            int x1 = Mathf.RoundToInt(width * 0.65f);
            var columns = new float[x1 - x0];
            for (int x = x0; x < x1; x++)
            {
                columns[x - x0] = ImageProbe.MeanLuminance(pixels, width, height, new RectInt(x, y0, 1, y1 - y0));
            }

            double sum = 0d;
            for (int i = 1; i < columns.Length - 1; i++)
            {
                sum += Mathf.Abs(columns[i] - 0.5f * (columns[i - 1] + columns[i + 1]));
            }

            return (float)(sum / (columns.Length - 2));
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
