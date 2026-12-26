// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Pedido de bombardeo sobre un disco (lo escucha BombardmentModel).</summary>
    public readonly struct BombardmentRequested : IDomainCommand
    {
        /// <summary>Centro del disco (mundo).</summary>
        public readonly Vector3 Center;

        /// <summary>Radio del disco.</summary>
        public readonly float Radius;

        /// <summary>Cantidad de proyectiles.</summary>
        public readonly int Shells;

        /// <summary>Duración total del bombardeo.</summary>
        public readonly float DurationSeconds;

        /// <summary>Semilla de los puntos de impacto (mismo valor, mismos puntos).</summary>
        public readonly int Seed;

        public BombardmentRequested(Vector3 center, float radius, int shells, float durationSeconds, int seed)
        {
            Center = center;
            Radius = radius;
            Shells = shells;
            DurationSeconds = durationSeconds;
            Seed = seed;
        }
    }
}
