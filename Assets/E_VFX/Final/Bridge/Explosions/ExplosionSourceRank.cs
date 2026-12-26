// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Qué aviso describe mejor una explosión cuando llegan varios. La carga explica la caída de la torre o del
    /// búnker; la granada y el vehículo son más precisos que el eco genérico de proyectil. Sin estado.
    /// </summary>
    public static class ExplosionSourceRank
    {
        public static int Of(ExplosionSource source)
        {
            switch (source)
            {
                case ExplosionSource.Charge:
                    return 5;
                case ExplosionSource.HandGrenade:
                    return 4;
                case ExplosionSource.Vehicle:
                    return 3;
                case ExplosionSource.Structure:
                    return 2;
                case ExplosionSource.Projectile:
                    return 1;
                default:
                    return 0;
            }
        }
    }
}
