using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Vida;
using SP.Vida.Gente;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    // Todo con XVFB=1. Argumentos:
    //   Previa  -familia a,b   -> Logs/civiles/previa_<f>.png + .txt (variantes contra TODO el catalogo, animacion, triangulos)
    //   Play    -civ a,b|todas [-video ruta] [-rendimiento]  -> banco en Play; escribe Docs/FASE_VIDA/civiles/play.tsv
    //   Atlas   [-civ a,b|todas] -> Logs/civiles/atlas/<id>.png (pose de la rutina) para montar_atlas.py
    public static class HerramientasCiviles
    {
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        static List<FichaCivil> Elegidas(string que)
        {
            CargaCiviles.Vaciar();
            var todos = CargaCiviles.Catalogo.Todos.Where(f => VistaCiviles.Familia(f.Familia) != null).ToList();
            if (string.IsNullOrEmpty(que) || que == "todas") return todos.ToList();
            var l = que.Split(',');
            return todos.Where(f => l.Contains(f.Familia) || l.Contains(f.Id)).ToList();
        }

        public static void Play()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var banco = new GameObject("BancoCiviles").AddComponent<BancoCiviles>();
            banco.ids = Elegidas(Arg("-civ")).Select(f => f.Id).ToArray();
            banco.video = Arg("-video") ?? "";
            banco.medirRendimiento = Environment.GetCommandLineArgs().Contains("-rendimiento");
            EditorApplication.EnterPlaymode();
        }

        //   PlayNivel -nivel SC_Operacion [-video ruta] -> integracion en un nivel real
        public static void PlayNivel()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var r = new GameObject("RecorridoCiviles").AddComponent<RecorridoCiviles>();
            r.escena = Arg("-nivel") ?? "SC_Operacion"; r.video = Arg("-video") ?? "";
            r.sinCiviles = Environment.GetCommandLineArgs().Contains("-sinCiviles");
            EditorApplication.EnterPlaymode();
        }

        public const string EscenaPlaza = "Assets/_Project/Scenes/SC_Vida_Plaza.unity";
        public static void CrearPlaza()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var cam = Camera.allCameras.Length > 0 ? Camera.allCameras[0] : new GameObject("Camara").AddComponent<Camera>();
            cam.transform.position = new Vector3(0f, 22f, -34f); cam.transform.LookAt(Vector3.zero); cam.fieldOfView = 45f;
            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane); piso.name = "Piso"; piso.transform.localScale = new Vector3(8f, 1f, 8f);
            new GameObject("PlazaCiviles").AddComponent<PlazaCiviles>();
            Directory.CreateDirectory(Path.GetDirectoryName(EscenaPlaza));
            EditorSceneManager.SaveScene(escena, EscenaPlaza);
        }

        // ---------------- render en edicion
        sealed class Estudio : IDisposable
        {
            public readonly Camera cam; public readonly Transform raiz; readonly RenderTexture rt; readonly Texture2D tex;
            public readonly int W, H; bool caliente;
            public Estudio(int w, int h)
            {
                W = w; H = h;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                raiz = new GameObject("estudio").transform;
                var sol = new GameObject("Sol").AddComponent<Light>(); sol.type = LightType.Directional; sol.intensity = 1.25f; sol.transform.rotation = Quaternion.Euler(40f, 150f, 0f);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.58f, 0.6f, 0.65f);
                cam = new GameObject("Camara").AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.78f, 0.82f, 0.86f); cam.orthographic = true;
                rt = new RenderTexture(w, h, 24) { antiAliasing = 4 }; cam.targetTexture = rt;
                tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                var piso = GameObject.CreatePrimitive(PrimitiveType.Plane); piso.transform.position = new Vector3(0f, -0.001f, 0f);
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.color = new Color(0.55f, 0.55f, 0.5f);
                piso.GetComponent<Renderer>().sharedMaterial = mat;
            }
            // La camara mira al civil (frente +Z) desde 'yaw' grados.
            public Color[] Foto(float yaw, float alto)
            {
                var dir = Quaternion.Euler(-12f, yaw, 0f) * Vector3.forward;
                cam.orthographicSize = alto * 0.5f;
                cam.transform.position = new Vector3(0f, alto * 0.38f, 0f) + dir * 8f;
                cam.transform.LookAt(new Vector3(0f, alto * 0.38f, 0f));
                if (!caliente) { cam.Render(); caliente = true; }   // el primer render sale sin sombreador
                cam.Render();
                RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); RenderTexture.active = null;
                return tex.GetPixels();
            }
            public void Dispose() { cam.targetTexture = null; rt.Release(); }
        }

        static void Guardar(Color[] px, int w, int h, string ruta)
        {
            var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.SetPixels(px); t.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(ruta));
            File.WriteAllBytes(ruta, t.EncodeToPNG()); Object.DestroyImmediate(t);
        }

        public static void Previa()
        {
            var familias = (Arg("-familia") ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var todos = Elegidas("todas");
            var huellas = new Dictionary<string, AnalisisCivil.Huella>();
            var medibles = new List<FichaCivil>();
            var soporte = new GameObject("medir").transform;
            foreach (var f in todos)
                try { huellas[f.Id] = AnalisisCivil.Medir(f, soporte); medibles.Add(f); }
                catch (Exception ex) { if (familias.Contains(f.Familia)) throw; Debug.LogWarning("[PREVIA] se omite " + f.Id + ": " + ex.Message); }
            todos = medibles;
            var variantes = AnalisisCivil.Variantes(todos, huellas);
            foreach (var fam in familias)
            {
                var lista = todos.Where(f => f.Familia == fam).ToList();
                var info = new StringBuilder();
                using (var e = new Estudio(240, 300))
                {
                    // columnas: frente quieto, perfil quieto, caminando, rutina t=0, 0.5, 1, 1.5, 2, 2.5, 3
                    const int Col = 10;
                    var hoja = new Color[240 * Col * 300 * Mathf.Max(1, lista.Count)];
                    var padre = new GameObject("p").transform;
                    for (int i = 0; i < lista.Count; i++)
                    {
                        var f = lista[i];
                        var c = AnalisisCivil.Armar(f, padre);
                        for (int k = 0; k < Col; k++)
                        {
                            float yaw = 0f;
                            if (k == 0) c.Posar(Clips.Quieto, 0f, 0f);
                            else if (k == 1) { c.Posar(Clips.Quieto, 0f, 0f); yaw = 90f; }
                            else if (k == 2) { c.Posar(Clips.Caminar, 0f, c.Zancada(Clips.Caminar) * 0.5f); yaw = 60f; }
                            else { c.Posar(f.ClipPropio, (k - 3) * 0.5f, 0f); yaw = 35f; }
                            var px = e.Foto(yaw, 2.5f);
                            int y0 = (lista.Count - 1 - i) * 300;
                            for (int y = 0; y < 300; y++) Array.Copy(px, y * 240, hoja, (y0 + y) * 240 * Col + k * 240, 240);
                        }
                        Object.DestroyImmediate(c.Raiz.gameObject);
                        var anim = AnalisisCivil.Animacion(f, padre);
                        info.Append(f.Id).Append(' ').Append(f.Nombre).Append(": tris ").Append(huellas[f.Id].Triangulos)
                            .Append(variantes.TryGetValue(f.Id, out var m) ? "  VARIANTE " + m : "  distinto").Append('\n');
                        foreach (var a in anim) info.Append("    ANIM ").Append(a).Append('\n');
                    }
                    Guardar(hoja, 240 * Col, 300 * lista.Count, "Logs/civiles/previa_" + fam + ".png");
                }
                File.WriteAllText("Logs/civiles/previa_" + fam + ".txt", info.ToString());
                Debug.Log("[PREVIA] " + fam + "\n" + info);
            }
        }

        public static void Atlas()
        {
            var lista = Elegidas(Arg("-civ"));
            var indice = new StringBuilder();
            using (var e = new Estudio(320, 400))
            {
                var padre = new GameObject("p").transform;
                foreach (var f in lista)
                {
                    var c = AnalisisCivil.Armar(f, padre);
                    // pose de la rutina en el momento en que las manos estan mas lejos de la postura quieta
                    c.Posar(Clips.Quieto, 0f, 0f);
                    var mi = c.Nodo(Hueso.ManoI).position; var md = c.Nodo(Hueso.ManoD).position;
                    float mejor = -1f, tm = 0f;
                    for (float t = 0f; t < 4f; t += 0.125f)
                    {
                        c.Posar(f.ClipPropio, t, 0f);
                        float d = (c.Nodo(Hueso.ManoI).position - mi).magnitude + (c.Nodo(Hueso.ManoD).position - md).magnitude;
                        if (d > mejor) { mejor = d; tm = t; }
                    }
                    c.Posar(f.ClipPropio, tm, 0f);
                    Guardar(e.Foto(35f, 2.5f), 320, 400, "Logs/civiles/atlas/" + f.Id + ".png");
                    indice.Append(f.Id).Append('\t').Append(f.Codigo).Append('\t').Append(f.Nombre).Append('\t').Append(f.Familia).Append('\n');
                    Object.DestroyImmediate(c.Raiz.gameObject);
                }
            }
            File.WriteAllText("Logs/civiles/atlas/indice.tsv", indice.ToString());
        }
    }
}
