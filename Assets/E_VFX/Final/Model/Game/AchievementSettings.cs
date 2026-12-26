// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Umbrales de los doce logros (anexo E SP, 2). Un campo numérico en 0, negativo o NaN se reemplaza por su valor
    /// por defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct AchievementSettings
    {
        public const int DefaultTiradorHeadshots = 5;
        public const int DefaultDobleBajaCount = 2;
        public const int DefaultTripleBajaCount = 3;
        public const int DefaultGranaderoKills = 2;
        public const float DefaultGranaderoWindowSeconds = 0.5f;
        public const float DefaultGranaderoRadiusMargin = 1f;
        public const int DefaultDemoledorCount = 10;
        public const int DefaultDerribatorresCount = 3;
        public const int DefaultMedicoRevives = 3;

        [Tooltip("Tirador: bajas con tiro a la cabeza.")]
        [Min(1)]
        public int TiradorHeadshots;

        [Tooltip("Doble baja: conteo mínimo de la multibaja.")]
        [Min(2)]
        public int DobleBajaCount;

        [Tooltip("Triple baja: conteo mínimo de la multibaja.")]
        [Min(2)]
        public int TripleBajaCount;

        [Tooltip("Granadero: bajas con una sola granada.")]
        [Min(1)]
        public int GranaderoKills;

        [Tooltip("Granadero: ventana (s) entre la explosión y la baja (en cualquier orden).")]
        [Min(0.01f)]
        public float GranaderoWindowSeconds;

        [Tooltip("Granadero: margen (m) que se suma al radio de la explosión.")]
        [Min(0.01f)]
        public float GranaderoRadiusMargin;

        [Tooltip("Demoledor: destruibles derrumbados.")]
        [Min(1)]
        public int DemoledorCount;

        [Tooltip("Derribatorres: torres de vigía tiradas.")]
        [Min(1)]
        public int DerribatorresCount;

        [Tooltip("Médico de combate: aliados reanimados.")]
        [Min(1)]
        public int MedicoRevives;

        [Tooltip("true = una explosión de granada o de vehículo sin autor conocido NO cuenta (por defecto cuenta si el puente no supo quién fue).")]
        public bool RequireKnownInstigator;

        [Tooltip("true = Veterano también con la victoria del Nivel 1 (por defecto sólo la de la Operación).")]
        public bool VeteranoAnyTrack;

        /// <summary>La tabla del anexo E SP, 2.</summary>
        public static AchievementSettings CreateDefault()
        {
            return new AchievementSettings
            {
                TiradorHeadshots = DefaultTiradorHeadshots,
                DobleBajaCount = DefaultDobleBajaCount,
                TripleBajaCount = DefaultTripleBajaCount,
                GranaderoKills = DefaultGranaderoKills,
                GranaderoWindowSeconds = DefaultGranaderoWindowSeconds,
                GranaderoRadiusMargin = DefaultGranaderoRadiusMargin,
                DemoledorCount = DefaultDemoledorCount,
                DerribatorresCount = DefaultDerribatorresCount,
                MedicoRevives = DefaultMedicoRevives,
                RequireKnownInstigator = false,
                VeteranoAnyTrack = false,
            };
        }

        /// <summary>Copia con los campos numéricos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public AchievementSettings Resolved()
        {
            AchievementSettings result = this;
            result.TiradorHeadshots = Positive(TiradorHeadshots, DefaultTiradorHeadshots);
            result.DobleBajaCount = DobleBajaCount >= 2 ? DobleBajaCount : DefaultDobleBajaCount;
            result.TripleBajaCount = TripleBajaCount >= 2 ? TripleBajaCount : DefaultTripleBajaCount;
            result.GranaderoKills = Positive(GranaderoKills, DefaultGranaderoKills);
            result.GranaderoWindowSeconds = MirrorMath.PositiveOr(GranaderoWindowSeconds, DefaultGranaderoWindowSeconds);
            result.GranaderoRadiusMargin = MirrorMath.PositiveOr(GranaderoRadiusMargin, DefaultGranaderoRadiusMargin);
            result.DemoledorCount = Positive(DemoledorCount, DefaultDemoledorCount);
            result.DerribatorresCount = Positive(DerribatorresCount, DefaultDerribatorresCount);
            result.MedicoRevives = Positive(MedicoRevives, DefaultMedicoRevives);
            return result;
        }

        private static int Positive(int value, int fallback)
        {
            return value > 0 ? value : fallback;
        }
    }
}
