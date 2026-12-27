using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Enemigos;
using SP.Zombis;
using B = SP.EditorTools.BuilderZombiNivel1;
using D = SP.EditorTools.DecoradoZombi;

namespace SP.EditorTools
{
    // Genera los capitulos 2 ("Cordon") y 3 ("El archivo") con las mismas piezas del capitulo 1. Todo original.
    public static class BuilderZombiCampana
    {
        public static string Ruta(int capitulo) => "Assets/_Project/Scenes/Zombis/" + ModoZombi.Escena(capitulo) + ".unity";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float Azar(float a, float b) => a + (float)B.azar.NextDouble() * (b - a);

        [MenuItem("Strategic Point/Zombis/Construir capitulos 2 y 3")]
        public static void Construir()
        {
            for (int n = 2; n <= 3; n++)
            {
                var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Armar(n);
                Directory.CreateDirectory(Path.GetDirectoryName(Ruta(n)));
                EditorSceneManager.SaveScene(escena, Ruta(n));
                var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
                if (!lista.Exists(e => e.path == Ruta(n)))
                {
                    lista.Add(new EditorBuildSettingsScene(Ruta(n), true));
                    EditorBuildSettings.scenes = lista.ToArray();
                }
            }
            AssetDatabase.SaveAssets();
        }

        // Todo el arte y los tres capitulos.
        public static void ConstruirTodo() { B.Construir(); Construir(); }

        public static void JugarSolo2() => Jugar(2);
        public static void JugarSolo3() => Jugar(3);
        static void Jugar(int n) { EditorSceneManager.OpenScene(Ruta(n)); EditorApplication.isPlaying = true; }

        public static JuegoZombi Armar(int capitulo)
        {
            if (capitulo == 1) return B.Armar();
            if (capitulo == 4 || capitulo == 5) return BuilderZombiLinea.Armar(capitulo);
            if (capitulo >= 6) return BuilderZombiFinal.Armar(capitulo);
            B.azar = new System.Random(4321 + capitulo);
            B.lucesDeEnergia.Clear(); B.cartelesDeEnergia.Clear();
            VestuarioZombi.Reiniciar();
            B.Ambiente();
            var raiz = new GameObject("NivelZombi");
            var nivel = capitulo == 2 ? (NivelDePuzles)raiz.AddComponent<NivelCordon>() : raiz.AddComponent<NivelArchivo>();
            var juego = raiz.AddComponent<JuegoZombi>();
            juego.Nivel = nivel;
            B.arena = new GameObject("Arena").transform;
            nivel.Arena = B.arena;
            if (nivel is NivelCordon c) Cordon(c); else Archivo((NivelArchivo)nivel);
            VestuarioZombi.Guardar(B.arena, capitulo == 2 ? "cordon" : "archivo");

            var camara = new GameObject("Camara") { tag = "MainCamera" };
            var cam = camara.AddComponent<Camera>();
            cam.fieldOfView = 75f; cam.nearClipPlane = 0.08f; cam.farClipPlane = 250f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor;
            camara.AddComponent<AudioListener>();
            camara.transform.position = V(0, 1.7f, 2);
            juego.Camara = cam;
            return juego;
        }

        // ------------------------------------------------------------ piezas
        internal static TMP_Text Texto(string texto, Vector3 pos, float giro, float tam, Color color, float ancho = 3f)
        {
            var go = new GameObject("Letrero");
            go.transform.SetParent(B.arena, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, giro, 0f));
            var t = go.AddComponent<TextMeshPro>();
            t.text = texto; t.fontSize = tam * 10f; t.color = color; t.alignment = TextAlignmentOptions.Center; t.fontStyle = FontStyles.Bold;
            t.rectTransform.sizeDelta = new Vector2(ancho, 3f);
            return t;
        }

