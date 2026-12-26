// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Etapa de daño de un destruible: 0 = entero ... StageCount - 1 = derrumbado.</summary>
    public readonly struct DamageStage
    {
        public readonly int Stage;
        public readonly int StageCount;
        public readonly float Integrity01;
        public readonly bool Collapsed;

        /// <summary>true si la etapa cambió respecto de la última vista de ese objeto.</summary>
        public readonly bool Changed;

        public DamageStage(int stage, int stageCount, float integrity01, bool collapsed, bool changed)
        {
            Stage = stage;
            StageCount = stageCount;
            Integrity01 = integrity01;
            Collapsed = collapsed;
            Changed = changed;
        }
    }
}
