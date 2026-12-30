using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Estandarte;
using SP.Presentation;
using SP.Vehicles;

namespace SP.EditorTools
{
    // COH-CTF-*: captura la bandera. Reglas puras, roles, partidas simuladas, director con unidades reales, escenas y menu.
    public static partial class ChecksCoherencia
    {
        static readonly Vector3 CtfSur = new Vector3(0f, 0f, -50f), CtfNorte = new Vector3(0f, 0f, 50f);

        static Participante CtfP(int id, TeamId b, Vector3 p, bool apto = true) => new Participante { Id = id, Bando = b, Posicion = p, Apto = apto };

        static void CtfTick(PartidaDeBandera p, float dt, params Participante[] g) => p.Tick(dt, g);

        [Coherencia("COH-CTF-01")]
        static List<string> CtfRoboTransporteCaidaYDevolucion()
        {
            var f = new List<string>();
            var p = new PartidaDeBandera(CtfSur, CtfNorte, 3, 2, 300f);
            var suya = p.De(TeamId.Enemy);
            CtfTick(p, 0.1f, CtfP(1, TeamId.Enemy, CtfNorte));
            if (suya.Estado != EstadoDeEstandarte.EnBase) f.Add("su propio bando se la lleva");
            CtfTick(p, 0.1f, CtfP(2, TeamId.Player, CtfNorte, false));
            if (suya.Estado != EstadoDeEstandarte.EnBase) f.Add("la roba uno que no esta a pie");
            CtfTick(p, 0.1f, CtfP(2, TeamId.Player, CtfNorte));
            if (suya.Estado != EstadoDeEstandarte.Llevado || suya.PortadorId != 2 || p.Tomas(TeamId.Player) != 1) f.Add("no se roba al tocarla");
            CtfTick(p, 0.1f, CtfP(2, TeamId.Player, new Vector3(10f, 0f, 0f)));
            if (suya.Posicion != new Vector3(10f, 0f, 0f)) f.Add("no viaja con el portador");
            CtfTick(p, 0.1f, CtfP(2, TeamId.Player, new Vector3(10f, 0f, 0f), false));
            if (suya.Estado != EstadoDeEstandarte.Tirado || suya.PortadorId != 0) f.Add("no se suelta al caer");
            CtfTick(p, 0.1f, CtfP(1, TeamId.Enemy, new Vector3(10f, 0f, 0f)));
            if (suya.Estado != EstadoDeEstandarte.EnBase || suya.Posicion != CtfNorte || p.Devoluciones(TeamId.Enemy) != 1) f.Add("el dueno no la devuelve al tocarla");
            CtfTick(p, 0.1f, CtfP(2, TeamId.Player, CtfNorte));
            CtfTick(p, 0.1f, CtfP(2, TeamId.Player, Vector3.zero, false));
            for (float t = 0f; t < ReglasDeBandera.SegundosDeRetorno - 1f; t += 0.5f) CtfTick(p, 0.5f);
            if (suya.Estado != EstadoDeEstandarte.Tirado) f.Add("vuelve antes de tiempo");
            for (int i = 0; i < 4; i++) CtfTick(p, 0.5f);
            if (suya.Estado != EstadoDeEstandarte.EnBase) f.Add("no vuelve sola");
            return f;
        }

        // Robar y entregar un bando; devuelve false si no quedo anotada.
        static bool CtfAnotar(PartidaDeBandera p, TeamId quien, int id)
        {
            var rival = ReglasDeBandera.Rival(quien);
            int antes = p.CapturasTotales(quien);
            CtfTick(p, 0.1f, CtfP(id, quien, p.De(rival).Casa));
            CtfTick(p, 0.1f, CtfP(id, quien, p.De(quien).Casa));
            return p.CapturasTotales(quien) == antes + 1;
        }

