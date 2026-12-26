// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Cambio de un destruible del juego (puente: ObstacleMarker.Golpeado, Derrumbado, Demolicion.Demolido).
    /// DestructibleMirrorModel lo publica como DestructibleStageChanged o DestructibleDestroyed. Comando del contrato
    /// v2-SP: lo publica sólo el puente (SpDestructibleAdapter).
    /// </summary>
    public readonly struct DestructibleObserved : IDomainCommand
    {
        /// <summary>El destruible (identidad negativa, de EntityIdMap).</summary>
        public readonly EntityId Id;

        /// <summary>Golpe, derrumbe o demolición.</summary>
        public readonly DestructibleChange Change;

        /// <summary>Etapa de daño después del cambio (0 = intacto).</summary>
        public readonly int Stage;

        /// <summary>Cantidad de etapas.</summary>
        public readonly int StageCount;

        /// <summary>Integridad restante (0..1).</summary>
        public readonly float Integrity01;

        /// <summary>
        /// Material, clasificado por prefab o marcador (no por material de render: MAT_Trimsheet es compartido).
        /// </summary>
        public readonly SurfaceKind Material;

        /// <summary>Punto del golpe o centro del objeto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección del golpe (mundo, normalizada; cero si no se sabe).</summary>
        public readonly Vector3 Direction;

        /// <summary>Origen del daño.</summary>
        public readonly DamageKind Cause;

        /// <summary>Quién lo causó (el soldado de Demolido; EntityId.None si no se sabe).</summary>
        public readonly EntityId Instigator;

        public DestructibleObserved(
            EntityId id, DestructibleChange change, int stage, int stageCount, float integrity01, SurfaceKind material,
            Vector3 point, Vector3 direction, DamageKind cause, EntityId instigator)
        {
            Id = id;
            Change = change;
            Stage = stage;
            StageCount = stageCount;
            Integrity01 = integrity01;
            Material = material;
            Point = point;
            Direction = direction;
            Cause = cause;
            Instigator = instigator;
        }
    }
}
