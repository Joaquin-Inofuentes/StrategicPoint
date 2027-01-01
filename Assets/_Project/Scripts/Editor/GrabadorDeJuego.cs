using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Graba lo que se juega en Play como cuadros .jpg + .wav a 30 cuadros exactos (Time.captureDeltaTime), con los dedos dibujados.
    // Solo graba si esta la variable SP_VIDEO=<carpeta>. Tools/Linux/montar_tactil.sh lo pasa a mp4.
    public class GrabadorDeJuego : MonoBehaviour
    {
        public const int Ancho = 1600, Alto = 720, PorSegundo = 30;
        static GrabadorDeJuego actual;
        static Texture2D circulo;
        string carpeta;
        int cuadro;
        FileStream audio;
        int canales;

        public static string Raiz => Environment.GetEnvironmentVariable("SP_VIDEO");
        public static bool Pedido => !string.IsNullOrEmpty(Raiz);

        // Antes de entrar a Play: la vista de juego al tamano del celular.
        public static void PrepararPantalla() { if (Pedido) PlayModeWindow.SetCustomRenderingResolution(Ancho, Alto, "Celular 1600x720"); }

        public static void EmpezarSiSePidio(string nombre)
        {
            if (!Pedido) return;
            Terminar();
            DedosDePrueba.SinFotos = true;
            Time.captureDeltaTime = 1f / PorSegundo;
            var go = new GameObject("__grabador") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            actual = go.AddComponent<GrabadorDeJuego>();
            actual.carpeta = Path.Combine(Raiz, nombre);
            Directory.CreateDirectory(actual.carpeta);
            actual.canales = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            actual.audio = new FileStream(Path.Combine(actual.carpeta, "audio.f32"), FileMode.Create);
            File.WriteAllText(Path.Combine(actual.carpeta, "audio.txt"), AudioSettings.outputSampleRate + " " + actual.canales);
            AudioRenderer.Start();
            actual.StartCoroutine(actual.Grabar());
            Debug.Log($"[Grabador] {nombre} {Screen.width}x{Screen.height}");
        }

        public static void Terminar()
        {
            if (actual == null) return;
            AudioRenderer.Stop();
            actual.audio.Dispose();
            Debug.Log($"[Grabador] {actual.carpeta}: {actual.cuadro} cuadros");
            DestroyImmediate(actual.gameObject);
            actual = null;
        }

        IEnumerator Grabar()
        {
            var fin = new WaitForEndOfFrame();
            while (true)
            {
                yield return fin;
                var t = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(carpeta, $"{cuadro++:00000}.jpg"), t.EncodeToJPG(88));
                DestroyImmediate(t);
                int n = AudioRenderer.GetSampleCountForCaptureFrame();
                using (var b = new NativeArray<float>(n * canales, Allocator.Temp))
                    if (AudioRenderer.Render(b)) audio.Write(b.Reinterpret<byte>(4).ToArray(), 0, n * canales * 4);
            }
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (circulo == null) circulo = Circulo();
            GUI.depth = -10000;
            foreach (var p in DedosDePrueba.Apoyados.Values)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.75f);
                GUI.DrawTexture(new Rect(p.x - 42f, Screen.height - p.y - 42f, 84f, 84f), circulo);
            }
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
