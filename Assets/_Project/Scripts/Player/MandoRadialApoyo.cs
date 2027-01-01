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
    // Curar, revivir y demoler.
    sealed class MandoRadialApoyo : MandoRadialContexto
    {
        readonly MandoRadialTropa tropa;
        internal MandoRadialApoyo(IMandoRadial mando, EstadoDelRadial estado, MandoRadialTropa tropa) : base(mando, estado) { this.tropa = tropa; }

        List<Soldier> DestinatariosDeOrden() => tropa.DestinatariosDeOrden();

        internal bool OrdenDeCuracion(int sub, AimResult aim)
        {
            var yo = Brain != null ? Brain.Current : null;
            if (yo == null) return false;
            switch (sub)
            {
                case 0: // CURARME
                    if (yo.Role == RoleType.Medic)
                    {
                        if (PedidoDeCuracion.Botiquin(yo)) { Avisar("BOTIQUIN: TE CURAS"); return true; }
                        RejectOrder(yo.Health.Current >= yo.Health.MaxHealth ? "NO HACE FALTA" : "BOTIQUIN EN ESPERA");
                        return false;
                    }
                    if (PedidoDeCuracion.Solicitar(yo)) { Avisar("MEDICO EN CAMINO"); return true; }
                    RejectOrder(yo.Health.Current >= yo.Health.MaxHealth ? "NO HACE FALTA" : "NO HAY QUIEN ATIENDA");
                    return false;
                case 3: // REVIVIR al aliado caido que apunto
                {
                    if (aim.Type != AimTargetType.Caido || aim.Soldier == null) { RejectOrder("APUNTÁ A UN ALIADO CAIDO"); return false; }
                    bool okR = yo.Role == RoleType.Medic
                        ? PedidoDeCuracion.SolicitarReanimar(aim.Soldier, yo)
                        : PedidoDeCuracion.SolicitarReanimar(aim.Soldier);
                    if (!okR) { RejectOrder("NO HAY MEDICO VIVO PARA REANIMAR"); return false; }
                    Avisar(yo.Role == RoleType.Medic ? $"QUEDATE JUNTO A {aim.Soldier.DisplayName.ToUpperInvariant()} 4 s" : $"MEDICO VA A REANIMAR A {aim.Soldier.DisplayName.ToUpperInvariant()}");
                    return true;
                }
                case 1: // CURAR ALIADO (el mas herido)
                case 2: // CURAR AL APUNTADO
                {
                    Soldier herido = null;
                    if (sub == 2 && aim.Type == AimTargetType.Ally) herido = aim.Soldier;
                    if (herido == null)
                    {
                        float peor = 0.999f;
                        foreach (var a in ActorRegistry.All)
                        {
                            if (a == null || a == yo || a.Team != TeamId.Player || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy) continue;
                            if (a.Role == RoleType.Civilian) continue;
                            float f = (float)a.Health.Current / Mathf.Max(1, a.Health.MaxHealth);
                            if (f < peor) { peor = f; herido = a; }
                        }
                    }
                    if (herido == null) { RejectOrder("NADIE HERIDO"); return false; }
                    bool ok = yo.Role == RoleType.Medic
                        ? PedidoDeCuracion.Solicitar(herido, yo)
                        : PedidoDeCuracion.Solicitar(herido);
                    if (!ok) { RejectOrder(herido.Health.Current >= herido.Health.MaxHealth ? "NO HACE FALTA" : "NO HAY QUIEN ATIENDA"); return false; }
                    Avisar(yo.Role == RoleType.Medic ? $"ACERCATE A {herido.DisplayName.ToUpperInvariant()} PARA CURARLO" : $"MEDICO VA CON {herido.DisplayName.ToUpperInvariant()}");
                    return true;
                }
            }
            return false;
        }

        internal bool OrdenDeDemolicion(int sub, AimResult aim)
        {
            var yo = Brain != null ? Brain.Current : null;
            if (sub == 2)
            {
                bool hubo = DemoledorAsalto.CancelarTodos();
                Avisar(hubo ? "DEMOLICION CANCELADA" : "NADA QUE CANCELAR");
                return hubo;
            }

            var marcador = Demolicion.MarcadorApuntado(aim.HitTransform, aim.Point);
            if (marcador == null) { RejectOrder("APUNTÁ A UN MURO O COBERTURA"); return false; }
            string motivo;
            if (!Demolicion.EsDemolible(marcador, out motivo)) { RejectOrder(motivo); return false; }

            if (sub == 1) // YO DEMUELO
            {
                if (!SP.Interaction.RolRequerido.Cumple(yo, RoleType.Assault)) { RejectOrder("SOLO EL ASALTO DEMUELE"); return false; }
                if (!yo.TryGetComponent<DemoledorAsalto>(out var d)) d = yo.gameObject.AddComponent<DemoledorAsalto>();
                if (!d.IniciarComoJugador(marcador, out motivo)) { RejectOrder(motivo); return false; }
                Avisar("QUEDATE QUIETO Y AGACHADO");
                return true;
            }

            // ASALTO DEMUELE: el soldado de asalto libre va, se agacha 4 s y lo vuela.
            Soldier asalto = null;
            foreach (var s in DestinatariosDeOrden())
                if (SP.Interaction.RolRequerido.Cumple(s, RoleType.Assault)) { asalto = s; break; }
            if (asalto == null) { RejectOrder(yo != null && yo.Role == RoleType.Assault ? "VOS SOS EL ASALTO: USÁ YO DEMUELO" : "NO HAY UN ASALTO LIBRE"); return false; }
            if (!asalto.TryGetComponent<DemoledorAsalto>(out var dem)) dem = asalto.gameObject.AddComponent<DemoledorAsalto>();
            if (!dem.IniciarComoAliado(marcador, out motivo)) { RejectOrder(motivo); return false; }
            Avisar(asalto.DisplayName.ToUpperInvariant() + " VA A DEMOLER");
            return true;
        }
    }
}
