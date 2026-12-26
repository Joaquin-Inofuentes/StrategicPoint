// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Mock del juego de SH-TR-03 (6 s, ficha 7): fogón. A los 0,3 s se enciende un área de fuego de radio 1,2 que dura
    /// 4,5 s (una granada incendiaria de mecha corta en el ancla "Fogon": el área la publica el GrenadeModel con los
    /// ajustes de la copia de la estación); calma al empezar, viento lateral a los 2,5 s; el área termina a los 4,8 s.
    /// Tecla E: otra incendiaria en el mismo lugar. Sólo publica comandos de dominio.
    /// </summary>
    public sealed class ShTr03_LlamasScenario : TimelineScenario
    {
        /// <summary>Ancla del fogón (centro, sobre el piso).</summary>
        public const string FireAnchor = "Fogon";

        public const float LoopSeconds = 6f;
        public const float FuseSeconds = 0.05f;
        public const float FireStartSeconds = 0.3f;
        public const float WindSeconds = 2.5f;
        public const float LateralWindSpeed = 6f;
        public const float LateralGustiness = 0.4f;

        private Vector3 _firePoint;
        private Vector3 _lateral;

        protected override void Build()
        {
            Vector3 forward = Context.Anchors != null ? Context.Anchors.Forward : Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            _lateral = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;
            _firePoint = Context.Anchors != null ? Context.Anchors.Position(FireAnchor) : Vector3.zero;

            At(0f, () => Context.Domain.Publish(new WindChangeRequested(_lateral, 0f, 0f)));
            At(FireStartSeconds - FuseSeconds, Ignite);
            At(WindSeconds, () => Context.Domain.Publish(new WindChangeRequested(_lateral, LateralWindSpeed, LateralGustiness)));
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
