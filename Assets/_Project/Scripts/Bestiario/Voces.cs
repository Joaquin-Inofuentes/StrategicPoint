using System.Collections.Generic;
using SP.Zombis;
using UnityEngine;

namespace SP.Bestiario
{
    // Voz sintetizada (original) de cada tipo: el timbre lo da la familia y la altura el tipo. 0 = llamado, 1 = aviso de ataque, 2 = muerte.
    public static class Voces
    {
        const int Hz = 22050;
        static readonly Dictionary<int, AudioClip> cache = new Dictionary<int, AudioClip>();
        //                                 Encorvado Coloso Zancas Rastrero Sabueso Arana Gusano Bola Medusa Avispon Raigon Jorobado Cabezon Centauro
        static readonly float[] Tono =   { 150f,     62f,   320f,  110f,    240f,   520f, 90f,   75f, 410f,  210f,   130f,  95f,     380f,   170f };
        static readonly float[] Aspero = { 0.25f,    0.35f, 0.1f,  0.45f,   0.3f,   0.6f, 0.5f,  0.55f, 0.05f, 0.15f, 0.4f, 0.3f,   0.08f,  0.22f };
        static readonly float[] Vibra =  { 5f,       3f,    9f,    7f,      14f,    28f,  4f,    11f, 2f,    60f,    1.5f,  6f,      8f,     12f };

        public static float Altura(FichaDeEnemigo f) => f.Tono;
        public static float TonoDeFamilia(FichaDeEnemigo f) => Tono[(int)f.Silueta] * (1f + 0.085f * (f.Indice % 8));

        // Un arreglo de trabajo por momento (cada uno dura lo suyo): SetData copia, y sintetizar en plena ola pedia decenas de KB.
        static readonly float[][] muestras = new float[3][];

        public static AudioClip Clip(FichaDeEnemigo f, int momento)
        {
            int clave = f.Indice * 3 + momento;
            if (cache.TryGetValue(clave, out var c) && c != null) return c;
            int s = (int)f.Silueta;
            float base_ = Altura(f), seg = momento == 0 ? 0.7f : momento == 1 ? 0.55f : 0.9f;
            var azar = new System.Random(clave * 31 + 5);
            var datos = muestras[momento] ?? (muestras[momento] = new float[(int)(seg * Hz)]);
            float fase = 0f, ruido = 0f;
            for (int i = 0; i < datos.Length; i++)
            {
                float t = i / (float)Hz, k = t / seg;
                float giro = momento == 1 ? 1f + 0.8f * k : momento == 2 ? 1.1f - 0.7f * k : 1f;
                fase += base_ * giro * (1f + 0.05f * Mathf.Sin(2f * Mathf.PI * Vibra[s] * t)) / Hz;
                ruido = Mathf.Lerp(ruido, (float)azar.NextDouble() * 2f - 1f, 0.35f);
                float onda = Mathf.Sin(2f * Mathf.PI * fase) + 0.45f * Mathf.Sin(2f * Mathf.PI * fase * (1.5f + 0.25f * (f.Indice % 3)));
                float sobre = Mathf.Sin(Mathf.PI * Mathf.Clamp01(k)) * (momento == 0 ? 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * (2 + f.Indice % 4) * k) : 1f);
                datos[i] = Mathf.Clamp((onda * (1f - Aspero[s]) + ruido * Aspero[s] * 2f) * 0.3f * sobre, -1f, 1f);
            }
            var clip = AudioClip.Create("bestia_" + f.Id + "_" + momento, datos.Length, 1, Hz, false);
            clip.SetData(datos, 0);
            return cache[clave] = clip;
        }

        // A02-16: las voces salen de un grupo fijo de fuentes que se turnan (PlayClipAtPoint creaba y destruia un objeto por cada voz).
        public const int Fuentes = 16;
        static readonly AudioSource[] fuentes = new AudioSource[Fuentes];
        static int turno;

        public static void Sonar(FichaDeEnemigo f, int momento, Vector3 donde, float volumen = 0.7f)
        {
            if (!Application.isPlaying) return;
            int elegida = turno;
            for (int k = 0; k < Fuentes; k++)   // una libre, si hay; si no, se pisa la mas vieja
            {
                int i = (turno + k) % Fuentes;
                if (fuentes[i] == null || !fuentes[i].isPlaying) { elegida = i; break; }
            }
            turno = (elegida + 1) % Fuentes;
            var s = fuentes[elegida];
            if (s == null)
            {
                var go = new GameObject("VozDeBestia");
                Object.DontDestroyOnLoad(go);
                s = fuentes[elegida] = go.AddComponent<AudioSource>();
                s.playOnAwake = false; s.spatialBlend = 1f;
            }
            s.transform.position = donde;
            s.clip = Clip(f, momento);
            s.volume = volumen * SonidosZombi.Volumen;
            s.Play();
            SP.Sonido.EntornoSonoro.Acompanar(s.clip, donde, s.volume, s.minDistance, s.maxDistance, s.rolloffMode);
        }
    }
}
