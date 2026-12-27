// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using global::SP.Core;
using global::SP.Operacion;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Vidrios que se rompen → <c>BulletHit</c> con superficie <c>Glass</c> (anexo D SP, 4):
    /// <c>LuminariaRotaEvent</c> (<c>Core/Events.cs:200</c>, publicado en <c>Presentation/Luminaria.cs:36</c> con el punto
    /// del disparo; el juego no publica <c>EnvironmentHitEvent</c> en ese caso, <c>Combat/Projectile.cs:588-594</c>) y
    /// <c>ReflectorVigia.Roto</c> (<c>Operacion/ReflectorVigia.cs:46</c>, en <c>:357</c>). Sin tirador conocido: la dirección
    /// es hacia abajo (los trozos caen) y la normal hacia arriba. Dos avisos del mismo cuadro a menos de
    /// <see cref="DedupeDistance"/> son uno.
    /// </summary>
    public sealed class SpGlassAdapter : IDisposable
    {
        public const float DedupeDistance = 2f;

        /// <summary>Distancia (m) hasta la que una luminaria o reflector roto rompe el paño propio más cercano.</summary>
        public const float PaneReach = 14f;

        private readonly SpBridgeContext _context;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private int _lastFrame = -1;
        private Vector3 _lastPoint;

        public SpGlassAdapter(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _subs.Add(EventBus.Instance.Subscribe<LuminariaRotaEvent>(OnLampBroken));
            ReflectorVigia.Roto += OnSearchlightBroken;
        }

        public void Dispose()
        {
            _subs.Dispose();
            ReflectorVigia.Roto -= OnSearchlightBroken;
        }

        private void OnLampBroken(LuminariaRotaEvent evt)
        {
            Publish(evt.Point);
        }

        private void OnSearchlightBroken(ReflectorVigia searchlight)
        {
            if (searchlight != null)
            {
                Publish(searchlight.transform.position);
            }
        }

        private void Publish(Vector3 point)
        {
            int frame = Time.frameCount;
            if (frame == _lastFrame && (point - _lastPoint).sqrMagnitude < DedupeDistance * DedupeDistance)
            {
                return;
            }

            _lastFrame = frame;
            _lastPoint = point;
            _context.Commands.Publish(new BulletHit(point, Vector3.up, SurfaceKind.Glass, EntityId.None, Vector3.down, 0f));
            if (_context.Glass.TryNearest(point, PaneReach, out EntityId pane, out Vector3 center, out Vector3 normal))
            {
                _context.Commands.Publish(new BulletHit(center, normal, SurfaceKind.Glass, pane, -normal, 0f));
                PublishShatter(_context, pane, center, -normal);
            }
        }

        /// <summary>El paño estalla: el espejo de destruibles lo da por demolido y SH-TR-02 recibe la última etapa.</summary>
        public static void PublishShatter(SpBridgeContext context, EntityId pane, Vector3 point, Vector3 direction)
        {
            global::SP.Efectos.InfluenciaDeCampo.VidrioRoto(point, new Vector3(point.x, 0f, point.z));
            context.Commands.Publish(new DestructibleObserved(pane, DestructibleChange.Demolished, 0, 2, 0f, SurfaceKind.Glass,
                point, direction, DamageKind.Bullet, EntityId.None));
        }
    }
}
