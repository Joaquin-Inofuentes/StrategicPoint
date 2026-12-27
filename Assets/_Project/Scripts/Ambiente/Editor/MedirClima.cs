using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Niveles;

namespace SP.EditorTools
{
    // Mide un nivel de campana u Operacion jugado por el piloto de grabacion (Assets/ZzGrabador, que en batch juega sin grabar):
    //   unity_cola.sh med -nographics -executeMethod SP.EditorTools.MedirClima.Correr -bot n3 -video Logs/med/n3 -tope 900
    //       [-ambclima si|no] [-sindios]                                                     (sin -quit)
    // Deja una linea "[Medida]" con resultado, duracion de juego, caidas de cada bando, saltos y teletransportes del piloto.
    public static class MedirClima
    {
        const string Clave = "sp_medir_clima";
        static readonly Dictionary<Soldier, int> vida = new Dictionary<Soldier, int>();
        static int danoJ, danoE;
        static int caidasJ, caidasE, saltos, traslados;
        static double limite;
        static float inicio = -1f, proximo;
        static bool enganchado;

        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            System.IO.Directory.CreateDirectory("Logs/med");
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Registro(string texto, string pila, LogType tipo)
        {
            if (texto.StartsWith("[BOT] SALTADO")) saltos++;
            else if (texto.StartsWith("[BOT] TELEPORT")) traslados++;
        }

        static void Paso()
        {
            if (limite == 0) limite = EditorApplication.timeSinceStartup + 1400;
            if (!EditorApplication.isPlaying) return;
            EditorApplication.QueuePlayerLoopUpdate();
            Application.runInBackground = true;
            if (!enganchado) { enganchado = true; Application.logMessageReceived += Registro; }
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-sindios") >= 0 && ModoDios.Activo) ModoDios.Poner(false);
            var guia = GuiaDeNivel.Actual;
            var operacion = SP.Operacion.OperacionDirector.Instancia;
            bool enNivel = guia != null || operacion != null;
            if (enNivel && inicio < 0f) inicio = Time.time;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Health == null) continue;
                int v = s.Health.Current;
                if (vida.TryGetValue(s, out var antes) && v < antes)
                {
                    if (s.Team == TeamId.Player) { danoJ += antes - v; if (v <= 0) caidasJ++; }
                    else { danoE += antes - v; if (v <= 0) caidasE++; }
                }
                vida[s] = v;
            }
            var director = guia as DirectorDeNivelBase;
            if (enNivel && Time.time > proximo) { proximo = Time.time + 30f; Debug.Log($"[Medida] t={Time.time - inicio:0}s {(guia != null ? guia.Clave : operacion.Fase.ToString())} caidas={caidasJ}/{caidasE}"); }
            float tope = float.Parse(Arg("-tope") ?? "900");
            bool fin = director != null && director.Terminado;
            if (operacion != null && operacion.Fase.ToString() == "Completada") fin = true;
            bool vencido = inicio >= 0f && Time.time - inicio > tope || EditorApplication.timeSinceStartup > limite;
            if (!fin && !vencido) return;
            string resultado = fin ? director == null || director.Victoria ? "GANADO" : "PERDIDO: " + director.MotivoDeDerrota : "SIN TERMINAR en " + (guia != null ? guia.Clave : operacion != null ? operacion.Fase.ToString() : "?");
            var clima = UnityEngine.Object.FindFirstObjectByType<SP.Ambiente.ClimaEnModos>();
            string detalle = clima == null ? "sin peligro" : clima.Datos.Peligro + " " + clima.Resumen();
            Debug.Log($"[Medida] FIN {Arg("-bot")} clima={Arg("-ambclima") ?? "por defecto"} resultado={resultado} duracion={Time.time - inicio:0}s caidas_jugador={caidasJ} caidas_enemigas={caidasE} dano_jugador={danoJ} dano_enemigo={danoE} saltos={saltos} teletransportes={traslados} peligro={detalle}");
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(0);
        }
    }
}
