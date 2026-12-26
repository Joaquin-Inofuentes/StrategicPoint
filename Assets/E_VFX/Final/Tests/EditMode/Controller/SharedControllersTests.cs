// VFXFinal · WP-15 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Controller;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Controllers compartidos (WindCueController, SoundCueController) y la base ControllerBase, con buses reales
    /// y un espía de cues.
    /// </summary>
    [Category("Controller")]
    public sealed class SharedControllersTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
        }

        // ---------------------------------------------------------------- WindCueController

        [TestCase(5f, 0.5f)]
        [TestCase(10f, 1f)]
        [TestCase(25f, 1f)]
        [TestCase(0f, 0f)]
        [TestCase(-3f, 0f)]
        public void Wind_StrengthIsSaturatedSpeedOverMaxSpeed(float speed, float expectedStrength)
        {
            using var controller = NewWind(10f);
            using var spy = new CueSpy<WindCue>(_cues);

            PublishWind(new Vector3(1f, 0f, 0f), speed, 0.3f);

            Assert.That(spy.Received.Count, Is.EqualTo(1));
            Assert.That(spy.Last.Strength01, Is.EqualTo(expectedStrength).Within(1e-6f));
            Assert.That(spy.Last.Gust01, Is.EqualTo(0.3f).Within(1e-6f));
        }

        [Test]
        public void Wind_DirectionIsNormalized_AndGustIsClamped()
        {
            using var controller = NewWind(10f);
            using var spy = new CueSpy<WindCue>(_cues);

            PublishWind(new Vector3(3f, 0f, 4f), 5f, 1.7f);

            Assert.That(spy.Last.Direction.x, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(spy.Last.Direction.y, Is.EqualTo(0f).Within(1e-5f));
            Assert.That(spy.Last.Direction.z, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(spy.Last.Gust01, Is.EqualTo(1f));
        }

        [Test]
        public void Wind_ChangesBelowOneHundredth_AreNotRepublished()
        {
            using var controller = NewWind(10f);
            using var spy = new CueSpy<WindCue>(_cues);
            var east = new Vector3(1f, 0f, 0f);

            PublishWind(east, 5f, 0.3f);      // fuerza 0,5: se publica
            PublishWind(east, 5.05f, 0.3f);   // 0,505: cambio de 0,005, no se publica
            PublishWind(east, 5.08f, 0.3f);   // 0,508 contra lo último enviado (0,5): no
            Assert.That(spy.Received.Count, Is.EqualTo(1));

            PublishWind(east, 5.2f, 0.3f);    // 0,52: cambio de 0,02, se publica
            Assert.That(spy.Received.Count, Is.EqualTo(2));
            Assert.That(spy.Last.Strength01, Is.EqualTo(0.52f).Within(1e-5f));

            PublishWind(east, 5.2f, 0.32f);   // la ráfaga cambió 0,02: se publica
            Assert.That(spy.Received.Count, Is.EqualTo(3));

            PublishWind(new Vector3(0.9f, 0.1f, 0f), 5.2f, 0.32f);   // cambió la dirección: se publica
            Assert.That(spy.Received.Count, Is.EqualTo(4));

            PublishWind(new Vector3(0.9f, 0.1f, 0f), 5.2f, 0.32f);   // idéntico: no
            Assert.That(spy.Received.Count, Is.EqualTo(4));
        }

        [Test]
        public void Wind_DefaultSettings_UseMaxSpeedOfTen()
        {
            Assert.That(WindCueControllerSettings.CreateDefault().MaxSpeed, Is.EqualTo(10f));
            using var controller = new WindCueController(_domain, _cues, _clock, _log, WindCueControllerSettings.CreateDefault());
            using var spy = new CueSpy<WindCue>(_cues);

            PublishWind(new Vector3(0f, 0f, 1f), 2.5f, 0f);

            Assert.That(spy.Last.Strength01, Is.EqualTo(0.25f).Within(1e-6f));
            Assert.That(_log.Warnings, Is.Empty);
        }

        [Test]
        public void Wind_InvalidMaxSpeed_FallsBackToTen_WithAWarning()
        {
            using var controller = new WindCueController(_domain, _cues, _clock, _log, default(WindCueControllerSettings));
            using var spy = new CueSpy<WindCue>(_cues);

            PublishWind(new Vector3(0f, 0f, 1f), 5f, 0f);

            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
            Assert.That(spy.Last.Strength01, Is.EqualTo(0.5f).Within(1e-6f));
        }

        [Test]
        public void Wind_Dispose_StopsListening_AndIsIdempotent()
        {
            var controller = NewWind(10f);
            using var spy = new CueSpy<WindCue>(_cues);
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(1));

            controller.Dispose();
            controller.Dispose();
            PublishWind(new Vector3(1f, 0f, 0f), 5f, 0f);

            Assert.That(spy.Received, Is.Empty);
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- SoundCueController

        [Test]
        public void Sound_MapsEachFactToItsSound_AtTheFactPosition()
        {
            using var controller = new SoundCueController(_domain, _cues, _clock, _log, SoundCueControllerSettings.CreateDefault());
            using var spy = new CueSpy<SoundCue>(_cues);
            var p1 = new Vector3(1f, 0f, 0f);
            var p2 = new Vector3(2f, 0f, 0f);
            var p3 = new Vector3(3f, 0f, 0f);
            var p4 = new Vector3(4f, 0f, 0f);
            var p5 = new Vector3(5f, 0f, 0f);

            _domain.Publish(new ShellIncoming(0, p1, 1.5f, 4f));
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, p2, Vector3.up, 4f, 1f, SurfaceKind.Dirt));
            _domain.Publish(new GrenadeBounced(7, p3, Vector3.up));
            _domain.Publish(new DestructibleDestroyed(new EntityId(9), SurfaceKind.Concrete, p4, DamageKind.Explosion));
            _domain.Publish(new SignalFlareStarted(2, p5, SignalColor.Red, 6f));

            Assert.That(spy.Received.Count, Is.EqualTo(5));
            AssertSound(spy.Received[0], SoundId.ShellWhistle, p1);
            AssertSound(spy.Received[1], SoundId.ExplosionNear, p2);
            AssertSound(spy.Received[2], SoundId.GrenadeBounce, p3);
            AssertSound(spy.Received[3], SoundId.Collapse, p4);
            AssertSound(spy.Received[4], SoundId.Flare, p5);
            for (int i = 0; i < spy.Received.Count; i++)
            {
                Assert.That(spy.Received[i].Volume01, Is.EqualTo(1f));
                Assert.That(spy.Received[i].Pitch, Is.EqualTo(1f));
            }

            Assert.That(_log.Count, Is.EqualTo(0));
        }

        [Test]
        public void Sound_UsesVolumeAndPitchFromSettings()
        {
            using var controller = new SoundCueController(_domain, _cues, _clock, _log, new SoundCueControllerSettings(0.5f, 1.25f));
            using var spy = new CueSpy<SoundCue>(_cues);

            _domain.Publish(new GrenadeBounced(1, Vector3.zero, Vector3.up));

            Assert.That(spy.Last.Volume01, Is.EqualTo(0.5f));
            Assert.That(spy.Last.Pitch, Is.EqualTo(1.25f));
        }

        [Test]
        public void Sound_UnconfiguredSettings_FallBackToDefaults_WithAWarning()
        {
            using var controller = new SoundCueController(_domain, _cues, _clock, _log, default(SoundCueControllerSettings));
            using var spy = new CueSpy<SoundCue>(_cues);

            _domain.Publish(new SignalFlareStarted(1, Vector3.zero, SignalColor.Green, 3f));

            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
            Assert.That(spy.Last.Volume01, Is.EqualTo(1f));
            Assert.That(spy.Last.Pitch, Is.EqualTo(1f));
        }

        [Test]
        public void Sound_IgnoresFactsOutsideItsTable()
        {
            using var controller = new SoundCueController(_domain, _cues, _clock, _log, SoundCueControllerSettings.CreateDefault());
            using var spy = new CueSpy<SoundCue>(_cues);

            _domain.Publish(new WindChanged(Vector3.forward, 3f, 0.2f));
            _domain.Publish(new FireAreaEnded(1, Vector3.zero));
            _domain.Publish(new CraterRecycled(4));

            Assert.That(spy.Received, Is.Empty);
        }

        [Test]
        public void Sound_Dispose_ReleasesAllItsSubscriptions()
        {
            var controller = new SoundCueController(_domain, _cues, _clock, _log, SoundCueControllerSettings.CreateDefault());
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(5), "un handler por fila de la tabla");

            controller.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- ControllerBase

        [Test]
        public void ControllerBase_RejectsNullDependencies()
        {
            var settings = WindCueControllerSettings.CreateDefault();
            Assert.Throws<ArgumentNullException>(() => new WindCueController(null, _cues, _clock, _log, settings));
            Assert.Throws<ArgumentNullException>(() => new WindCueController(_domain, null, _clock, _log, settings));
            Assert.Throws<ArgumentNullException>(() => new WindCueController(_domain, _cues, null, _log, settings));
            Assert.Throws<ArgumentNullException>(() => new WindCueController(_domain, _cues, _clock, null, settings));
        }

        [Test]
        public void ControllerBase_Dispose_ReleasesSubscriptions_CallsOnDisposeOnce_AndRejectsNewOnes()
        {
            var probe = new ProbeController(_domain, _cues, _clock, _log);
            probe.Listen();
            probe.Listen();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(2));

            probe.Dispose();
            probe.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
            Assert.That(probe.DisposeHookCalls, Is.EqualTo(1));
            Assert.Throws<ObjectDisposedException>(() => probe.Listen());
        }

        // ---------------------------------------------------------------- ayudas

        private WindCueController NewWind(float maxSpeed)
        {
            return new WindCueController(_domain, _cues, _clock, _log, new WindCueControllerSettings(maxSpeed));
        }

        private void PublishWind(Vector3 direction, float speed, float gust01)
        {
            _domain.Publish(new WindChanged(direction, speed, gust01));
        }

        private static void AssertSound(SoundCue cue, SoundId expectedId, Vector3 expectedPosition)
        {
            Assert.That(cue.Id, Is.EqualTo(expectedId));
            Assert.That(cue.Position.x, Is.EqualTo(expectedPosition.x));
            Assert.That(cue.Position.y, Is.EqualTo(expectedPosition.y));
            Assert.That(cue.Position.z, Is.EqualTo(expectedPosition.z));
        }

        /// <summary>Espía de cues: guarda en orden todo lo que llega de un tipo.</summary>
        private sealed class CueSpy<T> : IDisposable where T : struct, ICue
        {
            private readonly ISubscription _subscription;

            public CueSpy(ICueBus bus)
            {
                _subscription = bus.Subscribe<T>(OnCue);
            }

            public List<T> Received { get; } = new List<T>();

            public T Last => Received[Received.Count - 1];

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnCue(in T cue)
            {
                Received.Add(cue);
            }
        }

        /// <summary>Controller mínimo para probar la base.</summary>
        private sealed class ProbeController : ControllerBase
        {
            public ProbeController(IDomainBus domain, ICueBus cues, IClock clock, ILog log)
                : base(domain, cues, clock, log)
            {
            }

            public int DisposeHookCalls { get; private set; }

            public void Listen()
            {
                On((in WindChanged fact) => { });
            }

            protected override void OnDispose()
            {
                DisposeHookCalls++;
            }
        }
    }
}
