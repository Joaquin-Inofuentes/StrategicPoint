// VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): héroe a 5,5 s (suelo empapado) y checks del reflejo en el grafo
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// SH-OP-02 · Terreno de bosque: controller (ceniza sólo en ciudad, lluvia sólo con Rain, sin repetidos) y escenario
    /// con el WeatherModel real. C# puro: corre en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp02_TerrenoBosqueTests
    {
        /// <summary>captureAtSeconds del seed (ola 5: 5,5; antes 4,5, con el suelo apenas mojado en la vista).</summary>
        private const float HeroSeconds = 5.5f;

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<SurfaceWetnessCue> _seen;
        private ISubscription _spy;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _seen = new List<SurfaceWetnessCue>();
            _spy = _cues.Subscribe<SurfaceWetnessCue>(Record);
        }

        [TearDown]
        public void TearDown()
        {
            _spy.Dispose();
        }

        private void Record(in SurfaceWetnessCue cue)
        {
            _seen.Add(cue);
        }

        private ShOp02_TerrenoBosqueController NewController()
        {
            return new ShOp02_TerrenoBosqueController(_domain, _cues, _clock, _log);
        }

        private SurfaceWetnessCue Last => _seen[_seen.Count - 1];

        [Test]
        public void Controller_AshOnlyInCityTheme()
        {
            using ShOp02_TerrenoBosqueController controller = NewController();

            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Ash, 0.8f, 0.3f));
            Assert.That(Last.AshCover01, Is.EqualTo(0f), "ceniza en el bosque: no cubre");
            Assert.That(Last.Wetness01, Is.EqualTo(0.3f).Within(1e-5f));

            _domain.Publish(new WeatherChanged(LevelTheme.City, PrecipitationKind.Ash, 0.8f, 0.3f));
            Assert.That(Last.AshCover01, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(Last.RainIntensity01, Is.EqualTo(0f), "la ceniza no es lluvia");

            _domain.Publish(new WeatherChanged(LevelTheme.City, PrecipitationKind.Rain, 0.8f, 0.3f));
            Assert.That(Last.AshCover01, Is.EqualTo(0f), "lluvia en la ciudad: sin ceniza");
        }

        [Test]
        public void Controller_RainOnlyWhenRaining_AndWetnessPassesThrough()
        {
            using ShOp02_TerrenoBosqueController controller = NewController();

            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 0.6f, 0.45f));
            Assert.That(Last.RainIntensity01, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(Last.Wetness01, Is.EqualTo(0.45f).Within(1e-5f));

            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.None, 0f, 0.4f));
            Assert.That(Last.RainIntensity01, Is.EqualTo(0f));
            Assert.That(Last.Wetness01, Is.EqualTo(0.4f).Within(1e-5f), "sin lluvia el suelo sigue mojado hasta secarse");
        }

        [Test]
        public void Controller_DoesNotRepeatAnIdenticalCue()
        {
            using ShOp02_TerrenoBosqueController controller = NewController();

            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 0.5f));
            _domain.Publish(new WeatherChanged(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 0.5f));
            Assert.That(_seen.Count, Is.EqualTo(1));

            // Otro tema con el mismo resultado visible (lluvia no depende del tema): tampoco se repite.
            _domain.Publish(new WeatherChanged(LevelTheme.City, PrecipitationKind.Rain, 1f, 0.5f));
            Assert.That(_seen.Count, Is.EqualTo(1));
        }

        [Test]
        public void Controller_Dispose_ReleasesItsSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            ShOp02_TerrenoBosqueController controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 1));
            controller.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        [Test]
        public void Station_CameraLooksDownAtThePuddles_FichaStaysInFrontOfTheStage()
        {
            // Ola 5 (REV-A §2): la cámara sube y mira hacia abajo para ver los charcos de la franja baja del frente. La
            // ficha se ubica a 4,5 m de la cámara en horizontal (FichaLayout.PlaceFromCamera), así que con la cámara en
            // z = -7, como la estándar, su poste sigue delante de la tarima de 6 x 6 (z = -3) y no queda clavado en el terreno.
            Vector3 eye = ShOp02_TerrenoBosqueAssets.CameraEye;
            Vector3 look = ShOp02_TerrenoBosqueAssets.CameraTarget - eye;
            float pitch = Mathf.Atan2(-look.y, Mathf.Sqrt(look.x * look.x + look.z * look.z)) * Mathf.Rad2Deg;
            Assert.That(pitch, Is.InRange(15f, 30f), "mira hacia abajo, a los charcos");
            Assert.That(eye.y, Is.GreaterThan(2.5f), "más alta que la estándar (1,7 m), que los veía de canto");

            Vector2 plate = FichaLayout.PlateOffsetXZ(look.x, look.z, FichaPlacement.Standard);
            Assert.That(eye.z + plate.y, Is.LessThan(-2.95f), "el poste de la ficha queda en el borde delantero de la tarima");
        }

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new ShOp02_TerrenoBosqueScenario();
            scenario.Begin(NewContext());

            Assert.That(scenario.LastCueSeconds, Is.LessThan(10f));
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [Test]
        public void Scenario_WithWeather_WetWithRainAtCapture_AshAtTheEnd()
        {
            using var weather = new WeatherModel(_domain, _clock, WeatherSettings.CreateDefault());
            using ShOp02_TerrenoBosqueController controller = NewController();
            var scenario = new ShOp02_TerrenoBosqueScenario();
            scenario.Begin(NewContext());

            SurfaceWetnessCue atStart = default;
            SurfaceWetnessCue atCapture = default;
            const float dt = 1f / 30f;
            bool startTaken = false;
            bool captureTaken = false;
            while (_clock.Time < 9.8f - 1e-4f)
            {
                _clock.Advance(dt);
                scenario.Tick(_clock.Time, dt);
                weather.Tick(dt);
                if (!startTaken && _clock.Time >= 1.0f && _seen.Count > 0)
                {
                    atStart = Last;
                    startTaken = true;
                }

                if (!captureTaken && _clock.Time >= HeroSeconds)
                {
                    atCapture = Last;
                    captureTaken = true;
                }
            }

            Assert.That(startTaken && captureTaken, Is.True);
            Assert.That(atStart.Wetness01, Is.EqualTo(0f), "arranca seco");
            Assert.That(atStart.RainIntensity01, Is.EqualTo(0f));
            Assert.That(atCapture.RainIntensity01, Is.EqualTo(1f).Within(1e-4f), "en el héroe (5,5 s) llueve con intensidad 1");
            // Ola 5: la vista llega al cue en 0,5 s (con la humedad subiendo 0,35/s va ~0,17 detrás del modelo) y el grafo
            // tiene los charcos llenos desde Humedad 0,7 (PuddleFullWetness): con el modelo en 0,9 o más, lo mostrado pasa 0,7.
            Assert.That(atCapture.Wetness01, Is.GreaterThanOrEqualTo(0.9f), "y el suelo está empapado (charcos llenos)");
            float viewLag = WeatherSettings.CreateDefault().WetRatePerSecond * ShOp02_TerrenoBosqueAssets.ViewBlendSeconds;
            Assert.That(atCapture.Wetness01 - viewLag, Is.GreaterThan(ShOp02_TerrenoBosqueGraphs.PuddleFullWetness), "aun con el atraso de la vista");
            Assert.That(atCapture.AshCover01, Is.EqualTo(0f));
            Assert.That(Last.AshCover01, Is.EqualTo(0.8f).Within(1e-4f), "al final: ceniza de ciudad");
            Assert.That(Last.RainIntensity01, Is.EqualTo(0f), "y la lluvia se cortó");
            Assert.That(Last.Wetness01, Is.GreaterThan(0.3f), "el suelo se seca despacio");
            Assert.That(_log.Errors, Is.Empty);
        }

        private IScenarioContext NewContext()
        {
            var anchors = new FakeAnchors();
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1002), anchors, new FakeWorld(), 10f);
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName)
            {
                return Vector3.zero;
            }

            public bool Has(string anchorName)
            {
                return false;
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            private int _next;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                return new EntityId(++_next);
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
                _next = 0;
            }
        }
    }

    /// <summary>SH-OP-02 · grafo generado (necesita Unity y el grafo generado): fuera de Unity se ignora.</summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp02_TerrenoBosqueGraphTests
    {
        private const string FullPath = "Assets/E_VFX/Final/" + ShOp02_TerrenoBosqueGraphs.GraphPath;

        private SgReport _report;

        [OneTimeSetUp]
        public void LoadReport()
        {
            if (!UnityAvailable())
            {
                Assert.Ignore("Necesita Unity (lee el grafo importado).");
            }

            _report = Inspect();
        }

        [Test]
        public void Graph_UsesDotProductForSlope()
        {
            Assert.That(_report.NodeTypes, Has.Member("DotProductNode"), "la pendiente sale de Dot(normal, arriba)");
        }

        [Test]
        public void Graph_MatchesTheDeclaredChecks()
        {
            Assert.That(_report.Errors, Is.EqualTo(0), string.Join(" | ", _report.ErrorMessages));
            Assert.That(_report.VertexPositionConnected, Is.False, "vertexDisplacement: No");
            Assert.That(_report.NodeTypes, Has.Member("SineNode"), "trigonometry: Yes (a nivel del grafo)");
            Assert.That(_report.NodeTypes, Has.Member("DistanceNode"), "vectorOps: Yes");
            Assert.That(_report.SubGraphs, Is.GreaterThanOrEqualTo(2));
            Assert.That(_report.NamingViolations, Is.Empty);
            Assert.That(_report.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(_report.Groups, Is.EqualTo(7));
            Assert.That(_report.PropertyReferences, Is.SupersetOf(new[]
            {
                "_ColorBarro", "_ColorHojas", "_ColorPasto", "_ColorRoca", "_EscalaTextura", "_AlturaBarro", "_AlturaPasto",
                "_PendienteRoca", "_DurezaMezcla", "_ColorReflejo", "_ReflejoCielo", "_Humedad", "_IntensidadLluvia",
                "_CoberturaCeniza",
            }));
        }

        [Test]
        public void Graph_PuddlesReflectTheSky()
        {
            // Ola 5 (REV-A §2): la escena casi no refleja el cielo, así que el brillo de los charcos lo da el grafo
            // (Fresnel Effect a Emission); las gotas se arman con Fraction de la UV de celdas y Absolute de la distancia.
            Assert.That(_report.NodeTypes, Has.Member("FresnelNode"), "reflejo aproximado del cielo");
            Assert.That(_report.NodeTypes, Has.Member("FractionNode"), "celdas y vida de cada gota");
            Assert.That(_report.NodeTypes, Has.Member("AbsoluteNode"), "envolvente de los anillos");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static SgReport Inspect()
        {
            if (!File.Exists(FullPath))
            {
                Assert.Ignore("Todavía no se generó " + FullPath + ".");
            }

            return Sg.Inspect(FullPath);
        }

        private static bool UnityAvailable()
        {
            try
            {
                return ProbeUnity();
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ProbeUnity()
        {
            return !string.IsNullOrEmpty(Application.unityVersion);
        }
    }
}
