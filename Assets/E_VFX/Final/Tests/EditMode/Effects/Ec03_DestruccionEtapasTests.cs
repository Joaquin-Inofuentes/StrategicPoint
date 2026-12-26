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
    /// EC-03 sin Unity: controller (etapas sin retroceso, colapso con sonido y sacudida), reparto por etapa de las piezas
    /// reales de la forja, cinemática de las piezas (todas en reposo sobre el piso a los 3 s, deterministas, el reset
    /// devuelve la silueta) y el escenario completo con Destructible + Combustion + PS-02 (etapas 0→1→2→3 en orden y con
    /// escombros del material correcto en cada cambio).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Ec03_DestruccionEtapasTests
    {
        private const float Floor = 0f;

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<DestructionStageCue> _stages;
        private List<SoundCue> _sounds;
        private List<CameraShakeCue> _shakes;
        private readonly List<ISubscription> _subscriptions = new List<ISubscription>();

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _stages = new List<DestructionStageCue>();
            _sounds = new List<SoundCue>();
            _shakes = new List<CameraShakeCue>();
            _subscriptions.Add(_cues.Subscribe<DestructionStageCue>((in DestructionStageCue c) => _stages.Add(c)));
            _subscriptions.Add(_cues.Subscribe<SoundCue>((in SoundCue c) => _sounds.Add(c)));
            _subscriptions.Add(_cues.Subscribe<CameraShakeCue>((in CameraShakeCue c) => _shakes.Add(c)));
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                _subscriptions[i].Dispose();
            }

            _subscriptions.Clear();
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_StageChange_PublishesDestructionStage()
        {
            using var controller = NewController();
            var wall = new EntityId(4);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 58f, 4, Vector3.zero));

            _domain.Publish(Stage(wall, 1, SurfaceKind.Concrete, DamageKind.Bullet));

            Assert.That(_stages.Count, Is.EqualTo(1));
            Assert.That(_stages[0].Target, Is.EqualTo(wall));
            Assert.That(_stages[0].Stage, Is.EqualTo(1));
            Assert.That(_stages[0].StageCount, Is.EqualTo(4));
            Assert.That(_stages[0].Cause, Is.EqualTo(DamageKind.Bullet));
            Assert.That(_stages[0].Direction.magnitude, Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Stages_NeverGoBack()
        {
            using var controller = NewController();
            var wall = new EntityId(4);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 58f, 4, Vector3.zero));

            _domain.Publish(Stage(wall, 2, SurfaceKind.Concrete, DamageKind.Fire));
            _domain.Publish(Stage(wall, 1, SurfaceKind.Concrete, DamageKind.Bullet));   // atrás: no
            _domain.Publish(Stage(wall, 2, SurfaceKind.Concrete, DamageKind.Bullet));   // repetida: no
            _domain.Publish(new DestructibleDestroyed(wall, SurfaceKind.Concrete, Vector3.one, DamageKind.Explosion));
            _domain.Publish(new DestructibleDestroyed(wall, SurfaceKind.Concrete, Vector3.one, DamageKind.Explosion));

            Assert.That(_stages.ConvertAll(c => c.Stage), Is.EqualTo(new[] { 2, 3 }));
            Assert.That(controller.LastStageOf(wall), Is.EqualTo(3));
        }

        [Test]
        public void Controller_Destroyed_PublishesLastStage_SoundAndShake()
        {
            using var controller = NewController();
            var wall = new EntityId(7);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 58f, 4, Vector3.zero));

            _domain.Publish(Stage(wall, 3, SurfaceKind.Concrete, DamageKind.Explosion));   // la última la da Destroyed
            Assert.That(_stages, Is.Empty);
            _domain.Publish(new DestructibleDestroyed(wall, SurfaceKind.Concrete, new Vector3(1f, 1.5f, 0.6f), DamageKind.Explosion));

            Assert.That(_stages.Count, Is.EqualTo(1));
            Assert.That(_stages[0].Stage, Is.EqualTo(3));
            Assert.That(_stages[0].Cause, Is.EqualTo(DamageKind.Explosion));
            Assert.That(_sounds.Count, Is.EqualTo(1));
            Assert.That(_sounds[0].Id, Is.EqualTo(SoundId.Collapse));
            Assert.That(_shakes.Count, Is.EqualTo(1));
            Assert.That(_shakes[0].Strength01, Is.GreaterThan(0f));
            Assert.That(_shakes[0].WorldPosition, Is.EqualTo(new Vector3(1f, 1.5f, 0.6f)));
        }

        [Test]
        public void Controller_IgnoresOtherMaterials_AndReRegisterRestarts()
        {
            using var controller = NewController();
            var glass = new EntityId(2);
            var wall = new EntityId(3);
            _domain.Publish(new DestructibleRegistered(glass, SurfaceKind.Glass, 30f, 3, Vector3.zero));
            _domain.Publish(Stage(glass, 1, SurfaceKind.Glass, DamageKind.Bullet));
            _domain.Publish(new DestructibleDestroyed(glass, SurfaceKind.Glass, Vector3.zero, DamageKind.Explosion));
            Assert.That(_stages, Is.Empty);
            Assert.That(_sounds, Is.Empty);

            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 58f, 4, Vector3.zero));
            _domain.Publish(Stage(wall, 2, SurfaceKind.Concrete, DamageKind.Fire));
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 58f, 4, Vector3.zero));   // loop nuevo
            _domain.Publish(Stage(wall, 1, SurfaceKind.Concrete, DamageKind.Bullet));
            Assert.That(_stages.ConvertAll(c => c.Stage), Is.EqualTo(new[] { 2, 1 }));
        }

        [Test]
        public void Settings_ResolveZeroesToDefaults()
        {
            Ec03_DestruccionEtapasControllerSettings defaults = Ec03_DestruccionEtapasControllerSettings.CreateDefault();
            Ec03_DestruccionEtapasControllerSettings resolved = default(Ec03_DestruccionEtapasControllerSettings).Resolved();

            Assert.That(resolved.CollapseShakeStrength, Is.EqualTo(defaults.CollapseShakeStrength));
            Assert.That(resolved.CollapseShakeSeconds, Is.EqualTo(defaults.CollapseShakeSeconds));
            Assert.That(resolved.FallbackStageCount, Is.EqualTo(defaults.FallbackStageCount));
        }

        // ------------------------------------------------------------------ piezas

        [Test]
        public void View_StageFromName_AndReleaseRule()
        {
            Assert.That(Ec03_DestruccionEtapasView.StageFromName("M_Muro_Prefracturado_E2_07"), Is.EqualTo(2));
            Assert.That(Ec03_DestruccionEtapasView.StageFromName("M_Muro_Prefracturado_E3_23(Clone)"), Is.EqualTo(3));
            Assert.That(Ec03_DestruccionEtapasView.StageFromName("Columna"), Is.EqualTo(0));
            Assert.That(Ec03_DestruccionEtapasView.ReleasesAt(1, 3, 1, 4), Is.True);
            Assert.That(Ec03_DestruccionEtapasView.ReleasesAt(2, 3, 1, 4), Is.False);
            Assert.That(Ec03_DestruccionEtapasView.ReleasesAt(3, 3, 2, 4), Is.False);
            Assert.That(Ec03_DestruccionEtapasView.ReleasesAt(3, 3, 3, 4), Is.True, "el colapso suelta todo");
            Assert.That(Ec03_DestruccionEtapasView.ReleasesAt(1, 3, 0, 4), Is.False);
        }

        [Test]
        public void Release_PerStage_MatchesFicha()
        {
            List<FallingPiece> pieces = ForgePieces();
            Ec03_ReleaseTuning tuning = Ec03_ReleaseTuning.CreateDefault();
            var released = new List<int>();

            int stage1 = Release(pieces, 1, DamageKind.Bullet, tuning, released);
            Assert.That(stage1 / (float)pieces.Count, Is.GreaterThanOrEqualTo(0.10f), "etapa 1: 10 % o más sueltas");
            int stage2 = Release(pieces, 2, DamageKind.Fire, tuning, released);
            Assert.That(stage2, Is.GreaterThan(0), "etapa 2: más piezas");
            int stage3 = Release(pieces, 3, DamageKind.Explosion, tuning, released);
            Assert.That(stage1 + stage2 + stage3, Is.EqualTo(pieces.Count), "etapa 3: el 100 %");
            Assert.That(Release(pieces, 3, DamageKind.Explosion, tuning, released), Is.EqualTo(0), "nada se suelta dos veces");
            foreach (FallingPiece piece in pieces)
            {
                Assert.That(piece.Velocity.z, Is.LessThan(0f), "salen hacia el frente del muro (la cámara)");
            }
        }

        [Test]
        public void Pieces_AllRestAboveGround()
        {
            List<FallingPiece> pieces = ForgePieces();
            Ec03_ReleaseTuning tuning = Ec03_ReleaseTuning.CreateDefault();
            Release(pieces, 1, DamageKind.Bullet, tuning, null);
            Release(pieces, 2, DamageKind.Fire, tuning, null);
            Release(pieces, 3, DamageKind.Explosion, tuning, null);
            FallingPieceSettings settings = FallingPieceSettings.CreateDefault(Floor);

            for (int i = 0; i < pieces.Count; i++)
            {
                pieces[i].AdvanceTo(3f + pieces[i].Delay, settings);
            }

            for (int i = 0; i < pieces.Count; i++)
            {
                FallingPiece piece = pieces[i];
                Assert.That(piece.Resting, Is.True, "pieza " + i + " no quedó quieta a los 3 s");
                Assert.That(piece.BottomHeight(), Is.EqualTo(Floor).Within(0.05f), "pieza " + i + " flota o se hunde");
                Assert.That(piece.WorldCenter().y, Is.EqualTo(Floor + piece.BoundsExtents.z).Within(0.05f),
                    "pieza " + i + ": acostada, a la altura de reposo");
            }
        }

        [Test]
        public void Pieces_SameSeed_SameFinalPositions()
        {
            List<FallingPiece> a = ForgePieces();
            List<FallingPiece> b = ForgePieces();
            Ec03_ReleaseTuning tuning = Ec03_ReleaseTuning.CreateDefault();
            Release(a, 3, DamageKind.Explosion, tuning, null);
            Release(b, 3, DamageKind.Explosion, tuning, null);
            FallingPieceSettings settings = FallingPieceSettings.CreateDefault(Floor);

            for (int i = 0; i < a.Count; i++)
            {
                // Uno avanza de a cuadros irregulares y el otro de una: el resultado no depende del ritmo de cuadros.
                for (float t = 0.013f; t < 3.2f; t += 0.013f + 0.01f * (i % 3))
                {
                    a[i].AdvanceTo(t, settings);
                }

                a[i].AdvanceTo(3.2f, settings);
                b[i].AdvanceTo(3.2f, settings);
                Assert.That(Vector3.Distance(a[i].Position, b[i].Position), Is.LessThan(0.01f), "pieza " + i);
            }
        }

        [Test]
        public void Reset_RestoresSilhouette()
        {
            List<FallingPiece> pieces = ForgePieces();
            Release(pieces, 3, DamageKind.Explosion, Ec03_ReleaseTuning.CreateDefault(), null);
            FallingPieceSettings settings = FallingPieceSettings.CreateDefault(Floor);
            for (int i = 0; i < pieces.Count; i++)
            {
                pieces[i].AdvanceTo(1.5f, settings);
                pieces[i].Reset();
            }

            for (int i = 0; i < pieces.Count; i++)
            {
                Assert.That(pieces[i].Released, Is.False);
                Assert.That(Vector3.Distance(pieces[i].Position, pieces[i].StartPosition), Is.LessThan(1e-6f));
                Assert.That(Quaternion.Dot(pieces[i].Rotation, pieces[i].StartRotation), Is.GreaterThan(0.99999f));
            }
        }

        [Test]
        public void Math_AngleAxisAndLayFlat()
        {
            Vector3 rotated = FallingPieceMath.AngleAxis(90f, Vector3.up) * Vector3.right;
            Assert.That(Vector3.Distance(rotated, Vector3.back), Is.LessThan(1e-5f));

            Quaternion tilted = FallingPieceMath.AngleAxis(50f, new Vector3(1f, 0.3f, 0.2f));
            Vector3 z = FallingPieceMath.LayFlat(tilted) * Vector3.forward;
            Assert.That(Mathf.Abs(z.y), Is.EqualTo(1f).Within(1e-4f));

            Assert.That(FallingPieceMath.Hash01(22, 5, 1), Is.EqualTo(FallingPieceMath.Hash01(22, 5, 1)));
            Assert.That(FallingPieceMath.Hash01(22, 5, 1), Is.Not.EqualTo(FallingPieceMath.Hash01(22, 6, 1)));
            Assert.That(FallingPieceMath.Hash01(22, 5, 1), Is.InRange(0f, 1f));
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_StagesInOrder_WithDebris()
        {
            DestructibleSettings destructibleSettings = DestructibleSettings.CreateDefault();
            destructibleSettings.PublishOnEveryHit = true;
            using var destructible = new DestructibleModel(_domain, destructibleSettings);
            using var combustion = new CombustionModel(_domain, _clock, new XorShiftRandom(5), CombustionSettings.CreateDefault());
            using var controller = NewController();
            using var debris = new Ps02_EscombrosController(_domain, _cues, _clock, _log, Ps02_EscombrosControllerSettings.CreateDefault());
            var bursts = new List<DebrisBurstCue>();
            using ISubscription sub = _cues.Subscribe<DebrisBurstCue>((in DebrisBurstCue c) => bursts.Add(c));
            var stageTimes = new List<float>();
            using ISubscription times = _cues.Subscribe<DestructionStageCue>((in DestructionStageCue c) => stageTimes.Add(_clock.Time));

            var scenario = new Ec03_DestruccionEtapasScenario();
            FakeAnchors anchors = StationAnchors();
            var world = new FakeWorld();
            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1), anchors, world, 12f));
            const float dt = 0.05f;
            for (int step = 1; step <= 240; step++)
            {
                _clock.Advance(dt);
                combustion.Tick(dt);
                scenario.Tick(step * dt, dt);
            }

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(12f));
            Assert.That(world.Added, Is.EquivalentTo(new[]
            {
                Ec03_DestruccionEtapasScenario.WallKey, Ec03_DestruccionEtapasScenario.WindowKey, Ec03_DestruccionEtapasScenario.ColumnKey,
            }));
            Assert.That(_stages.ConvertAll(c => c.Stage), Is.EqualTo(new[] { 1, 2, 3 }), "0 → 1 → 2 → 3, sin retroceso");
            Assert.That(_stages[0].Cause, Is.EqualTo(DamageKind.Bullet));
            Assert.That(_stages[1].Cause, Is.EqualTo(DamageKind.Fire));
            Assert.That(_stages[2].Cause, Is.EqualTo(DamageKind.Explosion));
            Assert.That(stageTimes[0], Is.InRange(1f, 3f), "Dañado con las balas");
            Assert.That(stageTimes[1], Is.InRange(6f, 8.5f), "Quemado hacia 7 s");
            Assert.That(stageTimes[2], Is.EqualTo(Ec03_DestruccionEtapasScenario.CollapseAt).Within(0.06f), "Colapso con el proyectil");
            Assert.That(_sounds.Count, Is.EqualTo(1));
            Assert.That(_shakes.Count, Is.EqualTo(1));

            int concrete = bursts.FindAll(b => b.Material == SurfaceKind.Concrete).Count;
            int glass = bursts.FindAll(b => b.Material == SurfaceKind.Glass).Count;
            Assert.That(concrete, Is.GreaterThanOrEqualTo(3), "un DebrisBurstCue de concreto en cada cambio de etapa (y en las balas)");
            Assert.That(glass, Is.GreaterThanOrEqualTo(1), "la ventana estalla con escombros de vidrio");
            Assert.That(bursts.Exists(b => b.Material == SurfaceKind.Concrete && b.Amount01 >= 1f), Is.True, "ráfaga grande del colapso");
        }

        [Test]
        public void Scenario_Interaction_DamagesWall()
        {
            using var destructible = new DestructibleModel(_domain, DestructibleSettings.CreateDefault());
            using var controller = NewController();
            var scenario = new Ec03_DestruccionEtapasScenario();
            var world = new FakeWorld();
            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1), StationAnchors(), world, 12f));
            scenario.Tick(0.6f, 0.6f);   // registro

            scenario.TriggerInteraction();

            Assert.That(destructible.Integrity01Of(new EntityId(1)),
                Is.EqualTo(1f - Ec03_DestruccionEtapasScenario.InteractionDamage / Ec03_DestruccionEtapasScenario.WallHealth).Within(1e-4f));
        }

        // ------------------------------------------------------------------ apoyo

        private Ec03_DestruccionEtapasController NewController()
        {
            return new Ec03_DestruccionEtapasController(_domain, _cues, _clock, _log, Ec03_DestruccionEtapasControllerSettings.CreateDefault());
        }

        private static DestructibleStageChanged Stage(EntityId id, int stage, SurfaceKind material, DamageKind cause)
        {
            return new DestructibleStageChanged(id, stage, 4, 1f - stage / 3f, material, Vector3.one, new Vector3(0f, 0f, 3f), cause);
        }

        /// <summary>Las 24 piezas reales de la forja, paradas en el muro con la base en el piso (como en la estación).</summary>
        private static List<FallingPiece> ForgePieces()
        {
            var pieces = new List<FallingPiece>();
            IReadOnlyList<WallPiece> forge = MeshForge.WallPieces();
            for (int i = 0; i < forge.Count; i++)
            {
                WallPiece p = forge[i];
                Polygon2D.GetBounds(p.Polygon, out Vec2d min, out Vec2d max);
                var center = new Vector3((float)((min.X + max.X) * 0.5 - p.Center.X), (float)((min.Y + max.Y) * 0.5 - p.Center.Y), 0f);
                var extents = new Vector3((float)((max.X - min.X) * 0.5), (float)((max.Y - min.Y) * 0.5), (float)(MeshForge.WallThickness * 0.5));
                var start = new Vector3((float)p.Center.X, Floor + (float)p.Center.Y, 0.6f);
                pieces.Add(new FallingPiece(i, p.Stage, start, Quaternion.identity, center, extents));
            }

            return pieces;
        }

        private static int Release(List<FallingPiece> pieces, int stage, DamageKind cause, Ec03_ReleaseTuning tuning, List<int> released)
        {
            return Ec03_DestruccionEtapasRelease.ReleaseStage(pieces, 3, new Vector3(0f, Floor, 0.6f), Vector3.back, stage, 4,
                Vector3.forward, cause, tuning, released);
        }

        /// <summary>Anclas como las de la estación (muro a la izquierda, columna y ventana a la derecha).</summary>
        private static FakeAnchors StationAnchors()
        {
            var anchors = new FakeAnchors();
            anchors.Set(Ec03_DestruccionEtapasScenario.WallKey, new Vector3(-1.2f, 1.5f, 0.6f));
            anchors.Set(Ec03_DestruccionEtapasScenario.ProjectileAnchor, new Vector3(-1.1f, 1.35f, 0.44f));
            anchors.Set(Ec03_DestruccionEtapasScenario.FireAnchor, new Vector3(-1.6f, 0.2f, 0.24f));
            anchors.Set(Ec03_DestruccionEtapasScenario.ColumnKey, new Vector3(1.5f, 1.6f, 0.6f));
            anchors.Set(Ec03_DestruccionEtapasScenario.WindowKey, new Vector3(3.3f, 1.5f, 0.6f));
            anchors.Set(Ec03_DestruccionEtapasScenario.WindowImpactAnchor, new Vector3(3.45f, 1.6f, 0.6f));
            for (int i = 0; i < Ec03_DestruccionEtapasScenario.BulletCount; i++)
            {
                anchors.Set(Ec03_DestruccionEtapasScenario.ImpactAnchor(i), new Vector3(-2.8f + 0.4f * i, 2.6f, 0.44f));
            }

            return anchors;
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
