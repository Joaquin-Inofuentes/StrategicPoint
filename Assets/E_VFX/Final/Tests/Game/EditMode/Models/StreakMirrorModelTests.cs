// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>StreakMirrorModel: racha, furia, cortes, multibajas, duplicados, cambio de soldado y reinicio.</summary>
    [Category("GameModels")]
    public sealed class StreakMirrorModelTests
    {
        private ModelRig _rig;
        private StreakMirrorModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new StreakMirrorModel(_rig.Bus, _rig.Clock, StreakMirrorSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        [Test]
        public void HappyPath_LevelsRise_FuryStartsAndEnds_ThenTheStreakIsCut()
        {
            _rig.Streak(1, 0);
            _rig.Streak(1, 1);
            _rig.Streak(1, 2);
            _rig.Streak(1, 3, fury: true, furySeconds: 8f);
            _rig.Streak(1, 3, fury: false);
            _rig.Streak(1, 0);

            var levels = _rig.Facts.Of<StreakChanged>().ConvertAll(s => s.Level);
            Assert.That(levels, Is.EqualTo(new[] { 1, 2, 3, 3 }));
            Assert.That(_rig.Facts.Of<StreakChanged>()[2].FuryActive, Is.True);
            Assert.That(_rig.Facts.Of<StreakChanged>()[2].SecondsLeft, Is.EqualTo(8f));
            Assert.That(_rig.Facts.Of<StreakChanged>()[3].FuryActive, Is.False);
            Assert.That(_rig.Facts.Last<StreakEnded>().Level, Is.EqualTo(3));
            Assert.That(_rig.Facts.Names[_rig.Facts.Names.Count - 1], Is.EqualTo("StreakEnded"));
            Assert.That(_model.Best, Is.EqualTo(3));
            Assert.That(_rig.Facts.Last<StreakChanged>().Best, Is.EqualTo(3));
        }

        [Test]
        public void RepeatedSamples_OrOnlyFurySecondsChanging_DoNotPublish()
        {
            _rig.Streak(1, 2, fury: true, furySeconds: 8f);
            _rig.Streak(1, 2, fury: true, furySeconds: 7.9f);
            _rig.Streak(1, 2, fury: true, furySeconds: 7.8f);

            Assert.That(_rig.Facts.Count<StreakChanged>(), Is.EqualTo(1));
        }

        [Test]
        public void CutAndNewKillBetweenTwoSamples_PublishesEndedThenChanged()
        {
            _rig.Streak(1, 5);
            _rig.Facts.Clear();

            _rig.Streak(1, 1);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "StreakEnded", "StreakChanged" }));
            Assert.That(_rig.Facts.Last<StreakEnded>().Level, Is.EqualTo(5));
            Assert.That(_rig.Facts.Last<StreakChanged>().Level, Is.EqualTo(1));
            Assert.That(_rig.Facts.Last<StreakChanged>().Best, Is.EqualTo(5));
        }

        [Test]
        public void ChangingSoldier_WithAStreak_EndsTheOldOne()
        {
            _rig.Streak(1, 4);
            _rig.Facts.Clear();

            _rig.Streak(2, 0);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "StreakEnded" }));
            Assert.That(_rig.Facts.Last<StreakEnded>().Player, Is.EqualTo(new EntityId(1)));
        }

        [Test]
        public void NegativeLevel_AndNaNFurySeconds_AreSanitized()
        {
            _rig.Streak(1, -3);
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _rig.Streak(1, 2, fury: true, furySeconds: float.NaN);

            Assert.That(_rig.Facts.Last<StreakChanged>().SecondsLeft, Is.EqualTo(0f));
        }

        [Test]
        public void MultiKill_IsPublished_DuplicatesInTheWindowAreNot_AndTwoThenThreeAreBoth()
        {
            _rig.MultiKillSeen(1, 2);
            _rig.MultiKillSeen(1, 2);   // la sonda lo leyó dos veces
            _rig.Advance(0.1f);
            _rig.MultiKillSeen(1, 3);
            _rig.MultiKillSeen(1, 1);   // menos de dos: no es multibaja

            var counts = _rig.Facts.Of<MultiKill>().ConvertAll(m => m.Count);
            Assert.That(counts, Is.EqualTo(new[] { 2, 3 }));
        }

        [Test]
        public void TheSameCountLater_IsANewMultiKill()
        {
            _rig.MultiKillSeen(1, 2);
            _rig.Advance(1f);
            _rig.MultiKillSeen(1, 2);

            Assert.That(_rig.Facts.Count<MultiKill>(), Is.EqualTo(2));
        }

        [Test]
        public void HardResync_ReturnsToZeroSilently_AndTheNextSampleShowsTheRealState()
        {
            _rig.Streak(1, 4);
            _rig.MultiKillSeen(1, 2);
            _rig.Facts.Clear();

            _rig.Resync(ResyncReason.SaveRestored);
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0), "sin festejar ni cortar");
            Assert.That(_model.Level, Is.EqualTo(0));

            _rig.Streak(1, 2);
            _rig.MultiKillSeen(1, 2);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "StreakChanged", "MultiKill" }));
            Assert.That(_rig.Facts.Last<StreakChanged>().Best, Is.EqualTo(4), "la mejor racha sobrevive por defecto");
        }

        [Test]
        public void ResetBestOnResync_ClearsTheBest()
        {
            _model.Dispose();
            StreakMirrorSettings settings = StreakMirrorSettings.CreateDefault();
            settings.ResetBestOnResync = true;
            _model = new StreakMirrorModel(_rig.Bus, _rig.Clock, settings);

            _rig.Streak(1, 4);
            _rig.Resync(ResyncReason.PhaseJump);

            Assert.That(_model.Best, Is.EqualTo(0));
        }

        [Test]
        public void SectorLoaded_KeepsTheStreak()
        {
            _rig.Streak(1, 4);
            _rig.Resync(ResyncReason.SectorLoaded);
            _rig.Facts.Clear();
            _rig.Streak(1, 4);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
            Assert.That(_model.Level, Is.EqualTo(4));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Streak(1, 4);
            _rig.MultiKillSeen(1, 2);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }
    }
}