        [Coherencia("COH-CTF-02")]
        static List<string> CtfEntregaRondasYGanador()
        {
            var f = new List<string>();
            var p = new PartidaDeBandera(CtfSur, CtfNorte, 2, 2, 300f);
            // Con la propia fuera no se anota.
            CtfTick(p, 0.1f, CtfP(1, TeamId.Player, CtfNorte), CtfP(2, TeamId.Enemy, CtfSur));
            CtfTick(p, 0.1f, CtfP(1, TeamId.Player, CtfSur), CtfP(2, TeamId.Enemy, Vector3.zero));
            if (p.Capturas(TeamId.Player) != 0) f.Add("anota con su bandera robada");
            CtfTick(p, 0.1f, CtfP(1, TeamId.Player, CtfSur), CtfP(2, TeamId.Enemy, Vector3.zero, false));
            CtfTick(p, 0.1f, CtfP(1, TeamId.Player, CtfSur), CtfP(3, TeamId.Player, Vector3.zero));
            if (p.Capturas(TeamId.Player) != 1) f.Add("no anota al recuperar la propia: " + p.Capturas(TeamId.Player));
            int rondas = 0, fines = 0;
            p.RondaEmpieza += () => rondas++;
            p.Terminada += _ => fines++;
            if (!CtfAnotar(p, TeamId.Player, 1) || p.Fase != FaseDeBandera.Intermedio || p.Rondas(TeamId.Player) != 1) f.Add("dos capturas no cierran la ronda");
            for (int i = 0; i < 20; i++) CtfTick(p, 0.5f);
            if (p.Fase != FaseDeBandera.EnJuego || p.Ronda != 2 || p.Capturas(TeamId.Player) != 0 || rondas != 1) f.Add("no empieza la ronda 2 limpia");
            CtfAnotar(p, TeamId.Player, 1); CtfAnotar(p, TeamId.Player, 1);
            if (p.Fase != FaseDeBandera.Terminada || p.Ganador != TeamId.Player || fines != 1) f.Add("dos rondas no dan la partida");

            var q = new PartidaDeBandera(CtfSur, CtfNorte, 3, 1, 10f);
            for (int i = 0; i < 21; i++) CtfTick(q, 0.5f);
            if (q.Fase != FaseDeBandera.MuerteSubita) f.Add("empate sin muerte subita: " + q.Fase);
            CtfAnotar(q, TeamId.Enemy, 4);
            if (q.Fase != FaseDeBandera.Terminada || q.Ganador != TeamId.Enemy) f.Add("la muerte subita no define");
            var r = new PartidaDeBandera(CtfSur, CtfNorte, 3, 1, 10f);
            for (int i = 0; i < 600 && r.Fase != FaseDeBandera.Terminada; i++) CtfTick(r, 0.5f);
            if (r.Fase != FaseDeBandera.Terminada) f.Add("sin capturas la partida no termina");
            // Empate total con una sola ronda: lo define el sorteo, no siempre el jugador.
            foreach (var favorecido in new[] { TeamId.Player, TeamId.Enemy })
            {
                var t = new PartidaDeBandera(CtfSur, CtfNorte, 3, 1, 10f) { VentajaEnEmpate = favorecido };
                for (int i = 0; i < 600 && t.Fase != FaseDeBandera.Terminada; i++) CtfTick(t, 0.5f);
                if (t.Ganador != favorecido) f.Add("el empate total no respeta el sorteo: " + favorecido);
            }
            return f;
        }

