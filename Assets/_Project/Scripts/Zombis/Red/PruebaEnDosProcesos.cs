using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Red;
using SP.Zombis.Olas;

namespace SP.Zombis
{
    // Solo en un player con "-redlocal anfitrion|cliente -redsalida <carpeta> -redpartida <1-7|101-103>": dos procesos juegan la misma
    // partida por TransporteLocal (o Photon con -redphoton) y cada uno anota las huellas de las fotos. El bot del cliente decide mirando SU replica.
    public sealed class PruebaEnDosProcesos : MonoBehaviour
    {
        public const string Argumento = "-redlocal";
        const float TopeDeSegundos = 600f;

        bool anfitrion;
        string carpeta, codigoEnDisco;
        int partida;
        readonly StringBuilder fotos = new StringBuilder();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            if (i < 0 || Application.isEditor) return;
            var go = new GameObject("PruebaEnDosProcesos");
            DontDestroyOnLoad(go);
            var p = go.AddComponent<PruebaEnDosProcesos>();
            p.anfitrion = args[i + 1] == "anfitrion";
            p.carpeta = args[Array.IndexOf(args, "-redsalida") + 1];
            p.partida = int.Parse(args[Array.IndexOf(args, "-redpartida") + 1]);
            p.codigoEnDisco = Path.Combine(p.carpeta, "codigo.txt");
        }

        void Terminar(string resultado, int salida)
        {
            string quien = anfitrion ? "anfitrion" : "cliente";
            File.WriteAllText(Path.Combine(carpeta, quien + "_fotos.txt"), fotos.ToString());
            File.WriteAllText(Path.Combine(carpeta, quien + ".txt"), resultado + "\n");
            Debug.Log("[DosProcesos] " + quien + ": " + resultado);
            Application.Quit(salida);
        }

        IEnumerator Start()
        {
            Application.targetFrameRate = 30;
            Directory.CreateDirectory(carpeta);
            GuardadoZombi.RutaDePrueba = Path.Combine(carpeta, "partida.json");
            // Con -redphoton queda el servicio por defecto: con SP_FUSION es Photon (sin probar); sin el, una red simulada que no sirve aca.
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-redphoton") < 0) Salas.Servicio = new SalasLocales();
            else if (Salas.Servicio.EsSimulado) { Terminar("FALLA -redphoton necesita el define SP_FUSION y el SDK de Photon", 1); yield break; }
            float limite = Time.realtimeSinceStartup + 60f;
            if (anfitrion)
            {
                Sesion.Abrir(new SesionEnRed(Salas.Servicio.Crear()));
                File.WriteAllText(codigoEnDisco, Sesion.Red.Codigo);
                while (Sesion.Red.Personas < 2)
                {
                    Sesion.Red.Paso(Time.unscaledDeltaTime);
                    if (Time.realtimeSinceStartup > limite) { Terminar("FALLA no entro nadie", 1); yield break; }
                    yield return null;
                }
                Sesion.Red.Empezar(partida, 7);
            }
            else
            {
                while (!File.Exists(codigoEnDisco)) yield return null;
                Sesion.Abrir(new SesionEnRed(Salas.Servicio.Unirse(File.ReadAllText(codigoEnDisco))));
                while (Sesion.Red.Estado != EstadoDeSala.Jugando)
                {
                    Sesion.Red.Paso(Time.unscaledDeltaTime);
                    if (Sesion.Red.Estado == EstadoDeSala.Terminada || Time.realtimeSinceStartup > limite) { Terminar("FALLA no entro: " + Sesion.Red.Motivo, 1); yield break; }
                    yield return null;
                }
            }
            SceneManager.LoadScene(MenuSalaZombi.Escena(partida));
            yield return null; yield return null;   // Awake y Start de la escena
            if (partida >= MenuSalaZombi.PrimeraArena) yield return Arena(); else yield return Capitulo();
        }

        int fotosAplicadas, distintas;

