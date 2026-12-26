// VFXFinal · WP-14 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.View;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>ViewRegistry, ViewCameras vacía y CameraShakeSettings: lógica sin motor (corre también en VfxTestRunner).</summary>
    [Category("Pure")]
    public sealed class ViewRegistryTests
    {
        private interface IItem
        {
        }

        private sealed class Item : IItem
        {
        }

        [Test]
        public void Register_ByType_InOrder_WithoutDuplicates()
        {
            var registry = new ViewRegistry();
            var a = new Item();
            var b = new Item();

            registry.Register<IItem>(a);
            registry.Register<IItem>(b);
            registry.Register<IItem>(a);

            IReadOnlyList<IItem> all = registry.All<IItem>();
            Assert.That(all, Is.EqualTo(new IItem[] { a, b }));
            Assert.That(registry.All<Item>().Count, Is.EqualTo(0), "la clave es el tipo exacto");
        }

        [Test]
        public void Unregister_AndClear_KeepTheReturnedListValid()
        {
            var registry = new ViewRegistry();
            var a = new Item();
            var b = new Item();
            registry.Register<IItem>(a);
            registry.Register<IItem>(b);
            IReadOnlyList<IItem> all = registry.All<IItem>();

            registry.Unregister<IItem>(a);
            registry.Unregister<IItem>(new Item());
            Assert.That(all, Is.EqualTo(new IItem[] { b }));

            registry.Clear();
            Assert.That(all.Count, Is.EqualTo(0));
            registry.Register<IItem>(a);
            Assert.That(all.Count, Is.EqualTo(1), "la misma lista sigue viva después de Clear");
        }

        [Test]
        public void Register_Null_Throws()
        {
            var registry = new ViewRegistry();

            Assert.Throws<System.ArgumentNullException>(() => registry.Register<IItem>(null));
        }

        [Test]
        public void ViewCameras_Empty_HasNoPrimary()
        {
            var cameras = new ViewCameras();
            cameras.Set(null);

            Assert.That(cameras.Count, Is.EqualTo(0));
            Assert.That(cameras.Primary, Is.Null);
            Assert.That(cameras.Version, Is.EqualTo(1));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => cameras.Get(0));
        }

        [TestCase(0f, 1f)]
        [TestCase(6f, 1f)]
        [TestCase(23f, 0.25f)]
        [TestCase(40f, 0f)]
        [TestCase(100f, 0f)]
        public void CameraShake_AttenuationByDistance(float distance, float expected)
        {
            CameraShakeSettings settings = CameraShakeSettings.CreateDefault();   // 6 m pleno, 40 m nada, cuadrática

            Assert.That(settings.AttenuationAt(distance), Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void CameraShake_StrengthBelowMinimum_IsZero()
        {
            CameraShakeSettings settings = CameraShakeSettings.CreateDefault();

            Assert.That(settings.StrengthAt(1f, 2f), Is.EqualTo(1f));
            Assert.That(settings.StrengthAt(0.5f, 23f), Is.EqualTo(0.125f).Within(1e-4f));
            Assert.That(settings.StrengthAt(0.05f, 23f), Is.EqualTo(0f), "0,0125 < mínimo 0,02");
            Assert.That(settings.StrengthAt(3f, 0f), Is.EqualTo(1f), "la fuerza del cue se recorta a 1");
        }
    }
}
