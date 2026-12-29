using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Niveles;
using SP.Player;
using SP.Presentation;

namespace SP.Red
{
    // Solo en un player con "-redcampana anfitrion|cliente1..3 -redsalida <carpeta> -redpartida <201..> [-redphoton [-redwss]] [-redjugadores 2]
    // [-redfin invitado|anfitrion] [-redjugar 40]": procesos distintos juegan la mision con un bot en cada soldado propio. Cada uno anota lo
    // que ve (lugar y vida de cada cuerpo, dos veces por segundo) y Tools/Online/comparar_campana.py los compara. Guion: combate, caida del
    // invitado, reanimar pedido por el invitado, objetivos, victoria, reintentar (recarga de escena) y salida de uno de los dos.
    public sealed partial class PruebaDeCampanaEnRed : MonoBehaviour
    {
        const string Argumento = "-redcampana";

        string quien, carpeta;
        bool anfitrion;
        int partida, jugadores;
        float segundosDeJuego, limite;
        readonly StringBuilder hitos = new StringBuilder(), muestras = new StringBuilder();
        readonly List<float> cuadros = new List<float>();
        int fallas, excepciones;
        long proximaMuestra;
        bool jugar;

        static string Arg(string n, string porDefecto)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, n);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : porDefecto;
        }
        static bool Hay(string n) => Array.IndexOf(Environment.GetCommandLineArgs(), n) >= 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            if (Application.isEditor || !Hay(Argumento)) return;
            var go = new GameObject("PruebaDeCampanaEnRed");
            DontDestroyOnLoad(go);
            go.AddComponent<PruebaDeCampanaEnRed>();
        }

        IEnumerator Start()
        {
            quien = Arg(Argumento, "anfitrion"); anfitrion = quien == "anfitrion";
            carpeta = Arg("-redsalida", "."); partida = int.Parse(Arg("-redpartida", "201")); jugadores = int.Parse(Arg("-redjugadores", "2"));
            segundosDeJuego = float.Parse(Arg("-redjugar", "40"), CultureInfo.InvariantCulture);
            Directory.CreateDirectory(carpeta);
            Application.targetFrameRate = 60;
            // Sin pantalla no hay teclado y PlayerInputDriver no corre (camara de muerte, cambio de soldado): se pone uno que nadie aprieta.
            if (UnityEngine.InputSystem.Keyboard.current == null) UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
            if (UnityEngine.InputSystem.Mouse.current == null) UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Mouse>();
            Application.logMessageReceived += (m, pila, tipo) => { if (tipo == LogType.Exception && !(m.Contains("Instancing is not supported") && SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)) { excepciones++; if (excepciones <= 5) Hito("EXCEPCION " + m + " @ " + pila.Split('\n')[0]); } };
            limite = Time.realtimeSinceStartup + segundosDeJuego + 420f;
            if (!Hay("-redphoton")) Salas.Servicio = new SalasLocales();
            else if (Salas.Servicio.EsSimulado) { Ver(false, "Photon instalado (define SP_FUSION)"); Terminar(); yield break; }

            string archivo = Path.Combine(carpeta, "codigo.txt");
            float inicio = Time.realtimeSinceStartup;
            if (anfitrion)
            {
                Sesion.Abrir(new SesionEnRed(Salas.Servicio.Crear()));
                Sesion.Red.Elegir(partida);
                // Photon tarda en abrir la sala: el codigo se publica igual y el invitado reintenta.
                File.WriteAllText(archivo + ".tmp", Sesion.Red.Codigo); File.Move(archivo + ".tmp", archivo);
                yield return Esperar(() => Sesion.Red.Personas >= jugadores || Sesion.Red.Estado == EstadoDeSala.Terminada, 90f, true);
                Ver(Sesion.Red.Personas >= jugadores, $"entraron {Sesion.Red.Personas} de {jugadores} ({Time.realtimeSinceStartup - inicio:0.0} s) {Sesion.Red.Motivo}");
                if (Sesion.Red.Personas < jugadores) { Terminar(); yield break; }
                Sesion.Red.Empezar(partida, 7);
            }
            else
            {
                yield return Esperar(() => File.Exists(archivo), 60f, false);
                string codigo = File.ReadAllText(archivo);
                for (int intento = 1; ; intento++)
                {
                    Sesion.Abrir(new SesionEnRed(Salas.Servicio.Unirse(codigo)));
                    yield return Esperar(() => Sesion.Red.Estado == EstadoDeSala.Jugando || Sesion.Red.Estado == EstadoDeSala.Terminada, 60f, true);
                    if (Sesion.Red.Estado == EstadoDeSala.Jugando || intento == 6) break;
                    Hito($"intento {intento}: {Sesion.Red.Motivo}");
                    yield return new WaitForSecondsRealtime(3f);
                }
                Ver(Sesion.Red.Estado == EstadoDeSala.Jugando, "entra a la sala con el codigo " + Sesion.Red.Motivo);
                if (Sesion.Red.Estado != EstadoDeSala.Jugando) { Terminar(); yield break; }
            }
            if (Hay("-redpoblado"))
            {
                SP.Vida.Gente.GenteDeNivel.Activa = true; SP.Vida.Fauna.FaunaDeNivel.Activo = true;   // el invitado los ignora: le llegan
            }
            CoopDeCampana.Iniciar();
            yield return Esperar(() => Coop != null && Coop.Jugando && (!anfitrion || Remoto(1) != null || SinSoldado), 120f, false);
            Ver(Coop != null && Coop.Jugando, "la mision arranca: " + SceneManager.GetActiveScene().name);
            if (Coop == null || !Coop.Jugando) { Terminar(); yield break; }
            if (SinSoldado) { yield return GuionSinSoldado(); Terminar(); yield break; }
            jugar = true;
            if (anfitrion) yield return GuionDelAnfitrion(); else yield return GuionDelInvitado();
            Terminar();
        }

        static string Red
        {
            get
            {
#if SP_FUSION
                var t = TransporteFusion.Ultimo;
                if (t != null) return $", ida y vuelta {t.Demora * 1000f:0} ms, fotos no mandadas por atasco {t.Tirados}";
#endif
                return "";
            }
        }
        static CoopDeCampana Coop => CoopDeCampana.Activo;
        static Soldier Yo { get { var d = PlayerInputDriver.Activo; return d != null && d.Brain != null ? d.Brain.Current : null; } }
        static Soldier Remoto(int jugador)
        {
            foreach (var s in ActorRegistry.All) if (s != null && s.Brain != null && s.Brain.IsPossessedByPlayer && s.Brain.IdDeJugador == jugador) return s;
            return null;
        }

        void Hito(string t) { hitos.Append(DateTime.UtcNow.ToString("HH:mm:ss.fff")).Append(' ').Append(t).Append('\n'); Debug.Log($"[PruebaCampana {quien}] {t}"); }
        void Ver(bool ok, string t) { if (!ok) fallas++; Hito((ok ? "OK    " : "FALLA ") + t); }

        IEnumerator Esperar(Func<bool> listo, float segundos, bool mover)
        {
            float hasta = Time.realtimeSinceStartup + segundos;
            while (!listo() && Time.realtimeSinceStartup < hasta) { if (mover) Sesion.Red.Paso(Time.unscaledDeltaTime); yield return null; }
        }

        void Terminar()
        {
            cuadros.Sort();
            if (cuadros.Count > 20)
                Hito($"RENDIMIENTO cuadro mediana {cuadros[cuadros.Count / 2] * 1000f:0.0} ms, p95 {cuadros[(int)(cuadros.Count * 0.95f)] * 1000f:0.0} ms, peor {cuadros[cuadros.Count - 1] * 1000f:0} ms, cuadros {cuadros.Count}");
            Ver(excepciones == 0, $"sin excepciones ({excepciones})");
            File.WriteAllText(Path.Combine(carpeta, quien + "_muestras.csv"), muestras.ToString());
            File.WriteAllText(Path.Combine(carpeta, quien + ".txt"), (fallas == 0 ? "OK\n" : $"FALLA {fallas}\n") + hitos);
            Application.Quit(fallas == 0 ? 0 : 1);
        }

        // ------------------------------------------------------------ guion
        IEnumerator GuionDelAnfitrion()
        {
            var suyo = Remoto(1);
            Ver(suyo != null, "el invitado 1 maneja a " + (suyo != null ? suyo.DisplayName : "nadie"));
            int deEl = 0, bajas = 0; float empezo = Time.unscaledTime;
            var golpe = EventBus.Instance.Subscribe<DamageTakenEvent>(e => { var r = Remoto(1); if (r != null && e.AttackerId == r.Id && e.TargetId != r.Id) { deEl += e.Amount; if (e.RemainingHealth <= 0) bajas++; } });
            // Sal Negra no se abre a los tiros: el anfitrion juega el capitulo con el bot del modo (fusibles, puertas, refugio) y el invitado pelea al lado.
            if (Hay("-redprotegidos")) foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Player) s.Health.Invulnerable = true;
            bool capitulo = SP.Zombis.SalNegraDirector.Activo != null;
            if (capitulo) { SP.Zombis.SalNegraDirector.Automatica = true; quieto = true; }
            Vector3 desde = suyo != null ? suyo.transform.position : default; float recorrido = 0f, traer = 0f; int traidos = 0; bool quedan = true;
            // Hasta el triple si el invitado todavia no le acerto a nadie: el combate lo encuentra cada bot por su cuenta.
            for (float t = 0f; t < segundosDeJuego || (deEl == 0 && t < segundosDeJuego * 3f); t += Time.unscaledDeltaTime)
            {
                if (capitulo && SP.Zombis.SalNegraDirector.Activo.Terminado) break;
                if (capitulo && (latido -= Time.unscaledDeltaTime) <= 0f) { latido = 15f; Latir(); }
                var r = Remoto(1);
                if (r != null) { recorrido = Mathf.Max(recorrido, Vector3.Distance(desde, r.transform.position)); if (r.Health.IsAlive && r.Health.Current < r.Health.MaxHealth / 3) r.Health.Heal(200); }
                if (Yo != null && Yo.Health.IsAlive && Yo.Health.Current < Yo.Health.MaxHealth / 3) Yo.Health.Heal(200);
                // Paso el tiempo y todavia no se cruzo con nadie: se le pone un enemigo a la vista.
                if (!capitulo && t >= segundosDeJuego && r != null && (traer -= Time.unscaledDeltaTime) <= 0f)
                {
                    traer = 6f;
                    var e = ActorRegistry.FindNearest(r.transform.position, x => x.Health.IsAlive && x.Team == TeamId.Enemy && x.gameObject.activeInHierarchy);
                    quedan = e != null;
                    if (!quedan && SP.Horda.HordaDirector.Activo != null) { SP.Horda.HordaDirector.Activo.LlamarYa(); yield return null; continue; }
                    if (!quedan) break;
                    var a = r.transform.position + r.transform.forward * 9f;
                    if (NavMesh.SamplePosition(a, out var libre, 6f, NavMesh.AllAreas)) { e.transform.position = libre.position + Vector3.up * SoldierMotor.PivoteSobrePiso; traidos++; }
                }
                yield return null;
            }
            golpe.Dispose();
            if (capitulo)
            {
                var d = SP.Zombis.SalNegraDirector.Activo;
                Hito($"CAPITULO {d.Nivel.Fase}: {d.TextoObjetivo} · bajas {d.Nivel.Bajas} · golpes del invitado {d.GolpesDeOtros}");
                Ver(d.Nivel.Fase != SP.Zombis.FaseDelNivel.Refugio, "el capitulo avanza en red");
                SP.Zombis.SalNegraDirector.Automatica = false; quieto = false;
            }
            Hito($"MUNDO {Coop.Poblacion}, {Coop.BytesMandados / Mathf.Max(1f, Time.unscaledTime - empezo) / 1024f:0.0} KB por segundo sin contar la envoltura");
            Ver(recorrido > 3f, $"el soldado del invitado se movio en el anfitrion: {recorrido:0.0} m");
            Hito($"TIROS del invitado aceptados {Coop.TirosPedidos}, rechazados {Coop.TirosRechazados}, correcciones de lugar {Coop.Correcciones}");
            if (deEl == 0 && !quedan) Hito("no quedan enemigos vivos: el dano del invitado no se midio en esta corrida");
            else Ver(deEl > 0, $"dano hecho por el invitado, contado en el anfitrion: {deEl}, bajas {bajas}{(traidos > 0 ? $" (se le acercaron enemigos {traidos} veces)" : "")}");

            if (Hay("-redmandos")) yield return MandosDelAnfitrion();

            var olas = SP.Horda.HordaDirector.Activo;
            if (olas != null) { Hito($"OLA {olas.Partida.Ola}, superadas {olas.Partida.Superadas}, bajas {olas.Partida.Bajas}, creados {olas.Creados}"); Ver(olas.Partida.Ola > 0 && olas.Creados > 0 && olas.Partida.Transcurrido < 60f + segundosDeJuego * 3f, "las olas corren"); }

            // Caida del invitado: el anfitrion la decide, el invitado la ve y pasa a otro aliado.
            bool entero = capitulo && SP.Zombis.SalNegraDirector.Activo.Terminado;
            if (entero) { Hito("CAPITULO ENTERO jugado en cooperativo"); File.WriteAllText(Path.Combine(carpeta, "entero.txt"), ""); }
            suyo = entero ? null : Remoto(1);
            bool hayLibre = false; foreach (var x in ActorRegistry.All) hayLibre |= Libre(x);
            if (suyo != null && Vivos() > 2)
            {
                suyo.Health.Ejecutar(-1, false);
                Hito("CAIDA de " + suyo.DisplayName);
                // Vale cualquiera de las dos salidas del juego: pasa a otro aliado, o un aliado llega y lo levanta.
                yield return new WaitForSecondsRealtime(0.5f);
                // Con cuatro personas no sobra ningun aliado: lo levanta otra persona (aca, el anfitrion).
                if (!hayLibre) { yield return new WaitForSecondsRealtime(3f); Hito("sin aliados libres: lo levanta el anfitrion"); Reanimacion.Ejecutar(suyo); }
                yield return Esperar(() => Remoto(1) != null && Remoto(1).Health.IsAlive, 15f, false);
                Ver(Remoto(1) != null && Remoto(1).Health.IsAlive, "tras caer, el invitado maneja a " + (Remoto(1) == null ? "nadie" : Remoto(1).DisplayName + (Remoto(1) == suyo ? (suyo.Health.IsAlive ? " (lo reanimaron)" : " (sigue caido)") : "")));
                yield return new WaitForSecondsRealtime(1f);
                // Un caido al lado del nuevo soldado del invitado, para que el lo levante.
                var otro = Remoto(1);
                if (otro == suyo) foreach (var s in ActorRegistry.All) if (Libre(s)) { suyo = s; suyo.Health.Ejecutar(-1, false); RescateAutomatico.Cancelar(); break; }
                if (otro != null && !suyo.Health.IsAlive)
                {
                    suyo.transform.position = otro.transform.position + otro.transform.right * 1.5f;
                    File.WriteAllText(Path.Combine(carpeta, "revivir.txt"), suyo.DisplayName);
                    yield return Esperar(() => suyo.Health.IsAlive, 20f, false);
                    Ver(suyo.Health.IsAlive, "el invitado reanimo a " + suyo.DisplayName);
                }
            }
            yield return Victoria();

            // Reintentar: recarga la escena y los invitados tienen que seguirlo.
            var fin = GameOutcomeController.Activo;
            int antes = Coop.CargaActual;
            if (fin != null)
            {
                yield return new WaitForSecondsRealtime(4f);
                PuntoDeControlDeNivel.Olvidar();
                if (Hay("-redsiguiente") && fin.BotonSiguiente != null) { Hito("toco SIGUIENTE MISION"); fin.BotonSiguiente.onClick.Invoke(); } else fin.OnRetryClicked();
                yield return Esperar(() => Coop != null && Coop.CargaActual > antes && Coop.Jugando && Remoto(1) != null, 90f, false);
                Ver(Coop != null && Coop.CargaActual > antes && Remoto(1) != null, "el invitado vuelve a jugar en la escena que carga el anfitrion: " + SceneManager.GetActiveScene().name + (SP.Campana.MisionActiva.Actual != null ? " mision " + SP.Campana.MisionActiva.Actual.Numero : ""));
                yield return new WaitForSecondsRealtime(8f);
            }

            if (Arg("-redfin", "invitado") == "anfitrion") { Hito("SALE el anfitrion"); yield break; }
            suyo = Remoto(1);
            File.WriteAllText(Path.Combine(carpeta, "salir.txt"), "");
            yield return Esperar(() => Coop.Red.Personas < jugadores, 30f, false);
            Ver(Coop.Red.Personas < jugadores, "se fue el invitado y el anfitrion lo detecta");
            yield return new WaitForSecondsRealtime(3f);
            Ver(suyo == null || !suyo.Brain.IsPossessedByPlayer, "su soldado volvio a la IA");
            Ver(Coop != null && SceneManager.GetActiveScene().name != "SC_MainMenu", "el anfitrion sigue en la mision");
        }

        static bool Libre(Soldier s) => s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health.IsAlive && s.gameObject.activeInHierarchy && !s.Brain.IsPossessedByPlayer;
        static int Vivos() { int n = 0; foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health.IsAlive && s.gameObject.activeInHierarchy) n++; return n; }

        IEnumerator Victoria()
        {
            var guia = GuiaDeNivel.Actual;
            var fin = GameOutcomeController.Activo;
            if (guia != null)
            {
                int fases = 0;
                while (!guia.Terminado && fases < 30) { Hito("OBJETIVO " + guia.Clave + ": " + guia.TextoObjetivo); yield return new WaitForSecondsRealtime(3f); if (guia.Terminado) break; guia.ForzarSiguiente(); fases++; }
                Ver(guia.Victoria, $"la mision termina en victoria ({fases} objetivos completados a la fuerza)");
            }
            else if (fin != null) { Hito("sin guia de nivel: la victoria se declara directamente"); fin.ShowVictory(); }
            yield return new WaitForSecondsRealtime(2f);
        }

        IEnumerator GuionDelInvitado()
        {
            var primero = Coop.MiSoldado;
            Hito("manejo a " + primero.DisplayName + " (puesto " + Coop.Red.JugadorLocal + ")");
            string revivir = Path.Combine(carpeta, "revivir.txt"), salir = Path.Combine(carpeta, "salir.txt");
            if (SP.Horda.HordaDirector.Activo != null)
            {
                var h = SP.Horda.HordaDirector.Activo;
                yield return new WaitForSecondsRealtime(2f);
                float faltaba = h.Partida.Reloj;
                if (quien == "cliente1") h.LlamarYa();
                yield return Esperar(() => h.Partida.Ola > 0, 4f, false);
                Ver(h.Partida.Ola > 0, $"llame a la ola (faltaban {faltaba:0} s)");
                SP.Horda.EnemigoInfectado uno = null;
                for (float t = 0f; t < 15f && uno == null; t += Time.unscaledDeltaTime) { foreach (var s in ActorRegistry.All) if (s != null && s.Health.IsAlive && s.TryGetComponent(out uno)) break; yield return null; }
                Ver(uno != null, "veo infectados: " + (uno != null ? uno.Especie + ", vida " + uno.Soldado.Health.Current : "ninguno") + ", " + h.TextoObjetivo);
            }
            if (quien == "cliente1" && Hay("-redmandos")) yield return MandosDelInvitado();
            if (Coop == null) { Ver(false, "la partida se corto durante los mandos"); yield break; }
            primero = Coop.MiSoldado ?? primero;
            bool primeroSoy = quien == "cliente1", cayo = false, cambio = false, victoria = false, recargo = false; string objetivo = ""; int objetivos = 0; int carga = Coop.CargaActual; float proximo = 0f, proximoDiag = 0f;
            while (Time.realtimeSinceStartup < limite)
            {
                if (Coop == null) break;   // se corto: el anfitrion se fue
                RehornearSiCambio();
                if (!cayo && primero != null && !primero.Health.IsAlive) { cayo = true; Hito("veo caer a " + primero.DisplayName); }
                if (cayo && !cambio && Time.realtimeSinceStartup > proximoDiag)
                {
                    proximoDiag = Time.realtimeSinceStartup + 2f;
                    var d = PlayerInputDriver.Activo; var act = d != null && d.Brain != null ? d.Brain.Current : null;
                    var libre = act != null ? OrderService.FindNearestFreeAlly(act.transform.position, TeamId.Player, act) : null;
                    Hito($"caido: manejando la muerte {d != null && d.IsHandlingDeath}, camara en transicion {d != null && d.Rig != null && d.Rig.IsTransitioning}, modo {(d != null && d.Rig != null ? d.Rig.Mode.ToString() : "-")}, actual {(act != null ? act.DisplayName : "-")}, libre {(libre != null ? libre.DisplayName : "nadie")}");
                }
                if (cayo && !cambio && Coop.MiSoldado != null && Coop.MiSoldado.Health.IsAlive) { cambio = true; Hito("sigo jugando con " + Coop.MiSoldado.DisplayName); }
                if (Coop.TextoDelObjetivo != objetivo && Coop.TextoDelObjetivo.Length > 0) { objetivo = Coop.TextoDelObjetivo; objetivos++; Hito("OBJETIVO recibido: " + objetivo); }
                if (!victoria && Coop.ResultadoRecibido == "victoria")
                {
                    victoria = true;
                    Hito($"VICTORIA recibida, pantalla visible: {GameOutcomeController.Activo != null && GameOutcomeController.Activo.VictoriaEnPantalla}");
                }
                if (!recargo && Coop.CargaActual != carga && Coop.Jugando) { recargo = true; Hito("sigo al anfitrion a " + SceneManager.GetActiveScene().name + (SP.Campana.MisionActiva.Actual != null ? " mision " + SP.Campana.MisionActiva.Actual.Numero : "") + ", manejo a " + Coop.MiSoldado.DisplayName); }
                if (primeroSoy && Time.realtimeSinceStartup > proximo && File.Exists(revivir))
                {
                    proximo = Time.realtimeSinceStartup + 1.6f;
                    string nombre = File.ReadAllText(revivir);
                    ayudar = null;
                    foreach (var s in ActorRegistry.All) if (s != null && s.DisplayName == nombre && !s.Health.IsAlive) ayudar = s;
                    if (ayudar != null && Coop.MiSoldado != null && Vector3.Distance(ayudar.transform.position, Coop.MiSoldado.transform.position) < 3f) { Hito("pido reanimar a " + nombre); Reanimacion.Ejecutar(ayudar); }
                }
                if (primeroSoy && File.Exists(salir)) { Hito("SALE el invitado"); break; }
                yield return null;
            }
            if (primeroSoy && !File.Exists(Path.Combine(carpeta, "entero.txt"))) { Ver(cayo, "vio su caida"); Ver(cambio, "siguio jugando despues de caer"); }
            Ver(victoria, "recibio la victoria"); Ver(recargo, "siguio la recarga"); Ver(objetivos > 0, "recibio objetivos: " + objetivos);
            if (Coop != null)
            {
                Hito($"RED fotos {Coop.FotosRecibidas}, mayor espera entre fotos {Coop.RetrasoMaximo * 1000f:0} ms, cuerpos {Coop.CuerposReplicados}, cambios de escena aplicados {Coop.Catalogo.Aplicados}, sin par {Coop.Catalogo.SinPar}, tiros {Coop.TirosPedidos}{Red}");
                yield break;
            }
            yield return Esperar(() => SceneManager.GetActiveScene().name == "SC_MainMenu", 30f, false);
            Ver(SceneManager.GetActiveScene().name == "SC_MainMenu", "sin anfitrion vuelve al menu: " + CoopDeCampana.UltimoMotivo);
        }

        // ------------------------------------------------------------ bot y muestras
        readonly NavMeshPath camino = new NavMeshPath();
        Soldier ayudar;       // un caido al que hay que ir antes que a pelear
        float relojDeCamino, girando, sinDar, sinTirarHasta;
        Soldier tirandoA; int vidaDelBlanco;
        int esquina;

        void Update()
        {
            if (!jugar || Coop == null || !Coop.Jugando) return;
            cuadros.Add(Time.unscaledDeltaTime);
            Muestrear();
            if (GameOutcomeController.Activo != null && GameOutcomeController.Activo.IsShowing) return;
            var s = Yo;
            if (s == null || quieto || !s.Health.IsAlive || !s.gameObject.activeInHierarchy || (!anfitrion && Coop.MiSoldado != s)) return;
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            // Lo que el puzle le pide a cada uno (subirse al montacargas): como cualquier persona, va aunque haya infectados lejos.
            Vector3 puestoDelPuzle = default; float radioDelPuesto = 0f;
            bool conPuesto = !anfitrion && SP.Zombis.SalNegraDirector.Activo != null && s.TryGetComponent<SP.Zombis.SupervivienteZombi>(out var yoEnElCapitulo)
                && SP.Zombis.SalNegraDirector.Activo.Nivel.ObjetivoDeAyudante(yoEnElCapitulo, out puestoDelPuzle, out radioDelPuesto, out _);
            var blanco = ayudar == null ? Blanco(s) : null;
            // A lo que no le entra ningun tiro en 8 s se lo deja un rato: se quedaba tirandole a uno del otro lado de una reja y el grupo se iba.
            if (blanco != null && blanco == tirandoA) { if (blanco.Health.Current < vidaDelBlanco) sinDar = 0f; vidaDelBlanco = blanco.Health.Current; if ((sinDar += dt) > 8f) { sinTirarHasta = Time.time + 8f; sinDar = 0f; } }
            else if (blanco != null) { tirandoA = blanco; vidaDelBlanco = blanco.Health.Current; sinDar = 0f; }
            if (!anfitrion && Time.time < sinTirarHasta) blanco = null;
            if (blanco != null && conPuesto && Vector3.Distance(blanco.transform.position, s.transform.position) > 5f) blanco = null;
            if (blanco != null)
            {
                var hacia = blanco.transform.position - s.transform.position;
                s.Motor.LookTowards(blanco.transform.position, dt * 3f);
                girando += dt;
                s.Motor.Move(s.transform.right * (Mathf.Sin(girando * 1.3f) * 0.6f), dt);
                if (Vector3.Angle(s.transform.forward, new Vector3(hacia.x, 0f, hacia.z)) < 12f) PlayerInputDriver.Activo.Brain.Fire(blanco.transform.position + Vector3.up * 0.2f);
                return;
            }
            Vector3 meta = anfitrion ? (CoopDeCampana.ObjetivoActual(out _, out var p) ? p : s.transform.position) : Coop.PuntoDelObjetivo;
            var enemigo = ActorRegistry.FindNearest(s.transform.position, x => x.Health.IsAlive && x.Team == TeamId.Enemy && x.gameObject.activeInHierarchy);
            if (enemigo != null && Vector3.Distance(enemigo.transform.position, s.transform.position) < 90f) meta = enemigo.transform.position;
            // En un capitulo el grupo se espera: el invitado no se va solo atras de los infectados.
            if (!anfitrion && SP.Zombis.SalNegraDirector.Activo is var capitulo && capitulo != null)
            {
                var guia = capitulo.Nivel.Lider();
                if (guia != null && (capitulo.Nivel.HayQueRefugiarse || Vector3.Distance(guia.transform.position, s.transform.position) > 9f)) meta = capitulo.Nivel.HayQueRefugiarse ? capitulo.Nivel.LugarEnElRefugio(2) : guia.transform.position;
            }
            if (conPuesto && ayudar == null)
            {
                meta = puestoDelPuzle;
                if (Vector2.Distance(new Vector2(meta.x, meta.z), new Vector2(s.transform.position.x, s.transform.position.z)) <= radioDelPuesto) return;
            }
            if (ayudar != null) { meta = ayudar.transform.position; if (Vector3.Distance(meta, s.transform.position) < 2f) return; }
            relojDeCamino -= dt;
            if (relojDeCamino <= 0f)
            {
                relojDeCamino = 1f; esquina = 1;
                if (NavMesh.SamplePosition(s.transform.position, out var a, 4f, NavMesh.AllAreas) && NavMesh.SamplePosition(meta, out var b, 8f, NavMesh.AllAreas)) NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino);
            }
            if (camino.corners.Length <= esquina) return;
            var paso = camino.corners[esquina] - s.transform.position; paso.y = 0f;
            if (paso.magnitude < 0.7f) { esquina++; return; }
            s.Motor.LookTowards(s.transform.position + paso, dt * 2f);
            s.Motor.SetRunning(true);
            s.Motor.Move(paso.normalized, dt);
        }

        float latido = 5f;
        void Latir()
        {
            var n = SP.Zombis.SalNegraDirector.Activo.Nivel; var a = new System.Text.StringBuilder();
            foreach (var s in n.Supervivientes)
                a.Append($" {s.Nombre}:{(s.EnPie ? s.Salud.Current.ToString() : s.Estado.ToString())}@({s.transform.position.x:0},{s.transform.position.z:0}){s.Cuerpo.Brain.State}{(s.Dirigido ? "*" : "")}{(s.Cuerpo.Brain.IsPossessedByPlayer ? "P" + s.Cuerpo.Brain.IdDeJugador : "")}");
            Hito($"LATIDO {n.Fase} t {n.Tiempo:0} vivos {n.Horda.CuantosVivos()} bajas {n.Bajas} |{a}");
        }

        // El invitado no rehornea al abrirse una puerta (una persona no lo necesita): este bot, si.
        SP.Zombis.FaseDelNivel faseVista;
        void RehornearSiCambio()
        {
            var d = SP.Zombis.SalNegraDirector.Activo;
            if (d == null || d.Nivel.Fase == faseVista) return;
            faseVista = d.Nivel.Fase; d.Nivel.RehornearNavegacion();
            Hito($"capitulo en {faseVista}, infectados a la vista {SP.Zombis.Infectado.Vivos.Count}, fotos {d.FotosDelCapitulo}");
        }

        static Soldier Blanco(Soldier s)
        {
            Soldier mejor = null; float cerca = 45f;
            foreach (var e in ActorRegistry.All)
            {
                if (e == null || e.Team != TeamId.Enemy || !e.Health.IsAlive || !e.gameObject.activeInHierarchy) continue;
                float d = Vector3.Distance(e.transform.position, s.transform.position);
                if (d >= cerca) continue;
                if (Physics.Linecast(s.transform.position + Vector3.up * 0.5f, e.transform.position + Vector3.up * 0.3f, out var hit, ~0, QueryTriggerInteraction.Ignore)
                    && hit.collider.GetComponentInParent<Soldier>() != e) continue;
                cerca = d; mejor = e;
            }
            return mejor;
        }

        void Muestrear()
        {
            long ms = DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond;
            if (ms < proximaMuestra) return;
            proximaMuestra = ms - ms % 100 + 100;
            Coop.Muestra(muestras, ms);
        }
    }
}
