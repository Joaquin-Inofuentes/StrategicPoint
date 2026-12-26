// VFXFinal · WP-11 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary><see cref="IEntityLocator"/> con posiciones fijadas a mano.</summary>
    public sealed class FakeEntityLocator : IEntityLocator
    {
        private readonly Dictionary<EntityId, Vector3> _positions = new Dictionary<EntityId, Vector3>();

        public FakeEntityLocator Set(int id, Vector3 position)
        {
            _positions[new EntityId(id)] = position;
            return this;
        }

        public bool TryGetPosition(EntityId id, out Vector3 position)
        {
            return _positions.TryGetValue(id, out position);
        }

        public bool TryGetAimPoint(EntityId id, HitZone zone, out Vector3 point)
        {
            if (_positions.TryGetValue(id, out point))
            {
                point += Vector3.up * (zone == HitZone.Head ? 1.7f : 1.2f);
                return true;
            }

            return false;
        }
    }
}
