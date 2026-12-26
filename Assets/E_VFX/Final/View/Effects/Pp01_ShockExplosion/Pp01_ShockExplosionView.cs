// VFXFinal · A5 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// PP-01 · Shock de explosión. Vista de post proceso POR CÁMARA: guarda UN shock en curso (el nuevo reemplaza al
    /// actual sólo si su fuerza supera la fuerza restante del actual) y, por cuadro y por cámara del ámbito, carga en su
    /// <see cref="CameraShaderGlobals"/>:
    /// <list type="bullet">
    /// <item><c>_VFX_ShockCenter</c> con <c>SetWorldPoint</c> (cada cámara lo proyecta a su pantalla);</item>
    /// <item><c>_VFX_ShockProgress</c> (0..1 en la duración del cue) y <c>_VFX_ShockStrength</c>.</item>
    /// </list>
    /// Al terminar el shock deja de cargar los globals (fuerza 0 = imagen idéntica). Si una cámara sale de la lista se
    /// le quitan; <see cref="OnReset"/> vuelve todo a 0.
    /// </summary>
    public sealed class Pp01_ShockExplosionView : CueViewBehaviour
    {
        [SerializeField] private Pp01_ShockExplosionViewConfig config;

        private readonly List<CameraShaderGlobals> _loaded = new List<CameraShaderGlobals>();
        private int _centerId;
        private int _progressId;
        private int _strengthId;
        private bool _idsReady;

        private bool _active;
        private Vector3 _position;
        private float _strength;
        private float _duration;
        private float _start;

        public Pp01_ShockExplosionViewConfig Config => config;

        /// <summary>true mientras hay un shock en curso.</summary>
        public bool IsActive => _active;

        /// <summary>Fuerza del shock en curso (0 si no hay).</summary>
        public float Strength => _active ? _strength : 0f;

        /// <summary>Origen de mundo del shock en curso.</summary>
        public Vector3 Origin => _position;

        /// <summary>Progreso del shock en curso según el reloj del ámbito (0 si no hay).</summary>
        public float Progress => _active && IsBound ? ProgressAt(Context.Clock.Time) : 0f;

        public void Configure(Pp01_ShockExplosionViewConfig viewConfig)
        {
            config = viewConfig;
            _idsReady = false;
        }

        /// <summary>Carga los globals del cuadro en las cámaras del ámbito (lo llama Update; los tests, directo).</summary>
        public void ApplyNow()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            EnsureIds();
            ReleaseCamerasOutsideTheList();
            float progress = _active ? ProgressAt(Context.Clock.Time) : 1f;
            if (!_active || progress >= 1f)
            {
                _active = false;
                ReleaseAll();
                return;
            }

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

                globals.SetWorldPoint(_centerId, _position);
                globals.SetFloat(_progressId, progress);
                globals.SetFloat(_strengthId, _strength);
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
                Context.Log.Error(name + ": Pp01_ShockExplosionView sin config; el shock queda apagado.");
            }

            EnsureIds();
            Listen<ScreenShockCue>(OnShock);
            ResetState();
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

        private void OnShock(in ScreenShockCue cue)
        {
            if (config == null)
            {
                return;
            }

            float strength = Mathf.Clamp01(cue.Strength01);
            if (strength <= 0f)
            {
                return;
            }

            float now = Context.Clock.Time;
            if (_active && strength < RemainingStrength(now))
            {
                return;   // el shock en curso todavía es más fuerte
            }

            _active = true;
            _position = cue.WorldPosition;
            _strength = strength;
            _duration = Mathf.Max(config.MinDurationSeconds, cue.DurationSeconds);
            _start = now;
        }

        private float ProgressAt(float now)
        {
            return Mathf.Clamp01((now - _start) / Mathf.Max(0.01f, _duration));
        }

        private float RemainingStrength(float now)
        {
            if (!_active)
            {
                return 0f;
            }

            float progress = ProgressAt(now);
            return progress >= 1f ? 0f : _strength * Mathf.Pow(1f - progress, Mathf.Max(0.1f, config.RemainingExponent));
        }

        private void ResetState()
        {
            _active = false;
            _position = Vector3.zero;
            _strength = 0f;
            _duration = 0f;
            _start = 0f;
        }

        private void EnsureIds()
        {
            if (_idsReady || config == null)
            {
                return;
            }

            _centerId = Shader.PropertyToID(config.CenterGlobal);
            _progressId = Shader.PropertyToID(config.ProgressGlobal);
            _strengthId = Shader.PropertyToID(config.StrengthGlobal);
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
        }

        private void Release(CameraShaderGlobals globals)
        {
            if (globals == null || !_idsReady)
            {
                return;
            }

            globals.Remove(_centerId);
            globals.Remove(_progressId);
            globals.Remove(_strengthId);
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
