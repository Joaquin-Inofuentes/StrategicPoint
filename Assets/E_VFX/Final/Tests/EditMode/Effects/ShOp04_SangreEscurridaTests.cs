// VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): segundo disparo a 2,5 s, el maniquí no muere
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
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
    /// SH-OP-04 (sangre escurrida): controller, curvas de la vista y escenario, sin Unity (corren en VfxTestRunner).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp04_SangreEscurridaTests
    {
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

        // ---------------------------------------------------------------- controller

        [Test]
        public void Controller_RaycastsBehindVictim()
        {
            var world = new A2FakeWorld(new A2FakeAnchors());
            EntityId victim = world.AddEntityAt(EntityKind.Soldier, "Soldado", new Vector3(0f, 1.6f, 0f), 0.3f);
            EntityId wall = world.AddEntityAt(EntityKind.Prop, "Pared", new Vector3(0f, 1.6f, 2.25f), 0.25f);
            var received = new List<BloodDripCue>();
            using var controller = NewController(world);
            using ISubscription sub = _cues.Subscribe<BloodDripCue>((in BloodDripCue c) => received.Add(c));

            var point = new Vector3(0f, 1.6f, -0.11f);
            _domain.Publish(new DamageApplied(victim, EntityKind.Soldier, 25f, 1f, 0.75f, DamageKind.Bullet, point, Vector3.forward));

            Assert.That(received.Count, Is.EqualTo(2), "uno para la víctima y otro para la pared de atrás");
            Assert.That(received[0].Target, Is.EqualTo(victim));
            Assert.That(received[0].WorldPoint, Is.EqualTo(point));
            Assert.That(received[0].Normal.z, Is.EqualTo(-1f).Within(1e-5f), "la herida mira al tirador");
            Assert.That(received[0].Amount01, Is.EqualTo(0.5f).Within(1e-5f), "25 / 50");
            Assert.That(received[1].Target, Is.EqualTo(wall));
            Assert.That(received[1].WorldPoint.z, Is.EqualTo(2f).Within(1e-3f), "toca la esfera de la pared en su frente");
            Assert.That(received[1].Amount01, Is.EqualTo(0.5f * ShOp04_SangreEscurridaControllerSettings.DefaultSurfaceAmountScale).Within(1e-5f));
        }

        [Test]
        public void Controller_SurfaceOutOfRange_OnlyVictimBleeds()
        {
            var world = new A2FakeWorld(new A2FakeAnchors());
            EntityId victim = world.AddEntityAt(EntityKind.Enemy, "Soldado", Vector3.zero, 0.3f);
            world.AddEntityAt(EntityKind.Prop, "Pared", new Vector3(0f, 0f, 6f), 0.25f);
            int count = 0;
            using var controller = NewController(world);
            using ISubscription sub = _cues.Subscribe<BloodDripCue>((in BloodDripCue c) => count++);

            _domain.Publish(new DamageApplied(victim, EntityKind.Enemy, 10f, 1f, 0.9f, DamageKind.Explosion, Vector3.zero, Vector3.forward));

            Assert.That(count, Is.EqualTo(1), "la pared está a más de 4 m");
        }

        [Test]
        public void Controller_GroundHit_DoesNotStainScenery()
        {
            var world = new A2FakeWorld(new A2FakeAnchors()) { GroundY = 0f };
            EntityId victim = world.AddEntityAt(EntityKind.Soldier, "Soldado", new Vector3(0f, 1f, 0f), 0.3f);
            int count = 0;
            using var controller = NewController(world);
            using ISubscription sub = _cues.Subscribe<BloodDripCue>((in BloodDripCue c) => count++);

            _domain.Publish(new DamageApplied(victim, EntityKind.Soldier, 10f, 1f, 0.9f, DamageKind.Bullet,
                new Vector3(0f, 1f, 0f), new Vector3(0f, -1f, 1f).normalized));

            Assert.That(count, Is.EqualTo(1), "el rayo toca el suelo (sin entidad): no hay segundo cue");
        }

        [TestCase(EntityKind.Destructible)]
        [TestCase(EntityKind.Prop)]
        [TestCase(EntityKind.Flammable)]
        public void Controller_IgnoresThingsThatDoNotBleed(EntityKind kind)
        {
            int count = 0;
            using var controller = NewController(null);
            using ISubscription sub = _cues.Subscribe<BloodDripCue>((in BloodDripCue c) => count++);

            _domain.Publish(new DamageApplied(new EntityId(3), kind, 30f, 1f, 0.7f, DamageKind.Bullet, Vector3.zero, Vector3.forward));

            Assert.That(count, Is.EqualTo(0));
        }

        [TestCase(DamageKind.Fire)]
        [TestCase(DamageKind.Fall)]
        [TestCase(DamageKind.Melee)]
        public void Controller_IgnoresDamageKindsThatDoNotSplash(DamageKind kind)
        {
            int count = 0;
            using var controller = NewController(null);
            using ISubscription sub = _cues.Subscribe<BloodDripCue>((in BloodDripCue c) => count++);

            _domain.Publish(new DamageApplied(new EntityId(3), EntityKind.Soldier, 30f, 1f, 0.7f, kind, Vector3.zero, Vector3.forward));

            Assert.That(count, Is.EqualTo(0));
        }

        [TestCase(5f, 0.35f)]
        [TestCase(25f, 0.5f)]
        [TestCase(50f, 1f)]
        [TestCase(200f, 1f)]
        public void Controller_AmountFromDamage(float damage, float expected)
        {
            using var controller = NewController(null);
            Assert.That(controller.AmountFor(damage), Is.EqualTo(expected).Within(1e-5f));
        }

        [Test]
        public void Controller_ZeroSettings_FallBackToDefaults()
        {
            using var controller = new ShOp04_SangreEscurridaController(_domain, _cues, _clock, _log, null, default);
            Assert.That(controller.Settings.RayDistance, Is.EqualTo(ShOp04_SangreEscurridaControllerSettings.DefaultRayDistance));
            Assert.That(controller.Settings.ReferenceDamage, Is.EqualTo(ShOp04_SangreEscurridaControllerSettings.DefaultReferenceDamage));
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            var controller = NewController(null);
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 1));
            controller.Dispose();
            controller.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        // ---------------------------------------------------------------- curvas de la vista

        [Test]
        public void View_DripGrowsThenDries()
        {
            const float drip = ShOp04_SangreEscurridaCurves.DefaultDripSeconds;
            const float dry = ShOp04_SangreEscurridaCurves.DefaultDrySeconds;
            Assert.That(ShOp04_SangreEscurridaCurves.Drip01(0f, drip), Is.EqualTo(0f));
            Assert.That(ShOp04_SangreEscurridaCurves.Drip01(1f, drip), Is.LessThan(0.3f), "aceptación (a): a 1 s, menos de 30 %");
            Assert.That(ShOp04_SangreEscurridaCurves.Drip01(5f, drip), Is.GreaterThanOrEqualTo(0.8f), "aceptación (a): a 5 s, 80 % o más");
            Assert.That(ShOp04_SangreEscurridaCurves.Drip01(drip + 1f, drip), Is.EqualTo(1f));

            Assert.That(ShOp04_SangreEscurridaCurves.Dry01(drip * 0.5f, drip, dry), Is.EqualTo(0f), "no seca mientras escurre");
            Assert.That(ShOp04_SangreEscurridaCurves.Dry01(drip + dry * 0.5f, drip, dry), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(ShOp04_SangreEscurridaCurves.Dry01(drip + dry * 2f, drip, dry), Is.EqualTo(1f));

            float previous = -1f;
            for (int i = 0; i <= 100; i++)
            {
                float t = (drip + dry) * i / 100f;
                float value = ShOp04_SangreEscurridaCurves.Drip01(t, drip) + ShOp04_SangreEscurridaCurves.Dry01(t, drip, dry);
                Assert.That(value, Is.GreaterThanOrEqualTo(previous), "monótono");
                previous = value;
            }
        }

        [Test]
        public void View_MergeRadius_DecidesIfAHitRestarts()
        {
            Assert.That(ShOp04_SangreEscurridaCurves.Merges(0.1f, 0.25f), Is.True);
            Assert.That(ShOp04_SangreEscurridaCurves.Merges(0.4f, 0.25f), Is.False);
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            using var harness = A2Harness.ForShOp04();
            var scenario = new ShOp04_SangreEscurridaScenario();
            harness.Begin(scenario, 8f);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(8f));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueCount, Is.EqualTo(3));
        }

        [Test]
        public void Scenario_StainsChestThenLeftWallThenRightWall()
        {
            using var harness = A2Harness.ForShOp04();
            harness.Install(h => new VitalsModel(h.Domain, VitalsSettings.CreateDefault()));
            harness.Install(h => new ShOp04_SangreEscurridaController(h.Domain, h.Cues, h.Clock, h.Log, h.World,
                ShOp04_SangreEscurridaControllerSettings.CreateDefault()));
            var drips = new List<(float time, BloodDripCue cue)>();
            int deaths = 0;
            using ISubscription sub = harness.Cues.Subscribe<BloodDripCue>((in BloodDripCue c) => drips.Add((harness.Clock.Time, c)));
            using ISubscription subDied = harness.Domain.Subscribe<EntityDied>((in EntityDied e) => deaths++);

            var scenario = new ShOp04_SangreEscurridaScenario();
            harness.Begin(scenario, 8f);
            harness.RunUntil(scenario, 7.9f);

            Assert.That(deaths, Is.EqualTo(0), "ola 5: dos disparos de 40 contra 200 de vida; el maniquí sigue en pie");

            EntityId left = harness.World.IdOf(ShOp04_SangreEscurridaScenario.LeftWallAnchor);
            EntityId right = harness.World.IdOf(ShOp04_SangreEscurridaScenario.RightWallAnchor);
            Assert.That(drips.Count, Is.EqualTo(4), "dos disparos x (pecho + panel)");
            Assert.That(drips[0].cue.Target, Is.EqualTo(scenario.Soldier));
            Assert.That(drips[0].time, Is.EqualTo(1f).Within(0.06f));
            Assert.That(drips[1].cue.Target, Is.EqualTo(left));
            Assert.That(drips[2].cue.Target, Is.EqualTo(scenario.Soldier));
            Assert.That(drips[2].time, Is.EqualTo(ShOp04_SangreEscurridaScenario.SecondShotAt).Within(0.06f), "ola 5: 2,5 s");
            Assert.That(drips[3].cue.Target, Is.EqualTo(right));
            Assert.That(Vector3.Distance(drips[1].cue.WorldPoint, harness.Anchors.Position("ImpactoIzq")), Is.LessThan(0.01f),
                "el rayo toca la pared en el punto de impacto planeado");
            Assert.That(_log.Errors, Is.Empty);
            Assert.That(harness.Log.Errors, Is.Empty);
        }

        private ShOp04_SangreEscurridaController NewController(ISpatialQuery spatial)
        {
            return new ShOp04_SangreEscurridaController(_domain, _cues, _clock, _log, spatial,
                ShOp04_SangreEscurridaControllerSettings.CreateDefault());
        }
    }

    // ==================================================================== apoyo compartido por los tests de A2

    /// <summary>Anclas con nombre (posiciones de mundo) para escenarios en tests puros.</summary>
    internal sealed class A2FakeAnchors : IStationAnchors
    {
        private readonly Dictionary<string, Vector3> _anchors = new Dictionary<string, Vector3>(StringComparer.Ordinal);

        public Vector3 Center => Position("Centro");

        public Vector3 Forward { get; set; } = Vector3.forward;

        public A2FakeAnchors Set(string name, Vector3 position)
        {
            _anchors[name] = position;
            return this;
        }

        public Vector3 Position(string anchorName)
        {
            return anchorName != null && _anchors.TryGetValue(anchorName, out Vector3 p) ? p : Vector3.zero;
        }

        public bool Has(string anchorName)
        {
            return anchorName != null && _anchors.ContainsKey(anchorName);
        }
    }

    /// <summary>Mundo de prueba: entidades esféricas y suelo plano, mismo algoritmo de rayo que MockWorld.</summary>
    internal sealed class A2FakeWorld : IMockWorld, ISpatialQuery
    {
        private readonly A2FakeAnchors _anchors;
        private readonly List<(EntityId id, EntityKind kind, string key, Vector3 position, float radius)> _entities =
            new List<(EntityId, EntityKind, string, Vector3, float)>();
        private int _next;

        public A2FakeWorld(A2FakeAnchors anchors)
        {
            _anchors = anchors;
        }

        /// <summary>Altura del suelo en mundo; NaN = sin suelo.</summary>
        public float GroundY { get; set; } = float.NaN;

        public int Count => _entities.Count;

        public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
        {
            return AddEntityAt(kind, anchorName, _anchors.Position(anchorName), radius);
        }

        public EntityId AddEntityAt(EntityKind kind, string key, Vector3 position, float radius)
        {
            var id = new EntityId(++_next);
            _entities.Add((id, kind, key, position, radius > 0f ? radius : 0.5f));
            return id;
        }

        public EntityId IdOf(string key)
        {
            for (int i = 0; i < _entities.Count; i++)
            {
                if (_entities[i].key == key)
                {
                    return _entities[i].id;
                }
            }

            return EntityId.None;
        }

        public void SetGround(SurfaceKind surface, float height)
        {
            GroundY = height;
        }

        public void SetSurfaceAt(string anchorName, SurfaceKind surface)
        {
        }

        public Vector3 PositionOf(EntityId id)
        {
            for (int i = 0; i < _entities.Count; i++)
            {
                if (_entities[i].id == id)
                {
                    return _entities[i].position;
                }
            }

            return Vector3.zero;
        }

        public void SetPosition(EntityId id, Vector3 worldPosition)
        {
            for (int i = 0; i < _entities.Count; i++)
            {
                if (_entities[i].id == id)
                {
                    var e = _entities[i];
                    _entities[i] = (e.id, e.kind, e.key, worldPosition, e.radius);
                }
            }
        }

        public void Clear()
        {
            _entities.Clear();
            _next = 0;
        }

        public int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer)
        {
            int count = 0;
            for (int i = 0; i < _entities.Count && buffer != null && count < buffer.Length; i++)
            {
                float d = Vector3.Distance(center, _entities[i].position);
                if (d <= radius + _entities[i].radius)
                {
                    buffer[count++] = new SpatialHit(_entities[i].id, _entities[i].kind, _entities[i].position, d);
                }
            }

            return count;
        }

        public RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance)
        {
            float length = direction.magnitude;
            if (!(length > 1e-6f) || !(maxDistance > 0f))
            {
                return default;
            }

            Vector3 dir = direction / length;
            float best = float.PositiveInfinity;
            int bestIndex = -1;
            for (int i = 0; i < _entities.Count; i++)
            {
                Vector3 oc = origin - _entities[i].position;
                float b = Vector3.Dot(oc, dir);
                float c = Vector3.Dot(oc, oc) - _entities[i].radius * _entities[i].radius;
                float disc = b * b - c;
                if (disc < 0f)
                {
                    continue;
                }

                float root = Mathf.Sqrt(disc);
                float t = -b - root;
                if (t < 0f)
                {
                    t = -b + root;
                }

                if (t >= 0f && t <= maxDistance && t < best)
                {
                    best = t;
                    bestIndex = i;
                }
            }

            bool ground = false;
            if (!float.IsNaN(GroundY) && dir.y < -1e-6f)
            {
                float t = (GroundY - origin.y) / dir.y;
                if (t >= 0f && t <= maxDistance && t < best)
                {
                    best = t;
                    ground = true;
                }
            }

            if (ground)
            {
                return new RayHit(true, origin + dir * best, Vector3.up, SurfaceKind.Concrete, EntityId.None, best);
            }

            if (bestIndex >= 0)
            {
                Vector3 point = origin + dir * best;
                Vector3 normal = (point - _entities[bestIndex].position).normalized;
                return new RayHit(true, point, normal, SurfaceKind.Flesh, _entities[bestIndex].id, best);
            }

            return default;
        }
    }

    /// <summary>
    /// Ámbito puro para correr un escenario con modelos y controllers reales: buses, reloj manual, planificador, azar,
    /// anclas y mundo de prueba. Paso fijo: reloj -> planificador -> tickables -> escenario (como StationRoot).
    /// </summary>
    internal sealed class A2Harness : IDisposable
    {
        private readonly List<IDisposable> _owned = new List<IDisposable>();
        private readonly List<ITickable> _tickables = new List<ITickable>();
        private readonly Scheduler _scheduler;

        public A2Harness(A2FakeAnchors anchors, int seed = 1234)
        {
            Log = new ListLog();
            Domain = new DomainBus(Log);
            Cues = new CueBus(Log);
            Clock = new ManualClock();
            _scheduler = new Scheduler(Clock, Log);
            Random = new XorShiftRandom(seed);
            Anchors = anchors;
            World = new A2FakeWorld(anchors);
        }

        public ListLog Log { get; }

        public DomainBus Domain { get; }

        public CueBus Cues { get; }

        public ManualClock Clock { get; }

        public IScheduler Scheduler => _scheduler;

        public IRandom Random { get; }

        public A2FakeAnchors Anchors { get; }

        public A2FakeWorld World { get; }

        /// <summary>Anclas de la estación de SH-OP-04 tal como las arma su builder (tarima: piso a 0,3).</summary>
        public static A2Harness ForShOp04()
        {
            var chestCenter = new Vector3(0f, 1.6f, 0.25f);
            var chestFront = new Vector3(-0.03f, 1.62f, 0.14f);
            var impactLeft = new Vector3(-0.85f, 2.05f, 1.7f);
            var impactRight = new Vector3(1.05f, 1.9f, 1.7f);
            var anchors = new A2FakeAnchors()
                .Set("Centro", new Vector3(0f, 0.3f, 0f))
                .Set(ShOp04_SangreEscurridaScenario.SoldierAnchor, chestCenter)
                .Set(ShOp04_SangreEscurridaScenario.ChestAnchor, chestFront)
                .Set("ImpactoIzq", impactLeft)
                .Set("ImpactoDer", impactRight)
                .Set(ShOp04_SangreEscurridaScenario.LeftWallAnchor, impactLeft + (impactLeft - chestFront).normalized * ShOp04_SangreEscurridaScenario.WallRadius)
                .Set(ShOp04_SangreEscurridaScenario.RightWallAnchor, impactRight + (impactRight - chestFront).normalized * ShOp04_SangreEscurridaScenario.WallRadius);
            var harness = new A2Harness(anchors);
            harness.World.GroundY = 0.3f;
            return harness;
        }

        public T Install<T>(Func<A2Harness, T> create) where T : IDisposable
        {
            T item = create(this);
            _owned.Add(item);
            if (item is ITickable tickable)
            {
                _tickables.Add(tickable);
            }

            return item;
        }

        public void Begin(IShowcaseScenario scenario, float loopSeconds)
        {
            scenario.Begin(new ScenarioContext(Domain, Clock, _scheduler, Random, Anchors, World, loopSeconds));
            scenario.Tick(0f, 0f);
        }

        /// <summary>Avanza en pasos de <paramref name="step"/> hasta <paramref name="until"/> segundos de la vuelta.</summary>
        public void RunUntil(IShowcaseScenario scenario, float until, float step = 1f / 30f)
        {
            while (Clock.Time < until - 1e-5f)
            {
                Step(scenario, Mathf.Min(step, until - Clock.Time));
            }
        }

        public void Step(IShowcaseScenario scenario, float dt)
        {
            Clock.Advance(dt);
            _scheduler.Tick(dt);
            for (int i = 0; i < _tickables.Count; i++)
            {
                _tickables[i].Tick(dt);
            }

            scenario?.Tick(Clock.Time, dt);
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
    }
}
