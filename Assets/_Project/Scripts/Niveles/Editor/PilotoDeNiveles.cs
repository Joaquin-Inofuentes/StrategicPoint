using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Player;
using SP.Presentation;

namespace SP.EditorTools
{
    // Partida automatica sin graficos de los niveles 1 y 3-5 para medir duracion y tiempos muertos (A01, puntos 8 y 9).
    // El soldado manejado camina (NavMesh, a su velocidad normal) hasta el punto del objetivo, tira al enemigo que ve y mantiene
    // [E] al llegar. La escuadra lo sigue y es invulnerable, sin multiplicador de dano. Sirve para comparar antes/despues,
    // no para medir dificultad ni el ritmo de una persona.
    //   unity_cola.sh piloto -nographics -executeMethod SP.EditorTools.PilotoDeNiveles.Correr -escena SC_Nivel3 -salida x.txt [-tope 600]
    // LA LIBRETA: "-misiones a1c1m1,a2c1m1" (o "todas") juega una atras de otra, cada una en su mapa, y suma todo en -salida.
    // Olas: "-horda SC_Dominio" juega la supervivencia sin proteccion y reclutando; el informe dice hasta que ola llego.
    // "-sinproteccion": la escuadra recibe dano (los vehiculos no: el piloto no sabe manejarlos y el blindado de N3 perdia la mision solo). El piloto hace lo que haria una persona con un caido: le pide al medico que lo levante y, si puede,
    // va y mantiene [E]. Si cae el, sigue con el cuerpo que le de el juego. El informe suma caidas, levantados y muertes. "-repetir 3": la misma
    // escena varias veces en la corrida, con otra semilla.
    // Un segundo cuenta como MUERTO si el jugador se movio menos de 1 m, no disparo, no veia enemigos a 30 m y no estaba usando [E]
    // sobre algo a su alcance.
    [InitializeOnLoad]
    public static class PilotoDeNiveles
    {
        const string Clave = "SP.PilotoDeNiveles.activo";
        const float Paso = 1f / 30f, VistaDeTiro = 22f, VistaDeActividad = 30f, AlcanceDeUso = 4f;

        static PilotoDeNiveles()
        {
            if (SessionState.GetBool(Clave, false)) Enganchar();
        }

        static string Arg(string nombre, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        public static void Correr()
        {
            string escena = SP.Horda.HordaActiva.Argumento is var h && Arg(h, null) != null ? Arg(h, null) : Pendientes().Count > 0 ? SP.Campana.Libreta.Por(Pendientes()[0]).Mapa : Arg("-escena", "SC_Nivel3");
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets(escena + " t:Scene").Select(AssetDatabase.GUIDToAssetPath)
                .First(p => Path.GetFileNameWithoutExtension(p) == escena));
            SessionState.SetBool(Clave, true);
            Enganchar();
            EditorApplication.isPlaying = true;
        }

        static void Enganchar() => EditorApplication.update += Cuadro;

        // ------------------------------------------------------------ varias misiones de la libreta en la misma corrida
        static List<string> pendientes;
        static int jugadas, cuadroDeCarga = -1;
        static float auxilio;

