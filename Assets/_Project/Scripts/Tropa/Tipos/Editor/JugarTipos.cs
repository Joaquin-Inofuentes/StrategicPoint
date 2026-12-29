using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Rts;
using SP.Tropa;
using SP.Tropa.Tipos;
using UnityObject = UnityEngine.Object;

namespace SP.EditorTools
{
    // Juega los 50 tipos en Play y deja el registro que juzga UNI-TIPO-JUGADO (Docs/FASE_TOTAL/tipos_jugados.tsv):
    //   arena    cada uno en su escenario, con lo que solo su conducta logra
    //   dominio  comprados en la tienda por los dos bandos en una partida de Dominio en marcha, peleando por las banderas
    //   rts      entrenados en los edificios de una partida de RTS
    //   Tools/Linux/unity_cola.sh tipos -nographics -executeMethod SP.EditorTools.JugarTipos.Jugar -tiposjugar [-solo arena,dominio,rts]
    // El reloj corre a pasos fijos (mas rapido que el real). Una corrida parcial (-solo) no pisa el registro.
    public static class JugarTipos
    {
        public const string Registro = "Docs/FASE_TOTAL/tipos_jugados.tsv";
        public static readonly string[] Lugares = { "arena", "dominio", "rts" };
        const float Dt = 0.05f;
        static Stack<IEnumerator> pila;
        static int ultimoCuadro = -1, excepciones;
        static string primeraExcepcion = "";
        static readonly StringBuilder filas = new StringBuilder();

        // El codigo que hace a los tipos: si cambia, hay que volver a jugarlos.
        public static string Huella()
        {
            const string Raiz = "Assets/_Project/Scripts/";
            var texto = new StringBuilder();
            foreach (var f in Directory.GetFiles(Raiz + "Tropa", "*.cs", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/')).Where(f => !f.Contains("/Editor/")).OrderBy(f => f, StringComparer.Ordinal))
                texto.Append(File.ReadAllText(f).Replace("\r", ""));
            using (var md5 = MD5.Create()) return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(texto.ToString()))).Replace("-", "").ToLowerInvariant();
        }

