// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Game;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>ScoreModel: puntos de bajas y objetivos, total y reinicio.</summary>
    [Category("GameModels")]
    public sealed class ScoreModelTests
    {
        private ModelRig _rig;
        private ScoreModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new ScoreModel(_rig.Bus, ScoreSettings.CreateDefault());
            _rig.Player(1);
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        private void Kill(HitZone zone, int points)
        {
            _rig.Publish(new KillConfirmed(new EntityId(1), new EntityId(50), EntityKind.Enemy, zone, DamageKind.Bullet,
                Vector3.zero, points, 10f));
        }

        [Test]
        public void KillsAndObjectives_AddUp()
        {
            Kill(HitZone.Body, 0);
            Kill(HitZone.Head, 0);
            Kill(HitZone.Body, 175);
            _rig.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Destroy, Vector3.zero, true));

            var deltas = _rig.Facts.Of<ScoreChanged>().ConvertAll(s => s.Delta);
            Assert.That(deltas, Is.EqualTo(new[] { 100, 150, 175, 250 }));
            Assert.That(_rig.Facts.Last<ScoreChanged>().Total, Is.EqualTo(675));
            Assert.That(_rig.Facts.Last<ScoreChanged>().Player, Is.EqualTo(new EntityId(1)));
            Assert.That(_model.Total, Is.EqualTo(675));
        }

        [Test]
        public void ResyncKeepsTheScore_UnlessResetOnResync()
        {
            Kill(HitZone.Body, 0);
            _rig.Resync(ResyncReason.SaveRestored);
            Assert.That(_model.Total, Is.EqualTo(100));

            _model.Dispose();
            ScoreSettings settings = ScoreSettings.CreateDefault();
            settings.ResetOnResync = true;
            _model = new ScoreModel(_rig.Bus, settings);
            Kill(HitZone.Body, 0);
            _rig.Resync(ResyncReason.SectorLoaded);
            Assert.That(_model.Total, Is.EqualTo(100), "la carga de un sector no reinicia");
            _rig.Resync(ResyncReason.PhaseJump);
            Assert.That(_model.Total, Is.EqualTo(0));
        }

        [Test]
        public void Settings_ZeroFallsBackToDefaults()
        {
            ScoreSettings resolved = new ScoreSettings().Resolved();

            Assert.That(resolved.KillPoints, Is.EqualTo(ScoreSettings.DefaultKillPoints));
            Assert.That(resolved.HeadshotBonus, Is.EqualTo(ScoreSettings.DefaultHeadshotBonus));
            Assert.That(resolved.ObjectivePoints, Is.EqualTo(ScoreSettings.DefaultObjectivePoints));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            Kill(HitZone.Body, 0);

            Assert.That(_rig.Facts.Count<ScoreChanged>(), Is.EqualTo(0));
        }
    }
}
