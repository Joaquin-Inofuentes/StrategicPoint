// VFXFinal · WP-15 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain.Ports;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// ScopeBuilder y Scope con instaladores de prueba que no son assets (<see cref="IInstaller"/>): orden por Order y
    /// Key, duplicados, puertos, Own/Dispose en orden inverso, idempotencia y Tick. No tocan el motor: corren también
    /// en VfxTestRunner. Los instaladores-asset reales se prueban en PlayMode (CompositionRootTests).
    /// </summary>
    [Category("Composition")]
    public sealed class ScopeBuilderTests
    {
        private ListLog _log;
        private List<string> _journal;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _journal = new List<string>();
        }

        private FakeInstaller Installer(string key, int order, Action<IInstallContext> install = null)
        {
            return new FakeInstaller(key, order, _journal, install);
        }

        private Scope Build(params IInstaller[] installers)
        {
            return ScopeBuilder.Build(installers, (IPortSource)null, 42, _log);
        }

        // ---------------------------------------------------------------- orden

        [Test]
        public void Build_RunsInstallersByOrder_ThenByKey()
        {
            using Scope scope = Build(
                Installer("Zeta", 100),
                Installer("Wind", 10),
                Installer("Alfa", 100),
                Installer("Combustion", 10),
                Installer("Vitals", 0));

            Assert.That(_journal, Is.EqualTo(new[] { "Vitals", "Combustion", "Wind", "Alfa", "Zeta" }));
            Assert.That(scope.InstalledKeys, Is.EqualTo(new[] { "Vitals", "Combustion", "Wind", "Alfa", "Zeta" }));
        }

        [Test]
        public void Build_KeyOrderIsOrdinal()
        {
            using Scope scope = Build(Installer("b", 1), Installer("B", 1), Installer("a", 1));

            Assert.That(_journal, Is.EqualTo(new[] { "B", "a", "b" }));
        }

        // ---------------------------------------------------------------- duplicados

        [Test]
        public void Build_SameInstallerTwice_RunsOnce_Silently()
        {
            FakeInstaller wind = Installer("Wind", 10);

            using Scope scope = Build(wind, wind);

            Assert.That(_journal, Is.EqualTo(new[] { "Wind" }));
            Assert.That(_log.Warnings, Is.Empty);
        }

        [Test]
        public void Build_TwoInstallersWithTheSameKey_FirstInTheListWins_AndWarns()
        {
            FakeInstaller first = Installer("Wind", 50);
            FakeInstaller second = Installer("Wind", 5);

            using Scope scope = Build(first, second);

            Assert.That(first.Runs, Is.EqualTo(1));
            Assert.That(second.Runs, Is.EqualTo(0));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
            StringAssert.Contains("Wind", _log.Warnings[0]);
        }

        [Test]
        public void Build_NullInstaller_IsSkippedWithAWarning()
        {
            using Scope scope = Build(Installer("A", 1), null, Installer("B", 2));

            Assert.That(_journal, Is.EqualTo(new[] { "A", "B" }));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Build_EmptyKey_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => Build(Installer(string.Empty, 1)));
        }

        [Test]
        public void TryMarkInstalled_IsIdempotent_AcrossInstallers()
        {
            // Dos instaladores distintos que instalan lo mismo (p. ej. un modelo compartido): sólo el primero lo crea.
            int created = 0;
            Action<IInstallContext> installWind = context =>
            {
                if (context.TryMarkInstalled("WindModel"))
                {
                    created++;
                }
            };

            using Scope scope = Build(Installer("A", 1, installWind), Installer("B", 2, installWind));

            Assert.That(created, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- puertos

        [Test]
        public void Port_Missing_BuildThrows_NamesThePort_AndDisposesWhatWasBuilt()
        {
            var early = new Disposable("temprano", _journal);
            FakeInstaller owner = Installer("A", 1, context => context.Own(early));
            FakeInstaller needsPort = Installer("B", 2, context => context.Port<ISurfaceProbe>());

            var exception = Assert.Throws<InvalidOperationException>(() => Build(owner, needsPort));

            StringAssert.Contains("ISurfaceProbe", exception.Message);
            StringAssert.Contains("'B'", exception.Message);
            Assert.That(exception.InnerException, Is.InstanceOf<InvalidOperationException>());
            Assert.That(early.Disposed, Is.True, "lo ya armado se libera");
        }

        [Test]
        public void Port_Present_IsResolved_ByItsExactType()
        {
            var ground = new FlatGround();
            var ports = new FakePorts(registry => registry.Register<ISurfaceProbe>(ground));
            ISurfaceProbe found = null;

            using Scope scope = ScopeBuilder.Build(new IInstaller[] { Installer("A", 1, context => found = context.Port<ISurfaceProbe>()) }, ports, 1, _log);

            Assert.That(found, Is.SameAs(ground));
            Assert.That(scope.Port<ISurfaceProbe>(), Is.SameAs(ground));
            Assert.That(scope.TryPort(out ISpatialQuery spatial), Is.False);
            Assert.That(spatial, Is.Null);
            Assert.Throws<InvalidOperationException>(() => scope.Port<ISpatialQuery>());
        }

        [Test]
        public void PortRegistry_SameTypeTwice_Throws()
        {
            var ports = new FakePorts(registry =>
            {
                registry.Register<ISurfaceProbe>(new FlatGround());
                registry.Register<ISurfaceProbe>(new FlatGround());
            });

            var exception = Assert.Throws<InvalidOperationException>(() => ScopeBuilder.Build(new IInstaller[0], ports, 1, _log));

            StringAssert.Contains("ISurfaceProbe", exception.Message);
        }

        // ---------------------------------------------------------------- Own / Dispose

        [Test]
        public void Dispose_ReleasesOwnedInReverseOrder()
        {
            Scope scope = Build(
                Installer("Modelo", 10, context => context.Own(new Disposable("modelo", _journal))),
                Installer("Efecto", 100, context =>
                {
                    context.Own(new Disposable("controller1", _journal));
                    context.Own(new Disposable("controller2", _journal));
                }));
            _journal.Clear();

            scope.Dispose();

            Assert.That(_journal, Is.EqualTo(new[] { "controller2", "controller1", "modelo" }));
            Assert.That(scope.OwnedCount, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_IsIdempotent()
        {
            var item = new Disposable("x", _journal);
            Scope scope = Build(Installer("A", 1, context => context.Own(item)));

            scope.Dispose();
            scope.Dispose();

            Assert.That(item.Count, Is.EqualTo(1));
            Assert.That(scope.IsDisposed, Is.True);
        }

        [Test]
        public void Dispose_AnExceptionIsLogged_AndTheRestAreStillReleased()
        {
            var first = new Disposable("primero", _journal);
            var last = new Disposable("último", _journal);
            Scope scope = Build(Installer("A", 1, context =>
            {
                context.Own(first);
                context.Own(new Throwing());
                context.Own(last);
            }));

            scope.Dispose();

            Assert.That(first.Disposed && last.Disposed, Is.True);
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_ReleasesControllersSubscriptions_AndWarnsAboutLeaks()
        {
            ISubscription leaked = null;
            Scope scope = Build(
                Installer("Bien", 1, context => context.Own(context.Cues.Subscribe<FakeCue>(Ignore))),
                Installer("Mal", 2, context => leaked = context.Cues.Subscribe<FakeCue>(Ignore)));
            Assert.That(scope.CueDiagnostics.SubscriptionCount, Is.EqualTo(2));

            scope.Dispose();

            Assert.That(scope.CueDiagnostics.SubscriptionCount, Is.EqualTo(1));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1), "avisa la suscripción que nadie liberó");
            leaked.Dispose();
        }

        [Test]
        public void Own_AfterDispose_Throws()
        {
            IInstallContext captured = null;
            Scope scope = Build(Installer("A", 1, context => captured = context));
            scope.Dispose();

            Assert.Throws<ObjectDisposedException>(() => captured.Own(new Disposable("tarde", _journal)));
        }

        [Test]
        public void InstallerThatThrows_IsWrapped_AndTheScopeIsReleased()
        {
            var early = new Disposable("temprano", _journal);
            var exception = Assert.Throws<InvalidOperationException>(() => Build(
                Installer("A", 1, context => context.Own(early)),
                Installer("B", 2, context => throw new FormatException("roto"))));

            Assert.That(exception.InnerException, Is.InstanceOf<FormatException>());
            Assert.That(early.Disposed, Is.True);
        }

        // ---------------------------------------------------------------- Tick

        [Test]
        public void Tick_AdvancesClock_ThenScheduler_ThenTickablesInOrder()
        {
            var order = new List<string>();
            var times = new List<float>();
            using Scope scope = Build(Installer("A", 1, context =>
            {
                context.Scheduler.After(0.5f, () =>
                {
                    order.Add("agendado");
                    times.Add(context.Clock.Time);
                });
                context.AddTickable(new Tickable(() =>
                {
                    order.Add("t1");
                    times.Add(context.Clock.Time);
                }));
                context.AddTickable(new Tickable(() => order.Add("t2")));
            }));

            scope.Tick(0.5f);

            Assert.That(order, Is.EqualTo(new[] { "agendado", "t1", "t2" }));
            Assert.That(times, Is.EqualTo(new[] { 0.5f, 0.5f }), "el reloj ya avanzó cuando corren planificador y tickables");
        }

        [Test]
        public void Tick_ATickableThatThrows_IsLogged_AndTheOthersRun()
        {
            int runs = 0;
            using Scope scope = Build(Installer("A", 1, context =>
            {
                context.AddTickable(new Tickable(() => throw new InvalidOperationException("roto")));
                context.AddTickable(new Tickable(() => runs++));
            }));

            scope.Tick(0.1f);

            Assert.That(runs, Is.EqualTo(1));
            Assert.That(_log.Errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void Tick_InvalidDelta_IsTakenAsZero_WithOneWarning()
        {
            using Scope scope = Build();

            scope.Tick(-1f);
            scope.Tick(float.NaN);

            Assert.That(scope.Clock.Time, Is.EqualTo(0f));
            Assert.That(scope.Clock.Frame, Is.EqualTo(2));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Tick_AfterDispose_Throws()
        {
            Scope scope = Build();
            scope.Dispose();

            Assert.Throws<ObjectDisposedException>(() => scope.Tick(0.1f));
        }

        [Test]
        public void Dispose_CancelsScheduledCalls()
        {
            int runs = 0;
            IScheduledCall call = null;
            Scope scope = Build(Installer("A", 1, context => call = context.Scheduler.After(1f, () => runs++)));

            scope.Dispose();

            Assert.That(call.IsPending, Is.False);
        }

        // ---------------------------------------------------------------- servicios

        [Test]
        public void Random_IsDeterministicBySeed()
        {
            using Scope a = ScopeBuilder.Build(new IInstaller[0], (IPortSource)null, 7, _log);
            using Scope b = ScopeBuilder.Build(new IInstaller[0], (IPortSource)null, 7, _log);
            using Scope c = ScopeBuilder.Build(new IInstaller[0], (IPortSource)null, 8, _log);

            Assert.That(a.Random.Value01(), Is.EqualTo(b.Random.Value01()));
            Assert.That(a.Seed, Is.EqualTo(7));
            Assert.That(c.Random.Seed, Is.EqualTo(8));
        }

        [Test]
        public void Context_ExposesTheScopeServices()
        {
            IInstallContext captured = null;
            using Scope scope = Build(Installer("A", 1, context => captured = context));

            Assert.That(captured.Domain, Is.SameAs(scope.Domain));
            Assert.That(captured.Cues, Is.SameAs(scope.Cues));
            Assert.That(captured.Clock, Is.SameAs(scope.Clock));
            Assert.That(captured.Scheduler, Is.SameAs(scope.Scheduler));
            Assert.That(captured.Random, Is.SameAs(scope.Random));
            Assert.That(captured.Log, Is.SameAs(_log));
        }

        [Test]
        public void Build_NullList_GivesAnEmptyScope()
        {
            using Scope scope = ScopeBuilder.Build((IReadOnlyList<IInstaller>)null, (IPortSource)null, 1, _log);

            Assert.That(scope.InstalledKeys, Is.Empty);
            Assert.That(scope.IsDisposed, Is.False);
        }

        private static void Ignore(in FakeCue cue)
        {
        }

        // ================================================================ dobles

        private sealed class FakeInstaller : IInstaller
        {
            private readonly List<string> _journal;
            private readonly Action<IInstallContext> _install;

            public FakeInstaller(string key, int order, List<string> journal, Action<IInstallContext> install)
            {
                Key = key;
                Order = order;
                _journal = journal;
                _install = install;
            }

            public string Key { get; }

            public int Order { get; }

            public int Runs { get; private set; }

            public void Install(IInstallContext context)
            {
                Runs++;
                _journal.Add(Key);
                _install?.Invoke(context);
            }
        }

        private sealed class FakePorts : IPortSource
        {
            private readonly Action<IPortRegistry> _register;

            public FakePorts(Action<IPortRegistry> register)
            {
                _register = register;
            }

            public void Register(IPortRegistry registry)
            {
                _register(registry);
            }
        }

        private sealed class FlatGround : ISurfaceProbe
        {
            public SurfaceKind SurfaceAt(Vector3 point)
            {
                return SurfaceKind.Dirt;
            }

            public float GroundHeightAt(Vector3 point)
            {
                return 0f;
            }
        }

        private sealed class Disposable : IDisposable
        {
            private readonly string _name;
            private readonly List<string> _journal;

            public Disposable(string name, List<string> journal)
            {
                _name = name;
                _journal = journal;
            }

            public int Count { get; private set; }

            public bool Disposed => Count > 0;

            public void Dispose()
            {
                Count++;
                _journal.Add(_name);
            }
        }

        private sealed class Throwing : IDisposable
        {
            public void Dispose()
            {
                throw new InvalidOperationException("Dispose roto a propósito");
            }
        }

        private sealed class Tickable : ITickable
        {
            private readonly Action _action;

            public Tickable(Action action)
            {
                _action = action;
            }

            public void Tick(float deltaTime)
            {
                _action();
            }
        }

        private readonly struct FakeCue : ICue
        {
        }
    }
}
