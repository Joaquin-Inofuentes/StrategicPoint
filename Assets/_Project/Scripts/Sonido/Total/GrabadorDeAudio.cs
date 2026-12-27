using System;
using System.IO;
using Unity.Collections;
using UnityEngine;

namespace SP.Sonido
{
    // Graba la mezcla final (despues del limitador) cuadro a cuadro a 1x. Solo lo agrega GrabadorModos (Assets/ZzGrabador)
    public sealed class GrabadorDeAudio : MonoBehaviour
    {
        public const int Cuadros = 30;
        public Action<float> AlPaso;          // lo que mueve la partida en los modos sin piloto propio
        public Action<int, int> AlTerminar;   // hz, canales
        public float Segundos = 90f;
        FileStream pcm;
        int cuadros, hz, canales;

        public void Empezar(string ruta)
        {
            Time.captureFramerate = Cuadros;
            Application.runInBackground = true;
            hz = AudioSettings.outputSampleRate;
            canales = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            pcm = File.Create(ruta);
            if (!AudioRenderer.Start()) Debug.LogError("[GrabadorDeAudio] AudioRenderer no arranco");
        }

        void Update()
        {
            if (pcm != null) AlPaso?.Invoke(Time.deltaTime);
        }

        void LateUpdate()
        {
            if (pcm == null) return;
            int n = AudioRenderer.GetSampleCountForCaptureFrame();
            using (var buf = new NativeArray<float>(n * canales, Allocator.Temp))
            {
                AudioRenderer.Render(buf);
                var bytes = new byte[buf.Length * 4];
                Buffer.BlockCopy(buf.ToArray(), 0, bytes, 0, bytes.Length);
                pcm.Write(bytes, 0, bytes.Length);
            }
            if (++cuadros < Segundos * Cuadros) return;
            AudioRenderer.Stop();
            pcm.Dispose(); pcm = null;
            AlTerminar?.Invoke(hz, canales);
        }
    }
}
