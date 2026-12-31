using System.Collections.Generic;
using UnityEngine;
using SP.Presentation;

namespace SP.Historia
{
    // Chasquido de radio y "voz" de teletipo sintetizados. Si existe Resources/Audio/Historia/<id>, se usa esa voz grabada.
    public static class SonidoDeRadio
    {
        static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => cache.Clear();

        static AudioClip Crear(string id, float segundos, System.Func<float, System.Random, float> onda)
        {
            if (cache.TryGetValue(id, out var c) && c != null) return c;
            const int hz = 22050;
            var datos = new float[Mathf.CeilToInt(segundos * hz)];
            var azar = new System.Random(id.GetHashCode());
            for (int i = 0; i < datos.Length; i++)
            {
                float t = i / (float)hz, borde = Mathf.Clamp01(Mathf.Min(t, segundos - t) / 0.006f);
                datos[i] = Mathf.Clamp(onda(t, azar), -1f, 1f) * borde;
            }
            c = AudioClip.Create(id, datos.Length, 1, hz, false);
            c.hideFlags = HideFlags.HideAndDontSave;
            c.SetData(datos, 0);
            cache[id] = c;
            return c;
        }

        public static AudioClip Chasquido() => Crear("radio_chasquido", 0.22f, (t, a) =>
            ((float)a.NextDouble() - 0.5f) * 0.35f * (t < 0.14f ? 1f : 0.2f) + (t > 0.14f ? Mathf.Sin(t * 2f * Mathf.PI * 1250f) * 0.18f : 0f));

        static float conVozHasta;
        static AudioClip silencio;

        // Con la voz grabada sonando, el tecleo del subtitulo se calla.
        public static void CallarLetras(float segundos) => conVozHasta = Time.unscaledTime + segundos;

        public static AudioClip Letra(Quien q)
        {
            if (Time.unscaledTime < conVozHasta) return silencio != null ? silencio : silencio = AudioClip.Create("letra_muda", 64, 1, 22050, false);
            float tono = q == Quien.Aldana ? 150f : q == Quien.Vega ? 190f : q == Quien.Kes ? 300f : q == Quien.Doc ? 340f : q == Quien.Tadeo ? 260f : 115f;
            return Crear("letra_" + q, 0.045f, (t, a) => (Mathf.Sin(t * 2f * Mathf.PI * tono) + 0.4f * Mathf.Sin(t * 2f * Mathf.PI * tono * 2.01f)) * 0.16f);
        }

        public static float Volumen => AudioDirector.GainFor(SfxChannel.Voice);
    }
}
