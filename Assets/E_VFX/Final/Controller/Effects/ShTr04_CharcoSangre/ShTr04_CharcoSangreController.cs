// VFXFinal · A2 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de <see cref="ShTr04_CharcoSangreController"/>. Para valores iniciales usar <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct ShTr04_CharcoSangreControllerSettings
    {
        public const float DefaultRadius = 0.6f;
        public const float DefaultRadiusJitter = 0.2f;
        public const float DefaultGrowSeconds = 4f;
        public const float DefaultBodyCenterOffset = 1.0f;
        public const float DefaultRayDistance = 4f;
        public const float DefaultLingerSeconds = 6f;

        [Tooltip("Radio base del charco, en metros.")]
        [Min(0.05f)]
        public float Radius;

        [Tooltip("Variación del radio: se multiplica por un azar entre 1 - x y 1 + x (ficha 8: 0,8 a 1,2).")]
        [Range(0f, 0.9f)]
        public float RadiusJitter;

        [Tooltip("Segundos que tarda en crecer.")]
        [Min(0.05f)]
        public float GrowSeconds;

        [Tooltip("Distancia horizontal, en la dirección de la caída, desde la posición del soldado hasta el centro del cuerpo tendido.")]
        [Min(0f)]
        public float BodyCenterOffset;

        [Tooltip("Largo del rayo hacia abajo que busca el piso.")]
        [Min(0.1f)]
        public float RayDistance;

        [Tooltip("Segundos que el charco queda (seco) después de que el soldado se retira, antes de apagarse.")]
        [Min(0f)]
        public float LingerSeconds;

        public static ShTr04_CharcoSangreControllerSettings CreateDefault()
        {
            return new ShTr04_CharcoSangreControllerSettings
            {
                Radius = DefaultRadius,
                RadiusJitter = DefaultRadiusJitter,
                GrowSeconds = DefaultGrowSeconds,
                BodyCenterOffset = DefaultBodyCenterOffset,
                RayDistance = DefaultRayDistance,
                LingerSeconds = DefaultLingerSeconds,
            };
        }

        /// <summary>Copia con los valores no válidos reemplazados por los de defecto.</summary>
        public ShTr04_CharcoSangreControllerSettings Resolved()
        {
            ShTr04_CharcoSangreControllerSettings r = this;
            if (!(r.Radius > 0f) || float.IsInfinity(r.Radius)) { r.Radius = DefaultRadius; }
            if (!(r.RadiusJitter >= 0f) || r.RadiusJitter > 0.9f) { r.RadiusJitter = DefaultRadiusJitter; }
            if (!(r.GrowSeconds > 0f) || float.IsInfinity(r.GrowSeconds)) { r.GrowSeconds = DefaultGrowSeconds; }
            if (!(r.BodyCenterOffset >= 0f) || float.IsInfinity(r.BodyCenterOffset)) { r.BodyCenterOffset = DefaultBodyCenterOffset; }
            if (!(r.RayDistance > 0f) || float.IsInfinity(r.RayDistance)) { r.RayDistance = DefaultRayDistance; }
            if (!(r.LingerSeconds >= 0f) || float.IsInfinity(r.LingerSeconds)) { r.LingerSeconds = DefaultLingerSeconds; }
            return r;
        }
    }

    /// <summary>
    /// SH-TR-04 (ficha 8): charco de sangre bajo el caído. En <see cref="SoldierStateChanged"/>:
    /// <list type="bullet">
    /// <item>Dead: <see cref="BloodPoolCue"/> activo con id = el del soldado, centrado bajo el cuerpo tendido (posición +
    /// dirección horizontal de la caída x <c>BodyCenterOffset</c>, bajado al piso con un rayo si hay
    /// <see cref="ISpatialQuery"/>), radio de ajustes x azar (0,8 a 1,2) y segundos de crecimiento.</item>
    /// <item>Gone: después de <c>LingerSeconds</c>, el mismo cue inactivo (la vista lo funde y lo devuelve al pool).</item>
    /// </list>
    /// Guarda sólo las llamadas agendadas pendientes (para cancelarlas si el soldado vuelve a aparecer o al cerrar).
    /// </summary>
    public sealed class ShTr04_CharcoSangreController : ControllerBase
    {
        private readonly IScheduler _scheduler;
        private readonly IRandom _random;
        private readonly ISpatialQuery _spatial;
        private readonly ShTr04_CharcoSangreControllerSettings _settings;
        private readonly Dictionary<int, Pool> _pools = new Dictionary<int, Pool>();

        /// <param name="spatial">Puerto espacial para bajar el charco al piso; null = se usa la altura de la posición.</param>
        public ShTr04_CharcoSangreController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, IScheduler scheduler,
            IRandom random, ISpatialQuery spatial, ShTr04_CharcoSangreControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _spatial = spatial;
            _settings = settings.Resolved();
            On<SoldierStateChanged>(OnStateChanged);
            On<EntitySpawned>(OnSpawned);
        }

        /// <summary>Ajustes efectivos.</summary>
        public ShTr04_CharcoSangreControllerSettings Settings => _settings;

        /// <summary>Charcos activos (para tests).</summary>
        public int ActiveCount => _pools.Count;

        /// <summary>Centro horizontal del charco para un soldado en <paramref name="position"/> que cayó hacia <paramref name="direction"/>.</summary>
        public static Vector3 BodyCenter(Vector3 position, Vector3 direction, float offset)
        {
            var horizontal = new Vector3(direction.x, 0f, direction.z);
            return horizontal.sqrMagnitude > 1e-6f ? position + horizontal.normalized * offset : position;
        }

        protected override void OnDispose()
        {
            foreach (KeyValuePair<int, Pool> pair in _pools)
            {
                pair.Value.Linger?.Cancel();
            }

            _pools.Clear();
        }

        private void OnSpawned(in EntitySpawned command)
        {
            // Un soldado que reaparece con el mismo id (reinicio del loop) no hereda el apagado agendado del anterior.
            if (_pools.TryGetValue(command.Id.Value, out Pool pool))
            {
                pool.Linger?.Cancel();
                _pools.Remove(command.Id.Value);
            }
        }

        private void OnStateChanged(in SoldierStateChanged fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            int id = fact.Id.Value;
            if (fact.State == SoldierState.Dead)
            {
                if (_pools.TryGetValue(id, out Pool previous))
                {
                    previous.Linger?.Cancel();
                }

                FindGround(BodyCenter(fact.Position, fact.Direction, _settings.BodyCenterOffset), out Vector3 point, out Vector3 normal);
                float radius = _settings.Radius * _random.Range(1f - _settings.RadiusJitter, 1f + _settings.RadiusJitter);
                var pool = new Pool { Position = point, Normal = normal, Radius = radius };
                _pools[id] = pool;
                Cues.Publish(new BloodPoolCue(id, point, normal, radius, _settings.GrowSeconds, true));
            }
            else if (fact.State == SoldierState.Gone && _pools.TryGetValue(id, out Pool pool))
            {
                pool.Linger?.Cancel();
                if (_settings.LingerSeconds <= 0f)
                {
                    TurnOff(id);
                }
                else
                {
                    pool.Linger = _scheduler.After(_settings.LingerSeconds, () => TurnOff(id));
                }
            }
        }

        private void TurnOff(int id)
        {
            if (!_pools.TryGetValue(id, out Pool pool))
            {
                return;
            }

            _pools.Remove(id);
            Cues.Publish(new BloodPoolCue(id, pool.Position, pool.Normal, pool.Radius, 0f, false));
        }

        /// <summary>Baja el punto al piso: el primer contacto del rayo hacia abajo que no sea una entidad.</summary>
        private void FindGround(Vector3 from, out Vector3 point, out Vector3 normal)
        {
            point = from;
            normal = Vector3.up;
            if (_spatial == null)
            {
                return;
            }

            Vector3 origin = from;
            float remaining = _settings.RayDistance;
            for (int i = 0; i < 4 && remaining > 0f; i++)
            {
                RayHit hit = _spatial.Raycast(origin, Vector3.down, remaining);
                if (!hit.HasHit)
                {
                    return;
                }

                if (hit.Target.IsNone)
                {
                    point = hit.Point;
                    normal = hit.Normal.sqrMagnitude > 1e-6f ? hit.Normal.normalized : Vector3.up;
                    return;
                }

                // Otra entidad (o el mismo cuerpo): seguir bajando por debajo de ella.
                remaining -= hit.Distance + 0.02f;
                origin = hit.Point + Vector3.down * 0.02f;
            }
        }

        private sealed class Pool
        {
            public Vector3 Position;
            public Vector3 Normal;
            public float Radius;
            public IScheduledCall Linger;
        }
    }
}
