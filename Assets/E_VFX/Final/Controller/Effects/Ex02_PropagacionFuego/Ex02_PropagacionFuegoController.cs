// VFXFinal · A3 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Ex02_PropagacionFuegoController"/>. Un campo en 0 (o el struct sin
    /// inicializar) toma el valor de <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct Ex02_PropagacionFuegoControllerSettings
    {
        [Tooltip("Metros que se suben origen y destino del arco (ficha 25: 1,5 m, a la altura de la copa).")]
        public float ArcLift;

        [Tooltip("Por debajo de esta distancia (m) entre nodos no se dibuja arco (contagio sobre sí mismo).")]
        public float MinDistance;

        /// <summary>Valores de la ficha 25.</summary>
        public static Ex02_PropagacionFuegoControllerSettings CreateDefault()
        {
            return new Ex02_PropagacionFuegoControllerSettings
            {
                ArcLift = 1.5f,
                MinDistance = 0.05f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public Ex02_PropagacionFuegoControllerSettings WithDefaults()
        {
            Ex02_PropagacionFuegoControllerSettings d = CreateDefault();
            Ex02_PropagacionFuegoControllerSettings s = this;
            if (!(s.ArcLift > 0f) || float.IsInfinity(s.ArcLift)) s.ArcLift = d.ArcLift;
            if (!(s.MinDistance > 0f) || float.IsInfinity(s.MinDistance)) s.MinDistance = d.MinDistance;
            return s;
        }
    }

    /// <summary>
    /// EX-02 · Fuego que se propaga (ficha 25). Traduce cada <see cref="FireSpread"/> del <c>CombustionModel</c> en un
    /// <see cref="FireSpreadCue"/> con origen y destino subidos <c>ArcLift</c> metros (el arco de chispas sale de la copa
    /// del árbol que arde y cae en la del contagiado). El resto del incendio lo dibujan las vistas compuestas (llamas,
    /// fuego y chispas, carbonizado, brasas, distorsión, atmósfera) con sus propios controllers. Sin estado más allá de un
    /// contador para tests.
    /// </summary>
    public sealed class Ex02_PropagacionFuegoController : ControllerBase
    {
        private readonly Ex02_PropagacionFuegoControllerSettings _settings;

        public Ex02_PropagacionFuegoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Ex02_PropagacionFuegoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.WithDefaults();
            On<FireSpread>(OnFireSpread);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Ex02_PropagacionFuegoControllerSettings Settings => _settings;

        /// <summary>Arcos publicados desde que se creó el controller.</summary>
        public int ArcCount { get; private set; }

        private void OnFireSpread(in FireSpread fact)
        {
            Vector3 from = fact.FromPosition;
            Vector3 to = fact.ToPosition;
            if ((to - from).sqrMagnitude < _settings.MinDistance * _settings.MinDistance)
            {
                return;
            }

            Vector3 lift = new Vector3(0f, _settings.ArcLift, 0f);
            ArcCount++;
            Cues.Publish(new FireSpreadCue(from + lift, to + lift));
        }
    }
}
