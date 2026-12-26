// VFXFinal · A4 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Vista del vidrio roto (SH-TR-02). Dirigida (<see cref="ITargetedView"/>): cada objetivo es un paño con
    /// <see cref="EntityLink"/> y un renderer con el material <c>SH-TR-02_VidrioRoto</c>. Al recibir un
    /// <see cref="GlassCrackCue"/> de su paño:
    /// <list type="bullet">
    /// <item>la primera vez fija <c>_PuntoImpacto</c> (el punto de mundo pasado a UV del paño): las grietas crecen desde ahí;</item>
    /// <item>lleva <c>_Fractura</c> al valor del cue en <c>CrackSeconds</c>;</item>
    /// <item>si el cue estalla, anima <c>_Estallido</c> de 0 a 1 en <c>ShatterSeconds</c> y al terminar apaga el renderer.</item>
    /// </list>
    /// Escribe sólo con <see cref="MaterialDriver"/> y sólo mientras anima. <c>OnReset</c> limpia y vuelve a prender el paño.
    /// </summary>
    public sealed class ShTr02_VidrioRotoView : CueViewBehaviour, ITargetedView
    {
        private static readonly int FracturaId = Shader.PropertyToID("_Fractura");
        private static readonly int EstallidoId = Shader.PropertyToID("_Estallido");
        private static readonly int PuntoImpactoId = Shader.PropertyToID("_PuntoImpacto");

        [SerializeField] private ShTr02_VidrioRotoViewConfig config;
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<Pane> _panes = new List<Pane>();

        /// <summary>Config asignada (para tests y builders).</summary>
        public ShTr02_VidrioRotoViewConfig Config => config;

        /// <summary>Objetivos serializados.</summary>
        public IReadOnlyList<GameObject> Targets => targets;

        /// <summary>Para builders: asigna la config.</summary>
        public void Configure(ShTr02_VidrioRotoViewConfig viewConfig)
        {
            config = viewConfig;
            MarkDirtyInEditor();
        }

        public void AddTarget(GameObject target)
        {
            if (target == null || targets.Contains(target))
            {
                return;
            }

            targets.Add(target);
            MarkDirtyInEditor();
        }

        public void ClearTargets()
        {
            targets.Clear();
            MarkDirtyInEditor();
        }

        /// <summary>Fractura que la vista está escribiendo en el paño <paramref name="index"/> (para tests).</summary>
        public float CurrentCrack(int index)
        {
            return index >= 0 && index < _panes.Count ? _panes[index].CurrentCrack : 0f;
        }

        /// <summary>Estallido que la vista está escribiendo en el paño <paramref name="index"/> (para tests).</summary>
        public float CurrentShatter(int index)
        {
            return index >= 0 && index < _panes.Count ? _panes[index].CurrentShatter : 0f;
        }

        protected override void OnBind()
        {
            _panes.Clear();
            for (int i = 0; i < targets.Count; i++)
            {
                GameObject target = targets[i];
                if (target == null)
                {
                    continue;
                }

                Renderer renderer = target.GetComponentInChildren<Renderer>(true);
                EntityLink link = target.GetComponent<EntityLink>();
                if (renderer == null || link == null)
                {
                    Context.Log.Warn(name + ": el objetivo " + target.name + " no tiene renderer o EntityLink; se ignora.");
                    continue;
                }

                _panes.Add(new Pane(link, renderer, new MaterialDriver(renderer)));
            }

            if (config == null)
            {
                Context.Log.Error(name + ": falta ShTr02_VidrioRotoViewConfig.");
            }

            Listen<GlassCrackCue>(OnGlassCrack);
            OnReset();
        }

        protected override void OnReset()
        {
            for (int i = 0; i < _panes.Count; i++)
            {
                _panes[i].Reset();
            }
        }

        protected override void OnUnbind()
        {
            OnReset();
        }

        private void OnGlassCrack(in GlassCrackCue cue)
        {
            if (config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            for (int i = 0; i < _panes.Count; i++)
            {
                Pane pane = _panes[i];
                if (!pane.Link.Matches(cue.Target) || pane.Shattering)
                {
                    continue;
                }

                if (!pane.HasImpact)
                {
                    Vector3 local = pane.Renderer.transform.InverseTransformPoint(cue.WorldPoint);
                    pane.ImpactUv = ShTr02_VidrioRotoMath.LocalPointToPaneUv(local, config.PaneWidth, config.PaneHeight);
                    pane.HasImpact = true;
                }

                pane.CrackFrom = pane.CurrentCrack;
                pane.CrackTo = Mathf.Max(pane.CrackTo, Mathf.Clamp01(cue.Crack01));
                pane.CrackStart = now;
                pane.Animating = true;
                if (cue.Shatter)
                {
                    pane.CrackTo = 1f;
                    pane.Shattering = true;
                    pane.ShatterStart = now;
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
            for (int i = 0; i < _panes.Count; i++)
            {
                Pane pane = _panes[i];
                if (!pane.Animating)
                {
                    continue;
                }

                float crackT = ShTr02_VidrioRotoMath.Progress(now, pane.CrackStart, config.CrackSeconds);
                pane.CurrentCrack = Mathf.Lerp(pane.CrackFrom, pane.CrackTo, crackT);
                bool crackDone = crackT >= 1f;
                bool shatterDone = true;
                if (pane.Shattering)
                {
                    float shatterT = ShTr02_VidrioRotoMath.Progress(now, pane.ShatterStart, config.ShatterSeconds);
                    pane.CurrentShatter = shatterT;
                    shatterDone = shatterT >= 1f;
                }

                pane.Driver.SetVector(PuntoImpactoId, new Vector4(pane.ImpactUv.x, pane.ImpactUv.y, 0f, 0f));
                pane.Driver.SetFloat(FracturaId, pane.CurrentCrack);
                pane.Driver.SetFloat(EstallidoId, pane.CurrentShatter);
                pane.Driver.Apply();

                if (crackDone && shatterDone)
                {
                    pane.Animating = false;
                    if (pane.Shattering)
                    {
                        pane.Renderer.enabled = false;   // el paño ya voló: no queda vidrio en el marco
                    }
                }
            }
        }

        private void MarkDirtyInEditor()
        {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
#endif
        }

        /// <summary>Estado de animación de un paño.</summary>
        private sealed class Pane
        {
            public readonly EntityLink Link;
            public readonly Renderer Renderer;
            public readonly MaterialDriver Driver;
            public Vector2 ImpactUv;
            public bool HasImpact;
            public float CrackFrom;
            public float CrackTo;
            public float CrackStart;
            public float CurrentCrack;
            public bool Shattering;
            public float ShatterStart;
            public float CurrentShatter;
            public bool Animating;

            public Pane(EntityLink link, Renderer renderer, MaterialDriver driver)
            {
                Link = link;
                Renderer = renderer;
                Driver = driver;
            }

            public void Reset()
            {
                ImpactUv = Vector2.zero;
                HasImpact = false;
                CrackFrom = CrackTo = CurrentCrack = 0f;
                CrackStart = ShatterStart = 0f;
                CurrentShatter = 0f;
                Shattering = false;
                Animating = false;
                Driver.Clear();
                if (Renderer != null)
                {
                    Renderer.enabled = true;
                }
            }
        }
    }

    /// <summary>Cuentas puras de la vista del vidrio (sin Unity nativo: se prueban en EditMode sin Unity).</summary>
    public static class ShTr02_VidrioRotoMath
    {
        /// <summary>
        /// Punto en espacio objeto del paño (pivote en el centro, paño en el plano XY) a UV del paño:
        /// <c>(x / ancho + 0,5, y / alto + 0,5)</c>, recortado a 0..1. Es la misma proyección que UV0 de M_Vidrio_Esquirlas.
        /// </summary>
        public static Vector2 LocalPointToPaneUv(Vector3 local, float width, float height)
        {
            float w = width > 1e-5f ? width : 1f;
            float h = height > 1e-5f ? height : 1f;
            return new Vector2(Mathf.Clamp01(local.x / w + 0.5f), Mathf.Clamp01(local.y / h + 0.5f));
        }

        /// <summary>Avance 0..1 de una animación que empezó en <paramref name="start"/> y dura <paramref name="seconds"/>.</summary>
        public static float Progress(float now, float start, float seconds)
        {
            if (!(seconds > 1e-5f))
            {
                return 1f;
            }

            return Mathf.Clamp01((now - start) / seconds);
        }
    }
}
