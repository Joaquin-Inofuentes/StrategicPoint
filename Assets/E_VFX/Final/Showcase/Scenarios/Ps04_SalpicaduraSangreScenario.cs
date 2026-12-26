// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de PS-04 (loop de 4 s): un maniquí registrado como soldado con mucha vida (no muere) recibe dos
    /// disparos. 0,5 s: bala de 20 en el pecho hacia el fondo (salpicadura chica). 2,2 s: bala de 50 en diagonal
    /// (salpicadura grande). E o clic: otro disparo de 35 en una dirección al azar. Sólo publica comandos de dominio:
    /// VitalsModel -> DamageApplied -> controller -> BloodSplatterCue.
    /// </summary>
    public sealed class Ps04_SalpicaduraSangreScenario : TimelineScenario
    {
        /// <summary>Ancla del punto de impacto (el pecho del maniquí).</summary>
        public const string ChestAnchor = "Pecho";

        public const float FirstShotSeconds = 0.5f;
        public const float SecondShotSeconds = 2.2f;
        public const float FirstDamage = 20f;
        public const float SecondDamage = 50f;
        public const float InteractionDamage = 35f;
        public const float MannequinHealth = 1000f;

        private EntityId _soldier;
        private Vector3 _chest;

        protected override void Build()
        {
            _soldier = Context.World.AddEntity(EntityKind.Soldier, ChestAnchor, 0.3f);
            _chest = Context.Anchors.Position(ChestAnchor);
            Context.Domain.Publish(new EntitySpawned(_soldier, EntityKind.Soldier, MannequinHealth, _chest));

            At(FirstShotSeconds, FirstShot);
            At(SecondShotSeconds, SecondShot);
        }

        protected override void OnInteraction()
        {
            float side = Context.Random.Range(-0.9f, 0.9f);
            float up = Context.Random.Range(0.05f, 0.35f);
            Shoot(InteractionDamage, Direction(side, up, 0.8f), new Vector3(0f, Context.Random.Range(-0.1f, 0.1f), 0f));
        }

        private void FirstShot()
        {
            Shoot(FirstDamage, Direction(0.22f, 0.12f, 0.96f), new Vector3(0.04f, 0.05f, 0f));
        }

        private void SecondShot()
        {
            Shoot(SecondDamage, Direction(-0.75f, 0.25f, 0.6f), new Vector3(-0.06f, -0.04f, 0f));
        }

        /// <summary>Dirección en mundo armada sobre la estación: x a la derecha, y arriba, z hacia el fondo.</summary>
        private Vector3 Direction(float right, float up, float forward)
        {
            Vector3 f = Context.Anchors.Forward;
            Vector3 r = Vector3.Cross(Vector3.up, f);
            Vector3 d = r * right + Vector3.up * up + f * forward;
            return d.sqrMagnitude > 1e-8f ? d.normalized : f;
        }

        private void Shoot(float damage, Vector3 direction, Vector3 offset)
        {
            Vector3 point = _chest + offset;
            Context.Domain.Publish(new DamageRequested(_soldier, damage, DamageKind.Bullet, point, direction, _chest, EntityId.None));
        }
    }
}