        [Coherencia("COH-CTF-03")]
        static List<string> CtfRoles()
        {
            var f = new List<string>();
            var p = new PartidaDeBandera(CtfSur, CtfNorte);
            var tropa = new List<UnidadDeRol>();
            for (int i = 1; i <= 8; i++) tropa.Add(new UnidadDeRol { Id = i, Posicion = CtfSur + new Vector3(i, 0f, i) });
            var o = new Dictionary<int, OrdenDeRol>();
            System.Func<RolDeBandera, int> cuantos = r => o.Values.Count(x => x.Rol == r);
            RolesDeBandera.Asignar(TeamId.Player, p, tropa, 30f, o);
            if (o.Count != 8 || cuantos(RolDeBandera.Defensor) < 1 || cuantos(RolDeBandera.Atacante) < 4) f.Add("al empezar faltan atacantes o defensores");
            // Llevamos la suya: portador a casa y dos escoltas.
            CtfTick(p, 0.1f, CtfP(8, TeamId.Player, CtfNorte));
            RolesDeBandera.Asignar(TeamId.Player, p, tropa, 30f, o);
            if (o[8].Rol != RolDeBandera.Portador || Vector3.Distance(o[8].Destino, CtfSur) > 0.1f) f.Add("el portador no va a casa");
            if (cuantos(RolDeBandera.Escolta) != RolesDeBandera.Escoltas) f.Add("escoltas: " + cuantos(RolDeBandera.Escolta));
            // Nos la robaron: recuperadores al ladron.
            CtfTick(p, 0.1f, CtfP(8, TeamId.Player, CtfNorte), CtfP(20, TeamId.Enemy, CtfSur));
            RolesDeBandera.Asignar(TeamId.Player, p, tropa, 30f, o);
            var ladron = p.De(TeamId.Player).Posicion;
            if (cuantos(RolDeBandera.Recuperador) < 3 || o.Values.Any(x => x.Rol == RolDeBandera.Recuperador && x.Destino != ladron)) f.Add("no salen a recuperar");
            // Las dos afuera (nadie puede anotar): nadie se queda cuidando la base vacia.
            if (cuantos(RolDeBandera.Defensor) != 0 || cuantos(RolDeBandera.Recuperador) != tropa.Count - 1 - RolesDeBandera.Escoltas)
                f.Add($"en el empate trabado quedan {cuantos(RolDeBandera.Defensor)} defensores y salen {cuantos(RolDeBandera.Recuperador)} a recuperar");
            return f;
        }

        // Un vehiculo arriba de la bandera no la vuelve intocable, y el de la IA no estaciona encima.
        [Coherencia("COH-CTF-11")]
        static List<string> CtfVehiculoEncima()
        {
            var f = new List<string>();
            var alCostado = CtfNorte + new Vector3(4f, 0f, 0f);
            foreach (bool tapada in new[] { false, true })
            {
                var p = new PartidaDeBandera(CtfSur, CtfNorte);
                p.De(TeamId.Enemy).Tapado = tapada;
                CtfTick(p, 0.1f, CtfP(1, TeamId.Player, alCostado));
                if ((p.De(TeamId.Enemy).Estado == EstadoDeEstandarte.Llevado) != tapada) f.Add($"a 4 m, tapada={tapada}: {p.De(TeamId.Enemy).Estado}");
            }
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
            {
                var p = new PartidaDeBandera(CtfSur, CtfNorte);
                var casa = p.De(ReglasDeBandera.Rival(bando)).Casa;
                float d = Vector3.Distance(BanderaDirector.PuntoDeVehiculo(p, bando), casa);
                if (d < 10f || d > 20f) f.Add($"{bando}: el vehiculo apoya a {d:0} m de la bandera ajena");
            }
            // En la escena: el director avisa que esta tapada.
            var dir = CtfEscenario();
            try
            {
                dir.PrepararBandera();
                var v = new GameObject("Vehiculo").AddComponent<Vehicle>();
                if (!Vehicle.Todos.Contains(v)) Vehicle.Todos.Add(v);
                v.transform.position = dir.Partida.De(TeamId.Player).Casa + Vector3.up * 0.6f;
                dir.TickBandera(0.1f);
                if (!dir.Partida.De(TeamId.Player).Tapado || dir.Partida.De(TeamId.Enemy).Tapado) f.Add("el director no marca la bandera tapada");
                v.transform.position += Vector3.right * 12f;
                dir.TickBandera(0.1f);
                if (dir.Partida.De(TeamId.Player).Tapado) f.Add("sigue tapada al irse el vehiculo");
                Vehicle.Todos.Remove(v);
            }
            finally { dir.Liberar(); CtfLimpiar(); }
            return f;
        }

