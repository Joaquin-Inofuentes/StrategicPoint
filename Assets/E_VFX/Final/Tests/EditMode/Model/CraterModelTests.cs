// VFXFinal · WP-13A · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// CraterModel con un DomainBus real y un espía de hechos propio. Una prueba por regla de la tabla del anexo B
    /// (sección 5) y por cada necesidad de estación (EX-05, EC-01).
    /// </summary>
    [Category("Model")]
    public sealed class CraterModelTests
    {
        private ListLog _log;
        private DomainBus _bus;
        private CraterModel _model;
        private Spy<CraterCreated> _created;
        private Spy<CraterRecycled> _recycled;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            Build(CraterSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _created.Dispose();
            _recycled.Dispose();
            _model.Dispose();
            Assert.That(_log.Errors.Count, Is.EqualTo(0), "el bus registró errores: " + string.Join(" | ", _log.Errors));
        }

        // ---------------------------------------------------------------- creación

        [Test]
        public void Explosion_CreatesACraterAtItsPosition_WithNormalRadiusAndSurface()
        {
            var position = new Vector3(3f, 0.1f, -2f);
            var normal = new Vector3(0f, 1f, 0f);

            _bus.Publish(new ExplosionOccurred(ExplosionKind.Shell, position, normal, 2f, 1f, SurfaceKind.Dirt));

            Assert.That(_created.Received.Count, Is.EqualTo(1));
            CraterCreated fact = _created.Last;
            Assert.That(fact.CraterId, Is.EqualTo(1));
            Assert.That(fact.Position, Is.EqualTo(position));
            Assert.That(fact.Normal, Is.EqualTo(normal));
            Assert.That(fact.Radius, Is.EqualTo(2f).Within(1e-6f));
            Assert.That(fact.Surface, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(_model.Count, Is.EqualTo(1));
        }

        [Test]
        public void Explosion_CraterIdsAreSequential_AndNeverReused()
        {
            Explode(new Vector3(0f, 0f, 0f));
            Explode(new Vector3(10f, 0f, 0f));
            Explode(new Vector3(20f, 0f, 0f));

            Assert.That(_created.Received[0].CraterId, Is.EqualTo(1));
            Assert.That(_created.Received[1].CraterId, Is.EqualTo(2));
            Assert.That(_created.Received[2].CraterId, Is.EqualTo(3));
        }

        [Test]
        public void Explosion_RadiusIsTheExplosionRadiusTimesTheScale()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.RadiusScale = 0.5f;
            Rebuild(settings);

            Explode(Vector3.zero, radius: 4f);

            Assert.That(_created.Last.Radius, Is.EqualTo(2f).Within(1e-6f));
        }

        [Test]
        public void Explosion_RadiusIsCappedAtMaxRadius()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.MaxRadius = 3f;
            Rebuild(settings);

            Explode(Vector3.zero, radius: 10f);

            Assert.That(_created.Last.Radius, Is.EqualTo(3f));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void Explosion_WithoutAUsableRadius_IsIgnored(float radius)
        {
            Explode(Vector3.zero, radius: radius);

            Assert.That(_created.Received.Count, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- ignora potencias bajo el mínimo

        [TestCase(0.0f, false)]
        [TestCase(0.1f, false)]
        [TestCase(0.19f, false)]
        [TestCase(0.2f, true)]
        [TestCase(0.5f, true)]
        [TestCase(1.0f, true)]
        public void Explosion_BelowMinPower_LeavesNoCrater(float power, bool leavesCrater)
        {
            Explode(Vector3.zero, power: power);

            Assert.That(_created.Received.Count, Is.EqualTo(leavesCrater ? 1 : 0));
            Assert.That(_model.Count, Is.EqualTo(leavesCrater ? 1 : 0));
        }

        [Test]
        public void Explosion_MinPowerIsConfigurable()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.MinPower = 0.6f;
            Rebuild(settings);

            Explode(new Vector3(0f, 0f, 0f), power: 0.5f);
            Explode(new Vector3(9f, 0f, 0f), power: 0.7f);

            Assert.That(_created.Received.Count, Is.EqualTo(1));
            Assert.That(_created.Last.Position.x, Is.EqualTo(9f));
        }

        [Test]
        public void Explosion_AWeakOneNearACrater_DoesNotGrowIt()
        {
            Explode(Vector3.zero, power: 1f);

            Explode(new Vector3(0.3f, 0f, 0f), power: 0.05f);

            Assert.That(_created.Received.Count, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- fusión

        [Test]
        public void Merge_AnExplosionCloserThanMergeDistance_EnlargesTheSameCrater_RepublishingItWithTheSameId()
        {
            Explode(Vector3.zero, radius: 2f);

            Explode(new Vector3(0.6f, 0f, 0f), radius: 2f);   // EX-05: a 0,6 m

            Assert.That(_model.Count, Is.EqualTo(1), "sigue habiendo uno solo");
            Assert.That(_created.Received.Count, Is.EqualTo(2));
            Assert.That(_created.Received[1].CraterId, Is.EqualTo(_created.Received[0].CraterId));
            Assert.That(_created.Received[1].Radius, Is.GreaterThan(_created.Received[0].Radius), "creció");
            Assert.That(_recycled.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Merge_KeepsThePositionNormalAndSurfaceOfTheOriginal()
        {
            var normal = new Vector3(0f, 1f, 0f);
            _bus.Publish(new ExplosionOccurred(ExplosionKind.Shell, new Vector3(1f, 0f, 1f), normal, 2f, 1f, SurfaceKind.Dirt));

            _bus.Publish(new ExplosionOccurred(ExplosionKind.Grenade, new Vector3(1.5f, 0f, 1f), Vector3.right, 2f, 1f, SurfaceKind.Concrete));

            CraterCreated merged = _created.Last;
            Assert.That(merged.Position, Is.EqualTo(new Vector3(1f, 0f, 1f)));
            Assert.That(merged.Normal, Is.EqualTo(normal));
            Assert.That(merged.Surface, Is.EqualTo(SurfaceKind.Dirt));
        }

        [Test]
        public void Merge_RadiusGrowsByTheAreaRule()
        {
            Explode(Vector3.zero, radius: 2f);

            Explode(new Vector3(0.5f, 0f, 0f), radius: 2f);

            // raíz(2^2 + 0,5 x 2^2) = raíz(6)
            Assert.That(_created.Last.Radius, Is.EqualTo(Mathf.Sqrt(6f)).Within(1e-5f));
        }

        [Test]
        public void Merge_ManyCloseExplosions_KeepGrowingTheSameCrater_UpToMaxRadius()
        {
            for (int i = 0; i < 40; i++)
            {
                Explode(new Vector3(0.1f * (i % 3), 0f, 0f), radius: 2f);
            }

            Assert.That(_model.Count, Is.EqualTo(1));
            Assert.That(_model.TryGetRadius(1, out float radius), Is.True);
            Assert.That(radius, Is.EqualTo(CraterSettings.DefaultMaxRadius).Within(1e-5f));
            foreach (CraterCreated fact in _created.Received)
            {
                Assert.That(fact.CraterId, Is.EqualTo(1));
                Assert.That(fact.Radius, Is.LessThanOrEqualTo(CraterSettings.DefaultMaxRadius + 1e-5f));
            }
        }

        [Test]
        public void Merge_AtTheCapRadius_DoesNotRepublishANoChange()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.MaxRadius = 2f;
            Rebuild(settings);
            Explode(Vector3.zero, radius: 5f);   // ya queda en el tope (2)

            Explode(new Vector3(0.2f, 0f, 0f), radius: 5f);

            Assert.That(_created.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Merge_AtExactlyMergeDistance_CreatesANewCrater()
        {
            Explode(Vector3.zero);

            Explode(new Vector3(CraterSettings.DefaultMergeDistance, 0f, 0f));

            Assert.That(_model.Count, Is.EqualTo(2));
        }

        [Test]
        public void Merge_JustInsideMergeDistance_Merges()
        {
            Explode(Vector3.zero);

            Explode(new Vector3(CraterSettings.DefaultMergeDistance - 0.01f, 0f, 0f));

            Assert.That(_model.Count, Is.EqualTo(1));
        }

        [Test]
        public void Merge_EnlargesTheNearestOfSeveralCandidates()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.MergeDistance = 3f;
            Rebuild(settings);
            Explode(new Vector3(0f, 0f, 0f));    // id 1
            Explode(new Vector3(5f, 0f, 0f));    // id 2 (a 5 m: no se fusiona)

            Explode(new Vector3(3.5f, 0f, 0f));  // a 1,5 m del id 2 y a 3,5 m del id 1

            Assert.That(_created.Last.CraterId, Is.EqualTo(2));
            Assert.That(_model.Count, Is.EqualTo(2));
        }

        [Test]
        public void Merge_MergeDistanceIsConfigurable()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.MergeDistance = 0.2f;
            Rebuild(settings);
            Explode(Vector3.zero);

            Explode(new Vector3(0.6f, 0f, 0f));

            Assert.That(_model.Count, Is.EqualTo(2), "a 0,6 m ya no se fusiona con 0,2 m de distancia de fusión");
        }

        [Test]
        public void Merge_ADistantExplosion_CreatesANewCrater()
        {
            Explode(Vector3.zero);

            Explode(new Vector3(8f, 0f, 3f));

            Assert.That(_model.Count, Is.EqualTo(2));
            Assert.That(_created.Last.CraterId, Is.EqualTo(2));
        }

        // ---------------------------------------------------------------- anillo de capacidad fija

        [Test]
        public void Ring_TheSeventeenthCrater_RecyclesTheOldest_PublishingRecycledBeforeCreated()
        {
            var order = new List<string>();
            using (_bus.Subscribe<CraterRecycled>((in CraterRecycled f) => order.Add("Recycled" + f.CraterId)))
            using (_bus.Subscribe<CraterCreated>((in CraterCreated f) => order.Add("Created" + f.CraterId)))
            {
                for (int i = 0; i < 16; i++)
                {
                    Explode(new Vector3(i * 5f, 0f, 0f));
                }

                order.Clear();
                Explode(new Vector3(16 * 5f, 0f, 0f));
            }

            Assert.That(order, Is.EqualTo(new[] { "Recycled1", "Created17" }));
            Assert.That(_model.Count, Is.EqualTo(CraterSettings.DefaultCapacity));
        }

        [Test]
        public void Ring_ThenKeepsRecyclingInCreationOrder()
        {
            for (int i = 0; i < 16 + 3; i++)
            {
                Explode(new Vector3(i * 5f, 0f, 0f));
            }

            Assert.That(_recycled.Received.Count, Is.EqualTo(3));
            Assert.That(_recycled.Received[0].CraterId, Is.EqualTo(1));
            Assert.That(_recycled.Received[1].CraterId, Is.EqualTo(2));
            Assert.That(_recycled.Received[2].CraterId, Is.EqualTo(3));
            Assert.That(_model.TryGetRadius(1, out _), Is.False);
            Assert.That(_model.TryGetRadius(19, out _), Is.True);
        }

        [Test]
        public void Ring_MergingDoesNotUseUpOrRefreshASlot()
        {
            Explode(new Vector3(0f, 0f, 0f));            // id 1, el más viejo
            Explode(new Vector3(0.3f, 0f, 0f));          // se fusiona con el 1: no ocupa lugar
            for (int i = 1; i < 16; i++)
            {
                Explode(new Vector3(i * 5f, 0f, 0f));    // ids 2 a 16: el anillo queda lleno
            }

            Assert.That(_model.Count, Is.EqualTo(16));
            Assert.That(_recycled.Received.Count, Is.EqualTo(0));

            Explode(new Vector3(500f, 0f, 0f));

            Assert.That(_recycled.Received.Count, Is.EqualTo(1));
            Assert.That(_recycled.Received[0].CraterId, Is.EqualTo(1), "el 1 sigue siendo el más viejo aunque creció");
        }

        [Test]
        public void Ring_CapacityIsConfigurable()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.Capacity = 3;
            Rebuild(settings);

            for (int i = 0; i < 5; i++)
            {
                Explode(new Vector3(i * 5f, 0f, 0f));
            }

            Assert.That(_model.Count, Is.EqualTo(3));
            Assert.That(_recycled.Received.Count, Is.EqualTo(2));
        }

        [Test]
        public void Ring_NeverExceedsItsCapacity_AndEveryEventIsConsistent_UnderRandomExplosions()
        {
            var random = new XorShiftRandom(4242);
            var live = new HashSet<int>();
            using (_bus.Subscribe<CraterCreated>((in CraterCreated f) => live.Add(f.CraterId)))
            using (_bus.Subscribe<CraterRecycled>((in CraterRecycled f) =>
                Assert.That(live.Remove(f.CraterId), Is.True, "se reciclo un cráter que no estaba vivo: " + f.CraterId)))
            {
                for (int i = 0; i < 600; i++)
                {
                    var position = new Vector3(random.Range(-30f, 30f), 0f, random.Range(-30f, 30f));
                    _bus.Publish(new ExplosionOccurred(
                        ExplosionKind.Shell, position, Vector3.up, random.Range(0.5f, 4f), random.Range(0f, 1f), SurfaceKind.Dirt));
                    Assert.That(_model.Count, Is.LessThanOrEqualTo(CraterSettings.DefaultCapacity));
                    Assert.That(live.Count, Is.EqualTo(_model.Count), "los eventos y el modelo coinciden (explosión " + i + ")");
                }
            }
        }

        // ---------------------------------------------------------------- ajustes

        [Test]
        public void Settings_ZeroFields_FallBackToDefaults()
        {
            using var model = new CraterModel(new DomainBus(_log), default(CraterSettings));

            Assert.That(model.Settings.Capacity, Is.EqualTo(16));
            Assert.That(model.Settings.MergeDistance, Is.EqualTo(CraterSettings.DefaultMergeDistance));
            Assert.That(model.Settings.MinPower, Is.EqualTo(CraterSettings.DefaultMinPower));
            Assert.That(model.Settings.RadiusScale, Is.EqualTo(CraterSettings.DefaultRadiusScale));
            Assert.That(model.Settings.MergeGrowth, Is.EqualTo(CraterSettings.DefaultMergeGrowth));
            Assert.That(model.Settings.MaxRadius, Is.EqualTo(CraterSettings.DefaultMaxRadius));
        }

        [Test]
        public void Settings_CapacityIsClampedToTheHardLimit()
        {
            CraterSettings settings = CraterSettings.CreateDefault();
            settings.Capacity = 100000;

            using var model = new CraterModel(new DomainBus(_log), settings);

            Assert.That(model.Settings.Capacity, Is.EqualTo(CraterSettings.MaxCapacity));
        }

        // ---------------------------------------------------------------- estaciones

        [Test]
        public void Station_Ex05_ExplosionThenAMergingOneThenAFarOne()
        {
            // EX-05: 0,5 explosión de radio 2; 2,5 otra a 0,6 m (fusiona); 4,5 una tercera en otro lugar.
            var center = new Vector3(0f, 0f, 0f);
            Explode(center, radius: 2f);
            Assert.That(_created.Received.Count, Is.EqualTo(1));
            Assert.That((_created.Last.Position - center).magnitude, Is.LessThanOrEqualTo(0.05f), "centrado en la explosión");
            Assert.That(_created.Last.Radius, Is.EqualTo(2f).Within(0.2f), "radio = factor x radio, 10 % de tolerancia");

            Explode(new Vector3(0.6f, 0f, 0f), radius: 2f);
            Assert.That(_model.Count, Is.EqualTo(1), "sigue habiendo uno solo");
            Assert.That(_created.Last.Radius, Is.GreaterThan(2f), "y creció");

            Explode(new Vector3(-4f, 0f, 3f), radius: 2f);
            Assert.That(_model.Count, Is.EqualTo(2));
            Assert.That(_created.Last.CraterId, Is.EqualTo(2));
        }

        [Test]
        public void Station_Ex05_TheSeventeenthDistinctCraterRecyclesTheOldestOne()
        {
            for (int i = 0; i < 17; i++)
            {
                Explode(new Vector3((i % 6) * 6f, 0f, (i / 6) * 6f));
            }

            Assert.That(_recycled.Received.Count, Is.EqualTo(1));
            Assert.That(_recycled.Received[0].CraterId, Is.EqualTo(1));
        }

        [Test]
        public void Station_Ec01_FiveShellsInADisk_NeverMakeMoreThanFiveCraters_AndCloseOnesMerge()
        {
            // EC-01: 5 proyectiles dentro de un disco de radio 4 -> a lo sumo 5 cráteres (por fusión, menos).
            var random = new XorShiftRandom(123);
            for (int shell = 0; shell < 5; shell++)
            {
                float angle = random.Range(0f, 6.2831853f);
                float distance = 4f * Mathf.Sqrt(random.Value01());
                var position = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                Explode(position, radius: 2.5f);
            }

            Assert.That(_model.Count, Is.LessThanOrEqualTo(5));
            Assert.That(_model.Count, Is.GreaterThanOrEqualTo(1));
        }

        // ---------------------------------------------------------------- ciclo de vida del modelo

        [Test]
        public void Dispose_ReleasesTheSubscription_AndStopsReacting()
        {
            int withModel = _bus.SubscriptionCount;

            _model.Dispose();
            Explode(Vector3.zero);

            Assert.That(withModel - _bus.SubscriptionCount, Is.EqualTo(1));
            Assert.That(_created.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_IsIdempotent()
        {
            _model.Dispose();
            Assert.DoesNotThrow(() => _model.Dispose());
        }

        [Test]
        public void Constructor_RejectsANullBus()
        {
            Assert.Throws<ArgumentNullException>(() => new CraterModel(null, CraterSettings.CreateDefault()));
        }

        // ---------------------------------------------------------------- ayudas

        private void Build(CraterSettings settings)
        {
            _bus = new DomainBus(_log);
            _model = new CraterModel(_bus, settings);
            _created = new Spy<CraterCreated>(_bus);
            _recycled = new Spy<CraterRecycled>(_bus);
        }

        private void Rebuild(CraterSettings settings)
        {
            _created.Dispose();
            _recycled.Dispose();
            _model.Dispose();
            Build(settings);
        }

        private void Explode(Vector3 position, float radius = 2f, float power = 1f)
        {
            _bus.Publish(new ExplosionOccurred(ExplosionKind.Shell, position, Vector3.up, radius, power, SurfaceKind.Dirt));
        }

        /// <summary>Espía de hechos de un tipo.</summary>
        private sealed class Spy<T> : IDisposable where T : struct, IDomainMessage
        {
            public readonly List<T> Received = new List<T>();
            private readonly ISubscription _subscription;

            public Spy(IDomainBus bus)
            {
                _subscription = bus.Subscribe<T>(OnMessage);
            }

            public T Last => Received[Received.Count - 1];

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnMessage(in T message)
            {
                Received.Add(message);
            }
        }
    }
}
