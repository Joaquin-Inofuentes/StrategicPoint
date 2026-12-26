// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// TimelineScenario (anexo B, 9): orden de At, LastCueSeconds &lt; LoopSeconds, Tick dispara lo vencido una sola vez,
    /// End/Begin reinicia. Sin Unity: sólo Core y la clase base (corre en VfxTestRunner).
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    public sealed class TimelineScenarioTests
    {
        private const float Loop = 8f;

        [Test]
        public void At_RunsInTimeOrder_TiesInDeclarationOrder()
        {
            var scenario = new RecordingScenario(("b", 2f), ("a", 0.5f), ("c", 2f), ("x", 1f), ("cero", 0f));
            scenario.Begin(NewContext());

            scenario.Tick(10f, 10f);

            Assert.That(scenario.Fired, Is.EqualTo(new[] { "cero", "a", "x", "b", "c" }));
            Assert.That(scenario.CueCount, Is.EqualTo(5));
            Assert.That(scenario.CueSeconds(0), Is.EqualTo(0f));
            Assert.That(scenario.CueSeconds(4), Is.EqualTo(2f));
        }

        [Test]
        public void LastCueSeconds_IsTheLatestAt_AndBelowLoopSeconds()
        {
            var scenario = new RecordingScenario(("a", 1f), ("ultimo", 7.5f), ("b", 3f));
            scenario.Begin(NewContext());

            Assert.That(scenario.LastCueSeconds, Is.EqualTo(7.5f));
            Assert.That(scenario.LastCueSeconds, Is.LessThan(Loop));
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [Test]
        public void LastCueSeconds_AtOrAfterLoopEnd_DoesNotFit()
        {
            var scenario = new RecordingScenario(("tarde", Loop));
            scenario.Begin(NewContext());

            Assert.That(scenario.LastCueSeconds, Is.EqualTo(Loop));
            Assert.That(scenario.FitsInLoop, Is.False);
        }

        [Test]
        public void LastCueSeconds_WithoutActions_IsZero()
        {
            var scenario = new RecordingScenario();
            scenario.Begin(NewContext());

            Assert.That(scenario.LastCueSeconds, Is.EqualTo(0f));
            Assert.That(scenario.CueCount, Is.EqualTo(0));
        }

        [Test]
        public void Tick_FiresDueActionsExactlyOnce()
        {
            var scenario = new RecordingScenario(("a", 0.5f), ("b", 1f), ("c", 1f));
            scenario.Begin(NewContext());

            scenario.Tick(0.4f, 0.4f);
            Assert.That(scenario.Fired, Is.Empty, "nada vence antes de 0,5 s");

            scenario.Tick(0.5f, 0.1f);
            Assert.That(scenario.Fired, Is.EqualTo(new[] { "a" }), "vence justo en su tiempo (segundos <= loopTime)");

            scenario.Tick(0.5f, 0f);
            scenario.Tick(0.9f, 0.4f);
            Assert.That(scenario.Fired, Is.EqualTo(new[] { "a" }), "no se repite");

            scenario.Tick(1.2f, 0.3f);
            scenario.Tick(5f, 3.8f);
            Assert.That(scenario.Fired, Is.EqualTo(new[] { "a", "b", "c" }));
            Assert.That(scenario.FiredCount, Is.EqualTo(3));
        }

        [Test]
        public void Tick_LateFrame_FiresEverythingOverdueInOrder()
        {
            var scenario = new RecordingScenario(("c", 3f), ("a", 1f), ("b", 2f), ("d", 6f));
            scenario.Begin(NewContext());

            scenario.Tick(3.5f, 3.5f);

            Assert.That(scenario.Fired, Is.EqualTo(new[] { "a", "b", "c" }));
        }

        [Test]
        public void Tick_PassesTimesToOnTick()
        {
            var scenario = new RecordingScenario(("a", 1f));
            scenario.Begin(NewContext());

            scenario.Tick(1.25f, 0.25f);

            Assert.That(scenario.LastTickTime, Is.EqualTo(1.25f));
            Assert.That(scenario.LastTickDelta, Is.EqualTo(0.25f));
        }

        [Test]
        public void Tick_BeforeBegin_DoesNothing()
        {
            var scenario = new RecordingScenario(("a", 0f));

            scenario.Tick(1f, 1f);

            Assert.That(scenario.Fired, Is.Empty);
            Assert.That(scenario.BuildCount, Is.EqualTo(0));
            Assert.That(scenario.IsRunning, Is.False);
        }

        [Test]
        public void ActionThatThrows_IsNotRepeated()
        {
            var scenario = new RecordingScenario(("rompe", 1f), ("sigue", 2f)) { ThrowOn = "rompe" };
            scenario.Begin(NewContext());

            Assert.Throws<InvalidOperationException>(() => scenario.Tick(1f, 1f));
            scenario.Tick(2f, 1f);

            Assert.That(scenario.Fired, Is.EqualTo(new[] { "rompe", "sigue" }));
        }

        [Test]
        public void End_DiscardsPending()
        {
            var scenario = new RecordingScenario(("a", 1f), ("b", 5f));
            scenario.Begin(NewContext());
            scenario.Tick(1f, 1f);

            scenario.End();
            scenario.Tick(7f, 6f);

            Assert.That(scenario.Fired, Is.EqualTo(new[] { "a" }));
            Assert.That(scenario.IsRunning, Is.False);
            Assert.That(scenario.EndCount, Is.EqualTo(1));
            scenario.End();
            Assert.That(scenario.EndCount, Is.EqualTo(1), "End es idempotente");
        }

        [Test]
        public void EndThenBegin_RestartsTheTimelineWithTheNewContext()
        {
            var scenario = new RecordingScenario(("a", 1f), ("b", 5f));
            IScenarioContext first = NewContext();
            scenario.Begin(first);
            scenario.Tick(6f, 6f);
            scenario.End();

            IScenarioContext second = NewContext();
            scenario.Begin(second);
            Assert.That(scenario.FiredCount, Is.EqualTo(0));
            scenario.Tick(1f, 1f);

            Assert.That(scenario.BuildCount, Is.EqualTo(2), "Build se vuelve a llamar en cada vuelta");
            Assert.That(scenario.SeenContext, Is.SameAs(second));
            Assert.That(scenario.Fired, Is.EqualTo(new[] { "a", "b", "a" }));
            Assert.That(scenario.CueCount, Is.EqualTo(2), "no se acumulan las acciones de la vuelta anterior");
        }

        [Test]
        public void Begin_WhileRunning_EndsThePreviousLoopFirst()
        {
            var scenario = new RecordingScenario(("a", 1f));
            scenario.Begin(NewContext());

            scenario.Begin(NewContext());

            Assert.That(scenario.EndCount, Is.EqualTo(1));
            Assert.That(scenario.IsRunning, Is.True);
        }

        [Test]
        public void At_OutsideBuild_Throws()
        {
            var scenario = new RecordingScenario(("a", 1f));
            scenario.Begin(NewContext());

            Assert.Throws<InvalidOperationException>(() => scenario.AddLate(2f));
        }

        [Test]
        public void At_NegativeOrNotFinite_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RecordingScenario(("a", -0.1f)).Begin(NewContext()));
            Assert.Throws<ArgumentOutOfRangeException>(() => new RecordingScenario(("a", float.NaN)).Begin(NewContext()));
            Assert.Throws<ArgumentOutOfRangeException>(() => new RecordingScenario(("a", float.PositiveInfinity)).Begin(NewContext()));
        }

        [Test]
        public void Begin_NullContext_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new RecordingScenario().Begin(null));
        }

        [Test]
        public void TriggerInteraction_OnlyWhileRunning()
        {
            var scenario = new RecordingScenario();
            scenario.TriggerInteraction();
            Assert.That(scenario.InteractionCount, Is.EqualTo(0));

            scenario.Begin(NewContext());
            scenario.TriggerInteraction();
            scenario.TriggerInteraction();
            Assert.That(scenario.InteractionCount, Is.EqualTo(2));

            scenario.End();
            scenario.TriggerInteraction();
            Assert.That(scenario.InteractionCount, Is.EqualTo(2));
        }

        [Test]
        public void ScenarioContext_RejectsInvalidLoopSeconds()
        {
            var log = new ListLog();
            var clock = new ManualClock();
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ScenarioContext(new DomainBus(log), clock, new Scheduler(clock, log), new XorShiftRandom(1), null, null, 0f));
        }

        private static IScenarioContext NewContext()
        {
            var log = new ListLog();
            var clock = new ManualClock();
            return new ScenarioContext(new DomainBus(log), clock, new Scheduler(clock, log), new XorShiftRandom(7), null, null, Loop);
        }

        /// <summary>Escenario de prueba: declara las acciones recibidas y anota qué se disparó.</summary>
        private sealed class RecordingScenario : TimelineScenario
        {
            private readonly (string Name, float Seconds)[] _plan;

            public RecordingScenario(params (string Name, float Seconds)[] plan)
            {
                _plan = plan;
            }

            public List<string> Fired { get; } = new List<string>();

            public string ThrowOn { get; set; }

            public int BuildCount { get; private set; }

            public int EndCount { get; private set; }

            public int InteractionCount { get; private set; }

            public float LastTickTime { get; private set; } = -1f;

            public float LastTickDelta { get; private set; } = -1f;

            public IScenarioContext SeenContext { get; private set; }

            public void AddLate(float seconds)
            {
                At(seconds, () => Fired.Add("tarde"));
            }

            protected override void Build()
            {
                BuildCount++;
                SeenContext = Context;
                for (int i = 0; i < _plan.Length; i++)
                {
                    string name = _plan[i].Name;
                    At(_plan[i].Seconds, () =>
                    {
                        Fired.Add(name);
                        if (name == ThrowOn)
                        {
                            throw new InvalidOperationException("falla a propósito");
                        }
                    });
                }
            }

            protected override void OnInteraction()
            {
                InteractionCount++;
            }

            protected override void OnTick(float loopTime, float deltaTime)
            {
                LastTickTime = loopTime;
                LastTickDelta = deltaTime;
            }

            protected override void OnEnd()
            {
                EndCount++;
            }
        }
    }
}
