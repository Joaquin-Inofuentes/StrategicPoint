// VFXFinal · A1 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>Ajustes de presentación de <see cref="ShOp01_DegradacionController"/> (los serializa el instalador).</summary>
    [Serializable]
    public struct ShOp01_DegradacionControllerSettings
    {
        [Tooltip("Radio de la marca (m) que deja una bala.")]
        public float BulletRadius;

        [Tooltip("Radio de la marca (m) que deja una explosión.")]
        public float ExplosionRadius;

        [Tooltip("Radio de la marca (m) para el resto de los golpes (cuerpo a cuerpo, caída).")]
        public float DefaultRadius;

        [Tooltip("Cambio mínimo de integridad o de quemado (0..1) para volver a publicar sin un golpe nuevo.")]
        public float MinDamageStep;

        /// <summary>Bala 0,35 m, explosión 1,0 m, resto 0,45 m, paso mínimo 0,01.</summary>
        public static ShOp01_DegradacionControllerSettings CreateDefault()
        {
            return new ShOp01_DegradacionControllerSettings
            {
                BulletRadius = 0.35f,
                ExplosionRadius = 1.0f,
                DefaultRadius = 0.45f,
                MinDamageStep = 0.01f,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public ShOp01_DegradacionControllerSettings Resolved()
        {
            ShOp01_DegradacionControllerSettings d = CreateDefault();
            ShOp01_DegradacionControllerSettings s = this;
            if (!(s.BulletRadius > 0f)) s.BulletRadius = d.BulletRadius;
            if (!(s.ExplosionRadius > 0f)) s.ExplosionRadius = d.ExplosionRadius;
            if (!(s.DefaultRadius > 0f)) s.DefaultRadius = d.DefaultRadius;
            if (!(s.MinDamageStep > 0f)) s.MinDamageStep = d.MinDamageStep;
            return s;
        }

        /// <summary>Radio de la marca para una causa; el fuego no deja marca (0).</summary>
        public float RadiusFor(DamageKind cause)
        {
            switch (cause)
            {
                case DamageKind.Bullet: return BulletRadius;
                case DamageKind.Explosion: return ExplosionRadius;
                case DamageKind.Fire: return 0f;
                default: return DefaultRadius;
            }
        }
    }

    /// <summary>
    /// SH-OP-01 · Degradación de destruibles. Traduce el daño de los destruibles a <see cref="SurfaceDamageCue"/>:
    /// <list type="bullet">
    /// <item><see cref="DestructibleRegistered"/> da de alta la entidad como destruible (intacta, sin quemar); no publica.</item>
    /// <item><see cref="DestructibleStageChanged"/> publica integridad y etapa; si la causa no es fuego, lleva el punto
    /// del golpe y el radio de la marca según la causa (bala, explosión o el resto). Una causa de fuego publica con
    /// radio 0: la vista lo toma como "sin marca nueva".</item>
    /// <item><see cref="BurnProgressChanged"/> de una entidad destruible publica el quemado nuevo (radio 0).</item>
    /// <item>Sin golpe nuevo, no repite el cue si integridad y quemado cambiaron menos que <c>MinDamageStep</c>.</item>
    /// </list>
    /// Sólo guarda estado de presentación (lo último publicado por entidad).
    /// </summary>
    public sealed class ShOp01_DegradacionController : ControllerBase
    {
        private readonly ShOp01_DegradacionControllerSettings _settings;
        private readonly Dictionary<EntityId, Shown> _shown = new Dictionary<EntityId, Shown>();

        public ShOp01_DegradacionController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            ShOp01_DegradacionControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<DestructibleRegistered>(OnRegistered);
            On<DestructibleStageChanged>(OnStageChanged);
            On<BurnProgressChanged>(OnBurnProgress);
        }

        /// <summary>Ajustes efectivos.</summary>
        public ShOp01_DegradacionControllerSettings Settings => _settings;

        /// <summary>Destruibles que conoce (para tests).</summary>
        public int KnownCount => _shown.Count;

        private void OnRegistered(in DestructibleRegistered command)
        {
            if (command.Id.IsNone)
            {
                return;
            }

            _shown[command.Id] = new Shown(1f, 0, 0f, command.Position);
        }

        private void OnStageChanged(in DestructibleStageChanged fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            if (!_shown.TryGetValue(fact.Id, out Shown last))
            {
                last = new Shown(1f, 0, 0f, fact.Point);
            }

            float radius = _settings.RadiusFor(fact.Cause);
            float integrity = Mathf.Clamp01(fact.Integrity01);
            bool newMark = radius > 0f;
            bool changed = newMark
                || fact.Stage != last.Stage
                || Mathf.Abs(integrity - last.Integrity) >= _settings.MinDamageStep;
            if (!changed)
            {
                return;
            }

            Vector3 point = newMark ? fact.Point : last.Point;
            _shown[fact.Id] = new Shown(integrity, fact.Stage, last.Burn, point);
            Cues.Publish(new SurfaceDamageCue(fact.Id, integrity, fact.Stage, point, radius, last.Burn));
        }

        private void OnBurnProgress(in BurnProgressChanged fact)
        {
            if (!_shown.TryGetValue(fact.Id, out Shown last))
            {
                return;   // no es un destruible: el quemado de otros objetos lo muestran otras vistas
            }

            float burn = Mathf.Clamp01(fact.Burn01);
            bool reachedEnd = burn >= 1f && last.Burn < 1f;
            if (!reachedEnd && Mathf.Abs(burn - last.Burn) < _settings.MinDamageStep)
            {
                return;
            }

            _shown[fact.Id] = new Shown(last.Integrity, last.Stage, burn, last.Point);
            Cues.Publish(new SurfaceDamageCue(fact.Id, last.Integrity, last.Stage, last.Point, 0f, burn));
        }

        private readonly struct Shown
        {
            public readonly float Integrity;
            public readonly int Stage;
            public readonly float Burn;
            public readonly Vector3 Point;

            public Shown(float integrity, int stage, float burn, Vector3 point)
            {
                Integrity = integrity;
                Stage = stage;
                Burn = burn;
                Point = point;
            }
        }
    }
}
