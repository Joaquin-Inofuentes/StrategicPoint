// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>DestructibleMirrorModel: etapas, destrucción única, duplicados, orden invertido y reinicio.</summary>
    [Category("GameModels")]
    public sealed class DestructibleMirrorModelTests
    {
        private ModelRig _rig;
        private DestructibleMirrorModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new DestructibleMirrorModel(_rig.Bus, DestructibleMirrorSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        [Test]
        public void HappyPath_StagesRise_ThenCollapse_PublishesTheLastStageAndDestroyedOnce()
        {
            _rig.Destructible(-9, DestructibleChange.Hit, 1, 4, 0.7f);
            _rig.Destructible(-9, DestructibleChange.Hit, 2, 4, 0.4f);
            _rig.Destructible(-9, DestructibleChange.Collapsed, 3, 4, 0f);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[]
            {
                "DestructibleStageChanged", "DestructibleStageChanged", "DestructibleStageChanged", "DestructibleDestroyed",
            }));
            var stages = _rig.Facts.Of<DestructibleStageChanged>().ConvertAll(s => s.Stage);
            Assert.That(stages, Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(_rig.Facts.Of<DestructibleStageChanged>()[2].Integrity01, Is.EqualTo(0f));
            Assert.That(_rig.Facts.Last<DestructibleDestroyed>().Material, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(_model.TryGetStage(new EntityId(-9), out int stage, out bool destroyed), Is.True);
            Assert.That(stage, Is.EqualTo(3));
            Assert.That(destroyed, Is.True);
        }

        [Test]
        public void HitsWithoutAStageChange_DoNotPublish()
        {
            _rig.Destructible(-9, DestructibleChange.Hit, 0, 4, 0.95f);
            _rig.Destructible(-9, DestructibleChange.Hit, 1, 4, 0.7f);
            _rig.Destructible(-9, DestructibleChange.Hit, 1, 4, 0.6f);   // mismo nivel

            Assert.That(_rig.Facts.Count<DestructibleStageChanged>(), Is.EqualTo(1));
        }

        [Test]
        public void AHitNeverReachesTheLastStage_OnlyACollapseDoes()
        {
            _rig.Destructible(-9, DestructibleChange.Hit, 3, 4, 0.01f);

            Assert.That(_rig.Facts.Last<DestructibleStageChanged>().Stage, Is.EqualTo(2));
            Assert.That(_rig.Facts.Count<DestructibleDestroyed>(), Is.EqualTo(0));
        }

        [Test]
        public void DuplicateCollapse_OrDemolitionAfterCollapse_PublishesDestroyedOnce()
        {
            _rig.Destructible(-9, DestructibleChange.Collapsed, 3);
            _rig.Destructible(-9, DestructibleChange.Collapsed, 3);
            _rig.Destructible(-9, DestructibleChange.Demolished, 3);
            _rig.Destructible(-9, DestructibleChange.Hit, 2);

            Assert.That(_rig.Facts.Count<DestructibleDestroyed>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<DestructibleStageChanged>(), Is.EqualTo(1));
        }

        [Test]
        public void InvertedOrder_AnOldHitAfterANewerOne_DoesNotGoBack()
        {
            _rig.Destructible(-9, DestructibleChange.Hit, 2);
            _rig.Destructible(-9, DestructibleChange.Hit, 1);

            Assert.That(_rig.Facts.Count<DestructibleStageChanged>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Last<DestructibleStageChanged>().Stage, Is.EqualTo(2));
        }

        [Test]
        public void DemolitionWithoutPreviousHits_StillPublishesLastStageThenDestroyed()
        {
            _rig.Destructible(-9, DestructibleChange.Demolished, 0, 3, 0.9f, instigator: 1);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "DestructibleStageChanged", "DestructibleDestroyed" }));
            Assert.That(_rig.Facts.Last<DestructibleStageChanged>().Stage, Is.EqualTo(2));
        }

        [Test]
        public void InvalidStageCount_IsTreatedAsOneStage()
        {
            _rig.Destructible(-9, DestructibleChange.Hit, 5, 0);
            _rig.Destructible(-9, DestructibleChange.Collapsed, 5, -2);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "DestructibleDestroyed" }));
        }

        [Test]
        public void PublishOnEveryHit_PublishesRepeatedHits()
        {
            _model.Dispose();
            _model = new DestructibleMirrorModel(_rig.Bus, new DestructibleMirrorSettings { PublishOnEveryHit = true });

            _rig.Destructible(-9, DestructibleChange.Hit, 1, 4, 0.7f);
            _rig.Destructible(-9, DestructibleChange.Hit, 1, 4, 0.6f);

            Assert.That(_rig.Facts.Count<DestructibleStageChanged>(), Is.EqualTo(2));
            Assert.That(_rig.Facts.Last<DestructibleStageChanged>().Integrity01, Is.EqualTo(0.6f).Within(1e-6f));
        }

        [Test]
        public void HardResync_Forgets_SectorLoadedDoesNot()
        {
            _rig.Destructible(-9, DestructibleChange.Collapsed, 3);
            _rig.Resync(ResyncReason.SectorLoaded);
            _rig.Destructible(-9, DestructibleChange.Collapsed, 3);
            Assert.That(_rig.Facts.Count<DestructibleDestroyed>(), Is.EqualTo(1));

            _rig.Resync(ResyncReason.PhaseJump);
            Assert.That(_model.Count, Is.EqualTo(0));
            _rig.Destructible(-9, DestructibleChange.Hit, 1);

            Assert.That(_rig.Facts.Last<DestructibleStageChanged>().Stage, Is.EqualTo(1));
        }

        [Test]
        public void IdNone_IsIgnored_AndDisposeUnsubscribes()
        {
            _rig.Destructible(0, DestructibleChange.Collapsed, 3);
            _model.Dispose();
            _rig.Destructible(-9, DestructibleChange.Collapsed, 3);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }
    }
}
