using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SP.Vida;
using SP.Vida.Fauna;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    public static class HerramientasAnimales
    {
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        // VIDA-ANI-PLAY: entra en Play con el banco; el banco sale del Editor al terminar. Sin -quit en la linea de comandos.
        public static void Play()
        {
            const string escena = "Assets/_Project/Scenes/Vida/SC_Vida_Animales_Banco.unity";
            if (File.Exists(escena)) EditorSceneManager.OpenScene(escena, OpenSceneMode.Single);   // no se regraba en cada corrida
            else
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("ArranqueDeBanco").AddComponent<ArranqueDeBanco>();
                Directory.CreateDirectory("Assets/_Project/Scenes/Vida");
                EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), escena);
            }
            EditorApplication.EnterPlaymode();
        }

        // Escena zoologico (se guarda; al abrirla y dar Play aparecen los animales).
        public static void Zoologico()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Zoologico").AddComponent<ZoologicoAnimales>();
            Directory.CreateDirectory("Assets/_Project/Scenes/Vida");
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/_Project/Scenes/Vida/SC_Vida_Zoologico.unity");
        }

        // Atlas: -executeMethod SP.EditorTools.HerramientasAnimales.Atlas [-vidaids ...|-vidafam ...] -vidaout carpeta
        // Un PNG por animal en pose de su clip propio, mas lista.tsv (archivo, id, codigo, nombre) para rotular.
        public static void Atlas()
        {
            var outDir = Arg("-vidaout") ?? "Logs/vida/atlas";
            Directory.CreateDirectory(outDir);
            var ids = Arg("-vidaids")?.Split(','); var fams = Arg("-vidafam")?.Split(',');
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sol = new GameObject("Sol").AddComponent<Light>(); sol.type = LightType.Directional; sol.intensity = 1.25f; sol.transform.rotation = Quaternion.Euler(45f, -40f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.55f, 0.56f, 0.6f);
            var cam = new GameObject("Cam").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.66f, 0.74f, 0.82f);
            cam.orthographic = true; cam.nearClipPlane = 0.01f; cam.farClipPlane = 100f;
            var rt = new RenderTexture(320, 320, 24) { antiAliasing = 4 }; var tex = new Texture2D(320, 320, TextureFormat.RGB24, false);
            var lista = new List<string>();
            foreach (var f in FabricaAnimales.Cargar().Todos)
            {
                if (ids != null && !ids.Contains(f.Id) || fams != null && !fams.Contains(f.Familia)) continue;
                var padre = new GameObject("x");
                try
                {
                    var c = (CuerpoAnimal)new VistaAnimales().Armar(f, padre.transform);
                    c.Posar(f.ClipPropio, 0.7f, 0f);
                    var b = c.Caja_();
                    var dir = new Vector3(1f, 0.38f, 0.75f).normalized;
                    cam.transform.position = b.center + dir * 20f; cam.transform.LookAt(b.center);
                    cam.orthographicSize = Mathf.Max(b.extents.magnitude * 0.82f, 0.05f);
                    cam.targetTexture = rt; cam.Render(); if (lista.Count == 0) cam.Render();   // el primer render compila el shader y salia negro
                    RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 320, 320), 0, 0); tex.Apply();
                    File.WriteAllBytes(outDir + "/" + f.Id + ".png", tex.EncodeToPNG());
                    lista.Add(f.Id + ".png\t" + f.Id + "\t" + f.Codigo + "\t" + f.Nombre);
                }
                catch (Exception e) { Debug.LogException(e); }
                UnityEngine.Object.DestroyImmediate(padre);
            }
            RenderTexture.active = null; cam.targetTexture = null;
            File.WriteAllLines(outDir + "/lista.tsv", lista);
            Debug.Log("[VIDA] atlas " + lista.Count + " en " + outDir);
        }
    }
}
