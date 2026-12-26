// VFXFinal · A1 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-OP-02 · Terreno de bosque. Vista dirigida sin entidad (el clima es del ámbito): cada objetivo es un objeto con
    /// renderers de terreno (material de <c>SH-OP-02_TerrenoBosque</c>). Con <see cref="SurfaceWetnessCue"/> lleva
    /// <c>_Humedad</c>, <c>_IntensidadLluvia</c> y <c>_CoberturaCeniza</c> desde lo que se ve hasta el valor del cue en
    /// <c>BlendSeconds</c>; escribe con <see cref="MaterialDriver"/> sólo mientras algo cambia. <see cref="ResetCue"/>
    /// quita todo lo suyo (terreno seco).
    /// </summary>
    public sealed class ShOp02_TerrenoBosqueView : CueViewBehaviour, ITargetedView
    {
        private static readonly int WetnessId = Shader.PropertyToID("_Humedad");
        private static readonly int RainId = Shader.PropertyToID("_IntensidadLluvia");
        private static readonly int AshId = Shader.PropertyToID("_CoberturaCeniza");

        [SerializeField] private ShOp02_TerrenoBosqueViewConfig config;
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<MaterialDriver> _drivers = new List<MaterialDriver>();
        private Ramp _wetness = Ramp.At(0f);
        private Ramp _rain = Ramp.At(0f);
        private Ramp _ash = Ramp.At(0f);
        private bool _active;

        public ShOp02_TerrenoBosqueViewConfig Config => config;

        public int TargetCount => targets.Count;

        /// <summary>Renderers que maneja (desde el último Bind).</summary>
        public int RendererCount => _drivers.Count;

        /// <summary>Para builders: asigna la config.</summary>
        public void Configure(ShOp02_TerrenoBosqueViewConfig viewConfig)
        {
            config = viewConfig;
        }

        public void AddTarget(GameObject target)
        {
            if (target != null && !targets.Contains(target))
            {
                targets.Add(target);
                if (IsBound && config != null)
                {
                    // Agregado en ejecución: maneja sus renderers ya y les escribe el clima vigente.
                    foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>(true))
                    {
                        _drivers.Add(new MaterialDriver(renderer));
                    }

                    _active = true;
                }
            }
        }

        public void ClearTargets()
        {
            targets.Clear();
        }

        protected override void OnBind()
        {
            _drivers.Clear();
            ResetRamps();
            if (config == null)
            {
                Context.Log.Warn(name + ": ShOp02_TerrenoBosqueView sin config; no va a mostrar humedad ni ceniza.");
            }
            else
            {
                for (int i = 0; i < targets.Count; i++)
                {
                    GameObject target = targets[i];
                    if (target == null)
                    {
                        continue;
                    }

                    Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
                    if (renderers.Length == 0)
                    {
                        Context.Log.Warn(name + ": el objetivo '" + target.name + "' no tiene renderers.");
                        continue;
                    }

                    for (int r = 0; r < renderers.Length; r++)
                    {
                        _drivers.Add(new MaterialDriver(renderers[r]));
                    }
                }
            }

            Listen<SurfaceWetnessCue>(OnSurfaceWetness);
        }

        protected override void OnReset()
        {
            ResetRamps();
            for (int i = 0; i < _drivers.Count; i++)
            {
                _drivers[i].Clear();
            }
        }

        protected override void OnUnbind()
        {
            OnReset();
            _drivers.Clear();
        }

        private void ResetRamps()
        {
            _wetness = Ramp.At(0f);
            _rain = Ramp.At(0f);
            _ash = Ramp.At(0f);
            _active = false;
        }

        private void OnSurfaceWetness(in SurfaceWetnessCue cue)
        {
            if (config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float seconds = config.EffectiveBlendSeconds;
            bool moved = _wetness.StartTo(Mathf.Clamp01(cue.Wetness01), now, seconds);
            moved |= _rain.StartTo(Mathf.Clamp01(cue.RainIntensity01), now, seconds);
            moved |= _ash.StartTo(Mathf.Clamp01(cue.AshCover01), now, seconds);
            _active |= moved;
        }

        private void Update()
        {
            if (!IsBound || config == null || !_active)
            {
                return;
            }

            float now = Context.Clock.Time;
            float seconds = config.EffectiveBlendSeconds;
            float wetness = _wetness.ValueAt(now, seconds);
            float rain = _rain.ValueAt(now, seconds);
            float ash = _ash.ValueAt(now, seconds);
            for (int i = 0; i < _drivers.Count; i++)
            {
                _drivers[i].SetFloat(WetnessId, wetness);
                _drivers[i].SetFloat(RainId, rain);
                _drivers[i].SetFloat(AshId, ash);
                _drivers[i].Apply();
            }

            _active = _wetness.IsMoving(now, seconds) || _rain.IsMoving(now, seconds) || _ash.IsMoving(now, seconds);
        }

        /// <summary>Rampa lineal desde el valor visible hasta el objetivo.</summary>
        private struct Ramp
        {
            private float _from;
            private float _to;
            private float _start;

            public static Ramp At(float value)
            {
                return new Ramp { _from = value, _to = value, _start = float.NegativeInfinity };
            }

            public float ValueAt(float now, float seconds)
            {
                if (seconds <= 0f || float.IsNegativeInfinity(_start))
                {
                    return _to;
                }

                return Mathf.Lerp(_from, _to, Mathf.Clamp01((now - _start) / seconds));
            }

            public bool IsMoving(float now, float seconds)
            {
                return !Mathf.Approximately(_from, _to) && now - _start < seconds;
            }

            /// <summary>Arranca hacia <paramref name="target"/>; false si ya iba hacia ese valor.</summary>
            public bool StartTo(float target, float now, float seconds)
            {
                if (Mathf.Approximately(target, _to))
                {
                    return false;
                }

                _from = ValueAt(now, seconds);
                _to = target;
                _start = now;
                return true;
            }
        }
    }
}
