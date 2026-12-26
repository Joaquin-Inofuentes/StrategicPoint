// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// LG-04 · Racha de bajas (n° 33). Traduce la racha del juego (<c>RachaDeBajas</c>, por
    /// <see cref="StreakChanged"/>/<see cref="StreakEnded"/> de StreakMirrorModel) en <see cref="StreakAuraCue"/> y en el
    /// sonido propio del efecto (<see cref="SoundCue"/>, así obedece la compuerta). Reglas:
    /// <list type="bullet">
    /// <item>El aura se enciende con la racha en el mínimo o más (<c>MinLevel</c>, 2) o, si
    /// <c>ShowFuryBelowMinLevel</c>, mientras dure la furia real del juego.</item>
    /// <item><c>Level01</c> = MinLevel01 + (1 - MinLevel01) x t^LevelCurve, con t = (nivel - mínimo) / (máximo - mínimo)
    /// limitado a 0..1: crece con el nivel (2 &lt; 5 &lt; 10, aceptación de la ficha).</item>
    /// <item>Latido (<c>Pulse01</c> = 1) con cada baja nueva (el nivel sube) y al entrar en furia; nunca dos latidos a
    /// menos de <c>MinSecondsBetweenPulses</c> (0,34 s: menos de 3 destellos por segundo). Un latido que cae antes
    /// sale como cue sin latido.</item>
    /// <item><c>StreakUp</c> cuando el nivel sube dentro del aura, más agudo en cada nivel; <c>StreakLost</c> cuando
    /// termina una racha que tenía el aura encendida.</item>
    /// <item>Apagado: un cue con <c>Level = 0</c> (la compuerta lo deja pasar siempre: es de cierre). Sólo se publica
    /// si el aura estaba encendida.</item>
    /// <item>Un cambio que no mueve nada visible (por ejemplo, la furia sigue igual y el nivel no cambia) no publica.</item>
    /// </list>
    /// El controller no sabe que existen los ajustes: el brillo lo limita la compuerta (escala Level01 y Pulse01) y
    /// "reducir destellos" topea esa escala en 0,5 (WP-14).
    /// </summary>
    public sealed class Lg04_RachaBajasController : ControllerBase
    {
        private readonly Lg04_RachaBajasControllerSettings _settings;
        private bool _visible;
        private int _level;
        private bool _fury;
        private bool _hasPulsed;
        private float _lastPulseTime;

        public Lg04_RachaBajasController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Lg04_RachaBajasControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = Resolve(settings, log);
            On<StreakChanged>(OnStreakChanged);
            On<StreakEnded>(OnStreakEnded);
        }

        /// <summary>Ajustes efectivos (con los inválidos reemplazados por los valores por defecto).</summary>
        public Lg04_RachaBajasControllerSettings Settings => _settings;

        /// <summary>true mientras el aura está encendida (último cue publicado con nivel).</summary>
        public bool IsAuraOn => _visible;

        /// <summary>Último nivel visto.</summary>
        public int Level => _level;

        /// <summary>Level01 que corresponde a <paramref name="level"/> con estos ajustes (0 por debajo del mínimo).</summary>
        public float Level01Of(int level)
        {
            if (level < _settings.MinLevel)
            {
                return 0f;
            }

            float span = Mathf.Max(1, _settings.MaxLevel - _settings.MinLevel);
            float t = Mathf.Clamp01((level - _settings.MinLevel) / span);
            return Mathf.Clamp01(_settings.MinLevel01 + (1f - _settings.MinLevel01) * Mathf.Pow(t, _settings.LevelCurve));
        }

        /// <summary>Tono de StreakUp para <paramref name="level"/>.</summary>
        public float PitchOf(int level)
        {
            int above = Mathf.Max(0, level - _settings.MinLevel);
            return Mathf.Min(_settings.MaxPitch, 1f + above * _settings.PitchStepPerLevel);
        }

        private void OnStreakChanged(in StreakChanged fact)
        {
            int level = fact.Level > 0 ? fact.Level : 0;
            bool fury = fact.FuryActive;
            bool inRange = level >= _settings.MinLevel;
            bool visible = inRange || (fury && _settings.ShowFuryBelowMinLevel);
            bool rose = level > _level;
            bool furyStarted = fury && !_fury;
            int previousLevel = _level;
            bool previousFury = _fury;
            _level = level;
            _fury = fury;

            if (!visible)
            {
                TurnOff();
                return;
            }

            bool wantsPulse = (rose && inRange) || (furyStarted && _settings.PulseOnFuryStart);
            bool pulse = wantsPulse && CanPulse();
            if (pulse)
            {
                _hasPulsed = true;
                _lastPulseTime = Clock.Time;
            }

            bool changed = !_visible || pulse || level != previousLevel || fury != previousFury;
            if (!changed)
            {
                return;
            }

            float level01 = inRange ? Level01Of(level) : _settings.MinLevel01;
            _visible = true;
            Cues.Publish(new StreakAuraCue(level, level01, pulse ? 1f : 0f, fury));

            if (rose && inRange)
            {
                Cues.Publish(new SoundCue(SoundId.StreakUp, Vector3.zero, _settings.StreakUpVolume, PitchOf(level)));
            }
        }

        private void OnStreakEnded(in StreakEnded fact)
        {
            bool hadAura = _visible;
            bool hadStreak = fact.Level >= _settings.MinLevel;
            _level = 0;
            if (hadAura || hadStreak)
            {
                TurnOff();
                if (hadStreak)
                {
                    Cues.Publish(new SoundCue(SoundId.StreakLost, Vector3.zero, _settings.StreakLostVolume, 1f));
                }
            }
        }

        private void TurnOff()
        {
            if (!_visible)
            {
                return;
            }

            _visible = false;
            Cues.Publish(new StreakAuraCue(0, 0f, 0f, false));
        }

        private bool CanPulse()
        {
            return !_hasPulsed || Clock.Time - _lastPulseTime >= _settings.MinSecondsBetweenPulses - 1e-5f;
        }

        private static Lg04_RachaBajasControllerSettings Resolve(Lg04_RachaBajasControllerSettings settings, ILog log)
        {
            Lg04_RachaBajasControllerSettings defaults = Lg04_RachaBajasControllerSettings.CreateDefault();
            Lg04_RachaBajasControllerSettings result = settings;
            bool fixedAny = false;
            if (result.MinLevel < 1) { result.MinLevel = defaults.MinLevel; fixedAny = true; }
            if (result.MaxLevel <= result.MinLevel) { result.MaxLevel = Mathf.Max(result.MinLevel + 1, defaults.MaxLevel); fixedAny = true; }
            if (!InRange(result.MinLevel01, 0.05f, 1f)) { result.MinLevel01 = defaults.MinLevel01; fixedAny = true; }
            if (!InRange(result.LevelCurve, 0.25f, 4f)) { result.LevelCurve = defaults.LevelCurve; fixedAny = true; }
            if (!InRange(result.MinSecondsBetweenPulses, 0.1f, 2f)) { result.MinSecondsBetweenPulses = defaults.MinSecondsBetweenPulses; fixedAny = true; }
            if (!InRange(result.StreakUpVolume, 0f, 1f)) { result.StreakUpVolume = defaults.StreakUpVolume; fixedAny = true; }
            if (!InRange(result.StreakLostVolume, 0f, 1f)) { result.StreakLostVolume = defaults.StreakLostVolume; fixedAny = true; }
            if (!InRange(result.PitchStepPerLevel, 0f, 0.25f)) { result.PitchStepPerLevel = defaults.PitchStepPerLevel; fixedAny = true; }
            if (!InRange(result.MaxPitch, 1f, 3f)) { result.MaxPitch = defaults.MaxPitch; fixedAny = true; }
            if (fixedAny)
            {
                log.Warn("Lg04_RachaBajasController: ajustes inválidos reemplazados por los valores por defecto. Inicializar con CreateDefault().");
            }

            return result;
        }

        private static bool InRange(float value, float min, float max)
        {
            return value >= min && value <= max;   // NaN da false
        }
    }
}
