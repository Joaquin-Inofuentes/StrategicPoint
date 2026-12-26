// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Lo que se mide de la capa de nivel en un check de misión (lo junta <c>VfxCriteriosDeNivel</c> desde las partes de
    /// <c>SpLevelEffects</c>); <see cref="LevelCheckCriteria"/> lo convierte en criterios N0..N6. Sin Unity.
    /// </summary>
    public readonly struct LevelCheckMeasures
    {
        /// <summary>false si no hay capa de nivel armada (SpLevelEffects ausente o sin armar).</summary>
        public readonly bool Built;

        /// <summary>Tramo que tiene la capa ahora (lo pone <c>LevelSegmentChanged</c>).</summary>
        public readonly SegmentMask Segment;

        /// <summary>Segundos desde el último cambio de tramo de la capa.</summary>
        public readonly float SecondsInSegment;

        /// <summary>Actores con pedido de outline (<c>OutlineTargetRegistered</c>) y cuántos tienen vista enlazada.</summary>
        public readonly int OutlineKnown;
        public readonly int OutlineLinked;

        /// <summary>Armas, munición y vehículos enemigos registrados por la sonda de piso.</summary>
        public readonly int PickupsRegistered;

        /// <summary>Registros enviados al dominio (inflamables, destruibles, soldados).</summary>
        public readonly int FlammablesRegistered;
        public readonly int DestructiblesRegistered;
        public readonly int SoldiersRegistered;

        /// <summary>Intercambio por prefab: renderers con material nuestro, escrituras postergadas por el juego, pares
        /// rechazados por no poder fundirse, y objetivos de las vistas dirigidas.</summary>
        public readonly int SwappedRenderers;
        public readonly int DeferredSwaps;
        public readonly int RejectedForFade;
        public readonly int SwapTargets;

        /// <summary>Factor de la capa (0..1) del follaje (máximo de SH-TR-01 y EX-02) y del clima (máximo de EX-06 y PP-02).</summary>
        public readonly float FoliageFactor;
        public readonly float WeatherFactor;

        public LevelCheckMeasures(bool built, SegmentMask segment, float secondsInSegment, int outlineKnown, int outlineLinked,
            int pickupsRegistered, int flammablesRegistered, int destructiblesRegistered, int soldiersRegistered,
            int swappedRenderers, int deferredSwaps, int rejectedForFade, int swapTargets, float foliageFactor, float weatherFactor)
        {
            Built = built;
            Segment = segment;
            SecondsInSegment = secondsInSegment;
            OutlineKnown = outlineKnown;
            OutlineLinked = outlineLinked;
            PickupsRegistered = pickupsRegistered;
            FlammablesRegistered = flammablesRegistered;
            DestructiblesRegistered = destructiblesRegistered;
            SoldiersRegistered = soldiersRegistered;
            SwappedRenderers = swappedRenderers;
            DeferredSwaps = deferredSwaps;
            RejectedForFade = rejectedForFade;
            SwapTargets = swapTargets;
            FoliageFactor = foliageFactor;
            WeatherFactor = weatherFactor;
        }
    }
}
