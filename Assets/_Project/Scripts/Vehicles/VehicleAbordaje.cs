using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using static SP.Vehicles.Vehicle;

namespace SP.Vehicles
{
    // Geometria del casco: por donde se sube y donde se baja cada asiento.
    internal sealed class VehicleAbordaje : VehicleContexto
    {
        internal VehicleAbordaje(Vehicle m, VehicleEstado e) : base(m, e) { }

        Collider colliderPrincipal;
        internal Collider ColliderPrincipal()
        {
            if (colliderPrincipal == null)
                foreach (var c in GetComponentsInChildren<Collider>(true))
                    if (!c.isTrigger) { colliderPrincipal = c; break; }
            return colliderPrincipal;
        }

        // El punto del casco mas cercano (sobre la superficie, sin el margen).
        internal Vector3 PuntoDelCasco(Vector3 desde)
        {
            var col = ColliderPrincipal();
            return col != null ? col.PuntoMasCercano(desde) : transform.position;
        }

        internal Vector3 ClosestBoardingPoint(Vector3 desde)
        {
            var col = ColliderPrincipal();
            if (col == null) return transform.position;

            var puntoEnCaja = col.PuntoMasCercano(desde);
            // ClosestPoint devuelve un punto SOBRE la superficie (o adentro
            // si 'desde' ya estaba adentro) -- se empuja hacia afuera en la
            // direccion desde el centro del collider, para que el destino
            // de caminata quede fuera del casco y no justo pegado a él.
            var centro = col.bounds.center;
            var dir = puntoEnCaja - centro;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) dir = -transform.forward;
            dir.Normalize();
            var destino = puntoEnCaja + dir * margenAbordaje;
            destino.y = desde.y;
            return destino;
        }

        // Un costado y una distancia distinta por asiento: conductor a la
        // izquierda, artillero a la derecha, pasajeros atras a cada lado
        // -- para que cuatro ocupantes bajando a la vez no terminen los
        // cuatro en el mismo punto ni adentro del chasis.
        //
        // BUG REAL: los 2.5/2 m de antes eran fijos, tuneados para un
        // vehiculo mas chico que el tanque -- con un chasis real mas ancho
        // que eso, el punto de bajada caia DENTRO del propio collider solido
        // del vehiculo, y todo lo que viene despues (muestreo de NavMesh,
        // apoyo al piso) arranca de un punto ya invalido. Igual que
        // ClosestBoardingPoint (para SUBIR), la mitad real del casco +
        // el mismo margen de abordaje garantiza que el punto de BAJADA
        // tambien quede afuera del casco, sea cual sea su tamaño.
        internal Vector3 DismountOffsetFor(VehicleSeatRole role)
        {
            float mitadAncho = 2.5f, mitadLargo = 2f;
            var col = ColliderPrincipal();
            if (col != null)
            {
                var ext = col.bounds.extents;
                mitadAncho = ext.x + margenAbordaje;
                mitadLargo = ext.z + margenAbordaje;
            }
            switch (role)
            {
                case VehicleSeatRole.Driver: return -transform.right * mitadAncho;
                case VehicleSeatRole.Gunner: return transform.right * mitadAncho;
                case VehicleSeatRole.Passenger1: return -transform.right * mitadAncho - transform.forward * mitadLargo;
                case VehicleSeatRole.Passenger2: return transform.right * mitadAncho - transform.forward * mitadLargo;
                default: return transform.right * mitadAncho;
            }
        }
    }
}
