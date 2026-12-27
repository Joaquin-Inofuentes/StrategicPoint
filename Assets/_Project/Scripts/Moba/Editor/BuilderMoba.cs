using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Moba;

namespace SP.EditorTools
{
    // La escena del MOBA solo tiene sol, camara y el conductor: mapa, unidades e interfaz se arman por codigo al jugar.
    public static class BuilderMoba
    {
        public const string Ruta = "Assets/_Project/Scenes/Moba/SC_Moba.unity";

        [MenuItem("Strategic Point/Moba/Construir escena")]
        public static void Construir()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.52f, 0.55f, 0.64f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1.25f; sol.color = new Color(1f, 0.95f, 0.85f); sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            var go = new GameObject("Camara") { tag = "MainCamera" };
            var camara = go.AddComponent<Camera>();
            camara.fieldOfView = 40f; camara.nearClipPlane = 0.5f; camara.farClipPlane = 400f;
            camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color(0.04f, 0.06f, 0.07f);
            go.AddComponent<AudioListener>();
            new GameObject("JuegoMoba").AddComponent<JuegoMoba>().Camara = camara;
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta));
            EditorSceneManager.SaveScene(escena, Ruta);
            var lista = EditorBuildSettings.scenes.ToList();
            if (lista.All(s => s.path != Ruta)) { lista.Add(new EditorBuildSettingsScene(Ruta, true)); EditorBuildSettings.scenes = lista.ToArray(); }
            AssetDatabase.SaveAssets();
        }

        // Batch con XVFB y sin -quit: entra en Play; con -mobaauto juega sola, saca capturas y cierra el editor.
        public static void Jugar()
        {
            EditorSceneManager.OpenScene(Ruta);
            EditorApplication.isPlaying = true;
        }
    }
}
