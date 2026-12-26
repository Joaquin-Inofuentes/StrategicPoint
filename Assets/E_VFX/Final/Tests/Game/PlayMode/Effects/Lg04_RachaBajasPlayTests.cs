// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.Game.PlayMode
{
    /// <summary>
    /// LG-04 · Racha de bajas, vista aislada con escena: globals por cámara, clase Pantalla (apagar y reajustar en el
    /// acto), vaivén de la furia limitado y, con el material y la feature "LG-04 Aura" del renderer de efectos,
    /// capturas: la diferencia crece con el nivel (2 &lt; 5 &lt; 10), el 40 % central cambia menos de 1 % y apagado = imagen
    /// neutra (aceptación de la ficha).
    /// </summary>
    [Category("LogroEffects")]
    public sealed class Lg04_RachaBajasPlayTests
    {
        private const string MaterialAsset = "Assets/E_VFX/Final/Materials/LG-04_AuraRacha.mat";
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Lg04_RachaBajasView.prefab";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int IntensityId = Shader.PropertyToID(Lg04_RachaBajasViewConfig.DefaultIntensityGlobal);
        private static readonly int PulseId = Shader.PropertyToID(Lg04_RachaBajasViewConfig.DefaultPulseGlobal);
        private static readonly int FuryId = Shader.PropertyToID(Lg04_RachaBajasViewConfig.DefaultFuryGlobal);

        private Wp22PlayRig _rig;
        private Lg04_RachaBajasViewConfig _config;
        private Lg04_RachaBajasView _view;
        private int _number;

        [SetUp]
        public void SetUp()
        {
            _rig = new Wp22PlayRig();
            _rig.LookAt(new Vector3(0f, 1.5f, -3006f), new Vector3(0f, 1f, -3000f));   // lejos de cualquier otra cosa
            _config = ScriptableObject.CreateInstance<Lg04_RachaBajasViewConfig>();
            _view = _rig.AddView<Lg04_RachaBajasView>("VFXF_Lg04View");
            _view.Configure(_config);
            Assert.That(EffectRoster.TryFind("LG-04", out EffectRosterEntry entry), Is.True);
            _number = entry.Number;
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void Bind_NoCue_LoadsNothing()
        {
            _rig.Bind();
            Advance(0.5f);

            Assert.That(_rig.Globals.Contains(IntensityId) || _rig.Globals.Contains(PulseId) || _rig.Globals.Contains(FuryId), Is.False);
            Assert.That(_rig.Log.Errors, Is.Empty);
        }

        [Test]
        public void Cue_DrivesTheThreeGlobals()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(5, 0.5f, 1f, false));
            Advance(0.05f);

            Assert.That(_rig.Globals.TryGetValue(PulseId, out Vector4 pulse), Is.True);
            Assert.That(pulse.x, Is.GreaterThan(0.6f), "el latido arranca alto");
            Advance(1.5f);
            Assert.That(_rig.Globals.TryGetValue(IntensityId, out Vector4 intensity), Is.True);
            Assert.That(intensity.x, Is.EqualTo(0.5f).Within(0.01f), "la intensidad llega al Level01");
            Assert.That(_rig.Globals.TryGetValue(PulseId, out pulse) && pulse.x == 0f, Is.True, "el latido se apagó");
            Assert.That(_rig.Globals.TryGetValue(FuryId, out Vector4 fury) && fury.x == 0f, Is.True);

            _rig.Publish(new StreakAuraCue(6, 0.6f, 0f, true));
            Advance(1f);
            Assert.That(_rig.Globals.TryGetValue(FuryId, out fury) && fury.x > 0.3f, Is.True, "la furia entra");
        }

        [Test]
        public void LevelZero_FadesOut_AndReleasesTheGlobals()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(4, 0.4f, 1f, true));
            Advance(0.5f);
            Assert.That(_rig.Globals.Contains(IntensityId), Is.True);

            _rig.Publish(new StreakAuraCue(0, 0f, 0f, false));
            Advance(3f, 60);

            Assert.That(_rig.Globals.Contains(IntensityId) || _rig.Globals.Contains(FuryId), Is.False, "apagada, la cámara queda neutra");
            Assert.That(_view.HasContent, Is.False);
        }

        [Test]
        public void Tuning_Disabled_ReleasesAtOnce_AndEnabled_BringsItBack()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(8, 0.8f, 0f, false));
            Advance(1f);

            _rig.Publish(new EffectTuningCue(_number, false, 1f));
            Assert.That(_rig.Globals.Contains(IntensityId), Is.False, "se apaga en el mismo cuadro (clase Pantalla)");
            Advance(0.5f);
            Assert.That(_rig.Globals.Contains(IntensityId), Is.False);

            _rig.Publish(new EffectTuningCue(_number, true, 1f));
            Advance(0.1f);
            Assert.That(_rig.Globals.TryGetValue(IntensityId, out Vector4 value) && value.x > 0.7f, Is.True, "conservó el estado");
        }

        [Test]
        public void Tuning_OtherEffectNumber_IsIgnored()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(8, 0.8f, 0f, false));
            Advance(1f);

            _rig.Publish(new EffectTuningCue(_number + 1, false, 0f));
            Advance(0.1f);

            Assert.That(_rig.Globals.Contains(IntensityId), Is.True);
        }

        [Test]
        public void Tuning_Intensity_RebasesWhatIsAlreadyVisible()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(10, 1f, 0f, false));
            Advance(2f);

            _rig.Publish(new EffectTuningCue(_number, true, 0.5f));
            Advance(0.05f);

            Assert.That(_rig.Globals.TryGetValue(IntensityId, out Vector4 value), Is.True);
            Assert.That(value.x, Is.EqualTo(0.5f).Within(0.02f), "lo que entró a 1 se ve a 0,5 sin esperar a otro cue");
        }

        [Test]
        public void Fury_Wave_IsUnderThreeHz_AndCalmerWithReducedFlashes()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(6, 0.6f, 0f, true));
            Advance(1.5f, 45);
            int normalPeaks = CountFuryPeaks(4f);

            _rig.Publish(new EffectTuningCue(_number, true, 0.5f));   // lo que deja "reducir destellos"
            Advance(0.5f, 15);
            int calmPeaks = CountFuryPeaks(4f);

            Assert.That(normalPeaks, Is.LessThanOrEqualTo(12), "menos de 3 por segundo");
            Assert.That(normalPeaks, Is.GreaterThanOrEqualTo(5), "con intensidad 1 el vaivén se nota (1,6 Hz)");
            Assert.That(calmPeaks, Is.LessThan(normalPeaks), "más lento con intensidad 0,5");
        }

        [Test]
        public void Reset_RestoresInitialState()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(9, 0.9f, 1f, true));
            Advance(0.5f);

            _rig.Publish(new ResetCue());
            Advance(0.1f);

            Assert.That(_rig.Globals.Contains(IntensityId) || _rig.Globals.Contains(PulseId) || _rig.Globals.Contains(FuryId), Is.False);
            Assert.That(_view.HasContent, Is.False);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _rig.Bind();
            _rig.Publish(new StreakAuraCue(3, 0.3f, 1f, false));
            Advance(0.1f);
            Assert.That(_rig.Globals.Contains(IntensityId), Is.True);

            _rig.Unbind();

            Assert.That(_rig.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_rig.Globals.Contains(IntensityId) || _rig.Globals.Contains(PulseId), Is.False);
            Assert.That(_rig.Log.Errors, Is.Empty);
        }

        // ---------------------------------------------------------------- capturas (con material y feature)

        [Test]
        public void Capture_GrowsWithLevel_CenterStaysClean_AndOffIsNeutral()
        {
            RequireAuraPass();
            _rig.Bind();
            Object.DestroyImmediate(_rig.Capture());   // captura de descarte
            Texture2D neutral = _rig.Capture();

            float d2 = DifferenceAt(neutral, 2, 0.25f, out float center2);
            float d5 = DifferenceAt(neutral, 5, 0.53f, out float center5);
            float d10 = DifferenceAt(neutral, 10, 1f, out float center10);

            Assert.That(d2, Is.LessThan(d5), "2 < 5");
            Assert.That(d5, Is.LessThan(d10), "5 < 10");
            Assert.That(Mathf.Max(center2, Mathf.Max(center5, center10)), Is.LessThan(0.01f), "el 40 % central cambia menos de 1 %");

            _rig.Publish(new StreakAuraCue(10, 1f, 0f, false));
            Advance(1.5f);
            Texture2D on = _rig.Capture();
            Assert.That(Wp22PlayRig.ChangedFraction(neutral, on, Wp22PlayRig.Full(on)), Is.GreaterThan(MinChangedVsNeutral));

            _rig.Publish(new EffectTuningCue(_number, false, 1f));
            Texture2D off = _rig.Capture();
            Assert.That(Wp22PlayRig.ChangedFraction(neutral, off, Wp22PlayRig.Full(off)), Is.LessThan(0.002f), "apagado = imagen neutra");
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(on);
            Object.DestroyImmediate(off);
        }

        [Test]
        public void Prefab_HasConfiguredView()
        {
#if UNITY_EDITOR
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            if (prefab == null)
            {
                Assert.Ignore("Todavía no se generó " + ViewPrefabPath + ".");
            }

            var view = prefab.GetComponentInChildren<Lg04_RachaBajasView>(true);
            Assert.That(view, Is.Not.Null);
            Assert.That(view.Config, Is.Not.Null, "la config queda asignada en el prefab");
#else
            Assert.Ignore("Sólo en el editor.");
#endif
        }

        // ---------------------------------------------------------------- utilidades

        private float DifferenceAt(Texture2D neutral, int level, float level01, out float centerChanged)
        {
            _rig.Publish(new StreakAuraCue(level, level01, 0f, false));
            Advance(1.5f);
            Texture2D image = _rig.Capture();
            float mean = Wp22PlayRig.MeanDifference(neutral, image, Wp22PlayRig.Full(image));
            centerChanged = Wp22PlayRig.ChangedFraction(neutral, image, Wp22PlayRig.Center(image, 0.4f), 0.01f);
            Object.DestroyImmediate(image);
            return mean;
        }

        private int CountFuryPeaks(float seconds)
        {
            const float dt = 1f / 60f;
            int peaks = 0;
            float a = _view.ShownFury;
            float b = a;
            for (float t = 0f; t < seconds; t += dt)
            {
                _rig.Advance(dt, _view.ApplyNow, 1);
                float c = _view.ShownFury;
                if (b > a && b > c)
                {
                    peaks++;
                }

                a = b;
                b = c;
            }

            return peaks;
        }

        private void Advance(float seconds, int steps = 10)
        {
            _rig.Advance(seconds, _view.ApplyNow, steps);
        }

        private void RequireAuraPass()
        {
            if (!Wp22PlayRig.UrpActive || !_rig.UsesEffectsRenderer)
            {
                Assert.Ignore("Sin URP activo o sin renderer de efectos no hay pasada de pantalla completa que probar.");
            }

#if UNITY_EDITOR
            if (AssetDatabase.LoadAssetAtPath<Material>(MaterialAsset) == null)
            {
                Assert.Ignore("Todavía no se generó " + MaterialAsset + " (ni la feature \"LG-04 Aura\" del renderer, PED-W22-01).");
            }
#endif
        }
    }
}
