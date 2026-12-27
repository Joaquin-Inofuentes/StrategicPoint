using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Zombis;

namespace SP.EditorTools
{
    // Foto de cada cartel de una escena zombi, de frente y de espaldas, a la altura de los ojos (-cerca D, -achicar): -cap N (o -arena X) -salida <carpeta>.
    public static class FotosDeCarteles
    {
        public static void Sacar()
        {
            var args = Environment.GetCommandLineArgs();
            int a = Array.IndexOf(args, "-arena");
            string ruta = a >= 0 ? BuilderZombiOlas.Ruta(args[a + 1]) : BuilderZombiCampana.Ruta(int.Parse(args[Array.IndexOf(args, "-cap") + 1]));
            string salida = args[Array.IndexOf(args, "-salida") + 1];
            Directory.CreateDirectory(salida);
            // "-cerca 1" fotografia a esa distancia; "-achicar" aplica ademas el ajuste que hace el juego al arrimarse.
            int k = Array.IndexOf(args, "-cerca");
            float cerca = k >= 0 ? float.Parse(args[k + 1], System.Globalization.CultureInfo.InvariantCulture) : 0f;
            bool achicar = Array.IndexOf(args, "-achicar") >= 0;
            var escena = EditorSceneManager.OpenScene(ruta);
            foreach (var r in escena.GetRootGameObjects())
                foreach (var v in r.GetComponentsInChildren<VestuarioDeEscena>(true)) VestuarioZombi.Vestir(v);

            var camara = new GameObject("CamaraDeCarteles").AddComponent<Camera>();
            camara.fieldOfView = 75f; camara.nearClipPlane = 0.08f;
            var destino = new RenderTexture(640, 360, 24);
            camara.targetTexture = destino;
            var luz = new GameObject("LuzDeFoto").AddComponent<Light>();
            luz.transform.SetParent(camara.transform, false);
            luz.type = LightType.Point; luz.range = 8f; luz.intensity = 1.2f;
            var img = new Texture2D(640, 360, TextureFormat.RGB24, false);
            int n = 0;
            foreach (var r in escena.GetRootGameObjects())
                foreach (var t in r.GetComponentsInChildren<TextMeshPro>(true))
                {
                    var p = t.transform.position;
                    foreach (var (cara, signo) in new[] { ("frente", -1f), ("dorso", 1f) })
                    {
                        float dist = cerca > 0f ? cerca : cara == "frente" ? 2.2f : 2.5f;
                        var desde = p + t.transform.forward * (signo * dist);
                        desde.y = Mathf.Min(1.65f, p.y + 0.6f);
                        camara.transform.SetPositionAndRotation(desde, Quaternion.LookRotation(new Vector3(p.x, desde.y, p.z) - desde));
                        if (achicar) VestuarioZombi.AjustarCarteles(desde);
                        RenderPipeline.SubmitRenderRequest(camara, new RenderPipeline.StandardRequest { destination = destino });
                        RenderTexture.active = destino;
                        img.ReadPixels(new Rect(0, 0, 640, 360), 0, 0);
                        RenderTexture.active = null;
                        var nombre = t.text.Replace('\n', ' ');
                        if (nombre.Length > 24) nombre = nombre.Substring(0, 24);
                        foreach (var c in Path.GetInvalidFileNameChars()) nombre = nombre.Replace(c, '_');
                        File.WriteAllBytes(Path.Combine(salida, $"{n:00}_{cara}_{nombre}.png"), img.EncodeToPNG());
                    }
                    Debug.Log($"[Carteles] {n:00} '{t.text.Replace('\n', '/')}' pos {p} tam {t.fontSize} cullMode {t.fontSharedMaterial.GetFloat("_CullMode")}");
                    n++;
                }
            EditorApplication.Exit(0);
        }
    }
}
