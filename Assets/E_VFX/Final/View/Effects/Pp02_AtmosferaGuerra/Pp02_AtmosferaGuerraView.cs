// VFXFinal · A5 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// PP-02 · Humo, polvo y niebla de guerra. Vista de post proceso POR CÁMARA: mezcla tema y densidad del último
    /// <see cref="AtmosphereCue"/> en su <c>BlendSeconds</c>, hace decaer el polvo de forma exponencial
    /// (<c>DustDecaySeconds</c>), suaviza el viento de <see cref="WindCue"/> y carga cuatro globals en el
    /// <see cref="CameraShaderGlobals"/> de cada cámara del ámbito: <c>_VFX_AtmosTema</c>, <c>_VFX_AtmosDensidad</c>,
    /// <c>_VFX_AtmosPolvo</c> y <c>_VFX_AtmosViento</c>. Con densidad y polvo en 0 deja de cargarlos (imagen idéntica);
    /// a una cámara que sale de la lista le quita los valores; <see cref="OnReset"/> vuelve todo a 0.
    /// </summary>
    public sealed class Pp02_AtmosferaGuerraView : CueViewBehaviour
    {
        [SerializeField] private Pp02_AtmosferaGuerraViewConfig config;

        private readonly List<CameraShaderGlobals> _loaded = new List<CameraShaderGlobals>();
        private int _themeId;
        private int _densityId;
        private int _dustId;
        private int _windId;
        private bool _idsReady;

        private bool _hasCue;
        private float _themeFrom;
        private float _themeTarget;
        private float _densityFrom;
        private float _densityTarget;
        private float _blendStart;
        private float _blendSeconds;
        private float _theme;
        private float _density;
        private float _dust;
        private Vector2 _windTarget;
        private Vector2 _wind;
        private float _lastTime;

        public Pp02_AtmosferaGuerraViewConfig Config => config;

        /// <summary>Tema mezclado (0 bosque, 1 ciudad).</summary>
        public float Theme => _theme;

        /// <summary>Densidad mezclada (0..1).</summary>
        public float Density => _density;

        /// <summary>Polvo vigente (0..1).</summary>
        public float Dust => _dust;

        /// <summary>Viento suavizado (xy = XZ de mundo x fuerza).</summary>
        public Vector2 Wind => _wind;

        public void Configure(Pp02_AtmosferaGuerraViewConfig viewConfig)
        {
            config = viewConfig;
            _idsReady = false;
        }

        /// <summary>Avanza mezclas y decaimientos hasta el reloj y carga los globals (lo llama Update; los tests, directo).</summary>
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

            float t = _blendSeconds > 0f ? Mathf.Clamp01((now - _blendStart) / _blendSeconds) : 1f;
            _theme = Mathf.Lerp(_themeFrom, _themeTarget, t);
            _density = Mathf.Lerp(_densityFrom, _densityTarget, t);
            _dust *= Mathf.Exp(-delta / Mathf.Max(0.01f, config.DustDecaySeconds));
            if (_dust < config.Epsilon)
            {
                _dust = 0f;
            }

            float follow = 1f - Mathf.Exp(-delta / Mathf.Max(0.01f, config.WindSmoothSeconds));
            _wind += (_windTarget - _wind) * follow;

            ReleaseCamerasOutsideTheList();
            if (_density <= config.Epsilon && _dust <= config.Epsilon)
            {
                ReleaseAll();
                return;
            }

            IViewCameras cameras = Context.Cameras;
            if (cameras == null)
            {
                return;
            }

            var wind = new Vector4(_wind.x, _wind.y, 0f, 0f);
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

                globals.SetFloat(_themeId, _theme);
                globals.SetFloat(_densityId, _density);
                globals.SetFloat(_dustId, _dust);
                globals.SetVector(_windId, wind);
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
                Context.Log.Error(name + ": Pp02_AtmosferaGuerraView sin config; la atmósfera queda apagada.");
            }

            EnsureIds();
            Listen<AtmosphereCue>(OnAtmosphere);
            Listen<WindCue>(OnWind);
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

        private void OnAtmosphere(in AtmosphereCue cue)
        {
            if (config == null)
            {
                return;
            }

            float theme = cue.Theme == DaVinci.VFXFinal.Core.LevelTheme.City ? 1f : 0f;
            float density = Mathf.Clamp01(cue.Density01);
            float now = Context.Clock.Time;
            if (!_hasCue && config.SnapFirstCue)
            {
                _themeFrom = _themeTarget = _theme = theme;
                _densityFrom = _densityTarget = _density = density;
                _blendSeconds = 0f;
            }
            else
            {
                _themeFrom = _theme;
                _densityFrom = _density;
                _themeTarget = theme;
                _densityTarget = density;
                _blendSeconds = cue.BlendSeconds > config.MinBlendSeconds ? cue.BlendSeconds : 0f;
            }

            _blendStart = now;
            _hasCue = true;
            _dust = Mathf.Max(_dust, Mathf.Clamp01(cue.Dust01));
        }

        private void OnWind(in WindCue cue)
        {
            float strength = Mathf.Clamp01(cue.Strength01);
            _windTarget = new Vector2(cue.Direction.x * strength, cue.Direction.z * strength);
        }

        private void ResetState()
        {
            _hasCue = false;
            _themeFrom = _themeTarget = _theme = 0f;
            _densityFrom = _densityTarget = _density = 0f;
            _blendStart = 0f;
            _blendSeconds = 0f;
            _dust = 0f;
            _windTarget = Vector2.zero;
            _wind = Vector2.zero;
        }

        private void EnsureIds()
        {
            if (_idsReady || config == null)
            {
                return;
            }

            _themeId = Shader.PropertyToID(config.ThemeGlobal);
            _densityId = Shader.PropertyToID(config.DensityGlobal);
            _dustId = Shader.PropertyToID(config.DustGlobal);
            _windId = Shader.PropertyToID(config.WindGlobal);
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

            globals.Remove(_themeId);
            globals.Remove(_densityId);
            globals.Remove(_dustId);
            globals.Remove(_windId);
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
