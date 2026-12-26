// VFXFinal · A3 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="ShTr01_VegetacionVientoController"/>. Los serializa el instalador; un campo
    /// en 0 (o el struct sin inicializar) toma el valor de <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct ShTr01_VegetacionVientoControllerSettings
    {
        [Tooltip("El radio del empujón a la vegetación es el radio de la explosión por este factor.")]
        public float ImpulseRadiusScale;

        [Tooltip("La fuerza del empujón es la potencia de la explosión por este factor (después se satura a 0..1).")]
        public float ImpulsePowerScale;

        [Tooltip("Por debajo de esta fuerza no se publica empujón (explosiones chicas o lejanas).")]
        public float MinImpulseStrength;

        [Tooltip("Cambio mínimo de quemado de una mata para volver a publicar FoliageBurnCue.")]
        public float MinBurnStep;

        /// <summary>Radio x 2, potencia x 1, mínimo 0,05, paso de quemado 0,01.</summary>
        public static ShTr01_VegetacionVientoControllerSettings CreateDefault()
        {
            return new ShTr01_VegetacionVientoControllerSettings
            {
                ImpulseRadiusScale = 2f,
                ImpulsePowerScale = 1f,
                MinImpulseStrength = 0.05f,
                MinBurnStep = 0.01f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public ShTr01_VegetacionVientoControllerSettings WithDefaults()
        {
            ShTr01_VegetacionVientoControllerSettings d = CreateDefault();
            ShTr01_VegetacionVientoControllerSettings s = this;
            if (!(s.ImpulseRadiusScale > 0f)) s.ImpulseRadiusScale = d.ImpulseRadiusScale;
            if (!(s.ImpulsePowerScale > 0f)) s.ImpulsePowerScale = d.ImpulsePowerScale;
            if (!(s.MinImpulseStrength > 0f)) s.MinImpulseStrength = d.MinImpulseStrength;
            if (!(s.MinBurnStep > 0f)) s.MinBurnStep = d.MinBurnStep;
            return s;
        }
    }

    /// <summary>
    /// SH-TR-01 · Vegetación con viento (ficha 5). Traduce hechos del dominio en cues de vegetación:
    /// <list type="bullet">
    /// <item><see cref="ExplosionOccurred"/> -> <see cref="FoliageImpulseCue"/> en la posición de la explosión, con radio
    /// = radio x <c>ImpulseRadiusScale</c> y fuerza = saturate(potencia x <c>ImpulsePowerScale</c>).</item>
    /// <item><see cref="BurnProgressChanged"/> -> <see cref="FoliageBurnCue"/> para esa entidad (las vistas sólo reaccionan
    /// si la entidad es una de sus matas: el controller no sabe qué es vegetación). No republica si el quemado cambió
    /// menos de <c>MinBurnStep</c>, salvo al llegar a 1.</item>
    /// </list>
    /// El <see cref="WindCue"/> lo publica el <see cref="WindCueController"/> compartido. Sólo guarda estado de
    /// presentación (el último quemado enviado por entidad).
    /// </summary>
    public sealed class ShTr01_VegetacionVientoController : ControllerBase
    {
        private readonly ShTr01_VegetacionVientoControllerSettings _settings;
        private readonly Dictionary<int, float> _lastBurn = new Dictionary<int, float>();

        public ShTr01_VegetacionVientoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            ShTr01_VegetacionVientoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.WithDefaults();
            On<ExplosionOccurred>(OnExplosion);
            On<BurnProgressChanged>(OnBurnProgress);
        }

        /// <summary>Ajustes efectivos (con los valores por defecto aplicados).</summary>
        public ShTr01_VegetacionVientoControllerSettings Settings => _settings;

        private void OnExplosion(in ExplosionOccurred fact)
        {
            float strength = Saturate(fact.Power01 * _settings.ImpulsePowerScale);
            float radius = fact.Radius > 0f ? fact.Radius * _settings.ImpulseRadiusScale : 0f;
            if (strength < _settings.MinImpulseStrength || !(radius > 0f))
            {
                return;
            }

            Cues.Publish(new FoliageImpulseCue(fact.Position, radius, strength));
        }

        private void OnBurnProgress(in BurnProgressChanged fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            float burn = Saturate(fact.Burn01);
            if (_lastBurn.TryGetValue(fact.Id.Value, out float last))
            {
                bool reachedEnd = burn >= 1f && last < 1f;
                if (!reachedEnd && Mathf.Abs(burn - last) < _settings.MinBurnStep)
                {
                    return;
                }
            }

            _lastBurn[fact.Id.Value] = burn;
            Cues.Publish(new FoliageBurnCue(fact.Id, burn));
        }

        protected override void OnDispose()
        {
            _lastBurn.Clear();
        }

        private static float Saturate(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
