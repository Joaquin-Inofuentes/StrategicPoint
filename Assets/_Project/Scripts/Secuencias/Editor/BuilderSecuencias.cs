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

        // Con -secuenciaauto <carpeta> juega las tres seguidas y cierra (necesita dispositivo grafico para las capturas).
        public static void JugarTodas()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }
    }
}
