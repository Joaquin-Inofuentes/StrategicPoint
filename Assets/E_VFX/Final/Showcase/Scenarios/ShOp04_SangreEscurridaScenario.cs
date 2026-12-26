// VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): segundo disparo a 2,5 s y de 40
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Estación SH-OP-04 (loop 8 s): un maniquí delante de dos paneles de pared. 0,5 alta del soldado y de los dos
    /// paneles como entidades; 1,0 disparo de 40 hacia el panel izquierdo (sangra el pecho y mancha la pared); 2,5
    /// segundo disparo de 40 hacia el panel derecho (el pecho suma cantidad, el panel derecho arranca fresco).
    /// <para>
    /// Ola 5: antes el segundo disparo era a 5,5 s y de 20; en el héroe (6,0 s) la mancha derecha recién nacía, sin
    /// chorros, y la diferencia neutro→héroe quedaba en 2,01 % contra un mínimo de 2 %. A 2,5 s, en el héroe las dos
    /// manchas ya chorrearon (la izquierda medio seca, la derecha fresca con los chorros casi enteros) y entre héroe y
    /// final las dos siguen secándose. El daño de 40 agranda las manchas (Cantidad 0,68 en la pared) y la vida de 200
    /// deja los mismos tres disparos extra por vuelta que antes con la interacción.
    /// </para>
    /// Anclas que arma el builder: "Soldado" (centro del pecho, entidad), "Pecho" (punto del golpe, en la cara del
    /// pecho), "ParedIzq" y "ParedDer" (centros de las esferas de los paneles, alineadas con el disparo).
    /// </summary>
    public sealed class ShOp04_SangreEscurridaScenario : TimelineScenario
    {
        public const string SoldierAnchor = "Soldado";
        public const string ChestAnchor = "Pecho";
        public const string LeftWallAnchor = "ParedIzq";
        public const string RightWallAnchor = "ParedDer";

        public const float SoldierRadius = 0.3f;
        public const float WallRadius = 0.25f;
        public const float SoldierHealth = 200f;
        public const float ShotDamage = 40f;

        public const float SpawnAt = 0.5f;
        public const float FirstShotAt = 1.0f;
        public const float SecondShotAt = 2.5f;

        private EntityId _soldier;
        private int _interactions;

        /// <summary>Id del soldado en la vuelta en curso (para tests).</summary>
        public EntityId Soldier => _soldier;

        protected override void Build()
        {
            _soldier = Context.World.AddEntity(EntityKind.Soldier, SoldierAnchor, SoldierRadius);
            Context.World.AddEntity(EntityKind.Prop, LeftWallAnchor, WallRadius);
            Context.World.AddEntity(EntityKind.Prop, RightWallAnchor, WallRadius);
            _interactions = 0;

            At(SpawnAt, Spawn);
            At(FirstShotAt, () => ShootToward(LeftWallAnchor));
            At(SecondShotAt, () => ShootToward(RightWallAnchor));
        }

        protected override void OnInteraction()
        {
            _interactions++;
            ShootToward((_interactions & 1) == 1 ? LeftWallAnchor : RightWallAnchor);
        }

        private void Spawn()
        {
            Context.Domain.Publish(new EntitySpawned(_soldier, EntityKind.Soldier, SoldierHealth, Context.World.PositionOf(_soldier)));
        }

        private void ShootToward(string wallAnchor)
        {
            Vector3 point = Context.Anchors.Position(ChestAnchor);
            Vector3 toWall = Context.Anchors.Position(wallAnchor) - point;
            Vector3 direction = toWall.sqrMagnitude > 1e-8f ? toWall.normalized : Context.Anchors.Forward;
            Context.Domain.Publish(new DamageRequested(_soldier, ShotDamage, DamageKind.Bullet, point, direction,
                Context.World.PositionOf(_soldier), EntityId.None));
        }
    }
}
