// VFXFinal · A5 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// PP-02 · Humo, polvo y niebla de guerra: densidad por tema y precipitación, pico de polvo por explosión, fuego,
    /// filtro de cambios mínimos, escenario de punta a punta con WeatherModel y GrenadeModel reales y, si el grafo ya
    /// fue generado (sólo en Unity), sus nodos: profundidad sí, color de cámara no.
    /// </summary>
    [Category("Effects")]
    public sealed class Pp02_AtmosferaGuerraTests
    {
        private const string GraphFile = "Assets/E_VFX/Final/Shaders/PP-02_AtmosferaGuerra.shadergraph";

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

        [TestCase(LevelTheme.Forest, PrecipitationKind.None, 0f, 0.55f)]
        [TestCase(LevelTheme.Forest, PrecipitationKind.Rain, 0.5f, 0.70f)]
        [TestCase(LevelTheme.City, PrecipitationKind.None, 0f, 0.50f)]
        [TestCase(LevelTheme.City, PrecipitationKind.Ash, 1f, 0.80f)]
        public void Controller_DensityIsThemeBasePlusPrecipitation(LevelTheme theme, PrecipitationKind kind, float intensity, float expected)
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            _domain.Publish(new WeatherChanged(theme, kind, intensity, 0f));

            Assert.That(spy.Received.Count, Is.EqualTo(1));
            Assert.That(spy.Last.Theme, Is.EqualTo(theme));
            Assert.That(spy.Last.Density01, Is.EqualTo(expected).Within(1e-5f));
            Assert.That(spy.Last.Dust01, Is.EqualTo(0f));
            Assert.That(spy.Last.BlendSeconds, Is.EqualTo(2f));
            spy.Dispose();
        }

        [Test]
        public void Controller_ExplosionSpikesDustWithCurrentClimate()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);
            _domain.Publish(new WeatherChanged(LevelTheme.City, PrecipitationKind.None, 0f, 0f));

            Explode(0.8f);

            Assert.That(spy.Received.Count, Is.EqualTo(2));
            Assert.That(spy.Last.Dust01, Is.EqualTo(0.32f).Within(1e-5f), "pico = potencia x 0,4");
            Assert.That(spy.Last.Theme, Is.EqualTo(LevelTheme.City));
            Assert.That(spy.Last.Density01, Is.EqualTo(0.5f).Within(1e-5f), "el polvo no cambia la densidad");
            spy.Dispose();
        }

        [Test]
        public void Controller_WithoutWeather_OnlyDust()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            Explode(1f);
            Explode(0.01f);   // 0,004 de polvo: por debajo del cambio mínimo

            Assert.That(spy.Received.Count, Is.EqualTo(1));
            Assert.That(spy.Last.Density01, Is.EqualTo(0f));
            Assert.That(spy.Last.Dust01, Is.EqualTo(0.4f).Within(1e-5f));
            spy.Dispose();
        }

        [Test]
        public void Controller_FireAreasRaiseDensityAndRestoreIt()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);
            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.None, 0f, 0f));

            _domain.Publish(new FireAreaStarted(1, Vector3.zero, 2f, 5f));
            Assert.That(spy.Last.Density01, Is.EqualTo(0.65f).Within(1e-5f));
            _domain.Publish(new FireAreaStarted(2, Vector3.one, 2f, 5f));
            Assert.That(spy.Last.Density01, Is.EqualTo(0.75f).Within(1e-5f));

            _domain.Publish(new FireAreaEnded(1, Vector3.zero));
            _domain.Publish(new FireAreaEnded(2, Vector3.one));
            _domain.Publish(new FireAreaEnded(3, Vector3.one));   // un fin de más no baja de la base
            Assert.That(spy.Last.Density01, Is.EqualTo(0.55f).Within(1e-5f));
            Assert.That(controller.CurrentDensity, Is.EqualTo(0.55f).Within(1e-5f));
            spy.Dispose();
        }

        [Test]
        public void Controller_IgnoresTinyClimateChanges()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.35f, 0f));
            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.36f, 0.2f));   // +0,003
            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.35f, 0.4f));   // sólo humedad
            Assert.That(spy.Received.Count, Is.EqualTo(1));

            _domain.Publish(new WeatherChanged(LevelTheme.City, PrecipitationKind.Rain, 0.35f, 0.4f));     // cambia el tema
            Assert.That(spy.Received.Count, Is.EqualTo(2));
            spy.Dispose();
        }

        [Test]
        public void Controller_InvalidSettings_FallBackToDefaults()
        {
            using var controller = new Pp02_AtmosferaGuerraController(_domain, _cues, _clock, _log, default);

            Assert.That(controller.Settings.ForestDensity, Is.EqualTo(0.55f));
            Assert.That(controller.Settings.DustPerPower, Is.EqualTo(0.4f));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new Pp02_AtmosferaGuerraScenario();
            scenario.Begin(NewScenarioContext(new Scheduler(_clock, _log)));

            Assert.That(scenario.LastCueSeconds, Is.LessThan(12f));
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [Test]
        public void Scenario_EndToEnd_ClimateDustAndThemeChange()
        {
            var scheduler = new Scheduler(_clock, _log);
            using var weather = new WeatherModel(_domain, _clock, WeatherSettings.CreateDefault());
            using var grenades = new GrenadeModel(_domain, _clock, scheduler, new FakeGround(), GrenadeSettings.CreateDefault());
            using var controller = NewController();
            var spy = new Collector(_cues);
            var scenario = new Pp02_AtmosferaGuerraScenario();
            scenario.Begin(NewScenarioContext(scheduler));

            float dustTime = -1f;
            float dust = 0f;
            float cityTime = -1f;
            float densityAt3 = -1f;
            const float dt = 1f / 60f;
            for (float t = 0f; t < 11.8f; t += dt)
            {
                scenario.Tick(_clock.Time, dt);
                _clock.Advance(dt);
                scheduler.Tick(dt);
                weather.Tick(dt);
                grenades.Tick(dt);
                for (int i = 0; i < spy.Received.Count; i++)
                {
                    AtmosphereCue cue = spy.Received[i];
                    if (cue.Dust01 > 0f && dustTime < 0f)
                    {
                        dustTime = _clock.Time;
                        dust = cue.Dust01;
                    }

                    if (cue.Theme == LevelTheme.City && cityTime < 0f)
                    {
                        cityTime = _clock.Time;
                    }
                }

                spy.Received.Clear();
                if (densityAt3 < 0f && _clock.Time >= 3f)
                {
                    densityAt3 = controller.CurrentDensity;
                }
            }

            Assert.That(densityAt3, Is.EqualTo(0.55f + 0.35f * 0.3f).Within(0.01f), "bosque con llovizna 0,35");
            Assert.That(dustTime, Is.EqualTo(4f).Within(0.1f), "la granada estalla a los 4 s");
            Assert.That(dust, Is.EqualTo(0.32f).Within(1e-4f), "fragmentación 0,8 x 0,4");
            Assert.That(cityTime, Is.EqualTo(7f).Within(0.1f), "el tema cambia a la mitad de la mezcla de 2 s");
            Assert.That(controller.CurrentDensity, Is.EqualTo(0.55f + 0.35f * 0.3f).Within(0.01f), "vuelve al bosque");
            Assert.That(_log.Errors, Is.Empty);
            spy.Dispose();
        }

        [Test]
        public void Graph_ReadsDepthNotCameraColor()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), GraphFile);
            if (!File.Exists(path))
            {
                Assert.Ignore("El grafo todavía no se generó (" + GraphFile + "): este caso corre en Unity tras GenerateOnly.");
            }

            string text = File.ReadAllText(path);
            Assert.That(CountNodes(text, "SceneDepthNode"), Is.EqualTo(1), "lee la profundidad una vez");
            Assert.That(CountNodes(text, "UniversalSampleBufferNode"), Is.EqualTo(0), "la feature no pide Color: no lee el buffer");
            Assert.That(CountNodes(text, "SineNode") + CountNodes(text, "CosineNode") + CountNodes(text, "PolarCoordinatesNode"),
                Is.EqualTo(0), "el seed declara trig = No");
            Assert.That(CountNodes(text, "SubGraphNode"), Is.GreaterThanOrEqualTo(3), "posición desde profundidad, FBM y viñeta");
            foreach (string global in new[] { "_VFX_AtmosTema", "_VFX_AtmosDensidad", "_VFX_AtmosPolvo", "_VFX_AtmosViento" })
            {
                StringAssert.Contains(global, text);
            }
        }

        [Test]
        public void Graph_SmokeFadesWithDistanceAndSkipsTheSky()
        {
            // Ola 5: el ruido del humo sobre el plano lejano dibujaba rayas verticales en el cielo.
            string path = Path.Combine(Directory.GetCurrentDirectory(), GraphFile);
            if (!File.Exists(path))
            {
                Assert.Ignore("El grafo todavía no se generó (" + GraphFile + "): este caso corre en Unity tras GenerateOnly.");
            }

            string text = File.ReadAllText(path);
            Assert.That(CountNodes(text, "CameraNode"), Is.GreaterThanOrEqualTo(1), "Far Plane para reconocer el cielo");
            Assert.That(CountNodes(text, "StepNode"), Is.GreaterThanOrEqualTo(1), "máscara de cielo");
            Assert.That(CountNodes(text, "SmoothstepNode"), Is.GreaterThanOrEqualTo(1), "el humo se apaga con la distancia");
            StringAssert.Contains("_AlcanceHumo", text);
        }

        [Test]
        public void VignetteDefaults_DarkenTheCorners()
        {
            // Ficha A2 (d): esquinas con 70 % o menos de la luz del centro. Con 0,35 / 0,75 quedaban al 89-97 %.
            Assert.That(Editor.Effects.Pp02_AtmosferaGuerraGraphs.DefaultVignetteIntensity, Is.GreaterThanOrEqualTo(0.6f));
            Assert.That(Editor.Effects.Pp02_AtmosferaGuerraGraphs.DefaultVignetteRadius, Is.LessThanOrEqualTo(0.5f));
            Assert.That(Editor.Effects.Pp02_AtmosferaGuerraGraphs.DefaultSmokeReach, Is.GreaterThan(0f));
        }

        private Pp02_AtmosferaGuerraController NewController()
        {
            return new Pp02_AtmosferaGuerraController(_domain, _cues, _clock, _log, Pp02_AtmosferaGuerraControllerSettings.CreateDefault());
        }

        private void Explode(float power)
        {
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 2f, power, SurfaceKind.Dirt));
        }

        private ScenarioContext NewScenarioContext(Scheduler scheduler)
        {
            return new ScenarioContext(_domain, _clock, scheduler, new XorShiftRandom(14), new FakeAnchors(), new FakeWorld(), 12f);
        }

        private static int CountNodes(string text, string nodeClass)
        {
            return Regex.Matches(text, "\"m_Type\"\\s*:\\s*\"[^\"]*\\." + nodeClass + "\"").Count;
        }

        private sealed class FakeGround : ISurfaceProbe
        {
            public SurfaceKind SurfaceAt(Vector3 point) => SurfaceKind.Dirt;

            public float GroundHeightAt(Vector3 point) => 0f;
        }

        private sealed class Collector : IDisposable
        {
            private readonly ISubscription _subscription;

            public Collector(ICueBus bus)
            {
                _subscription = bus.Subscribe<AtmosphereCue>(OnCue);
            }

            public List<AtmosphereCue> Received { get; } = new List<AtmosphereCue>();

            public AtmosphereCue Last => Received[Received.Count - 1];

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnCue(in AtmosphereCue cue)
            {
                Received.Add(cue);
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName) => new Vector3(0.4f, 0f, 2.6f);

            public bool Has(string anchorName) => true;
        }

        private sealed class FakeWorld : IMockWorld
        {
            public EntityId AddEntity(EntityKind kind, string anchorName, float radius) => new EntityId(1);

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id) => Vector3.zero;

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
            }
        }
    }
}