        internal static Transform Ancla(string nombre, Vector3 pos, float giro = 0f)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(B.arena.parent, false);
            t.SetPositionAndRotation(pos, Quaternion.Euler(0f, giro, 0f));
            return t;
        }

        internal static void Muro(float x0, float z0, float x1, float z1, float alto, Color color)
        {
            bool enX = Mathf.Abs(x1 - x0) > Mathf.Abs(z1 - z0);
            B.Fachada(V(x0, 0, z0), V(x1, 0, z1), enX ? V(0, 0, 1) : V(1, 0, 0), alto, color, false);
        }

        // Cartel con poste: su cara (-Z local) es por donde se lo lee. Devuelve el ancla y el texto.
        internal static (Transform, TMP_Text) Parte(string nombre, Vector3 pos, float giro, string texto)
        {
            var q = Quaternion.Euler(0f, giro, 0f);
            var tabla = B.Solido(nombre, pos + q * V(0, 0, 0.06f), V(1.1f, 0.8f, 0.08f), B.Blanco);
            tabla.transform.localRotation = q;
            D.Vara(V(pos.x, 0, pos.z) + q * V(0, 0, 0.08f), pos + q * V(0, -0.35f, 0.08f), 0.05f, B.Metal);
            var t = Texto(texto, pos + q * V(0, 0, -0.01f), giro, 0.12f, Color.black, 1.05f);
            var l = B.Luz(pos + q * V(0, 0.6f, -0.5f), new Color(1f, 0.85f, 0.55f), 1f, 2.6f);
            l.name = "LuzDeParte";
            return (Ancla("Ancla" + nombre, pos, giro), t);
        }

        // Tres ruedas numeradas sobre un panel que mira hacia 'giro'.
        static (Transform[], TMP_Text[]) Ruedas(Vector3 centro, float giro)
        {
            var q = Quaternion.Euler(0f, giro, 0f);
            var panel = B.Solido("PanelDeClave", centro + q * V(0, 0, 0.16f), V(3f, 1.1f, 0.14f), B.Metal);
            panel.transform.localRotation = q;
            var anclas = new Transform[3]; var textos = new TMP_Text[3];
            for (int i = 0; i < 3; i++)
            {
                var p = centro + q * V((i - 1) * 0.9f, 0, 0);
                B.Cono("Rueda", p + q * V(0, 0, 0.05f), 0.28f, 0.28f, 0.1f, 14, B.Oscuro, V(90, giro, 0));
                textos[i] = Texto("0", p + q * V(0, 0, -0.04f), giro, 0.34f, new Color(1f, 0.85f, 0.35f), 0.6f);
                Texto("RUEDA " + (i + 1), p + q * V(0, 0.42f, 0.06f), giro, 0.09f, Color.white, 0.8f);
                anclas[i] = Ancla("Rueda" + i, p, giro);
            }
            return (anclas, textos);
        }

        // Caja de municion, botiquines y puerta de rescate.
        internal static void Suministros(NivelZombi n, Vector3[] municiones, Vector3[] botiquines, Vector3 rescate)
        {
            n.Municiones = B.PuntosEn("Municion", municiones);
            foreach (var m in n.Municiones)
            {
                B.Deco("CajaDeBalas", m.position, V(0.6f, 0.32f, 0.4f), B.Mat("balas", new Color(0.24f, 0.3f, 0.14f), 0.3f));
                B.Deco("Banda", m.position + V(0, 0.17f, 0), V(0.62f, 0.03f, 0.12f), B.Amarillo);
            }
            n.Botiquines = B.PuntosEn("Botiquin", botiquines);
            foreach (var b in n.Botiquines)
            {
                B.Deco("Valija", Vector3.zero, V(0.42f, 0.3f, 0.2f), B.Blanco, null, b);
                B.Deco("CruzH", V(0, 0, -0.11f), V(0.2f, 0.06f, 0.02f), B.Rojo, null, b);
                B.Deco("CruzV", V(0, 0, -0.11f), V(0.06f, 0.2f, 0.02f), B.Rojo, null, b);
            }
            n.Rescate = B.Punto("Rescate", rescate);
            // deposito detras de la puerta: el que golpea sabe adonde
            B.Solido("Deposito", rescate + V(0, 1.55f, 2.2f), V(3.4f, 3.1f, 2.4f), B.Mat("deposito", new Color(0.24f, 0.27f, 0.3f)));
            B.Deco("TechoDeDeposito", rescate + V(0, 3.18f, 2.05f), V(3.8f, 0.16f, 2.9f), B.Oscuro);
            B.Deco("PuertaDeRescate", rescate + V(0, 1.2f, 0.9f), V(1.4f, 2.4f, 0.12f), B.Madera);
            B.Letrero("GOLPEEN SI QUEDAN VIVOS", rescate + V(0, 2.65f, 0.82f), 0f, 0.14f, new Color(1f, 0.8f, 0.35f), 3f);
        }

        // Refugio de inicio: el mismo para los dos capitulos, con su nombre.
        internal static void Inicio(NivelZombi n, string nombre, string grafiti, Color color)
        {
            Muro(-5, 0, 5, 0, 3.2f, color);
            Muro(-5, 0, -5, 8, 3.2f, color);
            Muro(5, 0, 5, 8, 3.2f, color);
            Muro(-5, 8, -1.3f, 8, 3.2f, color);
            Muro(1.3f, 8, 5, 8, 3.2f, color);
            B.Deco("Dintel", V(0, 3.1f, 8), V(2.8f, 0.4f, 0.45f), B.Oscuro);
            B.Techo(-5, 0, 5, 8);
            n.PuertaInicio = B.Puerta("PuertaDelRefugio", V(0, 0, 8), 2.6f, B.Mat("puerta_verde", new Color(0.2f, 0.33f, 0.26f), 0.35f));
            B.Luz(V(0, 2.8f, 3.5f), new Color(1f, 0.8f, 0.55f), 2.4f, 10f);
            B.Deco("Tubo", V(0, 3.17f, 3.5f), V(1.4f, 0.06f, 0.14f), B.VentanaEncendida);
            B.Letrero(nombre, V(0, 2.82f, 7.72f), 0f, 0.17f, new Color(1f, 0.85f, 0.4f));
            B.Letrero(grafiti, V(-4.76f, 1.9f, 4f), -90f, 0.22f, new Color(0.9f, 0.3f, 0.22f), 5f);
            B.Solido("Banco", V(-4.4f, 0.25f, 2.5f), V(0.7f, 0.5f, 2.6f), B.Madera);
            B.Solido("Mesa", V(3.9f, 0.42f, 5.6f), V(1.4f, 0.84f, 0.8f), B.Madera);
            B.Deco("Radio", V(3.9f, 1f, 5.6f), V(0.5f, 0.3f, 0.22f), B.Metal);
            B.Cajon(V(-4.2f, 0, 0.9f), 0.8f, 8f);
            B.Papeles(V(1.5f, 0, 3), 2.5f, 10);
            n.Salidas = B.PuntosEn("Salida", V(0, 1.05f, 4), V(-1.6f, 1.05f, 2.6f), V(1.6f, 1.05f, 2.6f), V(0, 1.05f, 1.4f));
        }

        static void RefugioFinal(NivelZombi n, string nombre, float x0, float z0, float x1, float z1, float y, Color color)
        {
            float cx = (x0 + x1) * 0.5f;
            void Pared(float ax, float az, float bx, float bz)
            {
                bool enX = Mathf.Abs(bx - ax) > Mathf.Abs(bz - az);
                B.Fachada(V(ax, y, az), V(bx, y, bz), enX ? V(0, 0, 1) : V(1, 0, 0), 3.3f, color, false);
            }
            Pared(x0, z0, cx - 1.4f, z0); Pared(cx + 1.4f, z0, x1, z0); Pared(x0, z0, x0, z1); Pared(x1, z0, x1, z1); Pared(x0, z1, x1, z1);
            B.Deco("Techo", V(cx, y + 3.4f, (z0 + z1) * 0.5f), V(x1 - x0 + 0.4f, 0.16f, z1 - z0 + 0.4f), B.Oscuro);
            B.Deco("Dintel", V(cx, y + 3.1f, z0), V(3f, 0.4f, 0.45f), B.Oscuro);
            n.PuertaRefugio = B.Puerta("PersianaDelRefugio", V(cx, y, z0), 2.8f, B.Mat("persiana", new Color(0.4f, 0.43f, 0.46f), 0.5f));
            B.Letrero(nombre, V(cx, y + 3.55f, z0 - 0.3f), 0f, 0.36f, new Color(0.7f, 0.85f, 1f), 9f);
            B.Luz(V(cx - 2f, y + 2.8f, (z0 + z1) * 0.5f), new Color(1f, 0.85f, 0.6f), 2.2f, 9f);
            B.Luz(V(cx, y + 3.2f, z0 - 1.6f), new Color(0.5f, 0.75f, 1f), 2.4f, 9f);
            n.BotonDeCierre = Ancla("BotonDeCierre", V(cx + 2.2f, y + 1.2f, z0 + 0.4f));
            B.Deco("Boton", V(cx + 2.2f, y + 1.2f, z0 + 0.26f), V(0.24f, 0.24f, 0.1f), B.Rojo);
            B.Solido("Escritorio", V(x1 - 1.6f, y + 0.42f, z1 - 1.2f), V(2f, 0.84f, 1f), B.Madera);
            B.Deco("RadioDeVera", V(x1 - 1.6f, y + 1.05f, z1 - 1.2f), V(0.7f, 0.4f, 0.3f), B.Oscuro);
            B.Papeles(V(cx, y, (z0 + z1) * 0.5f), 3f, 14);
            n.CentroDelRefugio = V(cx, y + 1.05f, (z0 + z1) * 0.5f);
            n.TamanoDelRefugio = V(x1 - x0 - 0.4f, 4, z1 - z0 - 0.4f);
        }

        // Pared lateral con nichos en L: por ahi llega la horda sin aparecer a la vista.
        static void LateralConNichos(float x, float z0, float z1, Color color, List<Vector3> apariciones, params float[] nichos)
        {
            float s = Mathf.Sign(x), desde = z0;
            foreach (var z in nichos)
            {
                Muro(x, desde, x, z, 3.6f, color);
                Muro(x, z, x + s * 6f, z, 3.6f, color);
                Muro(x + s * 6f, z, x + s * 6f, z + 8f, 3.6f, color);
                Muro(x, z + 8f, x + s * 6f, z + 8f, 3.6f, color);
                Muro(x, z + 4f, x, z + 8f, 3.6f, color);
                Muro(x + s * 2.6f, z + 4f, x, z + 4f, 3.6f, color);
                apariciones.Add(V(x + s * 2.6f, 0, z + 6.4f));
                desde = z + 8f;
            }
            Muro(x, desde, x, z1, 3.6f, color);
        }

        // ------------------------------------------------------------ capitulo 2
        static void Cordon(NivelCordon n)
        {
            var hormigon = new Color(0.33f, 0.33f, 0.31f); var verde = new Color(0.25f, 0.30f, 0.20f);
            B.Solido("Piso", V(0, -0.5f, 52), V(84, 1, 130), B.Tierra);
            B.Deco("Ruta", V(0, 0.006f, 58), V(9, 0.01f, 100), B.Asfalto);
            for (float z = 11; z < 92; z += 4f) B.Deco("Linea", V(0, 0.014f, z), V(0.16f, 0.004f, 1.8f), B.Amarillo);
            foreach (var x in new[] { -4.6f, 4.6f }) B.Deco("Borde", V(x, 0.015f, 58), V(0.14f, 0.004f, 100), B.Blanco);
            Inicio(n, "PARADA KM 14", "NO DEJAN SALIR\nA NADIE", hormigon);

            var apariciones = new List<Vector3>();
            LateralConNichos(-22, 8, 68, hormigon, apariciones, 14, 46);
            LateralConNichos(22, 8, 68, hormigon, apariciones, 24, 52);
            Muro(-22, 8, -5, 8, 3.6f, hormigon); Muro(5, 8, 22, 8, 3.6f, hormigon);

            // puesto de guardia: clave y armero sobre la pared oeste
            Muro(-20, 28, -9, 28, 3.3f, verde); Muro(-20, 40, -9, 40, 3.3f, verde); Muro(-20, 28, -20, 40, 3.3f, verde);
            Muro(-9, 28, -9, 32, 3.3f, verde); Muro(-9, 36, -9, 40, 3.3f, verde);
            B.Techo(-20, 28, -9, 40);
            B.Deco("Dintel", V(-9, 3f, 34), V(0.45f, 0.6f, 4.2f), B.Amarillo);
            B.Letrero("PUESTO DE GUARDIA", V(-8.74f, 2.95f, 34), -90f, 0.3f, Color.black, 4f);
            B.Luz(V(-15, 2.8f, 33), new Color(0.85f, 0.95f, 1f), 2f, 10f);
            B.Luz(V(-15, 2.8f, 37), new Color(1f, 0.75f, 0.4f), 1.2f, 7f).gameObject.AddComponent<SP.Presentation.LuzTitilante>();
            (n.Ruedas, n.Tambores) = Ruedas(V(-19.3f, 1.35f, 31.6f), -90f);
            var armero = B.Mat("armero", new Color(0.2f, 0.26f, 0.2f), 0.45f);
            B.Deco("ArmeroFondo", V(-19.7f, 1.3f, 37), V(0.1f, 2f, 2.2f), B.Oscuro);
            foreach (var z in new[] { 35.9f, 38.1f }) B.Deco("ArmeroLado", V(-19.35f, 1.3f, z), V(0.8f, 2f, 0.08f), armero);
            B.Deco("Estante", V(-19.35f, 0.95f, 37), V(0.8f, 0.06f, 2.2f), armero);
            var puerta = B.Deco("PuertaDelArmero", V(-18.9f, 1.3f, 37), V(0.08f, 2f, 2.2f), armero);
            n.PuertaDelArmero = puerta.transform;
            B.Letrero("LLAVES DE GARITA", V(-19.6f, 2.5f, 37), -90f, 0.16f, Color.white, 2.4f);
            var oro = B.Mat("llave", new Color(0.9f, 0.7f, 0.2f), 0.7f, new Color(0.6f, 0.4f, 0.05f));
            n.Llaves = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                var llave = Ancla("Llave" + i, V(-19.2f, 1.1f, 36.5f + i));
                KitDeEnemigo.Pieza(llave, "Aro", MallaProcedural.Anillo(0.09f, 0.035f, 12), oro, V(0, 0.1f, 0), V(0, 0, 90));
                KitDeEnemigo.Pieza(llave, "Vastago", MallaProcedural.Cilindro(0.02f, 0.24f, 8), oro, V(0, -0.08f, 0));
                KitDeEnemigo.Pieza(llave, "Paleta", MallaProcedural.Caja(V(0.02f, 0.05f, 0.08f), 0.005f), oro, V(0, -0.17f, 0.04f));
                n.Llaves[i] = llave;
            }
            B.Solido("Catre", V(-17, 0.3f, 39), V(2.2f, 0.6f, 0.9f), B.Mat("catre", verde));
            B.Solido("Mesa", V(-12, 0.42f, 38.8f), V(1.8f, 0.84f, 1f), B.Madera);

            // partes de la guardia en tres lugares
            n.Partes = new Transform[3]; n.Cifras = new TMP_Text[3];
            (n.Partes[0], n.Cifras[0]) = Parte("Parte1", V(9.6f, 1.45f, 21), 90f, "PARTE 1");
            (n.Partes[1], n.Cifras[1]) = Parte("Parte2", V(-4.2f, 1.45f, 51), 0f, "PARTE 2");
            (n.Partes[2], n.Cifras[2]) = Parte("Parte3", V(14.6f, 1.45f, 44), 90f, "PARTE 3");
            D.Carpa(V(12.6f, 0, 21), 0f); D.Carpa(V(17.5f, 0, 44), 0f); D.Carpa(V(17, 0, 33), 0f);
            B.Luz(V(11, 2.2f, 21), new Color(1f, 0.8f, 0.5f), 1.6f, 7f);

            // cola de autos, ambulancia y camiones
            B.Auto(V(-2.4f, 0, 17), 4f, new Color(0.45f, 0.14f, 0.1f));
            B.Auto(V(2.3f, 0, 24.5f), 184f, new Color(0.2f, 0.3f, 0.42f));
            B.Auto(V(-2.2f, 0, 31), -7f, new Color(0.62f, 0.6f, 0.54f));
            B.Auto(V(2.6f, 0, 37), 12f, new Color(0.25f, 0.29f, 0.18f), true);
            B.Auto(V(-4.4f, 0, 54.5f), 90f, new Color(0.82f, 0.82f, 0.8f), true);
            B.Deco("CruzH", V(-4.6f, 2f, 53.46f), V(0.9f, 0.28f, 0.04f), B.Rojo); B.Deco("CruzV", V(-4.6f, 2f, 53.45f), V(0.28f, 0.9f, 0.04f), B.Rojo);
            B.Auto(V(11, 0, 50), 70f, new Color(0.25f, 0.29f, 0.18f), true);
            B.Auto(V(-13, 0, 18), 130f, new Color(0.5f, 0.42f, 0.2f));
            D.Sacos(V(-7, 0, 25), 20f, 5); D.Sacos(V(8, 0, 34), -10f, 4); D.Sacos(V(-9, 0, 58), 0f, 5); D.Sacos(V(10, 0, 58.5f), 0f, 4);
            for (int i = 0; i < 5; i++) B.Barril(V(19.5f - i * 0.1f, 0, 12 + i * 1.1f), i % 2 == 0 ? B.Amarillo : B.Metal);
            B.Cajon(V(-18.5f, 0, 24), 1.1f, 9f); B.Cajon(V(-17.3f, 0, 24.4f), 0.8f, 33f); B.Cajon(V(19, 0, 62), 1f, 5f);
            foreach (var p in new[] { V(-6, 0, 20), V(7, 0, 45), V(-7, 0, 43), V(5, 0, 55) })
                for (int i = 0; i < 3; i++)
                {
                    B.Cono("Cono", p + V(i * 0.7f, 0.3f, i * 0.4f), 0.2f, 0.03f, 0.6f, 10, B.Mat("cono", new Color(0.95f, 0.4f, 0.05f), 0.3f));
                    B.Deco("Base", p + V(i * 0.7f, 0.02f, i * 0.4f), V(0.45f, 0.04f, 0.45f), B.Oscuro);
                }
            // torre de vigia con reflector
            var torre = V(14, 0, 14);
            for (int i = 0; i < 4; i++) D.Vara(torre + V((i % 2) * 3f, 0, (i / 2) * 3f), torre + V(0.5f + (i % 2) * 2f, 6f, 0.5f + (i / 2) * 2f), 0.12f, B.Madera);
            B.Deco("Plataforma", torre + V(1.5f, 6.05f, 1.5f), V(3f, 0.16f, 3f), B.Madera);
            B.Deco("Baranda", torre + V(1.5f, 6.7f, 0.2f), V(2.8f, 0.1f, 0.08f), B.Madera);
            B.Cono("Reflector", torre + V(1.5f, 6.9f, 1.5f), 0.45f, 0.25f, 0.5f, 12, B.VentanaEncendida, V(110, 210, 0));
            B.Luz(torre + V(-2f, 5f, -1f), new Color(0.9f, 0.95f, 1f), 3f, 16f);

            // garitas separadas y llaves
            n.Garitas = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -16f : 16f;
                B.Solido("Garita", V(x, 1.4f, 63.4f), V(2.6f, 2.8f, 2.4f), B.Mat("garita", new Color(0.33f, 0.36f, 0.25f)));
                B.Deco("TechoDeGarita", V(x, 2.95f, 63.2f), V(3.1f, 0.2f, 3f), B.Oscuro);
                B.Deco("VentanaDeGarita", V(x, 2.1f, 62.18f), V(1.8f, 0.7f, 0.05f), B.VentanaEncendida);
                B.Deco("Cerradura", V(x, 1.2f, 62.14f), V(0.5f, 0.6f, 0.1f), B.Amarillo);
                B.Cono("Ranura", V(x, 1.2f, 62.07f), 0.09f, 0.09f, 0.06f, 10, B.Oscuro, V(90, 0, 0));
                B.Letrero(i == 0 ? "GARITA OESTE" : "GARITA ESTE", V(x, 2.66f, 62.16f), 0f, 0.2f, Color.white, 2.6f);
                n.Garitas[i] = Ancla("LlaveDeGarita" + i, V(x, 1.2f, 62.05f));
                B.Luz(V(x, 2.6f, 60.8f), new Color(1f, 0.75f, 0.35f), 2f, 7f);
            }

            // porton: muro de lado a lado con el paso cerrado
            Muro(-22, 68, -4, 68, 4.2f, hormigon); Muro(4, 68, 22, 68, 4.2f, hormigon);
            var porton = new GameObject("Porton").AddComponent<PuertaZombi>();
            porton.transform.SetParent(B.arena, false); porton.transform.localPosition = V(0, 0, 68);
            var traba = B.Solido("Traba", V(0, 1.6f, 0), V(8f, 3.2f, 0.18f), B.Metal, porton.transform);
            traba.GetComponent<Renderer>().enabled = false;
            porton.Panel = traba.transform; porton.Alto = 3.2f;
            n.Porton = porton;
            var barra = new GameObject("HojaDelPorton").transform;
            barra.SetParent(B.arena, false); barra.localPosition = Vector3.zero;
            var chapa = B.Mat("porton", new Color(0.42f, 0.20f, 0.12f), 0.4f);
            for (int i = 0; i < 9; i++) B.Deco("Lama", V(0, 0.18f + i * 0.36f, 67.95f), V(7.9f, 0.3f, 0.14f), chapa, null, barra);
            for (int i = 0; i < 5; i++) B.Deco("Nervio", V(-3.6f + i * 1.8f, 1.65f, 67.85f), V(0.16f, 3.3f, 0.1f), B.Metal, null, barra);
            n.BarraDelPorton = barra;
            foreach (var x in new[] { -4.2f, 4.2f }) B.Solido("Pilar", V(x, 2.3f, 68), V(0.7f, 4.6f, 0.9f), B.Amarillo);
            B.Deco("Viga", V(0, 4.7f, 68), V(9.1f, 0.5f, 0.6f), B.Metal);
            B.Letrero("CORDON SANITARIO\nPROHIBIDO EL PASO", V(0, 4.75f, 67.66f), 0f, 0.22f, new Color(1f, 0.85f, 0.3f), 8f);
            for (float x = -21f; x <= 21f; x += 1.2f) if (Mathf.Abs(x) > 4.6f) B.Deco("Pua", V(x, 4.45f, 68), V(0.5f, 0.05f, 0.05f), B.Metal, V(0, 35, 35));
            n.ZonaDelPorton = Ancla("ZonaDelPorton", V(0, 0.05f, 62));
            foreach (var z in new[] { 57.5f, 66.8f }) B.Deco("Zona", V(0, 0.02f, z), V(11, 0.01f, 0.22f), B.Amarillo);
            foreach (var x in new[] { -5.5f, 5.5f }) B.Deco("Zona", V(x, 0.02f, 62.15f), V(0.22f, 0.01f, 9.5f), B.Amarillo);
            B.Luz(V(0, 4.2f, 65), new Color(1f, 0.55f, 0.2f), 3f, 14f);

            // del otro lado: galpon de Vialidad
            var naranja = new Color(0.48f, 0.3f, 0.12f);
            LateralConNichos(-14, 68, 106, hormigon, apariciones, 76);
            LateralConNichos(14, 68, 106, hormigon, apariciones, 82);
            RefugioFinal(n, "VIALIDAD · KM 15", -8, 94, 8, 104, 0f, naranja);
            Muro(-14, 106, 14, 106, 3.6f, hormigon);
            B.Auto(V(-8, 0, 78), 30f, new Color(0.9f, 0.55f, 0.05f), true);
            B.Auto(V(7, 0, 88), 100f, new Color(0.9f, 0.55f, 0.05f));
            for (int i = 0; i < 4; i++) B.Cono("Caño", V(9.5f, 0.45f, 72 + i * 1f), 0.45f, 0.45f, 3.4f, 12, B.Metal, V(0, 0, 90));

            Suministros(n, new[] { V(-3.8f, 0.6f, 4.4f), V(-13.5f, 0.3f, 29.2f), V(6.5f, 0.3f, 57), V(6, 0.3f, 96) },
                new[] { V(-4.3f, 0.65f, 1.8f), V(-12, 1f, 38.8f), V(12, 0.3f, 23), V(-6, 0.3f, 100) }, V(-12, 0, 56));

            apariciones.AddRange(new[] { V(-19, 0, 63), V(19, 0, 66), V(-11, 0, 92), V(11, 0, 92), V(19, 0, 18), V(-19, 0, 43) });
            n.Apariciones = B.PuntosEn("Aparicion", apariciones.ToArray());
            n.Errantes = B.PuntosEn("Errante", V(3, 0, 20), V(-5, 0, 28), V(5, 0, 33), V(-6, 0, 45), V(3, 0, 48), V(12, 0, 54), V(-14, 0, 50), V(8, 0, 26), V(-3, 0, 60));
            n.PuntoCampanero = B.Punto("PuntoCampanero", V(14, 0, 54));
            n.PuntoAnzuelo = B.Punto("PuntoAnzuelo", V(0, 0, 46));
            n.Emboscadas = B.PuntosEn("Emboscada", V(2, 0, 46), V(9, 0, 55), V(-13, 0, 55));
            n.Controles = B.PuntosEn("Control", V(-13, 1.05f, 34), V(-13, 1.05f, 33), V(0, 1.05f, 57), V(0, 1.05f, 74));
            n.Recorrido = new[] { V(0, 0, 2), V(0, 0, 30), V(-10, 0, 34), V(0, 0, 42), V(0, 0, 62), V(0, 0, 99) };
            n.LucesDeEnergia = new Light[0]; n.CartelesDeEnergia = new Renderer[0];

            // fondo: alambrados, dunas de sal, sierras y torres de alta tension
            for (float z = 4; z < 108; z += 3f)
                foreach (var x in new[] { -30f, 30f })
                {
                    D.Vara(V(x, 0, z), V(x, 2.4f, z), 0.06f, B.Metal);
                    for (float y = 0.8f; y < 2.5f; y += 0.7f) D.Vara(V(x, y, z), V(x, y, z + 3f), 0.012f, B.Metal);
                }
            for (int i = 0; i < 90; i++) D.Matorral(V((i % 2 == 0 ? -1f : 1f) * Azar(5.5f, 21f), 0, Azar(10f, 66f)), Azar(0.2f, 0.55f));
            foreach (var p in new[] { V(-18, 0, 12), V(-25, 0, 36), V(25, 0, 12), V(26, 0, 40), V(-26, 0, 66), V(25, 0, 72), V(-18, 0, 80), V(18, 0, 100), V(-19, 0, 104), V(36, 0, 58) })
                D.ArbolSeco(p, Azar(4.5f, 7f));
            D.Tendido(V(-25, 0, 2), V(-25, 0, 24), V(-25, 0, 46), V(-25, 0, 68), V(-25, 0, 90), V(-25, 0, 110));
            for (int i = 0; i < 26; i++) B.Costra(V((i % 2 == 0 ? -1f : 1f) * Azar(33f, 40f), 0, Azar(0f, 110f)), Azar(1f, 2.2f), 9);
            foreach (var p in new[] { V(-6, 0, 30), V(5.5f, 0, 50), V(-17, 0, 60), V(17, 0, 30), V(8, 0, 76) }) B.Costra(p, Azar(0.6f, 1.2f), 12);
            B.Papeles(V(0, 0, 30), 6f, 25); B.Papeles(V(-14, 0, 34), 4f, 20);
            D.Montanas(150f, -90f, 90f); D.Montanas(-55f, -90f, 90f);
        }

        // ------------------------------------------------------------ capitulo 3
        static void Archivo(NivelArchivo n)
        {
            var ladrillo = new Color(0.40f, 0.23f, 0.18f); var oficina = new Color(0.34f, 0.38f, 0.40f); var azul = new Color(0.2f, 0.27f, 0.4f);
            B.Solido("Piso", V(0, -0.5f, 46), V(70, 1, 120), B.Tierra);
            B.Deco("Patio", V(0, 0.006f, 14), V(36, 0.01f, 12), B.Vereda);
            B.Deco("Baldosas", V(0, 0.008f, 40), V(32, 0.01f, 40), B.Mat("baldosa", new Color(0.25f, 0.27f, 0.29f), 0.6f));
            for (float x = -14; x <= 14; x += 4f) B.Deco("Junta", V(x, 0.016f, 40), V(0.05f, 0.004f, 40), B.Oscuro);
            for (float z = 22; z <= 58; z += 4f) B.Deco("Junta", V(0, 0.016f, z), V(32, 0.004f, 0.05f), B.Oscuro);
            Inicio(n, "MUELLE DE CARGA", "EL AGUA CONDUCE.\nMIREN DONDE PISAN", ladrillo);

            var apariciones = new List<Vector3>();
            Muro(-18, 8, -5, 8, 3.6f, ladrillo); Muro(5, 8, 18, 8, 3.6f, ladrillo);
            LateralConNichos(-18, 8, 60, ladrillo, apariciones, 9.5f, 26, 48);
            LateralConNichos(18, 8, 60, ladrillo, apariciones, 9.5f, 34, 48);

            // frente del edificio
            B.Fachada(V(-18, 0, 20), V(-2.5f, 0, 20), V(0, 0, -1), 4.4f, azul);
            B.Fachada(V(2.5f, 0, 20), V(18, 0, 20), V(0, 0, -1), 4.4f, azul);
            B.Deco("Dintel", V(0, 3.8f, 20), V(5.2f, 1.2f, 0.45f), B.Oscuro);
            B.Letrero("SALINERA MERIDIANA · ARCHIVO", V(0, 3.8f, 19.7f), 0f, 0.3f, new Color(0.6f, 0.85f, 1f), 9f);
            B.Luz(V(0, 3f, 18), new Color(0.7f, 0.85f, 1f), 2.4f, 10f);
            B.Luz(V(-10, 3f, 17), new Color(1f, 0.72f, 0.38f), 2.2f, 11f); B.Luz(V(10, 3f, 17), new Color(1f, 0.72f, 0.38f), 2.2f, 11f);

            // sala de mapas (oeste): el plano de las valvulas
            Muro(-6, 22, -6, 25, 3.3f, oficina); Muro(-6, 29, -6, 34, 3.3f, oficina); Muro(-18, 34, -6, 34, 3.3f, oficina);
            B.Deco("Dintel", V(-6, 3f, 27), V(0.45f, 0.6f, 4.2f), B.Madera);
            B.Letrero("SALA DE MAPAS", V(-5.74f, 2.95f, 27), -90f, 0.26f, Color.white, 4f);
            B.Deco("Pizarra", V(-12, 1.9f, 33.74f), V(4.2f, 2f, 0.06f), B.Blanco);
            n.Plano = Texto("PLANO", V(-12, 1.9f, 33.68f), 0f, 0.21f, Color.black, 4f);
            B.Luz(V(-11, 2.9f, 30), new Color(1f, 0.85f, 0.55f), 2.2f, 10f);
            foreach (var x in new[] { -15f, -10f })
            {
                B.Solido("MesaDePlanos", V(x, 0.45f, 26), V(2.6f, 0.9f, 1.4f), B.Madera);
                B.Deco("Lamina", V(x, 0.92f, 26), V(1.8f, 0.01f, 1f), B.Blanco, V(0, x, 0));
                B.Cono("Rollo", V(x + 0.9f, 1f, 26.3f), 0.06f, 0.06f, 0.9f, 10, B.Blanco, V(0, 30, 90));
            }

            // oficinas (este) con estanterias
            for (int k = 0; k < 4; k++)
                foreach (var x in new[] { 9f, 13f })
                {
                    float z = 22.6f + k * 2.2f;
                    if (k == 2) continue;
                    B.Solido("Estanteria", V(x, 1.1f, z), V(2.4f, 2.2f, 0.45f), B.Metal);
                    for (float y = 0.4f; y < 2.2f; y += 0.55f)
                        for (int i = 0; i < 7; i++)
                            B.Deco("Carpeta", V(x - 0.95f + i * 0.3f, y, z - 0.25f), V(0.2f, 0.38f, 0.06f), i % 3 == 0 ? B.Rojo : i % 3 == 1 ? B.Amarillo : B.Blanco, V(0, 0, i == 3 ? 14 : 0));
                }

            // sala de bombas (este): valvulas y palanca sobre la pared norte
            Muro(6, 34, 6, 37, 3.3f, oficina); Muro(6, 41, 6, 46, 3.3f, oficina); Muro(6, 46, 18, 46, 3.3f, oficina);
            B.Deco("Dintel", V(6, 3f, 39), V(0.45f, 0.6f, 4.2f), B.Amarillo);
            B.Letrero("SALA DE BOMBAS", V(5.74f, 2.95f, 39), 90f, 0.26f, Color.black, 4f);
            B.Luz(V(11, 2.9f, 42), new Color(1f, 0.6f, 0.3f), 2.4f, 10f);
            var caño = B.Mat("caneria", new Color(0.3f, 0.38f, 0.42f), 0.55f);
            B.Cono("Caño", V(12, 2.35f, 45.55f), 0.16f, 0.16f, 11f, 10, caño, V(0, 0, 90));
            n.Valvulas = new Transform[3];
            var rojo = B.Mat("volante", new Color(0.7f, 0.12f, 0.08f), 0.5f);
            for (int i = 0; i < 3; i++)
            {
                float x = 8.2f + i * 2.1f;
                B.Cono("Bajada", V(x, 1.2f, 45.6f), 0.11f, 0.11f, 2.4f, 10, caño);
                var v = Ancla("Valvula" + i, V(x, 1.25f, 45.3f));
                KitDeEnemigo.Pieza(v, "Volante", MallaProcedural.Anillo(0.36f, 0.08f, 16), rojo, Vector3.zero, V(90, 0, 0));
                KitDeEnemigo.Pieza(v, "Radio", MallaProcedural.Caja(V(0.7f, 0.05f, 0.05f), 0.01f), rojo, Vector3.zero);
                KitDeEnemigo.Pieza(v, "Marca", MallaProcedural.Capsula(0.07f, 0.16f, 8, 2), B.Amarillo, V(0, 0.36f, -0.04f));
                n.Valvulas[i] = v;
                B.Letrero("V" + (i + 1), V(x, 1.92f, 45.4f), 0f, 0.22f, Color.white, 0.8f);
            }
            var bomba = Ancla("PalancaDeBomba", V(15f, 1.3f, 45.55f));
            n.Bomba = bomba;
            B.Deco("CajaDeBomba", V(15f, 1.3f, 45.68f), V(0.6f, 0.9f, 0.22f), B.Amarillo);
            B.Deco("Manija", V(15f, 1.52f, 45.42f), V(0.09f, 0.55f, 0.09f), rojo, V(35, 0, 0));
            B.Letrero("BOMBA", V(15f, 2f, 45.5f), 0f, 0.18f, Color.white, 1.4f);
            B.Solido("Motor", V(16.6f, 0.6f, 43), V(1.4f, 1.2f, 2f), B.Mat("generador", new Color(0.55f, 0.36f, 0.08f), 0.4f));

            // hall inundado
            var agua = new GameObject("Agua").transform;
            agua.SetParent(B.arena, false); agua.localPosition = V(0, 0.34f, 40);
            var liquido = B.Mat("salmuera", new Color(0.07f, 0.17f, 0.22f), 0.95f, new Color(0.02f, 0.09f, 0.12f));
            KitDeEnemigo.Pieza(agua, "Espejo", MallaProcedural.Caja(V(11.6f, 0.02f, 15f)), liquido, V(0, 0, 1));
            for (int i = 0; i < 24; i++)
                KitDeEnemigo.Pieza(agua, "HojaFlotando", MallaProcedural.Caja(V(0.22f, 0.006f, 0.3f)), B.Blanco, V(Azar(-5f, 5f), 0.02f, Azar(-6f, 7f)), V(0, Azar(0f, 360f), 0));
            n.Agua = agua;
            foreach (var p in new[] { V(-4, 0.5f, 36), V(4, 0.5f, 44), V(0, 0.5f, 47) })
                B.Luz(p, new Color(0.4f, 0.8f, 1f), 1.6f, 6f).gameObject.AddComponent<SP.Presentation.LuzTitilante>();
            foreach (var x in new[] { -3.5f, 3.5f })
                for (int i = 0; i < 3; i++) B.Cono("Columna", V(x, 2f, 30 + i * 9f), 0.3f, 0.3f, 4f, 10, B.Blanco);
            B.Letrero("PELIGRO: CABLES EN EL AGUA", V(0, 3.2f, 49.6f), 0f, 0.28f, new Color(1f, 0.85f, 0.2f), 8f);

            // boveda de planos (noroeste)
            Muro(-18, 40, -12, 40, 3.6f, oficina); Muro(-8, 40, -6, 40, 3.6f, oficina); Muro(-6, 40, -6, 57, 3.6f, oficina); Muro(-18, 57, -6, 57, 3.6f, oficina);
            n.Boveda = B.Puerta("PuertaDeLaBoveda", V(-10, 0, 40), 4f, B.Mat("boveda", new Color(0.28f, 0.3f, 0.33f), 0.7f));
            B.Letrero("BOVEDA DE PLANOS", V(-10, 3.45f, 39.7f), 0f, 0.26f, Color.white, 4.5f);
            (n.Ruedas, n.Tambores) = Ruedas(V(-12, 1.35f, 56.2f), 0f);
            B.Luz(V(-12, 2.9f, 50), new Color(0.6f, 1f, 0.7f), 2f, 10f);
            for (int i = 0; i < 5; i++) B.Solido("Archivero", V(-17.3f, 1f, 43 + i * 1.3f), V(0.8f, 2f, 1.1f), B.Metal);
            for (int i = 0; i < 4; i++) B.Cono("Plano", V(-8f + i * 0.25f, 0.45f, 55.6f), 0.07f, 0.07f, 0.9f, 10, B.Blanco, V(8 + i * 4, 0, i * 3));
            n.Partes = new Transform[3]; n.Cifras = new TMP_Text[3];
            (n.Partes[0], n.Cifras[0]) = Parte("Expediente1", V(-6.45f, 1.45f, 48), 90f, "EXPEDIENTE 1");
            (n.Partes[1], n.Cifras[1]) = Parte("Expediente2", V(11, 1.45f, 29.6f), 0f, "EXPEDIENTE 2");
            (n.Partes[2], n.Cifras[2]) = Parte("Expediente3", V(3, 1.45f, 56), 0f, "EXPEDIENTE 3");

            // reja, escalera y techo
            Muro(-18, 60, -3, 60, 4.4f, ladrillo); Muro(3, 60, 18, 60, 4.4f, ladrillo);
            n.RejaDelTecho = B.Puerta("RejaDelTecho", V(0, 0, 60), 6f, B.Mat("reja", new Color(0.35f, 0.3f, 0.12f), 0.5f));
            B.Letrero("SALIDA POR EL TECHO", V(0, 3.6f, 59.7f), 0f, 0.3f, new Color(0.5f, 1f, 0.6f), 6f);
            const float largoDeRampa = 10.77f, angulo = 21.8f;
            var rampa = B.Solido("Rampa", V(0, 1.768f, 65.09f), V(6f, 0.5f, largoDeRampa), B.Vereda);
            rampa.transform.localRotation = Quaternion.Euler(-angulo, 0f, 0f);
            for (int i = 0; i < 16; i++) B.Deco("Escalon", V(0, 4f * (i + 0.5f) / 16f + 0.03f, 60f + 10f * (i + 0.5f) / 16f), V(5.6f, 0.05f, 0.12f), B.Amarillo, V(-angulo, 0, 0));
            foreach (var x in new[] { -3.3f, 3.3f })
            {
                Muro(x, 60, x, 70, 4.4f, ladrillo);
                D.Vara(V(x, 5.4f, 70), V(x, 4.5f, 60), 0.07f, B.Metal);
            }
            B.Solido("Techo", V(0, 2f, 80), V(20, 4, 20), B.Mat("azotea", new Color(0.22f, 0.21f, 0.22f)));
            Muro(-18, 70, -10, 70, 5f, ladrillo); Muro(10, 70, 18, 70, 5f, ladrillo);
            foreach (var x in new[] { -10.1f, 10.1f }) B.Fachada(V(x, 4, 70), V(x, 4, 90), V(1, 0, 0), 1.1f, ladrillo, false);
            B.Fachada(V(-10, 4, 90), V(10, 4, 90), V(0, 0, 1), 1.1f, ladrillo, false);
            B.Fachada(V(-10, 4, 70), V(-3.3f, 4, 70), V(0, 0, 1), 1.1f, ladrillo, false);
            B.Fachada(V(3.3f, 4, 70), V(10, 4, 70), V(0, 0, 1), 1.1f, ladrillo, false);
            RefugioFinal(n, "SALA DE ANTENAS", -6, 76, 6, 85, 4f, oficina);
            D.Tanque(V(-8, 4, 74), 1f); D.Tanque(V(8, 4, 87), 1f);
            foreach (var p in new[] { V(8, 4, 73), V(-8, 4, 84) })
            {
                B.Solido("Ventilacion", p + V(0, 0.6f, 0), V(1.6f, 1.2f, 1.6f), B.Metal);
                B.Cono("Sombrerete", p + V(0, 1.4f, 0), 0.7f, 0.15f, 0.4f, 10, B.Oscuro);
            }
            D.Vara(V(4, 7.4f, 82), V(4, 12f, 82), 0.1f, B.Metal, 0.4f);
            for (int i = 0; i < 4; i++) D.Vara(V(3.2f, 8.5f + i, 82), V(4.8f, 8.5f + i, 82), 0.03f, B.Metal);
            B.Luz(V(0, 6.5f, 72), new Color(0.8f, 0.9f, 1f), 2.6f, 12f);

            // patio: autos, carteles, arboles y sacos
            B.Auto(V(-11, 0, 14), 70f, new Color(0.75f, 0.76f, 0.78f));
            B.Auto(V(10.5f, 0, 15.5f), 115f, new Color(0.16f, 0.27f, 0.4f), true);
            D.Sacos(V(-4.5f, 0, 18.5f), 0f, 3); D.Sacos(V(4.5f, 0, 18.5f), 0f, 3);
            for (int i = 0; i < 6; i++) B.Barril(V(-14 + i * 0.8f, 0, 19.2f), i % 2 == 0 ? B.Rojo : B.Metal);
            B.Cajon(V(15, 0, 19), 1.1f, 10f); B.Cajon(V(16, 0, 58.6f), 1f, 40f); B.Cajon(V(-5, 0, 58.4f), 0.8f, 5f);
            B.Solido("Fotocopiadora", V(4.8f, 0.55f, 22), V(0.9f, 1.1f, 0.8f), B.Blanco);
            B.Solido("Mostrador", V(-3.4f, 0.55f, 23.4f), V(2.6f, 1.1f, 0.7f), B.Madera);
            B.Letrero("LA VERDAD SE ARCHIVA\n— MERIDIANA", V(-17.74f, 2.6f, 44), -90f, 0.3f, new Color(0.9f, 0.85f, 0.75f), 7f);
            B.Letrero("NADIE PIDIO AYUDA", V(17.74f, 2.4f, 27), 90f, 0.36f, new Color(0.95f, 0.3f, 0.25f), 7f);
            B.Papeles(V(0, 0, 25), 5f, 40); B.Papeles(V(12, 0, 27), 4f, 25); B.Papeles(V(-12, 0, 29), 4f, 25); B.Papeles(V(0, 0, 54), 5f, 30);
            foreach (var p in new[] { V(-16.5f, 0, 59), V(16.5f, 0, 21.5f), V(0.5f, 0, 58.5f), V(-12, 0, 52), V(15, 0, 10) }) B.Costra(p, Azar(0.6f, 1.2f), 12);
            for (int i = 0; i < 30; i++) D.Matorral(V((i % 2 == 0 ? -1f : 1f) * Azar(5.5f, 17f), 0, Azar(8.5f, 19f)), Azar(0.2f, 0.5f));

            Suministros(n, new[] { V(-3.8f, 0.6f, 4.4f), V(-3.4f, 1.25f, 23.4f), V(9, 0.3f, 35), V(5, 0.3f, 57), V(-8, 4.3f, 72) },
                new[] { V(-4.3f, 0.65f, 1.8f), V(-16, 0.3f, 32), V(16, 0.3f, 29), V(-3, 5.3f, 83) }, V(12, 0, 56));

            apariciones.AddRange(new[] { V(-15, 0, 58), V(15, 0, 58), V(16, 0, 21.5f), V(-16, 0, 21.5f), V(-8.5f, 4, 88), V(8.5f, 4, 76), V(-8.5f, 4, 76) });
            n.Apariciones = B.PuntosEn("Aparicion", apariciones.ToArray());
            n.Errantes = B.PuntosEn("Errante", V(-8, 0, 16), V(7, 0, 12), V(1, 0, 28), V(-2, 0, 46), V(13, 0, 38), V(-13, 0, 30), V(3, 0, 53), V(-9, 0, 55));
            n.PuntoCampanero = B.Punto("PuntoCampanero", V(0, 0, 45));
            n.PuntoAnzuelo = B.Punto("PuntoAnzuelo", V(0, 0, 45));
            n.Emboscadas = B.PuntosEn("Emboscada", V(0, 0, 36), V(0, 0, 52), V(2, 0, 34));
            n.ZonaDeLaEscalera = Ancla("ZonaDeLaEscalera", V(0, 0.05f, 55));
            foreach (var z in new[] { 50.5f, 59.3f }) B.Deco("Zona", V(0, 0.022f, z), V(10, 0.01f, 0.22f), B.Amarillo);
            n.Controles = B.PuntosEn("Control", V(3, 1.05f, 38), V(-9, 1.05f, 43), V(0, 1.05f, 63));
            n.Recorrido = new[] { V(0, 0, 2), V(0, 0, 30), V(10, 0, 40), V(-10, 0, 44), V(0, 0, 55), V(0, 4, 70), V(0, 4, 80) };
            n.LucesDeEnergia = new Light[0]; n.CartelesDeEnergia = new Renderer[0];

            // fondo: galpones, chimeneas y sierras
            var tono = B.Mat("fondo_b", new Color(0.13f, 0.16f, 0.2f));
            for (int i = 0; i < 7; i++)
                foreach (var x in new[] { -32f, 32f })
                {
                    float alto = Azar(4f, 8f);
                    B.Deco("CasaDeFondo", V(x + Azar(-2f, 2f), alto * 0.5f, i * 14f), V(Azar(7f, 10f), alto, Azar(7f, 11f)), tono);
                    if (i % 2 == 0) B.Deco("VentanaDeFondo", V(x > 0 ? x - 5.6f : x + 5.6f, 2.5f, i * 14f), V(0.05f, 0.9f, 1.4f), B.VentanaEncendida);
                }
            D.TechosADosAguas();
            B.Cono("Chimenea", V(-25, 10, 100), 2.4f, 1.5f, 20f, 10, B.Metal);
            B.Cono("Chimenea", V(-18, 8, 108), 2f, 1.3f, 16f, 10, B.Metal);
            B.Cono("Salar", V(40, 2.5f, 125), 18f, 2f, 5f, 14, B.Sal);
            D.Montanas(160f, -90f, 90f); D.Montanas(-55f, -90f, 90f);
        }
    }
}
