using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SP.Mil.Fx.Modelo;
using SP.Mil.Fx.Vista;
using SP.Vfx;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SP.EditorTools
{
    // Atlas y video de los efectos distintos, por bloques de 100 en orden de catalogo.
    //   XVFB=1 ... -executeMethod SP.EditorTools.GaleriaMilFx.Atlas -desde 1 -salida Logs/mil/atlas   (un bloque de 100)
    //   ... -executeMethod SP.EditorTools.GaleriaMilFx.Cuadros -desde 1 -salida Logs/mil/video       (PNG para ffmpeg)
    public static class GaleriaMilFx
    {
        const int Celda = 256;

        static string Arg(string nombre, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        static List<FichaFx> Bloque(int desde)
        {
            CatalogoFx.Olvidar();
            var c = CatalogoFx.Actual;
            var texto = File.ReadAllText("Assets/_Project/Resources/Mil/Vfx/conteo.txt");
            var fuera = new HashSet<string>(texto.Split('\n').Where(l => l.StartsWith("variante ") || l.StartsWith("falla ")).Select(l => l.Split(' ')[1].TrimEnd(':')));
            return c.Todos.Where(f => !fuera.Contains(f.Id)).Skip(desde - 1).Take(100).ToList();
        }

        static Camera Preparar(out RenderTexture rt, int ancho, int alto)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.intensity = 0.8f;
            sol.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
            piso.transform.localScale = Vector3.one * 10f;
            piso.transform.position = new Vector3(0f, -0.02f, 0f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.19f));
            piso.GetComponent<Renderer>().sharedMaterial = mat;
            pisoActual = piso.transform;
            var cam = new GameObject("Camara").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.1f, 0.13f, 0.18f);
            cam.fieldOfView = 40f;
            cam.farClipPlane = 200f;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            rt = new RenderTexture(ancho, alto, 24);
            cam.targetTexture = rt;
            return cam;
        }

        static Transform pisoActual;

        // La camara mira el centro de lo que el efecto ocupa; el piso baja si el efecto nace en el aire o va bajo su origen.
        static void Encuadrar(Camera cam, Bounds caja)
        {
            float ext = Mathf.Clamp(Mathf.Max(caja.extents.x, Mathf.Max(caja.extents.y, caja.extents.z)), 0.25f, 12f);
            var giro = Quaternion.Euler(25f, 0f, 0f);
            cam.transform.SetPositionAndRotation(caja.center - giro * Vector3.forward * (ext * 3.3f + 0.2f), giro);
            if (pisoActual != null) pisoActual.position = new Vector3(0f, Mathf.Min(-0.02f, caja.min.y - 0.05f), 0f);
        }

        // Caja (percentiles 3 a 97 por eje) de las muestras de los instantes pedidos.
        static Bounds CajaDe(FichaFx f, FamiliaFx receta, params int[] instantes)
        {
            var medidas = Medicion.EnCpu(f, receta, 0, new LienzoCpu());
            var m = instantes.SelectMany(i => medidas[i].Muestras).ToList();
            if (m.Count == 0) return new Bounds(Vector3.zero, Vector3.one);
            Vector2 Rango(Func<MuestraFx, float> eje)
            {
                var v = m.Select(eje).OrderBy(x => x).ToList();
                return new Vector2(v[(int)((v.Count - 1) * 0.03f)], v[(int)((v.Count - 1) * 0.97f)]);
            }
            Vector2 x = Rango(q => q.X), y = Rango(q => q.Y), z = Rango(q => q.Z);
            var caja = new Bounds();
            caja.SetMinMax(new Vector3(x.x, y.x, z.x), new Vector3(x.y, y.y, z.y));
            return caja;
        }

        static void Lanzar(FichaFx f, List<(float t, PasoFx p, float fase)> guion, FamiliaFx receta, ref int g, ref float reloj, float hasta)
        {
            var n = VfxNucleo.Actual;
            var pedido = new PedidoFx(Vector3.zero, Vector3.up);
            var lienzo = LienzoNucleo.De(n);
            void Avanzar(float t)
            {
                if (t <= 0f) return;
                n.Simular(t, 0.02f);
                NucleoMil.Actual.Simular(t, 0.02f);
            }
            while (g < guion.Count && guion[g].t <= hasta)
            {
                Avanzar(guion[g].t - reloj);
                reloj = guion[g].t;
                receta.Pintar(lienzo, f, guion[g].p, pedido, guion[g].fase);
                g++;
            }
            Avanzar(hasta - reloj);
            reloj = hasta;
        }

        static Color32[] Leer(RenderTexture rt, Camera cam, Texture2D t)
        {
            cam.Render();
            RenderTexture.active = rt;
            t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            t.Apply();
            return t.GetPixels32();
        }

        public static void Atlas()
        {
            try
            {
                int desde = int.Parse(Arg("-desde", "1"));
                string salida = Arg("-salida", "Logs/mil/atlas");
                Directory.CreateDirectory(salida);
                var fichas = Bloque(desde);
                var cam = Preparar(out var rt, Celda, Celda);
                var celda = new Texture2D(Celda, Celda, TextureFormat.RGB24, false);
                var ids = new List<string>();
                for (int i = 0; i < fichas.Count; i++)
                {
                    var f = fichas[i];
                    var receta = (FamiliaFx)CatalogoFx.Actual.Receta(f.Familia);
                    Encuadrar(cam, CajaDe(f, receta, 1));
                    MedidorUnity.Limpiar();
                    int g = 0;
                    float reloj = 0f;
                    Lanzar(f, Medicion.Guion(f), receta, ref g, ref reloj, f.Duracion * 0.4f);
                    Leer(rt, cam, celda);
                    File.WriteAllBytes($"{salida}/c{i:000}.png", celda.EncodeToPNG());
                    ids.Add(f.Id);
                }
                File.WriteAllLines(salida + "/ids.txt", ids);
                EditorApplication.Exit(0);
            }
            catch (Exception e) { UnityEngine.Debug.LogException(e); EditorApplication.Exit(1); }
        }

        // Video: paginas de 20 efectos (5x4) animadas en simultaneo, 6 s a 12 cuadros.
        public static void Cuadros()
        {
            try
            {
                int desde = int.Parse(Arg("-desde", "1"));
                string salida = Arg("-salida", "Logs/mil/video");
                Directory.CreateDirectory(salida);
                var fichas = Bloque(desde);
                const int an = 256, al = 180, fps = 12, porPagina = 72;
                var cam = Preparar(out var rt, an, al);
                var celda = new Texture2D(an, al, TextureFormat.RGB24, false);
                var ids = new List<string>();
                for (int i = 0; i < fichas.Count; i++)
                {
                    var f = fichas[i];
                    var receta = (FamiliaFx)CatalogoFx.Actual.Receta(f.Familia);
                    Encuadrar(cam, CajaDe(f, receta, 0, 1, 2));
                    var guion = Medicion.Guion(f);
                    MedidorUnity.Limpiar();
                    int g = 0;
                    float reloj = 0f;
                    for (int c = 0; c < porPagina; c++)
                    {
                        float t = c / (float)fps;
                        // Los efectos cortos se repiten; los largos se ven enteros o hasta 6 s.
                        float ciclo = Mathf.Max(1f, f.Duracion + 0.2f), local = t % ciclo;
                        if (local < reloj) { MedidorUnity.Limpiar(); g = 0; reloj = 0f; }
                        Lanzar(f, guion, receta, ref g, ref reloj, local);
                        Leer(rt, cam, celda);
                        File.WriteAllBytes($"{salida}/e{i:000}_{c:000}.png", celda.EncodeToPNG());
                    }
                    ids.Add(f.Id);
                }
                File.WriteAllLines(salida + "/ids.txt", ids);
                EditorApplication.Exit(0);
            }
            catch (Exception e) { UnityEngine.Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}

namespace SP.EditorTools
{
    public static class EscenaGaleriaMilFx
    {
        public const string Ruta = "Assets/_Project/Scenes/Mil/SC_GaleriaMilFx.unity";

        public static void Armar()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
            piso.name = "Piso";
            piso.transform.localScale = Vector3.one * 4f;
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.15f, 0.2f);
            cam.transform.SetPositionAndRotation(new Vector3(0f, 5f, -9f), Quaternion.Euler(24f, 0f, 0f));
            new GameObject("Galeria").AddComponent<SP.Mil.Fx.Controlador.GaleriaMilFxDemo>();
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta));
            EditorSceneManager.SaveScene(escena, Ruta);
        }
    }
}
