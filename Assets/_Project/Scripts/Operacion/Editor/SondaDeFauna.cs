using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Vida.Fauna;

namespace SP.EditorTools
{
    // A12-04: cuantos animales puebla de verdad la Operacion (SC_Operacion y sus escenas aditivas), a los 30 s de Play.
    //   Tools/Linux/unity_cola.sh fauna -nographics -executeMethod SP.EditorTools.SondaDeFauna.Correr      (sin -quit)
    public static class SondaDeFauna
    {
        const string Clave = "sp_sonda_fauna";
        static float fin;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Operacion.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            Application.runInBackground = true;
            Time.captureDeltaTime = 0.05f;
            if (fin == 0f) { fin = Time.time + 30f; return; }
            if (Time.time < fin) return;
            var sb = new StringBuilder("[Fauna]");
            int total = 0, vivos = 0;
            foreach (var f in Object.FindObjectsByType<FaunaDeNivel>(FindObjectsSortMode.None))
            {
                int n = 0;
                foreach (var a in f.Animales) if (a != null) { n++; if (a.Vida.IsAlive && a.gameObject.activeInHierarchy) vivos++; }
                total += n;
                sb.Append($" {f.gameObject.scene.name}={n}");
            }
            Debug.Log($"{sb} total={total} activos={vivos}");
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(0);
        }
    }
}
