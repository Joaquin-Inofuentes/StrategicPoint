// VFXFinal · A2 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-OP-04: sangre que escurre sobre paredes y cuerpos. Vista dirigida (<see cref="ITargetedView"/>): cada objetivo
    /// es un GameObject con <see cref="EntityLink"/> (en él o en un padre) y renderers cuyo material usa la capa
    /// <c>SGS_CapaSangre</c> (grafos SH-OP-04 y SH-EL-03).
    /// <list type="bullet">
    /// <item>Al <see cref="BloodDripCue"/> de su entidad fija, en CADA renderer, <c>_PuntoImpacto</c> en el espacio
    /// objeto de ese renderer (así la mancha queda pegada a un cuerpo que después cae) y <c>_Cantidad</c>.</item>
    /// <item>Anima <c>_Escurrido</c> 0 -> 1 en <c>DripSeconds</c> y después <c>_Secado</c> 0 -> 1 en <c>DrySeconds</c>.</item>
    /// <item>Un golpe nuevo cerca del anterior (<c>MergeRadius</c>) sólo sube la cantidad; uno lejos reinicia la mancha
    /// en el punto nuevo (el shader tiene una sola herida por material).</item>
    /// <item><c>OnReset</c> quita las propiedades (Cantidad vuelve a 0: sin sangre).</item>
    /// </list>
    /// Todo por <see cref="MaterialDriver"/> (MaterialPropertyBlock), conviviendo con las vistas de SH-EL-03 y EC-04.
    /// </summary>
    public sealed class ShOp04_SangreEscurridaView : CueViewBehaviour, ITargetedView
    {
        private static readonly int PuntoImpactoId = Shader.PropertyToID("_PuntoImpacto");
        private static readonly int EscurridoId = Shader.PropertyToID("_Escurrido");
        private static readonly int SecadoId = Shader.PropertyToID("_Secado");
        private static readonly int CantidadId = Shader.PropertyToID("_Cantidad");

        [SerializeField] private ShOp04_SangreEscurridaViewConfig config;

        [Tooltip("Objetos que pueden sangrar: EntityLink + renderers con la capa de sangre.")]
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<Target> _targets = new List<Target>();

        /// <summary>Configuración asignada.</summary>
        public ShOp04_SangreEscurridaViewConfig Config => config;

        /// <summary>Objetivos serializados.</summary>
        public IReadOnlyList<GameObject> Targets => targets;

        /// <summary>Para builders y tests.</summary>
        public void Configure(ShOp04_SangreEscurridaViewConfig viewConfig)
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

        /// <summary>Escurrido actual del objetivo con ese índice (para tests); -1 si no sangra.</summary>
        public float EscurridoOf(int targetIndex)
        {
            return targetIndex >= 0 && targetIndex < _targets.Count && _targets[targetIndex].Active ? _targets[targetIndex].LastDrip : -1f;
        }

        /// <summary>Secado actual del objetivo con ese índice (para tests); -1 si no sangra.</summary>
        public float SecadoOf(int targetIndex)
        {
            return targetIndex >= 0 && targetIndex < _targets.Count && _targets[targetIndex].Active ? _targets[targetIndex].LastDry : -1f;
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
                Context.Log.Warn(name + ": ShOp04_SangreEscurridaView sin config; no va a animar.");
            }

            Listen<BloodDripCue>(OnBloodDrip);
            OnReset();
        }

        protected override void OnReset()
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Reset();
            }
        }

        protected override void OnUnbind()
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Reset();
            }

            _targets.Clear();
        }

        private void OnBloodDrip(in BloodDripCue cue)
        {
            if (config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            for (int i = 0; i < _targets.Count; i++)
            {
                Target target = _targets[i];
                if (target.Link != null && target.Link.Matches(cue.Target))
                {
                    target.Hit(cue.WorldPoint, Mathf.Clamp01(cue.Amount01), now, config.MergeRadius);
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
            for (int i = 0; i < _targets.Count; i++)
            {
                _targets[i].Tick(now, config);
            }
        }

        /// <summary>Estado de un objetivo: sus renderers, un driver por renderer y la herida en espacio objeto de cada uno.</summary>
        private sealed class Target
        {
            public readonly EntityLink Link;
            private readonly Renderer[] _renderers;
            private readonly MaterialDriver[] _drivers;
            private Vector3 _worldPoint;
            private float _startedAt;
            private float _amount;
            private bool _finished;

            public Target(GameObject root)
            {
                Link = root.GetComponent<EntityLink>();
                if (Link == null)
                {
                    Link = root.GetComponentInParent<EntityLink>();
                }

                _renderers = root.GetComponentsInChildren<Renderer>(true);
                _drivers = new MaterialDriver[_renderers.Length];
                for (int i = 0; i < _renderers.Length; i++)
                {
                    _drivers[i] = new MaterialDriver(_renderers[i]);
                }
            }

            public bool Active { get; private set; }

            public float LastDrip { get; private set; }

            public float LastDry { get; private set; }

            public void Hit(Vector3 worldPoint, float amount, float now, float mergeRadius)
            {
                if (Active && ShOp04_SangreEscurridaCurves.Merges(Vector3.Distance(worldPoint, _worldPoint), mergeRadius))
                {
                    if (amount > _amount)
                    {
                        _amount = amount;
                        for (int i = 0; i < _drivers.Length; i++)
                        {
                            _drivers[i].SetFloat(CantidadId, _amount);
                            _drivers[i].Apply();
                        }
                    }

                    return;
                }

                Active = true;
                _finished = false;
                _worldPoint = worldPoint;
                _startedAt = now;
                _amount = amount;
                LastDrip = 0f;
                LastDry = 0f;
                for (int i = 0; i < _drivers.Length; i++)
                {
                    Renderer renderer = _renderers[i];
                    if (renderer == null)
                    {
                        continue;
                    }

                    Vector3 local = renderer.transform.InverseTransformPoint(worldPoint);
                    MaterialDriver driver = _drivers[i];
                    driver.SetVector(PuntoImpactoId, new Vector4(local.x, local.y, local.z, 1f));
                    driver.SetFloat(CantidadId, _amount);
                    driver.SetFloat(EscurridoId, 0f);
                    driver.SetFloat(SecadoId, 0f);
                    driver.Apply();
                }
            }

            public void Tick(float now, ShOp04_SangreEscurridaViewConfig config)
            {
                if (!Active || _finished)
                {
                    return;
                }

                float elapsed = now - _startedAt;
                float drip = ShOp04_SangreEscurridaCurves.Drip01(elapsed, config.DripSeconds);
                float dry = ShOp04_SangreEscurridaCurves.Dry01(elapsed, config.DripSeconds, config.DrySeconds);
                bool done = drip >= 1f && dry >= 1f;
                if (!done && Mathf.Abs(drip - LastDrip) < config.MinWriteStep && Mathf.Abs(dry - LastDry) < config.MinWriteStep)
                {
                    return;
                }

                LastDrip = drip;
                LastDry = dry;
                for (int i = 0; i < _drivers.Length; i++)
                {
                    _drivers[i].SetFloat(EscurridoId, drip);
                    _drivers[i].SetFloat(SecadoId, dry);
                    _drivers[i].Apply();
                }

                _finished = done;
            }

            public void Reset()
            {
                Active = false;
                _finished = false;
                _amount = 0f;
                LastDrip = 0f;
                LastDry = 0f;
                for (int i = 0; i < _drivers.Length; i++)
                {
                    _drivers[i].Clear();
                }
            }
        }
    }
}
