// VFXFinal · WP-13A · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// SignalSmokeModel con un DomainBus real, un ManualClock y un Scheduler real. Una prueba por regla de la tabla
    /// del anexo B (sección 5) y por cada necesidad de estación (EX-01, EC-01).
    /// </summary>
    [Category("Model")]
    public sealed class SignalSmokeModelTests
    {
        private const float Step = 0.01f;

        private ListLog _log;
        private DomainBus _bus;
        private ManualClock _clock;
        private Scheduler _scheduler;
        private SignalSmokeModel _model;
        private Spy<SignalFlareStarted> _started;
        private Spy<SignalFlareEnded> _ended;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _bus = new DomainBus(_log);
            _clock = new ManualClock();
            _scheduler = new Scheduler(_clock, _log);
            Build(SignalSmokeSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _started.Dispose();
            _ended.Dispose();
            _model.Dispose();
            Assert.That(_log.Errors.Count, Is.EqualTo(0), "el bus o el planificador registraron errores: " + string.Join(" | ", _log.Errors));
        }

        // ---------------------------------------------------------------- inicio y fin

        [Test]
        public void Request_StartsAFlare_WithPositionColorAndDuration()
        {
            var position = new Vector3(2f, 0f, 5f);

            _bus.Publish(new SignalFlareRequested(position, SignalColor.Violet, 6f));

            Assert.That(_started.Received.Count, Is.EqualTo(1));
            SignalFlareStarted fact = _started.Last;
            Assert.That(fact.FlareId, Is.EqualTo(1));
            Assert.That(fact.Position, Is.EqualTo(position));
            Assert.That(fact.Color, Is.EqualTo(SignalColor.Violet));
            Assert.That(fact.DurationSeconds, Is.EqualTo(6f));
            Assert.That(_model.ActiveCount, Is.EqualTo(1));
        }

        [TestCase(SignalColor.Red)]
        [TestCase(SignalColor.Green)]
        [TestCase(SignalColor.Yellow)]
        [TestCase(SignalColor.Violet)]
        public void Request_KeepsEveryColor(SignalColor color)
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, color, 5f));

            Assert.That(_started.Last.Color, Is.EqualTo(color));
        }

        [Test]
        public void Flare_EndsAfterItsDuration_NotBefore()
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 6f));

            Advance(5.9f);
            Assert.That(_ended.Received.Count, Is.EqualTo(0));
            Assert.That(_model.ActiveCount, Is.EqualTo(1));

            Advance(0.2f);
            Assert.That(_ended.Received.Count, Is.EqualTo(1));
            Assert.That(_ended.Last.FlareId, Is.EqualTo(1));
            Assert.That(_model.ActiveCount, Is.EqualTo(0));
        }

        [Test]
        public void Flare_EndsExactlyOnce()
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 2f));

            Advance(30f);

            Assert.That(_ended.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Flare_IdsAreSequential_AndNeverReused()
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 1f));
            Advance(2f);
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 1f));
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Green, 1f));

            Assert.That(_started.Received[0].FlareId, Is.EqualTo(1));
            Assert.That(_started.Received[1].FlareId, Is.EqualTo(2));
            Assert.That(_started.Received[2].FlareId, Is.EqualTo(3));
        }

        // ---------------------------------------------------------------- duración por pedido

        [Test]
        public void Duration_EachRequestHasItsOwn()
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 6f));
            _bus.Publish(new SignalFlareRequested(Vector3.right, SignalColor.Green, 5f));
            _bus.Publish(new SignalFlareRequested(Vector3.left, SignalColor.Yellow, 3f));

            Advance(3.1f);
            Assert.That(EndedIds(), Is.EqualTo(new[] { 3 }));
            Advance(2f);
            Assert.That(EndedIds(), Is.EqualTo(new[] { 3, 2 }));
            Advance(1f);
            Assert.That(EndedIds(), Is.EqualTo(new[] { 3, 2, 1 }));
        }

        [TestCase(0f)]
        [TestCase(-3f)]
        [TestCase(float.NaN)]
        public void Duration_ZeroOrInvalid_UsesTheDefaultDuration(float requested)
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, requested));

            Assert.That(_started.Last.DurationSeconds, Is.EqualTo(SignalSmokeSettings.DefaultDurationSeconds));
            Advance(SignalSmokeSettings.DefaultDurationSeconds - 0.5f);
            Assert.That(_ended.Received.Count, Is.EqualTo(0));
            Advance(1f);
            Assert.That(_ended.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Duration_LongerThanTheMaximum_IsCapped()
        {
            SignalSmokeSettings settings = SignalSmokeSettings.CreateDefault();
            settings.MaxDuration = 10f;
            Rebuild(settings);

            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 999f));

            Assert.That(_started.Last.DurationSeconds, Is.EqualTo(10f));
            Advance(10.1f);
            Assert.That(_ended.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Duration_TheDefaultDurationIsConfigurable()
        {
            SignalSmokeSettings settings = SignalSmokeSettings.CreateDefault();
            settings.DefaultDuration = 3f;
            Rebuild(settings);

            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 0f));

            Assert.That(_started.Last.DurationSeconds, Is.EqualTo(3f));
        }

        // ---------------------------------------------------------------- tope de bengalas simultáneas

        [Test]
        public void Cap_TheFifthFlare_EndsTheOldestOne_SoThereAreNeverMoreThanFour()
        {
            var order = new List<string>();
            using (_bus.Subscribe<SignalFlareStarted>((in SignalFlareStarted f) => order.Add("Started" + f.FlareId)))
            using (_bus.Subscribe<SignalFlareEnded>((in SignalFlareEnded f) => order.Add("Ended" + f.FlareId)))
            {
                for (int i = 0; i < 4; i++)
                {
                    _bus.Publish(new SignalFlareRequested(new Vector3(i, 0f, 0f), SignalColor.Red, 30f));
                }

                Assert.That(_model.ActiveCount, Is.EqualTo(4));
                order.Clear();

                _bus.Publish(new SignalFlareRequested(new Vector3(9f, 0f, 0f), SignalColor.Green, 30f));
            }

            Assert.That(order, Is.EqualTo(new[] { "Ended1", "Started5" }));
            Assert.That(_model.ActiveCount, Is.EqualTo(4));
        }

        [Test]
        public void Cap_ARecycledFlareDoesNotEndAgainWhenItsOwnTimeComes()
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 5f));   // id 1, termina a los 5 s
            for (int i = 0; i < 4; i++)
            {
                _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Green, 60f));
            }

            Assert.That(EndedIds(), Is.EqualTo(new[] { 1 }), "la 5.a pidió lugar y apagó la 1");
            Advance(6f);

            Assert.That(EndedIds(), Is.EqualTo(new[] { 1 }), "la 1 no vuelve a terminar");
        }

        [Test]
        public void Cap_AFlareThatExpiredFreesItsSlot_SoNothingIsRecycled()
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 1f));
            for (int i = 0; i < 3; i++)
            {
                _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Green, 60f));
            }

            Advance(1.1f);
            Assert.That(_model.ActiveCount, Is.EqualTo(3));
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Yellow, 60f));

            Assert.That(_model.ActiveCount, Is.EqualTo(4));
            Assert.That(EndedIds(), Is.EqualTo(new[] { 1 }), "sólo terminó la que se venció");
        }

        [Test]
        public void Cap_IsConfigurable()
        {
            SignalSmokeSettings settings = SignalSmokeSettings.CreateDefault();
            settings.MaxSimultaneous = 2;
            Rebuild(settings);

            for (int i = 0; i < 5; i++)
            {
                _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 60f));
            }

            Assert.That(_model.ActiveCount, Is.EqualTo(2));
            Assert.That(_started.Received.Count, Is.EqualTo(5));
            Assert.That(_ended.Received.Count, Is.EqualTo(3));
        }

        [Test]
        public void Cap_NeverMoreThanFourSimultaneous_AndEveryFlareEndsOnce_UnderRandomRequests()
        {
            var random = new XorShiftRandom(9001);
            var live = new HashSet<int>();
            int maxLive = 0;
            using (_bus.Subscribe<SignalFlareStarted>((in SignalFlareStarted f) =>
            {
                Assert.That(live.Add(f.FlareId), Is.True, "id repetido " + f.FlareId);
                maxLive = Mathf.Max(maxLive, live.Count);
            }))
            using (_bus.Subscribe<SignalFlareEnded>((in SignalFlareEnded f) =>
                Assert.That(live.Remove(f.FlareId), Is.True, "terminó una bengala que no estaba viva: " + f.FlareId)))
            {
                for (int i = 0; i < 200; i++)
                {
                    _bus.Publish(new SignalFlareRequested(
                        new Vector3(random.Range(-5f, 5f), 0f, random.Range(-5f, 5f)),
                        (SignalColor)random.Range(0, 4),
                        random.Range(0.5f, 12f)));
                    Advance(random.Range(0f, 1.5f));
                    Assert.That(live.Count, Is.EqualTo(_model.ActiveCount));
                }

                Advance(30f);
            }

            Assert.That(maxLive, Is.LessThanOrEqualTo(SignalSmokeSettings.DefaultMaxSimultaneous));
            Assert.That(live.Count, Is.EqualTo(0));
            Assert.That(_started.Received.Count, Is.EqualTo(200));
            Assert.That(_ended.Received.Count, Is.EqualTo(200), "cada bengala termina exactamente una vez");
        }

        // ---------------------------------------------------------------- ajustes

        [Test]
        public void Settings_ZeroFields_FallBackToDefaults()
        {
            using var model = new SignalSmokeModel(new DomainBus(_log), _scheduler, default(SignalSmokeSettings));

            Assert.That(model.Settings.MaxSimultaneous, Is.EqualTo(4));
            Assert.That(model.Settings.DefaultDuration, Is.EqualTo(SignalSmokeSettings.DefaultDurationSeconds));
            Assert.That(model.Settings.MaxDuration, Is.EqualTo(SignalSmokeSettings.DefaultMaxDurationSeconds));
        }

        [Test]
        public void Settings_DefaultDurationNeverExceedsTheMaximum()
        {
            SignalSmokeSettings settings = SignalSmokeSettings.CreateDefault();
            settings.DefaultDuration = 20f;
            settings.MaxDuration = 5f;

            using var model = new SignalSmokeModel(new DomainBus(_log), _scheduler, settings);

            Assert.That(model.Settings.DefaultDuration, Is.EqualTo(5f));
        }

        // ---------------------------------------------------------------- estaciones

        [Test]
        public void Station_Ex01_RedFlareSixSeconds_ThenGreenFlareFiveSeconds()
        {
            // EX-01: 0,5 bengala roja en A (6 s); 3,0 bengala verde en B (5 s); loop de 10 s.
            var pointA = new Vector3(-2f, 0f, 0f);
            var pointB = new Vector3(2f, 0f, 0f);
            Advance(0.5f);
            _bus.Publish(new SignalFlareRequested(pointA, SignalColor.Red, 6f));
            Advance(2.5f);
            _bus.Publish(new SignalFlareRequested(pointB, SignalColor.Green, 5f));

            Assert.That(_model.ActiveCount, Is.EqualTo(2), "las dos se ven a la vez entre 3 y 6,5 s");
            Advance(3.6f);   // 6,6 s: terminó la roja (6,5)
            Assert.That(EndedIds(), Is.EqualTo(new[] { 1 }));
            Advance(1.5f);   // 8,1 s: terminó la verde (8,0)
            Assert.That(EndedIds(), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(_started.Received[0].Position, Is.EqualTo(pointA));
            Assert.That(_started.Received[1].Position, Is.EqualTo(pointB));
            Assert.That(_model.ActiveCount, Is.EqualTo(0), "a los 8 s no queda nada, antes del reinicio a los 10");
        }

        [Test]
        public void Station_Ec01_TheBombardmentFlareRequestStartsASmokeBeforeTheShells()
        {
            // EC-01: la bengala del pedido de bombardeo (0,5 s) empieza antes de los silbidos (1,5 s).
            Advance(0.5f);
            _bus.Publish(new SignalFlareRequested(new Vector3(0f, 0f, 3f), SignalColor.Red, 13f));

            Assert.That(_started.Received.Count, Is.EqualTo(1));
            Advance(12.4f);
            Assert.That(_ended.Received.Count, Is.EqualTo(0), "la bengala dura casi todo el loop de 14 s");
            Advance(1f);
            Assert.That(_ended.Received.Count, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- ciclo de vida del modelo

        [Test]
        public void Dispose_CancelsEveryPendingEnd_AndReleasesTheSubscription()
        {
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 5f));
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Green, 8f));
            int withModel = _bus.SubscriptionCount;

            _model.Dispose();
            Advance(30f);
            _bus.Publish(new SignalFlareRequested(Vector3.zero, SignalColor.Red, 5f));

            Assert.That(withModel - _bus.SubscriptionCount, Is.EqualTo(1));
            Assert.That(_ended.Received.Count, Is.EqualTo(0));
            Assert.That(_started.Received.Count, Is.EqualTo(2));
            Assert.That(_scheduler.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_IsIdempotent()
        {
            _model.Dispose();
            Assert.DoesNotThrow(() => _model.Dispose());
        }

        [Test]
        public void Constructor_RejectsNullDependencies()
        {
            Assert.Throws<ArgumentNullException>(() => new SignalSmokeModel(null, _scheduler, SignalSmokeSettings.CreateDefault()));
            Assert.Throws<ArgumentNullException>(() => new SignalSmokeModel(_bus, null, SignalSmokeSettings.CreateDefault()));
        }

        // ---------------------------------------------------------------- ayudas

        private void Build(SignalSmokeSettings settings)
        {
            _model = new SignalSmokeModel(_bus, _scheduler, settings);
            _started = new Spy<SignalFlareStarted>(_bus);
            _ended = new Spy<SignalFlareEnded>(_bus);
        }

        private void Rebuild(SignalSmokeSettings settings)
        {
            _started.Dispose();
            _ended.Dispose();
            _model.Dispose();
            Build(settings);
        }

        private int[] EndedIds()
        {
            var ids = new int[_ended.Received.Count];
            for (int i = 0; i < ids.Length; i++)
            {
                ids[i] = _ended.Received[i].FlareId;
            }

            return ids;
        }

        /// <summary>Avanza el reloj en pasos de 10 ms, como cuadros reales, y ejecuta el planificador.</summary>
        private void Advance(float seconds)
        {
            int steps = Mathf.RoundToInt(seconds / Step);
            for (int i = 0; i < steps; i++)
            {
                _clock.Advance(Step);
                _scheduler.Tick(Step);
            }
        }

        /// <summary>Espía de hechos de un tipo.</summary>
        private sealed class Spy<T> : IDisposable where T : struct, IDomainMessage
        {
            public readonly List<T> Received = new List<T>();
            private readonly ISubscription _subscription;

            public Spy(IDomainBus bus)
            {
                _subscription = bus.Subscribe<T>(OnMessage);
            }

            public T Last => Received[Received.Count - 1];

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnMessage(in T message)
            {
                Received.Add(message);
            }
        }
    }
}
