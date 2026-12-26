// VFXFinal · WP-11 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Ajustes de <see cref="VitalsMirrorModel"/>. Los tiempos son de presentación (la cadena de estados de los efectos
    /// EC-04 y SH-EL-03); la vida y la muerte las decide el juego. Un campo en 0, negativo o NaN se reemplaza por su
    /// valor por defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct VitalsMirrorSettings
    {
        public const float DefaultHitSeconds = 0.25f;
        public const float DefaultFallSeconds = 0.9f;
        public const float DefaultBleedSeconds = 3.4f;
        public const float DefaultDissolveSeconds = 3f;
        public const float DefaultLateDamageSeconds = 0.25f;

        [Tooltip("Segundos en estado Golpeado tras un daño que no mata; después vuelve a Vivo.")]
        [Min(0.01f)]
        public float HitSeconds;

        [Tooltip("Segundos del estado Cayendo (de la muerte a quedar en el piso).")]
        [Min(0.01f)]
        public float FallSeconds;

        [Tooltip("Segundos del estado Muerto, tendido, antes de empezar a disolverse.")]
        [Min(0.01f)]
        public float BleedSeconds;

        [Tooltip("Segundos del estado Disolviendo; al terminar pasa a Retirado.")]
        [Min(0.01f)]
        public float DissolveSeconds;

        [Tooltip("Ventana después de la muerte en la que un daño letal que llega tarde (orden invertido) se informa igual, sin segunda muerte.")]
        [Min(0.01f)]
        public float LateDamageSeconds;

        [Tooltip("true = no publicar SoldierStateChanged (sólo DamageApplied y EntityDied).")]
        public bool SkipSoldierStates;

        /// <summary>Golpe 0,25 s, caída 0,9 s, tendido 3,4 s, disolución 3 s, ventana de daño tardío 0,25 s.</summary>
        public static VitalsMirrorSettings CreateDefault()
        {
            return new VitalsMirrorSettings
            {
                HitSeconds = DefaultHitSeconds,
                FallSeconds = DefaultFallSeconds,
                BleedSeconds = DefaultBleedSeconds,
                DissolveSeconds = DefaultDissolveSeconds,
                LateDamageSeconds = DefaultLateDamageSeconds,
                SkipSoldierStates = false,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public VitalsMirrorSettings Resolved()
        {
            VitalsMirrorSettings result = this;
            result.HitSeconds = MirrorMath.PositiveOr(HitSeconds, DefaultHitSeconds);
            result.FallSeconds = MirrorMath.PositiveOr(FallSeconds, DefaultFallSeconds);
            result.BleedSeconds = MirrorMath.PositiveOr(BleedSeconds, DefaultBleedSeconds);
            result.DissolveSeconds = MirrorMath.PositiveOr(DissolveSeconds, DefaultDissolveSeconds);
            result.LateDamageSeconds = MirrorMath.PositiveOr(LateDamageSeconds, DefaultLateDamageSeconds);
            return result;
        }
    }
}
