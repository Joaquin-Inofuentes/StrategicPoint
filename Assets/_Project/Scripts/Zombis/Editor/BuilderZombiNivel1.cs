using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Enemigos;
using SP.Zombis;

namespace SP.EditorTools
{
    // Genera SC_Zombi_N1 ("Turno de noche"): refugio de inicio, calle del pueblo, estacion de servicio y comisaria, con blockout vestido
    // por codigo (todo original). La agrega al final de la lista de la build sin tocar las escenas de la campana.
    public static class BuilderZombiNivel1
    {
        public const string Ruta = "Assets/_Project/Scenes/Zombis/SC_Zombi_N1.unity";

        internal static Transform arena;
        internal static readonly List<Light> lucesDeEnergia = new List<Light>();
        internal static readonly List<Renderer> cartelesDeEnergia = new List<Renderer>();
        internal static System.Random azar;

        [MenuItem("Strategic Point/Zombis/Construir capitulo 1")]
        public static void Construir()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Armar();
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta));
            EditorSceneManager.SaveScene(escena, Ruta);
            var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!lista.Exists(e => e.path == Ruta))
            {
                lista.Add(new EditorBuildSettingsScene(Ruta, true));
                EditorBuildSettings.scenes = lista.ToArray();
            }
            AssetDatabase.SaveAssets();
        }

        // Arma el capitulo en la escena abierta (tambien lo usan las comprobaciones, sin guardar).
        public static JuegoZombi Armar()
        {
            azar = new System.Random(1234);
            lucesDeEnergia.Clear(); cartelesDeEnergia.Clear();
            VestuarioZombi.Reiniciar();
            Ambiente();
            var raiz = new GameObject("NivelZombi");
            var nivel = raiz.AddComponent<NivelZombi>();
            var juego = raiz.AddComponent<JuegoZombi>();
            juego.Nivel = nivel;
            arena = new GameObject("Arena").transform;
            nivel.Arena = arena;

            Suelos();
            RefugioDeInicio(nivel);
            Calle(nivel);
            Plaza(nivel);
            Estacion(nivel);
            CasetaDelGenerador(nivel);
            Comisaria(nivel);
            Callejones();
            Puntos(nivel);
            Fondo();
            DecoradoZombi.Pueblo();
            VestuarioZombi.Guardar(arena, "pueblo");

            nivel.LucesDeEnergia = lucesDeEnergia.ToArray();
            nivel.CartelesDeEnergia = cartelesDeEnergia.ToArray();
            nivel.Recorrido = new[] { V(0, 0, 2), V(0, 0, 54), V(20, 0, 58), V(40, 0, 66), V(40, 0, 88) };

            var camara = new GameObject("Camara") { tag = "MainCamera" };
            var cam = camara.AddComponent<Camera>();
            cam.fieldOfView = 75f; cam.nearClipPlane = 0.08f; cam.farClipPlane = 250f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor;
            camara.AddComponent<AudioListener>();
            camara.transform.position = V(0, 1.7f, 2);
            juego.Camara = cam;
            return juego;
        }

        internal static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        internal static void Ambiente()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.50f, 0.54f, 0.68f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.10f, 0.13f, 0.21f);
            RenderSettings.fogStartDistance = 28f; RenderSettings.fogEndDistance = 135f;
            var luna = new GameObject("Luna").AddComponent<Light>();
            luna.type = LightType.Directional; luna.intensity = 1.05f; luna.color = new Color(0.62f, 0.72f, 1f); luna.shadows = LightShadows.Soft;
            luna.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        }

        // ------------------------------------------------------------ piezas
        internal static Material Mat(string clave, Color c, float suavidad = 0.1f, Color? emision = null) => KitDeEnemigo.Material("n1_" + clave, c, suavidad, 0f, emision);

        internal static Material Asfalto => Mat("asfalto", new Color(0.16f, 0.16f, 0.18f), 0.25f);
        internal static Material Tierra => Mat("tierra", new Color(0.34f, 0.29f, 0.23f));
        internal static Material Vereda => Mat("vereda", new Color(0.42f, 0.41f, 0.39f));
        internal static Material Madera => Mat("madera", new Color(0.36f, 0.24f, 0.14f));
        internal static Material Metal => Mat("metal", new Color(0.33f, 0.36f, 0.38f), 0.45f);
        internal static Material Oscuro => Mat("oscuro", new Color(0.07f, 0.07f, 0.09f), 0.6f);
        internal static Material Blanco => Mat("blanco", new Color(0.82f, 0.81f, 0.76f));
        internal static Material Rojo => Mat("rojo", new Color(0.55f, 0.11f, 0.09f), 0.4f);
        internal static Material Amarillo => Mat("amarillo", new Color(0.85f, 0.62f, 0.08f), 0.3f);
        internal static Material Sal => Mat("sal", new Color(0.88f, 0.9f, 0.93f), 0.8f, new Color(0.08f, 0.10f, 0.14f));
        internal static Material VentanaEncendida => Mat("ventana_luz", new Color(0.9f, 0.7f, 0.35f), 0.5f, new Color(1.1f, 0.75f, 0.3f));

        internal static GameObject Solido(string nombre, Vector3 centro, Vector3 tam, Material m, Transform padre = null)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = nombre;
            g.transform.SetParent(padre != null ? padre : arena, false);
            g.transform.localPosition = centro;
            g.transform.localScale = tam;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g;
        }

        internal static MeshRenderer Deco(string nombre, Vector3 centro, Vector3 tam, Material m, Vector3? giro = null, Transform padre = null) =>
            KitDeEnemigo.Pieza(padre != null ? padre : arena, nombre, MallaProcedural.Caja(tam, 0.01f), m, centro, giro);

        internal static MeshRenderer Cono(string nombre, Vector3 centro, float abajo, float arriba, float alto, int lados, Material m, Vector3? giro = null, Transform padre = null) =>
            KitDeEnemigo.Pieza(padre != null ? padre : arena, nombre, MallaProcedural.TroncoDeCono(abajo, arriba, alto, lados), m, centro, giro);

        // Cartel de texto que se ve desde el lado -Z local (giro en Y para orientarlo).
        internal static void Letrero(string texto, Vector3 pos, float giro, float tam, Color color, float ancho = 8f)
        {
            var go = new GameObject("Letrero");
            go.transform.SetParent(arena, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, giro, 0f));
            var t = go.AddComponent<TextMeshPro>();
            t.text = texto; t.fontSize = tam * 10f; t.color = color; t.alignment = TextAlignmentOptions.Center; t.fontStyle = FontStyles.Bold;
            t.rectTransform.sizeDelta = new Vector2(ancho, 3f);
        }

        internal static Light Luz(Vector3 pos, Color color, float intensidad, float alcance, bool deEnergia = false)
        {
            var l = new GameObject(deEnergia ? "LuzDeEnergia" : "Luz").AddComponent<Light>();
            l.transform.SetParent(arena, false);
            l.transform.localPosition = pos;
            l.type = LightType.Point; l.color = color; l.intensity = intensidad; l.range = alcance; l.shadows = LightShadows.None;
            if (deEnergia) lucesDeEnergia.Add(l);
            return l;
        }

        // Fachada de 'a' a 'b' (alineada a un eje) con ventanas y cornisa hacia 'dentro'.
        internal static void Fachada(Vector3 a, Vector3 b, Vector3 dentro, float alto, Color color, bool ventanas = true)
        {
            VestuarioZombi.Anotar(a, b, dentro, alto, color, ventanas);
            Vector3 d = b - a; float largo = d.magnitude; Vector3 eje = d / largo; Vector3 medio = (a + b) * 0.5f;
            bool enX = Mathf.Abs(eje.x) > 0.5f;
            var pared = Mat("pared_" + ColorUtility.ToHtmlStringRGB(color), color);
            Solido("Fachada", medio + Vector3.up * alto * 0.5f, enX ? V(largo, alto, 0.4f) : V(0.4f, alto, largo), pared);
            Deco("Cornisa", medio + Vector3.up * (alto + 0.08f) + dentro * 0.1f, enX ? V(largo, 0.16f, 0.6f) : V(0.6f, 0.16f, largo), Oscuro);
            Deco("Zocalo", medio + Vector3.up * 0.25f + dentro * 0.22f, enX ? V(largo, 0.5f, 0.06f) : V(0.06f, 0.5f, largo), Oscuro);
            if (!ventanas) return;
            int n = Mathf.FloorToInt((largo - 1f) / 2.6f);
            for (int i = 0; i < n; i++)
            {
                Vector3 p = a + eje * (largo - (n - 1) * 2.6f) * 0.5f + eje * (i * 2.6f) + dentro * 0.22f;
                for (float y = 1.6f; y < alto - 0.8f; y += 2.3f)
                {
                    var vidrio = azar.Next(9) == 0 ? VentanaEncendida : Oscuro;
                    Deco("Ventana", p + Vector3.up * y, enX ? V(1.1f, 1.1f, 0.05f) : V(0.05f, 1.1f, 1.1f), vidrio);
                    Deco("Alfeizar", p + Vector3.up * (y - 0.62f) + dentro * 0.05f, enX ? V(1.35f, 0.09f, 0.18f) : V(0.18f, 0.09f, 1.35f), Blanco);
                    if (azar.Next(6) == 0) Deco("Tabla", p + Vector3.up * y + dentro * 0.04f, enX ? V(1.3f, 0.18f, 0.04f) : V(0.04f, 0.18f, 1.3f), Madera, enX ? V(0, 0, 24) : V(24, 0, 0));
                }
            }
        }

        internal static void Costra(Vector3 centro, float radio, int cuantos)
        {
            for (int i = 0; i < cuantos; i++)
            {
                float a = (float)azar.NextDouble() * 6.283f, r = (float)azar.NextDouble() * radio, alto = 0.12f + (float)azar.NextDouble() * 0.45f;
                Cono("Cristal", centro + V(Mathf.Cos(a) * r, alto * 0.4f, Mathf.Sin(a) * r), 0.06f + alto * 0.18f, 0.004f, alto, 5, Sal,
                    V((float)azar.NextDouble() * 50f - 25f, a * 57f, (float)azar.NextDouble() * 50f - 25f));
            }
            Cono("Costra", centro + V(0, 0.012f, 0), radio * 1.1f, radio * 0.8f, 0.02f, 11, Sal);
        }

        internal static void Auto(Vector3 pos, float giro, Color color, bool camion = false)
        {
            var g = new GameObject(camion ? "Camion" : "AutoAbandonado").transform;
            g.SetParent(arena, false);
            g.localPosition = pos; g.localRotation = Quaternion.Euler(0f, giro, 0f);
            var pintura = Mat("auto_" + ColorUtility.ToHtmlStringRGB(color), color, 0.55f);
            var largo = camion ? 6.2f : 3.9f;
            var cuerpo = Solido("Carroceria", V(0, 0.75f, 0), V(1.9f, 0.75f, largo), pintura, g);
            cuerpo.isStatic = false;
            KitDeEnemigo.Pieza(g, "Cabina", MallaProcedural.Caja(V(1.75f, camion ? 0.95f : 0.62f, camion ? 1.7f : 1.9f), 0.27f), pintura, V(0, 1.42f, camion ? 2f : -0.25f));
            // trompa, paragolpes y pasarruedas: la silueta deja de ser una caja
            KitDeEnemigo.Pieza(g, "Capot", MallaProcedural.Cuna(V(1.8f, 0.2f, 0.9f)), pintura, V(0, 1.22f, largo * 0.5f - 0.5f));
            for (int i = 0; i < 2; i++)
                KitDeEnemigo.Pieza(g, "Paragolpes", MallaProcedural.Capsula(0.11f, 2.05f, 8, 2), Oscuro, V(0, 0.52f, (i == 0 ? -0.5f : 0.5f) * largo), V(0, 0, 90));
            for (int i = 0; i < 4; i++)
                Cono("Pasarrueda", V((i % 2 == 0 ? -0.9f : 0.9f), 0.45f, (i < 2 ? -largo : largo) * 0.33f), 0.5f, 0.5f, 0.2f, 12, pintura, V(0, 0, 90), g);
            Deco("Parabrisas", V(0, 1.45f, camion ? 2.87f : 0.72f), V(1.6f, 0.45f, 0.04f), Oscuro, null, g);
            if (camion) Deco("Caja", V(0, 2f, -0.9f), V(2f, 1.8f, 3.6f), Mat("lona", new Color(0.28f, 0.31f, 0.22f)), null, g);
            for (int i = 0; i < 4; i++)
                Cono("Rueda", V((i % 2 == 0 ? -0.95f : 0.95f), 0.38f, (i < 2 ? -largo : largo) * 0.33f), 0.38f, 0.38f, 0.26f, 12, Oscuro, V(0, 0, 90), g);
            Deco("Faro", V(-0.6f, 0.8f, largo * 0.5f + 0.01f), V(0.3f, 0.16f, 0.03f), Blanco, null, g);
            Deco("Faro", V(0.6f, 0.8f, largo * 0.5f + 0.01f), V(0.3f, 0.16f, 0.03f), Blanco, null, g);
        }

        internal static void Farol(Vector3 pos, float hacia, bool titila = false, bool encendido = true)
        {
            Cono("Poste", pos + V(0, 2.3f, 0), 0.11f, 0.08f, 4.6f, 8, Metal);
            Deco("Brazo", pos + V(hacia * 0.5f, 4.55f, 0), V(1.1f, 0.08f, 0.08f), Metal);
            Deco("Lampara", pos + V(hacia, 4.45f, 0), V(0.4f, 0.16f, 0.26f), encendido ? VentanaEncendida : Oscuro);
            if (!encendido) return;
            var l = Luz(pos + V(hacia, 4.1f, 0), new Color(1f, 0.72f, 0.38f), titila ? 2.2f : 3f, 13f);
            if (titila) l.gameObject.AddComponent<SP.Presentation.LuzTitilante>();
        }

        internal static void Barril(Vector3 p, Material m)
        {
            var g = Solido("Barril", p + V(0, 0.55f, 0), V(0.65f, 1.1f, 0.65f), m);
            g.GetComponent<MeshFilter>().sharedMesh = MallaProcedural.TroncoDeCono(0.5f, 0.5f, 1f, 12);
            Deco("Aro", p + V(0, 0.8f, 0), V(0.68f, 0.05f, 0.68f), Oscuro);
        }

        internal static void Cajon(Vector3 p, float lado, float giro)
        {
            var g = Solido("Cajon", p + V(0, lado * 0.5f, 0), V(lado, lado, lado), Madera);
            g.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            Deco("Liston", p + V(0, lado + 0.01f, 0), V(lado * 0.9f, 0.03f, 0.08f), Oscuro, V(0, giro + 45f, 0));
        }

        internal static void Papeles(Vector3 centro, float radio, int n)
        {
            for (int i = 0; i < n; i++)
                Deco("Papel", centro + V(((float)azar.NextDouble() - 0.5f) * radio * 2f, 0.015f + i * 0.0004f, ((float)azar.NextDouble() - 0.5f) * radio * 2f),
                    V(0.22f, 0.004f, 0.3f), Blanco, V(0, azar.Next(360), 0));
        }

        internal static void Techo(float x0, float z0, float x1, float z1, float alto = 3.3f)
        {
            VestuarioZombi.AnotarTecho(x0, z0, x1, z1, alto);
            Deco("Techo", V((x0 + x1) * 0.5f, alto, (z0 + z1) * 0.5f), V(x1 - x0 + 0.4f, 0.16f, z1 - z0 + 0.4f), Mat("techo", new Color(0.13f, 0.12f, 0.12f)));
        }

        internal static PuertaZombi Puerta(string nombre, Vector3 pos, float ancho, Material m)
        {
            var g = new GameObject(nombre).AddComponent<PuertaZombi>();
            g.transform.SetParent(arena, false);
            g.transform.localPosition = pos;
            var panel = Solido("Panel", V(0, 1.5f, 0), V(ancho, 3f, 0.18f), m, g.transform);
            g.Panel = panel.transform; g.Alto = 3f;
            for (int i = 0; i < 6; i++) Deco("Tablilla", V(0, -0.4f + 0.16f * i, -0.55f), V(0.96f, 0.02f, 0.05f), Oscuro, null, panel.transform);
            Deco("Marco", pos + V(-ancho * 0.5f - 0.08f, 1.5f, 0), V(0.16f, 3f, 0.55f), Amarillo);
            Deco("Marco", pos + V(ancho * 0.5f + 0.08f, 1.5f, 0), V(0.16f, 3f, 0.55f), Amarillo);
            return g;
        }

        // ------------------------------------------------------------ sectores
        internal static void Suelos()
        {
            Solido("Piso", V(22, -0.5f, 45), V(112, 1, 108), Tierra);
            Deco("Calzada", V(0, 0.006f, 34), V(8, 0.01f, 52), Asfalto);
            Deco("CalzadaEste", V(28, 0.007f, 56), V(62, 0.01f, 9), Asfalto);
            for (float z = 11; z < 50; z += 4f) Deco("Linea", V(0, 0.014f, z), V(0.16f, 0.004f, 1.8f), Amarillo);
            for (float x = 7; x < 58; x += 4f) Deco("Linea", V(x, 0.015f, 56), V(1.8f, 0.004f, 0.16f), Amarillo);
            Deco("Vereda", V(-5.5f, 0.02f, 27), V(2.8f, 0.03f, 37), Vereda);
            Deco("Vereda", V(5.5f, 0.02f, 27), V(2.8f, 0.03f, 37), Vereda);
            Deco("Playa", V(39, 0.011f, 68), V(28, 0.01f, 16), Vereda);
            var agua = Mat("charco", new Color(0.05f, 0.08f, 0.13f), 0.95f);
            foreach (var p in new[] { V(-1.5f, 0.016f, 17), V(2.2f, 0.016f, 31), V(9, 0.018f, 58), V(33, 0.018f, 64), V(50, 0.018f, 53) })
                Cono("Charco", p, 1.1f + (float)azar.NextDouble(), 1f, 0.006f, 14, agua);
        }

        internal static void RefugioDeInicio(NivelZombi nivel)
        {
            var c = new Color(0.33f, 0.37f, 0.33f);
            Fachada(V(-5, 0, 0), V(5, 0, 0), V(0, 0, 1), 3.2f, c, false);
            Fachada(V(-5, 0, 0), V(-5, 0, 8), V(1, 0, 0), 3.2f, c, false);
            Fachada(V(5, 0, 0), V(5, 0, 8), V(-1, 0, 0), 3.2f, c, false);
            Fachada(V(-7, 0, 8), V(-1.3f, 0, 8), V(0, 0, 1), 3.2f, c, false);
            Fachada(V(1.3f, 0, 8), V(7, 0, 8), V(0, 0, 1), 3.2f, c, false);
            Deco("Dintel", V(0, 3.1f, 8), V(2.8f, 0.4f, 0.45f), Oscuro);
            Techo(-5, 0, 5, 8);
            nivel.PuertaInicio = Puerta("PuertaDelRefugio", V(0, 0, 8), 2.6f, Mat("puerta_verde", new Color(0.2f, 0.33f, 0.26f), 0.35f));
            Luz(V(0, 2.8f, 3.5f), new Color(1f, 0.8f, 0.55f), 2.4f, 10f);
            Deco("Tubo", V(0, 3.17f, 3.5f), V(1.4f, 0.06f, 0.14f), VentanaEncendida);
            Letrero("PARADA 12 · REFUGIO", V(0, 2.82f, 7.72f), 0f, 0.17f, new Color(1f, 0.85f, 0.4f));
            Letrero("NO HAGAN RUIDO.\nOYEN TODO.", V(-4.76f, 1.9f, 4f), -90f, 0.28f, new Color(0.9f, 0.25f, 0.2f), 5f);
            Letrero("NICO: TE ESPERO EN CASA\n— INES", V(4.76f, 1.7f, 2.5f), 90f, 0.18f, new Color(0.85f, 0.85f, 0.8f), 4f);
            // banco, mesa con radio, mapa y camillas
            Solido("Banco", V(-4.4f, 0.25f, 2.5f), V(0.7f, 0.5f, 2.6f), Madera);
            Solido("Mesa", V(3.9f, 0.42f, 5.6f), V(1.4f, 0.84f, 0.8f), Madera);
            Deco("Radio", V(3.9f, 1f, 5.6f), V(0.5f, 0.3f, 0.22f), Metal);
            Cono("Antena", V(4.1f, 1.4f, 5.6f), 0.01f, 0.006f, 0.55f, 5, Metal);
            Deco("Mapa", V(4.74f, 1.8f, 5.6f), V(0.04f, 1.1f, 1.6f), Blanco);
            Deco("MapaRio", V(4.71f, 1.85f, 5.6f), V(0.03f, 0.08f, 1.4f), Mat("mapa_rio", new Color(0.2f, 0.4f, 0.7f)), V(18, 0, 0));
            Deco("Colchon", V(-3.4f, 0.09f, 6.2f), V(2f, 0.16f, 0.9f), Mat("colchon", new Color(0.3f, 0.34f, 0.45f)));
            Papeles(V(1.5f, 0, 3), 2.5f, 12);
            Cajon(V(-4.2f, 0, 0.9f), 0.8f, 8f);
        }

        internal static void Calle(NivelZombi nivel)
        {
            var rosa = new Color(0.45f, 0.29f, 0.25f); var ocre = new Color(0.48f, 0.39f, 0.23f);
            var celeste = new Color(0.27f, 0.36f, 0.42f); var gris = new Color(0.36f, 0.35f, 0.34f);
            // oeste: huecos en z 10-13 (callejon), 26.8-29.2 (puerta de la casa), 38-41 (callejon)
            Fachada(V(-7, 0, 8), V(-7, 0, 10), V(1, 0, 0), 4.5f, gris, false);
            Fachada(V(-7, 0, 13), V(-7, 0, 24), V(1, 0, 0), 5.6f, rosa);
            Fachada(V(-7, 0, 32), V(-7, 0, 38), V(1, 0, 0), 4.2f, celeste);
            Fachada(V(-7, 0, 41), V(-7, 0, 62), V(1, 0, 0), 6.4f, ocre);
            // este: hueco 18-21 (callejon)
            Fachada(V(7, 0, 8), V(7, 0, 18), V(-1, 0, 0), 5f, ocre);
            Fachada(V(7, 0, 21), V(7, 0, 33), V(-1, 0, 0), 6.6f, celeste);
            Fachada(V(7, 0, 33), V(7, 0, 46), V(-1, 0, 0), 4.4f, rosa);

            // Casa abierta (fusible 1): sala de 7 x 8 con la puerta a la calle.
            var casa = new Color(0.5f, 0.45f, 0.36f);
            Fachada(V(-7, 0, 24), V(-7, 0, 26.8f), V(1, 0, 0), 3.3f, casa, false);
            Fachada(V(-7, 0, 29.2f), V(-7, 0, 32), V(1, 0, 0), 3.3f, casa, false);
            Fachada(V(-14, 0, 24), V(-7, 0, 24), V(0, 0, 1), 3.3f, casa, false);
            Fachada(V(-14, 0, 32), V(-7, 0, 32), V(0, 0, -1), 3.3f, casa, false);
            Fachada(V(-14, 0, 24), V(-14, 0, 32), V(1, 0, 0), 3.3f, casa, false);
            Deco("Dintel", V(-7, 3f, 28), V(0.45f, 0.6f, 2.4f), Madera);
            Techo(-14, 24, -7, 32);
            Luz(V(-10.5f, 2.6f, 28), new Color(1f, 0.75f, 0.45f), 1.3f, 7f);
            Solido("Sillon", V(-12.9f, 0.4f, 26), V(1f, 0.8f, 2.2f), Mat("sillon", new Color(0.33f, 0.16f, 0.2f)));
            Solido("Mesa", V(-12.6f, 0.4f, 30.6f), V(1.6f, 0.8f, 1f), Madera);
            Solido("Estante", V(-9.2f, 0.9f, 31.4f), V(2.4f, 1.8f, 0.5f), Madera);
            for (int i = 0; i < 6; i++) Deco("Frasco", V(-10.2f + 0.4f * i, 1.9f, 31.3f), V(0.14f, 0.24f, 0.14f), i % 2 == 0 ? Metal : Rojo);
            Deco("Cuadro", V(-13.74f, 1.9f, 28.5f), V(0.05f, 0.6f, 0.9f), Madera);
            Papeles(V(-10, 0, 28), 2.2f, 10);
            Letrero("CASA DE LOS ARCE", V(-6.74f, 2.95f, 28), -90f, 0.2f, new Color(0.95f, 0.9f, 0.75f), 4f);

            Auto(V(-2.6f, 0, 20), 12f, new Color(0.45f, 0.1f, 0.08f));
            Auto(V(2.8f, 0, 27.5f), 196f, new Color(0.16f, 0.27f, 0.4f));
            Auto(V(-1.8f, 0, 43), 74f, new Color(0.6f, 0.58f, 0.52f));
            Farol(V(-6.2f, 0, 16), 1f); Farol(V(6.2f, 0, 30), -1f, true); Farol(V(-6.2f, 0, 44), 1f, false, false);
            Barril(V(6.2f, 0, 14), Rojo); Barril(V(6.3f, 0, 14.9f), Metal);
            Cajon(V(-6.1f, 0, 20), 0.9f, 20f); Cajon(V(6, 0, 37), 1f, 5f); Cajon(V(5.2f, 0, 37.4f), 0.6f, 40f);
            Solido("Volquete", V(5.6f, 0.65f, 41.5f), V(1.5f, 1.3f, 2.4f), Mat("volquete", new Color(0.18f, 0.35f, 0.2f), 0.4f));
            for (int i = 0; i < 6; i++) Deco("Bolsa", V(4.4f + (i % 3) * 0.35f, 0.22f, 43.2f + i * 0.22f), V(0.5f, 0.42f, 0.45f), Oscuro, V(i * 11, i * 47, i * 7));
            Costra(V(6.4f, 0, 24), 0.9f, 14); Costra(V(-6.3f, 0, 35), 1.1f, 18); Costra(V(1.5f, 0, 47), 0.7f, 8);
            Papeles(V(0, 0, 24), 5f, 25);
            Letrero("EVACUACION:\n¿QUIEN LA PIDIO?", V(6.76f, 2.2f, 24), 90f, 0.34f, new Color(0.9f, 0.85f, 0.75f), 6f);
            Letrero("SALINERA MERIDIANA\nEL FUTURO ES BLANCO", V(-6.74f, 3.6f, 18.5f), -90f, 0.4f, new Color(0.55f, 0.85f, 1f), 9f);
            Letrero("COMISARIA  →", V(-6.74f, 2.4f, 50), -90f, 0.45f, new Color(1f, 0.85f, 0.3f));
        }

        internal static void Plaza(NivelZombi nivel)
        {
            var gris = new Color(0.34f, 0.33f, 0.33f); var ladrillo = new Color(0.42f, 0.24f, 0.19f);
            Fachada(V(-7, 0, 62), V(-7, 0, 78), V(1, 0, 0), 4.6f, ladrillo);
            // sur: hueco 22-26 (callejon)
            Fachada(V(7, 0, 46), V(22, 0, 46), V(0, 0, 1), 5.2f, gris);
            Fachada(V(26, 0, 46), V(46, 0, 46), V(0, 0, 1), 4f, ladrillo);
            Fachada(V(58, 0, 46), V(60, 0, 46), V(0, 0, 1), 4f, gris, false);
            // este: hueco 66-70
            Fachada(V(60, 0, 46), V(60, 0, 66), V(-1, 0, 0), 4.4f, gris);
            Fachada(V(60, 0, 70), V(60, 0, 78), V(-1, 0, 0), 4.4f, gris);
            // norte: hueco 2-6 (callejon), comisaria de 32 a 48
            Fachada(V(-7, 0, 78), V(2, 0, 78), V(0, 0, -1), 4.2f, gris);
            Fachada(V(6, 0, 78), V(16, 0, 78), V(0, 0, -1), 5f, ladrillo);
            Fachada(V(16, 0, 78), V(32, 0, 78), V(0, 0, -1), 3.4f, gris);
            Fachada(V(48, 0, 78), V(60, 0, 78), V(0, 0, -1), 5.4f, ladrillo);

            Auto(V(12, 0, 62), 100f, new Color(0.62f, 0.42f, 0.1f));
            Auto(V(24, 0, 52), 15f, new Color(0.14f, 0.3f, 0.22f));
            Auto(V(2, 0, 68), 160f, new Color(0.3f, 0.3f, 0.33f), true);
            Auto(V(53, 0, 59.5f), 80f, new Color(0.5f, 0.5f, 0.55f));
            Farol(V(-5.6f, 0, 54), 1f, true); Farol(V(14, 0, 50), 1f); Farol(V(28, 0, 75), -1f); Farol(V(56, 0, 75), -1f, true);
            for (int i = 0; i < 4; i++) Barril(V(27.5f + i * 0.75f, 0, 47.2f), i % 2 == 0 ? Rojo : Amarillo);
            for (int i = 0; i < 3; i++) Cajon(V(8.6f + i * 1.05f, 0, 47.4f), 1f, i * 13f);
            Cajon(V(9, 1f, 47.4f), 0.8f, 30f);
            // monumento de la plaza: la primera piedra de la salinera, tomada por la costra
            Solido("Pedestal", V(8, 0.5f, 69), V(1.6f, 1f, 1.6f), Vereda);
            Cono("Bloque", V(8, 1.9f, 69), 0.6f, 0.25f, 1.8f, 6, Sal, V(4, 20, 7));
            Costra(V(8, 0, 69), 2f, 26);
            Costra(V(19, 0, 65), 0.8f, 10); Costra(V(55, 0, 50), 1.4f, 20); Costra(V(-5, 0, 60), 1.2f, 16); Costra(V(46, 0, 76), 0.8f, 10);
            Papeles(V(20, 0, 57), 8f, 30);
            Letrero("VALLE DE OMBU\nBIENVENIDOS", V(12, 3.6f, 46.24f), 180f, 0.55f, new Color(0.9f, 0.9f, 0.85f), 10f);
            Letrero("LA VETA SIGUE\nBAJO EL PUEBLO — M.S.", V(-6.74f, 2.4f, 70), -90f, 0.34f, new Color(0.95f, 0.35f, 0.25f), 7f);

            // taller (fusible 2): entra por el norte
            var chapa = new Color(0.28f, 0.34f, 0.4f);
            Fachada(V(46, 0, 46), V(58, 0, 46), V(0, 0, 1), 3.4f, chapa, false);
            Fachada(V(46, 0, 46), V(46, 0, 53), V(1, 0, 0), 3.4f, chapa, false);
            Fachada(V(58, 0, 46), V(58, 0, 53), V(-1, 0, 0), 3.4f, chapa, false);
            Fachada(V(46, 0, 53), V(50, 0, 53), V(0, 0, -1), 3.4f, chapa, false);
            Fachada(V(53, 0, 53), V(58, 0, 53), V(0, 0, -1), 3.4f, chapa, false);
            Techo(46, 46, 58, 53, 3.5f);
            Luz(V(52, 2.9f, 49.5f), new Color(0.8f, 0.9f, 1f), 1.6f, 8f).gameObject.AddComponent<SP.Presentation.LuzTitilante>();
            Letrero("TALLER FERREYRA", V(51.5f, 3.05f, 53.24f), 180f, 0.4f, new Color(1f, 0.75f, 0.25f));
            Solido("Banco", V(56.8f, 0.45f, 49.5f), V(1f, 0.9f, 4f), Metal);
            for (int i = 0; i < 5; i++) Deco("Herramienta", V(57.6f, 1.7f, 48 + i * 0.7f), V(0.06f, 0.5f - i * 0.05f, 0.08f), Oscuro, V(i * 9, 0, 0));
            for (int i = 0; i < 4; i++) Cono("Cubierta", V(47.2f, 0.12f + 0.24f * i, 47.4f), 0.5f, 0.5f, 0.22f, 12, Oscuro);
            Solido("Gomas", V(47.2f, 0.5f, 47.4f), V(0.9f, 1f, 0.9f), Oscuro);
        }

        internal static void Estacion(NivelZombi nivel)
        {
            // marquesina, surtidores y cartel
            foreach (var x in new[] { 31f, 45f })
                foreach (var z in new[] { 61f, 69f }) Solido("Columna", V(x, 2.1f, z), V(0.35f, 4.2f, 0.35f), Blanco);
            Deco("Marquesina", V(38, 4.35f, 65), V(16, 0.35f, 10), Blanco);
            Deco("Franja", V(38, 4.35f, 59.96f), V(16, 0.37f, 0.06f), Rojo);
            Deco("Franja", V(38, 4.35f, 70.04f), V(16, 0.37f, 0.06f), Rojo);
            foreach (var x in new[] { 34f, 38f, 42f })
            {
                Solido("Isla", V(x, 0.1f, 65), V(1.2f, 0.2f, 2.4f), Vereda);
                Solido("Surtidor", V(x, 0.95f, 65), V(0.7f, 1.5f, 0.5f), Rojo);
                Deco("Visor", V(x, 1.35f, 64.72f), V(0.45f, 0.3f, 0.04f), Oscuro);
                Deco("Manguera", V(x + 0.45f, 0.8f, 65), V(0.05f, 0.9f, 0.05f), Oscuro, V(0, 0, 14));
                Luz(V(x, 3.9f, 65), new Color(0.85f, 0.95f, 1f), 2.6f, 9f, true);
            }
            var cartel = Mat("cartel_estacion", new Color(0.25f, 0.2f, 0.1f), 0.3f, new Color(0.01f, 0.01f, 0.01f));
            Cono("Mastil", V(27, 2.6f, 60), 0.18f, 0.14f, 5.2f, 8, Metal);
            Solido("BaseDelMastil", V(27, 0.3f, 60), V(0.6f, 0.6f, 0.6f), Vereda);
            cartelesDeEnergia.Add(Deco("CartelEstacion", V(27, 5.8f, 60), V(3.6f, 1.5f, 0.3f), cartel));
            Letrero("NAFTA OMBU\n24 HS", V(27, 5.8f, 59.82f), 0f, 0.42f, Color.white, 3.5f);
            Costra(V(31, 0, 70), 0.6f, 8);

            // minimercado (fusible 3): puerta al oeste
            var mini = new Color(0.55f, 0.52f, 0.42f);
            Fachada(V(48, 0, 62), V(58, 0, 62), V(0, 0, 1), 3.3f, mini, false);
            Fachada(V(48, 0, 74), V(58, 0, 74), V(0, 0, -1), 3.3f, mini, false);
            Fachada(V(58, 0, 62), V(58, 0, 74), V(-1, 0, 0), 3.3f, mini, false);
            Fachada(V(48, 0, 62), V(48, 0, 66), V(1, 0, 0), 3.3f, mini, false);
            Fachada(V(48, 0, 69), V(48, 0, 74), V(1, 0, 0), 3.3f, mini, false);
            Techo(48, 62, 58, 74, 3.4f);
            Deco("Dintel", V(48, 3f, 67.5f), V(0.45f, 0.6f, 3f), Rojo);
            Letrero("MINIMERCADO", V(47.74f, 2.95f, 67.5f), 90f, 0.4f, Color.white, 6f);
            Luz(V(53, 2.7f, 68), new Color(0.75f, 0.85f, 1f), 1.5f, 9f);
            foreach (var z in new[] { 65.2f, 70.6f })
            {
                Solido("Gondola", V(52.5f, 0.75f, z), V(4f, 1.5f, 0.6f), Metal);
                for (int i = 0; i < 16; i++) Deco("Producto", V(50.7f + 0.24f * i, 1.62f, z), V(0.16f, 0.2f + (i % 3) * 0.06f, 0.3f), i % 3 == 0 ? Rojo : i % 3 == 1 ? Amarillo : Blanco);
            }
            Solido("Mostrador", V(56.4f, 0.55f, 67.5f), V(0.8f, 1.1f, 3f), Madera);
            Papeles(V(51, 0, 68), 2.5f, 14);
        }

        internal static void CasetaDelGenerador(NivelZombi nivel)
        {
            var c = new Color(0.42f, 0.43f, 0.38f);
            Fachada(V(16, 0, 68), V(18.6f, 0, 68), V(0, 0, 1), 3.3f, c, false);
            Fachada(V(21.4f, 0, 68), V(24, 0, 68), V(0, 0, 1), 3.3f, c, false);
            Fachada(V(16, 0, 68), V(16, 0, 76), V(1, 0, 0), 3.3f, c, false);
            Fachada(V(24, 0, 68), V(24, 0, 76), V(-1, 0, 0), 3.3f, c, false);
            Fachada(V(16, 0, 76), V(24, 0, 76), V(0, 0, -1), 3.3f, c, false);
            Techo(16, 68, 24, 76, 3.4f);
            Deco("Dintel", V(20, 3.05f, 68), V(2.8f, 0.5f, 0.45f), Amarillo);
            Letrero("GENERADOR · PELIGRO", V(20, 3.05f, 67.74f), 0f, 0.28f, Color.black, 4f);
            Luz(V(20, 2.8f, 72), new Color(1f, 0.55f, 0.3f), 1.7f, 8f);

            // tablero en la pared norte: tres zocalos, la palanca y a la derecha el esquema
            Deco("Tablero", V(18.9f, 1.45f, 75.68f), V(3.6f, 1.6f, 0.2f), Metal);
            nivel.Zocalos = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                float x = 17.8f + 1.1f * i;
                var z = new GameObject("Zocalo" + i).transform;
                z.SetParent(arena, false); z.localPosition = V(x, 1.35f, 75.55f);
                nivel.Zocalos[i] = z;
                Deco("Hueco", V(x, 1.35f, 75.55f), V(0.46f, 0.46f, 0.06f), Oscuro);
                Letrero(NivelZombi.Circuitos[i], V(x, 1.85f, 75.54f), 0f, 0.13f, Color.white, 1.1f);
                Deco("Cable", V(x, 0.75f, 75.62f), V(0.05f, 0.75f, 0.05f), Oscuro);
            }
            var palanca = new GameObject("Palanca").transform;
            palanca.SetParent(arena, false); palanca.localPosition = V(21.6f, 1.3f, 75.6f);
            nivel.Palanca = palanca;
            Deco("CajaPalanca", V(21.6f, 1.3f, 75.66f), V(0.5f, 0.8f, 0.2f), Amarillo);
            Deco("Manija", V(21.6f, 1.5f, 75.45f), V(0.08f, 0.5f, 0.08f), Rojo, V(35, 0, 0));
            // esquema pintado en la pared este
            var esquema = new GameObject("Esquema").transform;
            esquema.SetParent(arena, false); esquema.SetPositionAndRotation(V(23.72f, 1.6f, 73f), Quaternion.Euler(0f, 90f, 0f));
            nivel.Esquema = esquema;
            Deco("Lamina", V(0, 0, 0.02f), V(2.4f, 1.7f, 0.03f), Blanco, null, esquema);
            Letrero("ESQUEMA DE CONEXION", V(23.68f, 2.34f, 73f), 90f, 0.16f, Color.black, 3f);
            for (int i = 0; i < 3; i++)
                Letrero(NivelZombi.Circuitos[i] + " →", V(23.66f, 2.05f - 0.45f * i, 73.4f), 90f, 0.17f, Color.black, 1.5f);
            // generador
            Solido("Generador", V(17.2f, 0.7f, 70.2f), V(1.6f, 1.4f, 2.4f), Mat("generador", new Color(0.55f, 0.36f, 0.08f), 0.4f));
            for (int i = 0; i < 5; i++) Deco("Rejilla", V(18.02f, 0.45f + 0.18f * i, 70.2f), V(0.04f, 0.07f, 1.8f), Oscuro);
            Cono("Escape", V(17.2f, 1.9f, 69.6f), 0.14f, 0.14f, 1f, 8, Metal);
            Barril(V(23f, 0, 69f), Rojo);
        }

        internal static void Comisaria(NivelZombi nivel)
        {
            var azul = new Color(0.2f, 0.27f, 0.42f);
            Fachada(V(32, 0, 78), V(38.6f, 0, 78), V(0, 0, -1), 4f, azul);
            Fachada(V(41.4f, 0, 78), V(48, 0, 78), V(0, 0, -1), 4f, azul);
            Fachada(V(32, 0, 78), V(32, 0, 90), V(1, 0, 0), 3.6f, azul, false);
            Fachada(V(48, 0, 78), V(48, 0, 90), V(-1, 0, 0), 3.6f, azul, false);
            Fachada(V(32, 0, 90), V(48, 0, 90), V(0, 0, -1), 3.6f, azul, false);
            Techo(32, 78, 48, 90, 3.6f);
            Deco("Dintel", V(40, 3.4f, 78), V(3f, 0.8f, 0.45f), Oscuro);
            nivel.PuertaRefugio = Puerta("PersianaDeLaComisaria", V(40, 0, 78), 2.8f, Mat("persiana", new Color(0.4f, 0.43f, 0.46f), 0.5f));
            Letrero("COMISARIA DE OMBU", V(40, 3.55f, 77.72f), 0f, 0.42f, new Color(0.7f, 0.85f, 1f), 8f);
            Luz(V(36, 3f, 85), new Color(1f, 0.85f, 0.6f), 2.4f, 10f, true);
            Luz(V(44, 3f, 82), new Color(1f, 0.85f, 0.6f), 2.4f, 10f, true);
            Luz(V(40, 3.6f, 76.6f), new Color(0.5f, 0.65f, 1f), 3f, 9f, true);
            Luz(V(40, 2.6f, 88), new Color(1f, 0.3f, 0.25f), 0.8f, 6f);
            var baliza = Mat("baliza", new Color(0.1f, 0.15f, 0.3f), 0.6f, new Color(0.01f, 0.01f, 0.02f));
            cartelesDeEnergia.Add(Deco("Baliza", V(35.2f, 3.6f, 77.7f), V(0.4f, 0.22f, 0.22f), baliza));
            cartelesDeEnergia.Add(Deco("Baliza", V(44.8f, 3.6f, 77.7f), V(0.4f, 0.22f, 0.22f), baliza));
            Solido("Mostrador", V(36, 0.55f, 84), V(4f, 1.1f, 0.7f), Madera);
            Solido("Escritorio", V(45, 0.42f, 86), V(2f, 0.84f, 1f), Madera);
            Deco("RadioDeVera", V(45, 1.05f, 86), V(0.7f, 0.4f, 0.3f), Oscuro);
            Deco("Dial", V(45, 1.08f, 85.82f), V(0.4f, 0.08f, 0.02f), VentanaEncendida);
            for (int i = 0; i < 5; i++)
            {
                Deco("Barrote", V(33.2f + 0.45f * i, 1.4f, 87.4f), V(0.06f, 2.8f, 0.06f), Metal);
                Deco("Casillero", V(47.5f, 1f, 80.6f + 0.6f * i), V(0.5f, 2f, 0.55f), Metal);
            }
            Deco("Pizarra", V(40, 1.9f, 89.74f), V(3.6f, 1.6f, 0.05f), Blanco);
            Letrero("DESAPARECIDOS DEL TURNO NOCHE\nQUIROGA, NICOLAS · RIOS, J. · PAZ, M.", V(40, 1.9f, 89.68f), 0f, 0.17f, Color.black, 3.4f);
            var boton = new GameObject("BotonDeCierre").transform;
            boton.SetParent(arena, false); boton.localPosition = V(42.2f, 1.2f, 78.4f);
            nivel.BotonDeCierre = boton;
            Deco("Boton", V(42.2f, 1.2f, 78.26f), V(0.24f, 0.24f, 0.1f), Rojo);
            Papeles(V(40, 0, 84), 4f, 20);
        }

        // El resto del pueblo: volumenes sin colision detras de las fachadas, para que el horizonte no quede vacio.
        internal static void Fondo()
        {
            var tonos = new[] { Mat("fondo_a", new Color(0.17f, 0.15f, 0.17f)), Mat("fondo_b", new Color(0.13f, 0.16f, 0.2f)), Mat("fondo_c", new Color(0.2f, 0.17f, 0.13f)) };
            var zonas = new[] { new Rect(-30, -4, 14, 100), new Rect(17, -4, 46, 30), new Rect(70, 30, 12, 66), new Rect(-12, 93, 78, 14), new Rect(36, 27, 30, 6), new Rect(-30, -14, 60, 10) };
            foreach (var z in zonas)
                for (float x = z.xMin; x + 5f <= z.xMax; x += 7.5f)
                    for (float y = z.yMin; y + 4f <= z.yMax; y += 8.5f)
                    {
                        float alto = 3f + (float)azar.NextDouble() * 5f, ancho = 4f + (float)azar.NextDouble() * 2.5f;
                        var centro = V(x + 3f, alto * 0.5f, y + 3f);
                        Deco("CasaDeFondo", centro, V(ancho, alto, 5f), tonos[azar.Next(3)]);
                        Deco("TechoDeFondo", centro + V(0, alto * 0.5f + 0.15f, 0), V(ancho + 0.4f, 0.3f, 5.4f), Oscuro);
                        if (azar.Next(4) == 0) Deco("VentanaDeFondo", centro + V(0, 0.4f, -2.52f), V(0.9f, 0.8f, 0.04f), VentanaEncendida);
                    }
            Cono("TanqueDeAgua", V(-20, 9, 60), 2.2f, 2.2f, 2.6f, 10, Metal);
            Cono("PataDeTanque", V(-20, 4, 60), 0.5f, 0.4f, 8f, 6, Metal);
            Cono("Chimenea", V(30, 9, 125), 2.4f, 1.6f, 18f, 10, Metal);
            Cono("Salar", V(52, 2.5f, 135), 16f, 2f, 5f, 14, Sal);
        }

        // Callejones sin salida: por ahi llega la horda sin aparecer a la vista.
        internal static void Callejones()
        {
            var c = new Color(0.22f, 0.21f, 0.22f);
            // oeste de la calle (z 10-13 y 38-41)
            foreach (var z in new[] { 10f, 38f })
            {
                Fachada(V(-15, 0, z), V(-7, 0, z), V(0, 0, 1), 4f, c, false);
                Fachada(V(-12, 0, z + 3), V(-7, 0, z + 3), V(0, 0, -1), 4f, c, false);
                Fachada(V(-15, 0, z), V(-15, 0, z + 6), V(1, 0, 0), 4f, c, false);
                Fachada(V(-15, 0, z + 6), V(-12, 0, z + 6), V(0, 0, -1), 4f, c, false);
                Fachada(V(-12, 0, z + 3), V(-12, 0, z + 6), V(-1, 0, 0), 4f, c, false);
                Barril(V(-8.5f, 0, z + 0.7f), Metal);
                Costra(V(-13.5f, 0, z + 4.5f), 0.9f, 10);
            }
            // este de la calle (z 18-21)
            Fachada(V(7, 0, 18), V(15, 0, 18), V(0, 0, 1), 4f, c, false);
            Fachada(V(7, 0, 21), V(12, 0, 21), V(0, 0, -1), 4f, c, false);
            Fachada(V(15, 0, 18), V(15, 0, 24), V(-1, 0, 0), 4f, c, false);
            Fachada(V(12, 0, 24), V(15, 0, 24), V(0, 0, -1), 4f, c, false);
            Fachada(V(12, 0, 21), V(12, 0, 24), V(1, 0, 0), 4f, c, false);
            // sur de la plaza (x 22-26, dobla al este)
            Fachada(V(22, 0, 34), V(22, 0, 46), V(1, 0, 0), 4f, c, false);
            Fachada(V(26, 0, 38), V(26, 0, 46), V(-1, 0, 0), 4f, c, false);
            Fachada(V(22, 0, 34), V(34, 0, 34), V(0, 0, 1), 4f, c, false);
            Fachada(V(26, 0, 38), V(34, 0, 38), V(0, 0, -1), 4f, c, false);
            Fachada(V(34, 0, 34), V(34, 0, 38), V(-1, 0, 0), 4f, c, false);
            Cajon(V(23f, 0, 41), 0.9f, 12f);
            // norte de la plaza (x 2-6, dobla al este)
            Fachada(V(2, 0, 78), V(2, 0, 90), V(1, 0, 0), 4f, c, false);
            Fachada(V(6, 0, 78), V(6, 0, 86), V(-1, 0, 0), 4f, c, false);
            Fachada(V(2, 0, 90), V(14, 0, 90), V(0, 0, -1), 4f, c, false);
            Fachada(V(6, 0, 86), V(14, 0, 86), V(0, 0, 1), 4f, c, false);
            Fachada(V(14, 0, 86), V(14, 0, 90), V(-1, 0, 0), 4f, c, false);
            // este de la plaza (z 66-70, dobla al norte)
            Fachada(V(60, 0, 66), V(68, 0, 66), V(0, 0, 1), 4f, c, false);
            Fachada(V(60, 0, 70), V(64, 0, 70), V(0, 0, -1), 4f, c, false);
            Fachada(V(68, 0, 66), V(68, 0, 78), V(-1, 0, 0), 4f, c, false);
            Fachada(V(64, 0, 70), V(64, 0, 78), V(1, 0, 0), 4f, c, false);
            Fachada(V(64, 0, 78), V(68, 0, 78), V(0, 0, -1), 4f, c, false);
            Costra(V(66, 0, 76), 1f, 12);
        }

        internal static Transform Punto(string nombre, Vector3 pos)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(arena.parent, false);
            t.position = pos;
            return t;
        }

        internal static Transform[] PuntosEn(string nombre, params Vector3[] ps)
        {
            var r = new Transform[ps.Length];
            for (int i = 0; i < ps.Length; i++) r[i] = Punto(nombre + i, ps[i]);
            return r;
        }

        internal static void Puntos(NivelZombi nivel)
        {
            nivel.Salidas = PuntosEn("Salida", V(0, 1.05f, 4), V(-1.6f, 1.05f, 2.6f), V(1.6f, 1.05f, 2.6f), V(0, 1.05f, 1.4f));
            nivel.Apariciones = PuntosEn("Aparicion", V(-13.5f, 0, 14.5f), V(-13.5f, 0, 42.5f), V(13.5f, 0, 22.5f), V(32, 0, 36), V(24, 0, 37),
                V(12, 0, 88), V(4, 0, 87), V(66, 0, 76), V(66, 0, 70), V(-5.5f, 0, 75.5f), V(-5, 0, 58), V(57, 0, 56), V(29, 0, 74.5f));
            nivel.Errantes = PuntosEn("Errante", V(2.5f, 0, 24), V(-3, 0, 31), V(3.5f, 0, 39), V(-2, 0, 48), V(10, 0, 55), V(19, 0, 61),
                V(33, 0, 50), V(43, 0, 56), V(53, 0, 56.5f), V(30, 0, 72), V(12, 0, 73));

            // fusibles: en la mesa de la casa, el banco del taller y detras del mostrador
            var fusibles = new[] { V(-12.6f, 0.95f, 30.6f), V(56.7f, 1.05f, 49.5f), V(57.2f, 0.25f, 72.6f) };
            nivel.Fusibles = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                var f = new GameObject("Fusible_" + NivelZombi.Simbolos[i]).transform;
                f.SetParent(arena.parent, false);
                f.position = fusibles[i];
                Cono("Cuerpo", V(0, 0, 0), 0.1f, 0.1f, 0.3f, 10, Blanco, null, f);
                var marca = KitDeEnemigo.Nodo(f, "Marca", V(0, 0.38f, 0));
                NivelZombi.DibujarSimbolo(marca, i, 0.28f);
                var l = new GameObject("Brillo").AddComponent<Light>();
                l.transform.SetParent(f, false); l.transform.localPosition = V(0, 0.4f, 0);
                l.type = LightType.Point; l.range = 3f; l.intensity = 1.2f;
                l.color = i == 0 ? new Color(1f, 0.4f, 0.2f) : i == 1 ? new Color(0.3f, 0.75f, 1f) : new Color(0.6f, 1f, 0.3f);
                nivel.Fusibles[i] = f;
            }

            nivel.Municiones = PuntosEn("Municion", V(-4.3f, 0.6f, 4.4f), V(11, 0.3f, 66), V(40, 0.3f, 72), V(45, 0.3f, 80.5f));
            foreach (var m in nivel.Municiones)
            {
                Deco("CajaDeBalas", m.position, V(0.6f, 0.32f, 0.4f), Mat("balas", new Color(0.24f, 0.3f, 0.14f), 0.3f));
                Deco("Banda", m.position + V(0, 0.17f, 0), V(0.62f, 0.03f, 0.12f), Amarillo);
            }
            nivel.Botiquines = PuntosEn("Botiquin", V(-4.3f, 0.65f, 1.8f), V(-12.9f, 0.95f, 25.4f), V(55.5f, 0.2f, 63), V(33.5f, 0.2f, 88));
            foreach (var b in nivel.Botiquines)
            {
                Deco("Valija", Vector3.zero, V(0.42f, 0.3f, 0.2f), Blanco, null, b);
                Deco("CruzH", V(0, 0, -0.11f), V(0.2f, 0.06f, 0.02f), Rojo, null, b);
                Deco("CruzV", V(0, 0, -0.11f), V(0.06f, 0.2f, 0.02f), Rojo, null, b);
            }
            nivel.Rescate = Punto("Rescate", V(27, 0, 76.4f));
            Deco("PuertaDeDeposito", V(27, 1.2f, 77.72f), V(1.4f, 2.4f, 0.12f), Madera);
            Letrero("DEPOSITO\nGOLPEEN SI QUEDAN VIVOS", V(27, 2.75f, 77.66f), 0f, 0.17f, new Color(1f, 0.8f, 0.35f), 4f);
            nivel.PuntoCampanero = Punto("PuntoCampanero", V(45, 0, 72));
            nivel.PuntoAnzuelo = Punto("PuntoAnzuelo", V(21, 0, 49));
            nivel.CentroDelRefugio = V(40, 1.05f, 82.5f);
            nivel.TamanoDelRefugio = V(15, 4, 8);
        }

        // Batch (sin -quit): abre la escena y entra en Play; AutoPartidaZombi juega, saca capturas y cierra el editor.
        public static void JugarSolo()
        {
            EditorSceneManager.OpenScene(Ruta);
            EditorApplication.isPlaying = true;
        }
    }
}
