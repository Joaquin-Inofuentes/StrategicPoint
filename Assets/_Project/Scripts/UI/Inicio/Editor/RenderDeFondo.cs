using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.EditorTools
{
    // Ilustracion del fondo del menu (atardecer: torre con estandarte, escuadra, helicoptero) armada con los modelos del juego.
    //   XVFB=1 Tools/Linux/unity_cola.sh fondo -executeMethod SP.EditorTools.RenderDeFondo.Correr -quit
    // Deja el PNG en Logs/fondo_menu.png; Tools/Arte/estilo_menu.py le pone el cielo y el acabado.
    public static class RenderDeFondo
    {
        const string Mundo = "Assets/_Project/Prefabs/ArteMundo/";

        public static void Correr()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.22f, 0.20f, 0.30f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.55f, 0.30f, 0.20f); RenderSettings.fogStartDistance = 14f; RenderSettings.fogEndDistance = 75f;

            Sol(new Vector3(14f, -55f, 0f), new Color(1f, 0.55f, 0.22f), 2.2f);   // contraluz del atardecer
            Sol(new Vector3(30f, 40f, 0f), new Color(0.35f, 0.45f, 0.75f), 0.55f);

            var suelo = Cubo(new Vector3(0f, -0.5f, 30f), new Vector3(160f, 1f, 120f), new Color(0.16f, 0.12f, 0.10f));
            suelo.name = "Suelo";

            Torre(new Vector3(-9.6f, 0f, 14f), 1f);
            Torre(new Vector3(-19f, 0f, 34f), 0.9f);
            var azar = new System.Random(7);
            for (int i = 0; i < 26; i++)   // ciudad en ruinas al fondo
            {
                float x = -42f + i * 3.4f, alto = 2f + (float)azar.NextDouble() * 5.5f;
                if (x > -4f && x < 6f) alto *= 0.45f;
                Cubo(new Vector3(x, alto * 0.5f, 44f + (float)azar.NextDouble() * 8f), new Vector3(2.8f, alto, 2f), new Color(0.10f, 0.08f, 0.09f));
            }

            // Escuadra a la derecha, mirando a camara.
            Poner("P_Chr_Soldado_Comando", new Vector3(5.6f, 0f, 8.2f), 196f, 1.25f);
            Poner("P_Chr_Soldado_Fusilero", new Vector3(7.5f, 0f, 9.6f), 208f, 1.2f);
            Poner("P_Chr_Soldado_Francotirador", new Vector3(4.6f, 0f, 11.4f), 178f, 1.15f);
            Poner("P_Chr_Soldado_Medico", new Vector3(8.8f, 0f, 12.5f), 214f, 1.15f);
            Poner("P_Chr_Soldado_Explorador", new Vector3(-6.4f, 0f, 12f), 150f, 1.1f);

            Poner("P_Env_Barril", new Vector3(-6.6f, 0f, 9f), 0f, 0.6f);
            Poner("P_Env_Barril", new Vector3(-7.6f, 0f, 9.4f), 40f, 0.6f);
            Poner("P_Env_Barril", new Vector3(-5.6f, 0f, 9.8f), 80f, 0.55f);
            Poner("P_Env_Barricada_Sacos", new Vector3(5.2f, 0f, 7.2f), 8f, 1f);
            Poner("P_Env_Caja_Madera", new Vector3(8.6f, 0f, 8.4f), 20f, 1.1f);
            Poner("P_Env_Escombro_Pila_A", new Vector3(-3.6f, 0f, 16f), 30f, 1.2f);
            Poner("P_Env_Escombro_Pila_B", new Vector3(3f, 0f, 22f), 80f, 1.4f);
            Poner("P_Env_Auto_Quemado", new Vector3(-2.5f, 0f, 27f), 70f, 1f);
            Poner("P_Veh_Tanque", new Vector3(12f, 0f, 24f), 225f, 1f);
            Poner("P_Veh_Heli", new Vector3(7.4f, 8.6f, 22f), 250f, 0.85f);

            var camGo = new GameObject("Camara");
            var cam = camGo.AddComponent<Camera>();
            cam.transform.position = new Vector3(0f, 2.6f, -3.5f);
            cam.transform.rotation = Quaternion.Euler(-6f, 0f, 0f);
            cam.fieldOfView = 46f; cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f);   // el cielo lo pone el acabado
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 };
            cam.targetTexture = rt; cam.Render();
            var activo = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply();
            RenderTexture.active = activo;
            Directory.CreateDirectory("Logs");
            File.WriteAllBytes("Logs/fondo_menu.png", tex.EncodeToPNG());
            cam.targetTexture = null;
        }

        static void Sol(Vector3 giro, Color color, float fuerza)
        {
            var l = new GameObject("Luz").AddComponent<Light>();
            l.type = LightType.Directional; l.color = color; l.intensity = fuerza; l.shadows = LightShadows.Soft;
            l.transform.rotation = Quaternion.Euler(giro);
        }

        static GameObject Cubo(Vector3 pos, Vector3 tam, Color color, float giroZ = 0f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.position = pos; go.transform.localScale = tam; go.transform.rotation = Quaternion.Euler(0f, 0f, giroZ);
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            m.SetFloat("_Smoothness", 0.1f);
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static void Torre(Vector3 p, float k)
        {
            var madera = new Color(0.17f, 0.11f, 0.08f);
            foreach (var (x, z) in new[] { (-1.5f, -1.5f), (1.5f, -1.5f), (-1.5f, 1.5f), (1.5f, 1.5f) })
                Cubo(p + new Vector3(x, 3.5f, z) * k, new Vector3(0.32f, 7f, 0.32f) * k, madera);
            for (int i = 0; i < 3; i++)
            {
                Cubo(p + new Vector3(0f, 1.3f + i * 2f, -1.5f) * k, new Vector3(3.6f, 0.14f, 0.14f) * k, madera, 33f);
                Cubo(p + new Vector3(0f, 1.3f + i * 2f, -1.5f) * k, new Vector3(3.6f, 0.14f, 0.14f) * k, madera, -33f);
            }
            Cubo(p + new Vector3(0f, 7.1f, 0f) * k, new Vector3(4.2f, 0.3f, 4.2f) * k, madera);
            Cubo(p + new Vector3(0f, 7.7f, -2f) * k, new Vector3(4.2f, 0.9f, 0.2f) * k, madera);
            foreach (var x in new[] { -1.8f, 1.8f }) Cubo(p + new Vector3(x, 8.7f, -1.8f) * k, new Vector3(0.2f, 1.6f, 0.2f) * k, madera);
            Cubo(p + new Vector3(0f, 9.6f, 0f) * k, new Vector3(4.8f, 0.45f, 4.8f) * k, new Color(0.11f, 0.09f, 0.09f));
            Cubo(p + new Vector3(0f, 10.1f, 0f) * k, new Vector3(2.8f, 0.6f, 2.8f) * k, new Color(0.11f, 0.09f, 0.09f));
            Cubo(p + new Vector3(0.2f, 4.9f, -1.75f) * k, new Vector3(1.5f, 3.6f, 0.08f) * k, new Color(0.62f, 0.07f, 0.04f));   // estandarte
        }

        static void Poner(string nombre, Vector3 pos, float giro, float escala)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Mundo + nombre + ".prefab");
            if (prefab == null) { Debug.LogWarning("[Fondo] falta " + nombre); return; }
            var go = (GameObject)Object.Instantiate(prefab, pos, Quaternion.Euler(0f, giro, 0f));
            go.transform.localScale *= escala;
        }
    }
}
