// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Viñeta de daño del jugador (PP-03).</summary>
    public readonly struct DamageVignetteCue : ICue
    {
        /// <summary>Golpe recién recibido (0..1).</summary>
        public readonly float Hit01;

        /// <summary>Cuánta vida falta (0 = sano, 1 = al borde de morir).</summary>
        public readonly float LowHealth01;

        /// <summary>Cuánto se está quemando (0..1).</summary>
        public readonly float Burning01;

        /// <summary>Dirección de donde vino el golpe (mundo, normalizada).</summary>
        public readonly Vector3 WorldDirection;

        public DamageVignetteCue(float hit01, float lowHealth01, float burning01, Vector3 worldDirection)
        {
            Hit01 = hit01;
            LowHealth01 = lowHealth01;
            Burning01 = burning01;
            WorldDirection = worldDirection;
        }
    }
}
