using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Secuencias;

namespace SP.EditorTools
{
    // Las escenas de las misiones en vehiculo son un solo objeto: todo lo demas se arma al entrar.
    public static class BuilderSecuencias
    {
        public static string Ruta(int i) => "Assets/_Project/Scenes/Secuencias/" + Catalogo.Escenas[i] + ".unity";

        [MenuItem("Strategic Point/Misiones en vehiculo/Construir escenas")]
        public static void Construir()
        {
            var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < Catalogo.Escenas.Length; i++)
            {
                var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("Mision").AddComponent(Catalogo.Tipos[i]);
                Directory.CreateDirectory(Path.GetDirectoryName(Ruta(i)));
                EditorSceneManager.SaveScene(escena, Ruta(i));
                if (!lista.Exists(e => e.path == Ruta(i))) lista.Add(new EditorBuildSettingsScene(Ruta(i), true));
            }
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        // Player de Linux chico (menu, carga y las tres misiones) para probar lo que el Editor no ve: shaders y codigo recortados.
        // Correrlo: Logs/veh_build/misiones.x86_64 -secuenciarecorrido <carpeta>
        public static void ConstruirPlayerDePrueba()
        {
            var escenas = new List<string> { "Assets/_Project/Scenes/SC_MainMenu.unity", "Assets/_Project/Scenes/SC_Loading.unity" };
            for (int i = 0; i < Catalogo.Escenas.Length; i++) escenas.Add(Ruta(i));
            var informe = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            { scenes = escenas.ToArray(), locationPathName = "Logs/veh_build/misiones.x86_64", target = BuildTarget.StandaloneLinux64, options = BuildOptions.None });
            var r = informe.summary;
            Debug.Log($"[Secuencias] build {r.result}, {r.totalErrors} errores, {r.totalSize / (1024 * 1024)} MB");
            EditorApplication.Exit(r.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }

        // Con -secuenciaauto <carpeta> juega las tres seguidas y cierra (necesita dispositivo grafico para las capturas).
        public static void JugarTodas()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }
    }
}
