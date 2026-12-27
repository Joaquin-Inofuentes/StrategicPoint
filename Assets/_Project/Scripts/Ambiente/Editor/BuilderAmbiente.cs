using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using SP.Ambiente;
using UnityEngine;

namespace SP.EditorTools
{
    // Genera las dos escenas de demostracion (un solo componente cada una) y las suma a la lista de la build.
    public static class BuilderAmbiente
    {
        public static string Ruta(string escena) => "Assets/_Project/Scenes/Ambiente/" + escena + ".unity";

        [MenuItem("Strategic Point/Ambiente/Construir niveles")]
        public static void Construir()
        {
            Crear<NivelVias>(NivelAmbiente.EscenaDeVias);
            Crear<NivelTemporal>(NivelAmbiente.EscenaDeTemporal);
            var lista = EditorBuildSettings.scenes.ToList();
            foreach (var e in new[] { NivelAmbiente.EscenaDeVias, NivelAmbiente.EscenaDeTemporal })
                if (!lista.Any(s => s.path == Ruta(e))) lista.Add(new EditorBuildSettingsScene(Ruta(e), true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        static void Crear<T>(string nombre) where T : NivelAmbiente
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Nivel").AddComponent<T>();
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta(nombre)));
            EditorSceneManager.SaveScene(escena, Ruta(nombre));
        }

        // Batch (sin -quit) con "-ambauto <carpeta>": entra en Play y el bot juega.
        public static void JugarVias() => Jugar(NivelAmbiente.EscenaDeVias);
        public static void JugarTemporal() => Jugar(NivelAmbiente.EscenaDeTemporal);
        static void Jugar(string e) { EditorSceneManager.OpenScene(Ruta(e)); EditorApplication.isPlaying = true; }
    }
}
