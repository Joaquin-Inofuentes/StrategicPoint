#if UNITY_EDITOR   // El grabador existe solo en el Editor: la build no graba ni lleva este codigo.
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using SP.Operacion;
using SP.Mision;

namespace SP.Core
{
    // Graba la partida a un MP4 (con sonido) y deja, junto al video, un registro de eventos con el tiempo EXACTO del video
    // (fase de la mision, victoria, derrota, escena, marcas manuales). Sirve para editar despues sin tener que mirar todo.
    //
    //  - Automatico: en el Editor graba solo desde que se da Play (apagar: archivo Grabaciones/AUTO_OFF.txt).
    //  - A mano: Ctrl+Shift+R para / vuelve a empezar.
    //  - Por codigo/CLI: GrabadorDePartida.Iniciar("nombre", fps, ancho, alto, cuadroAcuadro) y GrabadorDePartida.Detener().
    //    ancho = alto = 0 usa el tamano real de la pantalla (sin deformar la imagen), con tope de 1920x1080.
    //  - Salida: <proyecto>/Grabaciones/<nombre>_<fecha>/ con video_con_sonido.mp4, video.mp4, eventos.jsonl y resumen.txt.
    //  - Necesita ffmpeg: variable SP_FFMPEG, Grabaciones/ffmpeg_ruta.txt, o ffmpeg en el PATH. Usa la placa NVIDIA (NVENC) si puede.
    //  - Los cuadros se escriben en un hilo aparte: el juego no se frena esperando al encoder.
    public class GrabadorDePartida : MonoBehaviour
    {
        public static GrabadorDePartida Instancia { get; private set; }
        public static bool Grabando => Instancia != null && Instancia.activo;
        public static string UltimaCarpeta { get; private set; } = "";
        public static string UltimoMensaje { get; private set; } = "";

        bool activo, cuadroAcuadro;
        int fps = 30, ancho = 1280, alto = 720;
        long cuadrosEscritos;            // cuadros de video "reservados" (define el tiempo del video y de los eventos)
        string carpeta, nombre;
        Process ffmpeg;
        Stream entrada;
        RenderTexture rt;
        int pendientes;
        long duplicadoPendiente;         // cuadros repetidos que se suman al proximo cuadro real, para mantener el orden
        double t0;
        readonly List<string> eventos = new List<string>();
        StreamWriter jsonl;
        string faseVista, escenaVista;
        int pantallaW, pantallaH;
        FileStream audioRaw; long audioEscrito; int audioTasa = 48000, audioCanales = 2; bool conAudio;
        string encoder = "libx264";
        long tCaptura, tCopia, tUpdate, tAudioMs; readonly Stopwatch sw = new Stopwatch(); long nCaptura, nCopia;
        float proximoFlush; int escenaHandle = int.MinValue;
        double duracionFinal;                 // segundos del video al parar
        double ultimaCaptura; long capturados; double mayorHueco; long tirones; double tPrevCaptura;
        const int FpsSalida = 60;            // el video final sale a 60 fps constantes; cada cuadro del juego dura lo que duro de verdad int escenaHandle = int.MinValue;

        // Escritor de video en un hilo aparte.
        class Item { public byte[] datos; public long veces; }
        readonly ConcurrentQueue<Item> cola = new ConcurrentQueue<Item>();
        readonly ConcurrentBag<byte[]> pool = new ConcurrentBag<byte[]>();
        readonly AutoResetEvent hayTrabajo = new AutoResetEvent(false);
        Thread escritor;
        volatile bool escritorTermina;
        long escritosReales, escritosTotales, duplicados;   // los toca solo el hilo escritor
        volatile string errorEscritor;
        static bool? nvencOk;

        const string Prefijo = "[FLUJO] ";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (Instancia != null) return;
            var go = new GameObject("GrabadorDePartida") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            Instancia = go.AddComponent<GrabadorDePartida>();
            Instancia.StartCoroutine(Instancia.Auto());
        }

        // Graba solo, desde que se le da Play en el Editor. Para apagarlo: crear el archivo Grabaciones/AUTO_OFF.txt.
        IEnumerator Auto()
        {
            yield return null; yield return null;
            if (activo || !Application.isEditor || Application.isBatchMode) yield break;
            if (File.Exists(Path.Combine(Application.dataPath, "..", "Grabaciones", "AUTO_OFF.txt"))) yield break;
            Empezar("partida", 30, 0, 0, false);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Instancia = null; }

