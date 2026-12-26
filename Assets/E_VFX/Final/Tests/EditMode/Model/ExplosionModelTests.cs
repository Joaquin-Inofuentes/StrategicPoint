// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>ExplosionModel: daño radial con caída por distancia (vía OverlapSphere); las incendiarias encienden por zona.</summary>
    [Category("Model")]
    public sealed class ExplosionModelTests
    {
        private ModelTestRig _rig;
        private SphereWorldFake _world;
        private FactRecorder<DamageRequested> _damage;
        private FactRecorder<IgniteRequested> _ignite;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig();
            _world = new SphereWorldFake();
            _damage = _rig.Record<DamageRequested>();
            _ignite = _rig.Record<IgniteRequested>();
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
        }

        private ExplosionModel NewModel(ExplosionSettings settings)
        {
            return _rig.Own(new ExplosionModel(_rig.Bus, _world, settings));
        }

        private void Explode(ExplosionKind kind, Vector3 position, float radius, float power)
        {
            _rig.Bus.Publish(new ExplosionOccurred(kind, position, Vector3.up, radius, power, SurfaceKind.Dirt));
        }

        private float DamageTo(EntityId id)
        {
            float total = 0f;
            for (int i = 0; i < _damage.Count; i++)
            {
                if (_damage.Items[i].Target == id)
                {
                    total += _damage.Items[i].Amount;
                }
            }

            return total;
        }

        [Test]
        public void Damage_FallsOffLinearlyWithDistance()
        {
            NewModel(ExplosionSettings.CreateDefault());
            EntityId center = _world.Add(1, EntityKind.Soldier, Vector3.zero, 0f);
            EntityId half = _world.Add(2, EntityKind.Soldier, new Vector3(2f, 0f, 0f), 0f);
            EntityId edge = _world.Add(3, EntityKind.Soldier, new Vector3(0f, 0f, 3.9f), 0f);

            Explode(ExplosionKind.Shell, Vector3.zero, 4f, 1f);

            Assert.That(DamageTo(center), Is.EqualTo(100f).Within(1e-3f), "en el centro, el daño pleno del tipo");
            Assert.That(DamageTo(half), Is.EqualTo(50f).Within(1e-3f), "a medio radio, la mitad (caída lineal)");
            Assert.That(DamageTo(edge), Is.EqualTo(2.5f).Within(1e-3f));
            Assert.That(DamageTo(center), Is.GreaterThan(DamageTo(half)));
        }

        [Test]
        public void Damage_NothingBeyondRadius()
        {
            NewModel(ExplosionSettings.CreateDefault());
            _world.Add(1, EntityKind.Soldier, new Vector3(6f, 0f, 0f), 0.3f);

            Explode(ExplosionKind.Shell, Vector3.zero, 4f, 1f);

            Assert.That(_damage.Count, Is.EqualTo(0));
            Assert.That(_world.OverlapCalls, Is.EqualTo(1), "consulta el puerto una vez por explosión");
        }

        [Test]
        public void Damage_ScalesWithPowerAndKind()
        {
            NewModel(ExplosionSettings.CreateDefault());
            EntityId target = _world.Add(1, EntityKind.Destructible, Vector3.zero, 0f);

            Explode(ExplosionKind.Grenade, Vector3.zero, 4f, 0.5f);

            Assert.That(DamageTo(target), Is.EqualTo(30f).Within(1e-3f), "granada 60 x potencia 0,5");
        }

        [Test]
        public void Damage_FieldsAreExplosionOutwardFromCenter()
        {
            NewModel(ExplosionSettings.CreateDefault());
            EntityId target = _world.Add(1, EntityKind.Soldier, new Vector3(0f, 0f, -2f), 0f);

            Explode(ExplosionKind.Shell, Vector3.zero, 4f, 1f);

            DamageRequested d = _damage.First;
            Assert.That(d.Target, Is.EqualTo(target));
            Assert.That(d.Kind, Is.EqualTo(DamageKind.Explosion));
            Assert.That(d.Direction, Is.EqualTo(new Vector3(0f, 0f, -1f)));
            Assert.That(d.TargetPosition, Is.EqualTo(new Vector3(0f, 0f, -2f)));
            Assert.That(d.Instigator.IsNone, Is.True);
        }

        [Test]
        public void Damage_BelowMinimumIsDiscarded()
        {
            NewModel(ExplosionSettings.CreateDefault());
            _world.Add(1, EntityKind.Soldier, new Vector3(3.99f, 0f, 0f), 0f);

            Explode(ExplosionKind.Shell, Vector3.zero, 4f, 1f);

            Assert.That(_damage.Count, Is.EqualTo(0), "0,25 de daño < MinDamage 0,5");
        }

        [Test]
        public void Damage_FalloffPowerShapesTheCurve()
        {
            ExplosionSettings settings = ExplosionSettings.CreateDefault();
            settings.FalloffPower = 2f;
            NewModel(settings);
            EntityId half = _world.Add(2, EntityKind.Soldier, new Vector3(2f, 0f, 0f), 0f);

            Explode(ExplosionKind.Shell, Vector3.zero, 4f, 1f);

            Assert.That(DamageTo(half), Is.EqualTo(25f).Within(1e-3f));
        }

        [Test]
        public void Incendiary_IgnitesByZone()
        {
            NewModel(ExplosionSettings.CreateDefault());

            Explode(ExplosionKind.Incendiary, new Vector3(1f, 0f, 2f), 2.5f, 0.5f);

            Assert.That(_ignite.Count, Is.EqualTo(1));
            IgniteRequested ignite = _ignite.First;
            Assert.That(ignite.Target.IsNone, Is.True, "por zona");
            Assert.That(ignite.Point, Is.EqualTo(new Vector3(1f, 0f, 2f)));
            Assert.That(ignite.Radius, Is.EqualTo(2.5f));
            Assert.That(ignite.Intensity01, Is.EqualTo(1f));
        }

        [TestCase(ExplosionKind.Shell)]
        [TestCase(ExplosionKind.Grenade)]
        [TestCase(ExplosionKind.Barrel)]
        public void NonIncendiary_DoesNotIgnite(ExplosionKind kind)
        {
            NewModel(ExplosionSettings.CreateDefault());

            Explode(kind, Vector3.zero, 3f, 1f);

            Assert.That(_ignite.Count, Is.EqualTo(0));
        }

        [Test]
        public void Ec01_WallsInsideRadiusGetDamaged()
        {
            // EC-01: el daño en área de los impactos llega a los destruibles dentro del radio.
            NewModel(ExplosionSettings.CreateDefault());
            EntityId wall = _world.Add(5, EntityKind.Destructible, new Vector3(1.5f, 1f, 0f), 1f);

            Explode(ExplosionKind.Shell, Vector3.zero, 2.5f, 1f);

            Assert.That(DamageTo(wall), Is.GreaterThan(0f));
        }

        [Test]
        public void ZeroSettings_UseDefaults()
        {
            ExplosionModel model = NewModel(default);

            ExplosionSettings expected = ExplosionSettings.CreateDefault();
            Assert.That(model.Settings.ShellDamage, Is.EqualTo(expected.ShellDamage));
            Assert.That(model.Settings.FalloffPower, Is.EqualTo(expected.FalloffPower));
            Assert.That(model.Settings.IgniteRadiusFactor, Is.EqualTo(expected.IgniteRadiusFactor));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            ExplosionModel model = NewModel(ExplosionSettings.CreateDefault());
            _world.Add(1, EntityKind.Soldier, Vector3.zero, 0f);

            model.Dispose();
            model.Dispose();
            Explode(ExplosionKind.Shell, Vector3.zero, 4f, 1f);

            Assert.That(_damage.Count, Is.EqualTo(0));
        }
    }
}
