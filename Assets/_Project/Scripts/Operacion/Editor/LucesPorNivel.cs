using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // A01, punto 10: abre cada nivel en Play CON GRAFICOS y cuenta el aviso de URP "visible additional lights ... exceeds".
    //   XVFB=1 Tools/Linux/unity_cola.sh luces -executeMethod SP.EditorTools.LucesPorNivel.Correr        (sin -quit)
    // Deja una linea "[Luces] <escena> avisos=N encendidas=M" por nivel. La Operacion se recorre ademas objetivo por objetivo.
    public static class LucesPorNivel
    {
        const string Clave = "sp_luces", Indice = "sp_luces_i", Fallas = "sp_luces_f";
        static readonly string[] Escenas =
        {
            "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio", "SC_DominioBruma"
        };
        static int cuadros, avisos, maximo, objetivo;
        static double limite;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            SessionState.SetInt(Indice, 0);
            SessionState.SetInt(Fallas, 0);
            Abrir(0);
        }

        static void Abrir(int i)
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{Escenas[i]}.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
            Application.logMessageReceived -= Contar;
            Application.logMessageReceived += Contar;
        }

        static void Contar(string texto, string pila, LogType tipo)
        {
            if (texto.Contains("visible additional lights")) avisos++;
        }

        static int Encendidas()
        {
            int n = 0;
            foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.enabled && l.type != LightType.Directional) n++;
            return n;
        }

        static void Paso()
        {
            if (limite == 0) limite = EditorApplication.timeSinceStartup + 300;
            int i = SessionState.GetInt(Indice, 0);
            if (!EditorApplication.isPlaying)
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || SessionState.GetBool(Clave + "_abrir", false) == false) return;
                SessionState.SetBool(Clave + "_abrir", false);
                Abrir(i);
                return;
            }
            Application.runInBackground = true;
            Time.captureDeltaTime = 0.1f;
            cuadros++;
            if (cuadros % 10 == 0) maximo = Mathf.Max(maximo, Encendidas());
            bool operacion = Escenas[i] == "SC_Operacion";
            var d = SP.Operacion.OperacionDirector.Instancia;
            // En la Operacion se salta de objetivo en objetivo cada 60 cuadros (los seis).
            if (operacion && d != null && cuadros % 60 == 30 && objetivo < SP.Operacion.OperacionDirector.TotalObjetivos) OperacionPrueba.Arrancar(++objetivo);
            int hasta = operacion ? 60 * (SP.Operacion.OperacionDirector.TotalObjetivos + 1) : 90;
            if (cuadros < hasta && EditorApplication.timeSinceStartup < limite) return;

            Debug.Log($"[Luces] {Escenas[i]} avisos={avisos} encendidas={maximo} cuadros={cuadros}");
            if (avisos > 0 || cuadros < hasta) SessionState.SetInt(Fallas, SessionState.GetInt(Fallas, 0) + 1);
            cuadros = avisos = maximo = objetivo = 0; limite = 0;
            SessionState.SetInt(Indice, i + 1);
            if (i + 1 >= Escenas.Length)
            {
                int f = SessionState.GetInt(Fallas, 0);
                Debug.Log($"[Luces] FIN niveles con aviso o sin completar: {f}");
                SessionState.SetBool(Clave, false);
                EditorApplication.update -= Paso;
                EditorApplication.Exit(f == 0 ? 0 : 1);
                return;
            }
            SessionState.SetBool(Clave + "_abrir", true);
            EditorApplication.isPlaying = false;
        }
    }
}
