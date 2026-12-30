using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Core;
using SP.Niveles;

namespace SP.EditorTools
{
    // Prueba en modo juego (la IA no dispara en modo Editor, por eso no es una Coherencia): carga N4, no toca ningun control y
    // sale con codigo 1 si la alarma suena en los primeros N segundos. A01: saltaba sola a los 3,4 s.
    //   unity_cola.sh sigilo -nographics -executeMethod SP.EditorTools.PruebaDeSigiloN4.Correr [-segundos 45]
    [InitializeOnLoad]
    public static class PruebaDeSigiloN4
    {
        const string Clave = "SP.PruebaDeSigiloN4.activa";
        static int cuadros;

        static PruebaDeSigiloN4()
        {
            if (SessionState.GetBool(Clave, false)) EditorApplication.update += Cuadro;
        }

        public static void Correr()
        {
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets("SC_Nivel4 t:Scene").Select(AssetDatabase.GUIDToAssetPath)
                .First(p => Path.GetFileNameWithoutExtension(p) == "SC_Nivel4"));
            SessionState.SetBool(Clave, true);
            EditorApplication.update += Cuadro;
            EditorApplication.isPlaying = true;
        }

        static void Cuadro()
        {
            if (!Application.isPlaying) return;
            if (cuadros++ == 0) { Time.captureDeltaTime = 1f / 30f; Application.runInBackground = true; PartidaGuardada.ModoPrueba = true; }
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                foreach (var c in Camera.allCameras) c.cullingMask = 0;
            var d = UnityEngine.Object.FindAnyObjectByType<Nivel4_RefineriaEnLlamas>();
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-segundos");
            float limite = i >= 0 ? float.Parse(args[i + 1], System.Globalization.CultureInfo.InvariantCulture) : 45f;
            if (d != null && d.Alarma) Cerrar(false, $"la alarma salto sola a los {Time.timeSinceLevelLoad:0.0} s");
            else if (d != null && d.Reloj >= limite) Cerrar(true, $"{d.Reloj:0} s sin alarma");
            else if (cuadros > 100000) Cerrar(false, "el nivel no avanzo");
        }

        static void Cerrar(bool ok, string detalle)
        {
            Debug.Log("[SigiloN4] " + (ok ? "OK " : "FALLA ") + detalle);
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Cuadro;
            EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
