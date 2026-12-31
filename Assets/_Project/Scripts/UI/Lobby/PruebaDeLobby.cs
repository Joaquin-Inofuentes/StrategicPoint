using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Presentation;
using SP.Red;
using SP.Red.Lobby;

namespace SP.UI.Lobby
{
    // Solo en un player con "-redlobby anfitrion|cliente1|cliente2|cliente3 -redsalida <carpeta> [-redvuelta 2] [-redphoton [-redwss]]":
    // cuatro procesos de verdad recorren el lobby tocando los botones de las pantallas (Tools/Online/probar_lobby.sh).
    //   cliente1 acepta la invitacion, se cae sin avisar, vuelve con el mismo id (F5) y acepta de nuevo
    //   cliente2 rechaza, espera los 30 s y queda con una invitacion pendiente cuando la partida empieza
    //   cliente3 entra con el codigo
    // Sin -redphoton la presencia y la sala van por sockets de la misma maquina.
    public sealed class PruebaDeLobby : MonoBehaviour
    {
        const int Partida = 101;
        static string quien, carpeta;
        static int vuelta;
        readonly StringBuilder hitos = new StringBuilder();
        int fallas;

        static string Arg(string n, string otro) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : otro; }
        static bool Hay(string n) => Array.IndexOf(Environment.GetCommandLineArgs(), n) >= 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Preparar()
        {
            if (Application.isEditor || !Hay(ServicioDeLobby.ArgumentoDePrueba)) return;
            quien = Arg(ServicioDeLobby.ArgumentoDePrueba, "anfitrion"); carpeta = Arg("-redsalida", "."); vuelta = int.Parse(Arg("-redvuelta", "1"));
            Directory.CreateDirectory(carpeta);
            string corrida = Arg("-redcanal", Path.GetFileName(carpeta.TrimEnd('/')));   // unica por corrida, tambien entre maquinas
#if SP_FUSION
            CanalFusion.Aparte = "-prueba-" + corrida;
#endif
            ServicioDeLobby.IdentidadDePrueba = new IdentidadDeCliente { ClientId = corrida + "-" + quien, Nombre = quien.ToUpperInvariant(), Instancia = vuelta };
            if (!Hay("-redphoton")) { Canales.Abrir = () => CanalLocal.Abrir(); Salas.Servicio = new SalasLocales(); }
            var go = new GameObject("PruebaDeLobby"); DontDestroyOnLoad(go); go.AddComponent<PruebaDeLobby>();
        }

        void Hito(string t) { hitos.Append(Time.realtimeSinceStartup.ToString("000.0")).Append(' ').Append(t).Append('\n'); Debug.Log($"[PruebaLobby {quien}] {t}"); }
        void Ver(bool ok, string t) { if (!ok) fallas++; Hito((ok ? "OK    " : "FALLA ") + t); }
        void Terminar()
        {
            File.WriteAllText(Path.Combine(carpeta, quien + (vuelta > 1 ? "_vuelta" : "") + ".txt"), (fallas == 0 ? "OK" : $"FALLA {fallas}") + "\n" + hitos);
            Application.Quit(fallas == 0 ? 0 : 1);
        }
        IEnumerator Esperar(Func<bool> listo, float s) { float h = Time.realtimeSinceStartup + s; while (!listo() && Time.realtimeSinceStartup < h) yield return null; }
        static void Marcar(string n, string texto = "") { string r = Path.Combine(carpeta, n); File.WriteAllText(r + ".tmp", texto); if (!File.Exists(r)) File.Move(r + ".tmp", r); }
        static bool Marcado(string n) => File.Exists(Path.Combine(carpeta, n));

