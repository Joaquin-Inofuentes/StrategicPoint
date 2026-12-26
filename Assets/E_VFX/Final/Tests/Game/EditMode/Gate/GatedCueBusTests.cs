// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// Compuerta por efecto (anexo E SP, 3.6: "efecto apagado = cero cues; intensidad escala lo que corresponde"). Sin
    /// escena ni motor: corren también en VfxTestRunner.
    /// </summary>
    [Category("Gate")]
    public sealed class GatedCueBusTests
    {
        private const string Code = "LG-01";

        private CueBus _scene;
        private FakeTuning _tuning;
        private CueScalerTable _scalers;
        private int _scaleCalls;
        private RecordingObserver _observer;
        private List<float> _strengths;
        private int _resets;
        private int _loops;

        [SetUp]
        public void SetUp()
        {
            _scene = new CueBus(new ListLog());
            _tuning = new FakeTuning();
            _scaleCalls = 0;
            _scalers = new CueScalerTable()
                .Scale<HitMarkerCue>((in HitMarkerCue cue, float intensity) =>
                {
                    _scaleCalls++;
                    return new HitMarkerCue(cue.Zone, cue.Lethal, cue.Strength01 * intensity);
                })
                .Release<SoundLoopCue>((in SoundLoopCue cue) => !cue.On);
            _observer = new RecordingObserver();
            _strengths = new List<float>();
            _resets = 0;
            _loops = 0;
            _scene.Subscribe((in HitMarkerCue cue) => _strengths.Add(cue.Strength01));
            _scene.Subscribe((in ResetCue cue) => _resets++);
            _scene.Subscribe((in SoundLoopCue cue) => _loops++);
        }

        private GatedCueBus Gate(bool withScalers = true, bool withObserver = true)
        {
            return new GatedCueBus(_scene, Code, _tuning, withScalers ? _scalers : null, withObserver ? _observer : null);
        }

        private static HitMarkerCue Marker(float strength) => new HitMarkerCue(HitZone.Body, false, strength);

        // ------------------------------------------------------------------ encendido y apagado

        [Test]
        public void Enabled_AtFullIntensity_PassesTheSameCue_WithoutAskingTheScalers()
        {
            GatedCueBus gate = Gate();
            gate.Publish(Marker(0.4f));

            Assert.That(_strengths, Is.EqualTo(new[] { 0.4f }));
            Assert.That(_scaleCalls, Is.EqualTo(0), "con intensidad 1 no se escala");
        }

        [Test]
        public void Disabled_PublishesNothing()
        {
            _tuning.Enabled = false;
            GatedCueBus gate = Gate();
            for (int i = 0; i < 5; i++)
            {
                gate.Publish(Marker(1f));
            }

            Assert.That(_strengths, Is.Empty);
            Assert.That(_observer.Blocked, Is.EqualTo(5));
            Assert.That(_observer.Passed, Is.EqualTo(0));
        }

        [Test]
        public void IntensityZeroOrLess_IsTheSameAsDisabled()
        {
            GatedCueBus gate = Gate();
            _tuning.Intensity = 0f;
            gate.Publish(Marker(1f));
            _tuning.Intensity = -0.5f;
            gate.Publish(Marker(1f));

            Assert.That(_strengths, Is.Empty);
            Assert.That(_scaleCalls, Is.EqualTo(0));
        }

        [Test]
        public void Disabled_StillLetsResetCuePass()
        {
            _tuning.Enabled = false;
            Gate().Publish(new ResetCue());

            Assert.That(_resets, Is.EqualTo(1));
        }

        [Test]
        public void Disabled_StillLetsReleaseCuesPass_SoNothingStaysOn()
        {
            _tuning.Enabled = false;
            GatedCueBus gate = Gate();
            gate.Publish(new SoundLoopCue(SoundId.FireLoop, 7, Vector3.zero, false, 0f));   // cierre: pasa
            gate.Publish(new SoundLoopCue(SoundId.FireLoop, 7, Vector3.zero, true, 1f));    // encendido: no

            Assert.That(_loops, Is.EqualTo(1));
            Assert.That(_observer.Passed, Is.EqualTo(1));
            Assert.That(_observer.Blocked, Is.EqualTo(1));
        }

        [Test]
        public void Disabled_WithoutScalers_OnlyResetPasses()
        {
            _tuning.Enabled = false;
            GatedCueBus gate = Gate(withScalers: false);
            gate.Publish(new SoundLoopCue(SoundId.FireLoop, 7, Vector3.zero, false, 0f));
            gate.Publish(new ResetCue());

            Assert.That(_loops, Is.EqualTo(0));
            Assert.That(_resets, Is.EqualTo(1));
        }

        [Test]
        public void ChangesApplyImmediately_OnTheNextCue()
        {
            GatedCueBus gate = Gate();
            gate.Publish(Marker(1f));
            _tuning.Enabled = false;
            gate.Publish(Marker(1f));
            _tuning.Enabled = true;
            gate.Publish(Marker(1f));

            Assert.That(_strengths.Count, Is.EqualTo(2));
        }

        // ------------------------------------------------------------------ intensidad

        [Test]
        public void Intensity_UsesTheScalerOfThatCueType()
        {
            _tuning.Intensity = 0.5f;
            Gate().Publish(Marker(0.8f));

            Assert.That(_strengths.Count, Is.EqualTo(1));
            Assert.That(_strengths[0], Is.EqualTo(0.4f).Within(1e-6f));
            Assert.That(_scaleCalls, Is.EqualTo(1));
        }

        [Test]
        public void Intensity_AboveOne_IsAllowed()
        {
            _tuning.Intensity = 1.5f;
            Gate().Publish(Marker(0.5f));

            Assert.That(_strengths[0], Is.EqualTo(0.75f).Within(1e-6f));
        }

        [Test]
        public void Intensity_TypeWithoutScaler_PassesUnchanged()
        {
            _tuning.Intensity = 0.5f;
            Gate().Publish(new SoundLoopCue(SoundId.FireLoop, 3, Vector3.one, true, 0.9f));

            Assert.That(_loops, Is.EqualTo(1));
        }

        [Test]
        public void Intensity_WithoutScalersRegistered_PassesUnchanged()
        {
            _tuning.Intensity = 0.5f;
            Gate(withScalers: false).Publish(Marker(0.8f));

            Assert.That(_strengths, Is.EqualTo(new[] { 0.8f }));
        }

        [Test]
        public void Intensity_NaN_IsTreatedAsOne()
        {
            _tuning.Intensity = float.NaN;
            Gate().Publish(Marker(0.8f));

            Assert.That(_strengths, Is.EqualTo(new[] { 0.8f }));
            Assert.That(_scaleCalls, Is.EqualTo(0));
        }

        // ------------------------------------------------------------------ resto del contrato

        [Test]
        public void Subscribe_GoesStraightToTheSceneBus()
        {
            GatedCueBus gate = Gate();
            int received = 0;
            using (gate.Subscribe((in HitMarkerCue cue) => received++))
            {
                _scene.Publish(Marker(1f));   // publicado por otro (sin compuerta) igual llega
            }

            Assert.That(received, Is.EqualTo(1));
        }

        [Test]
        public void Observer_SeesCodeAndType()
        {
            GatedCueBus gate = Gate();
            gate.Publish(Marker(1f));
            _tuning.Enabled = false;
            gate.Publish(Marker(1f));

            Assert.That(_observer.LastCode, Is.EqualTo(Code));
            Assert.That(_observer.LastType, Is.EqualTo(typeof(HitMarkerCue)));
            Assert.That(_observer.Passed, Is.EqualTo(1));
            Assert.That(_observer.Blocked, Is.EqualTo(1));
        }

        [Test]
        public void Constructor_RequiresBusTuningAndCode()
        {
            Assert.Throws<ArgumentNullException>(() => new GatedCueBus(null, Code, _tuning, null, null));
            Assert.Throws<ArgumentNullException>(() => new GatedCueBus(_scene, Code, null, null, null));
            Assert.Throws<ArgumentException>(() => new GatedCueBus(_scene, string.Empty, _tuning, null, null));
            Assert.That(Gate().EffectCode, Is.EqualTo(Code));
            Assert.That(Gate().Inner, Is.SameAs(_scene));
        }

        [Test]
        public void Publish_DoesNotAllocateInSteadyState()
        {
            GatedCueBus gate = Gate(withObserver: false);
            var cue = Marker(0.5f);
            _strengths.Capacity = 64;
            _tuning.Intensity = 0.5f;
            for (int i = 0; i < 200; i++)
            {
                gate.Publish(in cue);   // calentamiento
            }

            _strengths.Clear();
            AssertNoAllocation(() =>
            {
                for (int i = 0; i < 2000; i++)
                {
                    gate.Publish(in cue);
                    _strengths.Clear();
                }
            }, "GatedCueBus.Publish con escalador");
        }

        // ------------------------------------------------------------------ ayudas

        /// <summary>Dentro de Unity, la restricción del Test Framework; afuera (VfxTestRunner), el contador del CLR.</summary>
        private static void AssertNoAllocation(TestDelegate action, string what)
        {
            if (InsideUnity())
            {
                AssertNoAllocationUnity(action, what);
                return;
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            action();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(allocated, Is.EqualTo(0L), what + ": asignó " + allocated + " bytes");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void AssertNoAllocationUnity(TestDelegate action, string what)
        {
            Assert.That(action, UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(Is.Not), what);
        }

        private static bool InsideUnity()
        {
            try
            {
                return UnityVersion().Length > 0;
            }
            catch (Exception)
            {
                return false;   // fuera de Unity las llamadas nativas no existen
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityVersion()
        {
            return Application.unityVersion ?? string.Empty;
        }

        private sealed class FakeTuning : IEffectTuning
        {
            public bool Enabled = true;
            public float Intensity = 1f;

            public bool IsEnabled(string effectCode) => Enabled;

            float IEffectTuning.Intensity(string effectCode) => Intensity;
        }

        private sealed class RecordingObserver : ICueGateObserver
        {
            public int Passed;
            public int Blocked;
            public string LastCode;
            public Type LastType;

            public void OnCuePassed(string effectCode, Type cueType)
            {
                Passed++;
                LastCode = effectCode;
                LastType = cueType;
            }

            public void OnCueBlocked(string effectCode, Type cueType)
            {
                Blocked++;
                LastCode = effectCode;
                LastType = cueType;
            }
        }
    }
}
