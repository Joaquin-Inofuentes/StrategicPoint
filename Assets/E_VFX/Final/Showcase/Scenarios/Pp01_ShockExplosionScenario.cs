// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// PP-01 · Shock de explosión (loop de 4 s), en la calle en miniatura del diorama:
    /// <list type="bullet">
    /// <item>0 s: pedido de bombardeo de un proyectil sobre el ancla "ExplosionA"; la estación usa una copia del
    /// instalador de BombardmentModel con el primer impacto a 0,5 s: explosión fuerte (potencia 1) cerca.</item>
    /// <item>2,0 s: granada de fragmentación soltada a 0,196 m del piso en "ExplosionB": toca el piso a los 0,2 s y
    /// estalla a 2,2 s (potencia 0,8, más lejos: shock medio).</item>
    /// </list>
    /// Interacción (E o clic): otra granada en "ExplosionA". Sólo publica comandos de dominio.
    /// </summary>
    public sealed class Pp01_ShockExplosionScenario : TimelineScenario
    {
        public const string AnchorA = "ExplosionA";
        public const string AnchorB = "ExplosionB";
        public const float BombardmentAt = 0f;
        public const float GrenadeAt = 2f;

        /// <summary>Altura desde la que se suelta la granada: cae en sqrt(2 · 0,196 / 9,81) = 0,2 s.</summary>
        public const float DropHeight = 0.196f;

        private Vector3 _a;
        private Vector3 _b;

        protected override void Build()
        {
            _a = Context.Anchors.Position(AnchorA);
            _b = Context.Anchors.Position(AnchorB);
            At(BombardmentAt, () => Context.Domain.Publish(new BombardmentRequested(_a, 0.05f, 1, 0f, 13)));
            At(GrenadeAt, () => Drop(_b));
        }

        protected override void OnInteraction()
        {
            Drop(_a);
        }

        private void Drop(Vector3 point)
        {
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, point + Vector3.up * DropHeight, Vector3.zero,
                GrenadeKind.Fragmentation, 3f));
        }
    }
}
