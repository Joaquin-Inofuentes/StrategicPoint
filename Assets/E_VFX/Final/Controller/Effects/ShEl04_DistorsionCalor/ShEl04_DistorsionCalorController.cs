// VFXFinal · A3 · contrato v1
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
    /// Ajustes de presentación de <see cref="ShEl04_DistorsionCalorController"/>. Un campo en 0 (o el struct sin
    /// inicializar) toma el valor de <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct ShEl04_DistorsionCalorControllerSettings
    {
        [Tooltip("Radio de la distorsión de un área de fuego = radio del área por este factor.")]
        public float AreaRadiusScale;

        [Tooltip("Fuerza (0..1) de la distorsión de un área de fuego.")]
        public float AreaStrength;

        [Tooltip("Radio de la distorsión pasajera de una explosión = radio de la explosión por este factor.")]
        public float ExplosionRadiusScale;

        [Tooltip("Segundos que dura la distorsión pasajera de una explosión (después se apaga sola).")]
        public float TransientSeconds;

        [Tooltip("Por debajo de esta potencia, una explosión no deja distorsión.")]
        public float MinExplosionPower;

        [Tooltip("Radio de la distorsión de un nodo encendido = radio registrado por este factor.")]
        public float EntityRadiusScale;

        [Tooltip("Radio de la distorsión de un nodo del que no se conoce el radio.")]
        public float DefaultEntityRadius;

        [Tooltip("Fuerza (0..1) de la distorsión de un nodo encendido.")]
        public float EntityStrength;

        /// <summary>Valores de la ficha 12.</summary>
        public static ShEl04_DistorsionCalorControllerSettings CreateDefault()
        {
            return new ShEl04_DistorsionCalorControllerSettings
            {
                AreaRadiusScale = 1f,
                AreaStrength = 1f,
                ExplosionRadiusScale = 0.6f,
                TransientSeconds = 1.5f,
                MinExplosionPower = 0.1f,
                EntityRadiusScale = 1.6f,
                DefaultEntityRadius = 0.8f,
                EntityStrength = 0.7f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public ShEl04_DistorsionCalorControllerSettings WithDefaults()
        {
            ShEl04_DistorsionCalorControllerSettings d = CreateDefault();
            ShEl04_DistorsionCalorControllerSettings s = this;
            if (!(s.AreaRadiusScale > 0f)) s.AreaRadiusScale = d.AreaRadiusScale;
            if (!(s.AreaStrength > 0f)) s.AreaStrength = d.AreaStrength;
            if (!(s.ExplosionRadiusScale > 0f)) s.ExplosionRadiusScale = d.ExplosionRadiusScale;
            if (!(s.TransientSeconds > 0f)) s.TransientSeconds = d.TransientSeconds;
            if (!(s.MinExplosionPower > 0f)) s.MinExplosionPower = d.MinExplosionPower;
            if (!(s.EntityRadiusScale > 0f)) s.EntityRadiusScale = d.EntityRadiusScale;
            if (!(s.DefaultEntityRadius > 0f)) s.DefaultEntityRadius = d.DefaultEntityRadius;
            if (!(s.EntityStrength > 0f)) s.EntityStrength = d.EntityStrength;
            return s;
        }
    }

    /// <summary>
    /// SH-EL-04 · Distorsión de calor (ficha 12). Traduce fuentes de calor del dominio en <see cref="HeatHazeCue"/>:
    /// <list type="bullet">
    /// <item><see cref="FireAreaStarted"/> / <see cref="FireAreaEnded"/> -> distorsión del área encendida / apagada.</item>
    /// <item><see cref="ExplosionOccurred"/> -> distorsión pasajera que se apaga sola a los <c>TransientSeconds</c>
    /// (agendada en el IScheduler del ámbito; se cancela al liberar el controller).</item>
    /// <item><see cref="IgnitionStarted"/> / <see cref="BurnedOut"/> de un nodo combustible -> distorsión sobre el nodo
    /// (posición y radio de su <see cref="FlammableRegistered"/>).</item>
    /// </list>
    /// SourceId: nodos = EntityId; áreas = <see cref="AreaSourceBase"/> + área; explosiones = <see cref="TransientSourceBase"/>
    /// + contador.
    /// </summary>
    public sealed class ShEl04_DistorsionCalorController : ControllerBase
    {
        /// <summary>Primer SourceId de las áreas de fuego.</summary>
        public const int AreaSourceBase = 1 << 24;

        /// <summary>Primer SourceId de las distorsiones pasajeras de explosión.</summary>
        public const int TransientSourceBase = 1 << 25;

        private readonly ShEl04_DistorsionCalorControllerSettings _settings;
        private readonly IScheduler _scheduler;
        private readonly Dictionary<int, Source> _nodes = new Dictionary<int, Source>();
        private readonly List<IScheduledCall> _pending = new List<IScheduledCall>();
        private int _transientCount;

        public ShEl04_DistorsionCalorController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, IScheduler scheduler,
            ShEl04_DistorsionCalorControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _settings = settings.WithDefaults();
            On<FlammableRegistered>(OnRegistered);
            On<FireAreaStarted>(OnAreaStarted);
            On<FireAreaEnded>(OnAreaEnded);
            On<ExplosionOccurred>(OnExplosion);
            On<IgnitionStarted>(OnIgnition);
            On<BurnedOut>(OnBurnedOut);
        }

        /// <summary>Ajustes efectivos.</summary>
        public ShEl04_DistorsionCalorControllerSettings Settings => _settings;

        /// <summary>Distorsiones pasajeras que todavía no se apagaron (para tests).</summary>
        public int PendingTransients
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _pending.Count; i++)
                {
                    if (_pending[i].IsPending)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        private void OnRegistered(in FlammableRegistered command)
        {
            if (!command.Id.IsNone)
            {
                _nodes[command.Id.Value] = new Source(command.Position, command.Radius);
            }
        }

        private void OnAreaStarted(in FireAreaStarted fact)
        {
            Cues.Publish(new HeatHazeCue(AreaSourceBase + fact.AreaId, fact.Position, Mathf.Max(0.05f, fact.Radius) * _settings.AreaRadiusScale,
                _settings.AreaStrength, true));
        }

        private void OnAreaEnded(in FireAreaEnded fact)
        {
            Cues.Publish(new HeatHazeCue(AreaSourceBase + fact.AreaId, fact.Position, 0f, 0f, false));
        }

        private void OnExplosion(in ExplosionOccurred fact)
        {
            if (fact.Power01 < _settings.MinExplosionPower || !(fact.Radius > 0f))
            {
                return;
            }

            int sourceId = TransientSourceBase + (_transientCount++ % (1 << 20));
            Vector3 position = fact.Position;
            Cues.Publish(new HeatHazeCue(sourceId, position, fact.Radius * _settings.ExplosionRadiusScale, Mathf.Clamp01(fact.Power01), true));
            _pending.RemoveAll(IsDone);
            _pending.Add(_scheduler.After(_settings.TransientSeconds,
                () => Cues.Publish(new HeatHazeCue(sourceId, position, 0f, 0f, false))));
        }

        private void OnIgnition(in IgnitionStarted fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            Source node = _nodes.TryGetValue(fact.Id.Value, out Source known) ? known : new Source(fact.Point, 0f);
            float radius = node.Radius > 0f ? node.Radius * _settings.EntityRadiusScale : _settings.DefaultEntityRadius;
            Cues.Publish(new HeatHazeCue(fact.Id.Value, node.Position, radius, _settings.EntityStrength, true));
        }

        private void OnBurnedOut(in BurnedOut fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            Vector3 position = _nodes.TryGetValue(fact.Id.Value, out Source known) ? known.Position : Vector3.zero;
            Cues.Publish(new HeatHazeCue(fact.Id.Value, position, 0f, 0f, false));
        }

        protected override void OnDispose()
        {
            for (int i = 0; i < _pending.Count; i++)
            {
                _pending[i].Cancel();
            }

            _pending.Clear();
            _nodes.Clear();
        }

        private static bool IsDone(IScheduledCall call)
        {
            return call == null || !call.IsPending;
        }

        private readonly struct Source
        {
            public readonly Vector3 Position;
            public readonly float Radius;

            public Source(Vector3 position, float radius)
            {
                Position = position;
                Radius = radius;
            }
        }
    }
}