        static List<string> Pendientes()
        {
            if (pendientes != null) return pendientes;
            string l = Arg("-misiones", "");
            return pendientes = l == "todas" ? SP.Campana.Libreta.Misiones.Select(m => m.Id).ToList() : l.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        static void DeCero()
        {
            muertosSeguidos = muertosTotal = peorRacha = forzadas = disparos = caidas = levantados = 0; peorRachaFase = faseDeLaRacha = "";
            fases.Clear(); fotografiadas.Clear(); mascaras.Clear(); enElPiso.Clear(); escuadraVista.Clear();
            UnityEngine.Random.InitState(100 + jugadas);
        }

        static void Repetir()
        {
            nivel = null; mision = null; fase = ""; inicio = -1f; ultimaOrden = 0f; finDesde = -1;
            DeCero();
            cuadroDeCarga = Time.frameCount;
            empezoReal = EditorApplication.timeSinceStartup;
            Time.timeScale = 1f;
            PuntoDeControlDeNivel.Olvidar();
            SceneLoader.CargarDirecto(Arg("-escena", "SC_Nivel3"));
        }

        static void Cargar(string id)
        {
            var m = SP.Campana.Libreta.Por(id);
            nivel = null; mision = null; fase = ""; inicio = -1f; ultimaOrden = 0f; finDesde = -1;
            DeCero();
            SP.Campana.MisionActiva.Elegir(m);
            cuadroDeCarga = Time.frameCount;
            empezoReal = EditorApplication.timeSinceStartup;
            Time.timeScale = 1f;   // lo mismo que hacen los botones de la pantalla de resultado
            SceneLoader.CargarDirecto(m.Mapa);
        }

        // ------------------------------------------------------------ sin proteccion
        static bool SinProteccion => Array.IndexOf(Environment.GetCommandLineArgs(), "-sinproteccion") >= 0;
        const float VaPorElCaido = 22f, EnemigoEncima = 7f;
        static int caidas, levantados;
        static readonly HashSet<Soldier> enElPiso = new HashSet<Soldier>();
        static readonly HashSet<Soldier> escuadraVista = new HashSet<Soldier>();
        static float proximoPedido;

        // Cuenta caidas y vueltas, y le pide al medico por el caido mas cercano (es una orden de quien juega: solo no va).
        static void MirarCaidos(Soldier yo)
        {
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || !s.gameObject.activeInHierarchy) continue;
                if (Vivo(s)) { escuadraVista.Add(s); if (enElPiso.Remove(s)) levantados++; }
                else if (escuadraVista.Contains(s) && enElPiso.Add(s)) caidas++;
            }
            if (!Vivo(yo) || Time.time < proximoPedido || PedidoDeCuracion.Reanimando) return;
            var caido = Reanimacion.CaidoMasCercano(yo, 45f);
            if (caido != null) { proximoPedido = Time.time + 1.5f; PedidoDeCuracion.SolicitarReanimar(caido); }
        }

        static Soldier PorLevantar(Soldier yo)
        {
            if (!SinProteccion) return null;
            var c = Reanimacion.CaidoMasCercano(yo, VaPorElCaido);
            return c != null && ActorRegistry.FindNearestEnemyInRange(c.transform.position, TeamId.Player, EnemigoEncima) == null ? c : null;
        }

        // El herido de la mision (y, sin proteccion, el companero) se levanta con el mismo auxilio del juego: pegado a el, el tiempo de siempre.
        static void Auxiliar(Soldier yo, float dt)
        {
            if (!(nivel is SP.Campana.DirectorDeMision) && !SinProteccion) return;
            var caido = Reanimacion.CaidoMasCercano(yo, 2.4f);
            if (caido == null) { auxilio = 0f; return; }
            uso = true; auxilio += dt;
            float cuanto = SinProteccion ? PlayerInputDriver.TiempoDeRevivir : 3f;
            AccionesEnCurso.Reportar(yo, AccionesEnCurso.VerboDeRevivir, caido.transform.position, auxilio / cuanto, cuanto - auxilio, caido.transform);
            if (auxilio < cuanto) return;
            auxilio = 0f; AccionesEnCurso.Terminar(yo); Reanimacion.Ejecutar(caido, SinProteccion ? 1f : 0.5f);
        }

        static int cuadros, ultimoCuadroDeJuego = -1;
        static double empezoReal, proximoLatido;
        static int cuadroDelLatido;
        static float inicio = -1f, faseDesde, segundoDesde, ultimaOrden, trabadoDesde;
        static string fase = "";
        static DirectorDeNivelBase nivel;
        static MisionDirector mision;
        static Vector3 posDelSegundo, posDeTrabado;
        static bool disparo, vio, uso;
        static int muertosSeguidos, muertosTotal, peorRacha, forzadas, disparos;
        static string peorRachaFase = "", faseDeLaRacha = "";
        static readonly StringBuilder fases = new StringBuilder();
        static readonly NavMeshPath camino = new NavMeshPath();

