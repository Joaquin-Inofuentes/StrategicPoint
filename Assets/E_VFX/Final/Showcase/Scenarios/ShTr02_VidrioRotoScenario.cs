// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// SH-TR-02, loop de 6 s: 0,5 registra el vidrio (Glass, 30 de vida, 3 etapas); 1,0 bala de 10 (grietas cerca del
    /// impacto); 2,2 bala de 10 (la red crece); 3,5 explosión de 30 (estalla). La estación usa un instalador de
    /// Destructible con <c>PublishOnEveryHit</c> para que la primera bala, que no cambia de etapa, igual se vea.
    /// </summary>
    public sealed class ShTr02_VidrioRotoScenario : TimelineScenario
    {
        public const string GlassKey = "Vidrio";
        public const string ImpactAnchor = "Impacto";
        public const float MaxHealth = 30f;
        public const int StageCount = 3;
        public const float BulletDamage = 10f;
        public const float ExplosionDamage = 30f;

        private EntityId _glass;
        private Vector3 _center;
        private Vector3 _impact;

        protected override void Build()
        {
            _glass = Context.World.AddEntity(EntityKind.Destructible, GlassKey, 1f);
            _center = Context.Anchors.Position(GlassKey);
            _impact = Context.Anchors.Has(ImpactAnchor) ? Context.Anchors.Position(ImpactAnchor) : _center;

            At(0.5f, Register);
            At(1.0f, Bullet);
            At(2.2f, Bullet);
            At(3.5f, Explosion);
        }

        protected override void OnInteraction()
        {
            Bullet();   // E o clic: otra bala en el mismo punto
        }

        private void Register()
        {
            Context.Domain.Publish(new DestructibleRegistered(_glass, SurfaceKind.Glass, MaxHealth, StageCount, _center));
        }

        private void Bullet()
        {
            Context.Domain.Publish(new DamageRequested(_glass, BulletDamage, DamageKind.Bullet, _impact, Context.Anchors.Forward,
                _center, EntityId.None));
        }

        private void Explosion()
        {
            Context.Domain.Publish(new DamageRequested(_glass, ExplosionDamage, DamageKind.Explosion, _impact, Context.Anchors.Forward,
                _center, EntityId.None));
        }
    }
}
