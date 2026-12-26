// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de LG-02 (loop de 6 s, estación Tarima): un maniquí enemigo de 100 de vida recibe 0,5 s cabeza (30),
    /// 1,7 s cuerpo (20, sin destello), 2,9 s cabeza (30) y 4,1 s cabeza (20, letal). E o clic: otro tiro a la cabeza de
    /// 10 desde un costado. Sólo publica comandos de dominio: <c>PlayerEntityChanged</c>, <c>HitZoneResolved</c> (la zona
    /// llega antes que el daño, como en StrategicPoint) y <c>DamageRequested</c>.
    /// </summary>
    public sealed class Lg02_DestelloCabezaScenario : TimelineScenario
    {
        public const string ChestAnchor = "Lg02_Pecho";
        public const string HeadAnchor = "Lg02_Cabeza";

        /// <summary>Id del "jugador" de la estación (no es una entidad del mundo: sólo lo usa HitAttributionModel).</summary>
        public const int PlayerIdValue = 930002;

        public const float TargetHealth = 100f;
        public const float ShooterDistance = 15f;
        public const float InteractionDamage = 10f;

        public static readonly float[] Times = { 0.5f, 1.7f, 2.9f, 4.1f };
        public static readonly HitZone[] Zones = { HitZone.Head, HitZone.Body, HitZone.Head, HitZone.Head };
        public static readonly float[] Damages = { 30f, 20f, 30f, 20f };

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
            for (int i = 0; i < Times.Length; i++)
            {
                At(Times[i], NextShot);
            }
        }

        protected override void OnInteraction()
        {
            Vector3 forward = Context.Anchors.Forward;
            Vector3 side = Vector3.Cross(Vector3.up, forward);
            float sign = Context.Random.Range(-1f, 1f) < 0f ? -1f : 1f;
            Shoot(HitZone.Head, InteractionDamage, (forward + side * (0.6f * sign)).normalized);
        }

        private void NextShot()
        {
            int index = _next < Zones.Length ? _next : Zones.Length - 1;
            _next++;
            Shoot(Zones[index], Damages[index], Context.Anchors.Forward);
        }

        private void Shoot(HitZone zone, float damage, Vector3 direction)
        {
            Vector3 chest = Context.Anchors.Position(ChestAnchor);
            Vector3 point = zone == HitZone.Head && Context.Anchors.Has(HeadAnchor) ? Context.Anchors.Position(HeadAnchor) : chest;
            Context.Domain.Publish(new HitZoneResolved(_player, _target, zone, point, direction, ShooterDistance));
            Context.Domain.Publish(new DamageRequested(_target, damage, DamageKind.Bullet, point, direction, chest, _player));
        }
    }
}
