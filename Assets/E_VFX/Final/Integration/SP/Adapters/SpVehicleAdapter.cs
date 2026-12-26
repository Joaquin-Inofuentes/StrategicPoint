// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Golpes a vehículos (<c>VehicleDamagedEvent</c>, <c>Core/Events.cs:149</c>). Una bala que pega en un vehículo
    /// publica primero este evento (<c>Vehicles/Vehicle.cs:128</c>; con modo dios <c>:85</c>; la destrucción de guion
    /// lo publica sin origen en <c>:153</c>), con <c>Origen</c> = 5 m antes del impacto sobre la trayectoria
    /// (<c>Combat/Projectile.cs:574</c>), y enseguida <c>EnvironmentHitEvent(Vehicle)</c> (<c>:576</c>). El
    /// <c>BulletHit</c> con superficie <c>Metal</c> lo publica <see cref="SpBallisticsAdapter"/> (por el correlador de
    /// WP-12) y le pide acá el vehículo, la dirección y el daño del mismo golpe: así no sale dos veces. El daño por
    /// explosión a un vehículo no es una bala y no publica nada acá.
    /// </summary>
    public sealed class SpVehicleAdapter : IDisposable
    {
        private readonly SpEntityIds _ids;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private int _frame = -1;
        private EntityId _vehicle;
        private Vector3 _origin;
        private bool _hasOrigin;
        private int _amount;

        public SpVehicleAdapter(SpEntityIds ids)
        {
            _ids = ids ?? throw new ArgumentNullException(nameof(ids));
            _subs.Add(EventBus.Instance.Subscribe<VehicleDamagedEvent>(OnVehicleDamaged));
        }

        /// <summary>
        /// El golpe a vehículo recibido en este mismo cuadro (y lo consume): vehículo, dirección de la bala hacia
        /// <paramref name="impact"/> (cero si el juego no dio origen) y daño.
        /// </summary>
        public bool TryTakeThisFrame(Vector3 impact, out EntityId vehicle, out Vector3 direction, out float damage)
        {
            bool fresh = _frame == Time.frameCount;
            _frame = -1;
            vehicle = fresh ? _vehicle : EntityId.None;
            damage = fresh ? _amount : 0f;
            Vector3 path = impact - _origin;
            direction = fresh && _hasOrigin && path.sqrMagnitude > 1e-6f ? path.normalized : Vector3.zero;
            return fresh;
        }

        public void Dispose()
        {
            _subs.Dispose();
        }

        private void OnVehicleDamaged(VehicleDamagedEvent evt)
        {
            if (evt.Vehicle == null)
            {
                return;
            }

            _frame = Time.frameCount;
            _vehicle = _ids.For(evt.Vehicle);
            _amount = evt.Amount;
            _origin = evt.Origen;
            _hasOrigin = evt.TieneOrigen;
        }
    }
}
