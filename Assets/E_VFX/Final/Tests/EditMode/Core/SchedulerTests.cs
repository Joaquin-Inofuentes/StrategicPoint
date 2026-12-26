// VFXFinal · WP-10 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Planificador (anexo B, 2.2) y reloj manual. Los tiempos usan potencias de dos o márgenes amplios para que el
    /// redondeo de punto flotante no decida ningún resultado.
    /// </summary>
    [Category("Core")]
    public sealed class SchedulerTests
    {
        private ManualClock _clock;
        private ListLog _log;
        private Scheduler _scheduler;

        [SetUp]
        public void SetUp()
        {
            _clock = new ManualClock();
            _log = new ListLog();
            _scheduler = new Scheduler(_clock, _log);
        }

        [Test]
        public void After_RunsOnceWhenDue_NotBefore()
        {
            int runs = 0;
            IScheduledCall call = _scheduler.After(1f, () => runs++);

            Step(0.5f);
            Assert.That(runs, Is.EqualTo(0));
            Assert.That(call.IsPending, Is.True);

            Step(0.5f);   // t = 1: vence justo
            Assert.That(runs, Is.EqualTo(1));
            Assert.That(call.IsPending, Is.False);

            Step(5f);
            Assert.That(runs, Is.EqualTo(1), "After se ejecuta una sola vez");
        }

        [Test]
        public void Tick_RunsDueActionsInDueOrder_TiesInSchedulingOrder()
        {
            var order = new List<string>();
            _scheduler.After(0.75f, () => order.Add("c"));
            _scheduler.After(0.25f, () => order.Add("a"));
            _scheduler.After(0.5f, () => order.Add("b1"));
            _scheduler.After(0.5f, () => order.Add("b2"));

            Step(1f);

            Assert.That(order, Is.EqualTo(new[] { "a", "b1", "b2", "c" }));
        }

        [Test]
        public void Every_FirstRunIsAfterOneInterval_ThenRepeatsWithoutDrift()
        {
            int runs = 0;
            IScheduledCall call = _scheduler.Every(0.25f, () => runs++);

            Step(0.125f);
            Assert.That(runs, Is.EqualTo(0), "la primera ejecución es al cumplirse el primer intervalo");

            for (int i = 0; i < 7; i++)
            {
                Step(0.125f);   // llega a t = 1
            }

            Assert.That(runs, Is.EqualTo(4));
            Assert.That(call.IsPending, Is.True, "Every sigue pendiente hasta que se cancela");
        }

        [Test]
        public void Cancel_PreventsExecution_AndIsIdempotent()
        {
            int runs = 0;
            IScheduledCall call = _scheduler.After(0.5f, () => runs++);

            call.Cancel();
            call.Cancel();
            Step(1f);

            Assert.That(runs, Is.EqualTo(0));
            Assert.That(call.IsPending, Is.False);
            Assert.That(_scheduler.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void Every_CancelledFromItsOwnAction_StopsRepeating()
        {
            int runs = 0;
            IScheduledCall call = null;
            call = _scheduler.Every(0.25f, () =>
            {
                runs++;
                if (runs == 2)
                {
                    call.Cancel();
                }
            });

            for (int i = 0; i < 8; i++)
            {
                Step(0.25f);
            }

            Assert.That(runs, Is.EqualTo(2));
            Assert.That(call.IsPending, Is.False);
            Assert.That(_scheduler.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void CancelAll_CancelsEverythingPending()
        {
            int runs = 0;
            IScheduledCall once = _scheduler.After(0.5f, () => runs++);
            IScheduledCall repeating = _scheduler.Every(0.25f, () => runs++);
            Assert.That(_scheduler.PendingCount, Is.EqualTo(2));

            _scheduler.CancelAll();
            Step(2f);

            Assert.That(runs, Is.EqualTo(0));
            Assert.That(once.IsPending, Is.False);
            Assert.That(repeating.IsPending, Is.False);
            Assert.That(_scheduler.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void CancelAll_FromInsideAnAction_StopsTheRestOfTheTick()
        {
            var order = new List<string>();
            _scheduler.After(0.25f, () =>
            {
                order.Add("a");
                _scheduler.CancelAll();
            });
            _scheduler.After(0.5f, () => order.Add("b"));

            Step(1f);

            Assert.That(order, Is.EqualTo(new[] { "a" }));
        }

        [Test]
        public void ActionCancellingAnotherDueInTheSameTick_PreventsIt()
        {
            var order = new List<string>();
            IScheduledCall second = null;
            _scheduler.After(0.25f, () =>
            {
                order.Add("a");
                second.Cancel();
            });
            second = _scheduler.After(0.5f, () => order.Add("b"));

            Step(1f);

            Assert.That(order, Is.EqualTo(new[] { "a" }));
        }

        [Test]
        public void ActionSchedulingAnother_DoesNotRunItInTheSameTick()
        {
            var order = new List<string>();
            _scheduler.After(0.5f, () =>
            {
                order.Add("A");
                _scheduler.After(0f, () => order.Add("B"));
            });

            Step(0.5f);
            Assert.That(order, Is.EqualTo(new[] { "A" }), "B se agendó durante este Tick: espera al siguiente");

            Step(0.0625f);
            Assert.That(order, Is.EqualTo(new[] { "A", "B" }));
        }

        [Test]
        public void ActionSchedulingAnother_OverdueByMoreThanOneFrame_CatchesUpInTheSameTick()
        {
            var order = new List<string>();
            ScheduleChain(order, "ABCDE", 0, 0.1f);   // A en 0,1; cada uno agenda al siguiente 0,1 después

            Step(1f);   // un cuadro largo: A corre; B (0,2) se agendó en este Tick y vence dentro de él: espera
            Assert.That(order, Is.EqualTo(new[] { "A" }));

            Step(0.25f);   // B viene del Tick anterior; C, D y E vencen antes del cuadro anterior: se ponen al día
            Assert.That(order, Is.EqualTo(new[] { "A", "B", "C", "D", "E" }));
        }

        [Test]
        public void Every_AfterALongFrame_LagsAtMostOneFrame()
        {
            int runs = 0;
            _scheduler.Every(0.1f, () => runs++);

            Step(0.35f);
            Assert.That(runs, Is.EqualTo(1), "la reprogramación vence dentro de este mismo cuadro: espera al siguiente");

            Step(0.01f);   // t = 0,36: corre la de 0,2 y, por estar atrasada más de un cuadro, la de 0,3
            Assert.That(runs, Is.EqualTo(3));
        }

        [Test]
        public void NestedScheduling_UsesTheRunningActionDueTimeAsBase()
        {
            int runs = 0;
            _scheduler.After(1f, () => _scheduler.After(0.5f, () => runs++));

            Step(1.25f);   // la primera acción corre tarde (venció en 1)
            Assert.That(runs, Is.EqualTo(0));

            Step(0.25f);   // t = 1,5: la segunda vence en 1 + 0,5 (tiempo virtual), no en 1,25 + 0,5
            Assert.That(runs, Is.EqualTo(1));
        }

        [Test]
        public void ExceptionInAnAction_IsLoggedAndTheOthersStillRun()
        {
            var order = new List<string>();
            _scheduler.After(0.25f, () => order.Add("a"));
            _scheduler.After(0.5f, () => throw new InvalidOperationException("acción rota"));
            _scheduler.After(0.75f, () => order.Add("c"));

            Assert.DoesNotThrow(() => Step(1f));

            Assert.That(order, Is.EqualTo(new[] { "a", "c" }));
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
            StringAssert.Contains("acción rota", _log.Errors[0]);
        }

        [Test]
        public void After_NegativeDelay_IsTreatedAsZero()
        {
            int runs = 0;
            _scheduler.After(-3f, () => runs++);

            Step(0f);

            Assert.That(runs, Is.EqualTo(1));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => _scheduler.After(1f, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => _scheduler.After(float.NaN, () => { }));
            Assert.Throws<ArgumentOutOfRangeException>(() => _scheduler.After(float.PositiveInfinity, () => { }));
            Assert.Throws<ArgumentOutOfRangeException>(() => _scheduler.Every(0f, () => { }));
            Assert.Throws<ArgumentOutOfRangeException>(() => _scheduler.Every(-1f, () => { }));
            Assert.Throws<ArgumentNullException>(() => new Scheduler(null, _log));
            Assert.Throws<ArgumentNullException>(() => new Scheduler(_clock, null));
        }

        [Test]
        public void Tick_CapsExecutionsPerTick_AndLogsAnError()
        {
            int runs = 0;
            _scheduler.Every(0.0001f, () => runs++);

            Step(2f);   // corre la primera; la reprogramada vence dentro del mismo cuadro: espera
            Assert.That(runs, Is.EqualTo(1));

            Step(0.001f);   // atraso de unas 20000 repeticiones: el tope corta en 10000
            Assert.That(runs, Is.EqualTo(1 + 10000));
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void ManualClock_AdvancesTimeDeltaAndFrame_AndResets()
        {
            var clock = new ManualClock();
            clock.Advance(0.5f);
            clock.Advance(0.25f);

            Assert.That(clock.Time, Is.EqualTo(0.75f));
            Assert.That(clock.DeltaTime, Is.EqualTo(0.25f));
            Assert.That(clock.Frame, Is.EqualTo(2));

            clock.Advance(0f);   // cuadro en pausa
            Assert.That(clock.Frame, Is.EqualTo(3));
            Assert.That(clock.DeltaTime, Is.EqualTo(0f));

            clock.Reset();
            Assert.That(clock.Time, Is.EqualTo(0f));
            Assert.That(clock.DeltaTime, Is.EqualTo(0f));
            Assert.That(clock.Frame, Is.EqualTo(0));

            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(-0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(float.NaN));
        }

        [Test]
        public void ManualClock_LongRun_DoesNotAccumulateRoundingError()
        {
            var clock = new ManualClock();
            for (int i = 0; i < 60 * 600; i++)
            {
                clock.Advance(1f / 60f);   // diez minutos a 60 cuadros por segundo
            }

            Assert.That(clock.Time, Is.EqualTo(600f).Within(0.001f));
        }

        private void Step(float deltaTime)
        {
            _clock.Advance(deltaTime);
            _scheduler.Tick(deltaTime);
        }

        private void ScheduleChain(List<string> order, string names, int index, float spacing)
        {
            _scheduler.After(spacing, () =>
            {
                order.Add(names[index].ToString());
                if (index + 1 < names.Length)
                {
                    ScheduleChain(order, names, index + 1, spacing);
                }
            });
        }
    }
}
