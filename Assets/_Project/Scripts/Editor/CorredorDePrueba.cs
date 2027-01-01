using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.Player;

namespace SP.EditorTools
{
    // Corre en Play una corrutina estatica de una prueba tactil (sin teclado ni mouse), junta su informe en Logs/<clave>/informe.txt
    // y cierra el Editor con 0 o 1. La prueba se nombra "Clase.Metodo" porque entrar en Play recarga el dominio.
    public static class CorredorDePrueba
    {
        const string Clave = "sp_prueba_tactil";
        static IEnumerator rutina;
        static readonly List<string> informe = new List<string>();
        static int fallas;
        static float limite;

        public static string Salida => "Logs/" + SessionState.GetString(Clave, "").Split('|').Last();

        public static void Lanzar(string escena, string clase, string metodo, string carpeta)
        {
            SessionState.SetString(Clave, clase + "|" + metodo + "|" + carpeta);
            if (Directory.Exists(Salida)) Directory.Delete(Salida, true);
            EditorSceneManager.OpenScene(escena);
            EditorApplication.isPlaying = true;
        }

        // Antes de que la escena arme su interfaz: ya es un celular (los textos que se escriben una sola vez salen tactiles).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ComoCelular()
        {
            if (SessionState.GetString(Clave, "") == "") return;
            MandoTactilVista.Forzar = true;
            SP.Core.EscalaDeUi.TactilDePrueba = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (SessionState.GetString(Clave, "") == "") return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            if (rutina == null)
            {
                var partes = SessionState.GetString(Clave, "").Split('|');
                Directory.CreateDirectory(Salida);
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                MandoTactilVista.Forzar = true;
                SP.Core.EscalaDeUi.TactilDePrueba = true;
                limite = Time.realtimeSinceStartup + 900f;
                var m = Type.GetType(partes[0]).GetMethod(partes[1], BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                rutina = Aplanar((IEnumerator)m.Invoke(null, null));
            }
            EditorApplication.QueuePlayerLoopUpdate();
            bool sigue;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Anotar(false, "excepcion: " + e); sigue = false; }
            if (sigue) return;
            if (Time.realtimeSinceStartup >= limite) Anotar(false, "se acabo el tiempo");
            informe.Insert(0, (fallas == 0 ? "OK" : "FALLO") + $" {fallas} fallas");
            File.WriteAllLines(Salida + "/informe.txt", informe);
            SessionState.EraseString(Clave);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        public static void Dato(string t) { informe.Add("      " + t); Debug.Log("[Prueba] " + t); File.AppendAllText(Salida + "/avance.txt", t + "\n"); }
        public static void Anotar(bool bien, string t)
        {
            if (!bien) fallas++;
            informe.Add((bien ? "OK    " : "FALLA ") + t);
            Debug.Log("[Prueba] " + informe[informe.Count - 1]);
            File.AppendAllText(Salida + "/avance.txt", informe[informe.Count - 1] + "\n");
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

        public static void SinTeclado()
        {
            Time.captureDeltaTime = 1f / 30f;
            foreach (var d in InputSystem.devices.ToArray()) if (d is Keyboard || d is Mouse) InputSystem.RemoveDevice(d);
            DedosDePrueba.Conectar();
            MandoTactilVista.Asegurar();
        }
    }
}
