// VFXFinal · WP-13 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>Un daño o una muerte de soldado del cuadro, esperando el <c>LateUpdate</c> (lo junta <see cref="SpCombatAdapter"/>).</summary>
    public readonly struct SpCombatRecord
    {
        public readonly bool IsDeath;
        public readonly int Target;
        public readonly int Attacker;
        public readonly int Amount;
        public readonly int Remaining;
        public readonly bool Bullet;
        public readonly Vector3 BulletPoint;

        public SpCombatRecord(bool isDeath, int target, int attacker, int amount, int remaining, bool bullet, Vector3 bulletPoint)
        {
            IsDeath = isDeath;
            Target = target;
            Attacker = attacker;
            Amount = amount;
            Remaining = remaining;
            Bullet = bullet;
            BulletPoint = bulletPoint;
        }
    }
}
