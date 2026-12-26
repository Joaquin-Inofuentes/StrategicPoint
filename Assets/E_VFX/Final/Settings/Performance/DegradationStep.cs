// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Un escalón de la degradación automática: cuánto se achica cada cupo y si se apagan los efectos opcionales. Los
    /// factores van de 0 a 1 (1 = sin cambio). <see cref="WindCapMeters"/> es la distancia de viento que se usa cuando el
    /// perfil tenía "todo el sector" y el escalón la reduce. Lo arma <see cref="DegradationLadder"/>.
    /// </summary>
    public readonly struct DegradationStep
    {
        public readonly int Level;
        public readonly string Name;
        public readonly float ParticleFactor;
        public readonly float DecalFactor;
        public readonly float OutlineFactor;
        public readonly float GraphFactor;
        public readonly float ImpactDistanceFactor;
        public readonly float WindDistanceFactor;
        public readonly float WindCapMeters;
        public readonly int PassesReduction;

        /// <summary>true: los efectos marcados como opcionales en <see cref="EffectCostTable"/> quedan apagados.</summary>
        public readonly bool ShedOptional;

        public DegradationStep(int level, string name, float particleFactor, float decalFactor, float outlineFactor, float graphFactor,
            float impactDistanceFactor, float windDistanceFactor, float windCapMeters, int passesReduction, bool shedOptional)
        {
            Level = level;
            Name = name ?? string.Empty;
            ParticleFactor = particleFactor;
            DecalFactor = decalFactor;
            OutlineFactor = outlineFactor;
            GraphFactor = graphFactor;
            ImpactDistanceFactor = impactDistanceFactor;
            WindDistanceFactor = windDistanceFactor;
            WindCapMeters = windCapMeters;
            PassesReduction = passesReduction > 0 ? passesReduction : 0;
            ShedOptional = shedOptional;
        }

        public override string ToString() => "nivel " + Level + " (" + Name + ")";
    }
}