        static void Cuadro()
        {
            if (!Application.isPlaying) return;
            if (cuadros++ == 0)
            {
                Time.captureDeltaTime = Paso;
                Application.runInBackground = true;
                PartidaGuardada.ModoPrueba = true;
                empezoReal = EditorApplication.timeSinceStartup;
                if (Pendientes().Count > 0) { Cargar(Pendientes()[0]); return; }
                // La escena con la que arranca Play no avisa que se cargo: la primera partida se carga como desde el menu.
                if (Arg(SP.Horda.HordaActiva.Argumento, null) != null) { cuadroDeCarga = Time.frameCount; SP.Horda.HordaActiva.Jugar(Arg(SP.Horda.HordaActiva.Argumento, null)); return; }
            }
            // Sin dispositivo grafico, dibujar estelas tira el Editor (signo 11): las camaras no dibujan nada durante la corrida.
            foreach (var c in Camera.allCameras)
            {
                if (c.cullingMask != 0) mascaras[c] = c.cullingMask;
                c.cullingMask = 0;
            }
            if (cuadros < 5 || cuadroDeCarga >= 0 && Time.frameCount < cuadroDeCarga + 5) return;
            // EditorApplication.update puede correr varias veces por cuadro de juego: se juega una sola, o el soldado iria mas rapido.
            if (Time.frameCount == ultimoCuadroDeJuego) return;
            ultimoCuadroDeJuego = Time.frameCount;

            // La cinematica de apertura deja a todos pausados: se salta antes de buscar al soldado manejado.
            var intro = UnityEngine.Object.FindAnyObjectByType<CinematicaDeIntro>();
            if (intro != null && SP.Ai.AiBrain.IAPausada) { intro.Saltar(); return; }

            var driver = PlayerInputDriver.Activo;
            var yo = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            if (nivel == null)   // el de Dominio sigue en la escena, apagado, cuando corre una mision de la libreta
                nivel = SP.Horda.HordaActiva.Mapa != null ? SP.Horda.HordaDirector.Activo : Pendientes().Count > 0 ? UnityEngine.Object.FindAnyObjectByType<SP.Campana.DirectorDeMision>() : UnityEngine.Object.FindAnyObjectByType<DirectorDeNivelBase>();
            if (mision == null) mision = MisionDirector.Instancia;
            // Al ganar, el Nivel 1 le saca el soldado al jugador (cinematica): el final se mira antes de exigir soldado.
            bool gano = nivel != null ? nivel.Terminado && nivel.Victoria : mision != null && mision.Fase == FaseDeMision.Victoria;
            bool termino = nivel != null ? nivel.Terminado : mision != null && (gano || mision.Fase == FaseDeMision.Derrota);
            if (inicio >= 0f && termino)
            {
                // Con capturas se espera a que termine de armarse la pantalla de resultado.
                if (Arg("-fotos", null) != null)
                {
                    if (finDesde < 0) finDesde = EditorApplication.timeSinceStartup;
                    var salida = GameOutcomeController.Activo;
                    if (EditorApplication.timeSinceStartup - finDesde < (salida != null && salida.IsShowing ? 12 : 40)) return;
                    Fotografiar("final");
                }
                Cerrar(gano ? "VICTORIA" : "DERROTA");
                return;
            }
            if (yo == null || (nivel == null && mision == null))
            {
                if (EditorApplication.timeSinceStartup - empezoReal > 120) Cerrar("SIN ESCENA JUGABLE");
                return;
            }

            if (inicio < 0f)
            {
                inicio = faseDesde = segundoDesde = trabadoDesde = Time.time;
                posDelSegundo = posDeTrabado = yo.transform.position;
            }

            if (EditorApplication.timeSinceStartup > proximoLatido)
            {
                Debug.Log($"[Piloto] {fase} t={Time.time - inicio:0} s de juego, {Time.frameCount - cuadroDelLatido} cuadros en {EditorApplication.timeSinceStartup - proximoLatido + 20:0} s");
                proximoLatido = EditorApplication.timeSinceStartup + 20; cuadroDelLatido = Time.frameCount;
            }
            if (nivel is SP.Horda.HordaDirector olas) Reclutar(olas); else Proteger();
            string ahora = nivel != null ? nivel.Clave : "N1/" + mision.Fase;
            if (ahora != fase)
            {
                if (fase.Length > 0) fases.AppendLine($"  {fase}: {Time.time - faseDesde:0.0} s");
                fase = ahora;
                faseDesde = trabadoDesde = Time.time;
            }

            float tope = float.Parse(Arg("-tope", "600"), CultureInfo.InvariantCulture);
            if (Time.time - inicio > tope || EditorApplication.timeSinceStartup - empezoReal > 1500)
            {
                Cerrar("TOPE DE TIEMPO");
                return;
            }

            if (Time.time >= ultimaOrden && fase != "N4/infiltrar" && fase != "N4/vigias")
            {
                ultimaOrden = Time.time + 8f;
                if (driver.Squad != null) OrderService.IssueFollowOrderForSelection(driver.Squad, yo);
            }

            // Fase que no avanza en 300 s: se fuerza y queda anotado (un tope del piloto, no una duracion del nivel).
            if (nivel != null && !(nivel is SP.Horda.HordaDirector) && Time.time - faseDesde > (Pendientes().Count > 0 ? 180f : 300f))
            {
                fases.AppendLine($"  FORZADA {fase}");
                forzadas++;
                faseDesde = Time.time;
                nivel.ForzarSiguiente();
                return;
            }

            if (SinProteccion)
            {
                Teclado();
                MirarCaidos(yo);
                if (!Vivo(yo)) { Medir(yo); return; }   // camara de muerte: el juego le da otro cuerpo
            }
            Jugar(yo, Time.deltaTime);
            Auxiliar(yo, Time.deltaTime);
            if (nivel is SP.Horda.HordaDirector enOla) { if (enOla.Partida.Vivos > 3) Fotografiar("ola" + enOla.Partida.Ola); FotoDeCerca(enOla.Partida.Ola); }
            else if (Time.time - faseDesde > 3f) Fotografiar(fase);
            Medir(yo);
        }