        public static void Jugar()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        static string Argumento(string cual)
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, cual);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }
        static bool Toca(string lugar) => Argumento("-solo") == null || Argumento("-solo").Split(',').Contains(lugar);

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-tiposjugar") >= 0) EditorApplication.update += Avanzar;
        }

        static void Avanzar()
        {
            if (!EditorApplication.isPlaying || Time.frameCount < 3) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            foreach (var camara in Camera.allCameras) camara.enabled = false;   // sin dibujar: ninguna regla depende de eso
            if (pila == null)
            {
                Application.logMessageReceived += AlRegistrar;
                pila = new Stack<IEnumerator>(); pila.Push(Recorrido());
            }
            try
            {
                var actual = pila.Peek();
                if (!actual.MoveNext()) { pila.Pop(); return; }
                if (actual.Current is IEnumerator otro) pila.Push(otro);
            }
            catch (Exception e) { Debug.LogException(e); pila.Pop(); }
        }

        static void AlRegistrar(string texto, string traza, LogType tipo)
        {
            if (tipo != LogType.Exception && tipo != LogType.Assert) return;
            if (traza.Contains("UnityEditor.Search.")) return;   // el buscador del Editor, no el juego
            if (excepciones++ == 0) primeraExcepcion = (texto + " @ " + traza).Replace('\n', ' ').Replace('\t', ' ');
        }

        static void Anotar(string donde, FichaDeTropa t, bool ok, string detalle)
        {
            filas.Append($"{donde}\t{t.Clase}\t{(ok ? "OK" : "FALLA")}\t{detalle.Replace('\t', ' ')}\n");
            Debug.Log($"[JugarTipos] {donde} {t.Clase} {(ok ? "OK" : "FALLA")} {detalle}");
        }

        static IEnumerator Recorrido()
        {
            Time.captureDeltaTime = Dt;
            Application.runInBackground = true;
            if (Toca("arena")) yield return Arenas();
            if (Toca("dominio")) yield return Dominio();
            if (Toca("horda")) yield return Horda();
            if (Toca("rts")) yield return Rts();
            Debug.Log($"[JugarTipos] fin, excepciones {excepciones} {primeraExcepcion}\n{filas}");
            if (Argumento("-solo") == null)
                File.WriteAllText(Registro, "# huella\t" + Huella() + "\n# lugar\ttipo\tresultado\tmedido\n" + filas + "# excepciones\t" + excepciones + (excepciones > 0 ? "\t" + primeraExcepcion : "") + "\n");
            EditorApplication.update -= Avanzar;
            EditorApplication.Exit(excepciones == 0 && !filas.ToString().Contains("\tFALLA\t") ? 0 : 1);
        }

        // ------------------------------------------------------------ arena
        static IEnumerator Arenas()
        {
            foreach (var t in CatalogoDeTropa.Tipos)
            {
                var escena = SceneManager.CreateScene("Arena_" + t.Clase);
                var previa = SceneManager.GetActiveScene();
                SceneManager.SetActiveScene(escena);
                var baja = SceneManager.UnloadSceneAsync(previa);
                while (baja != null && !baja.isDone) yield return null;
                ActorRegistry.Clear(); ObrasDeTropa.Limpiar(); Coberturas.Registrar();
                new GameObject("Luz").AddComponent<Light>().type = LightType.Directional;
                new GameObject("Simulacion").AddComponent<SP.Ai.WorldSimulationDriver>();
                var suelo = new SueloDeArena(new GameObject("Suelo").transform, Vector3.zero, 100f, new Color(0.3f, 0.3f, 0.27f));
                var pool = new GameObject("Proyectiles").AddComponent<ProjectilePool>();
                pool.Configure(BancoDeTipos.Prefab(BancoDeTipos.Bala).GetComponent<Projectile>(), 40);
                var arena = new Arena(Vector3.zero, BancoDeTipos.Prefab(BancoDeTipos.Aliado), BancoDeTipos.Prefab(BancoDeTipos.Enemigo));
                UnityEngine.Random.InitState(12345);
                var hecho = BancoDeTipos.HechoDe(t.Clase);
                arena.PonerSujeto(t.Clase);
                hecho.Montar(arena);
                int antes = excepciones;
                yield return null;
                // En Play el juego avanza solo (WorldSimulationDriver y los proyectiles): aca solo se mueve el escenario y se mira.
                bool ok = false; float segundos = 0f;
                while (segundos < hecho.Segundos && !ok)
                {
                    arena.Avanzar(Time.deltaTime);
                    yield return null;
                    segundos += Time.deltaTime;
                    hecho.Paso(arena, Time.deltaTime);
                    ok = hecho.Cumplido(arena);
                }
                var piel = arena.Sujeto.GetComponentInChildren<SkinnedMeshRenderer>(true);
                bool original = piel != null && piel.sharedMesh == Resources.Load<Mesh>("Soldados/Mesh_" + t.Malla);
                Anotar("arena", t, ok && original && excepciones == antes, $"{segundos:0.0}s {hecho.Detalle(arena)} malla={(piel != null ? piel.sharedMesh.name : "-")}");
                arena.Desmontar(); suelo.Quitar();
            }
        }

        static IEnumerator Cargar(string escena)
        {
            SceneManager.LoadScene(escena);
            for (int i = 0; i < 5; i++) yield return null;
        }

        // El estado en que cada tipo esta haciendo lo que solo el hace (no caminar, esperar ni tirar como cualquiera).
        public static readonly Dictionary<ClaseDeTropa, string[]> LoSuyo = new Dictionary<ClaseDeTropa, string[]>
        {
            { ClaseDeTropa.AmetralladorPesado, new[] { "barriendo" } }, { ClaseDeTropa.Morterista, new[] { "bombardeando" } }, { ClaseDeTropa.Antitanque, new[] { "reubicandose" } },
            { ClaseDeTropa.GranaderoRotativo, new[] { "descargando" } }, { ClaseDeTropa.ObservadorDeArtilleria, new[] { "pidiendo_fuego" } }, { ClaseDeTropa.FusileroDeSalto, new[] { "saltando", "cubriendo" } },
            { ClaseDeTropa.GranaderoDeMano, new[] { "cocinando" } }, { ClaseDeTropa.Brechero, new[] { "embistiendo", "escopetazo" } }, { ClaseDeTropa.TiradorDesignado, new[] { "rematando" } },
            { ClaseDeTropa.AmetralladorLigero, new[] { "barriendo en marcha" } }, { ClaseDeTropa.LanzacohetesMultiple, new[] { "andanada" } }, { ClaseDeTropa.Rastreador, new[] { "senalando" } },
            { ClaseDeTropa.TiradorDeNido, new[] { "reptando_a_otro_nido" } }, { ClaseDeTropa.Telemetrista, new[] { "midiendo" } }, { ClaseDeTropa.ComandoNocturno, new[] { "tensando", "acercandose_por_la_espalda" } },
            { ClaseDeTropa.Paracaidista, new[] { "cayendo" } }, { ClaseDeTropa.Machetero, new[] { "tajando" } }, { ClaseDeTropa.Minador, new[] { "sembrando" } }, { ClaseDeTropa.Desminador, new[] { "desactivando" } },
            { ClaseDeTropa.Demoledor, new[] { "colocando", "detonando" } }, { ClaseDeTropa.Fortificador, new[] { "apilando" } }, { ClaseDeTropa.Mecanico, new[] { "ajustando" } }, { ClaseDeTropa.Lanzallamas, new[] { "rociando" } },
            { ClaseDeTropa.Paramedico, new[] { "transfundiendo" } }, { ClaseDeTropa.Camillero, new[] { "arrastrando" } }, { ClaseDeTropa.Municionero, new[] { "repartiendo" } }, { ClaseDeTropa.Radiooperador, new[] { "transmitiendo" } },
            { ClaseDeTropa.Abastecedor, new[] { "descargando" } }, { ClaseDeTropa.Teniente, new[] { "foco_ordenado" } }, { ClaseDeTropa.Sargento, new[] { "sosteniendo_linea", "arengando" } }, { ClaseDeTropa.Abanderado, new[] { "ondeando" } },
            { ClaseDeTropa.PoliciaMilitar, new[] { "alto", "a_porrazos" } }, { ClaseDeTropa.Mensajero, new[] { "entregando" } }, { ClaseDeTropa.OperadorDeDron, new[] { "marcando", "soltando_carga" } },
            { ClaseDeTropa.EscuderoDePaves, new[] { "cubriendo" } }, { ClaseDeTropa.GuiaDePerro, new[] { "guiando", "cubriendo_al_perro" } }, { ClaseDeTropa.Descontaminador, new[] { "descontaminando", "cegando" } },
            { ClaseDeTropa.CazadorDeTanques, new[] { "estocada" } }, { ClaseDeTropa.GuardiaDeElite, new[] { "defendiendo", "de_guardia" } }, { ClaseDeTropa.Interrogador, new[] { "deslumbrando", "interrogando" } },
            { ClaseDeTropa.Tanquista, new[] { "colgando" } }, { ClaseDeTropa.PilotoDerribado, new[] { "lanzando_bengala" } }, { ClaseDeTropa.ArtilleroDeAfuste, new[] { "barriendo_sector", "guardando_sector" } },
            { ClaseDeTropa.LanzadorDeCarga, new[] { "catapultando" } }, { ClaseDeTropa.VecinoArmado, new[] { "en_turba" } }, { ClaseDeTropa.Guerrillero, new[] { "tendiendo" } }, { ClaseDeTropa.Mercenario, new[] { "cobrando" } },
            { ClaseDeTropa.Saboteador, new[] { "cortando", "quieto_como_barril" } }, { ClaseDeTropa.Centinela, new[] { "tocando_alarma" } }, { ClaseDeTropa.Recluta, new[] { "imitando" } },
        };
        static bool HizoLoSuyo(ClaseDeTropa c, string estados) => estados != null && estados.Split(',').Any(e => LoSuyo[c].Contains(e));

        static bool ModeloOriginal(Soldier s, FichaDeTropa t)
        {
            var piel = s.GetComponentInChildren<SkinnedMeshRenderer>(true);
            return piel != null && piel.sharedMesh == Resources.Load<Mesh>("Soldados/Mesh_" + t.Malla);
        }

        // ------------------------------------------------------------ dominio
        // Tandas: cuatro tipos por bando que se compran en la tienda y van a la misma bandera; al terminar la tanda caen y dejan el cupo.
        static IEnumerator Dominio()
        {
            yield return Cargar("SC_Dominio");
            var d = UnityObject.FindAnyObjectByType<DominioDirector>();
            var rival = d.GetComponent<ComandanteIA>();
            if (rival != null) rival.enabled = false;   // compra el recorrido, no el comandante
            var tipos = CatalogoDeTropa.Tipos;
            const int PorBando = 4;
            var centro = d.PosicionDe(ReglasDeDominio.BanderaC);
            for (int desde = 0; desde < tipos.Count; desde += PorBando * 2)
            {
                Vaciar(d);
                yield return null;
                // Siempre hay linea comun de los dos lados: a quien curar, cubrir, marcar o atacar.
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                    for (int i = 0; i < 3; i++) d.Tienda.Regalar(bando, TipoDeCompra.Fusilero, centro, Lugar(centro, bando, i, 16f));
                var comprados = new List<(FichaDeTropa t, TeamId bando)>();
                for (int i = 0; i < PorBando * 2 && desde + i < tipos.Count; i++)
                {
                    var t = tipos[desde + i]; var bando = i % 2 == 0 ? TeamId.Player : TeamId.Enemy;
                    for (int k = 0; k < 4000 && d.Economia.Creditos(bando) < t.Valor; k++) d.Economia.PremiarBaja(bando, TipoDeBaja.Vehiculo);
                    var r = d.Tienda.Comprar(bando, CatalogoDeUnidades.De(t.Clase), centro);
                    if (r == ResultadoDeCompra.Ok) comprados.Add((t, bando)); else Anotar("dominio", t, false, "compra: " + r);
                }
                // Un vehiculo por bando: a quien romper, reparar o blindar.
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                {
                    var v = d.Tienda.Regalar(bando, TipoDeCompra.VehiculoLigero, centro);
                    if (v != null) v.Vehiculo.transform.position = Lugar(centro, bando, 9, 20f) + Vector3.up * 0.6f;
                }
                var cuerpos = new Dictionary<ClaseDeTropa, Soldier>();
                var medido = new Dictionary<ClaseDeTropa, (int decisiones, string estados)>();
                var vistos = new HashSet<int>();
                float recompra = 10f;
                for (float s = 0f; s < 75f; s += Time.deltaTime)
                {
                    int n = 0;
                    foreach (var u in d.Tienda.Unidades)
                    {
                        if (u.Soldado == null || CatalogoDeTropa.De(u.Soldado.Clase).Tipo == null) continue;
                        var c = u.Soldado.Clase; n++;
                        if (vistos.Add(u.Soldado.Id))
                        {
                            cuerpos[c] = u.Soldado;
                            u.Soldado.transform.position = Lugar(centro, u.Bando, 3 + n, 18f) + Vector3.up * SoldierMotor.PivoteSobrePiso;   // el viaje desde el cuartel no se mide
                            u.Soldado.Brain.ReactivarNavegacion();
                        }
                        var v = SoldadoDeTipo.De(u.Soldado);
                        if (v == null || cuerpos[c] != u.Soldado) continue;
                        medido.TryGetValue(c, out var m);
                        if (!HizoLoSuyo(c, m.estados)) medido[c] = (Mathf.Max(m.decisiones, v.Conducta.Decisiones), string.Join(",", v.Conducta.Vistos));
                    }
                    if (medido.Count == comprados.Count && medido.All(m => HizoLoSuyo(m.Key, m.Value.estados))) break;
                    // Al que cayo sin llegar a hacer lo suyo se lo vuelve a comprar, como haria cualquiera; y no falta linea comun.
                    if (s > recompra)
                    {
                        recompra = s + 8f;
                        foreach (var (t, bando) in comprados)
                            if (cuerpos.TryGetValue(t.Clase, out var c) && (c == null || c.Clase != t.Clase || !c.Health.IsAlive) && !HizoLoSuyo(t.Clase, medido.TryGetValue(t.Clase, out var m) ? m.estados : null))
                                d.Tienda.Regalar(bando, CatalogoDeUnidades.De(t.Clase), centro, Lugar(centro, bando, 4, 18f));
                        foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                            if (d.Tienda.Unidades.Count(u => u.Bando == bando && u.Tipo == TipoDeCompra.Fusilero && u.Viva) < 3) d.Tienda.Regalar(bando, TipoDeCompra.Fusilero, centro, Lugar(centro, bando, 1, 16f));
                    }
                    yield return null;
                }
                foreach (var (t, bando) in comprados)
                {
                    if (!cuerpos.TryGetValue(t.Clase, out var s)) { Anotar("dominio", t, false, "no llego"); continue; }
                    medido.TryGetValue(t.Clase, out var m);
                    Anotar("dominio", t, m.decisiones > 0 && ModeloOriginal(s, t), $"{bando} mando {m.decisiones} cuadros, lo suyo={(HizoLoSuyo(t.Clase, m.estados) ? "SI" : "NO")}: {m.estados}");
                }
            }
        }

        static Vector3 Lugar(Vector3 centro, TeamId bando, int i, float lejos)
        {
            float lado = bando == TeamId.Player ? -1f : 1f;
            var p = centro + new Vector3(((i % 5) - 2) * 3f, 0f, lado * (lejos * 0.5f + (i / 5) * 3f));
            return UnityEngine.AI.NavMesh.SamplePosition(p, out var h, 8f, UnityEngine.AI.NavMesh.AllAreas) ? h.position : p;
        }

        static void Vaciar(DominioDirector d)
        {
            foreach (var s in d.Tienda.Unidades.Select(u => u.Soldado).ToList())   // copia: retirar a uno puede sacar a otros de la lista
            {
                if (s == null) continue;
                d.Tienda.Olvidar(s);
                FabricaDeSoldados.Retirar(s);
            }
        }

        // ------------------------------------------------------------ horda
        // La misma tienda contra infectados: se compran los 50 de a ocho y tienen que pelear con su conducta.
        static IEnumerator Horda()
        {
            SP.Horda.HordaActiva.Elegir("SC_Dominio");
            yield return Cargar("SC_Dominio");
            var d = SP.Horda.HordaDirector.Activo;
            if (d == null) { foreach (var t in CatalogoDeTropa.Tipos) Anotar("horda", t, false, "no arranco la horda"); yield break; }
            var tipos = CatalogoDeTropa.Tipos;
            const int Tanda = 8;
            var centro = d.PosicionDe(ReglasDeDominio.BanderaA);
            for (int desde = 0; desde < tipos.Count; desde += Tanda)
            {
                Vaciar(d);
                yield return null;
                var comprados = new List<FichaDeTropa>();
                for (int i = desde; i < desde + Tanda && i < tipos.Count; i++)
                {
                    d.Economia.Subsidiar(TeamId.Player, tipos[i].Valor);
                    var r = d.Tienda.Comprar(TeamId.Player, CatalogoDeUnidades.De(tipos[i].Clase), centro);
                    if (r == ResultadoDeCompra.Ok) comprados.Add(tipos[i]); else Anotar("horda", tipos[i], false, "compra: " + r);
                }
                var medido = new Dictionary<ClaseDeTropa, int>();
                var original = new Dictionary<ClaseDeTropa, bool>();
                var vistos = new HashSet<int>();
                float infectado = 0f;
                for (float s = 0f; s < 60f && !(medido.Count == comprados.Count && medido.Values.All(n => n > 20)); s += Time.deltaTime)
                {
                    int k = 0;
                    foreach (var u in d.Tienda.Unidades)
                    {
                        if (u.Soldado == null || CatalogoDeTropa.De(u.Soldado.Clase).Tipo == null) continue;
                        k++;
                        var c = u.Soldado.Clase; var v = SoldadoDeTipo.De(u.Soldado);
                        if (vistos.Add(u.Soldado.Id))
                        {
                            u.Soldado.transform.position = Lugar(centro, TeamId.Player, k, 6f) + Vector3.up * SoldierMotor.PivoteSobrePiso;
                            u.Soldado.Brain.ReactivarNavegacion();
                            original[c] = ModeloOriginal(u.Soldado, CatalogoDeTropa.De(c));
                        }
                        if (v != null) medido[c] = Mathf.Max(medido.TryGetValue(c, out var n) ? n : 0, v.Conducta.Decisiones);
                    }
                    if ((infectado -= Time.deltaTime) <= 0f && vistos.Count > 0)
                    {
                        infectado = 3f;
                        if (UnityObject.FindObjectsByType<SP.Horda.EnemigoInfectado>(FindObjectsInactive.Exclude).Count(e => !e.Muerto) < 5) d.Aparecer(SP.Horda.EspecieDeInfectado.Salado, Lugar(centro, TeamId.Enemy, vistos.Count % 5, 34f));
                    }
                    yield return null;
                }
                foreach (var t in comprados)
                {
                    medido.TryGetValue(t.Clase, out var n);
                    Anotar("horda", t, n > 0 && original.TryGetValue(t.Clase, out var o) && o, original.ContainsKey(t.Clase) ? $"mando {n} cuadros" : "no llego");
                }
            }
            SP.Horda.HordaActiva.Elegir(null);
        }

        // ------------------------------------------------------------ rts
        static IEnumerator Rts()
        {
            RtsAjustes.Mapa = 0; RtsAjustes.Dificultad = 0;
            yield return Cargar("SC_RTS");
            var d = UnityObject.FindAnyObjectByType<RtsControles>().Director;
            d.Comandantes.Clear();   // el rival no construye ni ataca: si gana la partida, el juego pausa a todos
            var yo = d.Vista; var b = d.Bando(yo);
            var ayuda = new RtsIA(d, yo, 1);
            foreach (var e in new[] { TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal, TipoDeEdificio.Fabrica })
                if (d.Buscar(yo, e) == null) d.CrearEdificio(yo, e, ayuda.Sitio(e, 6f) ?? Vector3.zero, true);
            var faltan = CatalogoDeTropa.Tipos.ToList();
            var pedidos = new Dictionary<ClaseDeTropa, float>();
            var mirando = new Dictionary<ClaseDeTropa, RtsUnidad>();
            float rival = 0f;
            var medido = new Dictionary<ClaseDeTropa, int>();
            for (float s = 0f; s < 600f && medido.Values.Count(n => n > 40) < CatalogoDeTropa.Tipos.Count; s += Time.deltaTime)
            {
                b.Chatarra = b.Combustible = 9999;
                foreach (var t in faltan.ToArray())
                {
                    var e = d.Buscar(yo, RtsCatalogo.ProductorDe(t.Familia));
                    if (e == null || e.Cola.Count >= 1 || d.CupoTotal(yo) - d.CupoUsado(yo) < 2 && mirando.Count > 0) continue;
                    if (d.Entrenar(e, RtsCatalogo.De(t.Clase))) { faltan.Remove(t); pedidos[t.Clase] = s; }
                }
                // Unos rivales comunes enfrente, para que haya con quien.
                if ((rival -= Time.deltaTime) <= 0f)
                {
                    rival = 4f;
                    foreach (var tipo in new[] { TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal, TipoDeEdificio.Fabrica })
                        if (d.Buscar(yo, tipo) == null) d.CrearEdificio(yo, tipo, ayuda.Sitio(tipo, 6f) ?? d.Mapa.Bases[(int)yo], true);
                    var cuartel = d.Mapa.Bases[(int)yo];
                    if (d.Unidades.Count(u => u.Bando != yo && u.Viva && (u.Posicion - cuartel).sqrMagnitude < 900f) < 2)
                        d.CrearUnidad(RtsDirector.Rival(yo), TipoDeUnidad.Fusilero, cuartel + (-cuartel).normalized * 20f);
                }
                foreach (var u in d.Unidades.ToArray())
                {
                    if (u.Bando != yo || u.Soldado == null || CatalogoDeTropa.De(u.Soldado.Clase).Tipo == null) continue;
                    var c = u.Soldado.Clase; var v = SoldadoDeTipo.De(u.Soldado);
                    if (!mirando.ContainsKey(c)) mirando[c] = u;
                    if (v != null) medido[c] = Mathf.Max(medido.TryGetValue(c, out var n) ? n : 0, v.Conducta.Decisiones);
                    // Ya se lo vio trabajar (o se le dio tiempo): deja el cupo para los que faltan.
                    if (medido.TryGetValue(c, out var hechas) && hechas > 40 || s - pedidos[c] > 60f)
                    {
                        if (!ModeloOriginal(u.Soldado, CatalogoDeTropa.De(c))) medido[c] = -99999;
                        u.Soldado.Health.TakeDamage(100000, -1); u.Soldado.Health.MorirDeVerdad();
                    }
                }
                yield return null;
            }
            foreach (var t in CatalogoDeTropa.Tipos)
            {
                bool salio = mirando.ContainsKey(t.Clase); medido.TryGetValue(t.Clase, out var n);
                Anotar("rts", t, salio && n > 0, salio ? $"entrenado en {RtsCatalogo.ProductorDe(t.Familia)}, mando {n} cuadros" : "no salio del edificio");
            }
        }
    }
}
