// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.View;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Mundo simulado de UNA estación y proveedor de sus puertos (contrato v1.1, C). Las entidades son esferas en una
    /// lista con posición de mundo; el suelo es un plano horizontal a la altura local de la estación.
    /// <list type="bullet">
    /// <item>Raycast: contra las esferas y el plano del suelo (el más cercano).</item>
    /// <item>SurfaceAt: la entidad o el ancla con superficie más cercana (dentro de su radio + 0,5 m), si no el suelo.</item>
    /// <item>Viewer: la cámara Primary del ámbito; si no hay, el ancla "Camara"; si no, el origen de la estación.</item>
    /// <item>Ids: asigna los Id a los EntityLink de SU estación (lista serializada + GetComponentsInChildren sobre la
    /// raíz de la estación). Nunca búsquedas globales.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MockWorld : PortsProviderBehaviour, IMockWorld, ISpatialQuery, ISurfaceProbe, IViewerProbe
    {
        /// <summary>Radio de la zona de superficie que crea <see cref="SetSurfaceAt"/> alrededor de un ancla.</summary>
        public const float SurfaceZoneRadius = 1f;

        /// <summary>Margen sobre el radio de una entidad para que su superficie cuente en <see cref="SurfaceAt"/>.</summary>
        public const float SurfaceTolerance = 0.5f;

        /// <summary>Radio que se usa si AddEntity recibe uno no positivo.</summary>
        public const float DefaultRadius = 0.5f;

        [Tooltip("Raíz de la estación (origen del espacio local). Si falta, este mismo objeto.")]
        [SerializeField] private Transform stationRoot;

        [SerializeField] private StationAnchors anchors;

        [Tooltip("Ámbito de la estación: su cámara Primary es el observador.")]
        [SerializeField] private SceneCompositionRoot composition;

        [Tooltip("EntityLink de la estación (los registra StationBuilder.Entity). Se suman los hijos de la estación.")]
        [SerializeField] private List<EntityLink> links = new List<EntityLink>();

        [SerializeField] private SurfaceKind defaultGroundSurface = SurfaceKind.Concrete;

        [Tooltip("Altura del suelo en espacio local de la estación (FloorHeight).")]
        [SerializeField] private float defaultGroundHeight;

        private readonly List<Entity> _entities = new List<Entity>();
        private readonly List<SurfaceZone> _zones = new List<SurfaceZone>();
        private readonly List<EntityLink> _allLinks = new List<EntityLink>();
        private readonly List<EntityLink> _found = new List<EntityLink>();
        private bool _linksCollected;
        private bool _groundOverridden;
        private SurfaceKind _groundSurface;
        private float _groundHeight;
        private int _nextId;
        private ILog _log = new NullLog();

        public int EntityCount => _entities.Count;

        public SurfaceKind GroundSurface => _groundOverridden ? _groundSurface : defaultGroundSurface;

        /// <summary>Altura del suelo en espacio local.</summary>
        public float GroundHeightLocal => _groundOverridden ? _groundHeight : defaultGroundHeight;

        /// <summary>Altura del suelo en mundo (Y).</summary>
        public float GroundHeightWorld => Origin.position.y + GroundHeightLocal;

        public IReadOnlyList<EntityLink> SerializedLinks => links;

        private Transform Origin => stationRoot != null ? stationRoot : transform;

        // ------------------------------------------------------------------ configuración (builders y StationRoot)

        public void Configure(Transform station, StationAnchors stationAnchors, SceneCompositionRoot stationComposition,
            SurfaceKind groundSurface, float groundHeightLocal)
        {
            stationRoot = station;
            anchors = stationAnchors;
            composition = stationComposition;
            defaultGroundSurface = groundSurface;
            defaultGroundHeight = groundHeightLocal;
        }

        /// <summary>Para builders: suelo por defecto de la estación.</summary>
        public void SetDefaultGround(SurfaceKind surface, float heightLocal)
        {
            defaultGroundSurface = surface;
            defaultGroundHeight = heightLocal;
        }

        /// <summary>Para builders: registra un EntityLink (idempotente).</summary>
        public void RegisterLink(EntityLink link)
        {
            if (link != null && !links.Contains(link))
            {
                links.Add(link);
            }

            _linksCollected = false;
        }

        public void SetLog(ILog log)
        {
            _log = log ?? new NullLog();
        }

        // ------------------------------------------------------------------ puertos

        public override void Register(IPortRegistry registry)
        {
            if (registry == null)
            {
                throw new ArgumentNullException(nameof(registry));
            }

            registry.Register<ISpatialQuery>(this);
            registry.Register<ISurfaceProbe>(this);
            registry.Register<IViewerProbe>(this);
            registry.Register<IMockWorld>(this);
        }

        // ------------------------------------------------------------------ IMockWorld

        public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
        {
            if (!(radius > 0f) || float.IsInfinity(radius))
            {
                _log.Warn("MockWorld: radio inválido (" + radius + ") para '" + anchorName + "'; se usa " + DefaultRadius + ".");
                radius = DefaultRadius;
            }

            Vector3 position = ResolvePosition(anchorName, out bool found);
            if (!found)
            {
                _log.Warn("MockWorld '" + Origin.name + "': no hay ancla ni EntityLink '" + anchorName + "'; la entidad queda en el centro.");
            }

            var id = new EntityId(++_nextId);
            SurfaceKind surface = DefaultSurfaceOf(kind);
            for (int i = 0; i < _zones.Count; i++)
            {
                if (string.Equals(_zones[i].Anchor, anchorName, StringComparison.Ordinal))
                {
                    surface = _zones[i].Surface;
                }
            }

            _entities.Add(new Entity(id, kind, anchorName, position, radius, surface));

            EnsureLinks();
            for (int i = 0; i < _allLinks.Count; i++)
            {
                EntityLink link = _allLinks[i];
                if (link != null && string.Equals(link.Key, anchorName, StringComparison.Ordinal))
                {
                    link.Assign(id);
                }
            }

            return id;
        }

        public void SetGround(SurfaceKind surface, float height)
        {
            _groundOverridden = true;
            _groundSurface = surface;
            _groundHeight = height;
        }

        public void SetSurfaceAt(string anchorName, SurfaceKind surface)
        {
            Vector3 position = ResolvePosition(anchorName, out bool found);
            if (!found)
            {
                _log.Warn("MockWorld '" + Origin.name + "': SetSurfaceAt sobre un ancla inexistente '" + anchorName + "'.");
            }

            bool replaced = false;
            for (int i = 0; i < _zones.Count; i++)
            {
                if (string.Equals(_zones[i].Anchor, anchorName, StringComparison.Ordinal))
                {
                    _zones[i] = new SurfaceZone(anchorName, position, surface);
                    replaced = true;
                }
            }

            if (!replaced)
            {
                _zones.Add(new SurfaceZone(anchorName, position, surface));
            }

            for (int i = 0; i < _entities.Count; i++)
            {
                if (string.Equals(_entities[i].Anchor, anchorName, StringComparison.Ordinal))
                {
                    _entities[i] = _entities[i].WithSurface(surface);
                }
            }
        }

        public Vector3 PositionOf(EntityId id)
        {
            int index = IndexOf(id);
            return index >= 0 ? _entities[index].Position : Vector3.zero;
        }

        public void SetPosition(EntityId id, Vector3 worldPosition)
        {
            int index = IndexOf(id);
            if (index >= 0)
            {
                _entities[index] = _entities[index].WithPosition(worldPosition);
            }
        }

        public void Clear()
        {
            _entities.Clear();
            _zones.Clear();
            _nextId = 0;
            _groundOverridden = false;
            EnsureLinks();
            for (int i = 0; i < _allLinks.Count; i++)
            {
                if (_allLinks[i] != null)
                {
                    _allLinks[i].Clear();
                }
            }
        }

        /// <summary>Datos de una entidad (para tests y depuración).</summary>
        public bool TryGetEntity(EntityId id, out EntityKind kind, out Vector3 position, out float radius, out SurfaceKind surface)
        {
            int index = IndexOf(id);
            if (index < 0)
            {
                kind = EntityKind.Unknown;
                position = Vector3.zero;
                radius = 0f;
                surface = GroundSurface;
                return false;
            }

            Entity entity = _entities[index];
            kind = entity.Kind;
            position = entity.Position;
            radius = entity.Radius;
            surface = entity.Surface;
            return true;
        }

        // ------------------------------------------------------------------ ISpatialQuery

        public int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer)
        {
            if (buffer == null || buffer.Length == 0)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < _entities.Count && count < buffer.Length; i++)
            {
                Entity entity = _entities[i];
                float distance = Vector3.Distance(center, entity.Position);
                if (distance <= radius + entity.Radius)
                {
                    buffer[count++] = new SpatialHit(entity.Id, entity.Kind, entity.Position, distance);
                }
            }

            return count;
        }

        public RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance)
        {
            float length = direction.magnitude;
            if (!(length > 1e-6f) || !(maxDistance > 0f))
            {
                return default;
            }

            Vector3 dir = direction / length;
            float best = float.PositiveInfinity;
            int bestEntity = -1;

            for (int i = 0; i < _entities.Count; i++)
            {
                Entity entity = _entities[i];
                Vector3 oc = origin - entity.Position;
                float b = Vector3.Dot(oc, dir);
                float c = Vector3.Dot(oc, oc) - entity.Radius * entity.Radius;
                float discriminant = b * b - c;
                if (discriminant < 0f)
                {
                    continue;
                }

                float root = Mathf.Sqrt(discriminant);
                float t = -b - root;
                if (t < 0f)
                {
                    t = -b + root;   // el origen está dentro de la esfera
                }

                if (t >= 0f && t <= maxDistance && t < best)
                {
                    best = t;
                    bestEntity = i;
                }
            }

            bool groundHit = false;
            float groundY = GroundHeightWorld;
            if (dir.y < -1e-6f)
            {
                float t = (groundY - origin.y) / dir.y;
                if (t >= 0f && t <= maxDistance && t < best)
                {
                    best = t;
                    groundHit = true;
                }
            }

            if (groundHit)
            {
                Vector3 point = origin + dir * best;
                return new RayHit(true, point, Vector3.up, SurfaceAt(point), EntityId.None, best);
            }

            if (bestEntity >= 0)
            {
                Entity entity = _entities[bestEntity];
                Vector3 point = origin + dir * best;
                Vector3 normal = point - entity.Position;
                normal = normal.sqrMagnitude > 1e-12f ? normal.normalized : -dir;
                return new RayHit(true, point, normal, entity.Surface, entity.Id, best);
            }

            return default;
        }

        // ------------------------------------------------------------------ ISurfaceProbe

        public SurfaceKind SurfaceAt(Vector3 point)
        {
            SurfaceKind result = GroundSurface;
            float best = float.PositiveInfinity;
            for (int i = 0; i < _entities.Count; i++)
            {
                Entity entity = _entities[i];
                float gap = Vector3.Distance(point, entity.Position) - entity.Radius;
                if (gap <= SurfaceTolerance && gap < best)
                {
                    best = gap;
                    result = entity.Surface;
                }
            }

            for (int i = 0; i < _zones.Count; i++)
            {
                SurfaceZone zone = _zones[i];
                float gap = Vector3.Distance(point, zone.Position) - SurfaceZoneRadius;
                if (gap <= SurfaceTolerance && gap < best)
                {
                    best = gap;
                    result = zone.Surface;
                }
            }

            return result;
        }

        public float GroundHeightAt(Vector3 point)
        {
            return GroundHeightWorld;
        }

        // ------------------------------------------------------------------ IViewerProbe

        public Vector3 Position => ViewerTransform().position;

        public Vector3 Forward => ViewerTransform().forward;

        private Transform ViewerTransform()
        {
            if (composition != null)
            {
                ViewCameras cameras = composition.Cameras;
                if (cameras != null)
                {
                    Camera primary = cameras.Primary;
                    if (primary != null)
                    {
                        return primary.transform;
                    }
                }
            }

            if (anchors != null && anchors.TryFind(StationAnchors.CameraName, out Transform cameraAnchor))
            {
                return cameraAnchor;
            }

            return Origin;
        }

        // ------------------------------------------------------------------ interno

        private Vector3 ResolvePosition(string anchorName, out bool found)
        {
            if (anchors != null && anchors.TryFind(anchorName, out Transform anchor))
            {
                found = true;
                return anchor.position;
            }

            EnsureLinks();
            for (int i = 0; i < _allLinks.Count; i++)
            {
                EntityLink link = _allLinks[i];
                if (link != null && string.Equals(link.Key, anchorName, StringComparison.Ordinal))
                {
                    found = true;
                    return link.transform.position;
                }
            }

            found = false;
            return anchors != null ? anchors.Center : Origin.position;
        }

        private void EnsureLinks()
        {
            if (_linksCollected)
            {
                return;
            }

            _allLinks.Clear();
            for (int i = 0; i < links.Count; i++)
            {
                if (links[i] != null && !_allLinks.Contains(links[i]))
                {
                    _allLinks.Add(links[i]);
                }
            }

            _found.Clear();
            Origin.GetComponentsInChildren(true, _found);
            for (int i = 0; i < _found.Count; i++)
            {
                if (!_allLinks.Contains(_found[i]))
                {
                    _allLinks.Add(_found[i]);
                }
            }

            _found.Clear();
            _linksCollected = true;
        }

        private int IndexOf(EntityId id)
        {
            if (id.IsNone)
            {
                return -1;
            }

            for (int i = 0; i < _entities.Count; i++)
            {
                if (_entities[i].Id == id)
                {
                    return i;
                }
            }

            return -1;
        }

        private SurfaceKind DefaultSurfaceOf(EntityKind kind)
        {
            switch (kind)
            {
                case EntityKind.Destructible: return SurfaceKind.Concrete;
                case EntityKind.Flammable: return SurfaceKind.Wood;
                case EntityKind.Prop: return SurfaceKind.Wood;
                case EntityKind.Player:
                case EntityKind.Soldier:
                case EntityKind.Enemy:
                case EntityKind.Ally:
                    return SurfaceKind.Flesh;
                default:
                    return GroundSurface;
            }
        }

        private readonly struct Entity
        {
            public readonly EntityId Id;
            public readonly EntityKind Kind;
            public readonly string Anchor;
            public readonly Vector3 Position;
            public readonly float Radius;
            public readonly SurfaceKind Surface;

            public Entity(EntityId id, EntityKind kind, string anchor, Vector3 position, float radius, SurfaceKind surface)
            {
                Id = id;
                Kind = kind;
                Anchor = anchor;
                Position = position;
                Radius = radius;
                Surface = surface;
            }

            public Entity WithPosition(Vector3 position)
            {
                return new Entity(Id, Kind, Anchor, position, Radius, Surface);
            }

            public Entity WithSurface(SurfaceKind surface)
            {
                return new Entity(Id, Kind, Anchor, Position, Radius, surface);
            }
        }

        private readonly struct SurfaceZone
        {
            public readonly string Anchor;
            public readonly Vector3 Position;
            public readonly SurfaceKind Surface;

            public SurfaceZone(string anchor, Vector3 position, SurfaceKind surface)
            {
                Anchor = anchor;
                Position = position;
                Surface = surface;
            }
        }
    }
}
