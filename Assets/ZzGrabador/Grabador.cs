using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Grabacion
{
    // Graba el player (video + audio + log) cuando arranca con "-bot <modo> -video <salida.mp4>". Sin esos argumentos no hace nada.
    //   -tope <seg de video>  -fps <n>  -sindios  -velocidad <x>
    // Deja <salida>.mp4 (solo imagen), <salida>.f32 (audio crudo) + <salida>.audio ("hz canales"), <salida>.log y <salida>.resultado.
    // La captura es cuadro a cuadro (Time.captureFramerate): imagen, sonido y log salen sincronizados aunque la maquina sea lenta.
    [DefaultExecutionOrder(32500)]
    public sealed class Grabador : MonoBehaviour
    {
        public static Grabador Actual { get; private set; }

        public string Modo { get; private set; }
        public float Segundos => cuadros / (float)fps;
        public bool SinDios { get; private set; }
        public float Velocidad { get; private set; } = 1f;

        string salida;
        int fps = 12, espera, cuadros, errores, canales = 2, hz;
        float tope = 300f, colaFinal = -1f;
        bool cerrado;
        string resultado = "TOPE se llego al tope sin terminar";
        Process ffmpeg;
        Stream entrada;
        FileStream audio;
        StreamWriter log;
        Texture2D cuadro;
        int ancho, alto;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var a = Environment.GetCommandLineArgs();
            if (Actual != null || Valor(a, "-bot") == null || Valor(a, "-video") == null) return;
            var go = new GameObject("Grabador");
            DontDestroyOnLoad(go);
            Actual = go.AddComponent<Grabador>();
            Actual.Empezar(a);
        }

        public static string Valor(string[] a, string nombre)
        {
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        void Empezar(string[] a)
        {
            Modo = Valor(a, "-bot");
            salida = Valor(a, "-video");
            if (float.TryParse(Valor(a, "-tope"), NumberStyles.Float, CultureInfo.InvariantCulture, out var t)) tope = t;
            if (int.TryParse(Valor(a, "-fps"), out var f) && f > 0) fps = f;
            if (float.TryParse(Valor(a, "-velocidad"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v > 0f) Velocidad = v;
            SinDios = Array.IndexOf(a, "-sindios") >= 0;
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Screen.SetResolution(960, 540, FullScreenMode.Windowed);
            Time.captureFramerate = fps;
            log = new StreamWriter(salida + ".log", false, new UTF8Encoding(false)) { AutoFlush = true };
            Application.logMessageReceived += AlLog;
            SceneManager.sceneLoaded += AlCargar;
            Anotar("GRABACION", $"modo={Modo} fps={fps} tope={tope:0}s dios={(SinDios ? "no" : "si, si el piloto lo necesita")}");
            var sr = AudioSettings.outputSampleRate;
            hz = sr > 0 ? sr : 48000;
            canales = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            audio = new FileStream(salida + ".f32", FileMode.Create, FileAccess.Write);
            if (!AudioRenderer.Start()) Anotar("AUDIO", "AudioRenderer no arranco");
            gameObject.AddComponent<Piloto>().Iniciar(this);
            StartCoroutine(Capturar());
        }

        void AlCargar(Scene s, LoadSceneMode m) => Anotar("ESCENA", s.name);

        void AlLog(string msg, string pila, LogType tipo)
        {
            if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert)
            {
                errores++;
                if (errores <= 50) Anotar("ERROR", msg + " | " + (pila ?? "").Split('\n')[0]);
            }
            else if (tipo == LogType.Log && msg.StartsWith("[") && !msg.StartsWith("[Grabador]")) Anotar("JUEGO", msg);
        }

        public void Anotar(string tipo, string texto)
        {
            if (log == null) return;
            log.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,8:0.00}s  [{1}] {2}", Segundos, tipo, (texto ?? "").Replace("\n", " | ")));
        }

        // El piloto avisa que termino: se graban unos segundos mas (cartel de resultado) y se cierra.
        public void Terminar(bool ok, string detalle, float cola = 6f)
        {
            if (colaFinal >= 0f) return;
            resultado = (ok ? "OK " : "FALLO ") + detalle;
            Anotar("RESULTADO", resultado);
            colaFinal = Segundos + cola;
        }

        IEnumerator Capturar()
        {
            var fin = new WaitForEndOfFrame();
            while (!cerrado)
            {
                yield return fin;
                try { Cuadro(); }
                catch (Exception e) { resultado = "FALLO grabador: " + e.Message; Anotar("ERROR", e.ToString()); Cerrar(); }
                if (!cerrado && (Segundos >= tope || (colaFinal >= 0f && Segundos >= colaFinal))) Cerrar();
            }
            Application.Quit(resultado.StartsWith("FALLO") ? 1 : 0);
        }

        void Cuadro()
        {
            if (ffmpeg == null)
            {
                if (++espera < 3) return;   // el cambio de resolucion tarda unos cuadros
                ancho = Screen.width & ~1; alto = Screen.height & ~1;
                cuadro = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
                var psi = new ProcessStartInfo("ffmpeg",
                    $"-y -loglevel error -f rawvideo -pix_fmt rgb24 -s {ancho}x{alto} -r {fps} -i pipe:0 -vf vflip -c:v libx264 -preset veryfast -crf 27 -pix_fmt yuv420p \"{salida}\"")
                { UseShellExecute = false, RedirectStandardInput = true };
                ffmpeg = Process.Start(psi);
                entrada = ffmpeg.StandardInput.BaseStream;
            }
            if (Screen.width < ancho || Screen.height < alto) return;
            cuadro.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0, false);
            var crudo = cuadro.GetRawTextureData<byte>().ToArray();
            entrada.Write(crudo, 0, crudo.Length);

            int n = AudioRenderer.GetSampleCountForCaptureFrame();
            using (var buf = new NativeArray<float>(n * canales, Allocator.Temp))
            {
                AudioRenderer.Render(buf);
                var muestras = buf.ToArray();
                var bytes = new byte[muestras.Length * 4];
                Buffer.BlockCopy(muestras, 0, bytes, 0, bytes.Length);
                audio.Write(bytes, 0, bytes.Length);
            }
            cuadros++;
        }

        void Cerrar()
        {
            if (cerrado) return;
            cerrado = true;
            AudioRenderer.Stop();
            Anotar("GRABACION", $"fin: {Segundos:0.0}s de video, errores={errores}");
            Application.logMessageReceived -= AlLog;
            SceneManager.sceneLoaded -= AlCargar;
            try { entrada?.Flush(); entrada?.Close(); ffmpeg?.WaitForExit(120000); } catch { }
            audio?.Close();
            File.WriteAllText(salida + ".audio", hz + " " + canales);
            File.WriteAllText(salida + ".resultado", $"{resultado} | errores={errores} video={Segundos:0}s");
            log?.Close(); log = null;
        }

        void OnApplicationQuit() => Cerrar();
    }
}
