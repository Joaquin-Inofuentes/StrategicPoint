// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Baliza de objetivo (LG-06).</summary>
    public readonly struct ObjectiveBeaconCue : ICue
    {
        /// <summary>Índice del objetivo.</summary>
        public readonly int Index;

        /// <summary>Dónde está (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Activo, cumplido, fallido u oculto.</summary>
        public readonly ObjectiveState State;

        /// <summary>Tipo de objetivo (cambia el color).</summary>
        public readonly ObjectiveKind Kind;

        public ObjectiveBeaconCue(int index, Vector3 position, ObjectiveState state, ObjectiveKind kind)
        {
            Index = index;
            Position = position;
            State = state;
            Kind = kind;
        }
    }
}
