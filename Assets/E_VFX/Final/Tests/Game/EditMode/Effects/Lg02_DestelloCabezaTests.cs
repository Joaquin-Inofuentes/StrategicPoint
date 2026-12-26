// VFXFinal · WP-20 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// LG-02 Destello de tiro a la cabeza, sin escena (corren también en VfxTestRunner): controller, cadena desde los
    /// comandos del puente (<c>HitZoneResolved</c> antes que <c>DamageObserved</c>, como en StrategicPoint), compuerta
    /// con el <c>SettingsService</c> real y el cálculo del plan del destello (reflejo, cono, cantidades).
    /// </summary>
    [TestFixture]
    [Category("Lg02_DestelloCabeza")]
    public sealed class Lg02_DestelloCabezaTests
    {
        private static readonly EntityId Player = new EntityId(1);
        private static readonly EntityId Enemy = new EntityId(42);
        private static readonly Vector3 HeadPoint = new Vector3(0.2f, 1.72f, 6f);

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<HeadshotBurstCue> _bursts;
        private List<SoundCue> _sounds;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _bursts = new List<HeadshotBurstCue>();
            _sounds = new List<SoundCue>();
            _cues.Subscribe((in HeadshotBurstCue c) => _bursts.Add(c));
            _cues.Subscribe((in SoundCue c) => _sounds.Add(c));
        }

        private Lg02_DestelloCabezaController NewController(Lg02_DestelloCabezaControllerSettings? settings = null)
        {
            return new Lg02_DestelloCabezaController(_domain, _cues, _clock, _log,
                settings ?? Lg02_DestelloCabezaControllerSettings.CreateDefault());
        }

        private void Hit(HitZone zone, bool lethal, Vector3 direction)
        {
            _domain.Publish(new HitConfirmed(Player, Enemy, EntityKind.Enemy, zone, 30f, lethal, HeadPoint, direction, 15f));
        }

        // ---------------------------------------------------------------- controller

        [Test]
        public void HeadHit_PublishesBurstAtTheExactPoint_WithNormalizedDirection_AndSound()
        {
            using var controller = NewController();

            Hit(HitZone.Head, false, new Vector3(0f, 0f, 4f));

            Assert.That(_bursts.Count, Is.EqualTo(1));
            Assert.That(_bursts[0].Point, Is.EqualTo(HeadPoint));
            Assert.That(_bursts[0].Direction, Is.EqualTo(new Vector3(0f, 0f, 1f)));
            Assert.That(_sounds.Count, Is.EqualTo(1));
            Assert.That(_sounds[0].Id, Is.EqualTo(SoundId.Headshot));
        }

        [Test]
        public void BodyHit_DoesNotFlash()
        {
            using var controller = NewController();

            Hit(HitZone.Body, true, Vector3.forward);

            Assert.That(_bursts, Is.Empty, "sólo con Zone = Head");
            Assert.That(_sounds, Is.Empty);
            Assert.That(controller.SkippedCount, Is.EqualTo(1));
        }

        [Test]
        public void NonLethalHeadHit_CanBeExcluded()
        {
            using var controller = NewController(new Lg02_DestelloCabezaControllerSettings(0.9f, 0.03f, false));

            Hit(HitZone.Head, false, Vector3.forward);
            Assert.That(_bursts, Is.Empty);

            Hit(HitZone.Head, true, Vector3.forward);
            Assert.That(_bursts.Count, Is.EqualTo(1));
        }

        [Test]
        public void TwoHeadshotsInTheSameInstant_GiveOneBurst()
        {
            using var controller = NewController();

            Hit(HitZone.Head, false, Vector3.forward);
            Hit(HitZone.Head, true, Vector3.forward);
            Assert.That(_bursts.Count, Is.EqualTo(1));

            _clock.Advance(0.05f);
            Hit(HitZone.Head, true, Vector3.forward);
            Assert.That(_bursts.Count, Is.EqualTo(2));
        }

        [Test]
        public void ZeroDirection_FallsBackToForward()
        {
            Assert.That(Lg02_DestelloCabezaController.SafeDirection(Vector3.zero), Is.EqualTo(new Vector3(0f, 0f, 1f)));
            Assert.That(Lg02_DestelloCabezaController.SafeDirection(new Vector3(float.NaN, 0f, 0f)), Is.EqualTo(new Vector3(0f, 0f, 1f)));
        }

        [Test]
        public void UnsetSettings_UseDefaults_AndWarn()
        {
            using var controller = new Lg02_DestelloCabezaController(_domain, _cues, _clock, _log, default);

            Assert.That(controller.Settings.IncludeNonLethal, Is.True);
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- cadena del juego y compuerta

        [Test]
        public void GameChain_HeadshotEventThenDamage_ReachesTheBurst()
        {
            using Scope scope = GameScope(null, out List<HeadshotBurstCue> bursts, out _);

            PublishHeadshot(scope);

            Assert.That(bursts.Count, Is.EqualTo(1), "HitZoneResolved(Head) + DamageObserved -> HitConfirmed(Head) -> LG-02");
            Assert.That(bursts[0].Point, Is.EqualTo(HeadPoint), "el punto viene exacto del HeadshotEvent");
        }

        [Test]
        public void GameChain_BodyShot_DoesNotFlash()
        {
            using Scope scope = GameScope(null, out List<HeadshotBurstCue> bursts, out _);

            scope.Domain.Publish(new PlayerEntityChanged(EntityId.None, Player));
            scope.Domain.Publish(new DamageObserved(Enemy, EntityKind.Enemy, Player, 30f, 1f, 0.7f, DamageKind.Bullet, HeadPoint, Vector3.forward));

            Assert.That(bursts, Is.Empty);
        }

        [Test]
        public void Gate_DisabledEffect_PublishesNothing_EnabledComesBack()
        {
            SettingsService settings = SettingsService.Load(new SettingsRepository(new MemorySettingsStorage()));
            settings.SetEnabled("LG-02", false);
            using Scope scope = GameScope(settings, out List<HeadshotBurstCue> bursts, out List<SoundCue> sounds);

            PublishHeadshot(scope);
            Assert.That(bursts, Is.Empty);
            Assert.That(sounds, Is.Empty);

            settings.SetEnabled("LG-02", true);
            scope.Tick(0.1f);
            PublishHeadshot(scope);
            Assert.That(bursts.Count, Is.EqualTo(1));
            Assert.That(sounds.Count, Is.EqualTo(1));
        }

        [Test]
        public void Gate_Intensity_ScalesTheSound_TheBurstHasNoMagnitude()
        {
            SettingsService settings = SettingsService.Load(new SettingsRepository(new MemorySettingsStorage()));
            settings.SetIntensity("LG-02", 0.5f);
            using Scope scope = GameScope(settings, out List<HeadshotBurstCue> bursts, out List<SoundCue> sounds);

            PublishHeadshot(scope);

            Assert.That(bursts.Count, Is.EqualTo(1), "HeadshotBurstCue no tiene escalador: pasa igual");
            Assert.That(sounds[0].Volume01, Is.EqualTo(0.45f).Within(1e-4f), "0,9 x 50 %");
        }

        [Test]
        public void Installer_IsAnEffectInstaller_WithItsCode()
        {
            var installer = new Lg02_DestelloCabezaEffectInstaller();

            Assert.That(installer.EffectCode, Is.EqualTo("LG-02"));
            Assert.That(installer.Order, Is.InRange(100, 199));
            Assert.That(EffectRoster.TryFind("LG-02", out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Number, Is.EqualTo(31));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event));
        }

        // ---------------------------------------------------------------- plan del destello

        [Test]
        public void Plan_HorizontalShot_SparksGoBackAndUp()
        {
            Lg02_BurstPlan plan = Lg02_BurstMath.Compute(HeadPoint, new Vector3(0f, 0f, 1f), Lg02_BurstTuning.CreateDefault());

            Assert.That(plan.Position, Is.EqualTo(HeadPoint));
            Assert.That(plan.Direction.magnitude, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(plan.Direction.z, Is.LessThan(0f), "vuelven hacia el tirador");
            Assert.That(plan.Direction.y, Is.GreaterThan(0f), "y saltan hacia arriba");
        }

        [Test]
        public void Plan_WithoutUpBias_IsThePureReflection()
        {
            Lg02_BurstTuning t = Lg02_BurstTuning.CreateDefault();
            t.UpBias = 0f;
            Vector3 shot = new Vector3(0.3f, -0.2f, 1f).normalized;

            Lg02_BurstPlan plan = Lg02_BurstMath.Compute(HeadPoint, shot, t);

            Assert.That(Vector3.Distance(plan.Direction, -shot), Is.LessThan(1e-4f), "normal = -disparo: el reflejo es -disparo");
        }

        [Test]
        public void Reflect_MatchesTheFormula()
        {
            Vector3 r = Lg02_BurstMath.Reflect(new Vector3(1f, -1f, 0f), new Vector3(0f, 1f, 0f));
            Assert.That(r, Is.EqualTo(new Vector3(1f, 1f, 0f)));
        }

        [TestCase(0f, 1f)]
        [TestCase(90f, 0.5f)]
        [TestCase(180f, 0f)]
        [TestCase(400f, 0f)]
        public void Plan_FocusFromCone(float cone, float focus)
        {
            Lg02_BurstTuning t = Lg02_BurstTuning.CreateDefault();
            t.ConeDegrees = cone;
            Assert.That(Lg02_BurstMath.Compute(HeadPoint, Vector3.forward, t).Focus, Is.EqualTo(focus).Within(1e-5f));
        }

        [Test]
        public void Plan_CountsAndSpeedsAreSane()
        {
            Lg02_BurstTuning t = Lg02_BurstTuning.CreateDefault();
            t.SparkCount = 500;
            t.SpeedMin = 6f;
            t.SpeedMax = 2f;

            Lg02_BurstPlan plan = Lg02_BurstMath.Compute(HeadPoint, Vector3.zero, t);

            Assert.That(plan.SparkCount, Is.EqualTo(Lg02_BurstMath.SparkCapacity), "nunca más que la capacidad del grafo");
            Assert.That(plan.SpeedMin, Is.EqualTo(2f));
            Assert.That(plan.SpeedMax, Is.EqualTo(6f));
            Assert.That(plan.Gravity.y, Is.LessThan(0f));
            Assert.That(plan.Direction.magnitude, Is.EqualTo(1f).Within(1e-4f), "dirección nula: igual sale una unitaria");
        }

        [Test]
        public void Plan_FinishesAfterTheLastParticle()
        {
            Lg02_BurstTuning t = Lg02_BurstTuning.CreateDefault();
            Lg02_BurstPlan plan = Lg02_BurstMath.Compute(HeadPoint, Vector3.forward, t);

            Assert.That(plan.FinishSeconds, Is.GreaterThanOrEqualTo(t.SparkLifetimeMax));
            Assert.That(plan.FinishSeconds, Is.GreaterThanOrEqualTo(t.RingSeconds));
            Assert.That(plan.StarSeconds, Is.EqualTo(0.12f).Within(1e-5f), "la estrella dura 0,12 s (ficha)");
            Assert.That(plan.FinishSeconds, Is.LessThan(1f), "con 8 emisores, el pool alcanza para 8 destellos por segundo");
        }

        [Test]
        public void Graphs_UseTheSeedPaths_AndTheViewNames()
        {
            Assert.That(new Lg02_DestelloCabezaGraphs().EffectCode, Is.EqualTo("LG-02"));
            Assert.That(Lg02_DestelloCabezaGraphs.VfxRelative, Is.EqualTo("VFXGraphs/LG-02_DestelloCabeza.vfx"));
            Assert.That(Lg02_DestelloCabezaGraphs.ShaderRelative, Is.EqualTo("Shaders/LG-02_Chispa.shadergraph"));
            Assert.That(Lg02_DestelloCabezaGraphs.SparkCapacity, Is.EqualTo(Lg02_BurstMath.SparkCapacity));
            Assert.That(Lg02_DestelloCabezaView.BurstEvent, Is.EqualTo("Destellar"));
            Assert.That(new Lg02_DestelloCabezaAssets().EffectCode, Is.EqualTo("LG-02"));
        }

        // ---------------------------------------------------------------- ayudas

        private Scope GameScope(SettingsService settings, out List<HeadshotBurstCue> bursts, out List<SoundCue> sounds)
        {
            IPortSource ports = settings == null ? null : new Lg02Ports(settings);
            Scope scope = ScopeBuilder.Build(new IInstaller[]
            {
                new VitalsMirrorInstaller(), new HitAttributionInstaller(), new Lg02_DestelloCabezaEffectInstaller(),
            }, ports, 1, _log);
            var b = new List<HeadshotBurstCue>();
            var s = new List<SoundCue>();
            scope.Cues.Subscribe((in HeadshotBurstCue c) => b.Add(c));
            scope.Cues.Subscribe((in SoundCue c) => s.Add(c));
            bursts = b;
            sounds = s;
            return scope;
        }

        /// <summary>Lo que publica el puente por un tiro a la cabeza: la zona (HeadshotEvent) llega antes que el daño.</summary>
        private static void PublishHeadshot(Scope scope)
        {
            scope.Domain.Publish(new PlayerEntityChanged(EntityId.None, Player));
            scope.Domain.Publish(new HitZoneResolved(Player, Enemy, HitZone.Head, HeadPoint, Vector3.forward, 15f));
            scope.Domain.Publish(new DamageObserved(Enemy, EntityKind.Enemy, Player, 30f, 1f, 0.7f, DamageKind.Bullet, HeadPoint, Vector3.forward));
        }

        private sealed class Lg02Ports : IPortSource
        {
            private readonly SettingsService _settings;

            public Lg02Ports(SettingsService settings)
            {
                _settings = settings;
            }

            public void Register(IPortRegistry registry)
            {
                registry.Register<IEffectTuning>(_settings);
                registry.Register<ICueScalers>(_settings);
            }
        }
    }
}