        public static string Iniciar(string nombre = "partida", int fps = 30, int ancho = 0, int alto = 0, bool cuadroAcuadro = false)
        {
            if (Instancia == null) Crear();
            return Instancia.Empezar(nombre, fps, ancho, alto, cuadroAcuadro);
        }
        public static string Detener() => Instancia == null ? "no hay grabador" : Instancia.Parar();
        double TiempoVideo => cuadroAcuadro ? cuadrosEscritos / (double)fps : (activo ? Time.realtimeSinceStartupAsDouble - t0 : duracionFinal);
        public static void Marcar(string texto) { if (Grabando) Instancia.Evento("marca", texto); }

        // Engancha un filtro al AudioListener activo y junta lo que suena (la mezcla final del juego).
        public class CapturaDeAudio : MonoBehaviour
        {
            public static volatile bool Capturando;
            public static volatile int Canales = 2;
            public static readonly ConcurrentQueue<byte[]> Cola = new ConcurrentQueue<byte[]>();
            void OnAudioFilterRead(float[] data, int canales)
            {
                if (!Capturando) return;
                Canales = canales;
                var b = new byte[data.Length * 2];
                for (int i = 0; i < data.Length; i++)
                {
                    float f = data[i] < -1f ? -1f : (data[i] > 1f ? 1f : data[i]);
                    short v = (short)(f * 32767f);
                    b[2 * i] = (byte)(v & 255); b[2 * i + 1] = (byte)((v >> 8) & 255);
                }
                Cola.Enqueue(b);
            }
        }

        AudioListener oyente; float proximaBusquedaOyente;
        void AsegurarAudio()
        {
            // Barato: se mira el oyente guardado cada cuadro y se busca de nuevo (costoso) a lo sumo una vez por segundo.
            if (oyente != null && oyente.isActiveAndEnabled) return;
            if (Time.unscaledTime < proximaBusquedaOyente) return;
            proximaBusquedaOyente = Time.unscaledTime + 1f;
            oyente = FindFirstObjectByType<AudioListener>();
            if (oyente != null && oyente.GetComponent<CapturaDeAudio>() == null) oyente.gameObject.AddComponent<CapturaDeAudio>();
        }

        // Pasa a disco lo capturado; si el audio se corto (pausa) rellena con silencio para no perder la sincronia con el video.
        void VolcarAudio(bool final)
        {
            if (audioRaw == null) return;
            try
            {
                while (CapturaDeAudio.Cola.TryDequeue(out var b)) { audioRaw.Write(b, 0, b.Length); audioEscrito += b.Length; }
                audioCanales = Mathf.Max(1, CapturaDeAudio.Canales);
                long esperado = (long)((Time.realtimeSinceStartup - t0) * audioTasa) * audioCanales * 2;
                long hueco = esperado - audioEscrito;
                if (hueco > audioTasa * audioCanales * 2 / 8 || (final && hueco > 0))
                {
                    hueco -= hueco % (audioCanales * 2);
                    var z = new byte[Mathf.Min((int)hueco, 4 * 1024 * 1024)];
                    for (long q = 0; q < hueco; q += z.Length) { int n = (int)Mathf.Min(z.Length, hueco - q); audioRaw.Write(z, 0, n); audioEscrito += n; }
                }
            }
            catch { }
        }

        void OnEnable() { Application.logMessageReceived += AlLog; }
        void OnDisable() { Application.logMessageReceived -= AlLog; }
        void OnDestroy() { if (activo) Parar(); if (Instancia == this) Instancia = null; }
        void OnApplicationQuit() { if (activo) Parar(); }

