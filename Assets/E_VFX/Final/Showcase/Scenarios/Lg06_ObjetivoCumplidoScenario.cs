// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// LG-06 · Objetivo cumplido (loop de 12 s, captura a los 4 s). Hace de sonda del guion: publica
    /// <see cref="ObjectivePhaseObserved"/> y <see cref="SubObjectiveObserved"/> como <c>SpPhaseProbe</c> y
    /// <c>SpObjectiveAdapter</c> en el juego; ObjectiveMirrorModel (WP-11) los convierte en hechos. Línea de tiempo:
    /// <list type="bullet">
    /// <item>0,3 s: arranca la misión 1 con el objetivo 0 (alcanzar el círculo A): aparece la columna en A.</item>
    /// <item>3,0 s: fase 1, objetivo 1 (destruir en B): la columna de A colapsa con destello y onda; aparece la de B
    /// (la captura de 4 s la muestra entera).</item>
    /// <item>7,0 s: cae una torre de vigía en C (sub-objetivo): colapso en C.</item>
    /// <item>9,0 s: fase 2, objetivo 2 (interactuar en A): colapsa B y aparece A.</item>
    /// </list>
    /// Interacción (E o clic, "entrar al círculo"): se cumple el objetivo activo y se activa el siguiente, alternando
    /// entre A y B. Sólo publica comandos de dominio.
    /// </summary>
    public sealed class Lg06_ObjetivoCumplidoScenario : TimelineScenario
    {
        public const string CircleA = "CirculoA";
        public const string CircleB = "CirculoB";
        public const string TowerAnchor = "Torre";
        public const int MissionId = 1;
        public const int TowerSubject = 7;

        /// <summary>Desplazamientos de las anclas respecto del centro de la estación (los usa el builder de assets).</summary>
        public static readonly Vector3 OffsetA = new Vector3(-2.2f, 0f, 2.5f);
        public static readonly Vector3 OffsetB = new Vector3(2.4f, 0f, 3.5f);
        public static readonly Vector3 OffsetTower = new Vector3(0.2f, 0f, 6f);

        private int _phase;
        private int _objective;

        protected override void Build()
        {
            _phase = -1;
            _objective = -1;
            At(0.3f, () => Advance(0, CircleA, ObjectiveKind.Reach));
            At(3.0f, () => Advance(1, CircleB, ObjectiveKind.Destroy));
            At(7.0f, TowerFalls);
            At(9.0f, () => Advance(2, CircleA, ObjectiveKind.Interact));
        }

        protected override void OnInteraction()
        {
            int next = _objective + 1;
            Advance(next, next % 2 == 0 ? CircleA : CircleB, next % 2 == 0 ? ObjectiveKind.Reach : ObjectiveKind.Destroy);
        }

        private void Advance(int objective, string anchor, ObjectiveKind kind)
        {
            int previous = _phase;
            _phase++;
            _objective = objective;
            Vector3 position = Context.Anchors.Position(anchor);
            Context.Domain.Publish(new ObjectivePhaseObserved(MissionTrack.Operation, _phase, previous, MissionId, objective, kind,
                PhaseOutcome.InProgress, LevelTheme.Forest, false, position, true, 0, 0, Context.Clock.Time));
        }

        private void TowerFalls()
        {
            Vector3 position = Context.Anchors.Position(TowerAnchor);
            Context.Domain.Publish(new SubObjectiveObserved(SubObjectiveKind.Tower, SubObjectiveStage.Completed,
                new EntityId(TowerSubject), EntityId.None, _objective, position));
        }
    }
}
