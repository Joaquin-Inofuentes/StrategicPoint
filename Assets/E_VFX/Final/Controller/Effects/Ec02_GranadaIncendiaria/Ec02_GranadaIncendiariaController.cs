// VFXFinal · A9 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Ec02_GranadaIncendiariaController"/> (los serializa el instalador). Un
    /// campo en 0 (o el struct sin inicializar) toma el valor por defecto.
    /// </summary>
    [Serializable]
    public struct Ec02_GranadaIncendiariaControllerSettings
    {
        [Tooltip("Gravedad (m/s², hacia -Y) que viaja en GrenadeFlightCue. Tiene que ser la misma que GrenadeSettings.Gravity (9,81): el hecho no la trae.")]
        public float Gravity;

        [Tooltip("Fuerza (0..1) de la sacudida de cámara al estallar la incendiaria (leve).")]
        [Range(0f, 1f)]
        public float ShakeStrength01;

        [Tooltip("Duración (s) de la sacudida de cámara.")]
        public float ShakeSeconds;

        [Tooltip("Volumen (0..1) del chisporroteo al encenderse el área de fuego.")]
        [Range(0f, 1f)]
        public float FireSoundVolume01;

        [Tooltip("Quemado del soldado por cada unidad de vida normalizada que le saca el fuego (1 = perder toda la vida por fuego lo deja negro).")]
        public float BurnPerHealthLost;

        [Tooltip("Quemado mínimo con el que queda un soldado que muere por fuego.")]
        [Range(0f, 1f)]
        public float DeathBurn01;

        [Tooltip("Segundos sin daño de fuego después de los cuales el calor del soldado empieza a bajar.")]
        public float HeatHoldSeconds;

        [Tooltip("Segundos en que el calor del soldado baja de 1 a 0.")]
        public float HeatCoolSeconds;

        [Tooltip("Cuánto se baja el punto de daño (centro de la entidad) para tener el origen del quemado: los pies (m).")]
        public float BurnOriginDrop;

        /// <summary>Gravedad 9,81; sacudida 0,35 durante 0,45 s; quemado 1 por vida perdida; calor que baja en 1,5 s.</summary>
        public static Ec02_GranadaIncendiariaControllerSettings CreateDefault()
        {
            return new Ec02_GranadaIncendiariaControllerSettings
            {
                Gravity = 9.81f,
                ShakeStrength01 = 0.35f,
                ShakeSeconds = 0.45f,
                FireSoundVolume01 = 0.7f,
                BurnPerHealthLost = 1f,
                DeathBurn01 = 0.95f,
                HeatHoldSeconds = 0.6f,
                HeatCoolSeconds = 1.5f,
                BurnOriginDrop = 0.9f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public Ec02_GranadaIncendiariaControllerSettings WithDefaults()
        {
            Ec02_GranadaIncendiariaControllerSettings d = CreateDefault();
            Ec02_GranadaIncendiariaControllerSettings s = this;
            if (!IsPositive(s.Gravity)) s.Gravity = d.Gravity;
            if (!IsPositive(s.ShakeStrength01)) s.ShakeStrength01 = d.ShakeStrength01;
            if (!IsPositive(s.ShakeSeconds)) s.ShakeSeconds = d.ShakeSeconds;
            if (!IsPositive(s.FireSoundVolume01)) s.FireSoundVolume01 = d.FireSoundVolume01;
            if (!IsPositive(s.BurnPerHealthLost)) s.BurnPerHealthLost = d.BurnPerHealthLost;
            if (!IsPositive(s.DeathBurn01)) s.DeathBurn01 = d.DeathBurn01;
            if (!IsPositive(s.HeatHoldSeconds)) s.HeatHoldSeconds = d.HeatHoldSeconds;
            if (!IsPositive(s.HeatCoolSeconds)) s.HeatCoolSeconds = d.HeatCoolSeconds;
            if (!(s.BurnOriginDrop >= 0f) || float.IsInfinity(s.BurnOriginDrop)) s.BurnOriginDrop = d.BurnOriginDrop;
            s.ShakeStrength01 = Mathf.Clamp01(s.ShakeStrength01);
            s.FireSoundVolume01 = Mathf.Clamp01(s.FireSoundVolume01);
            s.DeathBurn01 = Mathf.Clamp01(s.DeathBurn01);
            return s;
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }
    }

    /// <summary>
    /// EC-02 · Granada incendiaria. Traduce hechos del dominio en los cues propios del complejo (los de los atómicos que
    /// compone los publican sus propios controllers, instalados en la misma estación):
    /// <list type="bullet">
    /// <item><see cref="GrenadeFlightStarted"/> incendiaria -> <see cref="GrenadeFlightCue"/> activo, con la gravedad de
    /// los ajustes (la misma de <c>GrenadeSettings.Gravity</c>: el hecho no la trae).</item>
    /// <item><see cref="ExplosionOccurred"/> incendiaria -> <see cref="GrenadeFlightCue"/> inactivo de la granada en
    /// vuelo más cercana al estallido + <see cref="CameraShakeCue"/> leve. El sonido del estallido y el de
    /// <see cref="GrenadeBounced"/> ya los publica el <c>SoundCueController</c> compartido: no se duplican.</item>
    /// <item><see cref="FireAreaStarted"/> / <see cref="FireAreaEnded"/> -> <see cref="FirePoolCue"/> activo e inactivo
    /// (+ un <see cref="SoundCue"/> de fuego al encender).</item>
    /// <item><see cref="DamageApplied"/> de fuego sobre un soldado (Soldier, Enemy o Ally) -> <see cref="BurnVisualCue"/>
    /// creciente sobre ese soldado (lo dibuja la vista de SH-OP-03 sobre el material de SH-EL-03, que tiene
    /// <c>Quemado</c>): el soldado no es un nodo inflamable, así que el CombustionModel no le publica progreso. Si muere
    /// por fuego queda con <c>DeathBurn01</c> como mínimo; sin daño nuevo, el calor baja con el reloj (Tick).</item>
    /// </list>
    /// Sólo guarda estado de presentación (granadas en vuelo, áreas y quemado mostrado de cada soldado).
    /// </summary>
    public sealed class Ec02_GranadaIncendiariaController : ControllerBase, ITickable
    {
        private const float MinChange = 0.01f;

        private readonly Ec02_GranadaIncendiariaControllerSettings _settings;
        private readonly List<Flight> _flights = new List<Flight>();
        private readonly List<Area> _areas = new List<Area>();
        private readonly List<Burn> _burns = new List<Burn>();

        public Ec02_GranadaIncendiariaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Ec02_GranadaIncendiariaControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.WithDefaults();
            On<GrenadeFlightStarted>(OnFlightStarted);
            On<ExplosionOccurred>(OnExplosion);
            On<FireAreaStarted>(OnFireAreaStarted);
            On<FireAreaEnded>(OnFireAreaEnded);
            On<DamageApplied>(OnDamageApplied);
            On<EntityDied>(OnEntityDied);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Ec02_GranadaIncendiariaControllerSettings Settings => _settings;

        /// <summary>Granadas incendiarias en vuelo (todavía sin cue inactivo).</summary>
        public int FlyingCount => _flights.Count;

        /// <summary>Áreas de fuego activas.</summary>
        public int ActiveAreaCount => _areas.Count;

        /// <summary>Quemado mostrado de un soldado (0 si nunca recibió fuego).</summary>
        public float BurnOf(EntityId id)
        {
            int index = IndexOfBurn(id);
            return index >= 0 ? _burns[index].Burn01 : 0f;
        }

        /// <summary>Calor mostrado de un soldado (0 si nunca recibió fuego).</summary>
        public float HeatOf(EntityId id)
        {
            int index = IndexOfBurn(id);
            return index >= 0 ? _burns[index].Heat01 : 0f;
        }

        /// <summary>Posición de una parábola con la gravedad de estos ajustes (la misma cuenta que la vista y el modelo).</summary>
        public Vector3 PositionAt(Vector3 origin, Vector3 velocity, float seconds)
        {
            return origin + velocity * seconds + new Vector3(0f, -0.5f * _settings.Gravity * seconds * seconds, 0f);
        }

        /// <summary>Enfría el calor de los soldados que dejaron de recibir fuego.</summary>
        public void Tick(float deltaTime)
        {
            float now = Clock.Time;
            for (int i = 0; i < _burns.Count; i++)
            {
                Burn burn = _burns[i];
                float idle = now - burn.LastFireTime - _settings.HeatHoldSeconds;
                if (idle <= 0f || burn.Heat01 <= 0f)
                {
                    continue;
                }

                float heat = Mathf.Clamp01(1f - idle / _settings.HeatCoolSeconds);
                if (burn.Heat01 - heat >= MinChange || (heat <= 0f && burn.Heat01 > 0f))
                {
                    burn.Heat01 = heat;
                    _burns[i] = burn;
                    PublishBurn(in burn);
                }
            }
        }

        private void OnFlightStarted(in GrenadeFlightStarted fact)
        {
            if (fact.Kind != GrenadeKind.Incendiary)
            {
                return;
            }

            var flight = new Flight(fact.GrenadeId, fact.Origin, fact.Velocity, fact.FuseSeconds, Clock.Time);
            _flights.Add(flight);
            var cue = new GrenadeFlightCue(fact.GrenadeId, fact.Origin, fact.Velocity, _settings.Gravity, fact.FuseSeconds, true);
            Cues.Publish(in cue);
        }

        private void OnExplosion(in ExplosionOccurred fact)
        {
            if (fact.Kind != ExplosionKind.Incendiary)
            {
                return;
            }

            int index = ClosestFlight(fact.Position);
            if (index >= 0)
            {
                Flight flight = _flights[index];
                _flights.RemoveAt(index);
                var retire = new GrenadeFlightCue(flight.Id, flight.Origin, flight.Velocity, _settings.Gravity, 0f, false);
                Cues.Publish(in retire);
            }

            var shake = new CameraShakeCue(fact.Position, _settings.ShakeStrength01, _settings.ShakeSeconds);
            Cues.Publish(in shake);
        }

        private void OnFireAreaStarted(in FireAreaStarted fact)
        {
            _areas.Add(new Area(fact.AreaId, fact.Radius));
            var pool = new FirePoolCue(fact.AreaId, fact.Position, fact.Radius, fact.DurationSeconds, true);
            Cues.Publish(in pool);
            var sound = new SoundCue(SoundId.FireLoop, fact.Position, _settings.FireSoundVolume01, 1f);
            Cues.Publish(in sound);
        }

        private void OnFireAreaEnded(in FireAreaEnded fact)
        {
            float radius = 0f;
            for (int i = 0; i < _areas.Count; i++)
            {
                if (_areas[i].Id == fact.AreaId)
                {
                    radius = _areas[i].Radius;
                    _areas.RemoveAt(i);
                    break;
                }
            }

            var pool = new FirePoolCue(fact.AreaId, fact.Position, radius, 0f, false);
            Cues.Publish(in pool);
        }

        private void OnDamageApplied(in DamageApplied fact)
        {
            if (fact.Kind != DamageKind.Fire || !IsSoldier(fact.TargetKind) || fact.Target.IsNone)
            {
                return;
            }

            float lost = Mathf.Max(0f, fact.Health01Before - fact.Health01After);
            int index = IndexOfBurn(fact.Target);
            Burn burn = index >= 0 ? _burns[index] : new Burn(fact.Target);
            burn.Burn01 = Mathf.Clamp01(burn.Burn01 + lost * _settings.BurnPerHealthLost);
            burn.Heat01 = 1f;
            burn.LastFireTime = Clock.Time;
            burn.Origin = fact.Point - new Vector3(0f, _settings.BurnOriginDrop, 0f);
            if (index >= 0)
            {
                _burns[index] = burn;
            }
            else
            {
                _burns.Add(burn);
            }

            PublishBurn(in burn);
        }

        private void OnEntityDied(in EntityDied fact)
        {
            if (fact.Cause != DamageKind.Fire || !IsSoldier(fact.Kind))
            {
                return;
            }

            int index = IndexOfBurn(fact.Id);
            if (index < 0)
            {
                return;
            }

            Burn burn = _burns[index];
            if (burn.Burn01 < _settings.DeathBurn01)
            {
                burn.Burn01 = _settings.DeathBurn01;
                _burns[index] = burn;
                PublishBurn(in burn);
            }
        }

        private void PublishBurn(in Burn burn)
        {
            var cue = new BurnVisualCue(burn.Target, burn.Burn01, burn.Heat01, burn.Origin);
            Cues.Publish(in cue);
        }

        private int ClosestFlight(Vector3 point)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            float now = Clock.Time;
            for (int i = 0; i < _flights.Count; i++)
            {
                Flight flight = _flights[i];
                float seconds = Mathf.Clamp(now - flight.LaunchTime, 0f, Mathf.Max(flight.Fuse, 0f) + 1f);
                float distance = (PositionAt(flight.Origin, flight.Velocity, seconds) - point).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = i;
                }
            }

            return best;
        }

        private int IndexOfBurn(EntityId id)
        {
            for (int i = 0; i < _burns.Count; i++)
            {
                if (_burns[i].Target == id)
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool IsSoldier(EntityKind kind)
        {
            return kind == EntityKind.Soldier || kind == EntityKind.Enemy || kind == EntityKind.Ally;
        }

        private readonly struct Flight
        {
            public readonly int Id;
            public readonly Vector3 Origin;
            public readonly Vector3 Velocity;
            public readonly float Fuse;
            public readonly float LaunchTime;

            public Flight(int id, Vector3 origin, Vector3 velocity, float fuse, float launchTime)
            {
                Id = id;
                Origin = origin;
                Velocity = velocity;
                Fuse = fuse;
                LaunchTime = launchTime;
            }
        }

        private readonly struct Area
        {
            public readonly int Id;
            public readonly float Radius;

            public Area(int id, float radius)
            {
                Id = id;
                Radius = radius;
            }
        }

        private struct Burn
        {
            public readonly EntityId Target;
            public float Burn01;
            public float Heat01;
            public float LastFireTime;
            public Vector3 Origin;

            public Burn(EntityId target)
            {
                Target = target;
                Burn01 = 0f;
                Heat01 = 0f;
                LastFireTime = 0f;
                Origin = Vector3.zero;
            }
        }
    }
}
