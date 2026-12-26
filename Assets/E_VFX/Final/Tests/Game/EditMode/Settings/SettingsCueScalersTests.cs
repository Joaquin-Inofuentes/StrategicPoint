// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>La tabla de escaladores: cobertura de todos los tipos de cue y comportamiento tras la compuerta real.</summary>
    [Category("Settings")]
    public sealed class SettingsCueScalersTests
    {
        private static IEnumerable<Type> AllCueTypes()
        {
            Assembly cues = typeof(HitMarkerCue).Assembly;
            return cues.GetTypes()
                .Where(t => t.IsValueType && !t.IsAbstract && typeof(ICue).IsAssignableFrom(t) && t.Namespace == typeof(HitMarkerCue).Namespace)
                .OrderBy(t => t.Name);
        }

        [Test]
        public void EveryCueType_HasAScalerOrAReleaseOrIsListedAsNotScaled()
        {
            CueScalerTable table = SettingsCueScalers.Build();
            var missing = new List<string>();
            foreach (Type t in AllCueTypes())
            {
                bool decided = table.HasScaler(t) || table.HasRelease(t) || CueScalerCoverage.NotScaled.Contains(t);
                if (!decided)
                {
                    missing.Add(t.Name);
                }
            }

            Assert.That(missing, Is.Empty, "cues sin decisión de escalado: " + string.Join(", ", missing));
        }

        [Test]
        public void NotScaledList_HasOnlyRealCueTypes_AndNoneIsAlsoInTheTable()
        {
            CueScalerTable table = SettingsCueScalers.Build();
            HashSet<Type> real = new HashSet<Type>(AllCueTypes());
            foreach (Type t in CueScalerCoverage.NotScaled)
            {
                Assert.That(real.Contains(t), Is.True, t.Name + " no es un cue");
                Assert.That(table.HasScaler(t) || table.HasRelease(t), Is.False, t.Name + " está en las dos listas");
            }

            Assert.That(CueScalerCoverage.NotScaled.Distinct().Count(), Is.EqualTo(CueScalerCoverage.NotScaled.Count));
        }

        [Test]
        public void TableCoversManyTypes()
        {
            CueScalerTable table = SettingsCueScalers.Build();
            Assert.That(table.ScalerCount, Is.GreaterThanOrEqualTo(25));
            Assert.That(table.ReleaseCount, Is.GreaterThanOrEqualTo(20));
        }

        [Test]
        public void ScaledFields01_AreMultipliedAndClamped_OthersKept()
        {
            CueScalerTable t = SettingsCueScalers.Build();
            var marker = new HitMarkerCue(HitZone.Head, true, 0.6f);
            t.TryScale(in marker, 0.5f, out HitMarkerCue half);
            t.TryScale(in marker, 1.5f, out HitMarkerCue big);
            Assert.That(half.Strength01, Is.EqualTo(0.3f).Within(1e-6f));
            Assert.That(big.Strength01, Is.EqualTo(0.9f).Within(1e-6f));
            Assert.That(half.Zone, Is.EqualTo(HitZone.Head));
            Assert.That(half.Lethal, Is.True);

            var strong = new HitMarkerCue(HitZone.Body, false, 0.9f);
            t.TryScale(in strong, 1.5f, out HitMarkerCue capped);
            Assert.That(capped.Strength01, Is.EqualTo(1f));
        }

        [Test]
        public void RadiiAndScales_AreMultipliedWithoutAnyCap()
        {
            CueScalerTable t = SettingsCueScalers.Build();
            var boom = new ExplosionBurstCue(ExplosionKind.Grenade, Vector3.up, Vector3.up, 4f, SurfaceKind.Dirt);
            t.TryScale(in boom, 1.5f, out ExplosionBurstCue scaled);
            Assert.That(scaled.Scale, Is.EqualTo(6f));
            Assert.That(scaled.Position, Is.EqualTo(Vector3.up));

            var pool = new FirePoolCue(3, Vector3.zero, 2f, 9f, true);
            t.TryScale(in pool, 0.5f, out FirePoolCue small);
            Assert.That(small.Radius, Is.EqualTo(1f));
            Assert.That(small.DurationSeconds, Is.EqualTo(9f));
            Assert.That(small.AreaId, Is.EqualTo(3));
        }

        [Test]
        public void Sounds_AreScaledByEffectIntensity_AndKeepIdAndPitch()
        {
            CueScalerTable t = SettingsCueScalers.Build();
            var snd = new SoundCue(SoundId.HitMarker, Vector3.one, 0.8f, 1.2f);
            t.TryScale(in snd, 0.5f, out SoundCue half);
            Assert.That(half.Volume01, Is.EqualTo(0.4f).Within(1e-6f));
            Assert.That(half.Pitch, Is.EqualTo(1.2f));
            Assert.That(half.Id, Is.EqualTo(SoundId.HitMarker));
        }

        [Test]
        public void Releases_AreRecognised_AndOnlyThose()
        {
            CueScalerTable t = SettingsCueScalers.Build();
            Assert.That(t.IsRelease(new SoundLoopCue(SoundId.RainLoop, 1, Vector3.zero, false, 0f)), Is.True);
            Assert.That(t.IsRelease(new SoundLoopCue(SoundId.RainLoop, 1, Vector3.zero, true, 1f)), Is.False);
            Assert.That(t.IsRelease(new FireFxCue(1, Vector3.zero, 1f, 1f, false)), Is.True);
            Assert.That(t.IsRelease(new FireFxCue(1, Vector3.zero, 1f, 1f, true)), Is.False);
            Assert.That(t.IsRelease(new StreakAuraCue(0, 0f, 0f, false)), Is.True);
            Assert.That(t.IsRelease(new StreakAuraCue(2, 0.5f, 0.1f, true)), Is.False);
            Assert.That(t.IsRelease(new ObjectiveBeaconCue(0, Vector3.zero, ObjectiveState.Hidden, ObjectiveKind.Reach)), Is.True);
            Assert.That(t.IsRelease(new ObjectiveBeaconCue(0, Vector3.zero, ObjectiveState.Active, ObjectiveKind.Reach)), Is.False);
            Assert.That(t.IsRelease(new PrecipitationCue(PrecipitationKind.Rain, 0f, Vector3.zero)), Is.True);
            Assert.That(t.IsRelease(new OutlineStateCue(default, OutlineCategory.Enemy, false, 0f)), Is.True);
            Assert.That(t.IsRelease(new HitMarkerCue(HitZone.Body, false, 0f)), Is.False, "un marcador no abre ni cierra nada");
        }

        [Test]
        public void ScalingZeroNeverProducesNaN()
        {
            CueScalerTable t = SettingsCueScalers.Build();
            var wind = new WindCue(Vector3.forward, 0.7f, 0.2f);
            t.TryScale(in wind, 0f, out WindCue off);
            Assert.That(off.Strength01, Is.EqualTo(0f));
            Assert.That(t.IsRelease(off), Is.True);
        }

        // ------------------------------------------------------------------ a través de la compuerta real

        private CueBus _scene;
        private SettingsService _svc;
        private readonly List<float> _got = new List<float>();
        private readonly List<bool> _loops = new List<bool>();

        [SetUp]
        public void SetUp()
        {
            _scene = new CueBus(new ListLog());
            _svc = SettingsService.Load(new SettingsRepository(new MemorySettingsStorage()));
            _got.Clear();
            _loops.Clear();
            _scene.Subscribe((in HitMarkerCue c) => _got.Add(c.Strength01));
            _scene.Subscribe((in SoundLoopCue c) => _loops.Add(c.On));
        }

        private GatedCueBus Gate(string code) => new GatedCueBus(_scene, code, _svc, _svc, null);

        [Test]
        public void Gate_EffectOff_NoCues_ButLoopCloseStillPasses()
        {
            GatedCueBus gate = Gate("LG-01");
            _svc.SetEnabled("LG-01", false);

            gate.Publish(new HitMarkerCue(HitZone.Body, false, 1f));
            gate.Publish(new SoundLoopCue(SoundId.FireLoop, 5, Vector3.zero, true, 1f));
            gate.Publish(new SoundLoopCue(SoundId.FireLoop, 5, Vector3.zero, false, 0f));

            Assert.That(_got, Is.Empty);
            Assert.That(_loops, Is.EqualTo(new[] { false }), "se deja pasar sólo el cierre");
        }

        [Test]
        public void Gate_IntensityScalesTheCue_AndChangesApplyFromTheNextCue()
        {
            GatedCueBus gate = Gate("LG-01");
            _svc.SetIntensity("LG-01", 0.5f);
            gate.Publish(new HitMarkerCue(HitZone.Body, false, 0.8f));
            _svc.SetIntensity("LG-01", 1f);
            gate.Publish(new HitMarkerCue(HitZone.Body, false, 0.8f));
            _svc.SetEnabled("LG-01", false);
            _svc.SetEnabled("LG-01", true);
            gate.Publish(new HitMarkerCue(HitZone.Body, false, 0.8f));

            Assert.That(_got.Count, Is.EqualTo(3));
            Assert.That(_got[0], Is.EqualTo(0.4f).Within(1e-6f));
            Assert.That(_got[1], Is.EqualTo(0.8f));
            Assert.That(_got[2], Is.EqualTo(0.8f));
        }

        [Test]
        public void Gate_IntensityZeroIsOff()
        {
            GatedCueBus gate = Gate("LG-01");
            _svc.SetIntensity("LG-01", 0f);
            gate.Publish(new HitMarkerCue(HitZone.Body, false, 1f));
            Assert.That(_got, Is.Empty);
        }

        [Test]
        public void Gate_Only_TheSwitchedOffEffectIsSilenced()
        {
            GatedCueBus a = Gate("LG-01");
            GatedCueBus b = Gate("LG-02");
            _svc.SetEnabled("LG-01", false);

            a.Publish(new HitMarkerCue(HitZone.Body, false, 1f));
            b.Publish(new HitMarkerCue(HitZone.Body, false, 1f));

            Assert.That(_got.Count, Is.EqualTo(1));
        }

        [Test]
        public void Gate_ReduceFlashes_CapsTheScaledCue()
        {
            var aura = new List<float>();
            _scene.Subscribe((in StreakAuraCue c) => aura.Add(c.Level01));
            GatedCueBus gate = Gate("LG-04");
            _svc.SetReduceFlashes(true);

            gate.Publish(new StreakAuraCue(3, 0.8f, 0.5f, true));

            Assert.That(aura.Count, Is.EqualTo(1));
            Assert.That(aura[0], Is.EqualTo(0.4f).Within(1e-6f));
        }

        [Test]
        public void Gate_ServiceTable_DoesNotAllocateWhenConsulted()
        {
            var cue = new HitMarkerCue(HitZone.Body, false, 0.5f);
            _svc.TryScale(in cue, 0.5f, out _);
            _svc.IsRelease(in cue);
            _svc.IsEnabled("LG-01");
            _svc.Intensity("LG-01");
            GC.Collect();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++)
            {
                _svc.TryScale(in cue, 0.5f, out _);
                _svc.IsRelease(in cue);
                _svc.IsEnabled("LG-01");
                _svc.Intensity("LG-01");
            }

            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.LessThan(2048));
        }
    }
}
