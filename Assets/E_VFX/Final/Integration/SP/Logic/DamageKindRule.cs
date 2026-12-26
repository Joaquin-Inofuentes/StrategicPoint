// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.Logic
{
    /// <summary>
    /// Qué clase de daño fue un <c>DamageTakenEvent</c> del juego, que no lo dice. Señales que el puente junta en el
    /// mismo cuadro (anexo D SP, 4; S01, 6.2):
    /// <list type="number">
    /// <item>Bala: <c>Projectile.SerieDeImpactosEnSoldado</c> avanzó y el último soldado impactado es el blanco
    /// (<c>Combat/Projectile.cs:366</c>, antes de <c>TakeDamage</c> en <c>:382</c>).</item>
    /// <item>Cuerpo a cuerpo: un <c>MeleeAttackEvent</c> del mismo atacante en el cuadro (<c>Combat/WeaponHolder.cs:653</c>,
    /// después del daño).</item>
    /// <item>Caída: el atacante es el propio soldado (<c>Actors/SoldierMotor.cs:297</c>).</item>
    /// <item>Explosión: en el cuadro corrió <c>Projectile.ExplodeAt</c> (sus contadores, <c>Combat/Projectile.cs:1044-1049</c>, suben al final).</item>
    /// </list>
    /// Sin señal, bala (el caso más común). Lógica pura, sin escena (I-9 en espíritu): candidata a <c>Bridge/</c>.
    /// </summary>
    public static class DamageKindRule
    {
        public static DamageKind Resolve(bool bullet, bool melee, bool selfInflicted, bool explosionThisFrame)
        {
            if (bullet)
            {
                return DamageKind.Bullet;
            }

            if (melee)
            {
                return DamageKind.Melee;
            }

            if (selfInflicted)
            {
                return DamageKind.Fall;
            }

            return explosionThisFrame ? DamageKind.Explosion : DamageKind.Bullet;
        }

        /// <summary>Vida 0..1 (máximo no positivo: 0).</summary>
        public static float Ratio01(int value, int max)
        {
            if (max <= 0)
            {
                return 0f;
            }

            float ratio = (float)value / max;
            return ratio < 0f ? 0f : (ratio > 1f ? 1f : ratio);
        }
    }
}
