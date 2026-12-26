// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>BallisticsModel: Hitscan (raycast del puerto + daño) o ExternalHits (BulletHit sin daño); trazadora cada TracerEvery.</summary>
    [Category("Model")]
    public sealed class BallisticsModelTests
    {
        private ModelTestRig _rig;
        private SphereWorldFake _world;
        private FactRecorder<TracerSpawned> _tracers;
        private FactRecorder<BulletImpactResolved> _impacts;
        private FactRecorder<DamageRequested> _damage;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig();
            _world = new SphereWorldFake();
            _tracers = _rig.Record<TracerSpawned>();
            _impacts = _rig.Record<BulletImpactResolved>();
            _damage = _rig.Record<DamageRequested>();
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
        }

        private BallisticsModel NewModel(BallisticsSettings settings)
        {
            return _rig.Own(new BallisticsModel(_rig.Bus, _world, settings));
        }

        private static BallisticsSettings Mode(BallisticsMode mode, int tracerEvery = 1)
        {
            BallisticsSettings settings = BallisticsSettings.CreateDefault();
            settings.Mode = mode;
            settings.TracerEvery = tracerEvery;
            return settings;
        }

        private void Shoot(Vector3 origin, Vector3 direction, float speed = 250f, float damage = 15f)
        {
            _rig.Bus.Publish(new ShotFired(new EntityId(77), origin, direction, speed, damage));
        }

        [Test]
        public void Hitscan_ResolvesByRaycast_ImpactAndDamage()
        {
            NewModel(Mode(BallisticsMode.Hitscan));
            EntityId target = _world.Add(5, EntityKind.Enemy, new Vector3(0f, 1f, 10f), 0.5f, SurfaceKind.Flesh);

            Shoot(new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 2f));

            Assert.That(_world.RaycastCalls, Is.EqualTo(1));
            Assert.That(_impacts.Count, Is.EqualTo(1));
            BulletImpactResolved impact = _impacts.First;
            Assert.That(impact.Point.z, Is.EqualTo(9.5f).Within(1e-4f));
            Assert.That(impact.Normal, Is.EqualTo(new Vector3(0f, 0f, -1f)));
            Assert.That(impact.Surface, Is.EqualTo(SurfaceKind.Flesh));
            Assert.That(impact.Target, Is.EqualTo(target));
            Assert.That(impact.Direction, Is.EqualTo(new Vector3(0f, 0f, 1f)), "dirección normalizada");

            Assert.That(_damage.Count, Is.EqualTo(1));
            DamageRequested d = _damage.First;
            Assert.That(d.Target, Is.EqualTo(target));
            Assert.That(d.Amount, Is.EqualTo(15f));
            Assert.That(d.Kind, Is.EqualTo(DamageKind.Bullet));
            Assert.That(d.Instigator, Is.EqualTo(new EntityId(77)));
            Assert.That(d.Point, Is.EqualTo(impact.Point));
        }

        [Test]
        public void Hitscan_SceneryHit_ImpactWithoutDamage()
        {
            NewModel(Mode(BallisticsMode.Hitscan));
            _world.HasGround = true;
            _world.GroundSurface = SurfaceKind.Concrete;

            Shoot(new Vector3(0f, 2f, 0f), new Vector3(0f, -1f, 1f));

            Assert.That(_impacts.Count, Is.EqualTo(1));
            Assert.That(_impacts.First.Surface, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(_impacts.First.Target.IsNone, Is.True);
            Assert.That(_damage.Count, Is.EqualTo(0));
        }

        [Test]
        public void Hitscan_Miss_TracerToMaxDistance_NoImpact()
        {
            NewModel(Mode(BallisticsMode.Hitscan));

            Shoot(Vector3.zero, new Vector3(1f, 0f, 0f));

            Assert.That(_impacts.Count, Is.EqualTo(0));
            Assert.That(_damage.Count, Is.EqualTo(0));
            Assert.That(_tracers.Count, Is.EqualTo(1));
            Assert.That(_tracers.First.End, Is.EqualTo(new Vector3(200f, 0f, 0f)));
        }

        [Test]
        public void Tracer_EndsAtHitPoint_WithShotSpeed()
        {
            NewModel(Mode(BallisticsMode.Hitscan));
            _world.Add(5, EntityKind.Prop, new Vector3(10f, 0f, 0f), 1f, SurfaceKind.Metal);

            Shoot(Vector3.zero, new Vector3(1f, 0f, 0f), 400f);

            Assert.That(_tracers.First.Origin, Is.EqualTo(Vector3.zero));
            Assert.That(_tracers.First.End.x, Is.EqualTo(9f).Within(1e-4f), "EX-04: la trazadora no pasa la placa");
            Assert.That(_tracers.First.Speed, Is.EqualTo(400f));
        }

        [Test]
        public void Tracer_ZeroSpeedUsesDefault()
        {
            NewModel(Mode(BallisticsMode.Hitscan));

            Shoot(Vector3.zero, new Vector3(1f, 0f, 0f), 0f);

            Assert.That(_tracers.First.Speed, Is.EqualTo(300f));
        }

        [Test]
        public void Tracer_EveryNShots()
        {
            NewModel(Mode(BallisticsMode.Hitscan, 3));

            for (int i = 0; i < 9; i++)
            {
                Shoot(Vector3.zero, new Vector3(1f, 0f, 0f));
            }

            Assert.That(_tracers.Count, Is.EqualTo(3), "disparos 1, 4 y 7");
        }

        [Test]
        public void Tracer_PublishedBeforeImpact()
        {
            NewModel(Mode(BallisticsMode.Hitscan));
            _world.Add(5, EntityKind.Enemy, new Vector3(0f, 0f, 5f), 0.5f);
            var order = new System.Collections.Generic.List<string>();
            using ISubscription a = _rig.Bus.Subscribe<TracerSpawned>((in TracerSpawned m) => order.Add("tracer"));
            using ISubscription b = _rig.Bus.Subscribe<BulletImpactResolved>((in BulletImpactResolved m) => order.Add("impact"));
            using ISubscription c = _rig.Bus.Subscribe<DamageRequested>((in DamageRequested m) => order.Add("damage"));

            Shoot(Vector3.zero, new Vector3(0f, 0f, 1f));

            Assert.That(order, Is.EqualTo(new[] { "tracer", "impact", "damage" }));
        }

        [Test]
        public void Ex04_HundredShots_HundredTracers()
        {
            NewModel(BallisticsSettings.CreateDefault());
            _world.Add(5, EntityKind.Prop, new Vector3(0f, 1f, 10f), 1f, SurfaceKind.Metal);

            for (int i = 0; i < 100; i++)
            {
                Shoot(new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 1f));
            }

            Assert.That(_tracers.Count, Is.EqualTo(100), "TracerEvery por defecto = 1 (EX-04)");
            Assert.That(_impacts.Count, Is.EqualTo(100));
        }

        [Test]
        public void Hitscan_IgnoresBulletHit()
        {
            NewModel(Mode(BallisticsMode.Hitscan));

            _rig.Bus.Publish(new BulletHit(Vector3.zero, Vector3.up, SurfaceKind.Wood, new EntityId(3), Vector3.forward, 10f));

            Assert.That(_impacts.Count, Is.EqualTo(0), "sin doble impacto");
        }

        [Test]
        public void ExternalHits_BulletHitResolvesWithoutDamage()
        {
            NewModel(Mode(BallisticsMode.ExternalHits));
            var target = new EntityId(3);

            _rig.Bus.Publish(new BulletHit(new Vector3(1f, 2f, 3f), Vector3.up, SurfaceKind.Wood, target, new Vector3(0f, 0f, 1f), 10f));

            Assert.That(_impacts.Count, Is.EqualTo(1));
            BulletImpactResolved impact = _impacts.First;
            Assert.That(impact.Point, Is.EqualTo(new Vector3(1f, 2f, 3f)));
            Assert.That(impact.Surface, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(impact.Target, Is.EqualTo(target));
            Assert.That(impact.Normal, Is.EqualTo(Vector3.up));
            Assert.That(_damage.Count, Is.EqualTo(0), "el daño lo aplica el legacy");
        }

        [Test]
        public void ExternalHits_ShotFiredOnlyGivesTracer()
        {
            NewModel(Mode(BallisticsMode.ExternalHits));
            _world.Add(5, EntityKind.Enemy, new Vector3(0f, 0f, 5f), 0.5f);

            Shoot(Vector3.zero, new Vector3(0f, 0f, 1f));

            Assert.That(_tracers.Count, Is.EqualTo(1));
            Assert.That(_tracers.First.End.z, Is.EqualTo(4.5f).Within(1e-4f));
            Assert.That(_impacts.Count, Is.EqualTo(0));
            Assert.That(_damage.Count, Is.EqualTo(0));
        }

        [Test]
        public void ZeroDirection_IsDiscarded()
        {
            BallisticsModel model = NewModel(Mode(BallisticsMode.Hitscan));

            Shoot(Vector3.zero, Vector3.zero);

            Assert.That(_tracers.Count, Is.EqualTo(0));
            Assert.That(model.ShotCount, Is.EqualTo(0));
            Assert.That(_world.RaycastCalls, Is.EqualTo(0));
        }

        [Test]
        public void ZeroDamage_UsesDefaultDamage()
        {
            NewModel(Mode(BallisticsMode.Hitscan));
            _world.Add(5, EntityKind.Enemy, new Vector3(0f, 0f, 5f), 0.5f);

            Shoot(Vector3.zero, new Vector3(0f, 0f, 1f), 250f, 0f);

            Assert.That(_damage.First.Amount, Is.EqualTo(20f));
        }

        [Test]
        public void ZeroSettings_UseDefaults()
        {
            BallisticsModel model = NewModel(default);

            Assert.That(model.Settings.Mode, Is.EqualTo(BallisticsMode.Hitscan));
            Assert.That(model.Settings.TracerEvery, Is.EqualTo(1));
            Assert.That(model.Settings.MaxDistance, Is.EqualTo(200f));
            Assert.That(model.Settings.DefaultTracerSpeed, Is.EqualTo(300f));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            BallisticsModel model = NewModel(Mode(BallisticsMode.Hitscan));

            model.Dispose();
            model.Dispose();
            Shoot(Vector3.zero, new Vector3(1f, 0f, 0f));

            Assert.That(_tracers.Count, Is.EqualTo(0));
        }
    }
}
