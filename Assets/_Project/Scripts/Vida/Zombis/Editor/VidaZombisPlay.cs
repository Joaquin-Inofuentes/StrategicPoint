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

namespace SP.EditorTools
{
    // -executeMethod SP.EditorTools.EscenaDePlaga.Crear : arma Assets/_Project/Scenes/Vida/SC_Vida_Plaga.unity
    public static class EscenaDePlaga
    {
        public const string Ruta = "Assets/_Project/Scenes/Vida/SC_Vida_Plaga.unity";

        public static void Crear()
        {
            var escena = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
            var raiz = new UnityEngine.GameObject("DesfileDePlaga").AddComponent<SP.Vida.Plaga.DesfileDePlaga>();
            var piso = UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Plane);
            piso.transform.localScale = new UnityEngine.Vector3(5f, 1f, 5f); piso.transform.position = new UnityEngine.Vector3(0f, 0f, -12f);
            var camara = new UnityEngine.GameObject("Camara").AddComponent<UnityEngine.Camera>();
            camara.transform.SetParent(raiz.transform, false); camara.transform.localPosition = new UnityEngine.Vector3(0f, 7f, 12f);
            camara.transform.localRotation = UnityEngine.Quaternion.Euler(24f, 180f, 0f); camara.gameObject.AddComponent<UnityEngine.AudioListener>();
            var sol = new UnityEngine.GameObject("Sol").AddComponent<UnityEngine.Light>();
            sol.type = UnityEngine.LightType.Directional; sol.transform.rotation = UnityEngine.Quaternion.Euler(48f, 160f, 0f);
            System.IO.Directory.CreateDirectory("Assets/_Project/Scenes/Vida");
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(escena, Ruta);
        }
    }
}
