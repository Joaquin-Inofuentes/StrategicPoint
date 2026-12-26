// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Un EnvironmentHit esperando la foto que lo describe (la del evento siguiente o la de LateUpdate).</summary>
    internal readonly struct PendingEnvironmentHit
    {
        public readonly EnvironmentHit Hit;
        public readonly WorldImpactSnapshot Arrival;
        public readonly WorldImpactSnapshot After;
        public readonly bool HasAfter;

        public PendingEnvironmentHit(EnvironmentHit hit, WorldImpactSnapshot arrival, WorldImpactSnapshot after, bool hasAfter)
        {
            Hit = hit;
            Arrival = arrival;
            After = after;
            HasAfter = hasAfter;
        }

        public PendingEnvironmentHit WithAfter(in WorldImpactSnapshot after)
        {
            return new PendingEnvironmentHit(Hit, Arrival, after, true);
        }
    }
}
