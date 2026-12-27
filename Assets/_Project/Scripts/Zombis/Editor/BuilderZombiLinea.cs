using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Enemigos;
using SP.Zombis;
using B = SP.EditorTools.BuilderZombiNivel1;
using C = SP.EditorTools.BuilderZombiCampana;
using D = SP.EditorTools.DecoradoZombi;
using F = SP.EditorTools.DecoradoDeLaLinea;

namespace SP.EditorTools
{
    // Genera los capitulos 4 ("Via muerta") y 5 ("Galeria 9"). Las colisiones son cajas; lo que se ve son siluetas (vagones, roca, arcos).
    public static class BuilderZombiLinea
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float Azar(float a, float b) => a + (float)B.azar.NextDouble() * (b - a);

        [MenuItem("Strategic Point/Zombis/Construir capitulos 4 y 5")]
        public static void Construir()
        {
            for (int n = 4; n <= 5; n++)
            {
                var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Armar(n);
                Directory.CreateDirectory(Path.GetDirectoryName(C.Ruta(n)));
                EditorSceneManager.SaveScene(escena, C.Ruta(n));
                var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
                if (!lista.Exists(e => e.path == C.Ruta(n)))
                {
                    lista.Add(new EditorBuildSettingsScene(C.Ruta(n), true));
                    EditorBuildSettings.scenes = lista.ToArray();
                }
            }
            AssetDatabase.SaveAssets();
        }

        public static void JugarSolo4() => Jugar(4);
        public static void JugarSolo5() => Jugar(5);
        static void Jugar(int n) { EditorSceneManager.OpenScene(C.Ruta(n)); EditorApplication.isPlaying = true; }

        public static JuegoZombi Armar(int capitulo)
        {
            B.azar = new System.Random(4321 + capitulo);
            B.lucesDeEnergia.Clear(); B.cartelesDeEnergia.Clear();
            VestuarioZombi.Reiniciar();
            B.Ambiente();
            var raiz = new GameObject("NivelZombi");
            var nivel = capitulo == 4 ? (NivelDeLaLinea)raiz.AddComponent<NivelViaMuerta>() : raiz.AddComponent<NivelGaleria>();
            var juego = raiz.AddComponent<JuegoZombi>();
            juego.Nivel = nivel;
            B.arena = new GameObject("Arena").transform;
            nivel.Arena = B.arena;
            if (nivel is NivelViaMuerta v) Via(v); else Galeria((NivelGaleria)nivel);
            VestuarioZombi.Guardar(B.arena, capitulo == 4 ? "via" : "mina");

            var camara = new GameObject("Camara") { tag = "MainCamera" };
            var cam = camara.AddComponent<Camera>();
            cam.fieldOfView = 75f; cam.nearClipPlane = 0.08f; cam.farClipPlane = 250f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor;
            camara.AddComponent<AudioListener>();
            camara.transform.position = V(0, 1.7f, 2);
            juego.Camara = cam;
            return juego;
        }

