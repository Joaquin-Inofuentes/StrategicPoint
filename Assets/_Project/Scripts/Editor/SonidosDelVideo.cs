using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Core;
using SP.Mensajeria;
using SP.Presentation;

namespace SP.EditorTools
{
    // Anota cada sonido que el juego pide mientras se graba (en batch AudioRenderer da silencio) en sonidos.tsv:
    // cuadro, archivo, volumen, tono, bucle, cuadro final (-1 = hasta el final). Los clips sin archivo propio se exportan a .wav.
    // Fuentes: las voces del AudioDirector (gancho EscuchaDeAudio), los PlayOneShot del bus y, mirando cada cuadro, el resto.
    public sealed class SonidosDelVideo : IDisposable
    {
        const float VolumenDeMusica = 0.12f;
        const string Musica = "Assets/_Project/Resources/Audio/Usuario/calma1-loop.ogg";

        sealed class Nota { public int Cuadro, Fin = -1; public string Archivo; public float Volumen, Tono; public bool Bucle; }

        readonly List<Nota> notas = new List<Nota>();
        readonly Dictionary<AudioSource, (AudioClip clip, int muestra, Nota nota)> sonando = new Dictionary<AudioSource, (AudioClip, int, Nota)>();
        readonly Dictionary<AudioClip, string> archivos = new Dictionary<AudioClip, string>();
        readonly string clips, destino;
        readonly IDisposable enFuente;
        int ultimo = -1;

        public SonidosDelVideo(string raiz, string parte)
        {
            clips = Path.GetFullPath(Path.Combine(raiz, "clips"));
            destino = Path.Combine(raiz, parte, "sonidos.tsv");
            Directory.CreateDirectory(clips);
            if (File.Exists(Musica)) notas.Add(new Nota { Archivo = Path.GetFullPath(Musica), Volumen = VolumenDeMusica, Tono = 1f, Bucle = true });
            else Debug.LogWarning("[SonidosDelVideo] no esta la musica " + Musica);
            EscuchaDeAudio.Sono = s => Anotar(s.clip, Ganancia(s), s.pitch);
            enFuente = EventBus.Instance.Subscribe<GolpeEnFuente>(e => { if (e.Fuente != null) Anotar(e.Clip, e.Volumen * Ganancia(e.Fuente), e.Fuente.pitch); });
        }

        Nota Anotar(AudioClip clip, float volumen, float tono, bool bucle = false)
        {
            if (clip == null || volumen <= 0.005f) return null;
            var archivo = Archivo(clip);
            if (archivo == null) return null;
            var n = new Nota { Cuadro = GrabadorDeJuego.Numero, Archivo = archivo, Volumen = volumen, Tono = tono, Bucle = bucle };
            notas.Add(n);
            return n;
        }

        static float Ganancia(AudioSource s)
        {
            if (s.mute) return 0f;
            var camara = CamaraPrincipal.Actual;
            if (s.spatialBlend <= 0f || camara == null) return s.volume;
            var perfil = new PerfilEspacial(s.minDistance, s.maxDistance, s.rolloffMode);
            float lejos = AudioDirector.Attenuation(Vector3.Distance(camara.transform.position, s.transform.position), perfil);
            return s.volume * Mathf.Lerp(1f, lejos, s.spatialBlend);
        }

        // La musica de la partida no entra por aca: ya va una sola, pareja y baja, desde el cuadro 0.
        static bool EsMusica(AudioClip c)
        {
            var ruta = AssetDatabase.GetAssetPath(c);
            return c.name.StartsWith("Musica", StringComparison.Ordinal) || ruta.Contains("/Audio/Usuario/") || ruta.Contains("/Audio/Music/Calm");
        }

        // Una vez por cuadro del juego: lo que suena fuera del director (voces de orden, ambiente, sonidos temporales).
        public void Cuadro()
        {
            if (ultimo == Time.frameCount) return;
            ultimo = Time.frameCount;
            var vistos = new HashSet<AudioSource>();
            foreach (var s in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude))
            {
                if (!s.isPlaying || s.clip == null || s.name.StartsWith("Voice_") || s.name.StartsWith("UiVoice_") || EsMusica(s.clip)) continue;
                vistos.Add(s);
                bool estaba = sonando.TryGetValue(s, out var a) && a.clip == s.clip && (s.loop || s.timeSamples >= a.muestra);
                if (estaba && (a.nota != null || !s.loop)) { sonando[s] = (s.clip, s.timeSamples, a.nota); continue; }
                Cortar(s);
                sonando[s] = (s.clip, s.timeSamples, Anotar(s.clip, Ganancia(s), s.pitch, s.loop));
            }
            foreach (var s in sonando.Keys.Where(k => !vistos.Contains(k)).ToArray()) { Cortar(s); sonando.Remove(s); }
        }

        void Cortar(AudioSource s)
        {
            if (sonando.TryGetValue(s, out var a) && a.nota != null && a.nota.Bucle) a.nota.Fin = GrabadorDeJuego.Numero;
        }

        string Archivo(AudioClip clip)
        {
            if (archivos.TryGetValue(clip, out var ya)) return ya;
            var ruta = AssetDatabase.GetAssetPath(clip);
            if (!string.IsNullOrEmpty(ruta) && File.Exists(ruta)) return archivos[clip] = Path.GetFullPath(ruta);
            var datos = new float[clip.samples * clip.channels];
            if (datos.Length == 0 || !clip.GetData(datos, 0)) { Debug.LogWarning("[SonidosDelVideo] sin muestras: " + clip.name); return archivos[clip] = null; }
            var wav = Path.Combine(clips, $"{archivos.Count:000}_{string.Join("_", clip.name.Split(Path.GetInvalidFileNameChars()))}.wav");
            EscribirWav(wav, datos, clip.channels, clip.frequency);
            return archivos[clip] = wav;
        }

        static void EscribirWav(string ruta, float[] datos, int canales, int hz)
        {
            using (var w = new BinaryWriter(File.Create(ruta)))
            {
                int bytes = datos.Length * 2;
                w.Write("RIFF".ToCharArray()); w.Write(36 + bytes); w.Write("WAVEfmt ".ToCharArray()); w.Write(16);
                w.Write((short)1); w.Write((short)canales); w.Write(hz); w.Write(hz * canales * 2); w.Write((short)(canales * 2)); w.Write((short)16);
                w.Write("data".ToCharArray()); w.Write(bytes);
                foreach (var v in datos) w.Write((short)(Mathf.Clamp(v, -1f, 1f) * 32767f));
            }
        }

        public void Dispose()
        {
            EscuchaDeAudio.Sono = null;
            enFuente.Dispose();
            var ci = CultureInfo.InvariantCulture;
            File.WriteAllLines(destino, notas.Select(n => string.Join("\t", n.Cuadro.ToString(ci), n.Archivo, n.Volumen.ToString("0.###", ci),
                n.Tono.ToString("0.###", ci), n.Bucle ? "1" : "0", n.Fin.ToString(ci))));
            Debug.Log($"[SonidosDelVideo] {destino}: {notas.Count} sonidos");
        }
    }
}
