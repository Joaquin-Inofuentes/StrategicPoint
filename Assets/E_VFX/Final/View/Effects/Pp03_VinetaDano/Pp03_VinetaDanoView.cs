// VFXFinal · A5 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// PP-03 · Viñeta roja de daño. Vista de post proceso POR CÁMARA: no toca materiales; carga cuatro globals en el
    /// <see cref="CameraShaderGlobals"/> de cada cámara del ámbito (<c>Context.Cameras</c>) y el Fullscreen Shader Graph
    /// <c>PP-03_VinetaDano</c> los lee:
    /// <list type="bullet">
    /// <item><c>_VFX_VinetaGolpe</c>: el golpe del último <see cref="DamageVignetteCue"/>; decae en <c>HitDecaySeconds</c>.</item>
    /// <item><c>_VFX_VinetaVidaBaja</c> y <c>_VFX_VinetaQuemando</c>: siguen su objetivo con <c>SmoothSeconds</c>.</item>
    /// <item><c>_VFX_VinetaDireccion</c>: la dirección de mundo del golpe pasada a la pantalla de CADA cámara (xy).</item>
    /// </list>
    /// Neutro: con todo apagado deja de cargar los globals (la cámara los ve en 0 y la imagen queda idéntica). Si una
    /// cámara sale de la lista, se le quitan los valores. <see cref="OnReset"/> vuelve todo a 0.
    /// </summary>
    public sealed class Pp03_VinetaDanoView : CueViewBehaviour
    {
        [SerializeField] private Pp03_VinetaDanoViewConfig config;

        private readonly List<CameraShaderGlobals> _loaded = new List<CameraShaderGlobals>();
        private int _hitId;
        private int _lowHealthId;
        private int _burningId;
        private int _directionId;
        private bool _idsReady;

        private bool _hasHit;
        private float _hitPeak;
        private float _hitStart;
        private float _lowHealthTarget;
        private float _lowHealth;
        private float _burningTarget;
        private float _burning;
        private Vector3 _worldDirection;
        private float _lastTime;

        /// <summary>Config asignada (la asigna el builder con <see cref="Configure"/>).</summary>
        public Pp03_VinetaDanoViewConfig Config => config;

        /// <summary>Golpe vigente (0..1) según el reloj del ámbito.</summary>
        public float Hit => IsBound ? CurrentHit(Context.Clock.Time) : 0f;

        /// <summary>Vida baja suavizada (0..1).</summary>
        public float LowHealth => _lowHealth;

        /// <summary>Quemadura suavizada (0..1).</summary>
        public float Burning => _burning;

        /// <summary>Dirección de mundo del último golpe con dirección (de dónde vino).</summary>
        public Vector3 WorldDirection => _worldDirection;

        /// <summary>Para los builders y los tests: asigna la config (antes de enlazar).</summary>
        public void Configure(Pp03_VinetaDanoViewConfig viewConfig)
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

            float follow = 1f - Mathf.Exp(-delta / Mathf.Max(0.01f, config.SmoothSeconds));
            _lowHealth = Follow(_lowHealth, _lowHealthTarget, follow);
            _burning = Follow(_burning, _burningTarget, follow);
            float hit = CurrentHit(now);

            ReleaseCamerasOutsideTheList();
            bool active = hit > config.Epsilon || _lowHealth > config.Epsilon || _burning > config.Epsilon;
            if (!active)
            {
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

                globals.SetFloat(_hitId, hit);
                globals.SetFloat(_lowHealthId, _lowHealth);
                globals.SetFloat(_burningId, _burning);
                globals.SetVector(_directionId, ScreenDirection(camera.transform));
                if (!_loaded.Contains(globals))
                {
                    _loaded.Add(globals);
                }
            }
        }

        /// <summary>La dirección de mundo del golpe vista desde <paramref name="cameraTransform"/> (xy de pantalla, largo 0..1).</summary>
        public Vector4 ScreenDirection(Transform cameraTransform)
        {
            if (cameraTransform == null || config == null)
            {
                return Vector4.zero;
            }

            float x = Vector3.Dot(_worldDirection, cameraTransform.right);
            float y = Vector3.Dot(_worldDirection, cameraTransform.up);
            var screen = new Vector2(x, y);
            if (screen.magnitude < config.MinScreenDirection)
            {
                return Vector4.zero;
            }

            if (screen.sqrMagnitude > 1f)
            {
                screen.Normalize();
            }

            return new Vector4(screen.x, screen.y, 0f, 0f);
        }

        protected override void OnBind()
        {
            if (config == null)
            {
                Context.Log.Error(name + ": Pp03_VinetaDanoView sin config; la viñeta queda apagada.");
            }

            EnsureIds();
            Listen<DamageVignetteCue>(OnVignette);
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

        private void OnVignette(in DamageVignetteCue cue)
        {
            if (config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float hit = Mathf.Clamp01(cue.Hit01);
            if (hit > config.Epsilon)
            {
                _hitPeak = Mathf.Max(CurrentHit(now), hit);
                _hitStart = now;
                _hasHit = true;
                if (cue.WorldDirection.sqrMagnitude > 1e-8f)
                {
                    _worldDirection = cue.WorldDirection.normalized;
                }
            }

            _lowHealthTarget = Mathf.Clamp01(cue.LowHealth01);
            _burningTarget = Mathf.Clamp01(cue.Burning01);
        }

        private float CurrentHit(float now)
        {
            if (!_hasHit || config == null)
            {
                return 0f;
            }

            float t = Mathf.Clamp01((now - _hitStart) / Mathf.Max(0.01f, config.HitDecaySeconds));
            return _hitPeak * Mathf.Pow(1f - t, Mathf.Max(0.1f, config.HitDecayExponent));
        }

        private float Follow(float current, float target, float k)
        {
            float next = current + (target - current) * k;
            return Mathf.Abs(target - next) <= config.Epsilon ? target : next;
        }

        private void ResetState()
        {
            _hasHit = false;
            _hitPeak = 0f;
            _hitStart = 0f;
            _lowHealthTarget = 0f;
            _lowHealth = 0f;
            _burningTarget = 0f;
            _burning = 0f;
            _worldDirection = Vector3.zero;
        }

        private void EnsureIds()
        {
            if (_idsReady || config == null)
            {
                return;
            }

            _hitId = Shader.PropertyToID(config.HitGlobal);
            _lowHealthId = Shader.PropertyToID(config.LowHealthGlobal);
            _burningId = Shader.PropertyToID(config.BurningGlobal);
            _directionId = Shader.PropertyToID(config.DirectionGlobal);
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

            globals.Remove(_hitId);
            globals.Remove(_lowHealthId);
            globals.Remove(_burningId);
            globals.Remove(_directionId);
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
