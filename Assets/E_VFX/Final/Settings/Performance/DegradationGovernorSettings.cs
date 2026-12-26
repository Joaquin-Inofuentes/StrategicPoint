// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Parámetros de <see cref="DegradationGovernor"/>. El presupuesto de cuadro sale del perfil (Baja 33,3 ms = 30 cps;
    /// Media y Alta 16,7 ms = 60 cps) salvo que se dé uno: por ejemplo, el p95 de referencia medido con <c>-vfxoff</c> más
    /// el margen del plan (<see cref="FromReference"/>). Inmutable.
    /// </summary>
    public sealed class DegradationGovernorSettings
    {
        public DegradationGovernorSettings(float frameBudgetMs, float windowSeconds = 1f, int windowsToDegrade = 2, int windowsToRecover = 8,
            float recoverRatio = 0.8f, float cooldownSeconds = 2f, float quotaOverflowRatio = 1.1f)
        {
            FrameBudgetMs = frameBudgetMs > 0f ? frameBudgetMs : 16.7f;
            WindowSeconds = windowSeconds > 0.1f ? windowSeconds : 0.1f;
            WindowsToDegrade = windowsToDegrade > 0 ? windowsToDegrade : 1;
            WindowsToRecover = windowsToRecover > 0 ? windowsToRecover : 1;
            RecoverRatio = recoverRatio > 0f && recoverRatio < 1f ? recoverRatio : 0.8f;
            CooldownSeconds = cooldownSeconds >= 0f ? cooldownSeconds : 0f;
            QuotaOverflowRatio = quotaOverflowRatio >= 1f ? quotaOverflowRatio : 1f;
        }

        /// <summary>p95 de cuadro que no hay que pasar (ms).</summary>
        public float FrameBudgetMs { get; }

        /// <summary>Largo de cada ventana de evaluación (segundos de cuadro, sin escala).</summary>
        public float WindowSeconds { get; }

        /// <summary>Ventanas seguidas sobre el presupuesto para subir un nivel.</summary>
        public int WindowsToDegrade { get; }

        /// <summary>Ventanas seguidas holgadas para bajar un nivel.</summary>
        public int WindowsToRecover { get; }

        /// <summary>"Holgada" = p95 por debajo de presupuesto × esto, y uso por debajo de los cupos.</summary>
        public float RecoverRatio { get; }

        /// <summary>Espera mínima entre dos cambios de nivel.</summary>
        public float CooldownSeconds { get; }

        /// <summary>Uso por encima de cupo × esto cuenta como ventana sobre el presupuesto aunque el cuadro esté bien.</summary>
        public float QuotaOverflowRatio { get; }

        /// <summary>Presupuesto de cuadro por perfil (30 cps en Baja; 60 en Media y Alta).</summary>
        public static DegradationGovernorSettings ForProfile(QualityProfile profile)
        {
            return new DegradationGovernorSettings(profile == QualityProfile.Low ? 33.3f : 16.7f);
        }

        /// <summary>
        /// Presupuesto a partir de un p95 de referencia sin efectos: referencia + el menor de 15 % y 2,0 ms (anexo F SP, 6.2).
        /// </summary>
        public static DegradationGovernorSettings FromReference(float referenceP95Ms, PerformanceBudget budget)
        {
            PerformanceBudget b = budget ?? PerformanceBudget.ForBuild();
            return new DegradationGovernorSettings(referenceP95Ms + b.AllowedP95DeltaMs(referenceP95Ms));
        }
    }
}
