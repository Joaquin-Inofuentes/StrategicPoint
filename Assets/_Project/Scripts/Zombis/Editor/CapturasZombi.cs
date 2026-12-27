using System;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace SP.EditorTools
{
    // Batch (sin -quit): abre el capitulo "-cap N" y entra en Play; con "-zombiauto <carpeta>" AutoPartidaZombi lo juega, saca capturas y cierra.
    public static class CapturasZombi
    {
        public static void JugarCapitulo()
        {
            var args = Environment.GetCommandLineArgs();
            int n = int.Parse(args[Array.IndexOf(args, "-cap") + 1]);
            EditorSceneManager.OpenScene(BuilderZombiCampana.Ruta(n));
            EditorApplication.isPlaying = true;
        }
    }
}