        // En las olas gasta como gastaria una persona: un soldado cada vez que alcanza, variando la clase.
        static float proximaCompra;
        static int compras;
        static readonly SP.Dominio.TipoDeCompra[] Lista = { SP.Dominio.TipoDeCompra.Medico, SP.Dominio.TipoDeCompra.Asalto, SP.Dominio.TipoDeCompra.Fusilero, SP.Dominio.TipoDeCompra.Ametrallador, SP.Dominio.TipoDeCompra.Escopetero };
        static void Reclutar(SP.Horda.HordaDirector d)
        {
            if (Time.time < proximaCompra) return;
            proximaCompra = Time.time + 2f;
            if (d.Tienda.Comprar(TeamId.Player, Lista[compras % Lista.Length]) == SP.Dominio.ResultadoDeCompra.Ok) compras++;
        }

        // Para el recorrido de la historia (sub17): un cuadro de juego del mismo piloto, sin forzar fases ni cerrar el Editor.
        public static void PasoExterno(float dt)
        {
            // Sin dispositivo grafico, dibujar estelas tira el Editor (signo 11): las camaras no dibujan nada.
            foreach (var c in Camera.allCameras) c.cullingMask = 0;
            var intro = UnityEngine.Object.FindAnyObjectByType<CinematicaDeIntro>();
            if (intro != null && SP.Ai.AiBrain.IAPausada) { intro.Saltar(); return; }
            var driver = PlayerInputDriver.Activo;
            var yo = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            if (nivel == null) nivel = UnityEngine.Object.FindAnyObjectByType<DirectorDeNivelBase>();
            if (mision == null) mision = MisionDirector.Instancia;
            if (yo == null || (nivel == null && mision == null)) return;
            Proteger();
            fase = nivel != null ? nivel.Clave : "N1/" + mision.Fase;
            if (Time.time >= ultimaOrden && fase != "N4/infiltrar" && fase != "N4/vigias")
            {
                ultimaOrden = Time.time + 8f;
                if (driver.Squad != null) OrderService.IssueFollowOrderForSelection(driver.Squad, yo);
            }
            Jugar(yo, dt);
            Auxiliar(yo, dt);
        }

        public static void SoltarPasoExterno() { nivel = null; mision = null; fase = ""; ultimaOrden = 0f; frenadoPor = dejado = null; OperacionTerminal.PruebaMantenerE = false; }

        // Sin teclado PlayerInputDriver no corre (camara de muerte, cambio de cuerpo): se pone uno que nadie aprieta.
        static void Teclado()
        {
            if (UnityEngine.InputSystem.Keyboard.current == null) UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
            if (UnityEngine.InputSystem.Mouse.current == null) UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Mouse>();
        }

        static float Plano(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        static bool Vivo(Soldier s) => s != null && s.Health != null && s.Health.IsAlive;

        static void Proteger()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (!SinProteccion && Vivo(todos[i]) && todos[i].Team == TeamId.Player) todos[i].Health.Invulnerable = true;
            var vehiculos = WorldSystemsRegistry.Vehicles;
            foreach (var v in vehiculos)
                if (v != null && v.Bando == TeamId.Player && v.Health != null) v.Health.Invulnerable = true;
        }

        static Soldier blancoFirme;
        static int vidaDelBlanco, ultimoLado = -1;
        static float sinDanoDesde;
        public const float SegundosDeFrenoSinDano = 8f;
        public static int FrenosDejados;
        static Soldier frenadoPor, dejado;
        static int vidaDelFreno;
        static float frenoSinDanoDesde, dejadoHasta;

