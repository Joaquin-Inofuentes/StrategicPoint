using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Sonido
{
    // Todo el audio de SP.Sonido se sintetiza aca (original, determinista): nada descargado.
    public static class SintesisTotal
    {
        public const int Hz = 22050;
        public const float Pico = 0.8f;          // -1,9 dBFS; el techo exigido es -1 dBFS (0,891)
        public const float PicoDeLecho = 0.12f;  // los lechos quedan muy por debajo del resto

        static readonly Dictionary<SonidoTotal, AudioClip> cache = new Dictionary<SonidoTotal, AudioClip>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => cache.Clear();

        public static AudioClip Clip(SonidoTotal s)
        {
            // sub37: primero el banco propio (10 variantes por sonido, eleccion por dato); la sintesis de abajo es "el anterior".
            var propio = SonidosPropios.Clip(SonidosPropios.ClaveDe(s));
            if (propio != null) return propio;
            if (cache.TryGetValue(s, out var c) && c != null) return c;
            var d = Muestras(s);
            c = AudioClip.Create("tot_" + s, d.Length, 1, Hz, false);
            c.SetData(d, 0);
            return cache[s] = c;
        }

        // ------------------------------------------------------------ piezas
        static float S(float f, float t) => Mathf.Sin(2f * Mathf.PI * f * t);
        static float Cuadrada(float f, float t) => Mathf.Repeat(f * t, 1f) < 0.5f ? 0.6f : -0.6f;
        static float Sierra(float f, float t) => Mathf.Repeat(f * t, 1f) * 1.2f - 0.6f;
        static float Env(float t, float dur, float ataque, float caida) => Mathf.Clamp01(t / ataque) * Mathf.Exp(-caida * t) * Mathf.Clamp01((dur - t) / 0.02f);

        sealed class Ruido
        {
            readonly System.Random azar; float y;
            public Ruido(int semilla) => azar = new System.Random(semilla);
            public float Blanco() => (float)azar.NextDouble() * 2f - 1f;
            public float Grave(float k) { y += (Blanco() - y) * k; return y; }
        }

        // Barrido con la fase acumulada (sin clics).
        static float[] Barrido(float dur, float f0, float f1, float caida, float ataque = 0.008f, float armonico = 0.2f)
        {
            var d = new float[(int)(dur * Hz)];
            float fase = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Hz;
                fase += Mathf.Lerp(f0, f1, t / dur) / Hz;
                d[i] = (S(1f, fase) + armonico * S(2f, fase)) * Env(t, dur, ataque, caida);
            }
            return d;
        }

        static float[] Onda(float dur, Func<float, float> f)
        {
            var d = new float[(int)(dur * Hz)];
            for (int i = 0; i < d.Length; i++) d[i] = f(i / (float)Hz);
            return d;
        }

        // Notas una tras otra; la ultima se deja sonar.
        static float[] Notas(float paso, float cola, float caida, Func<float, float, float> timbre, params float[] notas)
        {
            float dur = paso * (notas.Length - 1) + cola;
            var d = new float[(int)(dur * Hz)];
            for (int k = 0; k < notas.Length; k++)
                for (int i = (int)(k * paso * Hz); i < d.Length; i++)
                {
                    float t = i / (float)Hz - k * paso;
                    d[i] += timbre(notas[k], t) * Env(t, dur - k * paso, 0.006f, caida);
                }
            return d;
        }

        static float Campana(float f, float t) => S(f, t) + 0.4f * S(f * 2.76f, t) + 0.15f * S(f * 5.4f, t);
        static float Metal(float f, float t) => S(f, t) + 0.5f * S(f * 2f, t) + 0.25f * S(f * 3f, t);

        // Cuatro acordes de 4 s (16,5 s con la cola del cruce); 'pulso' = notas sueltas por segundo.
        static float[] Tema(float[] raices, bool[] mayor, float pulso) => Onda(16.5f, t =>
        {
            int k = (int)(t / 4f) % raices.Length;
            float en = t % 4f, f = raices[k], tercera = f * (mayor[k] ? 1.26f : 1.189f), quinta = f * 1.498f;
            float colchon = (S(f, t) + 0.7f * S(tercera, t) + 0.6f * S(quinta, t) + 0.25f * S(f * 2.003f, t)) * Mathf.Clamp01(en * 1.6f) * Mathf.Clamp01((4f - en) * 1.6f);
            int n = (int)(en * pulso);
            float nota = (n % 3 == 0 ? f : n % 3 == 1 ? quinta : tercera) * 2f, desde = en - n / pulso;
            return colchon * 0.4f + S(nota, desde) * 0.5f * Mathf.Clamp01(desde * 80f) * Mathf.Exp(-3.5f * desde);
        });

        public static float[] Muestras(SonidoTotal s)
        {
            var r = new Ruido(1000 + (int)s * 37);
            float[] d;
            switch (s)
            {
                // Sirena grave que sube y baja despacio.
                case SonidoTotal.AvisoTornado:
                {
                    float fase = 0f;
                    d = Onda(2.6f, t => { fase += (330f + 190f * (0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * t / 1.3f))) / Hz;
                        return (S(1f, fase) + 0.3f * S(2f, fase)) * Mathf.Clamp01(t * 8f) * Mathf.Clamp01((2.6f - t) * 6f); });
                    break;
                }
                // Tres golpes de viento (ruido ancho), sin tono.
                case SonidoTotal.AvisoHuracan:
                    d = Onda(2.9f, t => { float g = t % 1f; return (r.Grave(0.55f) * 1.6f) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(g / 0.75f)) * (0.6f + 0.4f * t / 2.9f); });
                    break;
                // Pitidos agudos y rapidos: "te estan marcando".
                case SonidoTotal.AvisoHelicoptero:
                    d = Onda(1.1f, t => Cuadrada(1760f, t) * (t % 0.14f < 0.07f ? 1f : 0f) * Mathf.Clamp01((1.1f - t) * 20f));
                    break;
                // Dos toques secos.
                case SonidoTotal.AvisoEnemigo:
                    d = Onda(0.42f, t => { float g = t < 0.2f ? t : t - 0.2f; return (Sierra(690f, t) + 0.5f * Sierra(1035f, t)) * Mathf.Clamp01(g * 200f) * Mathf.Exp(-22f * g); });
                    break;
                // Silbido que sube.
                case SonidoTotal.AvisoCohete: d = Barrido(0.75f, 900f, 2900f, 0.2f, 0.05f, 0.05f); break;

                case SonidoTotal.HabProyectil: d = Barrido(0.3f, 950f, 300f, 7f); break;
                case SonidoTotal.HabZona: d = Onda(0.55f, t => (r.Grave(0.2f) * 1.8f + 0.6f * S(150f - 90f * t, t)) * Env(t, 0.55f, 0.03f, 4f)); break;
                case SonidoTotal.HabSalto: d = Onda(0.24f, t => r.Grave(0.1f + 2.5f * t) * Mathf.Sin(Mathf.PI * t / 0.24f)); break;
                case SonidoTotal.HabMejora: d = Notas(0.08f, 0.3f, 7f, Metal, 440f, 554f, 659f); break;
                case SonidoTotal.HabZonaPropia: d = Onda(0.6f, t => (S(95f - 60f * t, t) + 0.5f * r.Grave(0.08f) * 3f) * Env(t, 0.6f, 0.005f, 5f)); break;
                case SonidoTotal.HabSobreEnemigo: d = Onda(0.22f, t => (r.Blanco() * 0.5f * Mathf.Exp(-40f * t) + Metal(1250f, t) * Mathf.Exp(-18f * t)) * Env(t, 0.22f, 0.002f, 0f)); break;
                case SonidoTotal.HabCurar: d = Notas(0.11f, 0.32f, 6f, (f, t) => S(f, t) + 0.2f * S(f * 2f, t), 659f, 880f, 1109f); break;
                case SonidoTotal.HabTorreta: d = Onda(0.42f, t => (Cuadrada(t < 0.2f ? 180f : 260f, t) + r.Blanco() * 0.3f * Mathf.Exp(-30f * (t % 0.2f))) * Env(t, 0.42f, 0.004f, 3f)); break;
                case SonidoTotal.HabTrampa: d = Onda(0.2f, t => (Metal(2100f, t) + r.Blanco()) * Mathf.Exp(-35f * (t % 0.09f)) * Env(t, 0.2f, 0.001f, 4f)); break;
                case SonidoTotal.HabDefinitiva: d = Onda(1f, t => (Sierra(110f, t) + Sierra(165.5f, t) + r.Grave(0.05f) * 2f) * Env(t, 1f, 0.25f, 1.8f)); break;
                case SonidoTotal.HabCanje: d = Onda(0.4f, t => (S(400f + 900f * t, t) + S(1300f - 900f * t, t)) * Env(t, 0.4f, 0.01f, 3f)); break;
                case SonidoTotal.HabBarrera: d = Onda(0.5f, t => (Metal(130f, t) + r.Grave(0.3f) * Mathf.Exp(-12f * t)) * Env(t, 0.5f, 0.003f, 5f)); break;
                case SonidoTotal.HabTren: d = Onda(1.1f, t => (Sierra(196f, t) + Sierra(247f, t)) * Mathf.Clamp01(t * 12f) * Mathf.Clamp01((1.1f - t) * 8f)); break;
                case SonidoTotal.HabSenuelo: d = Onda(0.4f, t => S(880f + 160f * S(14f, t), t) * Env(t, 0.4f, 0.02f, 4f)); break;
                case SonidoTotal.HabRevelar: d = Notas(0.07f, 0.4f, 6f, Campana, 988f, 1319f, 1976f); break;
                case SonidoTotal.MobaRayo: d = Onda(0.2f, t => (r.Blanco() * (S(60f, t) > 0f ? 1f : 0.2f) + 0.4f * Cuadrada(2300f - 6000f * t, t)) * Env(t, 0.2f, 0.001f, 10f)); break;
                case SonidoTotal.MobaSalto: d = Barrido(0.18f, 300f, 1100f, 9f); break;
                case SonidoTotal.MobaCuracion: d = Barrido(0.36f, 620f, 930f, 5f, 0.06f, 0.1f); break;
                case SonidoTotal.MobaSubeNivel: d = Notas(0.11f, 0.4f, 5f, Metal, 523f, 659f, 784f, 1047f); break;
                case SonidoTotal.MobaAnuncio: d = Notas(0.16f, 0.36f, 6f, Campana, 392f, 587f); break;
                case SonidoTotal.MobaCompra: d = Notas(0.07f, 0.2f, 14f, Campana, 1319f, 1760f); break;
                case SonidoTotal.MobaCaida: d = Notas(0.18f, 0.6f, 3.5f, Metal, 330f, 262f, 196f); break;

                case SonidoTotal.RtsSeleccion: d = Barrido(0.07f, 1150f, 1350f, 30f, 0.003f); break;
                case SonidoTotal.RtsOrden: d = Notas(0.055f, 0.08f, 25f, (f, t) => Cuadrada(f, t), 520f, 700f); break;
                case SonidoTotal.RtsObraLista: d = Notas(0.13f, 0.38f, 7f, (f, t) => Campana(f, t) + r.Blanco() * Mathf.Exp(-80f * t), 587f, 587f, 880f); break;
                case SonidoTotal.RtsUnidadLista: d = Notas(0.09f, 0.26f, 10f, (f, t) => S(f, t) + 0.3f * S(f * 3f, t), 784f, 1175f); break;
                case SonidoTotal.RtsMejoraLista: d = Notas(0.09f, 0.45f, 4f, Campana, 659f, 831f, 988f, 1319f); break;
                // Alarma: dos tonos alternados, seguida.
                case SonidoTotal.RtsBaseAtacada: d = Onda(1.2f, t => Sierra(t % 0.4f < 0.2f ? 440f : 370f, t) * Mathf.Clamp01(t * 50f) * Mathf.Clamp01((1.2f - t) * 20f)); break;
                case SonidoTotal.RtsEdificioPerdido: d = Onda(1f, t => (r.Grave(0.1f) * 2.5f + S(70f - 40f * t, t)) * Env(t, 1f, 0.004f, 3f)); break;
                case SonidoTotal.RtsRechazo: d = Onda(0.24f, t => Cuadrada(t < 0.11f ? 220f : 165f, t) * Env(t, 0.24f, 0.004f, 2f) * (t > 0.1f && t < 0.12f ? 0f : 1f)); break;
                case SonidoTotal.RtsAviso: d = Barrido(0.2f, 700f, 700f, 12f); break;
                case SonidoTotal.RtsTorreta: d = Onda(0.14f, t => (r.Grave(0.5f) * 1.5f + S(140f, t)) * Env(t, 0.14f, 0.001f, 28f)); break;

                case SonidoTotal.BanderaTomada: d = Notas(0.1f, 0.4f, 5f, Metal, 392f, 523f, 784f); break;
                case SonidoTotal.BanderaRobada: d = Notas(0.14f, 0.45f, 4f, (f, t) => Sierra(f, t), 622f, 466f, 622f, 466f); break;
                case SonidoTotal.BanderaCaida: d = Barrido(0.6f, 700f, 180f, 3f); break;
                case SonidoTotal.BanderaDevuelta: d = Notas(0.12f, 0.4f, 6f, Campana, 880f, 659f, 880f); break;
                case SonidoTotal.BanderaCapturada: d = Notas(0.13f, 0.7f, 3f, Metal, 523f, 659f, 784f, 659f, 1047f); break;
                case SonidoTotal.BanderaCapturaEnemiga: d = Notas(0.2f, 0.6f, 3f, Metal, 415f, 311f, 247f); break;

                case SonidoTotal.PuntoDeControl: d = Notas(0.1f, 0.4f, 6f, Campana, 698f, 1047f); break;
                case SonidoTotal.Recalentado: d = Onda(0.8f, t => (r.Blanco() - r.Grave(0.4f)) * Env(t, 0.8f, 0.03f, 3f)); break;
                case SonidoTotal.Caida: d = Barrido(0.9f, 420f, 60f, 2f, 0.01f, 0.5f); break;
                case SonidoTotal.Interaccion: d = Notas(0.08f, 0.2f, 12f, (f, t) => S(f, t), 600f, 900f); break;
                case SonidoTotal.Victoria: d = Notas(0.17f, 0.9f, 2.2f, Metal, 392f, 523f, 659f, 784f, 659f, 1047f); break;
                case SonidoTotal.Derrota: d = Notas(0.3f, 0.9f, 2f, Metal, 330f, 311f, 247f, 165f); break;

                // Lechos de 8 s: la costura se funde sola (ver Cerrar).
                // La menor, fa, do, sol: un colchon con notas sueltas.
                case SonidoTotal.MusicaMoba: d = Tema(new[] { 220f, 174.6f, 261.6f, 196f }, new[] { false, true, true, true }, 2f); break;
                // Re menor, si bemol, fa, do: mas grave y lento.
                case SonidoTotal.MusicaCine: d = Tema(new[] { 146.8f, 116.5f, 174.6f, 130.8f }, new[] { false, true, true, true }, 1f); break;
                case SonidoTotal.LechoCampo: d = Onda(8.5f, t => r.Grave(0.04f) * (1f + 0.4f * S(0.25f, t)) + 0.01f * S(4100f, t) * Mathf.Max(0f, S(0.875f, t)) * Mathf.Max(0f, S(11f, t))); break;
                default: d = Onda(8.5f, t => 0.35f * S(98f, t) + 0.25f * S(147f, t) * (1f + S(0.25f, t)) * 0.5f + r.Grave(0.01f) * 0.6f); break;
            }
            if (CatalogoTotal.De(s).Lazo) d = Cerrar(d, (int)(0.5f * Hz));
            Terminar(d, CatalogoTotal.De(s).Lazo);
            return d;
        }

        // Funde la cola con el comienzo para que el lazo no tenga clic.
        static float[] Cerrar(float[] d, int cruce)
        {
            var o = new float[d.Length - cruce];
            Array.Copy(d, o, o.Length);
            for (int i = 0; i < cruce; i++) { float k = i / (float)cruce; o[i] = d[i] * k + d[o.Length + i] * (1f - k); }
            return o;
        }

        // Sin componente continua, al pico declarado y con los bordes en cero.
        static void Terminar(float[] d, bool lazo)
        {
            double suma = 0;
            foreach (var v in d) suma += v;
            float media = (float)(suma / d.Length), pico = 0f;
            for (int i = 0; i < d.Length; i++) d[i] -= media;
            int borde = lazo ? 0 : Mathf.Min(d.Length / 2, Hz / 500);
            for (int i = 0; i < borde; i++) { d[i] *= i / (float)borde; d[d.Length - 1 - i] *= i / (float)borde; }
            foreach (var v in d) pico = Mathf.Max(pico, Mathf.Abs(v));
            if (pico < 1e-4f) return;
            float g = (lazo ? PicoDeLecho : Pico) / pico;
            for (int i = 0; i < d.Length; i++) d[i] *= g;
        }
    }
}
