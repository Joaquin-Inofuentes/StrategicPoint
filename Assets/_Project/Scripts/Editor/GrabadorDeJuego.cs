using System;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.EditorTools
{
    // Graba lo que se juega en Play como cuadros .jpg + sonido a 30 cuadros exactos (Time.captureDeltaTime), con los dedos dibujados.
    // Sin ventana no hay "fin de cuadro": dibuja la camara principal y los lienzos en una textura, como DedosDePrueba.Foto.
    // Solo graba si esta la variable SP_VIDEO=<carpeta>. Tools/Linux/montar_tactil.sh lo pasa a mp4.
    public sealed class GrabadorDeJuego
    {
        public const int Ancho = 1600, Alto = 720, PorSegundo = 30;
        static GrabadorDeJuego actual;

        readonly string carpeta;
        readonly int canales;
        readonly FileStream audio;
        readonly Camera camara;
        readonly RawImage fondo;
        readonly Canvas lienzoFondo, lienzoDedos;
        readonly RenderTexture mundo, todo;
        readonly Texture2D hoja;
        readonly List<RawImage> dedos = new List<RawImage>();
        readonly Dictionary<Canvas, (RenderMode modo, Camera cam)> previos = new Dictionary<Canvas, (RenderMode, Camera)>();
        Camera principal;
        int cuadro, ultimo = -1;

        public static string Raiz => Environment.GetEnvironmentVariable("SP_VIDEO");
        public static bool Pedido => !string.IsNullOrEmpty(Raiz);
        public static int Numero => actual != null ? actual.cuadro : 0;   // el .jpg que se guarda a continuacion

        // Antes de entrar a Play: la vista de juego al tamano del celular, y que una recompilacion pendiente no recargue el codigo a mitad de la grabacion.
        public static void PrepararPantalla()
        {
            if (!Pedido) return;
            EditorApplication.LockReloadAssemblies();
            PlayModeWindow.SetCustomRenderingResolution(Ancho, Alto, "Celular 1600x720");
        }

        public static void EmpezarSiSePidio(string nombre)
        {
            if (!Pedido) return;
            Terminar();
            DedosDePrueba.SinFotos = true;
            SP.Player.RelojDeToques.DelJuego = true;
            Time.captureDeltaTime = 1f / PorSegundo;
            actual = new GrabadorDeJuego(Path.Combine(Raiz, nombre));
            bool suena = AudioRenderer.Start();
            Debug.Log($"[Grabador] {nombre} audio {suena} {AudioSettings.driverCapabilities} pantalla {Screen.width}x{Screen.height}");
        }

        // Una vez por vuelta del que maneja los dedos; guarda a lo sumo una foto por cuadro del juego.
        public static void Cuadro() { if (actual != null && actual.ultimo != Time.frameCount) actual.Guardar(); }

        public static void Terminar()
        {
            if (actual == null) return;
            var a = actual; actual = null;
            AudioRenderer.Stop();
            a.Cerrar();
            Debug.Log($"[Grabador] {a.carpeta}: {a.cuadro} cuadros");
        }

        GrabadorDeJuego(string c)
        {
            carpeta = c; Directory.CreateDirectory(c);
            canales = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            audio = new FileStream(Path.Combine(c, "audio.f32"), FileMode.Create);
            File.WriteAllText(Path.Combine(c, "audio.txt"), AudioSettings.outputSampleRate + " " + canales);
            mundo = new RenderTexture(Ancho, Alto, 24); todo = new RenderTexture(Ancho, Alto, 24);
            hoja = new Texture2D(Ancho, Alto, TextureFormat.RGB24, false);
            var go = new GameObject("__grabador", typeof(Camera));
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.transform.position = new Vector3(0f, 5000f, 0f);
            camara = go.GetComponent<Camera>();
            camara.enabled = false; camara.orthographic = true; camara.orthographicSize = Alto / 2f; camara.targetTexture = todo;
            camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = Color.black; camara.nearClipPlane = 0.1f; camara.farClipPlane = 10f;
            lienzoFondo = Lienzo(go.transform, "__fondo", -32000);
            lienzoDedos = Lienzo(go.transform, "__dedos", 32760);
            fondo = new GameObject("imagen", typeof(RawImage)).GetComponent<RawImage>();
            fondo.transform.SetParent(lienzoFondo.transform, false);
            var r = fondo.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            fondo.texture = mundo; fondo.raycastTarget = false;
        }

        Canvas Lienzo(Transform padre, string nombre, int orden)
        {
            var c = new GameObject(nombre, typeof(Canvas)).GetComponent<Canvas>();
            c.transform.SetParent(padre, false);
            c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = 1f; c.sortingOrder = orden;
            return c;
        }

        void Guardar()
        {
            ultimo = Time.frameCount;
            var p = CamaraPrincipal.Actual;
            if (p != principal) { if (principal != null) principal.targetTexture = null; principal = p; if (p != null) p.targetTexture = mundo; }
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!c.isRootCanvas || c.renderMode == RenderMode.WorldSpace || c.worldCamera == camara) continue;
                previos[c] = (c.renderMode, c.worldCamera);
                c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = 1f;
            }
            DibujarDedos();
            Canvas.ForceUpdateCanvases();
            if (principal != null) principal.Render();
            camara.Render();
            var previa = RenderTexture.active; RenderTexture.active = todo;
            hoja.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0);
            RenderTexture.active = previa;
            File.WriteAllBytes(Path.Combine(carpeta, $"{cuadro++:00000}.jpg"), hoja.EncodeToJPG(88));
            EditorUtility.audioMasterMute = false; AudioListener.volume = 1f;   // sin ventana, VfxSilencio lo apaga en cada vuelta
            int n = AudioRenderer.GetSampleCountForCaptureFrame() * canales;
            using (var b = new NativeArray<float>(n, Allocator.Temp))
                if (AudioRenderer.Render(b)) audio.Write(b.Reinterpret<byte>(4).ToArray(), 0, n * 4);
        }

        void DibujarDedos()
        {
            int i = 0;
            foreach (var p in DedosDePrueba.Apoyados.Values)
            {
                if (i == dedos.Count)
                {
                    var d = new GameObject("dedo", typeof(RawImage)).GetComponent<RawImage>();
                    d.transform.SetParent(lienzoDedos.transform, false);
                    d.texture = Circulo(); d.raycastTarget = false; d.color = new Color(1f, 1f, 1f, 0.8f);
                    d.rectTransform.anchorMin = d.rectTransform.anchorMax = Vector2.zero; d.rectTransform.sizeDelta = new Vector2(84f, 84f);
                    dedos.Add(d);
                }
                dedos[i].enabled = true;
                dedos[i++].rectTransform.anchoredPosition = new Vector2(p.x * Ancho / Screen.width, p.y * Alto / Screen.height);
            }
            for (; i < dedos.Count; i++) dedos[i].enabled = false;
        }

        void Cerrar()
        {
            audio.Dispose();
            foreach (var e in previos) if (e.Key != null) { e.Key.renderMode = e.Value.modo; e.Key.worldCamera = e.Value.cam; }
            if (principal != null) principal.targetTexture = null;
            camara.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(camara.gameObject);
            UnityEngine.Object.DestroyImmediate(hoja);
            mundo.Release(); todo.Release();
        }

        static Texture2D Circulo()
        {
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float r = new Vector2(x - 31.5f, y - 31.5f).magnitude;
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, r > 31f ? 0f : r > 26f ? 1f : 0.4f));
                }
            t.Apply();
            return t;
        }
    }
}
