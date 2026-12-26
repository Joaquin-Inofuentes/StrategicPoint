// VFXFinal · A7 · contrato v1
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
    /// Ajustes de presentación de <see cref="Ps03_FuegoChispasController"/>. Los serializa el instalador; para valores
    /// iniciales usar <see cref="CreateDefault"/> (un struct en cero no es una configuración válida).
    /// </summary>
    [Serializable]
    public struct Ps03_FuegoChispasControllerSettings
    {
        [Tooltip("Intensidad (0..1) del fuego de un área (charco de la incendiaria).")]
        [Range(0f, 1f)]
        public float AreaIntensity01;

        [Tooltip("Radio (m) del fuego de un inflamable encendido (árbol, cajón).")]
        [Min(0.05f)]
        public float FlammableRadius;

        [Tooltip("Intensidad con la que nace el fuego de un inflamable; después la maneja el calor.")]
        [Range(0f, 1f)]
        public float IgnitionIntensity01;

        [Tooltip("Intensidad con calor 0 (la de calor 1 es 1): intensidad = Lerp(este valor, 1, calor).")]
        [Range(0f, 1f)]
        public float MinHeatIntensity01;

        [Tooltip("Intervalo mínimo (s) entre dos actualizaciones de intensidad de un mismo fuego.")]
        [Min(0.01f)]
        public float UpdateIntervalSeconds;

        [Tooltip("Cambio mínimo de intensidad para volver a publicar.")]
        [Min(0.001f)]
        public float MinChange;

        /// <summary>Área 1; inflamable de 0,6 m que nace en 0,35; calor 0 = 0,25; cada 0,1 s; cambio mínimo 0,01.</summary>
        public static Ps03_FuegoChispasControllerSettings CreateDefault()
        {
            return new Ps03_FuegoChispasControllerSettings
            {
                AreaIntensity01 = 1f,
                FlammableRadius = 0.6f,
                IgnitionIntensity01 = 0.35f,
                MinHeatIntensity01 = 0.25f,
                UpdateIntervalSeconds = 0.1f,
                MinChange = 0.01f,
            };
        }

        /// <summary>Copia con los valores inválidos (0, negativos, NaN) reemplazados por los de <see cref="CreateDefault"/>.</summary>
        public Ps03_FuegoChispasControllerSettings Resolved()
        {
            Ps03_FuegoChispasControllerSettings d = CreateDefault();
            Ps03_FuegoChispasControllerSettings s = this;
            if (!(s.AreaIntensity01 > 0f)) s.AreaIntensity01 = d.AreaIntensity01;
            if (!(s.FlammableRadius > 0f)) s.FlammableRadius = d.FlammableRadius;
            if (!(s.IgnitionIntensity01 > 0f)) s.IgnitionIntensity01 = d.IgnitionIntensity01;
            if (!(s.MinHeatIntensity01 >= 0f)) s.MinHeatIntensity01 = d.MinHeatIntensity01;
            if (!(s.UpdateIntervalSeconds > 0f)) s.UpdateIntervalSeconds = d.UpdateIntervalSeconds;
            if (!(s.MinChange > 0f)) s.MinChange = d.MinChange;
            s.AreaIntensity01 = Mathf.Clamp01(s.AreaIntensity01);
            s.IgnitionIntensity01 = Mathf.Clamp01(s.IgnitionIntensity01);
            s.MinHeatIntensity01 = Mathf.Clamp01(s.MinHeatIntensity01);
            return s;
        }
    }

    /// <summary>
    /// PS-03 · Fuego y chispas. Traduce los hechos de combustión en <see cref="FireFxCue"/> (ficha 18):
    /// <list type="bullet">
    /// <item><see cref="FireAreaStarted"/> / <see cref="FireAreaEnded"/> -> fuego del área (encender / apagar). El
    /// FireId de un área es <c>-AreaId</c> (negativo) para no chocar con los de las entidades.</item>
    /// <item><see cref="IgnitionStarted"/> -> fuego del inflamable (FireId = <c>EntityId.Value</c>), con la intensidad
    /// inicial de los ajustes.</item>
    /// <item><see cref="BurnProgressChanged"/> -> intensidad = Lerp(MinHeatIntensity01, 1, calor), a lo sumo cada
    /// <c>UpdateIntervalSeconds</c> por fuego (lo pendiente se publica en <see cref="Tick"/>) y sólo si cambió
    /// <c>MinChange</c> o más.</item>
    /// <item><see cref="BurnedOut"/> -> apaga el fuego del inflamable.</item>
    /// </list>
    /// Sólo guarda estado de presentación (posición, radio y último valor enviado de cada fuego vivo).
    /// </summary>
    public sealed class Ps03_FuegoChispasController : ControllerBase, ITickable
    {
        private readonly Ps03_FuegoChispasControllerSettings _settings;
        private readonly Dictionary<int, FireState> _fires = new Dictionary<int, FireState>();
        private readonly List<int> _pendingIds = new List<int>();

        public Ps03_FuegoChispasController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Ps03_FuegoChispasControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<FireAreaStarted>(OnFireAreaStarted);
            On<FireAreaEnded>(OnFireAreaEnded);
            On<IgnitionStarted>(OnIgnitionStarted);
            On<BurnProgressChanged>(OnBurnProgressChanged);
            On<BurnedOut>(OnBurnedOut);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Ps03_FuegoChispasControllerSettings Settings => _settings;

        /// <summary>Fuegos encendidos que este controller sigue.</summary>
        public int ActiveFireCount => _fires.Count;

        /// <summary>FireId que usa este controller para un área.</summary>
        public static int AreaFireId(int areaId)
        {
            return -Math.Abs(areaId == 0 ? int.MaxValue : areaId);
        }

        /// <summary>FireId que usa este controller para un inflamable.</summary>
        public static int EntityFireId(EntityId id)
        {
            return id.Value;
        }

        public void Tick(float deltaTime)
        {
            if (_pendingIds.Count == 0)
            {
                return;
            }

            float now = Clock.Time;
            for (int i = _pendingIds.Count - 1; i >= 0; i--)
            {
                int id = _pendingIds[i];
                if (!_fires.TryGetValue(id, out FireState fire) || !fire.HasPending)
                {
                    _pendingIds.RemoveAt(i);
                    continue;
                }

                if (now - fire.LastPublish + 1e-5f >= _settings.UpdateIntervalSeconds)
                {
                    _pendingIds.RemoveAt(i);
                    fire.HasPending = false;
                    PublishIntensity(id, fire, fire.PendingIntensity, now);
                }
            }
        }

        private void OnFireAreaStarted(in FireAreaStarted fact)
        {
            int id = AreaFireId(fact.AreaId);
            float radius = fact.Radius > 0f ? fact.Radius : _settings.FlammableRadius;
            Ignite(id, fact.Position, radius, _settings.AreaIntensity01);
        }

        private void OnFireAreaEnded(in FireAreaEnded fact)
        {
            Extinguish(AreaFireId(fact.AreaId));
        }

        private void OnIgnitionStarted(in IgnitionStarted fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            Ignite(EntityFireId(fact.Id), fact.Point, _settings.FlammableRadius, _settings.IgnitionIntensity01);
        }

        private void OnBurnProgressChanged(in BurnProgressChanged fact)
        {
            int id = EntityFireId(fact.Id);
            if (!_fires.TryGetValue(id, out FireState fire))
            {
                return;   // calor de un nodo que no se encendió (o ya se apagó): no hay fuego que actualizar
            }

            float intensity = Mathf.Lerp(_settings.MinHeatIntensity01, 1f, Mathf.Clamp01(fact.Heat01));
            float now = Clock.Time;
            if (now - fire.LastPublish + 1e-5f >= _settings.UpdateIntervalSeconds)
            {
                fire.HasPending = false;
                PublishIntensity(id, fire, intensity, now);
                return;
            }

            fire.PendingIntensity = intensity;
            if (!fire.HasPending)
            {
                fire.HasPending = true;
                _pendingIds.Add(id);
            }
        }

        private void OnBurnedOut(in BurnedOut fact)
        {
            int id = EntityFireId(fact.Id);
            Extinguish(id);
        }

        private void Ignite(int id, Vector3 position, float radius, float intensity)
        {
            if (!_fires.TryGetValue(id, out FireState fire))
            {
                fire = new FireState();
                _fires.Add(id, fire);
            }

            fire.Position = position;
            fire.Radius = radius;
            fire.Intensity = Mathf.Clamp01(intensity);
            fire.LastPublish = Clock.Time;
            fire.HasPending = false;
            Cues.Publish(new FireFxCue(id, position, radius, fire.Intensity, true));
        }

        private void Extinguish(int id)
        {
            if (!_fires.TryGetValue(id, out FireState fire))
            {
                return;
            }

            _fires.Remove(id);
            Cues.Publish(new FireFxCue(id, fire.Position, fire.Radius, 0f, false));
        }

        private void PublishIntensity(int id, FireState fire, float intensity, float now)
        {
            if (Mathf.Abs(intensity - fire.Intensity) < _settings.MinChange)
            {
                return;
            }

            fire.Intensity = intensity;
            fire.LastPublish = now;
            Cues.Publish(new FireFxCue(id, fire.Position, fire.Radius, intensity, true));
        }

        protected override void OnDispose()
        {
            _fires.Clear();
            _pendingIds.Clear();
        }

        private sealed class FireState
        {
            public Vector3 Position;
            public float Radius;
            public float Intensity;
            public float LastPublish;
            public bool HasPending;
            public float PendingIntensity;
        }
    }
}
