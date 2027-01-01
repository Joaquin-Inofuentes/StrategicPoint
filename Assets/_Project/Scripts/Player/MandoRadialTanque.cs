using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // Ordenes del tanque.
    sealed class MandoRadialTanque : MandoRadialContexto
    {
        readonly MandoRadialTropa tropa;
        internal MandoRadialTanque(IMandoRadial mando, EstadoDelRadial estado, MandoRadialTropa tropa) : base(mando, estado) { this.tropa = tropa; }

        List<Soldier> DestinatariosDeOrden() => tropa.DestinatariosDeOrden();
        Vector3 PuntoApuntadoParaOrdenes(AimResult r) => tropa.PuntoApuntadoParaOrdenes(r);

        internal bool OrdenDeTanque(int sub, AimResult aim)
        {
            var yo = Brain != null ? Brain.Current : null;
            var v = FindTheVehicle();
            switch (sub)
            {
                case 0: // SUBIR TODOS
                {
                    if (v == null || v.IsDestroyed || !v.HasAnyRoom) { RejectOrder("NO HAY LUGAR EN EL TANQUE"); return false; }
                    var suben = DestinatariosDeOrden().FindAll(s => v.RoleOf(s) == null);
                    var civil = SP.Mision.MisionDirector.Activo ? SP.Mision.MisionDirector.Instancia.Civil : null;
                    if (civil != null && SP.Mision.MisionDirector.Instancia.CivilRescatado && civil.Health.IsAlive && civil.gameObject.activeInHierarchy && v.RoleOf(civil) == null) suben.Add(civil);
                    if (suben.Count == 0) { RejectOrder("NADIE PARA SUBIR"); return false; }
                    OrderService.IssueMountOrderForSelection(suben, v);
                    Avisar("TODOS AL TANQUE");
                    return true;
                }
                case 1: // BAJAR TODOS
                {
                    if (v == null || v.OccupantCount == 0) { RejectOrder("NADIE EN EL TANQUE"); return false; }
                    foreach (var o in new List<Soldier>(v.Occupants))
                        if (o != yo && !SP.Red.CampanaEnRed.EsDeOtroJugador(o)) v.Dismount(o);
                    Avisar("TODOS ABAJO");
                    GameLog.Line("Radial: bajar todos del tanque");
                    return true;
                }
                case 2: // TANQUE ALLI
                {
                    if (v == null) { RejectOrder("NO HAY TANQUE"); return false; }
                    Vector3 punto;
                    // Dentro del tanque la mira de a pie no se actualiza (quedaria el propio tanque como "alli"):
                    // igual que [T], se toma el suelo que toca el rayo de la camara del asiento.
                    if (currentSeat.HasValue && Rig != null && Rig.Cam != null)
                    {
                        if (!TryGroundPointBehindVehicle(Rig.GetForwardRay(), out punto)) { RejectOrder("APUNTÁ AL SUELO PARA MANDAR EL VEHICULO"); return false; }
                    }
                    else punto = PuntoApuntadoParaOrdenes(aim);
                    // Igual que [T]: si nadie maneja (el jugador esta en el canon), un aliado a bordo toma el volante.
                    if (v.Driver == null)
                    {
                        foreach (var ocupante in v.Occupants)
                        {
                            if (ocupante == null || ocupante == yo || ocupante.Health == null || !ocupante.Health.IsAlive || v.IsMountAnimating(ocupante)) continue;
                            if (v.MoveToSeat(ocupante, VehicleSeatRole.Driver)) break;
                        }
                    }
                    if (v.Driver == null) { RejectOrder("EL TANQUE NECESITA UN CONDUCTOR"); return false; }
                    if (!TryIssueVehicleMoveOrder(punto, v)) { RejectOrder("EL TANQUE YA VA / ESTA AHI"); return false; }
                    if (currentSeat == VehicleSeatRole.Driver) autoConduccion = true;
                    Avisar("TANQUE EN CAMINO");
                    return true;
                }
                case 3: // SUBIRME YO
                {
                    if (currentSeat.HasValue) { RejectOrder("YA ESTAS EN EL TANQUE"); return false; }
                    if (v == null || v.IsDestroyed || yo == null) { RejectOrder("NO HAY TANQUE"); return false; }
                    if (Vector3.Distance(yo.transform.position, v.transform.position) > interactRadius * 2f) { RejectOrder("ACERCATE AL TANQUE"); return false; }
                    EnterVehicle(v);
                    return currentSeat.HasValue;
                }
                default: // BAJARME YO
                    if (!currentSeat.HasValue) { RejectOrder("NO ESTAS EN EL TANQUE"); return false; }
                    ExitVehicle();
                    return true;
            }
        }
    }
}
