// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Clase de costo y "opcional" de cada uno de los 39 efectos (por código), y el factor de intensidad que les toca en un
    /// escalón de degradación. Opcionales = los que se pueden apagar sin perder información de juego (distorsión de
    /// calor, atmósfera, vidrio, trazadoras, cráteres, sangre escurrida, disolución, brasas). Nunca se apagan: logros
    /// (LG-*), outline (sólo baja su cupo) y viñeta de daño (PP-03). Sin asignaciones: el <c>switch</c> sobre cadenas
    /// compila a una tabla de hash. Una prueba exige que los 39 de <c>EffectRoster</c> estén clasificados.
    /// </summary>
    public static class EffectCostTable
    {
        /// <summary>Clase de costo del efecto; <see cref="EffectCostClass.Cheap"/> si el código no se conoce.</summary>
        public static EffectCostClass ClassOf(string effectCode)
        {
            switch (effectCode)
            {
                case "PS-01":
                case "PS-02":
                case "PS-03":
                case "PS-04":
                case "EX-01":
                case "EX-02":
                case "EX-03":
                case "EX-04":
                case "EX-06":
                case "EC-01":
                case "EC-02":
                case "SH-TR-03":
                case "SH-EL-02":
                    return EffectCostClass.Particles;
                case "SH-TR-04":
                case "EX-05":
                    return EffectCostClass.Decal;
                case "PP-01":
                case "PP-02":
                case "PP-03":
                case "SH-EL-04":
                    return EffectCostClass.Fullscreen;
                case "SH-OP-01":
                case "SH-OP-02":
                case "SH-OP-03":
                case "SH-OP-04":
                case "SH-TR-01":
                case "SH-TR-02":
                case "SH-EL-03":
                    return EffectCostClass.Material;
                case "SH-EL-01":
                    return EffectCostClass.Outline;
                case "LG-01":
                case "LG-02":
                case "LG-03":
                case "LG-04":
                case "LG-05":
                case "LG-06":
                case "LG-07":
                case "LG-08":
                case "LG-09":
                case "LG-10":
                    return EffectCostClass.Hud;
                default:
                    return EffectCostClass.Cheap;   // EC-03, EC-04 y cualquier código desconocido
            }
        }

        /// <summary>true si se puede apagar en los escalones con <see cref="DegradationStep.ShedOptional"/>.</summary>
        public static bool IsOptional(string effectCode)
        {
            switch (effectCode)
            {
                case "SH-EL-04":
                case "PP-02":
                case "SH-TR-02":
                case "EX-04":
                case "EX-05":
                case "SH-OP-04":
                case "SH-EL-03":
                case "SH-EL-02":
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>true si el código está en la tabla (para la prueba de cobertura).</summary>
        public static bool IsKnown(string effectCode)
        {
            return ClassOf(effectCode) != EffectCostClass.Cheap || effectCode == "EC-03" || effectCode == "EC-04";
        }

        /// <summary>
        /// Factor de intensidad (0..1) del efecto en el escalón: partículas × <c>ParticleFactor</c>, calcomanías ×
        /// <c>DecalFactor</c>, pantalla completa a la mitad con dos pasadas menos (salvo PP-03), el resto 1; un opcional
        /// en un escalón que los apaga, 0.
        /// </summary>
        public static float Factor(string effectCode, in DegradationStep step)
        {
            if (step.ShedOptional && IsOptional(effectCode))
            {
                return 0f;
            }

            switch (ClassOf(effectCode))
            {
                case EffectCostClass.Particles:
                    return Clamp01(step.ParticleFactor);
                case EffectCostClass.Decal:
                    return Clamp01(step.DecalFactor);
                case EffectCostClass.Fullscreen:
                    return effectCode == "PP-03" || step.PassesReduction < 2 ? 1f : 0.5f;
                default:
                    return 1f;
            }
        }

        private static float Clamp01(float v)
        {
            if (float.IsNaN(v) || v < 0f)
            {
                return 0f;
            }

            return v > 1f ? 1f : v;
        }
    }
}
