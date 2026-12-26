// VFXFinal · WP-13 · contrato v2-SP
using global::SP.Actors;
using global::SP.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Lecturas de soldados que repiten los adaptadores: buscar por id (<c>ActorRegistry.FindById</c>,
    /// <c>Core/ActorRegistry.cs:142</c>; los vehículos usan -1, -2 o -3 y no son soldados), el centro del cuerpo y la
    /// dirección de un golpe desde el atacante. Sin estado; no asigna memoria.
    /// </summary>
    public static class SpActors
    {
        private const float ChestHeight = 1.1f;

        /// <summary>El soldado con ese id del juego, o null (ids no positivos: null).</summary>
        public static Soldier Find(int soldierId)
        {
            return soldierId > 0 ? ActorRegistry.FindById(soldierId) : null;
        }

        /// <summary>Centro del cuerpo (pecho) de un soldado.</summary>
        public static Vector3 Center(Soldier soldier)
        {
            return soldier.transform.position + Vector3.up * ChestHeight;
        }

        /// <summary>
        /// Dirección (normalizada) y distancia desde el atacante hasta <paramref name="point"/>. false (cero) si el
        /// atacante no es un soldado vivo en el registro.
        /// </summary>
        public static bool TryShot(int attackerId, Vector3 point, out Vector3 direction, out float distance)
        {
            Soldier attacker = Find(attackerId);
            if (attacker == null)
            {
                direction = Vector3.zero;
                distance = 0f;
                return false;
            }

            Vector3 from = attacker.EyeAnchor != null ? attacker.EyeAnchor.position : Center(attacker);
            Vector3 delta = point - from;
            distance = delta.magnitude;
            direction = distance > 1e-4f ? delta / distance : Vector3.zero;
            return true;
        }

        /// <summary>Dirección del golpe (cero si no se sabe).</summary>
        public static Vector3 ShotDirection(int attackerId, Vector3 point)
        {
            TryShot(attackerId, point, out Vector3 direction, out float _);
            return direction;
        }
    }
}
