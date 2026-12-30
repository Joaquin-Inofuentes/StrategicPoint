using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Ai.Goap;
using SP.Combat;

namespace SP.EditorTools
{
    // Arma SC_GoapDemo y la prueba en modo Play: -executeMethod SP.EditorTools.GoapDemo.ArmarYProbar (sin -quit).
    [InitializeOnLoad]
    public static class GoapDemo
    {
        public const string Escena = "Assets/_Project/Scenes/Goap/SC_GoapDemo.unity";
        const string Clave = "sp.goap.probar";
        const float SegundosDePrueba = 90f;

        static GoapDemo()
        {
            if (SessionState.GetBool(Clave, false)) EditorApplication.update += Vigilar;
        }

        [MenuItem("Strategic Point/GOAP/Armar escena de demostracion")]
        public static void Armar()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var cam = Camera.main;
            cam.transform.position = new Vector3(0f, 34f, -30f);
            cam.transform.rotation = Quaternion.Euler(50f, 0f, 0f);
            var demo = new GameObject("DemoGoap").AddComponent<DemoGoap>();
            demo.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            demo.prefabEnemigo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Enemy.prefab");
            demo.prefabProyectil = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Projectile.prefab").GetComponent<Projectile>();
            Directory.CreateDirectory(Path.GetDirectoryName(Escena));
            EditorSceneManager.SaveScene(escena, Escena);
        }

        public static void ArmarYProbar()
        {
            Armar();
            SessionState.SetBool(Clave, true);
            EditorApplication.update += Vigilar;
            EditorApplication.EnterPlaymode();
        }

        static int capturas;

        static void Vigilar()
        {
            if (!EditorApplication.isPlaying) return;
            SP.Core.RelojDeJuego.PedirEscala(2f);
            if (Time.time > 6f + capturas * 8f && capturas < 4) Capturar(capturas++);
            if (Time.time < SegundosDePrueba) return;
            var sb = new System.Text.StringBuilder("[goap-demo] ejecuciones:");
            for (int i = 0; i < ServicioGoap.Ejecuciones.Length; i++) sb.Append(' ').Append((Acto)i).Append('=').Append(ServicioGoap.Ejecuciones[i]);
            var demo = Object.FindAnyObjectByType<DemoGoap>();
            sb.Append(" rondas=").Append(demo != null ? demo.Rondas : 0).Append(" agentes=").Append(ServicioGoap.Agentes.Count);
            Debug.Log(sb.ToString());
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Vigilar;
            EditorApplication.Exit(0);
        }

        static void Capturar(int n)
        {
            var cam = Camera.main;
            if (cam == null || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            cam.targetTexture = null;
            RenderTexture.active = null;
            Directory.CreateDirectory("Logs/goap");
            File.WriteAllBytes("Logs/goap/demo_" + n + ".png", t.EncodeToPNG());
            Object.DestroyImmediate(t);
            rt.Release();
        }
    }
}
