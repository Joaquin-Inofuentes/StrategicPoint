// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Las partes que armó <see cref="SpLevelEffects"/> (sólo lectura, para checks y pruebas).</summary>
    public sealed class SpLevelEffectsParts
    {
        public SpLevelEffectsParts(SpLevelEffectTuning tuning, SpLevelSegmentListener segments, SpOutlineLinker outline,
            SpPickupOutlineProbe pickups, SpRegistrationAdapter registration, SpPrefabMaterialSwapper swapper,
            SpTargetedViewBinder targeted)
        {
            Tuning = tuning;
            Segments = segments;
            Outline = outline;
            Pickups = pickups;
            Registration = registration;
            Swapper = swapper;
            Targeted = targeted;
        }

        /// <summary>Capa de tramo (null en el modo "ninguno" de los checks).</summary>
        public SpLevelEffectTuning Tuning { get; }

        public SpLevelSegmentListener Segments { get; }

        public SpOutlineLinker Outline { get; }

        public SpPickupOutlineProbe Pickups { get; }

        public SpRegistrationAdapter Registration { get; }

        public SpPrefabMaterialSwapper Swapper { get; }

        public SpTargetedViewBinder Targeted { get; }
    }
}
