// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>ViewPoolService: ciclo Prewarmed -> Rented -> Finishing -> Prewarmed, desbordes, vida máxima y enlace.</summary>
    [Category("ViewBase")]
    public sealed class ViewPoolTests
    {
        private TestScope _scope;
        private GameObject _template;
        private PooledProbe _prefab;

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope();
            _template = new GameObject("Plantilla");
            _prefab = _template.AddComponent<PooledProbe>();
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope.Dispose();
            Object.DestroyImmediate(_template);
        }

        private static PoolSettings Settings(int prewarm, int max, OverflowPolicy overflow, float maxLifetime = 0f)
        {
            return new PoolSettings(prewarm, max, overflow, maxLifetime);
        }

        [Test]
        public void Prewarm_IsSpreadOverTicks_AndFlushCreatesTheRest()
        {
            _scope.Pools.PrewarmPerTick = 2;
            _scope.Pools.Prewarm(_prefab, Settings(5, 8, OverflowPolicy.DropNew));
            Assert.That(_scope.Pools.InstanceCount, Is.EqualTo(0), "Prewarm no crea en el acto");

            _scope.Advance(0.1f, 1);
            Assert.That(_scope.Pools.InstanceCount, Is.EqualTo(2));
            Assert.That(_scope.Pools.PendingPrewarm, Is.EqualTo(3));

            _scope.Pools.FlushPrewarm();
            Assert.That(_scope.Pools.InstanceCount, Is.EqualTo(5));
            Assert.That(_scope.Pools.PendingPrewarm, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [Test]
        public void Rent_ReusesAPrewarmedInstance_PlacesActivatesAndCallsOnRent()
        {
            PoolSettings settings = Settings(1, 4, OverflowPolicy.DropNew);
            _scope.Pools.Prewarm(_prefab, settings);
            _scope.Pools.FlushPrewarm();

            PooledProbe rented = _scope.Pools.Rent(_prefab, new Vector3(1f, 2f, 3f), Quaternion.identity, settings);

            Assert.That(rented, Is.Not.Null);
            Assert.That(rented, Is.Not.SameAs(_prefab));
            Assert.That(_scope.Pools.InstanceCount, Is.EqualTo(1), "usó la prewarmeada");
            Assert.That(rented.gameObject.activeSelf, Is.True);
            Assert.That(rented.transform.position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
            Assert.That(rented.Rents, Is.EqualTo(1));
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            Assert.That(_scope.Pools.TryGetState(rented, out PoolState state) && state == PoolState.Rented, Is.True);
        }

        [Test]
        public void Return_CallsOnReturn_DeactivatesAndFreesIt_Idempotent()
        {
            PoolSettings settings = Settings(0, 4, OverflowPolicy.DropNew);
            PooledProbe rented = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            _scope.Pools.Return(rented);
            _scope.Pools.Return(rented);

            Assert.That(rented.Returns, Is.EqualTo(1));
            Assert.That(rented.gameObject.activeSelf, Is.False);
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Pools.TryGetState(rented, out PoolState state) && state == PoolState.Prewarmed, Is.True);
            Assert.That(_scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings), Is.SameAs(rented));
        }

        [Test]
        public void Tick_ReturnsFinishedInstances()
        {
            PoolSettings settings = Settings(0, 4, OverflowPolicy.DropNew);
            PooledProbe a = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);
            PooledProbe b = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            a.Finished = true;
            _scope.Advance(0.1f, 1);

            Assert.That(a.Returns, Is.EqualTo(1));
            Assert.That(b.Returns, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
        }

        [Test]
        public void MaxLifetime_ForcesTheEnd_WithTheScopeClock()
        {
            PoolSettings settings = Settings(0, 4, OverflowPolicy.DropNew, 1f);
            PooledProbe rented = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            _scope.Advance(0.5f, 5);
            Assert.That(rented.Returns, Is.EqualTo(0));

            _scope.Advance(0.75f, 5);
            Assert.That(rented.Returns, Is.EqualTo(1), "vencida aunque IsFinished sea false");
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [Test]
        public void Overflow_RecycleOldest_ReturnsTheOldestAndReusesIt()
        {
            PoolSettings settings = Settings(0, 2, OverflowPolicy.RecycleOldest);
            PooledProbe first = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);
            _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            PooledProbe third = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            Assert.That(third, Is.SameAs(first));
            Assert.That(first.Returns, Is.EqualTo(1));
            Assert.That(first.Rents, Is.EqualTo(2));
            Assert.That(_scope.Pools.InstanceCount, Is.EqualTo(2));
            Assert.That(_scope.RentedCount, Is.EqualTo(2));
        }

        [Test]
        public void Overflow_DropNew_ReturnsNull()
        {
            PoolSettings settings = Settings(0, 1, OverflowPolicy.DropNew);
            _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            Assert.That(_scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings), Is.Null);
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
        }

        [Test]
        public void Overflow_Grow_CreatesBeyondMax()
        {
            PoolSettings settings = Settings(0, 1, OverflowPolicy.Grow);
            _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);
            _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            Assert.That(_scope.Pools.InstanceCount, Is.EqualTo(2));
            Assert.That(_scope.RentedCount, Is.EqualTo(2));
        }

        [Test]
        public void KeyIsThePrefab_TwoPrefabsAreTwoPools()
        {
            var otherTemplate = new GameObject("OtraPlantilla");
            try
            {
                PooledProbe other = otherTemplate.AddComponent<PooledProbe>();
                PoolSettings settings = Settings(0, 1, OverflowPolicy.DropNew);

                Assert.That(_scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings), Is.Not.Null);
                Assert.That(_scope.Pools.Rent(other, Vector3.zero, Quaternion.identity, settings), Is.Not.Null);
                Assert.That(_scope.Pools.PoolCount, Is.EqualTo(2));
                Assert.That(_scope.Pools.RentedCountOf(_prefab), Is.EqualTo(1));
                Assert.That(_scope.Pools.RentedCountOf(other), Is.EqualTo(1));
            }
            finally
            {
                _scope.Pools.ReturnAll();
                Object.DestroyImmediate(otherTemplate);
            }
        }

        [Test]
        public void Instances_AreBoundToTheScope_AndHearResetWhileFree()
        {
            _scope.Pools.Prewarm(_prefab, Settings(2, 2, OverflowPolicy.DropNew));
            _scope.Pools.FlushPrewarm();
            Assert.That(_scope.ViewScope.BoundCount, Is.EqualTo(2));

            _scope.Publish(new ResetCue());

            PooledProbe rented = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, Settings(2, 2, OverflowPolicy.DropNew));
            Assert.That(rented.Resets, Is.EqualTo(1), "escuchó ResetCue estando libre e inactiva");
            Assert.That(rented.Bound, Is.True);
        }

        [Test]
        public void ReturnAll_AndUnbind_LeaveNothingRentedNorSubscribed()
        {
            PoolSettings settings = Settings(0, 4, OverflowPolicy.DropNew);
            _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);
            _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            _scope.Pools.ReturnAll();
            _scope.Unbind();

            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_DestroysInstances_AndRentThrowsAfter()
        {
            PoolSettings settings = Settings(0, 4, OverflowPolicy.DropNew);
            PooledProbe rented = _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings);

            _scope.Pools.Dispose();

            Assert.That(rented.Returns, Is.EqualTo(1));
            Assert.That(_scope.Pools.InstanceCount, Is.EqualTo(0));
            Assert.Throws<System.ObjectDisposedException>(() => _scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, settings));
        }

        [Test]
        public void MaxNotSet_IsWarned_AndUsesPrewarmAsMax()
        {
            _scope.Pools.Prewarm(_prefab, Settings(3, 0, OverflowPolicy.DropNew));

            Assert.That(_scope.Log.Warnings.Count, Is.EqualTo(1));
            for (int i = 0; i < 3; i++)
            {
                Assert.That(_scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, Settings(3, 0, OverflowPolicy.DropNew)), Is.Not.Null);
            }

            Assert.That(_scope.Pools.Rent(_prefab, Vector3.zero, Quaternion.identity, Settings(3, 0, OverflowPolicy.DropNew)), Is.Null);
        }
    }

    /// <summary>Vista de pool de prueba: termina cuando el test lo dice.</summary>
    internal sealed class PooledProbe : CueViewBehaviour, IPooledView
    {
        public int Rents;
        public int Returns;
        public int Resets;
        public bool Finished;

        public bool Bound => IsBound;

        public bool IsFinished => Finished;

        public void OnRent()
        {
            Rents++;
            Finished = false;
        }

        public void OnReturn()
        {
            Returns++;
        }

        protected override void OnBind()
        {
        }

        protected override void OnReset()
        {
            Resets++;
        }
    }
}
