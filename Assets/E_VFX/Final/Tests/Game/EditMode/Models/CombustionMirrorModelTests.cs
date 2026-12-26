// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>CombustionMirrorModel: objetos, áreas, contagio, duplicados, orden invertido y reinicio.</summary>
    [Category("GameModels")]
    public sealed class CombustionMirrorModelTests
    {
        private ModelRig _rig;
        private CombustionMirrorModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new CombustionMirrorModel(_rig.Bus, CombustionMirrorSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        // ---------------------------------------------------------------- objetos

        [Test]
        public void Object_HappyPath_IgniteProgressBurnOut()
        {
            _rig.Ignition(-5, IgnitionState.Ignited, 0f, 0.3f);
            _rig.Ignition(-5, IgnitionState.Burning, 0.2f, 0.8f);
            _rig.Ignition(-5, IgnitionState.Burning, 0.5f, 0.9f);
            _rig.Ignition(-5, IgnitionState.BurnedOut, 1f, 0f);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[]
            {
                "IgnitionStarted", "BurnProgressChanged", "BurnProgressChanged", "BurnedOut",
            }));
            Assert.That(_rig.Facts.Of<BurnProgressChanged>()[1].Burn01, Is.EqualTo(0.5f));
            Assert.That(_model.IsBurning(new EntityId(-5)), Is.False);
        }

        [Test]
        public void SmallChanges_UnderTheStep_DoNotPublish_ButReachingFullBurnDoes()
        {
            _rig.Ignition(-5, IgnitionState.Ignited, 0.96f, 0.5f);
            _rig.Ignition(-5, IgnitionState.Burning, 0.97f, 0.51f);
            _rig.Ignition(-5, IgnitionState.Burning, 0.98f, 0.52f);
            Assert.That(_rig.Facts.Count<BurnProgressChanged>(), Is.EqualTo(0));

            _rig.Ignition(-5, IgnitionState.Burning, 1f, 0.52f);

            Assert.That(_rig.Facts.Count<BurnProgressChanged>(), Is.EqualTo(1));
        }

        [Test]
        public void DuplicateIgnition_AndDuplicateBurnOut_ArePublishedOnce()
        {
            _rig.Ignition(-5, IgnitionState.Ignited);
            _rig.Ignition(-5, IgnitionState.Ignited);
            _rig.Ignition(-5, IgnitionState.BurnedOut);
            _rig.Ignition(-5, IgnitionState.BurnedOut);

            Assert.That(_rig.Facts.Count<IgnitionStarted>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<BurnedOut>(), Is.EqualTo(1));
        }

        [Test]
        public void InvertedOrder_BurningBeforeIgnited_PublishesTheIgnitionFirst()
        {
            _rig.Ignition(-5, IgnitionState.Burning, 0.3f, 0.7f);
            _rig.Ignition(-5, IgnitionState.Ignited, 0.3f, 0.7f);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "IgnitionStarted", "BurnProgressChanged" }));
        }

        [Test]
        public void LateSamplesAfterBurnOut_AreDropped_ButANewIgnitionRestarts()
        {
            _rig.Ignition(-5, IgnitionState.Ignited);
            _rig.Ignition(-5, IgnitionState.BurnedOut);
            _rig.Facts.Clear();

            _rig.Ignition(-5, IgnitionState.Burning, 0.9f, 0.9f);
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _rig.Ignition(-5, IgnitionState.Ignited);
            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "IgnitionStarted" }));
        }

        [Test]
        public void BurnOutOfSomethingThatNeverBurned_IsDropped()
        {
            _rig.Ignition(-5, IgnitionState.BurnedOut);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- áreas

        [Test]
        public void Area_StartsAndEndsOnce()
        {
            _rig.Ignition(-6, IgnitionState.Ignited, radius: 3f, duration: 10f);
            _rig.Ignition(-6, IgnitionState.Burning, radius: 3f);
            _rig.Ignition(-6, IgnitionState.BurnedOut, radius: 3f);
            _rig.Ignition(-6, IgnitionState.BurnedOut, radius: 3f);
            _rig.Ignition(-6, IgnitionState.Burning, radius: 3f);   // muestra atrasada

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "FireAreaStarted", "FireAreaEnded" }));
            FireAreaStarted started = _rig.Facts.Last<FireAreaStarted>();
            Assert.That(started.AreaId, Is.EqualTo(-6));
            Assert.That(started.Radius, Is.EqualTo(3f));
            Assert.That(started.DurationSeconds, Is.EqualTo(10f));
            Assert.That(_rig.Facts.Last<FireAreaEnded>().Position, Is.EqualTo(new Vector3(-6f, 0f, 0f)));
        }

        [Test]
        public void Area_WithoutDuration_UsesTheDefault_AndCanRestartWithANewIgnition()
        {
            _rig.Ignition(-6, IgnitionState.Burning, radius: 2f);
            _rig.Ignition(-6, IgnitionState.BurnedOut, radius: 2f);
            _rig.Ignition(-6, IgnitionState.Ignited, radius: 2f);

            Assert.That(_rig.Facts.Count<FireAreaStarted>(), Is.EqualTo(2));
            Assert.That(_rig.Facts.Of<FireAreaStarted>()[0].DurationSeconds,
                Is.EqualTo(CombustionMirrorSettings.DefaultAreaSecondsValue));
        }

        // ---------------------------------------------------------------- contagio

        [Test]
        public void Spread_IsPublishedOncePerPair()
        {
            var from = new EntityId(-1);
            var to = new EntityId(-2);
            _rig.Publish(new FireSpreadObserved(from, to, Vector3.zero, Vector3.one));
            _rig.Publish(new FireSpreadObserved(from, to, Vector3.zero, Vector3.one));
            _rig.Publish(new FireSpreadObserved(to, from, Vector3.one, Vector3.zero));
            _rig.Publish(new FireSpreadObserved(from, from, Vector3.zero, Vector3.zero));
            _rig.Publish(new FireSpreadObserved(EntityId.None, to, Vector3.zero, Vector3.zero));

            Assert.That(_rig.Facts.Count<FireSpread>(), Is.EqualTo(2));
            Assert.That(_rig.Facts.Of<FireSpread>()[0].ToPosition, Is.EqualTo(Vector3.one));
        }

        // ---------------------------------------------------------------- reinicio y saneado

        [Test]
        public void HardResync_ForgetsFiresAndSpreads_SectorLoadedDoesNot()
        {
            _rig.Ignition(-5, IgnitionState.Ignited);
            _rig.Publish(new FireSpreadObserved(new EntityId(-1), new EntityId(-2), Vector3.zero, Vector3.one));
            _rig.Resync(ResyncReason.SectorLoaded);
            Assert.That(_model.IsBurning(new EntityId(-5)), Is.True);

            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Ignition(-5, IgnitionState.Ignited);
            _rig.Publish(new FireSpreadObserved(new EntityId(-1), new EntityId(-2), Vector3.zero, Vector3.one));

            Assert.That(_rig.Facts.Count<IgnitionStarted>(), Is.EqualTo(2));
            Assert.That(_rig.Facts.Count<FireSpread>(), Is.EqualTo(2));
        }

        [Test]
        public void InvalidInput_IsDropped_AndNaNValuesKeepThePreviousOnes()
        {
            _rig.Ignition(0, IgnitionState.Ignited);
            _rig.Publish(new IgnitionObserved(new EntityId(-5), IgnitionState.Ignited, new Vector3(float.NaN, 0f, 0f), 0f, 0f, 0f, 0f));
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _rig.Ignition(-5, IgnitionState.Ignited, 0.2f, 0.4f);
            _rig.Ignition(-5, IgnitionState.Burning, float.NaN, float.NaN);

            Assert.That(_rig.Facts.Count<BurnProgressChanged>(), Is.EqualTo(0));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Ignition(-5, IgnitionState.Ignited);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }
    }
}
