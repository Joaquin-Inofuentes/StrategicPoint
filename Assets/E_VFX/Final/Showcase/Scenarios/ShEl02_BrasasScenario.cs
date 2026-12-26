// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de SH-EL-02 (8 s): una pila de escombros de hormigón con una viga es un solo destruible ("Escombros").
    /// A 0,5 s se registra y recibe una explosión que la hace cambiar de etapa: los restos quedan al rojo y se enfrían
    /// en 6 s (lo hace la vista). Sólo publica comandos de dominio.
    /// </summary>
    public sealed class ShEl02_BrasasScenario : TimelineScenario
    {
        /// <summary>Clave de la pila (ancla en su centro y EntityLink en la raíz de la pila).</summary>
        public const string PileKey = "Escombros";

        public const float ExplosionAt = 0.5f;

        public const float PileHealth = 100f;
        public const int PileStages = 4;
        public const float ExplosionDamage = 60f;

        private EntityId _pile;
        private Vector3 _center;
        private Vector3 _forward;

        /// <summary>Entidad de la pila en la vuelta en curso.</summary>
        public EntityId Pile => _pile;

        protected override void Build()
        {
            _pile = Context.World.AddEntity(EntityKind.Destructible, PileKey, 1.2f);
            _center = Context.Anchors.Position(PileKey);
            _forward = Context.Anchors.Forward;
            At(ExplosionAt, RegisterAndExplode);
        }

        private void RegisterAndExplode()
        {
            Context.Domain.Publish(new DestructibleRegistered(_pile, SurfaceKind.Concrete, PileHealth, PileStages, _center));
            // La explosión viene desde atrás y arriba de la pila (empuja hacia la cámara).
            Vector3 point = _center + Vector3.up * 0.3f - _forward * 0.2f;
            Vector3 direction = (-_forward + Vector3.down * 0.3f).normalized;
            Context.Domain.Publish(new DamageRequested(_pile, ExplosionDamage, DamageKind.Explosion, point, direction, _center, EntityId.None));
        }
    }
}
