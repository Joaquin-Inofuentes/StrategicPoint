// VFXFinal · WP-29 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Cupos por perfil de calidad: los techos del anexo F SP, 6.2 (partículas 3000/8000/15000, calcomanías 16/32/64,
    /// outline 8/16/24, impacto 40/70/100 m, pasadas 1/2/3, viento 60 m/120 m/todo el sector) más el de grafos despiertos,
    /// que el anexo no da (24/48/96, propuesta de WP-29). Es la fuente de verdad; <c>Data/Game/Profiles/Quality_cupos.json</c>
    /// es su vista para leer y una prueba exige que coincidan.
    /// <para>Con los ajustes del jugador (<see cref="Resolve"/>) los techos sólo bajan: el multiplicador de partículas de
    /// WP-14 (<c>particleBudget</c>) es una fracción del presupuesto de diseño (el de Alta) y las calcomanías y el outline
    /// del jugador son topes directos. Así los presets de WP-14 (0,4/0,7/1; 60/120/200; 8/16/24) quedan dentro del
    /// plan sin tocar <c>QualityPresets</c>.</para>
    /// </summary>
    public static class QualityQuotaTable
    {
        public const int LowParticles = 3000;
        public const int MediumParticles = 8000;
        public const int HighParticles = 15000;

        public const int LowDecals = 16;
        public const int MediumDecals = 32;
        public const int HighDecals = 64;

        public const int LowOutline = 8;
        public const int MediumOutline = 16;
        public const int HighOutline = 24;

        public const float LowImpactMeters = 40f;
        public const float MediumImpactMeters = 70f;
        public const float HighImpactMeters = 100f;

        public const int LowPasses = 1;
        public const int MediumPasses = 2;
        public const int HighPasses = 3;

        public const float LowWindMeters = 60f;
        public const float MediumWindMeters = 120f;

        /// <summary>Grafos despiertos: propuesta de WP-29 (el anexo no lo fija).</summary>
        public const int LowGraphs = 24;
        public const int MediumGraphs = 48;
        public const int HighGraphs = 96;

        private static readonly QualityQuotas LowQuotas = new QualityQuotas(LowParticles, LowDecals, LowOutline, LowImpactMeters, LowPasses, LowWindMeters, LowGraphs);
        private static readonly QualityQuotas MediumQuotas = new QualityQuotas(MediumParticles, MediumDecals, MediumOutline, MediumImpactMeters, MediumPasses, MediumWindMeters, MediumGraphs);
        private static readonly QualityQuotas HighQuotas = new QualityQuotas(HighParticles, HighDecals, HighOutline, HighImpactMeters, HighPasses, float.PositiveInfinity, HighGraphs);

        /// <summary>
        /// Techos del perfil. <see cref="QualityProfile.Auto"/> sin resolver se trata como Alta, igual que
        /// <c>QualityPresets.Apply</c> (lo normal es pasar <c>SettingsService.EffectiveQuality</c>, que ya lo resolvió).
        /// </summary>
        public static QualityQuotas For(QualityProfile profile)
        {
            switch (profile)
            {
                case QualityProfile.Low:
                    return LowQuotas;
                case QualityProfile.Medium:
                    return MediumQuotas;
                default:
                    return HighQuotas;
            }
        }

        /// <summary>
        /// Techos del perfil limitados por los ajustes de rendimiento del jugador (null = sólo el perfil). Partículas =
        /// mín(techo, presupuesto de Alta × <c>particleBudget</c>); calcomanías = mín(techo, <c>maxDecals</c>); outline =
        /// mín(techo, <c>outlineBudget</c>). Lo demás, del perfil.
        /// </summary>
        public static QualityQuotas Resolve(QualityProfile effective, PerformanceSettingsData player)
        {
            QualityQuotas cap = For(effective);
            if (player == null)
            {
                return cap;
            }

            float budget = float.IsNaN(player.particleBudget) ? 1f : Math.Max(0f, player.particleBudget);
            int particles = (int)Math.Floor(HighParticles * (double)budget);
            var fromPlayer = new QualityQuotas(particles, player.maxDecals, player.outlineBudget, cap.ImpactDistanceMeters,
                cap.FullscreenPasses, cap.WindDistanceMeters, cap.ActiveGraphs);
            return cap.Min(fromPlayer);
        }
    }
}
