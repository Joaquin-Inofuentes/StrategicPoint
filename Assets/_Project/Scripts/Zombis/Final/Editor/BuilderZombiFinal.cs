using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Enemigos;
using SP.Zombis;
using A = SP.EditorTools.ArquitecturaZombi;
using B = SP.EditorTools.BuilderZombiNivel1;
using D = SP.EditorTools.DecoradoZombi;

namespace SP.EditorTools
{
    // Genera los capitulos 6 ("La cuenca") y 7 ("Compuertas"). Todo original y armado por codigo.
    public static class BuilderZombiFinal
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float Azar(float a, float b) => a + (float)B.azar.NextDouble() * (b - a);

        [MenuItem("Strategic Point/Zombis/Construir capitulos 6 y 7")]
        public static void Construir()
        {
            for (int n = 6; n <= 7; n++)
            {
                var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Armar(n);
                string ruta = BuilderZombiCampana.Ruta(n);
                Directory.CreateDirectory(Path.GetDirectoryName(ruta));
                EditorSceneManager.SaveScene(escena, ruta);
                var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
                if (!lista.Exists(e => e.path == ruta))
                {
                    lista.Add(new EditorBuildSettingsScene(ruta, true));
                    EditorBuildSettings.scenes = lista.ToArray();
                }
            }
            AssetDatabase.SaveAssets();
        }

        public static void JugarSolo6() => Jugar(6);
        public static void JugarSolo7() => Jugar(7);
        static void Jugar(int n) { EditorSceneManager.OpenScene(BuilderZombiCampana.Ruta(n)); EditorApplication.isPlaying = true; }

        public static JuegoZombi Armar(int capitulo)
        {
            B.azar = new System.Random(4321 + capitulo);
            B.lucesDeEnergia.Clear(); B.cartelesDeEnergia.Clear();
            A.Reiniciar();
            VestuarioZombi.Reiniciar();
            B.Ambiente();
            var raiz = new GameObject("NivelZombi");
            var nivel = capitulo == 6 ? (NivelDeCierre)raiz.AddComponent<NivelCuenca>() : raiz.AddComponent<NivelCompuertas>();
            var juego = raiz.AddComponent<JuegoZombi>();
            juego.Nivel = nivel;
            B.arena = new GameObject("Arena").transform;
            nivel.Arena = B.arena;
            if (nivel is NivelCuenca c) Cuenca(c); else Represa((NivelCompuertas)nivel);
            VestuarioZombi.Guardar(B.arena, capitulo == 6 ? "cuenca" : "represa");
            nivel.LucesDeEnergia = new Light[0]; nivel.CartelesDeEnergia = new Renderer[0];

            var camara = new GameObject("Camara") { tag = "MainCamera" };
            var cam = camara.AddComponent<Camera>();
            cam.fieldOfView = 75f; cam.nearClipPlane = 0.08f; cam.farClipPlane = 260f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor;
            camara.AddComponent<AudioListener>();
            camara.transform.position = V(0, 1.7f, 2);
            juego.Camara = cam;
            return juego;
        }

