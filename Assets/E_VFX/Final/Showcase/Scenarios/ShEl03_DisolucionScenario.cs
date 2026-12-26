// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Estación SH-EL-03 (loop 6 s): tres maniquíes de pie (el del centro es el de la ficha; los de los costados dan área
    /// a la captura). Con los ajustes propios de la estación (caída 0,8 s, sangrado 0,8 s, disolución 3,0 s): 0,3 alta de
    /// los tres; 0,6 daño letal de bala en el pecho del central (0,5 y 0,7 los de los costados); VitalsModel publica la
    /// muerte y el ciclo de vida pasa por Cayendo, Muerto y Disolviendo (el central de 2,2 a 5,2); 6 reinicio.
    /// Anclas que arma el builder, por soldado: la del cuerpo (centro del pecho, entidad) y la del pecho (punto del golpe).
    /// </summary>
    public sealed class ShEl03_DisolucionScenario : TimelineScenario
    {
        public const string SoldierAnchor = "Soldado";
        public const string ChestAnchor = "Pecho";
        public const string LeftSoldierAnchor = "SoldadoIzq";
        public const string LeftChestAnchor = "PechoIzq";
        public const string RightSoldierAnchor = "SoldadoDer";
        public const string RightChestAnchor = "PechoDer";

        public const float SoldierRadius = 0.3f;
        public const float SoldierHealth = 100f;
        public const float LethalDamage = 150f;

        public const float SpawnAt = 0.3f;
        public const float LethalAt = 0.6f;
        public const float LeftLethalAt = 0.5f;
        public const float RightLethalAt = 0.7f;

        /// <summary>Ajustes de ciclo de vida de la estación (ficha 11).</summary>
        public const float FallSeconds = 0.8f;
        public const float BleedSeconds = 0.8f;
        public const float DissolveSeconds = 3.0f;

        private EntityId _soldier;
        private EntityId _left;
        private EntityId _right;

        /// <summary>Id del soldado central en la vuelta en curso (para tests).</summary>
        public EntityId Soldier => _soldier;

        /// <summary>Id del soldado de la izquierda (para tests).</summary>
        public EntityId LeftSoldier => _left;

        /// <summary>Id del soldado de la derecha (para tests).</summary>
        public EntityId RightSoldier => _right;

        /// <summary>Segundo del loop en que empieza la disolución del central con los ajustes de la estación (2,2).</summary>
        public static float DissolveStartsAt => LethalAt + FallSeconds + BleedSeconds;

        protected override void Build()
        {
            _soldier = Context.World.AddEntity(EntityKind.Soldier, SoldierAnchor, SoldierRadius);
            _left = Context.World.AddEntity(EntityKind.Soldier, LeftSoldierAnchor, SoldierRadius);
            _right = Context.World.AddEntity(EntityKind.Soldier, RightSoldierAnchor, SoldierRadius);
            At(SpawnAt, Spawn);
            At(LeftLethalAt, () => Kill(_left, LeftChestAnchor));
            At(LethalAt, () => Kill(_soldier, ChestAnchor));
            At(RightLethalAt, () => Kill(_right, RightChestAnchor));
        }

        private void Spawn()
        {
            SpawnOne(_left);
            SpawnOne(_soldier);
            SpawnOne(_right);
        }

        private void SpawnOne(EntityId id)
        {
            Context.Domain.Publish(new EntitySpawned(id, EntityKind.Soldier, SoldierHealth, Context.World.PositionOf(id)));
        }

        private void Kill(EntityId id, string chestAnchor)
        {
            Vector3 point = Context.Anchors.Has(chestAnchor) ? Context.Anchors.Position(chestAnchor) : Context.World.PositionOf(id);
            Vector3 toBody = Context.World.PositionOf(id) - point;
            Vector3 direction = toBody.sqrMagnitude > 1e-8f ? toBody.normalized : Context.Anchors.Forward;
            Context.Domain.Publish(new DamageRequested(id, LethalDamage, DamageKind.Bullet, point, direction,
                Context.World.PositionOf(id), EntityId.None));
        }
    }
}
