// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Alta de un objeto destruible por etapas (lo escucha DestructibleModel).</summary>
    public readonly struct DestructibleRegistered : IDomainCommand
    {
        /// <summary>Identificador del destruible.</summary>
        public readonly EntityId Id;

        /// <summary>Material: decide multiplicadores de daño y tipo de escombros.</summary>
        public readonly SurfaceKind Material;

        /// <summary>Integridad máxima.</summary>
        public readonly float MaxHealth;

        /// <summary>Cantidad de etapas visuales (el modelo usa 4 por defecto).</summary>
        public readonly int StageCount;

        /// <summary>Posición de mundo.</summary>
        public readonly Vector3 Position;

        public DestructibleRegistered(
            EntityId id,
            SurfaceKind material,
            float maxHealth,
            int stageCount,
            Vector3 position)
        {
            Id = id;
            Material = material;
            MaxHealth = maxHealth;
            StageCount = stageCount;
            Position = position;
        }
    }
}
