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
    /// <summary>Ajustes de presentación de <see cref="ShOp03_CarbonizacionController"/> (los serializa el instalador).</summary>
    [Serializable]
    public struct ShOp03_CarbonizacionControllerSettings
    {
        [Tooltip("Cambio mínimo de quemado o de calor (0..1) para volver a publicar el cue.")]
        public float MinStep;

        /// <summary>Paso mínimo 0,01.</summary>
        public static ShOp03_CarbonizacionControllerSettings CreateDefault()
        {
            return new ShOp03_CarbonizacionControllerSettings { MinStep = 0.01f };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public ShOp03_CarbonizacionControllerSettings Resolved()
        {
            ShOp03_CarbonizacionControllerSettings s = this;
            if (!(s.MinStep > 0f)) s.MinStep = CreateDefault().MinStep;
            return s;
        }
    }

    /// <summary>
    /// SH-OP-03 · Quemado y carbonización. Traduce la combustión a <see cref="BurnVisualCue"/>:
    /// <list type="bullet">
    /// <item><see cref="IgnitionStarted"/> guarda el punto de encendido por entidad (el primero: el frente avanza desde
    /// ahí) y publica un cue con el quemado y el calor que tenga en ese momento.</item>
    /// <item><see cref="BurnProgressChanged"/> publica quemado y calor con ese origen. Sin encendido conocido no publica
    /// (todavía no hay frente).</item>
    /// <item><see cref="BurnedOut"/> publica el último cue con quemado 1 (el calor sigue bajando con los
    /// BurnProgressChanged del enfriado).</item>
    /// <item>No repite el cue si quemado y calor cambiaron menos que <c>MinStep</c> (salvo los extremos).</item>
    /// </list>
    /// </summary>
    public sealed class ShOp03_CarbonizacionController : ControllerBase
    {
        private readonly ShOp03_CarbonizacionControllerSettings _settings;
        private readonly Dictionary<EntityId, Shown> _shown = new Dictionary<EntityId, Shown>();

        public ShOp03_CarbonizacionController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            ShOp03_CarbonizacionControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<IgnitionStarted>(OnIgnition);
            On<BurnProgressChanged>(OnProgress);
            On<BurnedOut>(OnBurnedOut);
        }

        public ShOp03_CarbonizacionControllerSettings Settings => _settings;

        /// <summary>Origen guardado de una entidad (false si todavía no se encendió).</summary>
        public bool TryGetOrigin(EntityId id, out Vector3 origin)
        {
            if (_shown.TryGetValue(id, out Shown shown))
            {
                origin = shown.Origin;
                return true;
            }

            origin = Vector3.zero;
            return false;
        }

        private void OnIgnition(in IgnitionStarted fact)
        {
            if (fact.Id.IsNone || _shown.ContainsKey(fact.Id))
            {
                return;   // el origen es el del primer encendido
            }

            var shown = new Shown(fact.Point, 0f, 0f);
            _shown[fact.Id] = shown;
            Cues.Publish(new BurnVisualCue(fact.Id, 0f, 0f, fact.Point));
        }

        private void OnProgress(in BurnProgressChanged fact)
        {
            if (!_shown.TryGetValue(fact.Id, out Shown last))
            {
                return;
            }

            float burn = Mathf.Clamp01(fact.Burn01);
            float heat = Mathf.Clamp01(fact.Heat01);
            bool extreme = (burn >= 1f && last.Burn < 1f) || (heat <= 0f && last.Heat > 0f) || (heat >= 1f && last.Heat < 1f);
            if (!extreme && Mathf.Abs(burn - last.Burn) < _settings.MinStep && Mathf.Abs(heat - last.Heat) < _settings.MinStep)
            {
                return;
            }

            Publish(fact.Id, last.Origin, burn, heat);
        }

        private void OnBurnedOut(in BurnedOut fact)
        {
            if (!_shown.TryGetValue(fact.Id, out Shown last) || last.Burn >= 1f)
            {
                return;
            }

            Publish(fact.Id, last.Origin, 1f, last.Heat);
        }

        private void Publish(EntityId id, Vector3 origin, float burn, float heat)
        {
            _shown[id] = new Shown(origin, burn, heat);
            Cues.Publish(new BurnVisualCue(id, burn, heat, origin));
        }

        private readonly struct Shown
        {
            public readonly Vector3 Origin;
            public readonly float Burn;
            public readonly float Heat;

            public Shown(Vector3 origin, float burn, float heat)
            {
                Origin = origin;
                Burn = burn;
                Heat = heat;
            }
        }
    }
}
