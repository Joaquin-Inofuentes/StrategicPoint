using UnityEngine;

namespace SP.Presentation
{
    // Generadores de clips por codigo. Semillas fijas: el mismo pedido suena identico entre corridas.
    internal static class GenericSfxSintesis
    {
        // Suma de parciales inarmonicos + una pizca de ruido. Es esa
        // "desafinacion" entre parciales la que se lee como metal en vez
        // de como una nota musical limpia.
        //
        // La semilla del ruido es FIJA y explicita: el mismo SfxKind tiene
        // que sonar identico entre corridas, si no, dos partidas no serian
        // comparables y un problema de audio no se podria reproducir.
        internal static AudioClip GenerateMetallic(float[] partials, float[] weights, float duration, float decay, float noise, int seed, string name)
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[sampleCount];
            var rng = new System.Random(seed);
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-decay * t);
                float v = 0f;
                for (int p = 0; p < partials.Length; p++)
                    v += Mathf.Sin(2f * Mathf.PI * partials[p] * t) * weights[p];
                v += ((float)rng.NextDouble() - 0.5f) * noise;
                samples[i] = Mathf.Clamp(v * envelope, -1f, 1f);
            }

            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // Ruido blanco pasado por dos filtros de UN POLO por muestra:
        //   lowAmount  acerca cada muestra a la anterior -> se come los
        //              agudos (cuanto mas cerca de 1, mas grave queda);
        //   highAmount sigue una media todavia mas lenta que se RESTA ->
        //              se come los graves y el continuo.
        // Los dos juntos dan una banda, que es lo unico que hace falta
        // para diferenciar materiales. Un filtro biquad real seria mas
        // limpio y aca no aportaria nada audible.
        //
        // No se usa AudioLowPassFilter (el componente de Unity) a
        // proposito: ese filtra la voz EN REPRODUCCION y ya esta ocupado
        // por la atenuacion por distancia de AudioDirector (item 187).
        // Aca hace falta hornear la banda DENTRO del clip.
        internal static AudioClip GenerateNoiseBurst(float lowAmount, float highAmount, float duration, float decay, float attack, int seed, string name)
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[sampleCount];
            var rng = new System.Random(seed);

            float low = 0f, sub = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float white = (float)rng.NextDouble() * 2f - 1f;
                low = Mathf.Lerp(white, low, lowAmount);
                sub = Mathf.Lerp(low, sub, highAmount);
                // Ataque corto pero NO instantaneo: saltar de cero a la
                // amplitud maxima en una sola muestra mete un click digital
                // que se escucha por encima del propio impacto.
                float envelope = Mathf.Exp(-decay * t) * (attack <= 0f ? 1f : Mathf.Min(1f, t / attack));
                samples[i] = (low - sub) * envelope;
            }

            // Normalizacion al pico: filtrar ruido blanco fuerte le baja
            // muchisimo la energia (cuanto mas angosta la banda, mas), y
            // cuanto sale depende de los coeficientes. Sin esto, ajustar
            // la banda cambiaria tambien el volumen y habria que
            // recalibrar cada punto de llamada a mano.
            NormalizePeak(samples, 0.8f);

            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // Item 194: silbido de la bala que pasa cerca.
        //
        // Barrido descendente y no una frecuencia fija: lo que el oido
        // reconoce como "me paso al lado" es el Doppler, o sea la caida de
        // tono mientras se aleja. Con un tono fijo suena a un "chsss"
        // cualquiera y no comunica nada. La envolvente es una campana
        // (entra y sale) y no la exponencial del resto de la paleta: una
        // exponencial arranca en el maximo, o sea la bala ya al lado tuyo,
        // sin la parte de "viene".
        internal static AudioClip GenerateWhizz()
        {
            const int sampleRate = 44100;
            const float duration = 0.20f;
            int sampleCount = (int)(duration * sampleRate);
            var samples = new float[sampleCount];
            var rng = new System.Random(23);

            float low = 0f, sub = 0f;
            double phase = 0.0;
            for (int i = 0; i < sampleCount; i++)
            {
                float k = (float)i / sampleCount;
                float freq = Mathf.Lerp(2600f, 850f, k);
                // La fase se ACUMULA en vez de calcularse como 2*pi*f*t:
                // con la frecuencia variando, esa formula produce saltos de
                // fase (clicks) en cada muestra.
                phase += 2.0 * System.Math.PI * freq / sampleRate;

                float white = (float)rng.NextDouble() * 2f - 1f;
                low = Mathf.Lerp(white, low, 0.62f);
                sub = Mathf.Lerp(low, sub, 0.995f);

                float envelope = Mathf.Sin(Mathf.PI * k);
                samples[i] = ((float)System.Math.Sin(phase) * 0.45f + (low - sub) * 0.55f) * envelope;
            }

            NormalizePeak(samples, 0.7f);

            var clip = AudioClip.Create("BulletWhizz", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // Pedido explicito: "un sonido de transicion como fiush al cambiar
        // de FPS a RTS y viceversa". Mismo enfoque de GenerateWhizz (ruido
        // filtrado con barrido de frecuencia + fase acumulada para evitar
        // clicks), pero mas largo, sin la componente tonal del silbido de
        // bala, y con una banda que sube (no baja) -- un "fiush" de cambio
        // de vista se lee como algo que se ABRE, no como algo que pasa de
        // largo.
        internal static AudioClip GenerateSwoosh()
        {
            const int sampleRate = 44100;
            const float duration = 0.32f;
            int sampleCount = (int)(duration * sampleRate);
            var samples = new float[sampleCount];
            var rng = new System.Random(97);

            float low = 0f, sub = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float k = (float)i / sampleCount;
                // lowAmount baja con k: el filtro se abre a medida que
                // avanza el sonido, dejando pasar cada vez mas agudos.
                float lowAmount = Mathf.Lerp(0.93f, 0.55f, k);
                float white = (float)rng.NextDouble() * 2f - 1f;
                low = Mathf.Lerp(white, low, lowAmount);
                sub = Mathf.Lerp(low, sub, 0.985f);

                float envelope = Mathf.Sin(Mathf.PI * k);
                samples[i] = (low - sub) * envelope;
            }

            NormalizePeak(samples, 0.75f);

            var clip = AudioClip.Create("CameraSwoosh", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        internal static void NormalizePeak(float[] samples, float target)
        {
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float a = samples[i] < 0f ? -samples[i] : samples[i];
                if (a > peak) peak = a;
            }
            // Un buffer entero en silencio existe (duracion redondeada a
            // una sola muestra): dividir por cero devolveria NaN y
            // AudioClip.SetData con NaN es un chirrido, no un silencio.
            if (peak <= 0.0001f) return;
            float gain = target / peak;
            for (int i = 0; i < samples.Length; i++) samples[i] = Mathf.Clamp(samples[i] * gain, -1f, 1f);
        }

        // Barrido de frecuencia con caida exponencial: la base de todos los
        // avisos de accion (sube = confirma, baja = retira/pierde).
        // Notas seguidas (una detras de otra), para avisos y fanfarrias.
        internal static AudioClip GenerateArpegio(float[] notas, float duracionNota, string name)
        {
            const int sampleRate = 44100;
            int por = (int)(duracionNota * sampleRate);
            int n = por * notas.Length + por;
            var samples = new float[n];
            for (int k = 0; k < notas.Length; k++)
            {
                float phase = 0f;
                for (int i = 0; i < por * 2 && k * por + i < n; i++)
                {
                    phase += 2f * Mathf.PI * notas[k] / sampleRate;
                    float env = Mathf.Exp(-5f * i / (por * 2f)) * Mathf.Min(1f, i / 80f);
                    samples[k * por + i] += (Mathf.Sin(phase) * 0.7f + Mathf.Sin(phase * 2f) * 0.2f) * env * 0.5f;
                }
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        internal static AudioClip GenerateSweep(float f0, float f1, float duration, float decay, string name)
        {
            const int sampleRate = 44100;
            int n = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                float k = (float)i / n;
                float f = Mathf.Lerp(f0, f1, k);
                phase += 2f * Mathf.PI * f / sampleRate;
                float env = Mathf.Exp(-decay * k * duration) * Mathf.Min(1f, i / 90f);
                samples[i] = (Mathf.Sin(phase) * 0.8f + Mathf.Sin(phase * 2f) * 0.15f) * env * 0.6f;
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        internal static AudioClip GenerateTone(float freq, float duration, float decay, string name)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-decay * t);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.5f;
            }

            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
