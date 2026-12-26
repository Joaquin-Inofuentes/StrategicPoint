// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Puertos del mundo del juego (anexo D SP, 4): <see cref="ISpatialQuery"/>, <see cref="ISurfaceProbe"/>,
    /// <see cref="IViewerProbe"/> e <see cref="IEntityLocator"/>, con lo que StrategicPoint ya expone:
    /// <c>ActorRegistry.All</c> y <c>FindById</c> (<c>Core/ActorRegistry.cs:63</c>, <c>:142</c>), <c>Physics</c> sin
    /// asignar, <c>CamaraPrincipal.Actual</c> (<c>Core/CamaraPrincipal.cs:11</c>) y <c>PisoReal.Altura</c>
    /// (<c>Core/PisoReal.cs:15</c>). Sólo lee: no cambia nada del juego. No asigna memoria por consulta.
    /// </summary>
    public sealed class SpWorldPorts : ISpatialQuery, ISurfaceProbe, IViewerProbe, IEntityLocator
    {
        private const float HeadHeight = 1.65f;
        private const float ChestHeight = 1.1f;
        private const float GroundProbeUp = 2f;
        private const float GroundProbeLength = 8f;

        private readonly SpEntityIds _ids;
        private readonly SpSurfaceLookup _surfaces;

        public SpWorldPorts(SpEntityIds ids, SpSurfaceLookup surfaces)
        {
            _ids = ids ?? throw new ArgumentNullException(nameof(ids));
            _surfaces = surfaces ?? throw new ArgumentNullException(nameof(surfaces));
        }

        // ---- ISpatialQuery --------------------------------------------------------------------------------------

        public int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer)
        {
            if (buffer == null || buffer.Length == 0 || !(radius > 0f))
            {
                return 0;
            }

            Soldier player = SpPlayerLookup.Possessed();
            var all = ActorRegistry.All;
            float maxSqr = radius * radius;
            int count = 0;
            for (int i = 0; i < all.Count && count < buffer.Length; i++)
            {
                Soldier soldier = all[i];
                if (soldier == null || !soldier.Health.IsAlive || !soldier.gameObject.activeInHierarchy)
                {
                    continue;
                }

                Vector3 position = soldier.transform.position;
                float sqr = (position - center).sqrMagnitude;
                if (sqr <= maxSqr)
                {
                    buffer[count++] = new SpatialHit(SpEntityIds.ForSoldier(soldier.Id), SpPlayerLookup.KindOf(soldier, player),
                        position, Mathf.Sqrt(sqr));
                }
            }

            return count;
        }

        public RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance)
        {
            if (direction.sqrMagnitude < 1e-8f || !(maxDistance > 0f))
            {
                return default;
            }

            if (!Physics.Raycast(origin, direction.normalized, out RaycastHit hit, maxDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                return default;
            }

            var soldier = hit.collider.GetComponentInParent<Soldier>();
            EntityId target = soldier != null ? SpEntityIds.ForSoldier(soldier.Id) : EntityId.None;
            if (soldier == null && hit.collider.TryGetComponent(out View.EntityLink link) && link.HasId)
            {
                target = link.Id;   // paneles de SpLevelDressing (SH-OP-04) y objetivos con id
            }

            SurfaceKind surface = soldier != null ? SurfaceKind.Flesh : _surfaces.Classify(hit.collider, EnvironmentHitClass.Unknown);
            return new RayHit(true, hit.point, hit.normal, surface, target, hit.distance);
        }

        // ---- ISurfaceProbe --------------------------------------------------------------------------------------

        public SurfaceKind SurfaceAt(Vector3 point)
        {
            Vector3 from = point + Vector3.up * GroundProbeUp;
            if (Physics.Raycast(from, Vector3.down, out RaycastHit hit, GroundProbeLength, ~0, QueryTriggerInteraction.Ignore))
            {
                return _surfaces.Classify(hit.collider, EnvironmentHitClass.Ground);
            }

            return _surfaces.Ground;
        }

        public float GroundHeightAt(Vector3 point)
        {
            return PisoReal.Altura(point, out float y, out Vector3 _) ? y : point.y;
        }

        // ---- IViewerProbe ---------------------------------------------------------------------------------------

        public Vector3 Position
        {
            get
            {
                Camera camera = CamaraPrincipal.Actual;
                return camera != null ? camera.transform.position : Vector3.zero;
            }
        }

        public Vector3 Forward
        {
            get
            {
                Camera camera = CamaraPrincipal.Actual;
                return camera != null ? camera.transform.forward : Vector3.forward;
            }
        }

        // ---- IEntityLocator -------------------------------------------------------------------------------------

        public bool TryGetPosition(EntityId id, out Vector3 position)
        {
            if (TryGetTransform(id, out Transform transform))
            {
                position = transform.position;
                return true;
            }

            position = Vector3.zero;
            return false;
        }

        public bool TryGetAimPoint(EntityId id, HitZone zone, out Vector3 point)
        {
            if (id.Value > 0)
            {
                Soldier soldier = ActorRegistry.FindById(id.Value);
                if (soldier != null)
                {
                    point = AimPointOf(soldier, zone);
                    return true;
                }
            }
            else if (_ids.TryGetTransform(id, out Transform transform))
            {
                point = transform.position;
                return true;
            }

            point = Vector3.zero;
            return false;
        }

        /// <summary>Punto de un soldado para la zona: los ojos (o 1,65 m) para la cabeza, 1,1 m para el pecho.</summary>
        public static Vector3 AimPointOf(Soldier soldier, HitZone zone)
        {
            Vector3 feet = soldier.transform.position;
            if (zone == HitZone.Head)
            {
                return soldier.EyeAnchor != null ? soldier.EyeAnchor.position : feet + Vector3.up * HeadHeight;
            }

            return feet + Vector3.up * ChestHeight;
        }

        private bool TryGetTransform(EntityId id, out Transform transform)
        {
            if (id.Value > 0)
            {
                Soldier soldier = ActorRegistry.FindById(id.Value);
                transform = soldier != null ? soldier.transform : null;
                return transform != null;
            }

            return _ids.TryGetTransform(id, out transform);
        }
    }
}
