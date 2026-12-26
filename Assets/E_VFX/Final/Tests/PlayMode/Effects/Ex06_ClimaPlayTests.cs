// VFXFinal · A7 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// EX-06 · Lluvia o ceniza, vista aislada (plan 6.3 + ficha 29): aparejos de lluvia y ceniza en el prefab, intensidad
    /// 0 = 0 partículas, lluvia que cae inclinada y salpica, ceniza lenta, fundido con los dos vivos, tope de partículas,
    /// humedad de la maqueta por MaterialPropertyBlock, reinicio y desenlace. Usa el prefab generado (sin él se ignora).
    /// </summary>
    [Category("Ex06_Clima")]
    public sealed class Ex06_ClimaPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Ex06_ClimaView.prefab";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private static GameObject Load(string path)
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta " + path + " (correr GenerateOnly -vfxOnly EX-06 antes).");
            }

            return prefab;
        }

        private static Ex06_ClimaView Spawn(TestScope scope, GameObject surface = null)
        {
            GameObject instance = scope.Instantiate(Load(ViewPrefabPath));
            Ex06_ClimaView view = instance.GetComponent<Ex06_ClimaView>();
            Assert.That(view, Is.Not.Null);
            if (surface != null)
            {
                view.AddTarget(surface);
            }

            scope.Bind();
            return view;
        }

        /// <summary>Avanza el reloj en pasos de 0,1 s con un cuadro real por paso (la vista simula en Update).</summary>
        private static IEnumerator Run(TestScope scope, float seconds)
        {
            int steps = Mathf.Max(1, Mathf.RoundToInt(seconds / 0.1f));
            for (int i = 0; i < steps; i++)
            {
                scope.Advance(seconds / steps, 1);
                yield return null;
            }
        }

        private static CaptureRig NewRig(TestScope scope)
        {
            var rig = new CaptureRig();
            rig.LookAt(new Vector3(0f, 1.7f, -7f), new Vector3(0f, 1.2f, 0f), 50f);
            scope.Cameras.Set(new[] { rig.Camera });
            return rig;
        }

        [Test]
        public void Prefab_HasRainAndAshRigs()
        {
            GameObject prefab = Load(ViewPrefabPath);
            Ex06_ClimaView view = prefab.GetComponent<Ex06_ClimaView>();
            Assert.That(view, Is.Not.Null);
            Assert.That(view.Config, Is.Not.Null);
            Assert.That(view.Rain, Is.Not.Null);
            Assert.That(view.Splash, Is.Not.Null);
            Assert.That(view.Mist, Is.Not.Null);
            Assert.That(view.Ash, Is.Not.Null);
            Assert.That(view.Embers, Is.Not.Null);
            Assert.That(view.Rain.GetComponent<ParticleSystemRenderer>().renderMode, Is.EqualTo(ParticleSystemRenderMode.Stretch));
            Assert.That(view.Rain.collision.enabled, Is.True, "la lluvia choca contra el piso");
            Assert.That(view.Rain.subEmitters.subEmittersCount, Is.EqualTo(1), "sub-emisor de salpicadura");
            Assert.That(view.Ash.noise.enabled, Is.True, "la ceniza se arremolina");
            Assert.That(view.Ash.rotationOverLifetime.enabled, Is.True);
            Assert.That(view.Rain.main.maxParticles + view.Splash.main.maxParticles + view.Mist.main.maxParticles
                + view.Ash.main.maxParticles + view.Embers.main.maxParticles, Is.LessThanOrEqualTo(3700));
            foreach (ParticleSystemRenderer renderer in prefab.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                Assert.That(renderer.sharedMaterial, Is.Not.Null, renderer.name + " sin material");
            }
        }

        [UnityTest]
        public IEnumerator IntensityZero_NoParticles()
        {
            using var scope = new TestScope(29);
            using CaptureRig rig = NewRig(scope);
            Ex06_ClimaView view = Spawn(scope);
            Texture2D before = CaptureRig.UrpActive ? rig.Capture() : null;
            scope.Publish(new PrecipitationCue(PrecipitationKind.Rain, 0f, Vector3.zero));
            yield return Run(scope, 1f);

            Assert.That(view.TotalParticles, Is.EqualTo(0), "aceptación (a): intensidad 0, 0 partículas");
            if (before != null)
            {
                Texture2D after = rig.Capture();
                Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.001f));
                Object.DestroyImmediate(after);
                Object.DestroyImmediate(before);
            }
        }

        [UnityTest]
        public IEnumerator Rain_FallsSlantedAndSplashes()
        {
            using var scope = new TestScope(29);
            using CaptureRig rig = NewRig(scope);
            Ex06_ClimaView view = Spawn(scope);
            Texture2D before = CaptureRig.UrpActive ? rig.Capture() : null;
            scope.Publish(new PrecipitationCue(PrecipitationKind.Rain, 1f, new Vector3(0.4f, 0f, 0f)));
            yield return Run(scope, 2.5f);

            Assert.That(view.RainLevel, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(view.RainParticles, Is.GreaterThan(200));
            Assert.That(view.SplashParticles, Is.GreaterThan(0), "aceptación (b): partículas de salpicadura");

            var particles = new ParticleSystem.Particle[view.Rain.particleCount];
            int count = view.Rain.GetParticles(particles);
            Vector3 mean = Vector3.zero;
            for (int i = 0; i < count; i++)
            {
                mean += particles[i].totalVelocity;   // velocidad inicial + Velocity over Lifetime (viento)
            }

            mean /= Mathf.Max(1, count);
            float angle = Mathf.Atan2(mean.x, -mean.y) * Mathf.Rad2Deg;
            float expected = Mathf.Atan2(0.4f * view.Config.RainWindSpeed, 14f) * Mathf.Rad2Deg;
            Assert.That(mean.y, Is.LessThan(-10f), "cae");
            Assert.That(angle, Is.EqualTo(expected).Within(10f), "aceptación (b): inclinada con el viento");

            if (before != null)
            {
                Texture2D after = rig.Capture();
                Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChangedVsNeutral));
                Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
                Object.DestroyImmediate(after);
                Object.DestroyImmediate(before);
            }
        }

        [UnityTest]
        public IEnumerator Ash_IsSlowAndDrifts()
        {
            using var scope = new TestScope(29);
            Ex06_ClimaView view = Spawn(scope);
            scope.Publish(new PrecipitationCue(PrecipitationKind.Ash, 1f, new Vector3(0.2f, 0f, 0f)));
            yield return Run(scope, 3f);

            Assert.That(view.AshParticles, Is.GreaterThan(100));
            var particles = new ParticleSystem.Particle[view.Ash.particleCount];
            int count = view.Ash.GetParticles(particles);
            float speed = 0f;
            for (int i = 0; i < count; i++)
            {
                speed += particles[i].totalVelocity.magnitude;
            }

            speed /= Mathf.Max(1, count);
            Assert.That(speed, Is.LessThanOrEqualTo(1.5f), "aceptación (c): velocidad media de 1,5 m/s o menos");
            Assert.That(view.Ash.velocityOverLifetime.xMultiplier, Is.GreaterThan(0.5f), "aceptación (c): deriva lateral");
        }

        [UnityTest]
        public IEnumerator View_CrossfadeKeepsBothAlive()
        {
            using var scope = new TestScope(29);
            Ex06_ClimaView view = Spawn(scope);
            scope.Publish(new PrecipitationCue(PrecipitationKind.Rain, 0.8f, Vector3.zero));
            yield return Run(scope, 2.5f);
            scope.Publish(new PrecipitationCue(PrecipitationKind.Ash, 0.8f, Vector3.zero));
            yield return Run(scope, 0.9f);

            Assert.That(view.RainLevel, Is.GreaterThan(0.2f));
            Assert.That(view.AshLevel, Is.GreaterThan(0.2f));
            Assert.That(view.RainParticles, Is.GreaterThan(0), "aceptación (d): conviven los dos aparejos");
            Assert.That(view.AshParticles, Is.GreaterThan(0));
            Assert.That(view.TotalParticles, Is.LessThanOrEqualTo(3000), "aceptación (e): 3000 partículas como máximo");

            var block = new MaterialPropertyBlock();
            view.Rain.GetComponent<ParticleSystemRenderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat(IntensityId), Is.EqualTo(view.Config.ShaderIntensity(view.RainLevel)).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator Wetness_DarkensTargets_AndResetRestores()
        {
            using var scope = new TestScope(29);
            GameObject surface = GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                Ex06_ClimaView view = Spawn(scope, surface);
                Renderer renderer = surface.GetComponent<Renderer>();
                scope.Publish(new SurfaceWetnessCue(1f, 0f, 1f));
                yield return Run(scope, 3f);

                var block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block);
                Color wet = block.GetColor(BaseColorId);
                Assert.That(view.Wetness, Is.GreaterThan(0.9f));
                Assert.That(wet.grayscale, Is.LessThan(view.Config.DryColor.grayscale * 0.8f), "mojada se oscurece");

                scope.Publish(new ResetCue());
                yield return null;
                renderer.GetPropertyBlock(block);
                Assert.That(block.isEmpty, Is.True, "el reinicio devuelve el material neutro");
                Assert.That(view.Wetness, Is.EqualTo(0f));
                Assert.That(view.TotalParticles, Is.EqualTo(0));
            }
            finally
            {
                Object.DestroyImmediate(surface);
            }
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog_AndUnbindReleases()
        {
            using var scope = new TestScope(29);
            Spawn(scope);
            scope.Publish(new PrecipitationCue(PrecipitationKind.Rain, 0.8f, new Vector3(0.2f, 0f, 0f)));
            scope.Publish(new SurfaceWetnessCue(0.5f, 0f, 0.8f));
            yield return Run(scope, 1f);
            scope.Publish(new PrecipitationCue(PrecipitationKind.Ash, 0.8f, new Vector3(0.6f, 0f, 0.1f)));
            yield return Run(scope, 1f);
            scope.Publish(new ResetCue());
            Assert.That(scope.Log.Errors, Is.Empty);

            scope.Unbind();
            Assert.That(scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(scope.Log.Errors, Is.Empty);
        }
    }
}
