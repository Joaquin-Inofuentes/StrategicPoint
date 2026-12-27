using System.Collections.Generic;
using System.IO;
using SP.Bestiario;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SP.EditorTools
{
    // Escena del desfile y capturas del bestiario (-executeMethod SP.EditorTools.BuilderBestiario.Todo, con dispositivo grafico).
    public static class BuilderBestiario
    {
        public const string Ruta = "Assets/_Project/Scenes/Zombis/" + DesfileDeBestiario.Escena + ".unity";

        [MenuItem("Strategic Point/Zombis/Construir desfile del bestiario")]
        public static void Construir()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Desfile").AddComponent<DesfileDeBestiario>();
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta));
            EditorSceneManager.SaveScene(escena, Ruta);
            var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!lista.Exists(e => e.path == Ruta)) lista.Add(new EditorBuildSettingsScene(Ruta, true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        static string Salida
        {
            get
            {
                var a = System.Environment.GetCommandLineArgs();
                int i = System.Array.IndexOf(a, "-salida");
                var d = i >= 0 ? a[i + 1] : "Temp/bestiario";
                Directory.CreateDirectory(d);
                return d;
            }
        }

        // Comando explicito para regenerar la hoja versionada (las pruebas escriben la suya en Logs/):
        // -executeMethod SP.EditorTools.BuilderBestiario.Hoja
        public static void Hoja() => SiluetasEnMascara.Hoja(SiluetasEnMascara.Todas(), "Docs/FASE_TOTAL/bestiario_siluetas.png");

        public static void Todo()
        {
            Construir();
            Capturar();
        }

        // Una imagen por tipo, la pantalla del menu y el desfile.
        public static void Capturar()
        {
            string salida = Salida;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.3f, 0.32f, 0.38f);
            var lienzo = new GameObject("Lienzo", typeof(Canvas), typeof(CanvasScaler));
            var canvas = lienzo.GetComponent<Canvas>();
            var p = PantallaDeBestiario.Abrir(lienzo.transform, null, null);
            var vista = p.GetComponentInChildren<VistaDeBestia>();
            var camara = vista.Camara;
            var rt = new RenderTexture(300, 340, 24) { antiAliasing = 4 };
            camara.targetTexture = rt;
            vista.Mostrar(CatalogoDeEnemigos.Todos[0]); camara.Render();   // el primer cuadro sale sin luces
            foreach (var f in CatalogoDeEnemigos.Todos)
            {
                vista.Mostrar(f);
                camara.aspect = 300f / 340f;
                VistaDeBestia.Encuadrar(camara, vista.Cuerpo, new Vector3(0f, -600f, 0f), camara.aspect);
                camara.Render();
                Guardar(rt, Path.Combine(salida, $"t{f.Indice:000}_{f.Nombre}.png"));
            }

            // La pantalla del menu, con la vista 3D puesta.
            var interfaz = new GameObject("CamaraUi").AddComponent<Camera>();
            interfaz.clearFlags = CameraClearFlags.SolidColor; interfaz.backgroundColor = Color.black; interfaz.cullingMask = 1 << 5;
            var pantalla = new RenderTexture(1280, 720, 24);
            interfaz.targetTexture = pantalla;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = interfaz; canvas.planeDistance = 5f;
            var escalado = lienzo.GetComponent<CanvasScaler>();
            escalado.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; escalado.referenceResolution = new Vector2(960f, 540f); escalado.matchWidthOrHeight = 0.5f;
            foreach (var t in lienzo.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 5;
            var grande = new RenderTexture(520, 800, 24) { antiAliasing = 4 };
            foreach (var caso in new[] { 0, 1 })
            {
                p.ElegirFamilia(caso == 0 ? 1 : 5);
                if (caso == 1) p.Mostrar(CatalogoDeEnemigos.Todos[5 * 8 + 6]);
                camara.targetTexture = grande; camara.aspect = 520f / 800f;
                VistaDeBestia.Encuadrar(camara, vista.Cuerpo, new Vector3(0f, -600f, 0f), camara.aspect);
                camara.Render();
                vista.GetComponent<RawImage>().texture = grande;
                Canvas.ForceUpdateCanvases();
                interfaz.Render();
                Guardar(pantalla, Path.Combine(salida, $"menu{caso}.png"));
            }
            Object.DestroyImmediate(lienzo);
            Object.DestroyImmediate(interfaz.gameObject);

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var d = new GameObject("Desfile").AddComponent<DesfileDeBestiario>();
            d.Armar();
            var toma = new RenderTexture(1280, 720, 24) { antiAliasing = 4 };
            d.Camara.targetTexture = toma;
            foreach (var fila in new[] { 0, 1, 6 })
            {
                d.Encuadrar(fila);
                d.Camara.Render();
                Guardar(toma, Path.Combine(salida, $"desfile{fila}.png"));
            }
            CapturarPoligono(salida);
            Debug.Log("[Bestiario] capturas en " + salida);
        }

        // La arena con un tipo elegido y su ficha, vista desde donde esta el jugador.
        static void CapturarPoligono(string salida)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BestiarioPoligono.Ficha = CatalogoDeEnemigos.Todos[8];
            var juego = BuilderZombiOlas.Armar("Estacion");
            var a = juego.Arena;
            a.Preparar(7);
            for (int i = 0; i < 40; i++) a.Paso(0.05f);
            var camara = new GameObject("CamaraDePoligono").AddComponent<Camera>();
            camara.fieldOfView = 65f;
            var bicho = a.Especiales[0].transform.position;
            var desde = a.Supervivientes[0].transform.position + Vector3.up * 1.2f;
            camara.transform.position = Vector3.MoveTowards(bicho + Vector3.up * 2f, desde, 7f);
            camara.transform.LookAt(bicho + Vector3.up * 1.2f);
            var cartel = BestiarioPoligono.Cartel(a.transform);
            var lienzo = cartel.GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceCamera; lienzo.worldCamera = camara; lienzo.planeDistance = 0.5f;
            var toma = new RenderTexture(1280, 720, 24);
            camara.targetTexture = toma;
            Canvas.ForceUpdateCanvases();
            camara.Render();
            Guardar(toma, Path.Combine(salida, "poligono.png"));

            // Diez tipos al azar (semilla fija) puestos en la misma arena y vistos desde la distancia de combate, sin cartel.
            Object.DestroyImmediate(cartel);
            foreach (var e in a.Especiales) e.gameObject.SetActive(false);
            var azar = new System.Random(2026);
            var elegidos = new List<FichaDeEnemigo>(CatalogoDeEnemigos.Todos);
            var chica = new RenderTexture(360, 400, 24);
            camara.targetTexture = chica; camara.fieldOfView = 34f;
            var nombres = new List<string>();
            for (int i = 0; i < 10; i++)
            {
                int k = azar.Next(elegidos.Count);
                var f = elegidos[k]; elegidos.RemoveAt(k);
                var z = InfectadoDeBestiario.Crear(a.transform, f, 800 + i);
                z.Aparecer(bicho);
                z.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(desde - bicho, Vector3.up)) * Quaternion.Euler(0f, 25f, 0f);
                camara.transform.position = Vector3.MoveTowards(bicho + Vector3.up * 2.2f, desde + Vector3.up, 8f);
                camara.transform.LookAt(bicho + Vector3.up * 1.2f);
                camara.Render();
                Guardar(chica, Path.Combine(salida, $"azar{i}.png"));
                nombres.Add(f.Nombre);
                z.Retirar(); Object.DestroyImmediate(z.gameObject);
            }
            Debug.Log("[Bestiario] al azar: " + string.Join(", ", nombres));
            BestiarioPoligono.Ficha = null; a.Desarmar(); SP.Zombis.Infectado.Vivos.Clear();
        }

        static void Guardar(RenderTexture rt, string ruta)
        {
            var antes = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            t.Apply();
            RenderTexture.active = antes;
            File.WriteAllBytes(ruta, t.EncodeToPNG());
            Object.DestroyImmediate(t);
        }
    }
}
