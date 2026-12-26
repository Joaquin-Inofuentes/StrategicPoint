// VFXFinal · A9 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// EX-04 · Trazadoras: controller (TracerSpawned -> TracerCue), cinemática pura del trazo y escenario completo con
    /// BallisticsModel en Hitscan (corren sin Unity, en VfxTestRunner).
    /// </summary>
    [TestFixture]
    [Category("Ex04_Trazadoras")]
    public sealed class Ex04_TrazadorasTests
    {
        private const float MaxLength = 2.5f;
        private const float Retract = 0.05f;

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private readonly List<TracerCue> _received = new List<TracerCue>();
        private readonly List<float> _receivedAt = new List<float>();
        private ISubscription _spy;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _received.Clear();
            _receivedAt.Clear();
            _spy = _cues.Subscribe<TracerCue>(OnTracerCue);
        }

        [TearDown]
        public void TearDown()
        {
            _spy.Dispose();
        }

        private void OnTracerCue(in TracerCue cue)
        {
            _received.Add(cue);
            _receivedAt.Add(_clock.Time);
        }

        private Ex04_TrazadorasController NewController()
        {
            return new Ex04_TrazadorasController(_domain, _cues, _clock, _log, Ex04_TrazadorasControllerSettings.CreateDefault());
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_TracerSpawned_PublishesTracerCueWithSameData()
        {
            using (NewController())
            {
                _domain.Publish(new TracerSpawned(new Vector3(1f, 1.5f, 0f), new Vector3(8f, 1.4f, 3f), 32f));
            }

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Origin, Is.EqualTo(new Vector3(1f, 1.5f, 0f)));
            Assert.That(_received[0].End, Is.EqualTo(new Vector3(8f, 1.4f, 3f)));
            Assert.That(_received[0].Speed, Is.EqualTo(32f).Within(1e-5f));
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void Controller_SkipsTooShortOrWithoutSpeed()
        {
            using (Ex04_TrazadorasController controller = NewController())
            {
                _domain.Publish(new TracerSpawned(Vector3.zero, new Vector3(0.1f, 0f, 0f), 30f));
                _domain.Publish(new TracerSpawned(Vector3.zero, new Vector3(5f, 0f, 0f), 0f));
                Assert.That(controller.SkippedCount, Is.EqualTo(2));
                Assert.That(controller.PublishedCount, Is.EqualTo(0));
            }

            Assert.That(_received, Is.Empty);
        }

        [Test]
        public void Controller_ScalesAndCapsSpeed()
        {
            Ex04_TrazadorasControllerSettings settings = Ex04_TrazadorasControllerSettings.CreateDefault();
            settings.SpeedScale = 0.5f;
            settings.MaxSpeed = 100f;
            using (new Ex04_TrazadorasController(_domain, _cues, _clock, _log, settings))
            {
                _domain.Publish(new TracerSpawned(Vector3.zero, new Vector3(10f, 0f, 0f), 60f));
                _domain.Publish(new TracerSpawned(Vector3.zero, new Vector3(10f, 0f, 0f), 900f));
            }

            Assert.That(_received.Count, Is.EqualTo(2));
            Assert.That(_received[0].Speed, Is.EqualTo(30f).Within(1e-4f));
            Assert.That(_received[1].Speed, Is.EqualTo(100f).Within(1e-4f));
        }

        [Test]
        public void Controller_ZeroSettings_UseDefaults()
        {
            using (Ex04_TrazadorasController controller = new Ex04_TrazadorasController(_domain, _cues, _clock, _log, default))
            {
                Ex04_TrazadorasControllerSettings defaults = Ex04_TrazadorasControllerSettings.CreateDefault();
                Assert.That(controller.Settings.SpeedScale, Is.EqualTo(defaults.SpeedScale));
                Assert.That(controller.Settings.MaxSpeed, Is.EqualTo(defaults.MaxSpeed));
            }
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            Ex04_TrazadorasController controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 1));
            controller.Dispose();
            controller.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
            _domain.Publish(new TracerSpawned(Vector3.zero, new Vector3(5f, 0f, 0f), 30f));
            Assert.That(_received, Is.Empty);
        }

        // ------------------------------------------------------------------ cinemática del trazo (aceptación a)

        [Test]
        public void Streak_HeadReachesEndAtDistanceOverSpeed()
        {
            const float distance = 6.77f;
            const float speed = 32f;
            float arrival = distance / speed;
            const float frame = 1f / 30f;

            bool done = TracerStreakView.Evaluate(distance, speed, MaxLength, Retract, arrival - frame, out _, out float headBefore, out _);
            Assert.That(done, Is.False);
            Assert.That(headBefore, Is.LessThan(distance));
            Assert.That(headBefore, Is.EqualTo(distance - frame * speed).Within(1e-3f));

            TracerStreakView.Evaluate(distance, speed, MaxLength, Retract, arrival, out _, out float headAt, out _);
            Assert.That(headAt, Is.EqualTo(distance).Within(1e-4f));

            TracerStreakView.Evaluate(distance, speed, MaxLength, Retract, arrival + frame * 0.5f, out _, out float headAfter, out _);
            Assert.That(headAfter, Is.EqualTo(distance).Within(1e-4f), "la cabeza nunca pasa el fin (aceptación b)");
        }

        [Test]
        public void Streak_LengthIsMinOfMaxLengthAndTraveled()
        {
            TracerStreakView.Evaluate(10f, 20f, MaxLength, Retract, 0.05f, out float tail1, out float head1, out _);
            Assert.That(head1 - tail1, Is.EqualTo(1f).Within(1e-4f), "1 m recorrido: largo 1");
            Assert.That(tail1, Is.EqualTo(0f));

            TracerStreakView.Evaluate(10f, 20f, MaxLength, Retract, 0.3f, out float tail2, out float head2, out float intensity);
            Assert.That(head2, Is.EqualTo(6f).Within(1e-4f));
            Assert.That(head2 - tail2, Is.EqualTo(MaxLength).Within(1e-4f), "6 m recorridos: largo tope");
            Assert.That(intensity, Is.EqualTo(1f));
        }

        [Test]
        public void Streak_RetractsInTailSecondsAndFinishes()
        {
            const float distance = 5f;
            const float speed = 25f;
            float arrival = distance / speed;

            bool mid = TracerStreakView.Evaluate(distance, speed, MaxLength, Retract, arrival + Retract * 0.5f,
                out float tail, out float head, out float intensity);
            Assert.That(mid, Is.False);
            Assert.That(head, Is.EqualTo(distance).Within(1e-4f));
            Assert.That(head - tail, Is.EqualTo(MaxLength * 0.5f).Within(1e-3f));
            Assert.That(intensity, Is.EqualTo(0.5f).Within(1e-3f));

            bool end = TracerStreakView.Evaluate(distance, speed, MaxLength, Retract, arrival + Retract + 1e-4f,
                out _, out _, out float finalIntensity);
            Assert.That(end, Is.True);
            Assert.That(finalIntensity, Is.EqualTo(0f));
        }

        [Test]
        public void Streak_InvalidInput_FinishesImmediately()
        {
            Assert.That(TracerStreakView.Evaluate(5f, 0f, MaxLength, Retract, 0.1f, out _, out _, out _), Is.True);
            Assert.That(TracerStreakView.Evaluate(0f, 30f, MaxLength, Retract, 0.1f, out _, out _, out _), Is.True);
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_LastCueFitsLoop_AndFiresFifteenShots()
        {
            var scenario = new Ex04_TrazadorasScenario();
            var anchors = new Anchors();
            var world = new World(anchors);
            int shots = 0;
            using (_domain.Subscribe<ShotFired>((in ShotFired s) => shots++))
            {
                scenario.Begin(NewContext(anchors, world));
                Assert.That(scenario.LastCueSeconds, Is.LessThan(4f));
                Assert.That(scenario.FitsInLoop, Is.True);
                Assert.That(scenario.CueCount, Is.EqualTo(15));
                scenario.Tick(4f, 4f);
            }

            Assert.That(shots, Is.EqualTo(15));
        }

        [Test]
        public void Scenario_WithHitscanBallistics_TracersEndOnPlate_AndThreeFlyAtCapture()
        {
            var anchors = new Anchors();
            var world = new World(anchors);
            var scheduler = new Scheduler(_clock, _log);
            BallisticsSettings settings = BallisticsSettings.CreateDefault();
            settings.Mode = BallisticsMode.Hitscan;
            settings.TracerEvery = 1;
            settings.MaxDistance = 30f;
            using (new BallisticsModel(_domain, world, settings))
            using (NewController())
            {
                var scenario = new Ex04_TrazadorasScenario();
                scenario.Begin(new ScenarioContext(_domain, _clock, scheduler, new XorShiftRandom(1027), anchors, world, 4f));
                const float dt = 1f / 120f;
                for (float t = 0f; t < 4f; t += dt)
                {
                    _clock.Advance(dt);
                    scheduler.Tick(dt);
                    scenario.Tick(_clock.Time, dt);
                }
            }

            Assert.That(_received.Count, Is.EqualTo(15), "una trazadora por disparo (TracerEvery = 1)");
            Vector3 plate = anchors.Position(Ex04_TrazadorasScenario.PlateAnchor);
            int inFlight = 0;
            for (int i = 0; i < _received.Count; i++)
            {
                TracerCue cue = _received[i];
                Assert.That(Vector3.Distance(cue.End, plate), Is.EqualTo(Ex04_TrazadorasScenario.PlateRadius).Within(0.02f),
                    "el fin es el borde de la placa");
                float distance = Vector3.Distance(cue.Origin, cue.End);
                bool done = TracerStreakView.Evaluate(distance, cue.Speed, MaxLength, Retract, 1.6f - _receivedAt[i],
                    out float tail, out float head, out _);
                if (_receivedAt[i] <= 1.6f && !done && head - tail > 0.5f)
                {
                    inFlight++;
                }

                bool finishedByEnd = TracerStreakView.Evaluate(distance, cue.Speed, MaxLength, Retract, 3.8f - _receivedAt[i],
                    out _, out _, out _);
                Assert.That(finishedByEnd, Is.True, "a 3,8 s (captura final) no queda ningún trazo");
            }

            Assert.That(inFlight, Is.GreaterThanOrEqualTo(3), "a 1,6 s (captura) vuelan tres trazos de más de medio metro");
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void GraphBuilder_UsesTheSeedPathAndCode()
        {
            var builder = new Ex04_TrazadorasGraphs();
            Assert.That(builder.EffectCode, Is.EqualTo("EX-04"));
            Assert.That(Ex04_TrazadorasGraphs.GraphPath, Is.EqualTo("Shaders/EX-04_Trazadora.shadergraph"));
            Assert.That(new Ex04_TrazadorasAssets().Order, Is.EqualTo(100));
        }

        private ScenarioContext NewContext(Anchors anchors, World world)
        {
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1027), anchors, world, 4f);
        }

        // ------------------------------------------------------------------ dobles

        /// <summary>Anclas de la estación de EX-04 (mundo = local: estación en el origen).</summary>
        private sealed class Anchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName)
            {
                switch (anchorName)
                {
                    case Ex04_TrazadorasScenario.MuzzleAnchor: return Ex04_TrazadorasAssets.MuzzleLocal;
                    case Ex04_TrazadorasScenario.PlateAnchor: return Ex04_TrazadorasAssets.PlateCenterLocal;
                    default: return Vector3.zero;
                }
            }

            public bool Has(string anchorName)
            {
                return anchorName == Ex04_TrazadorasScenario.MuzzleAnchor || anchorName == Ex04_TrazadorasScenario.PlateAnchor;
            }
        }

        /// <summary>Mundo mínimo: entidades esféricas en las anclas y raycast contra ellas (como MockWorld, sin suelo).</summary>
        private sealed class World : IMockWorld, ISpatialQuery
        {
            private readonly Anchors _anchors;
            private readonly List<Vector3> _positions = new List<Vector3>();
            private readonly List<float> _radii = new List<float>();

            public World(Anchors anchors)
            {
                _anchors = anchors;
            }

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                _positions.Add(_anchors.Position(anchorName));
                _radii.Add(radius);
                return new EntityId(_positions.Count);
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return id.Value >= 1 && id.Value <= _positions.Count ? _positions[id.Value - 1] : Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
                _positions.Clear();
                _radii.Clear();
            }

            public int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer)
            {
                return 0;
            }

            public RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance)
            {
                Vector3 dir = direction.normalized;
                for (int i = 0; i < _positions.Count; i++)
                {
                    Vector3 oc = origin - _positions[i];
                    float b = Vector3.Dot(oc, dir);
                    float c = Vector3.Dot(oc, oc) - _radii[i] * _radii[i];
                    float disc = b * b - c;
                    if (disc < 0f)
                    {
                        continue;
                    }

                    float t = -b - Mathf.Sqrt(disc);
                    if (t >= 0f && t <= maxDistance)
                    {
                        Vector3 point = origin + dir * t;
                        return new RayHit(true, point, (point - _positions[i]).normalized, SurfaceKind.Metal, new EntityId(i + 1), t);
                    }
                }

                return default;
            }
        }
    }
}
