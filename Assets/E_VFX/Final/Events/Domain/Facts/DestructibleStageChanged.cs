// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Cambio de etapa de un destruible. La etapa nunca retrocede.</summary>
    public readonly struct DestructibleStageChanged : IDomainEvent
    {
        /// <summary>Destruible.</summary>
        public readonly EntityId Id;

        /// <summary>Etapa nueva (0 = intacto).</summary>
        public readonly int Stage;

        /// <summary>Cantidad de etapas.</summary>
        public readonly int StageCount;

        /// <summary>Integridad normalizada (0..1).</summary>
        public readonly float Integrity01;

        /// <summary>Material.</summary>
        public readonly SurfaceKind Material;

        /// <summary>Punto del golpe que causó el cambio (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección de ese golpe (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Tipo de ese daño.</summary>
        public readonly DamageKind Cause;

        public DestructibleStageChanged(
            EntityId id,
            int stage,
            int stageCount,
            float integrity01,
            SurfaceKind material,
            Vector3 point,
            Vector3 direction,
            DamageKind cause)
        {
            Id = id;
            Stage = stage;
            StageCount = stageCount;
            Integrity01 = integrity01;
            Material = material;
            Point = point;
            Direction = direction;
            Cause = cause;
        }
    }
}
