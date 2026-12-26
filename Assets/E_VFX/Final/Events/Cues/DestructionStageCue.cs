// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Etapa de destrucción de un objeto (EC-03).</summary>
    public readonly struct DestructionStageCue : ICue
    {
        /// <summary>Objeto al que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Etapa (0 = intacto).</summary>
        public readonly int Stage;

        /// <summary>Cantidad de etapas.</summary>
        public readonly int StageCount;

        /// <summary>Punto del golpe (mundo).</summary>
        public readonly Vector3 WorldPoint;

        /// <summary>Dirección del golpe (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Tipo de daño.</summary>
        public readonly DamageKind Cause;

        public DestructionStageCue(
            EntityId target,
            int stage,
            int stageCount,
            Vector3 worldPoint,
            Vector3 direction,
            DamageKind cause)
        {
            Target = target;
            Stage = stage;
            StageCount = stageCount;
            WorldPoint = worldPoint;
            Direction = direction;
            Cause = cause;
        }
    }
}
