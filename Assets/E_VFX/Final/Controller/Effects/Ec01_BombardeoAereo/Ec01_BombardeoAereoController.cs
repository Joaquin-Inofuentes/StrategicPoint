// VFXFinal · A8 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>Ajustes de presentación de <see cref="Ec01_BombardeoAereoController"/> (los serializa el instalador).</summary>
    [Serializable]
    public struct Ec01_BombardeoAereoControllerSettings
    {
        [Tooltip("Fuerza de la sacudida (0..1) de un proyectil de potencia 1 caído a menos de la distancia cercana.")]
        public float ShakeStrength;

        [Tooltip("Hasta esta distancia (m) del observador la sacudida es plena.")]
        public float ShakeNearMeters;

        [Tooltip("Desde esta distancia (m) del observador no hay sacudida.")]
        public float ShakeFarMeters;

        [Tooltip("Duración (s) de la sacudida de cada impacto.")]
        public float ShakeDurationSeconds;

        [Tooltip("Radio de la marca en el piso como múltiplo del radio del proyectil.")]
        public float MarkerRadiusScale;

        [Tooltip("Tolerancia (m) para reconocer la explosión que corresponde a una marca encendida.")]
        public float MarkerMatchMeters;

        public static Ec01_BombardeoAereoControllerSettings CreateDefault()
        {
            return new Ec01_BombardeoAereoControllerSettings
            {
                ShakeStrength = 0.6f,
                ShakeNearMeters = 4f,
                ShakeFarMeters = 30f,
                ShakeDurationSeconds = 0.6f,
                MarkerRadiusScale = 0.6f,
                MarkerMatchMeters = 0.25f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public Ec01_BombardeoAereoControllerSettings WithDefaults()
        {
            Ec01_BombardeoAereoControllerSettings d = CreateDefault();
            Ec01_BombardeoAereoControllerSettings s = this;
            if (!(s.ShakeStrength > 0f)) s.ShakeStrength = d.ShakeStrength;
            if (!(s.ShakeNearMeters >= 0f)) s.ShakeNearMeters = d.ShakeNearMeters;
            if (!(s.ShakeFarMeters > s.ShakeNearMeters)) s.ShakeFarMeters = s.ShakeNearMeters + d.ShakeFarMeters - d.ShakeNearMeters;
            if (!(s.ShakeDurationSeconds > 0f)) s.ShakeDurationSeconds = d.ShakeDurationSeconds;
            if (!(s.MarkerRadiusScale > 0f)) s.MarkerRadiusScale = d.MarkerRadiusScale;
            if (!(s.MarkerMatchMeters > 0f)) s.MarkerMatchMeters = d.MarkerMatchMeters;
            s.ShakeStrength = Mathf.Clamp01(s.ShakeStrength);
            return s;
        }

        /// <summary>
        /// Fuerza de la sacudida para un impacto a <paramref name="distance"/> metros del observador: plena hasta
        /// <see cref="ShakeNearMeters"/>, cae lineal hasta 0 en <see cref="ShakeFarMeters"/>, por la potencia. Pura.
        /// </summary>
        public float StrengthAt(float distance, float power01)
        {
            float span = ShakeFarMeters - ShakeNearMeters;
            float t = span > 1e-4f ? Mathf.Clamp01((distance - ShakeNearMeters) / span) : (distance <= ShakeNearMeters ? 0f : 1f);
            return Mathf.Clamp01(ShakeStrength * Mathf.Clamp01(power01) * (1f - t));
        }
    }

    /// <summary>
    /// EC-01 (bombardeo aéreo): lo que no cubren los controllers de los atómicos (anexo A2, ficha 20).
    /// <list type="bullet">
    /// <item><see cref="ShellIncoming"/> -> <see cref="ShellWhistleCue"/> + <see cref="GroundMarkerCue"/> activo (id =
    /// índice del proyectil, radio = radio del proyectil x <c>MarkerRadiusScale</c>).</item>
    /// <item><see cref="ExplosionOccurred"/> de tipo Shell -> <see cref="GroundMarkerCue"/> inactivo de la marca que
    /// estaba en ese punto + <see cref="CameraShakeCue"/> con la fuerza por la distancia al observador
    /// (<see cref="IViewerProbe"/>; sin puerto, fuerza plena).</item>
    /// </list>
    /// El sonido del silbido y de la explosión lo emite el <c>SoundCueController</c> compartido (siempre instalado):
    /// emitirlo acá lo duplicaría. La bengala, la explosión, el shock, los escombros, los cráteres, el calor, la
    /// vegetación y los muros los emiten los controllers de sus atómicos.
    /// </summary>
    public sealed class Ec01_BombardeoAereoController : ControllerBase
    {
        private const float StaleSeconds = 5f;

        private readonly IViewerProbe _viewer;
        private readonly Ec01_BombardeoAereoControllerSettings _settings;
        private readonly List<PendingMarker> _pending = new List<PendingMarker>();

        public Ec01_BombardeoAereoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, IViewerProbe viewer,
            Ec01_BombardeoAereoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _viewer = viewer;
            _settings = settings.WithDefaults();
            On<ShellIncoming>(OnShellIncoming);
            On<ExplosionOccurred>(OnExplosion);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Ec01_BombardeoAereoControllerSettings Settings => _settings;

        /// <summary>Marcas encendidas que esperan su explosión.</summary>
        public int PendingMarkers => _pending.Count;

        /// <summary>Sacudidas publicadas desde que se creó (para tests).</summary>
        public int ShakesPublished { get; private set; }

        private void OnShellIncoming(in ShellIncoming fact)
        {
            Purge();
            float seconds = fact.SecondsToImpact > 0f ? fact.SecondsToImpact : 0f;
            float radius = Mathf.Max(0.1f, fact.Radius * _settings.MarkerRadiusScale);
            Cues.Publish(new ShellWhistleCue(fact.ShellIndex, fact.ImpactPoint, seconds));
            Cues.Publish(new GroundMarkerCue(fact.ShellIndex, fact.ImpactPoint, radius, seconds, true));
            _pending.Add(new PendingMarker(fact.ShellIndex, fact.ImpactPoint, radius, Clock.Time + seconds));
        }

        private void OnExplosion(in ExplosionOccurred fact)
        {
            if (fact.Kind != ExplosionKind.Shell)
            {
                return;
            }

            int index = MatchPending(fact.Position);
            if (index >= 0)
            {
                PendingMarker marker = _pending[index];
                _pending.RemoveAt(index);
                Cues.Publish(new GroundMarkerCue(marker.Id, marker.Position, marker.Radius, 0f, false));
            }

            float distance = _viewer != null ? Vector3.Distance(_viewer.Position, fact.Position) : 0f;
            float strength = _settings.StrengthAt(distance, fact.Power01);
            if (strength > 0f)
            {
                ShakesPublished++;
                Cues.Publish(new CameraShakeCue(fact.Position, strength, _settings.ShakeDurationSeconds));
            }
        }

        /// <summary>La marca más cercana al punto dentro de la tolerancia; si no hay, -1.</summary>
        private int MatchPending(Vector3 position)
        {
            int best = -1;
            float bestDistance = _settings.MarkerMatchMeters;
            for (int i = 0; i < _pending.Count; i++)
            {
                Vector3 offset = _pending[i].Position - position;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance <= bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            return best;
        }

        /// <summary>Olvida marcas cuya explosión nunca llegó (pedido cancelado): no crecen sin límite.</summary>
        private void Purge()
        {
            float now = Clock.Time;
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                if (now - _pending[i].ImpactTime > StaleSeconds)
                {
                    _pending.RemoveAt(i);
                }
            }
        }

        protected override void OnDispose()
        {
            _pending.Clear();
        }

        private readonly struct PendingMarker
        {
            public readonly int Id;
            public readonly Vector3 Position;
            public readonly float Radius;
            public readonly float ImpactTime;

            public PendingMarker(int id, Vector3 position, float radius, float impactTime)
            {
                Id = id;
                Position = position;
                Radius = radius;
                ImpactTime = impactTime;
            }
        }
    }
}
