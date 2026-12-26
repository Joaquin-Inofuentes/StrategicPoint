// VFXFinal · WP-29 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Carga provocada determinista de una corrida de medición (anexo F SP, 6.1: "la del check de estrés, a la mitad"):
    /// con escala 1 son 30 explosiones y 200 impactos por corrida (las cifras de <c>Bug881a</c>), repartidos parejo en la
    /// ventana; con 0,5 (por defecto), 15 y 100. El evento k cae en (k + ½)·ventana/total. Las posiciones salen de un anillo
    /// con ángulo áureo alrededor del punto de partida: mismas posiciones y mismos tiempos en la corrida encendida y en la
    /// apagada. Las bajas forzadas del estrés no están: el arnés del ejecutable no daña al juego directamente (las causan
    /// las explosiones, igual en las dos corridas).
    /// </summary>
    public sealed class LoadSchedule
    {
        /// <summary>Explosiones del check de estrés (escala 1).</summary>
        public const int StressExplosions = 30;

        /// <summary>Impactos del check de estrés (escala 1).</summary>
        public const int StressShots = 200;

        private const double GoldenAngle = 2.399963229728653;

        public LoadSchedule(float windowSeconds, float scale)
        {
            WindowSeconds = windowSeconds > 0f ? windowSeconds : 1f;
            float s = float.IsNaN(scale) || scale < 0f ? 0f : scale;
            Explosions = (int)Math.Round(StressExplosions * (double)s, MidpointRounding.AwayFromZero);
            Shots = (int)Math.Round(StressShots * (double)s, MidpointRounding.AwayFromZero);
        }

        public float WindowSeconds { get; }

        public int Explosions { get; }

        public int Shots { get; }

        /// <summary>Explosiones que ya tendrían que haber salido a los <paramref name="t"/> segundos.</summary>
        public int ExplosionsDue(float t) => Due(t, Explosions);

        /// <summary>Disparos que ya tendrían que haber salido a los <paramref name="t"/> segundos.</summary>
        public int ShotsDue(float t) => Due(t, Shots);

        /// <summary>
        /// Desplazamiento horizontal (x, z) del evento <paramref name="k"/>: radio <paramref name="minRadius"/> +
        /// (k mod 5)·<paramref name="radiusStep"/>, ángulo k·ángulo áureo.
        /// </summary>
        public static void RingOffset(int k, float minRadius, float radiusStep, out float x, out float z)
        {
            double angle = k * GoldenAngle;
            double radius = minRadius + (k % 5) * radiusStep;
            x = (float)(Math.Cos(angle) * radius);
            z = (float)(Math.Sin(angle) * radius);
        }

        private int Due(float t, int total)
        {
            if (total <= 0 || float.IsNaN(t) || t < 0f)
            {
                return 0;
            }

            // evento k en (k + 0,5)·W/total ≤ t  ⇔  k ≤ t·total/W − 0,5
            double due = Math.Floor(t * (double)total / WindowSeconds - 0.5) + 1d;
            if (due < 0d)
            {
                return 0;
            }

            return due > total ? total : (int)due;
        }
    }
}
