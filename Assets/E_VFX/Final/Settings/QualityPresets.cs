// VFXFinal · WP-14 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Valores de rendimiento que fija cada perfil de calidad. PROVISORIOS: el anexo E SP no da cifras; el Integrador
    /// o WP-13 (<c>BridgeSettingsAsset</c>) pueden ajustarlas sin tocar nada más.
    /// </summary>
    public static class QualityPresets
    {
        /// <summary>Aplica el perfil (Baja, Media o Alta) sobre rendimiento y escala de render. Auto se trata como Alta.</summary>
        public static void Apply(QualityProfile profile, SettingsData data)
        {
            PerformanceSettingsData p = data.performance;
            switch (profile)
            {
                case QualityProfile.Low:
                    data.renderScale = 0.75f;
                    p.particleBudget = 0.4f;
                    p.maxDecals = 60;
                    p.precipitationDensity = 0.4f;
                    p.outlineBudget = 8;
                    break;
                case QualityProfile.Medium:
                    data.renderScale = 0.9f;
                    p.particleBudget = 0.7f;
                    p.maxDecals = 120;
                    p.precipitationDensity = 0.7f;
                    p.outlineBudget = 16;
                    break;
                default:
                    data.renderScale = 1f;
                    p.particleBudget = 1f;
                    p.maxDecals = 200;
                    p.precipitationDensity = 1f;
                    p.outlineBudget = 24;
                    break;
            }
        }
    }
}
