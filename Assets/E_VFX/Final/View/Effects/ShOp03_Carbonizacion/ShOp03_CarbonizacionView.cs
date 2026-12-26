// VFXFinal · A1 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-OP-03 · Quemado y carbonización. Vista dirigida: cada objetivo es un objeto con <see cref="EntityLink"/> y
    /// renderers con un material de <c>SH-OP-03_Carbonizacion</c>. Con el primer <see cref="BurnVisualCue"/> de su
    /// entidad pasa el origen del fuego (mundo) a espacio objeto de cada renderer (<c>_OrigenQuemado</c>); después lleva
    /// <c>_Quemado</c> y <c>_Calor</c> al valor del cue en <c>SmoothSeconds</c>. Escribe con <see cref="MaterialDriver"/>
    /// sólo mientras algo cambia; <see cref="ResetCue"/> quita todo lo suyo (el objeto vuelve a estar sano).
    /// </summary>
    public sealed class ShOp03_CarbonizacionView : CueViewBehaviour, ITargetedView
    {
        private static readonly int BurnId = Shader.PropertyToID("_Quemado");
        private static readonly int HeatId = Shader.PropertyToID("_Calor");
        private static readonly int OriginId = Shader.PropertyToID("_OrigenQuemado");

        [SerializeField] private ShOp03_CarbonizacionViewConfig config;
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<TargetState> _states = new List<TargetState>();

        public ShOp03_CarbonizacionViewConfig Config => config;

        public int TargetCount => targets.Count;

        /// <summary>Para builders: asigna la config.</summary>
        public void Configure(ShOp03_CarbonizacionViewConfig viewConfig)
        {
            config = viewConfig;
        }

        public void AddTarget(GameObject target)
        {
            if (target != null && !targets.Contains(target))
            {
                targets.Add(target);
            }
        }

        public void ClearTargets()
        {
            targets.Clear();
        }

        /// <summary>Origen del fuego en espacio objeto de <paramref name="space"/> (lo que se escribe en <c>_OrigenQuemado</c>).</summary>
        public static Vector3 ToObjectSpace(Transform space, Vector3 worldOrigin)
        {
            return space != null ? space.InverseTransformPoint(worldOrigin) : worldOrigin;
        }

        protected override void OnBind()
        {
            _states.Clear();
            if (config == null)
            {
                Context.Log.Warn(name + ": ShOp03_CarbonizacionView sin config; no va a mostrar el quemado.");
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

                    EntityLink link = target.GetComponent<EntityLink>();
                    Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
                    if (link == null || renderers.Length == 0)
                    {
                        Context.Log.Warn(name + ": el objetivo '" + target.name + "' necesita EntityLink y al menos un renderer.");
                        continue;
                    }

                    _states.Add(new TargetState(link, renderers));
                }
            }

            Listen<BurnVisualCue>(OnBurnVisual);
        }

        protected override void OnReset()
        {
            for (int i = 0; i < _states.Count; i++)
            {
                _states[i].Reset();
            }
        }

        protected override void OnUnbind()
        {
            OnReset();
            _states.Clear();
        }

        private void OnBurnVisual(in BurnVisualCue cue)
        {
            if (config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float smooth = config.EffectiveSmoothSeconds;
            for (int i = 0; i < _states.Count; i++)
            {
                TargetState state = _states[i];
                if (!state.Link.Matches(cue.Target))
                {
                    continue;
                }

                if (!state.HasOrigin || state.WorldOrigin != cue.WorldOrigin)
                {
                    state.WorldOrigin = cue.WorldOrigin;
                    state.HasOrigin = true;
                    for (int r = 0; r < state.Drivers.Length; r++)
                    {
                        Renderer renderer = state.Drivers[r].Renderer;
                        // Con lotes estáticos la malla ya está en el mundo: su espacio objeto es el del mundo.
                        Vector3 local = renderer.isPartOfStaticBatch ? cue.WorldOrigin : ToObjectSpace(renderer.transform, cue.WorldOrigin);
                        state.Drivers[r].SetVector(OriginId, new Vector4(local.x, local.y, local.z, 0f));
                    }
                }

                state.Burn.StartTo(Mathf.Clamp01(cue.Burn01), now, smooth);
                state.Heat.StartTo(Mathf.Clamp01(cue.Heat01), now, smooth);
                state.Active = true;
            }
        }

        private void Update()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float smooth = config.EffectiveSmoothSeconds;
            for (int i = 0; i < _states.Count; i++)
            {
                TargetState state = _states[i];
                if (!state.Active)
                {
                    continue;
                }

                float burn = state.Burn.ValueAt(now, smooth);
                float heat = state.Heat.ValueAt(now, smooth);
                for (int r = 0; r < state.Drivers.Length; r++)
                {
                    state.Drivers[r].SetFloat(BurnId, burn);
                    state.Drivers[r].SetFloat(HeatId, heat);
                    state.Drivers[r].Apply();
                }

                state.Active = state.Burn.IsMoving(now, smooth) || state.Heat.IsMoving(now, smooth);
            }
        }

        private sealed class TargetState
        {
            public readonly EntityLink Link;
            public readonly MaterialDriver[] Drivers;
            public Ramp Burn = Ramp.At(0f);
            public Ramp Heat = Ramp.At(0f);
            public Vector3 WorldOrigin;
            public bool HasOrigin;
            public bool Active;

            public TargetState(EntityLink link, Renderer[] renderers)
            {
                Link = link;
                Drivers = new MaterialDriver[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    Drivers[i] = new MaterialDriver(renderers[i]);
                }
            }

            public void Reset()
            {
                Burn = Ramp.At(0f);
                Heat = Ramp.At(0f);
                HasOrigin = false;
                Active = false;
                for (int i = 0; i < Drivers.Length; i++)
                {
                    Drivers[i].Clear();
                }
            }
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

            public void StartTo(float target, float now, float seconds)
            {
                if (Mathf.Approximately(target, _to))
                {
                    return;
                }

                _from = ValueAt(now, seconds);
                _to = target;
                _start = now;
            }
        }
    }
}
