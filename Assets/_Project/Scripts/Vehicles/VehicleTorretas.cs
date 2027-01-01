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
    // Las dos torretas: resolverlas y quitar canon o metralleta.
    internal sealed class VehicleTorretas : VehicleContexto
    {
        internal VehicleTorretas(Vehicle m, VehicleEstado e) : base(m, e) { }

        internal void ResolverTorretas()
        {
            if (torretasResueltas) return;
            torretasResueltas = true;
            var c = transform.Find("TurretMount/TurretPivot");
            torretaCanon = c != null ? c.GetComponent<TurretWeapon>() : null;
            var m = transform.Find("MetralletaMount/MetralletaPivot");
            torretaMetralleta = m != null ? m.GetComponent<TurretWeapon>() : null;
            // Mismo motivo que torretaCanon/torretaMetralleta: LateUpdate lo
            // consultaba con dos Transform.Find POR FRAME mientras alguien
            // esta parado en la torreta (ver mas abajo). Se resuelve aca, una
            // sola vez, junto con las torretas.
            var sp = c != null ? c.Find("MetralletaStandPoint") : null;
            metralletaStandPoint = sp != null ? sp : transform.Find("MetralletaStandPoint");
        }

        // Vehiculo ligero de Dominio: saca el montaje entero del canon (TurretMount), no solo lo apaga.
        internal void QuitarCanon()
        {
            ResolverTorretas();
            if (torretaCanon == null) return;
            DestroyImmediate(torretaCanon.transform.parent.gameObject);   // ya en este cuadro: nadie debe llegar a verlo
            torretaCanon = null;
            torretasResueltas = false;   // el punto de pie de la metralleta podia colgar del canon
        }

        internal void QuitarMetralleta(bool quitar)
        {
            SinMetralleta = quitar;
            var mount = transform.Find("MetralletaMount");
            if (mount != null) mount.gameObject.SetActive(!quitar);
            if (quitar) { torretasResueltas = true; torretaMetralleta = null; }
            else torretasResueltas = false;
        }
    }
}
