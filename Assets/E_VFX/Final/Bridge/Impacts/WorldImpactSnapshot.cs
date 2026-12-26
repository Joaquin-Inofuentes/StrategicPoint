// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Foto de los estáticos públicos de <c>SP.Combat.Projectile</c> que el adaptador lee al recibir cada
    /// <c>EnvironmentHitEvent</c> y en LateUpdate:
    /// <c>SerieDeImpactosDelMundo</c>, <c>UltimoColliderDelMundo</c> (nombre del collider, de su raíz y su
    /// ObstacleMarker), <c>ExplosionesConEfectoInmediato</c>, <c>ExplosionesDiferidas</c> y
    /// <c>ExplosionesSinEfectoPorCola</c>. El juego actualiza el collider y los contadores <b>después</b> de publicar
    /// el evento (S01, 6.4; <c>Projectile.cs:604/611</c> y <c>:1044</c>): por eso la foto tomada en el evento
    /// siguiente o en LateUpdate es la que describe al evento anterior.
    /// </summary>
    public readonly struct WorldImpactSnapshot
    {
        public readonly int ImpactSerial;
        public readonly string ColliderName;
        public readonly string RootName;
        public readonly bool HasObstacleMarker;
        public readonly bool MarkerIsExplosive;
        public readonly int ImmediateExplosions;
        public readonly int DeferredExplosions;
        public readonly int DroppedExplosions;

        public WorldImpactSnapshot(
            int impactSerial, string colliderName, string rootName, bool hasObstacleMarker, bool markerIsExplosive,
            int immediateExplosions, int deferredExplosions, int droppedExplosions)
        {
            ImpactSerial = impactSerial;
            ColliderName = colliderName;
            RootName = rootName;
            HasObstacleMarker = hasObstacleMarker;
            MarkerIsExplosive = markerIsExplosive;
            ImmediateExplosions = immediateExplosions;
            DeferredExplosions = deferredExplosions;
            DroppedExplosions = droppedExplosions;
        }
    }
}
