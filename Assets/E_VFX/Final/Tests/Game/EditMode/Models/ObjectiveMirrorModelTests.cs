// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>
    /// ObjectiveMirrorModel con el guion de la Operación (Bosque: misión 1, Ruta: 2, Ciudad: 3): camino feliz, fases
    /// repetidas, salto hacia adelante y hacia atrás, derrota y reintento, reinicio, tutorial y sub-objetivos.
    /// </summary>
    [Category("GameModels")]
    public sealed class ObjectiveMirrorModelTests
    {
        private ModelRig _rig;
        private ObjectiveMirrorModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new ObjectiveMirrorModel(_rig.Bus, _rig.Clock, ObjectiveMirrorSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        // ---------------------------------------------------------------- camino feliz

        [Test]
        public void HappyPath_TheWholeOperation()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "MissionStarted", "ObjectiveActivated" }));
            Assert.That(_rig.Facts.Last<MissionStarted>().Segment, Is.EqualTo(LevelTheme.Forest));

            _rig.Phase(2, 1, 1, 1, LevelTheme.Forest, kills: 3, headshots: 1, seconds: 100f);
            _rig.Phase(3, 2, 2, 0, LevelTheme.Road, kills: 5, headshots: 2, seconds: 150f);
            _rig.Phase(5, 3, 3, 0, LevelTheme.City, kills: 9, headshots: 2, seconds: 300f);
            _rig.Phase(7, 5, 3, -1, LevelTheme.City, PhaseOutcome.Victory, kills: 10, headshots: 3, seconds: 400f);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[]
            {
                "MissionStarted", "ObjectiveActivated",
                "ObjectiveCompleted", "ObjectiveActivated",
                "ObjectiveCompleted", "MissionCompleted", "MissionStarted", "ObjectiveActivated",
                "ObjectiveCompleted", "MissionCompleted", "MissionStarted", "ObjectiveActivated",
                "ObjectiveCompleted", "MissionCompleted", "GameWon",
            }));

            var missions = _rig.Facts.Of<MissionCompleted>();
            Assert.That(missions[0].MissionId, Is.EqualTo(1));
            Assert.That(missions[0].Kills, Is.EqualTo(5));
            Assert.That(missions[0].Headshots, Is.EqualTo(2));
            Assert.That(missions[0].Seconds, Is.EqualTo(150f));
            Assert.That(missions[1].Kills, Is.EqualTo(4), "contador acumulado: la diferencia desde el arranque");
            Assert.That(missions[1].Seconds, Is.EqualTo(150f));
            Assert.That(missions[2].MissionId, Is.EqualTo(3));
            Assert.That(missions[2].Kills, Is.EqualTo(1));

            GameWon won = _rig.Facts.Last<GameWon>();
            Assert.That(won.Seconds, Is.EqualTo(400f));
            Assert.That(won.HasPosition, Is.True);
            Assert.That(won.Position, Is.EqualTo(new Vector3(7f, 0f, 7f)));
            Assert.That(_model.GameWonPublished, Is.True);
            Assert.That(_model.HasOpenMission, Is.False);
        }

        [Test]
        public void ObjectiveCompleted_CarriesThePositionAndKindOfTheActivation()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest, kind: ObjectiveKind.Interact);
            _rig.Phase(2, 1, 1, 1, LevelTheme.Forest);

            ObjectiveCompleted done = _rig.Facts.Last<ObjectiveCompleted>();
            Assert.That(done.Index, Is.EqualTo(0));
            Assert.That(done.Kind, Is.EqualTo(ObjectiveKind.Interact));
            Assert.That(done.Position, Is.EqualTo(new Vector3(1f, 0f, 1f)));
            Assert.That(done.HasPosition, Is.True);
        }

        [Test]
        public void PerMissionCounters_ThatResetToZero_AreCountedToo()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Phase(2, 1, 1, 1, LevelTheme.Forest, kills: 4, headshots: 2, seconds: 80f);
            _rig.Phase(3, 2, 2, 0, LevelTheme.Road, kills: 0, headshots: 0, seconds: 0f);   // el juego reinició

            MissionCompleted first = _rig.Facts.Last<MissionCompleted>();
            Assert.That(first.Kills, Is.EqualTo(4));
            Assert.That(first.Headshots, Is.EqualTo(2));
            Assert.That(first.Seconds, Is.EqualTo(80f));
        }

        [Test]
        public void MissionSeconds_FallBackToTheClock_WhenTheGameGivesNone()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Run(12f, 0.5f);
            _rig.Phase(3, 1, 2, 0, LevelTheme.Road);

            Assert.That(_rig.Facts.Last<MissionCompleted>().Seconds, Is.EqualTo(12f).Within(1e-3f));
        }

        [Test]
        public void BestStreakAndScore_ComeFromTheirFacts_PerMission()
        {
            _rig.Publish(new ScoreChanged(new EntityId(1), 500, 500));
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Publish(new StreakChanged(new EntityId(1), 3, 3, false, 0f));
            _rig.Publish(new StreakChanged(new EntityId(1), 6, 6, true, 5f));
            _rig.Publish(new StreakChanged(new EntityId(1), 1, 6, false, 0f));
            _rig.Publish(new ScoreChanged(new EntityId(1), 1200, 700));
            _rig.Phase(3, 1, 2, 0, LevelTheme.Road);
            _rig.Publish(new StreakChanged(new EntityId(1), 2, 6, false, 0f));
            _rig.Phase(7, 3, 2, -1, LevelTheme.Road, PhaseOutcome.Victory);

            var missions = _rig.Facts.Of<MissionCompleted>();
            Assert.That(missions[0].BestStreak, Is.EqualTo(6));
            Assert.That(missions[0].Score, Is.EqualTo(700));
            Assert.That(missions[1].BestStreak, Is.EqualTo(2), "la mejor racha es por misión");
            Assert.That(missions[1].Score, Is.EqualTo(0));
            Assert.That(_rig.Facts.Last<GameWon>().TotalScore, Is.EqualTo(1200));
        }

        // ---------------------------------------------------------------- duplicados

        [Test]
        public void TheSamePhaseTwice_PublishesNothing()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Phase(2, 1, 1, 1, LevelTheme.Forest);
            _rig.Phase(2, 1, 1, 1, LevelTheme.Forest);

            Assert.That(_rig.Facts.Count<MissionStarted>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<ObjectiveActivated>(), Is.EqualTo(2));
            Assert.That(_rig.Facts.Count<ObjectiveCompleted>(), Is.EqualTo(1));
        }

        [Test]
        public void VictoryTwice_PublishesGameWonOnce()
        {
            _rig.Phase(1, -1, 3, 0, LevelTheme.City);
            _rig.Phase(7, 1, 3, -1, LevelTheme.City, PhaseOutcome.Victory);
            _rig.Phase(8, 7, 3, -1, LevelTheme.City, PhaseOutcome.Victory);   // otra fase cruda, misma victoria

            Assert.That(_rig.Facts.Count<GameWon>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<MissionCompleted>(), Is.EqualTo(1));
        }

        [Test]
        public void PhaseChangeInsideTheSameObjective_PublishesNothing()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Facts.Clear();
            _rig.Phase(2, 1, 1, 0, LevelTheme.Forest);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- saltos

        [Test]
        public void ForwardSkip_CompletesTheOldMission_AndStartsTheNewOne()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Facts.Clear();
            _rig.Phase(5, 1, 3, 0, LevelTheme.City);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[]
            {
                "ObjectiveCompleted", "MissionCompleted", "MissionStarted", "ObjectiveActivated",
            }));
            Assert.That(_rig.Facts.Last<MissionStarted>().MissionId, Is.EqualTo(3));
        }

        [Test]
        public void JumpBack_IsAdoptedWithoutCelebrating_AndProgressResumesAfterwards()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Phase(3, 1, 2, 0, LevelTheme.Road);
            _rig.Facts.Clear();

            _rig.Phase(2, 3, 1, 1, LevelTheme.Forest, jumpBack: true);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "ObjectiveActivated" }), "sólo la baliza del objetivo actual");
            Assert.That(_model.MissionId, Is.EqualTo(1));
            Assert.That(_model.ObjectiveIndex, Is.EqualTo(1));

            _rig.Facts.Clear();
            _rig.Phase(3, 2, 2, 0, LevelTheme.Road);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[]
            {
                "ObjectiveCompleted", "MissionCompleted", "MissionStarted", "ObjectiveActivated",
            }));
        }

        [Test]
        public void JumpBackFromVictory_AllowsANewVictory()
        {
            _rig.Phase(5, -1, 3, 0, LevelTheme.City);
            _rig.Phase(7, 5, 3, -1, LevelTheme.City, PhaseOutcome.Victory);
            _rig.Phase(5, 7, 3, 0, LevelTheme.City, jumpBack: true);
            _rig.Phase(7, 5, 3, -1, LevelTheme.City, PhaseOutcome.Victory);

            Assert.That(_rig.Facts.Count<GameWon>(), Is.EqualTo(2));
        }

        // ---------------------------------------------------------------- semántica del puente (PED-W12-02)

        [Test]
        public void SceneStart_MarkedAsJumpBack_AtTheFirstObjective_IsAnnounced()
        {
            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest, jumpBack: true, kind: ObjectiveKind.Eliminate);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "MissionStarted", "ObjectiveActivated" }));
        }

        [Test]
        public void SceneStart_AtALaterObjective_IsAdoptedSilently()
        {
            _rig.Phase(3, -1, 2, 3, LevelTheme.Road, jumpBack: true, kind: ObjectiveKind.Survive);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "ObjectiveActivated" }));
        }

        [Test]
        public void SceneStart_WithSkipSceneStartAnnouncement_IsAdoptedSilently()
        {
            _model.Dispose();
            ObjectiveMirrorSettings settings = ObjectiveMirrorSettings.CreateDefault();
            settings.SkipSceneStartAnnouncement = true;
            _model = new ObjectiveMirrorModel(_rig.Bus, _rig.Clock, settings);

            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest, jumpBack: true);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "ObjectiveActivated" }));
        }

        [Test]
        public void BridgeOperationScript_ObjectivesZeroToFive_ThenVictoryWithTheCurrentMission()
        {
            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest, jumpBack: true);
            _rig.Phase(1, 0, 1, 1, LevelTheme.Forest);
            _rig.Phase(2, 1, 1, 2, LevelTheme.Forest);
            _rig.Phase(3, 2, 2, 3, LevelTheme.Road);
            _rig.Phase(4, 3, 3, 4, LevelTheme.City);
            _rig.Phase(5, 4, 3, 5, LevelTheme.City);
            _rig.Phase(6, 5, 3, -1, LevelTheme.City, PhaseOutcome.Victory);

            Assert.That(_rig.Facts.Count<ObjectiveActivated>(), Is.EqualTo(6));
            Assert.That(_rig.Facts.Count<ObjectiveCompleted>(), Is.EqualTo(6));
            var ended = _rig.Facts.Of<MissionCompleted>().ConvertAll(m => m.MissionId);
            Assert.That(ended, Is.EqualTo(new[] { 1, 2, 3 }), "LG-08 al terminar Bosque, Ruta y Extraer");
            Assert.That(_rig.Facts.Count<GameWon>(), Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- derrota

        [Test]
        public void Defeat_PublishesMissionFailedOnce_AndTheRetryIsAdoptedSilently()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Phase(9, 1, 1, -1, LevelTheme.Forest, PhaseOutcome.Defeat);
            _rig.Phase(10, 9, 1, -1, LevelTheme.Forest, PhaseOutcome.Defeat);

            Assert.That(_rig.Facts.Count<MissionFailed>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Last<MissionFailed>().Reason, Is.EqualTo(MissionFailReason.PlayerDead));
            Assert.That(_rig.Facts.Count<ObjectiveCompleted>(), Is.EqualTo(0), "perder no cumple el objetivo");

            _rig.Facts.Clear();
            _rig.Phase(1, 10, 1, 0, LevelTheme.Forest);   // reintento sin marca de salto

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "ObjectiveActivated" }));
            Assert.That(_model.HasOpenMission, Is.True);
        }

        // ---------------------------------------------------------------- reinicio

        [Test]
        public void HardResync_AdoptsTheNextPhaseSilently_WithinTheWindow()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Facts.Clear();
            _rig.Advance(0.5f);

            _rig.Phase(5, 1, 3, 0, LevelTheme.City);   // partida de más adelante

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "ObjectiveActivated" }));
            Assert.That(_model.MissionId, Is.EqualTo(3));

            _rig.Facts.Clear();
            _rig.Phase(6, 5, 3, 1, LevelTheme.City);   // de acá en adelante, normal
            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "ObjectiveCompleted", "ObjectiveActivated" }));
        }

        [Test]
        public void HardResync_WindowExpires()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Resync(ResyncReason.PhaseJump);
            _rig.Run(3f, 0.5f);
            _rig.Facts.Clear();

            _rig.Phase(3, 1, 2, 0, LevelTheme.Road);

            Assert.That(_rig.Facts.Count<MissionCompleted>(), Is.EqualTo(1));
        }

        [Test]
        public void SectorLoaded_DoesNotSwallowTheEndOfTheSegment()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.Resync(ResyncReason.SectorLoaded);   // el sector de la Ruta carga antes de que llegue la fase
            _rig.Phase(3, 1, 2, 0, LevelTheme.Road);

            Assert.That(_rig.Facts.Count<MissionCompleted>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<MissionStarted>(), Is.EqualTo(2));
        }

        // ---------------------------------------------------------------- tutorial

        [Test]
        public void Tutorial_IsIgnoredByDefault_AndTranslatedWhenIncluded()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest, track: MissionTrack.Tutorial);
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _model.Dispose();
            ObjectiveMirrorSettings settings = ObjectiveMirrorSettings.CreateDefault();
            settings.IncludeTutorial = true;
            _model = new ObjectiveMirrorModel(_rig.Bus, _rig.Clock, settings);
            _rig.Phase(2, 1, 1, 1, LevelTheme.Forest, track: MissionTrack.Tutorial);

            Assert.That(_rig.Facts.Count<MissionStarted>(), Is.EqualTo(1));
        }

        [Test]
        public void Village_Victory_AlsoPublishesGameWon()
        {
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest, track: MissionTrack.Village);
            _rig.Phase(4, 1, 1, -1, LevelTheme.Forest, PhaseOutcome.Victory, track: MissionTrack.Village);

            Assert.That(_rig.Facts.Count<GameWon>(), Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- sub-objetivos

        [Test]
        public void SubObjectives_ArePublishedOncePerSubject_AndStartedIsIgnored()
        {
            _rig.SubObjective(SubObjectiveKind.Charge, -4, SubObjectiveStage.Started);
            _rig.SubObjective(SubObjectiveKind.Generator, -1, instigator: 1, objective: 0);
            _rig.SubObjective(SubObjectiveKind.Generator, -1, instigator: 1, objective: 0);
            _rig.SubObjective(SubObjectiveKind.Tower, -2);
            _rig.SubObjective(SubObjectiveKind.Tower, -3);
            _rig.SubObjective(SubObjectiveKind.Tower, -2);

            var kinds = _rig.Facts.Of<SubObjectiveCompleted>().ConvertAll(s => s.Kind);
            Assert.That(kinds, Is.EqualTo(new[] { SubObjectiveKind.Generator, SubObjectiveKind.Tower, SubObjectiveKind.Tower }));
            SubObjectiveCompleted generator = _rig.Facts.Of<SubObjectiveCompleted>()[0];
            Assert.That(generator.Subject, Is.EqualTo(new EntityId(-1)));
            Assert.That(generator.Instigator, Is.EqualTo(new EntityId(1)));
        }

        [Test]
        public void Revive_IsRepeatable_OutsideTheDuplicateWindow()
        {
            _rig.SubObjective(SubObjectiveKind.Revive, 7);
            _rig.SubObjective(SubObjectiveKind.Revive, 7);
            _rig.Advance(2f);
            _rig.SubObjective(SubObjectiveKind.Revive, 7);

            Assert.That(_rig.Facts.Count<SubObjectiveCompleted>(), Is.EqualTo(2));
        }

        [Test]
        public void HardResync_ClearsTheSubObjectiveMemory()
        {
            _rig.SubObjective(SubObjectiveKind.Tower, -2);
            _rig.Resync(ResyncReason.SaveRestored);
            _rig.SubObjective(SubObjectiveKind.Tower, -2);

            Assert.That(_rig.Facts.Count<SubObjectiveCompleted>(), Is.EqualTo(2));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Phase(1, -1, 1, 0, LevelTheme.Forest);
            _rig.SubObjective(SubObjectiveKind.Tower, -2);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }
    }
}
