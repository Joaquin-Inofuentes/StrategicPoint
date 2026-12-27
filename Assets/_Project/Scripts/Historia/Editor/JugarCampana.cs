using UnityEditor;
using UnityEditor.SceneManagement;

namespace SP.EditorTools
{
    // Recorre la campana entera en Play:  XVFB=1 Tools/Linux/unity_cola.sh campana -executeMethod SP.EditorTools.JugarCampana.Correr -historiaauto <carpeta>
    public static class JugarCampana
    {
        public static void Correr()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.EnterPlaymode();
        }
    }
}
