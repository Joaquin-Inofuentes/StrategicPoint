using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.Sonido
{
    // Fase 4 (H): voz para lo que antes era solo texto. Cada frase fija tiene su clip en Resources/Audio/Voces, con nombre sacado
    // del propio texto (Clave), asi que quien muestra el texto solo llama Decir(texto). Sin clip no pasa nada.
    // Se generan con Tools/Sonido/generar_voces.py; si cambia un texto, hay que volver a correrlo.
    public static class VocesGrabadas
    {
        public const int Aviso = 1, Historia = 2;
        public const string Carpeta = "Audio/Voces/";
        public const int Ordenes = 6;
        public const float SegundosSinRepetir = 8f, SegundosEntreOrdenes = 1.2f;

        static readonly Dictionary<string, float> dichas = new Dictionary<string, float>();
        static AudioSource fuente;
        static int prioridad, turno;
        static float ultimaOrden = -10f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { dichas.Clear(); fuente = null; prioridad = 0; turno = 0; ultimaOrden = -10f; }

        // FNV-1a de 32 bits sobre letras y numeros en minuscula (igual que clave() del generador): la puntuacion no importa.
        public static string Clave(string texto)
        {
            uint h = 2166136261;
            var util = new System.Text.StringBuilder();
            foreach (char c in texto.ToLowerInvariant()) if (char.IsLetterOrDigit(c)) util.Append(c);
            foreach (byte b in System.Text.Encoding.UTF8.GetBytes(util.ToString())) h = (h ^ b) * 16777619;
            return "v_" + h.ToString("x8");
        }

        public static AudioClip Clip(string texto) => string.IsNullOrEmpty(texto) ? null : RecursosCache.Cargar<AudioClip>(Carpeta + Clave(texto));

        // Devuelve lo que dura la voz que arranco (0 = no sono).
        public static float Decir(string texto, int nivel = Aviso)
        {
            if (!Application.isPlaying || string.IsNullOrEmpty(texto)) return 0f;
            if (dichas.TryGetValue(texto, out var t) && Time.unscaledTime - t < SegundosSinRepetir) return 0f;
            float dura = Sonar(Clip(texto), nivel);
            if (dura > 0f) dichas[texto] = Time.unscaledTime;
            return dura;
        }

        // Una sola voz a la vez: un aviso no pisa a la historia.
        public static float Sonar(AudioClip clip, int nivel)
        {
            if (!Application.isPlaying || clip == null) return 0f;
            if (fuente == null)
            {
                var go = new GameObject("VocesGrabadas");
                Object.DontDestroyOnLoad(go);
                fuente = go.AddComponent<AudioSource>();
                fuente.playOnAwake = false; fuente.spatialBlend = 0f;
            }
            if (fuente.isPlaying && nivel < prioridad) return 0f;
            float volumen = AudioDirector.GainFor(SfxChannel.Voice);
            if (volumen <= 0f) return 0f;
            fuente.Stop();
            prioridad = nivel;
            fuente.clip = clip; fuente.volume = volumen;
            fuente.Play();
            AudioTotal.Radio(fuente, clip.length);
            return clip.length;
        }

        public static void Callar() { if (fuente != null) fuente.Stop(); }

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
}