        static T DeLaEscena<T>() where T : Component
        {
            foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var c = raiz.GetComponentInChildren<T>(true);
                if (c != null) return c;
            }
            return null;
        }

        void Anotar(JuegoEnRed red, IMundoEnRed mundo)
        {
            red.AlMandar = d => fotos.Append(red.Sesion.UltimaFotoEnviada).Append(' ').Append(EstadoDeRed.Huella(d).ToString("x16")).Append('\n');
            // Cliente: lo recibido, y lo que su propio mundo vuelve a armar despues de aplicarlo.
            red.AlReplicar = d =>
            {
                fotosAplicadas++;
                if (EstadoDeRed.Huella(mundo.Capturar().Escribir()) != EstadoDeRed.Huella(d)) distintas++;
                fotos.Append(red.Sesion.NumeroDelUltimoEstado).Append(' ').Append(EstadoDeRed.Huella(d).ToString("x16")).Append('\n');
            };
        }

        string Resumen(string como) =>
            anfitrion ? "OK " + como : (distintas == 0 && fotosAplicadas > 100 ? "OK " : "FALLA ") + $"{como}; fotos aplicadas {fotosAplicadas}, replicas distintas {distintas}";

        IEnumerator Capitulo()
        {
            var juego = DeLaEscena<JuegoZombi>();
            juego.enabled = false;   // la maneja la prueba: sin teclado
            var n = juego.Nivel;
            Anotar(juego.Red, n);
            juego.TerminarCinematica();
            if (anfitrion) n.Automatico = true;
            BotZombi piloto = null;
            float t = 0f, despues = 0f, horneo = 0f, empezo = Time.realtimeSinceStartup;
            while (despues < 3f)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.1f);
                t = Time.realtimeSinceStartup - empezo;
                juego.Red.Sesion.Paso(Time.unscaledDeltaTime);
                if (juego.Red.Sesion.Estado == EstadoDeSala.Terminada) break;
                if (!anfitrion && t >= horneo) { horneo = t + 2f; n.RehornearNavegacion(); }   // las puertas que abrio la autoridad
                var comando = new ComandoDeJugador();
                if (!anfitrion && n.Fase != FaseDelNivel.Completado)
                    comando = (piloto ??= new BotZombi(n, n.Supervivientes[Sesion.JugadorLocal], 500) { SinAtajos = true, Demora = 0.1f })
                        .Comando(dt, n.Lider() == n.Supervivientes[Sesion.JugadorLocal]);   // si el lider cae, manda el que queda primero
                if (!juego.EnCinematica) juego.Avanzar(comando, dt); else juego.Red.Paso(dt);
                if (n.Fase == FaseDelNivel.Completado) despues += dt;
                if (t > TopeDeSegundos) { Terminar($"FALLA no termino: {n.Fase} {n.TextoDelObjetivo()}", 1); yield break; }
                yield return null;
            }
            string como = $"{n.Fase} en {t:0}s, bajas {n.Bajas}, derrotas {n.Derrotas}";
            if (n.Fase != FaseDelNivel.Completado) Terminar("FALLA se corto antes: " + como, 1);
            else Terminar(Resumen(como), 0);
        }

        IEnumerator Arena()
        {
            var juego = DeLaEscena<JuegoDeOlas>();
            juego.enabled = false;
            var a = juego.Arena;
            Anotar(juego.Red, a);
            if (anfitrion) a.Automatico = true;
            BotDeOlas piloto = null;
            float t = 0f, despues = 0f, empezo = Time.realtimeSinceStartup;
            while (despues < 3f)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.1f);
                t = Time.realtimeSinceStartup - empezo;
                juego.Red.Sesion.Paso(Time.unscaledDeltaTime);
                if (juego.Red.Sesion.Estado == EstadoDeSala.Terminada) break;
                var comando = anfitrion ? default : (piloto ??= new BotDeOlas(a, a.Supervivientes[Sesion.JugadorLocal], 500)).Comando(dt, false);
                juego.Avanzar(comando, dt);
                if (a.Superadas >= 2 || a.Estado == EstadoDeOlas.Terminada) despues += dt;
                if (t > TopeDeSegundos) { Terminar($"FALLA sin terminar: ola {a.Ola}", 1); yield break; }
                yield return null;
            }
            string como = $"{a.Superadas} olas en {t:0}s, bajas {a.Bajas}";
            if (a.Superadas < 2) Terminar("FALLA " + como, 1);
            else Terminar(Resumen(como), 0);
        }
    }
}
