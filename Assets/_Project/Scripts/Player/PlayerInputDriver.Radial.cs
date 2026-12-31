using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;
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
    // PlayerInputDriver (parte): menu radial de [Q] y ejecucion de las ordenes de escuadra.
    public partial class PlayerInputDriver
    {
        // -----------------------------------------------------------
        // Menu de ordenes: [Q] sostenido
        // -----------------------------------------------------------

        // Umbral que separa los dos gestos de la MISMA tecla.
        // BUG REAL reportado jugando: con 0,5 s el radial tardaba medio
        // segundo entero en aparecer despues de mantener [Q] -- un click
        // real (tocar y soltar) dura bien por debajo de eso, asi que medio
        // segundo es mucho mas de lo que hace falta para distinguir un
        // toque de un mantenido. Bajado al minimo que sigue siendo mayor
        // que un click deliberado (tipicamente 80-120 ms): el radial ahora
        // se siente practicamente instantaneo al mantener, sin que un
        // click rapido lo dispare por error.
        public const float SostenerParaMenu = 0.15f;

        // Pedido explicito: "si aprieto 2 veces seguidas rapido (en menos de 1 segundo) vienen a seguirme si o si".
        // Una pulsacion de [Q] que dura menos que esto y NO elige nada en el radial (se suelta con el cursor en el
        // centro) cuenta como UN toque; dos toques a menos de VentanaDobleToque (ver AccionRapidaDeQ) son "SIGANME" para TODA
        // la escuadra, sin importar la mira, la seleccion ni lo que esten haciendo. Un toque solo no hace nada.
        public const float ToqueMaximoParaSeguir = 1f;
        // "Siganme": durante estos segundos los aliados ignoran el combate y vienen a vos si o si (ver AiBrain.IssueFollowOrder).
        public const float SeguirForzadoSegundos = 2f;
        float radialAbiertoDesde;

        // Un unico lugar que decide, cada frame, cual de los dos gestos de
        // [Q] esta ocurriendo. Estan juntos a proposito: separarlos en dos
        // ifs sueltos es como se cuelan los casos en que los dos disparan
        // en el mismo frame.
        void ActualizarMenuDeOrdenes()
        {
            ResolverGestoDeQ(
                KeyBindings.WasTapped(KeyBindings.CiclarPosesion, SostenerParaMenu),
                KeyBindings.IsHeld(KeyBindings.CiclarPosesion, SostenerParaMenu),
                KeyBindings.IsPressed(KeyBindings.CiclarPosesion));
        }

        // Fase 4 (F): [Q] mantenida apuntando a una unidad propia es para esa unidad (seguirme / actuar sola), no abre el menu.
        // Lo pone quien manda la tropa; devuelve false si no le corresponde.
        public static System.Func<Soldier, bool> ManteniendoQSobre;
        bool qUsada;
        public Soldier AliadoApuntado()
        {
            var yo = Brain != null ? Brain.Current : null;
            var s = ultimoResultadoDeMira.Soldier;
            return yo != null && s != null && s != yo && s.Team == yo.Team && s.Health != null && s.Health.IsAlive ? s : null;
        }

        // La decision, separada de la lectura del teclado. Los dos gestos de
        // [Q] se deciden mirando los mismos tres booleanos, asi que se
        // pueden ejercer sin un teclado: la suite corre sin ninguno
        // (Keyboard.current es null) y con la lectura pegada aca adentro la
        // rama del toque corto no tenia forma de probarse.
        public void ResolverGestoDeQ(bool toque, bool sostenido, bool sigueApretada)
        {
            if (Rig != null && Rig.Mode == ControlMode.Rts)
            {
                if (OrdenesMenu != null && OrdenesMenu.Abierto)
                {
                    OrdenesMenu.Cerrar();
                    aimCongelado = null;
                }
                return;
            }

            if (qUsada) { if (!sigueApretada) qUsada = false; return; }
            if (sostenido && ManteniendoQSobre != null && (OrdenesMenu == null || !OrdenesMenu.Abierto))
            {
                var apuntado = AliadoApuntado();
                if (apuntado != null && ManteniendoQSobre(apuntado)) { qUsada = true; return; }
            }

            if (OrdenesMenu == null)
            {
                // Antes: si no habia interactuable, el toque de Q ciclaba de aliado como
                // fallback. Se saco a pedido: Q-toque solo debe interactuar con la mira,
                // nunca poseer a otro. CycleLivingAlly sigue viva via el radial (POSEER,
                // categoria 6, sub >= 3), asi que no queda huerfana.
                if (toque) AccionRapidaDeQ();
                return;
            }

            if (sostenido && !OrdenesMenu.Abierto) AbrirRadial();

            if (OrdenesMenu.Abierto)
            {
                int elegida = MenuDeOrdenes.LeerTecla();
                if (elegida > 0)
                {
                    int cat = OrdenesMenu.CategoriaDeTecla(elegida);
                    // PrimeraOpcionVisible lee OrdenesMenu.Abierto: hay que
                    // preguntarle ANTES de Cerrar(), o siempre contesta 0
                    // (ver el comentario del mismo bug mas abajo).
                    int primeraOpcion = cat >= 0 ? PrimeraOpcionVisible(cat) : 0;
                    OrdenesMenu.Cerrar();
                    if (OrdenesMenu.EsRadial) { if (cat >= 0) EjecutarOrdenRadial(cat, primeraOpcion); }
                    else EjecutarOrdenDelMenu(elegida);
                    aimCongelado = null;
                    return;
                }
                // Se cierra al soltar. El toque corto no puede llegar aca (para abrirse ya hubo
                // que pasar el umbral), asi que soltar despues de mantener nunca cicla de soldado.
                // Al soltar se ejecuta lo resaltado: la opcion del anillo exterior, o la primera
                // opcion de la categoria si el cursor no salio del anillo interior. Cursor en el
                // centro o en una zona vacia del anillo exterior = cancelar.
                if (!sigueApretada)
                {
                    int cat = OrdenesMenu.Seleccion, sub = OrdenesMenu.Sub;
                    bool afuera = OrdenesMenu.EnAnilloExterior;
                    // BUG REAL: PrimeraOpcionVisible mira OrdenesMenu.Abierto/Seleccion para saber
                    // que opcion esta resaltada -- si se lo llama DESPUES de Cerrar() esos dos ya
                    // estan en false/-1 y siempre devuelve 0, aunque la opcion realmente visible en
                    // esa categoria no sea la 0 (por contexto). Se resuelve ANTES de cerrar.
                    int primeraVisible = sub < 0 ? PrimeraOpcionVisible(cat) : -1;
                    OrdenesMenu.Cerrar();
                    bool intento = OrdenesMenu.EsRadial && cat >= 0 && (sub >= 0 || !afuera);
                    if (intento)
                    {
                        if (sub >= 0) EjecutarOrdenRadial(cat, sub);
                        else EjecutarOrdenRadial(cat, primeraVisible);
                    }
                    else if (Time.unscaledTime - radialAbiertoDesde + SostenerParaMenu < ToqueMaximoParaSeguir) AccionRapidaDeQ();   // soltar sin elegir en menos de 1 s = TODOS ME SIGUEN
                    else AudioDirector.PlayUi2D(SfxKind.RadialCancel, 0.5f, 0.8f);   // soltar sin elegir despues de 1 s = cancelar (se oye)
                    aimCongelado = null;
                }
                return;
            }

            // Ver comentario arriba: se saco el fallback a CycleLivingAlly en el tap de Q.
            if (toque) AccionRapidaDeQ();
        }

        // Toda la escuadra viva te sigue, SI O SI: ignora la seleccion de RTS, la mira y lo que estuvieran haciendo
        // (IssueFollowOrder pisa cualquier orden, cola o cobertura). Solo se salta a los que estan dentro de un
        // vehiculo (bajarlos por sorpresa en marcha seria peor). Devuelve a cuantos les llego.
        // Bug #218: "siganme" llega solo a los que estan cerca del jugador (los milicianos lejanos no cruzan el mapa hacia el).
        public const float RadioDeSeguirme = 30f;
        public static bool EstaCercaParaSeguirme(Soldier s, Soldier yo)
        {
            if (s == null || yo == null) return false;
            var d = s.transform.position - yo.transform.position; d.y = 0f;
            return d.sqrMagnitude <= RadioDeSeguirme * RadioDeSeguirme;
        }

        public int SeguirTodosSiOSi()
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

        // Punto al que apuntaba el jugador cuando abrio el radial: el mouse se usa para
        // elegir en el menu, asi que "alli" no puede ser donde termina el cursor.
        AimResult? aimCongelado;

        public bool RadialAbierto => OrdenesMenu != null && OrdenesMenu.Abierto;

        void AbrirRadial()
        {
            string Clase(int i) => Squad != null && i < Squad.Count && Squad[i] != null ? Squad[i].ClassNameTitulo : null;
            bool Muerto(int i) => Squad != null && i < Squad.Count && Squad[i] != null && Squad[i].Health != null && !Squad[i].Health.IsAlive;
            OrdenesMenu.PonerSoldados(Clase(0), Clase(1), Clase(2), Muerto(0), Muerto(1), Muerto(2));
            aimCongelado = ultimoResultadoDeMira;
            radialAbiertoDesde = Time.unscaledTime;
            OrdenesMenu.Abrir(ConstruirContextoRadial(aimCongelado.Value));
        }

        // A quien le hablan las ordenes del menu: a la seleccion de RTS si
        // hay alguien seleccionado, y si no a la escuadra viva entera. En
        // FPS la seleccion suele estar vacia y una orden que no le llega a
        // nadie se lee como que el menu no funciona.
        public List<Soldier> DestinatariosDeOrden()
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
        public bool EjecutarOrdenDelMenu(int opcion)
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
        Vector3 PuntoApuntadoParaOrdenes(AimResult r)
        {
            if (r.Type == AimTargetType.Ground || r.Type == AimTargetType.Obstacle || r.Type == AimTargetType.Interactuar) return r.Point;
            if ((r.Type == AimTargetType.Enemy || r.Type == AimTargetType.Ally) && r.Soldier != null) return r.Soldier.transform.position;
            if (r.Type == AimTargetType.Vehicle && r.Vehicle != null) return r.Vehicle.transform.position;
            var yo = Brain != null && Brain.Current != null ? Brain.Current.transform.position : transform.position;
            var frente = Rig != null && Rig.Cam != null ? Vector3.ProjectOnPlane(Rig.Cam.transform.forward, Vector3.up).normalized : Vector3.forward;
            return yo + frente * 14f;
        }

        // Radial de [Q] por capas: categoria (anillo interior) y opcion (anillo exterior).
        // Publico para que la suite y las pruebas de juego puedan ejercerlo sin teclado.
        //   0 IR ALLI          1 CUBRIRSE (segun donde miro)   2 ATACAR      3 POSICION
        //   4 CURAR            5 TANQUE                         6 POSEER      7 DEMOLER
        // Aviso de cada orden radial que salio bien (categoria, opcion): lo escucha el tutorial.
        public event System.Action<int, int> OrdenRadialEjecutada;

        public bool EjecutarOrdenRadial(int categoria, int sub = 0)
        {
            var aim = aimCongelado ?? ultimoResultadoDeMira;
            bool ok = EjecutarOrdenRadialInterno(categoria, sub);
            SesionLog.Evento($"RADIAL: {MenuDeOrdenes.NombreCorto(categoria)} / {MenuDeOrdenes.NombreDeOpcion(categoria, sub)} · ok={ok} · apuntando a {aim.Type}{(aim.Soldier != null ? ":" + aim.Soldier.DisplayName : "")}");
            if (ok)
            {
                ConfirmarOrdenRadial(categoria, sub, aim);
                OrdenRadialEjecutada?.Invoke(categoria, sub);
            }
            return ok;
        }

        public static readonly Color[] ColorDeCategoria =
        {
            new Color(0.35f, 0.75f, 1f),   // 0 IR ALLI
            new Color(0.30f, 0.80f, 1f),   // 1 CUBRIRSE
            new Color(1f, 0.35f, 0.30f),   // 2 ATACAR
            new Color(0.85f, 0.85f, 0.95f),// 3 POSICION
            new Color(0.35f, 0.95f, 0.5f), // 4 CURAR
            new Color(1f, 0.82f, 0.25f),   // 5 TANQUE
            new Color(0.75f, 0.55f, 1f),   // 6 POSEER
            new Color(1f, 0.6f, 0.2f),     // 7 DEMOLER
            new Color(1f, 0.82f, 0.25f),   // 8 TORRETA
            new Color(0.4f, 1f, 0.7f),     // 9 INTERACTUAR
        };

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

        Soldier SoldadoDeEscuadra(int n) => Squad != null && n >= 0 && n < Squad.Count ? Squad[n] : null;

        // sub 0 = todos los aliados libres; 1..3 = solo ese soldado de la escuadra.
        List<Soldier> DestinatariosPorSub(int sub, out string aviso)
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

        bool OrdenDeCuracion(int sub, AimResult aim)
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

        bool OrdenDeTanque(int sub, AimResult aim)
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

        // ------------------------------------------------------------------
        // AMETRALLADORA FIJA (mudado desde PlayerInputDriver.cs: mismo tipo
        // de metodo que OrdenDeTanque/OrdenDeCuracion/OrdenDeDemolicion de
        // aca arriba, y ese archivo ya pasaba el limite de lineas)
        // ------------------------------------------------------------------
        public bool UsarTorreta(TorretaFija t)
        {
            if (t == null || Brain == null || Brain.Current == null) return false;
            if (currentSeat.HasValue) { RejectOrder("BAJATE DEL TANQUE PRIMERO"); return false; }
            if (torretaActual == t) return true;
            if (!t.Libre) { RejectOrder("LA TORRETA YA ESTA OCUPADA"); return false; }
            var yo = Brain.Current;
            var horizontal = t.transform.position - yo.transform.position; horizontal.y = 0f;
            float d = horizontal.magnitude;
            if (d > TorretaFija.AlcanceDeUso)
            {
                // Lejos: camina solo hasta ella y la ocupa al llegar.
                torretaPendiente = t;
                destinoAuto = t.transform.position;
                Avisar("VOY A LA TORRETA...");
                return true;
            }
            string motivo;
            if (!t.Ocupar(yo, out motivo)) { RejectOrder(motivo ?? "NO SE PUEDE"); return false; }
            torretaActual = t;
            torretaPendiente = null;
            Rig.ResetPitch();
            Feedback.Accion(SfxKind.SeatChange, "EN LA AMETRALLADORA FIJA", t.transform.position, Feedback.Ok, aviso: false, pulso: true, volumen: 0.5f);
            if (ModeToast != null) ModeToast.Show("AMETRALLADORA FIJA: apunta, dispara · [E] salir", 2.5f);
            return true;
        }

        public void SalirDeTorreta()
        {
            torretaPendiente = null;
            var t = torretaActual;
            torretaActual = null;
            if (t == null) return;
            t.Liberar();
            Avisar("SALISTE DE LA TORRETA");
        }

        static float HorizontalA(Vector3 a, Vector3 b) { var v = b - a; v.y = 0f; return v.magnitude; }

        bool OrdenDeTorreta(int sub, AimResult aim)
        {
            if (sub == 1)
            {
                if (torretaActual == null) { RejectOrder("NO ESTAS EN UNA TORRETA"); return false; }
                SalirDeTorreta();
                return true;
            }
            var t = aim.Type == AimTargetType.Torreta ? aim.Torreta : TorretaFija.MasCercana(Brain.Current.transform.position, TorretaFija.AlcanceDeUso * 3f);
            if (t == null) { RejectOrder("APUNTÁ A UNA TORRETA FIJA"); return false; }

            // Pedido explicito: "en torreta falta en Q la orden de que lo
            // monten" -- antes la unica opcion del radial montaba al
            // JUGADOR; no habia forma de mandar a un aliado a ocupar una
            // torreta sin poseerlo primero a mano. Elige al aliado libre mas
            // cercano a la torreta, lo manda caminando y la ocupa solo en
            // cuanto llega (misma logica que "TANQUE ALLI", pero como esto
            // no es un Vehicle no hay mountTarget de IA generico para
            // reusar -- se resuelve con una corrutina corta que sondea la
            // distancia).
            if (sub == 2)
            {
                if (!t.Libre) { RejectOrder("LA TORRETA YA ESTA OCUPADA"); return false; }
                Soldier candidato = null; float mejorD = float.MaxValue;
                foreach (var s in DestinatariosDeOrden())
                {
                    if (s == null || s.Health == null || !s.Health.IsAlive) continue;
                    float d = (s.transform.position - t.transform.position).sqrMagnitude;
                    if (d < mejorD) { mejorD = d; candidato = s; }
                }
                if (candidato == null) { RejectOrder("NADIE PARA MANDAR"); return false; }
                OrderService.IssueMoveOrder(candidato, t.transform.position);
                StartCoroutine(EsperarYMontarTorreta(candidato, t));
                Avisar(candidato.DisplayName.ToUpperInvariant() + " VA A LA TORRETA");
                return true;
            }
            return UsarTorreta(t);
        }

        IEnumerator EsperarYMontarTorreta(Soldier s, TorretaFija t)
        {
            float limite = Time.time + 20f;
            while (Time.time < limite)
            {
                if (s == null || s.Health == null || !s.Health.IsAlive) yield break;
                if (t == null || !t.isActiveAndEnabled || !t.Libre) yield break;
                if (Vector3.Distance(s.transform.position, t.transform.position) <= TorretaFija.AlcanceDeUso)
                {
                    t.Ocupar(s, out _);
                    yield break;
                }
                yield return null;
            }
        }

        // Cada frame en FPS: sincroniza el estado con la torreta (murio, la sacaron, llego a ella).
        void ActualizarTorretaFija()
        {
            if (torretaActual != null && (Brain.Current == null || torretaActual.Ocupante != Brain.Current)) { torretaActual = null; }
            // Bug #185 ("se trabo, no me deja salir"): al poseer a un aliado que YA estaba en la ametralladora (lo mandaron con "que lo monten") el
            // conductor no sabia que estaba en una torreta, y [E] para salir no hacia nada. Se adopta la torreta que ocupa el soldado que manejas.
            if (torretaActual == null && Brain.Current != null)
            {
                var ocupada = TorretaFija.De(Brain.Current);
                if (ocupada != null && ocupada.Ocupante == Brain.Current)
                {
                    torretaActual = ocupada;
                    Rig.ResetPitch();
                    if (ModeToast != null) ModeToast.Show("AMETRALLADORA FIJA: apunta, dispara · [E] salir", 2.5f);
                }
            }
            if (torretaPendiente != null)
            {
                if (!destinoAuto.HasValue) torretaPendiente = null;   // WASD lo cancelo
                else if (Brain.Current != null && HorizontalA(Brain.Current.transform.position, torretaPendiente.transform.position) <= TorretaFija.AlcanceDeUso * 0.6f)
                {
                    var t = torretaPendiente;
                    destinoAuto = null;
                    torretaPendiente = null;
                    UsarTorreta(t);
                }
            }
        }

        bool OrdenDeDemolicion(int sub, AimResult aim)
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

        void AvisarDeCombate(string texto)
        {
            var visible = SP.Presentation.Subtitulos.AvisoDeCombate(texto);
            if (visible != null) Avisar(visible);
        }

        void Avisar(string texto)
        {
            if (ModeToast != null) ModeToast.Show(texto);
        }

        void CycleLivingAlly(int direction)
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
