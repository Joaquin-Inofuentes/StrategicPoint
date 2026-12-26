// VFXFinal · WP-20 · contrato v2-SP
using System.Collections;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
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
    /// LG-01 aislado: el prefab generado (<c>Prefabs/Views/VFXF_Lg01_MarcadorImpactoView.prefab</c>) en un ámbito de
    /// prueba con una cámara propia como cámara principal. Aceptación de la ficha: aparece en el mismo cuadro del cue,
    /// desaparece antes de 0,25 s, con el efecto apagado la captura es igual a la neutra, el centro de la mira queda libre
    /// y el color sigue a la zona.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Lg01_MarcadorImpacto")]
    public sealed class Lg01_MarcadorImpactoPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/VFXF_Lg01_MarcadorImpactoView.prefab";
        private const float MinChangedVsNeutral = 0.0001f;  // capture.minChangedVsNeutral de la semilla (pantalla entera)
        private const float MinChangedInHalo = 0.005f;      // dentro del cuadro del quad (16 % del alto)
        private const float SameAsNeutral = 0.00002f;

        private Lg0102Scope _scope;
        private Lg0102Capture _rig;
        private Lg01_MarcadorImpactoView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Faltan assets generados de LG-01 (correr GenerateOnly -vfxOnly LG-01).");
            }

            if (!Lg0102Capture.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _scope = new Lg0102Scope();
            _rig = new Lg0102Capture();
            _rig.LookAt(new Vector3(0f, 1.6f, -4f), new Vector3(0f, 1.6f, 0f), 60f);
            _scope.Cameras.Set(new[] { _rig.Camera });
            _view = _scope.Instantiate(prefab).GetComponent<Lg01_MarcadorImpactoView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Lg01_MarcadorImpactoView");
            Assert.That(_view.Marker, Is.Not.Null, "el prefab tiene que traer el quad");
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral_AndTheQuadIsOff()
        {
            yield return null;
            Texture2D a = _rig.Capture();
            yield return null;
            Texture2D b = _rig.Capture();

            Assert.That(_view.Marker.enabled, Is.False);
            Assert.That(Lg0102Image.ChangedFraction(a, b), Is.LessThan(SameAsNeutral));
            Object.Destroy(a);
            Object.Destroy(b);
        }

        [UnityTest]
        public IEnumerator Cue_AppearsInTheSameFrame_AroundTheCrosshair_LeavingTheCenterFree()
        {
            yield return null;
            Texture2D neutral = _rig.Capture();

            _scope.Publish(new HitMarkerCue(HitZone.Body, false, 1f));
            Texture2D shown = _rig.Capture();   // mismo cuadro: sin yield entre el cue y la captura

            Assert.That(_view.IsShowing, Is.True);
            Assert.That(Lg0102Image.ChangedFraction(neutral, shown), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(Lg0102Image.ChangedFraction(neutral, shown, CrosshairRegion()), Is.GreaterThan(MinChangedInHalo),
                "las cuatro marcas alrededor de la mira");
            Assert.That(Lg0102Image.MagentaFraction(shown), Is.EqualTo(0f));
            var center = new RectInt(_rig.Width / 2 - 6, _rig.Height / 2 - 6, 12, 12);
            Assert.That(Lg0102Image.ChangedFraction(neutral, shown, center), Is.LessThan(0.05f), "el centro es del marcador nativo");
            Object.Destroy(neutral);
            Object.Destroy(shown);
        }

        [UnityTest]
        public IEnumerator Marker_IsGoneBeforeAQuarterSecond()
        {
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new HitMarkerCue(HitZone.Head, true, 1f));
            Assert.That(_view.LastStyle.DurationSeconds, Is.LessThanOrEqualTo(Lg01_MarkerStyle.MaxSeconds));

            _scope.Advance(0.12f, 6);
            yield return null;
            Assert.That(_view.IsShowing, Is.True, "a mitad de camino sigue a la vista");
            Assert.That(_view.LastAdvance, Is.GreaterThan(0f));

            _scope.Advance(0.13f, 6);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(_view.IsShowing, Is.False, "a los 0,25 s ya no está");
            Assert.That(_view.Marker.enabled, Is.False);
            Assert.That(Lg0102Image.ChangedFraction(neutral, after), Is.LessThan(SameAsNeutral));
            Object.Destroy(neutral);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator DisabledEffect_CaptureEqualsNeutral()
        {
            yield return null;
            Texture2D neutral = _rig.Capture();
            var gate = new GatedCueBus(_scope.Cues, "LG-01", new Lg01OffTuning(), null, null);

            gate.Publish(new HitMarkerCue(HitZone.Body, true, 1f));
            Texture2D after = _rig.Capture();

            Assert.That(_view.ShownCount, Is.EqualTo(0));
            Assert.That(Lg0102Image.ChangedFraction(neutral, after), Is.LessThan(SameAsNeutral));
            Object.Destroy(neutral);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Color_FollowsTheZone_GoldForHead_RedForLethal()
        {
            yield return null;
            Texture2D neutral = _rig.Capture();

            _scope.Publish(new HitMarkerCue(HitZone.Head, false, 1f));
            Texture2D head = _rig.Capture();
            _scope.Publish(new ResetCue());
            _scope.Publish(new HitMarkerCue(HitZone.Body, true, 1f));
            Texture2D lethal = _rig.Capture();

            Color gold = Lg0102Image.MeanChangedColor(neutral, head);
            Color red = Lg0102Image.MeanChangedColor(neutral, lethal);
            Assert.That(gold.r, Is.GreaterThan(gold.b + 0.1f), "dorado: más rojo que azul");
            Assert.That(gold.g, Is.GreaterThan(gold.b), "dorado: más verde que azul");
            Assert.That(red.r, Is.GreaterThan(red.g + 0.2f), "rojo");
            Object.Destroy(neutral);
            Object.Destroy(head);
            Object.Destroy(lethal);
        }

        [UnityTest]
        public IEnumerator Reset_HidesAndForgets_Unbind_ReleasesEverything()
        {
            yield return null;
            _scope.Publish(new HitMarkerCue(HitZone.Body, false, 0.5f));
            _scope.Publish(new ResetCue());

            Assert.That(_view.IsShowing, Is.False);
            Assert.That(_view.ShownCount, Is.EqualTo(0));

            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        /// <summary>El cuadro del quad en la captura: centrado, de lado = 16 % del alto (ScreenFraction por defecto) + margen.</summary>
        private RectInt CrosshairRegion()
        {
            int side = Mathf.CeilToInt(_rig.Height * 0.16f) + 8;
            return new RectInt(_rig.Width / 2 - side / 2, _rig.Height / 2 - side / 2, side, side);
        }

        /// <summary>Ajustes con LG-01 apagado (para probar la compuerta sin el servicio de ajustes).</summary>
        private sealed class Lg01OffTuning : IEffectTuning
        {
            public bool IsEnabled(string effectCode)
            {
                return effectCode != "LG-01";
            }

            public float Intensity(string effectCode)
            {
                return 1f;
            }
        }
    }
}
