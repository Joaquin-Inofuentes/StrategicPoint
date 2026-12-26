// VFXFinal · WP-10 · contrato v1
using System;
using System.Collections.Generic;
using System.Threading;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Semántica del bus (anexo B, 2.1): cada regla B1 a B8 tiene al menos un test con su número en el nombre.
    /// Se prueban los dos buses (comparten la implementación, pero la API pública es distinta).
    /// </summary>
    [Category("Core")]
    public sealed class BusTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
        }

        // ---------------------------------------------------------------- B1

        [Test]
        public void B1_Publish_DeliversSynchronouslyInSubscriptionOrder()
        {
            var order = new List<string>();
            _domain.Subscribe((in Ping m) => order.Add("A" + m.Value));
            _domain.Subscribe((in Ping m) => order.Add("B" + m.Value));
            _domain.Subscribe((in Ping m) => order.Add("C" + m.Value));

            _domain.Publish(new Ping(1));
            Assert.That(order, Is.EqualTo(new[] { "A1", "B1", "C1" }),
                "todos los handlers deben recibir el mensaje, en orden de suscripción, antes de que Publish vuelva");

            _domain.Publish(new Ping(2));
            Assert.That(order, Is.EqualTo(new[] { "A1", "B1", "C1", "A2", "B2", "C2" }));
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void B1_CueBus_DeliversSynchronouslyInSubscriptionOrder()
        {
            var order = new List<string>();
            _cues.Subscribe((in PingCue c) => order.Add("A" + c.Value));
            _cues.Subscribe((in PingCue c) => order.Add("B" + c.Value));

            _cues.Publish(new PingCue(7));

            Assert.That(order, Is.EqualTo(new[] { "A7", "B7" }));
        }

        [Test]
        public void B1_HandlersOfOtherTypes_DoNotReceiveTheMessage()
        {
            int pings = 0;
            int pongs = 0;
            _domain.Subscribe((in Ping m) => pings++);
            _domain.Subscribe((in Pong m) => pongs++);

            _domain.Publish(new Pong(1));

            Assert.That(pings, Is.EqualTo(0));
            Assert.That(pongs, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- B2

        [Test]
        public void B2_PublishInsideHandler_IsQueuedUntilCurrentDispatchEnds_InPublishOrder()
        {
            var trace = new List<string>();
            _domain.Subscribe((in Ping m) =>
            {
                trace.Add("A:ping" + m.Value);
                if (m.Value == 1)
                {
                    _domain.Publish(new Pong(10));
                    _domain.Publish(new Ping(2));
                    _domain.Publish(new Pong(20));
                    trace.Add("A:publicó");   // Publish volvió sin entregar nada: no hay reentrancia
                }
            });
            _domain.Subscribe((in Ping m) => trace.Add("B:ping" + m.Value));
            _domain.Subscribe((in Pong m) => trace.Add("C:pong" + m.Value));

            _domain.Publish(new Ping(1));

            Assert.That(trace, Is.EqualTo(new[]
            {
                "A:ping1", "A:publicó", "B:ping1",              // primero termina el despacho en curso
                "C:pong10", "A:ping2", "B:ping2", "C:pong20",   // después lo encolado, en orden de publicación
            }));
        }

        [Test]
        public void B2_ChainedPublications_AreDeliveredBreadthFirst()
        {
            var trace = new List<string>();
            _domain.Subscribe((in Ping m) =>
            {
                trace.Add("ping" + m.Value);
                if (m.Value == 1)
                {
                    _domain.Publish(new Pong(1));
                    _domain.Publish(new Pong(2));
                }
            });
            _domain.Subscribe((in Pong m) =>
            {
                trace.Add("pong" + m.Value);
                if (m.Value == 1)
                {
                    _domain.Publish(new Ping(3));   // va detrás de Pong(2), que ya estaba en la cola
                }
            });

            _domain.Publish(new Ping(1));

            Assert.That(trace, Is.EqualTo(new[] { "ping1", "pong1", "pong2", "ping3" }));
        }

        // ---------------------------------------------------------------- B3

        [Test]
        public void B3_ExactlyMaxChainedMessages_AreDeliveredWithoutError()
        {
            int delivered = 0;
            _domain.Subscribe((in Ping m) =>
            {
                delivered++;
                if (m.Value < 256)
                {
                    _domain.Publish(new Ping(m.Value + 1));
                }
            });

            _domain.Publish(new Ping(0));

            Assert.That(delivered, Is.EqualTo(1 + 256), "la publicación raíz más 256 encadenadas");
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void B3_InfiniteLoop_IsCutAfter256ChainedMessages_WithOneError()
        {
            int delivered = 0;
            _domain.Subscribe((in Ping m) =>
            {
                delivered++;
                _domain.Publish(new Ping(m.Value + 1));   // bucle sin fin a propósito
            });

            _domain.Publish(new Ping(0));

            Assert.That(delivered, Is.EqualTo(1 + 256));
            Assert.That(_log.Errors.Count, Is.EqualTo(1), "un solo error por publicación raíz");
            StringAssert.Contains("256", _log.Errors[0]);

            // El tope es por publicación raíz: la siguiente vuelve a tener cupo completo.
            delivered = 0;
            _log.Clear();
            _domain.Publish(new Ping(0));
            Assert.That(delivered, Is.EqualTo(1 + 256));
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void B3_FanOutBeyondTheCap_DropsTheRest()
        {
            int pongs = 0;
            _domain.Subscribe((in Ping m) =>
            {
                for (int i = 0; i < 300; i++)
                {
                    _domain.Publish(new Pong(i));
                }
            });
            _domain.Subscribe((in Pong m) => pongs++);

            _domain.Publish(new Ping(1));

            Assert.That(pongs, Is.EqualTo(256));
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
            Assert.That(_domain.PublishedCount, Is.EqualTo(1L + 256L), "los descartados no cuentan como publicados");
        }

        // ---------------------------------------------------------------- B4

        [Test]
        public void B4_HandlerException_IsLoggedAndOtherHandlersStillReceive()
        {
            var received = new List<string>();
            _domain.Subscribe((in Ping m) => received.Add("A"));
            _domain.Subscribe((in Ping m) => throw new InvalidOperationException("falla a propósito"));
            _domain.Subscribe((in Ping m) => received.Add("C"));

            Assert.DoesNotThrow(() => _domain.Publish(new Ping(1)));

            Assert.That(received, Is.EqualTo(new[] { "A", "C" }));
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
            StringAssert.Contains("falla a propósito", _log.Errors[0]);

            _domain.Publish(new Ping(2));   // el bus sigue funcionando
            Assert.That(received, Is.EqualTo(new[] { "A", "C", "A", "C" }));
        }

        [Test]
        public void B4_ExceptionWhileDrainingTheQueue_DoesNotDropTheRestOfTheQueue()
        {
            var received = new List<int>();
            _domain.Subscribe((in Ping m) =>
            {
                _domain.Publish(new Pong(1));
                _domain.Publish(new Pong(2));
                _domain.Publish(new Pong(3));
            });
            _domain.Subscribe((in Pong m) =>
            {
                if (m.Value == 2)
                {
                    throw new InvalidOperationException("pong 2 falla");
                }

                received.Add(m.Value);
            });

            _domain.Publish(new Ping(0));

            Assert.That(received, Is.EqualTo(new[] { 1, 3 }));
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void B4_CueBus_HandlerException_IsLogged()
        {
            int received = 0;
            _cues.Subscribe((in PingCue c) => throw new InvalidOperationException("cue falla"));
            _cues.Subscribe((in PingCue c) => received++);

            _cues.Publish(new PingCue(1));

            Assert.That(received, Is.EqualTo(1));
            Assert.That(_log.HasError("cue falla"), Is.True);
        }

        // ---------------------------------------------------------------- B5

        [Test]
        public void B5_SubscribeDuringDispatch_TakesEffectFromNextMessage()
        {
            var received = new List<string>();
            ISubscription late = null;
            _domain.Subscribe((in Ping m) =>
            {
                received.Add("A" + m.Value);
                if (late == null)
                {
                    late = _domain.Subscribe((in Ping n) => received.Add("L" + n.Value));
                }
            });

            _domain.Publish(new Ping(1));
            Assert.That(received, Is.EqualTo(new[] { "A1" }), "el que se suscribe durante el despacho no recibe ese mensaje");

            _domain.Publish(new Ping(2));
            Assert.That(received, Is.EqualTo(new[] { "A1", "A2", "L2" }));
        }

        [Test]
        public void B5_UnsubscribeDuringDispatch_TakesEffectFromNextMessage()
        {
            var received = new List<string>();
            ISubscription second = null;
            _domain.Subscribe((in Ping m) =>
            {
                received.Add("A" + m.Value);
                second.Dispose();
            });
            second = _domain.Subscribe((in Ping m) => received.Add("B" + m.Value));

            _domain.Publish(new Ping(1));
            Assert.That(received, Is.EqualTo(new[] { "A1", "B1" }), "la baja rige desde el próximo mensaje");

            _domain.Publish(new Ping(2));
            Assert.That(received, Is.EqualTo(new[] { "A1", "B1", "A2" }));
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(1));
        }

        [Test]
        public void B5_SubscriptionMadeDuringDispatch_ReceivesMessagesQueuedInThatDispatch()
        {
            var received = new List<string>();
            _domain.Subscribe((in Ping m) =>
            {
                if (m.Value == 1)
                {
                    _domain.Subscribe((in Ping n) => received.Add("nuevo" + n.Value));
                    _domain.Publish(new Ping(2));   // es "el próximo mensaje": el nuevo handler ya lo recibe
                }
            });

            _domain.Publish(new Ping(1));

            Assert.That(received, Is.EqualTo(new[] { "nuevo2" }));
        }

        [Test]
        public void B5_HandlerDisposingItself_StillCompletesTheCurrentDispatch()
        {
            var received = new List<string>();
            ISubscription self = null;
            self = _domain.Subscribe((in Ping m) =>
            {
                received.Add("A" + m.Value);
                self.Dispose();
            });
            _domain.Subscribe((in Ping m) => received.Add("B" + m.Value));

            _domain.Publish(new Ping(1));
            _domain.Publish(new Ping(2));

            Assert.That(received, Is.EqualTo(new[] { "A1", "B1", "B2" }));
            Assert.That(_log.Errors, Is.Empty);
        }

        // ---------------------------------------------------------------- B6

        [Test]
        public void B6_Publish_DoesNotAllocateInSteadyState()
        {
            int sum = 0;
            _domain.Subscribe((in Ping m) => sum += m.Value);
            _domain.Subscribe((in Ping m) => sum -= 1);
            IDomainBus bus = _domain;
            var ping = new Ping(2);
            for (int i = 0; i < 200; i++)
            {
                bus.Publish(in ping);   // calentamiento: canal creado y métodos compilados
            }

            AssertNoAllocation(() =>
            {
                for (int i = 0; i < 10000; i++)
                {
                    bus.Publish(in ping);
                }
            }, "Publish con dos handlers");

            Assert.That(sum, Is.EqualTo(10200));
        }

        [Test]
        public void B6_ChainedPublish_DoesNotAllocateInSteadyState()
        {
            int pongs = 0;
            _domain.Subscribe((in Ping m) =>
            {
                for (int k = 0; k < 8; k++)
                {
                    _domain.Publish(new Pong(k));
                }
            });
            _domain.Subscribe((in Pong m) => pongs++);
            IDomainBus bus = _domain;
            var ping = new Ping(1);
            for (int i = 0; i < 200; i++)
            {
                bus.Publish(in ping);   // las colas crecen una vez y quedan
            }

            AssertNoAllocation(() =>
            {
                for (int i = 0; i < 2000; i++)
                {
                    bus.Publish(in ping);
                }
            }, "Publish con mensajes encadenados");

            Assert.That(pongs, Is.EqualTo(8 * 2200));
        }

        [Test]
        public void B6_CueBus_Publish_DoesNotAllocateInSteadyState()
        {
            int received = 0;
            _cues.Subscribe((in PingCue c) => received++);
            ICueBus bus = _cues;
            var cue = new PingCue(3);
            for (int i = 0; i < 200; i++)
            {
                bus.Publish(in cue);
            }

            AssertNoAllocation(() =>
            {
                for (int i = 0; i < 10000; i++)
                {
                    bus.Publish(in cue);
                }
            }, "CueBus.Publish");

            Assert.That(received, Is.EqualTo(10200));
        }

        // ---------------------------------------------------------------- B7

        [Test]
        public void B7_PublishFromAnotherThread_ThrowsInvalidOperationException()
        {
            Exception caught = RunOnWorkerThread(() => _domain.Publish(new Ping(1)));

            Assert.That(caught, Is.InstanceOf<InvalidOperationException>());
            Assert.DoesNotThrow(() => _domain.Publish(new Ping(2)), "desde el hilo dueño sigue funcionando");
        }

        [Test]
        public void B7_SubscribeFromAnotherThread_ThrowsInvalidOperationException()
        {
            Exception caught = RunOnWorkerThread(() => _domain.Subscribe((in Ping m) => { }));

            Assert.That(caught, Is.InstanceOf<InvalidOperationException>());
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        [Test]
        public void B7_CueBus_PublishFromAnotherThread_ThrowsInvalidOperationException()
        {
            Exception caught = RunOnWorkerThread(() => _cues.Publish(new PingCue(1)));

            Assert.That(caught, Is.InstanceOf<InvalidOperationException>());
        }

        // ---------------------------------------------------------------- B8

        [Test]
        public void B8_SubscriptionDispose_IsIdempotent()
        {
            int received = 0;
            ISubscription first = _domain.Subscribe((in Ping m) => received += 1);
            ISubscription second = _domain.Subscribe((in Ping m) => received += 10);
            Assert.That(first.IsActive, Is.True);
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(2));

            first.Dispose();
            first.Dispose();
            first.Dispose();

            Assert.That(first.IsActive, Is.False);
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(1), "las bajas repetidas no descuentan de más");
            _domain.Publish(new Ping(1));
            Assert.That(received, Is.EqualTo(10), "la otra suscripción sigue viva");

            second.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- diagnóstico y composición

        [Test]
        public void Diagnostics_CountDispatchedMessages_AndRaisePublishedInDispatchOrder()
        {
            var types = new List<Type>();
            _domain.Published += t => types.Add(t);
            _domain.Subscribe((in Ping m) => _domain.Publish(new Pong(1)));

            _domain.Publish(new Ping(1));
            _domain.Publish(new Pong(2));   // sin handlers propios: igual se cuenta

            Assert.That(_domain.PublishedCount, Is.EqualTo(3L));
            Assert.That(types, Is.EqualTo(new[] { typeof(Ping), typeof(Pong), typeof(Pong) }));
        }

        [Test]
        public void Diagnostics_ExceptionInPublishedListener_IsLoggedAndDispatchContinues()
        {
            int received = 0;
            _cues.Published += t => throw new InvalidOperationException("visor roto");
            _cues.Subscribe((in PingCue c) => received++);

            _cues.Publish(new PingCue(1));

            Assert.That(received, Is.EqualTo(1));
            Assert.That(_log.HasError("visor roto"), Is.True);
        }

        [Test]
        public void Subscribe_NullHandler_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _domain.Subscribe<Ping>(null));
            Assert.Throws<ArgumentNullException>(() => _cues.Subscribe<PingCue>(null));
        }

        [Test]
        public void Bus_NullLog_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new DomainBus(null));
            Assert.Throws<ArgumentNullException>(() => new CueBus(null));
        }

        [Test]
        public void Buses_GenericConstraintsKeepDomainMessagesAndCuesApart()
        {
            // Publicar un cue en el bus de dominio (o al revés) no compila: lo garantizan estas restricciones.
            AssertConstraint(typeof(IDomainBus), "Publish", typeof(IDomainMessage));
            AssertConstraint(typeof(IDomainBus), "Subscribe", typeof(IDomainMessage));
            AssertConstraint(typeof(ICueBus), "Publish", typeof(ICue));
            AssertConstraint(typeof(ICueBus), "Subscribe", typeof(ICue));
        }

        [Test]
        public void CompositeSubscription_DisposesAllInReverseOrder_AndIsReusable()
        {
            var order = new List<string>();
            var group = new CompositeSubscription();
            group.Add(new RecordingSubscription("1", order));
            group.Add(new RecordingSubscription("2", order));
            group.Add(new RecordingSubscription("3", order));
            Assert.That(group.Count, Is.EqualTo(3));

            group.Dispose();
            Assert.That(order, Is.EqualTo(new[] { "3", "2", "1" }));
            Assert.That(group.Count, Is.EqualTo(0));

            group.Dispose();   // vacío: no hace nada
            Assert.That(order.Count, Is.EqualTo(3));

            group.Add(_domain.Subscribe((in Ping m) => { }));   // se puede reutilizar
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(1));
            group.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        [Test]
        public void CompositeSubscription_OneFailingDispose_StillReleasesTheOthers()
        {
            var order = new List<string>();
            var group = new CompositeSubscription();
            group.Add(new RecordingSubscription("1", order));
            group.Add(new RecordingSubscription("falla", order, throwOnDispose: true));
            group.Add(new RecordingSubscription("3", order));

            Assert.Throws<InvalidOperationException>(() => group.Dispose());

            Assert.That(order, Is.EqualTo(new[] { "3", "falla", "1" }));
            Assert.That(group.Count, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- ayudas

        private static void AssertNoAllocation(TestDelegate action, string what)
        {
#if UNITY_EDITOR
            // En Unity: la restricción oficial del Test Framework (Profiler Recorder "GC.Alloc" del hilo actual).
            Assert.That(action, UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(Is.Not), what);
#else
            // Fuera de Unity (compilación sombra + VfxTestRunner): contador exacto de bytes del hilo actual.
            long before = GC.GetAllocatedBytesForCurrentThread();
            action();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(allocated, Is.EqualTo(0L), what + ": asignó " + allocated + " bytes");
#endif
        }

        private static Exception RunOnWorkerThread(Action action)
        {
            Exception caught = null;
            var worker = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception exception)
                {
                    caught = exception;
                }
            });
            worker.Start();
            Assert.That(worker.Join(10000), Is.True, "el hilo de prueba no terminó");
            return caught;
        }

        private static void AssertConstraint(Type busType, string methodName, Type expected)
        {
            Type[] arguments = busType.GetMethod(methodName).GetGenericArguments();
            Assert.That(arguments.Length, Is.EqualTo(1));
            Assert.That(arguments[0].GetGenericParameterConstraints(), Has.Member(expected),
                busType.Name + "." + methodName + " debe exigir " + expected.Name);
        }

        private readonly struct Ping : IDomainEvent
        {
            public readonly int Value;

            public Ping(int value)
            {
                Value = value;
            }
        }

        private readonly struct Pong : IDomainCommand
        {
            public readonly int Value;

            public Pong(int value)
            {
                Value = value;
            }
        }

        private readonly struct PingCue : ICue
        {
            public readonly int Value;

            public PingCue(int value)
            {
                Value = value;
            }
        }

        private sealed class RecordingSubscription : ISubscription
        {
            private readonly string _name;
            private readonly List<string> _order;
            private readonly bool _throwOnDispose;

            public RecordingSubscription(string name, List<string> order, bool throwOnDispose = false)
            {
                _name = name;
                _order = order;
                _throwOnDispose = throwOnDispose;
            }

            public bool IsActive { get; private set; } = true;

            public void Dispose()
            {
                IsActive = false;
                _order.Add(_name);
                if (_throwOnDispose)
                {
                    throw new InvalidOperationException("baja que falla a propósito");
                }
            }
        }
    }
}
