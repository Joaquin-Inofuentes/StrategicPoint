// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Estación EC-04 (arena, loop 12 s, interactiva): un enemigo (A, contorno rojo) delante de una pared y un aliado (B,
    /// contorno verde) atrás a la izquierda. Con el ciclo de vida por defecto (golpe 0,25; caída 0,9; sangrado 3,4;
    /// disolución 3,0):
    /// <list type="bullet">
    /// <item>0,5 alta de los dos y registro de sus contornos.</item>
    /// <item>1,2 bala de 30 al pecho de A, recta hacia la pared: salpicadura, sangre en el pecho y en la pared, pose de golpe.</item>
    /// <item>2,2 bala letal de 80 hacia abajo y atrás (toca el piso, no la pared): A se desploma (2,2-3,1) hacia la pared,
    /// el contorno se apaga, queda tendido y el charco crece (3,1), se disuelve desde la cabeza (6,5-9,5) y se retira.</item>
    /// <item>Interacción (E/clic): bala de 35 al próximo soldado vivo (A si sigue vivo, si no B).</item>
    /// </list>
    /// Anclas que arma el builder: "SoldadoA"/"SoldadoB" (centro del pecho, entidades), "PechoA"/"PechoB" (punto del
    /// golpe) y "Pared" (centro de la esfera de la pared, detrás del punto donde la toca la bala recta).
    /// </summary>
    public sealed class Ec04_MuerteSoldadoScenario : TimelineScenario
    {
        public const string SoldierAAnchor = "SoldadoA";
        public const string ChestAAnchor = "PechoA";
        public const string SoldierBAnchor = "SoldadoB";
        public const string ChestBAnchor = "PechoB";
        public const string WallAnchor = "Pared";

        public const float SoldierRadius = 0.3f;
        public const float WallRadius = 0.25f;
        public const float SoldierHealth = 100f;
        public const float FirstShotDamage = 30f;
        public const float LethalDamage = 80f;
        public const float InteractionDamage = 35f;

        public const float SpawnAt = 0.5f;
        public const float FirstShotAt = 1.2f;
        public const float LethalAt = 2.2f;

        /// <summary>Dirección de la bala letal: hacia abajo y atrás (toca el piso antes que la pared).</summary>
        public static readonly Vector3 LethalDirection = new Vector3(0.25f, -0.7f, 0.67f).normalized;

        private EntityId _a;
        private EntityId _b;
        private float _healthA;
        private float _healthB;

        /// <summary>Id del enemigo (A) en la vuelta en curso.</summary>
        public EntityId SoldierA => _a;

        /// <summary>Id del aliado (B) en la vuelta en curso.</summary>
        public EntityId SoldierB => _b;

        protected override void Build()
        {
            _a = Context.World.AddEntity(EntityKind.Enemy, SoldierAAnchor, SoldierRadius);
            _b = Context.World.AddEntity(EntityKind.Ally, SoldierBAnchor, SoldierRadius);
            Context.World.AddEntity(EntityKind.Prop, WallAnchor, WallRadius);
            _healthA = SoldierHealth;
            _healthB = SoldierHealth;

            At(SpawnAt, Spawn);
            At(FirstShotAt, () => Shoot(_a, ChestAAnchor, TowardWall(), FirstShotDamage));
            At(LethalAt, () => Shoot(_a, ChestAAnchor, LethalDirection, LethalDamage));
        }

        protected override void OnInteraction()
        {
            if (_healthA > 0f)
            {
                Shoot(_a, ChestAAnchor, TowardWall(), InteractionDamage);
            }
            else if (_healthB > 0f)
            {
                Vector3 toB = Context.World.PositionOf(_b) - Context.Anchors.Position(ChestBAnchor);
                Shoot(_b, ChestBAnchor, toB.sqrMagnitude > 1e-8f ? toB.normalized : Context.Anchors.Forward, InteractionDamage);
            }
        }

        private void Spawn()
        {
            Context.Domain.Publish(new EntitySpawned(_a, EntityKind.Enemy, SoldierHealth, Context.World.PositionOf(_a)));
            Context.Domain.Publish(new EntitySpawned(_b, EntityKind.Ally, SoldierHealth, Context.World.PositionOf(_b)));
            Context.Domain.Publish(new OutlineTargetRegistered(_a, OutlineCategory.Enemy, (int)OutlineCategory.Enemy));
            Context.Domain.Publish(new OutlineTargetRegistered(_b, OutlineCategory.Ally, (int)OutlineCategory.Ally));
        }

        private Vector3 TowardWall()
        {
            Vector3 toWall = Context.Anchors.Position(WallAnchor) - Context.Anchors.Position(ChestAAnchor);
            return toWall.sqrMagnitude > 1e-8f ? toWall.normalized : Context.Anchors.Forward;
        }

        private void Shoot(EntityId target, string chestAnchor, Vector3 direction, float damage)
        {
            if (target == _a)
            {
                _healthA -= damage;
            }
            else if (target == _b)
            {
                _healthB -= damage;
            }

            Vector3 point = Context.Anchors.Position(chestAnchor);
            Context.Domain.Publish(new DamageRequested(target, damage, DamageKind.Bullet, point, direction,
                Context.World.PositionOf(target), EntityId.None));
        }
    }
}
