// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Cómo se resolvió un impacto de bala contra el mundo.</summary>
    public enum ImpactOrigin
    {
        /// <summary>Bala contra un collider (se conoce su nombre: superficie por prefab).</summary>
        BulletOnCollider = 0,

        /// <summary>Bala que bajó de la altura del suelo sin collider (<c>Projectile.cs:422</c>): superficie por tramo.</summary>
        BulletOnGroundPlane = 1,

        /// <summary>Bala contra un vehículo: metal.</summary>
        BulletOnVehicle = 2,

        /// <summary>Bala contra un obstáculo cuyo collider no se pudo leer: respaldo de cobertura.</summary>
        BulletOnUnknownObstacle = 3,
    }
}
