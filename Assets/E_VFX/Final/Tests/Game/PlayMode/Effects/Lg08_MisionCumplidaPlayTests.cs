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

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// LG-08 con escena: el cue de misión cumplida prende la superposición delante de la cámara del ámbito, la banda cruza
    /// en 0,6 s del reloj del ámbito, la cámara lenta es LOCAL (Time.timeScale no cambia nunca) y vuelve a 1, la pausa la
    /// congela, la cola de carteles y el reinicio/apagado. La prueba de captura usa los materiales y mallas generados (se
    /// ignora sin ellos o sin URP).
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg08_MisionCumplidaPlayTests
    {
        private const float MinChangedVsNeutral = 0.02f;   // semilla LG-08: capture.minChangedVsNeutral

        private Lg08Lg10_PlayScope _scope;
        private Lg08_MisionCumplidaView _view;
        private Lg08_MisionCumplidaViewConfig _config;
        private Transform _overlay;
        private Transform _banner;
        private MeshRenderer _screen;
        private MeshRenderer _ribbon;
        private TextMeshPro _title;
        private TextMeshPro _summary;

        [SetUp]
        public void SetUp()
        {
            _scope = new Lg08Lg10_PlayScope("VFXF_PruebaLg08");
            _scope.Camera.transform.SetPositionAndRotation(new Vector3(0f, 2.2f, -8.5f), Quaternion.identity);
            _config = ScriptableObject.CreateInstance<Lg08_MisionCumplidaViewConfig>();

            _view = _scope.AddView<Lg08_MisionCumplidaView>("VFXF_LG08_MisionCumplida");
            _overlay = Lg08Lg10_PlayScope.Child(_view.transform, "VFXF_Lg08_Superposicion");
            Mesh quad = Lg08Lg10_PlayScope.MeshOr("M_Quad_Camara", PrimitiveType.Quad);
            Mesh ribbonMesh = Lg08Lg10_PlayScope.MeshOr("M_Cinta_Banner", PrimitiveType.Quad);
            _screen = Lg08Lg10_PlayScope.MeshChild(_overlay, "VFXF_Lg08_Pantalla", quad,
                Lg08Lg10_PlayScope.LoadGenerated<Material>("Materials/VFXF_LG-08_BarridoMision.mat"));
            _banner = Lg08Lg10_PlayScope.Child(_overlay, "VFXF_Lg08_Cartel");
            _ribbon = Lg08Lg10_PlayScope.MeshChild(_banner, "VFXF_Lg08_Cinta", ribbonMesh,
                Lg08Lg10_PlayScope.LoadGenerated<Material>("Materials/VFXF_LG-08_Cinta.mat"));
            _title = Lg08Lg10_PlayScope.Text(_banner, "VFXF_Lg08_Titulo");
            _summary = Lg08Lg10_PlayScope.Text(_banner, "VFXF_Lg08_Resumen");
            _view.Configure(_config, _overlay, _screen, _banner, _ribbon.transform, _ribbon, _title, _summary, 0f);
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
        public IEnumerator Complete_SweepCrossesIn06s_SlowMotionIsLocal_TimeScaleNeverChanges_AndItEnds()
        {
            float timeScale = Time.timeScale;   // sólo la prueba lo lee: el efecto no lo toca
            Assert.That(_overlay.gameObject.activeSelf, Is.False, "sin cue no hay nada");
            _scope.Publish(Complete(1));
            Assert.That(_view.IsPlaying, Is.True);
            Assert.That(_overlay.gameObject.activeSelf, Is.True);
            Assert.That(_title.text, Is.EqualTo(_config.CompleteStyle.Title));
            StringAssert.Contains("12 BAJAS", _summary.text);

            _scope.Advance(0.3f, 6);
            yield return null;   // LateUpdate de la vista
            Assert.That(_view.SweepProgress, Is.EqualTo(0.5f).Within(0.02f), "a mitad de pantalla a los 0,3 s del ámbito");
            Assert.That(_view.Dilation, Is.EqualTo(_config.SlowScale).Within(1e-3f), "en el tramo lento");
            Assert.That(_view.Bars, Is.GreaterThan(0f), "franjas de cine");
            Assert.That(_view.LocalElapsed, Is.LessThan(_view.Elapsed), "el tiempo propio va más lento que el del ámbito");
            Assert.That(Time.timeScale, Is.EqualTo(timeScale), "la cámara lenta es local");

            _scope.Advance(0.4f, 4);
            yield return null;
            Assert.That(_view.SweepProgress, Is.EqualTo(1f), "la banda ya cruzó (0,6 s)");

            _scope.Advance(_view.Timeline.ScopeDuration, 60);
            yield return null;
            Assert.That(_view.IsPlaying, Is.False);
            Assert.That(_view.Dilation, Is.EqualTo(1f), "nunca deja nada desacelerado");
            Assert.That(_overlay.gameObject.activeSelf, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(timeScale));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Pause_TheScopeClockStops_TheEffectWaitsFrozen()
        {
            _scope.Publish(Complete(1));
            _scope.Advance(0.5f, 5);
            yield return null;
            float local = _view.LocalElapsed;
            float drop = _view.RibbonDrop;
            for (int i = 0; i < 5; i++)
            {
                yield return null;   // cuadros sin avanzar el reloj del ámbito (juego en pausa)
            }

            Assert.That(_view.IsPlaying, Is.True);
            Assert.That(_view.LocalElapsed, Is.EqualTo(local));
            Assert.That(_view.RibbonDrop, Is.EqualTo(drop));
            Assert.That(_view.Dilation, Is.LessThan(1f), "sigue en el tramo lento, congelado");
        }

        [UnityTest]
        public IEnumerator Ribbon_RestsInTheUpperPart_InFrontOfTheCamera_TextReadable()
        {
            _scope.Publish(Complete(1));
            _scope.Advance(2.5f, 25);
            yield return null;

            Vector3 overlay = _scope.Camera.WorldToViewportPoint(_overlay.position);
            Assert.That(overlay.x, Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(overlay.y, Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(overlay.z, Is.GreaterThan(_scope.Camera.nearClipPlane), "delante del plano cercano");
            Assert.That(_banner.localPosition.y, Is.GreaterThan(0f), "la cinta descansa en la mitad de arriba");
            Assert.That(_view.RibbonDrop, Is.EqualTo(1f));
            Assert.That(_view.RibbonUnroll, Is.EqualTo(1f));
            Assert.That(_view.TextAlpha, Is.GreaterThan(0.9f));
            Assert.That(_title.color.a, Is.GreaterThan(0.9f));
            Assert.That(_screen.enabled && _ribbon.enabled, Is.True);
        }

        [UnityTest]
        public IEnumerator StartWaitsBehindTheComplete_FailedInterrupts()
        {
            _scope.Publish(Complete(1));
            _scope.Publish(new MissionBannerCue(BannerKind.MissionStart, 2, 0f, 0, 0, 0));
            Assert.That(_view.CurrentKind, Is.EqualTo(BannerKind.MissionComplete));
            Assert.That(_view.HasPending, Is.True);

            _scope.Advance(_view.Timeline.ScopeDuration + 0.05f, 60);
            yield return null;
            Assert.That(_view.IsPlaying, Is.True);
            Assert.That(_view.CurrentKind, Is.EqualTo(BannerKind.MissionStart));
            Assert.That(_view.CurrentMission, Is.EqualTo(2));
            Assert.That(_view.Dilation, Is.EqualTo(1f), "el de arranque no frena");

            _scope.Publish(new MissionBannerCue(BannerKind.MissionFailed, 2, 30f, 1, 0, 0));
            Assert.That(_view.CurrentKind, Is.EqualTo(BannerKind.MissionFailed), "el fallo interrumpe");
            Assert.That(_title.text, Is.EqualTo(_config.FailedStyle.Title));
        }

        [UnityTest]
        public IEnumerator Reset_AndTuningOff_StopAtOnce_TuningOn_PlaysAgain()
        {
            _scope.Publish(Complete(1));
            _scope.Advance(0.4f, 4);
            yield return null;
            _scope.Publish(new ResetCue());
            Assert.That(_view.IsPlaying, Is.False);
            Assert.That(_overlay.gameObject.activeSelf, Is.False);
            Assert.That(_view.Dilation, Is.EqualTo(1f));

            _scope.Publish(Complete(1));
            _scope.Publish(new EffectTuningCue(37, false, 1f));
            Assert.That(_view.IsPlaying, Is.False, "apagado desde los ajustes");
            _scope.Publish(Complete(1));
            Assert.That(_view.IsPlaying, Is.False, "apagado no arranca");
            _scope.Publish(new EffectTuningCue(36, true, 1f));
            _scope.Publish(Complete(1));
            Assert.That(_view.IsPlaying, Is.False, "el ajuste de otro efecto no lo prende");
            _scope.Publish(new EffectTuningCue(37, true, 0.5f));
            _scope.Publish(Complete(1));
            Assert.That(_view.IsPlaying, Is.True);
            Assert.That(_view.Timeline.SlowScale, Is.EqualTo(1f - (1f - _config.SlowScale) * 0.5f).Within(1e-4f),
                "al 50 % la cámara lenta es la mitad de honda");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Capture_TheBannerChangesTheFrame()
        {
            if (!Lg08Lg10_PlayScope.UrpActive || _screen.sharedMaterial == null || _ribbon.sharedMaterial == null)
            {
                Assert.Ignore("Sin URP o sin los materiales de LG-08 (los genera el builder).");
            }

            yield return null;
            Object.Destroy(_scope.Capture());
            Texture2D neutral = _scope.Capture();
            _scope.Publish(Complete(1));
            _scope.Advance(2f, 20);   // como la semilla: captura a 5 s del guion de WP-27, con el cue a los 3 s
            yield return null;
            Texture2D shown = _scope.Capture();
            float changed = Lg08Lg10_PlayScope.ChangedFraction(neutral, shown);
            Object.Destroy(neutral);
            Object.Destroy(shown);
            Assert.That(changed, Is.GreaterThan(MinChangedVsNeutral), "la banda/cinta/franjas cambian la imagen");
        }

        private static MissionBannerCue Complete(int mission)
        {
            return new MissionBannerCue(BannerKind.MissionComplete, mission, 125f, 12, 4, 1800);
        }
    }
}
