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
    /// EX-05 · Cráteres del bombardeo, vista aislada (plan 6.3 + ficha 28): prefab del cráter, neutro sin cues, cráter
    /// centrado con radio = factor x radio, fusión que agranda el mismo, centro oscuro, brasas que se enfrían, reciclado
    /// con fundido, reinicio y desenlace. Usa los prefabs generados (sin ellos se ignora).
    /// </summary>
    [Category("Ex05_Crateres")]
    public sealed class Ex05_CrateresPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Ex05_CrateresView.prefab";
        private const string DecalPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Ex05_Crateres_Crater.prefab";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int HeatId = Shader.PropertyToID("_Calor");
        private static readonly int OpacityId = Shader.PropertyToID("_Opacidad");

        private static GameObject Load(string path)
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta " + path + " (correr GenerateOnly -vfxOnly EX-05 antes).");
            }

            return prefab;
        }

        private static Ex05_CrateresView Spawn(TestScope scope)
        {
            GameObject instance = scope.Instantiate(Load(ViewPrefabPath));
            Ex05_CrateresView view = instance.GetComponent<Ex05_CrateresView>();
            Assert.That(view, Is.Not.Null);
            scope.Bind();
            scope.Pools.FlushPrewarm();
            return view;
        }

        private static IEnumerator Run(TestScope scope, float seconds)
        {
            int steps = Mathf.Max(1, Mathf.RoundToInt(seconds / 0.1f));
            for (int i = 0; i < steps; i++)
            {
                scope.Advance(seconds / steps, 1);
                yield return null;
            }
        }

        private static CraterCue On(int id, Vector3 position, float radius)
        {
            return new CraterCue(id, position, Vector3.up, radius, SurfaceKind.Dirt, true);
        }

        private static CaptureRig NewRig(TestScope scope, out GameObject ground)
        {
            var rig = new CaptureRig();
            // INT-3: cámara más cerca (antes 4,2 / -5,6: el cráter de radio 2 ocupaba 1,7 % del cuadro, umbral 2 %).
            rig.LookAt(new Vector3(0f, 3.2f, -4.2f), new Vector3(0f, 0f, 0.2f), 50f);
            scope.Cameras.Set(new[] { rig.Camera });
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);   // suelo de referencia gris
            ground.transform.position = new Vector3(0f, -0.001f, 0f);
            // INT-3: sin luz el suelo "gris" salía negro y el cráter (tierra oscura) casi no cambiaba píxeles (0,2 %): una
            // direccional hija del suelo (se destruye con él) para que se vea como en la estación.
            var sun = new GameObject("Sol").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.transform.SetParent(ground.transform, false);
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            return rig;
        }

        [Test]
        public void Prefab_HasCraterMeshAndSmoke()
        {
            GameObject prefab = Load(DecalPrefabPath);
            CraterDecalView decal = prefab.GetComponent<CraterDecalView>();
            Assert.That(decal, Is.Not.Null);
            Assert.That(decal.Config, Is.Not.Null);
            Assert.That(decal.Crater, Is.Not.Null);
            Assert.That(decal.CraterRenderer, Is.Not.Null);
            Assert.That(decal.CraterRenderer.sharedMaterial, Is.Not.Null);
            Assert.That(decal.Crater.GetComponent<MeshFilter>().sharedMesh, Is.Not.Null, "M_Crater");
            Assert.That(decal.Smoke, Is.Not.Null);
            Assert.That(decal.Smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial, Is.Not.Null, "humo con PS_Humo");
            Assert.That(Load(ViewPrefabPath).GetComponent<Ex05_CrateresView>().DecalPrefab, Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            using var scope = new TestScope(28);
            using CaptureRig rig = NewRig(scope, out GameObject ground);
            try
            {
                if (!CaptureRig.UrpActive) Assert.Ignore("Sin URP.");
                Ex05_CrateresView view = Spawn(scope);
                yield return null;
                yield return null;
                Texture2D before = rig.Capture();
                yield return Run(scope, 1f);
                Texture2D after = rig.Capture();
                Assert.That(view.DecalCount, Is.EqualTo(0));
                Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.001f));
                Object.DestroyImmediate(before);
                Object.DestroyImmediate(after);
            }
            finally
            {
                Object.DestroyImmediate(ground);
            }
        }

        [UnityTest]
        public IEnumerator Cue_CenteredWithScaledRadius_AndChangesPixels()
        {
            using var scope = new TestScope(28);
            using CaptureRig rig = NewRig(scope, out GameObject ground);
            try
            {
                Ex05_CrateresView view = Spawn(scope);
                yield return null;
                yield return null;
                Texture2D before = CaptureRig.UrpActive ? rig.Capture() : null;
                var position = new Vector3(0.3f, 0f, 0.2f);
                scope.Publish(On(1, position, 2f));
                yield return Run(scope, 0.5f);

                Assert.That(view.TryGetDecal(1, out CraterDecalView decal), Is.True);
                Vector3 flat = decal.transform.position - position;
                flat.y = 0f;
                Assert.That(flat.magnitude, Is.LessThanOrEqualTo(0.05f), "aceptación (a): centrado (5 cm)");
                Assert.That(decal.DrawnRadius, Is.EqualTo(2f * view.Config.RadiusFactor).Within(0.09f), "aceptación (a): factor x radio (10 %)");
                Assert.That(decal.Heat, Is.GreaterThan(0.8f), "aceptación (d): brasa a 0,5 s");
                Assert.That(decal.SmokeParticles, Is.GreaterThan(0), "hilo de humo");

                var block = new MaterialPropertyBlock();
                decal.CraterRenderer.GetPropertyBlock(block);
                Assert.That(block.GetFloat(HeatId), Is.EqualTo(decal.Heat).Within(0.05f));
                Assert.That(block.GetFloat(OpacityId), Is.EqualTo(1f));

                if (before != null)
                {
                    Texture2D after = rig.Capture();
                    Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChangedVsNeutral));
                    Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
                    Object.DestroyImmediate(after);
                    Object.DestroyImmediate(before);
                }
            }
            finally
            {
                Object.DestroyImmediate(ground);
            }
        }

        [UnityTest]
        public IEnumerator Merge_GrowsTheSameCrater_AndHeatCools()
        {
            using var scope = new TestScope(28);
            Ex05_CrateresView view = Spawn(scope);
            scope.Publish(On(3, Vector3.zero, 2f));
            yield return Run(scope, 0.5f);
            Assert.That(view.TryGetDecal(3, out CraterDecalView decal), Is.True);
            float before = decal.DrawnRadius;

            scope.Publish(On(3, Vector3.zero, 2.45f));
            yield return Run(scope, 0.5f);
            Assert.That(view.ShownCount, Is.EqualTo(1), "aceptación (b): uno solo");
            Assert.That(decal.DrawnRadius, Is.GreaterThan(before), "aceptación (b): creció");

            yield return Run(scope, view.Config.CoolSeconds);
            Assert.That(decal.Heat, Is.EqualTo(0f), "aceptación (d): nada a CoolSeconds");
        }

        [UnityTest]
        public IEnumerator Recycle_FadesAndReturns()
        {
            using var scope = new TestScope(28);
            Ex05_CrateresView view = Spawn(scope);
            scope.Publish(On(1, Vector3.zero, 2f));
            yield return Run(scope, 0.5f);
            Assert.That(view.TryGetDecal(1, out CraterDecalView decal), Is.True);

            scope.Publish(new CraterCue(1, Vector3.zero, Vector3.up, 2f, SurfaceKind.Dirt, false));
            yield return Run(scope, 0.5f);
            Assert.That(decal.Opacity, Is.InRange(0.2f, 0.8f), "aceptación (e): se funde");
            Assert.That(view.ShownCount, Is.EqualTo(0));
            yield return Run(scope, 1f);
            Assert.That(scope.RentedCount, Is.EqualTo(0), "al terminar el fundido vuelve al pool");
            Assert.That(scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            using var scope = new TestScope(28);
            Ex05_CrateresView view = Spawn(scope);
            scope.Publish(On(1, Vector3.zero, 2f));
            scope.Publish(On(2, new Vector3(2f, 0f, 0f), 2f));
            yield return Run(scope, 0.5f);
            Assert.That(scope.RentedCount, Is.EqualTo(2));

            scope.Publish(new ResetCue());
            yield return null;
            Assert.That(view.DecalCount, Is.EqualTo(0));
            Assert.That(scope.RentedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog_AndUnbindReleases()
        {
            using var scope = new TestScope(28);
            Spawn(scope);
            for (int i = 1; i <= 18; i++)
            {
                scope.Publish(On(i, new Vector3(i * 0.5f, 0f, 0f), 1.5f));
            }

            scope.Publish(new CraterCue(1, Vector3.zero, Vector3.up, 1.5f, SurfaceKind.Dirt, false));
            yield return Run(scope, 1.5f);
            Assert.That(scope.Log.Errors, Is.Empty);

            scope.Unbind();
            Assert.That(scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(scope.RentedCount, Is.EqualTo(0));
            Assert.That(scope.Log.Errors, Is.Empty);
        }
    }
}
