// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Un sub-objetivo del juego empezó o se cumplió. Muchos vienen de eventos de instancia (OperacionTerminal,
    /// CargaExplosiva, HelicopteroEnemigo, TanqueJefe): el adaptador se suscribe al objeto y se desuscribe al
    /// soltarlo. Lo lee ObjectiveMirrorModel. Comando del contrato v2-SP: lo publica sólo el puente
    /// (SpObjectiveAdapter).
    /// </summary>
    public readonly struct SubObjectiveObserved : IDomainCommand
    {
        /// <summary>Qué sub-objetivo.</summary>
        public readonly SubObjectiveKind Kind;

        /// <summary>Empezó o se cumplió.</summary>
        public readonly SubObjectiveStage Stage;

        /// <summary>El objeto del sub-objetivo (torre, terminal, carga, el soldado reanimado...).</summary>
        public readonly EntityId Subject;

        /// <summary>Quién lo hizo (EntityId.None si el juego no lo dice).</summary>
        public readonly EntityId Instigator;

        /// <summary>Objetivo al que pertenece (-1 si no se sabe).</summary>
        public readonly int ObjectiveIndex;

        /// <summary>Dónde (mundo).</summary>
        public readonly Vector3 Position;

        public SubObjectiveObserved(
            SubObjectiveKind kind, SubObjectiveStage stage, EntityId subject, EntityId instigator, int objectiveIndex,
            Vector3 position)
        {
            Kind = kind;
            Stage = stage;
            Subject = subject;
            Instigator = instigator;
            ObjectiveIndex = objectiveIndex;
            Position = position;
        }
    }
}
