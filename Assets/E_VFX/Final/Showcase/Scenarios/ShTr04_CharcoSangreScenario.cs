// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Estación SH-TR-04 (loop 8 s): piso de baldosas con un escalón de 5 cm y un maniquí tendido (cayó hacia +X). Con
    /// los ajustes propios de la estación (caída 1,0 s, sangrado largo): 0,5 alta del soldado y daño letal en la misma
    /// pasada; el ciclo de vida lo deja Muerto en 1,5 y el charco crece de 1,5 a 5,5 y se seca hasta 7,5; 8 reinicio.
    /// Ancla que arma el builder: "Soldado" (entidad; a la altura de la cadera, sobre los pies del tendido).
    /// </summary>
    public sealed class ShTr04_CharcoSangreScenario : TimelineScenario
    {
        public const string SoldierAnchor = "Soldado";

        public const float SoldierRadius = 0.3f;
        public const float SoldierHealth = 100f;
        public const float LethalDamage = 150f;
        public const float SpawnAndKillAt = 0.5f;

        /// <summary>Ajustes de ciclo de vida de la estación (ficha 8: el charco crece desde 1,5).</summary>
        public const float FallSeconds = 1.0f;
        public const float BleedSeconds = 20f;

        /// <summary>Dirección de la caída (el cuerpo tendido queda hacia +X desde el ancla).</summary>
        public static readonly Vector3 FallDirection = Vector3.right;

        private EntityId _soldier;

        /// <summary>Id del soldado en la vuelta en curso (para tests).</summary>
        public EntityId Soldier => _soldier;

        /// <summary>Segundo del loop en que el soldado queda Muerto (empieza el charco).</summary>
        public static float PoolStartsAt => SpawnAndKillAt + FallSeconds;

        protected override void Build()
        {
            _soldier = Context.World.AddEntity(EntityKind.Soldier, SoldierAnchor, SoldierRadius);
            At(SpawnAndKillAt, SpawnAndKill);
        }

        private void SpawnAndKill()
        {
            Vector3 position = Context.World.PositionOf(_soldier);
            Context.Domain.Publish(new EntitySpawned(_soldier, EntityKind.Soldier, SoldierHealth, position));
            Context.Domain.Publish(new DamageRequested(_soldier, LethalDamage, DamageKind.Bullet, position - FallDirection * 0.2f,
                FallDirection, position, EntityId.None));
        }
    }
}
