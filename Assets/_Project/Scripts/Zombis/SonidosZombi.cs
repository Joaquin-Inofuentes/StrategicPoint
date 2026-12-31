using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.Zombis
{
    // Sonidos propios del modo, sintetizados (originales). Si hay una grabacion en Resources/Audio/Zombis/<id>, se usa esa.
    public static class SonidosZombi
    {
        const int Hz = 22050;
        static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

        public static float Volumen => AudioDirector.GainFor(SfxChannel.Sfx);

        static readonly Dictionary<string, string> claves = new Dictionary<string, string>();

        public static AudioClip Clip(string id)
        {
            // sub37: primero el banco propio ("Zombi_<id>", 10 variantes, eleccion por dato); lo de abajo queda como "el anterior".
            if (!claves.TryGetValue(id, out var clave)) claves[id] = clave = "Zombi_" + id;
            var propio = SP.Sonido.SonidosPropios.Clip(clave);
            if (propio != null) return propio;
            if (cache.TryGetValue(id, out var c) && c != null) return c;
            c = RecursosCache.Cargar<AudioClip>("Audio/Zombis/" + id);
            if (c == null) c = Sintetizar(id);
            cache[id] = c;
            return c;
        }

        static float Seno(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);

        static AudioClip Sintetizar(string id)
        {
            var ruido = new System.Random(id.Length * 977 + id[0]);
            float R() => (float)ruido.NextDouble() * 2f - 1f;
            Func<float, float> f;
            float seg;
            switch (id)
            {
                case "zumbido": seg = 2f; f = t => (Seno(196f, t) + 0.5f * Seno(293.5f, t) + 0.25f * Seno(523f, t)) * (0.25f + 0.1f * Seno(1f, t)); break;
                case "grito": seg = 1.8f; f = t => (Seno(520f + 260f * Seno(5f, t), t) * 0.6f + R() * 0.2f) * Mathf.Clamp01(t * 6f) * Mathf.Clamp01((1.8f - t) * 2f); break;
                case "cable": seg = 0.5f; f = t => (R() * 0.4f + Seno(1400f - 1800f * t, t) * 0.5f) * (1f - t * 2f); break;
                case "chispa": seg = 0.4f; f = t => R() * (((int)(t * 60f) % 3 == 0) ? 0.8f : 0.1f) * (1f - t * 2.5f); break;
                case "energia": seg = 1.6f; f = t => (Seno(55f + 60f * t, t) * 0.6f + Seno(110f + 120f * t, t) * 0.3f) * Mathf.Clamp01((1.6f - t) * 2f); break;
                case "alarma": seg = 1f; f = t => Seno(t % 0.5f < 0.25f ? 880f : 660f, t) * 0.35f; break;
                case "puerta": seg = 1f; f = t => (R() * 0.25f + Seno(72f, t) * 0.5f) * (((int)(t * 18f) % 2 == 0) ? 1f : 0.4f) * (1f - t); break;
                case "clic": seg = 0.08f; f = t => R() * 0.5f * (1f - t / 0.08f); break;
                case "gemido": seg = 0.9f; f = t => (Seno(130f - 40f * t, t) + 0.6f * Seno(197f - 70f * t, t) + R() * 0.3f) * 0.3f * Mathf.Sin(Mathf.PI * t / 0.9f); break;
                case "caida": seg = 0.6f; f = t => (Seno(90f - 80f * t, t) * 0.8f + R() * 0.2f) * (1f - t / 0.6f); break;
                case "reanimar": seg = 0.7f; f = t => Seno(330f + 440f * t, t) * 0.4f * Mathf.Sin(Mathf.PI * t / 0.7f); break;
                case "salto": seg = 0.5f; f = t => (Seno(300f + 900f * t, t) * 0.4f + R() * 0.25f) * (1f - t * 2f); break;
                case "revienta": seg = 0.9f; f = t => (R() * 0.6f + Seno(60f - 30f * t, t) * 0.5f) * (1f - t / 0.9f); break;
                case "sirena": seg = 3f; f = t => Seno(500f + 180f * Seno(1f / 3f, t), t) * 0.35f; break;
                case "viento": seg = 4f; float a = 0f; f = t => { a = Mathf.Lerp(a, R(), 0.03f); return a * (0.8f + 0.4f * Seno(0.25f, t)); }; break;
                default: seg = 0.15f; f = t => R() * 0.3f * (1f - t / 0.15f); break;
            }
            var datos = new float[(int)(seg * Hz)];
            for (int i = 0; i < datos.Length; i++) datos[i] = Mathf.Clamp(f(i / (float)Hz), -1f, 1f);
            var clip = AudioClip.Create("zombi_" + id, datos.Length, 1, Hz, false);
            clip.SetData(datos, 0);
            return clip;
        }
    }
}
