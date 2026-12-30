using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Vehicles;

namespace SP.EditorTools
{
    // COH-DOM-07..13, 19 y 20: la partida de Dominio con escena, unidades reales, tienda y piloto, mas la simulacion IA contra IA.
    public static partial class ChecksCoherencia
    {
        const float DomPaso = 0.25f;

        // Escenario de prueba: piso plano, cuarteles, cinco banderas y el director ya preparado (sin Play).
        static DominioDirector DomEscenario()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ActorRegistry.Invalidate();
            Vehicle.Todos.Clear();
            var g = new GameObject("Director");
            var d = g.AddComponent<DominioDirector>();
            d.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            d.prefabEnemigo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Enemy.prefab");
            d.prefabVehiculo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab");
            DomExigir(d.prefabAliado != null && d.prefabEnemigo != null && d.prefabVehiculo != null, "faltan prefabs de unidades");
            d.banderas = new Bandera[ReglasDeDominio.CantidadDeBanderas];
            for (int i = 0; i < d.banderas.Length; i++)
            {
                var b = new GameObject("Bandera_" + i).AddComponent<Bandera>();
                b.id = i;
                b.transform.position = MapaDeDominio.Bandera(i);
                d.banderas[i] = b;
            }
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
            {
                var c = new GameObject("Cuartel_" + bando).AddComponent<Cuartel>();
                c.bando = bando;
                c.transform.position = MapaDeDominio.Cuartel(bando);
                if (bando == TeamId.Player) d.cuartelAliado = c; else d.cuartelEnemigo = c;
            }
            d.Preparar();
            return d;
        }

        static void DomCorrer(DominioDirector d, float segundos)
        {
            for (float t = 0f; t < segundos - 0.001f; t += DomPaso) d.TickPartida(DomPaso);
        }

        static Soldier DomSoldado(DominioDirector d, TeamId bando, Vector3 pos)
        {
            var u = d.Tienda.Regalar(bando, TipoDeCompra.Fusilero);
            DomExigir(u != null && u.Soldado != null, "no se pudo crear un fusilero de " + bando);
            u.Soldado.transform.position = pos + Vector3.up * 0.8f;
            return u.Soldado;
        }

        static void DomMatar(Soldier s) => s.Health.TakeDamage(100000, -1);

        [Coherencia("COH-DOM-07")]
        static void DomFlujoDeCaptura()
        {
            var d = DomEscenario();
            try
            {
                var c = d.Tablero.Banderas[ReglasDeDominio.BanderaC];
                var centro = MapaDeDominio.Bandera(ReglasDeDominio.BanderaC);
                var propio = DomSoldado(d, TeamId.Player, centro);
                DomExigir(c.Dueno == null, "C no empieza neutral");
                DomCorrer(d, 60f);
                DomExigir(c.Dueno == TeamId.Player, "un soldado solo no toma la bandera central");
                DomMatar(propio);
                DomSoldado(d, TeamId.Enemy, centro);
                bool neutral = false;
                for (int i = 0; i < 600 && c.Dueno != TeamId.Enemy; i++) { d.TickPartida(DomPaso); neutral |= c.Dueno == null; }
                DomExigir(neutral && c.Dueno == TeamId.Enemy, "el rival no pasa por neutral antes de tomarla");
            }
            finally { d.Liberar(); }
        }

        [Coherencia("COH-DOM-08")]
        static void DomDisputa()
        {
            var d = DomEscenario();
            try
            {
                var c = d.Tablero.Banderas[ReglasDeDominio.BanderaC];
                var centro = MapaDeDominio.Bandera(ReglasDeDominio.BanderaC);
                DomSoldado(d, TeamId.Player, centro + Vector3.right * 2f);
                var rival = DomSoldado(d, TeamId.Enemy, centro - Vector3.right * 2f);
                DomCorrer(d, 20f);
                DomExigir(c.Disputada && c.Dueno == null && c.Progreso < 1f, $"la disputa avanza (progreso {c.Progreso:0})");
                DomMatar(rival);
                DomCorrer(d, 60f);
                DomExigir(!c.Disputada && c.Dueno == TeamId.Player, "sin rival no se completa la captura");
            }
            finally { d.Liberar(); }
        }

