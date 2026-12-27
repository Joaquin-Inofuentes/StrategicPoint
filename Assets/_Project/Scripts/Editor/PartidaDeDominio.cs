using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;

namespace SP.EditorTools
{
    // Juega DOMINIO entero en modo Play (PilotoDeDominio contra el comandante) para medir la dificultad sin build:
    //   XVFB=1 ... -executeMethod SP.EditorTools.PartidaDeDominio.Correr -pilotodominio      (sin -quit)
    // Deja en el log el marcador cada 30 s de juego y el resultado.
    public static class PartidaDeDominio
    {
        const string Clave = "sp_partida_dominio";
        static float proximoInforme, limite;
        static bool sembrada;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-escena");
            int d = Array.IndexOf(args, "-dificultad");   // facil | normal | dificil (por defecto, NORMAL)
            var pedida = d >= 0 ? args[d + 1].ToLowerInvariant() : "normal";
            SessionState.SetInt(Clave + "_antes", PlayerPrefs.GetInt(AjustesDePartida.ClaveDeDificultad, -1));
            AjustesDePartida.Dificultad = pedida == "facil" ? NivelDificultad.Facil : pedida == "dificil" ? NivelDificultad.Dificil : NivelDificultad.Medio;
            Debug.Log($"[Partida] dificultad={AjustesDePartida.Dificultad} meta={AjustesDePartida.Meta} minutos={AjustesDePartida.Minutos}");
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{(i >= 0 ? args[i + 1] : "SC_Dominio")}.unity");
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
            if (limite == 0f) limite = (float)EditorApplication.timeSinceStartup + 1500f;
            var d = EditorApplication.isPlaying ? DominioDirector.Activo : null;
            if (d != null && d.Tablero != null)
            {
                Application.runInBackground = true;
                Time.captureDeltaTime = 0.05f;   // paso fijo: el resultado no depende de la velocidad de la maquina
                var m = d.Tablero;
                if (m.Transcurrido >= proximoInforme) { proximoInforme += 30f; Informar(d, "[Partida]"); }
                if (!sembrada) { sembrada = true; UnityEngine.Random.InitState((int)DateTime.Now.Ticks); }
                if (m.Fase == FaseDePartida.Terminada) { Informar(d, $"[Partida] FIN gana {m.Ganador} por {m.Motivo}"); Salir(0); return; }
            }
            if (EditorApplication.timeSinceStartup > limite) { Debug.Log("[Partida] sin terminar"); Salir(2); }
        }

        static void Informar(DominioDirector d, string que)
        {
            var m = d.Tablero;
            int a = 0, e = 0;
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) { if (s.Team == TeamId.Player) a++; else e++; }
            var duenos = "";
            foreach (var b in m.Banderas) duenos += b.Dueno == null ? "-" : b.Dueno == TeamId.Player ? "J" : "E";
            Debug.Log($"{que} t={m.Transcurrido:0}s banderas={duenos} puntos={m.Puntos(TeamId.Player)}-{m.Puntos(TeamId.Enemy)} tropa={a}-{e} " +
                      $"creditos={d.Economia.Creditos(TeamId.Player)}-{d.Economia.Creditos(TeamId.Enemy)} contraofensivas={d.Contraofensivas} reagrupa={d.Reagrupamientos}");
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            int antes = SessionState.GetInt(Clave + "_antes", -1);
            if (antes < 0) PlayerPrefs.DeleteKey(AjustesDePartida.ClaveDeDificultad); else PlayerPrefs.SetInt(AjustesDePartida.ClaveDeDificultad, antes);
            PlayerPrefs.Save();
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
