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
    //   horda    comprados en la misma tienda contra infectados
    //   XVFB=1 Tools/Linux/unity_cola.sh tipos -executeMethod SP.EditorTools.JugarTipos.Jugar -tiposjugar [-solo arena,dominio,horda,rts] [-desdecero] [-encalma: Dominio solo con las tandas en calma]
    // Con pantalla virtual: con -nographics el Editor cae (SIGSEGV) en SC_Dominio. El reloj corre a pasos fijos (mas rapido que el real).
    // El registro se escribe a cada paso: si el Editor cae, la misma orden sigue con los que no tienen fila. Una FALLA queda anotada y no se
    // reintenta (reintentar hasta que salga seria esconder el azar): para volver a jugar todo, -desdecero u otra version de Tropa.
    public static class JugarTipos
    {
        public const string Registro = "Docs/FASE_TOTAL/tipos_jugados.tsv";
        public static readonly string[] Lugares = { "arena", "dominio", "horda", "rts" };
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
            if (SeColgo()) return;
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
            if (excepciones == 1) Guardar();
        }

        // Lo que ya tiene fila de esta misma version no se repite.
        static readonly HashSet<string> jugados = new HashSet<string>(), terminados = new HashSet<string>();
        static int arranques = 1;
        static List<FichaDeTropa> Pendientes(string donde) => CatalogoDeTropa.Tipos.Where(t => !jugados.Contains(donde + "\t" + t.Clase)).ToList();

        static void Retomar()
        {
            if (Environment.GetCommandLineArgs().Contains("-desdecero") || !File.Exists(Registro)) return;
            var l = File.ReadAllLines(Registro);
            if (l.Length == 0 || l[0] != "# huella\t" + Huella()) return;
            foreach (var x in l.Skip(1))
            {
                var c = x.Split('\t');
                if (c[0] == "# excepciones") { excepciones = int.Parse(c[1]); if (c.Length > 2) primeraExcepcion = c[2]; }
                else if (c[0] == "# arranques") arranques = int.Parse(c[1]) + 1;
                else if (c[0] == "# termino") terminados.Add(c[1]);
                else if (!x.StartsWith("#") && c.Length > 3) { jugados.Add(c[0] + "\t" + c[1]); filas.Append(x + "\n"); }
            }
        }

        static void Guardar()
        {
            File.WriteAllText(Registro, "# huella\t" + Huella() + "\n# lugar\ttipo\tresultado\tmedido\n" + filas + string.Concat(Lugares.Where(terminados.Contains).Select(x => "# termino\t" + x + "\n"))
                + "# arranques\t" + arranques + "\n# excepciones\t" + excepciones + (excepciones > 0 ? "\t" + primeraExcepcion : "") + "\n");
        }

        static void Anotar(string donde, FichaDeTropa t, bool ok, string detalle)
        {
            jugados.Add(donde + "\t" + t.Clase);
            filas.Append($"{donde}\t{t.Clase}\t{(ok ? "OK" : "FALLA")}\t{detalle.Replace('\t', ' ')}\n");
            Guardar();
            Debug.Log($"[JugarTipos] {donde} {t.Clase} {(ok ? "OK" : "FALLA")} {detalle}");
        }

        static IEnumerator Recorrido()
        {
            Time.captureDeltaTime = Dt;
            Application.runInBackground = true;
            Retomar();
            Guardar();
            foreach (var (lugar, jugar) in new (string, Func<IEnumerator>)[] { ("arena", Arenas), ("dominio", Dominio), ("horda", Horda), ("rts", Rts) })
            {
                if (!Toca(lugar)) continue;
                lugarActual = lugar; desdeLugar = ultimoMovimiento = EditorApplication.timeSinceStartup;
                if (Pendientes(lugar).Count > 0) yield return jugar();
                lugarActual = null;
                if (Pendientes(lugar).Count == 0) terminados.Add(lugar);
                Guardar();
            }
            Debug.Log($"[JugarTipos] fin, excepciones {excepciones} {primeraExcepcion}\n{filas}");
            EditorApplication.update -= Avanzar;
            EditorApplication.Exit(excepciones == 0 && !filas.ToString().Contains("\tFALLA\t") ? 0 : 1);
        }

        // ------------------------------------------------------------ arena
        static IEnumerator Arenas()
        {
            foreach (var t in Pendientes("arena"))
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

        // La escuadra que ya estaba en la escena no se mide: si cae entera, la partida se pierde y se pausa.
        static readonly HashSet<Soldier> deLaEscena = new HashSet<Soldier>();
        static void Aguantar(Vector3? cerca = null)
        {
            int puesto = 0;
            deLaEscena.Clear();
            foreach (var s in ActorRegistry.All) if (s != null && s.Health != null && s.Health.IsAlive && SoldadoDeTipo.De(s) == null) deLaEscena.Add(s);
            // Y no pelea: invulnerable y tirando inclinaria la pelea hacia un bando.
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Team == TeamId.Player && s.Health != null && SoldadoDeTipo.De(s) == null)
                {
                    s.Health.FiltroDeDano = (cantidad, atacante, cabeza) => 0;
                    if (s.Brain != null) { s.Brain.Pasivo = true; s.Brain.Quieto = true; }
                    // Quien juega esta con su tropa: los reclutas propios vuelven a su lider, y en la base los sacaba de la pelea.
                    if (cerca.HasValue) { s.transform.position = Lugar(cerca.Value, TeamId.Player, puesto++, 26f) + Vector3.up * SoldierMotor.PivoteSobrePiso; if (s.Brain != null) s.Brain.ReactivarNavegacion(); }
                }
        }

        // Nadie espera para siempre: si el juego queda en pausa o un lugar pasa de su tope, los que faltan quedan en FALLA con el motivo y se sale.
        const double TopePorLugar = 600, TopeEnPausa = 20;
        static string lugarActual;
        static double desdeLugar, ultimoMovimiento; static float ultimoTiempo = -1f;
        static bool SeColgo()
        {
            double ahora = EditorApplication.timeSinceStartup;
            if (Time.time != ultimoTiempo) { ultimoTiempo = Time.time; ultimoMovimiento = ahora; }
            if (lugarActual == null) return false;
            string por = ahora - ultimoMovimiento > TopeEnPausa ? "el juego quedo en pausa (termino la partida)" : ahora - desdeLugar > TopePorLugar ? $"paso el tope de {TopePorLugar:0} s" : null;
            if (por == null) return false;
            foreach (var t in Pendientes(lugarActual)) Anotar(lugarActual, t, false, por);
            Debug.LogError($"[JugarTipos] {lugarActual}: {por}");
            EditorApplication.update -= Avanzar;
            EditorApplication.Exit(1);
            return true;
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
            // Antes del Start del director: despues de arrancar habria que rehacer la partida.
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> sinFinal = (_, __) => UnityObject.FindAnyObjectByType<DominioDirector>().Configurar(int.MaxValue / 4, 1e9f);
            SceneManager.sceneLoaded += sinFinal;
            yield return Cargar("SC_Dominio");
            SceneManager.sceneLoaded -= sinFinal;
            var d = UnityObject.FindAnyObjectByType<DominioDirector>();
            var rival = d.GetComponent<ComandanteIA>();
            if (rival != null) rival.enabled = false;   // compra el recorrido, no el comandante
            // La partida no puede terminar por puntos ni por reloj mientras se juegan los 50: al terminar, el juego se pausa. Las banderas siguen.
            if (d.Tablero.Meta < int.MaxValue / 4) throw new InvalidOperationException("la partida de prueba quedo con meta de puntos");
            const int PorBando = 4;
            var centro = d.PosicionDe(ReglasDeDominio.BanderaC);
            Aguantar(centro);
            // Lo que hace cada uno depende de como se de la pelea: al que no le toco, se lo vuelve a comprar en otra tanda (hasta cuatro).
            const int Rondas = 4, RondaEnCalma = 3;
            var medido = new Dictionary<ClaseDeTropa, (int decisiones, string estados)>();
            var original = new Dictionary<ClaseDeTropa, bool>();
            IReadOnlyList<FichaDeTropa> tipos = Pendientes("dominio");
            for (int ronda = Environment.GetCommandLineArgs().Contains("-encalma") ? RondaEnCalma : 1; ronda <= Rondas && tipos.Count > 0; ronda++)
            {
            bool ultima = ronda == Rondas, calma = ronda == RondaEnCalma;
            int lote = calma ? 1 : PorBando * 2;   // en calma, de a uno: el otro tipo tambien tira
            var faltan = new List<FichaDeTropa>();
            for (int desde = 0; desde < tipos.Count; desde += lote)
            {
                Vaciar(d);
                yield return null;
                // Las banderas de atras, repartidas: el cupo de tropa sale de ellas y tiene que alcanzar en los dos bandos.
                foreach (var (bandera, dueno) in new[] { (ReglasDeDominio.BanderaA, TeamId.Player), (ReglasDeDominio.BanderaB, TeamId.Player), (ReglasDeDominio.BanderaD, TeamId.Enemy), (ReglasDeDominio.BanderaE, TeamId.Enemy) })
                    d.Tablero.FijarDueno(bandera, dueno);
                // Siempre hay linea comun de los dos lados: a quien curar, cubrir, marcar o atacar.
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                    for (int i = 0; i < 3; i++) d.Tienda.Regalar(bando, TipoDeCompra.Fusilero, centro, Lugar(centro, bando, i, 16f));
                var comprados = new List<(FichaDeTropa t, TeamId bando)>();
                // El Desminador primero: es el unico que no puede pasarse al otro bando si no queda cupo.
                var tanda = tipos.Skip(desde).Take(lote).OrderBy(t => t.Clase == ClaseDeTropa.Desminador ? 0 : 1).ToList();
                for (int i = 0; i < tanda.Count; i++)
                {
                    var t = tanda[i]; // Las minas del Zapador son siempre del rival: el Desminador juega del lado propio.
                    var bando = (i + ronda) % 2 == 1 || t.Clase == ClaseDeTropa.Desminador ? TeamId.Player : TeamId.Enemy;
                    for (int k = 0; k < 4000 && d.Economia.Creditos(bando) < t.Valor; k++) d.Economia.PremiarBaja(bando, TipoDeBaja.Vehiculo);
                    var r = d.Tienda.Comprar(bando, CatalogoDeUnidades.De(t.Clase), centro);
                    if (r == ResultadoDeCompra.TopeDeSoldados && t.Clase != ClaseDeTropa.Desminador)   // el cupo depende de las banderas: si a un bando no le entra, lo compra el otro
                    {
                        bando = bando == TeamId.Player ? TeamId.Enemy : TeamId.Player;
                        for (int k = 0; k < 4000 && d.Economia.Creditos(bando) < t.Valor; k++) d.Economia.PremiarBaja(bando, TipoDeBaja.Vehiculo);
                        r = d.Tienda.Comprar(bando, CatalogoDeUnidades.De(t.Clase), centro);
                    }
                    if (r == ResultadoDeCompra.Ok) comprados.Add((t, bando)); else if (ultima) Anotar("dominio", t, false, "compra: " + r); else faltan.Add(t);
                }
                Vehiculos(d, centro, calma);
                var cuerpos = new Dictionary<ClaseDeTropa, Soldier>();
                var vistos = new HashSet<int>();
                float recompra = 10f, proximoVehiculo = 0f;
                for (float s = 0f; s < (calma ? 40f : 75f); s += Time.deltaTime)
                {
                    int n = 0;
                    foreach (var u in d.Tienda.Unidades)
                    {
                        // Tres tandas son a pelea abierta. En la otra la linea comun del rival no tira, para el que en dos no llego vivo a hacer lo suyo: se mide si lo hace, no si sobrevive.
                        if (u.Tipo == TipoDeCompra.Fusilero && u.Soldado != null && u.Soldado.Brain != null) u.Soldado.Brain.Pasivo = calma && comprados.Any(x => x.bando != u.Bando);
                        if (u.Soldado == null || CatalogoDeTropa.De(u.Soldado.Clase).Tipo == null) continue;
                        var c = u.Soldado.Clase; n++;
                        // El cuerpo se reusa: tambien es nuevo el que vuelve con otro tipo o tras una recompra.
                        if (u.Soldado.Health.IsAlive && (vistos.Add(u.Soldado.Id) || !cuerpos.TryGetValue(c, out var antes) || antes != u.Soldado))
                        {
                            cuerpos[c] = u.Soldado; original[c] = ModeloOriginal(u.Soldado, CatalogoDeTropa.De(c));
                            bool atras = Array.IndexOf(DeRetaguardia, c) >= 0;
                            u.Soldado.transform.position = (c == ClaseDeTropa.Desminador ? Lugar(d.PosicionDe(ReglasDeDominio.BanderaA), u.Bando, n, 6f) : atras ? Lugar(centro, u.Bando, 20 + n % 5, c == ClaseDeTropa.TiradorDeNido ? 50f : 22f) : Lugar(centro, u.Bando, 3 + n, 18f)) + Vector3.up * SoldierMotor.PivoteSobrePiso;   // el viaje desde el cuartel no se mide
                            u.Soldado.Brain.ReactivarNavegacion();
                            if (calma) u.Soldado.Brain.CancelOrder();   // ya en su puesto: con una orden de marcha o de seguir pendiente manda la orden, y sin tiros nadie la interrumpe
                            // El campo minado esta en la base propia: desactiva sin el rival encima, que es cuando lo hace.
                            if (c == ClaseDeTropa.Desminador) Minas(u.Soldado.transform.position);
                            if (c == ClaseDeTropa.PilotoDerribado) u.Soldado.Health.TakeDamage(u.Soldado.Health.MaxHealth * 13 / 20, -1);   // cayo con su aparato: llega malherido (cerca de una bandera propia se cura solo)
                            // Un tiro en la cabeza del bando propio mata al rival de una: con eso lo que se mide es la suerte. Pega doble, pero no mata.
                            u.Soldado.Health.CapasDeCabeza = 999;
                        }
                        var v = SoldadoDeTipo.De(u.Soldado);
                        if (v == null || !cuerpos.TryGetValue(c, out var actual) || actual != u.Soldado) continue;
                        Seguir(u.Soldado, v, u.Bando);
                        medido.TryGetValue(c, out var m);
                        // Curado por la bandera ya no es un derribado: sigue malherido hasta que tire la bengala.
                        if (c == ClaseDeTropa.PilotoDerribado && u.Soldado.Health.IsAlive && u.Soldado.Health.Current > u.Soldado.Health.MaxHealth * 0.6f && !HizoLoSuyo(c, m.estados)) u.Soldado.Health.TakeDamage(u.Soldado.Health.MaxHealth * 3 / 10, -1);
                        // Se junta lo de todas sus vidas: el que cayo y se volvio a comprar sigue sumando.
                        if (!HizoLoSuyo(c, m.estados)) medido[c] = (Mathf.Max(m.decisiones, v.Conducta.Decisiones), string.Join(",", (m.estados ?? "").Split(',').Union(v.Conducta.Vistos).Where(e => e != "")));
                    }
                    if (comprados.All(c => medido.TryGetValue(c.t.Clase, out var m) && HizoLoSuyo(c.t.Clase, m.estados))) break;
                    // A estos dos hay que ponerles el vehiculo a mano: el propio y roto al Mecanico, el rival que pasa cerca al Cazador.
                    if (s > proximoVehiculo)
                    {
                        proximoVehiculo = s + 4f;
                        foreach (var (t, bando) in comprados)
                        {
                            bool mecanico = t.Clase == ClaseDeTropa.Mecanico;
                            if (!mecanico && t.Clase != ClaseDeTropa.CazadorDeTanques) continue;
                            if (!cuerpos.TryGetValue(t.Clase, out var el) || el == null || !el.Health.IsAlive || HizoLoSuyo(t.Clase, medido.TryGetValue(t.Clase, out var m) ? m.estados : null)) continue;
                            Vehiculos(d, centro, calma);
                            var suBando = mecanico ? bando : bando == TeamId.Player ? TeamId.Enemy : TeamId.Player;
                            var v = SP.Vehicles.Vehicle.Todos.Where(x => x != null && x.Bando == suBando && !x.IsDestroyed && x.Driver != null).OrderBy(x => (x.transform.position - el.transform.position).sqrMagnitude).FirstOrDefault();
                            if (v == null || (v.transform.position - el.transform.position).sqrMagnitude < 100f) continue;
                            var a = el.transform.position + (el.transform.position - centro).normalized * 7f;
                            v.transform.position = (UnityEngine.AI.NavMesh.SamplePosition(a, out var h, 8f, UnityEngine.AI.NavMesh.AllAreas) ? h.position : a) + Vector3.up * 0.6f;
                            Physics.SyncTransforms();
                        }
                    }
                    // Al que cayo sin llegar a hacer lo suyo se lo vuelve a comprar, como haria cualquiera; y no falta linea comun.
                    if (s > recompra)
                    {
                        recompra = s + 8f;
                        foreach (var (t, bando) in comprados)
                            if ((cuerpos.TryGetValue(t.Clase, out var c) ? c == null || c.Clase != t.Clase || !c.Health.IsAlive : s > 20f) && !HizoLoSuyo(t.Clase, medido.TryGetValue(t.Clase, out var m) ? m.estados : null))
                                if (d.Tienda.Regalar(bando, CatalogoDeUnidades.De(t.Clase), centro, Lugar(centro, bando, 4, 18f)) != null) cuerpos.Remove(t.Clase);
                        Vehiculos(d, centro, calma);
                        if (calma)   // los suyos si tiran y andan cortos de balas: es lo que miran el Telemetrista y el Municionero
                            foreach (var u in d.Tienda.Unidades)
                                if (u.Tipo == TipoDeCompra.Fusilero && u.Viva && u.Soldado != null && u.Soldado.Weapon != null && comprados.Any(x => x.bando == u.Bando)) u.Soldado.Weapon.RestaurarMunicion(3);
                        if (calma)   // sin tiros no habria a quien curar, cargar ni rematar
                            foreach (var u in d.Tienda.Unidades)
                                if (u.Tipo == TipoDeCompra.Fusilero && u.Viva && u.Soldado != null && u.Soldado.Health.Current > u.Soldado.Health.MaxHealth * 0.55f) u.Soldado.Health.TakeDamage(u.Soldado.Health.MaxHealth * 3 / 5, -1);
                        foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                            if (d.Tienda.Unidades.Count(u => u.Bando == bando && u.Tipo == TipoDeCompra.Fusilero && u.Viva) < 3)
                            {
                                var linea = d.Tienda.Regalar(bando, TipoDeCompra.Fusilero, centro, Lugar(centro, bando, 1, 16f));
                                if (linea?.Soldado != null) linea.Soldado.Health.TakeDamage(linea.Soldado.Health.MaxHealth / 2, -1);   // llega tocado: a quien curar o rematar
                            }
                    }
                    yield return null;
                }
                foreach (var (t, bando) in comprados)
                {
                    medido.TryGetValue(t.Clase, out var m);
                    if (!ultima && !HizoLoSuyo(t.Clase, m.estados)) { Debug.Log($"[JugarTipos] sigue pendiente {t.Clase} {bando} tanda {ronda} mando {m.decisiones}: {m.estados}; {Mirado(t.Clase)}"); mirados.Remove(t.Clase); faltan.Add(t); continue; }
                    if (!original.TryGetValue(t.Clase, out var o)) { Anotar("dominio", t, false, "no llego"); continue; }
                    Anotar("dominio", t, m.decisiones > 0 && o && HizoLoSuyo(t.Clase, m.estados), $"{bando} tanda {ronda} mando {m.decisiones} cuadros, lo suyo={(HizoLoSuyo(t.Clase, m.estados) ? "SI" : "NO")}: {m.estados}{(HizoLoSuyo(t.Clase, m.estados) ? "" : "; " + Mirado(t.Clase))}");
                }
            }
            tipos = faltan;
            }
        }

        // Los que trabajan detras de la linea: en primera fila los matan antes de empezar y lo suyo quedaria a la suerte.
        static readonly ClaseDeTropa[] DeRetaguardia = { ClaseDeTropa.Desminador, ClaseDeTropa.PilotoDerribado, ClaseDeTropa.LanzacohetesMultiple, ClaseDeTropa.LanzadorDeCarga, ClaseDeTropa.Municionero, ClaseDeTropa.Abastecedor,
            ClaseDeTropa.Mecanico, ClaseDeTropa.OperadorDeDron, ClaseDeTropa.TiradorDeNido, ClaseDeTropa.Morterista, ClaseDeTropa.ObservadorDeArtilleria, ClaseDeTropa.Telemetrista };

        // El campo minado del Zapador rival, a 5 m del Desminador: que haya algo que desactivar no puede depender de la suerte.
        static void Minas(Vector3 el)
        {
            for (int i = SP.Enemigos.MinaDeZapador.Vigentes; i < 2; i++) SP.Enemigos.MinaDeZapador.Crear(UnityEngine.AI.NavMesh.SamplePosition(el + new Vector3(i * 10f - 5f, -SoldierMotor.PivoteSobrePiso, 0f), out var h, 4f, UnityEngine.AI.NavMesh.AllAreas) ? h.position : el, -1);
        }

        // Un ligero danado y con tripulacion por bando, cerca de la bandera: a quien romper o reparar.
        static void Vehiculos(DominioDirector d, Vector3 centro, bool soloConductor)
        {
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
            {
                if (SP.Vehicles.Vehicle.Todos.Any(v => v != null && v.Bando == bando && !v.IsDestroyed && v.Driver != null && (v.transform.position - centro).sqrMagnitude < 900f)) continue;
                var u = d.Tienda.Regalar(bando, TipoDeCompra.VehiculoLigero);
                if (u == null || u.Vehiculo == null) { Debug.Log("[JugarTipos] sin vehiculo para " + bando); continue; }
                u.Vehiculo.transform.position = Lugar(centro, bando, 9, 20f) + Vector3.up * 0.6f;
                Physics.SyncTransforms();
                if (soloConductor)
                    foreach (var s in u.Tripulacion.ToList()) if (s != null && s != u.Vehiculo.Driver) { u.Vehiculo.Dismount(s); u.Tripulacion.Remove(s); FabricaDeSoldados.Retirar(s); }
                u.Vehiculo.Health.TakeDamage(u.Vehiculo.Health.MaxHealth / 3, -1);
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
            foreach (var u in d.Tienda.Unidades.ToList())   // copia: retirar a uno puede sacar a otros de la lista
                if (u.Vehiculo != null)
                {
                    foreach (var s in u.Tripulacion.ToList()) if (s != null && s.Health.IsAlive) { u.Vehiculo.Dismount(s); s.Health.TakeDamage(100000, -1); s.Health.MorirDeVerdad(); }
                    if (!u.Vehiculo.IsDestroyed) u.Vehiculo.TakeDamage(100000, -1, u.Vehiculo.transform.position);
                }
            foreach (var s in d.Tienda.Unidades.Select(u => u.Soldado).ToList())
            {
                if (s == null) continue;
                if (s.Brain != null) s.Brain.Pasivo = false;
                d.Tienda.Olvidar(s);
                FabricaDeSoldados.Retirar(s);
            }
            // Los que bajaron de un vehiculo roto ya no figuran en la tienda, pero siguen vivos y ocupan cupo: tanda a tanda no dejaban comprar.
            foreach (var s in ActorRegistry.All.ToList())
                if (s != null && s.Health != null && s.Health.IsAlive && s.Role != RoleType.Civilian && !deLaEscena.Contains(s)) FabricaDeSoldados.Retirar(s);
        }

        // ------------------------------------------------------------ horda
        // La misma tienda contra infectados: se compran los 50 de a ocho y tienen que pelear con su conducta.
        static IEnumerator Horda()
        {
            SP.Horda.HordaActiva.Elegir("SC_Dominio");
            yield return Cargar("SC_Dominio");
            var d = SP.Horda.HordaDirector.Activo;
            if (d == null) { foreach (var t in Pendientes("horda")) Anotar("horda", t, false, "no arranco la horda"); yield break; }
            Aguantar();
            var tipos = Pendientes("horda");
            const int Tanda = 6;   // con un solo puesto el cupo de la Horda es menor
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
                float infectado = 0f; int salidos = 0;
                var cuerpos = new Dictionary<ClaseDeTropa, Soldier>();
                for (float s = 0f; s < 60f && !(medido.Count == comprados.Count && medido.Values.All(n => n > 20)); s += Time.deltaTime)
                {
                    int k = 0;
                    foreach (var u in d.Tienda.Unidades)
                    {
                        if (u.Soldado == null || CatalogoDeTropa.De(u.Soldado.Clase).Tipo == null) continue;
                        k++;
                        var c = u.Soldado.Clase; var v = SoldadoDeTipo.De(u.Soldado);
                        // El cuerpo se reusa: tambien es nuevo el que vuelve con otro tipo o tras una recompra.
                        if (u.Soldado.Health.IsAlive && (vistos.Add(u.Soldado.Id) || !cuerpos.TryGetValue(c, out var antes) || antes != u.Soldado))
                        {
                            u.Soldado.transform.position = Lugar(centro, TeamId.Player, k, 6f) + Vector3.up * SoldierMotor.PivoteSobrePiso;
                            u.Soldado.Brain.ReactivarNavegacion();
                            cuerpos[c] = u.Soldado;
                            original[c] = ModeloOriginal(u.Soldado, CatalogoDeTropa.De(c));
                        }
                        if (v != null) medido[c] = Mathf.Max(medido.TryGetValue(c, out var n) ? n : 0, v.Conducta.Decisiones);
                    }
                    if ((infectado -= Time.deltaTime) <= 0f && vistos.Count > 0)
                    {
                        infectado = 3f;
                        // Al que todavia no hizo nada se le acerca un infectado (los demas los matan antes de que lleguen); si ya cayo, se compra otro.
                        foreach (var t in comprados)
                        {
                            if (s < 6f || !cuerpos.TryGetValue(t.Clase, out var el) && s < 20f || medido.TryGetValue(t.Clase, out var hizo) && hizo > 0) continue;
                            if (el != null && el.Clase == t.Clase && el.Health.IsAlive) d.Aparecer(t.Clase == ClaseDeTropa.CazadorDeTanques ? SP.Horda.EspecieDeInfectado.Coloso : SP.Horda.EspecieDeInfectado.Salado, el.transform.position + (el.transform.position - centro).normalized * 10f);
                            else if (d.Tienda.Regalar(TeamId.Player, CatalogoDeUnidades.De(t.Clase), centro) != null) cuerpos.Remove(t.Clase);
                        }
                        // Siempre hay dos comunes heridos (la base los cura): a quien atender, cubrir o mandarle una carga.
                        for (int falta = d.Tienda.Unidades.Count(u => u.Tipo == TipoDeCompra.Fusilero && u.Viva); falta < 2; falta++)
                            d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero, centro, Lugar(centro, TeamId.Enemy, 1 + falta * 2, 16f));
                        foreach (var u in d.Tienda.Unidades)
                            if (u.Tipo == TipoDeCompra.Fusilero && u.Viva && u.Soldado != null && u.Soldado.Health.Current > u.Soldado.Health.MaxHealth * 0.55f) u.Soldado.Health.TakeDamage(u.Soldado.Health.MaxHealth / 2, -1);
                        if (UnityObject.FindObjectsByType<SP.Horda.EnemigoInfectado>(FindObjectsInactive.Exclude).Count(e => !e.Muerto) < 5) d.Aparecer(++salidos % 4 == 0 ? SP.Horda.EspecieDeInfectado.Coloso : SP.Horda.EspecieDeInfectado.Salado, Lugar(centro, TeamId.Enemy, vistos.Count % 5, 34f));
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
        // Para entender una falla: cuanto estuvo vivo, a que distancia tuvo un rival y en que andaba su cerebro.
        sealed class Seguimiento
        {
            public float vio, reloj, cerca = 999f; public readonly HashSet<string> estados = new HashSet<string>();
            public override string ToString() => $"vivo {vio:0.0} s, su reloj {reloj:0.0} s, rival a {cerca:0} m, {string.Join(",", estados)}";
        }
        static void Seguir(Soldier s, SoldadoDeTipo v, TeamId bando)
        {
            var m = Mirado(s.Clase); var b = s.Brain;
            if (s.Health.IsAlive) { m.vio += Time.deltaTime; if (v != null) m.reloj = v.Conducta.Reloj; }
            m.estados.Add(b.State + (b.GoapPuedeDecidir ? "+" : "-") + (s.Health.IsAlive ? "" : "x") + (b.Pasivo ? "P" : "") + (b.Quieto ? "Q" : "") + (b.Stance.ToString() == "Libre" ? "" : b.Stance.ToString()));
            foreach (var x in ActorRegistry.All) if (x != null && x.Team != bando && x.Health.IsAlive) m.cerca = Mathf.Min(m.cerca, (x.transform.position - s.transform.position).magnitude);
        }
        static readonly Dictionary<ClaseDeTropa, Seguimiento> mirados = new Dictionary<ClaseDeTropa, Seguimiento>();
        static Seguimiento Mirado(ClaseDeTropa c) => mirados.TryGetValue(c, out var m) ? m : mirados[c] = new Seguimiento();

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
            var faltan = Pendientes("rts"); int pedidosEnTotal = faltan.Count; var esperados = faltan.ToList();
            var pedidos = new Dictionary<ClaseDeTropa, float>();
            var mirando = new Dictionary<ClaseDeTropa, RtsUnidad>();
            float rival = 0f; var muertos = new HashSet<int>(); var salidas = new Dictionary<ClaseDeTropa, int>();
            var medido = new Dictionary<ClaseDeTropa, int>();
            for (float s = 0f; s < 600f && medido.Values.Count(n => n > 40) < pedidosEnTotal; s += Time.deltaTime)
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
                    foreach (var e in d.Edificios) if (e.Bando == yo && e.Viva) e.Salud.Heal(99999);   // si cae la base se termina la partida
                    var cuartel = d.Mapa.Bases[(int)yo];
                    // Y linea comun propia: a quien arengar, abastecer o llevar un mensaje.
                    if (d.Unidades.Count(u => u.Bando == yo && u.Viva && u.Tipo == TipoDeUnidad.Fusilero) < 3) d.CrearUnidad(yo, TipoDeUnidad.Fusilero, cuartel + (-cuartel).normalized * 9f);
                    if (!d.Unidades.Any(u => u.Bando != yo && u.Viva && u.Vehiculo != null && (u.Posicion - cuartel).sqrMagnitude < 900f))
                        d.CrearUnidad(RtsDirector.Rival(yo), TipoDeUnidad.Todoterreno, cuartel + (-cuartel).normalized * 24f);
                    if (d.Unidades.Count(u => u.Bando != yo && u.Viva && (u.Posicion - cuartel).sqrMagnitude < 900f) < 2)
                        d.CrearUnidad(RtsDirector.Rival(yo), TipoDeUnidad.Fusilero, cuartel + (-cuartel).normalized * 20f);
                }
                foreach (var u in d.Unidades.ToArray())
                {
                    if (u.Bando != yo || u.Soldado == null || CatalogoDeTropa.De(u.Soldado.Clase).Tipo == null) continue;
                    var c = u.Soldado.Clase; var v = SoldadoDeTipo.De(u.Soldado);
                    if (!u.Viva)
                    {
                        // Lo mataron al salir, antes de poder hacer nada: se entrena otro, como haria cualquiera (hasta tres). Queda anotado en que salida lo hizo.
                        if (muertos.Add(u.Soldado.Id) && !(medido.TryGetValue(c, out var hizo) && hizo > 0) && salidas.TryGetValue(c, out var van) && van < 3) { mirando.Remove(c); faltan.Add(CatalogoDeTropa.De(c)); }
                        continue;
                    }
                    if (!mirando.ContainsKey(c)) { salidas[c] = salidas.TryGetValue(c, out var ya) ? ya + 1 : 1; mirando[c] = u; pedidos[c] = s; }   // el plazo corre desde que sale
                    if (v != null) medido[c] = Mathf.Max(medido.TryGetValue(c, out var n) ? n : 0, v.Conducta.Decisiones);
                    Seguir(u.Soldado, v, yo);
                    // Ya se lo vio trabajar (o se le dio tiempo): deja el cupo para los que faltan.
                    if (medido.TryGetValue(c, out var hechas) && hechas > 40 || s - pedidos[c] > 45f)
                    {
                        if (!ModeloOriginal(u.Soldado, CatalogoDeTropa.De(c))) medido[c] = -99999;
                        u.Soldado.Health.TakeDamage(100000, -1); u.Soldado.Health.MorirDeVerdad();
                    }
                }
                yield return null;
            }
            foreach (var t in esperados)
            {
                bool salio = salidas.ContainsKey(t.Clase); medido.TryGetValue(t.Clase, out var n);
                Anotar("rts", t, salio && n > 0, d.Terminada ? "la partida termino antes: " + d.MotivoDeFin : salio ? $"entrenado en {RtsCatalogo.ProductorDe(t.Familia)}, salida {salidas[t.Clase]}, mando {n} cuadros" + (n > 0 ? "" : $"; vivo {Mirado(t.Clase).vio:0.0} s, su reloj {Mirado(t.Clase).reloj:0.0} s, rival a {Mirado(t.Clase).cerca:0} m, {string.Join(",", Mirado(t.Clase).estados)}") : "no salio del edificio");
            }
        }
    }
}
