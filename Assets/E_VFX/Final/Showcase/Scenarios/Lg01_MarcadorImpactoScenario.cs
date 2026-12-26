// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de LG-01 (loop de 6 s, estación Monitor): un maniquí enemigo de 100 de vida recibe un disparo del jugador
    /// cada 1,2 s: 0,4 s cuerpo (20), 1,6 s cuerpo (25), 2,8 s cabeza (30) y 4,0 s cuerpo (25, letal). E o clic: otro
    /// disparo de 15 al cuerpo. Sólo publica comandos de dominio, como el puente en el juego:
    /// <c>PlayerEntityChanged</c> al empezar y, por disparo, <c>HitZoneResolved</c> + <c>DamageRequested</c> ->
    /// VitalsModel -> <c>DamageApplied</c> -> HitAttributionModel -> <c>HitConfirmed</c> -> controller -> <c>HitMarkerCue</c>.
    /// </summary>
    public sealed class Lg01_MarcadorImpactoScenario : TimelineScenario
    {
        public const string ChestAnchor = "Lg01_Pecho";
        public const string HeadAnchor = "Lg01_Cabeza";

        /// <summary>Id del "jugador" de la estación (no es una entidad del mundo: sólo lo usa HitAttributionModel).</summary>
        public const int PlayerIdValue = 930001;

        public const float FirstShotSeconds = 0.4f;
        public const float ShotIntervalSeconds = 1.2f;
        public const float TargetHealth = 100f;
        public const float ShooterDistance = 12f;
        public const float InteractionDamage = 15f;

        /// <summary>Los cuatro disparos del loop: zona y daño (suman la vida del maniquí: el último mata).</summary>
        public static readonly HitZone[] Zones = { HitZone.Body, HitZone.Body, HitZone.Head, HitZone.Body };
        public static readonly float[] Damages = { 20f, 25f, 30f, 25f };

        private EntityId _player;
        private EntityId _target;
        private int _next;

        protected override void Build()
        {
            _player = new EntityId(PlayerIdValue);
            _next = 0;
            Context.Domain.Publish(new PlayerEntityChanged(EntityId.None, _player));
            _target = Context.World.AddEntity(EntityKind.Enemy, ChestAnchor, 0.3f);
            Context.Domain.Publish(new EntitySpawned(_target, EntityKind.Enemy, TargetHealth, Context.Anchors.Position(ChestAnchor)));
            for (int i = 0; i < Zones.Length; i++)
            {
                At(FirstShotSeconds + ShotIntervalSeconds * i, NextShot);
            }
        }

        protected override void OnInteraction()
        {
            Shoot(HitZone.Body, InteractionDamage);
        }

        private void NextShot()
        {
            int index = _next < Zones.Length ? _next : Zones.Length - 1;
            _next++;
            Shoot(Zones[index], Damages[index]);
        }

        private void Shoot(HitZone zone, float damage)
        {
            Vector3 chest = Context.Anchors.Position(ChestAnchor);
            Vector3 point = zone == HitZone.Head && Context.Anchors.Has(HeadAnchor) ? Context.Anchors.Position(HeadAnchor) : chest;
            Vector3 direction = Context.Anchors.Forward;
            Context.Domain.Publish(new HitZoneResolved(_player, _target, zone, point, direction, ShooterDistance));
            Context.Domain.Publish(new DamageRequested(_target, damage, DamageKind.Bullet, point, direction, chest, _player));
        }
    }
}
