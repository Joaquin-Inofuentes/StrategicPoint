// VFXFinal · WP-24 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Línea de tiempo pura de LG-08 · Misión cumplida (sin Unity más allá de <see cref="Mathf"/>): la prueban los tests de
    /// edición y la usa <c>Lg08_MisionCumplidaView</c>.
    /// <para>
    /// La cámara lenta es LOCAL del efecto: nadie nuestro escribe <c>Time.timeScale</c> (contrato v2-SP, I-4, y
    /// <c>MissionBannerCue</c>). El reloj del ámbito corre con el tiempo escalado del juego, así que la pausa (0), el x2
    /// del modo dios y las cámaras lentas propias de StrategicPoint (fin de partida, cuchillada) ya llegan solas. Sobre
    /// ese reloj (<c>t</c>, segundos desde el cue) el efecto calcula su tiempo propio <c>τ(t) = ∫ d(s) ds</c>, con una
    /// dilatación <c>d</c> lineal por tramos: 1 hasta <see cref="SlowStart"/>, baja a <see cref="SlowScale"/> en
    /// <see cref="SlowEaseIn"/>, se queda <see cref="SlowHold"/> segundos y vuelve a 1 en <see cref="SlowEaseOut"/>.
    /// La banda cruza con el reloj del ámbito (aceptación de la ficha: toda la pantalla en 0,6 s); la cinta y su reflejo
    /// avanzan con <c>τ</c> (bajan en cámara lenta) y las franjas de cine y la viñeta siguen la profundidad de la
    /// dilatación. Pasado el tramo, <c>d</c> vale 1 exacto: el efecto nunca deja nada desacelerado, y si el juego se pausa
    /// el tramo espera congelado.
    /// </para>
    /// </summary>
    public readonly struct Lg08_MisionCumplidaTimeline
    {
        /// <summary>Segundos del ámbito que tarda la banda en cruzar la pantalla (aceptación: 0,6).</summary>
        public readonly float SweepSeconds;

        /// <summary>Dilatación en el tramo lento (0,05..1; 1 = sin cámara lenta).</summary>
        public readonly float SlowScale;

        /// <summary>Segundos del ámbito desde el cue hasta que empieza a frenar.</summary>
        public readonly float SlowStart;

        /// <summary>Segundos del ámbito que tarda en frenar.</summary>
        public readonly float SlowEaseIn;

        /// <summary>Segundos del ámbito a velocidad <see cref="SlowScale"/>.</summary>
        public readonly float SlowHold;

        /// <summary>Segundos del ámbito que tarda en volver a 1.</summary>
        public readonly float SlowEaseOut;

        /// <summary>Tiempo del efecto en que la cinta empieza a bajar.</summary>
        public readonly float RibbonDelay;

        /// <summary>Tiempo del efecto que tarda en bajar.</summary>
        public readonly float RibbonDrop;

        /// <summary>Tiempo del efecto que tarda en desenrollarse (empieza con la bajada).</summary>
        public readonly float RibbonUnroll;

        /// <summary>Tiempo del efecto que queda quieta, leída.</summary>
        public readonly float RibbonHold;

        /// <summary>Tiempo del efecto que tarda en subir y desaparecer.</summary>
        public readonly float RibbonRise;

        /// <summary>Espera del reflejo después de desenrollarse.</summary>
        public readonly float GlintDelay;

        /// <summary>Duración del reflejo que cruza la cinta.</summary>
        public readonly float GlintSeconds;

        public Lg08_MisionCumplidaTimeline(float sweepSeconds, float slowScale, float slowStart, float slowEaseIn, float slowHold,
            float slowEaseOut, float ribbonDelay, float ribbonDrop, float ribbonUnroll, float ribbonHold, float ribbonRise,
            float glintDelay, float glintSeconds)
        {
            SweepSeconds = NonNegative(sweepSeconds);
            SlowScale = Finite(slowScale, 1f) < 0.05f ? 0.05f : Mathf.Min(Finite(slowScale, 1f), 1f);
            SlowStart = NonNegative(slowStart);
            SlowEaseIn = NonNegative(slowEaseIn);
            SlowHold = NonNegative(slowHold);
            SlowEaseOut = NonNegative(slowEaseOut);
            RibbonDelay = NonNegative(ribbonDelay);
            RibbonDrop = NonNegative(ribbonDrop);
            RibbonUnroll = NonNegative(ribbonUnroll);
            RibbonHold = NonNegative(ribbonHold);
            RibbonRise = NonNegative(ribbonRise);
            GlintDelay = NonNegative(glintDelay);
            GlintSeconds = NonNegative(glintSeconds);
        }

        /// <summary>true si hay tramo lento (dilatación menor que 1 durante algún tiempo).</summary>
        public bool HasSlowMotion => SlowScale < 0.999f && SlowEaseIn + SlowHold + SlowEaseOut > 0f;

        /// <summary>Segundos del ámbito en que la dilatación vuelve a ser 1 (0 sin tramo lento).</summary>
        public float SlowEnd => HasSlowMotion ? SlowStart + SlowEaseIn + SlowHold + SlowEaseOut : 0f;

        /// <summary>Tiempo del efecto en que la cinta terminó de subir.</summary>
        public float RibbonEnd => RibbonDelay + RibbonDrop + RibbonHold + RibbonRise;

        /// <summary>Segundos del ámbito que dura todo: banda, tramo lento y cinta (que corre con el tiempo propio).</summary>
        public float ScopeDuration => Mathf.Max(Mathf.Max(ScopeTimeFor(RibbonEnd), SlowEnd), SweepSeconds);

        /// <summary>Dilatación <c>d(t)</c> a los <paramref name="t"/> segundos del ámbito (1 fuera del tramo lento).</summary>
        public float Dilation(float t)
        {
            if (!HasSlowMotion || !(t > SlowStart))
            {
                return 1f;
            }

            float s1 = SlowStart + SlowEaseIn;
            if (t < s1)
            {
                return Mathf.Lerp(1f, SlowScale, (t - SlowStart) / SlowEaseIn);
            }

            float s2 = s1 + SlowHold;
            if (t <= s2)
            {
                return SlowScale;
            }

            float s3 = s2 + SlowEaseOut;
            return t < s3 ? Mathf.Lerp(SlowScale, 1f, (t - s2) / SlowEaseOut) : 1f;
        }

        /// <summary>Tiempo propio del efecto <c>τ(t)</c>: integral exacta de la dilatación (trapecios por tramo).</summary>
        public float LocalTime(float t)
        {
            if (!(t > 0f))
            {
                return 0f;
            }

            if (!HasSlowMotion || t <= SlowStart)
            {
                return t;
            }

            float k = SlowScale;
            float s1 = SlowStart + SlowEaseIn;
            if (t < s1)
            {
                return SlowStart + (t - SlowStart) * (1f + Dilation(t)) * 0.5f;
            }

            float local = SlowStart + SlowEaseIn * (1f + k) * 0.5f;
            float s2 = s1 + SlowHold;
            if (t <= s2)
            {
                return local + (t - s1) * k;
            }

            local += SlowHold * k;
            float s3 = s2 + SlowEaseOut;
            if (t < s3)
            {
                return local + (t - s2) * (k + Dilation(t)) * 0.5f;
            }

            return local + SlowEaseOut * (k + 1f) * 0.5f + (t - s3);
        }

        /// <summary>Inversa de <see cref="LocalTime"/>: segundos del ámbito en que el efecto llega a <paramref name="local"/>.</summary>
        public float ScopeTimeFor(float local)
        {
            if (!(local > 0f))
            {
                return 0f;
            }

            if (!HasSlowMotion || local <= SlowStart)
            {
                return local;
            }

            // Búsqueda binaria: LocalTime es creciente y continua (la dilatación nunca baja de 0,05).
            float lo = 0f;
            float hi = local / SlowScale + SlowEnd + 1f;
            for (int i = 0; i < 48; i++)
            {
                float mid = (lo + hi) * 0.5f;
                if (LocalTime(mid) < local)
                {
                    lo = mid;
                }
                else
                {
                    hi = mid;
                }
            }

            return hi;
        }

        /// <summary>Qué tan hondo está el tramo lento (0 = velocidad normal, 1 = en <see cref="SlowScale"/>).</summary>
        public float Slowness(float t)
        {
            return HasSlowMotion ? Mathf.Clamp01((1f - Dilation(t)) / (1f - SlowScale)) : 0f;
        }

        /// <summary>Avance de la banda 0..1 a los <paramref name="t"/> segundos del ámbito (0 y 1 = pantalla limpia, como SGS_BandaBarrido).</summary>
        public float SweepProgress(float t)
        {
            return Progress(t, 0f, SweepSeconds);
        }

        /// <summary>Bajada de la cinta 0..1 (lineal: la vista le aplica <see cref="EaseOutBack"/>).</summary>
        public float RibbonDropProgress(float local)
        {
            return Progress(local, RibbonDelay, RibbonDrop);
        }

        /// <summary>Desenrollado de la cinta 0..1 (suavizado).</summary>
        public float RibbonUnrollProgress(float local)
        {
            return SmoothStep01(Progress(local, RibbonDelay, RibbonUnroll));
        }

        /// <summary>Subida final 0..1.</summary>
        public float RibbonRiseProgress(float local)
        {
            return Progress(local, RibbonDelay + RibbonDrop + RibbonHold, RibbonRise);
        }

        /// <summary>Reflejo que cruza la cinta 0..1 (0 y 1 = sin reflejo).</summary>
        public float GlintProgress(float local)
        {
            return Progress(local, RibbonDelay + RibbonUnroll + GlintDelay, GlintSeconds);
        }

        /// <summary>true si la cinta está a la vista (empezó a bajar y no terminó de subir).</summary>
        public bool RibbonVisible(float local)
        {
            return local >= RibbonDelay && local < RibbonEnd;
        }

        /// <summary>Alfa del texto: aparece cuando la cinta va por la mitad del desenrollado y se va al subir.</summary>
        public float TextAlpha(float local)
        {
            float unroll = RibbonUnrollProgress(local);
            float appear = Mathf.Clamp01((unroll - 0.55f) / 0.35f);
            return appear * (1f - RibbonRiseProgress(local));
        }

        /// <summary>true cuando terminó todo: banda, tramo lento y cinta.</summary>
        public bool IsFinished(float t)
        {
            return t >= SlowEnd && t >= SweepSeconds && LocalTime(t) >= RibbonEnd;
        }

        /// <summary>Copia con otra dilatación (la intensidad baja la profundidad: 1 - (1 - k) x intensidad).</summary>
        public Lg08_MisionCumplidaTimeline WithSlowScale(float slowScale)
        {
            return new Lg08_MisionCumplidaTimeline(SweepSeconds, slowScale, SlowStart, SlowEaseIn, SlowHold, SlowEaseOut, RibbonDelay,
                RibbonDrop, RibbonUnroll, RibbonHold, RibbonRise, GlintDelay, GlintSeconds);
        }

        /// <summary>Copia con otro tiempo de lectura de la cinta (cada clase de cartel tiene el suyo).</summary>
        public Lg08_MisionCumplidaTimeline WithRibbonHold(float ribbonHold)
        {
            return new Lg08_MisionCumplidaTimeline(SweepSeconds, SlowScale, SlowStart, SlowEaseIn, SlowHold, SlowEaseOut, RibbonDelay,
                RibbonDrop, RibbonUnroll, ribbonHold, RibbonRise, GlintDelay, GlintSeconds);
        }

        /// <summary>Salida con rebote chico (el "golpe" de la cinta al llegar): 0 en 0, 1 en 1, pasa de 1 en el medio.</summary>
        public static float EaseOutBack(float x, float overshoot)
        {
            float t = Mathf.Clamp01(x) - 1f;
            float s = overshoot > 0f ? overshoot : 0f;
            return 1f + t * t * ((s + 1f) * t + s);
        }

        /// <summary>Entrada cuadrática (la cinta acelera al subir).</summary>
        public static float EaseIn(float x)
        {
            float t = Mathf.Clamp01(x);
            return t * t;
        }

        /// <summary>Smoothstep de 0..1.</summary>
        public static float SmoothStep01(float x)
        {
            float t = Mathf.Clamp01(x);
            return t * t * (3f - 2f * t);
        }

        private static float Progress(float value, float start, float length)
        {
            if (length <= 0f)
            {
                return value >= start ? 1f : 0f;
            }

            return Mathf.Clamp01((value - start) / length);
        }

        private static float NonNegative(float value)
        {
            float v = Finite(value, 0f);
            return v > 0f ? v : 0f;
        }

        private static float Finite(float value, float fallback)
        {
            return float.IsNaN(value) || float.IsInfinity(value) ? fallback : value;
        }
    }
}
