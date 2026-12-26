// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Ajustes de <see cref="HitAttributionModel"/>. Un campo numérico en 0, negativo o NaN se reemplaza por su valor
    /// por defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct HitAttributionSettings
    {
        public const float DefaultZoneWindowSeconds = 0.25f;
        public const float DefaultAttackerWindowSeconds = 0.5f;
        public const float DefaultKillWindowSeconds = 6f;
        public const int DefaultKillPoints = 100;
        public const int DefaultHeadshotBonus = 50;
        public const float DefaultLongRangeMeters = 40f;
        public const int DefaultLongRangeBonus = 25;

        [Tooltip("Una zona (HitZoneResolved) vale para el daño del mismo blanco que llegue dentro de esta ventana (s).")]
        [Min(0.001f)]
        public float ZoneWindowSeconds;

        [Tooltip("El atacante de DamageObserved vale para el DamageApplied del mismo blanco dentro de esta ventana (s).")]
        [Min(0.001f)]
        public float AttackerWindowSeconds;

        [Tooltip("Sin asesino en la muerte, cuenta el autor del último golpe si fue dentro de esta ventana (s) (fuego, sangrado).")]
        [Min(0.001f)]
        public float KillWindowSeconds;

        [Tooltip("true = KillConfirmed lleva puntos (instalar ScoreModel); false = 0 puntos y LG-03 muestra los metros.")]
        public bool AwardPoints;

        [Tooltip("Puntos por baja.")]
        [Min(1)]
        public int KillPoints;

        [Tooltip("Puntos extra por baja con tiro a la cabeza.")]
        [Min(1)]
        public int HeadshotBonus;

        [Tooltip("Distancia (m) desde la que una baja suma el extra de larga distancia.")]
        [Min(0.01f)]
        public float LongRangeMeters;

        [Tooltip("Puntos extra por baja a larga distancia.")]
        [Min(1)]
        public int LongRangeBonus;

        [Tooltip("true = también confirma golpes y bajas sobre aliados (fuego amigo).")]
        public bool CountAllies;

        /// <summary>Ventanas de 0,25 s, 0,5 s y 6 s; sin puntos (100, +50 cabeza, +25 desde 40 m si se activan).</summary>
        public static HitAttributionSettings CreateDefault()
        {
            return new HitAttributionSettings
            {
                ZoneWindowSeconds = DefaultZoneWindowSeconds,
                AttackerWindowSeconds = DefaultAttackerWindowSeconds,
                KillWindowSeconds = DefaultKillWindowSeconds,
                AwardPoints = false,
                KillPoints = DefaultKillPoints,
                HeadshotBonus = DefaultHeadshotBonus,
                LongRangeMeters = DefaultLongRangeMeters,
                LongRangeBonus = DefaultLongRangeBonus,
                CountAllies = false,
            };
        }

        /// <summary>Copia con los campos numéricos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public HitAttributionSettings Resolved()
        {
            HitAttributionSettings result = this;
            result.ZoneWindowSeconds = MirrorMath.PositiveOr(ZoneWindowSeconds, DefaultZoneWindowSeconds);
            result.AttackerWindowSeconds = MirrorMath.PositiveOr(AttackerWindowSeconds, DefaultAttackerWindowSeconds);
            result.KillWindowSeconds = MirrorMath.PositiveOr(KillWindowSeconds, DefaultKillWindowSeconds);
            result.KillPoints = KillPoints > 0 ? KillPoints : DefaultKillPoints;
            result.HeadshotBonus = HeadshotBonus > 0 ? HeadshotBonus : DefaultHeadshotBonus;
            result.LongRangeMeters = MirrorMath.PositiveOr(LongRangeMeters, DefaultLongRangeMeters);
            result.LongRangeBonus = LongRangeBonus > 0 ? LongRangeBonus : DefaultLongRangeBonus;
            return result;
        }

        /// <summary>Puntos de una baja con estos ajustes (ya resueltos).</summary>
        public int PointsFor(bool headshot, float distance)
        {
            int points = KillPoints;
            if (headshot)
            {
                points += HeadshotBonus;
            }

            if (distance >= LongRangeMeters)
            {
                points += LongRangeBonus;
            }

            return points;
        }
    }
}
