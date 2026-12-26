// VFXFinal · WP-24 · contrato v2-SP
using System.Collections;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// LG-10 con escena: el monumento aparece en el punto del cue mirando a la cámara, el mástil crece, el estandarte sube,
    /// las bengalas salen del anillo y estallan en los tiempos del plan, el color cálido entra después de la toma con el
    /// texto y el puntaje, y al final todo se apaga sin tocar Time.timeScale. Reinicio, apagado y segundo cue. La prueba
    /// de captura usa los materiales y el VFX generados (se ignora sin ellos o sin URP).
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg10_VictoriaPlayTests
    {
        private const float MinChangedVsNeutral = 0.02f;   // semilla LG-10: capture.minChangedVsNeutral

        private static readonly Vector3 Point = new Vector3(2f, 0f, 4f);

        private Lg08Lg10_PlayScope _scope;
        private Lg10_VictoriaView _view;
        private Lg10_VictoriaViewConfig _config;
        private Transform _monument;
        private Transform _mast;
        private MeshRenderer _standard;
        private VisualEffect[] _flares;
        private Transform _overlay;
        private MeshRenderer _color;
        private TextMeshPro _title;
        private TextMeshPro _score;

        [SetUp]
        public void SetUp()
        {
            _scope = new Lg08Lg10_PlayScope("VFXF_PruebaLg10");
            var eye = new Vector3(0f, 3.2f, -16f);
            _scope.Camera.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(new Vector3(0f, 6f, 0f) - eye));
            _config = ScriptableObject.CreateInstance<Lg10_VictoriaViewConfig>();

            _view = _scope.AddView<Lg10_VictoriaView>("VFXF_LG10_Victoria");
            _monument = Lg08Lg10_PlayScope.Child(_view.transform, "VFXF_Lg10_Monumento");
            _mast = Lg08Lg10_PlayScope.MeshChild(_monument, "VFXF_Lg10_Mastil", Lg08Lg10_PlayScope.MeshOr("M_Mastil", PrimitiveType.Cylinder),
                Lg08Lg10_PlayScope.LoadGenerated<Material>("Materials/Showcase/VFXF_MAT_LG-10_Mastil.mat")).transform;
            _standard = Lg08Lg10_PlayScope.MeshChild(_monument, "VFXF_Lg10_Estandarte",
                Lg08Lg10_PlayScope.MeshOr("M_Estandarte", PrimitiveType.Quad),
                Lg08Lg10_PlayScope.LoadGenerated<Material>("Materials/VFXF_LG-10_Estandarte.mat"));
            VisualEffectAsset flareAsset = Lg08Lg10_PlayScope.LoadGenerated<VisualEffectAsset>("VFXGraphs/LG-10_BengalasVictoria.vfx");
            _flares = new VisualEffect[Lg10_VictoriaMath.MaxFlares];
            for (int i = 0; i < _flares.Length; i++)
            {
                _flares[i] = Lg08Lg10_PlayScope.Child(_monument, "VFXF_Lg10_Bengala" + i).gameObject.AddComponent<VisualEffect>();
                _flares[i].visualEffectAsset = flareAsset;
            }

            _overlay = Lg08Lg10_PlayScope.Child(_view.transform, "VFXF_Lg10_Superposicion");
            _color = Lg08Lg10_PlayScope.MeshChild(_overlay, "VFXF_Lg10_Color", Lg08Lg10_PlayScope.MeshOr("M_Quad_Camara", PrimitiveType.Quad),
                Lg08Lg10_PlayScope.LoadGenerated<Material>("Materials/VFXF_LG-10_ColorVictoria.mat"));
            Transform texts = Lg08Lg10_PlayScope.Child(_overlay, "VFXF_Lg10_Textos");
            _title = Lg08Lg10_PlayScope.Text(texts, "VFXF_Lg10_Titulo");
            _score = Lg08Lg10_PlayScope.Text(texts, "VFXF_Lg10_Puntaje");
            _view.Configure(_config, _monument, _mast, _standard.transform, _standard, _flares, _overlay, _color, texts, _title, _score, 0f);
            _monument.gameObject.SetActive(false);
            _overlay.gameObject.SetActive(false);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            if (_config != null)
            {
                Object.DestroyImmediate(_config);
            }
        }

        [UnityTest]
        public IEnumerator Cue_MonumentAtThePoint_FacingTheCamera_MastGrows_ThenTheStandardHoists()
        {
            Assert.That(_monument.gameObject.activeSelf, Is.False, "sin cue no hay monumento");
            _scope.Publish(new VictoryFinaleCue(Point, 5000));
            Assert.That(_view.IsPlaying, Is.True);
            Assert.That(_monument.gameObject.activeSelf, Is.True);
            Assert.That(Vector3.Distance(_monument.position, Point), Is.LessThan(1e-4f));
            Vector3 toCamera = _scope.Camera.transform.position - Point;
            toCamera.y = 0f;
            Assert.That(Vector3.Dot(_monument.rotation * Vector3.back, toCamera.normalized), Is.GreaterThan(0.999f),
                "el frente del estandarte (-Z) mira a la cámara");
            Assert.That(_monument.lossyScale.x, Is.EqualTo(1f).Within(1e-4f), "escala de mundo 1");

            _scope.Advance(0.45f, 9);
            yield return null;
            Assert.That(_view.MastGrowth, Is.EqualTo(0.75f).Within(0.01f));
            Assert.That(_mast.localScale.y, Is.EqualTo(_view.MastGrowth).Within(1e-4f));
            Assert.That(_view.Hoist, Is.EqualTo(0f), "el estandarte espera al mástil");
            Assert.That(_standard.transform.localPosition.y, Is.EqualTo(_config.HoistBottom * _view.MastGrowth).Within(0.01f));

            _scope.Advance(3.75f, 40);
            yield return null;
            Assert.That(_view.Hoist, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(_standard.transform.localPosition.y, Is.EqualTo(_config.HoistTop).Within(0.01f), "arriba del todo");
            Assert.That(_standard.transform.localScale.x, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(_mast.localScale.y, Is.EqualTo(1f).Within(1e-4f));
        }

        [UnityTest]
        public IEnumerator Flares_RiseFromTheRing_AndBurstAtThePlannedTimes()
        {
            _scope.Publish(new VictoryFinaleCue(Point, 1));
            Assert.That(_view.PlannedFlares, Is.EqualTo(_config.FlareCount));
            Assert.That(_view.PlanOf(0).LaunchTime, Is.EqualTo(_config.FirstLaunchSeconds));

            _scope.Advance(1f, 10);
            yield return null;
            Assert.That(_view.FlaresInFlight, Is.EqualTo(1), "a 1 s sólo subió la primera (0,6 s)");
            Assert.That(_view.HeadWorldPosition(0).y, Is.GreaterThan(Point.y + 1f), "sube");
            Assert.That(_view.BurstsSent, Is.EqualTo(0));

            _scope.Advance(1.3f, 13);
            yield return null;
            Assert.That(_view.BurstsSent, Is.EqualTo(1), "la primera estalla a los 2,2 s");
            Vector3 apex = _monument.TransformPoint(_view.PlanOf(0).Apex);
            Assert.That(Vector3.Distance(_view.HeadWorldPosition(0), apex), Is.LessThan(1e-3f), "quieta en el estallido");

            _scope.Advance(2.2f, 22);
            yield return null;
            Assert.That(_view.BurstsSent, Is.EqualTo(_config.FlareCount), "la última estalla a los 4,4 s");
            Assert.That(_view.FlaresInFlight, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Color_WaitsForTheShot_ThenWarmWithTheTitleAndTheScore()
        {
            _scope.Publish(new VictoryFinaleCue(Point, 5000));
            Assert.That(_title.text, Is.EqualTo(_config.Title));
            Assert.That(_score.text, Is.EqualTo("PUNTAJE 5000"));

            _scope.Advance(2f, 20);
            yield return null;
            Assert.That(_view.ColorAmount, Is.EqualTo(0f), "espera a que termine la toma");
            Assert.That(_color.enabled, Is.False);
            Assert.That(_view.TextAlpha, Is.EqualTo(0f));

            _scope.Advance(2f, 20);
            yield return null;
            Assert.That(_view.ColorAmount, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(_view.ColorSweep, Is.EqualTo(1f));
            Assert.That(_view.TextAlpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(_color.enabled, Is.True);
            Assert.That(_score.color.a, Is.GreaterThan(0.99f));
            Vector3 overlay = _scope.Camera.WorldToViewportPoint(_overlay.position);
            Assert.That(overlay.x, Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(overlay.y, Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(overlay.z, Is.GreaterThan(_scope.Camera.nearClipPlane));

            _scope.Publish(new VictoryFinaleCue(Point, 0));
            Assert.That(_score.text, Is.Empty, "sin puntaje no se muestra");
        }

        [UnityTest]
        public IEnumerator Finale_EndsAndHidesEverything_TimeScaleNeverChanges()
        {
            float timeScale = Time.timeScale;   // sólo la prueba lo lee: el efecto no lo toca
            _scope.Publish(new VictoryFinaleCue(Point, 1));
            _scope.Advance(_config.FinaleSeconds + 0.1f, 80);
            yield return null;
            Assert.That(_view.IsPlaying, Is.False);
            Assert.That(_monument.gameObject.activeSelf, Is.False);
            Assert.That(_overlay.gameObject.activeSelf, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(timeScale));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Pause_TheScopeClockStops_TheFinaleWaitsFrozen()
        {
            _scope.Publish(new VictoryFinaleCue(Point, 1));
            _scope.Advance(1.5f, 15);
            yield return null;
            float hoist = _view.Hoist;
            Vector3 head = _view.HeadWorldPosition(0);
            for (int i = 0; i < 5; i++)
            {
                yield return null;
            }

            Assert.That(_view.IsPlaying, Is.True);
            Assert.That(_view.Hoist, Is.EqualTo(hoist));
            Assert.That(_view.HeadWorldPosition(0), Is.EqualTo(head));
        }

        [UnityTest]
        public IEnumerator Reset_TuningOff_AndASecondCue()
        {
            _scope.Publish(new VictoryFinaleCue(Point, 1));
            _scope.Advance(1f, 10);
            yield return null;
            _scope.Publish(new ResetCue());
            Assert.That(_view.IsPlaying, Is.False);
            Assert.That(_monument.gameObject.activeSelf, Is.False);

            _scope.Publish(new EffectTuningCue(39, false, 1f));
            _scope.Publish(new VictoryFinaleCue(Point, 1));
            Assert.That(_view.IsPlaying, Is.False, "apagado desde los ajustes");
            _scope.Publish(new EffectTuningCue(39, true, 1f));
            _scope.Publish(new VictoryFinaleCue(Point, 1));
            Assert.That(_view.IsPlaying, Is.True);

            _scope.Advance(3f, 30);
            yield return null;
            var other = new Vector3(-6f, 0f, 9f);
            _scope.Publish(new VictoryFinaleCue(other, 2));
            Assert.That(_view.Elapsed, Is.EqualTo(0f), "un segundo final arranca de cero");
            Assert.That(_view.BurstsSent, Is.EqualTo(0));
            Assert.That(Vector3.Distance(_monument.position, other), Is.LessThan(1e-4f));
        }

        [UnityTest]
        public IEnumerator Capture_TheFinaleChangesTheFrame()
        {
            if (!Lg08Lg10_PlayScope.UrpActive || _standard.sharedMaterial == null || _color.sharedMaterial == null
                || _flares[0].visualEffectAsset == null)
            {
                Assert.Ignore("Sin URP o sin los materiales/VFX de LG-10 (los genera el builder).");
            }

            yield return null;
            Object.Destroy(_scope.Capture());
            Texture2D neutral = _scope.Capture();
            _scope.Publish(new VictoryFinaleCue(Vector3.zero, 5000));
            _scope.Advance(5f, 50);   // como la semilla: captura a 13 s del guion de WP-27, con la victoria a los 8 s
            yield return null;
            Texture2D shown = _scope.Capture();
            float changed = Lg08Lg10_PlayScope.ChangedFraction(neutral, shown);
            Object.Destroy(neutral);
            Object.Destroy(shown);
            Assert.That(changed, Is.GreaterThan(MinChangedVsNeutral), "estandarte, color cálido, texto y brillos cambian la imagen");
        }
    }
}
