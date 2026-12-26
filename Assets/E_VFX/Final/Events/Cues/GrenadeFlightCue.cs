// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Vuelo de una granada (EC-02); la vista integra la parábola. Active false = retirar.</summary>
    public readonly struct GrenadeFlightCue : ICue
    {
        /// <summary>Identificador de la granada.</summary>
        public readonly int GrenadeId;

        /// <summary>Punto de salida (mundo).</summary>
        public readonly Vector3 Origin;

        /// <summary>Velocidad inicial (m/s, mundo).</summary>
        public readonly Vector3 Velocity;

        /// <summary>Gravedad para la parábola: magnitud en m/s², actúa hacia -Y.</summary>
        public readonly float Gravity;

        /// <summary>Mecha restante.</summary>
        public readonly float FuseSeconds;

        /// <summary>true = en vuelo; false = retirar.</summary>
        public readonly bool Active;

        public GrenadeFlightCue(
            int grenadeId,
            Vector3 origin,
            Vector3 velocity,
            float gravity,
            float fuseSeconds,
            bool active)
        {
            GrenadeId = grenadeId;
            Origin = origin;
            Velocity = velocity;
            Gravity = gravity;
            FuseSeconds = fuseSeconds;
            Active = active;
        }
    }
}
