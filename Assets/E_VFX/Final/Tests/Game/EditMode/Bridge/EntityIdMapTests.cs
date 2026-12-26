// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Bridge;
using NUnit.Framework;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>EntityIdMap: ids negativos por referencia para lo que no es soldado (anexo D SP, 4.2).</summary>
    [Category("Bridge")]
    public sealed class EntityIdMapTests
    {
        /// <summary>Objeto que se dice igual a todos: el mapa tiene que comparar por referencia igual.</summary>
        private sealed class EqualToEverything
        {
            public override bool Equals(object obj) => true;

            public override int GetHashCode() => 1;
        }

        [Test]
        public void NewObjects_GetNegativeIds_StableUntilReleased()
        {
            var map = new EntityIdMap<object>();
            var a = new object();
            var b = new object();
            EntityId idA = map.GetOrAssign(a);
            EntityId idB = map.GetOrAssign(b);
            Assert.That(idA.Value, Is.EqualTo(-1));
            Assert.That(idB.Value, Is.EqualTo(-2));
            Assert.That(map.GetOrAssign(a), Is.EqualTo(idA));
            Assert.That(map.Count, Is.EqualTo(2));
            Assert.That(map.TryGet(b, out EntityId again), Is.True);
            Assert.That(again, Is.EqualTo(idB));
        }

        [Test]
        public void Release_ForgetsTheObject_AndNeverReusesTheNumber()
        {
            var map = new EntityIdMap<object>();
            var a = new object();
            EntityId first = map.GetOrAssign(a);
            Assert.That(map.Release(a), Is.EqualTo(first));
            Assert.That(map.Release(a), Is.EqualTo(EntityId.None));
            Assert.That(map.TryGet(a, out _), Is.False);
            EntityId second = map.GetOrAssign(a);
            Assert.That(second, Is.Not.EqualTo(first));
            map.Clear();
            Assert.That(map.Count, Is.EqualTo(0));
            Assert.That(map.GetOrAssign(new object()).Value, Is.EqualTo(-3));
        }

        [Test]
        public void ComparesByReference_NotByEquals()
        {
            var map = new EntityIdMap<EqualToEverything>();
            Assert.That(map.GetOrAssign(new EqualToEverything()), Is.Not.EqualTo(map.GetOrAssign(new EqualToEverything())));
            Assert.That(map.Count, Is.EqualTo(2));
        }

        [Test]
        public void Null_IsNone_AndSoldiersKeepTheirPositiveId()
        {
            var map = new EntityIdMap<object>();
            Assert.That(map.GetOrAssign(null), Is.EqualTo(EntityId.None));
            Assert.That(map.TryGet(null, out EntityId none), Is.False);
            Assert.That(none, Is.EqualTo(EntityId.None));
            Assert.That(map.Release(null), Is.EqualTo(EntityId.None));
            Assert.That(EntityIdMap<object>.ForSoldier(17).Value, Is.EqualTo(17));
            Assert.That(EntityIdMap<object>.ForSoldier(0).IsNone, Is.True);
            Assert.That(EntityIdMap<object>.ForSoldier(-5).IsNone, Is.True);
        }
    }
}
