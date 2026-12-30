using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.EditorTools
{
    // Fotos de cada nivel (a la altura del jugador y tactica desde arriba) para juzgar la luz sin jugar.
    //   XVFB=1 ... -quit -executeMethod SP.EditorTools.CapturasDeLuz.Correr -salida <carpeta>
    public static class CapturasDeLuz
    {
        static readonly string[] Escenas = { "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio", "SC_DominioBruma" };

        public static void Correr()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-salida");
            string salida = i >= 0 ? args[i + 1] : "Logs/luz";
            Directory.CreateDirectory(salida);
            foreach (var nombre in Escenas)
            {
                if (!File.Exists("Assets/_Project/Scenes/" + nombre + ".unity")) continue;
                EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + nombre + ".unity");
                if (nombre == "SC_Operacion")
                    foreach (var parte in new[] { "Cuarteles", "Ruta", "Ciudad" })
                        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Operacion/SC_Operacion_" + parte + ".unity", OpenSceneMode.Additive);
                if (Array.IndexOf(args, "-sinluz") < 0)
                    for (int k = 0; k < UnityEngine.SceneManagement.SceneManager.sceneCount; k++)
                        SP.Presentation.LuzLegible.Aplicar(UnityEngine.SceneManagement.SceneManager.GetSceneAt(k));
                if (Array.IndexOf(args, "-juego") >= 0) ComoEnJuego();
                var soldados = UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude);
                var yo = soldados.Where(s => s.Team == TeamId.Player && s.Role != RoleType.Civilian).OrderBy(s => s.name, StringComparer.Ordinal).FirstOrDefault();
                var p = yo != null ? yo.transform.position : Vector3.zero;
                var enemigo = soldados.Where(s => s.Team == TeamId.Enemy && (s.transform.position - p).magnitude > 6f)
                    .OrderBy(s => (s.transform.position - p).sqrMagnitude).FirstOrDefault();
                var hacia = enemigo != null ? enemigo.transform.position - p : Vector3.forward;
                hacia.y = 0f;
                hacia.Normalize();
                Foto(salida + "/" + nombre + "_jugador.png", p - hacia * 7f + Vector3.up * 3.8f, p + hacia * 8f + Vector3.up * 0.8f);   // la primera sale con la luz vieja
                Foto(salida + "/" + nombre + "_jugador.png", p - hacia * 7f + Vector3.up * 3.8f, p + hacia * 8f + Vector3.up * 0.8f);
                Foto(salida + "/" + nombre + "_tactica.png", p + hacia * 10f + new Vector3(0f, 34f, -20f), p + hacia * 10f);
                Debug.Log($"[CapturasDeLuz] {nombre}: ambiente {RenderSettings.ambientLight}");
            }
        }

        // Lo que SombrasDeLuces le hace a las luces locales en partida (las sombras puntuales dependen de la camara: no se simulan).
        static void ComoEnJuego()
        {
            foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude))
                if (l.type == LightType.Point || l.type == LightType.Spot) SP.Presentation.SombrasDeLuces.Atenuar(l);
        }

        static void Foto(string ruta, Vector3 desde, Vector3 hacia)
        {
            var go = new GameObject("__fotoDeLuz") { hideFlags = HideFlags.DontSave };
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 60f;
            cam.farClipPlane = 500f;
            go.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            go.transform.position = desde;
            go.transform.LookAt(hacia);
            var rt = new RenderTexture(960, 540, 24);
            cam.targetTexture = rt;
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
            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
