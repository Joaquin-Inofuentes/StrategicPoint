// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>PhaseTracker: saltos, retrocesos, victoria, derrota, reinicio y resincronización.</summary>
    [Category("Bridge")]
    public sealed class PhaseTrackerTests
    {
        // SP.Operacion.FaseOperacion
        private const int Infiltrar = 0;
        private const int Puestos = 1;
        private const int CentroDeDatos = 2;
        private const int Huir = 3;
        private const int Resistir = 4;
        private const int Extraer = 5;
        private const int Victoria = 6;
        private const int Derrota = 7;

        private static PhaseTracker Operation() => new PhaseTracker(PhaseMap.Operation());

        private static PhaseTransition Step(PhaseTracker tracker, int phase)
        {
            Assert.That(tracker.Observe(phase, out PhaseTransition t), Is.True, "esperaba publicar la fase " + phase);
            return t;
        }

        private static void Quiet(PhaseTracker tracker, int phase)
        {
            Assert.That(tracker.Observe(phase, out _), Is.False, "no esperaba publicar la fase " + phase);
        }

        [Test]
        public void FirstPhase_IsPublished_WithForestSegmentAndFirstObjective()
        {
            var tracker = Operation();
            Assert.That(tracker.HasPhase, Is.False);
            Assert.That(tracker.CurrentPhase, Is.EqualTo(-1));

            PhaseTransition t = Step(tracker, Infiltrar);
            Assert.That(t.Track, Is.EqualTo(MissionTrack.Operation));
            Assert.That(t.PreviousPhase, Is.EqualTo(-1));
            Assert.That(t.IsFirst, Is.True);
            Assert.That(t.IsJumpBack, Is.False);
            Assert.That(t.SegmentChanged, Is.True);
            Assert.That(t.Segment, Is.EqualTo(LevelTheme.Forest));
            Assert.That(t.MissionId, Is.EqualTo(MissionIds.OperationForest));
            Assert.That(t.ObjectiveIndex, Is.EqualTo(0));
            Assert.That(t.Kind, Is.EqualTo(ObjectiveKind.Eliminate));
            Assert.That(t.Outcome, Is.EqualTo(PhaseOutcome.InProgress));
        }

        [Test]
        public void SamePhase_EveryFrame_PublishesNothing()
        {
            var tracker = Operation();
            Step(tracker, Puestos);
            for (int frame = 0; frame < 100; frame++)
            {
                Quiet(tracker, Puestos);
            }
        }

        [Test]
        public void ForwardOneByOne_HasNoSkipsNorJumpBack()
        {
            var tracker = Operation();
            Step(tracker, Infiltrar);
            PhaseTransition t = Step(tracker, Puestos);
            Assert.That(t.PreviousPhase, Is.EqualTo(Infiltrar));
            Assert.That(t.IsJumpBack, Is.False);
            Assert.That(t.SkippedPhases, Is.EqualTo(0));
            Assert.That(t.SegmentChanged, Is.False);
            Assert.That(t.Kind, Is.EqualTo(ObjectiveKind.Destroy));
        }

        [Test]
        public void ForwardJump_CountsSkippedPhases_AndChangesSegment()
        {
            // OperacionDirector.SaltarA(Huir) desde el arranque.
            var tracker = Operation();
            Step(tracker, Infiltrar);
            PhaseTransition t = Step(tracker, Huir);
            Assert.That(t.IsJumpBack, Is.False);
            Assert.That(t.SkippedPhases, Is.EqualTo(2));
            Assert.That(t.Segment, Is.EqualTo(LevelTheme.Road));
            Assert.That(t.SegmentChanged, Is.True);
            Assert.That(t.MissionId, Is.EqualTo(MissionIds.OperationRoad));
            Assert.That(t.ObjectiveIndex, Is.EqualTo(3));
        }

        [Test]
        public void Backward_IsJumpBack_AndRestoresTheOlderSegment()
        {
            // Partida guardada en Puestos cargada desde la Ciudad.
            var tracker = Operation();
            Step(tracker, Resistir);
            PhaseTransition t = Step(tracker, Puestos);
            Assert.That(t.IsJumpBack, Is.True);
            Assert.That(t.SkippedPhases, Is.EqualTo(0));
            Assert.That(t.Segment, Is.EqualTo(LevelTheme.Forest));
            Assert.That(t.SegmentChanged, Is.True);
            Assert.That(t.MissionId, Is.EqualTo(MissionIds.OperationForest));
        }

        [Test]
        public void Victory_KeepsTheCitySegment_AndHasNoObjective()
        {
            var tracker = Operation();
            Step(tracker, Resistir);
            Step(tracker, Extraer);
            PhaseTransition t = Step(tracker, Victoria);
            Assert.That(t.Outcome, Is.EqualTo(PhaseOutcome.Victory));
            Assert.That(t.Segment, Is.EqualTo(LevelTheme.City));
            Assert.That(t.SegmentChanged, Is.False);
            Assert.That(t.MissionId, Is.EqualTo(MissionIds.OperationCity));
            Assert.That(t.ObjectiveIndex, Is.EqualTo(-1));
            Assert.That(t.IsJumpBack, Is.False);
            Quiet(tracker, Victoria);
        }

        [Test]
        public void DefeatOnTheRoad_KeepsTheRoadSegment()
        {
            var tracker = Operation();
            Step(tracker, Huir);
            PhaseTransition t = Step(tracker, Derrota);
            Assert.That(t.Outcome, Is.EqualTo(PhaseOutcome.Defeat));
            Assert.That(t.Segment, Is.EqualTo(LevelTheme.Road));
            Assert.That(t.MissionId, Is.EqualTo(MissionIds.OperationRoad));
            Assert.That(t.IsJumpBack, Is.False);
        }

        [Test]
        public void FromAnEndingBackToPlay_IsJumpBack()
        {
            var tracker = Operation();
            Step(tracker, Huir);
            Step(tracker, Derrota);
            PhaseTransition retry = Step(tracker, Huir);   // reintentar desde el último guardado
            Assert.That(retry.IsJumpBack, Is.True);
            Assert.That(retry.Outcome, Is.EqualTo(PhaseOutcome.InProgress));

            Step(tracker, Resistir);
            Step(tracker, Extraer);
            Step(tracker, Victoria);
            PhaseTransition restart = Step(tracker, Infiltrar);
            Assert.That(restart.IsJumpBack, Is.True);
            Assert.That(restart.Segment, Is.EqualTo(LevelTheme.Forest));
        }

        [Test]
        public void FirstPhaseIsAnEnding_UsesTheMapSegment()
        {
            var tracker = Operation();
            PhaseTransition t = Step(tracker, Victoria);
            Assert.That(t.IsFirst, Is.True);
            Assert.That(t.Segment, Is.EqualTo(LevelTheme.City));
            Assert.That(t.Outcome, Is.EqualTo(PhaseOutcome.Victory));
        }

        [Test]
        public void Resync_RepublishesTheSamePhase_AsJumpBack_Once()
        {
            var tracker = Operation();
            Step(tracker, CentroDeDatos);
            tracker.RequestResync();
            Assert.That(tracker.ResyncPending, Is.True);
            PhaseTransition t = Step(tracker, CentroDeDatos);
            Assert.That(t.IsJumpBack, Is.True);
            Assert.That(t.PreviousPhase, Is.EqualTo(CentroDeDatos));
            Assert.That(tracker.ResyncPending, Is.False);
            Quiet(tracker, CentroDeDatos);
        }

        [Test]
        public void Resync_BeforeTheFirstPhase_MarksItAsJumpBack()
        {
            // Partida restaurada al cargar la escena: la primera fase vista no se festeja.
            var tracker = Operation();
            tracker.RequestResync();
            PhaseTransition t = Step(tracker, Resistir);
            Assert.That(t.IsFirst, Is.True);
            Assert.That(t.IsJumpBack, Is.True);
        }

        [Test]
        public void NoDirector_PublishesNothing_AndKeepsTheState()
        {
            var tracker = Operation();
            Step(tracker, Puestos);
            Quiet(tracker, -1);
            Assert.That(tracker.CurrentPhase, Is.EqualTo(Puestos));
            Quiet(tracker, Puestos);
        }

        [Test]
        public void Reset_MakesTheNextPhaseTheFirst()
        {
            var tracker = Operation();
            Step(tracker, Resistir);
            tracker.RequestResync();
            tracker.Reset();
            Assert.That(tracker.HasPhase, Is.False);
            Assert.That(tracker.ResyncPending, Is.False);
            Assert.That(tracker.CurrentSegment, Is.EqualTo(LevelTheme.Forest));
            PhaseTransition t = Step(tracker, Resistir);
            Assert.That(t.IsFirst, Is.True);
            Assert.That(t.IsJumpBack, Is.False);
            Assert.That(t.PreviousPhase, Is.EqualTo(-1));
        }

        [Test]
        public void UnknownOperationPhase_IsInProgress_WithoutObjective()
        {
            var tracker = Operation();
            Step(tracker, Puestos);
            PhaseTransition t = Step(tracker, 9);
            Assert.That(t.Outcome, Is.EqualTo(PhaseOutcome.InProgress));
            Assert.That(t.ObjectiveIndex, Is.EqualTo(-1));
            Assert.That(t.SkippedPhases, Is.EqualTo(7));
        }

        [Test]
        public void Village_FaseDeMision_EndsWithVictoryAt4()
        {
            var tracker = new PhaseTracker(PhaseMap.Village());
            PhaseTransition start = Step(tracker, 0);
            Assert.That(start.Track, Is.EqualTo(MissionTrack.Village));
            Assert.That(start.Segment, Is.EqualTo(LevelTheme.City));
            Assert.That(start.MissionId, Is.EqualTo(MissionIds.Village));
            Assert.That(Step(tracker, 2).Kind, Is.EqualTo(ObjectiveKind.Interact));
            PhaseTransition win = Step(tracker, 4);
            Assert.That(win.Outcome, Is.EqualTo(PhaseOutcome.Victory));
            Assert.That(Step(tracker, 5).Outcome, Is.EqualTo(PhaseOutcome.Defeat));
        }

        [Test]
        public void Tutorial_EachStepIsAnObjective()
        {
            var tracker = new PhaseTracker(PhaseMap.Tutorial());
            Step(tracker, 0);
            PhaseTransition t = Step(tracker, 3);
            Assert.That(t.ObjectiveIndex, Is.EqualTo(3));
            Assert.That(t.Kind, Is.EqualTo(ObjectiveKind.Interact));
            Assert.That(t.MissionId, Is.EqualTo(MissionIds.Tutorial));
            Assert.That(t.Segment, Is.EqualTo(LevelTheme.Forest));
            Assert.That(t.SkippedPhases, Is.EqualTo(2));
            Assert.That(Step(tracker, 1).IsJumpBack, Is.True);
        }

        [Test]
        public void ToCommand_CopiesEveryFieldInOrder()
        {
            var tracker = Operation();
            Step(tracker, Infiltrar);
            PhaseTransition t = Step(tracker, Huir);
            ObjectivePhaseObserved cmd = t.ToCommand(new Vector3(1f, 2f, 3f), true, 12, 4, 321.5f);
            Assert.That(cmd.Track, Is.EqualTo(MissionTrack.Operation));
            Assert.That(cmd.Phase, Is.EqualTo(Huir));
            Assert.That(cmd.PreviousPhase, Is.EqualTo(Infiltrar));
            Assert.That(cmd.MissionId, Is.EqualTo(MissionIds.OperationRoad));
            Assert.That(cmd.ObjectiveIndex, Is.EqualTo(3));
            Assert.That(cmd.Kind, Is.EqualTo(ObjectiveKind.Survive));
            Assert.That(cmd.Outcome, Is.EqualTo(PhaseOutcome.InProgress));
            Assert.That(cmd.Segment, Is.EqualTo(LevelTheme.Road));
            Assert.That(cmd.IsJumpBack, Is.False);
            Assert.That(cmd.Position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
            Assert.That(cmd.HasPosition, Is.True);
            Assert.That(cmd.Kills, Is.EqualTo(12));
            Assert.That(cmd.Headshots, Is.EqualTo(4));
            Assert.That(cmd.MissionSeconds, Is.EqualTo(321.5f));
        }

        [Test]
        public void Maps_RejectNegativePhases_AndCoverEveryRawValue()
        {
            Assert.That(PhaseMap.Operation().Count, Is.EqualTo(8));
            Assert.That(PhaseMap.Village().Count, Is.EqualTo(6));
            Assert.That(PhaseMap.Tutorial().Count, Is.EqualTo(0));
            Assert.That(PhaseMap.For(MissionTrack.Village).Track, Is.EqualTo(MissionTrack.Village));
            Assert.That(PhaseMap.For(MissionTrack.Tutorial).Track, Is.EqualTo(MissionTrack.Tutorial));
            Assert.That(PhaseMap.For(MissionTrack.Operation).Track, Is.EqualTo(MissionTrack.Operation));
            var info = new PhaseInfo(-1, 0, 0, ObjectiveKind.Reach, PhaseOutcome.InProgress, LevelTheme.City, 1);
            Assert.That(() => PhaseMap.Operation().Add(info), Throws.TypeOf<System.ArgumentOutOfRangeException>());
        }
    }
}
