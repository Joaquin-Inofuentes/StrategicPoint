// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Mock del juego de SH-TR-01 (8 s, ficha 5): viento suave desde el inicio, ráfaga fuerte a los 3,0 s, explosión al
    /// costado del parche a los 5,0 s (una granada de fragmentación con mecha corta lanzada en el ancla "Explosion": la
    /// explosión la publica el GrenadeModel) y calma a los 6,5 s. El caminante lo mueve su vista (PusherMover) con el
    /// reloj de la estación. Sólo publica comandos de dominio.
    /// </summary>
    public sealed class ShTr01_VegetacionVientoScenario : TimelineScenario
    {
        /// <summary>Ancla de la explosión (al costado del parche).</summary>
        public const string ExplosionAnchor = "Explosion";

        public const float LoopSeconds = 8f;
        public const float SoftWindSeconds = 0f;
        public const float GustSeconds = 3f;
        public const float FuseSeconds = 0.05f;
        public const float ExplosionSeconds = 5f;
        public const float CalmSeconds = 6.5f;

        public const float SoftWindSpeed = 2.5f;
        public const float SoftGustiness = 0.25f;
        public const float GustWindSpeed = 8f;
        public const float GustGustiness = 0.9f;
        public const float CalmWindSpeed = 0.6f;

        private Vector3 _windDirection;
        private Vector3 _explosionPoint;

        protected override void Build()
        {
            Vector3 forward = Context.Anchors != null ? Context.Anchors.Forward : Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 direction = right + forward * 0.35f;
            _windDirection = direction.sqrMagnitude > 1e-6f ? direction.normalized : Vector3.right;
            _explosionPoint = Context.Anchors != null ? Context.Anchors.Position(ExplosionAnchor) : Vector3.zero;

            At(SoftWindSeconds, () => Wind(SoftWindSpeed, SoftGustiness));
            At(GustSeconds, () => Wind(GustWindSpeed, GustGustiness));
            At(ExplosionSeconds - FuseSeconds, Explosion);
            At(CalmSeconds, () => Wind(CalmWindSpeed, 0f));
        }

        protected override void OnInteraction()
        {
            Explosion();
        }

        private void Wind(float speed, float gustiness)
        {
            Context.Domain.Publish(new WindChangeRequested(_windDirection, speed, gustiness));
        }

        private void Explosion()
        {
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, _explosionPoint, Vector3.zero, GrenadeKind.Fragmentation, FuseSeconds));
        }
    }
}
