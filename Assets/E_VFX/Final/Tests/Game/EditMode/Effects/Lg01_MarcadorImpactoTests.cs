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
    /// LG-01 Marcador de impacto, sin escena (corren también en VfxTestRunner): controller, cadena desde el comando del
    /// puente (<c>DamageObserved</c>) con los modelos reales de WP-11, compuerta con el <c>SettingsService</c> real de
    /// WP-14, instalador por código y el cálculo del estilo de la vista.
    /// </summary>
    [TestFixture]
    [Category("Lg01_MarcadorImpacto")]
    public sealed class Lg01_MarcadorImpactoTests
    {
        private static readonly EntityId Player = new EntityId(1);
        private static readonly EntityId Enemy = new EntityId(42);

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<HitMarkerCue> _markers;
        private List<SoundCue> _sounds;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _markers = new List<HitMarkerCue>();
            _sounds = new List<SoundCue>();
            _cues.Subscribe((in HitMarkerCue c) => _markers.Add(c));
            _cues.Subscribe((in SoundCue c) => _sounds.Add(c));
        }

        private Lg01_MarcadorImpactoController NewController(ICueBus cues = null)
        {
            return new Lg01_MarcadorImpactoController(_domain, cues ?? _cues, _clock, _log, Lg01_MarcadorImpactoControllerSettings.CreateDefault());
        }

        private void Hit(HitZone zone, float amount, bool lethal, EntityKind kind = EntityKind.Enemy, EntityId shooter = default)
        {
            EntityId who = shooter.IsNone ? Player : shooter;
            _domain.Publish(new HitConfirmed(who, Enemy, kind, zone, amount, lethal, new Vector3(1f, 1.6f, 3f), Vector3.forward, 12f));
        }

        // ---------------------------------------------------------------- controller

        [Test]
        public void BodyHit_PublishesOneMarker_AndTheHitSound()
        {
            using var controller = NewController();

            Hit(HitZone.Body, 25f, false);

            Assert.That(_markers.Count, Is.EqualTo(1));
            Assert.That(_markers[0].Zone, Is.EqualTo(HitZone.Body));
            Assert.That(_markers[0].Lethal, Is.False);
            Assert.That(_markers[0].Strength01, Is.EqualTo(0.5f).Within(1e-5f), "25 de 50 de referencia");
            Assert.That(_sounds.Count, Is.EqualTo(1));
            Assert.That(_sounds[0].Id, Is.EqualTo(SoundId.HitMarker));
            Assert.That(_sounds[0].Position, Is.EqualTo(new Vector3(1f, 1.6f, 3f)));
        }

        [Test]
        public void HeadHit_KeepsTheZone()
        {
            using var controller = NewController();

            Hit(HitZone.Head, 30f, false);

            Assert.That(_markers[0].Zone, Is.EqualTo(HitZone.Head));
        }

        [Test]
        public void LethalHit_UsesTheKillSound()
        {
            using var controller = NewController();

            Hit(HitZone.Body, 40f, true);

            Assert.That(_markers[0].Lethal, Is.True);
            Assert.That(_sounds[0].Id, Is.EqualTo(SoundId.HitMarkerKill));
            Assert.That(_sounds[0].Volume01, Is.EqualTo(1f));
        }

        [TestCase(0f, 0.15f)]
        [TestCase(5f, 0.15f)]
        [TestCase(25f, 0.5f)]
        [TestCase(50f, 1f)]
        [TestCase(500f, 1f)]
        [TestCase(-3f, 0.15f)]
        [TestCase(float.NaN, 0.15f)]
        public void Strength01_FromDamage(float amount, float expected)
        {
            Assert.That(Lg01_MarcadorImpactoController.Strength01(amount, Lg01_MarcadorImpactoControllerSettings.CreateDefault()),
                Is.EqualTo(expected).Within(1e-5f));
        }

        [Test]
        public void Burst_SoundHasCooldown_ButEveryHitShowsAMarker()
        {
            using var controller = NewController();

            Hit(HitZone.Body, 20f, false);
            Hit(HitZone.Body, 20f, false);
            Hit(HitZone.Body, 20f, false);
            Assert.That(_markers.Count, Is.EqualTo(3));
            Assert.That(_sounds.Count, Is.EqualTo(1), "tres golpes en el mismo instante: un solo sonido");

            _clock.Advance(0.06f);
            Hit(HitZone.Body, 20f, false);
            Assert.That(_sounds.Count, Is.EqualTo(2), "pasado el enfriamiento suena de nuevo");

            Hit(HitZone.Body, 20f, true);
            Assert.That(_sounds.Count, Is.EqualTo(3), "el letal suena siempre");
        }

        [Test]
        public void HitWithoutShooter_OrOnANonSoldier_IsIgnored()
        {
            using var controller = NewController();

            _domain.Publish(new HitConfirmed(EntityId.None, Enemy, EntityKind.Enemy, HitZone.Body, 20f, false, Vector3.zero, Vector3.forward, 0f));
            Hit(HitZone.Body, 20f, false, EntityKind.Destructible);

            Assert.That(_markers, Is.Empty);
            Assert.That(_sounds, Is.Empty);
            Assert.That(controller.SkippedCount, Is.EqualTo(2));
        }

        [Test]
        public void ZeroVolume_PublishesMarkerWithoutSound()
        {
            using var controller = new Lg01_MarcadorImpactoController(_domain, _cues, _clock, _log,
                new Lg01_MarcadorImpactoControllerSettings(50f, 0.15f, 0f, 0f, 0.05f));

            Hit(HitZone.Body, 20f, true);

            Assert.That(_markers.Count, Is.EqualTo(1));
            Assert.That(_sounds, Is.Empty);
        }

        [Test]
        public void UnsetSettings_UseDefaults_AndWarn()
        {
            using var controller = new Lg01_MarcadorImpactoController(_domain, _cues, _clock, _log, default);

            Assert.That(controller.Settings.ReferenceDamage, Is.EqualTo(50f));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            var controller = NewController();
            controller.Dispose();

            Hit(HitZone.Body, 20f, false);

            Assert.That(_markers, Is.Empty);
        }

        // ---------------------------------------------------------------- cadena del juego y compuerta

        [Test]
        public void GameChain_DamageObservedFromThePlayer_ReachesTheMarker()
        {
            using Scope scope = GameScope(null, out List<HitMarkerCue> markers, out _);

            scope.Domain.Publish(new PlayerEntityChanged(EntityId.None, Player));
            scope.Domain.Publish(new DamageObserved(Enemy, EntityKind.Enemy, Player, 30f, 1f, 0.7f, DamageKind.Bullet,
                new Vector3(0f, 1.4f, 5f), Vector3.forward));

            Assert.That(markers.Count, Is.EqualTo(1), "DamageObserved -> VitalsMirror -> DamageApplied -> HitAttribution -> HitConfirmed -> LG-01");
            Assert.That(markers[0].Zone, Is.EqualTo(HitZone.Body));
            Assert.That(markers[0].Strength01, Is.EqualTo(0.6f).Within(1e-5f));
        }

        [Test]
        public void GameChain_DamageFromAnotherSoldier_ShowsNothing()
        {
            using Scope scope = GameScope(null, out List<HitMarkerCue> markers, out _);

            scope.Domain.Publish(new PlayerEntityChanged(EntityId.None, Player));
            scope.Domain.Publish(new DamageObserved(Enemy, EntityKind.Enemy, new EntityId(77), 30f, 1f, 0.7f, DamageKind.Bullet,
                Vector3.zero, Vector3.forward));

            Assert.That(markers, Is.Empty, "sólo las balas del jugador");
        }

        [Test]
        public void Gate_DisabledEffect_PublishesNoMarkerAndNoSound()
        {
            SettingsService settings = SettingsService.Load(new SettingsRepository(new MemorySettingsStorage()));
            settings.SetEnabled("LG-01", false);
            using Scope scope = GameScope(settings, out List<HitMarkerCue> markers, out List<SoundCue> sounds);

            FirePlayerHit(scope, false);
            Assert.That(markers, Is.Empty);
            Assert.That(sounds, Is.Empty);

            settings.SetEnabled("LG-01", true);
            scope.Tick(0.1f);   // el controller no sabe de la compuerta: su enfriamiento de sonido también corrió
            FirePlayerHit(scope, true);
            Assert.That(markers.Count, Is.EqualTo(1), "encendido de nuevo: vuelve desde el cue siguiente");
            Assert.That(sounds.Count, Is.EqualTo(1));
        }

        [Test]
        public void Gate_Intensity_ScalesStrengthAndVolume()
        {
            SettingsService settings = SettingsService.Load(new SettingsRepository(new MemorySettingsStorage()));
            settings.SetIntensity("LG-01", 0.5f);
            using Scope scope = GameScope(settings, out List<HitMarkerCue> markers, out List<SoundCue> sounds);

            FirePlayerHit(scope, false);

            Assert.That(markers.Count, Is.EqualTo(1));
            Assert.That(markers[0].Strength01, Is.EqualTo(0.3f).Within(1e-4f), "0,6 x 50 %");
            Assert.That(sounds[0].Volume01, Is.EqualTo(0.4f).Within(1e-4f), "0,8 x 50 %");
        }

        [Test]
        public void Installer_IsAnEffectInstaller_WithItsCode_AndInstallsOnce()
        {
            var installer = new Lg01_MarcadorImpactoEffectInstaller();

            Assert.That(installer.EffectCode, Is.EqualTo("LG-01"));
            Assert.That(installer.Order, Is.InRange(100, 199), "efectos: 100..199");
            Assert.That(EffectRoster.TryFind(installer.EffectCode, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Number, Is.EqualTo(30));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event));

            using Scope scope = ScopeBuilder.Build(new IInstaller[] { installer, new Lg01_MarcadorImpactoEffectInstaller() }, (IPortSource)null, 1, _log);
            var received = new List<HitMarkerCue>();
            scope.Cues.Subscribe((in HitMarkerCue c) => received.Add(c));
            scope.Domain.Publish(new HitConfirmed(Player, Enemy, EntityKind.Enemy, HitZone.Body, 20f, false, Vector3.zero, Vector3.forward, 0f));
            Assert.That(received.Count, Is.EqualTo(1), "dos instaladores con la misma clave: un solo controller");
        }

        // ---------------------------------------------------------------- estilo de la vista

        [Test]
        public void Style_ColorByZoneAndLethal()
        {
            Lg01_MarkerTuning t = Lg01_MarkerTuning.CreateDefault();

            Assert.That(Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, false, 0.5f), t).Color, Is.EqualTo(t.BodyColor));
            Assert.That(Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Head, false, 0.5f), t).Color, Is.EqualTo(t.HeadColor));
            Assert.That(Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Head, true, 0.5f), t).Color, Is.EqualTo(t.LethalColor),
                "el letal gana sobre la cabeza");
        }

        [Test]
        public void Style_ScaleGrowsWithStrength_AndLethalIsBigger_ButFitsTheQuad()
        {
            Lg01_MarkerTuning t = Lg01_MarkerTuning.CreateDefault();
            float weak = Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, false, 0f), t).Scale;
            float strong = Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, false, 1f), t).Scale;
            float lethal = Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, true, 1f), t).Scale;

            Assert.That(weak, Is.EqualTo(t.ScaleMin).Within(1e-5f));
            Assert.That(strong, Is.EqualTo(t.ScaleMax).Within(1e-5f));
            Assert.That(lethal, Is.GreaterThan(strong));
            Assert.That(lethal, Is.LessThanOrEqualTo(Lg01_MarkerStyle.MaxScale));

            t.LethalScale = 5f;
            Assert.That(Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, true, 1f), t).Scale, Is.EqualTo(Lg01_MarkerStyle.MaxScale));
        }

        [Test]
        public void Style_NeverStaysMoreThanAQuarterSecond()
        {
            Lg01_MarkerTuning t = Lg01_MarkerTuning.CreateDefault();
            Assert.That(Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, false, 1f), t).DurationSeconds, Is.EqualTo(0.18f).Within(1e-5f));
            Assert.That(Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, true, 1f), t).DurationSeconds, Is.EqualTo(0.23f).Within(1e-5f));

            t.DurationSeconds = 2f;
            t.LethalExtraSeconds = 1f;
            Assert.That(Lg01_MarkerStyle.Compute(new HitMarkerCue(HitZone.Body, true, 1f), t).DurationSeconds,
                Is.LessThanOrEqualTo(Lg01_MarkerStyle.MaxSeconds));
        }

        [Test]
        public void Advance_StartsAtZero_EndsAtOne_AndNeverGoesBack()
        {
            Assert.That(Lg01_MarkerStyle.Advance(0f), Is.EqualTo(0f));
            Assert.That(Lg01_MarkerStyle.Advance(1f), Is.EqualTo(1f));
            Assert.That(Lg01_MarkerStyle.Advance(2f), Is.EqualTo(1f));
            float previous = -1f;
            for (int i = 0; i <= 20; i++)
            {
                float a = Lg01_MarkerStyle.Advance(i / 20f);
                Assert.That(a, Is.GreaterThanOrEqualTo(previous));
                previous = a;
            }

            Assert.That(Lg01_MarkerStyle.Advance(0.5f), Is.GreaterThan(0.5f), "sale rápido y frena");
        }

        [Test]
        public void QuadSize_CoversTheScreenFraction()
        {
            float size = Lg01_MarkerStyle.QuadSize(false, 0f, 60f, 0.5f, 0.16f);
            Assert.That(size, Is.EqualTo(2f * 0.5f * Mathf.Tan(30f * Mathf.Deg2Rad) * 0.16f).Within(1e-5f));
            Assert.That(Lg01_MarkerStyle.QuadSize(true, 5f, 60f, 0.5f, 0.2f), Is.EqualTo(2f).Within(1e-5f));
            Assert.That(Lg01_MarkerStyle.SafeDistance(0.5f, 0.3f), Is.EqualTo(0.5f));
            Assert.That(Lg01_MarkerStyle.SafeDistance(0.1f, 0.3f), Is.EqualTo(0.32f).Within(1e-5f), "siempre delante del plano cercano");
        }

        [Test]
        public void Graph_UsesTheSeedPath_AndTheViewPropertyNames()
        {
            Assert.That(new Lg01_MarcadorImpactoGraphs().EffectCode, Is.EqualTo("LG-01"));
            Assert.That(Lg01_MarcadorImpactoGraphs.ShaderRelative, Is.EqualTo("Shaders/LG-01_MarcadorImpacto.shadergraph"));
            Assert.That(new[]
            {
                Lg01_MarcadorImpactoView.AdvanceProperty, Lg01_MarcadorImpactoView.ColorProperty,
                Lg01_MarcadorImpactoView.ScaleProperty, Lg01_MarcadorImpactoView.SpinProperty,
            }, Is.EqualTo(new[] { "_Avance", "_ColorMarcador", "_Escala", "_Giro" }), "propiedades por código de la ficha (G2b C-05)");
            Assert.That(new Lg01_MarcadorImpactoAssets().EffectCode, Is.EqualTo("LG-01"));
        }

        // ---------------------------------------------------------------- ayudas

        private Scope GameScope(SettingsService settings, out List<HitMarkerCue> markers, out List<SoundCue> sounds)
        {
            IPortSource ports = settings == null ? null : new Lg01Ports(settings);
            Scope scope = ScopeBuilder.Build(new IInstaller[]
            {
                new VitalsMirrorInstaller(), new HitAttributionInstaller(), new Lg01_MarcadorImpactoEffectInstaller(),
            }, ports, 1, _log);
            var m = new List<HitMarkerCue>();
            var s = new List<SoundCue>();
            scope.Cues.Subscribe((in HitMarkerCue c) => m.Add(c));
            scope.Cues.Subscribe((in SoundCue c) => s.Add(c));
            markers = m;
            sounds = s;
            return scope;
        }

        private static void FirePlayerHit(Scope scope, bool alreadyKnown)
        {
            if (!alreadyKnown)
            {
                scope.Domain.Publish(new PlayerEntityChanged(EntityId.None, Player));
            }

            scope.Domain.Publish(new DamageObserved(Enemy, EntityKind.Enemy, Player, 30f, 1f, 0.7f, DamageKind.Bullet,
                new Vector3(0f, 1.4f, 5f), Vector3.forward));
        }

        /// <summary>Registra el servicio de ajustes como IEffectTuning e ICueScalers (lo que hace el puente en el juego).</summary>
        private sealed class Lg01Ports : IPortSource
        {
            private readonly SettingsService _settings;

            public Lg01Ports(SettingsService settings)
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
