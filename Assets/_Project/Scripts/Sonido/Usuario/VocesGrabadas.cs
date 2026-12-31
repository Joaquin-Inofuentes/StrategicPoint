using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.Sonido
{
    // Fase 4 (H): voz para lo que antes era solo texto. Cada frase fija tiene su clip en Resources/Audio/Voces, con nombre sacado
    // del propio texto (Clave), asi que quien muestra el texto solo llama Decir(texto). Los textos armados en el momento usan la
    // frase generica de Audio/Voces/genericas. Sin clip no pasa nada. Se generan con Tools/Sonido/generar_voces.py.
    // Suena una sola voz a la vez y el dialogo gana: aviso < guia (tutorial) < historia (dialogo, radio, diario).
    public static class VocesGrabadas
    {
        public const int Aviso = 1, Guia = 2, Historia = 3;
        public const string Carpeta = "Audio/Voces/";
        public const int Ordenes = 6;
        public const float SegundosSinRepetir = 8f, SegundosEntreOrdenes = 1.2f;

        static readonly Dictionary<string, float> dichas = new Dictionary<string, float>();
        static readonly Queue<AudioClip> cola = new Queue<AudioClip>();
        static List<(Regex, string)> genericas;
        static AudioSource fuente;
        static AudioClip guiaPendiente;
        static int prioridad, turno;
        static float ultimaOrden = -10f, dialogoHasta;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            dichas.Clear(); cola.Clear(); genericas = null; fuente = null; guiaPendiente = null;
            prioridad = 0; turno = 0; ultimaOrden = -10f; dialogoHasta = 0f;
        }

        // FNV-1a de 32 bits sobre letras y numeros en minuscula (igual que clave() del generador): la puntuacion no importa.
        public static string Clave(string texto)
        {
            uint h = 2166136261;
            var util = new System.Text.StringBuilder();
            foreach (char c in texto.ToLowerInvariant()) if (char.IsLetterOrDigit(c)) util.Append(c);
            foreach (byte b in System.Text.Encoding.UTF8.GetBytes(util.ToString())) h = (h ^ b) * 16777619;
            return "v_" + h.ToString("x8");
        }

        // La frase sin nombres ni numeros para un texto armado (null = no hay).
        public static string Generica(string texto)
        {
            if (genericas == null)
            {
                genericas = new List<(Regex, string)>();
                var t = RecursosCache.Cargar<TextAsset>(Carpeta + "genericas");
                if (t != null)
                    foreach (var linea in t.text.Split('\n'))
                    {
                        var p = linea.TrimEnd('\r').Split('\t');
                        if (p.Length == 2 && linea[0] != '#') genericas.Add((new Regex(p[0]), p[1]));
                    }
            }
            var una = texto.Replace('\n', ' ');
            foreach (var (patron, frase) in genericas) if (patron.IsMatch(una)) return frase;
            return null;
        }

        public static AudioClip Clip(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return null;
            var c = RecursosCache.Cargar<AudioClip>(Carpeta + Clave(texto));
            if (c != null) return c;
            var g = Generica(texto);
            return g == null ? null : RecursosCache.Cargar<AudioClip>(Carpeta + Clave(g));
        }

        // Devuelve lo que dura la voz que arranco (0 = no sono).
        public static float Decir(string texto, int nivel = Aviso)
        {
            if (!Application.isPlaying) return 0f;
            var clip = Clip(texto);
            if (clip == null) return 0f;
            if (dichas.TryGetValue(clip.name, out var t) && Time.unscaledTime - t < SegundosSinRepetir) return 0f;
            float dura = Sonar(clip, nivel);
            if (dura > 0f || nivel == Guia) dichas[clip.name] = Time.unscaledTime;
            return dura;
        }

        // Si no puede sonar ya: la guia queda esperando (la ultima pedida) y el aviso se pierde.
        public static float Sonar(AudioClip clip, int nivel)
        {
            if (!Application.isPlaying || clip == null) return 0f;
            var a = Fuente();
            if (nivel < Historia && Time.unscaledTime < dialogoHasta || a.isPlaying && nivel < prioridad)
            {
                if (nivel == Guia) guiaPendiente = clip;
                return 0f;
            }
            float volumen = AudioDirector.GainFor(SfxChannel.Voice);
            if (volumen <= 0f) return 0f;
            a.Stop();
            cola.Clear();
            if (nivel >= Guia) guiaPendiente = null;
            prioridad = nivel;
            a.clip = clip; a.volume = volumen;
            a.Play();
            AudioTotal.Radio(a, clip.length);
            return clip.length;
        }

        // Varias paginas seguidas (diario, fichas): arranca ya y sigue con la proxima al terminar cada una.
        public static void Leer(params string[] textos)
        {
            Callar();
            if (!Application.isPlaying) return;
            var clips = new List<AudioClip>();
            foreach (var t in textos) { var c = Clip(t); if (c != null) clips.Add(c); }
            if (clips.Count == 0) return;
            Sonar(clips[0], Historia);
            for (int i = 1; i < clips.Count; i++) cola.Enqueue(clips[i]);
        }

        // Un dialogo que suena por su propia fuente (escena de historia, cinematica): nada de aqui le habla encima.
        public static void DialogoAfuera(float segundos)
        {
            if (!Application.isPlaying) return;
            dialogoHasta = Mathf.Max(dialogoHasta, Time.unscaledTime + segundos);
            if (fuente != null && fuente.isPlaying && prioridad < Historia)
            {
                if (prioridad == Guia) guiaPendiente = fuente.clip;
                fuente.Stop();
            }
        }

        public static void Callar()
        {
            cola.Clear(); guiaPendiente = null; dialogoHasta = 0f;
            if (fuente != null) fuente.Stop();
        }

        static AudioSource Fuente()
        {
            if (fuente != null) return fuente;
            var go = new GameObject("VocesGrabadas");
            Object.DontDestroyOnLoad(go);
            fuente = go.AddComponent<AudioSource>();
            fuente.playOnAwake = false; fuente.spatialBlend = 0f;
            go.AddComponent<SeguidorDeVoces>();
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += (e, m) => Callar();
            return fuente;
        }

        internal static void Seguir()
        {
            if (fuente == null || fuente.isPlaying || AudioListener.pause || !Application.isFocused) return;
            if (cola.Count > 0)
            {
                var c = cola.Dequeue();
                fuente.clip = c; fuente.Play();
                AudioTotal.Radio(fuente, c.length);
            }
            else if (guiaPendiente != null && Time.unscaledTime >= dialogoHasta)
            {
                var c = guiaPendiente; guiaPendiente = null;
                Sonar(c, Guia);
            }
        }

        // Acuse de una orden en castellano (reemplaza al grito en ingles). false = no hay clips: suena el de antes.
        public static bool Orden()
        {
            if (!Application.isPlaying) return false;
            var clip = RecursosCache.Cargar<AudioClip>(Carpeta + "orden_" + (turno % Ordenes + 1));
            if (clip == null) return false;
            if (Time.unscaledTime - ultimaOrden < SegundosEntreOrdenes) return true;
            if (Sonar(clip, Aviso) > 0f) { ultimaOrden = Time.unscaledTime; turno++; }
            return true;
        }
    }

    public sealed class SeguidorDeVoces : MonoBehaviour
    {
        void Update() => VocesGrabadas.Seguir();
    }
}
