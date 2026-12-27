using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Zombis;

namespace SP.EditorTools
{
    // Genera Assets/_Project/Scenes/Zombis/SC_ZombiPrototipo.unity (arena gris de 60x60 con obstaculos). No toca escenas de la campana
    // ni la lista de escenas de la build.
    public static class BuilderZombiPrototipo
    {
        public const string Ruta = "Assets/_Project/Scenes/Zombis/SC_ZombiPrototipo.unity";

        [MenuItem("Strategic Point/Zombis/Construir prototipo")]
        public static void Construir()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Armar();
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta));
            EditorSceneManager.SaveScene(escena, Ruta);
        }

        // Arma el modo en la escena abierta (tambien lo usan las comprobaciones, sin guardar).
        public static PrototipoZombi Armar()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.52f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1f; sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(45f, -35f, 0f);

            var raiz = new GameObject("PrototipoZombi");
            var proto = raiz.AddComponent<PrototipoZombi>();
            var arena = new GameObject("Arena").transform;
            var piso = Material(new Color(0.42f, 0.40f, 0.36f));
            var muro = Material(new Color(0.28f, 0.30f, 0.34f));
            Caja(arena, "Piso", new Vector3(0f, -0.5f, 0f), new Vector3(60f, 1f, 60f), piso);
            for (int i = 0; i < 4; i++)
            {
                var giro = Quaternion.Euler(0f, 90f * i, 0f);
                Caja(arena, "Borde" + i, giro * new Vector3(0f, 1f, 30f), giro * new Vector3(60f, 2f, 1f), muro);
                Caja(arena, "Tapia" + i, giro * new Vector3(4f, 1f, 13f), giro * new Vector3(9f, 2f, 1f), muro);
                Caja(arena, "Bloque" + i, giro * new Vector3(15f, 0.75f, 15f), new Vector3(3f, 1.5f, 3f), muro);
            }
            proto.Arena = arena;

            var horda = new GameObject("Horda").AddComponent<HordaZombi>();
            horda.transform.SetParent(raiz.transform, false);
            horda.Puntos = new Transform[8];
            for (int i = 0; i < horda.Puntos.Length; i++)
            {
                var p = new GameObject("Aparicion" + i).transform;
                p.SetParent(raiz.transform, false);
                p.position = Quaternion.Euler(0f, 45f * i, 0f) * new Vector3(0f, 0f, 25f);
                horda.Puntos[i] = p;
            }
            proto.Horda = horda;

            var jugador = new GameObject("Superviviente");
            jugador.transform.position = new Vector3(0f, 1.05f, 0f);
            var cc = jugador.AddComponent<CharacterController>();
            cc.height = 2f; cc.radius = 0.35f;
            proto.Jugador = jugador.AddComponent<SupervivienteZombi>();

            var camara = new GameObject("Camara") { tag = "MainCamera" };
            proto.Camara = camara.AddComponent<Camera>();
            proto.Camara.nearClipPlane = 0.1f; proto.Camara.fieldOfView = 75f;
            camara.AddComponent<AudioListener>();
            camara.transform.position = new Vector3(0f, 1.65f, 0f);
            return proto;
        }

        static Material Material(Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f);
            return m;
        }

        static void Caja(Transform padre, string nombre, Vector3 pos, Vector3 tam, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = nombre;
            g.transform.SetParent(padre, false);
            g.transform.position = pos;
            g.transform.localScale = new Vector3(Mathf.Abs(tam.x), Mathf.Abs(tam.y), Mathf.Abs(tam.z));
            g.GetComponent<Renderer>().sharedMaterial = m;
        }

        // Batch (sin -quit): abre la escena y entra en Play; MedidorZombi mide, escribe y cierra el editor.
        public static void Medir()
        {
            EditorSceneManager.OpenScene(Ruta);
            EditorApplication.isPlaying = true;
        }
    }
}
