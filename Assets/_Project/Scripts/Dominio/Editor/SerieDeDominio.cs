using System;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Combat;
using SP.Core;
using SP.Dominio;

namespace SP.EditorTools
{
    // Serie de partidas de DOMINIO en modo Play con la IA real (PilotoDeDominio contra el comandante), para medir el equilibrio:
    //   Tools/Linux/unity_cola.sh serie -nographics -executeMethod SP.EditorTools.SerieDeDominio.Correr -pilotodominio -escena SC_Dominio -partidas 10
    // Opcional: -dificultad facil|normal|dificil (por defecto normal = MEDIO). Cada partida entra y sale de Play (estado limpio).
    public static class SerieDeDominio
    {
        const string Clave = "sp_serie_dominio";
        static double limiteReal;

        static string Arg(string nombre, string defecto)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : defecto;
        }

        static int Total => int.Parse(Arg("-partidas", "10"), CultureInfo.InvariantCulture);
        static string Resultados { get => SessionState.GetString(Clave + "_res", ""); set => SessionState.SetString(Clave + "_res", value); }
        static int Jugadas => Resultados.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            Resultados = "";
            SessionState.SetInt(Clave + "_sembrada", -1);
            SessionState.SetInt(Clave + "_antes", PlayerPrefs.GetInt(AjustesDePartida.ClaveDeDificultad, -1));
            var pedida = Arg("-dificultad", "normal").ToLowerInvariant();
            AjustesDePartida.Dificultad = pedida == "facil" ? NivelDificultad.Facil : pedida == "dificil" ? NivelDificultad.Dificil : NivelDificultad.Medio;
            // Preferencias fijadas para que la medida sea repetible: las de fabrica.
            AjustesDePartida.Meta = AjustesDePartida.MetaPorDefecto;
            AjustesDePartida.Minutos = 12;
            SP.Ai.Goap.InterruptorGoap.Opcion = true;
            PlayerPrefs.DeleteKey(SP.Adaptativa.Adaptacion.Clave);   // apagada, como de fabrica
            Debug.Log($"[Serie] {Arg("-escena", "SC_Dominio")} x{Total} dificultad={AjustesDePartida.Dificultad} meta={AjustesDePartida.Meta} minutos={AjustesDePartida.Minutos} goap={SP.Ai.Goap.InterruptorGoap.Opcion}");
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{Arg("-escena", "SC_Dominio")}.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (limiteReal == 0) limiteReal = EditorApplication.timeSinceStartup + 1500;
            if (EditorApplication.timeSinceStartup > limiteReal) { Debug.Log("[Serie] partida sin terminar (tope de tiempo real)"); Salir(2); return; }
            if (SessionState.GetBool(Clave + "_saliendo", false))
            {
                if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
                SessionState.SetBool(Clave + "_saliendo", false);
                if (Jugadas >= Total) { Resumir(); Salir(0); return; }
                EditorApplication.isPlaying = true;
                return;
            }
            var d = EditorApplication.isPlaying ? DominioDirector.Activo : null;
            if (d == null || d.Tablero == null) return;
            Application.runInBackground = true;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
            Time.captureDeltaTime = 0.05f;
            // Sin camaras: dibujar no cambia la partida, y sin graficos el dibujado tiro el Editor (senal 11).
            foreach (var c in Camera.allCameras) c.enabled = false;
            if (Time.frameCount % 600 == 0) Debug.Log($"[Serie] t={d.Tablero.Transcurrido:0}s puntos={d.Tablero.Puntos(TeamId.Player)}-{d.Tablero.Puntos(TeamId.Enemy)} banderas={d.Tablero.BanderasDe(TeamId.Player)}-{d.Tablero.BanderasDe(TeamId.Enemy)}");
            var m = d.Tablero;
            // Mismas semillas que la medida de sub01 (1000, 1001...), sembradas al aparecer el director.
            if (SessionState.GetInt(Clave + "_sembrada", -1) != Jugadas)
            {
                SessionState.SetInt(Clave + "_sembrada", Jugadas);
                UnityEngine.Random.InitState(1000 + Jugadas);
            }
            if (Time.frameCount % 600 == 0)
            {
                int obst = UnityEngine.Object.FindObjectsByType<UnityEngine.AI.NavMeshObstacle>(FindObjectsSortMode.None).Length;
                Debug.Log($"[Serie] obstaculos={obst} vehiculos={SP.Vehicles.Vehicle.Todos.Count}");
            }
            if (m.Fase != FaseDePartida.Terminada) return;

            string linea = string.Format(CultureInfo.InvariantCulture, "{0};{1};{2};{3};{4:0}", m.Ganador, m.Motivo, m.Puntos(TeamId.Player), m.Puntos(TeamId.Enemy), m.Transcurrido);
            Resultados += linea + "\n";
            Debug.Log($"[Serie] partida {Jugadas}/{Total}: {linea} contraofensivas={d.Contraofensivas} reagrupa={d.Reagrupamientos}");
            limiteReal = EditorApplication.timeSinceStartup + 1500;
            SessionState.SetBool(Clave + "_saliendo", true);
            EditorApplication.isPlaying = false;
        }

        static void Resumir()
        {
            var lineas = Resultados.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int ganadas = lineas.Count(l => l.StartsWith(TeamId.Player.ToString() + ";"));
            Debug.Log($"[Serie] FIN {Arg("-escena", "SC_Dominio")}: el piloto gana {ganadas}/{lineas.Length}\n{Resultados}");
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            SessionState.SetBool(Clave + "_saliendo", false);
            int antes = SessionState.GetInt(Clave + "_antes", -1);
            if (antes < 0) PlayerPrefs.DeleteKey(AjustesDePartida.ClaveDeDificultad); else PlayerPrefs.SetInt(AjustesDePartida.ClaveDeDificultad, antes);
            PlayerPrefs.Save();
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
