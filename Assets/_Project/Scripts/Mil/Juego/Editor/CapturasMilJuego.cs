using System;
using System.IO;
using System.Linq;
using SP.Mil.Juego;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace SP.EditorTools
{
    // Fotos antes/despues de cada nivel vestido (con Xvfb):
    //   XVFB=1 Tools/Linux/unity_cola.sh fotos -executeMethod SP.EditorTools.CapturasMilJuego.Correr [-niveles SC_Nivel3,...]
    // Deja Logs/mil_juego/<nivel>_{planta,borde}_{antes,despues}.jpg
    public static class CapturasMilJuego
    {
        const string Carpeta = "Logs/mil_juego";

        public static void Correr()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-niveles");
            var niveles = i >= 0 ? args[i + 1].Split(',') : VestidoDeNivel.Recetas.Select(r => r.Escena).ToArray();
            Directory.CreateDirectory(Carpeta);
            foreach (var nombre in niveles)
                ChecksCoherencia.EnNivelArmado(nombre, escena =>
                {
                    var raiz = VestidoDeNivel.Vestir(escena, VestidoDeNivel.De(nombre));
                    if (raiz == null) return;
                    var zona = VestidoDeNivel.ZonaCaminable;
                    // La vista "de soldado": desde la pieza mas cercana a la escuadra, mirando hacia ella.
                    var yo = UnityEngine.Object.FindObjectsByType<SP.Actors.Soldier>(FindObjectsSortMode.None).FirstOrDefault(s => s.Team == SP.Combat.TeamId.Player);
                    var desde = yo != null ? yo.transform.position : zona.center;
                    var piezas = raiz.transform.Cast<Transform>().OrderBy(t => (t.position - desde).sqrMagnitude).ToList();
                    var objetivo = piezas.Count > 0 ? piezas[Mathf.Min(3, piezas.Count - 1)].position : desde + Vector3.forward * 10f;
                    if (NavMesh.SamplePosition(Vector3.MoveTowards(objetivo, desde, 14f), out var h, 20f, NavMesh.AllAreas)) desde = h.position;
                    float lado = Mathf.Clamp(Mathf.Max(zona.size.x, zona.size.z), 60f, 220f);
                    var centro = new Vector3(zona.center.x, 0f, zona.center.z);
                    raiz.SetActive(false);
                    Foto(nombre + "_planta_antes", centro + new Vector3(0f, lado * 0.75f, -lado * 0.55f), centro);
                    Foto(nombre + "_borde_antes", desde + Vector3.up * 3.2f, objetivo + Vector3.up);
                    raiz.SetActive(true);
                    Foto(nombre + "_planta_despues", centro + new Vector3(0f, lado * 0.75f, -lado * 0.55f), centro);
                    Foto(nombre + "_borde_despues", desde + Vector3.up * 3.2f, objetivo + Vector3.up);
                    UnityEngine.Object.DestroyImmediate(raiz);
                });
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        public static void Foto(string nombre, Vector3 desde, Vector3 hacia, int ancho = 1280, int alto = 720)
        {
            var go = new GameObject("CamaraDeFoto");
            var camara = go.AddComponent<Camera>();
            go.transform.position = desde;
            go.transform.LookAt(hacia);
            camara.fieldOfView = 60f;
            camara.farClipPlane = 900f;
            var rt = new RenderTexture(ancho, alto, 24);
            camara.targetTexture = rt;
            camara.Render();
            var previa = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
            RenderTexture.active = previa;
            camara.targetTexture = null;
            File.WriteAllBytes(Carpeta + "/" + nombre + ".jpg", t.EncodeToJPG(88));
            UnityEngine.Object.DestroyImmediate(t);
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