        // Para el log: donde esta el otro, si se lo puede herir, que hay entre los dos, que lo rodea y si la malla lo une conmigo.
        static string Entorno(Soldier yo, Soldier otro)
        {
            var sb = new StringBuilder();
            var a = yo.transform.position + Vector3.up * 0.6f; var b = otro.transform.position + Vector3.up * 0.4f;
            sb.Append($"{otro.name} en {otro.transform.position} vida={otro.Health.Current} invulnerable={otro.Health.Invulnerable} activo={otro.gameObject.activeInHierarchy} yo={yo.transform.position} entre=");
            foreach (var h in Physics.RaycastAll(a, (b - a).normalized, Vector3.Distance(a, b), ~0, QueryTriggerInteraction.Ignore).OrderBy(x => x.distance))
                if (h.collider.GetComponentInParent<Soldier>() == null) sb.Append($"{h.collider.transform.root.name}/{h.collider.name}@{h.distance:0.0} ");
            sb.Append("lo rodea=");
            foreach (var c in Physics.OverlapSphere(otro.transform.position, 2f, ~0, QueryTriggerInteraction.Ignore))
                if (c.GetComponentInParent<Soldier>() == null && !(c is TerrainCollider)) sb.Append($"{c.transform.root.name}/{c.name} ");
            var ruta = new NavMeshPath();
            bool m1 = NavMesh.SamplePosition(otro.transform.position, out var p1, 3f, NavMesh.AllAreas), m2 = NavMesh.SamplePosition(yo.transform.position, out var p2, 3f, NavMesh.AllAreas);
            if (m1 && m2 && NavMesh.CalculatePath(p1.position, p2.position, NavMesh.AllAreas, ruta)) sb.Append($"malla={ruta.status} esquinas={ruta.corners.Length} fin={(ruta.corners.Length > 0 ? ruta.corners[ruta.corners.Length - 1].ToString() : "-")}");
            else sb.Append($"malla: el otro={m1} ({(m1 ? Vector3.Distance(p1.position, otro.transform.position).ToString("0.0") : "-")} m) yo={m2}");
            return sb.ToString();
        }

