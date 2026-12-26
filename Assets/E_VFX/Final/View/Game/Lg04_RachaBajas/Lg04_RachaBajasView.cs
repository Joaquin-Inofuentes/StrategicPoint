// VFXFinal · WP-22 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// LG-04 · Racha de bajas: post proceso POR CÁMARA, de clase Pantalla. No toca materiales: carga tres globals en el
    /// <see cref="CameraShaderGlobals"/> de cada cámara del ámbito y el Fullscreen Shader Graph <c>LG-04_AuraRacha</c>
    /// (feature "LG-04 Aura" del renderer de efectos) los lee:
    /// <list type="bullet">
    /// <item><c>_VFX_RachaIntensidad</c>: Level01 del último <see cref="StreakAuraCue"/>, seguido con <c>LevelSmoothSeconds</c>.</item>
    /// <item><c>_VFX_RachaPulso</c>: latido de la baja nueva; salta al valor del cue y cae en <c>PulseSeconds</c>.</item>
    /// <item><c>_VFX_RachaFuria</c>: furia del juego (entra y sale suave) por el vaivén. El vaivén lo calcula esta vista,
    /// no el shader: así la frecuencia está limitada (menos de 3 por segundo) y con intensidad efectiva 0,5 o menos
    /// ("reducir destellos") es más lento y menos profundo.</item>
    /// </list>
    /// Ajustes (clase Pantalla, anexo E SP 3.5): <see cref="EffectTuningCue"/> del número 33 apaga en el acto (deja de
    /// cargar los globals; el estado se conserva) y reajusta lo que ya está a la vista a la intensidad nueva (los cues
    /// ya llegan escalados por la compuerta; ver <see cref="Lg04_AuraMath.Rebase"/>). Neutro: con todo en 0 no carga
    /// nada y la imagen queda idéntica. <see cref="OnReset"/> vuelve todo a 0 (no toca los ajustes recibidos).
    /// </summary>
    public sealed class Lg04_RachaBajasView : CueViewBehaviour
    {
        /// <summary>Código del efecto (para su número en <see cref="EffectRoster"/>).</summary>
        public const string EffectCode = "LG-04";

        [SerializeField] private Lg04_RachaBajasViewConfig config;

        private readonly List<CameraShaderGlobals> _loaded = new List<CameraShaderGlobals>();
        private int _intensityId;
        private int _pulseId;
        private int _furyId;
        private bool _idsReady;
        private int _effectNumber = -1;

        private float _targetLevel01;
        private float _level01;
        private float _pulsePeak;
        private float _pulseStart;
        private float _lastKillTime;
        private bool _furyTarget;
        private float _fury;
        private float _furyPhase;
        private float _lastTime;

        private bool _tuningEnabled = true;
        private float _tuningIntensity = 1f;
        private float _intensityAtCue = 1f;

        private float _shownIntensity;
        private float _shownPulse;
        private float _shownFury;

        /// <summary>Config asignada (la asigna el builder con <see cref="Configure"/>).</summary>
        public Lg04_RachaBajasViewConfig Config => config;

        /// <summary>Último valor cargado en <c>_VFX_RachaIntensidad</c> (0 si no carga nada).</summary>
        public float ShownIntensity => _shownIntensity;

        /// <summary>Último valor cargado en <c>_VFX_RachaPulso</c>.</summary>
        public float ShownPulse => _shownPulse;

        /// <summary>Último valor cargado en <c>_VFX_RachaFuria</c>.</summary>
        public float ShownFury => _shownFury;

        /// <summary>false si el último <see cref="EffectTuningCue"/> apagó el efecto.</summary>
        public bool TuningEnabled => _tuningEnabled;

        /// <summary>Intensidad del último <see cref="EffectTuningCue"/> (1 si nunca llegó).</summary>
        public float TuningIntensity => _tuningIntensity;

        /// <summary>true si hay algo que mostrar (aunque el efecto esté apagado por ajustes).</summary>
        public bool HasContent => _targetLevel01 > 0f || _level01 > Eps || _furyTarget || _fury > Eps || CurrentPulse(LastTime) > Eps;

        private float Eps => config != null ? config.Epsilon : 0.001f;

        private float LastTime => _lastTime;

        /// <summary>Para los builders y los tests: asigna la config (antes de enlazar).</summary>
        public void Configure(Lg04_RachaBajasViewConfig viewConfig)
        {
            config = viewConfig;
            _idsReady = false;
        }

        /// <summary>
        /// Avanza los suavizados hasta el tiempo del reloj y carga los globals en las cámaras del ámbito. Lo llama
        /// <c>Update</c> en cada cuadro; los tests lo llaman directo después de avanzar el reloj.
        /// </summary>
        public void ApplyNow()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            EnsureIds();
            float now = Context.Clock.Time;
            float delta = Mathf.Max(0f, now - _lastTime);
            _lastTime = now;

            _level01 = Follow(_level01, _targetLevel01, Lg04_AuraMath.FollowFactor(delta, config.LevelSmoothSeconds));
            _fury = Follow(_fury, _furyTarget ? 1f : 0f, Lg04_AuraMath.FollowFactor(delta, config.FurySmoothSeconds));
            float hz = Lg04_AuraMath.FuryBeatsPerSecond(_tuningIntensity, config.FuryBeatsPerSecond, config.CalmFuryBeatsPerSecond);
            _furyPhase = Mathf.Repeat(_furyPhase + delta * hz * 2f * Mathf.PI, 2f * Mathf.PI);

            float intensity = Lg04_AuraMath.Rebase(_level01, _intensityAtCue, _tuningIntensity);
            float pulse = Lg04_AuraMath.Rebase(CurrentPulse(now), _intensityAtCue, _tuningIntensity);
            float wave = Lg04_AuraMath.FuryWave(_furyPhase, config.FuryFloor,
                Lg04_AuraMath.FuryDepth(_tuningIntensity, config.CalmFuryDepth));
            float fury = _fury * wave * Mathf.Clamp01(_tuningIntensity) * config.FuryScale;

            // Sin bajas nuevas el aura se va sola: es un premio, no un estado que tape la pantalla.
            if (config.FadeAfterSeconds > 0f)
            {
                float keep = 1f - Mathf.Clamp01((now - _lastKillTime - config.FadeAfterSeconds) / Mathf.Max(0.05f, config.FadeSeconds));
                intensity *= keep;
                pulse *= keep;
            }

            ReleaseCamerasOutsideTheList();
            bool active = _tuningEnabled && _tuningIntensity > 0f
                && (intensity > config.Epsilon || pulse > config.Epsilon || fury > config.Epsilon);
            if (!active)
            {
                ReleaseAll();
                return;
            }

            _shownIntensity = intensity;
            _shownPulse = pulse;
            _shownFury = fury;
            IViewCameras cameras = Context.Cameras;
            if (cameras == null)
            {
                return;
            }

            for (int i = 0; i < cameras.Count; i++)
            {
                Camera camera = cameras.Get(i);
                if (camera == null)
                {
                    continue;
                }

                CameraShaderGlobals globals = cameras.GlobalsOf(camera);
                if (globals == null)
                {
                    continue;
                }

                globals.SetFloat(_intensityId, intensity);
                globals.SetFloat(_pulseId, pulse);
                globals.SetFloat(_furyId, fury);
                if (!_loaded.Contains(globals))
                {
                    _loaded.Add(globals);
                }
            }
        }

        protected override void OnBind()
        {
            if (config == null)
            {
                Context.Log.Error(name + ": Lg04_RachaBajasView sin config; el aura queda apagada.");
            }

            _effectNumber = EffectRoster.TryFind(EffectCode, out EffectRosterEntry entry) ? entry.Number : -1;
            EnsureIds();
            Listen<StreakAuraCue>(OnAura);
            Listen<EffectTuningCue>(OnTuning);
            ResetState();
            _lastTime = Context.Clock.Time;
        }

        protected override void OnReset()
        {
            ResetState();
            ReleaseAll();
        }

        protected override void OnUnbind()
        {
            ReleaseAll();
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            ApplyNow();
        }

        private void OnAura(in StreakAuraCue cue)
        {
            if (config == null)
            {
                return;
            }

            _intensityAtCue = _tuningIntensity > 0f ? _tuningIntensity : 1f;
            if (cue.Level <= 0)
            {
                _targetLevel01 = 0f;
                _furyTarget = false;
                return;
            }

            float pulse = Mathf.Clamp01(cue.Pulse01);
            if (pulse > config.Epsilon || Mathf.Clamp01(cue.Level01) > _targetLevel01)
            {
                _lastKillTime = Context.Clock.Time;
            }

            _targetLevel01 = Mathf.Clamp01(cue.Level01);
            _furyTarget = cue.Fury;
            if (pulse > config.Epsilon)
            {
                float now = Context.Clock.Time;
                _pulsePeak = Mathf.Max(CurrentPulse(now), pulse);
                _pulseStart = now;
            }
        }

        private void OnTuning(in EffectTuningCue cue)
        {
            if (cue.EffectNumber != _effectNumber)
            {
                return;
            }

            _tuningEnabled = cue.Enabled;
            _tuningIntensity = float.IsNaN(cue.Intensity) ? 1f : Mathf.Max(0f, cue.Intensity);
            if (!_tuningEnabled || _tuningIntensity <= 0f)
            {
                ReleaseAll();
            }
        }

        private float CurrentPulse(float now)
        {
            if (config == null)
            {
                return 0f;
            }

            return Lg04_AuraMath.Pulse(_pulsePeak, now - _pulseStart, config.PulseSeconds, config.PulseDecayExponent);
        }

        private float Follow(float current, float target, float k)
        {
            float next = current + (target - current) * k;
            return Mathf.Abs(target - next) <= Eps ? target : next;
        }

        private void ResetState()
        {
            _targetLevel01 = 0f;
            _level01 = 0f;
            _pulsePeak = 0f;
            _pulseStart = 0f;
            _lastKillTime = 0f;
            _furyTarget = false;
            _fury = 0f;
            _furyPhase = 0f;
            _intensityAtCue = _tuningIntensity > 0f ? _tuningIntensity : 1f;
        }

        private void EnsureIds()
        {
            if (_idsReady || config == null)
            {
                return;
            }

            _intensityId = Shader.PropertyToID(config.IntensityGlobal);
            _pulseId = Shader.PropertyToID(config.PulseGlobal);
            _furyId = Shader.PropertyToID(config.FuryGlobal);
            _idsReady = true;
        }

        private void ReleaseCamerasOutsideTheList()
        {
            IViewCameras cameras = IsBound ? Context.Cameras : null;
            for (int i = _loaded.Count - 1; i >= 0; i--)
            {
                CameraShaderGlobals globals = _loaded[i];
                if (globals != null && IsListed(cameras, globals))
                {
                    continue;
                }

                Release(globals);
                _loaded.RemoveAt(i);
            }
        }

        private void ReleaseAll()
        {
            for (int i = 0; i < _loaded.Count; i++)
            {
                Release(_loaded[i]);
            }

            _loaded.Clear();
            _shownIntensity = 0f;
            _shownPulse = 0f;
            _shownFury = 0f;
        }

        private void Release(CameraShaderGlobals globals)
        {
            if (globals == null || !_idsReady)
            {
                return;
            }

            globals.Remove(_intensityId);
            globals.Remove(_pulseId);
            globals.Remove(_furyId);
        }

        private static bool IsListed(IViewCameras cameras, CameraShaderGlobals globals)
        {
            if (cameras == null)
            {
                return false;
            }

            Camera own = globals.Camera;
            for (int i = 0; i < cameras.Count; i++)
            {
                if (cameras.Get(i) == own)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
