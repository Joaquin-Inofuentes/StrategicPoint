// VFXFinal · WP-16c · contrato v1
// Forja de audio propia: síntesis por código (osciladores, ruido blanco y rosa con semilla, envolventes y filtros simples)
// de 44,1 kHz mono. Cada sonido es una función pura y determinista que devuelve float[] en [-1, 1]; WavWriter lo pasa a bytes.
// Sin UnityEngine: se testea con el runner offline.
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>Nombres de los audios (Audio/&lt;nombre&gt;.wav).</summary>
    public static class AudioNames
    {
        public const string Silbido = "A_Silbido";
        public const string Explosion = "A_Explosion";
        public const string FuegoLoop = "A_Fuego_Loop";
        public const string Vidrio = "A_Vidrio";
        public const string Impacto = "A_Impacto";
        public const string Derrumbe = "A_Derrumbe";
        public const string Bengala = "A_Bengala";
        public const string LluviaLoop = "A_Lluvia_Loop";

        /// <summary>true si el audio está hecho para reproducirse en bucle (empalme sin clic).</summary>
        public static bool IsLoop(string name) => name == FuegoLoop || name == LluviaLoop;
    }

    public static class AudioForge
    {
        public const int SampleRate = 44100;

        public static IReadOnlyList<string> AllNames()
        {
            return new[]
            {
                AudioNames.Silbido, AudioNames.Explosion, AudioNames.FuegoLoop, AudioNames.Vidrio,
                AudioNames.Impacto, AudioNames.Derrumbe, AudioNames.Bengala, AudioNames.LluviaLoop,
            };
        }

        /// <summary>Duración en segundos de cada audio.</summary>
        public static double DurationSeconds(string name)
        {
            switch (name)
            {
                case AudioNames.Silbido: return 2.0;
                case AudioNames.Explosion: return 3.5;
                case AudioNames.FuegoLoop: return 4.0;
                case AudioNames.Vidrio: return 1.8;
                case AudioNames.Impacto: return 0.7;
                case AudioNames.Derrumbe: return 4.5;
                case AudioNames.Bengala: return 3.0;
                case AudioNames.LluviaLoop: return 6.0;
            }

            throw new ArgumentException("AudioForge: no existe el audio '" + name + "'.", nameof(name));
        }

        public static float[] Synthesize(string name)
        {
            switch (name)
            {
                case AudioNames.Silbido: return Silbido();
                case AudioNames.Explosion: return Explosion();
                case AudioNames.FuegoLoop: return FuegoLoop();
                case AudioNames.Vidrio: return Vidrio();
                case AudioNames.Impacto: return Impacto();
                case AudioNames.Derrumbe: return Derrumbe();
                case AudioNames.Bengala: return Bengala();
                case AudioNames.LluviaLoop: return LluviaLoop();
            }

            throw new ArgumentException("AudioForge: no existe el audio '" + name + "'.", nameof(name));
        }

        /// <summary>Archivo WAV (bytes) de un audio del catálogo.</summary>
        public static byte[] SynthesizeWav(string name) => WavWriter.ToBytes(Synthesize(name), SampleRate);

        // ------------------------------------------------------------------ bloques de síntesis

        /// <summary>Filtro de un polo (pasa bajos con <see cref="Lp"/>, pasa altos con <see cref="Hp"/>); cada instancia tiene su propio estado.</summary>
        public sealed class OnePole
        {
            private double _y;
            private double _a;

            public OnePole(double cutoffHz)
            {
                SetCutoff(cutoffHz);
            }

            public void SetCutoff(double cutoffHz)
            {
                _a = 1.0 - Math.Exp(-2.0 * Math.PI * cutoffHz / SampleRate);
            }

            public double Lp(double x)
            {
                _y += _a * (x - _y);
                return _y;
            }

            public double Hp(double x)
            {
                _y += _a * (x - _y);
                return x - _y;
            }
        }

        /// <summary>Ruido rosa (aproximación de Paul Kellet) a partir de ruido blanco.</summary>
        public sealed class PinkNoise
        {
            private double _b0;
            private double _b1;
            private double _b2;

            public double Next(double white)
            {
                _b0 = (0.99765 * _b0) + (white * 0.0990460);
                _b1 = (0.96300 * _b1) + (white * 0.2965164);
                _b2 = (0.57000 * _b2) + (white * 1.0526913);
                return (_b0 + _b1 + _b2 + (white * 0.1848)) * 0.25;
            }
        }

        public static float[] NewBuffer(double seconds) => new float[(int)Math.Round(seconds * SampleRate)];

        private static double White(ForgeRandom rng) => (rng.NextDouble() * 2.0) - 1.0;

        public static double Peak(float[] x)
        {
            double peak = 0.0;
            for (int i = 0; i < x.Length; i++)
            {
                peak = Math.Max(peak, Math.Abs(x[i]));
            }

            return peak;
        }

        public static void NormalizePeak(float[] x, double target)
        {
            double peak = Peak(x);
            if (peak < 1e-9)
            {
                return;
            }

            float gain = (float)(target / peak);
            for (int i = 0; i < x.Length; i++)
            {
                x[i] *= gain;
            }
        }

        /// <summary>Entrada y salida con curva de coseno (en segundos); 0 no aplica.</summary>
        public static void Fade(float[] x, double fadeInSeconds, double fadeOutSeconds)
        {
            int fi = (int)(fadeInSeconds * SampleRate);
            int fo = (int)(fadeOutSeconds * SampleRate);
            for (int i = 0; i < fi && i < x.Length; i++)
            {
                x[i] *= (float)(0.5 - (0.5 * Math.Cos(Math.PI * i / fi)));
            }

            for (int i = 0; i < fo && i < x.Length; i++)
            {
                x[x.Length - 1 - i] *= (float)(0.5 - (0.5 * Math.Cos(Math.PI * i / fo)));
            }
        }

        /// <summary>
        /// Empalme de bucle: <paramref name="source"/> tiene length + fade muestras; las primeras <paramref name="fade"/> del resultado
        /// mezclan (potencia constante) el comienzo con la continuación que sigue al final, así la última muestra del bucle enlaza con la
        /// primera como si fueran vecinas.
        /// </summary>
        public static float[] MakeLoop(float[] source, int length, int fade)
        {
            var result = new float[length];
            for (int i = 0; i < length; i++)
            {
                if (i >= fade)
                {
                    result[i] = source[i];
                }
                else
                {
                    double w = (double)i / fade;
                    result[i] = (float)((source[i] * Math.Sin(w * Math.PI * 0.5)) + (source[length + i] * Math.Cos(w * Math.PI * 0.5)));
                }
            }

            return result;
        }

        /// <summary>Suma una senoidal con decaimiento exponencial (tau en segundos) que empieza en <paramref name="startSeconds"/>.</summary>
        private static void AddTone(float[] x, double startSeconds, double freqHz, double tau, double amp, double overtoneRatio, double overtoneAmp)
        {
            int start = (int)(startSeconds * SampleRate);
            int length = (int)(tau * 7.0 * SampleRate);
            for (int k = 0; k < length; k++)
            {
                int i = start + k;
                if (i < 0 || i >= x.Length)
                {
                    continue;
                }

                double t = (double)k / SampleRate;
                double env = Math.Exp(-t / tau) * Math.Min(1.0, t / 0.0004);
                double s = Math.Sin(2.0 * Math.PI * freqHz * t) + (overtoneAmp * Math.Sin(2.0 * Math.PI * freqHz * overtoneRatio * t));
                x[i] += (float)(amp * env * s);
            }
        }

        /// <summary>Suma una ráfaga de ruido filtrado (pasa altos y pasa bajos) con decaimiento exponencial.</summary>
        private static void AddNoiseBurst(float[] x, ForgeRandom rng, double startSeconds, double tau, double amp, double hpHz, double lpHz)
        {
            int start = (int)(startSeconds * SampleRate);
            int length = (int)(tau * 7.0 * SampleRate);
            var hp = new OnePole(hpHz);
            var lp = new OnePole(lpHz);
            for (int k = 0; k < length; k++)
            {
                int i = start + k;
                double white = White(rng);
                double s = lp.Lp(hp.Hp(white));
                if (i < 0 || i >= x.Length)
                {
                    continue;
                }

                double t = (double)k / SampleRate;
                x[i] += (float)(amp * s * Math.Exp(-t / tau) * Math.Min(1.0, t / 0.0002));
            }
        }

        // ------------------------------------------------------------------ los sonidos

        /// <summary>A_Silbido: silbido de proyectil que cae, un barrido descendente de 2 s (2600 Hz a 520 Hz) con vibrato leve y soplido.</summary>
        public static float[] Silbido()
        {
            const double Duration = 2.0;
            float[] x = NewBuffer(Duration);
            var rng = new ForgeRandom(17001);
            var air = new OnePole(5500.0);
            double phase = 0.0;
            for (int i = 0; i < x.Length; i++)
            {
                double t = (double)i / SampleRate;
                double u = t / Duration;
                double f = 2600.0 * Math.Pow(520.0 / 2600.0, u) * (1.0 + (0.012 * Math.Sin(2.0 * Math.PI * 6.5 * t)));
                phase += 2.0 * Math.PI * f / SampleRate;
                double tone = Math.Sin(phase) + (0.35 * Math.Sin((2.0 * phase) + 0.4)) + (0.12 * Math.Sin((3.0 * phase) + 1.1));
                double breath = air.Lp(White(rng));
                double attack = Math.Min(1.0, t / 0.12);
                attack *= attack;
                double tail = Math.Min(1.0, (Duration - t) / 0.08);
                x[i] = (float)(((tone * 0.5) + (breath * 0.15)) * attack * (0.55 + (0.45 * u)) * tail);
            }

            NormalizePeak(x, 0.8);
            return x;
        }

        /// <summary>A_Explosion: estampido de 3,5 s con chasquido inicial, golpe grave que baja de tono, retumbo de ruido rosa que se apaga y cola muy grave.</summary>
        public static float[] Explosion()
        {
            const double Duration = 3.5;
            int n = (int)Math.Round(Duration * SampleRate);
            var rng = new ForgeRandom(17002);
            var crack = new float[n];
            var boom = new float[n];
            var rumble = new float[n];
            var tail = new float[n];
            var crackHp = new OnePole(1500.0);
            var rumbleLp = new OnePole(900.0);
            var rumbleLp2 = new OnePole(900.0);
            var tailLp = new OnePole(90.0);
            var pink = new PinkNoise();
            double phase = 0.0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                crack[i] = (float)(crackHp.Hp(White(rng)) * Math.Exp(-t / 0.025));
                double fBoom = 38.0 + (90.0 * Math.Exp(-t / 0.30));
                phase += 2.0 * Math.PI * fBoom / SampleRate;
                boom[i] = (float)(Math.Sin(phase) * Math.Exp(-t / 0.9) * (1.0 - Math.Exp(-t / 0.004)));
                double cutoff = 120.0 + (900.0 * Math.Exp(-t / 0.5));
                rumbleLp.SetCutoff(cutoff);
                rumbleLp2.SetCutoff(cutoff);
                rumble[i] = (float)(rumbleLp2.Lp(rumbleLp.Lp(pink.Next(White(rng)))) * Math.Exp(-t / 1.1));
                tail[i] = (float)(tailLp.Lp(White(rng)) * Math.Exp(-t / 1.6));
            }

            NormalizePeak(crack, 1.0);
            NormalizePeak(boom, 1.0);
            NormalizePeak(rumble, 1.0);
            NormalizePeak(tail, 1.0);
            var x = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                double mix = (boom[i] * 0.8) + (rumble[i] * 0.7) + (crack[i] * 0.6) + (tail[i] * 0.4);
                x[i] = (float)(Math.Tanh(1.0 * mix) * Math.Min(1.0, t / 0.0008));
            }

            NormalizePeak(x, 0.92);
            Fade(x, 0.0, 0.3);
            return x;
        }

        /// <summary>A_Fuego_Loop: fuego que crepita, 4 s de ronroneo grave de ruido rosa con chasquidos y estallidos al azar; empalmado para repetirse sin clic.</summary>
        public static float[] FuegoLoop()
        {
            const double Duration = 4.0;
            const double FadeSeconds = 0.3;
            const double Warm = 0.2;
            int length = (int)Math.Round(Duration * SampleRate);
            int fade = (int)Math.Round(FadeSeconds * SampleRate);
            int warm = (int)Math.Round(Warm * SampleRate);
            int total = warm + length + fade;
            var rng = new ForgeRandom(17003);
            var b = new float[total];
            var pink = new PinkNoise();
            var lp = new OnePole(1100.0);
            var roar = new OnePole(260.0);
            for (int i = 0; i < total; i++)
            {
                double t = (double)i / SampleRate;
                double lfo = 0.65 + (0.7 * (ForgeNoise.Value2(t * 2.3, 0.0, 5) - 0.5)) + (0.3 * (ForgeNoise.Value2(t * 7.1, 3.0, 9) - 0.5));
                double white = White(rng);
                double hiss = lp.Lp(pink.Next(white)) * 0.35;
                double low = roar.Lp(white) * 0.9;
                b[i] = (float)((hiss + low) * lfo);
            }

            NormalizePeak(b, 0.35);
            double seconds = (double)total / SampleRate;
            int events = (int)(seconds * 22.0);
            for (int e = 0; e < events; e++)
            {
                double at = rng.Range(0.0, seconds - 0.05);
                double r = rng.NextDouble();
                double amp = 0.12 + (0.85 * r * r * r);
                if (rng.Chance(0.7))
                {
                    AddNoiseBurst(b, rng, at, rng.Range(0.0015, 0.007), amp, 1500.0, 9000.0);
                }
                else
                {
                    AddTone(b, at, rng.Range(150.0, 500.0), rng.Range(0.004, 0.012), amp * 0.8, 1.9, 0.3);
                }
            }

            var segment = new float[length + fade];
            Array.Copy(b, warm, segment, 0, segment.Length);
            NormalizePeak(segment, 0.85);
            return MakeLoop(segment, length, fade);
        }

        /// <summary>A_Vidrio: vidrio que se rompe, 1,8 s: chasquido seco y una lluvia de campanitas agudas inarmónicas cada vez más espaciadas.</summary>
        public static float[] Vidrio()
        {
            const double Duration = 1.8;
            float[] x = NewBuffer(Duration);
            var rng = new ForgeRandom(17004);
            AddNoiseBurst(x, rng, 0.0, 0.006, 1.0, 2000.0, 14000.0);
            AddTone(x, 0.0, 3500.0, 0.012, 0.5, 2.0, 0.2);
            const int Tinkles = 70;
            for (int k = 0; k < Tinkles; k++)
            {
                double u = rng.NextDouble();
                double at = 0.012 + (1.4 * Math.Pow(u, 1.8));
                double freq = 2500.0 + (rng.NextDouble() * 6500.0);
                double tau = rng.Range(0.02, 0.12);
                double amp = rng.Range(0.15, 0.5) * (1.0 - (0.6 * at / Duration));
                AddTone(x, at, freq, tau, amp, 2.76, 0.5);
            }

            NormalizePeak(x, 0.85);
            Fade(x, 0.0, 0.08);
            return x;
        }

        /// <summary>A_Impacto: golpe seco de 0,7 s: latido grave que baja de tono, ruido de banda media y un chasquido inicial.</summary>
        public static float[] Impacto()
        {
            const double Duration = 0.7;
            float[] x = NewBuffer(Duration);
            var rng = new ForgeRandom(17005);
            double phase = 0.0;
            for (int i = 0; i < x.Length; i++)
            {
                double t = (double)i / SampleRate;
                double f = 55.0 + (105.0 * Math.Exp(-t / 0.05));
                phase += 2.0 * Math.PI * f / SampleRate;
                x[i] = (float)(Math.Sin(phase) * Math.Exp(-t / 0.12) * Math.Min(1.0, t / 0.001));
            }

            AddNoiseBurst(x, rng, 0.0, 0.03, 0.6, 600.0, 3500.0);
            AddNoiseBurst(x, rng, 0.0, 0.003, 0.5, 2500.0, 12000.0);
            NormalizePeak(x, 0.9);
            Fade(x, 0.0, 0.03);
            return x;
        }

        /// <summary>A_Derrumbe: derrumbe de 4,5 s: retumbo grave que crece y se apaga, con golpes de piedras que caen cada vez menos seguido.</summary>
        public static float[] Derrumbe()
        {
            const double Duration = 4.5;
            float[] x = NewBuffer(Duration);
            var rng = new ForgeRandom(17006);
            var lp1 = new OnePole(220.0);
            var lp2 = new OnePole(220.0);
            var pink = new PinkNoise();
            double sub = 0.0;
            for (int i = 0; i < x.Length; i++)
            {
                double t = (double)i / SampleRate;
                double env = Math.Min(1.0, t / 0.4) * Math.Exp(-Math.Max(0.0, t - 0.4) / 1.8);
                double noise = lp2.Lp(lp1.Lp(pink.Next(White(rng)))) * 7.0;
                sub += 2.0 * Math.PI * (42.0 + (6.0 * Math.Sin(t * 1.3))) / SampleRate;
                x[i] = (float)(((noise * 0.8) + (Math.Sin(sub) * 0.45)) * env);
            }

            const int Rocks = 38;
            for (int k = 0; k < Rocks; k++)
            {
                double at = 0.05 + (3.9 * Math.Pow(rng.NextDouble(), 0.85));
                double amp = rng.Range(0.3, 1.0) * (1.0 - (0.55 * at / Duration));
                AddTone(x, at, rng.Range(70.0, 210.0), rng.Range(0.05, 0.2), amp, 1.7, 0.25);
                AddNoiseBurst(x, rng, at, rng.Range(0.02, 0.07), amp * 0.7, 120.0, 1600.0);
            }

            NormalizePeak(x, 0.9);
            Fade(x, 0.0, 0.4);
            return x;
        }

        /// <summary>A_Bengala: bengala que se enciende, 3 s: estampido breve y un siseo sostenido de banda ancha que titila y se apaga, con chispas.</summary>
        public static float[] Bengala()
        {
            const double Duration = 3.0;
            float[] x = NewBuffer(Duration);
            var rng = new ForgeRandom(17007);
            var hp1 = new OnePole(1200.0);
            var hp2 = new OnePole(1200.0);
            var lp = new OnePole(7500.0);
            for (int i = 0; i < x.Length; i++)
            {
                double t = (double)i / SampleRate;
                double attack = 1.0 - Math.Exp(-t / 0.05);
                double tail = Math.Min(1.0, (Duration - t) / 0.7);
                double flicker = 0.75 + (0.5 * (ForgeNoise.Value2(t * 14.0, 1.0, 21) - 0.5)) + (0.3 * (ForgeNoise.Value2(t * 31.0, 8.0, 22) - 0.5));
                double hiss = lp.Lp(hp2.Hp(hp1.Hp(White(rng))));
                x[i] = (float)(hiss * attack * tail * flicker);
            }

            NormalizePeak(x, 0.6);
            AddNoiseBurst(x, rng, 0.0, 0.012, 0.9, 400.0, 6000.0);
            AddTone(x, 0.0, 120.0, 0.035, 0.8, 2.0, 0.2);
            for (int k = 0; k < 26; k++)
            {
                double at = 0.2 + (2.4 * rng.NextDouble());
                AddNoiseBurst(x, rng, at, rng.Range(0.001, 0.004), rng.Range(0.1, 0.35), 3000.0, 12000.0);
            }

            NormalizePeak(x, 0.85);
            Fade(x, 0.0, 0.1);
            return x;
        }

        /// <summary>A_Lluvia_Loop: lluvia pareja de 6 s: ruido de banda ancha con ondulación lenta, gotas agudas y golpecitos graves; empalmada para repetirse sin clic.</summary>
        public static float[] LluviaLoop()
        {
            const double Duration = 6.0;
            const double FadeSeconds = 0.5;
            const double Warm = 0.2;
            int length = (int)Math.Round(Duration * SampleRate);
            int fade = (int)Math.Round(FadeSeconds * SampleRate);
            int warm = (int)Math.Round(Warm * SampleRate);
            int total = warm + length + fade;
            var rng = new ForgeRandom(17008);
            var b = new float[total];
            var hp = new OnePole(1000.0);
            var lp = new OnePole(9000.0);
            for (int i = 0; i < total; i++)
            {
                double t = (double)i / SampleRate;
                double slow = 1.0 + (0.3 * (ForgeNoise.Value2(t * 0.45, 2.0, 31) - 0.5));
                b[i] = (float)(lp.Lp(hp.Hp(White(rng))) * slow);
            }

            NormalizePeak(b, 0.3);
            double seconds = (double)total / SampleRate;
            int drops = (int)(seconds * 400.0);
            for (int d = 0; d < drops; d++)
            {
                AddNoiseBurst(b, rng, rng.Range(0.0, seconds - 0.02), rng.Range(0.0005, 0.003), rng.Range(0.04, 0.3), 3000.0, 14000.0);
            }

            int patter = (int)(seconds * 20.0);
            for (int d = 0; d < patter; d++)
            {
                AddTone(b, rng.Range(0.0, seconds - 0.05), rng.Range(400.0, 900.0), 0.005, rng.Range(0.05, 0.12), 1.5, 0.2);
            }

            var segment = new float[length + fade];
            Array.Copy(b, warm, segment, 0, segment.Length);
            NormalizePeak(segment, 0.8);
            return MakeLoop(segment, length, fade);
        }
    }
}
