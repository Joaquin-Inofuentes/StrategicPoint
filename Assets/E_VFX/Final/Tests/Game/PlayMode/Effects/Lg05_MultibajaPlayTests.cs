// VFXFinal · WP-21 · contrato v2-SP
using System.Collections;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// LG-05 con escena y captura: el prefab del director generado (emisores de pool con el VFX y el cartel), con una cámara
    /// URP propia que gira mientras las estelas vuelan. Necesita los assets generados (<c>-vfxOnly LG-05</c>).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Lg05_MultibajaPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Lg05_MultibajaView.prefab";
        private const float MinChangedVsNeutral = 0.01f;   // seed: capture.minChangedVsNeutral

        private static readonly Vector3[] Fallen = { new Vector3(-2f, 0f, 6f), new Vector3(0f, 0f, 7f), new Vector3(2f, 0f, 6f) };

        private Lg0305PlayRig _rig;
        private Lg05MultibajaView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta " + ViewPrefabPath + " (lo genera Lg05_MultibajaAssets).");
            }

            if (!Lg0305PlayRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _rig = new Lg0305PlayRig();
            _rig.LookAt(new Vector3(0f, 1.7f, 0f), new Vector3(0f, 1f, 6f));
            _view = _rig.Instantiate(prefab).GetComponent<Lg05MultibajaView>();
            Assert.That(_view, Is.Not.Null, "El prefab no tiene Lg05MultibajaView.");
            Assert.That(_view.IsDirector, Is.True);
            _rig.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _rig?.Dispose();
        }

        private void Triple()
        {
            for (int i = 0; i < Fallen.Length; i++)
            {
                _rig.Publish(new KillTrailCue(Fallen[i]));
            }

            _rig.Publish(new MultiKillCue(3));
        }

        [UnityTest]
        public IEnumerator OneEmitterPerTrail_AllArriveInTime_WhileTheCameraTurns()
        {
            yield return null;
            Triple();
            Assert.That(_view.ActiveEmitters, Is.EqualTo(3), "aceptación: una estela por caído");
            Assert.That(_view.BannerVisible, Is.True);
            Assert.That(_view.Banner == null || _view.Banner.text == "TRIPLE BAJA", Is.True);

            const float step = 1f / 60f;
            float elapsed = 0f;
            while (elapsed < 0.8f && _view.Arrivals < 3)
            {
                // La cámara gira 90°/s: el contador se mueve con ella.
                _rig.Camera.transform.rotation = Quaternion.Euler(0f, elapsed * 90f, 0f) * Quaternion.LookRotation(new Vector3(0f, -0.1f, 1f));
                _rig.Advance(step, 1);
                elapsed += step;
                yield return null;
            }

            Assert.That(_view.Arrivals, Is.EqualTo(3), "las tres llegan en menos de 0,8 s (" + elapsed + " s)");
            Assert.That(_view.TryGetCounterPoint(out Vector3 counter), Is.True);
            Assert.That((_view.LastEmitter.Trail.Position - counter).magnitude, Is.LessThan(0.05f), "la última estela está en el contador");
        }

        [UnityTest]
        public IEnumerator Trails_ChangePixels_ThenEverythingReturns()
        {
            yield return null;
            yield return null;
            Texture2D neutral = _rig.Capture();
            Triple();
            // G2b C-31: 0,45 s después de la triple (antes 12 cuadros = 0,2 s, cuando las estelas recién salían);
            // a esta altura vuelan hacia el contador con su largo de estela (MaxFlightSeconds 0,7, TrailSeconds 0,28).
            for (int i = 0; i < 27; i++)
            {
                _rig.Advance(1f / 60f, 1);
                yield return null;
            }

            Texture2D during = _rig.Capture();
            float changed = Lg0305PlayRig.ChangedFraction(neutral, during);
            Assert.That(changed, Is.GreaterThan(MinChangedVsNeutral), "estelas y cartel cambian la imagen (" + changed + ")");

            for (int i = 0; i < 150; i++)
            {
                _rig.Advance(1f / 60f, 1);
                yield return null;
            }

            Assert.That(_rig.Pools.RentedCount, Is.EqualTo(0), "los emisores volvieron al pool");
            Assert.That(_view.BannerVisible, Is.False, "el cartel se fue");
            Object.Destroy(neutral);
            Object.Destroy(during);
        }

        [UnityTest]
        public IEnumerator Reset_ReturnsEmittersAndHidesTheBanner()
        {
            yield return null;
            Triple();
            _rig.Publish(new ResetCue());
            Assert.That(_view.ActiveEmitters, Is.EqualTo(0));
            Assert.That(_rig.Pools.RentedCount, Is.EqualTo(0));
            Assert.That(_view.BannerVisible, Is.False);
        }
    }
}
