// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de LG-03 (loop de 8 s, arena interactiva): el tirador es el jugador y un maniquí enemigo cae a los 0,6 s
    /// de un disparo al cuerpo; a los 4 s cae otro, con tiro a la cabeza (anillo y número dorados). E o clic: "el
    /// visitante mata al maniquí" (uno nuevo, con tiro a la cabeza). Sólo publica comandos de dominio, los mismos que en el
    /// juego publica el puente: <c>PlayerEntityChanged</c> → <c>HitZoneResolved</c> → <c>DamageRequested</c> letal →
    /// VitalsModel → <c>EntityDied</c> → HitAttributionModel → <c>KillConfirmed</c> → controller → <c>KillConfirmCue</c>.
    /// </summary>
    public sealed class Lg03_BajaConfirmadaScenario : TimelineScenario
    {
        /// <summary>Ancla de los pies del primer maniquí.</summary>
        public const string TargetAnchor = "Maniqui";

        /// <summary>Ancla de los pies del segundo maniquí (y de los de la interacción).</summary>
        public const string SecondTargetAnchor = "Maniqui2";

        /// <summary>Ancla del tirador (el jugador).</summary>
        public const string ShooterAnchor = "Tirador";

        public const float FirstKillSeconds = 0.6f;
        public const float SecondKillSeconds = 4f;
        public const float LethalDamage = 500f;
        public const float EnemyHealth = 100f;

        /// <summary>Altura del pecho sobre los pies (punto del disparo).</summary>
        public const float ChestHeight = 1.3f;

        private EntityId _player;
        private EntityId _first;
        private EntityId _second;

        protected override void Build()
        {
            _player = Context.World.AddEntity(EntityKind.Player, ShooterAnchor, 0.3f);
            Context.Domain.Publish(new PlayerEntityChanged(EntityId.None, _player));
            _first = Spawn(TargetAnchor);
            _second = Spawn(SecondTargetAnchor);

            At(FirstKillSeconds, () => Kill(_first, HitZone.Body));
            At(SecondKillSeconds, () => Kill(_second, HitZone.Head));
        }

        protected override void OnInteraction()
        {
            EntityId fresh = Spawn(SecondTargetAnchor);
            Kill(fresh, HitZone.Head);
        }

        private EntityId Spawn(string anchor)
        {
            EntityId id = Context.World.AddEntity(EntityKind.Enemy, anchor, 0.35f);
            Context.Domain.Publish(new EntitySpawned(id, EntityKind.Enemy, EnemyHealth, Context.Anchors.Position(anchor)));
            return id;
        }

        private void Kill(EntityId target, HitZone zone)
        {
            Vector3 feet = Context.World.PositionOf(target);
            Vector3 shooter = Context.World.PositionOf(_player);
            Vector3 point = feet + Vector3.up * (zone == HitZone.Head ? ChestHeight + 0.35f : ChestHeight);
            Vector3 direction = point - (shooter + Vector3.up * 1.5f);
            float distance = direction.magnitude;
            direction = distance > 1e-4f ? direction / distance : Context.Anchors.Forward;

            Context.Domain.Publish(new HitZoneResolved(_player, target, zone, point, direction, distance));
            Context.Domain.Publish(new DamageRequested(target, LethalDamage, DamageKind.Bullet, point, direction, feet, _player));
        }
    }
}
