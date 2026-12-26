// VFXFinal · WP-13B · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>Ajustes de <see cref="GrenadeModel"/>. Un campo en 0 (o el struct sin inicializar) toma el valor por defecto.</summary>
    [Serializable]
    public struct GrenadeSettings
    {
        [Tooltip("Gravedad (m/s², hacia -Y) de la parábola. El controller de la granada debe usar el mismo valor.")]
        public float Gravity;

        [Tooltip("Rebotes antes de estallar al tocar el piso (0 = estalla en el primer contacto).")]
        [Min(0)]
        public int MaxBounces;

        [Tooltip("Fracción de la velocidad vertical que conserva al rebotar.")]
        [Range(0f, 1f)]
        public float Restitution;

        [Tooltip("Fracción de la velocidad horizontal que conserva al rebotar.")]
        [Range(0f, 1f)]
        public float Friction;

        [Tooltip("Velocidad vertical mínima (m/s) para rebotar; más lenta, estalla al tocar.")]
        public float MinBounceSpeed;

        [Tooltip("Radio de la explosión de la incendiaria (m).")]
        public float IncendiaryRadius;

        [Tooltip("Potencia de la explosión de la incendiaria (0..1).")]
        [Range(0f, 1f)]
        public float IncendiaryPower01;

        [Tooltip("Radio de la explosión de la granada de fragmentación (m).")]
        public float FragmentationRadius;

        [Tooltip("Potencia de la explosión de la granada de fragmentación (0..1).")]
        [Range(0f, 1f)]
        public float FragmentationPower01;

        [Tooltip("Radio del área de fuego que deja la incendiaria (m).")]
        public float FireRadius;

        [Tooltip("Duración del área de fuego (s).")]
        public float FireSeconds;

        [Tooltip("Mecha (s) cuando el lanzamiento trae 0 o menos.")]
        public float DefaultFuseSeconds;

        [Tooltip("Tope de vuelo (s): si no tocó el piso ni se agotó la mecha, estalla igual.")]
        public float MaxFlightSeconds;

        public static GrenadeSettings CreateDefault()
        {
            return new GrenadeSettings
            {
                Gravity = 9.81f,
                MaxBounces = 0,
                Restitution = 0.35f,
                Friction = 0.7f,
                MinBounceSpeed = 1f,
                IncendiaryRadius = 2.5f,
                IncendiaryPower01 = 0.5f,
                FragmentationRadius = 4f,
                FragmentationPower01 = 0.8f,
                FireRadius = 2.5f,
                FireSeconds = 7f,
                DefaultFuseSeconds = 3f,
                MaxFlightSeconds = 10f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto. MaxBounces 0 es válido.</summary>
        public GrenadeSettings WithDefaults()
        {
            GrenadeSettings d = CreateDefault();
            GrenadeSettings s = this;
            if (!(s.Gravity > 0f)) s.Gravity = d.Gravity;
            if (s.MaxBounces < 0) s.MaxBounces = 0;
            if (!(s.Restitution > 0f)) s.Restitution = d.Restitution;
            if (!(s.Friction > 0f)) s.Friction = d.Friction;
            if (!(s.MinBounceSpeed > 0f)) s.MinBounceSpeed = d.MinBounceSpeed;
            if (!(s.IncendiaryRadius > 0f)) s.IncendiaryRadius = d.IncendiaryRadius;
            if (!(s.IncendiaryPower01 > 0f)) s.IncendiaryPower01 = d.IncendiaryPower01;
            if (!(s.FragmentationRadius > 0f)) s.FragmentationRadius = d.FragmentationRadius;
            if (!(s.FragmentationPower01 > 0f)) s.FragmentationPower01 = d.FragmentationPower01;
            if (!(s.FireRadius > 0f)) s.FireRadius = d.FireRadius;
            if (!(s.FireSeconds > 0f)) s.FireSeconds = d.FireSeconds;
            if (!(s.DefaultFuseSeconds > 0f)) s.DefaultFuseSeconds = d.DefaultFuseSeconds;
            if (!(s.MaxFlightSeconds > 0f)) s.MaxFlightSeconds = d.MaxFlightSeconds;
            s.Restitution = Mathf.Clamp01(s.Restitution);
            s.Friction = Mathf.Clamp01(s.Friction);
            s.IncendiaryPower01 = Mathf.Clamp01(s.IncendiaryPower01);
            s.FragmentationPower01 = Mathf.Clamp01(s.FragmentationPower01);
            return s;
        }
    }

    /// <summary>
    /// Granadas en vuelo. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item><see cref="GrenadeThrown"/> -> <see cref="GrenadeFlightStarted"/> con un id nuevo. La trayectoria es
    /// analítica: <c>p(t) = origen + v·t + ½·g·t²</c>, g = (0, -Gravity, 0); no integra por cuadro, así que el
    /// resultado no depende del ritmo de cuadros.</item>
    /// <item>El contacto con el piso se busca contra <see cref="ISurfaceProbe.GroundHeightAt"/> (muestreo fino y
    /// bisección). Con rebotes disponibles (y velocidad vertical suficiente) publica <see cref="GrenadeBounced"/> y
    /// sigue con la velocidad reflejada; si no, estalla en el punto de contacto.</item>
    /// <item>Si la mecha se agota antes, estalla en <c>p(mecha)</c>; también al pasar <c>MaxFlightSeconds</c>.</item>
    /// <item><see cref="ExplosionOccurred"/>: Incendiary o Grenade según el tipo, superficie del puerto, normal
    /// hacia arriba. La incendiaria publica además <see cref="FireAreaStarted"/> en el suelo debajo del estallido
    /// y, a los <c>FireSeconds</c> (por <see cref="IScheduler"/>), <see cref="FireAreaEnded"/>.</item>
    /// </list>
    /// El estallido se publica en el Tick en que el reloj pasa el instante de contacto o de mecha.
    /// </summary>
    public sealed class GrenadeModel : IDisposable, ITickable
    {
        private const float ContactSampleSeconds = 1f / 240f;
        private const int BisectionSteps = 24;
        private const float BounceLift = 1e-3f;

        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly IScheduler _scheduler;
        private readonly ISurfaceProbe _surface;
        private readonly GrenadeSettings _settings;
        private readonly ISubscription _subscription;
        private readonly List<Grenade> _flying = new List<Grenade>();
        private readonly List<IScheduledCall> _calls = new List<IScheduledCall>();
        private int _nextGrenadeId = 1;
        private int _nextAreaId = 1;
        private bool _disposed;

        public GrenadeModel(IDomainBus domain, IClock clock, IScheduler scheduler, ISurfaceProbe surface, GrenadeSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _surface = surface ?? throw new ArgumentNullException(nameof(surface));
            _settings = settings.WithDefaults();
            _subscription = _domain.Subscribe<GrenadeThrown>(OnGrenadeThrown);
        }

        public GrenadeSettings Settings => _settings;

        /// <summary>Granadas en vuelo.</summary>
        public int FlyingCount => _flying.Count;

        /// <summary>Posición analítica de una parábola con la gravedad de estos ajustes.</summary>
        public Vector3 PositionAt(Vector3 origin, Vector3 velocity, float seconds)
        {
            return origin + velocity * seconds + new Vector3(0f, -0.5f * _settings.Gravity * seconds * seconds, 0f);
        }

        public void Tick(float deltaTime)
        {
            if (_disposed)
            {
                return;
            }

            float now = _clock.Time;
            for (int i = 0; i < _flying.Count; i++)
            {
                Grenade grenade = _flying[i];
                if (!grenade.Exploded)
                {
                    Advance(grenade, now);
                }
            }

            _flying.RemoveAll(HasExploded);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscription.Dispose();
            for (int i = 0; i < _calls.Count; i++)
            {
                _calls[i].Cancel();
            }

            _calls.Clear();
            _flying.Clear();
        }

        private static bool HasExploded(Grenade grenade)
        {
            return grenade.Exploded;
        }

        private void OnGrenadeThrown(in GrenadeThrown message)
        {
            if (_disposed)
            {
                return;
            }

            float fuse = message.FuseSeconds > 0f ? message.FuseSeconds : _settings.DefaultFuseSeconds;
            var grenade = new Grenade
            {
                Id = _nextGrenadeId++,
                Kind = message.Kind,
                LaunchTime = _clock.Time,
                SegmentStart = 0f,
                SegmentOrigin = message.Origin,
                SegmentVelocity = message.Velocity,
                Fuse = fuse,
                BouncesLeft = _settings.MaxBounces,
            };
            _flying.Add(grenade);
            _domain.Publish(new GrenadeFlightStarted(grenade.Id, message.Origin, message.Velocity, fuse, message.Kind));
        }

        private void Advance(Grenade grenade, float now)
        {
            float flight = now - grenade.LaunchTime;
            float limit = Mathf.Min(grenade.Fuse, _settings.MaxFlightSeconds);
            for (int guard = 0; guard <= _settings.MaxBounces + 1; guard++)
            {
                float segmentEnd = Mathf.Min(flight, limit) - grenade.SegmentStart;
                float from = grenade.Checked;
                if (segmentEnd > from && FindContact(grenade, from, segmentEnd, out float contact))
                {
                    Vector3 point = PositionAt(grenade.SegmentOrigin, grenade.SegmentVelocity, contact);
                    float ground = _surface.GroundHeightAt(point);
                    point.y = ground;
                    Vector3 velocity = grenade.SegmentVelocity + new Vector3(0f, -_settings.Gravity * contact, 0f);
                    if (grenade.BouncesLeft > 0 && -velocity.y * _settings.Restitution >= _settings.MinBounceSpeed)
                    {
                        grenade.BouncesLeft--;
                        _domain.Publish(new GrenadeBounced(grenade.Id, point, Vector3.up));
                        grenade.SegmentStart += contact;
                        grenade.SegmentOrigin = new Vector3(point.x, ground + BounceLift, point.z);
                        grenade.SegmentVelocity = new Vector3(velocity.x * _settings.Friction,
                            -velocity.y * _settings.Restitution, velocity.z * _settings.Friction);
                        grenade.Checked = 0f;
                        continue;
                    }

                    Explode(grenade, point);
                    return;
                }

                if (segmentEnd > from)
                {
                    grenade.Checked = segmentEnd;
                }

                if (flight + 1e-6f >= limit)
                {
                    Vector3 point = PositionAt(grenade.SegmentOrigin, grenade.SegmentVelocity, limit - grenade.SegmentStart);
                    float ground = _surface.GroundHeightAt(point);
                    if (point.y < ground)
                    {
                        point.y = ground;
                    }

                    Explode(grenade, point);
                }

                return;
            }
        }

        /// <summary>Primer instante en (from, to] con la granada a la altura del suelo o debajo.</summary>
        private bool FindContact(Grenade grenade, float from, float to, out float contact)
        {
            float previous = from;
            if (HeightAboveGround(grenade, previous) <= 0f && previous <= 0f)
            {
                contact = 0f;   // se lanzó desde debajo del suelo: estalla en el origen
                return true;
            }

            while (previous < to)
            {
                float next = Mathf.Min(to, previous + ContactSampleSeconds);
                if (HeightAboveGround(grenade, next) <= 0f)
                {
                    float low = previous;
                    float high = next;
                    for (int i = 0; i < BisectionSteps; i++)
                    {
                        float middle = 0.5f * (low + high);
                        if (HeightAboveGround(grenade, middle) <= 0f)
                        {
                            high = middle;
                        }
                        else
                        {
                            low = middle;
                        }
                    }

                    contact = high;
                    return true;
                }

                previous = next;
            }

            contact = 0f;
            return false;
        }

        private float HeightAboveGround(Grenade grenade, float localTime)
        {
            Vector3 point = PositionAt(grenade.SegmentOrigin, grenade.SegmentVelocity, localTime);
            return point.y - _surface.GroundHeightAt(point);
        }

        private void Explode(Grenade grenade, Vector3 point)
        {
            grenade.Exploded = true;
            bool incendiary = grenade.Kind == GrenadeKind.Incendiary;
            SurfaceKind surface = _surface.SurfaceAt(point);
            _domain.Publish(new ExplosionOccurred(
                incendiary ? ExplosionKind.Incendiary : ExplosionKind.Grenade,
                point,
                Vector3.up,
                incendiary ? _settings.IncendiaryRadius : _settings.FragmentationRadius,
                incendiary ? _settings.IncendiaryPower01 : _settings.FragmentationPower01,
                surface));

            if (!incendiary)
            {
                return;
            }

            Vector3 ground = new Vector3(point.x, _surface.GroundHeightAt(point), point.z);
            var area = new FireAreaEnd(_domain, _nextAreaId++, ground);
            _domain.Publish(new FireAreaStarted(area.AreaId, ground, _settings.FireRadius, _settings.FireSeconds));
            for (int i = _calls.Count - 1; i >= 0; i--)
            {
                if (!_calls[i].IsPending)
                {
                    _calls.RemoveAt(i);
                }
            }

            _calls.Add(_scheduler.After(_settings.FireSeconds, area.End));
        }

        private sealed class Grenade
        {
            internal int Id;
            internal GrenadeKind Kind;
            internal float LaunchTime;
            internal float SegmentStart;      // segundos de vuelo al empezar el tramo actual (después de cada rebote)
            internal Vector3 SegmentOrigin;
            internal Vector3 SegmentVelocity;
            internal float Checked;           // tiempo local del tramo ya revisado sin contacto
            internal float Fuse;
            internal int BouncesLeft;
            internal bool Exploded;
        }

        private sealed class FireAreaEnd
        {
            private readonly IDomainBus _domain;
            private readonly Vector3 _position;

            internal FireAreaEnd(IDomainBus domain, int areaId, Vector3 position)
            {
                _domain = domain;
                AreaId = areaId;
                _position = position;
                End = OnEnd;
            }

            internal int AreaId { get; }

            internal Action End { get; }

            private void OnEnd()
            {
                _domain.Publish(new FireAreaEnded(AreaId, _position));
            }
        }
    }
}
