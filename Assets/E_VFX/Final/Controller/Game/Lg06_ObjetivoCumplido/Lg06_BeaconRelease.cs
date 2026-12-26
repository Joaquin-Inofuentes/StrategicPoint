// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Baliza cumplida o fallida que <see cref="Lg06_ObjetivoCumplidoController"/> tiene que pasar a oculta a los
    /// <see cref="DueTime"/> segundos (estado de presentación, no de juego).
    /// </summary>
    public readonly struct Lg06_BeaconRelease
    {
        public readonly int Index;
        public readonly Vector3 Position;
        public readonly ObjectiveKind Kind;
        public readonly float DueTime;

        public Lg06_BeaconRelease(int index, Vector3 position, ObjectiveKind kind, float dueTime)
        {
            Index = index;
            Position = position;
            Kind = kind;
            DueTime = dueTime;
        }
    }
}
