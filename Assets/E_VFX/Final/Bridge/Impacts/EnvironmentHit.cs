// VFXFinal · WP-12 · contrato v2-SP
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Un <c>EnvironmentHitEvent</c> del juego, traducido por el adaptador balístico.</summary>
    public readonly struct EnvironmentHit
    {
        public readonly EntityId Shooter;
        public readonly EnvironmentHitClass Class;
        public readonly Vector3 Point;

        /// <summary>Segundos del reloj del ámbito al recibirlo.</summary>
        public readonly float Time;

        public EnvironmentHit(EntityId shooter, EnvironmentHitClass hitClass, Vector3 point, float time)
        {
            Shooter = shooter;
            Class = hitClass;
            Point = point;
            Time = time;
        }
    }
}
