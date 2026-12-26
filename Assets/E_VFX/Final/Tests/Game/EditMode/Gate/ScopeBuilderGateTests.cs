// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// Cómo arma ScopeBuilder la compuerta: sólo con <see cref="IEffectTuning"/> registrado, sólo para instaladores de
    /// efecto, cada uno con su código. Sin ajustes queda todo igual que en Fase 1 (mismo bus, mismo contexto).
    /// Instaladores de prueba que no son assets: corren también en VfxTestRunner.
    /// </summary>
    [Category("Gate")]
    public sealed class ScopeBuilderGateTests
    {
        private ListLog _log;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
        }

        [Test]
        public void WithoutTuning_EffectInstallers_GetTheSceneBusItself()
        {
            var effect = new RecordingInstaller("lg01", 10, "LG-01");

            using (Scope scope = ScopeBuilder.Build(new IInstaller[] { effect }, (IPortSource)null, 1, _log))
            {
                Assert.That(effect.SeenCues, Is.SameAs(scope.Cues), "sin IEffectTuning no hay compuerta");
            }
        }

        [Test]
        public void WithTuning_EachEffectInstaller_GetsAGateWithItsCode()
        {
            var tuning = new MapTuning();
            var a = new RecordingInstaller("lg01", 10, "LG-01");
            var b = new RecordingInstaller("ex01", 20, "EX-01");

            using (Scope scope = ScopeBuilder.Build(new IInstaller[] { a, b }, Ports(tuning), 1, _log))
            {
                var gateA = a.SeenCues as GatedCueBus;
                var gateB = b.SeenCues as GatedCueBus;
                Assert.That(gateA, Is.Not.Null);
                Assert.That(gateB, Is.Not.Null);
                Assert.That(gateA.EffectCode, Is.EqualTo("LG-01"));
                Assert.That(gateB.EffectCode, Is.EqualTo("EX-01"));
                Assert.That(gateA.Inner, Is.SameAs(scope.Cues));
                Assert.That(a.SeenDomain, Is.SameAs(scope.Domain), "el dominio no pasa por la compuerta");
            }
        }

        [Test]
        public void WithTuning_ModelAndServiceInstallers_AreNotGated()
        {
            var model = new RecordingInstaller("modelo", 1, null);
            var blank = new RecordingInstaller("vacio", 2, string.Empty);

            using (Scope scope = ScopeBuilder.Build(new IInstaller[] { model, blank }, Ports(new MapTuning()), 1, _log))
            {
                Assert.That(model.SeenCues, Is.SameAs(scope.Cues));
                Assert.That(blank.SeenCues, Is.SameAs(scope.Cues), "código vacío = no es de efecto");
            }
        }

        [Test]
        public void DisabledEffect_PublishesNothing_OthersStillDo()
        {
            var tuning = new MapTuning();
            tuning.Disabled.Add("LG-01");
            var lg01 = new RecordingInstaller("lg01", 10, "LG-01", publishOnInstall: true);
            var lg03 = new RecordingInstaller("lg03", 11, "LG-03", publishOnInstall: true);
            int received = 0;
            var listener = new RecordingInstaller("oyente", 0, null,
                install: context => context.Own(context.Cues.Subscribe((in HitMarkerCue cue) => received++)));

            using (ScopeBuilder.Build(new IInstaller[] { listener, lg01, lg03 }, Ports(tuning), 1, _log))
            {
                Assert.That(received, Is.EqualTo(1), "sólo publicó LG-03");
            }
        }

        [Test]
        public void ScalersAndObserver_AreTakenFromTheScope()
        {
            var tuning = new MapTuning { Level = 0.5f };
            var scalers = new CueScalerTable()
                .Scale<HitMarkerCue>((in HitMarkerCue cue, float k) => new HitMarkerCue(cue.Zone, cue.Lethal, cue.Strength01 * k));
            var observer = new CountingObserver();
            float strength = -1f;
            var listener = new RecordingInstaller("oyente", 0, null,
                install: context => context.Own(context.Cues.Subscribe((in HitMarkerCue cue) => strength = cue.Strength01)));
            var lg01 = new RecordingInstaller("lg01", 10, "LG-01", publishOnInstall: true);
            var ports = new FakePorts(registry =>
            {
                registry.Register<IEffectTuning>(tuning);
                registry.Register<ICueScalers>(scalers);
                registry.Register<ICueGateObserver>(observer);
            });

            using (ScopeBuilder.Build(new IInstaller[] { listener, lg01 }, ports, 1, _log))
            {
                Assert.That(strength, Is.EqualTo(0.5f).Within(1e-6f));
                Assert.That(observer.Passed, Is.EqualTo(1));
            }
        }

        [Test]
        public void GatedContext_DelegatesEverythingElse()
        {
            IInstallContext seen = null;
            var effect = new RecordingInstaller("lg01", 10, "LG-01", install: context => seen = context);

            using (Scope scope = ScopeBuilder.Build(new IInstaller[] { effect }, Ports(new MapTuning()), 7, _log))
            {
                Assert.That(seen.Domain, Is.SameAs(scope.Domain));
                Assert.That(seen.Clock, Is.SameAs(scope.Clock));
                Assert.That(seen.Scheduler, Is.SameAs(scope.Scheduler));
                Assert.That(seen.Random, Is.SameAs(scope.Random));
                Assert.That(seen.Log, Is.SameAs(scope.Log));
                Assert.That(seen.Port<IEffectTuning>(), Is.Not.Null);
                Assert.That(seen.TryMarkInstalled("x"), Is.True);
                Assert.That(seen.TryMarkInstalled("x"), Is.False);
            }
        }

        private static FakePorts Ports(IEffectTuning tuning)
        {
            return new FakePorts(registry => registry.Register<IEffectTuning>(tuning));
        }

        // ================================================================ dobles

        private sealed class RecordingInstaller : IEffectInstaller
        {
            private readonly bool _publishOnInstall;
            private readonly Action<IInstallContext> _install;

            public RecordingInstaller(string key, int order, string effectCode, bool publishOnInstall = false,
                Action<IInstallContext> install = null)
            {
                Key = key;
                Order = order;
                EffectCode = effectCode;
                _publishOnInstall = publishOnInstall;
                _install = install;
            }

            public string Key { get; }

            public int Order { get; }

            public string EffectCode { get; }

            public ICueBus SeenCues { get; private set; }

            public IDomainBus SeenDomain { get; private set; }

            public void Install(IInstallContext context)
            {
                SeenCues = context.Cues;
                SeenDomain = context.Domain;
                _install?.Invoke(context);
                if (_publishOnInstall)
                {
                    context.Cues.Publish(new HitMarkerCue(HitZone.Body, false, 1f));
                }
            }
        }

        private sealed class MapTuning : IEffectTuning
        {
            public readonly HashSet<string> Disabled = new HashSet<string>(StringComparer.Ordinal);
            public float Level = 1f;

            public bool IsEnabled(string effectCode) => !Disabled.Contains(effectCode);

            public float Intensity(string effectCode) => Level;
        }

        private sealed class CountingObserver : ICueGateObserver
        {
            public int Passed;
            public int Blocked;

            public void OnCuePassed(string effectCode, Type cueType) => Passed++;

            public void OnCueBlocked(string effectCode, Type cueType) => Blocked++;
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
    }
}
