using UnityEditor;
using UnityEditor.SceneManagement;

namespace SP.EditorTools
{
    // XVFB=1 Tools/Linux/unity_cola.sh vz -executeMethod SP.EditorTools.VidaZombisPlay.Correr -botvida zombis [-tipos ...] [-video ...] [-atlas ...]
    public static class VidaZombisPlay
    {
        public static void Correr()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorApplication.EnterPlaymode();
        }
    }
}