        static Soldier EnemigoEn(Vector3 punto)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo(todos[i]) && todos[i].Team == TeamId.Enemy && Plano(todos[i].transform.position, punto) < 0.3f) return todos[i];
            return null;
        }

        static Soldier EnemigoVisible(Soldier yo, float alcance)
        {
            var ojo = yo.transform.position + Vector3.up * 0.7f;
            Soldier mejor = null;
            float d = alcance;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo(s) || s.Team != TeamId.Enemy || !s.gameObject.activeInHierarchy) continue;
                var blanco = s.transform.position + Vector3.up * 0.4f;
                float dist = Vector3.Distance(ojo, blanco);
                if (dist >= d) continue;
                bool tapado = false;
                var dir = (blanco - ojo) / Mathf.Max(0.01f, dist);
                foreach (var h in Physics.RaycastAll(ojo, dir, dist, ~0, QueryTriggerInteraction.Ignore))
                    if (h.collider.GetComponentInParent<Soldier>() == null) { tapado = true; break; }
                if (tapado) continue;
                mejor = s; d = dist;
            }
            return mejor;
        }

        static void Jugar(Soldier yo, float dt)
        {
            // Tramo de sigilo: no tira ni llama a la escuadra; llega y acuchilla.
            bool sigilo = fase == "N4/infiltrar" || fase == "N4/vigias";
            var enemigo = sigilo ? null : EnemigoVisible(yo, VistaDeTiro);
            if (fase == "N4/vigias") Acuchillar(yo);
            if (enemigo != null && yo.Weapon != null)
            {
                if (yo.Weapon.CurrentAmmo <= 0) yo.Weapon.ReponerMunicion();
                var boca = yo.transform.position + Vector3.up * 0.6f;
                if (yo.Weapon.TryFire(boca, (enemigo.transform.position + Vector3.up * 0.4f - boca).normalized)) { disparo = true; disparos++; }
            }

            Vector3 meta = nivel != null ? nivel.PuntoObjetivo() : mision.PuntoObjetivoActual();
            // Con el civil detras no se lo deja atras: si quedo lejos, se vuelve a buscarlo (mas de 25 s atras pierde la mision).
            if (mision != null && mision.Fase == FaseDeMision.Escapar && mision.Civil != null && Plano(mision.Civil.transform.position, yo.transform.position) > 9f)
                meta = mision.Civil.transform.position;
            var porLevantar = PorLevantar(yo);
            if (porLevantar != null) meta = porLevantar.transform.position;
            var plano = meta - yo.transform.position; plano.y = 0f;
            // En la colina de N5 hay que estar a la altura de la antena (el juego pide 2,5 m): llegar "en el plano" desde una terraza de abajo no vale.
            bool aLaAltura = !(nivel is Nivel5_LaAntena) || Mathf.Abs(meta.y - yo.transform.position.y) <= 2.5f;
            bool llego = aLaAltura && plano.magnitude <= (fase == "N4/vigias" ? 1.6f : 2.2f);
            // La meta es un enemigo que no recibe dano hace rato (un Fogonero tras la cobertura a 2 m, en N1): quedarse tirando desde el mismo
            // lugar trababa la partida. Como una persona, se lo rodea: un costado distinto cada 4 s hasta que algun tiro entre.
            var blancoDeMeta = sigilo ? null : EnemigoEn(meta);
            bool rodear = false;
            if (blancoDeMeta == null || plano.magnitude > 10f) blancoFirme = null;
            else if (blancoDeMeta != blancoFirme || blancoDeMeta.Health.Current != vidaDelBlanco) { blancoFirme = blancoDeMeta; vidaDelBlanco = blancoDeMeta.Health.Current; sinDanoDesde = Time.time; }
            else if (Time.time - sinDanoDesde > 8f)
            {
                rodear = true;
                int lado = (int)((Time.time - sinDanoDesde - 8f) / 4f);
                if (lado != ultimoLado)
                {
                    ultimoLado = lado; Debug.Log($"[Piloto] rodeo a {blancoDeMeta.name}, sin dano hace {Time.time - sinDanoDesde:0} s (lado {lado % 4})");
                    if (lado % 8 == 2) Debug.Log("[PilotoDiag] rodeo: " + Entorno(yo, blancoDeMeta) + $" le tira a={(enemigo != null ? enemigo.name : "-")}");
                }
                // La primera vuelta es la de siempre (4 m, cuatro costados). Si ninguno sirvio (el Fogonero pegado a un arbol entre otros
                // dos: 492 s de vueltas sin un tiro limpio en una partida de n1), cada vuelta siguiente se abre 2 m, hasta 10, y arranca
                // corrida 45 grados: otros angulos y mas lejos del chorro.
                int vuelta = lado / 4;
                meta += Quaternion.Euler(0f, lado * 90f + vuelta * 45f, 0f) * Vector3.forward * (4f + 2f * Mathf.Min(3, vuelta));
                plano = meta - yo.transform.position; plano.y = 0f;
                llego = plano.magnitude <= 0.6f;
            }
            bool aTiroDeUso = plano.magnitude <= AlcanceDeUso;
            OperacionTerminal.PruebaMantenerE = aTiroDeUso;
            var puente = nivel as Nivel3_PuenteCortado;
            if (puente != null)
            {
                puente.Usando = () => aTiroDeUso;
                EmpujarBlindado(puente, dt);
            }
            uso = aTiroDeUso && (fase.Contains("sabotear") || fase.Contains("barricada") || fase.Contains("cargas") || fase.Contains("generador") || fase.Contains("puesto") || fase.Contains("morteros") || fase.Contains("planos"));

            // Con un enemigo encima se frena a pelear; si no, avanza.
            bool frenar = !rodear && enemigo != null && Vector3.Distance(enemigo.transform.position, yo.transform.position) < 9f;
            // Frenado frente a uno al que no le entra ningun tiro (se lo ve por arriba de una cobertura y la bala, que sale mas abajo, pega
            // en ella): la campana quedo asi 700 s en N1/Escapar hasta el tope. Como una persona: a los 8 s sin hacerle dano deja de frenarse
            // por ese enemigo y sigue su camino 12 s (le sigue tirando si lo ve). Queda anotado.
            if (!frenar) frenadoPor = null;
            else if (enemigo != frenadoPor || enemigo.Health.Current != vidaDelFreno) { frenadoPor = enemigo; vidaDelFreno = enemigo.Health.Current; frenoSinDanoDesde = Time.time; }
            else if (Time.time - frenoSinDanoDesde > SegundosDeFrenoSinDano)
            {
                dejado = enemigo; dejadoHasta = Time.time + 12f; frenadoPor = null; FrenosDejados++;
                Debug.Log($"[Piloto] deja de frenarse por {enemigo.name}: {SegundosDeFrenoSinDano:0} s tirandole sin hacerle dano, en {fase} en {yo.transform.position}");
            }
            if (frenar && enemigo == dejado && Time.time < dejadoHasta) frenar = false;
            if (llego || frenar)
            {
                posDeTrabado = yo.transform.position; trabadoDesde = Time.time;
                return;
            }
            var motor = yo.GetComponent<SoldierMotor>();
            if (motor == null) return;
            Vector3 paso = meta;
            if (NavMesh.SamplePosition(yo.transform.position, out var desde, 3f, NavMesh.AllAreas)
                && (NavMesh.SamplePosition(meta, out var hasta, 2f, NavMesh.AllAreas) || NavMesh.SamplePosition(meta, out hasta, 8f, NavMesh.AllAreas))
                && NavMesh.CalculatePath(desde.position, hasta.position, NavMesh.AllAreas, camino) && camino.corners.Length > 1)
            {
                // La primera esquina que todavia esta lejos (la pegada a los pies no hace avanzar, sobre todo en rampas).
                int i = 1;
                while (i < camino.corners.Length - 1 && Plano(camino.corners[i], yo.transform.position) < 0.6f) i++;
                paso = camino.corners[i];
            }
            motor.MoveTowards(paso, 0.2f, dt);

            // Trabado 6 s: se lo corre 3 m por el camino (queda anotado).
            if (Vector3.Distance(yo.transform.position, posDeTrabado) > 1f) { posDeTrabado = yo.transform.position; trabadoDesde = Time.time; }
            else if (Time.time - trabadoDesde > 6f)
            {
                var salto = Vector3.MoveTowards(yo.transform.position, paso, 3f);
                if (NavMesh.SamplePosition(salto, out var h, 4f, NavMesh.AllAreas)) yo.transform.position = h.position + Vector3.up * SoldierMotor.PivoteSobrePiso;
                Physics.SyncTransforms();
                fases.AppendLine($"  trabado en {fase} a t={Time.time - inicio:0} s en {yo.transform.position} hacia {meta}");
                Debug.Log($"[Piloto] trabado 6 s en {fase} en {yo.transform.position} hacia {meta}: se lo corre 3 m");
                {
                    var sb = new StringBuilder("[PilotoDiag] ");
                    bool a = NavMesh.SamplePosition(yo.transform.position, out var d1, 3f, NavMesh.AllAreas);
                    bool b = NavMesh.SamplePosition(meta, out var d2, 8f, NavMesh.AllAreas);
                    sb.Append($"desde={a} {(a ? d1.position.ToString() : "-")} hasta={b} {(b ? d2.position.ToString() : "-")} estado={camino.status} esquinas={camino.corners.Length}");
                    if (camino.corners.Length > 0) sb.Append($" ultima={camino.corners[camino.corners.Length - 1]} paso={paso}");
                    sb.Append($" salto={salto} civil={(mision != null && mision.Civil != null ? Entorno(yo, mision.Civil) : "-")} cerca=");
                    foreach (var c in Physics.OverlapSphere(yo.transform.position, 3f, ~0, QueryTriggerInteraction.Ignore))
                        if (c.GetComponentInParent<Soldier>() == null && !(c is TerrainCollider)) sb.Append(c.transform.root.name + "/" + c.name + (c.GetComponentInParent<ObstacleMarker>() != null ? "(marcador)" : "") + " ");
                    Debug.Log(sb.ToString());
                }
                trabadoDesde = Time.time;
            }
        }

        static float proximoTajo;
        static readonly Dictionary<Camera, int> mascaras = new Dictionary<Camera, int>();
        static readonly HashSet<string> fotografiadas = new HashSet<string>();
        static double finDesde = -1;

        static void Fotografiar(string nombre)
        {
            string carpeta = Arg("-fotos", null);
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (carpeta == null || cam == null || !fotografiadas.Add(nombre)) return;
            Directory.CreateDirectory(carpeta);
            Foto.Sacar(Path.Combine(carpeta, (Pendientes().Count > 0 ? Pendientes()[jugadas] : Arg("-escena", "x")) + "_" + nombre.Replace('/', '_') + ".jpg"), cam, mascaras.TryGetValue(cam, out var m) ? m : ~0);
        }

        // Un infectado de cada especie, visto de frente.
        static void FotoDeCerca(int ola)
        {
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (Arg("-fotos", null) == null || cam == null) return;
            foreach (var e in EnemigoDeCampo.Vivos)
            {
                if (!(e is SP.Horda.EnemigoInfectado i) || !i.Montado || fotografiadas.Contains("cerca_" + i.Especie)) continue;
                var (p, r) = (cam.transform.position, cam.transform.rotation);
                cam.transform.position = i.transform.position + i.transform.forward * 3.2f * i.Ficha.Escala + Vector3.up * 0.9f;
                cam.transform.LookAt(i.transform.position + Vector3.up * 0.2f);
                Fotografiar("cerca_" + i.Especie);
                cam.transform.SetPositionAndRotation(p, r);
                return;
            }
        }

        static void Acuchillar(Soldier yo)
        {
            if (yo.Weapon == null || Time.time < proximoTajo) return;
            foreach (var s in ActorRegistry.All)
            {
                if (!Vivo(s) || s.Team != TeamId.Enemy || Plano(s.transform.position, yo.transform.position) > 2f) continue;
                var hacia = s.transform.position - yo.transform.position; hacia.y = 0f;
                yo.transform.rotation = Quaternion.LookRotation(hacia);
                proximoTajo = Time.time + 0.5f;
                if (yo.Weapon.TryMelee()) { disparo = true; return; }
            }
        }

        // El piloto no maneja: el blindado vacio avanza solo por el camino hasta la zona, a 6 m/s.
        static void EmpujarBlindado(Nivel3_PuenteCortado n, float dt)
        {
            if (!n.Clave.EndsWith("avanzar") || n.blindado == null || n.zonaCamino == null) return;
            var p = n.blindado.transform.position;
            var meta = n.zonaCamino.transform.position; meta.y = p.y;
            n.blindado.transform.position = Vector3.MoveTowards(p, meta, 6f * dt);
        }

        static void Medir(Soldier yo)
        {
            if (Time.time - segundoDesde < 1f) return;
            segundoDesde = Time.time;
            vio = EnemigoVisible(yo, VistaDeActividad) != null;
            bool muerto = !disparo && !vio && !uso && Vector3.Distance(yo.transform.position, posDelSegundo) < 1f;
            posDelSegundo = yo.transform.position;
            disparo = false;
            if (!muerto) { muertosSeguidos = 0; return; }
            muertosTotal++;
            if (muertosSeguidos++ == 0) faseDeLaRacha = fase;
            if (muertosSeguidos > peorRacha) { peorRacha = muertosSeguidos; peorRachaFase = faseDeLaRacha; }
        }

        static void Cerrar(string resultado)
        {
            float total = inicio < 0f ? 0f : Time.time - inicio;
            if (fase.Length > 0) fases.AppendLine($"  {fase}: {Time.time - faseDesde:0.0} s");
            string cual = Pendientes().Count > 0 ? Pendientes()[jugadas] : Arg("-escena", "?");
            if (nivel is SP.Horda.HordaDirector o) fases.AppendLine($"  olas superadas {o.Partida.Superadas}, en curso {o.Partida.Ola}, bajas {o.Partida.Bajas}, creados {o.Creados}, sin lugar {o.SinLugar}, reclutas {compras}");
            if (SinProteccion) fases.AppendLine($"  sin proteccion ({(nivel != null ? nivel.MotivoDeDerrota : EstadoDePartida.Causa.ToString())}): caidas {caidas}, levantados {levantados}, quedaron en el piso {enElPiso.Count(x => x != null && !Vivo(x))}, en pie {ActorRegistry.All.Count(x => x != null && x.Team == TeamId.Player && x.Role != RoleType.Civilian && Vivo(x) && x.gameObject.activeInHierarchy)}");
            string informe = $"{cual} {resultado} duracion={total:0.0} s muertos_total={muertosTotal} s peor_racha={peorRacha} s ({peorRachaFase}) forzadas={forzadas} disparos={disparos}\n{fases}";
            if (jugadas == 0) File.WriteAllText(Arg("-salida", "piloto.txt"), informe); else File.AppendAllText(Arg("-salida", "piloto.txt"), informe);
            Debug.Log("[Piloto] " + informe);
            OperacionTerminal.PruebaMantenerE = false;
            if (++jugadas < Pendientes().Count) { Cargar(Pendientes()[jugadas]); return; }
            if (Pendientes().Count == 0 && jugadas < int.Parse(Arg("-repetir", "1"), CultureInfo.InvariantCulture)) { Repetir(); return; }
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Cuadro;
            EditorApplication.Exit(0);
        }
    }
}
