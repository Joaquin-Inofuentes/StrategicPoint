// VFXFinal · A6 · contrato v1
using System.Collections;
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
    /// PS-04 aislado: el prefab de vista generado (<c>Prefabs/Views/Ps04_SalpicaduraSangreView.prefab</c>, director) en
    /// el origen de un ámbito de prueba; cada cue alquila un emisor del pool con el VFX. Los 6 casos estándar (plan 6.3).
    /// El reloj del ámbito avanza cuadro a cuadro (la vista pausa el VFX si el reloj se queda quieto).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ps04_SalpicaduraSangre")]
    public sealed class Ps04_SalpicaduraSangrePlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/Ps04_SalpicaduraSangreView.prefab";
        private const float MinChanged = 0.01f;            // capture.minChangedVsNeutral del seed
        private const float MaxChangedAfterReset = 0.005f; // capture.maxChangedAfterReset del seed
        private const float FrameSeconds = 1f / 60f;

        private static readonly Vector3 HitPoint = new Vector3(0f, 1.3f, 0f);

        private TestScope _scope;
        private CaptureRig _rig;
        private Ps04_SalpicaduraSangreView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Faltan assets generados de PS-04 (correr GenerateOnly -vfxOnly PS-04).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0.6f, 1.7f, -3.2f), new Vector3(0f, 0.7f, 0.9f), 55f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            GameObject instance = _scope.Instantiate(prefab);
            instance.transform.position = Vector3.zero;   // el suelo de las manchas es la altura de la vista
            _view = instance.GetComponent<Ps04_SalpicaduraSangreView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Ps04_SalpicaduraSangreView");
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

            Assert.That(_scope.RentedCount, Is.EqualTo(0), "sin cues no hay emisores alquilados");
            Assert.That(_view.ActiveEmitters, Is.EqualTo(0));
            Assert.That(ImageProbe.IsUniform(neutral), Is.True, "sin cues sólo se ve el fondo");
            Object.Destroy(neutral);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            Texture2D before = _rig.Capture();
            _scope.Publish(new BloodSplatterCue(HitPoint, new Vector3(0.25f, 0.15f, 1f), 0.8f));
            yield return Frames(14);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Publish(new BloodSplatterCue(new Vector3(0.4f, 1.3f, -0.2f), new Vector3(-0.6f, 0.2f, 0.8f), 1f));
            Ps04_SalpicaduraSangreView emitter = _view.LastEmitter;
            Assert.That(emitter, Is.Not.Null, "el cue alquila un emisor");
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            Assert.That(emitter.IsSplashPending, Is.True, "Salpicar sale un cuadro después de activar el emisor");

            Ps04_SplatterPlan plan = _view.LastPlan;
            VisualEffect effect = emitter.Effect;
            Assert.That(effect, Is.Not.Null);
            Assert.That(emitter.transform.position.x, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(emitter.transform.position.y, Is.EqualTo(0f).Within(1e-4f), "el emisor va al suelo");
            Assert.That(emitter.transform.position.z, Is.EqualTo(-0.2f).Within(1e-4f));
            Assert.That(effect.GetFloat(Ps04_SalpicaduraSangreView.DropCountProperty), Is.EqualTo(plan.Drops));
            Assert.That(effect.GetFloat(Ps04_SalpicaduraSangreView.StainCountProperty), Is.EqualTo(plan.Stains));
            Assert.That(effect.GetVector3(Ps04_SalpicaduraSangreView.OriginProperty).y, Is.EqualTo(1.3f).Within(1e-4f));
            Assert.That(effect.GetVector3(Ps04_SalpicaduraSangreView.GravityProperty).y, Is.LessThan(0f));
            Assert.That(plan.Drops, Is.EqualTo(_view.Config.DropsMax), "cantidad 1 = máximo de gotas");

            yield return Frames(8);
            Assert.That(emitter.IsSplashPending, Is.False);
            // INT-3: aliveParticleCount se lee de la GPU con unos cuadros de retraso (LECCIONES L12).
            for (int wait = 0; wait < 12 && effect.aliveParticleCount == 0; wait++)
            {
                yield return Frames(1);
            }

            Assert.That(effect.aliveParticleCount, Is.GreaterThan(0), "salieron gotas y bruma");
            Assert.That(effect.GetFloat(Ps04_SalpicaduraSangreView.MistAgeProperty), Is.GreaterThan(0f));

            int stainFrames = Mathf.CeilToInt(plan.StainDelay / FrameSeconds) + 20;
            yield return Frames(stainFrames);
            Assert.That(effect.GetFloat(Ps04_SalpicaduraSangreView.StainAgeProperty), Is.GreaterThan(0f), "las manchas ya están envejeciendo");
            Assert.That(effect.GetFloat(Ps04_SalpicaduraSangreView.MistAgeProperty), Is.EqualTo(1f).Within(1e-4f), "la bruma ya se fue");

            yield return Frames(Mathf.CeilToInt(plan.FinishSeconds / FrameSeconds));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "terminada la salpicadura, el emisor vuelve al pool");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new BloodSplatterCue(HitPoint, Vector3.forward, 1f));
            _scope.Publish(new BloodSplatterCue(HitPoint, Vector3.right, 0.5f));
            yield return Frames(50);
            _scope.Publish(new ResetCue());
            yield return Frames(3);
            Texture2D reset = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_view.ActiveEmitters, Is.EqualTo(0));
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(MaxChangedAfterReset));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            // Más salpicaduras que el máximo del pool (recicla la más vieja), dirección nula y cantidades fuera de rango.
            for (int i = 0; i < 9; i++)
            {
                _scope.Publish(new BloodSplatterCue(HitPoint + new Vector3(0.1f * i, 0f, 0f), new Vector3(i - 4f, 0.2f, 1f), i * 0.2f - 0.3f));
            }

            _scope.Publish(new BloodSplatterCue(HitPoint, Vector3.zero, 2f));
            yield return Frames(90);

            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_scope.RentedCount, Is.LessThanOrEqualTo(_view.Config.Pool.Max));
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            _scope.Publish(new BloodSplatterCue(HitPoint, Vector3.forward, 0.6f));
            yield return Frames(4);
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        /// <summary>Avanza el reloj del ámbito un cuadro por cada cuadro real (el VFX simula con el reloj de Unity).</summary>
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
