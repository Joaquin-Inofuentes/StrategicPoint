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
    // Ejecuta la orden elegida (categoria, opcion) y la confirma.
    sealed class MandoRadialEjecucion : MandoRadialContexto
    {
        readonly MandoRadialTropa tropa;
        readonly MandoRadialApoyo apoyo;
        readonly MandoRadialTanque tanque;
        readonly MandoRadialTorreta torreta;
        internal MandoRadialEjecucion(IMandoRadial mando, EstadoDelRadial estado, MandoRadialTropa tropa, MandoRadialApoyo apoyo, MandoRadialTanque tanque, MandoRadialTorreta torreta) : base(mando, estado) { this.tropa = tropa; this.apoyo = apoyo; this.tanque = tanque; this.torreta = torreta; }

        List<Soldier> DestinatariosDeOrden() => tropa.DestinatariosDeOrden();
        bool EjecutarOrdenDelMenu(int opcion) => tropa.EjecutarOrdenDelMenu(opcion);
        Vector3 PuntoApuntadoParaOrdenes(AimResult r) => tropa.PuntoApuntadoParaOrdenes(r);
        Soldier SoldadoDeEscuadra(int n) => tropa.SoldadoDeEscuadra(n);
        List<Soldier> DestinatariosPorSub(int sub, out string aviso) => tropa.DestinatariosPorSub(sub, out aviso);
        void CycleLivingAlly(int direction) => tropa.CycleLivingAlly(direction);
        bool OrdenDeCuracion(int sub, AimResult aim) => apoyo.OrdenDeCuracion(sub, aim);
        bool OrdenDeDemolicion(int sub, AimResult aim) => apoyo.OrdenDeDemolicion(sub, aim);
        bool OrdenDeTanque(int sub, AimResult aim) => tanque.OrdenDeTanque(sub, aim);
        bool OrdenDeTorreta(int sub, AimResult aim) => torreta.OrdenDeTorreta(sub, aim);

        internal bool EjecutarOrdenRadial(int categoria, int sub = 0)
        {
            var aim = aimCongelado ?? ultimoResultadoDeMira;
            bool ok = EjecutarOrdenRadialInterno(categoria, sub);
            SesionLog.Evento($"RADIAL: {MenuDeOrdenes.NombreCorto(categoria)} / {MenuDeOrdenes.NombreDeOpcion(categoria, sub)} · ok={ok} · apuntando a {aim.Type}{(aim.Soldier != null ? ":" + aim.Soldier.DisplayName : "")}");
            if (ok)
            {
                ConfirmarOrdenRadial(categoria, sub, aim);
                NotificarOrdenRadial(categoria, sub);
            }
            return ok;
        }

        // Toda orden del radial confirma con un "ping" de interfaz, el nombre de la opcion flotando en el
        // mundo y un pulso de color de la categoria en el punto de la accion (lo apuntado, o el soldado).
        void ConfirmarOrdenRadial(int categoria, int sub, AimResult aim)
        {
            if (categoria < 0 || categoria >= ColorDeCategoria.Length) return;
            var color = ColorDeCategoria[categoria];
            var donde = (categoria == 6 || (categoria == 4 && sub == 0)) ? (Brain.Current != null ? Brain.Current.transform.position : transform.position)
                                                                       : PuntoApuntadoParaOrdenes(aim);
            string nombre = MenuDeOrdenes.NombreDeOpcion(categoria, sub);
            Feedback.Accion(SfxKind.RadialConfirm, string.IsNullOrEmpty(nombre) ? null : nombre, donde, color, aviso: false, pulso: true, volumen: 0.45f);
        }

        bool EjecutarOrdenRadialInterno(int categoria, int sub)
        {
            var aim = aimCongelado ?? ultimoResultadoDeMira;
            var yo = Brain != null ? Brain.Current : null;
            string quien;
            switch (categoria)
            {
                case 0: // IR ALLI
                {
                    var dest = DestinatariosPorSub(sub, out quien);
                    if (dest.Count == 0) { RejectOrder(sub <= 0 ? "NADIE A QUIEN ORDENAR" : quien); return false; }
                    var punto = PuntoApuntadoParaOrdenes(aim);
                    var puntos = OrderService.FormationPoints(punto, dest.Count);
                    for (int i = 0; i < dest.Count; i++) OrderService.IssueMoveOrder(dest[i], puntos[i]);
                    Avisar(sub <= 0 ? "TODOS ALLI" : quien + " VA");
                    GameLog.Line($"Radial: {dest.Count} aliados van a {punto}");
                    return true;
                }
                case 1: // CUBRIRSE segun hacia donde miro
                {
                    var dest = DestinatariosPorSub(sub, out quien);
                    if (dest.Count == 0) { RejectOrder(sub <= 0 ? "NADIE A QUIEN ORDENAR" : quien); return false; }
                    var origen = yo != null ? yo.transform.position : transform.position;
                    var dir = DireccionDeMirada(aim);
                    int n = OrdenesDeEscuadra.CubrirSegunMirada(dest, origen, dir, out var primero);
                    if (n == 0 && TryResolverCobertura(aim, out var cobertura, out var dueno))
                    {
                        var lateral = Vector3.Cross(Vector3.up, dir).normalized;
                        for (int i = 0; i < dest.Count; i++)
                            if (OrderService.IssueCoverOrder(dest[i], cobertura + lateral * ((i - (dest.Count - 1) * 0.5f) * 1.6f), dueno)) n++;
                        primero = cobertura;
                    }
                    if (n == 0) { RejectOrder("NO HAY COBERTURA HACIA AHI"); return false; }
                    Avisar(sub <= 0 ? "A CUBIERTO" : quien + " SE CUBRE");
                    GameLog.Line($"Radial: {n} aliados se cubren mirando hacia {dir} (cobertura en {primero})");
                    return true;
                }
                case 2: // ATACAR
                {
                    var dest = DestinatariosPorSub(sub, out quien);
                    // Bug #096: el enemigo recien apuntado vale aunque la mira ya cayo al terreno (no para SUPRIMEN / GRANADA, que van a un punto).
                    if (sub != MenuDeOrdenes.SubSuprimir && sub != MenuDeOrdenes.SubGranada) aim = ConMargenDeQ(aim, true);
                    Soldier objetivo = aim.Type == AimTargetType.Enemy ? aim.Soldier : null;
                    if (objetivo == null && yo != null)
                        objetivo = ActorRegistry.FindNearest(yo.transform.position, s => s.Team == TeamId.Enemy && s.Health != null && s.Health.IsAlive && (s.transform.position - yo.transform.position).sqrMagnitude < 100f * 100f);
                    if (sub == MenuDeOrdenes.SubSuprimir || sub == MenuDeOrdenes.SubGranada)
                    {
                        var todos = DestinatariosPorSub(0, out quien);
                        if (todos.Count == 0) { RejectOrder("NADIE A QUIEN ORDENAR"); return false; }
                        // BUG REAL: antes el enemigo MAS CERCANO (hasta 100 m) ganaba sobre el punto apuntado: mirando al
                        // piso a 14 m, "GRANADA ALLI" y "SUPRIMEN" iban a un enemigo a 80 m ("no alcanza"). Ahora manda lo
                        // apuntado (enemigo o punto del mundo) y el enemigo mas cercano solo se usa si no se apunta a nada.
                        var puntoTactico = aim.Type == AimTargetType.Enemy && objetivo != null ? objetivo.transform.position
                            : aim.Type != AimTargetType.None ? aim.Point
                            : objetivo != null ? objetivo.transform.position
                            : (yo != null ? yo.transform.position + yo.transform.forward * 15f : transform.position);
                        if (sub == MenuDeOrdenes.SubSuprimir)
                        {
                            foreach (var s in todos) if (s.Brain != null) s.Brain.OrdenSuprimir(puntoTactico);
                            AvisarDeCombate("FUEGO DE SUPRESION");
                            GameLog.Line($"Radial: {todos.Count} aliados suprimen {puntoTactico}");
                            return true;
                        }
                        // GRANADA: la lanza el aliado mas cercano al punto que tenga y alcance
                        todos.Sort((a, b) => (a.transform.position - puntoTactico).sqrMagnitude.CompareTo((b.transform.position - puntoTactico).sqrMagnitude));
                        foreach (var s in todos)
                            if (s.Brain != null && s.Brain.OrdenLanzarGranada(puntoTactico)) { AvisarDeCombate(s.DisplayName.ToUpperInvariant() + ": GRANADA!"); return true; }
                        RejectOrder(SP.Presentation.Subtitulos.AvisoDeCombate("NADIE TIENE GRANADAS O NO ALCANZA"));
                        return false;
                    }
                    if (objetivo == null || dest.Count == 0) { RejectOrder(dest.Count == 0 ? (sub <= 0 ? "NADIE A QUIEN ORDENAR" : quien) : "NO HAY A QUIEN ATACAR"); return false; }
                    OrderService.IssueAttackOrderForSelection(dest, objetivo);
                    Avisar((sub <= 0 ? "ATAQUEN A " : quien + " ATACA A ") + objetivo.DisplayName.ToUpperInvariant());
                    return true;
                }
                case 3: // POSICION
                {
                    var dest = DestinatariosDeOrden();
                    switch (sub)
                    {
                        case 0:
                        {
                            int n = OrdenesDeEscuadra.Quietos(dest);
                            if (n == 0) { RejectOrder("NADIE A QUIEN ORDENAR"); return false; }
                            Avisar("TODOS QUIETOS");
                            GameLog.Line($"Radial: {n} aliados quietos");
                            return true;
                        }
                        case 1: return EjecutarOrdenDelMenu(3);
                        case 2: return EjecutarOrdenDelMenu(1);
                        case 3: return EjecutarOrdenDelMenu(2);
                        default:
                            if (dest.Count == 0) { RejectOrder("NADIE A QUIEN ORDENAR"); return false; }
                            OrderService.IssueRetreatOrderForSelection(dest);
                            Avisar("RETIRADA");
                            return true;
                    }
                }
                case 4: // CURAR
                    return OrdenDeCuracion(sub, aim);
                case 5: // TANQUE
                    return OrdenDeTanque(sub, aim);
                case 8: // TORRETA FIJA
                    return OrdenDeTorreta(sub, aim);
                case MenuDeOrdenes.Interactuar:
                {
                    var o = OrdenableEnLaMira(aim);
                    if (o == null) { RejectOrder("APUNTÁ A UN PANEL O A LA COMPUTADORA"); return false; }
                    return EnviarAInteractuar(o, sub);
                }
                case 6: // POSEER
                {
                    if (sub == 4)
                    {
                        if (aim.Type != AimTargetType.Ally || aim.Soldier == null) { RejectOrder("APUNTÁ A UN ALIADO"); return false; }
                        return TryPossess(aim.Soldier);
                    }
                    if (sub >= 3) { CycleLivingAlly(+1); return true; }
                    var s = SoldadoDeEscuadra(sub);
                    if (s == null || s == yo) { RejectOrder(s == yo ? "YA SOS ESE SOLDADO" : "NO HAY SOLDADO " + (sub + 1)); return false; }
                    return TryPossess(s);
                }
                case 7: // DEMOLER
                    return OrdenDeDemolicion(sub, aim);
            }
            return false;
        }

        // Hacia donde "mira" el jugador: la camara en FPS; en RTS, del soldado hacia el punto
        // apuntado con el cursor.
        Vector3 DireccionDeMirada(AimResult aim)
        {
            var yo = Brain != null ? Brain.Current : null;
            Vector3 d = Vector3.zero;
            if (Rig != null && Rig.Mode == ControlMode.Fps && Rig.Cam != null)
                d = Vector3.ProjectOnPlane(Rig.Cam.transform.forward, Vector3.up);
            else if (yo != null && aim.Type != AimTargetType.None)
                d = Vector3.ProjectOnPlane(aim.Point - yo.transform.position, Vector3.up);
            if (d.sqrMagnitude < 0.01f && yo != null) d = yo.transform.forward;
            if (d.sqrMagnitude < 0.01f) d = Vector3.forward;
            return d.normalized;
        }

        void AvisarDeCombate(string texto)
        {
            var visible = SP.Presentation.Subtitulos.AvisoDeCombate(texto);
            if (visible != null) Avisar(visible);
        }
    }
}
