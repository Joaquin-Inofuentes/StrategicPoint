// VFXFinal · A1 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-OP-01 · Degradación de destruibles. Vista dirigida: cada objetivo es un objeto de utilería con
    /// <see cref="EntityLink"/> y renderers con el material <c>SH-OP-01_Degradacion</c>. Con <see cref="SurfaceDamageCue"/>
    /// de su entidad lleva <c>_Integridad</c> y <c>_Quemado</c> al valor nuevo en <c>SmoothSeconds</c> y, si el cue trae
    /// una marca (radio mayor que 0), la guarda en un anillo de 4 lugares (<c>_Impacto0..3</c>: xyz en espacio objeto del
    /// renderer, w = radio) que se abre en el mismo tiempo. Escribe sólo con <see cref="MaterialDriver"/> y sólo mientras
    /// algo cambia; <see cref="ResetCue"/> quita todo lo suyo (el material vuelve a sus valores: muro intacto).
    /// </summary>
    public sealed class ShOp01_DegradacionView : CueViewBehaviour, ITargetedView
    {
        private static readonly int IntegrityId = Shader.PropertyToID("_Integridad");
        private static readonly int BurnId = Shader.PropertyToID("_Quemado");

        private static readonly int[] ImpactIds =
        {
            Shader.PropertyToID("_Impacto0"),
            Shader.PropertyToID("_Impacto1"),
            Shader.PropertyToID("_Impacto2"),
            Shader.PropertyToID("_Impacto3"),
        };

        [SerializeField] private ShOp01_DegradacionViewConfig config;
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<TargetState> _states = new List<TargetState>();

        /// <summary>Config asignada (para builders y tests).</summary>
        public ShOp01_DegradacionViewConfig Config => config;

        /// <summary>Objetivos serializados.</summary>
        public int TargetCount => targets.Count;

        /// <summary>Para builders: asigna la config.</summary>
        public void Configure(ShOp01_DegradacionViewConfig viewConfig)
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
            BuildStates();
            Listen<SurfaceDamageCue>(OnSurfaceDamage);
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
            for (int i = 0; i < _states.Count; i++)
            {
                _states[i].Reset();
            }

            _states.Clear();
        }

        private void BuildStates()
        {
            _states.Clear();
            if (config == null)
            {
                Context.Log.Warn(name + ": ShOp01_DegradacionView sin config; no va a mostrar daño.");
                return;
            }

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

                _states.Add(new TargetState(link, renderers, config.EffectiveMaxImpacts));
            }
        }

        private void OnSurfaceDamage(in SurfaceDamageCue cue)
        {
            float now = Context.Clock.Time;
            for (int i = 0; i < _states.Count; i++)
            {
                TargetState state = _states[i];
                if (!state.Link.Matches(cue.Target))
                {
                    continue;
                }

                float smooth = config.EffectiveSmoothSeconds;
                state.Integrity.StartTo(Mathf.Clamp01(cue.Integrity01), now, smooth);
                state.Burn.StartTo(Mathf.Clamp01(cue.Burn01), now, smooth);
                if (cue.Radius > 0f)
                {
                    state.Ring.Add(cue.WorldPoint, Mathf.Max(cue.Radius, config.ImpactRadius), now);
                }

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
                if (state.Active)
                {
                    state.Active = Write(state, now, smooth);
                }
            }
        }

        /// <summary>Escribe los valores del momento; devuelve true si todavía hay algo animándose.</summary>
        private static bool Write(TargetState state, float now, float smooth)
        {
            float integrity = state.Integrity.ValueAt(now, smooth);
            float burn = state.Burn.ValueAt(now, smooth);
            bool animating = state.Integrity.IsMoving(now, smooth) || state.Burn.IsMoving(now, smooth) || state.Ring.IsOpening(now, smooth);
            for (int r = 0; r < state.Drivers.Length; r++)
            {
                MaterialDriver driver = state.Drivers[r];
                Transform space = driver.Renderer.transform;
                driver.SetFloat(IntegrityId, integrity);
                driver.SetFloat(BurnId, burn);
                bool batched = driver.Renderer.isPartOfStaticBatch;   // lote estático: la malla ya está en el mundo
                float scale = batched ? 1f : MaxAbs(space.lossyScale);
                for (int k = 0; k < ImpactIds.Length; k++)
                {
                    Vector4 impact = Vector4.zero;
                    if (state.Ring.TryGet(k, now, smooth, out Vector3 world, out float radius) && scale > 1e-6f)
                    {
                        Vector3 local = batched ? world : space.InverseTransformPoint(world);
                        impact = new Vector4(local.x, local.y, local.z, radius / scale);
                    }

                    driver.SetVector(ImpactIds[k], impact);
                }

                driver.Apply();
            }

            return animating;
        }

        private static float MaxAbs(Vector3 v)
        {
            return Mathf.Max(Mathf.Abs(v.x), Mathf.Max(Mathf.Abs(v.y), Mathf.Abs(v.z)));
        }

        /// <summary>Estado de un objetivo enlazado.</summary>
        private sealed class TargetState
        {
            public readonly EntityLink Link;
            public readonly MaterialDriver[] Drivers;
            public readonly ShOp01_DegradacionImpactRing Ring;
            public ShOp01_DegradacionRamp Integrity = ShOp01_DegradacionRamp.At(1f);
            public ShOp01_DegradacionRamp Burn = ShOp01_DegradacionRamp.At(0f);
            public bool Active;

            public TargetState(EntityLink link, Renderer[] renderers, int maxImpacts)
            {
                Link = link;
                Drivers = new MaterialDriver[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    Drivers[i] = new MaterialDriver(renderers[i]);
                }

                Ring = new ShOp01_DegradacionImpactRing(maxImpacts);
            }

            public void Reset()
            {
                Integrity = ShOp01_DegradacionRamp.At(1f);
                Burn = ShOp01_DegradacionRamp.At(0f);
                Ring.Clear();
                Active = false;
                for (int i = 0; i < Drivers.Length; i++)
                {
                    Drivers[i].Clear();
                }
            }
        }
    }

    /// <summary>
    /// Valor que va linealmente de <see cref="From"/> a <see cref="To"/> en un tiempo dado desde <see cref="Start"/>.
    /// Un valor nuevo arranca desde lo que se estaba mostrando (sin saltos). C# puro: se prueba sin Unity.
    /// </summary>
    public struct ShOp01_DegradacionRamp
    {
        public float From;
        public float To;
        public float Start;

        /// <summary>Quieto en <paramref name="value"/>.</summary>
        public static ShOp01_DegradacionRamp At(float value)
        {
            return new ShOp01_DegradacionRamp { From = value, To = value, Start = float.NegativeInfinity };
        }

        public float ValueAt(float now, float seconds)
        {
            if (seconds <= 0f || float.IsNegativeInfinity(Start))
            {
                return To;
            }

            return Mathf.Lerp(From, To, Mathf.Clamp01((now - Start) / seconds));
        }

        public bool IsMoving(float now, float seconds)
        {
            return !Mathf.Approximately(From, To) && seconds > 0f && now - Start < seconds;
        }

        /// <summary>
        /// Arranca hacia <paramref name="target"/> desde el valor visible en <paramref name="now"/> (con la duración
        /// <paramref name="seconds"/> de la rampa en curso). El mismo objetivo no reinicia la rampa.
        /// </summary>
        public void StartTo(float target, float now, float seconds)
        {
            if (Mathf.Approximately(target, To))
            {
                return;
            }

            From = ValueAt(now, seconds);
            To = target;
            Start = now;
        }
    }

    /// <summary>
    /// Anillo de marcas de impacto (SH-OP-01): guarda las últimas <see cref="Capacity"/> en orden de llegada; con el
    /// anillo lleno, la marca nueva pisa a la más vieja. Cada marca se abre de 0 a su radio en el tiempo de suavizado.
    /// C# puro: se prueba sin Unity.
    /// </summary>
    public sealed class ShOp01_DegradacionImpactRing
    {
        private readonly Vector3[] _points;
        private readonly float[] _radii;
        private readonly float[] _starts;
        private int _next;
        private int _count;

        public ShOp01_DegradacionImpactRing(int capacity)
        {
            Capacity = Mathf.Clamp(capacity, 1, ShOp01_DegradacionViewConfig.ShaderImpactSlots);
            _points = new Vector3[Capacity];
            _radii = new float[Capacity];
            _starts = new float[Capacity];
        }

        public int Capacity { get; }

        /// <summary>Marcas guardadas (0..Capacity).</summary>
        public int Count => _count;

        public void Add(Vector3 worldPoint, float radius, float now)
        {
            if (!(radius > 0f))
            {
                return;
            }

            _points[_next] = worldPoint;
            _radii[_next] = radius;
            _starts[_next] = now;
            _next = (_next + 1) % Capacity;
            if (_count < Capacity)
            {
                _count++;
            }
        }

        public void Clear()
        {
            _next = 0;
            _count = 0;
            for (int i = 0; i < Capacity; i++)
            {
                _points[i] = Vector3.zero;
                _radii[i] = 0f;
                _starts[i] = 0f;
            }
        }

        /// <summary>Lugar <paramref name="slot"/> (0..3): punto y radio visible ahora. false si el lugar está vacío.</summary>
        public bool TryGet(int slot, float now, float openSeconds, out Vector3 worldPoint, out float radius)
        {
            worldPoint = Vector3.zero;
            radius = 0f;
            if (slot < 0 || slot >= Capacity || slot >= _count)
            {
                return false;
            }

            worldPoint = _points[slot];
            float open = openSeconds > 0f ? Mathf.Clamp01((now - _starts[slot]) / openSeconds) : 1f;
            radius = _radii[slot] * open;
            return true;
        }

        /// <summary>Punto guardado más nuevo (para tests).</summary>
        public Vector3 Newest => _count == 0 ? Vector3.zero : _points[(_next - 1 + Capacity) % Capacity];

        /// <summary>true si alguna marca todavía se está abriendo.</summary>
        public bool IsOpening(float now, float openSeconds)
        {
            for (int i = 0; i < _count; i++)
            {
                if (openSeconds > 0f && now - _starts[i] < openSeconds)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>true si el punto está guardado (para tests).</summary>
        public bool Contains(Vector3 worldPoint)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_points[i] == worldPoint)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
