// VFXFinal · A6 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes del controller de la explosión de bombardeo (PS-01): la tabla de escala por tipo y el rango de la potencia.
    /// Para valores iniciales usar <see cref="CreateDefault"/> (un struct en cero se corrige al construir).
    /// </summary>
    [Serializable]
    public struct Ps01_ExplosionBombardeoControllerSettings
    {
        [Tooltip("Escala visual de un proyectil (Shell) con potencia 1 antes del rango de potencia.")]
        [Min(0.01f)] public float ShellScale;

        [Tooltip("Escala visual de una granada de fragmentación.")]
        [Min(0.01f)] public float GrenadeScale;

        [Tooltip("Escala visual de la explosión de la incendiaria.")]
        [Min(0.01f)] public float IncendiaryScale;

        [Tooltip("Escala visual de un barril.")]
        [Min(0.01f)] public float BarrelScale;

        [Tooltip("Factor con potencia 0 (escala = tabla x Lerp(PowerMin, PowerMax, potencia)).")]
        [Min(0.01f)] public float PowerMin;

        [Tooltip("Factor con potencia 1.")]
        [Min(0.01f)] public float PowerMax;

        public static Ps01_ExplosionBombardeoControllerSettings CreateDefault()
        {
            return new Ps01_ExplosionBombardeoControllerSettings
            {
                ShellScale = 1f,
                GrenadeScale = 0.6f,
                IncendiaryScale = 0.5f,
                BarrelScale = 0.8f,
                PowerMin = 0.6f,
                PowerMax = 1.2f,
            };
        }

        /// <summary>Copia con los valores inválidos (0, negativos, NaN, infinitos) reemplazados por los de <see cref="CreateDefault"/>.</summary>
        public Ps01_ExplosionBombardeoControllerSettings Resolved()
        {
            Ps01_ExplosionBombardeoControllerSettings d = CreateDefault();
            Ps01_ExplosionBombardeoControllerSettings s = this;
            if (!Valid(s.ShellScale)) s.ShellScale = d.ShellScale;
            if (!Valid(s.GrenadeScale)) s.GrenadeScale = d.GrenadeScale;
            if (!Valid(s.IncendiaryScale)) s.IncendiaryScale = d.IncendiaryScale;
            if (!Valid(s.BarrelScale)) s.BarrelScale = d.BarrelScale;
            if (!Valid(s.PowerMin)) s.PowerMin = d.PowerMin;
            if (!Valid(s.PowerMax)) s.PowerMax = d.PowerMax;
            return s;
        }

        /// <summary>Escala de la tabla para un tipo de explosión.</summary>
        public float ScaleOf(ExplosionKind kind)
        {
            switch (kind)
            {
                case ExplosionKind.Grenade: return GrenadeScale;
                case ExplosionKind.Incendiary: return IncendiaryScale;
                case ExplosionKind.Barrel: return BarrelScale;
                default: return ShellScale;
            }
        }

        private static bool Valid(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }
    }

    /// <summary>
    /// Controller de la explosión de bombardeo (PS-01, efecto 16): <see cref="ExplosionOccurred"/> (de BombardmentModel o
    /// GrenadeModel) -> <see cref="ExplosionBurstCue"/> con escala = tabla por tipo x Lerp(0,6; 1,2; potencia), la normal
    /// normalizada (nula -> arriba) y la superficie del punto. Cada explosión es un evento discreto: se publica siempre.
    /// </summary>
    public sealed class Ps01_ExplosionBombardeoController : ControllerBase
    {
        private readonly Ps01_ExplosionBombardeoControllerSettings _settings;

        public Ps01_ExplosionBombardeoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Ps01_ExplosionBombardeoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<ExplosionOccurred>(OnExplosion);
        }

        public Ps01_ExplosionBombardeoControllerSettings Settings => _settings;

        /// <summary>Cuántos cues publicó (diagnóstico y tests).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>Escala visual de una explosión.</summary>
        public static float ScaleFor(ExplosionKind kind, float power01, in Ps01_ExplosionBombardeoControllerSettings settings)
        {
            float p = power01 > 0f ? (power01 < 1f ? power01 : 1f) : 0f;
            return settings.ScaleOf(kind) * Mathf.Lerp(settings.PowerMin, settings.PowerMax, p);
        }

        /// <summary>Normal normalizada; si llega nula o inválida, hacia arriba.</summary>
        public static Vector3 SafeNormal(Vector3 normal)
        {
            float sq = normal.sqrMagnitude;
            if (sq < 1e-10f || float.IsNaN(sq) || float.IsInfinity(sq))
            {
                return Vector3.up;
            }

            return normal / Mathf.Sqrt(sq);
        }

        private void OnExplosion(in ExplosionOccurred fact)
        {
            var cue = new ExplosionBurstCue(fact.Kind, fact.Position, SafeNormal(fact.Normal), ScaleFor(fact.Kind, fact.Power01, in _settings),
                fact.Surface);
            PublishedCount++;
            Cues.Publish(in cue);
        }
    }
}
