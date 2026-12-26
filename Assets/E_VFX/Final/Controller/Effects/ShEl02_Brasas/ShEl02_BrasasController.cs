// VFXFinal · A1 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>Ajustes de presentación de <see cref="ShEl02_BrasasController"/> (los serializa el instalador).</summary>
    [Serializable]
    public struct ShEl02_BrasasControllerSettings
    {
        [Tooltip("Segundos que tardan los restos en enfriarse del todo.")]
        public float CoolSeconds;

        [Tooltip("Calor inicial (0..1) de los restos de una explosión.")]
        [Range(0f, 1f)]
        public float ExplosionHeat;

        [Tooltip("Calor inicial (0..1) cuando el fuego hace cambiar de etapa a un destruible.")]
        [Range(0f, 1f)]
        public float FireHeat;

        [Tooltip("Calor inicial (0..1) de algo que terminó de quemarse (BurnedOut).")]
        [Range(0f, 1f)]
        public float BurnedOutHeat;

        /// <summary>Enfría en 6 s; explosión y quemado completo al rojo blanco (1), cambio de etapa por fuego 0,8.</summary>
        public static ShEl02_BrasasControllerSettings CreateDefault()
        {
            return new ShEl02_BrasasControllerSettings
            {
                CoolSeconds = 6f,
                ExplosionHeat = 1f,
                FireHeat = 0.8f,
                BurnedOutHeat = 1f,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto (los calores se recortan a 0..1).</summary>
        public ShEl02_BrasasControllerSettings Resolved()
        {
            ShEl02_BrasasControllerSettings defaults = CreateDefault();
            ShEl02_BrasasControllerSettings s = this;
            if (!(s.CoolSeconds > 0f) || float.IsInfinity(s.CoolSeconds)) s.CoolSeconds = defaults.CoolSeconds;
            if (!(s.ExplosionHeat > 0f)) s.ExplosionHeat = defaults.ExplosionHeat;
            if (!(s.FireHeat > 0f)) s.FireHeat = defaults.FireHeat;
            if (!(s.BurnedOutHeat > 0f)) s.BurnedOutHeat = defaults.BurnedOutHeat;
            s.ExplosionHeat = Mathf.Min(1f, s.ExplosionHeat);
            s.FireHeat = Mathf.Min(1f, s.FireHeat);
            s.BurnedOutHeat = Mathf.Min(1f, s.BurnedOutHeat);
            return s;
        }

        /// <summary>Calor inicial para un cambio de etapa según su causa (0 = no deja brasas: bala, golpe, caída).</summary>
        public float HeatFor(DamageKind cause)
        {
            switch (cause)
            {
                case DamageKind.Explosion: return ExplosionHeat;
                case DamageKind.Fire: return FireHeat;
                default: return 0f;
            }
        }
    }

    /// <summary>
    /// SH-EL-02 · Brasas y escombros calientes. Traduce hechos de combustión y destrucción a <see cref="HeatGlowCue"/>:
    /// <list type="bullet">
    /// <item><see cref="BurnedOut"/>: lo que terminó de quemarse queda al rojo (<c>BurnedOutHeat</c>).</item>
    /// <item><see cref="DestructibleStageChanged"/> con causa Explosion o Fire: los restos quedan calientes
    /// (<c>ExplosionHeat</c> / <c>FireHeat</c>). Otras causas (bala, golpe, caída) no dejan brasas.</item>
    /// </list>
    /// El enfriado lo hace la vista en <c>CoolSeconds</c>; el controller sólo dice cuánto calor y cuánto dura.
    /// </summary>
    public sealed class ShEl02_BrasasController : ControllerBase
    {
        private readonly ShEl02_BrasasControllerSettings _settings;

        public ShEl02_BrasasController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, ShEl02_BrasasControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<BurnedOut>(OnBurnedOut);
            On<DestructibleStageChanged>(OnStageChanged);
        }

        public ShEl02_BrasasControllerSettings Settings => _settings;

        private void OnBurnedOut(in BurnedOut fact)
        {
            Glow(fact.Id, _settings.BurnedOutHeat);
        }

        private void OnStageChanged(in DestructibleStageChanged fact)
        {
            Glow(fact.Id, _settings.HeatFor(fact.Cause));
        }

        private void Glow(EntityId id, float heat)
        {
            if (id.IsNone || !(heat > 0f))
            {
                return;
            }

            Cues.Publish(new HeatGlowCue(id, heat, _settings.CoolSeconds));
        }
    }
}