        // ------------------------------------------------------------ capitulo 4
        static void Via(NivelViaMuerta n)
        {
            RenderSettings.ambientLight = new Color(0.50f, 0.50f, 0.62f);
            RenderSettings.fogColor = new Color(0.15f, 0.13f, 0.20f);
            RenderSettings.fogStartDistance = 26f;
            var chapa = new Color(0.36f, 0.24f, 0.18f);
            B.Solido("Piso", V(0, -0.5f, 56), V(72, 1, 130), B.Mat("balasto", new Color(0.25f, 0.23f, 0.22f)));
            foreach (var x in new[] { -9f, 0f, 9f }) F.Via(x, 9f, 130f);

            C.Inicio(n, "CASILLA DE SEÑALES", "EL ÚLTIMO TREN\nNO PARÓ", chapa);
            F.DosAguas(V(0, 3.3f, 4f), 10.6f, 8.6f, 1.5f);

            // cierre del playon: alambrado de chapa y vagones con huecos por donde llega la horda
            F.Cerco(-28, 8, -5, 8, 3f); F.Cerco(5, 8, 28, 8, 3f);
            F.Cerco(-28, 8, -28, 104, 3f); F.Cerco(28, 8, 28, 104, 3f); F.Cerco(-28, 104, 28, 104, 3f);
            var tonos = new[] { new Color(0.45f, 0.17f, 0.12f), new Color(0.18f, 0.3f, 0.35f), new Color(0.42f, 0.34f, 0.16f), new Color(0.27f, 0.3f, 0.28f) };
            int t = 0;
            foreach (var z in new[] { 17f, 30f, 62f, 76f, 92f }) F.Vagon(V(23f, 0, z), 0f, t % 3, tonos[t++ % 4]);
            foreach (var z in new[] { 17f, 30f, 63f, 78f, 93f }) F.Vagon(V(-23.6f, 0, z), 0f, (t + 1) % 3, tonos[t++ % 4]);
            // formaciones abandonadas sobre las vias laterales (cobertura y recodos)
            F.Vagon(V(-9, 0, 24), 0f, 1, tonos[1]);
            F.Vagon(V(9, 0, 45), 0f, 2, tonos[2]);
            F.Vagon(V(-9, 0, 72), 0f, 0, tonos[0]);
            F.Vagon(V(9, 0, 87), 0f, 1, tonos[3]);

            // el tren: locomotora y furgon de cola (se mueven en el cierre)
            var tren = new GameObject("Tren").transform;
            tren.SetParent(B.arena, false);
            n.Tren = tren;
            var arena = B.arena;
            B.arena = tren;
            n.FaroDeLaLocomotora = F.Locomotora(V(0, 0, 66));
            Furgon(n);
            B.arena = arena;
            n.FaroDeLaLocomotora.enabled = false;

            // taller con la bateria
            F.Galpon(V(16.5f, 0, 29), 8f, 9f, chapa);
            B.Letrero("TALLER DE TRACCIÓN", V(12.4f, 3.1f, 29), 90f, 0.28f, new Color(1f, 0.8f, 0.3f), 6f);
            B.Solido("Banco", V(19.6f, 0.45f, 29), V(1f, 0.9f, 4.5f), B.Metal);
            for (int i = 0; i < 6; i++) B.Deco("Herramienta", V(20.2f, 1.7f, 26.8f + i * 0.8f), V(0.06f, 0.55f - i * 0.05f, 0.08f), B.Oscuro, V(i * 11, 0, 0));
            B.Luz(V(16, 3f, 29), new Color(1f, 0.75f, 0.4f), 2.6f, 10f);
            var bateria = new GameObject("Bateria").transform;
            bateria.SetParent(B.arena, false); bateria.localPosition = V(15.5f, 0.55f, 29f);
            KitDeEnemigo.Pieza(bateria, "Caja", MallaProcedural.Caja(V(0.55f, 0.55f, 1.15f), 0.12f), B.Mat("bateria", new Color(0.9f, 0.55f, 0.08f), 0.4f, new Color(0.25f, 0.14f, 0.01f)), Vector3.zero);
            for (int i = -1; i <= 1; i += 2)
            {
                KitDeEnemigo.Pieza(bateria, "Borne", MallaProcedural.Cilindro(0.07f, 0.16f, 8), B.Rojo, V(0, 0.33f, i * 0.3f));
                KitDeEnemigo.Pieza(bateria, "Asa", MallaProcedural.Anillo(0.16f, 0.04f, 12), B.Oscuro, V(0, 0.1f, i * 0.66f));
            }
            n.Bateria = bateria;
            n.BocaDeLaLocomotora = C.Ancla("BocaDeLaLocomotora", V(3.2f, 0, 60f));
            F.Marca(V(3.2f, 0.02f, 60f), 1.6f);

            // cabina de maniobras (oeste): tres palancas y la de autorizar, mirando al este
            var madera = B.Mat("cabina", new Color(0.3f, 0.38f, 0.33f));
            B.Solido("FondoDeCabina", V(-21f, 1.8f, 47.5f), V(0.4f, 3.6f, 10.4f), madera);
            B.Solido("LadoDeCabina", V(-19f, 1.8f, 42.4f), V(4f, 3.6f, 0.3f), madera);
            B.Solido("LadoDeCabina", V(-19f, 1.8f, 52.6f), V(4f, 3.6f, 0.3f), madera);
            B.Deco("PisoDeCabina", V(-19f, 0.02f, 47.5f), V(4f, 0.04f, 10f), B.Madera);
            F.DosAguas(V(-19f, 3.6f, 47.5f), 5f, 10.8f, 1.3f);
            foreach (var z in new[] { 42.4f, 47.5f, 52.6f }) B.Cono("Columna", V(-17f, 1.8f, z), 0.1f, 0.1f, 3.6f, 8, B.Metal);
            n.Palancas = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                var p = V(-19.3f, 1.1f, 44.2f + i * 2.2f);
                n.Palancas[i] = C.Ancla("PalancaDeCambio" + i, p, -90f);
                B.Cono("Base", V(p.x - 0.1f, 0.25f, p.z), 0.34f, 0.22f, 0.5f, 10, B.Oscuro);
                F.Vara(V(p.x - 0.1f, 0.3f, p.z), V(p.x - 0.35f, 1.5f, p.z), 0.05f, B.Metal);
                B.Cono("Pomo", V(p.x - 0.37f, 1.56f, p.z), 0.11f, 0.07f, 0.18f, 10, B.Rojo);
                B.Letrero("C" + (i + 1), V(-20.76f, 1.75f, p.z), -90f, 0.3f, Color.white, 1f);
            }
            n.Autorizar = C.Ancla("PalancaDeAutorizar", V(-19.3f, 1.2f, 50.9f), -90f);
            B.Deco("CajaDeAutorizar", V(-20.5f, 1.2f, 50.9f), V(0.3f, 0.8f, 0.6f), B.Amarillo);
            F.Vara(V(-20.3f, 1.2f, 50.9f), V(-19.5f, 1.6f, 50.9f), 0.05f, B.Rojo);
            B.Letrero("AUTORIZAR", V(-20.76f, 2.1f, 50.9f), -90f, 0.18f, new Color(1f, 0.85f, 0.3f), 2f);
            n.Cabina = C.Texto("PUESTO", V(-20.76f, 2.75f, 46.4f), -90f, 0.14f, Color.white, 5f);
            B.Luz(V(-18.5f, 3f, 46f), new Color(1f, 0.8f, 0.5f), 2.4f, 9f);
            B.Letrero("CABINA DE MANIOBRAS", V(-16.9f, 3.35f, 47.5f), -90f, 0.3f, new Color(1f, 0.85f, 0.4f), 7f);

