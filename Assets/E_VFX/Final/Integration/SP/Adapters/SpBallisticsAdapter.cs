// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Combat;
using global::SP.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Balas → <c>ShotFired</c> y <c>BulletHit</c> (anexo D SP, 4 y 4.1), para <c>BallisticsModel</c> en modo
    /// <c>ExternalHits</c>.
    /// <list type="bullet">
    /// <item><c>ShotFiredEvent</c> (<c>Core/Events.cs:48</c>) sale después de lanzar la bala
    /// (<c>Combat/WeaponHolder.cs:837</c>): la recién lanzada es la última de <c>Projectile.ActiveInstances</c>
    /// (<c>Combat/Projectile.cs:109</c>); de ella salen origen, dirección y rapidez (<c>Velocity</c>, <c>:99</c>). Daño 0:
    /// en <c>ExternalHits</c> el modelo no daña.</item>
    /// <item><c>EnvironmentHitEvent</c> (<c>Core/Events.cs:225</c>) sale antes de que el juego guarde el collider
    /// (<c>Combat/Projectile.cs:604</c>
    /// y <c>:611</c>) y cada explosión publica uno de suelo (<c>:1085</c>): se le pasa a
    /// <see cref="EnvironmentHitCorrelator"/> con la foto del instante y se resuelve en <c>LateUpdate</c> (PED-W12-01).
    /// Las balas a vehículos llevan vehículo, dirección y daño de <see cref="SpVehicleAdapter"/>.</item>
    /// </list>
    /// Va antes que <see cref="SpExplosionAdapter"/> en el <c>LateUpdate</c>: el correlador le informa explosiones al
    /// deduplicador.
    /// </summary>
    public sealed class SpBallisticsAdapter : ISpFrameFlush, IDisposable
    {
        private readonly SpBridgeContext _context;
        private readonly SpVehicleAdapter _vehicles;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private readonly List<ResolvedImpact> _impacts = new List<ResolvedImpact>(32);
        private readonly Queue<SpVehicleHit> _vehicleHits = new Queue<SpVehicleHit>(8);

        public SpBallisticsAdapter(SpBridgeContext context, SpVehicleAdapter vehicles)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _vehicles = vehicles ?? throw new ArgumentNullException(nameof(vehicles));
            _subs.Add(EventBus.Instance.Subscribe<ShotFiredEvent>(OnShotFired));
            global::DaVinci.VFXFinal.View.Effects.Ex04_TrazadorasView.ColorPorOrigen = ColorOfBulletAt;
            _subs.Add(EventBus.Instance.Subscribe<EnvironmentHitEvent>(OnEnvironmentHit));
        }

        public void Flush(float now)
        {
            SpSurfaceLookup surfaces = _context.Surfaces;
            _impacts.Clear();
            _context.Impacts.Flush(surfaces.SnapshotOfGame(), surfaces.Theme, surfaces.HasTheme, _impacts);
            for (int i = 0; i < _impacts.Count; i++)
            {
                Publish(_impacts[i]);
            }

            _impacts.Clear();
            _vehicleHits.Clear();
        }

        public void Dispose()
        {
            _subs.Dispose();
            _vehicleHits.Clear();
            global::DaVinci.VFXFinal.View.Effects.Ex04_TrazadorasView.ColorPorOrigen = null;
        }

        /// <summary>La trazadora del efecto sale del mismo color que la bala que nació en ese punto.</summary>
        private static Color? ColorOfBulletAt(Vector3 origin)
        {
            List<Projectile> live = Projectile.ActiveInstances;
            for (int i = live.Count - 1; i >= 0; i--)
            {
                if (live[i] != null && (live[i].OrigenDeVuelo - origin).sqrMagnitude < 0.25f)
                {
                    return live[i].ColorVisible;
                }
            }

            return null;
        }

        private void OnShotFired(ShotFiredEvent evt)
        {
            List<Projectile> live = Projectile.ActiveInstances;
            Projectile last = live.Count > 0 ? live[live.Count - 1] : null;
            if (last == null)
            {
                return;
            }

            Vector3 velocity = last.Velocity;
            float speed = velocity.magnitude;
            Vector3 direction = speed > 1e-4f ? velocity / speed : last.transform.forward;
            _context.Commands.Publish(new ShotFired(SpEntityIds.ForSoldier(evt.ShooterId), last.transform.position, direction, speed, 0f));
        }

        private void OnEnvironmentHit(EnvironmentHitEvent evt)
        {
            EnvironmentHitClass hitClass = ClassOf(evt.Kind);
            if (hitClass == EnvironmentHitClass.Vehicle)
            {
                _vehicles.TryTakeThisFrame(evt.Point, out EntityId vehicle, out Vector3 direction, out float damage);
                _vehicleHits.Enqueue(new SpVehicleHit(vehicle, direction, damage));
            }

            var hit = new EnvironmentHit(SpEntityIds.ForSoldier(evt.ShooterId), hitClass, evt.Point, _context.Now);
            _context.Impacts.Observe(in hit, _context.Surfaces.SnapshotOfGame());
        }

        private void Publish(in ResolvedImpact impact)
        {
            int shooter = impact.Shooter.Value;
            Vector3 direction = SpActors.ShotDirection(shooter, impact.Point);
            EntityId target = EntityId.None;
            float damage = 0f;
            if (impact.Origin == ImpactOrigin.BulletOnVehicle && _vehicleHits.Count > 0)
            {
                SpVehicleHit vehicleHit = _vehicleHits.Dequeue();
                target = vehicleHit.Vehicle;
                damage = vehicleHit.Damage;
                direction = vehicleHit.Direction.sqrMagnitude > 0f ? vehicleHit.Direction : direction;
            }

            bool plane = impact.Origin == ImpactOrigin.BulletOnGroundPlane || direction.sqrMagnitude < 1e-6f;
            Vector3 normal = plane ? Vector3.up : -direction;
            BulletHit bullet = impact.ToBulletHit(normal, target, direction, damage);
            if (target.IsNone && _context.Glass.TryHit(bullet.Point, out EntityId pane, out bool shatter))
            {
                _context.Commands.Publish(new BulletHit(bullet.Point, bullet.Normal, SurfaceKind.Glass, pane, bullet.Direction, damage));
                if (shatter)
                {
                    SpGlassAdapter.PublishShatter(_context, pane, bullet.Point, bullet.Direction);
                }

                return;
            }

            _context.Commands.Publish(bullet);
        }

        /// <summary>Clase del juego → clase del puente (mismo nombre).</summary>
        public static EnvironmentHitClass ClassOf(EnvironmentHitKind kind)
        {
            switch (kind)
            {
                case EnvironmentHitKind.Vehicle:
                    return EnvironmentHitClass.Vehicle;
                case EnvironmentHitKind.Obstacle:
                    return EnvironmentHitClass.Obstacle;
                default:
                    return EnvironmentHitClass.Ground;
            }
        }
    }
}
