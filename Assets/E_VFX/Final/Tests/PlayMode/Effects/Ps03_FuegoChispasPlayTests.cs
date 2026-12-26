// VFXFinal · A7 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// PS-03 · Fuego y chispas, vista aislada (plan 6.3 + ficha 18): prefab del emisor con 4 sistemas y luz, neutro
    /// sin cues, píxeles con el fuego, propiedades por MaterialPropertyBlock, robo del más débil con el pool lleno,
    /// devolución al apagarse, reinicio y desenlace. Usa los prefabs generados (sin ellos se ignora).
    /// </summary>
    [Category("Ps03_FuegoChispas")]
    public sealed class Ps03_FuegoChispasPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Ps03_FuegoChispasView.prefab";
        private const string EmitterPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Ps03_FuegoChispas_Emisor.prefab";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int GlowId = Shader.PropertyToID("_BrilloFuego");

        private static GameObject Load(string path)
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta " + path + " (correr GenerateOnly -vfxOnly PS-03 antes).");
            }

            return prefab;
        }

        private static Ps03_FuegoChispasView Spawn(TestScope scope)
        {
            GameObject instance = scope.Instantiate(Load(ViewPrefabPath));
            Ps03_FuegoChispasView view = instance.GetComponent<Ps03_FuegoChispasView>();
            Assert.That(view, Is.Not.Null);
            scope.Bind();
            scope.Pools.FlushPrewarm();
            return view;
        }

        /// <summary>Avanza el reloj en pasos de 0,1 s con un cuadro real por paso (las vistas simulan en Update).</summary>
        private static IEnumerator Run(TestScope scope, float seconds)
        {
            int steps = Mathf.Max(1, Mathf.RoundToInt(seconds / 0.1f));
            for (int i = 0; i < steps; i++)
            {
                scope.Advance(seconds / steps, 1);
                yield return null;
            }
        }

        private static FireFxCue On(int id, float intensity, Vector3 position)
        {
            return new FireFxCue(id, position, 1.2f, intensity, true);
        }

        private static CaptureRig NewRig(TestScope scope)
        {
            var rig = new CaptureRig();
            rig.LookAt(new Vector3(0f, 1.4f, -5f), new Vector3(0f, 0.9f, 0f), 50f);
            scope.Cameras.Set(new[] { rig.Camera });
            return rig;
        }

        [Test]
        public void Prefab_HasFourSystemsAndLight()
        {
            GameObject prefab = Load(EmitterPrefabPath);
            FireEmitterView emitter = prefab.GetComponent<FireEmitterView>();
            Assert.That(emitter, Is.Not.Null);
            Assert.That(prefab.GetComponentsInChildren<ParticleSystem>(true).Length, Is.EqualTo(4));
            Assert.That(prefab.GetComponentsInChildren<Light>(true).Length, Is.EqualTo(1));
            Assert.That(emitter.Flames, Is.Not.Null);
            Assert.That(emitter.Sparks, Is.Not.Null);
            Assert.That(emitter.Smoke, Is.Not.Null);
            Assert.That(emitter.Embers, Is.Not.Null);
            Assert.That(emitter.Config, Is.Not.Null);
            Assert.That(emitter.Sparks.trails.enabled, Is.True, "chispas con estela");
            Assert.That(emitter.Embers.collision.enabled, Is.True, "brasas que rebotan");
            Assert.That(emitter.Flames.main.playOnAwake, Is.False, "la vista simula con el reloj del ámbito");
            foreach (ParticleSystemRenderer renderer in prefab.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                Assert.That(renderer.sharedMaterial, Is.Not.Null, renderer.name + " sin material");
            }
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            using var scope = new TestScope(18);
            using CaptureRig rig = NewRig(scope);
            if (!CaptureRig.UrpActive) Assert.Ignore("Sin URP.");
            Ps03_FuegoChispasView view = Spawn(scope);
            Texture2D before = rig.Capture();
            yield return Run(scope, 1f);
            Texture2D after = rig.Capture();

            Assert.That(view.EmitterCount, Is.EqualTo(0));
            Assert.That(scope.RentedCount, Is.EqualTo(0), "aceptación (a): sin cue, 0 partículas");
            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.001f));
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            using var scope = new TestScope(18);
            using CaptureRig rig = NewRig(scope);
            if (!CaptureRig.UrpActive) Assert.Ignore("Sin URP.");
            Spawn(scope);
            Texture2D before = rig.Capture();

            scope.Publish(On(-1, 1f, Vector3.zero));
            yield return Run(scope, 2f);
            Texture2D after = rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            using var scope = new TestScope(18);
            Ps03_FuegoChispasView view = Spawn(scope);
            scope.Publish(On(5, 0.8f, Vector3.zero));
            yield return Run(scope, 1.5f);

            Assert.That(view.TryGetEmitter(5, out FireEmitterView emitter), Is.True);
            Assert.That(emitter.Intensity, Is.EqualTo(0.8f).Within(1e-3f), "la intensidad visible llega a la pedida");
            Assert.That(emitter.SystemsAlive, Is.GreaterThanOrEqualTo(3), "aceptación (b): 3 de 4 sistemas con partículas");
            Assert.That(emitter.FireLight.enabled, Is.True);
            Assert.That(emitter.FireLight.intensity, Is.GreaterThan(0f));

            var block = new MaterialPropertyBlock();
            emitter.Flames.GetComponent<ParticleSystemRenderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat(IntensityId), Is.EqualTo(0.8f).Within(1e-3f));
            emitter.Smoke.GetComponent<ParticleSystemRenderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat(GlowId), Is.GreaterThan(0f), "el humo recibe el brillo del fuego");

            scope.Publish(new WindCue(new Vector3(1f, 0f, 0f), 0.5f, 0f));
            Assert.That(emitter.Wind.x, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(emitter.Smoke.velocityOverLifetime.xMultiplier, Is.GreaterThan(0f), "el viento empuja el humo");
        }

        [UnityTest]
        public IEnumerator Emitter_ReturnsWhenNoParticles()
        {
            using var scope = new TestScope(18);
            Ps03_FuegoChispasView view = Spawn(scope);
            scope.Publish(On(-1, 1f, Vector3.zero));
            yield return Run(scope, 1.5f);
            Assert.That(scope.RentedCount, Is.EqualTo(1));
            Assert.That(view.TryGetEmitter(-1, out FireEmitterView emitter), Is.True);

            scope.Publish(new FireFxCue(-1, Vector3.zero, 1.2f, 0f, false));
            Assert.That(emitter.Flames.emission.enabled, Is.False, "aceptación (e): emisión 0 inmediata");
            Assert.That(view.ActiveFireCount, Is.EqualTo(0));
            yield return Run(scope, 5f);
            Assert.That(scope.RentedCount, Is.EqualTo(0), "aceptación (e): sin partículas en 5 s vuelve al pool");
            Assert.That(scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Pool_StealsWeakestWhenFull()
        {
            using var scope = new TestScope(18);
            Ps03_FuegoChispasView view = Spawn(scope);
            int max = view.Config.Pool.Max;
            for (int i = 0; i < max; i++)
            {
                scope.Publish(On(100 + i, 0.3f + 0.01f * i, new Vector3(i * 0.5f, 0f, 0f)));
            }

            yield return null;
            Assert.That(view.EmitterCount, Is.EqualTo(max));

            scope.Publish(On(999, 0.95f, Vector3.zero));
            Assert.That(view.EmitterCount, Is.EqualTo(max), "aceptación (f): nunca más de 12 emisores");
            Assert.That(view.TryGetEmitter(999, out _), Is.True, "el más intenso entra");
            Assert.That(view.TryGetEmitter(100, out _), Is.False, "sale el más débil");

            scope.Publish(On(998, 0.05f, Vector3.zero));
            Assert.That(view.TryGetEmitter(998, out _), Is.False, "uno más débil que todos se descarta");

            for (int i = 0; i < 20; i++)
            {
                scope.Publish(On(500 + i, 0.5f, Vector3.zero));
            }

            Assert.That(scope.RentedCount, Is.LessThanOrEqualTo(max));
            Assert.That(scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            using var scope = new TestScope(18);
            using CaptureRig rig = NewRig(scope);
            if (!CaptureRig.UrpActive) Assert.Ignore("Sin URP.");
            Ps03_FuegoChispasView view = Spawn(scope);
            Texture2D neutral = rig.Capture();
            scope.Publish(On(-1, 1f, Vector3.zero));
            scope.Publish(new WindCue(new Vector3(1f, 0f, 0f), 1f, 0f));
            yield return Run(scope, 1.5f);

            scope.Publish(new ResetCue());
            yield return null;
            Texture2D after = rig.Capture();

            Assert.That(view.EmitterCount, Is.EqualTo(0));
            Assert.That(scope.RentedCount, Is.EqualTo(0));
            Assert.That(view.Wind, Is.EqualTo(Vector3.zero));
            Assert.That(ImageProbe.ChangedFraction(neutral, after), Is.LessThan(0.001f));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            using var scope = new TestScope(18);
            Spawn(scope);
            scope.Publish(On(1, 0.6f, Vector3.zero));
            scope.Publish(new WindCue(new Vector3(0f, 0f, 1f), 0.4f, 0.2f));
            yield return Run(scope, 1f);
            scope.Publish(new FireFxCue(1, Vector3.zero, 0.6f, 0f, false));
            yield return Run(scope, 1f);
            scope.Publish(new ResetCue());
            Assert.That(scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            using var scope = new TestScope(18);
            Spawn(scope);
            scope.Publish(On(1, 1f, Vector3.zero));
            scope.Publish(On(2, 1f, new Vector3(1f, 0f, 0f)));
            yield return Run(scope, 0.5f);
            Assert.That(scope.RentedCount, Is.EqualTo(2));

            scope.Unbind();
            Assert.That(scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(scope.RentedCount, Is.EqualTo(0));
            Assert.That(scope.Log.Errors, Is.Empty);
        }
    }
}