        [Coherencia("COH-DOM-09")]
        static void DomPuntajeReal()
        {
            var d = DomEscenario();
            try
            {
                DomSoldado(d, TeamId.Player, MapaDeDominio.Bandera(ReglasDeDominio.BanderaA));
                DomSoldado(d, TeamId.Enemy, MapaDeDominio.Bandera(ReglasDeDominio.BanderaE));
                DomSoldado(d, TeamId.Enemy, MapaDeDominio.Bandera(ReglasDeDominio.BanderaB));
                var patron = new Marcador(d.Tablero.Meta, d.Tablero.Duracion);
                patron.FijarPresencia(ReglasDeDominio.BanderaA, 1, 0);
                patron.FijarPresencia(ReglasDeDominio.BanderaE, 0, 1);
                patron.FijarPresencia(ReglasDeDominio.BanderaB, 0, 1);
                DomCorrer(d, 60f);
                for (float t = 0f; t < 59.999f; t += DomPaso) patron.Tick(DomPaso);
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                {
                    DomCerca(d.Tablero.PuntosExactos(bando), patron.PuntosExactos(bando), "puntaje de " + bando);
                    DomExigir(patron.Puntos(bando) > 0, "el guion no da puntos a " + bando);
                }
                DomExigir(d.Tablero.Puntos(TeamId.Enemy) > d.Tablero.Puntos(TeamId.Player), "dos banderas no puntuan mas que una");
            }
            finally { d.Liberar(); }
        }

        [Coherencia("COH-DOM-10")]
        static void DomFinDePartida()
        {
            var d = DomEscenario();
            bool habia = PlayerPrefs.HasKey(DominioDirector.ClaveDeMejorPuntaje);
            int previo = DominioDirector.MejorPuntaje;
            try
            {
                PlayerPrefs.DeleteKey(DominioDirector.ClaveDeMejorPuntaje);
                TeamId? avisado = null;
                d.PartidaTerminada += (g, _) => avisado = g;
                d.Iniciar();
                for (int i = 0; i < ReglasDeDominio.CantidadDeBanderas; i++) d.Tablero.FijarDueno(i, TeamId.Player);
                for (int i = 0; i < 400 && !d.Terminado; i++) d.Tick(DomPaso);
                DomExigir(d.Terminado && d.Victoria && avisado == TeamId.Player, "el dominio total no cierra la partida con victoria");
                DomExigir(DominioDirector.MejorPuntaje == d.Tablero.Puntos(TeamId.Player) && DominioDirector.MejorPuntaje > 0, "no guarda el mejor puntaje");
            }
            finally
            {
                if (habia) PlayerPrefs.SetInt(DominioDirector.ClaveDeMejorPuntaje, previo);
                else PlayerPrefs.DeleteKey(DominioDirector.ClaveDeMejorPuntaje);
                d.Liberar();
            }
        }

        // Junta creditos sin terminar la partida (sin banderas ganadas no hay final por puntos).
        static void DomAhorrar(DominioDirector d, TeamId bando, int costo)
        {
            for (int i = 0; i < 4000 && d.Economia.Creditos(bando) < costo; i++) d.Economia.PremiarBaja(bando, TipoDeBaja.Vehiculo);
            DomExigir(d.Economia.Creditos(bando) >= costo, "no se junta para pagar " + costo);
        }

