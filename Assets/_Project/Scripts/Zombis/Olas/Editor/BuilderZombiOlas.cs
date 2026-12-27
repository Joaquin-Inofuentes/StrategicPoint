using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Enemigos;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // Genera las tres arenas de la supervivencia (SC_ZombiOlas_*): un patio de 40 x 40 con cuatro entradas, los puestos de compra y el
    // decorado de cada lugar. La playa ferroviaria y la represa son provisorias hasta que existan sus capitulos.
    public static class BuilderZombiOlas
    {
        const float Medio = 20f, Hueco = 4.3f;
        static Transform arena;
        static System.Random azar;

        public static string Ruta(string id) => "Assets/_Project/Scenes/Zombis/" + MenuDeOlas.Escena(id) + ".unity";

        [MenuItem("Strategic Point/Zombis/Construir arenas de supervivencia")]
        public static void Construir()
        {
            var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var id in MenuDeOlas.Arenas)
            {
                var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Armar(id);
                Directory.CreateDirectory(Path.GetDirectoryName(Ruta(id)));
                EditorSceneManager.SaveScene(escena, Ruta(id));
                if (!lista.Exists(e => e.path == Ruta(id))) lista.Add(new EditorBuildSettingsScene(Ruta(id), true));
            }
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        // Batch (sin -quit): abre una arena y entra en Play; AutoPartidaOlas la juega.
        public static void JugarEstacion() => Jugar("Estacion");
        public static void JugarPlaya() => Jugar("Playa");
        public static void JugarRepresa() => Jugar("Represa");

        static void Jugar(string id)
        {
            EditorSceneManager.OpenScene(Ruta(id));
            EditorApplication.isPlaying = true;
        }

        // Arma la arena en la escena abierta (tambien lo usan las comprobaciones, sin guardar).
        public static JuegoDeOlas Armar(string id)
        {
            int k = System.Array.IndexOf(MenuDeOlas.Arenas, id);
            azar = new System.Random(4321 + k);
            VestuarioZombi.Reiniciar();
            var raiz = new GameObject("Supervivencia");
            var a = raiz.AddComponent<ArenaDeOlas>();
            var juego = raiz.AddComponent<JuegoDeOlas>();
            juego.Arena = a;
            a.Id = id; a.Titulo = MenuDeOlas.Titulos[k];
            arena = new GameObject("Arena").transform;
            a.Arena = arena;

            Ambiente(k);
            var piso = k == 0 ? Mat("piso_estacion", new Color(0.22f, 0.22f, 0.24f), 0.25f) : k == 1 ? Mat("piso_playa", new Color(0.33f, 0.27f, 0.2f)) : Mat("piso_represa", new Color(0.32f, 0.34f, 0.35f), 0.3f);
            Solido("Piso", V(0, -0.5f, 0), V(90, 1, 90), piso);
            Perimetro(k == 0 ? new Color(0.42f, 0.33f, 0.27f) : k == 1 ? new Color(0.35f, 0.2f, 0.14f) : new Color(0.38f, 0.4f, 0.42f));
            if (k == 0) Estacion(); else if (k == 1) Playa(); else Represa();

            var entradas = new List<Transform>();
            var apariciones = new List<Transform>();
            for (int i = 0; i < 4; i++)
            {
                var fuera = Quaternion.Euler(0f, 90f * i, 0f) * Vector3.forward;
                var lado = Vector3.Cross(Vector3.up, fuera);
                var e = Punto("Entrada" + i, fuera * Medio);
                e.rotation = Quaternion.LookRotation(fuera);
                entradas.Add(e);
                for (int j = -1; j <= 1; j++) apariciones.Add(Punto("Aparicion", fuera * (Medio + 10f + (j == 0 ? 2f : 0f)) + lado * (6f * j)));
                Cono("Marca", fuera * (Medio - 1f) + V(0, 0.012f, 0), 1.1f, 1.1f, 0.006f, 4, Mat("marca", new Color(0.8f, 0.6f, 0.1f)));
                Costra(fuera * (Medio + 4f) + lado * 4f, 1.2f, 14);
            }
            VestuarioZombi.Guardar(arena, k == 0 ? "olas_estacion" : k == 1 ? "olas_playa" : "olas_represa");
            a.Entradas = entradas.ToArray();
            a.Apariciones = apariciones.ToArray();
            a.Salidas = Puntos("Salida", V(-2.5f, 1.05f, -3), V(2.5f, 1.05f, -3), V(-2.5f, 1.05f, 4), V(2.5f, 1.05f, 4));
            a.Puestos = Puntos("Puesto", V(-3.5f, 1.05f, -3.5f), V(3.5f, 1.05f, -3.5f), V(-3.5f, 1.05f, 4.5f), V(3.5f, 1.05f, 4.5f));
            a.PuestoDeTorreta = Punto("PuestoDeTorreta", V(0, 0, 1));
            Cono("BaseDeTorreta", V(0, 0.02f, 1), 0.8f, 0.8f, 0.02f, 12, Mat("base_torreta", new Color(0.55f, 0.4f, 0.08f)));
            a.Municion = Punto("Municion", V(-9, 0.6f, -7));
            Solido("MesaDeMunicion", V(-9, 0.25f, -7.8f), V(1.4f, 0.5f, 0.7f), Mat("mesa", new Color(0.36f, 0.24f, 0.14f)));
            Deco("CajaDeMunicion", V(-9, 0.66f, -7.8f), V(0.8f, 0.32f, 0.5f), Mat("caja", new Color(0.24f, 0.36f, 0.18f), 0.3f));
            Letrero("MUNICION", V(-9, 1.55f, -7.8f), 180f, 0.3f, new Color(0.6f, 1f, 0.5f));
            a.Botiquin = Punto("Botiquin", V(9, 0.6f, -7));
            Solido("MesaDeBotiquines", V(9, 0.25f, -7.8f), V(1.4f, 0.5f, 0.7f), Mat("mesa", new Color(0.36f, 0.24f, 0.14f)));
            Deco("Valija", V(9, 0.68f, -7.8f), V(0.6f, 0.36f, 0.3f), Mat("blanco", new Color(0.82f, 0.81f, 0.76f)));
            Deco("CruzH", V(9, 0.68f, -7.64f), V(0.26f, 0.08f, 0.02f), Mat("rojo", new Color(0.7f, 0.1f, 0.08f)));
            Deco("CruzV", V(9, 0.68f, -7.63f), V(0.08f, 0.26f, 0.02f), Mat("rojo", new Color(0.7f, 0.1f, 0.08f)));
            Letrero("BOTIQUINES", V(9, 1.55f, -7.8f), 180f, 0.3f, new Color(1f, 0.6f, 0.55f));
            a.Radio = Punto("Radio", V(0, 0.6f, -9));
            Solido("MesaDeRadio", V(0, 0.4f, -9.8f), V(1.2f, 0.8f, 0.7f), Mat("mesa", new Color(0.36f, 0.24f, 0.14f)));
            Deco("Radio", V(0, 0.95f, -9.8f), V(0.5f, 0.3f, 0.22f), KitDeEnemigo.Metal);
            Cono("Antena", V(0.2f, 1.35f, -9.8f), 0.012f, 0.008f, 0.55f, 5, KitDeEnemigo.Metal);
            Letrero("RADIO", V(0, 1.75f, -9.8f), 180f, 0.3f, new Color(0.7f, 0.85f, 1f));

            var camara = new GameObject("Camara") { tag = "MainCamera" };
            var cam = camara.AddComponent<Camera>();
            cam.fieldOfView = 75f; cam.nearClipPlane = 0.08f; cam.farClipPlane = 250f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor;
            camara.AddComponent<AudioListener>();
            camara.transform.position = V(0, 1.7f, -3);
            juego.Camara = cam;
            return juego;
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Material Mat(string clave, Color c, float suavidad = 0.1f, Color? emision = null) => KitDeEnemigo.Material("olas_" + clave, c, suavidad, 0f, emision);

        static Transform Punto(string nombre, Vector3 p)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(arena.parent, false);
            t.position = p;
            return t;
        }

        static Transform[] Puntos(string nombre, params Vector3[] ps)
        {
            var t = new Transform[ps.Length];
            for (int i = 0; i < ps.Length; i++) t[i] = Punto(nombre + i, ps[i]);
            return t;
        }

        static GameObject Solido(string nombre, Vector3 centro, Vector3 tam, Material m, float giro = 0f)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = nombre;
            g.transform.SetParent(arena, false);
            g.transform.localPosition = centro;
            g.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            g.transform.localScale = tam;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g;
        }

        static void Cilindro(string nombre, Vector3 pos, float radio, float alto, Material m)
        {
            var g = Solido(nombre, pos + V(0, alto * 0.5f, 0), V(radio * 2f, alto, radio * 2f), m);
            g.GetComponent<MeshFilter>().sharedMesh = MallaProcedural.TroncoDeCono(0.5f, 0.5f, 1f, 16);
        }

        static void Deco(string nombre, Vector3 centro, Vector3 tam, Material m, Vector3? giro = null) =>
            KitDeEnemigo.Pieza(arena, nombre, MallaProcedural.Caja(tam, 0.01f), m, centro, giro);

        static void Cono(string nombre, Vector3 centro, float abajo, float arriba, float alto, int lados, Material m, Vector3? giro = null) =>
            KitDeEnemigo.Pieza(arena, nombre, MallaProcedural.TroncoDeCono(abajo, arriba, alto, lados), m, centro, giro);

        static void Letrero(string texto, Vector3 pos, float giro, float tam, Color color, float ancho = 8f)
        {
            var go = new GameObject("Letrero");
            go.transform.SetParent(arena, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, giro, 0f));
            var t = go.AddComponent<TextMeshPro>();
            t.text = texto; t.fontSize = tam * 10f; t.color = color; t.alignment = TextAlignmentOptions.Center; t.fontStyle = FontStyles.Bold;
            t.rectTransform.sizeDelta = new Vector2(ancho, 3f);
        }

        static void Luz(Vector3 pos, Color color, float intensidad, float alcance)
        {
            var l = new GameObject("Luz").AddComponent<Light>();
            l.transform.SetParent(arena, false);
            l.transform.localPosition = pos;
            l.type = LightType.Point; l.color = color; l.intensity = intensidad; l.range = alcance; l.shadows = LightShadows.None;
        }

        static void Reflector(Vector3 pie, Color color)
        {
            Cono("Poste", pie + V(0, 2.6f, 0), 0.12f, 0.09f, 5.2f, 8, KitDeEnemigo.Metal);
            Deco("Lampara", pie + V(0, 5.3f, 0), V(0.6f, 0.3f, 0.3f), Mat("lampara", new Color(0.9f, 0.85f, 0.7f), 0.5f, new Color(1.6f, 1.3f, 0.8f)));
            Luz(pie + V(0, 4.8f, 0), color, 3.2f, 17f);
        }

        static void Costra(Vector3 centro, float radio, int cuantos)
        {
            var sal = Mat("sal", new Color(0.88f, 0.9f, 0.93f), 0.8f, new Color(0.08f, 0.10f, 0.14f));
            for (int i = 0; i < cuantos; i++)
            {
                float a = (float)azar.NextDouble() * 6.283f, r = (float)azar.NextDouble() * radio, alto = 0.12f + (float)azar.NextDouble() * 0.45f;
                Cono("Cristal", centro + V(Mathf.Cos(a) * r, alto * 0.4f, Mathf.Sin(a) * r), 0.06f + alto * 0.18f, 0.004f, alto, 5, sal,
                    V((float)azar.NextDouble() * 50f - 25f, a * 57f, (float)azar.NextDouble() * 50f - 25f));
            }
        }

        static void Ambiente(int k)
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = k == 0 ? new Color(0.50f, 0.55f, 0.68f) : k == 1 ? new Color(0.62f, 0.50f, 0.43f) : new Color(0.48f, 0.60f, 0.66f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = k == 0 ? new Color(0.11f, 0.14f, 0.23f) : k == 1 ? new Color(0.30f, 0.19f, 0.15f) : new Color(0.13f, 0.20f, 0.25f);
            RenderSettings.fogStartDistance = 28f; RenderSettings.fogEndDistance = 120f;
            var luz = new GameObject(k == 1 ? "Atardecer" : "Luna").AddComponent<Light>();
            luz.type = LightType.Directional; luz.intensity = k == 1 ? 1.15f : 1.05f;
            luz.color = k == 1 ? new Color(1f, 0.62f, 0.38f) : new Color(0.62f, 0.72f, 1f);
            luz.shadows = LightShadows.Soft;
            luz.transform.rotation = Quaternion.Euler(k == 1 ? 24f : 48f, -30f, 0f);
        }

        // Muro de los cuatro lados con un hueco en el medio de cada uno.
        static void Perimetro(Color color)
        {
            var pared = Mat("muro_" + ColorUtility.ToHtmlStringRGB(color), color);
            var oscuro = Mat("oscuro", new Color(0.07f, 0.07f, 0.09f), 0.6f);
            float tramo = Medio - Hueco * 0.5f, centro = Hueco * 0.5f + tramo * 0.5f;
            for (int i = 0; i < 4; i++)
            {
                var giro = Quaternion.Euler(0f, 90f * i, 0f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Solido("Muro", giro * V(s * centro, 1.4f, Medio), V(tramo, 2.8f, 0.5f), pared, 90f * i);
                    VestuarioZombi.Anotar(giro * V(s * Hueco * 0.5f, 0, Medio), giro * V(s * Medio, 0, Medio), giro * Vector3.back, 2.8f, color, false);
                    Deco("Cornisa", giro * V(s * centro, 2.88f, Medio), V(tramo, 0.16f, 0.66f), oscuro, V(0, 90f * i, 0));
                    Deco("Marco", giro * V(s * (Hueco * 0.5f + 0.1f), 1.5f, Medio), V(0.2f, 3f, 0.66f), Mat("amarillo", new Color(0.85f, 0.62f, 0.08f), 0.3f), V(0, 90f * i, 0));
                }
            }
        }

        static void Estacion()
        {
            var blanco = Mat("blanco", new Color(0.82f, 0.81f, 0.76f));
            var rojo = Mat("rojo", new Color(0.7f, 0.1f, 0.08f));
            var oscuro = Mat("oscuro", new Color(0.07f, 0.07f, 0.09f), 0.6f);
            var vidrio = Mat("ventana", new Color(0.9f, 0.7f, 0.35f), 0.5f, new Color(1.1f, 0.75f, 0.3f));
            // Alero de los surtidores (a los costados, sin tapar la vista desde arriba).
            foreach (float x in new[] { -12f, 12f })
            {
                foreach (float z in new[] { 1f, 9f }) Solido("Columna", V(x, 2.2f, z), V(0.4f, 4.4f, 0.4f), blanco);
                Deco("Alero", V(x, 4.5f, 5), V(3.4f, 0.3f, 10f), blanco);
                Deco("Franja", V(x, 4.3f, 5), V(3.5f, 0.12f, 10.1f), rojo);
                foreach (float z in new[] { 3f, 7f })
                {
                    Solido("Surtidor", V(x, 0.8f, z), V(0.6f, 1.6f, 0.9f), rojo);
                    Deco("Visor", V(x - Mathf.Sign(x) * 0.31f, 1.2f, z), V(0.02f, 0.3f, 0.5f), vidrio);
                }
                Luz(V(x, 4f, 5), new Color(1f, 0.9f, 0.75f), 2.6f, 13f);
            }
            Solido("Minimercado", V(-13.5f, 1.6f, 15), V(9, 3.2f, 5), Mat("local", new Color(0.3f, 0.42f, 0.45f)));
            for (int i = 0; i < 3; i++) Deco("Vidriera", V(-16.4f + 2.9f * i, 1.5f, 12.47f), V(2.2f, 1.6f, 0.04f), i == 1 ? oscuro : vidrio);
            Letrero("MINIMERCADO", V(-13.5f, 3.55f, 12.45f), 0f, 0.5f, new Color(1f, 0.85f, 0.4f));
            Letrero("MERIDIANA\nNAFTA · GASOIL", V(12, 5.3f, -0.1f), 0f, 0.45f, new Color(1f, 0.5f, 0.3f));
            Auto(V(11, 0, 14.5f), 70f, new Color(0.16f, 0.27f, 0.4f));
            Auto(V(-13, 0, -14), 20f, new Color(0.45f, 0.1f, 0.08f));
            Auto(V(14, 0, -13), 110f, new Color(0.6f, 0.58f, 0.52f));
            foreach (var p in new[] { V(15, 0, 15), V(16, 0, 14.2f), V(-16, 0, -6) }) Cilindro("Barril", p, 0.33f, 1.1f, rojo);
            Reflector(V(17, 0, -17), new Color(1f, 0.72f, 0.38f));
            Reflector(V(-17, 0, 5), new Color(1f, 0.72f, 0.38f));
        }

        static void Auto(Vector3 pos, float giro, Color color)
        {
            var pintura = Mat("auto_" + ColorUtility.ToHtmlStringRGB(color), color, 0.55f);
            var oscuro = Mat("oscuro", new Color(0.07f, 0.07f, 0.09f), 0.6f);
            var r = Quaternion.Euler(0f, giro, 0f);
            Solido("Carroceria", pos + V(0, 0.75f, 0), V(1.9f, 0.75f, 3.9f), pintura, giro);
            Deco("Cabina", pos + r * V(0, 1.42f, -0.25f), V(1.75f, 0.62f, 1.9f), pintura, V(0, giro, 0));
            Deco("Parabrisas", pos + r * V(0, 1.45f, 0.72f), V(1.6f, 0.45f, 0.04f), oscuro, V(0, giro, 0));
            for (int i = 0; i < 4; i++)
                Cono("Rueda", pos + r * V(i % 2 == 0 ? -0.95f : 0.95f, 0.38f, i < 2 ? -1.3f : 1.3f), 0.38f, 0.38f, 0.26f, 12, oscuro, V(0, giro, 90));
        }

        // Provisoria: vias, vagones y contenedores.
        static void Playa()
        {
            var riel = Mat("riel", new Color(0.3f, 0.3f, 0.33f), 0.6f);
            var durmiente = Mat("durmiente", new Color(0.2f, 0.14f, 0.09f));
            var rueda = Mat("oscuro", new Color(0.07f, 0.07f, 0.09f), 0.6f);
            foreach (float x in new[] { -13f, -6.5f, 13f })
            {
                for (float z = -19f; z <= 19f; z += 1.2f) Deco("Durmiente", V(x, 0.02f, z), V(2.4f, 0.06f, 0.35f), durmiente);
                Deco("Riel", V(x - 0.75f, 0.1f, 0), V(0.1f, 0.12f, 39f), riel);
                Deco("Riel", V(x + 0.75f, 0.1f, 0), V(0.1f, 0.12f, 39f), riel);
            }
            Vagon(V(-13, 0, 10), new Color(0.45f, 0.2f, 0.12f), "SAL 0417", rueda);
            Vagon(V(13, 0, 6), new Color(0.2f, 0.3f, 0.36f), "MERIDIANA", rueda);
            Vagon(V(13, 0, -13), new Color(0.45f, 0.2f, 0.12f), "SAL 0932", rueda);
            var cont = new[] { new Color(0.55f, 0.35f, 0.08f), new Color(0.15f, 0.35f, 0.25f), new Color(0.4f, 0.12f, 0.1f) };
            Solido("Contenedor", V(-13.5f, 1.3f, -13), V(5.5f, 2.6f, 2.5f), Mat("cont0", cont[0]), 25f);
            Solido("Contenedor", V(7, 1.3f, 14.5f), V(5.5f, 2.6f, 2.5f), Mat("cont1", cont[1]));
            Solido("Contenedor", V(7.5f, 3.9f, 14.5f), V(5.5f, 2.6f, 2.5f), Mat("cont2", cont[2]));
            // Grua de carga, fuera del muro.
            foreach (float x in new[] { -24f, -34f }) Deco("PataDeGrua", V(x, 5f, 15), V(0.7f, 10f, 0.7f), Mat("grua", new Color(0.8f, 0.55f, 0.08f)));
            Deco("VigaDeGrua", V(-25f, 10.3f, 15), V(22f, 0.8f, 0.8f), Mat("grua", new Color(0.8f, 0.55f, 0.08f)));
            Deco("Gancho", V(-18f, 7.6f, 15), V(0.1f, 4.6f, 0.1f), riel);
            Letrero("PLAYA DE CARGA\nVIA 3", V(-6, 2.3f, 19.7f), 0f, 0.4f, new Color(1f, 0.85f, 0.4f));
            Reflector(V(17, 0, -17), new Color(1f, 0.7f, 0.4f));
            Reflector(V(-17, 0, 3), new Color(1f, 0.7f, 0.4f));
            Reflector(V(3, 0, 17), new Color(1f, 0.55f, 0.3f));
        }

        static void Vagon(Vector3 p, Color color, string rotulo, Material rueda)
        {
            var m = Mat("vagon_" + ColorUtility.ToHtmlStringRGB(color), color, 0.3f);
            Solido("Vagon", p + V(0, 2f, 0), V(2.8f, 2.6f, 8f), m);
            Deco("Techo", p + V(0, 3.36f, 0), V(2.9f, 0.14f, 8.1f), rueda);
            Solido("Bastidor", p + V(0, 0.55f, 0), V(2.4f, 0.3f, 8f), rueda);
            for (int i = 0; i < 8; i++)
                Cono("Rueda", p + V(i % 2 == 0 ? -0.75f : 0.75f, 0.42f, -3.2f + (i / 2) * 2.13f), 0.42f, 0.42f, 0.16f, 12, rueda, V(0, 0, 90));
            float lado = p.x < 0f ? 1f : -1f;   // la cara que mira al centro
            Deco("Puerta", p + V(1.42f * lado, 1.9f, 0), V(0.04f, 2.2f, 2.2f), rueda);
            Letrero(rotulo, p + V(1.46f * lado, 2.5f, 2.6f), -90f * lado, 0.35f, new Color(0.9f, 0.9f, 0.85f), 4f);
        }

        // Provisoria: coronamiento del dique, agua, tuberias y turbinas.
        static void Represa()
        {
            var hormigon = Mat("hormigon", new Color(0.42f, 0.43f, 0.42f));
            var tubo = Mat("tubo", new Color(0.18f, 0.34f, 0.38f), 0.5f);
            var agua = Mat("agua", new Color(0.04f, 0.12f, 0.18f), 0.95f, new Color(0.01f, 0.04f, 0.06f));
            var baranda = Mat("amarillo", new Color(0.85f, 0.62f, 0.08f), 0.3f);
            Deco("Dique", V(0, 7f, 40), V(70f, 14f, 3f), hormigon);
            for (int i = -4; i <= 4; i++) Deco("Contrafuerte", V(i * 8f, 5f, 38f), V(1.4f, 10f, 1.6f), hormigon);
            for (int i = -2; i <= 2; i++) Deco("Compuerta", V(i * 8f + 4f, 6f, 38.4f), V(3.4f, 4f, 0.2f), tubo);
            Letrero("REPRESA DEL OMBU", V(0, 11.5f, 38.2f), 0f, 1.4f, new Color(0.9f, 0.95f, 1f), 30f);
            foreach (float x in new[] { -41f, 41f }) Deco("Embalse", V(x, 0.03f, 0), V(16f, 0.02f, 76f), agua);
            foreach (float x in new[] { -13f, 13f })
            {
                Cilindro("Turbina", V(x, 0, 11), 2.2f, 1.8f, tubo);
                Cilindro("Eje", V(x, 1.8f, 11), 0.7f, 0.9f, baranda);
                Solido("Tuberia", V(x * 1.3f, 0.6f, -9.5f), V(1.2f, 1.2f, 9f), tubo);
                for (float z = -13f; z <= -6f; z += 3.3f) Deco("Brida", V(x * 1.3f, 0.6f, z), V(1.4f, 1.4f, 0.2f), baranda);
            }
            Solido("SalaDeMando", V(12.5f, 1.5f, -14.5f), V(6f, 3f, 4f), hormigon);
            Deco("Ventanal", V(12.5f, 1.8f, -12.47f), V(4.6f, 1.1f, 0.04f), Mat("ventana_fria", new Color(0.5f, 0.8f, 0.9f), 0.6f, new Color(0.4f, 0.9f, 1f)));
            foreach (var p in new[] { V(-15, 0, -15), V(-13.6f, 0, -15.6f), V(-15.4f, 0, -13.4f) }) Solido("Cajon", p + V(0, 0.6f, 0), V(1.2f, 1.2f, 1.2f), Mat("mesa", new Color(0.36f, 0.24f, 0.14f)), 15f);
            Reflector(V(17, 0, 17), new Color(0.55f, 0.85f, 1f));
            Reflector(V(-17, 0, 17), new Color(0.55f, 0.85f, 1f));
            Reflector(V(-17, 0, -3), new Color(1f, 0.75f, 0.45f));
            Reflector(V(17, 0, -4), new Color(1f, 0.75f, 0.45f));
        }
    }
}
