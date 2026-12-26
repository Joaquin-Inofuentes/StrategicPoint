// VFXFinal · WP-24 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// LG-08 · Misión cumplida. Escucha los hechos de misión de <c>ObjectiveMirrorModel</c> (WP-11) y publica:
    /// <list type="bullet">
    /// <item><c>MissionCompleted</c> → <see cref="MissionBannerCue"/> (cumplida, con los números del hecho), sonido
    /// <c>MissionComplete</c> y, si el último objetivo de esa misión tenía posición, una bengala de humo VERDE de EX-01
    /// (<see cref="SignalSmokeCue"/> con un id reservado, encendido, siseo en bucle y apagado a los
    /// <c>FlareSeconds</c>);</item>
    /// <item><c>MissionFailed</c> → cartel rojo y sonido <c>MissionFailed</c>, sin bengala;</item>
    /// <item><c>MissionStarted</c> → cartel de inicio (si los ajustes lo piden), sin sonido propio;</item>
    /// <item><c>GameWon</c> en el mismo cuadro que la última misión cumplida (así lo publica el espejo al ganar) → el
    /// sonido de cumplida no sale y queda el de LG-10 (con <c>YieldSoundToVictory</c>; el sonido espera un tic).</item>
    /// </list>
    /// La cámara lenta es de la vista y local del efecto: acá no hay nada de tiempo de Unity (contrato v2-SP, I-4). Todo
    /// sale por <c>Cues</c>, que en el juego es la compuerta de "LG-08": apagado, no sale nada nuevo; la bengala que ya
    /// estaba prendida se apaga igual (el cierre pasa por la compuerta como cue de liberación de WP-14).
    /// </summary>
    public sealed class Lg08_MisionCumplidaController : ControllerBase
    {
        private readonly IScheduler _scheduler;
        private readonly Lg08_MisionCumplidaControllerSettings _settings;

        private int _objectiveMission = int.MinValue;
        private Vector3 _objectivePosition;
        private bool _hasObjectivePosition;

        private bool _flareLit;
        private int _flareId;
        private Vector3 _flarePosition;
        private IScheduledCall _flareOff;
        private IScheduledCall _completeSound;

        public Lg08_MisionCumplidaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, IScheduler scheduler,
            Lg08_MisionCumplidaControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _settings = settings.Sanitized();
            On<ObjectiveCompleted>(OnObjectiveCompleted);
            On<MissionStarted>(OnMissionStarted);
            On<MissionCompleted>(OnMissionCompleted);
            On<MissionFailed>(OnMissionFailed);
            On<GameWon>(OnGameWon);
        }

        /// <summary>Sonidos de cumplida que no salieron porque llegó la victoria (pruebas y diagnóstico).</summary>
        public int SoundsYielded { get; private set; }

        /// <summary>Ajustes efectivos (ya saneados).</summary>
        public Lg08_MisionCumplidaControllerSettings Settings => _settings;

        /// <summary>Carteles publicados (para pruebas y diagnóstico).</summary>
        public int BannersPublished { get; private set; }

        /// <summary>true mientras la bengala verde de LG-08 está prendida.</summary>
        public bool FlareLit => _flareLit;

        /// <summary>Id de la bengala prendida (o la última).</summary>
        public int FlareId => _flareId;

        /// <summary>Id de bengala que usa LG-08 para una misión.</summary>
        public int FlareIdFor(int missionId)
        {
            return unchecked(_settings.FlareIdBase + missionId);
        }

        private void OnObjectiveCompleted(in ObjectiveCompleted fact)
        {
            if (!fact.HasPosition)
            {
                return;
            }

            _objectiveMission = fact.MissionId;
            _objectivePosition = fact.Position;
            _hasObjectivePosition = true;
        }

        private void OnMissionStarted(in MissionStarted fact)
        {
            if (fact.MissionId != _objectiveMission)
            {
                _hasObjectivePosition = false;
            }

            if (!_settings.BannerOnStart)
            {
                return;
            }

            PublishBanner(new MissionBannerCue(BannerKind.MissionStart, fact.MissionId, 0f, 0, 0, 0));
        }

        private void OnMissionCompleted(in MissionCompleted fact)
        {
            PublishBanner(new MissionBannerCue(BannerKind.MissionComplete, fact.MissionId, fact.Seconds, fact.Kills, fact.Headshots,
                fact.Score));
            if (_settings.YieldSoundToVictory)
            {
                CancelCompleteSound();
                _completeSound = _scheduler.After(0f, PublishCompleteSound);
            }
            else
            {
                PublishCompleteSound();
            }

            if (_settings.GreenFlare && _hasObjectivePosition && _objectiveMission == fact.MissionId)
            {
                LightFlare(fact.MissionId, _objectivePosition);
            }
        }

        private void PublishCompleteSound()
        {
            _completeSound = null;
            Cues.Publish(new SoundCue(SoundId.MissionComplete, Vector3.zero, _settings.BannerVolume, 1f));
        }

        private void OnGameWon(in GameWon fact)
        {
            if (_completeSound != null && _completeSound.IsPending)
            {
                SoundsYielded++;
            }

            CancelCompleteSound();
            Extinguish();   // la toma final atraviesa el helipuerto: la bengala de la última misión no la tapa
        }

        private void CancelCompleteSound()
        {
            IScheduledCall pending = _completeSound;
            _completeSound = null;
            if (pending != null && pending.IsPending)
            {
                pending.Cancel();
            }
        }

        private void OnMissionFailed(in MissionFailed fact)
        {
            PublishBanner(new MissionBannerCue(BannerKind.MissionFailed, fact.MissionId, 0f, 0, 0, 0));
            Cues.Publish(new SoundCue(SoundId.MissionFailed, Vector3.zero, _settings.BannerVolume, 1f));
        }

        private void PublishBanner(in MissionBannerCue cue)
        {
            BannersPublished++;
            Cues.Publish(in cue);
        }

        private void LightFlare(int missionId, Vector3 position)
        {
            if (_flareLit)
            {
                Extinguish();
            }

            _flareLit = true;
            _flareId = FlareIdFor(missionId);
            _flarePosition = position;
            Cues.Publish(new SignalSmokeCue(_flareId, position, SignalColor.Green, true));
            Cues.Publish(new SoundCue(SoundId.FlareIgnite, position, _settings.FlareVolume, 1f));
            Cues.Publish(new SoundLoopCue(SoundId.FlareLoop, _flareId, position, true, _settings.FlareLoopVolume));
            _flareOff = _scheduler.After(_settings.FlareSeconds, Extinguish);
        }

        private void Extinguish()
        {
            IScheduledCall pending = _flareOff;
            _flareOff = null;
            if (pending != null && pending.IsPending)
            {
                pending.Cancel();
            }

            if (!_flareLit)
            {
                return;
            }

            _flareLit = false;
            Cues.Publish(new SignalSmokeCue(_flareId, _flarePosition, SignalColor.Green, false));
            Cues.Publish(new SoundLoopCue(SoundId.FlareLoop, _flareId, _flarePosition, false, 0f));
        }

        protected override void OnDispose()
        {
            // Al cerrar el ámbito no se publica nada (las vistas y el servicio de audio se cierran con él).
            IScheduledCall pending = _flareOff;
            _flareOff = null;
            if (pending != null && pending.IsPending)
            {
                pending.Cancel();
            }

            CancelCompleteSound();
            _flareLit = false;
        }
    }
}
