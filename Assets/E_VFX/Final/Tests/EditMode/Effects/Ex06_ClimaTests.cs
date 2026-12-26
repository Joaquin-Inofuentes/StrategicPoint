// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// EX-06 · Lluvia o ceniza: controller (clima y viento -> PrecipitationCue y SurfaceWetnessCue), escenario (dentro del
    /// loop y cadena completa con WeatherModel y WindModel reales), fundido entre aparejos y color de la maqueta. Sin Unity.
    /// </summary>
    [TestFixture]
    [Category("Ex06_Clima")]
    public sealed class Ex06_ClimaTests
    {
        private const float Loop = 12f;

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_Weather_PublishesPrecipitationAndWetness()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new WindChanged(new Vector3(2f, 0f, 0f), 5f, 0f));
            Assert.That(rig.Precipitations, Is.Empty, "sin clima todavía no hay precipitación que inclinar");

            rig.Domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.8f, 0.3f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(1));
            PrecipitationCue cue = rig.Precipitations[0];
            Assert.That(cue.Kind, Is.EqualTo(PrecipitationKind.Rain));
            Assert.That(cue.Intensity01, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(cue.Wind.x, Is.EqualTo(0.5f).Within(1e-4f), "dirección normalizada por 5 / 10 m/s");
            Assert.That(cue.Wind.z, Is.EqualTo(0f).Within(1e-4f));

            Assert.That(rig.Wetness.Count, Is.EqualTo(1));
            Assert.That(rig.Wetness[0].Wetness01, Is.EqualTo(0.3f).Within(1e-5f));
            Assert.That(rig.Wetness[0].RainIntensity01, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(rig.Wetness[0].AshCover01, Is.EqualTo(0f));
        }

        [Test]
        public void Controller_ReemitsOnWind()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new WeatherChanged(LevelTheme.City, PrecipitationKind.Ash, 0.6f, 0f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(1));
            Assert.That(rig.Precipitations[0].Wind, Is.EqualTo(Vector3.zero));

            rig.Domain.Publish(new WindChanged(new Vector3(0f, 0f, 1f), 20f, 0.5f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(2), "el viento nuevo reemite el cue");
            Assert.That(rig.Precipitations[1].Kind, Is.EqualTo(PrecipitationKind.Ash));
            Assert.That(rig.Precipitations[1].Intensity01, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(rig.Precipitations[1].Wind.z, Is.EqualTo(1f).Within(1e-5f), "fuerza saturada en 1");

            rig.Domain.Publish(new WindChanged(new Vector3(0f, 0f, 1f), 20.05f, 0.5f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(2), "el mismo viento (saturado) no reemite");
            Assert.That(rig.Wetness.Count, Is.EqualTo(1), "el viento no toca la humedad");
        }

        [Test]
        public void Controller_IgnoresTinyChanges()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.5f, 0.5f));
            rig.Domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.505f, 0.505f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(1));
            Assert.That(rig.Wetness.Count, Is.EqualTo(1));

            rig.Domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.5f, 0.52f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(1), "la intensidad no cambió");
            Assert.That(rig.Wetness.Count, Is.EqualTo(2), "la humedad sí");

            rig.Domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.None, 0.3f, 0.52f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(2));
            Assert.That(rig.Precipitations[1].Intensity01, Is.EqualTo(0f), "sin precipitación la intensidad es 0");
        }

        [Test]
        public void Controller_AshCover_OnlyCityWithAsh()
        {
            Assert.That(Ex06_ClimaController.AshCover(LevelTheme.City, PrecipitationKind.Ash, 0.7f), Is.EqualTo(0.7f).Within(1e-6f));
            Assert.That(Ex06_ClimaController.AshCover(LevelTheme.Forest, PrecipitationKind.Ash, 0.7f), Is.EqualTo(0f));
            Assert.That(Ex06_ClimaController.AshCover(LevelTheme.City, PrecipitationKind.Rain, 0.7f), Is.EqualTo(0f));
            Assert.That(Ex06_ClimaController.RainIntensity(PrecipitationKind.Rain, 1.4f), Is.EqualTo(1f));
            Assert.That(Ex06_ClimaController.RainIntensity(PrecipitationKind.Ash, 0.4f), Is.EqualTo(0f));
            Vector3 wind = Ex06_ClimaController.PrecipitationWind(new Vector3(3f, 0f, 4f), 2.5f, 10f);
            Assert.That(wind.magnitude, Is.EqualTo(0.25f).Within(1e-5f));
            Assert.That(Ex06_ClimaController.PrecipitationWind(Vector3.zero, 5f, 10f), Is.EqualTo(Vector3.zero));
        }

        [Test]
        public void Controller_WithoutWetness_PublishesOnlyPrecipitation()
        {
            Ex06_ClimaControllerSettings settings = Ex06_ClimaControllerSettings.CreateDefault();
            settings.PublishWetness = false;
            using var rig = new ControllerRig(settings);
            rig.Domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.8f, 0.3f));
            Assert.That(rig.Precipitations.Count, Is.EqualTo(1));
            Assert.That(rig.Wetness, Is.Empty);
        }

        [Test]
        public void Controller_Dispose_ReleasesDomainSubscriptions()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var controller = new Ex06_ClimaController(domain, cues, new ManualClock(), log, Ex06_ClimaControllerSettings.CreateDefault());
            Assert.That(domain.SubscriptionCount, Is.EqualTo(2));
            controller.Dispose();
            controller.Dispose();
            Assert.That(domain.SubscriptionCount, Is.EqualTo(0));
            Assert.That(log.Errors, Is.Empty);
        }

        [Test]
        public void Settings_Resolved_ReplacesInvalidValues()
        {
            Ex06_ClimaControllerSettings resolved = default(Ex06_ClimaControllerSettings).Resolved();
            Ex06_ClimaControllerSettings defaults = Ex06_ClimaControllerSettings.CreateDefault();
            Assert.That(resolved.MaxWindSpeed, Is.EqualTo(defaults.MaxWindSpeed));
            Assert.That(resolved.MinChange, Is.EqualTo(defaults.MinChange));
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            using var station = new StationRig(Loop);
            var scenario = new Ex06_ClimaScenario();
            scenario.Begin(station.Context);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(Loop));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueCount, Is.EqualTo(3));
        }

        [Test]
        public void Scenario_WithRealModels_RainThenAshThenGust()
        {
            using var station = new StationRig(Loop);
            var scenario = new Ex06_ClimaScenario();
            scenario.Begin(station.Context);
            station.Run(scenario, Loop - 0.05f);

            int firstRain = station.Precipitations.FindIndex(c => c.Kind == PrecipitationKind.Rain && c.Intensity01 > 0.79f);
            Assert.That(firstRain, Is.GreaterThanOrEqualTo(0), "llueve 0,8");
            Assert.That(station.PrecipitationTimes[firstRain], Is.LessThan(0.1f), "desde el arranque");
            int lastRain = station.Precipitations.FindLastIndex(c => c.Kind == PrecipitationKind.Rain);
            Assert.That(station.PrecipitationTimes[lastRain], Is.GreaterThan(0.5f), "el viento que entra reemite la lluvia");
            Assert.That(station.Precipitations[lastRain].Wind.x, Is.GreaterThan(0.2f), "inclinada por el viento hacia +X");

            int firstAsh = station.Precipitations.FindIndex(c => c.Kind == PrecipitationKind.Ash && c.Intensity01 > 0.79f);
            Assert.That(firstAsh, Is.GreaterThan(firstRain));
            Assert.That(station.PrecipitationTimes[firstAsh], Is.InRange(6f, 6.4f), "la ceniza llega en 0,2 s de mezcla");

            float wetBeforeAsh = station.LastWetnessBefore(6f).Wetness01;
            Assert.That(wetBeforeAsh, Is.GreaterThan(0.9f), "6 s de lluvia 0,8 empapan la maqueta");
            SurfaceWetnessCue atCapture = station.LastWetnessBefore(7f);
            Assert.That(atCapture.AshCover01, Is.EqualTo(0.8f).Within(0.02f), "ciudad con ceniza");
            Assert.That(atCapture.Wetness01, Is.GreaterThan(0.8f), "a las 7 s todavía está mojada (se seca despacio)");
            Assert.That(atCapture.RainIntensity01, Is.EqualTo(0f));

            float strongest = 0f;
            for (int i = 0; i < station.Precipitations.Count; i++)
            {
                if (station.PrecipitationTimes[i] > GustStart)
                {
                    strongest = Mathf.Max(strongest, station.Precipitations[i].Wind.magnitude);
                }
            }

            Assert.That(strongest, Is.GreaterThan(0.6f), "la ráfaga de las 9 s empuja la ceniza");
            Assert.That(station.Log.Errors, Is.Empty);
        }

        private const float GustStart = 9f;

        // ------------------------------------------------------------------ vista: reglas puras

        [Test]
        public void View_CrossfadeKeepsBothAlive()
        {
            // La misma cuenta que hace Ex06_ClimaView.Advance cuando el cue cambia de lluvia 0,8 a ceniza 0,8.
            const float crossfade = 2f;
            const float dt = 1f / 30f;
            float rain = 0.8f;
            float ash = 0f;
            float t = 6.1f;
            bool bothAliveAtCapture = false;
            while (t < 9f)
            {
                rain = Ex06_ClimaViewConfig.Slew(rain, 0f, dt, crossfade);
                ash = Ex06_ClimaViewConfig.Slew(ash, 0.8f, dt, crossfade);
                t += dt;
                if (Mathf.Abs(t - 7f) < dt * 0.5f)
                {
                    bothAliveAtCapture = rain > 0.2f && ash > 0.2f;
                }
            }

            Assert.That(bothAliveAtCapture, Is.True, "a mitad de la transición (7 s) conviven los dos aparejos");
            Assert.That(rain, Is.EqualTo(0f));
            Assert.That(ash, Is.EqualTo(0.8f).Within(1e-5f));
        }

        [Test]
        public void Surface_WetIsDarkerAndGlossier_AshIsLighter()
        {
            Color dry = new Color(0.55f, 0.56f, 0.58f, 1f);
            Color wet = new Color(0.28f, 0.29f, 0.31f, 1f);
            Color ashColor = new Color(0.8f, 0.79f, 0.76f, 1f);
            Color soaked = Ex06_ClimaViewConfig.SurfaceColorAt(dry, wet, ashColor, 0.75f, 1f, 0f);
            Color neutral = Ex06_ClimaViewConfig.SurfaceColorAt(dry, wet, ashColor, 0.75f, 0f, 0f);
            Color ashy = Ex06_ClimaViewConfig.SurfaceColorAt(dry, wet, ashColor, 0.75f, 0f, 1f);
            Assert.That(neutral, Is.EqualTo(dry), "sin humedad ni ceniza queda el gris de la utilería");
            Assert.That(soaked.grayscale, Is.LessThan(neutral.grayscale * 0.7f));
            Assert.That(ashy.grayscale, Is.GreaterThan(neutral.grayscale));
            Assert.That(Ex06_ClimaViewConfig.SurfaceSmoothnessAt(0.15f, 0.8f, 0.75f, 1f, 0f), Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(Ex06_ClimaViewConfig.SurfaceSmoothnessAt(0.15f, 0.8f, 0.75f, 1f, 1f), Is.LessThan(0.4f), "la ceniza apaga el brillo");
            Assert.That(Ex06_ClimaViewConfig.Smooth(0f, 1f, 1f, 1f), Is.EqualTo(1f - Mathf.Exp(-1f)).Within(1e-5f));
        }

        // ------------------------------------------------------------------ apoyo

        private sealed class ControllerRig : System.IDisposable
        {
            private readonly List<ISubscription> _subscriptions = new List<ISubscription>();

            public ControllerRig() : this(Ex06_ClimaControllerSettings.CreateDefault())
            {
            }

            public ControllerRig(Ex06_ClimaControllerSettings settings)
            {
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                Controller = new Ex06_ClimaController(Domain, Cues, new ManualClock(), Log, settings);
                _subscriptions.Add(Cues.Subscribe<PrecipitationCue>(OnPrecipitation));
                _subscriptions.Add(Cues.Subscribe<SurfaceWetnessCue>(OnWetness));
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public Ex06_ClimaController Controller { get; }
            public List<PrecipitationCue> Precipitations { get; } = new List<PrecipitationCue>();
            public List<SurfaceWetnessCue> Wetness { get; } = new List<SurfaceWetnessCue>();

            public void Dispose()
            {
                for (int i = 0; i < _subscriptions.Count; i++)
                {
                    _subscriptions[i].Dispose();
                }

                Controller.Dispose();
            }

            private void OnPrecipitation(in PrecipitationCue cue)
            {
                Precipitations.Add(cue);
            }

            private void OnWetness(in SurfaceWetnessCue cue)
            {
                Wetness.Add(cue);
            }
        }

        /// <summary>Estación sin Unity: buses, reloj, planificador, WeatherModel y WindModel reales y el controller.</summary>
        private sealed class StationRig : System.IDisposable
        {
            private readonly List<ITickable> _tickables = new List<ITickable>();
            private readonly List<System.IDisposable> _owned = new List<System.IDisposable>();
            private readonly Scheduler _scheduler;
            private readonly ManualClock _clock;

            public StationRig(float loop)
            {
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                _clock = new ManualClock();
                _scheduler = new Scheduler(_clock, Log);
                var random = new XorShiftRandom(1029);

                Own(new WeatherModel(Domain, _clock, WeatherSettings.CreateDefault()));
                Own(new WindModel(Domain, _clock, random, WindSettings.CreateDefault()));
                Own(new Ex06_ClimaController(Domain, Cues, _clock, Log, Ex06_ClimaControllerSettings.CreateDefault()));
                _owned.Add(Cues.Subscribe<PrecipitationCue>(OnPrecipitation));
                _owned.Add(Cues.Subscribe<SurfaceWetnessCue>(OnWetness));

                Context = new ScenarioContext(Domain, _clock, _scheduler, random, new FakeAnchors(new Vector3(0f, 0.3f, 0f)),
                    new FakeWorld(), loop);
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public IScenarioContext Context { get; }
            public List<PrecipitationCue> Precipitations { get; } = new List<PrecipitationCue>();
            public List<float> PrecipitationTimes { get; } = new List<float>();
            public List<SurfaceWetnessCue> Wetness { get; } = new List<SurfaceWetnessCue>();
            public List<float> WetnessTimes { get; } = new List<float>();

            public SurfaceWetnessCue LastWetnessBefore(float seconds)
            {
                SurfaceWetnessCue last = default;
                for (int i = 0; i < Wetness.Count && WetnessTimes[i] <= seconds; i++)
                {
                    last = Wetness[i];
                }

                return last;
            }

            public void Run(IShowcaseScenario scenario, float until, float dt = 1f / 30f)
            {
                scenario.Tick(0f, 0f);
                while (_clock.Time < until - 1e-5f)
                {
                    float step = Mathf.Min(dt, until - _clock.Time);
                    _clock.Advance(step);
                    _scheduler.Tick(step);
                    for (int i = 0; i < _tickables.Count; i++)
                    {
                        _tickables[i].Tick(step);
                    }

                    scenario.Tick(_clock.Time, step);
                }
            }

            public void Dispose()
            {
                for (int i = _owned.Count - 1; i >= 0; i--)
                {
                    _owned[i].Dispose();
                }

                _owned.Clear();
                _tickables.Clear();
            }

            private void Own(System.IDisposable disposable)
            {
                _owned.Add(disposable);
                if (disposable is ITickable tickable)
                {
                    _tickables.Add(tickable);
                }
            }

            private void OnPrecipitation(in PrecipitationCue cue)
            {
                Precipitations.Add(cue);
                PrecipitationTimes.Add(_clock.Time);
            }

            private void OnWetness(in SurfaceWetnessCue cue)
            {
                Wetness.Add(cue);
                WetnessTimes.Add(_clock.Time);
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            public FakeAnchors(Vector3 center)
            {
                Center = center;
            }

            public Vector3 Center { get; }

            public Vector3 Forward => new Vector3(0f, 0f, 1f);

            public Vector3 Position(string anchorName)
            {
                return Center;
            }

            public bool Has(string anchorName)
            {
                return false;
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            private int _next = 1;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                return new EntityId(_next++);
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
                _next = 1;
            }
        }
    }
}
