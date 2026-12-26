// VFXFinal · WP-29 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Cupos de lo nuestro para un perfil de calidad (anexo F SP, 6.2): techo de partículas vivas, calcomanías,
    /// objetivos con outline, distancia de los efectos de impacto, pasadas de pantalla completa simultáneas, distancia del
    /// viento en vegetación y grafos de VFX despiertos a la vez. Inmutable; <see cref="Scaled"/> aplica un escalón de
    /// degradación. Un cupo nunca baja de 0.
    /// </summary>
    public readonly struct QualityQuotas : IEquatable<QualityQuotas>
    {
        public readonly int Particles;
        public readonly int Decals;
        public readonly int OutlineTargets;
        public readonly float ImpactDistanceMeters;
        public readonly int FullscreenPasses;

        /// <summary>Distancia del viento en vegetación; <see cref="float.PositiveInfinity"/> = todo el sector.</summary>
        public readonly float WindDistanceMeters;

        /// <summary>Grafos de VFX (componentes <c>VisualEffect</c>) con algún sistema despierto a la vez.</summary>
        public readonly int ActiveGraphs;

        public QualityQuotas(int particles, int decals, int outlineTargets, float impactDistanceMeters, int fullscreenPasses,
            float windDistanceMeters, int activeGraphs)
        {
            Particles = particles > 0 ? particles : 0;
            Decals = decals > 0 ? decals : 0;
            OutlineTargets = outlineTargets > 0 ? outlineTargets : 0;
            ImpactDistanceMeters = impactDistanceMeters > 0f ? impactDistanceMeters : 0f;
            FullscreenPasses = fullscreenPasses > 0 ? fullscreenPasses : 0;
            WindDistanceMeters = windDistanceMeters > 0f ? windDistanceMeters : 0f;
            ActiveGraphs = activeGraphs > 0 ? activeGraphs : 0;
        }

        /// <summary>Los cupos con un escalón de degradación aplicado (los factores se truncan hacia abajo).</summary>
        public QualityQuotas Scaled(in DegradationStep step)
        {
            return new QualityQuotas(
                Scale(Particles, step.ParticleFactor),
                Scale(Decals, step.DecalFactor),
                Scale(OutlineTargets, step.OutlineFactor),
                ImpactDistanceMeters * Clamp01(step.ImpactDistanceFactor),
                FullscreenPasses - step.PassesReduction,
                float.IsPositiveInfinity(WindDistanceMeters) && step.WindDistanceFactor < 1f
                    ? step.WindCapMeters
                    : WindDistanceMeters * Clamp01(step.WindDistanceFactor),
                Scale(ActiveGraphs, step.GraphFactor));
        }

        /// <summary>El mínimo campo a campo (techo del plan contra lo que eligió el jugador).</summary>
        public QualityQuotas Min(in QualityQuotas other)
        {
            return new QualityQuotas(
                Math.Min(Particles, other.Particles),
                Math.Min(Decals, other.Decals),
                Math.Min(OutlineTargets, other.OutlineTargets),
                Math.Min(ImpactDistanceMeters, other.ImpactDistanceMeters),
                Math.Min(FullscreenPasses, other.FullscreenPasses),
                Math.Min(WindDistanceMeters, other.WindDistanceMeters),
                Math.Min(ActiveGraphs, other.ActiveGraphs));
        }

        /// <summary>true si el uso medido entra en todos los cupos que se pueden contar.</summary>
        public bool Admits(in QuotaUsage usage)
        {
            return usage.Particles <= Particles && usage.Decals <= Decals && usage.OutlineTargets <= OutlineTargets
                && usage.ActiveGraphs <= ActiveGraphs;
        }

        public bool Equals(QualityQuotas other)
        {
            return Particles == other.Particles && Decals == other.Decals && OutlineTargets == other.OutlineTargets
                && ImpactDistanceMeters.Equals(other.ImpactDistanceMeters) && FullscreenPasses == other.FullscreenPasses
                && WindDistanceMeters.Equals(other.WindDistanceMeters) && ActiveGraphs == other.ActiveGraphs;
        }

        public override bool Equals(object obj) => obj is QualityQuotas other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int h = Particles;
                h = (h * 397) ^ Decals;
                h = (h * 397) ^ OutlineTargets;
                h = (h * 397) ^ FullscreenPasses;
                h = (h * 397) ^ ActiveGraphs;
                return h;
            }
        }

        public override string ToString()
        {
            return "partículas " + Particles + ", calcomanías " + Decals + ", outline " + OutlineTargets + ", impacto "
                + ImpactDistanceMeters.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " m, pasadas "
                + FullscreenPasses + ", viento " + (float.IsPositiveInfinity(WindDistanceMeters)
                    ? "todo el sector"
                    : WindDistanceMeters.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " m")
                + ", grafos " + ActiveGraphs;
        }

        private static int Scale(int value, float factor)
        {
            return (int)Math.Floor(value * (double)Clamp01(factor));
        }

        private static float Clamp01(float value)
        {
            if (float.IsNaN(value) || value < 0f)
            {
                return 0f;
            }

            return value > 1f ? 1f : value;
        }
    }
}
