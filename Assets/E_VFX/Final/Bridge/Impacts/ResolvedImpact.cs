// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Un impacto de bala contra el mundo con su superficie ya resuelta (ver EnvironmentHitCorrelator).</summary>
    public readonly struct ResolvedImpact
    {
        public readonly EntityId Shooter;
        public readonly Vector3 Point;
        public readonly SurfaceKind Surface;
        public readonly SurfaceSource SurfaceSource;
        public readonly EnvironmentHitClass Class;
        public readonly ImpactOrigin Origin;

        public ResolvedImpact(
            EntityId shooter, Vector3 point, SurfaceKind surface, SurfaceSource surfaceSource, EnvironmentHitClass hitClass,
            ImpactOrigin origin)
        {
            Shooter = shooter;
            Point = point;
            Surface = surface;
            SurfaceSource = surfaceSource;
            Class = hitClass;
            Origin = origin;
        }

        /// <summary>El comando de Fase 1 (<c>BulletHit</c>); normal, dirección y daño los pone el adaptador.</summary>
        public BulletHit ToBulletHit(Vector3 normal, EntityId target, Vector3 direction, float damage)
        {
            return new BulletHit(Point, normal, Surface, target, direction, damage);
        }
    }
}