        [Coherencia("COH-DOM-11")]
        static void DomCadaCompraCreaSuUnidad()
        {
            var fallas = new List<string>();
            foreach (var item in CatalogoDeUnidades.Todos)
            {
                if (item.Categoria == CategoriaDeCompra.Apoyo || item.Categoria == CategoriaDeCompra.Vehiculo || item.Categoria == CategoriaDeCompra.Escuadra) continue;   // escuadras: UNI-OFERTA-03
                var bando = item.SoloEnemigo ? TeamId.Enemy : TeamId.Player;
                var d = DomEscenario();
                try
                {
                    d.Tablero.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Player);
                    DomAhorrar(d, bando, item.Costo);
                    var r = d.Tienda.Comprar(bando, item.Tipo);
                    if (r != ResultadoDeCompra.Ok) { fallas.Add($"{item.Tipo}: {r}"); continue; }
                    DomCorrer(d, item.SegundosDeEntrega + 1f);
                    var u = d.Tienda.Unidades.Count > 0 ? d.Tienda.Unidades[0] : null;
                    if (u == null || u.Tipo != item.Tipo || u.Bando != bando) { fallas.Add($"{item.Tipo}: no llego"); continue; }
                    if (item.Categoria == CategoriaDeCompra.Torreta) { if (u.Torreta == null) fallas.Add("Torreta: sin torreta"); continue; }
                    if (u.Soldado == null || u.Soldado.Team != bando || u.Soldado.Brain == null) { fallas.Add($"{item.Tipo}: soldado mal armado"); continue; }
                    var arsenal = TiendaDeUnidades.ArsenalDe(bando, item.Tipo);
                    if (arsenal != null && u.Soldado.Weapon.Loadout[0] != arsenal[0]) fallas.Add($"{item.Tipo}: arma {u.Soldado.Weapon.Loadout[0]}");
                    if (!d.Enviar(u.Soldado, Vector3.zero) || d.DestinoDe(u.Soldado) == null) fallas.Add($"{item.Tipo}: no acepta ordenes");
                }
                finally { d.Liberar(); }
            }
            DomExigir(fallas.Count == 0, string.Join("; ", fallas));
        }

        [Coherencia("COH-DOM-12")]
        static void DomVehiculosTripulados()
        {
            foreach (var tipo in new[] { TipoDeCompra.VehiculoLigero, TipoDeCompra.Blindado, TipoDeCompra.LigeroReforzado, TipoDeCompra.BlindadoPesado })
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                {
                    var d = DomEscenario();
                    try
                    {
                        DomAhorrar(d, bando, CatalogoDeUnidades.Item(tipo).Costo);
                        DomExigir(d.Tienda.Comprar(bando, tipo) == ResultadoDeCompra.Ok, $"{tipo} de {bando}: compra rechazada");
                        DomCorrer(d, 10f);
                        var v = d.Tienda.Unidades.Count > 0 ? d.Tienda.Unidades[0].Vehiculo : null;
                        DomExigir(v != null && v.Bando == bando, $"{tipo} de {bando}: no llego");
                        DomExigir(v.OccupantCount == 2 && v.Driver != null && v.Driver.Team == bando, $"{tipo} de {bando}: llega sin tripulacion");
                        DomExigir((v.TorretaCanon == null) == (tipo == TipoDeCompra.VehiculoLigero || tipo == TipoDeCompra.LigeroReforzado), $"{tipo}: canon incorrecto");
                        DomExigir(d.Enviar(v, Vector3.zero), $"{tipo} de {bando}: no acepta ordenes");
                        d.Tablero.FijarDueno(ReglasDeDominio.BanderaC, null);
                        v.transform.position = MapaDeDominio.Bandera(ReglasDeDominio.BanderaC);
                        d.TickPartida(DomPaso);
                        DomExigir(d.Tablero.Banderas[ReglasDeDominio.BanderaC].Presencia(bando) == ReglasDeDominio.PresenciaVehiculo, $"{tipo}: no cuenta como 2 en la bandera");
                    }
                    finally { d.Liberar(); }
                }
        }

        [Coherencia("COH-DOM-13")]
        static void DomTopesYRelevo()
        {
            var d = DomEscenario();
            try
            {
                var bando = TeamId.Enemy;
                for (int i = 0; i < CatalogoDeUnidades.TopeDeSoldados; i++) DomSoldado(d, bando, MapaDeDominio.Cuartel(bando));
                DomAhorrar(d, bando, 40);
                DomExigir(d.Tienda.Comprar(bando, TipoDeCompra.Fusilero) == ResultadoDeCompra.TopeDeSoldados, "supera el tope de soldados");

                DomAhorrar(d, TeamId.Player, 2000);
                // A mas banderas, mas tope: sin ninguna entra un vehiculo; con las cinco, el maximo.
                DomExigir(CatalogoDeUnidades.TopeDeSoldadosCon(0) < CatalogoDeUnidades.TopeDeSoldadosCon(3)
                    && CatalogoDeUnidades.TopeDeVehiculosCon(0) == 1 && CatalogoDeUnidades.TopeDeVehiculosCon(5) == CatalogoDeUnidades.TopeDeVehiculos, "los topes no crecen con las banderas");
                for (int i = 0; i < ReglasDeDominio.CantidadDeBanderas; i++) d.Tablero.FijarDueno(i, TeamId.Player);
                for (int i = 0; i < CatalogoDeUnidades.TopeDeVehiculos; i++)
                {
                    DomExigir(d.Tienda.Comprar(TeamId.Player, TipoDeCompra.VehiculoLigero) == ResultadoDeCompra.Ok, "no deja comprar hasta el tope de vehiculos");
                }
                DomExigir(d.Tienda.Comprar(TeamId.Player, TipoDeCompra.VehiculoLigero) == ResultadoDeCompra.TopeDeVehiculos, "supera el tope de vehiculos");
                DomCorrer(d, 12f);

                foreach (var s in new List<Soldier>(ActorRegistry.All))
                    if (s != null && s.Team == TeamId.Player && s.Health.IsAlive) DomMatar(s);
                int antes = d.Tienda.Unidades.Count;
                DomCorrer(d, RescateDeFusilero.Segundos - 1f);
                DomExigir(d.Tienda.Unidades.Count == antes, "el relevo llega antes de tiempo");
                DomCorrer(d, 2f);
                DomExigir(d.Tienda.Unidades.Count == antes + 1 && d.Tienda.Unidades[antes].Bando == TeamId.Player, "no llega el fusilero de relevo");
            }
            finally { d.Liberar(); }
        }

        [Coherencia("COH-DOM-19")]
        static void DomIaContraIa()
        {
            var fallas = new List<string>();
            int ganadas = 0;
            for (int semilla = 1; semilla <= 10; semilla++)
            {
                var r = SimulacionDeDominio.Correr(semilla);
                if (!r.Termino || r.Segundos > 900f) fallas.Add($"semilla {semilla}: no termina ({r.Segundos:0} s, {r.PuntosJugador}-{r.PuntosEnemigo})");
                if (r.Capturas == 0 || r.Compras == 0 || r.Bajas == 0) fallas.Add($"semilla {semilla}: partida vacia");
                if (r.Ganador == TeamId.Player) ganadas++;
                Debug.Log($"[COH-DOM-19] semilla {semilla}: {r.Ganador} por {r.Motivo} en {r.Segundos:0} s, {r.PuntosJugador}-{r.PuntosEnemigo}, compras {r.Compras}, capturas {r.Capturas}");
            }
            Debug.Log($"[COH-DOM-19] el sur gana {ganadas} de 10");
            DomExigir(fallas.Count == 0, string.Join("; ", fallas));
        }

        // A01-05. Partidas enteras del piloto (sin nadie jugando) contra el comandante rival: Tools/Linux/espejos_rts.py --dominio <n> --guardar.
        [Coherencia("TOT-DOM-GANABLE Dominio se puede ganar: en FACIL casi siempre, y en NORMAL ni regalado ni imposible")]
        static List<string> DomGanable()
        {
            const string tabla = "Docs/FASE_TOTAL/dominio_partidas.tsv";
            var f = new List<string>();
            if (!System.IO.File.Exists(tabla)) { f.Add("falta " + tabla); return f; }
            var filas = new List<string[]>();
            var lineas = System.IO.File.ReadAllLines(tabla);
            for (int i = 2; i < lineas.Length; i++) if (lineas[i].Length > 0) filas.Add(lineas[i].Split('\t'));
            foreach (var (dificultad, nombre, minimo, maximo) in new[] { ("0", "FACIL", 0.8f, 1f), ("1", "NORMAL", 0.15f, 0.7f) })
            {
                var suyas = filas.FindAll(x => x[2] == dificultad);
                if (suyas.Count < 12) { f.Add($"{nombre}: {suyas.Count} partidas de 12"); continue; }
                float gana = suyas.FindAll(x => x[3] == "azul").Count / (float)suyas.Count;
                if (gana < minimo || gana > maximo) f.Add($"{nombre}: gana {gana:0%} de {suyas.Count} (se espera de {minimo:0%} a {maximo:0%})");
            }
            return f;
        }

        // Piloto sobre el director real: sin NavMesh, las unidades ordenadas se trasladan en linea recta.
        [Coherencia("COH-DOM-20")]
        static void DomPilotoJuegaUnaPartida()
        {
            var d = DomEscenario();
            try
            {
                var piloto = d.gameObject.AddComponent<PilotoDeDominio>();
                piloto.Enlazar(d);
                for (int i = 0; i < DominioDirector.TropaInicialDelRival; i++) DomSoldado(d, TeamId.Player, MapaDeDominio.Cuartel(TeamId.Player));
                for (int i = 0; i < 6000 && d.Tablero.Fase != FaseDePartida.Terminada; i++)
                {
                    d.TickPartida(DomPaso);
                    piloto.Tick(DomPaso);
                    foreach (var s in ActorRegistry.All)
                    {
                        if (s == null || !s.gameObject.activeInHierarchy) continue;
                        var p = d.DestinoDe(s);
                        if (p.HasValue && s.Health.IsAlive) s.transform.position = Vector3.MoveTowards(s.transform.position, p.Value + Vector3.up * 0.8f, 3.2f * DomPaso);
                    }
                    foreach (var v in Vehicle.Todos)
                    {
                        var p = d.DestinoDe(v);
                        if (p.HasValue) v.transform.position = Vector3.MoveTowards(v.transform.position, p.Value, 6f * DomPaso);
                    }
                }
                string resumen = $"banderas {piloto.BanderasTomadas}, compras {piloto.Compras} ({piloto.VehiculosComprados} vehiculos), ordenes {piloto.Ordenes}";
                Debug.Log("[COH-DOM-20] " + resumen);
                DomExigir(d.Tablero.Fase == FaseDePartida.Terminada, "la partida del piloto no termina; " + resumen);
                DomExigir(piloto.BanderasTomadas >= 2 && piloto.Compras >= 4 && piloto.VehiculosComprados >= 1 && piloto.Ordenes >= 6, resumen);
            }
            finally { d.Liberar(); }
        }

        // Mapa: banderas y cuarteles simetricos, caminos entre todos y paso de blindado de cada cuartel al centro.
        [Coherencia("COH-DOM-21")]
        static void DomMapaGenerado()
        {
            const string ruta = "Assets/_Project/Scenes/SC_Dominio.unity";
            DomExigir(System.IO.File.Exists(ruta), "falta SC_Dominio");
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            DominioDirector d = null;
            foreach (var raiz in escena.GetRootGameObjects()) if (d == null) d = raiz.GetComponentInChildren<DominioDirector>(true);
            DomExigir(d != null && d.banderas != null && d.banderas.Length == 5, "la escena no tiene el director de Dominio (regenerar con NivelesNuevosBuilder)");

            var solidos = new List<Transform>();
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var o in raiz.GetComponentsInChildren<SP.Presentation.ObstacleMarker>(true)) solidos.Add(o.transform);
            foreach (var a in solidos)
                DomExigir(solidos.Exists(b => (b.position - MapaDeDominio.Espejo(a.position)).sqrMagnitude <= 0.25f), $"{a.name} en {a.position} sin pieza espejo");

            var camino = new NavMeshPath();
            var puntos = new List<Vector3> { d.cuartelAliado.transform.position, d.cuartelEnemigo.transform.position };
            foreach (var b in d.banderas) puntos.Add(b.Posicion);
            foreach (var p in puntos)
                foreach (var q in puntos)
                    DomExigir(NavMesh.CalculatePath(p, q, NavMesh.AllAreas, camino) && camino.status == NavMeshPathStatus.PathComplete, $"sin camino de {p} a {q}");

            // Corredor de 6 m de ancho por el camino norte-sur.
            foreach (var o in solidos)
            {
                var r = o.GetComponent<Renderer>();
                if (r == null || Mathf.Abs(o.position.z) > MapaDeDominio.ZDeCuartel) continue;
                DomExigir(Mathf.Abs(o.position.x) - r.bounds.extents.x >= 3f, $"{o.name} tapa el camino central");
            }
        }
    }
}
