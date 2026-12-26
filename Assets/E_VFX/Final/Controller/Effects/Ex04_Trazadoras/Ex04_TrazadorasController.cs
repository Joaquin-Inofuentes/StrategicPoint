// VFXFinal · A9 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Ex04_TrazadorasController"/> (los serializa el instalador). Un campo en 0
    /// (o el struct sin inicializar) toma el valor por defecto.
    /// </summary>
    [Serializable]
    public struct Ex04_TrazadorasControllerSettings
    {
        [Tooltip("Trazadoras más cortas que esto (m) no se muestran: no se llegarían a ver.")]
        [Min(0f)]
        public float MinLengthMeters;

        [Tooltip("Multiplicador de la velocidad que trae el hecho (1 = tal cual).")]
        [Min(0.01f)]
        public float SpeedScale;

        [Tooltip("Tope de la velocidad visual (m/s): por encima la trazadora cruzaría la pantalla en un cuadro.")]
        [Min(1f)]
        public float MaxSpeed;

        /// <summary>Largo mínimo 0,2 m, velocidad tal cual, tope 1000 m/s.</summary>
        public static Ex04_TrazadorasControllerSettings CreateDefault()
        {
            return new Ex04_TrazadorasControllerSettings
            {
                MinLengthMeters = 0.2f,
                SpeedScale = 1f,
                MaxSpeed = 1000f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public Ex04_TrazadorasControllerSettings WithDefaults()
        {
            Ex04_TrazadorasControllerSettings d = CreateDefault();
            Ex04_TrazadorasControllerSettings s = this;
            if (!(s.MinLengthMeters >= 0f) || float.IsInfinity(s.MinLengthMeters)) s.MinLengthMeters = d.MinLengthMeters;
            if (!(s.SpeedScale > 0f) || float.IsInfinity(s.SpeedScale)) s.SpeedScale = d.SpeedScale;
            if (!(s.MaxSpeed > 0f) || float.IsInfinity(s.MaxSpeed)) s.MaxSpeed = d.MaxSpeed;
            return s;
        }
    }

    /// <summary>
    /// EX-04 · Estela de trazadoras. <see cref="TracerSpawned"/> (BallisticsModel, en el disparo 1, 1 + N...) ->
    /// <see cref="TracerCue"/> con el mismo origen y fin y la velocidad escalada y acotada. Descarta las trazadoras
    /// más cortas que <c>MinLengthMeters</c> y las de velocidad nula. No guarda estado de juego.
    /// </summary>
    public sealed class Ex04_TrazadorasController : ControllerBase
    {
        private readonly Ex04_TrazadorasControllerSettings _settings;

        public Ex04_TrazadorasController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Ex04_TrazadorasControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.WithDefaults();
            On<TracerSpawned>(OnTracerSpawned);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Ex04_TrazadorasControllerSettings Settings => _settings;

        /// <summary>Cues publicados desde la creación (para tests).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>Trazadoras descartadas por cortas o sin velocidad (para tests).</summary>
        public int SkippedCount { get; private set; }

        private void OnTracerSpawned(in TracerSpawned fact)
        {
            float length = Vector3.Distance(fact.Origin, fact.End);
            if (!(fact.Speed > 0f) || length < _settings.MinLengthMeters || float.IsNaN(length))
            {
                SkippedCount++;
                return;
            }

            float speed = Mathf.Min(fact.Speed * _settings.SpeedScale, _settings.MaxSpeed);
            var cue = new TracerCue(fact.Origin, fact.End, speed);
            Cues.Publish(in cue);
            PublishedCount++;
        }
    }
}