            // postes de cambio
            var postes = new[] { V(-4.8f, 0, 34), V(4.8f, 0, 76), V(-4.8f, 0, 86) };
            n.Postes = new Transform[3]; n.Faroles = new Renderer[3]; n.Tableros = new TMP_Text[3]; n.Agujas = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                var p = postes[i];
                n.Postes[i] = C.Ancla("PosteDeCambio" + i, p);
                B.Cono("Mastil", p + V(0, 1.3f, 0), 0.12f, 0.08f, 2.6f, 8, B.Metal);
                n.Faroles[i] = KitDeEnemigo.Pieza(B.arena, "Farol", MallaProcedural.Capsula(0.22f, 0.55f, 10, 3), B.Mat("senal", new Color(0.9f, 0.7f, 0.2f), 0.7f, new Color(1.4f, 1f, 0.3f)), p + V(0, 2.8f, 0));
                B.Cono("Visera", p + V(0, 3.14f, 0), 0.34f, 0.05f, 0.18f, 10, B.Oscuro);
                B.Deco("Tabla", p + V(0, 1.75f, 0), V(1.3f, 0.6f, 0.08f), B.Blanco);
                n.Tableros[i] = C.Texto("CAMBIO", p + V(0, 1.75f, -0.07f), 0f, 0.14f, Color.black, 1.25f);
                B.Luz(p + V(0, 2.8f, -0.6f), new Color(1f, 0.75f, 0.4f), 1.4f, 5f);
                var aguja = new GameObject("Aguja" + i).transform;
                aguja.SetParent(B.arena, false); aguja.localPosition = V(p.x < 0 ? -9f : 9f, 0, p.z);
                for (int l = -1; l <= 1; l += 2) KitDeEnemigo.Pieza(aguja, "Lengua", MallaProcedural.Caja(V(0.14f, 0.1f, 4.6f), 0.03f), B.Amarillo, V(l * 0.55f, 0.24f, 0));
                n.Agujas[i] = aguja;
            }

            n.ZonaDeLaLocomotora = C.Ancla("ZonaDeLaLocomotora", V(0, 0.05f, 54.5f));
            F.Marca(V(0, 0.022f, 54.5f), 6f);

            // grua portico, tanque de agua, faroles, montones de sal
            foreach (var x in new[] { -13f, 13f })
            {
                F.Vara(V(x - 1f, 0, 39), V(x, 7.5f, 39), 0.18f, B.Amarillo);
                F.Vara(V(x + 1f, 0, 39), V(x, 7.5f, 39), 0.18f, B.Amarillo);
                B.Solido("PieDeGrua", V(x, 0.4f, 39), V(2.6f, 0.8f, 0.8f), B.Oscuro);
            }
            F.Vara(V(-14, 7.6f, 39), V(14, 7.6f, 39), 0.22f, B.Amarillo);
            F.Vara(V(-14, 8.4f, 39), V(14, 8.4f, 39), 0.1f, B.Amarillo);
            for (float x = -14; x < 14; x += 2f) F.Vara(V(x, 7.6f, 39), V(x + 1f, 8.4f, 39), 0.05f, B.Amarillo);
            F.Vara(V(4, 7.6f, 39), V(4, 4.6f, 39), 0.03f, B.Oscuro);
            B.Cono("Gancho", V(4, 4.4f, 39), 0.3f, 0.1f, 0.5f, 8, B.Metal);
            D.Tanque(V(16, 0, 55), 1.6f);
            B.Farol(V(-13, 0, 14), 1f); B.Farol(V(12.5f, 0, 17), -1f, true); B.Farol(V(-14, 0, 33), 1f); B.Farol(V(13, 0, 56), -1f); B.Farol(V(-12, 0, 63), 1f, true);
            B.Farol(V(-13, 0, 82), 1f); B.Farol(V(13, 0, 70), -1f); B.Farol(V(8, 0, 97), -1f);
            foreach (var p in new[] { V(-17, 0, 13), V(19, 0, 44), V(-17, 0, 68), V(18, 0, 82), V(-12, 0, 98), V(17, 0, 100) }) F.MontonDeSal(p, Azar(1.6f, 2.6f));
            foreach (var p in new[] { V(-13, 0, 38), V(6, 0, 20), V(-5, 0, 64), V(13, 0, 66), V(4, 0, 82) }) B.Costra(p, Azar(0.6f, 1.1f), 12);
            for (int i = 0; i < 6; i++) B.Barril(V(14.5f + (i % 3) * 0.8f, 0, 36 + (i / 3) * 0.8f), i % 2 == 0 ? B.Rojo : B.Metal);
            B.Cajon(V(-14, 0, 58), 1.1f, 12f); B.Cajon(V(-13, 0, 58.6f), 0.8f, 40f); B.Cajon(V(12, 0, 21), 1f, 25f);
            B.Letrero("SALINERA MERIDIANA\nCARGA NOCTURNA PROHIBIDA DECLARAR", V(-5.2f, 2.6f, 8.3f), 180f, 0.3f, new Color(0.9f, 0.85f, 0.7f), 8f);
            B.Papeles(V(0, 0, 14), 5f, 25); B.Papeles(V(-17, 0, 47), 3f, 20);

            C.Suministros(n, new[] { V(-3.8f, 0.6f, 4.4f), V(14, 0.3f, 25.6f), V(-15, 0.3f, 51), V(6, 0.3f, 54), V(-2.6f, 0.3f, 94.5f) },
                new[] { V(-4.3f, 0.65f, 1.8f), V(19.6f, 1.05f, 31), V(-18, 0.3f, 43.4f), V(2.6f, 0.3f, 94.5f) }, V(-12, 0, 92));

            n.Apariciones = B.PuntosEn("Aparicion", V(26, 0, 17), V(26, 0, 30), V(26, 0, 62), V(26, 0, 76), V(26, 0, 92),
                V(-26, 0, 17), V(-26, 0, 30), V(-26, 0, 63), V(-26, 0, 78), V(-26, 0, 93), V(-14, 0, 101), V(14, 0, 101));
            n.Errantes = B.PuntosEn("Errante", V(4, 0, 21), V(-13, 0, 28), V(13, 0, 38), V(-4, 0, 46), V(14, 0, 50), V(-12, 0, 66), V(5, 0, 70), V(-3, 0, 78), V(13, 0, 80));
            n.PuntoCampanero = B.Punto("PuntoCampanero", V(14, 0, 66));
            n.PuntoAnzuelo = B.Punto("PuntoAnzuelo", V(0, 0, 45));
            n.Emboscadas = B.PuntosEn("Emboscada", V(4, 0, 38), V(-12, 0, 62), V(6, 0, 46), V(-13, 0, 55));
            n.Controles = B.PuntosEn("Control", V(4, 1.05f, 54), V(-14, 1.05f, 47), V(0, 1.05f, 83));
            n.Recorrido = new[] { V(0, 0, 2), V(0, 0, 18), V(15, 0, 29), V(4, 0, 58), V(-18, 0, 47), V(0, 0, 54), V(0, 0, 92) };
            n.LucesDeEnergia = new Light[0]; n.CartelesDeEnergia = new Renderer[0];

            D.Tendido(V(-31, 0, 2), V(-31, 0, 24), V(-31, 0, 46), V(-31, 0, 68), V(-31, 0, 90), V(-31, 0, 112));
            foreach (var p in new[] { V(-34, 0, 20), V(33, 0, 36), V(-33, 0, 60), V(32, 0, 80), V(-19, 0, 110), V(22, 0, 108) }) D.ArbolSeco(p, Azar(4.5f, 7f));
            for (int i = 0; i < 14; i++) F.MontonDeSal(V((i % 2 == 0 ? -1f : 1f) * Azar(33f, 46f), 0, Azar(0f, 120f)), Azar(3f, 6f));
            D.Montanas(160f, -90f, 90f); D.Montanas(-55f, -90f, 90f);
        }

        // Furgon de cola: el refugio final, con paredes de tablas, techo curvo y ruedas.
        static void Furgon(NivelViaMuerta n)
        {
            var rojo = B.Mat("furgon", new Color(0.48f, 0.16f, 0.11f), 0.3f);
            const float x = 3.5f, z0 = 89f, z1 = 96f;
            B.Solido("Pared", V(-x, 1.55f, (z0 + z1) * 0.5f), V(0.3f, 3.1f, z1 - z0), rojo);
            B.Solido("Pared", V(x, 1.55f, (z0 + z1) * 0.5f), V(0.3f, 3.1f, z1 - z0), rojo);
            B.Solido("Pared", V(0, 1.55f, z1), V(x * 2f + 0.3f, 3.1f, 0.3f), rojo);
            foreach (var s in new[] { -1f, 1f }) B.Solido("Pared", V(s * 2.45f, 1.55f, z0), V(2.1f, 3.1f, 0.3f), rojo);
            F.TechoCurvo(V(0, 3.1f, (z0 + z1) * 0.5f), x * 2f + 0.7f, z1 - z0 + 0.9f, 1.1f, B.Mat("techo_tren", new Color(0.22f, 0.22f, 0.24f), 0.4f));
            for (float z = z0 + 0.5f; z < z1; z += 1f)
                foreach (var s in new[] { -1f, 1f }) B.Deco("Tabla", V(s * (x + 0.18f), 1.55f, z), V(0.08f, 3f, 0.14f), B.Oscuro);
            foreach (var z in new[] { z0 + 1.3f, z1 - 1.3f })
                foreach (var s in new[] { -1f, 1f }) F.Rueda(V(s * (x + 0.28f), 0.55f, z), 0.55f);
            n.PuertaRefugio = B.Puerta("PuertaDelFurgon", V(0, 0, z0), 2.8f, B.Mat("persiana", new Color(0.4f, 0.43f, 0.46f), 0.5f));
            B.Letrero("FURGÓN DE COLA", V(0, 3.45f, z0 - 0.45f), 0f, 0.34f, new Color(1f, 0.85f, 0.4f), 7f);
            B.Luz(V(0, 2.8f, 92.5f), new Color(1f, 0.82f, 0.55f), 2.4f, 8f);
            B.Luz(V(0, 3.2f, z0 - 1.8f), new Color(1f, 0.4f, 0.3f), 2f, 8f);
            n.BotonDeCierre = C.Ancla("BotonDeCierre", V(2.3f, 1.2f, z0 + 0.45f));
            n.BotonDeCierre.SetParent(B.arena, true);
            B.Deco("Boton", V(2.3f, 1.2f, z0 + 0.22f), V(0.24f, 0.24f, 0.1f), B.Rojo);
            B.Solido("Banco", V(-2.9f, 0.3f, 94f), V(0.8f, 0.6f, 2.4f), B.Madera);
            B.Cono("Estufa", V(2.8f, 0.6f, 95.2f), 0.4f, 0.34f, 1.2f, 12, B.Oscuro);
            B.Cono("Chimenea", V(2.8f, 2.4f, 95.2f), 0.1f, 0.1f, 2.6f, 8, B.Oscuro);
            n.CentroDelRefugio = V(0, 1.05f, 92.5f);
            n.TamanoDelRefugio = V(6.6f, 4, 6.6f);
        }

        // ------------------------------------------------------------ capitulo 5
        static void Galeria(NivelGaleria n)
        {
            var luna = GameObject.Find("Luna");
            if (luna != null) Object.DestroyImmediate(luna);
            RenderSettings.ambientLight = new Color(0.52f, 0.49f, 0.55f);
            RenderSettings.fogColor = new Color(0.07f, 0.065f, 0.085f);
            RenderSettings.fogStartDistance = 18f; RenderSettings.fogEndDistance = 80f;
            var piso = B.Mat("mina_piso", new Color(0.33f, 0.29f, 0.27f));
            B.Solido("Piso", V(0, -0.5f, 56), V(48, 1, 120), piso);
            var vest = new Color(0.27f, 0.3f, 0.32f);
            C.Inicio(n, "VESTUARIO", "NO BAJEN\nSIN AIRE", vest);

            // camara de ventilacion
            F.Roca(-13, 8, -5, 8, 0f); F.Roca(5, 8, 13, 8, 0f);
            F.Roca(-13, 8, -13, 34, 0f); F.Roca(13, 8, 13, 34, 0f);
            F.Roca(-13, 34, -6, 34, 0f); F.Roca(6, 34, 13, 34, 0f);
            // galeria con nichos
            F.Roca(-6, 34, -6, 40, 0f); F.Roca(-11.5f, 40, -6, 40, 0f); F.Roca(-11.5f, 40, -11.5f, 45, 0f); F.Roca(-11.5f, 45, -6, 45, 0f);
            F.Roca(-6, 45, -6, 51, 0f); F.Roca(-11.5f, 51, -6, 51, 0f); F.Roca(-11.5f, 51, -11.5f, 57, 0f); F.Roca(-11.5f, 57, -6, 57, 0f); F.Roca(-6, 57, -6, 58, 0f);
            F.Roca(6, 34, 6, 49, 0f); F.Roca(6, 49, 11.5f, 49, 0f); F.Roca(11.5f, 49, 11.5f, 55, 0f); F.Roca(6, 55, 11.5f, 55, 0f); F.Roca(6, 55, 6, 58, 0f);
            // camara del montacargas y galeria alta (4 m)
            F.Roca(-10.5f, 58, -6, 58, 0f); F.Roca(6, 58, 10.5f, 58, 0f);
            F.Roca(-10.5f, 58, -10.5f, 74, 0f); F.Roca(10.5f, 58, 10.5f, 74, 0f);
            B.Solido("Banco", V(0, 2f, 91), V(21f, 4f, 34f), B.Mat("mina_alta", new Color(0.26f, 0.23f, 0.23f)));
            F.Frente(-10.5f, 10.5f, 74f, 4f);
            F.Roca(-10.5f, 74, -10.5f, 108, 4f); F.Roca(10.5f, 74, 10.5f, 108, 4f); F.Roca(-10.5f, 108, 10.5f, 108, 4f);
            F.Roca(-10.5f, 82, 3, 82, 4f, 2.4f); F.Roca(-3, 90, 10.5f, 90, 4f, 2.4f);
            foreach (var z in new[] { 13f, 21f, 29f }) F.Arco(z, 11.6f, 0f, 5.2f);
            foreach (var z in new[] { 36.5f, 42f, 47.5f, 53f }) F.Arco(z, 5.4f, 0f, 4.2f);
            foreach (var z in new[] { 61f, 67f }) F.Arco(z, 9.4f, 0f, 5.4f);
            foreach (var z in new[] { 79f, 86f, 94f }) F.Arco(z, 9.4f, 4f, 4.6f);
            for (int i = 0; i < 120; i++)
            {
                float z = Azar(9f, 106f);
                F.Estalactita(V(Azar(-9f, 9f) * (z > 34 && z < 58 ? 0.6f : 1f), (z > 74 ? 4f : 0f) + Azar(5.2f, 6.6f), z), Azar(0.3f, 1.5f));
            }
            // rieles de vagonetas
            F.Via(0.0f, 9f, 68f, 0.62f);
            F.Vagoneta(V(-9.5f, 0, 27), 20f); F.Vagoneta(V(7.6f, 0, 63.5f), 80f); F.Vagoneta(V(-4f, 4f, 97f), -30f);

            // compuertas y ventilador
            n.Compuertas = new Transform[3];
            var rojo = B.Mat("volante", new Color(0.7f, 0.12f, 0.08f), 0.5f);
            var cano = B.Mat("conducto", new Color(0.34f, 0.4f, 0.42f), 0.55f);
            B.Cono("Conducto", V(12.1f, 3.1f, 21), 0.55f, 0.55f, 17f, 12, cano, V(90, 0, 0));
            for (int i = 0; i < 3; i++)
            {
                float z = 16f + i * 4f;
                B.Cono("Bajada", V(12.2f, 1.6f, z), 0.2f, 0.2f, 3f, 10, cano);
                var v = C.Ancla("Compuerta" + i, V(11.85f, 1.25f, z), 90f);
                v.SetParent(B.arena, true);
                KitDeEnemigo.Pieza(v, "Volante", MallaProcedural.Anillo(0.38f, 0.08f, 16), rojo, Vector3.zero, V(90, 0, 0));
                KitDeEnemigo.Pieza(v, "Radio", MallaProcedural.Caja(V(0.72f, 0.05f, 0.05f), 0.01f), rojo, Vector3.zero);
                KitDeEnemigo.Pieza(v, "Marca", MallaProcedural.Capsula(0.07f, 0.16f, 8, 2), B.Amarillo, V(0, 0.37f, -0.04f));
                n.Compuertas[i] = v;
                B.Letrero((i + 1).ToString(), V(11.7f, 2.05f, z), 90f, 0.34f, Color.white, 0.8f);
                B.Luz(V(10.9f, 2.6f, z), new Color(1f, 0.6f, 0.3f), 1.4f, 4.5f);
            }
            n.Ventilador = C.Ancla("Ventilador", V(11.9f, 1.3f, 28.5f), 90f);
            B.Deco("CajaDelVentilador", V(12.15f, 1.3f, 28.5f), V(0.3f, 0.9f, 0.6f), B.Amarillo);
            F.Vara(V(12f, 1.4f, 28.5f), V(11.55f, 1.85f, 28.5f), 0.05f, rojo);
            B.Letrero("VENTILADOR", V(11.7f, 2.3f, 28.5f), 90f, 0.18f, Color.white, 2f);
            var centro = V(9f, 2.4f, 33.4f);
            KitDeEnemigo.Pieza(B.arena, "Aro", MallaProcedural.Anillo(1.7f, 0.22f, 24), cano, centro, V(90, 0, 0));
            var aspas = new GameObject("Aspas").transform;
            aspas.SetParent(B.arena, false); aspas.localPosition = centro;
            for (int i = 0; i < 4; i++)
                KitDeEnemigo.Pieza(aspas, "Aspa", MallaProcedural.Capsula(0.22f, 1.5f, 8, 2), B.Metal, Quaternion.Euler(0, 0, i * 90f) * V(0, 0.8f, 0), V(20, 0, i * 90f), V(1f, 1f, 0.25f));
            n.AspasDelVentilador = aspas;
            B.Deco("PanelDelCapataz", V(-12.35f, 2f, 18), V(0.08f, 2.1f, 4.2f), B.Blanco);
            n.Plano = C.Texto("PLANO", V(-12.27f, 2f, 18), -90f, 0.2f, Color.black, 4f);
            B.Luz(V(-10.8f, 3.2f, 18), new Color(1f, 0.85f, 0.55f), 2.2f, 7f);
            B.Solido("Escritorio", V(-11.4f, 0.42f, 22), V(1.2f, 0.84f, 2f), B.Madera);

            // grabaciones y faroleros
            n.Grabaciones = new Transform[3];
            var lugares = new[] { V(-10f, 0.9f, 42.5f), V(10f, 0.9f, 52f), V(-10f, 0.9f, 54f) };
            for (int i = 0; i < 3; i++)
            {
                var g = new GameObject("Grabadora" + i).transform;
                g.SetParent(B.arena, false); g.localPosition = lugares[i];
                KitDeEnemigo.Pieza(g, "Cuerpo", MallaProcedural.Caja(V(0.4f, 0.16f, 0.28f), 0.05f), B.Oscuro, Vector3.zero);
                for (int l = -1; l <= 1; l += 2) KitDeEnemigo.Pieza(g, "Carrete", MallaProcedural.Anillo(0.07f, 0.025f, 10), B.Metal, V(l * 0.1f, 0.1f, 0));
                KitDeEnemigo.Pieza(g, "Piloto", MallaProcedural.Capsula(0.025f, 0.06f, 6, 1), KitDeEnemigo.Luz(KitDeEnemigo.AcentoNaranja), V(0.15f, 0.12f, 0.1f));
                n.Grabaciones[i] = g;
                B.Cono("Tambor", V(lugares[i].x, 0.4f, lugares[i].z), 0.34f, 0.3f, 0.8f, 10, B.Madera);
                B.Luz(lugares[i] + V(0, 0.8f, 0), new Color(1f, 0.6f, 0.25f), 1.2f, 4f);
            }
            n.PuestosDeFarolero = new Transform[3];
            var faroleros = new[] { V(3.6f, 0, 45), V(-3.6f, 0, 49.5f), V(3.8f, 0, 56) };
            for (int i = 0; i < 3; i++) n.PuestosDeFarolero[i] = C.Ancla("Farolero" + i, faroleros[i], 180f);

            // montacargas
            var jaula = new GameObject("Jaula").transform;
            jaula.SetParent(B.arena, false); jaula.localPosition = V(0, 0, 72.3f);
            KitDeEnemigo.Pieza(jaula, "Plataforma", MallaProcedural.Caja(V(3f, 0.08f, 2.8f), 0.03f), B.Metal, V(0, 0.05f, 0));
            foreach (var x in new[] { -1.5f, 1.5f })
                foreach (var z in new[] { -1.4f, 1.4f }) KitDeEnemigo.Pieza(jaula, "Parante", MallaProcedural.Cilindro(0.06f, 2.6f, 8), B.Amarillo, V(x, 1.35f, z));
            foreach (var z in new[] { -1.4f, 1.4f }) KitDeEnemigo.Pieza(jaula, "Riel", MallaProcedural.Cilindro(0.05f, 3f, 8), B.Amarillo, V(0, 2.65f, z), V(0, 0, 90));
            foreach (var x in new[] { -1.5f, 1.5f }) KitDeEnemigo.Pieza(jaula, "Baranda", MallaProcedural.Cilindro(0.04f, 2.8f, 8), B.Amarillo, V(x, 1f, 0), V(90, 0, 0));
            KitDeEnemigo.Pieza(jaula, "Cable", MallaProcedural.Cilindro(0.03f, 4f, 6), B.Oscuro, V(0, 4.6f, 0));
            n.Jaula = jaula;
            F.Marca(V(0, 0.022f, 72.3f), 1.8f);
            B.Cono("Polea", V(0, 7.4f, 73.2f), 0.6f, 0.6f, 0.2f, 16, B.Metal, V(0, 0, 90));
            F.Vara(V(-2.4f, 4f, 74.6f), V(0, 7.6f, 72.8f), 0.14f, B.Madera); F.Vara(V(2.4f, 4f, 74.6f), V(0, 7.6f, 72.8f), 0.14f, B.Madera);
            n.TornoAbajo = F.Torno(V(-5.2f, 1.1f, 72.6f));
            n.TornoArriba = F.Torno(V(-4.6f, 5.1f, 76.2f));
            n.Llegada = C.Ancla("Llegada", V(0, 4f, 76f));
            B.Letrero("MONTACARGAS · CARGA MÁXIMA 2", V(0, 3.4f, 73.6f), 0f, 0.3f, new Color(1f, 0.85f, 0.3f), 9f);
            B.Luz(V(0, 3.2f, 70f), new Color(1f, 0.75f, 0.4f), 2.6f, 10f);
            B.Luz(V(-5.2f, 2.4f, 71f), new Color(1f, 0.6f, 0.3f), 1.6f, 5f);
            B.Luz(V(0, 7f, 77f), new Color(1f, 0.75f, 0.4f), 2.4f, 10f);

            // galeria alta: escombros que caen, meta y refugio
            var caidas = new List<Transform>();
            var puntos = new[] { V(-6, 4, 77), V(6, 4, 80), V(7, 4, 84), V(-6, 4, 86), V(-8, 4, 89), V(6, 4, 93), V(-6, 4, 94), V(3, 4, 77.5f), V(-8, 4, 98), V(7, 4, 99) };
            for (int i = 0; i < puntos.Length; i++)
            {
                var e = new GameObject("Escombro" + i).transform;
                e.SetParent(B.arena, false); e.localPosition = puntos[i];
                F.Bloque(e, V(0, puntos[i].y + 0.4f, 0), Azar(0.6f, 1.1f));
                F.Bloque(e, V(0.8f, puntos[i].y + 0.25f, 0.4f), Azar(0.3f, 0.6f));
                e.localPosition = V(puntos[i].x, 0, puntos[i].z);
                e.gameObject.SetActive(false);
                caidas.Add(e);
            }
            n.Escombros = caidas.ToArray();
            n.Meta = C.Ancla("Meta", V(0, 4f, 97.5f));
            F.Marca(V(0, 4.022f, 97.5f), 2.5f);

            var sala = B.Mat("cabrestante", new Color(0.3f, 0.33f, 0.36f));
            foreach (var s in new[] { -1f, 1f }) { B.Solido("Pared", V(s * 6f, 5.6f, 104), V(0.4f, 3.2f, 8f), sala); B.Solido("Pared", V(s * 3.7f, 5.6f, 100), V(4.6f, 3.2f, 0.4f), sala); }
            B.Solido("Pared", V(0, 5.6f, 108f), V(12.4f, 3.2f, 0.4f), sala);
            F.TechoCurvo(V(0, 7.2f, 104), 12.6f, 8.6f, 1.6f, B.Mat("techo_sala", new Color(0.18f, 0.18f, 0.2f), 0.3f));
            n.PuertaRefugio = B.Puerta("PersianaDeLaSala", V(0, 4f, 100), 2.8f, B.Mat("persiana", new Color(0.4f, 0.43f, 0.46f), 0.5f));
            B.Letrero("BOCA DE MINA · CABRESTANTE", V(0, 7.45f, 99.55f), 0f, 0.34f, new Color(0.7f, 0.85f, 1f), 10f);
            B.Luz(V(0, 6.8f, 98.4f), new Color(0.5f, 0.75f, 1f), 2.6f, 9f);
            B.Luz(V(-2f, 6.7f, 103f), new Color(1f, 0.82f, 0.55f), 2.4f, 8f);
            B.Luz(V(1.5f, 6.4f, 106.8f), new Color(0.6f, 0.75f, 1f), 1.6f, 4f);
            n.BotonDeCierre = C.Ancla("BotonDeCierre", V(2.3f, 5.2f, 100.45f));
            B.Deco("Boton", V(2.3f, 5.2f, 100.24f), V(0.24f, 0.24f, 0.1f), B.Rojo);
            for (float x = -1.6f; x <= 1.61f; x += 0.4f) B.Cono("Barrote", V(x, 5.4f, 105.4f), 0.035f, 0.035f, 2.8f, 6, B.Metal);
            B.Cono("Tambor", V(-4f, 4.9f, 106.4f), 0.9f, 0.9f, 2.4f, 14, B.Metal, V(0, 0, 90));
            n.CentroDelRefugio = V(0, 5.05f, 104);
            n.TamanoDelRefugio = V(11.4f, 4, 7.4f);

            // lamparas de mina, cristales y restos
            foreach (var p in new[] { V(-9, 3.6f, 12), V(9, 3.6f, 13), V(-9, 3.6f, 30), V(0, 4f, 25), V(0, 3.4f, 37), V(0, 3.4f, 48), V(0, 3.4f, 57), V(-7, 3.6f, 63), V(7, 3.6f, 66),
                                      V(-7, 7.2f, 80), V(6, 7.2f, 87), V(-5, 7.2f, 93), V(6, 7.2f, 97) })
                F.Lampara(p);
            foreach (var p in new[] { V(-11, 0, 33), V(5, 0, 36), V(-5, 0, 56.5f), V(9, 0, 71), V(-9, 0, 67), V(8, 4, 79), V(-8, 4, 84), V(9, 4, 96), V(4.4f, 4, 107) }) B.Costra(p, Azar(0.6f, 1.2f), 14);
            B.Cajon(V(-11.5f, 0, 11), 1f, 20f); B.Cajon(V(11.4f, 0, 11), 0.8f, 40f); B.Cajon(V(-8.8f, 0, 71), 1.1f, 8f);
            for (int i = 0; i < 4; i++) B.Barril(V(8f + (i % 2) * 0.8f, 0, 59.5f + (i / 2) * 0.8f), i % 2 == 0 ? B.Rojo : B.Metal);
            B.Papeles(V(-10, 0, 20), 3f, 20);

            C.Suministros(n, new[] { V(-3.8f, 0.6f, 4.4f), V(-11.4f, 1.0f, 22), V(5, 0.3f, 39), V(8.6f, 0.3f, 61), V(-8.5f, 4.3f, 78), V(4, 4.3f, 102) },
                new[] { V(-4.3f, 0.65f, 1.8f), V(-11.3f, 0.3f, 28), V(9.2f, 0.3f, 72), V(-4.5f, 4.3f, 106) }, V(8.4f, 4, 96));

            n.Apariciones = B.PuntosEn("Aparicion", V(-11.5f, 0, 31.5f), V(11, 0, 10.5f), V(-11, 0, 10.5f), V(-10, 0, 44), V(10, 0, 50.5f), V(-10, 0, 55.5f),
                V(-9, 0, 60), V(9, 0, 71.5f), V(-9, 0, 72), V(-9, 4, 80), V(9, 4, 85), V(-9, 4, 92), V(9, 4, 93));
            n.Errantes = B.PuntosEn("Errante", V(-6, 0, 24), V(5, 0, 30), V(-8, 0, 14), V(2, 0, 38), V(-6, 0, 64), V(6, 0, 68));
            n.PuntoCampanero = B.Punto("PuntoCampanero", V(7, 0, 61));
            n.PuntoAnzuelo = B.Punto("PuntoAnzuelo", V(0, 0, 41));
            n.Emboscadas = B.PuntosEn("Emboscada", V(-7, 0, 30), V(5, 4, 94), V(-8, 0, 62), V(-6, 4, 96));
            n.Controles = B.PuntosEn("Control", V(0, 1.05f, 31), V(0, 1.05f, 61), V(0, 5.05f, 78), V(0, 5.05f, 97));
            n.Recorrido = new[] { V(0, 0, 2), V(0, 0, 22), V(0, 0, 56), V(0, 0, 72), V(0, 4, 76), V(0, 4, 102) };
            n.LucesDeEnergia = new Light[0]; n.CartelesDeEnergia = new Renderer[0];
        }
    }
}
