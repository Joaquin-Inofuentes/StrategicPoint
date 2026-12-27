using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Combat;
using SP.Rts;

namespace SP.EditorTools
{
    // Genera SC_RTS (el director con sus prefabs; el mapa se arma al jugar) y la agrega al build.
    //   XVFB=1 ... -executeMethod SP.EditorTools.BuilderRts.Jugar -rtsauto <carpeta> [-rtsmapa n]   (sin -quit)
    public static class BuilderRts
    {
        public const string Ruta = "Assets/_Project/Scenes/Rts/" + RtsDirector.Escena + ".unity";
        const string Prefabs = "Assets/_Project/Prefabs/";

        [MenuItem("Strategic Point/RTS/Construir escena")]
        public static void Construir()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Asignar(new GameObject("RtsDirector").AddComponent<RtsDirector>());
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Ruta));
            EditorSceneManager.SaveScene(escena, Ruta);
            var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!lista.Exists(e => e.path == Ruta)) lista.Add(new EditorBuildSettingsScene(Ruta, true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        public static void Asignar(RtsDirector d)
        {
            d.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "P_Soldier_Ally.prefab");
            d.prefabEnemigo = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "P_Soldier_Enemy.prefab");
            d.prefabVehiculo = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "P_Vehicle_Blindado.prefab");
            d.prefabProyectil = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "P_Projectile.prefab").GetComponent<Projectile>();
        }

        public static void Jugar()
        {
            EditorSceneManager.OpenScene(Ruta);
            EditorApplication.isPlaying = true;
        }
    }
}