        static PantallaDeLobby P => PantallaDeLobby.Abierta;
        static NucleoDeLobby N => ServicioDeLobby.Obtener().Nucleo;
        static bool SeLee(string t) => P != null && P.GetComponentsInChildren<Text>().Any(x => x.text.Contains(t));
        static PantallaDeLobby.Fila De(string c) => P.Filas.FirstOrDefault(f => f.Nombre.text == c);
        static AvisosDeInvitacion.Cartel Cartel => ServicioDeLobby.Obtener().Avisos.Carteles.FirstOrDefault(c => !c.Saliendo);
        static bool EnJuego => SceneManager.GetActiveScene().name == SP.Zombis.MenuSalaZombi.Escena(Partida);

        IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            Application.logMessageReceived += (m, pila, tipo) => { if (tipo == LogType.Exception && !m.Contains("Instancing is not supported")) Ver(false, "EXCEPCION " + m + " @ " + pila.Split('\n')[0]); };
            if (Hay("-redphoton") && Salas.Servicio.EsSimulado) { Ver(false, "falta Photon (SP_FUSION)"); Terminar(); yield break; }
            yield return Esperar(() => MainMenuController.Activo != null, 30f);
            yield return Esperar(() => N.Lobby.Conectado || quien == "cliente3" && Marcado("empieza"), 40f);
            Ver(N.Lobby.Conectado, $"conectado al canal comun en {Time.realtimeSinceStartup:0.0} s {N.Lobby.FallaDelCanal}");
            if (Hay("-redcaida")) yield return Caida(); else if (quien == "anfitrion") yield return Anfitrion(); else if (quien == "cliente1") yield return Cliente1(); else if (quien == "cliente2") yield return Cliente2(); else yield return Cliente3();
            Terminar();
        }

        // Todo lo que decide si a alguien se lo puede invitar, para entender una falla sin repetirla.
        string Estado(string c)
        {
            var f = P != null ? De(c) : null; var l = N.Lobby;
            if (f == null) return c + " sin fila";
            var r = l.Registro(f.ClientId);
            return $"{c}: fila {f.ClientId}, boton {f.Invitar.gameObject.activeSelf}, texto '{f.Estado.text}', registro {(r == null ? "ninguno" : r.Estado + " de hace " + (l.Ahora - r.Desde).ToString("0.0") + " s, n " + r.InviteId)}, puedo {l.PuedoInvitar(f.ClientId)}, ocupados {l.Ocupados}, personas {l.Sala?.Personas.Count}, canal {l.Conectado}";
        }

        IEnumerator Anfitrion()
        {
            N.Bus.Suscribir<CambioLaInvitacion>(x => Hito($"      {x.Registro.ClientId} n {x.Registro.InviteId} -> {x.Registro.Estado}"));
            var raiz = MainMenuController.Activo.transform.parent;
            PantallaDeLobby.Abrir(raiz, Partida); yield return new WaitForSecondsRealtime(0.5f);
            P.BotonCrear.onClick.Invoke();
            yield return Esperar(() => Sesion.Red != null && Sesion.Red.Lista && SeLee(Sesion.Red.Codigo), 40f);
            Ver(SeLee(Sesion.Red.Codigo), "la sala se abre y muestra el codigo");
            yield return Esperar(() => P.Filas.Count == 3, 40f);
            Ver(P.Filas.Count == 3, "ve a los tres disponibles: " + string.Join(", ", P.Filas.Select(f => f.Nombre.text)));

            De("CLIENTE1").Invitar.onClick.Invoke();
            Ver(De("CLIENTE1").Estado.text == "Solicitud enviada", "la fila dice Solicitud enviada");
            yield return Esperar(() => SeLee("Pendiente (hace"), 5f); Ver(SeLee("Pendiente (hace"), "la fila pasa a Pendiente");
            yield return Esperar(() => SeLee("CLIENTE1") && Sesion.Red.Personas == 2 && De("CLIENTE1") == null, 30f);
            Ver(Sesion.Red.Personas == 2 && De("CLIENTE1") == null, "cliente1 acepto y figura en la sala, no en disponibles");

            De("CLIENTE2").Invitar.onClick.Invoke();
            yield return Esperar(() => SeLee("Rechazada (hace"), 15f); float rechazo = Time.realtimeSinceStartup;
            Ver(SeLee("Rechazada (hace") && !De("CLIENTE2").Invitar.gameObject.activeSelf, "cliente2 rechazo y no se lo puede reinvitar");

            Marcar("codigo", Sesion.Red.Codigo);
            yield return Esperar(() => Sesion.Red.Personas == 3 && Sesion.Red.Fichas.Any(f => f.Nombre == "CLIENTE3"), 40f);
            Ver(Sesion.Red.Fichas.Any(f => f.Nombre == "CLIENTE3"), "cliente3 entro con el codigo");

            Marcar("caete"); float caida = Time.realtimeSinceStartup;
            yield return Esperar(() => De("CLIENTE1") != null, 60f);
            Ver(De("CLIENTE1") != null && Sesion.Red.Personas == 2 && P.Filas.Count(f => f.Nombre.text == "CLIENTE1") == 1, $"cliente1 se cayo y volvio: una sola vez, disponible y fuera de la sala ({Time.realtimeSinceStartup - caida:0.0} s)");
            De("CLIENTE1").Invitar.onClick.Invoke();
            yield return Esperar(() => Sesion.Red.Personas == 3, 30f);
            Ver(Sesion.Red.Personas == 3, "cliente1 volvio a entrar por invitacion");

            yield return Esperar(() => De("CLIENTE2") != null && De("CLIENTE2").Invitar.gameObject.activeSelf, 40f);
            float paso = Time.realtimeSinceStartup - rechazo;
            Hito("      " + Estado("CLIENTE2"));
            Ver(paso > 28f && paso < 33f, $"se puede reinvitar al que rechazo a los {paso:0.0} s");
            P.BotonTodos.onClick.Invoke();
            Ver(!P.BotonTodos.interactable && SeLee("INVITAR A TODOS (1"), "INVITAR A TODOS con cuenta regresiva");
            yield return Esperar(() => N.Lobby.EstadoDe(N.Lobby.Disponibles().First().ClientId) == EstadoDeInvitacion.PENDING, 5f);
            Marcar("empieza");
            P.BotonEmpezar.onClick.Invoke();
            yield return Jugar();
            yield return new WaitForSecondsRealtime(3f);
        }

        // -redcaida: el creador desaparece con uno adentro y otro con el cartel en pantalla.
        IEnumerator Caida()
        {
            if (quien == "anfitrion")
            {
                PantallaDeLobby.Abrir(MainMenuController.Activo.transform.parent, Partida); yield return new WaitForSecondsRealtime(0.5f);
                P.BotonCrear.onClick.Invoke();
                yield return Esperar(() => Sesion.Red.Lista && P.Filas.Count == 2, 60f);
                De("CLIENTE1").Invitar.onClick.Invoke();
                yield return Esperar(() => Sesion.Red.Personas == 2, 40f); Ver(Sesion.Red.Personas == 2, "cliente1 adentro");
                De("CLIENTE2").Invitar.onClick.Invoke();
                yield return Esperar(() => Marcado("cartel2"), 10f);
                Terminar0(); System.Diagnostics.Process.GetCurrentProcess().Kill();
            }
            if (quien == "cliente1")
            {
                yield return Aceptar();
                yield return Esperar(() => P.Actual == PantallaDeLobby.Vista.Entrada, 60f);
                Ver(SeLee("La sala se cerró: el creador se fue"), "la sala se cierra con aviso");
                yield return Esperar(() => N.Lobby.Conectado, 20f);
                Ver(N.Lobby.Lugar == EstadoDePresencia.AVAILABLE && N.Lobby.Conectado, "vuelve a disponibles");
                yield break;
            }
            yield return Esperar(() => Cartel != null, 90f); Ver(Cartel != null, "llega el cartel");
            Marcar("cartel2"); float t = Time.realtimeSinceStartup;
            yield return Esperar(() => Cartel == null, 40f);
            Ver(Time.realtimeSinceStartup - t < 18f && Cartel == null, $"el cartel se va con el creador ({Time.realtimeSinceStartup - t:0.0} s)");
        }

        IEnumerator Jugar()
        {
            yield return Esperar(() => EnJuego && Sesion.EnRed && Sesion.Red.Estado == EstadoDeSala.Jugando, 90f);
            Ver(EnJuego && Sesion.EnRed, "arranca la partida elegida, puesto " + Sesion.JugadorLocal);
            yield return new WaitForSecondsRealtime(5f);
            Ver(Sesion.EnRed && Sesion.Red.Estado == EstadoDeSala.Jugando, $"sigue en partida con {Sesion.Red?.Personas} personas");
            Ver(!N.Lobby.Conectado, "en partida solto el canal comun");
            yield return new WaitForSecondsRealtime(2f);
        }

        IEnumerator Aceptar()
        {
            yield return Esperar(() => Cartel != null, 60f);
            Ver(Cartel != null && Cartel.Titulo.text == "ANFITRION TE INVITA", "llega el cartel con quien invita, en la pantalla de inicio");
            if (Cartel == null) yield break;
            Hito("cartel: " + Cartel.Detalle.text.Replace("\n", " / "));
            yield return new WaitForSecondsRealtime(1f);
            float t = Time.realtimeSinceStartup;
            Cartel.Si.onClick.Invoke();
            yield return Esperar(() => P != null && P.Actual == PantallaDeLobby.Vista.Espera && SeLee("ANFITRION  ·  DUEÑO"), 30f);
            Ver(P != null && SeLee("SALA DE ANFITRION") && P.Boxeo.gameObject.activeInHierarchy, $"entra a la sala, ve la bolsa y quien es el dueño ({Time.realtimeSinceStartup - t:0.0} s)");
        }

        IEnumerator Cliente1()
        {
            yield return Aceptar();
            if (vuelta == 1)
            {
                yield return Esperar(() => Marcado("caete"), 90f);
                Terminar0();
                System.Diagnostics.Process.GetCurrentProcess().Kill();   // pestaña cerrada: sin despedirse
            }
            yield return Jugar();
        }
        void Terminar0() => File.WriteAllText(Path.Combine(carpeta, quien + ".txt"), (fallas == 0 ? "OK" : $"FALLA {fallas}") + "\n" + hitos);

        IEnumerator Cliente2()
        {
            yield return Esperar(() => Cartel != null, 90f);
            Ver(Cartel != null, "llega el cartel");
            Cartel?.No.onClick.Invoke();
            yield return new WaitForSecondsRealtime(1f);
            Ver(Cartel == null && P == null, "rechaza y sigue donde estaba");
            yield return Esperar(() => Cartel != null, 120f);
            Ver(Cartel != null, "le vuelve a llegar pasados los 30 s");
            yield return Esperar(() => Marcado("empieza"), 20f);
            yield return Esperar(() => Cartel == null, 5f);
            Ver(Cartel == null && N.Lobby.Lugar == EstadoDePresencia.AVAILABLE, "la partida empezo y el cartel se fue");
        }

        IEnumerator Cliente3()
        {
            yield return Esperar(() => Marcado("codigo"), 120f);
            PantallaDeLobby.Abrir(MainMenuController.Activo.transform.parent); yield return new WaitForSecondsRealtime(0.5f);
            P.BotonUnirse.onClick.Invoke();
            P.GetComponentInChildren<InputField>().text = File.ReadAllText(Path.Combine(carpeta, "codigo")).ToLowerInvariant();
            P.GetComponentsInChildren<Button>().First(b => b.name == "Entrar").onClick.Invoke();
            yield return Esperar(() => P.Actual == PantallaDeLobby.Vista.Espera && SeLee("CLIENTE3 (vos)"), 40f);
            Ver(SeLee("ANFITRION  ·  DUEÑO") && SeLee("CLIENTE1") && SeLee("CLIENTE3 (vos)"), "entra con el codigo en minusculas y ve a los tres");
            yield return Jugar();
        }
    }
}