        static BanderaDirector CtfEscenario()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ActorRegistry.Invalidate();
            Vehicle.Todos.Clear();
            var d = new GameObject("Director").AddComponent<BanderaDirector>();
            d.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            d.prefabEnemigo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Enemy.prefab");
            d.prefabVehiculo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab");
            d.banderas = new Bandera[ReglasDeDominio.CantidadDeBanderas];
            for (int i = 0; i < d.banderas.Length; i++)
            {
                d.banderas[i] = new GameObject("Puesto_" + i).AddComponent<Bandera>();
                d.banderas[i].id = i;
                d.banderas[i].radio = 0f;
                d.banderas[i].transform.position = new Vector3(i * 2f, 0f, 0f);
            }
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
            {
                var c = new GameObject("Cuartel_" + bando).AddComponent<Cuartel>();
                c.bando = bando;
                c.transform.position = bando == TeamId.Player ? CtfSur * 1.2f : CtfNorte * 1.2f;
                var pie = new GameObject("Base_" + bando).transform;
                pie.position = bando == TeamId.Player ? CtfSur : CtfNorte;
                if (bando == TeamId.Player) { d.cuartelAliado = c; d.baseAliada = pie; } else { d.cuartelEnemigo = c; d.baseEnemiga = pie; }
            }
            d.Automatico = true;
            d.ConfigurarPartida(1, 2, 120f);
            d.PrepararBandera();
            d.Desplegar();
            return d;
        }

