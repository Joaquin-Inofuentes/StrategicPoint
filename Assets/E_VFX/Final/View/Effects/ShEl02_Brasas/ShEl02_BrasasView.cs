// VFXFinal · A1 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-EL-02 · Brasas y escombros calientes. Vista dirigida: cada objetivo es un objeto con <see cref="EntityLink"/>
    /// y renderers con un material de <c>SH-EL-02_Brasas</c> (una pila de escombros puede ser un solo objetivo con
    /// todos sus trozos como hijos). Con <see cref="HeatGlowCue"/> toma el calor inicial (el mayor entre el que tenía y
    /// el del cue) y lo baja con una curva de potencia durante <c>CoolSeconds</c>, escribiendo <c>_Calor</c> sólo
    /// cuando cambió al menos <c>MinStepToWrite</c>. Al enfriarse del todo quita su bloque de propiedades (el material
    /// ya tiene Calor 0) y deja de escribir. <see cref="ResetCue"/> hace lo mismo al instante.
    /// </summary>
    public sealed class ShEl02_BrasasView : CueViewBehaviour, ITargetedView
    {
        private static readonly int HeatId = Shader.PropertyToID("_Calor");

        [SerializeField] private ShEl02_BrasasViewConfig config;
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<TargetState> _states = new List<TargetState>();
        private int _writeCount;

        public ShEl02_BrasasViewConfig Config => config;

        public int TargetCount => targets.Count;

        /// <summary>Objetivos que todavía se están enfriando (0 = la vista no escribe nada).</summary>
        public int CoolingCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _states.Count; i++)
                {
                    if (_states[i].Cooling)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Escrituras de <c>_Calor</c> desde el último Bind (diagnóstico y tests).</summary>
        public int WriteCount => _writeCount;

        /// <summary>Para builders: asigna la config.</summary>
        public void Configure(ShEl02_BrasasViewConfig viewConfig)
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

        protected override void OnBind()
        {
            _states.Clear();
            _writeCount = 0;
            if (config == null)
            {
                Context.Log.Warn(name + ": ShEl02_BrasasView sin config; no va a mostrar las brasas.");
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

            Listen<HeatGlowCue>(OnHeatGlow);
        }

        protected override void OnReset()
        {
            for (int i = 0; i < _states.Count; i++)
            {
                _states[i].Stop();
            }
        }

        protected override void OnUnbind()
        {
            OnReset();
            _states.Clear();
        }

        private void OnHeatGlow(in HeatGlowCue cue)
        {
            if (config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float power = config.EffectiveCoolCurvePower;
            for (int i = 0; i < _states.Count; i++)
            {
                TargetState state = _states[i];
                if (!state.Link.Matches(cue.Target))
                {
                    continue;
                }

                float current = state.Cooling ? ShEl02_BrasasCooling.HeatAt(state.StartHeat, now - state.StartTime, state.CoolSeconds, power) : 0f;
                state.StartHeat = Mathf.Max(current, Mathf.Clamp01(cue.Heat01));
                state.StartTime = now;
                state.CoolSeconds = Mathf.Max(0.01f, cue.CoolSeconds);
                state.Cooling = state.StartHeat > 0f;
                if (state.Cooling)
                {
                    Write(state, state.StartHeat);
                }
            }
        }

        private void Update()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float power = config.EffectiveCoolCurvePower;
            float minStep = config.EffectiveMinStepToWrite;
            for (int i = 0; i < _states.Count; i++)
            {
                TargetState state = _states[i];
                if (!state.Cooling)
                {
                    continue;
                }

                float elapsed = now - state.StartTime;
                if (elapsed >= state.CoolSeconds)
                {
                    state.Stop();   // frío: el material ya vale Calor 0, no hace falta bloque
                    continue;
                }

                float heat = ShEl02_BrasasCooling.HeatAt(state.StartHeat, elapsed, state.CoolSeconds, power);
                if (ShEl02_BrasasCooling.ShouldWrite(state.LastWritten, heat, minStep))
                {
                    Write(state, heat);
                }
            }
        }

        private void Write(TargetState state, float heat)
        {
            for (int r = 0; r < state.Drivers.Length; r++)
            {
                state.Drivers[r].SetFloat(HeatId, heat);
                state.Drivers[r].Apply();
            }

            state.LastWritten = heat;
            _writeCount++;
        }

        private sealed class TargetState
        {
            public readonly EntityLink Link;
            public readonly MaterialDriver[] Drivers;
            public float StartHeat;
            public float StartTime;
            public float CoolSeconds = 1f;
            public float LastWritten = -1f;
            public bool Cooling;

            public TargetState(EntityLink link, Renderer[] renderers)
            {
                Link = link;
                Drivers = new MaterialDriver[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    Drivers[i] = new MaterialDriver(renderers[i]);
                }
            }

            public void Stop()
            {
                Cooling = false;
                StartHeat = 0f;
                LastWritten = -1f;
                for (int i = 0; i < Drivers.Length; i++)
                {
                    Drivers[i].Clear();
                }
            }
        }
    }

    /// <summary>SH-EL-02 · curva de enfriado de las brasas (C# puro, la usa la vista y se prueba sin Unity).</summary>
    public static class ShEl02_BrasasCooling
    {
        /// <summary>
        /// Calor a los <paramref name="elapsed"/> segundos: <c>inicial x (1 - t / duración) ^ potencia</c>, recortado a
        /// 0..1. Con potencia mayor a 1 cae rápido al principio y deja una cola tibia; en <paramref name="coolSeconds"/>
        /// llega a 0.
        /// </summary>
        public static float HeatAt(float startHeat, float elapsed, float coolSeconds, float power)
        {
            if (!(coolSeconds > 0f) || elapsed >= coolSeconds)
            {
                return 0f;
            }

            float remaining = 1f - Mathf.Clamp01(elapsed / coolSeconds);
            return Mathf.Clamp01(startHeat) * Mathf.Pow(remaining, Mathf.Max(0.1f, power));
        }

        /// <summary>True si conviene escribir <paramref name="next"/>: nunca se escribió, cambió al menos el paso o llegó a 0.</summary>
        public static bool ShouldWrite(float lastWritten, float next, float minStep)
        {
            if (lastWritten < 0f)
            {
                return true;
            }

            if (next <= 0f)
            {
                return lastWritten > 0f;
            }

            return Mathf.Abs(next - lastWritten) >= Mathf.Max(0f, minStep);
        }
    }
}
