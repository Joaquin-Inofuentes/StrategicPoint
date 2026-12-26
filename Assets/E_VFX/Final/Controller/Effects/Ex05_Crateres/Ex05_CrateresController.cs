// VFXFinal · A7 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Ex05_CrateresController"/>. Los serializa el instalador; para valores
    /// iniciales usar <see cref="CreateDefault"/> (un struct en cero no es una configuración válida).
    /// </summary>
    [Serializable]
    public struct Ex05_CrateresControllerSettings
    {
        [Tooltip("Republicar el cráter cuando una explosión cercana lo agranda (mismo id, radio nuevo).")]
        public bool PublishMerges;

        [Tooltip("Radio (m, el del modelo, con escala 1) por debajo del cual el cráter no se muestra.")]
        [Min(0.001f)]
        public float MinRadius;

        /// <summary>Con fusiones; radio mínimo 5 cm.</summary>
        public static Ex05_CrateresControllerSettings CreateDefault()
        {
            return new Ex05_CrateresControllerSettings
            {
                PublishMerges = true,
                MinRadius = 0.05f,
            };
        }

        /// <summary>Copia con los valores inválidos (0, negativos, NaN) reemplazados por los de <see cref="CreateDefault"/>.</summary>
        public Ex05_CrateresControllerSettings Resolved()
        {
            Ex05_CrateresControllerSettings s = this;
            if (!(s.MinRadius > 0f) || float.IsInfinity(s.MinRadius)) s.MinRadius = CreateDefault().MinRadius;
            return s;
        }
    }

    /// <summary>
    /// EX-05 · Cráteres del bombardeo. Traduce los hechos del <c>CraterModel</c> en <see cref="CraterCue"/> (ficha 28):
    /// <list type="bullet">
    /// <item><see cref="CraterCreated"/> -> cue activo con posición, normal, radio (el del modelo, escala 1: la vista
    /// aplica su <c>RadiusFactor</c>, DECISIONES WP-13A) y superficie. También al fusionar: mismo id, radio nuevo.</item>
    /// <item><see cref="CraterRecycled"/> -> cue inactivo del cráter reciclado (con sus últimos datos), para que la
    /// vista lo funda antes de que el modelo reuse su lugar.</item>
    /// </list>
    /// Sólo guarda el último estado publicado de cada cráter vivo (presentación).
    /// </summary>
    public sealed class Ex05_CrateresController : ControllerBase
    {
        private readonly Ex05_CrateresControllerSettings _settings;
        private readonly Dictionary<int, CraterCue> _live = new Dictionary<int, CraterCue>();

        public Ex05_CrateresController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Ex05_CrateresControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<CraterCreated>(OnCraterCreated);
            On<CraterRecycled>(OnCraterRecycled);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Ex05_CrateresControllerSettings Settings => _settings;

        /// <summary>Cráteres que el controller sigue (mostrados y no reciclados).</summary>
        public int LiveCount => _live.Count;

        private void OnCraterCreated(in CraterCreated fact)
        {
            if (!(fact.Radius >= _settings.MinRadius))
            {
                return;
            }

            bool known = _live.ContainsKey(fact.CraterId);
            if (known && !_settings.PublishMerges)
            {
                return;
            }

            Vector3 normal = fact.Normal.sqrMagnitude > 1e-6f ? fact.Normal.normalized : Vector3.up;
            var cue = new CraterCue(fact.CraterId, fact.Position, normal, fact.Radius, fact.Surface, true);
            _live[fact.CraterId] = cue;
            Cues.Publish(cue);
        }

        private void OnCraterRecycled(in CraterRecycled fact)
        {
            if (!_live.TryGetValue(fact.CraterId, out CraterCue last))
            {
                return;
            }

            _live.Remove(fact.CraterId);
            Cues.Publish(new CraterCue(last.CraterId, last.Position, last.Normal, last.Radius, last.Surface, false));
        }

        protected override void OnDispose()
        {
            _live.Clear();
        }
    }
}