        // ------------------------------------------------------------ piezas comunes
        static Transform Ancla(string nombre, Vector3 pos, float giro = 0f)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(B.arena.parent, false);
            t.SetPositionAndRotation(pos, Quaternion.Euler(0f, giro, 0f));
            return t;
        }

        static Material Rotulo(string clave, Color c, float suavidad = 0.15f, Color? emision = null) => B.Mat("fin_" + clave, c, suavidad, emision);

        static void Muro(float x0, float z0, float x1, float z1, float alto, Color color)
        {
            bool enX = Mathf.Abs(x1 - x0) > Mathf.Abs(z1 - z0);
            B.Fachada(V(x0, 0, z0), V(x1, 0, z1), enX ? V(0, 0, 1) : V(1, 0, 0), alto, color, false);
        }

        // Refugio de inicio abovedado, con la puerta al norte.
        static void Inicio(NivelZombi n, string nombre, string grafiti, Color color)
        {
            Muro(-5, 0, 5, 0, 3.2f, color);
            Muro(-5, 0, -5, 8, 3.2f, color);
            Muro(5, 0, 5, 8, 3.2f, color);
            Muro(-5, 8, -1.3f, 8, 3.2f, color);
            Muro(1.3f, 8, 5, 8, 3.2f, color);
            var muro = Rotulo("refugio_" + ColorUtility.ToHtmlStringRGB(color), color);
            A.Pieza("Boveda", A.Arco(10f, 2.1f, 0.22f, 8.6f, 12), Rotulo("chapa", new Color(0.30f, 0.22f, 0.18f), 0.45f), V(0, 3.3f, 4));
            foreach (var z in new[] { 0.1f, 7.9f }) A.Pieza("Timpano", A.Timpano(10f, 2.1f, 0.3f, 12), muro, V(0, 3.3f, z));
            foreach (var x in new[] { -3.2f, 3.2f }) A.Ventana(V(x, 1.7f, 8.22f), 0f, 0.9f, 0.8f, B.Oscuro, B.Blanco);
            B.Deco("Dintel", V(0, 3.1f, 8), V(2.8f, 0.4f, 0.45f), B.Oscuro);
            n.PuertaInicio = B.Puerta("PuertaDelRefugio", V(0, 0, 8), 2.6f, B.Mat("puerta_verde", new Color(0.2f, 0.33f, 0.26f), 0.35f));
            B.Luz(V(0, 3.6f, 3.5f), new Color(1f, 0.8f, 0.55f), 2.4f, 11f);
            B.Deco("Tubo", V(0, 4.4f, 3.5f), V(0.14f, 0.06f, 1.4f), B.VentanaEncendida);
            B.Letrero(nombre, V(0, 2.82f, 7.72f), 0f, 0.17f, new Color(1f, 0.85f, 0.4f));
            B.Letrero(grafiti, V(-4.76f, 1.9f, 4f), -90f, 0.22f, new Color(0.9f, 0.3f, 0.22f), 5f);
            B.Solido("Banco", V(-4.4f, 0.25f, 2.5f), V(0.7f, 0.5f, 2.6f), B.Madera);
            B.Solido("Mesa", V(3.9f, 0.42f, 5.6f), V(1.4f, 0.84f, 0.8f), B.Madera);
            B.Deco("Radio", V(3.9f, 1f, 5.6f), V(0.5f, 0.3f, 0.22f), B.Metal);
            B.Cajon(V(-4.2f, 0, 0.9f), 0.8f, 8f);
            B.Papeles(V(1.5f, 0, 3), 2.5f, 10);
            n.Salidas = B.PuntosEn("Salida", V(0, 1.05f, 4), V(-1.6f, 1.05f, 2.6f), V(1.6f, 1.05f, 2.6f), V(0, 1.05f, 1.4f));
        }

        static void Suministros(NivelZombi n, Vector3[] municiones, Vector3[] botiquines, Vector3 rescate)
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
            A.Torre(rescate + V(0, 0, 2.6f), 1.5f, 3.6f, 9, Rotulo("deposito", new Color(0.30f, 0.33f, 0.36f)), Rotulo("chapa", new Color(0.30f, 0.22f, 0.18f), 0.45f));
            B.Deco("PuertaDeRescate", rescate + V(0, 1.2f, 1.05f), V(1.3f, 2.4f, 0.14f), B.Madera);
            B.Letrero("GOLPEEN SI QUEDAN VIVOS", rescate + V(0, 2.65f, 0.7f), 0f, 0.13f, new Color(1f, 0.8f, 0.35f), 3f);
        }

        static void Montanas(float z) => D.Montanas(z, -90f, 90f);

        // ------------------------------------------------------------ capitulo 6
        static void Cuenca(NivelCuenca n)
        {
            var viento = new Color(0.30f, 0.27f, 0.26f);
            RenderSettings.fogColor = viento; RenderSettings.fogStartDistance = 14f; RenderSettings.fogEndDistance = 115f;
            RenderSettings.ambientLight = new Color(0.52f, 0.47f, 0.47f);
            var luna = GameObject.Find("Luna").GetComponent<Light>(); luna.color = new Color(1f, 0.84f, 0.68f); luna.intensity = 0.8f;

            var salar = Rotulo("salar", new Color(0.52f, 0.50f, 0.49f), 0.35f);
            var sal = Rotulo("sal_roca", new Color(0.66f, 0.63f, 0.60f), 0.4f);
            var salmuera = Rotulo("pileta", new Color(0.20f, 0.36f, 0.38f), 0.9f);
            var chapa = Rotulo("chapa", new Color(0.30f, 0.22f, 0.18f), 0.45f);
            var hormigon = Rotulo("hormigon", new Color(0.42f, 0.41f, 0.39f));
            var oxido = Rotulo("oxido", new Color(0.45f, 0.24f, 0.12f), 0.3f);
            B.Solido("Piso", V(0, -0.5f, 68), V(120, 1, 170), salar);
            Inicio(n, "SALINAS · GARITA 6", "EL AGUA DULCE\nLA DESHACE — N.Q.", new Color(0.38f, 0.34f, 0.30f));

            var apariciones = new List<Vector3>();
            A.LateralConNichos(-30, 8, 84, sal, apariciones, 14, 42, 64);
            A.LateralConNichos(30, 8, 84, sal, apariciones, 26, 50, 68);
            A.Farallon(-30, 8, -5, 8, 3.8f, sal); A.Farallon(5, 8, 30, 8, 3.8f, sal);

            // piletas de evaporacion con sus bordos, huellas y monticulos de sal para cubrirse
            foreach (var p in new[] { V(-12, 0, 33), V(11, 0, 17), V(12, 0, 50), V(-11, 0, 48), V(-22, 0, 73), V(2, 0, 68), V(23, 0, 16) })
            {
                float ax = Azar(8f, 11f), az = Azar(7f, 9f);
                B.Deco("Pileta", p + V(0, 0.012f, 0), V(ax, 0.01f, az), salmuera);
                foreach (var s in new[] { -1f, 1f })
                {
                    A.Pieza("Bordo", MallaProcedural.Capsula(0.14f, ax + 0.4f, 7, 2), sal, p + V(0, 0.02f, s * az * 0.5f), V(0, 0, 90));
                    A.Pieza("Bordo", MallaProcedural.Capsula(0.14f, az + 0.4f, 7, 2), sal, p + V(s * ax * 0.5f, 0.02f, 0), V(90, 0, 0));
                }
            }
            foreach (var p in new[] { V(-8, 0, 18), V(7, 0, 34), V(-22, 0, 38), V(23, 0, 60), V(-4, 0, 54), V(8, 0, 74), V(-12, 0, 70), V(25, 0, 34) })
            {
                float r = Azar(1.3f, 2.1f), h = Azar(1.4f, 2.2f);
                A.Choque("Monticulo", p + V(0, h * 0.4f, 0), V(r * 1.3f, h * 0.8f, r * 1.3f));
                A.Pieza("Monticulo", MallaProcedural.TroncoDeCono(r, 0.12f, h, 9), sal, p + V(0, h * 0.5f, 0), V(0, Azar(0, 90), 0));
                A.Roca(p + V(r * 0.6f, 0.2f, -r * 0.5f), V(0.6f, 0.4f, 0.6f), sal);
                B.Costra(p + V(-r, 0, r * 0.4f), 0.8f, 7);
            }
            for (int i = 0; i < 40; i++) B.Costra(V(Azar(-27f, 27f), 0, Azar(10f, 82f)), Azar(0.3f, 0.7f), 4);

            // cargador de sal: cinta sobre caballetes y silos
            A.Silo(V(-25, 0, 30), 2.4f, 11f, Rotulo("silo", new Color(0.50f, 0.52f, 0.52f), 0.45f));
            A.Silo(V(-25, 0, 52), 2f, 9f, Rotulo("silo", new Color(0.50f, 0.52f, 0.52f), 0.45f));
            D.Vara(V(-25, 8.5f, 31), V(-12, 1.2f, 40), 0.3f, B.Oscuro);
            for (int i = 1; i < 4; i++)
            {
                var p = Vector3.Lerp(V(-25, 8.5f, 31), V(-12, 1.2f, 40), i / 4f);
                D.Vara(V(p.x - 0.8f, 0, p.z), p, 0.09f, oxido); D.Vara(V(p.x + 0.8f, 0, p.z), p, 0.09f, oxido);
            }
            B.Auto(V(-9, 0, 39), 130f, new Color(0.62f, 0.46f, 0.08f), true);
            B.Auto(V(10, 0, 27), 64f, new Color(0.62f, 0.46f, 0.08f), true);
            B.Auto(V(-7, 0, 63), 8f, new Color(0.5f, 0.5f, 0.52f));
            A.Caneria(0.28f, oxido, V(28.5f, 0.7f, 10), V(28.5f, 0.7f, 44), V(26, 0.7f, 46), V(26, 4f, 46), V(26, 4f, 76), V(12, 4f, 82));
            for (float z = 50; z < 78; z += 8f) D.Vara(V(26, 0, z), V(26, 3.8f, z), 0.1f, B.Metal);

            // antenas: consola delante, mastil, plato que gira y haz hacia donde apunta
            var mandos = new[] { V(-20, 1.1f, 22.6f), V(20, 1.1f, 22.6f), V(-16, 1.1f, 58.6f) };
            n.Mandos = new Transform[3]; n.Platos = new Transform[3]; n.Haces = new Transform[3]; n.Lamparas = new Renderer[3];
            var plato = Rotulo("plato", new Color(0.80f, 0.80f, 0.76f), 0.55f);
            for (int i = 0; i < 3; i++)
            {
                var m = mandos[i]; var pie = V(m.x, 0, m.z + 1.6f);
                n.Mandos[i] = Ancla("Antena" + i, m);
                A.Mastil(pie, 6f, 1.6f, oxido);
                B.Deco("Consola", V(m.x, 0.55f, m.z + 0.2f), V(0.7f, 1.1f, 0.3f), B.Amarillo);
                A.Pieza("Manivela", MallaProcedural.Anillo(0.22f, 0.05f, 12), B.Oscuro, V(m.x, 1.05f, m.z), V(90, 0, 0));
                B.Letrero("ANTENA " + (i + 1), V(m.x, 1.55f, m.z), 0f, 0.14f, Color.white, 2f);
                var giro = new GameObject("Plato" + i).transform;
                giro.SetParent(B.arena, false); giro.localPosition = pie + V(0, 6.4f, 0);
                A.Pieza("Cuenco", MallaProcedural.Revolucion(16, new Vector2(0.15f, -0.25f), new Vector2(0.75f, -0.1f), new Vector2(1.25f, 0.22f), new Vector2(1.3f, 0.26f)), plato, V(0, 0, 0.1f), V(90, 0, 0), giro);
                A.Pieza("Foco", MallaProcedural.Capsula(0.1f, 0.34f, 8, 2), B.Oscuro, V(0, 0, 0.75f), V(90, 0, 0), giro);
                A.Pieza("Brazo", MallaProcedural.Cilindro(0.03f, 0.9f, 6), B.Metal, V(0, -0.2f, 0.45f), V(70, 0, 0), giro);
                n.Platos[i] = giro;
                var haz = new GameObject("Haz" + i).transform;
                haz.SetParent(B.arena, false); haz.localPosition = giro.localPosition;
                A.Pieza("Rayo", MallaProcedural.Caja(V(0.07f, 0.07f, 1f)), Rotulo("rayo", new Color(0.2f, 0.6f, 0.3f), 0.2f, new Color(0.2f, 0.8f, 0.3f)), V(0, 0, 0.5f), null, haz);
                n.Haces[i] = haz;
                n.Lamparas[i] = A.Pieza("Lampara", MallaProcedural.Capsula(0.2f, 0.45f, 10, 3), Rotulo("lampara", new Color(0.5f, 0.1f, 0.1f), 0.8f, new Color(1f, 0.1f, 0.1f)), pie + V(0, 7.5f, 0));
                B.Luz(m + V(0, 1.6f, -1f), new Color(1f, 0.75f, 0.4f), 1.8f, 7f);
            }
            // la represa al fondo y la luz de Vera
            B.Deco("RepresaLejana", V(-16, 6, 146), V(70, 12, 4), Rotulo("lejos", new Color(0.16f, 0.17f, 0.2f)));
            D.Vara(V(-16, 12, 144), V(-16, 20, 144), 0.3f, B.Oscuro);
            var faro = A.Pieza("FaroDeVera", MallaProcedural.Capsula(0.8f, 1.8f, 10, 3), Rotulo("faro", new Color(0.3f, 1f, 0.5f), 0.9f, new Color(0.6f, 3f, 1.2f)), V(-16, 20.5f, 144));
            n.Faro = faro.transform;
            B.Letrero("LA REPRESA ↑", V(-13.5f, 0.9f, 59f), 0f, 0.14f, new Color(0.5f, 1f, 0.6f), 2.5f);

            // deposito de la bateria
            for (int i = 0; i < 4; i++) D.Vara(V(16 + (i % 2) * 4.4f, 0, 62 + (i / 2) * 3.4f), V(16 + (i % 2) * 4.4f, 2.9f, 62 + (i / 2) * 3.4f), 0.1f, B.Madera);
            A.Pieza("TechoDeDeposito", A.Arco(4.8f, 0.9f, 0.12f, 4f, 10), chapa, V(18.2f, 2.9f, 63.7f));
            var bateria = new GameObject("Bateria").transform;
            bateria.SetParent(B.arena, false); bateria.localPosition = V(18, 0.35f, 62.4f);
            A.Pieza("Cuerpo", MallaProcedural.Caja(V(1.1f, 0.55f, 0.55f), 0.08f), Rotulo("bateria", new Color(0.16f, 0.22f, 0.45f), 0.5f), Vector3.zero, null, bateria);
            foreach (var x in new[] { -0.3f, 0.3f }) A.Pieza("Borne", MallaProcedural.Cilindro(0.07f, 0.16f, 8), x < 0 ? B.Rojo : B.Amarillo, V(x, 0.33f, 0), null, bateria);
            foreach (var x in new[] { -0.62f, 0.62f }) A.Pieza("Asa", MallaProcedural.Anillo(0.15f, 0.05f, 10), B.Metal, V(x, 0.05f, 0), V(0, 0, 90), bateria);
            n.Bateria = bateria;
            B.Luz(V(18, 2.4f, 63), new Color(0.6f, 0.8f, 1f), 2.4f, 9f);
            B.Letrero("BATERIA DE RESPALDO", V(18.2f, 2.6f, 62f), 0f, 0.16f, Color.white, 3.5f);

            var caja = Ancla("CajaDeRadio", V(-6.5f, 0.35f, 81.6f));
            n.CajaDeRadio = caja;
            B.Deco("Gabinete", V(-6.5f, 0.9f, 82.6f), V(1.4f, 1.8f, 0.7f), B.Metal);
            B.Deco("Zocalo", V(-6.5f, 0.02f, 81.6f), V(1.5f, 0.02f, 0.8f), B.Amarillo);
            B.Letrero("RADIO: COLOCAR BATERIA", V(-6.5f, 2.05f, 82.2f), 0f, 0.14f, new Color(1f, 0.85f, 0.3f), 3f);
            A.Mastil(V(-9.5f, 0, 82.4f), 14f, 1.8f, B.Metal);
            B.Luz(V(-6.5f, 3f, 80.5f), new Color(1f, 0.75f, 0.35f), 2.4f, 9f);

            // estacion de bombeo: muro con porton, patio, bombas, tanques y naves
            Muro(-30, 84, -4, 84, 4.2f, new Color(0.40f, 0.36f, 0.32f)); Muro(4, 84, 30, 84, 4.2f, new Color(0.40f, 0.36f, 0.32f));
            n.PortonDeEstacion = B.Puerta("PortonDeEstacion", V(0, 0, 84), 8f, Rotulo("porton", new Color(0.35f, 0.26f, 0.14f), 0.45f));
            A.Pieza("ArcoDeEntrada", A.Arco(8.4f, 2f, 0.55f, 0.9f, 12), hormigon, V(0, 3f, 84));
            B.Letrero("ESTACION DE BOMBEO Nº 1", V(0, 5.9f, 83.6f), 0f, 0.34f, new Color(0.7f, 0.9f, 1f), 11f);
            foreach (var x in new[] { -5.4f, 5.4f }) A.Torre(V(x, 0, 84), 1.2f, 6f, 8, hormigon, chapa);
            B.Deco("Losa", V(0, 0.008f, 103), V(47, 0.01f, 37), Rotulo("losa", new Color(0.29f, 0.29f, 0.29f), 0.4f));
            A.LateralConNichos(-24, 84, 122, sal, apariciones, 88, 106);
            A.LateralConNichos(24, 84, 122, sal, apariciones, 88, 106);
            foreach (var p in new[] { V(-8.5f, 0, 103), V(8.5f, 0, 92) })
            {
                A.Choque("Bomba", p + V(0, 0.9f, 0), V(2f, 1.8f, 3.6f));
                B.Deco("Base", p + V(0, 0.2f, 0), V(2.4f, 0.4f, 4f), hormigon);
                A.Pieza("Carcasa", MallaProcedural.Capsula(0.85f, 3.4f, 14, 3), Rotulo("bombaazul", new Color(0.16f, 0.36f, 0.48f), 0.55f), p + V(0, 1.2f, 0), V(90, 0, 0));
                for (int i = -1; i <= 1; i++) A.Pieza("Aleta", MallaProcedural.Anillo(0.88f, 0.12f, 14), B.Metal, p + V(0, 1.2f, i * 0.7f), V(90, 0, 0));
                A.Caneria(0.25f, oxido, p + V(0, 2f, 1f), p + V(0, 5f, 1f), V(p.x, 5f, 121));
            }
            A.Torre(V(-19, 0, 117), 3f, 7.5f, 14, Rotulo("tanque_de_agua", new Color(0.30f, 0.40f, 0.46f), 0.45f), chapa, true);
            A.Torre(V(19, 0, 117), 3f, 7.5f, 14, Rotulo("tanque_de_agua", new Color(0.30f, 0.40f, 0.46f), 0.45f), chapa, true);
            B.Letrero("AGUA DULCE", V(-19, 4.4f, 113.8f), 0f, 0.4f, new Color(0.7f, 0.9f, 1f), 5f);
            var ladrillo = Rotulo("ladrillo", new Color(0.34f, 0.20f, 0.16f));
            A.Nave(-38, 98, 11f, 24f, 6f, ladrillo, chapa);
            A.Nave(38, 104, 11f, 28f, 6.5f, ladrillo, chapa);
            A.Torre(V(-33, 0, 122), 1.6f, 18f, 12, ladrillo, B.Oscuro, false, false);

            // hidrantes con su chorro
            var hidrantes = new[] { V(-15, 0.9f, 96), V(15, 0.9f, 100), V(0, 0.9f, 116) };
            n.Hidrantes = new Transform[3]; n.Chorros = new Transform[3];
            var rojo = Rotulo("hidrante", new Color(0.75f, 0.10f, 0.07f), 0.5f);
            var agua = Rotulo("agua", new Color(0.65f, 0.85f, 1f), 0.95f, new Color(0.18f, 0.35f, 0.5f));
            for (int i = 0; i < 3; i++)
            {
                var p = hidrantes[i];
                n.Hidrantes[i] = Ancla("Hidrante" + i, p);
                A.Pieza("Cuerpo", MallaProcedural.Revolucion(12, new Vector2(0.3f, 0f), new Vector2(0.2f, 0.12f), new Vector2(0.2f, 0.8f), new Vector2(0.28f, 0.86f), new Vector2(0.2f, 1f), new Vector2(0f, 1.12f)), rojo, V(p.x, 0, p.z + 0.25f));
                A.Pieza("Volante", MallaProcedural.Anillo(0.24f, 0.06f, 12), B.Amarillo, p + V(0, 0, 0.02f), V(90, 0, 0));
                A.Pieza("Monitor", MallaProcedural.TroncoDeCono(0.14f, 0.07f, 0.8f, 10), B.Metal, p + V(0, 0.45f, 0.1f), V(-55, 0, 0));
                B.Deco("Marca", V(p.x, 0.016f, p.z), V(2f, 0.004f, 2f), B.Amarillo);
                B.Letrero("HIDRANTE " + (i + 1), p + V(0, 1.5f, 0.2f), 0f, 0.15f, Color.white, 2.4f);
                B.Luz(p + V(0, 2f, -0.6f), new Color(0.6f, 0.85f, 1f), 1.8f, 7f);
                var chorro = new GameObject("Chorro" + i).transform;
                chorro.SetParent(B.arena, false);
                for (int g = 0; g < 46; g++) A.Pieza("Gota", MallaProcedural.Capsula(0.09f, 0.5f, 6, 1), agua, p, null, chorro);
                chorro.gameObject.SetActive(false);
                n.Chorros[i] = chorro;
            }
            B.Luz(V(0, 5f, 103), new Color(1f, 0.6f, 0.3f), 2.6f, 18f);
            B.Luz(V(-12, 4f, 88), new Color(0.85f, 0.92f, 1f), 2.2f, 13f); B.Luz(V(12, 4f, 116), new Color(0.85f, 0.92f, 1f), 2.2f, 13f);

            // sala de bombas: refugio final
            var sala = new Color(0.30f, 0.38f, 0.42f);
            Muro(-24, 122, -1.4f, 122, 3.6f, sala); Muro(1.4f, 122, 24, 122, 3.6f, sala);
            Muro(-8, 122, -8, 132, 3.4f, sala); Muro(8, 122, 8, 132, 3.4f, sala); Muro(-8, 132, 8, 132, 3.4f, sala);
            var pared = Rotulo("sala", sala);
            A.Pieza("Boveda", A.Arco(16f, 3f, 0.25f, 10.6f, 14), chapa, V(0, 3.4f, 127));
            A.Pieza("Timpano", A.Timpano(16f, 3f, 0.3f, 14), pared, V(0, 3.4f, 122));
            A.Pieza("Timpano", A.Timpano(16f, 3f, 0.3f, 14), pared, V(0, 3.4f, 132));
            foreach (var x in new[] { -5f, 5f }) A.Ventana(V(x, 1.8f, 121.76f), 0f, 1.4f, 1f, B.VentanaEncendida, B.Blanco);
            B.Deco("Dintel", V(0, 3.1f, 122), V(3f, 0.4f, 0.45f), B.Oscuro);
            n.PuertaRefugio = B.Puerta("PersianaDelRefugio", V(0, 0, 122), 2.8f, B.Mat("persiana", new Color(0.4f, 0.43f, 0.46f), 0.5f));
            B.Letrero("SALA DE BOMBAS", V(0, 4.6f, 121.65f), 0f, 0.36f, new Color(0.7f, 0.85f, 1f), 9f);
            n.BotonDeCierre = Ancla("BotonDeCierre", V(2.2f, 1.2f, 122.4f));
            B.Deco("Boton", V(2.2f, 1.2f, 122.26f), V(0.24f, 0.24f, 0.1f), B.Rojo);
            B.Solido("Consola", V(0, 0.45f, 130.4f), V(5f, 0.9f, 0.9f), B.Metal);
            for (int i = 0; i < 9; i++) B.Deco("Indicador", V(-2f + i * 0.5f, 1.05f, 130.1f), V(0.18f, 0.28f, 0.06f), i % 3 == 0 ? B.VentanaEncendida : B.Oscuro);
            B.Deco("RadioDeVera", V(-3.4f, 1.05f, 130.4f), V(0.7f, 0.4f, 0.3f), B.Oscuro);
            B.Luz(V(-2f, 2.9f, 127), new Color(1f, 0.85f, 0.6f), 2.4f, 10f);
            B.Luz(V(0, 3.2f, 120.4f), new Color(0.5f, 0.75f, 1f), 2.4f, 9f);
            B.Papeles(V(0, 0, 127), 3f, 16);
            n.CentroDelRefugio = V(0, 1.05f, 127);
            n.TamanoDelRefugio = V(15.4f, 4, 9.4f);

            Suministros(n, new[] { V(-3.8f, 0.6f, 4.4f), V(-18, 0.3f, 24), V(20, 0.3f, 66), V(-20, 0.3f, 90), V(20, 0.3f, 112), V(6, 0.3f, 125) },
                new[] { V(-4.3f, 0.65f, 1.8f), V(22, 0.3f, 24), V(14, 0.3f, 62), V(-20, 0.3f, 112), V(-6, 0.3f, 128) }, V(-23, 0, 74));

            apariciones.AddRange(new[] { V(-27, 0, 34), V(-27, 0, 56), V(27, 0, 14), V(-9, 0, 72), V(25, 0, 62), V(-21, 0, 114), V(21, 0, 114), V(12, 0, 120), V(-12, 0, 120), V(-22, 0, 80) });
            n.Apariciones = B.PuntosEn("Aparicion", apariciones.ToArray());
            n.Errantes = B.PuntosEn("Errante", V(3, 0, 22), V(-6, 0, 28), V(9, 0, 40), V(-14, 0, 44), V(4, 0, 58), V(20, 0, 48), V(-24, 0, 62), V(12, 0, 68));
            n.PuntoCampanero = B.Punto("PuntoCampanero", V(14, 0, 45));
            n.PuntoAnzuelo = B.Punto("PuntoAnzuelo", V(0, 0, 46));
            n.PuntoDelMojon = B.Punto("PuntoDelMojon", V(0, 0, 109));
            n.Emboscadas = B.PuntosEn("Emboscada", V(2, 0, 44), V(8, 0, 66));
            n.Controles = B.PuntosEn("Control", V(-10, 1.05f, 58), V(0, 1.05f, 78), V(0, 1.05f, 112));
            n.Recorrido = new[] { V(0, 0, 2), V(0, 0, 14), V(-18, 0, 21), V(18, 0, 21), V(-14, 0, 56), V(17, 0, 60), V(0, 0, 80), V(0, 0, 128) };

            // viento: granos de sal que cruzan, mangas y horizonte
            var tormenta = new GameObject("Tormenta").AddComponent<TormentaDeSal>();
            var grano = Rotulo("grano", new Color(0.85f, 0.80f, 0.74f), 0f, new Color(0.22f, 0.2f, 0.18f));
            var rumbo = Quaternion.LookRotation(tormenta.Viento.normalized).eulerAngles;
            for (int i = 0; i < 320; i++)
                A.Pieza("Grano", MallaProcedural.Caja(V(0.012f, 0.012f, 0.22f)), grano, V(Azar(-15, 15), Azar(-1, 5), Azar(-15, 15)), rumbo, tormenta.transform);
            foreach (var p in new[] { V(-6, 0, 11), V(16, 0, 44), V(7, 0, 82), V(-12, 0, 82) }) A.Bandera(p, 4.6f, B.Rojo);
            D.Tendido(V(-33, 0, 4), V(-33, 0, 28), V(-33, 0, 52), V(-33, 0, 76));
            for (int i = 0; i < 46; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f;
                A.Roca(V(lado * Azar(40f, 56f), 0.5f, Azar(-5f, 140f)), V(Azar(2f, 5f), Azar(1f, 3.5f), Azar(2f, 5f)), sal);
            }
            Montanas(170f); Montanas(-55f);
        }

        // ------------------------------------------------------------ capitulo 7
        static void Represa(NivelCompuertas n)
        {
            var cielo = new Color(0.14f, 0.19f, 0.29f);
            RenderSettings.fogColor = cielo; RenderSettings.fogStartDistance = 30f; RenderSettings.fogEndDistance = 150f;
            RenderSettings.ambientLight = new Color(0.58f, 0.63f, 0.80f);
            var sol = GameObject.Find("Luna").GetComponent<Light>(); sol.intensity = 1.35f; sol.color = new Color(0.72f, 0.80f, 1f);

            var roca = Rotulo("roca", new Color(0.36f, 0.32f, 0.29f));
            var piso = Rotulo("piso_represa", new Color(0.36f, 0.35f, 0.32f), 0.25f);
            var hormigon = Rotulo("represa", new Color(0.46f, 0.46f, 0.43f), 0.15f);
            var hormigon2 = Rotulo("represa_osc", new Color(0.33f, 0.34f, 0.33f), 0.15f);
            var chapa = Rotulo("chapa", new Color(0.30f, 0.22f, 0.18f), 0.45f);
            var compuerta = Rotulo("compuerta", new Color(0.52f, 0.24f, 0.10f), 0.45f);
            var agua = Rotulo("embalse", new Color(0.10f, 0.26f, 0.33f), 0.95f, new Color(0.02f, 0.08f, 0.11f));
            var espuma = Rotulo("espuma", new Color(0.78f, 0.88f, 0.95f), 0.4f, new Color(0.2f, 0.28f, 0.34f));
            var oxido = Rotulo("oxido", new Color(0.45f, 0.24f, 0.12f), 0.3f);

            B.Solido("Piso", V(0, -0.5f, 44), V(110, 1, 108), piso);
            B.Deco("Camino", V(0, 0.006f, 34), V(7, 0.01f, 52), B.Asfalto);
            B.Deco("Explanada", V(0, 0.008f, 73), V(56, 0.01f, 27), Rotulo("losa", new Color(0.29f, 0.29f, 0.29f), 0.4f));
            n.Sol = GameObject.Find("Luna").GetComponent<Light>();
            Inicio(n, "REPRESA DE OMBU · GUARDIA", "VERA, ACA\nESTAMOS", new Color(0.30f, 0.34f, 0.36f));

            // quebrada de entrada y explanada, con nichos para la horda
            var apariciones = new List<Vector3>();
            A.Farallon(-12, 8, -5, 8, 5f, roca); A.Farallon(5, 8, 12, 8, 5f, roca);
            A.LateralConNichos(-12, 8, 38, roca, apariciones, 12, 25);
            A.LateralConNichos(12, 8, 38, roca, apariciones, 25);
            A.Farallon(-30, 38, -12, 38, 5f, roca); A.Farallon(12, 38, 30, 38, 5f, roca);
            A.LateralConNichos(-30, 38, 86, roca, apariciones, 44, 74);
            A.LateralConNichos(30, 38, 86, roca, apariciones, 58, 74);
            foreach (var lado in new[] { -1f, 1f })
                for (int i = 0; i < 26; i++)
                {
                    float z = i * 4f - 6f, x = z < 36f ? Azar(20f, 34f) : Azar(39f, 50f);
                    A.Roca(V(lado * x, 2f, z), V(Azar(4f, 8f), Azar(4f, 11f), Azar(4f, 8f)), roca);
                }

            // camion volcado, panol y taller: los tres volantes
            var volcado = new GameObject("CamionVolcado").transform;
            volcado.SetParent(B.arena, false); volcado.localPosition = V(9.6f, 0, 18.4f);
            A.Choque("Volcado", V(9.8f, 0.9f, 18.4f), V(1.8f, 1.8f, 4.4f));
            A.Pieza("Cisterna", MallaProcedural.Capsula(1.05f, 4.4f, 14, 3), oxido, V(0.3f, 1f, 0), V(90, 0, 0), volcado);
            for (int i = 0; i < 4; i++) A.Pieza("Rueda", MallaProcedural.Cilindro(0.46f, 0.3f, 12), KitDeEnemigo.Caucho, V(1.2f, i % 2 == 0 ? 0.4f : 1.7f, i < 2 ? -1.6f : 1.6f), V(0, 0, 90), volcado);
            var panol = Rotulo("panol", new Color(0.34f, 0.30f, 0.24f));
            A.Nave(-26, 50, 5f, 7f, 3.2f, panol, chapa);
            A.Nave(26, 48, 5f, 8f, 3.4f, panol, chapa);
            B.Letrero("PAÑOL", V(-23.02f, 2.8f, 50), -90f, 0.3f, Color.white, 3f);
            B.Letrero("TALLER", V(23.02f, 2.9f, 48), 90f, 0.3f, Color.white, 3f);
            var sitios = new[] { V(-22.4f, 1f, 47.5f), V(7.8f, 0.9f, 20.6f), V(22.4f, 1f, 51) };
            var volante = Rotulo("volante_maniobra", new Color(0.95f, 0.7f, 0.1f), 0.6f, new Color(0.5f, 0.33f, 0.02f));
            n.Volantes = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                var v = Ancla("Volante" + i, sitios[i]);
                A.Pieza("Aro", MallaProcedural.Anillo(0.28f, 0.07f, 16), volante, Vector3.zero, V(90, 0, 0), v);
                A.Pieza("RayoH", MallaProcedural.Cilindro(0.025f, 0.56f, 6), volante, Vector3.zero, V(0, 0, 90), v);
                A.Pieza("RayoV", MallaProcedural.Cilindro(0.025f, 0.56f, 6), volante, Vector3.zero, null, v);
                n.Volantes[i] = v;
                B.Solido("Caballete", V(sitios[i].x, 0.3f, sitios[i].z + 0.3f), V(0.7f, 0.6f, 0.3f), B.Madera);
                B.Luz(sitios[i] + V(0, 1.6f, -0.8f), new Color(1f, 0.8f, 0.45f), 2f, 7f);
            }

            // reja que separa las estaciones
            Muro(-30, 58, -4, 58, 3.4f, new Color(0.30f, 0.32f, 0.33f)); Muro(4, 58, 30, 58, 3.4f, new Color(0.30f, 0.32f, 0.33f));
            n.RejaDelMando = B.Puerta("RejaDelMando", V(0, 0, 58), 8f, Rotulo("reja", new Color(0.35f, 0.30f, 0.12f), 0.5f));
            B.Letrero("SALA DE MANIOBRAS — SOLO PERSONAL", V(0, 3.9f, 57.6f), 0f, 0.28f, new Color(1f, 0.85f, 0.3f), 11f);
            foreach (var x in new[] { -5f, 5f }) A.Torre(V(x, 0, 58), 0.9f, 4.6f, 8, hormigon, chapa);

            // puesto de bomba (torre octogonal) con su manometro
            A.Torre(V(-22, 0, 72), 2.8f, 8f, 8, hormigon, chapa);
            var bomba = Ancla("BombaDeMano", V(-22, 1.1f, 68));
            n.BombaDeMano = bomba;
            B.Deco("Pedestal", V(-22, 0.45f, 68.5f), V(0.7f, 0.9f, 0.5f), B.Metal);
            D.Vara(V(-22, 0.9f, 68.4f), V(-22, 1.35f, 67.7f), 0.045f, B.Rojo);
            A.Pieza("Mango", MallaProcedural.Capsula(0.06f, 0.6f, 8, 2), KitDeEnemigo.Caucho, V(-22, 1.35f, 67.7f), V(0, 0, 90));
            A.Caneria(0.2f, oxido, V(-22, 0.4f, 68.8f), V(-22, 0.4f, 69.2f), V(-24.8f, 0.4f, 69.2f), V(-24.8f, 3f, 71));
            A.Pieza("Esfera", MallaProcedural.Cilindro(0.62f, 0.1f, 22), B.Blanco, V(-22, 2.7f, 69.1f), V(90, 0, 0));
            A.Pieza("Aro", MallaProcedural.Anillo(0.64f, 0.09f, 22), B.Metal, V(-22, 2.7f, 69.04f), V(90, 0, 0));
            A.Pieza("ZonaVerde", A.Arco(0.8f, 0.4f, 0.1f, 0.02f, 8), Rotulo("verde", new Color(0.2f, 0.8f, 0.3f), 0.3f, new Color(0.1f, 0.6f, 0.2f)), V(-21.86f, 2.72f, 69.03f), V(0, 0, -48));
            var aguja = new GameObject("Aguja").transform;
            aguja.SetParent(B.arena, false); aguja.localPosition = V(-22, 2.7f, 68.98f); aguja.localRotation = Quaternion.Euler(0, 0, 120);
            A.Pieza("Punta", MallaProcedural.Caja(V(0.05f, 0.55f, 0.03f)), B.Rojo, V(0, 0.25f, 0), null, aguja);
            n.Aguja = aguja;
            B.Letrero("BOMBA DE PRESION", V(-22, 3.7f, 69.05f), 0f, 0.2f, Color.white, 3.5f);
            B.Luz(V(-22, 3.4f, 67), new Color(1f, 0.75f, 0.4f), 2.4f, 9f);

            // traba manual bajo un pabellon abovedado
            for (int i = 0; i < 4; i++) D.Vara(V(19 + (i % 2) * 6f, 0, 67 + (i / 2) * 4f), V(19 + (i % 2) * 6f, 3.4f, 67 + (i / 2) * 4f), 0.14f, B.Metal);
            A.Pieza("Pabellon", A.Arco(6.6f, 1.4f, 0.14f, 4.8f, 12), chapa, V(22, 3.4f, 69));
            var rueda = Ancla("RuedaDeTraba", V(22, 1.1f, 68));
            n.RuedaDeTraba = rueda;
            var rojo = Rotulo("volante_rojo", new Color(0.7f, 0.12f, 0.08f), 0.5f);
            A.Pieza("Aro", MallaProcedural.Anillo(0.55f, 0.1f, 18), rojo, V(22, 1.15f, 68.35f), V(90, 0, 0));
            A.Pieza("RayoH", MallaProcedural.Cilindro(0.04f, 1.1f, 6), rojo, V(22, 1.15f, 68.35f), V(0, 0, 90));
            A.Pieza("RayoV", MallaProcedural.Cilindro(0.04f, 1.1f, 6), rojo, V(22, 1.15f, 68.35f));
            B.Solido("Cremallera", V(22, 0.7f, 68.9f), V(1.4f, 1.4f, 0.7f), B.Metal);
            n.BarrasDeTraba = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                var barra = new GameObject("BarraDeTraba" + i).transform;
                barra.SetParent(B.arena, false); barra.localPosition = V(22, 2.2f + i * 0.35f, 68.9f);
                A.Pieza("Barra", MallaProcedural.Capsula(0.1f, 2.6f, 8, 2), B.Amarillo, Vector3.zero, V(0, 0, 90), barra);
                n.BarrasDeTraba[i] = barra;
            }
            B.Letrero("TRABA MANUAL", V(22, 3.1f, 68.8f), 0f, 0.2f, Color.white, 3.5f);
            B.Luz(V(22, 3f, 67), new Color(1f, 0.75f, 0.4f), 2.4f, 9f);

            // mando
            var mando = Ancla("PalancaDeMando", V(0, 1.2f, 81.6f));
            n.PalancaDeMando = mando;
            B.Solido("Pupitre", V(0, 0.55f, 82.3f), V(3.6f, 1.1f, 0.9f), B.Metal);
            B.Deco("Palanca", V(0, 1.35f, 81.75f), V(0.1f, 0.55f, 0.1f), rojo, V(-25, 0, 0));
            for (int i = 0; i < 8; i++) if (i != 3 && i != 4) B.Deco("Indicador", V(-1.45f + i * 0.42f, 1.15f, 81.86f), V(0.16f, 0.16f, 0.05f), B.VentanaEncendida);
            B.Letrero("MANDO DE COMPUERTAS", V(0, 2.2f, 82.6f), 0f, 0.24f, Color.white, 5f);
            B.Luz(V(0, 3.4f, 80), new Color(0.8f, 0.9f, 1f), 2.6f, 11f);
            n.ZonaDelMando = Ancla("ZonaDelMando", V(0, 0.05f, 76));
            A.Pieza("Zona", MallaProcedural.Anillo(10f, 0.25f, 40), B.Amarillo, V(0, -0.09f, 76));

            // la represa: cuerpo en talud, contrafuertes, coronamiento, arcos, torres y compuertas
            var talud = A.Extruido(96f, new Vector2(86f - 88f, 0f), new Vector2(4f, 0f), new Vector2(4f, 16f), new Vector2(0f, 16f));
            A.Pieza("Cuerpo", talud, hormigon, V(0, 0, 88), V(0, -90, 0), null, V(1, 1, 1));
            A.Choque("ParedDeRepresa", V(0, 3, 87), V(96, 6, 2));
            B.Deco("Coronamiento", V(0, 16.25f, 90), V(96, 0.5f, 5f), hormigon2);
            for (float x = -44f; x <= 44f; x += 4f)
            {
                D.Vara(V(x, 16.5f, 87.7f), V(x, 17.5f, 87.7f), 0.06f, B.Metal);
                A.Pieza("Arquillo", A.Arco(3.4f, 1.3f, 0.3f, 0.5f, 8), hormigon2, V(x + 2f, 13.9f, 87.7f));
            }
            D.Vara(V(-44, 17.5f, 87.7f), V(44, 17.5f, 87.7f), 0.05f, B.Metal);
            foreach (var x in new[] { -24f, -12f, 0f, 12f, 24f })
            {
                A.Pieza("Contrafuerte", A.Extruido(1.8f, new Vector2(-3.4f, 0f), new Vector2(0.6f, 0f), new Vector2(0.6f, 14f), new Vector2(-0.6f, 14f)), hormigon2, V(x, 0, 86.8f), V(0, -90, 0));
                A.Choque("PieDeContrafuerte", V(x, 2f, 85.4f), V(1.8f, 4f, 3.6f));
                B.Luz(V(x, 7.5f, 83.6f), new Color(1f, 0.8f, 0.5f), 2.4f, 13f);
                A.Pieza("Reflector", MallaProcedural.Capsula(0.22f, 0.45f, 8, 2), B.VentanaEncendida, V(x, 7.6f, 85.1f), V(90, 0, 0));
            }
            foreach (var x in new[] { -37f, 37f }) A.Torre(V(x, 0, 88), 4f, 21f, 12, hormigon, chapa, false, false);
            n.Compuertas = new Transform[4]; n.Cascadas = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                float x = -18f + i * 12f;
                B.Deco("Boca", V(x, 2.75f, 86.15f), V(7.4f, 5.5f, 0.3f), B.Oscuro);
                A.Pieza("Dovelas", A.Arco(7.6f, 2.2f, 0.7f, 1f, 12), hormigon2, V(x, 5.5f, 85.8f));
                var hoja = new GameObject("Compuerta" + i).transform;
                hoja.SetParent(B.arena, false); hoja.localPosition = V(x, 0, 85.7f);
                A.Pieza("Chapa", MallaProcedural.Caja(V(7.2f, 5.4f, 0.3f), 0.05f), compuerta, V(0, 2.75f, 0), null, hoja);
                for (int k = 0; k < 4; k++) A.Pieza("Nervio", MallaProcedural.Capsula(0.12f, 7.2f, 8, 2), B.Metal, V(0, 0.7f + k * 1.35f, -0.2f), V(0, 0, 90), hoja);
                n.Compuertas[i] = hoja;
                var cascada = new GameObject("Cascada" + i).transform;
                cascada.SetParent(B.arena, false); cascada.localPosition = V(x, 0, 85.9f);
                for (int k = 0; k < 7; k++)
                    A.Pieza("Lamina", A.Extruido(0.85f, new Vector2(-2.6f - (k % 3) * 0.35f, 0f), new Vector2(0f, 0f), new Vector2(0f, 5.4f), new Vector2(-0.5f, 5.4f)), k % 2 == 0 ? agua : espuma, V(-2.9f + k * 0.97f, 0, 0), V(0, -90, 0), cascada);
                for (int k = 0; k < 16; k++) A.Pieza("Espuma", MallaProcedural.Capsula(0.24f, 0.55f, 6, 2), espuma, V(Azar(-3.2f, 3.2f), Azar(0f, 4f), -1.5f), null, cascada);
                cascada.gameObject.SetActive(false);
                n.Cascadas[i] = cascada;
            }
            B.Letrero("REPRESA DE OMBU", V(0, 12f, 85.4f), 0f, 1f, new Color(0.85f, 0.9f, 1f), 30f);
            B.Deco("Embalse", V(0, 14f, 130), V(110, 0.2f, 76), agua);

            var crecida = new GameObject("Crecida").transform;
            crecida.SetParent(B.arena, false); crecida.localPosition = V(0, -0.4f, 0);
            A.Pieza("Agua", MallaProcedural.Caja(V(62f, 0.04f, 116f)), agua, V(0, 0, 30), null, crecida);
            for (int i = 0; i < 70; i++) A.Pieza("Cresta", MallaProcedural.Capsula(0.05f, 1.1f, 6, 1), espuma, V(Azar(-11f, 11f), 0.02f, Azar(-14f, 70f)), V(0, 0, 90), crecida);
            n.Crecida = crecida;

            Camion(n);

            // explanada: casa de maquinas, mastil de Vera, transformadores, faroles
            A.Nave(-39, 68, 9f, 18f, 5.5f, hormigon2, chapa);
            A.Nave(39, 66, 9f, 18f, 5.5f, hormigon2, chapa);
            A.Mastil(V(-12, 0, 54), 16f, 2.2f, B.Rojo);
            A.Pieza("Baliza", MallaProcedural.Capsula(0.25f, 0.6f, 8, 3), Rotulo("faro", new Color(0.3f, 1f, 0.5f), 0.9f, new Color(0.6f, 3f, 1.2f)), V(-12, 16.3f, 54));
            B.Luz(V(-12, 4f, 52.6f), new Color(0.4f, 1f, 0.6f), 2f, 9f);
            foreach (var p in new[] { V(12, 0, 52), V(16, 0, 52) })
            {
                B.Solido("Transformador", p + V(0, 0.9f, 0), V(1.8f, 1.8f, 1.4f), Rotulo("transformador", new Color(0.30f, 0.37f, 0.33f), 0.4f));
                for (int i = 0; i < 3; i++) A.Pieza("Aislador", MallaProcedural.Revolucion(8, new Vector2(0.14f, 0f), new Vector2(0.06f, 0.12f), new Vector2(0.14f, 0.24f), new Vector2(0.06f, 0.36f), new Vector2(0.12f, 0.48f), new Vector2(0f, 0.56f)), B.Blanco, p + V(-0.55f + i * 0.55f, 1.8f, 0));
            }
            foreach (var p in new[] { V(-7, 0, 44), V(7, 0, 62), V(-13, 0, 62), V(13, 0, 80) }) B.Farol(p, p.x > 0 ? -1f : 1f, p.z > 60);
            B.Farol(V(-6.4f, 0, 24), 1f, true); B.Farol(V(6.4f, 0, 40), -1f);
            D.Sacos(V(-8, 0, 71), 30f, 5); D.Sacos(V(8, 0, 71), -30f, 5); D.Sacos(V(-5, 0, 44), 0f, 4); D.Sacos(V(14, 0, 62), 90f, 4);
            for (int i = 0; i < 5; i++) B.Barril(V(-28.4f, 0, 62 + i * 0.9f), i % 2 == 0 ? B.Amarillo : B.Metal);
            B.Cajon(V(-9, 0, 30), 1.1f, 9f); B.Cajon(V(-9.6f, 0, 31.3f), 0.8f, 33f); B.Cajon(V(26, 0, 80), 1.2f, 15f);
            B.Auto(V(-7, 0, 16), 160f, new Color(0.16f, 0.27f, 0.4f));
            B.Auto(V(-19, 0, 44), 75f, new Color(0.45f, 0.14f, 0.1f));
            foreach (var p in new[] { V(-10, 0, 20), V(10, 0, 32), V(-27, 0, 54), V(27, 0, 80), V(5, 0, 66) }) B.Costra(p, Azar(0.6f, 1.2f), 11);
            foreach (var p in new[] { V(-10.5f, 0, 16), V(10.5f, 0, 36), V(-28, 0, 70), V(28, 0, 44) }) D.ArbolSeco(p, Azar(4f, 6f));
            foreach (var p in new[] { V(-4, 0, 58), V(4, 0, 58) }) A.Bandera(p + V(0, 3.4f, 0), 2.4f, B.Amarillo);

            Suministros(n, new[] { V(-3.8f, 0.6f, 4.4f), V(-24, 0.3f, 54), V(24, 0.3f, 54), V(-7, 0.3f, 76), V(7, 0.3f, 76), V(1.6f, 1.2f, 34.6f) },
                new[] { V(-4.3f, 0.65f, 1.8f), V(-20, 0.3f, 52), V(-5, 0.3f, 81), V(5, 0.3f, 81), V(20, 0.3f, 55) }, V(-25, 0, 61));

            apariciones.AddRange(new[] { V(-27, 0, 84), V(27, 0, 84), V(-18, 0, 84), V(18, 0, 84), V(-28.4f, 0, 40), V(28, 0, 40), V(-10, 0, 36), V(10, 0, 10) });
            n.Apariciones = B.PuntosEn("Aparicion", apariciones.ToArray());
            n.Errantes = B.PuntosEn("Errante", V(3, 0, 20), V(-7, 0, 27), V(6, 0, 44), V(-15, 0, 48), V(17, 0, 43), V(-24, 0, 46), V(2, 0, 68));
            n.PuntoCampanero = B.Punto("PuntoCampanero", V(14, 0, 45));
            n.PuntoAnzuelo = B.Punto("PuntoAnzuelo", V(0, 0, 46));
            n.Emboscadas = B.PuntosEn("Emboscada", V(0, 0, 44), V(0, 0, 66), V(-20, 0, 80), V(20, 0, 80));
            n.Controles = B.PuntosEn("Control", V(0, 1.05f, 54), V(0, 1.05f, 76), V(0, 1.05f, 62));
            n.Recorrido = new[] { V(0, 0, 2), V(0, 0, 20), V(7, 0, 34), V(0, 0, 42), V(-22, 0, 48), V(22, 0, 52), V(0, 0, 58), V(-20, 0, 66), V(20, 0, 66), V(0, 0, 80) };
            Montanas(-55f);
        }

        // El camion de Tano (refugio final): la caja esta a 0,9 m y se sube por una rampa. Lo que choca queda quieto; lo que se ve puede arrancar.
        static void Camion(NivelCompuertas n)
        {
            var camion = new GameObject("CamionDeTano").transform;
            camion.SetParent(B.arena, false);
            n.Camion = camion;
            var pintura = Rotulo("camion_tano", new Color(0.62f, 0.40f, 0.08f), 0.55f);
            var lona = Rotulo("lona_tano", new Color(0.28f, 0.33f, 0.24f));
            A.Pieza("Caja", MallaProcedural.Caja(V(4.5f, 0.24f, 6.1f), 0.06f), B.Madera, V(0, 0.8f, 33), null, camion);
            foreach (var x in new[] { -2.3f, 2.3f })
            {
                A.Pieza("Baranda", MallaProcedural.Caja(V(0.16f, 0.6f, 6.1f), 0.04f), pintura, V(x, 1.22f, 33), null, camion);
                for (int i = 0; i < 4; i++) A.Pieza("Parante", MallaProcedural.Cilindro(0.04f, 1.5f, 6), B.Metal, V(x, 2.2f, 30.2f + i * 1.9f), null, camion);
                A.Choque("BarandaDeCaja", V(x, 1.5f, 33), V(0.2f, 1.2f, 6f));
            }
            for (int i = 0; i < 4; i++) A.Pieza("Arco", A.Arco(4.6f, 0.8f, 0.08f, 0.1f, 10), B.Metal, V(0, 2.9f, 30.2f + i * 1.9f), null, camion);
            A.Pieza("Toldo", A.Arco(4.7f, 0.86f, 0.05f, 3.4f, 12), lona, V(0, 2.95f, 31.8f), null, camion);
            // cabina redondeada, capot, parabrisas y ruedas
            A.Pieza("Cabina", A.Extruido(4.2f, new Vector2(-1.6f, 0f), new Vector2(1.4f, 0f), new Vector2(1.4f, 1.9f), new Vector2(0.9f, 2.35f), new Vector2(-0.5f, 2.35f), new Vector2(-1f, 1.3f), new Vector2(-1.6f, 1.15f)),
                pintura, V(0, 0.55f, 28.35f), V(0, -90, 0), camion);
            A.Pieza("Parabrisas", MallaProcedural.Caja(V(3.6f, 0.95f, 0.05f)), B.Oscuro, V(0, 2.4f, 27.5f), V(25, 0, 0), camion);
            foreach (var x in new[] { -1.4f, 1.4f }) A.Pieza("Faro", MallaProcedural.Capsula(0.18f, 0.4f, 8, 2), B.VentanaEncendida, V(x, 1.2f, 26.75f), V(90, 0, 0), camion);
            A.Pieza("Paragolpes", MallaProcedural.Capsula(0.16f, 4.4f, 8, 2), B.Oscuro, V(0, 0.7f, 26.7f), V(0, 0, 90), camion);
            foreach (var z in new[] { 28.4f, 31.6f, 34.8f })
                foreach (var x in new[] { -2.15f, 2.15f })
                {
                    A.Pieza("Rueda", MallaProcedural.Cilindro(0.55f, 0.45f, 14), KitDeEnemigo.Caucho, V(x, 0.55f, z), V(0, 0, 90), camion);
                    A.Pieza("Llanta", MallaProcedural.Cilindro(0.24f, 0.49f, 8), B.Metal, V(x, 0.55f, z), V(0, 0, 90), camion);
                }
            var letrero = new GameObject("Pintada");
            letrero.transform.SetParent(camion, false);
            letrero.transform.SetPositionAndRotation(V(2.4f, 1.25f, 33), Quaternion.Euler(0f, -90f, 0f));
            var t = letrero.AddComponent<TextMeshPro>();
            t.text = "TRANSPORTES TANO"; t.fontSize = 2.6f; t.alignment = TextAlignmentOptions.Center; t.fontStyle = FontStyles.Bold; t.color = Color.black;
            t.rectTransform.sizeDelta = new Vector2(6f, 1f);

            A.Choque("CajaDeCamion", V(0, 0.45f, 33), V(4.4f, 0.9f, 6f));
            A.Choque("CabinaDeCamion", V(0, 1.6f, 28.3f), V(4.4f, 3.2f, 3.4f));
            float largo = Mathf.Sqrt(3f * 3f + 0.9f * 0.9f), angulo = Mathf.Atan2(0.9f, 3f) * Mathf.Rad2Deg;
            var rampa = B.Solido("Rampa", V(0, 0.45f - 0.12f, 37.5f), V(4f, 0.24f, largo), B.Metal);
            rampa.transform.localRotation = Quaternion.Euler(angulo, 0f, 0f);
            n.Rampa = rampa.transform;
            B.Deco("Zona", V(0, 0.02f, 40f), V(4.4f, 0.01f, 0.25f), B.Amarillo);

            var porton = new GameObject("LonaTrasera").AddComponent<PuertaZombi>();
            porton.transform.SetParent(B.arena, false); porton.transform.localPosition = V(0, 0.92f, 36f);
            var panel = B.Solido("Panel", V(0, 1f, 0), V(4.4f, 2f, 0.12f), lona, porton.transform);
            porton.Panel = panel.transform; porton.Alto = 2f;
            n.PuertaRefugio = porton;
            n.BotonDeCierre = Ancla("BotonDeCierre", V(1.6f, 2.1f, 30.5f));
            B.Deco("Llave", V(1.6f, 2.1f, 30.1f), V(0.24f, 0.24f, 0.08f), B.Rojo);
            B.Letrero("ARRANCAR", V(1.6f, 2.45f, 30.12f), 180f, 0.14f, Color.white, 1.6f);
            B.Luz(V(0, 2.7f, 33), new Color(1f, 0.8f, 0.5f), 2f, 7f);
            n.CentroDelRefugio = V(0, 1.95f, 33);
            n.TamanoDelRefugio = V(4.4f, 4, 5.8f);
        }
    }
}
