// VFXFinal · WP-22 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// LG-06 · Objetivo cumplido (n° 35). Traduce el guion del juego (ObjectiveMirrorModel, WP-11: fases de
    /// <c>OperacionDirector</c>/<c>MisionDirector</c> y sub-objetivos) en <see cref="ObjectiveBeaconCue"/> y en su sonido
    /// (<see cref="SoundCue"/> <c>ObjectiveDone</c>). Reglas:
    /// <list type="bullet">
    /// <item><see cref="ObjectiveActivated"/> con posición → baliza <c>Active</c>. Nunca hay dos activas: la anterior se
    /// oculta antes (<c>Hidden</c>). Sin posición no hay baliza (y la anterior se oculta igual). La misma activación
    /// repetida no vuelve a publicar.</item>
    /// <item><see cref="ObjectiveCompleted"/> → <c>Completed</c> (la columna colapsa) + <c>ObjectiveDone</c> en el lugar;
    /// a los <c>CompletedHoldSeconds</c>, <c>Hidden</c>. Si el hecho no trae posición se usa la de la baliza activa; sin
    /// ninguna, sólo suena.</item>
    /// <item><see cref="SubObjectiveCompleted"/> (torre, generador, terminal, carga, helicóptero, tanque; la reanimación
    /// sólo con <c>CelebrateRevive</c>) → un colapso en su lugar con índice propio (desde
    /// <c>SubObjectiveIndexBase</c>), sonido más suave y agudo, y <c>Hidden</c> después.</item>
    /// <item><see cref="MissionFailed"/> → la baliza activa pasa a <c>Failed</c> (o <c>Hidden</c>) y después a oculta.</item>
    /// <item>Clase Permanente: mientras haya baliza activa se vuelve a avisar cada <c>RefreshSeconds</c>. Así, si el
    /// efecto estaba apagado cuando se activó el objetivo (la compuerta no deja pasar <c>Active</c>), al encenderlo la
    /// baliza reaparece sola. <c>Hidden</c> es de cierre: pasa siempre, nada queda a la vista con el efecto apagado.</item>
    /// </list>
    /// </summary>
    public sealed class Lg06_ObjetivoCumplidoController : ControllerBase, ITickable
    {
        private readonly Lg06_ObjetivoCumplidoControllerSettings _settings;
        private readonly List<Lg06_BeaconRelease> _releases = new List<Lg06_BeaconRelease>(4);
        private bool _active;
        private int _activeIndex;
        private Vector3 _activePosition;
        private ObjectiveKind _activeKind;
        private float _lastAnnounce;
        private int _subCounter;

        public Lg06_ObjetivoCumplidoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Lg06_ObjetivoCumplidoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = Resolve(settings, log);
            On<ObjectiveActivated>(OnActivated);
            On<ObjectiveCompleted>(OnCompleted);
            On<SubObjectiveCompleted>(OnSubObjectiveCompleted);
            On<MissionFailed>(OnMissionFailed);
        }

        /// <summary>Ajustes efectivos (con los inválidos reemplazados por los valores por defecto).</summary>
        public Lg06_ObjetivoCumplidoControllerSettings Settings => _settings;

        /// <summary>true si hay una baliza activa.</summary>
        public bool HasActiveBeacon => _active;

        /// <summary>Índice de la baliza activa (-1 si no hay).</summary>
        public int ActiveIndex => _active ? _activeIndex : -1;

        /// <summary>Balizas cumplidas o fallidas que esperan pasar a ocultas.</summary>
        public int PendingReleases => _releases.Count;

        /// <summary>Tipo de objetivo con el que se pinta un sub-objetivo.</summary>
        public static ObjectiveKind KindOf(SubObjectiveKind kind)
        {
            switch (kind)
            {
                case SubObjectiveKind.Terminal:
                case SubObjectiveKind.Revive:
                    return ObjectiveKind.Interact;
                default:
                    return ObjectiveKind.Destroy;
            }
        }

        public void Tick(float deltaTime)
        {
            float now = Clock.Time;
            for (int i = 0; i < _releases.Count; i++)
            {
                Lg06_BeaconRelease release = _releases[i];
                if (now + 1e-5f < release.DueTime)
                {
                    continue;
                }

                _releases.RemoveAt(i);
                i--;
                if (_active && _activeIndex == release.Index)
                {
                    continue;   // el mismo índice volvió a activarse: no se apaga la baliza nueva
                }

                Cues.Publish(new ObjectiveBeaconCue(release.Index, release.Position, ObjectiveState.Hidden, release.Kind));
            }

            if (_active && now - _lastAnnounce >= _settings.RefreshSeconds - 1e-5f)
            {
                Announce();
            }
        }

        private void OnActivated(in ObjectiveActivated fact)
        {
            if (_active && fact.HasPosition && fact.Index == _activeIndex && fact.Position == _activePosition && fact.Kind == _activeKind)
            {
                return;   // repetida
            }

            HideActive();
            if (!fact.HasPosition)
            {
                return;
            }

            _active = true;
            _activeIndex = fact.Index;
            _activePosition = fact.Position;
            _activeKind = fact.Kind;
            Announce();
        }

        private void OnCompleted(in ObjectiveCompleted fact)
        {
            bool matchesActive = _active && fact.Index == _activeIndex;
            bool hasPosition = fact.HasPosition || matchesActive;
            Vector3 position = fact.HasPosition ? fact.Position : _activePosition;
            if (matchesActive)
            {
                _active = false;
            }
            else
            {
                HideActive();   // el guion cerró otro objetivo: no queda una baliza vieja
            }

            if (!hasPosition)
            {
                Cues.Publish(new SoundCue(SoundId.ObjectiveDone, Vector3.zero, _settings.ObjectiveDoneVolume, 1f));
                return;
            }

            Cues.Publish(new ObjectiveBeaconCue(fact.Index, position, ObjectiveState.Completed, fact.Kind));
            Cues.Publish(new SoundCue(SoundId.ObjectiveDone, position, _settings.ObjectiveDoneVolume, 1f));
            Schedule(fact.Index, position, fact.Kind);
        }

        private void OnSubObjectiveCompleted(in SubObjectiveCompleted fact)
        {
            if (!_settings.CelebrateSubObjectives || (fact.Kind == SubObjectiveKind.Revive && !_settings.CelebrateRevive))
            {
                return;
            }

            int index = _settings.SubObjectiveIndexBase + _subCounter;
            _subCounter = (_subCounter + 1) % 1000;
            ObjectiveKind kind = KindOf(fact.Kind);
            Cues.Publish(new ObjectiveBeaconCue(index, fact.Position, ObjectiveState.Completed, kind));
            Cues.Publish(new SoundCue(SoundId.ObjectiveDone, fact.Position, _settings.SubObjectiveVolume, _settings.SubObjectivePitch));
            Schedule(index, fact.Position, kind);
        }

        private void OnMissionFailed(in MissionFailed fact)
        {
            if (!_active)
            {
                return;
            }

            if (!_settings.FailOnMissionFailed)
            {
                HideActive();
                return;
            }

            _active = false;
            Cues.Publish(new ObjectiveBeaconCue(_activeIndex, _activePosition, ObjectiveState.Failed, _activeKind));
            Schedule(_activeIndex, _activePosition, _activeKind);
        }

        private void Announce()
        {
            _lastAnnounce = Clock.Time;
            Cues.Publish(new ObjectiveBeaconCue(_activeIndex, _activePosition, ObjectiveState.Active, _activeKind));
        }

        private void HideActive()
        {
            if (!_active)
            {
                return;
            }

            _active = false;
            Cues.Publish(new ObjectiveBeaconCue(_activeIndex, _activePosition, ObjectiveState.Hidden, _activeKind));
        }

        private void Schedule(int index, Vector3 position, ObjectiveKind kind)
        {
            for (int i = _releases.Count - 1; i >= 0; i--)
            {
                if (_releases[i].Index == index)
                {
                    _releases.RemoveAt(i);
                }
            }

            _releases.Add(new Lg06_BeaconRelease(index, position, kind, Clock.Time + _settings.CompletedHoldSeconds));
        }

        private static Lg06_ObjetivoCumplidoControllerSettings Resolve(Lg06_ObjetivoCumplidoControllerSettings settings, ILog log)
        {
            Lg06_ObjetivoCumplidoControllerSettings defaults = Lg06_ObjetivoCumplidoControllerSettings.CreateDefault();
            Lg06_ObjetivoCumplidoControllerSettings result = settings;
            bool fixedAny = false;
            if (!InRange(result.CompletedHoldSeconds, 0.8f, 5f)) { result.CompletedHoldSeconds = defaults.CompletedHoldSeconds; fixedAny = true; }
            if (!InRange(result.RefreshSeconds, 0.5f, 10f)) { result.RefreshSeconds = defaults.RefreshSeconds; fixedAny = true; }
            if (!InRange(result.ObjectiveDoneVolume, 0f, 1f)) { result.ObjectiveDoneVolume = defaults.ObjectiveDoneVolume; fixedAny = true; }
            if (!InRange(result.SubObjectiveVolume, 0f, 1f)) { result.SubObjectiveVolume = defaults.SubObjectiveVolume; fixedAny = true; }
            if (!InRange(result.SubObjectivePitch, 0.5f, 2f)) { result.SubObjectivePitch = defaults.SubObjectivePitch; fixedAny = true; }
            if (result.SubObjectiveIndexBase < 100) { result.SubObjectiveIndexBase = defaults.SubObjectiveIndexBase; fixedAny = true; }
            if (fixedAny)
            {
                log.Warn("Lg06_ObjetivoCumplidoController: ajustes inválidos reemplazados por los valores por defecto. Inicializar con CreateDefault().");
            }

            return result;
        }

        private static bool InRange(float value, float min, float max)
        {
            return value >= min && value <= max;   // NaN da false
        }
    }
}
