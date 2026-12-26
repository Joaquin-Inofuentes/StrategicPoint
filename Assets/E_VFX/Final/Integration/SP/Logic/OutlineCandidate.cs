// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Logic
{
    /// <summary>Algo que podría llevar contorno en esta muestra: identidad, categoría y dónde está.</summary>
    public readonly struct OutlineCandidate
    {
        public readonly EntityId Id;
        public readonly OutlineCategory Category;
        public readonly Vector3 Position;

        public OutlineCandidate(EntityId id, OutlineCategory category, Vector3 position)
        {
            Id = id;
            Category = category;
            Position = position;
        }
    }
}
