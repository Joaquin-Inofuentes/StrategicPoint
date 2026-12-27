using System;
using System.IO;
using SP.Vfx;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using V = SP.Vfx.Vfx;

namespace SP.EditorTools
{
    // Arma la escena galeria y le saca fotos. XVFB=1 ... -executeMethod SP.EditorTools.VfxGaleria.ArmarYCapturar -salida <carpeta>
    public static class VfxGaleria
    {
        public const string Escena = "Assets/_Project/Scenes/Vfx/SC_GaleriaVfx.unity";

        public static void ArmarYCapturar()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-salida");
            try
            {
                Armar();
                Capturar(i >= 0 ? args[i + 1] : "Logs/vfx");
                EditorApplication.Exit(0);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        public static void Armar()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.intensity = 0.9f;
            sol.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.37f, 0.42f);
            Directory.CreateDirectory(Path.GetDirectoryName(Escena));
            var mat = Material("M_GaleriaPiso", new Color(0.2f, 0.22f, 0.2f));
            var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piso.name = "Piso";
            piso.transform.position = new Vector3(10f, -0.5f, 100f);
            piso.transform.localScale = new Vector3(80f, 1f, 280f);
            piso.GetComponent<Renderer>().sharedMaterial = mat;

            var demo = new GameObject("Galeria").AddComponent<VfxGaleriaDemo>();
            var matMuneco = Material("M_GaleriaMuneco", new Color(0.55f, 0.55f, 0.6f));
            var estados = (EstadoVfx[])Enum.GetValues(typeof(EstadoVfx));
            demo.Unidades = new Transform[estados.Length];
            for (int i = 0; i < estados.Length; i++)
            {
                var pies = new GameObject("Muneco_" + estados[i]).transform;
                pies.position = new Vector3((i % 7) * 3f, 0f, 160f + (i / 7) * 5f);
                var cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                cuerpo.transform.SetParent(pies, false);
                cuerpo.transform.localPosition = Vector3.up * 0.85f;
                cuerpo.transform.localScale = new Vector3(0.6f, 0.85f, 0.6f);
                cuerpo.GetComponent<Renderer>().sharedMaterial = matMuneco;
                demo.Unidades[i] = pies;
                Cartel(estados[i].ToString(), pies.position + new Vector3(0f, 0.1f, -1.6f));
            }
            var paginas = VfxGaleriaDemo.Paginas();
            for (int k = 0; k < paginas.Count; k++)
                for (int i = 0; i < paginas[k].Item2.Count; i++)
                    Cartel(paginas[k].Item2[i].Nombre, VfxGaleriaDemo.Lugar(k, i) + new Vector3(0f, 0.1f, -3f));
            var ambientes = (AmbienteVfx[])Enum.GetValues(typeof(AmbienteVfx));
            for (int i = 0; i < ambientes.Length; i++) Cartel(ambientes[i].ToString(), VfxGaleriaDemo.Lugar(5, i) + new Vector3(0f, 0.1f, -3f));
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(10.5f, 16f, -18f);
            cam.transform.rotation = Quaternion.Euler(35f, 0f, 0f);
            EditorSceneManager.SaveScene(escena, Escena);
        }

        static Material Material(string nombre, Color color)
        {
            string ruta = Path.GetDirectoryName(Escena) + "/" + nombre + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", 0.05f);
            AssetDatabase.CreateAsset(m, ruta);
            return m;
        }

        static void Cartel(string texto, Vector3 p)
        {
            var t = new GameObject("Cartel_" + texto).AddComponent<TextMesh>();
            var fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.font = fuente;
            t.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;
            t.text = texto;
            t.anchor = TextAnchor.MiddleCenter;
            t.fontSize = 48;
            t.characterSize = 0.09f;
            t.transform.SetPositionAndRotation(p, Quaternion.Euler(55f, 0f, 0f));
        }

        public static void Capturar(string salida)
        {
            Directory.CreateDirectory(salida);
            var cam = Camera.main;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.16f, 0.2f, 0.27f);
            cam.fieldOfView = 55f;
            cam.farClipPlane = 300f;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var n = VfxNucleo.Actual;
            n.CamaraDeVista = cam;
            var demo = UnityEngine.Object.FindAnyObjectByType<VfxGaleriaDemo>();

