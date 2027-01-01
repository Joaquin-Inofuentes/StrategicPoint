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
    // Destinatarios de una orden, formaciones, siganme, el punto "alli" y el ciclo de aliados.
    sealed class MandoRadialTropa : MandoRadialContexto
    {
        internal MandoRadialTropa(IMandoRadial mando, EstadoDelRadial estado) : base(mando, estado) { }

        internal static bool EstaCercaParaSeguirme(Soldier s, Soldier yo)
        {
            if (s == null || yo == null) return false;
            var d = s.transform.position - yo.transform.position; d.y = 0f;
            return d.sqrMagnitude <= RadioDeSeguirme * RadioDeSeguirme;
        }

        internal int SeguirTodosSiOSi()
        {
            var yo = Brain != null ? Brain.Current : null;
            if (yo == null || Squad == null) return 0;
            var todos = new List<Soldier>();
            foreach (var s in Squad)
                if (s != null && s != yo && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy
                    && !(s.Brain != null && s.Brain.MontadoEnVehiculo) && EstaCercaParaSeguirme(s, yo)) todos.Add(s);
            if (todos.Count == 0) return 0;
            OrderService.IssueFollowOrderForSelection(todos, yo, SeguirForzadoSegundos);
            Avisar("SIGANME");
            return todos.Count;
        }

        // A quien le hablan las ordenes del menu: a la seleccion de RTS si
        // hay alguien seleccionado, y si no a la escuadra viva entera. En
        // FPS la seleccion suele estar vacia y una orden que no le llega a
        // nadie se lee como que el menu no funciona.
        internal List<Soldier> DestinatariosDeOrden()
        {
            var lista = new List<Soldier>();
            if (Selection != null && Selection.Selected.Count > 0)
            {
                foreach (var s in Selection.Selected)
                    if (s != null && s.Health != null && s.Health.IsAlive) lista.Add(s);
                if (lista.Count > 0) return lista;
            }
            if (Squad != null)
                foreach (var s in Squad)
                    if (s != null && s.Health != null && s.Health.IsAlive
                        && !OrderService.LoManejaElJugador(s) && s != Brain.Current) lista.Add(s);
            return lista;
        }

        // opcion es 1..5, en el mismo orden que MenuDeOrdenes.Opciones.
        // Publico para que la suite pueda ejercerlo sin teclado.
        internal bool EjecutarOrdenDelMenu(int opcion)
        {
            var destinatarios = DestinatariosDeOrden();
            Vector3 centro = Brain != null && Brain.Current != null
                ? Brain.Current.transform.position : transform.position;
            Vector3 frente = Rig != null && Rig.Cam != null
                ? Vector3.ProjectOnPlane(Rig.Cam.transform.forward, Vector3.up).normalized
                : Vector3.forward;
            if (frente.sqrMagnitude < 0.01f) frente = Vector3.forward;

            switch (opcion)
            {
                case 1:
                    if (destinatarios.Count == 0) break;
                    OrderService.IssueFormationOrderForSelection(destinatarios, centro + frente * 4f, frente, FormationKind.Linea);
                    Avisar("FORMACION EN LINEA");
                    return true;
                case 2:
                    if (destinatarios.Count == 0) break;
                    OrderService.IssueFormationOrderForSelection(destinatarios, centro + frente * 4f, frente, FormationKind.Cuna);
                    Avisar("FORMACION EN CUÑA");
                    return true;
                case 3:
                    if (destinatarios.Count == 0 || Brain == null || Brain.Current == null) break;
                    destinatarios = destinatarios.FindAll(d => EstaCercaParaSeguirme(d, Brain.Current));
                    if (destinatarios.Count == 0) { RejectOrder("NADIE CERCA PARA SEGUIRTE"); return false; }
                    OrderService.IssueFollowOrderForSelection(destinatarios, Brain.Current, SeguirForzadoSegundos);
                    Avisar("SIGANME");
                    return true;
                case 4:
                    if (destinatarios.Count == 0) break;
                    foreach (var s in destinatarios) s.Brain?.CancelOrder();
                    OrderMarkerFx.ClearQueuedMarkers();
                    Avisar("ALTO");
                    return true;
                case 5:
                    var herido = Brain != null ? Brain.Current : null;
                    if (herido == null) break;
                    if (PedidoDeCuracion.Solicitar(herido)) { Avisar("ENFERMERO EN CAMINO"); return true; }
                    Avisar(herido.Health != null && herido.Health.Current >= herido.Health.MaxHealth
                        ? "NO HACE FALTA" : "NO HAY QUIEN ATIENDA");
                    return false;
            }
            OrderService.PlayRejectSound();
            Avisar("NADIE A QUIEN ORDENAR");
            return false;
        }

        // Punto del mundo "alli": lo apuntado con la mira (piso, obstaculo, enemigo, aliado
        // o vehiculo) o, si no se apunta a nada, 14 m al frente del soldado.
        internal Vector3 PuntoApuntadoParaOrdenes(AimResult r)
        {
            if (r.Type == AimTargetType.Ground || r.Type == AimTargetType.Obstacle || r.Type == AimTargetType.Interactuar) return r.Point;
            if ((r.Type == AimTargetType.Enemy || r.Type == AimTargetType.Ally) && r.Soldier != null) return r.Soldier.transform.position;
            if (r.Type == AimTargetType.Vehicle && r.Vehicle != null) return r.Vehicle.transform.position;
            var yo = Brain != null && Brain.Current != null ? Brain.Current.transform.position : transform.position;
            var frente = Rig != null && Rig.Cam != null ? Vector3.ProjectOnPlane(Rig.Cam.transform.forward, Vector3.up).normalized : Vector3.forward;
            return yo + frente * 14f;
        }

        internal Soldier SoldadoDeEscuadra(int n) => Squad != null && n >= 0 && n < Squad.Count ? Squad[n] : null;

        // sub 0 = todos los aliados libres; 1..3 = solo ese soldado de la escuadra.
        internal List<Soldier> DestinatariosPorSub(int sub, out string aviso)
        {
            aviso = "TODOS";
            if (sub <= 0) return DestinatariosDeOrden();
            var lista = new List<Soldier>();
            var s = SoldadoDeEscuadra(sub - 1);
            var yo = Brain != null ? Brain.Current : null;
            if (s == null || s.Health == null || !s.Health.IsAlive) { aviso = "EL " + sub + " NO ESTA DISPONIBLE"; return lista; }
            if (s == yo) { aviso = "VOS SOS EL " + sub; return lista; }
            lista.Add(s);
            aviso = "SOLO " + s.DisplayName.ToUpperInvariant();
            return lista;
        }

        internal void CycleLivingAlly(int direction)
        {
            if (Squad == null || Squad.Count == 0) return;
            if (direction == 0) direction = 1;
            int start = Squad.IndexOf(Brain.Current);
            for (int step = 1; step <= Squad.Count; step++)
            {
                var candidate = Squad[((start + step * direction) % Squad.Count + Squad.Count) % Squad.Count];
                if (candidate == null || candidate == Brain.Current) continue;
                // Ya no se salta a los montados en el vehiculo: TryPossess
                // ahora sabe tomar ese asiento en vez de rechazar.
                if (!candidate.Health.IsAlive) continue;
                TryPossess(candidate);
                return;
            }
            RejectOrder("NO QUEDAN ALIADOS VIVOS");
        }
    }
}
