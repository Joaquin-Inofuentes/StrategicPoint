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
    /// PS-01 aislado: el prefab de vista generado (<c>Prefabs/Views/Ps01_ExplosionBombardeoView.prefab</c>, director) en el
    /// origen de un ámbito de prueba; cada cue alquila un emisor con el VFX y una luz de destello. Los 6 casos estándar
    /// (plan 6.3) más <c>View_ReinitOnReset</c> y el viento. El reloj del ámbito avanza cuadro a cuadro.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ps01_ExplosionBombardeo")]
    public sealed class Ps01_ExplosionBombardeoPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/Ps01_ExplosionBombardeoView.prefab";
        private const float MinChanged = 0.02f;   // capture.minChangedVsNeutral del seed
        private const float FrameSeconds = 1f / 60f;

        private TestScope _scope;
        private CaptureRig _rig;
        private Ps01_ExplosionBombardeoView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Faltan assets generados de PS-01 (correr GenerateOnly -vfxOnly PS-01).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 2.2f, -8f), new Vector3(0f, 1.5f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            GameObject instance = _scope.Instantiate(prefab);
            instance.transform.position = Vector3.zero;
            _view = instance.GetComponent<Ps01_ExplosionBombardeoView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Ps01_ExplosionBombardeoView");
            Assert.That(_view.IsDirector, Is.True, "el prefab de vista tiene que traer el prefab del emisor");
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

            Assert.That(_scope.RentedCount, Is.EqualTo(0), "aceptación (a): antes del cue no hay emisores ni partículas");
            Assert.That(ImageProbe.IsUniform(neutral), Is.True);
            Object.Destroy(neutral);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return Frames(2);   // LECCIONES L6: la primera captura del cuadro de creación sale distinta
            Texture2D before = _rig.Capture();
            _scope.Publish(Shell(Vector3.zero, 1.2f));
            yield return Frames(8);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Publish(new ExplosionBurstCue(ExplosionKind.Grenade, new Vector3(1.5f, 0f, 0.5f), Vector3.up, 0.54f, SurfaceKind.Concrete));
            Ps01_ExplosionBombardeoView emitter = _view.LastEmitter;
            Assert.That(emitter, Is.Not.Null);
            Assert.That(_view.LastLight, Is.Not.Null, "cada explosión alquila una luz de destello");
            Assert.That(_view.LastLight.IsActive, Is.True);
            Assert.That(emitter.transform.position, Is.EqualTo(new Vector3(1.5f, 0f, 0.5f)));

            Ps01_BurstPlan plan = _view.LastPlan;
            VisualEffect effect = emitter.Effect;
            Assert.That(effect.GetFloat(Ps01_ExplosionBombardeoView.GlobalScaleProperty), Is.EqualTo(0.54f).Within(1e-4f));
            Assert.That(effect.GetFloat(Ps01_ExplosionBombardeoView.FireCountProperty), Is.EqualTo(plan.FireCount));
            Assert.That(effect.GetFloat(Ps01_ExplosionBombardeoView.SmokeRateProperty), Is.EqualTo(0f), "el humo se prende con el evento");
            Vector4 dust = effect.GetVector4(Ps01_ExplosionBombardeoView.DustColorProperty);
            Color concrete = _view.Config.DustColorFor(SurfaceKind.Concrete);
            Assert.That(dust.x, Is.EqualTo(concrete.r).Within(1e-4f), "polvo del color del concreto");

            yield return Frames(6);
            Assert.That(emitter.IsEventPending, Is.False);
            Assert.That(effect.GetFloat(Ps01_ExplosionBombardeoView.SmokeRateProperty), Is.EqualTo(plan.SmokeRate).Within(1e-4f));
            // INT-3: aliveParticleCount se lee de la GPU con unos cuadros de retraso (LECCIONES L12).
            for (int wait = 0; wait < 12 && effect.aliveParticleCount == 0; wait++)
            {
                yield return Frames(1);
            }

            Assert.That(effect.aliveParticleCount, Is.GreaterThan(0));

            // INT-3: esperar también la vida del fuego (en la granada FireSeconds > SmokeSeconds: FireAge quedaba en 0,93).
            yield return Frames(Mathf.CeilToInt(Mathf.Max(plan.SmokeSeconds, plan.FireSeconds) / FrameSeconds) + 4);
            Assert.That(effect.GetFloat(Ps01_ExplosionBombardeoView.SmokeRateProperty), Is.EqualTo(0f), "Duracion Humo cumplida: deja de emitir");
            Assert.That(effect.GetFloat(Ps01_ExplosionBombardeoView.FireAgeProperty), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(_view.LastLight.IsActive, Is.False, "la luz dura 0,15 s");
        }

        [UnityTest]
        public IEnumerator Wind_ChangesSmokeForce()
        {
            _scope.Publish(Shell(Vector3.zero, 1f));
            Ps01_ExplosionBombardeoView emitter = _view.LastEmitter;
            yield return Frames(3);
            _scope.Publish(new WindCue(Vector3.right, 0.5f, 0f));
            yield return Frames(1);

            Vector3 force = emitter.Effect.GetVector3(Ps01_ExplosionBombardeoView.WindProperty);
            Assert.That(force.x, Is.EqualTo(0.5f * _view.Config.WindSpeedMax).Within(1e-3f));
            Assert.That(force.y, Is.EqualTo(_view.Config.SmokeBuoyancy).Within(1e-3f));
            Assert.That(_view.CurrentWind.x, Is.GreaterThan(0f));
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return Frames(2);
            Texture2D neutral = _rig.Capture();
            _scope.Publish(Shell(Vector3.zero, 1.2f));
            _scope.Publish(Shell(new Vector3(1.5f, 0f, 0f), 0.54f));
            yield return Frames(40);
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
            _scope.Publish(Shell(Vector3.zero, 1.2f));
            Ps01_ExplosionBombardeoView emitter = _view.LastEmitter;
            yield return Frames(20);
            Assert.That(emitter.Effect.aliveParticleCount, Is.GreaterThan(0));

            _scope.Publish(new ResetCue());
            yield return Frames(2);
            Assert.That(emitter.IsPlaying, Is.False);
            Assert.That(emitter.Effect.aliveParticleCount, Is.EqualTo(0), "Reinit deja el VFX sin partículas");
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            // 8 explosiones en un segundo (más que el pool: recicla la más vieja), escalas fuera de rango.
            for (int i = 0; i < 8; i++)
            {
                _scope.Publish(Shell(new Vector3(i * 0.4f - 1.4f, 0f, 0f), i == 0 ? -1f : i * 0.5f));
                yield return Frames(7);
            }

            yield return Frames(30);
            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_view.ActiveEmitters, Is.LessThanOrEqualTo(_view.Config.Pool.Max));
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            _scope.Publish(Shell(Vector3.zero, 1f));
            yield return Frames(4);
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "emisores y luces vuelven al pool");
        }

        private static ExplosionBurstCue Shell(Vector3 position, float scale)
        {
            return new ExplosionBurstCue(ExplosionKind.Shell, position, Vector3.up, scale, SurfaceKind.Dirt);
        }

        private IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _scope.Advance(FrameSeconds, 1);
                yield return null;
                _rig.Tick();   // INT-3: el VFX sólo simula en la GPU si una cámara lo procesa (en batch nadie dibuja solo)
            }
        }
    }
}
