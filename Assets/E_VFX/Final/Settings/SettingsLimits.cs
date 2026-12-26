// VFXFinal · WP-14 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Rangos permitidos y valores por defecto de cada ajuste.</summary>
    public static class SettingsLimits
    {
        public const float MinIntensity = 0f;
        public const float MaxIntensity = 1.5f;

        public const float MinOutlineWidth = 0.5f;
        public const float MaxOutlineWidth = 8f;
        public const float DefaultOutlineWidth = 2f;

        public const float MinOutlineDistance = 0f;
        public const float MaxOutlineDistance = 200f;
        public const float DefaultOutlineMaxDistance = 60f;

        public const float MinRenderScale = 0.5f;
        public const float MaxRenderScale = 1.5f;

        public const float MinParticleBudget = 0.1f;
        public const float MaxParticleBudget = 1.5f;

        public const int MinDecals = 0;
        public const int MaxDecals = 400;

        public const float MinPrecipitation = 0f;
        public const float MaxPrecipitation = 1.5f;

        public const int MinOutlineBudget = 0;
        public const int MaxOutlineBudget = 64;

        /// <summary>Tope de intensidad de los efectos con destellos con "reducir destellos".</summary>
        public const float FlashCap = 0.5f;

        /// <summary>Segundos sin cambios antes de que <c>Tick</c> guarde.</summary>
        public const float SaveDebounceSeconds = 1f;
    }
}
