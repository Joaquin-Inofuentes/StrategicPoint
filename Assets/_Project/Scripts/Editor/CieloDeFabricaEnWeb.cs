using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // Una veintena de escenas tiene el cielo de fabrica de Unity: como no es un archivo del proyecto, cada paquete llevaba su copia.
    // En la web usan todas una sola copia, que viaja en "comun". El menu y la carga no muestran cielo.
    sealed class CieloDeFabricaEnWeb : IProcessSceneWithReport
    {
        public const string Copia = "Assets/_Project/FueraDelArranqueWeb/CieloDeFabrica.mat";
        static Material DeFabrica => AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");

        public static void Crear()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Copia)); AssetDatabase.Refresh();
            AssetDatabase.CreateAsset(new Material(DeFabrica), Copia);
        }

        public int callbackOrder => 0;

        public void OnProcessScene(Scene escena, BuildReport informe)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL || RenderSettings.skybox != DeFabrica) return;
            var copia = AssetDatabase.LoadAssetAtPath<Material>(Copia);
            if (copia != null) RenderSettings.skybox = escena.name == "SC_MainMenu" || escena.name == "SC_Loading" ? null : copia;
        }
    }
}
