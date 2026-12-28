using System.IO;
using System.Linq;
using SP.Galerias;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Genera SC_Galeria (un solo objeto) y la anota en Build Settings.
    //   Tools/Linux/unity_cola.sh galescena -nographics -quit -executeMethod SP.EditorTools.ConstructorDeGalerias.Construir
    public static class ConstructorDeGalerias
    {
        [MenuItem("SP/Galerias/Construir escena")]
        public static void Construir()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Galeria").AddComponent<VisorDeGaleria>();
            Directory.CreateDirectory(Path.GetDirectoryName(VisorDeGaleria.RutaDeEscena));
            EditorSceneManager.SaveScene(escena, VisorDeGaleria.RutaDeEscena);
            var lista = EditorBuildSettings.scenes.ToList();
            if (!lista.Any(s => s.path == VisorDeGaleria.RutaDeEscena)) lista.Add(new EditorBuildSettingsScene(VisorDeGaleria.RutaDeEscena, true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[Galerias] escena construida");
        }
    }
}
