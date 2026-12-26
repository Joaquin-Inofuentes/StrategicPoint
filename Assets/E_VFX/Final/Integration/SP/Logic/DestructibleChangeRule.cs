// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Logic
{
    /// <summary>
    /// Cómo se lee lo que le pasó a un <c>ObstacleMarker</c> en un cuadro (anexo D SP, 4):
    /// <list type="bullet">
    /// <item>Sin derrumbe: golpe (<c>Hit</c>).</item>
    /// <item>Derrumbe con golpe en el mismo cuadro: <c>Collapsed</c> (la vida llegó a 0 en <c>TakeDamage</c>,
    /// <c>Presentation/ObstacleMarker.cs:177</c>).</item>
    /// <item>Derrumbe sin golpe: <c>Demolished</c> (<c>Demoler</c>, <c>:182</c>, no avisa golpe: carga, atropello,
    /// contagio vegetal).</item>
    /// </list>
    /// Causa: explosión o bala. Dirección: hacia el centro del objeto desde el punto del golpe; arriba si fue una
    /// explosión o si el punto es el centro. Lógica pura, sin escena: candidata a <c>Bridge/</c>.
    /// </summary>
    public static class DestructibleChangeRule
    {
        public static DestructibleChange Resolve(bool collapsed, bool hit)
        {
            if (!collapsed)
            {
                return DestructibleChange.Hit;
            }

            return hit ? DestructibleChange.Collapsed : DestructibleChange.Demolished;
        }

        public static DamageKind Cause(bool explosion)
        {
            return explosion ? DamageKind.Explosion : DamageKind.Bullet;
        }

        public static Vector3 Direction(Vector3 point, Vector3 center, bool explosion)
        {
            Vector3 toCenter = center - point;
            if (explosion || toCenter.sqrMagnitude < 1e-4f)
            {
                return Vector3.up;
            }

            return toCenter.normalized;
        }
    }
}
