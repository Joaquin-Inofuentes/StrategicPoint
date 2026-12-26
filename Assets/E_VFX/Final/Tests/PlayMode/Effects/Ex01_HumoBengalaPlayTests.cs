// VFXFinal · A6 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.VFX;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode.Effects
{
    /// <summary>
    /// EX-01 aislado: el prefab de vista generado (<c>Prefabs/Views/Ex01_HumoBengalaView.prefab</c>) en el origen de un
    /// ámbito de prueba; cada bengala activa alquila un emisor (VFX + luz chica). Los 6 casos estándar (plan 6.3) más el
    /// apagado con desagote, el viento y <c>View_ReinitOnReset</c>. El reloj del ámbito avanza cuadro a cuadro.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ex01_HumoBengala")]
    public sealed class Ex01_HumoBengalaPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/Ex01_HumoBengalaView.prefab";
        private const float MinChanged = 0.02f;   // capture.minChangedVsNeutral del seed
        private const float FrameSeconds = 1f / 60f;

        private TestScope _scope;
        private CaptureRig _rig;
        private Ex01_HumoBengalaView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Faltan assets generados de EX-01 (correr GenerateOnly -vfxOnly EX-01).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 2.4f, -8f), new Vector3(0f, 2f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            GameObject instance = _scope.Instantiate(prefab);
            instance.transform.position = Vector3.zero;
            _view = instance.GetComponent<Ex01_HumoBengalaView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Ex01_HumoBengalaView");
            Assert.That(_view.Config, Is.Not.Null, "el prefab de vista tiene que traer la config");
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return Frames(6);
            Texture2D neutral = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0), "antes del cue no hay emisores ni humo");
            Assert.That(ImageProbe.IsUniform(neutral), Is.True);
            Object.Destroy(neutral);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return Frames(2);   // LECCIONES L6: la primera captura del cuadro de creación sale distinta
            Texture2D before = _rig.Capture();
            _scope.Publish(Flare(1, Vector3.zero, SignalColor.Red, true));
            yield return Frames(90);   // 1,5 s: la columna ya subió
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            var point = new Vector3(1f, 0f, 0.5f);
            _scope.Publish(Flare(5, point, SignalColor.Green, true));
            SignalSmokeEmitterView emitter = _view.EmitterOf(5);
            Assert.That(emitter, Is.Not.Null);
            Assert.That(emitter.transform.position, Is.EqualTo(point));

            VisualEffect effect = emitter.Effect;
            Color green = _view.Config.ColorFor(SignalColor.Green);
            Vector4 smoke = effect.GetVector4(SignalSmokeEmitterView.SmokeColorProperty);
            Assert.That(smoke.y, Is.EqualTo(green.g).Within(1e-4f), "color del humo = tabla SignalColor -> color");
            Assert.That(effect.GetFloat(SignalSmokeEmitterView.DensityProperty), Is.EqualTo(0f), "la emisión arranca con el evento");
            Assert.That(effect.GetFloat(SignalSmokeEmitterView.TopHeightProperty), Is.EqualTo(_view.Config.TopHeight).Within(1e-4f));

            yield return Frames(4);
            Assert.That(emitter.IsEventPending, Is.False);
            Assert.That(effect.GetFloat(SignalSmokeEmitterView.DensityProperty), Is.EqualTo(_view.Config.SmokeRate * _view.Config.Density).Within(1e-4f));
            Assert.That(emitter.FlareLight.enabled, Is.True, "luz chica encendida");
            Assert.That(effect.GetFloat(SignalSmokeEmitterView.GlowProperty), Is.GreaterThan(0f));

            yield return Frames(30);
            Assert.That(effect.aliveParticleCount, Is.GreaterThan(0));
            Assert.That(_view.EmittingCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Stop_DrainsAndReturnsToPool()
        {
            _scope.Publish(Flare(2, Vector3.zero, SignalColor.Red, true));
            SignalSmokeEmitterView emitter = _view.EmitterOf(2);
            yield return Frames(60);

            _scope.Publish(Flare(2, Vector3.zero, SignalColor.Red, false));
            Assert.That(emitter.IsStopping, Is.True);
            Assert.That(emitter.Effect.GetFloat(SignalSmokeEmitterView.DensityProperty), Is.EqualTo(0f));
            Assert.That(_view.EmittingCount, Is.EqualTo(0));
            yield return Frames(30);
            Assert.That(emitter.Effect.aliveParticleCount, Is.GreaterThan(0), "el humo que ya salió sigue su vida");
            Assert.That(emitter.Effect.GetFloat(SignalSmokeEmitterView.SmokeAgeProperty), Is.GreaterThan(_view.Config.ActiveSmokeAge));

            yield return Frames(Mathf.CeilToInt(Ex01_HumoBengalaMath.DrainSeconds(_view.Config.SmokeLifetimeMax) / FrameSeconds) + 4);
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "vuelve al pool cuando ya no puede quedar humo");
            Assert.That(_view.LiveEmitters, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Wind_ChangesSmokeForce()
        {
            _scope.Publish(Flare(1, Vector3.zero, SignalColor.Yellow, true));
            SignalSmokeEmitterView emitter = _view.EmitterOf(1);
            yield return Frames(3);
            _scope.Publish(new WindCue(Vector3.right, 0.5f, 0f));
            yield return Frames(1);

            Vector3 force = emitter.Effect.GetVector3(SignalSmokeEmitterView.WindProperty);
            Assert.That(force.x, Is.EqualTo(0.5f * _view.Config.WindSpeedMax).Within(1e-3f));
            Assert.That(force.y, Is.EqualTo(_view.Config.Buoyancy).Within(1e-3f));

            // Una bengala nueva nace con el viento vigente.
            _scope.Publish(Flare(2, new Vector3(1f, 0f, 0f), SignalColor.Violet, true));
            Vector3 second = _view.EmitterOf(2).Effect.GetVector3(SignalSmokeEmitterView.WindProperty);
            Assert.That(second.x, Is.EqualTo(force.x).Within(1e-3f));
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return Frames(2);
            Texture2D neutral = _rig.Capture();
            _scope.Publish(Flare(1, new Vector3(-1f, 0f, 0f), SignalColor.Red, true));
            _scope.Publish(Flare(2, new Vector3(1f, 0f, 0f), SignalColor.Green, true));
            yield return Frames(60);
            _scope.Publish(new ResetCue());
            yield return Frames(3);
            Texture2D reset = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator View_ReinitOnReset()
        {
            _scope.Publish(Flare(1, Vector3.zero, SignalColor.Red, true));
            SignalSmokeEmitterView emitter = _view.EmitterOf(1);
            yield return Frames(30);
            Assert.That(emitter.Effect.aliveParticleCount, Is.GreaterThan(0));

            _scope.Publish(new ResetCue());
            yield return Frames(2);
            Assert.That(emitter.IsPlaying, Is.False);
            Assert.That(emitter.Effect.aliveParticleCount, Is.EqualTo(0), "Reinit deja el VFX sin partículas");
            Assert.That(emitter.FlareLight.enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            // 6 bengalas (más que el pool de 4: recicla la más vieja), fines repetidos y de ids desconocidos.
            for (int i = 1; i <= 6; i++)
            {
                _scope.Publish(Flare(i, new Vector3(i * 0.5f - 1.75f, 0f, 0f), (SignalColor)(i % 4), true));
                yield return Frames(5);
            }

            _scope.Publish(Flare(3, Vector3.zero, SignalColor.Yellow, false));
            _scope.Publish(Flare(3, Vector3.zero, SignalColor.Yellow, false));
            _scope.Publish(Flare(42, Vector3.zero, SignalColor.Red, false));
            yield return Frames(30);

            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_view.LiveEmitters, Is.LessThanOrEqualTo(_view.Config.Pool.Max));
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            _scope.Publish(Flare(1, Vector3.zero, SignalColor.Red, true));
            yield return Frames(4);
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "los emisores vuelven al pool");
        }

        private static SignalSmokeCue Flare(int id, Vector3 position, SignalColor color, bool active)
        {
            return new SignalSmokeCue(id, position, color, active);
        }

        private IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _scope.Advance(FrameSeconds, 1);
                yield return null;
                _rig.Tick();   // INT-3: el VFX sólo simula en la GPU si una cámara lo procesa (LECCIONES L12)
            }
        }
    }
}