            var paginas = VfxGaleriaDemo.Paginas();
            for (int k = 0; k < paginas.Count; k++)
            {
                int filas = (paginas[k].Item2.Count + 3) / 4;
                var centro = new Vector3(1.5f * VfxGaleriaDemo.Paso, 0f, k * 40f + (filas - 1) * 0.5f * VfxGaleriaDemo.Paso);
                Mirar(cam, centro, filas > 2 ? 30f : 24f);
                foreach (var t in new[] { 0.08f, 0.35f })
                {
                    n.Limpiar();
                    for (int i = 0; i < paginas[k].Item2.Count; i++) paginas[k].Item2[i].Lanzar(VfxGaleriaDemo.Lugar(k, i));
                    n.Simular(t);
                    Foto(cam, $"{salida}/{paginas[k].Item1}_{(int)(t * 100):00}.png");
                }
            }

            n.Limpiar();
            var estados = (EstadoVfx[])Enum.GetValues(typeof(EstadoVfx));
            for (int i = 0; i < estados.Length; i++) V.Estado(demo.Unidades[i], estados[i], 0f);
            n.Simular(1.2f);
            Mirar(cam, new Vector3(9f, 0.5f, 162f), 15f);
            Foto(cam, salida + "/estados.png");

            n.Limpiar();
            var ambientes = (AmbienteVfx[])Enum.GetValues(typeof(AmbienteVfx));
            for (int i = 0; i < ambientes.Length; i++) V.Ambiente(ambientes[i], VfxGaleriaDemo.Lugar(5, i) + Vector3.up * 2f, new Vector3(5f, 4f, 5f));
            n.Simular(3f);
            Mirar(cam, new Vector3(10.5f, 1f, 207f), 25f);
            Foto(cam, salida + "/ambientes.png");

            n.Limpiar();
            var estelas = (EstelaVfx[])Enum.GetValues(typeof(EstelaVfx));
            var moviles = new Transform[estelas.Length];
            for (int i = 0; i < estelas.Length; i++)
            {
                moviles[i] = new GameObject("Movil").transform;
                moviles[i].position = new Vector3(0f, 0.5f, 240f + i * 2.5f);
                V.Estela(moviles[i], estelas[i]);
            }
            for (int f = 0; f < 50; f++)
            {
                for (int i = 0; i < estelas.Length; i++) moviles[i].position += Vector3.right * 0.36f;
                n.Simular(0.02f);
            }
            for (int i = 0; i < estelas.Length; i++) V.Texto(moviles[i].position + Vector3.right * 2f + Vector3.up * 0.3f, estelas[i].ToString(), Color.white, 1f, 5f);
            n.Simular(0.02f);
            Mirar(cam, new Vector3(10f, 0f, 250f), 24f);
            Foto(cam, salida + "/estelas.png");
            foreach (var m in moviles) UnityEngine.Object.DestroyImmediate(m.gameObject);

            // Primera persona: que una explosion cercana y la interfaz no tapen la vista.
            n.Limpiar();
            cam.transform.SetPositionAndRotation(new Vector3(10.5f, 1.7f, -9f), Quaternion.Euler(3f, 0f, 0f));
            V.Explosion(ExplosionVfx.Grande, new Vector3(10.5f, 0f, -1f), 1.5f);
            V.Explosion(ExplosionVfx.Vehiculo, new Vector3(6f, 0f, -4f), 1f);
            var ui = VfxUi.Actual;
            ui.Lienzo.renderMode = RenderMode.ScreenSpaceCamera;
            ui.Lienzo.worldCamera = cam;
            ui.Lienzo.planeDistance = 0.5f;
            VfxUi.Golpe();
            VfxUi.DanoDesde(100f, 1f);
            VfxUi.Cartel("PUNTO CAPTURADO", "La colina es nuestra");
            n.Simular(0.12f);
            Canvas.ForceUpdateCanvases();
            Foto(cam, salida + "/cerca_ui_12.png");
            n.Simular(0.6f);
            ui.Tick(0.05f);
            Canvas.ForceUpdateCanvases();
            Foto(cam, salida + "/cerca_ui_70.png");
            UnityEngine.Object.DestroyImmediate(ui.gameObject);
            UnityEngine.Object.DestroyImmediate(n.gameObject);
        }

        static void Mirar(Camera cam, Vector3 centro, float distancia)
        {
            var giro = Quaternion.Euler(38f, 0f, 0f);
            cam.transform.SetPositionAndRotation(centro - giro * Vector3.forward * distancia, giro);
        }

        static void Foto(Camera cam, string ruta)
        {
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(tex);
            UnityEngine.Object.DestroyImmediate(rt);
        }
    }
}
