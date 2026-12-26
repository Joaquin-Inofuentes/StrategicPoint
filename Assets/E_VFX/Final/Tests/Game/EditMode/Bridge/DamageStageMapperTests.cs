// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Bridge;
using NUnit.Framework;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>DamageStageMapper: vida del ObstacleMarker -> etapa de DestructibleObserved.</summary>
    [Category("Bridge")]
    public sealed class DamageStageMapperTests
    {
        [TestCase(150, 150, false, 0)]
        [TestCase(80, 150, false, 0)]
        [TestCase(70, 150, false, 1)]
        [TestCase(1, 150, false, 1)]
        [TestCase(0, 150, false, 1)]
        [TestCase(0, 150, true, 2)]
        [TestCase(120, 150, true, 2)]
        public void ThreeStages(int current, int max, bool collapsed, int expected)
        {
            DamageStage s = new DamageStageMapper().Map(current, max, collapsed);
            Assert.That(s.Stage, Is.EqualTo(expected));
            Assert.That(s.StageCount, Is.EqualTo(3));
            Assert.That(s.Collapsed, Is.EqualTo(collapsed));
            Assert.That(s.Changed, Is.False);
        }

        [Test]
        public void Integrity_IsClampedAndZeroWhenCollapsed()
        {
            var m = new DamageStageMapper(4);
            Assert.That(m.Map(75, 150, false).Integrity01, Is.EqualTo(0.5f).Within(1e-6f));
            Assert.That(m.Map(-10, 150, false).Integrity01, Is.EqualTo(0f));
            Assert.That(m.Map(999, 150, false).Integrity01, Is.EqualTo(1f));
            Assert.That(m.Map(50, 150, true).Integrity01, Is.EqualTo(0f));
            Assert.That(m.Map(5, 0, false).Integrity01, Is.EqualTo(1f));
            Assert.That(m.Map(75, 150, false).Stage, Is.EqualTo(1));
        }

        [Test]
        public void Update_FlagsOnlyStageChanges()
        {
            var m = new DamageStageMapper();
            var id = new EntityId(-7);
            Assert.That(m.Update(id, 150, 150, false).Changed, Is.False, "entero la primera vez");
            Assert.That(m.Update(id, 100, 150, false).Changed, Is.False);
            Assert.That(m.Update(id, 60, 150, false).Changed, Is.True);
            Assert.That(m.Update(id, 30, 150, false).Changed, Is.False);
            Assert.That(m.Update(id, 0, 150, true).Changed, Is.True);
            Assert.That(m.TrackedCount, Is.EqualTo(1));
            m.Release(id);
            Assert.That(m.TrackedCount, Is.EqualTo(0));
            Assert.That(m.Update(new EntityId(-8), 10, 150, false).Changed, Is.True, "ya dañado la primera vez");
            m.Clear();
            Assert.That(m.TrackedCount, Is.EqualTo(0));
            Assert.That(() => new DamageStageMapper(1), Throws.TypeOf<System.ArgumentOutOfRangeException>());
        }
    }
}