        void AlLog(string msg, string pila, LogType tipo)
        {
            if (!activo) return;
            if (msg.StartsWith(Prefijo)) Evento("flujo", msg.Substring(Prefijo.Length));
            else if (tipo == LogType.Exception) Evento("excepcion", msg.Length > 200 ? msg.Substring(0, 200) : msg);
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.ctrlKey.isPressed && k.shiftKey.isPressed && k.rKey.wasPressedThisFrame)
            {
                if (activo) Parar(); else Empezar("partida", 30, 0, 0, false);
            }
            if (!activo) return;
            long u0 = Stopwatch.GetTimestamp();
            try { UpdateGrabando(); } finally { tUpdate += Stopwatch.GetTimestamp() - u0; }
        }

        void UpdateGrabando()
        {
            if (errorEscritor != null) { Fin("ERROR del escritor de video: " + errorEscritor); errorEscritor = null; }
            if (conAudio) { AsegurarAudio(); VolcarAudio(false); }
            if (Time.unscaledTime >= proximoFlush) { proximoFlush = Time.unscaledTime + 1f; try { jsonl?.Flush(); } catch { } }
            if (Screen.width != pantallaW || Screen.height != pantallaH)
            {
                pantallaW = Screen.width; pantallaH = Screen.height;
                Evento("pantalla", $"{pantallaW}x{pantallaH} (el video sigue en {ancho}x{alto})");
            }
            var esc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            int hEsc = esc.GetHashCode(); if (hEsc != escenaHandle) { escenaHandle = hEsc; escenaVista = esc.name; Evento("escena", escenaVista); }
            string fase = null;
            if (OperacionDirector.Instancia != null) fase = "Operacion:" + OperacionDirector.Instancia.Fase;
            else if (MisionDirector.Instancia != null) fase = "Mision:" + MisionDirector.Instancia.Fase;
            if (fase != null && fase != faseVista) { faseVista = fase; Evento("fase", fase); }
        }

        // ------------------------------------------------------------------
        static bool ProbarNvenc(string exe)
        {
            if (nvencOk.HasValue) return nvencOk.Value;
            try
            {
                var psi = new ProcessStartInfo(exe, "-loglevel error -f lavfi -i color=c=black:s=256x256:d=0.2 -c:v h264_nvenc -f null -") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true };
                var p = Process.Start(psi); p.StandardError.ReadToEnd(); p.WaitForExit(8000);
                nvencOk = p.HasExited && p.ExitCode == 0;
            }
            catch { nvencOk = false; }
            return nvencOk.Value;
        }

        string Empezar(string nom, int f, int w, int h, bool cuadro)
        {
            if (activo) return "ya esta grabando: " + carpeta;
            string exe = BuscarFfmpeg();
            if (exe == null) return Fin("ERROR: no encuentro ffmpeg (variable SP_FFMPEG o Grabaciones/ffmpeg_ruta.txt)");
            fps = Mathf.Clamp(f, 10, 60); cuadroAcuadro = cuadro; nombre = nom;
            if (w <= 0 || h <= 0)
            {
                // Tamano real de la pantalla (misma proporcion que el Game view), con tope de 1920x1080 y sin agrandar.
                int sw = Mathf.Max(2, Screen.width), sh = Mathf.Max(2, Screen.height);
                float esc = Mathf.Min(1f, Mathf.Min(1920f / sw, 1080f / sh));
                w = Mathf.RoundToInt(sw * esc); h = Mathf.RoundToInt(sh * esc);
            }
            ancho = Mathf.Max(64, w) & ~1; alto = Mathf.Max(64, h) & ~1;
            pantallaW = Screen.width; pantallaH = Screen.height;
            string raiz = Application.isEditor ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Grabaciones")) : Path.Combine(Application.persistentDataPath, "Grabaciones");
            carpeta = Path.Combine(raiz, nom + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(carpeta);
            UltimaCarpeta = carpeta;
            encoder = ProbarNvenc(exe) ? "h264_nvenc" : "libx264";
            string codec = encoder == "h264_nvenc" ? "-c:v h264_nvenc -preset p4 -rc vbr -cq 20 -b:v 0" : "-c:v libx264 -preset ultrafast -crf 21";
            // Tiempo real: cada cuadro entra con la hora a la que se capturo (reloj) y ffmpeg arma un video de 60 fps constantes.
            // Cuadro a cuadro: los cuadros no van a tiempo real, se numeran a {fps} fps.
            string entradaArgs = cuadroAcuadro ? $"-f rawvideo -pix_fmt rgba -s {ancho}x{alto} -r {fps}" : $"-use_wallclock_as_timestamps 1 -f rawvideo -pix_fmt rgba -s {ancho}x{alto}";
            string filtro = cuadroAcuadro ? "" : $"-vf fps={FpsSalida} ";
            int gop = cuadroAcuadro ? fps : FpsSalida;
            var psi = new ProcessStartInfo(exe,
                $"-y -loglevel error {entradaArgs} -i - {filtro}{codec} -pix_fmt yuv420p -movflags +frag_keyframe+empty_moov+default_base_moof -g {gop} \"{Path.Combine(carpeta, "video.mp4")}\"")
            { UseShellExecute = false, RedirectStandardInput = true, RedirectStandardError = true, CreateNoWindow = true };
            try { ffmpeg = Process.Start(psi); entrada = ffmpeg.StandardInput.BaseStream; }
            catch (Exception e) { return Fin("ERROR al lanzar ffmpeg: " + e.Message); }
            rt = new RenderTexture(ancho, alto, 0, RenderTextureFormat.ARGB32) { name = "GrabadorRT" };
            pendientes = 0; cuadrosEscritos = 0; duplicadoPendiente = 0; capturados = 0; mayorHueco = 0; tirones = 0; tPrevCaptura = 0; duracionFinal = 0;
            while (cola.TryDequeue(out _)) { }
            escritosReales = escritosTotales = duplicados = 0; escritorTermina = false; errorEscritor = null;
            escritor = new Thread(BucleEscritor) { IsBackground = true, Name = "GrabadorEscritor" };
            escritor.Start();
            eventos.Clear(); faseVista = null; escenaVista = null;
            jsonl = new StreamWriter(Path.Combine(carpeta, "eventos.jsonl"), false, new UTF8Encoding(false));
            conAudio = !cuadroAcuadro;   // el audio en vivo solo se graba en tiempo real (en cuadro a cuadro el juego no corre a tiempo real)
            audioEscrito = 0; audioTasa = AudioSettings.outputSampleRate; audioCanales = 2;
            if (conAudio)
            {
                while (CapturaDeAudio.Cola.TryDequeue(out _)) { }
                audioRaw = new FileStream(Path.Combine(carpeta, "audio.raw"), FileMode.Create, FileAccess.Write, FileShare.Read, 1 << 20);
                CapturaDeAudio.Capturando = true;
            }
            if (cuadroAcuadro) Time.captureFramerate = fps;
            t0 = Time.realtimeSinceStartupAsDouble;
            activo = true;
            Evento("inicio", $"{ancho}x{alto} @{fps} {(cuadroAcuadro ? "cuadro a cuadro" : "tiempo real")} ({encoder}); pantalla {pantallaW}x{pantallaH}");
            StartCoroutine(Bucle());
            return Fin("GRABANDO en " + carpeta);
        }

        string Parar()
        {
            if (!activo) return Fin("no estaba grabando");
            duracionFinal = cuadroAcuadro ? cuadrosEscritos / (double)fps : Time.realtimeSinceStartupAsDouble - t0;
            Evento("fin", "");
            activo = false;
            if (cuadroAcuadro) Time.captureFramerate = 0;
            Cerrar();
            return Fin($"Parado: {duracionFinal:0.0} s, {capturados} cuadros capturados. MP4 cerrado en {carpeta}");
        }

        // Hilo escritor: saca cuadros de la cola y los manda a ffmpeg; un cuadro con 'veces' > 1 se repite (cuando el juego no llego a tiempo).
        void BucleEscritor()
        {
            byte[] ultimoCuadro = null;
            try
            {
                while (true)
                {
                    if (!cola.TryDequeue(out var it))
                    {
                        if (escritorTermina) break;
                        hayTrabajo.WaitOne(50);
                        continue;
                    }
                    if (it.datos != null)
                    {
                        if (ultimoCuadro != null) pool.Add(ultimoCuadro);
                        ultimoCuadro = it.datos;
                        escritosReales++;
                        if (it.veces > 1) duplicados += it.veces - 1;
                    }
                    else duplicados += it.veces;
                    if (ultimoCuadro == null) continue;
                    for (long i = 0; i < it.veces; i++) { entrada.Write(ultimoCuadro, 0, ultimoCuadro.Length); escritosTotales++; }
                }
                // Si faltan cuadros por la espera de lecturas pendientes, se completan repitiendo el ultimo.
                while (cuadroAcuadro && ultimoCuadro != null && escritosTotales < cuadrosEscritos) { entrada.Write(ultimoCuadro, 0, ultimoCuadro.Length); escritosTotales++; duplicados++; }
            }
            catch (Exception e) { errorEscritor = e.Message; }
        }

        void Encolar(byte[] datos, long veces)
        {
            cola.Enqueue(new Item { datos = datos, veces = veces });
            hayTrabajo.Set();
        }

        IEnumerator Bucle()
        {
            var fin = new WaitForEndOfFrame();
            double minimo = 1.0 / FpsSalida * 0.9;
            while (activo)
            {
                yield return fin;
                if (!activo) break;
                double ahora = Time.realtimeSinceStartupAsDouble - t0;
                if (cuadroAcuadro)
                {
                    while (pendientes >= 3 || cola.Count >= 12) yield return null;
                }
                else
                {
                    // Tiempo real: se captura cada cuadro del juego (hasta 60 por segundo). Si el encoder no da abasto se salta el cuadro:
                    // no hace falta repetirlo, ffmpeg estira el anterior por el tiempo real que duro.
                    if (ahora - ultimaCaptura < minimo) continue;
                    if (pendientes >= 3 || cola.Count >= 12) continue;
                }
                if (!cuadroAcuadro && capturados > 0)
                {
                    double hueco = ahora - tPrevCaptura;
                    if (hueco > mayorHueco) mayorHueco = hueco;
                    if (hueco > 0.05) tirones++;
                }
                tPrevCaptura = ahora; ultimaCaptura = ahora; capturados++;
                long a0 = Stopwatch.GetTimestamp();
                ScreenCapture.CaptureScreenshotIntoRenderTexture(rt);
                tCaptura += Stopwatch.GetTimestamp() - a0; nCaptura++;
                pendientes++;
                if (cuadroAcuadro) cuadrosEscritos++;
                AsyncGPUReadback.Request(rt, 0, TextureFormat.RGBA32, req =>
                {
                    pendientes--;
                    if (req.hasError || entrada == null) return;
                    long c0 = Stopwatch.GetTimestamp();
                    if (!pool.TryTake(out var b) || b.Length != ancho * alto * 4) b = new byte[ancho * alto * 4];
                    req.GetData<byte>().CopyTo(b);
                    Encolar(b, 1);
                    tCopia += Stopwatch.GetTimestamp() - c0; nCopia++;
                });
                if (cuadroAcuadro) { while (pendientes > 0 && activo) yield return null; }
            }
        }

        // Se cierra SIEMPRE de forma sincrona: si el usuario para el Play justo despues de parar la grabacion,
        // una corrutina no llegaria a terminar y el MP4 quedaria sin indice (inservible).
        void Cerrar()
        {
            VolcarAudio(true); CapturaDeAudio.Capturando = false;
            try { audioRaw?.Flush(); audioRaw?.Close(); } catch { }
            try { AsyncGPUReadback.WaitAllRequests(); } catch { }
            escritorTermina = true; hayTrabajo.Set();
            try { escritor?.Join(60000); } catch { }
            try { entrada.Flush(); entrada.Close(); } catch { }
            var p = ffmpeg; string err = "";
            var hilo = new Thread(() => { try { err = p.StandardError.ReadToEnd(); p.WaitForExit(60000); } catch { } });
            hilo.Start();
            hilo.Join(60000);
            try { jsonl?.Flush(); jsonl?.Close(); } catch { }
            string notaAudio = "sin audio (modo cuadro a cuadro)";
            string raw = Path.Combine(carpeta, "audio.raw");
            if (conAudio && File.Exists(raw) && new FileInfo(raw).Length > 0)
            {
                try
                {
                    string exe = BuscarFfmpeg();
                    var psi = new ProcessStartInfo(exe, $"-y -loglevel error -i \"{Path.Combine(carpeta, "video.mp4")}\" -f s16le -ar {audioTasa} -ac {audioCanales} -i \"{raw}\" -c:v copy -af apad -c:a aac -b:a 192k -t {duracionFinal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} \"{Path.Combine(carpeta, "video_con_sonido.mp4")}\"")
                    { UseShellExecute = false, RedirectStandardError = true, CreateNoWindow = true };
                    var pm = Process.Start(psi); string e2 = pm.StandardError.ReadToEnd(); pm.WaitForExit(120000);
                    notaAudio = File.Exists(Path.Combine(carpeta, "video_con_sonido.mp4")) ? $"video_con_sonido.mp4 ({audioTasa} Hz, {audioCanales} canales, audio capturado {audioEscrito / (float)(audioTasa * audioCanales * 2):0.0} s){(string.IsNullOrEmpty(e2) ? "" : " " + e2.Trim())}" : "ERROR al mezclar el audio: " + e2.Trim();
                    if (File.Exists(Path.Combine(carpeta, "video_con_sonido.mp4"))) File.Delete(raw);
                }
                catch (Exception ex) { notaAudio = "ERROR al mezclar el audio: " + ex.Message; }
            }
            string mp4 = Path.Combine(carpeta, "video.mp4");
            long peso = File.Exists(mp4) ? new FileInfo(mp4).Length : 0;
            float dur = (float)duracionFinal;
            float fpsReales = dur > 0 ? capturados / dur : 0f;
            var sb = new StringBuilder();
            sb.AppendLine($"Video: {mp4}");
            sb.AppendLine($"Duracion: {dur:0.00} s  Resolucion: {ancho}x{alto}  Salida: {(cuadroAcuadro ? fps : FpsSalida)} fps constantes  Modo: {(cuadroAcuadro ? "cuadro a cuadro" : "tiempo real")}  Encoder: {encoder}");
            sb.AppendLine($"Fluidez: {capturados} cuadros del juego capturados = {fpsReales:0.0} por segundo; tirones (>50 ms entre cuadros): {tirones}; mayor pausa: {mayorHueco * 1000:0} ms");
            double ms(long t, long n) => n > 0 ? t * 1000.0 / Stopwatch.Frequency / n : 0;
            sb.AppendLine($"Coste en el hilo del juego (ms por cuadro de video): captura {ms(tCaptura, nCaptura):0.00}, lectura/copia {ms(tCopia, nCopia):0.00}, update {ms(tUpdate, Math.Max(1, nCaptura)):0.00}");
            sb.AppendLine($"Peso: {peso / 1024f / 1024f:0.00} MB  ffmpeg: {(string.IsNullOrEmpty(err) ? "sin errores" : err.Trim())}");
            sb.AppendLine("Audio: " + notaAudio);
            sb.AppendLine("");
            sb.AppendLine("EVENTOS (tiempo del video):");
            foreach (var e in eventos) sb.AppendLine(e);
            File.WriteAllText(Path.Combine(carpeta, "resumen.txt"), sb.ToString(), new UTF8Encoding(false));
            if (rt != null) { rt.Release(); Destroy(rt); rt = null; }
            entrada = null; ffmpeg = null; escritor = null;
            Fin("LISTO: " + mp4 + $" ({peso / 1024f / 1024f:0.0} MB, {fpsReales:0} fps reales)");
        }

        void Evento(string tipo, string valor)
        {
            float t = (float)TiempoVideo;
            string linea = $"{t:0.00}s  [{tipo}] {valor}";
            eventos.Add(linea);
            try { jsonl?.WriteLine("{\"t\":" + t.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + ",\"cuadro\":" + cuadrosEscritos + ",\"tipo\":\"" + tipo + "\",\"valor\":\"" + (valor ?? "").Replace("\\", "\\\\").Replace("\"", "'").Replace("\n", " ") + "\"}"); } catch { }
        }

        static string Fin(string m) { UltimoMensaje = m; UnityEngine.Debug.Log("[GRABADOR] " + m); return m; }

        static string BuscarFfmpeg()
        {
            string e = Environment.GetEnvironmentVariable("SP_FFMPEG");
            if (!string.IsNullOrEmpty(e) && File.Exists(e)) return e;
            try
            {
                string raiz = Application.isEditor ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Grabaciones")) : Path.Combine(Application.persistentDataPath, "Grabaciones");
                string f = Path.Combine(raiz, "ffmpeg_ruta.txt");
                if (File.Exists(f)) { string r = File.ReadAllText(f).Trim(); if (File.Exists(r)) return r; }
                foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
                { try { string c = Path.Combine(dir.Trim(), "ffmpeg.exe"); if (File.Exists(c)) return c; } catch { } }
            }
            catch { }
            return null;
        }
    }
}
#endif
