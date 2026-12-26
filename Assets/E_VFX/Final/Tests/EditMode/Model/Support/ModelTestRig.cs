// VFXFinal · WP-13B · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Ámbito mínimo para probar modelos: DomainBus real, ManualClock, Scheduler, XorShiftRandom y una lista de
    /// tickables. <see cref="Step"/> sigue el orden del ámbito real: reloj -> planificador -> tickables.
    /// </summary>
    internal sealed class ModelTestRig : IDisposable
    {
        private readonly List<ITickable> _tickables = new List<ITickable>();
        private readonly List<IDisposable> _owned = new List<IDisposable>();

        public ModelTestRig(int seed = 1)
        {
            Log = new ListLog();
            Bus = new DomainBus(Log);
            Clock = new ManualClock();
            Scheduler = new Scheduler(Clock, Log);
            Random = new XorShiftRandom(seed);
        }

        public ListLog Log { get; }

        public DomainBus Bus { get; }

        public ManualClock Clock { get; }

        public Scheduler Scheduler { get; }

        public XorShiftRandom Random { get; }

        /// <summary>Registra el modelo (tickable si corresponde) para liberarlo al final.</summary>
        public T Own<T>(T model) where T : IDisposable
        {
            _owned.Add(model);
            if (model is ITickable tickable)
            {
                _tickables.Add(tickable);
            }

            return model;
        }

        public FactRecorder<T> Record<T>() where T : struct, IDomainMessage
        {
            var recorder = new FactRecorder<T>(Bus, Clock);
            _owned.Add(recorder);
            return recorder;
        }

        /// <summary>Agenda una acción a <paramref name="seconds"/> del inicio del ámbito (como un TimelineScenario).</summary>
        public void At(float seconds, Action action)
        {
            Scheduler.After(seconds - Clock.Time, action);
        }

        public void Step(float deltaTime)
        {
            Clock.Advance(deltaTime);
            Scheduler.Tick(deltaTime);
            for (int i = 0; i < _tickables.Count; i++)
            {
                _tickables[i].Tick(deltaTime);
            }
        }

        /// <summary>Avanza hasta el tiempo absoluto <paramref name="time"/> con pasos de <paramref name="deltaTime"/>.</summary>
        public void RunTo(float time, float deltaTime = 1f / 60f)
        {
            while (Clock.Time < time - 1e-5f)
            {
                float remaining = time - Clock.Time;
                Step(remaining < deltaTime ? remaining : deltaTime);
            }
        }

        public void Run(float seconds, float deltaTime = 1f / 60f)
        {
            RunTo(Clock.Time + seconds, deltaTime);
        }

        public void Dispose()
        {
            for (int i = _owned.Count - 1; i >= 0; i--)
            {
                _owned[i].Dispose();
            }

            _owned.Clear();
            _tickables.Clear();
        }
    }

    /// <summary>Guarda cada mensaje de un tipo con el tiempo del reloj al recibirlo.</summary>
    internal sealed class FactRecorder<T> : IDisposable where T : struct, IDomainMessage
    {
        private readonly ISubscription _subscription;
        private readonly IClock _clock;

        public FactRecorder(IDomainBus bus, IClock clock)
        {
            _clock = clock;
            _subscription = bus.Subscribe<T>(OnMessage);
        }

        public List<T> Items { get; } = new List<T>();

        public List<float> Times { get; } = new List<float>();

        public int Count => Items.Count;

        public T Last => Items[Items.Count - 1];

        public T First => Items[0];

        public void Clear()
        {
            Items.Clear();
            Times.Clear();
        }

        public void Dispose()
        {
            _subscription.Dispose();
        }

        private void OnMessage(in T message)
        {
            Items.Add(message);
            Times.Add(_clock.Time);
        }
    }

    /// <summary>
    /// <see cref="ISpatialQuery"/> falso: entidades como esferas en una lista y, opcional, un piso plano.
    /// OverlapSphere devuelve las esferas que tocan la consulta (distancia entre centros &lt;= radio + radio propio).
    /// </summary>
    internal sealed class SphereWorldFake : ISpatialQuery
    {
        private readonly List<Body> _bodies = new List<Body>();

        public bool HasGround { get; set; }

        public float GroundHeight { get; set; }

        public SurfaceKind GroundSurface { get; set; } = SurfaceKind.Dirt;

        public int OverlapCalls { get; private set; }

        public int RaycastCalls { get; private set; }

        public EntityId Add(int id, EntityKind kind, Vector3 center, float radius, SurfaceKind surface = SurfaceKind.Flesh)
        {
            var entity = new EntityId(id);
            _bodies.Add(new Body(entity, kind, center, radius, surface));
            return entity;
        }

        public int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer)
        {
            OverlapCalls++;
            int count = 0;
            for (int i = 0; i < _bodies.Count && count < buffer.Length; i++)
            {
                Body body = _bodies[i];
                float distance = (body.Center - center).magnitude;
                if (distance <= radius + body.Radius)
                {
                    buffer[count++] = new SpatialHit(body.Id, body.Kind, body.Center, distance);
                }
            }

            return count;
        }

        public RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance)
        {
            RaycastCalls++;
            Vector3 d = direction.normalized;
            float best = float.MaxValue;
            RayHit result = default;
            for (int i = 0; i < _bodies.Count; i++)
            {
                Body body = _bodies[i];
                Vector3 m = origin - body.Center;
                float b = Vector3.Dot(m, d);
                float c = Vector3.Dot(m, m) - body.Radius * body.Radius;
                float discriminant = b * b - c;
                if (discriminant < 0f)
                {
                    continue;
                }

                float t = -b - Mathf.Sqrt(discriminant);
                if (t < 0f)
                {
                    t = 0f;
                }

                if (t <= maxDistance && t < best && (c <= 0f || b <= 0f))
                {
                    best = t;
                    Vector3 point = origin + d * t;
                    Vector3 normal = (point - body.Center).sqrMagnitude > 1e-10f ? (point - body.Center).normalized : -d;
                    result = new RayHit(true, point, normal, body.Surface, body.Id, t);
                }
            }

            if (HasGround && d.y < -1e-6f)
            {
                float t = (GroundHeight - origin.y) / d.y;
                if (t >= 0f && t <= maxDistance && t < best)
                {
                    result = new RayHit(true, origin + d * t, Vector3.up, GroundSurface, EntityId.None, t);
                }
            }

            return result;
        }

        private readonly struct Body
        {
            public readonly EntityId Id;
            public readonly EntityKind Kind;
            public readonly Vector3 Center;
            public readonly float Radius;
            public readonly SurfaceKind Surface;

            public Body(EntityId id, EntityKind kind, Vector3 center, float radius, SurfaceKind surface)
            {
                Id = id;
                Kind = kind;
                Center = center;
                Radius = radius;
                Surface = surface;
            }
        }
    }

    /// <summary><see cref="ISurfaceProbe"/> falso: piso de altura y material fijos (o una función de altura).</summary>
    internal sealed class FlatGroundFake : ISurfaceProbe
    {
        public FlatGroundFake(float height = 0f, SurfaceKind surface = SurfaceKind.Dirt)
        {
            Height = height;
            Surface = surface;
        }

        public float Height { get; set; }

        public SurfaceKind Surface { get; set; }

        /// <summary>Si no es null, reemplaza la altura fija.</summary>
        public Func<Vector3, float> HeightFunction { get; set; }

        public int SurfaceCalls { get; private set; }

        public int HeightCalls { get; private set; }

        public SurfaceKind SurfaceAt(Vector3 point)
        {
            SurfaceCalls++;
            return Surface;
        }

        public float GroundHeightAt(Vector3 point)
        {
            HeightCalls++;
            return HeightFunction != null ? HeightFunction(point) : Height;
        }
    }
}
