// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>GrenadeMirrorModel: vuelo, rebotes, duplicados, orden invertido, granadas idas, tope y reinicio.</summary>
    [Category("GameModels")]
    public sealed class GrenadeMirrorModelTests
    {
        private ModelRig _rig;
        private GrenadeMirrorModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new GrenadeMirrorModel(_rig.Bus, _rig.Clock, GrenadeMirrorSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        [Test]
        public void HappyPath_ThrowBounceGone()
        {
            _rig.Grenade(-3, GrenadeStage.Thrown, new Vector3(0f, 1.5f, 0f), fuse: 3.5f);
            _rig.Advance(0.6f);
            _rig.Grenade(-3, GrenadeStage.Bounced, new Vector3(0f, 0f, 6f));
            _rig.Advance(0.4f);
            _rig.Grenade(-3, GrenadeStage.Bounced, new Vector3(0f, 0f, 8f));
            _rig.Grenade(-3, GrenadeStage.Gone, new Vector3(0f, 0f, 8.5f));

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "GrenadeFlightStarted", "GrenadeBounced", "GrenadeBounced" }));
            GrenadeFlightStarted flight = _rig.Facts.Last<GrenadeFlightStarted>();
            Assert.That(flight.GrenadeId, Is.EqualTo(-3));
            Assert.That(flight.Origin, Is.EqualTo(new Vector3(0f, 1.5f, 0f)));
            Assert.That(flight.FuseSeconds, Is.EqualTo(3.5f));
            Assert.That(flight.Kind, Is.EqualTo(GrenadeKind.Fragmentation));
            Assert.That(_rig.Facts.Last<GrenadeBounced>().Normal, Is.EqualTo(Vector3.up));
            Assert.That(_model.TrackedCount, Is.EqualTo(0));
        }

        [Test]
        public void DuplicateThrow_AndDuplicateBounce_ArePublishedOnce()
        {
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);
            _rig.Advance(0.5f);
            _rig.Grenade(-3, GrenadeStage.Bounced, new Vector3(0f, 0f, 5f));
            _rig.Advance(0.01f);
            _rig.Grenade(-3, GrenadeStage.Bounced, new Vector3(0f, 0f, 5.1f));

            Assert.That(_rig.Facts.Count<GrenadeFlightStarted>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<GrenadeBounced>(), Is.EqualTo(1));
        }

        [Test]
        public void InvertedOrder_BounceBeforeThrow_StartsTheFlightThere_AndTheLateThrowIsDropped()
        {
            _rig.Grenade(-3, GrenadeStage.Bounced, new Vector3(0f, 0f, 5f));
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "GrenadeFlightStarted", "GrenadeBounced" }));
            Assert.That(_rig.Facts.Last<GrenadeFlightStarted>().Origin, Is.EqualTo(new Vector3(0f, 0f, 5f)));
        }

        [Test]
        public void FlightSamples_InferABounce_WhenTheFallTurnsUp_OncePerBounce()
        {
            Sample(-3, Vector3.zero, new Vector3(0f, 3f, 5f));      // lanzamiento
            Sample(-3, new Vector3(0f, 1f, 2f), new Vector3(0f, -1f, 5f));
            Sample(-3, new Vector3(0f, 0f, 4f), new Vector3(0f, -4f, 5f));
            Sample(-3, new Vector3(0f, 0.1f, 4.5f), new Vector3(0f, 2f, 3f));   // rebotó
            Sample(-3, new Vector3(0f, 0.3f, 5f), new Vector3(0f, 1f, 3f));     // sube: nada
            Sample(-3, new Vector3(0f, 0.2f, 5.5f), new Vector3(0f, -0.2f, 3f)); // cae despacio
            Sample(-3, new Vector3(0f, 0.2f, 5.6f), new Vector3(0f, 0f, 3f));    // rodando: no es rebote

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "GrenadeFlightStarted", "GrenadeBounced" }));
            Assert.That(_rig.Facts.Last<GrenadeBounced>().Point, Is.EqualTo(new Vector3(0f, 0.1f, 4.5f)));
        }

        [Test]
        public void SkipBounceInference_LeavesOnlyExplicitBounces()
        {
            _model.Dispose();
            GrenadeMirrorSettings settings = GrenadeMirrorSettings.CreateDefault();
            settings.SkipBounceInference = true;
            _model = new GrenadeMirrorModel(_rig.Bus, _rig.Clock, settings);

            Sample(-3, Vector3.zero, new Vector3(0f, -4f, 5f));
            Sample(-3, Vector3.one, new Vector3(0f, 2f, 5f));

            Assert.That(_rig.Facts.Count<GrenadeBounced>(), Is.EqualTo(0));
        }

        private void Sample(int id, Vector3 position, Vector3 velocity)
        {
            _rig.Advance(0.1f);
            _rig.Publish(new GrenadeObserved(new EntityId(id), new EntityId(1), GrenadeStage.Thrown, GrenadeKind.Fragmentation,
                position, velocity, Vector3.zero, 2f));
        }

        [Test]
        public void IgnoreUnseenBounces_DropsBouncesOfUnknownGrenades()
        {
            _model.Dispose();
            GrenadeMirrorSettings settings = GrenadeMirrorSettings.CreateDefault();
            settings.IgnoreUnseenBounces = true;
            _model = new GrenadeMirrorModel(_rig.Bus, _rig.Clock, settings);

            _rig.Grenade(-3, GrenadeStage.Bounced, Vector3.zero);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }

        [Test]
        public void AfterGone_LateMessagesOfThatGrenade_AreDropped()
        {
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);
            _rig.Grenade(-3, GrenadeStage.Gone, Vector3.zero);
            _rig.Facts.Clear();

            _rig.Grenade(-3, GrenadeStage.Bounced, Vector3.one);
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.one);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }

        [Test]
        public void TwoGrenades_AreTrackedApart()
        {
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);
            _rig.Grenade(-4, GrenadeStage.Thrown, Vector3.one);
            _rig.Grenade(-3, GrenadeStage.Bounced, new Vector3(0f, 0f, 2f));
            _rig.Grenade(-4, GrenadeStage.Bounced, new Vector3(0f, 0f, 2f));

            Assert.That(_rig.Facts.Count<GrenadeFlightStarted>(), Is.EqualTo(2));
            Assert.That(_rig.Facts.Count<GrenadeBounced>(), Is.EqualTo(2));
            Assert.That(_model.TrackedCount, Is.EqualTo(2));
        }

        [Test]
        public void MaxTracked_ForgetsTheOldest()
        {
            _model.Dispose();
            GrenadeMirrorSettings settings = GrenadeMirrorSettings.CreateDefault();
            settings.MaxTracked = 2;
            _model = new GrenadeMirrorModel(_rig.Bus, _rig.Clock, settings);

            _rig.Grenade(-1, GrenadeStage.Thrown, Vector3.zero);
            _rig.Grenade(-2, GrenadeStage.Thrown, Vector3.zero);
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);

            Assert.That(_model.TrackedCount, Is.EqualTo(2));
            Assert.That(_model.IsTracked(-1), Is.False);
            Assert.That(_model.IsTracked(-3), Is.True);
        }

        [Test]
        public void InvalidInput_IsDropped_AndValuesSanitized()
        {
            _rig.Grenade(0, GrenadeStage.Thrown, Vector3.zero);
            _rig.Grenade(-3, GrenadeStage.Thrown, new Vector3(float.PositiveInfinity, 0f, 0f));
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _rig.Publish(new GrenadeObserved(new EntityId(-3), new EntityId(1), GrenadeStage.Thrown, GrenadeKind.Fragmentation,
                Vector3.zero, new Vector3(float.NaN, 0f, 0f), Vector3.zero, -2f));

            GrenadeFlightStarted flight = _rig.Facts.Last<GrenadeFlightStarted>();
            Assert.That(flight.Velocity, Is.EqualTo(Vector3.zero));
            Assert.That(flight.FuseSeconds, Is.EqualTo(0f));
        }

        [Test]
        public void HardResync_ForgetsAll_SoTheSameIdCanBeThrownAgain()
        {
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);
            _rig.Grenade(-3, GrenadeStage.Gone, Vector3.zero);
            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);

            Assert.That(_rig.Facts.Count<GrenadeFlightStarted>(), Is.EqualTo(2));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Grenade(-3, GrenadeStage.Thrown, Vector3.zero);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }
    }
}
