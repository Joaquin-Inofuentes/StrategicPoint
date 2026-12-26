// VFXFinal · WP-18 · contrato v1
using System;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using TMPro;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>Referencias a las piezas de la placa (las arma <c>FichaPrefabBuilder</c>).</summary>
    [Serializable]
    public struct FichaParts
    {
        public TMP_Text Code, Number, Name, Description, Loop, Footer, Titular, Pending;
        public GameObject TitularBadge, PendingBadge;
        public Renderer Band, BarFill;
        public Transform BarFillPivot;
        public MeshFilter[] CheckIcons;
        public TMP_Text[] CheckLabels;
        public Mesh YesMesh, NoMesh, NaMesh;
    }

    /// <summary>
    /// Ficha geométrica de una estación (plan, 7.3). Vive bajo "Vistas/" de la estación: el ViewScope la enlaza con
    /// el bus de cues de la estación. Dibuja la placa SÓLO desde su <see cref="EffectDefinition"/> (lo medido por el
    /// validador si existe; si no, lo declarado en el seed), mueve la barra con <see cref="StationProgressCue"/> y la
    /// vuelve a 0 con ResetCue. No conoce al efecto ni usa el tiempo de Unity.
    /// Los textos se escriben al configurarla (quedan en la escena); los colores van por MaterialDriver al enlazarse.
    /// </summary>
    public sealed class FichaView : CueViewBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private EffectDefinition definition;
        [SerializeField] private FichaParts parts;

        private MaterialDriver _bandDriver;
        private MaterialDriver _barDriver;
        private MaterialDriver[] _iconDrivers;
        private ConsignaChecks _shown;
        private bool _measured;
        private bool _applied;
        private float _progress;
        private float _shownLoopSeconds = -1f;

        public EffectDefinition Definition => definition;

        public FichaParts Parts => parts;

        /// <summary>Progreso que muestra la barra (0..1).</summary>
        public float Progress01 => _progress;

        /// <summary>true si el checklist muestra lo medido por el validador; false si lo declarado en el seed.</summary>
        public bool ShowsMeasured => _measured;

        /// <summary>true si la rebanada no está integrada (se ve "PENDIENTE").</summary>
        public bool IsPending => definition == null || !definition.Integrated;

        public string CodeText => TextOf(parts.Code);

        public string NumberText => TextOf(parts.Number);

        public string NameText => TextOf(parts.Name);

        public string DescriptionText => TextOf(parts.Description);

        public string LoopText => TextOf(parts.Loop);

        public string FooterText => TextOf(parts.Footer);

        public int CheckCount => parts.CheckLabels != null ? parts.CheckLabels.Length : 0;

        public string CheckLabelText(int index)
        {
            return parts.CheckLabels != null && index >= 0 && index < parts.CheckLabels.Length ? TextOf(parts.CheckLabels[index]) : string.Empty;
        }

        /// <summary>Estado que muestra el ítem <paramref name="index"/> (Sí = tilde, No = cruz, NA = guion).</summary>
        public TriState CheckState(int index)
        {
            return FichaLayout.CheckAt(_shown, index);
        }

        /// <summary>Malla del ícono del ítem <paramref name="index"/>.</summary>
        public Mesh CheckMesh(int index)
        {
            if (parts.CheckIcons == null || index < 0 || index >= parts.CheckIcons.Length || parts.CheckIcons[index] == null)
            {
                return null;
            }

            return parts.CheckIcons[index].sharedMesh;
        }

        /// <summary>Para builders: piezas de la placa.</summary>
        public void SetParts(in FichaParts fichaParts)
        {
            parts = fichaParts;
            _bandDriver = null;
            _barDriver = null;
            _iconDrivers = null;
            _applied = false;
        }

        /// <summary>Asigna el efecto y redibuja la placa (lo llama el constructor de escena y los tests).</summary>
        public void Configure(EffectDefinition effect)
        {
            definition = effect;
            Apply();
        }

        /// <summary>Escribe textos, íconos y colores desde la definición.</summary>
        public void Apply()
        {
            _applied = true;
            EffectDefinition d = definition;
            EffectCategory category = d != null ? d.Category : EffectCategory.Extra;
            Color band = FichaLayout.CategoryColor(category);
            Color onBand = FichaLayout.TextOn(band);

            SetText(parts.Code, FichaLayout.FormatCode(d != null ? d.Code : null), onBand);
            SetText(parts.Number, d != null ? FichaLayout.FormatNumber(d.Number) : string.Empty, onBand);
            SetText(parts.Name, d != null ? d.DisplayName : "(sin definición)", FichaLayout.TextColor);
            SetText(parts.Description, d != null ? d.Description : string.Empty, FichaLayout.MutedTextColor);
            float loopSeconds = d != null && d.LoopSeconds > 0f ? d.LoopSeconds : StationRoot.DefaultLoopSeconds;
            ShowLoopSeconds(loopSeconds);
            SetText(parts.Footer, d != null ? FichaLayout.FormatFooter(FichaText.MethodLabel(d.Method), FichaText.DriverLabel(d.Driver)) : string.Empty,
                FichaLayout.MutedTextColor);
            SetText(parts.Titular, FichaLayout.TitularText, FichaLayout.TextColor);
            SetText(parts.Pending, StationPlaceholder.PendingText, FichaLayout.PendingColor);
            if (parts.TitularBadge != null)
            {
                parts.TitularBadge.SetActive(d != null && d.Titular);
            }

            if (parts.PendingBadge != null)
            {
                parts.PendingBadge.SetActive(IsPending);
            }

            _measured = d != null && FichaLayout.HasMeasurement(d.Measured);
            if (d == null)
            {
                _shown = default;
                for (int i = 0; i < FichaLayout.CheckCount; i++)
                {
                    SetCheck(ref _shown, i, TriState.NA);
                }
            }
            else
            {
                _shown = _measured ? d.Measured : d.Declared;
            }

            int labels = CheckCount;
            for (int i = 0; i < labels; i++)
            {
                SetText(parts.CheckLabels[i], FichaText.CheckLabel(i), FichaLayout.TextColor);
            }

            int icons = parts.CheckIcons != null ? parts.CheckIcons.Length : 0;
            if (_iconDrivers == null || _iconDrivers.Length != icons)
            {
                _iconDrivers = new MaterialDriver[icons];
            }

            for (int i = 0; i < icons; i++)
            {
                MeshFilter icon = parts.CheckIcons[i];
                if (icon == null)
                {
                    continue;
                }

                TriState state = FichaLayout.CheckAt(_shown, i);
                Mesh mesh = state == TriState.Yes ? parts.YesMesh : state == TriState.No ? parts.NoMesh : parts.NaMesh;
                if (mesh != null)
                {
                    icon.sharedMesh = mesh;
                }

                ApplyColor(ref _iconDrivers[i], icon.GetComponent<Renderer>(), FichaLayout.CheckColor(state));
            }

            ApplyColor(ref _bandDriver, parts.Band, band);
            ApplyColor(ref _barDriver, parts.BarFill, band);
            SetProgress(_progress);
        }

        /// <summary>Mueve la barra (0..1).</summary>
        public void SetProgress(float progress01)
        {
            float p = float.IsNaN(progress01) ? 0f : Mathf.Clamp01(progress01);
            _progress = p;
            if (parts.BarFillPivot != null)
            {
                Vector3 scale = parts.BarFillPivot.localScale;
                scale.x = p > 0f ? p : 1f;
                parts.BarFillPivot.localScale = scale;
            }

            if (parts.BarFill != null)
            {
                parts.BarFill.enabled = p > 0f;
            }
        }

        protected override void OnBind()
        {
            if (!_applied)
            {
                Apply();
            }

            SetProgress(0f);
            Listen<StationProgressCue>(OnProgress);
        }

        protected override void OnReset()
        {
            SetProgress(0f);
        }

        private void OnProgress(in StationProgressCue cue)
        {
            SetProgress(cue.Loop01);
            if (cue.LoopSeconds > 0f && Mathf.Abs(cue.LoopSeconds - _shownLoopSeconds) > 0.01f)
            {
                ShowLoopSeconds(cue.LoopSeconds);
            }
        }

        private void ShowLoopSeconds(float seconds)
        {
            _shownLoopSeconds = seconds;
            SetText(parts.Loop, FichaLayout.FormatLoop(seconds), FichaLayout.TextColor);
        }

        private static void ApplyColor(ref MaterialDriver driver, Renderer target, Color color)
        {
            if (target == null)
            {
                return;
            }

            if (driver == null)
            {
                driver = new MaterialDriver(target);
            }

            driver.SetColor(BaseColorId, color);
            driver.Apply();
        }

        private static void SetText(TMP_Text target, string value, Color color)
        {
            if (target == null)
            {
                return;
            }

            string text = value ?? string.Empty;
            if (!string.Equals(target.text, text, StringComparison.Ordinal))
            {
                target.text = text;
            }

            target.color = color;
        }

        private static void SetCheck(ref ConsignaChecks checks, int index, TriState value)
        {
            switch (index)
            {
                case 0: checks.VertexDisplacement = value; break;
                case 1: checks.DynamicByCode = value; break;
                case 2: checks.CursadaMethod = value; break;
                case 3: checks.Trigonometry = value; break;
                case 4: checks.VectorOps = value; break;
                case 5: checks.Subgraphs = value; break;
                case 6: checks.StickyNotes = value; break;
                case 7: checks.CleanProperties = value; break;
                case 8: checks.PlayerInteraction = value; break;
                case 9: checks.OwnAssets = value; break;
            }
        }

        private static string TextOf(TMP_Text text)
        {
            return text != null ? text.text ?? string.Empty : string.Empty;
        }
    }
}
