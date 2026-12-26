// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Lo nuestro vivo en un instante (o el máximo de una ventana): partículas, calcomanías, objetivos con outline y grafos
    /// despiertos. Lo cuenta <c>SpVfxCounters</c> en el juego; acá es sólo dato.
    /// </summary>
    public readonly struct QuotaUsage
    {
        public readonly int Particles;
        public readonly int Decals;
        public readonly int OutlineTargets;
        public readonly int ActiveGraphs;

        public QuotaUsage(int particles, int decals, int outlineTargets, int activeGraphs)
        {
            Particles = particles > 0 ? particles : 0;
            Decals = decals > 0 ? decals : 0;
            OutlineTargets = outlineTargets > 0 ? outlineTargets : 0;
            ActiveGraphs = activeGraphs > 0 ? activeGraphs : 0;
        }

        /// <summary>El máximo campo a campo.</summary>
        public QuotaUsage Max(in QuotaUsage other)
        {
            return new QuotaUsage(
                Particles > other.Particles ? Particles : other.Particles,
                Decals > other.Decals ? Decals : other.Decals,
                OutlineTargets > other.OutlineTargets ? OutlineTargets : other.OutlineTargets,
                ActiveGraphs > other.ActiveGraphs ? ActiveGraphs : other.ActiveGraphs);
        }

        /// <summary>
        /// La mayor proporción uso/cupo entre los cuatro (0 = nada; 1 = justo en el cupo). Un cupo 0 con uso &gt; 0 cuenta
        /// como desborde grande.
        /// </summary>
        public float WorstRatio(in QualityQuotas quotas)
        {
            float worst = Ratio(Particles, quotas.Particles);
            worst = Max(worst, Ratio(Decals, quotas.Decals));
            worst = Max(worst, Ratio(OutlineTargets, quotas.OutlineTargets));
            return Max(worst, Ratio(ActiveGraphs, quotas.ActiveGraphs));
        }

        public override string ToString()
        {
            return "partículas " + Particles + ", calcomanías " + Decals + ", outline " + OutlineTargets + ", grafos " + ActiveGraphs;
        }

        private static float Ratio(int used, int quota)
        {
            if (used <= 0)
            {
                return 0f;
            }

            return quota > 0 ? (float)used / quota : 1000f;
        }

        private static float Max(float a, float b) => a > b ? a : b;
    }
}
