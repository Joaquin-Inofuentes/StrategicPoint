using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Rts;

namespace SP.EditorTools
{
    // Fase 8: 30 contra 30 sin economia y el cruce de 8 frente a 8. Escribe TSV y, con SP_VIDEO, graba una batalla.
    // Correr SIN -quit:
    //   Tools/Linux/unity_cola.sh batalla -nographics -buildTarget WebGL -executeMethod SP.EditorTools.SimulacionDeBatalla.Correr -simlote
    //   SP_VIDEO=<carpeta> XVFB=1 Tools/Linux/unity_cola.sh video -buildTarget WebGL -executeMethod SP.EditorTools.SimulacionDeBatalla.Correr [-rtsviejo]
    //   Tools/Linux/montar_tutorial_rts.sh antes_o_despues.mp4 <carpeta>
    // -simlote: antes y despues, los dos mapas, tres semillas (Logs/sim/resumen.tsv y cruce.tsv). Sin el: un caso, con -simmapa n,
    // -simsemilla n, -simsegundos n, -rtsviejo (comportamiento anterior).
    public static class SimulacionDeBatalla
    {
        const string Clave = "sp_simular_batalla";
        static readonly int[] Semillas = { 8, 21, 47 };
        static IEnumerator rutina;

        internal static bool Diagnostico => Hay("-simdiag");
        static bool Hay(string nombre) => Array.IndexOf(Environment.GetCommandLineArgs(), nombre) >= 0;
        static int Numero(string nombre, int porDefecto)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? int.Parse(a[i + 1]) : porDefecto;
        }

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            GrabadorDeJuego.PrepararPantalla();
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Loading.unity");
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
            if (!EditorApplication.isPlaying) return;
            if (rutina == null) { Application.runInBackground = true; rutina = Recorrer(); }
            bool sigue, mal = false;
            try
            {
                GrabadorDeJuego.Cuadro();
                BatallaDeSimulacion.Sonidos?.Cuadro();
                EditorApplication.QueuePlayerLoopUpdate();
                sigue = rutina.MoveNext();
            }
            catch (Exception e) { Debug.LogException(e); sigue = false; mal = true; }
            if (sigue) return;
            BatallaDeSimulacion.TerminarVideo();
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(mal ? 1 : 0);
        }

        // Un paso por cuadro del juego (Editor.update puede llamar varias veces en el mismo).
        internal static IEnumerator Cuadros(int n)
        {
            for (int hasta = Time.frameCount + n; Time.frameCount < hasta;) yield return null;
        }

        static IEnumerator Aplanar(IEnumerator raiz)
        {
            var pila = new Stack<IEnumerator>();
            pila.Push(raiz);
            while (pila.Count > 0)
            {
                if (!pila.Peek().MoveNext()) { pila.Pop(); continue; }
                if (pila.Peek().Current is IEnumerator hijo) { pila.Push(hijo); continue; }
                yield return null;
            }
        }

        static IEnumerator Recorrer() => Aplanar(Casos());

        static IEnumerator Casos()
        {
            Time.captureDeltaTime = 1f / GrabadorDeJuego.PorSegundo;
            // Los paneles del juego que sobreviven a la recarga de escena fallan cada cuadro: sin pila el registro no frena la corrida.
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.None);
            Directory.CreateDirectory("Logs/sim");
            bool lote = Hay("-simlote");
            var batallas = new StringBuilder(BatallaDeSimulacion.Columnas + "\n");
            var cruces = new StringBuilder("modo\tmapa\tsemilla\tllegaron\tvivos_azul\tvivos_rojo\n");
            foreach (bool viejo in lote ? new[] { true, false } : new[] { Hay("-rtsviejo") })
                foreach (int mapa in lote ? new[] { 0, 1 } : new[] { Numero("-simmapa", 1) })
                    foreach (int semilla in lote ? Semillas : new[] { Numero("-simsemilla", Semillas[0]) })
                    {
                        yield return BatallaDeSimulacion.Batalla(viejo, mapa, semilla, Numero("-simsegundos", GrabadorDeJuego.Pedido ? 45 : 90), batallas);
                        File.WriteAllText("Logs/sim/resumen.tsv", batallas.ToString());
                        if (GrabadorDeJuego.Pedido) yield break;
                        yield return BatallaDeSimulacion.Cruce(viejo, mapa, semilla, cruces);
                        File.WriteAllText("Logs/sim/cruce.tsv", cruces.ToString());
                    }
            Debug.Log("[SimulacionDeBatalla]\n" + batallas + "\n" + cruces);
        }
    }
}
