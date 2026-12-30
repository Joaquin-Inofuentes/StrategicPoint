using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Zombis
{
    // Solo con "-zombimedir <archivo>": mide el tiempo de cuadro de la escena sin infectados y con 40, lo escribe y cierra.
    // Con dispositivo grafico dibuja cada cuadro a 1280x720 y espera a la GPU; con -nographics mide solo CPU sin dibujar.
    public sealed class MedidorZombi : MonoBehaviour
    {
        const int Cuadros = 600;

        public static bool Pedido(out string salida)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-zombimedir");
            salida = i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
            return salida != null;
        }

        PrototipoZombi proto;
        RenderTexture destino;
        Texture2D pixel;
        bool dibuja;

        public void Iniciar(PrototipoZombi p, string salida)
        {
            proto = p;
            dibuja = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (dibuja) { destino = new RenderTexture(1280, 720, 24); pixel = new Texture2D(1, 1, TextureFormat.RGBA32, false); }
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Time.captureDeltaTime = 1f / 60f;   // cada cuadro avanza lo mismo en el juego; se cronometra el reloj real
            StartCoroutine(Correr(salida));
        }

        IEnumerator Correr(string salida)
        {
            var texto = new StringBuilder();
            texto.AppendLine($"dispositivo grafico: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}); CPU: {SystemInfo.processorType} x{SystemInfo.processorCount}");
            texto.AppendLine($"Editor en Play, batchmode; dibujado: {(dibuja ? "si, 1280x720" : "no (solo CPU)")}; superviviente invulnerable; {Cuadros} cuadros por tramo");
            proto.Horda.Objetivo = 0;
            yield return Tramo(texto, 0, 120);
            proto.Horda.Objetivo = HordaZombi.Tope;
            yield return Tramo(texto, HordaZombi.Tope, 600);
            if (dibuja) Foto(Path.ChangeExtension(salida, ".png"));
            File.WriteAllText(salida, texto.ToString());
            Debug.Log("[MedidorZombi]\n" + texto);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit(0);
#endif
        }

        IEnumerator Tramo(StringBuilder texto, int infectados, int calentamiento)
        {
            for (int i = 0; i < calentamiento; i++) { Dibujar(); yield return null; }
            var cuadro = new List<double>(Cuadros);
            var sim = new List<double>(Cuadros);
            double vivos = 0; int minimo = int.MaxValue, bajas = proto.Horda.Bajas;
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < Cuadros; i++)
            {
                Dibujar();
                yield return null;
                cuadro.Add(reloj.Elapsed.TotalMilliseconds); reloj.Restart();
                sim.Add(proto.UltimoPasoMs);
                int n = proto.Horda.CuantosVivos(); vivos += n; minimo = Math.Min(minimo, n);
            }
            texto.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "objetivo {0} infectados (vivos prom. {1:0.0}, min {2}, bajas {3}): cuadro mediana {4:0.00} ms, p95 {5:0.00} ms, max {6:0.00} ms | simulacion zombi mediana {7:0.00} ms, p95 {8:0.00} ms",
                infectados, vivos / Cuadros, minimo, proto.Horda.Bajas - bajas, P(cuadro, 0.5), P(cuadro, 0.95), P(cuadro, 1), P(sim, 0.5), P(sim, 0.95)));
        }

        static double P(List<double> v, double p)
        {
            v.Sort();
            return v[Math.Min(v.Count - 1, (int)(v.Count * p))];
        }

        void Dibujar()
        {
            if (!dibuja) return;
            var pedido = new RenderPipeline.StandardRequest { destination = destino };
            RenderPipeline.SubmitRenderRequest(proto.Camara, pedido);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            pixel.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);   // obliga a terminar el cuadro
            RenderTexture.active = antes;
        }

        // Toma desde arriba, para comprobar a ojo que la horda se ve y persigue.
        void Foto(string ruta)
        {
            var t = proto.Camara.transform;
            t.SetPositionAndRotation(proto.Jugador.transform.position + new Vector3(0f, 9f, -11f), Quaternion.Euler(38f, 0f, 0f));
            Dibujar();
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = antes;
            File.WriteAllBytes(ruta, img.EncodeToPNG());
        }
    }
}