        // Lo que arman estas pruebas (unidades, suscripciones, estaticos) no puede llegar a la comprobacion siguiente.
        static void CtfLimpiar()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ActorRegistry.Clear();
            Vehicle.Todos.Clear();
            ReinicioDeEstaticos.Restablecer();
            Soldier.ResetIdCounterForTests();   // el id reparte los turnos de la IA: la siguiente no puede heredarlos
        }

        static void CtfPoner(Soldier s, Vector3 p) => s.transform.position = p + Vector3.up * SP.Actors.SoldierMotor.PivoteSobrePiso;

        static List<Soldier> CtfVivos(TeamId b) => ActorRegistry.All.Where(s => s != null && s.Team == b && s.Health != null && s.Health.IsAlive).ToList();

        [Coherencia("COH-CTF-05")]
        static List<string> CtfDirectorConUnidades()
        {
            var f = new List<string>();
            var d = CtfEscenario();
            try
            {
                if (CtfVivos(TeamId.Player).Count != ReglasDeBandera.TropaPorBando || CtfVivos(TeamId.Enemy).Count != ReglasDeBandera.TropaPorBando) f.Add("tropa inicial despareja");
                d.TickBandera(0.25f);
                if (d.Ordenes == 0) f.Add("nadie recibe ordenes");
                var ladron = CtfVivos(TeamId.Player)[0];
                CtfPoner(ladron, CtfNorte);
                d.TickBandera(0.25f);
                if (d.Portador(TeamId.Enemy) != ladron) f.Add("el soldado no roba la bandera");
                if (!Mathf.Approximately(ladron.Motor.FactorDeBuff, ReglasDeBandera.FactorDePortador)) f.Add("el portador no va mas lento");
                if (Vector3.Distance(d.Puntos[ReglasDeDominio.BanderaE], CtfNorte) > 3f) f.Add("la orden a la bandera enemiga no la sigue");
                int antes = d.Economia.Creditos(TeamId.Player);
                CtfPoner(ladron, CtfSur);
                d.TickBandera(0.25f);
                if (d.Partida.Rondas(TeamId.Player) != 1) f.Add("no anota ni cierra la ronda");
                if (d.Economia.Creditos(TeamId.Player) < antes + ReglasDeBandera.PremioCapturar) f.Add("capturar no paga");
                // Ronda 2: un caido vuelve y las compras entregan.
                for (int i = 0; i < 40; i++) d.TickBandera(0.25f);
                if (d.Partida.Ronda != 2) f.Add("no empieza la ronda 2");
                var victima = CtfVivos(TeamId.Enemy)[0];
                int vivos = CtfVivos(TeamId.Enemy).Count;
                victima.Health.TakeDamage(100000, -1);
                int vueltas = d.Reapariciones;
                for (int i = 0; i < 40; i++) d.TickBandera(0.25f);
                if (d.Reapariciones <= vueltas || CtfVivos(TeamId.Enemy).Count < vivos) f.Add($"no reaparece ({CtfVivos(TeamId.Enemy).Count}/{vivos})");
                if (d.Compras == 0) f.Add("nadie compra");
                // Un caido vuelve una sola vez: reanimado no llega reemplazo, y reemplazado no se puede reanimar.
                var reanimado = CtfVivos(TeamId.Player)[0];
                reanimado.Health.TakeDamage(100000, -1);
                SP.Player.Reanimacion.Ejecutar(reanimado);
                int antesDeReponer = d.Reapariciones;
                for (int i = 0; i < 40; i++) d.TickBandera(0.25f);
                if (d.Reapariciones != antesDeReponer) f.Add("al reanimado ademas le llega un reemplazo");
                var reemplazado = CtfVivos(TeamId.Player)[0];
                reemplazado.Health.TakeDamage(100000, -1);
                for (int i = 0; i < 40; i++) d.TickBandera(0.25f);
                if (SP.Player.Reanimacion.EstaCaido(reemplazado)) f.Add("el cuerpo reemplazado sigue contando como caido");
            }
            finally { d.Liberar(); CtfLimpiar(); }
            return f;
        }

        // Partida completa con el director real, sin NavMesh: las unidades caminan en linea recta y no se disparan salvo un
        // azar con semilla. Debe terminar sola con un ganador.
        [Coherencia("COH-CTF-06")]
        static List<string> CtfPartidaAutomatica()
        {
            var f = new List<string>();
            var d = CtfEscenario();
            try
            {
                var azar = new System.Random(7);
                for (int i = 0; i < 4000 && d.Partida.Fase != FaseDeBandera.Terminada; i++)
                {
                    d.TickBandera(0.25f);
                    foreach (var s in ActorRegistry.All)
                    {
                        if (s == null || !s.gameObject.activeInHierarchy || !s.Health.IsAlive) continue;
                        var p = d.DestinoDe(s);
                        if (p.HasValue) s.transform.position = Vector3.MoveTowards(s.transform.position, p.Value + Vector3.up * SP.Actors.SoldierMotor.PivoteSobrePiso, 1.2f);
                        if (azar.NextDouble() < 0.004) s.Health.TakeDamage(100000, -1);
                    }
                }
                string resumen = $"fase {d.Partida.Fase}, rondas {d.Partida.Rondas(TeamId.Player)}-{d.Partida.Rondas(TeamId.Enemy)}, ordenes {d.Ordenes}, compras {d.Compras}, reapariciones {d.Reapariciones}";
                Debug.Log("[COH-CTF-06] " + resumen);
                if (d.Partida.Fase != FaseDeBandera.Terminada) f.Add("no termina: " + resumen);
                // Terminar lo garantiza el reloj: ademas los dos bandos tienen que llegar a la bandera y alguien anotar.
                int capturas = d.Partida.CapturasTotales(TeamId.Player) + d.Partida.CapturasTotales(TeamId.Enemy);
                if (d.Robos[0] == 0 || d.Robos[1] == 0) f.Add($"un bando nunca se lleva la bandera ({d.Robos[0]}-{d.Robos[1]})");
                if (capturas < 2) f.Add("casi no se anota: " + capturas + " capturas");
            }
            finally { d.Liberar(); CtfLimpiar(); }
            return f;
        }

        // Las dos escenas: en el build, simetricas y con camino entre cuarteles y banderas.
        [Coherencia("COH-CTF-07")]
        static List<string> CtfEscenas()
        {
            var f = new List<string>();
            foreach (var nombre in AjustesDeBandera.Escenas)
            {
                var ruta = Plano_Estandarte.Ruta(nombre);
                if (!System.IO.File.Exists(ruta)) { f.Add(nombre + ": no esta generada"); continue; }
                if (!EditorBuildSettings.scenes.Any(s => s.enabled && s.path == ruta)) f.Add(nombre + ": no esta en el build");
                var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
                var d = escena.GetRootGameObjects().Select(r => r.GetComponentInChildren<BanderaDirector>(true)).FirstOrDefault(x => x != null);
                if (d == null || d.baseAliada == null || d.baseEnemiga == null || d.materialAliado == null || d.materialEnemigo == null
                    || d.cuartelAliado == null || d.banderas == null || d.banderas.Length != 5) { f.Add(nombre + ": director incompleto"); continue; }
                if (d.banderas.Any(b => b == null || b.radio > 0f)) f.Add(nombre + ": un puesto de Dominio se dibujaria como bandera");
                var solidos = escena.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ObstacleMarker>(true)).Select(o => o.transform.position).ToList();
                foreach (var a in solidos)
                    if (!solidos.Exists(b => (b - MapaDeDominio.Espejo(a)).sqrMagnitude <= 0.25f)) { f.Add($"{nombre}: {a} sin pieza espejo"); break; }
                var puntos = new[] { d.cuartelAliado.transform.position, d.cuartelEnemigo.transform.position, d.baseAliada.position, d.baseEnemiga.position,
                    d.banderas[1].transform.position, d.banderas[2].transform.position, d.banderas[3].transform.position };
                var camino = new NavMeshPath();
                foreach (var a in puntos)
                    foreach (var b in puntos)
                        if (!NavMesh.CalculatePath(a, b, NavMesh.AllAreas, camino) || camino.status != NavMeshPathStatus.PathComplete)
                        { f.Add($"{nombre}: sin camino de {a} a {b}"); goto siguiente; }
                siguiente:;
            }
            CtfLimpiar();
            return f;
        }

        [Coherencia("COH-CTF-08")]
        static List<string> CtfMenu()
        {
            var f = new List<string>();
            var textos = Enumerable.Range(1, MainMenuController.CantidadDeTarjetas).Select(MainMenuController.TextoDeTarjeta).ToList();
            var i = textos.FindIndex(t => t.StartsWith("BANDERA · "));
            if (i < 0 || !MainMenuController.TarjetaJugable(i + 1)) f.Add("sin tarjeta jugable de bandera");
            if (textos.Count(t => t.Contains("CAPTURA LA BANDERA")) != 1) f.Add("el titulo CAPTURA LA BANDERA no es solo del modo nuevo");
            var lienzo = new GameObject("Lienzo", typeof(RectTransform), typeof(Canvas));
            var panel = PanelDeBandera.Mostrar(lienzo.transform);
            var botones = panel.GetComponentsInChildren<UnityEngine.UI.Button>(true).Length;
            if (botones != 7) f.Add("botones del panel: " + botones);
            PanelDeBandera.Mostrar(lienzo.transform);
            if (lienzo.transform.childCount != 1) f.Add("cada clic deja otro panel: " + lienzo.transform.childCount);
            return f;
        }

        // La tienda y las ordenes dicen lo que son en este modo; el rival entra con su aguante y tu bando como siempre.
        [Coherencia("COH-CTF-09")]
        static List<string> CtfRotulosYAguante()
        {
            var f = new List<string>();
            var d = CtfEscenario();
            try
            {
                if (!Projectile.BandosIguales) f.Add("el modo no iguala los bandos");
                var letras = new[] { "A", "B", "C", "D", "E" };
                if (BanderaDirector.Rotulos.Boton.Length != 5 || BanderaDirector.Rotulos.Boton.Any(letras.Contains)) f.Add("los botones siguen con letras de Dominio");
                // La barra de puestos de Dominio queda apagada (la reemplaza el marcador de banderas): no se lee.
                var barras = d.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Barra").ToList();
                if (barras.Any(b => b.gameObject.activeSelf)) f.Add("la barra A-E de Dominio se ve");
                var textos = d.GetComponentsInChildren<UnityEngine.UI.Text>(true)
                    .Where(t => !barras.Any(b => t.transform.IsChildOf(b))).Select(t => t.text).ToList();
                foreach (var esperado in BanderaDirector.Rotulos.Boton)
                    if (!textos.Contains(esperado)) f.Add("falta el boton " + esperado + " en la tienda");
                if (textos.Any(letras.Contains)) f.Add("queda un rotulo A-E de Dominio en la interfaz");
                d.TickBandera(0.25f);
                int rival = Mathf.RoundToInt(TiendaDeUnidades.VidaDeSoldado * d.aguanteDelRival);
                if (CtfVivos(TeamId.Enemy).Any(s => s.Health.MaxHealth != rival)) f.Add("el rival no entra con su aguante");
                if (CtfVivos(TeamId.Player).Any(s => s.Health.MaxHealth != TiendaDeUnidades.VidaDeSoldado)) f.Add("tu tropa cambio de vida");
                for (int i = 0; i < 20; i++) d.TickBandera(0.25f);
                if (CtfVivos(TeamId.Enemy).Any(s => s.Health.MaxHealth != rival)) f.Add("el aguante se aplica dos veces o se pierde");
            }
            finally { d.Liberar(); CtfLimpiar(); }
            if (Projectile.BandosIguales) f.Add("BandosIguales queda puesto al salir del modo");
            return f;
        }

        // Los dos mapas vestidos, con el rio como agua y con su minimapa; la camara del piloto sigue al portador.
        [Coherencia("COH-CTF-10")]
        static List<string> CtfVestidoYCamara()
        {
            var f = new List<string>();
            foreach (var nombre in AjustesDeBandera.Escenas)
            {
                if (Resources.Load<GameObject>(FondoDeMinimapa.Carpeta + nombre) == null) f.Add(nombre + ": sin minimapa horneado");
                var escena = EditorSceneManager.OpenScene(Plano_Estandarte.Ruta(nombre), OpenSceneMode.Single);
                var todos = escena.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToList();
                if (!todos.Any(t => t.name == VestidorDeNivel.NombreRaiz)) f.Add(nombre + ": sin vestir");
                foreach (var t in todos.Where(t => t.name.StartsWith("Rio_")))
                {
                    var mr = t.GetComponent<MeshRenderer>();
                    if (mr == null || !mr.enabled || mr.sharedMaterial == null || mr.sharedMaterial.name != "M_Bandera_Agua") { f.Add(nombre + ": " + t.name + " no se ve como agua"); break; }
                }
            }
            var d = CtfEscenario();
            try
            {
                var camara = d.gameObject.AddComponent<CamaraDeBandera>();
                camara.Configurar(d);
                var ladron = CtfVivos(TeamId.Player)[2];
                CtfPoner(ladron, CtfNorte);
                d.TickBandera(0.25f);
                if (camara.Elegir() != ladron) f.Add("la camara no sigue al portador");
                // Y sin control de jugador activo (piloto) igual encuentra la camara del juego y sigue al portador.
                var aparejo = new GameObject("Aparejo").AddComponent<SP.CameraSystem.CameraRig>();
                var lente = new GameObject("Lente", typeof(Camera));
                lente.transform.SetParent(aparejo.transform, false);
                lente.tag = "MainCamera";
                camara.Seguir();
                if (camara.Aparejo != aparejo || camara.Seguido != ladron) f.Add("sin control activo la camara no sigue a nadie");
            }
            finally { d.Liberar(); CtfLimpiar(); }
            return f;
        }
    }
}
