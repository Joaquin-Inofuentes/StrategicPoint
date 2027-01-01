using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;

namespace SP.Player
{
    // [T]: mandar el vehiculo al punto de suelo al que mira la camara.
    sealed class MandoVehiculoOrden : MandoVehiculoContexto
    {
        internal MandoVehiculoOrden(IMandoVehiculo mando, EstadoDelVehiculo estado) : base(mando, estado) { }

        // Primer punto de SUELO que toca el rayo de la camara, atravesando el
        // propio vehiculo y a los soldados. La camara de 3ra persona mira por
        // encima del chasis, asi que un raycast comun (AimTargeting) devuelve
        // "Vehiculo" y nunca "Suelo": el conductor no podia dar la orden.
        // Suelo = superficie casi horizontal; una pared o un edificio no vale.
        internal bool TryGroundPointBehindVehicle(Ray ray, out Vector3 punto)
        {
            punto = default;
            var hits = Physics.RaycastAll(ray, Aim != null ? Aim.MaxDistance : 200f, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var h in hits)
            {
                if (h.collider == null) continue;
                if (h.collider.GetComponentInParent<Vehicle>() != null) continue;
                if (h.collider.GetComponentInParent<Soldier>() != null) continue;
                if (h.normal.y < 0.7f) return false; // pared / lateral de un cubo
                punto = h.point;
                return true;
            }
            return false;
        }

        // [T] dentro del vehiculo: manda el vehiculo al punto de suelo al
        // que apunta la camara (la de 3ra persona, o la del cañon/metralleta
        // cuando se esta apuntando). Vale desde cualquier asiento.
        internal void OrdenDeVehiculoConT(Keyboard kb)
        {
            if (!AtajosDeTecladoHeredados || !kb.tKey.wasPressedThisFrame || Vehicle == null || Rig.Cam == null) return;

            // Sin conductor, un aliado que vaya a bordo toma el volante (el
            // jugador en el cañon o la metralleta no puede manejar a la vez).
            if (Vehicle.Driver == null)
            {
                Soldier relevo = null;
                foreach (var ocupante in Vehicle.Occupants)
                {
                    if (ocupante == null || ocupante == Brain.Current) continue;
                    if (ocupante.Health == null || !ocupante.Health.IsAlive || Vehicle.IsMountAnimating(ocupante)) continue;
                    relevo = ocupante;
                    break;
                }
                if (relevo == null || !Vehicle.MoveToSeat(relevo, VehicleSeatRole.Driver))
                {
                    RejectOrder("EL VEHICULO NECESITA UN CONDUCTOR");
                    return;
                }
                if (ModeToast != null) ModeToast.Show($"{relevo.DisplayName.ToUpperInvariant()} TOMA EL VOLANTE", 1.2f);
            }

            if (!TryGroundPointBehindVehicle(Rig.GetForwardRay(), out var destino))
            {
                RejectOrder("APUNTÁ AL SUELO PARA MANDAR EL VEHICULO");
                return;
            }

            if (!TryIssueVehicleMoveOrder(destino)) return;

            // Si el conductor es el propio jugador, el volante pasa al
            // VehicleBrain hasta que toque WASD.
            if (currentSeat == VehicleSeatRole.Driver) autoConduccion = true;
            if (ModeToast != null) ModeToast.Show("VEHICULO EN CAMINO", 1.0f);
        }
    }
}
