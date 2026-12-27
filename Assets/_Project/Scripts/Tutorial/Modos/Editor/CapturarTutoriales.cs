using UnityEditor;
using UnityEditor.SceneManagement;

namespace SP.EditorTools
{
    // XVFB=1 Tools/Linux/unity_cola.sh tutcap -executeMethod SP.EditorTools.CapturarTutoriales.Jugar -tutcaptura Docs/FASE_TOTAL/sub/sub07_capturas
    public static class CapturarTutoriales
    {
        public static void Jugar()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }
    }
}
