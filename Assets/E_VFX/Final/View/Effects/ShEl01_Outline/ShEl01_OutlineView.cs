// VFXFinal · A8 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-EL-01, vista "de conjunto" (el rig del outline, una por ámbito; en la documentación del render se la llama
    /// <c>OutlineRigView</c>). Escucha <see cref="OutlineStateCue"/>, guarda el estado de cada entidad (categoría,
    /// habilitado, realce) y en cada cuadro:
    /// <list type="number">
    /// <item>junta los objetivos de todas las <see cref="OutlineTargetView"/> del registro del ámbito que estén habilitados;</item>
    /// <item>aplica el presupuesto (<see cref="OutlineBudget"/>: prioridad = índice de categoría, después distancia a la
    /// cámara principal; hasta <c>MaxTargets</c> dentro de <c>MaxDistanceMeters</c>);</item>
    /// <item>enciende el bit de Rendering Layer de los elegidos y apaga el resto;</item>
    /// <item>evalúa el pulso con el reloj del ámbito y reporta los objetivos y el estilo al
    /// <c>OutlineCameraSettings</c> de CADA cámara del ámbito con <c>ReportNow</c> (cuadro de render, no <c>IClock.Frame</c>).</item>
    /// </list>
    /// Sin objetivos no reporta: la feature no encola nada (costo cero). El realce (hover) agranda el grosor del
    /// cuadro (la feature tiene un grosor por cámara). Opcional: anima un panel de la estación de demostración.
    /// </summary>
    public sealed class ShEl01_OutlineView : CueViewBehaviour
    {
        [SerializeField] private ShEl01_OutlineViewConfig config;

        [Tooltip("Sólo en la estación de SH-EL-01: panel que se desliza delante de un objetivo (vacío = no se usa).")]
        [SerializeField] private Transform slidingPanel;

        private readonly Dictionary<EntityId, TargetState> _states = new Dictionary<EntityId, TargetState>();
        private OutlineTargetView[] _candidateViews = new OutlineTargetView[16];
        private int[] _candidateIndices = new int[16];
        private int[] _priorities = new int[16];
        private float[] _distances = new float[16];
        private bool[] _selected = new bool[16];
        private int[] _order = new int[16];

        // Ajustes del panel por categoría (índice 1..6). Son preferencias: sobreviven al ResetCue.
        private readonly OutlineStyleCue[] _panel = new OutlineStyleCue[OutlineStyleConfig.CategoryCount + 1];
        private readonly bool[] _hasPanel = new bool[OutlineStyleConfig.CategoryCount + 1];

        /// <summary>Objetivos dibujados en el último cuadro (después del presupuesto).</summary>
        public int ActiveCount { get; private set; }

        /// <summary>Objetivos habilitados en el último cuadro (antes del presupuesto).</summary>
        public int CandidateCount { get; private set; }

        /// <summary>Último estilo reportado (para tests).</summary>
        public OutlineFrameData LastFrameData { get; private set; }

        public ShEl01_OutlineViewConfig Config => config;

        /// <summary>Para builders de editor.</summary>
        public void Configure(ShEl01_OutlineViewConfig viewConfig, Transform panel = null)
        {
            config = viewConfig;
            slidingPanel = panel;
        }

        /// <summary>Estilo efectivo (el de la config, o el del plan si falta la config).</summary>
        public OutlineStyleConfig Style => config != null ? config.Style : OutlineStyleConfig.CreateDefault();

        /// <summary>
        /// Convierte el estilo en los datos del cuadro que lee la feature: grosor con realce, rellenos, pulso ya
        /// evaluado, fundido, alto de máscara y paleta. Función pura.
        /// </summary>
        public static OutlineFrameData BuildFrameData(in OutlineStyleConfig style, float pulse, float boost01)
        {
            return new OutlineFrameData
            {
                ThicknessPx = style.ThicknessFor(boost01),
                EdgeSoftnessPx = style.EdgeSoftnessPx,
                HiddenFillAlpha = style.HiddenFillAlpha,
                VisibleFillAlpha = style.VisibleFillAlpha,
                Pulse = pulse > 0f ? pulse : 1f,
                FadeStartMeters = style.FadeStartMeters,
                FadeEndMeters = style.FadeEndMeters,
                MaskMaxHeight = style.MaskMaxHeight,
                Category1 = style.ColorOf(1),
                Category2 = style.ColorOf(2),
                Category3 = style.ColorOf(3),
                Category4 = style.ColorOf(4),
                Category5 = style.ColorOf(5),
                Category6 = style.ColorOf(6),
            };
        }

        protected override void OnBind()
        {
            System.Array.Clear(_hasPanel, 0, _hasPanel.Length);
            Listen<OutlineStateCue>(OnOutlineState);
            Listen<OutlineStyleCue>(OnOutlineStyle);
            OnReset();
        }

        protected override void OnReset()
        {
            _states.Clear();
            ActiveCount = 0;
            CandidateCount = 0;
            SwitchAllTargetsOff();
            if (slidingPanel != null && config != null)
            {
                slidingPanel.localPosition = config.PanelFrom;
            }
        }

        protected override void OnUnbind()
        {
            OnReset();
        }

        private void OnOutlineState(in OutlineStateCue cue)
        {
            if (cue.Target.IsNone)
            {
                return;
            }

            _states[cue.Target] = new TargetState((int)cue.Category, cue.Enabled, cue.Boost01);
        }

        private void OnOutlineStyle(in OutlineStyleCue cue)
        {
            int index = (int)cue.Category;
            if (index < 1 || index > OutlineStyleConfig.CategoryCount || (config != null && !config.ApplyPanelStyle))
            {
                return;
            }

            _panel[index] = cue;
            _hasPanel[index] = true;
        }

        private bool HiddenByPanel(int category)
        {
            return _hasPanel[category] && !_panel[category].Visible;
        }

        /// <summary>El estilo de la config con lo que pidió el panel: colores, grosor, alcance y ver a través de paredes.</summary>
        private OutlineStyleConfig EffectiveStyle()
        {
            OutlineStyleConfig style = Style;
            bool global = false;
            for (int i = 1; i <= OutlineStyleConfig.CategoryCount; i++)
            {
                if (!_hasPanel[i])
                {
                    continue;
                }

                OutlineStyleCue cue = _panel[i];
                switch (i)
                {
                    case 1: style.AllyColor = cue.Color; break;
                    case 2: style.ItemColor = cue.Color; break;
                    case 3: style.WeaponColor = cue.Color; break;
                    case 4: style.ObjectiveColor = cue.Color; break;
                    case 5: style.EnemyColor = cue.Color; break;
                    default: style.EliteColor = cue.Color; break;
                }

                if (global)
                {
                    continue;   // grosor, alcance y paredes son iguales en todas las categorías
                }

                global = true;
                float referenceWidth = config != null ? config.PanelReferenceWidth : 2f;
                if (cue.Width > 0f && referenceWidth > 0f)
                {
                    style.ThicknessPx *= cue.Width / referenceWidth;
                }

                float referenceDistance = config != null ? config.PanelReferenceMaxDistance : 60f;
                if (referenceDistance > 0f)
                {
                    float ratio = cue.MaxDistance > 0f ? cue.MaxDistance / referenceDistance : 100f;   // 0 = sin límite
                    style.MaxDistanceMeters *= ratio;
                    style.FadeStartMeters *= ratio;
                    style.FadeEndMeters *= ratio;
                }

                if (!cue.ThroughWalls)
                {
                    style.HiddenFillAlpha = 0f;
                }
            }

            return style;
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            AnimatePanel();
            Refresh();
        }

        private void AnimatePanel()
        {
            if (slidingPanel == null || config == null)
            {
                return;
            }

            float t = config.PanelProgressAt(Context.Clock.Time);
            slidingPanel.localPosition = Vector3.Lerp(config.PanelFrom, config.PanelTo, t);
        }

        /// <summary>Un paso del rig (lo llama Update; público para los tests que no esperan cuadros).</summary>
        public void Refresh()
        {
            if (!IsBound)
            {
                return;
            }

            OutlineStyleConfig style = EffectiveStyle();
            IReadOnlyList<OutlineTargetView> views = Context.Registry != null ? Context.Registry.All<OutlineTargetView>() : null;
            Camera primary = Context.Cameras != null ? Context.Cameras.Primary : null;
            bool hasEye = primary != null;
            Vector3 eye = hasEye ? primary.transform.position : Vector3.zero;

            int count = 0;
            if (views != null)
            {
                for (int v = 0; v < views.Count; v++)
                {
                    OutlineTargetView view = views[v];
                    if (view == null)
                    {
                        continue;
                    }

                    for (int i = 0; i < view.TargetCount; i++)
                    {
                        EntityId id = view.IdAt(i);
                        if (id.IsNone || !_states.TryGetValue(id, out TargetState state) || !state.Enabled
                            || state.Category < 1 || state.Category > OutlineStyleConfig.CategoryCount || HiddenByPanel(state.Category))
                        {
                            view.SetCategory(i, 0);
                            continue;
                        }

                        EnsureCapacity(count + 1);
                        _candidateViews[count] = view;
                        _candidateIndices[count] = i;
                        _priorities[count] = state.Category;
                        _distances[count] = hasEye ? Vector3.Distance(eye, view.PositionAt(i)) : 0f;
                        count++;
                    }
                }
            }

            CandidateCount = count;
            int selectedCount = OutlineBudget.Select(_priorities, _distances, count, style.MaxTargets, style.MaxDistanceMeters, _selected, _order);
            float maxBoost = 0f;
            for (int c = 0; c < count; c++)
            {
                OutlineTargetView view = _candidateViews[c];
                int index = _candidateIndices[c];
                if (_selected[c])
                {
                    view.SetCategory(index, _priorities[c]);
                    TargetState state = _states[view.IdAt(index)];
                    if (state.Boost01 > maxBoost)
                    {
                        maxBoost = state.Boost01;
                    }
                }
                else
                {
                    view.SetCategory(index, 0);
                }

                _candidateViews[c] = null;
            }

            ActiveCount = selectedCount;
            if (selectedCount <= 0)
            {
                return;   // sin reporte: la feature vuelve sola a costo cero
            }

            OutlineFrameData data = BuildFrameData(in style, style.PulseAt(Context.Clock.Time), maxBoost);
            LastFrameData = data;
            IViewCameras cameras = Context.Cameras;
            if (cameras == null)
            {
                return;
            }

            for (int k = 0; k < cameras.Count; k++)
            {
                Camera camera = cameras.Get(k);
                if (camera == null)
                {
                    continue;
                }

                OutlineCameraSettings settings = cameras.OutlineOf(camera);
                if (settings != null)
                {
                    settings.ReportNow(selectedCount, in data);
                }
            }
        }

        private void SwitchAllTargetsOff()
        {
            if (!IsBound || Context.Registry == null)
            {
                return;
            }

            IReadOnlyList<OutlineTargetView> views = Context.Registry.All<OutlineTargetView>();
            for (int v = 0; v < views.Count; v++)
            {
                if (views[v] != null)
                {
                    views[v].SwitchAllOff();
                }
            }
        }

        private void EnsureCapacity(int needed)
        {
            if (needed <= _priorities.Length)
            {
                return;
            }

            int size = _priorities.Length * 2;
            while (size < needed)
            {
                size *= 2;
            }

            System.Array.Resize(ref _candidateViews, size);
            System.Array.Resize(ref _candidateIndices, size);
            System.Array.Resize(ref _priorities, size);
            System.Array.Resize(ref _distances, size);
            System.Array.Resize(ref _selected, size);
            System.Array.Resize(ref _order, size);
        }

        private readonly struct TargetState
        {
            public readonly int Category;
            public readonly bool Enabled;
            public readonly float Boost01;

            public TargetState(int category, bool enabled, float boost01)
            {
                Category = category;
                Enabled = enabled;
                Boost01 = boost01;
            }
        }
    }

    /// <summary>
    /// Presupuesto del outline (plan, 9.3): ordena por prioridad (mayor primero), después por distancia (menor
    /// primero) y, a igualdad, por orden de llegada; toma hasta <c>maxTargets</c> que estén a <c>maxDistance</c> o
    /// menos. Puro y sin asignaciones (los buffers los da el llamador).
    /// </summary>
    public static class OutlineBudget
    {
        /// <summary>
        /// Marca en <paramref name="selected"/> los elegidos entre los primeros <paramref name="count"/> candidatos y
        /// devuelve cuántos son. <paramref name="order"/> es un buffer de trabajo del mismo largo.
        /// </summary>
        public static int Select(int[] priorities, float[] distances, int count, int maxTargets, float maxDistance, bool[] selected, int[] order)
        {
            if (count <= 0)
            {
                return 0;
            }

            for (int i = 0; i < count; i++)
            {
                selected[i] = false;
                order[i] = i;
            }

            // Inserción estable: pocos objetivos (decenas) y sin asignar memoria.
            for (int i = 1; i < count; i++)
            {
                int current = order[i];
                int j = i - 1;
                while (j >= 0 && Before(current, order[j], priorities, distances))
                {
                    order[j + 1] = order[j];
                    j--;
                }

                order[j + 1] = current;
            }

            int limit = maxTargets > 0 ? maxTargets : 0;
            int taken = 0;
            for (int k = 0; k < count && taken < limit; k++)
            {
                int candidate = order[k];
                float distance = distances[candidate];
                if (float.IsNaN(distance) || distance > maxDistance)
                {
                    continue;
                }

                selected[candidate] = true;
                taken++;
            }

            return taken;
        }

        private static bool Before(int a, int b, int[] priorities, float[] distances)
        {
            if (priorities[a] != priorities[b])
            {
                return priorities[a] > priorities[b];
            }

            return distances[a] < distances[b];
        }
    }
}
