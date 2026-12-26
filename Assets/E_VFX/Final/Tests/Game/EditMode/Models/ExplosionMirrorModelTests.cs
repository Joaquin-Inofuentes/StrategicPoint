// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>ExplosionMirrorModel: traducción, saneado, duplicados, orden y reinicio.</summary>
    [Category("GameModels")]
    public sealed class ExplosionMirrorModelTests
    {
        private ModelRig _rig;
        private ExplosionMirrorModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new ExplosionMirrorModel(_rig.Bus, _rig.Clock, ExplosionMirrorSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        [Test]
        public void Observed_IsPublishedAsExplosionOccurred_WithTheGameValues()
        {
            var at = new Vector3(3f, 0f, 4f);
            _rig.Publish(new ExplosionObserved(ExplosionSource.Projectile, ExplosionKind.Shell, at, new Vector3(0f, 2f, 0f), 7f,
                0.6f, SurfaceKind.Concrete, new EntityId(1), EntityId.None));

            ExplosionOccurred occurred = _rig.Facts.Last<ExplosionOccurred>();
            Assert.That(occurred.Kind, Is.EqualTo(ExplosionKind.Shell));
            Assert.That(occurred.Position, Is.EqualTo(at));
            Assert.That(occurred.Normal, Is.EqualTo(Vector3.up), "la normal se normaliza");
            Assert.That(occurred.Radius, Is.EqualTo(7f));
            Assert.That(occurred.Power01, Is.EqualTo(0.6f));
            Assert.That(occurred.Surface, Is.EqualTo(SurfaceKind.Concrete));
        }

        [Test]
        public void MissingValues_AreSanitized()
        {
            _rig.Publish(new ExplosionObserved(ExplosionSource.Unknown, ExplosionKind.Grenade, Vector3.zero, Vector3.zero, 0f,
                float.NaN, SurfaceKind.Dirt, EntityId.None, EntityId.None));

            ExplosionOccurred occurred = _rig.Facts.Last<ExplosionOccurred>();
            Assert.That(occurred.Radius, Is.EqualTo(ExplosionMirrorSettings.DefaultRadiusValue));
            Assert.That(occurred.Power01, Is.EqualTo(1f));
            Assert.That(occurred.Normal, Is.EqualTo(Vector3.up));
        }

        [Test]
        public void PowerAboveOne_IsClamped_AndNonFinitePositions_AreDropped()
        {
            _rig.Explosion(ExplosionSource.Vehicle, Vector3.one, power01: 3f);
            _rig.Explosion(ExplosionSource.Vehicle, new Vector3(float.NaN, 0f, 0f));

            Assert.That(_rig.Facts.Count<ExplosionOccurred>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Last<ExplosionOccurred>().Power01, Is.EqualTo(1f));
        }

        [Test]
        public void TheSameExplosionReportedTwice_IsPublishedOnce()
        {
            _rig.Explosion(ExplosionSource.HandGrenade, new Vector3(10f, 0f, 0f));
            _rig.Explosion(ExplosionSource.HandGrenade, new Vector3(10.3f, 0f, 0f));   // mismo cuadro, 0,3 m

            Assert.That(_rig.Facts.Count<ExplosionOccurred>(), Is.EqualTo(1));
            Assert.That(_model.PublishedCount, Is.EqualTo(1));
        }

        [Test]
        public void TwoRealExplosions_ArePublished_FarApart_LaterOrFromAnotherSource()
        {
            _rig.Explosion(ExplosionSource.HandGrenade, Vector3.zero);
            _rig.Explosion(ExplosionSource.HandGrenade, new Vector3(5f, 0f, 0f));      // lejos
            _rig.Explosion(ExplosionSource.Vehicle, Vector3.zero);                     // otro origen
            _rig.Advance(0.5f);
            _rig.Explosion(ExplosionSource.HandGrenade, Vector3.zero);                 // más tarde

            Assert.That(_rig.Facts.Count<ExplosionOccurred>(), Is.EqualTo(4));
        }

        [Test]
        public void ManyExplosions_InOneFrame_AreAllPublished_WhenDistinct()
        {
            for (int i = 0; i < 20; i++)
            {
                _rig.Explosion(ExplosionSource.Projectile, new Vector3(i * 3f, 0f, 0f));
            }

            Assert.That(_rig.Facts.Count<ExplosionOccurred>(), Is.EqualTo(20));
        }

        [Test]
        public void HardResync_ForgetsTheDuplicateMemory_SectorLoadedDoesNot()
        {
            _rig.Explosion(ExplosionSource.Charge, Vector3.zero);
            _rig.Resync(ResyncReason.SectorLoaded);
            _rig.Explosion(ExplosionSource.Charge, Vector3.zero);
            Assert.That(_rig.Facts.Count<ExplosionOccurred>(), Is.EqualTo(1));

            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Explosion(ExplosionSource.Charge, Vector3.zero);

            Assert.That(_rig.Facts.Count<ExplosionOccurred>(), Is.EqualTo(2));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Explosion(ExplosionSource.Charge, Vector3.zero);

            Assert.That(_rig.Facts.Count<ExplosionOccurred>(), Is.EqualTo(0));
        }

        [Test]
        public void Settings_ZeroOrNaN_FallBackToDefaults()
        {
            ExplosionMirrorSettings resolved = new ExplosionMirrorSettings { DefaultRadius = float.NaN }.Resolved();

            Assert.That(resolved.DefaultRadius, Is.EqualTo(ExplosionMirrorSettings.DefaultRadiusValue));
            Assert.That(resolved.DedupeSeconds, Is.EqualTo(ExplosionMirrorSettings.DefaultDedupeSeconds));
            Assert.That(resolved.DedupeDistance, Is.EqualTo(ExplosionMirrorSettings.DefaultDedupeDistance));
        }
    }
}
