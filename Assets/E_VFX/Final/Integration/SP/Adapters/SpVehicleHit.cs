// VFXFinal · WP-13 · contrato v2-SP
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>Vehículo, dirección y daño de una bala contra un vehículo, en espera del <c>LateUpdate</c>.</summary>
    public readonly struct SpVehicleHit
    {
        public readonly EntityId Vehicle;
        public readonly Vector3 Direction;
        public readonly float Damage;

        public SpVehicleHit(EntityId vehicle, Vector3 direction, float damage)
        {
            Vehicle = vehicle;
            Direction = direction;
            Damage = damage;
        }
    }
}
