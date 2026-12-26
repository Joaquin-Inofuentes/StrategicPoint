// VFXFinal · A4 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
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
    /// SH-TR-02 sin Unity: controller (etapa -> GlassCrackCue, balas, sin retroceso), cadena completa con el
    /// DestructibleModel del escenario, escenario dentro del loop, cuentas de la vista y datos de la malla que lee el grafo.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr02_VidrioRotoTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<GlassCrackCue> _received;
        private ISubscription _subscription;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _received = new List<GlassCrackCue>();
            _subscription = _cues.Subscribe<GlassCrackCue>(OnCue);
        }

        [TearDown]
        public void TearDown()
        {
            _subscription.Dispose();
        }

        [Test]
        public void Controller_MapsStageToGlassCrack()
        {
            using var controller = NewController();
            var glass = new EntityId(7);

            _domain.Publish(Stage(glass, 1, 3, 0.4f, SurfaceKind.Glass));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Target, Is.EqualTo(glass));
            Assert.That(_received[0].Crack01, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(_received[0].Shatter, Is.False);
        }

        [Test]
        public void Controller_LastStage_Shatters()
        {
            using var controller = NewController();
            var glass = new EntityId(7);

            _domain.Publish(Stage(glass, 2, 3, 0f, SurfaceKind.Glass));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Shatter, Is.True);
            Assert.That(_received[0].Crack01, Is.EqualTo(1f));
        }

        [Test]
        public void Controller_IgnoresOtherMaterials()
        {
            using var controller = NewController();

            _domain.Publish(Stage(new EntityId(3), 1, 4, 0.5f, SurfaceKind.Concrete));

            Assert.That(_received, Is.Empty);
        }

        [Test]
        public void Controller_CrackNeverGoesBack_AndIgnoresAfterShatter()
        {
            using var controller = NewController();
            var glass = new EntityId(9);

            _domain.Publish(Stage(glass, 1, 3, 0.3f, SurfaceKind.Glass));   // 0,7
            _domain.Publish(Stage(glass, 1, 3, 0.6f, SurfaceKind.Glass));   // bajaría a 0,4: no se publica
            _domain.Publish(Stage(glass, 2, 3, 0f, SurfaceKind.Glass));     // estalla
            _domain.Publish(Stage(glass, 2, 3, 0f, SurfaceKind.Glass));     // ya estalló

            Assert.That(_received.Count, Is.EqualTo(2));
            Assert.That(_received[0].Crack01, Is.EqualTo(0.7f).Within(1e-5f));
            Assert.That(_received[1].Shatter, Is.True);
        }

        [Test]
        public void Controller_BulletOnGlass_AddsSmallStep_WithoutShatter()
        {
            ShTr02_VidrioRotoControllerSettings settings = ShTr02_VidrioRotoControllerSettings.CreateDefault();
            using var controller = NewController(settings);
            var glass = new EntityId(4);

            _domain.Publish(new BulletImpactResolved(Vector3.one, Vector3.back, SurfaceKind.Glass, glass, Vector3.forward));
            _domain.Publish(new BulletImpactResolved(Vector3.one, Vector3.back, SurfaceKind.Wood, glass, Vector3.forward));
            _domain.Publish(new BulletImpactResolved(Vector3.one, Vector3.back, SurfaceKind.Glass, EntityId.None, Vector3.forward));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Crack01, Is.EqualTo(settings.BulletCrackStep).Within(1e-5f));
            Assert.That(_received[0].Shatter, Is.False);
            Assert.That(controller.LastCrackOf(glass), Is.EqualTo(settings.BulletCrackStep).Within(1e-5f));
        }

        [Test]
        public void Controller_DirectionIsNormalized()
        {
            using var controller = NewController();

            _domain.Publish(new DestructibleStageChanged(new EntityId(2), 1, 3, 0.5f, SurfaceKind.Glass, Vector3.zero,
                new Vector3(0f, 0f, 5f), DamageKind.Bullet));

            Assert.That(_received[0].Direction.magnitude, Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Settings_ResolveZeroesToDefaults()
        {
            ShTr02_VidrioRotoControllerSettings resolved = default(ShTr02_VidrioRotoControllerSettings).Resolved();
            ShTr02_VidrioRotoControllerSettings defaults = ShTr02_VidrioRotoControllerSettings.CreateDefault();

            Assert.That(resolved.BulletCrackStep, Is.EqualTo(defaults.BulletCrackStep));
            Assert.That(resolved.BulletCrackMax, Is.EqualTo(defaults.BulletCrackMax));
            Assert.That(resolved.MinChange, Is.EqualTo(defaults.MinChange));
        }

        [Test]
        public void Chain_ScenarioDamage_WithPublishOnEveryHit_CracksTwiceThenShatters()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.PublishOnEveryHit = true;
            using var model = new DestructibleModel(_domain, settings);
            using var controller = NewController();
            var glass = new EntityId(1);
            Vector3 point = new Vector3(0.35f, 1.75f, 0.6f);

            _domain.Publish(new DestructibleRegistered(glass, SurfaceKind.Glass, ShTr02_VidrioRotoScenario.MaxHealth,
                ShTr02_VidrioRotoScenario.StageCount, point));
            Damage(glass, ShTr02_VidrioRotoScenario.BulletDamage, DamageKind.Bullet, point);
            Damage(glass, ShTr02_VidrioRotoScenario.BulletDamage, DamageKind.Bullet, point);
            Damage(glass, ShTr02_VidrioRotoScenario.ExplosionDamage, DamageKind.Explosion, point);

            Assert.That(_received.Count, Is.EqualTo(3), "dos balas y la explosión");
            Assert.That(_received[0].Crack01, Is.EqualTo(1f / 3f).Within(1e-4f));
            Assert.That(_received[1].Crack01, Is.EqualTo(2f / 3f).Within(1e-4f));
            Assert.That(_received[0].Shatter || _received[1].Shatter, Is.False);
            Assert.That(_received[2].Shatter, Is.True);
            Assert.That(_received[0].WorldPoint, Is.EqualTo(point));
        }

        [Test]
        public void Chain_WithoutPublishOnEveryHit_FirstBulletIsSilent()
        {
            using var model = new DestructibleModel(_domain, DestructibleSettings.CreateDefault());
            using var controller = NewController();
            var glass = new EntityId(1);

            _domain.Publish(new DestructibleRegistered(glass, SurfaceKind.Glass, 30f, 3, Vector3.zero));
            Damage(glass, 10f, DamageKind.Bullet, Vector3.zero);

            Assert.That(_received, Is.Empty, "por eso la estación usa su copia del Destructible con PublishOnEveryHit");
        }

        [Test]
        public void Scenario_FitsInLoop_AndPublishesInOrder()
        {
            var scenario = new ShTr02_VidrioRotoScenario();
            var world = new FakeWorld();
            var anchors = new FakeAnchors();
            anchors.Set(ShTr02_VidrioRotoScenario.GlassKey, new Vector3(0f, 1.55f, 0.6f));
            anchors.Set(ShTr02_VidrioRotoScenario.ImpactAnchor, new Vector3(0.35f, 1.75f, 0.6f));
            var registered = new List<DestructibleRegistered>();
            var damages = new List<DamageRequested>();
            using ISubscription a = _domain.Subscribe<DestructibleRegistered>((in DestructibleRegistered c) => registered.Add(c));
            using ISubscription b = _domain.Subscribe<DamageRequested>((in DamageRequested c) => damages.Add(c));

            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1), anchors, world, 6f));
            scenario.Tick(6f, 6f);

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(6f));
            Assert.That(registered.Count, Is.EqualTo(1));
            Assert.That(registered[0].Material, Is.EqualTo(SurfaceKind.Glass));
            Assert.That(damages.Count, Is.EqualTo(3));
            Assert.That(damages[2].Kind, Is.EqualTo(DamageKind.Explosion));
            Assert.That(damages[0].Point, Is.EqualTo(new Vector3(0.35f, 1.75f, 0.6f)));
            Assert.That(world.Added, Is.EqualTo(new[] { ShTr02_VidrioRotoScenario.GlassKey }));
        }

        [Test]
        public void View_WorldPointToPaneUv()
        {
            Assert.That(ShTr02_VidrioRotoMath.LocalPointToPaneUv(Vector3.zero, 2f, 1.5f), Is.EqualTo(new Vector2(0.5f, 0.5f)));
            Vector2 corner = ShTr02_VidrioRotoMath.LocalPointToPaneUv(new Vector3(1f, 0.75f, 0.3f), 2f, 1.5f);
            Assert.That(corner.x, Is.EqualTo(1f).Within(1e-6f));
            Assert.That(corner.y, Is.EqualTo(1f).Within(1e-6f));
            Vector2 outside = ShTr02_VidrioRotoMath.LocalPointToPaneUv(new Vector3(-5f, 0.375f, 0f), 2f, 1.5f);
            Assert.That(outside.x, Is.EqualTo(0f));
            Assert.That(outside.y, Is.EqualTo(0.75f).Within(1e-6f));
        }

        [Test]
        public void View_ProgressClampsAndHandlesZeroDuration()
        {
            Assert.That(ShTr02_VidrioRotoMath.Progress(1f, 0f, 2f), Is.EqualTo(0.5f).Within(1e-6f));
            Assert.That(ShTr02_VidrioRotoMath.Progress(5f, 0f, 2f), Is.EqualTo(1f));
            Assert.That(ShTr02_VidrioRotoMath.Progress(-1f, 0f, 2f), Is.EqualTo(0f));
            Assert.That(ShTr02_VidrioRotoMath.Progress(0f, 0f, 0f), Is.EqualTo(1f));
        }

        [Test]
        public void MeshForge_ShardsAreConvexAndCoverQuad_AndMatchViewMapping()
        {
            List<List<Vec2d>> polygons = MeshForge.GlassShardPolygons();
            double area = 0.0;
            for (int i = 0; i < polygons.Count; i++)
            {
                Assert.That(Polygon2D.IsConvex(polygons[i], 1e-7), Is.True, "esquirla " + i + " no convexa");
                area += Polygon2D.Area(polygons[i]);
            }

            Assert.That(area, Is.EqualTo(MeshForge.GlassWidth * MeshForge.GlassHeight).Within(0.01 * MeshForge.GlassWidth * MeshForge.GlassHeight));

            // Lo que el grafo y la vista asumen de la malla: UV0 = posición mapeada como LocalPointToPaneUv, UV1 dentro del
            // paño y UV2.x en 0..1 (0 en el borde).
            RawMesh mesh = MeshForge.BuildRaw("M_Vidrio_Esquirlas");
            int edgeVertices = 0;
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                RawVertex v = mesh.Vertices[i];
                Vector2 uv = ShTr02_VidrioRotoMath.LocalPointToPaneUv(new Vector3((float)v.P.X, (float)v.P.Y, (float)v.P.Z),
                    (float)MeshForge.GlassWidth, (float)MeshForge.GlassHeight);
                Assert.That(uv.x, Is.EqualTo((float)v.Uv0.X).Within(1e-4f));
                Assert.That(uv.y, Is.EqualTo((float)v.Uv0.Y).Within(1e-4f));
                Assert.That(v.Uv1.X, Is.InRange(0.0, 1.0));
                Assert.That(v.Uv1.Y, Is.InRange(0.0, 1.0));
                Assert.That(v.Uv2.X, Is.InRange(0.0, 1.0));
                if (v.Uv2.X < 1e-6)
                {
                    edgeVertices++;
                }
            }

            Assert.That(edgeVertices, Is.GreaterThan(polygons.Count * 3), "cada esquirla tiene al menos 3 vértices de borde");
        }

        // ------------------------------------------------------------------ apoyo

        private ShTr02_VidrioRotoController NewController()
        {
            return NewController(ShTr02_VidrioRotoControllerSettings.CreateDefault());
        }

        private ShTr02_VidrioRotoController NewController(ShTr02_VidrioRotoControllerSettings settings)
        {
            return new ShTr02_VidrioRotoController(_domain, _cues, _clock, _log, settings);
        }

        private static DestructibleStageChanged Stage(EntityId id, int stage, int count, float integrity, SurfaceKind material)
        {
            return new DestructibleStageChanged(id, stage, count, integrity, material, Vector3.zero, Vector3.forward, DamageKind.Bullet);
        }

        private void Damage(EntityId id, float amount, DamageKind kind, Vector3 point)
        {
            _domain.Publish(new DamageRequested(id, amount, kind, point, Vector3.forward, point, EntityId.None));
        }

        private void OnCue(in GlassCrackCue cue)
        {
            _received.Add(cue);
        }

        /// <summary>Mundo mínimo: ids crecientes por clave, posiciones en memoria.</summary>
        private sealed class FakeWorld : IMockWorld
        {
            private readonly Dictionary<EntityId, Vector3> _positions = new Dictionary<EntityId, Vector3>();
            private int _next;

            public List<string> Added { get; } = new List<string>();

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                Added.Add(anchorName);
                var id = new EntityId(++_next);
                _positions[id] = Vector3.zero;
                return id;
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return _positions.TryGetValue(id, out Vector3 p) ? p : Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
                _positions[id] = worldPosition;
            }

            public void Clear()
            {
                _positions.Clear();
                Added.Clear();
            }
        }

        /// <summary>Anclas en memoria.</summary>
        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _anchors = new Dictionary<string, Vector3>(StringComparer.Ordinal);

            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public void Set(string anchorName, Vector3 position)
            {
                _anchors[anchorName] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _anchors.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _anchors.ContainsKey(anchorName);
            }
        }
    }
}
