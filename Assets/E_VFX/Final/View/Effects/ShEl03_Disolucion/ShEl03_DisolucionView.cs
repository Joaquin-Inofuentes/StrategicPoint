// VFXFinal · A2 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-EL-03: disolución del soldado caído. Vista dirigida (<see cref="ITargetedView"/>): cada objetivo es la raíz de
    /// un maniquí con <see cref="EntityLink"/> (en él o en un padre) y renderers con el material SH-EL-03.
    /// <list type="bullet">
    /// <item>Al <see cref="DissolveCue"/> de su entidad anima <c>_Disolucion</c> 0 -> 1 (o 1 -> 0 si es inverso) en la
    /// duración del cue con la curva <c>t ^ Ease</c>, y fija <c>_DireccionDisolucion</c> (mundo) y
    /// <c>_CentroDisolucion</c> (centro mundial de los renderers del cuerpo, para que el gradiente cruce el cuerpo entero
    /// y no cada pieza por separado).</item>
    /// <item>Desde <c>DisableShadowsAt</c> apaga las sombras; en 1 apaga los renderers.</item>
    /// <item><c>OnReset</c>/<c>OnUnbind</c> quitan sus propiedades y devuelven sombras y renderers como estaban.</item>
    /// </list>
    /// </summary>
    public sealed class ShEl03_DisolucionView : CueViewBehaviour, ITargetedView
    {
        private static readonly int DisolucionId = Shader.PropertyToID("_Disolucion");
        private static readonly int DireccionId = Shader.PropertyToID("_DireccionDisolucion");
        private static readonly int CentroId = Shader.PropertyToID("_CentroDisolucion");

        [SerializeField] private ShEl03_DisolucionViewConfig config;

        [Tooltip("Raíces de los cuerpos que se pueden disolver: EntityLink + renderers con el material SH-EL-03.")]
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<Target> _targets = new List<Target>();

        /// <summary>Configuración asignada.</summary>
        public ShEl03_DisolucionViewConfig Config => config;

        /// <summary>Objetivos serializados.</summary>
        public IReadOnlyList<GameObject> Targets => targets;

        /// <summary>Para builders y tests.</summary>
        public void Configure(ShEl03_DisolucionViewConfig viewConfig)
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

        /// <summary>Disolución escrita en el objetivo con ese índice (para tests); -1 si no se está disolviendo.</summary>
        public float DissolveOf(int targetIndex)
        {
            return targetIndex >= 0 && targetIndex < _targets.Count && _targets[targetIndex].Active ? _targets[targetIndex].LastDissolve : -1f;
        }

        protected override void OnBind()
        {
            _targets.Clear();
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] != null)
                {
                    _targets.Add(new Target(targets[i]));
                }
            }

            if (config == null)
            {
                Context.Log.Warn(name + ": ShEl03_DisolucionView sin config; usa los valores por defecto.");
            }

            Listen<DissolveCue>(OnDissolve);
        }

        protected override void OnReset()
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Restore();
            }
        }

        protected override void OnUnbind()
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Restore();
            }

            _targets.Clear();
        }

        private void OnDissolve(in DissolveCue cue)
        {
            float now = Context.Clock.Time;
            float seconds = cue.DurationSeconds > 0f ? cue.DurationSeconds : FallbackSeconds;
            Vector3 direction = cue.Direction.sqrMagnitude > 1e-8f ? cue.Direction.normalized : Vector3.up;
            for (int i = 0; i < _targets.Count; i++)
            {
                Target target = _targets[i];
                if (target.Link != null && target.Link.Matches(cue.Target))
                {
                    target.Begin(now, seconds, direction, cue.Reverse);
                    target.Tick(now, Ease, DisableShadowsAt, MinWriteStep);
                }
            }
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            float now = Context.Clock.Time;
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Tick(now, Ease, DisableShadowsAt, MinWriteStep);
            }
        }

        private float Ease => config != null ? config.Ease : ShEl03_DisolucionCurves.DefaultEase;

        private float DisableShadowsAt => config != null ? config.DisableShadowsAt : ShEl03_DisolucionCurves.DefaultDisableShadowsAt;

        private float FallbackSeconds => config != null ? config.FallbackSeconds : ShEl03_DisolucionCurves.DefaultFallbackSeconds;

        private float MinWriteStep => config != null ? config.MinWriteStep : ShEl03_DisolucionCurves.DefaultMinWriteStep;

        /// <summary>Un cuerpo: renderers, un driver por renderer y su estado original de sombras y visibilidad.</summary>
        private sealed class Target
        {
            public readonly EntityLink Link;
            private readonly Renderer[] _renderers;
            private readonly MaterialDriver[] _drivers;
            private readonly ShadowCastingMode[] _shadows;
            private readonly bool[] _enabled;
            private float _startedAt;
            private float _duration;
            private Vector3 _direction;
            private bool _reverse;
            private bool _finished;
            private bool _touched;
            private Vector3 _center;

            public Target(GameObject root)
            {
                Link = root.GetComponent<EntityLink>();
                if (Link == null)
                {
                    Link = root.GetComponentInParent<EntityLink>();
                }

                _renderers = root.GetComponentsInChildren<Renderer>(true);
                _drivers = new MaterialDriver[_renderers.Length];
                _shadows = new ShadowCastingMode[_renderers.Length];
                _enabled = new bool[_renderers.Length];
                for (int i = 0; i < _renderers.Length; i++)
                {
                    _drivers[i] = new MaterialDriver(_renderers[i]);
                    _shadows[i] = _renderers[i].shadowCastingMode;
                    _enabled[i] = _renderers[i].enabled;
                }
            }

            public bool Active { get; private set; }

            public float LastDissolve { get; private set; }

            public void Begin(float now, float seconds, Vector3 direction, bool reverse)
            {
                Active = true;
                _finished = false;
                _startedAt = now;
                _duration = seconds;
                _direction = direction;
                _reverse = reverse;
                LastDissolve = reverse ? 1f : 0f;
                Write(LastDissolve, 1f);
            }

            public void Tick(float now, float ease, float disableShadowsAt, float minWriteStep)
            {
                if (!Active || _finished)
                {
                    return;
                }

                float progress = ShEl03_DisolucionCurves.Progress01(now - _startedAt, _duration, ease);
                float dissolve = ShEl03_DisolucionCurves.Dissolve01(progress, _reverse);
                bool done = progress >= 1f;
                if (!done && Mathf.Abs(dissolve - LastDissolve) < minWriteStep)
                {
                    return;
                }

                LastDissolve = dissolve;
                Write(dissolve, disableShadowsAt);
                _finished = done;
            }

            public void Restore()
            {
                Active = false;
                _finished = false;
                LastDissolve = 0f;
                for (int i = 0; i < _drivers.Length; i++)
                {
                    _drivers[i].Clear();
                    Renderer renderer = _renderers[i];
                    if (renderer != null && _touched)
                    {
                        renderer.shadowCastingMode = _shadows[i];
                        renderer.enabled = _enabled[i];
                    }
                }

                _touched = false;
            }

            private void Write(float dissolve, float disableShadowsAt)
            {
                Vector3 center = Center(_center);
                _center = center;
                var direction = new Vector4(_direction.x, _direction.y, _direction.z, 0f);
                var centre = new Vector4(center.x, center.y, center.z, 1f);
                bool shadows = ShEl03_DisolucionCurves.CastsShadows(dissolve, disableShadowsAt);
                bool visible = ShEl03_DisolucionCurves.Visible(dissolve);
                _touched = true;
                for (int i = 0; i < _drivers.Length; i++)
                {
                    Renderer renderer = _renderers[i];
                    if (renderer == null)
                    {
                        continue;
                    }

                    MaterialDriver driver = _drivers[i];
                    driver.SetFloat(DisolucionId, dissolve);
                    driver.SetVector(DireccionId, direction);
                    driver.SetVector(CentroId, centre);
                    driver.Apply();
                    renderer.shadowCastingMode = shadows ? _shadows[i] : ShadowCastingMode.Off;
                    renderer.enabled = visible && _enabled[i];
                }
            }

            /// <summary>Centro mundial de los renderers visibles; si no queda ninguno, <paramref name="fallback"/>.</summary>
            private Vector3 Center(Vector3 fallback)
            {
                bool any = false;
                Bounds bounds = default;
                for (int i = 0; i < _renderers.Length; i++)
                {
                    Renderer renderer = _renderers[i];
                    if (renderer == null || !_enabled[i] || !renderer.enabled)
                    {
                        continue;
                    }

                    if (!any)
                    {
                        bounds = renderer.bounds;
                        any = true;
                    }
                    else
                    {
                        bounds.Encapsulate(renderer.bounds);
                    }
                }

                return any ? bounds.center : fallback;
            }
        }
    }
}
