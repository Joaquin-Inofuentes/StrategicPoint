// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Mock del juego de SH-EL-04 (6 s, ficha 12): un bidón cortado con fuego delante de un fondo a franjas. A los 0,5 s
    /// se enciende un área de fuego en el bidón (una granada incendiaria de mecha corta en el ancla "Bidon": el área y su
    /// final a los 5,0 s los publica el GrenadeModel de la estación). Tecla E: otra incendiaria. Sólo publica comandos.
    /// </summary>
    public sealed class ShEl04_DistorsionCalorScenario : TimelineScenario
    {
        /// <summary>Ancla del fuego (centro del bidón, sobre el piso).</summary>
        public const string FireAnchor = "Bidon";

        public const float LoopSeconds = 6f;
        public const float FuseSeconds = 0.05f;
        public const float FireStartSeconds = 0.5f;

        private Vector3 _firePoint;

        protected override void Build()
        {
            _firePoint = Context.Anchors != null ? Context.Anchors.Position(FireAnchor) : Vector3.zero;
            At(FireStartSeconds - FuseSeconds, Ignite);
        }

        protected override void OnInteraction()
        {
            Ignite();
        }

        private void Ignite()
        {
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, _firePoint, Vector3.zero, GrenadeKind.Incendiary, FuseSeconds));
        }
    }
}
