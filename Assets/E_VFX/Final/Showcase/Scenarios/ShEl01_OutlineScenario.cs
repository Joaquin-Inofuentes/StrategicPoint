// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Estación de SH-EL-01 (8 s): seis objetos, uno por categoría, delante, detrás de una pared de listones (oclusión
    /// parcial) y detrás de un muro (totalmente tapado). 0,3 registra los seis en el OutlineModel; entre 1,3 y 2,0 un
    /// panel se desliza y tapa al enemigo (lo anima la vista); 4,0 realce sobre el arma (hover simulado); 5,5 muere el
    /// enemigo (VitalsModel -> EntityDied -> el OutlineModel apaga su contorno); 6,5 se apaga el realce; 8 reinicio.
    /// Sólo publica comandos de dominio.
    /// </summary>
    public sealed class ShEl01_OutlineScenario : TimelineScenario
    {
        public const string AllyKey = "Aliado";
        public const string ItemKey = "Item";
        public const string WeaponKey = "Arma";
        public const string ObjectiveKey = "Objetivo";
        public const string EnemyKey = "Enemigo";
        public const string EliteKey = "EnemigoEspecial";

        public const float RegisterAt = 0.3f;
        public const float HighlightOnAt = 4f;
        public const float EnemyDiesAt = 5.5f;
        public const float HighlightOffAt = 6.5f;
        public const float EnemyHealth = 100f;

        private EntityId _ally, _item, _weapon, _objective, _enemy, _elite;
        private bool _highlight;

        /// <summary>Entidades de la vuelta en curso (para tests).</summary>
        public EntityId Enemy => _enemy;

        public EntityId Weapon => _weapon;

        protected override void Build()
        {
            _highlight = false;
            IMockWorld world = Context.World;
            _ally = Add(world, EntityKind.Ally, AllyKey, 0.5f);
            _item = Add(world, EntityKind.Prop, ItemKey, 0.4f);
            _weapon = Add(world, EntityKind.Prop, WeaponKey, 0.4f);
            _objective = Add(world, EntityKind.Prop, ObjectiveKey, 0.45f);
            _enemy = Add(world, EntityKind.Enemy, EnemyKey, 0.5f);
            _elite = Add(world, EntityKind.Enemy, EliteKey, 0.55f);

            // El enemigo existe para el VitalsModel (así su muerte la decide el dominio, no el escenario).
            Context.Domain.Publish(new EntitySpawned(_enemy, EntityKind.Enemy, EnemyHealth, PositionOf(EnemyKey)));

            At(RegisterAt, RegisterAll);
            At(HighlightOnAt, () => Highlight(true));
            At(EnemyDiesAt, KillEnemy);
            At(HighlightOffAt, () => Highlight(false));
        }

        protected override void OnInteraction()
        {
            Highlight(!_highlight);
        }

        private void RegisterAll()
        {
            Register(_ally, OutlineCategory.Ally);
            Register(_item, OutlineCategory.Item);
            Register(_weapon, OutlineCategory.Weapon);
            Register(_objective, OutlineCategory.Objective);
            Register(_enemy, OutlineCategory.Enemy);
            Register(_elite, OutlineCategory.EnemyElite);
        }

        private void Register(EntityId id, OutlineCategory category)
        {
            // Prioridad = índice de categoría (plan, 9.1): gana la mayor.
            Context.Domain.Publish(new OutlineTargetRegistered(id, category, (int)category));
        }

        private void Highlight(bool on)
        {
            _highlight = on;
            Context.Domain.Publish(new OutlineHighlightRequested(_weapon, on));
        }

        private void KillEnemy()
        {
            Vector3 target = PositionOf(EnemyKey);
            Vector3 direction = Context.Anchors != null ? Context.Anchors.Forward : Vector3.forward;
            Context.Domain.Publish(new DamageRequested(_enemy, EnemyHealth * 2f, DamageKind.Bullet, target, direction, target, EntityId.None));
        }

        private Vector3 PositionOf(string key)
        {
            return Context.Anchors != null ? Context.Anchors.Position(key) : Vector3.zero;
        }

        private static EntityId Add(IMockWorld world, EntityKind kind, string key, float radius)
        {
            return world != null ? world.AddEntity(kind, key, radius) : EntityId.None;
        }
    }
}
