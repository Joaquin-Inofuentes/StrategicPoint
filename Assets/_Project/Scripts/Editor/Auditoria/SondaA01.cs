using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Entra en Play sin tocar ningun control y anota las luces puntuales/focales encendidas (por nombre) y los avisos de nivel.
    //   unity_cola.sh sonda -nographics -executeMethod SP.EditorTools.SondaA01.Correr -escena SC_Nivel4 -salida /ruta/sonda.txt [-segundos 30]
    [InitializeOnLoad]
    public static class SondaA01
    {
        const string Clave = "SP.SondaA01.activa";
        static int cuadros;
        static readonly StringBuilder lineas = new StringBuilder();

        static SondaA01()
        {
            if (SessionState.GetBool(Clave, false)) Enganchar();
        }

        static string Arg(string nombre, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        public static void Correr()
        {
            string escena = Arg("-escena", "SC_Nivel4");
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets(escena + " t:Scene").Select(AssetDatabase.GUIDToAssetPath)
                .First(p => Path.GetFileNameWithoutExtension(p) == escena));
            SessionState.SetBool(Clave, true);
            Enganchar();
            EditorApplication.isPlaying = true;
        }

        static void Enganchar()
        {
            EditorApplication.update += Paso;
            Application.logMessageReceived += Anotar;
        }

        static void Anotar(string texto, string pila, LogType tipo)
        {
            if (texto.Contains("alarma") || texto.Contains("additional lights") || texto.Contains("SafeMaterial") || tipo == LogType.Exception)
                lineas.AppendLine($"t={Time.timeSinceLevelLoad:0.00} {texto}");
        }

        static void Paso()
        {
            if (!Application.isPlaying) return;
            if (cuadros == 0) { Time.captureDeltaTime = 1f / 30f; Application.runInBackground = true; SP.Core.PartidaGuardada.ModoPrueba = true; }
            ++cuadros;
            if (Time.timeSinceLevelLoad < float.Parse(Arg("-segundos", "20")) && cuadros < 200000) return;
            var luces = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude).Where(l => l.enabled && l.type != LightType.Directional).ToArray();
            lineas.AppendLine($"luces encendidas={luces.Length} tiempo de juego={Time.timeSinceLevelLoad:0.0} s");
            foreach (var g in luces.GroupBy(l => l.name + " <- " + (l.transform.parent != null ? l.transform.parent.name : "-")).OrderByDescending(g => g.Count()))
                lineas.AppendLine($"  {g.Count()}x {g.Key}");
            File.WriteAllText(Arg("-salida", "sonda.txt"), lineas.ToString());
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(0);
        }
    }
}
