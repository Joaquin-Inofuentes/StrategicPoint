// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Controller del panel "EFECTOS VFX". Escucha a la vista, cambia los ajustes por <see cref="IOptionsSettings"/> y
    /// vuelve a pintar las filas. No conoce Unity más que por <see cref="OptionRowState"/> (que lleva un color).
    /// Todo cambio se aplica en el momento (el servicio de ajustes publica el cue y guarda con retardo). Se usa desde el
    /// hilo principal y se libera con <see cref="Dispose"/>.
    /// </summary>
    public sealed class OptionsPanelController : IDisposable
    {
        private readonly IOptionsPanelView _view;
        private readonly IOptionsSettings _settings;
        private readonly OptionsPanelModel _model;
        private readonly OptionsPage[] _pages;
        private readonly IEffectPreview _preview;
        private readonly ITextProvider _text;
        private readonly Dictionary<string, OptionRow> _rows;
        private bool _disposed;

        public OptionsPanelController(
            IOptionsPanelView view, IOptionsSettings settings, OptionsPage[] pages, IEffectPreview preview, ITextProvider text)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _pages = pages ?? throw new ArgumentNullException(nameof(pages));
            _preview = preview ?? new NullEffectPreview();
            _text = text ?? throw new ArgumentNullException(nameof(text));
            _model = new OptionsPanelModel(pages.Length);
            _rows = new Dictionary<string, OptionRow>();
            for (int p = 0; p < pages.Length; p++)
            {
                for (int r = 0; r < pages[p].Rows.Count; r++)
                {
                    _rows[pages[p].Rows[r].Id] = pages[p].Rows[r];
                }
            }

            _view.ToggleChanged += OnToggleChanged;
            _view.SliderChanged += OnSliderChanged;
            _view.ChoiceStepped += OnChoiceStepped;
            _view.ActionInvoked += OnActionInvoked;
            _view.PageSelected += OnPageSelected;
            _view.PageStepRequested += OnPageStepRequested;
            _view.CloseRequested += OnCloseRequested;
            _view.ConfirmAccepted += OnConfirmAccepted;
            _view.ConfirmCancelled += OnConfirmCancelled;
            _settings.Changed += OnSettingsChanged;
            _text.Changed += OnTextChanged;
            _view.Build(_pages, _text);
            _view.SetOpen(false);
        }

        /// <summary>Cambia entre abierto y cerrado (la tecla F6 y el botón de la pausa).</summary>
        public event Action<bool> OpenChanged;

        public bool IsOpen => _model.IsOpen;

        public int PageIndex => _model.PageIndex;

        public string PendingConfirm => _model.PendingConfirm;

        public string Status => _model.Status;

        public void Open()
        {
            if (_disposed || !_model.Open())
            {
                return;
            }

            _view.SetOpen(true);
            _view.ShowPage(_model.PageIndex);
            Refresh();
            _view.SetStatus(string.Empty);
            OpenChanged?.Invoke(true);
        }

        public void Close()
        {
            if (_disposed || !_model.Close())
            {
                return;
            }

            _view.HideConfirm();
            _view.SetStatus(string.Empty);
            _view.SetOpen(false);
            OpenChanged?.Invoke(false);
        }

        public void Toggle()
        {
            if (_model.IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        /// <summary>Pestaña siguiente (+1) o anterior (-1).</summary>
        public void StepPage(int delta)
        {
            if (_disposed || !_model.IsOpen)
            {
                return;
            }

            int before = _model.PageIndex;
            _model.StepPage(delta);
            AfterPageChange(before);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _view.ToggleChanged -= OnToggleChanged;
            _view.SliderChanged -= OnSliderChanged;
            _view.ChoiceStepped -= OnChoiceStepped;
            _view.ActionInvoked -= OnActionInvoked;
            _view.PageSelected -= OnPageSelected;
            _view.PageStepRequested -= OnPageStepRequested;
            _view.CloseRequested -= OnCloseRequested;
            _view.ConfirmAccepted -= OnConfirmAccepted;
            _view.ConfirmCancelled -= OnConfirmCancelled;
            _settings.Changed -= OnSettingsChanged;
            _text.Changed -= OnTextChanged;
        }

        // ---- Eventos de la vista ---------------------------------------------------------------------------------

        private void OnToggleChanged(string id, bool value)
        {
            if (!_rows.TryGetValue(id, out OptionRow row) || (row.Kind != OptionRowKind.Toggle && row.Kind != OptionRowKind.Effect))
            {
                return;
            }

            _settings.SetBool(id, value);
            if (row.Kind == OptionRowKind.Effect)
            {
                Say(!value && row.WarnWhenDisabled
                    ? string.Format(T("Apagado: {0}. Parte de lo que pasa en el juego dejará de verse."), T(row.Label))
                    : string.Empty);
            }

            RefreshRow(row);
        }

        private void OnSliderChanged(string id, float value)
        {
            if (!_rows.TryGetValue(id, out OptionRow row) || (row.Kind != OptionRowKind.Slider && row.Kind != OptionRowKind.Effect))
            {
                return;
            }

            _settings.SetFloat(id, Snap(row, value));
            RefreshRow(row);
        }

        private void OnChoiceStepped(string id, int delta)
        {
            if (!_rows.TryGetValue(id, out OptionRow row) || row.Kind != OptionRowKind.Choice)
            {
                return;
            }

            int count = row.Choices.Length;
            int current = _settings.GetChoice(id);
            int next = current < 0 ? (delta >= 0 ? 0 : count - 1) : ((current + delta) % count + count) % count;
            _settings.SetChoice(id, next);
            RefreshRow(row);
        }

        private void OnActionInvoked(string id)
        {
            if (OptionRowIds.TryEffectTest(id, out string testCode))
            {
                RunPreview(testCode);
                return;
            }

            if (OptionRowIds.TryEffectReset(id, out string _))
            {
                _settings.Invoke(id);
                Say(string.Empty);
                return;
            }

            if (!_rows.TryGetValue(id, out OptionRow row) || row.Kind != OptionRowKind.Action)
            {
                return;
            }

            if (NeedsConfirm(id))
            {
                _model.AskConfirm(id);
                _view.ShowConfirm(T(ConfirmQuestion(id)), T("Sí, borrar"), T("Cancelar"));
                return;
            }

            _settings.Invoke(id);
            Say(T("Listo."));
        }

        private void OnConfirmAccepted()
        {
            string id = _model.PendingConfirm;
            _model.ClearConfirm();
            _view.HideConfirm();
            if (id == null)
            {
                return;
            }

            _settings.Invoke(id);
            Say(T("Listo."));
        }

        private void OnConfirmCancelled()
        {
            _model.ClearConfirm();
            _view.HideConfirm();
        }

        private void OnPageSelected(int index)
        {
            int before = _model.PageIndex;
            if (_model.SelectPage(index))
            {
                AfterPageChange(before);
            }
        }

        private void OnPageStepRequested(int delta)
        {
            StepPage(delta);
        }

        private void OnCloseRequested()
        {
            if (_model.PendingConfirm != null)
            {
                OnConfirmCancelled();
                return;
            }

            Close();
        }

        private void OnSettingsChanged()
        {
            if (_model.IsOpen)
            {
                Refresh();
            }
        }

        private void OnTextChanged()
        {
            _view.Build(_pages, _text);
            _view.SetOpen(_model.IsOpen);
            if (_model.IsOpen)
            {
                _view.ShowPage(_model.PageIndex);
                Refresh();
            }
        }

        // ---- Internos --------------------------------------------------------------------------------------------

        private void AfterPageChange(int before)
        {
            if (before == _model.PageIndex)
            {
                return;
            }

            _view.HideConfirm();
            _view.ShowPage(_model.PageIndex);
            Refresh();
        }

        private void RunPreview(string code)
        {
            if (!_settings.GetBool(OptionRowIds.Integration))
            {
                Say(T("Los efectos VFX están apagados (pestaña GENERAL)."));
                return;
            }

            if (!_settings.GetBool(OptionRowIds.Effect(code)))
            {
                Say(T("Encendé el efecto para probarlo."));
                return;
            }

            Say(_preview.Preview(code) == PreviewResult.Fired ? T("Probando.") : T("Este efecto se ve sólo jugando."));
        }

        private static bool NeedsConfirm(string id)
        {
            return id == OptionRowIds.AchievementsReset || id == OptionRowIds.ResetAll;
        }

        private static string ConfirmQuestion(string id)
        {
            return id == OptionRowIds.AchievementsReset
                ? "¿Borrar los doce logros? No se puede deshacer."
                : "¿Volver todo a los valores de fábrica? Los logros se conservan.";
        }

        private static float Snap(OptionRow row, float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return row.Min;
            }

            float steps = (float)Math.Round((value - row.Min) / row.Step);
            float snapped = row.Min + steps * row.Step;
            return snapped < row.Min ? row.Min : (snapped > row.Max ? row.Max : snapped);
        }

        private void Refresh()
        {
            IReadOnlyList<OptionRow> rows = _pages[_model.PageIndex].Rows;
            for (int i = 0; i < rows.Count; i++)
            {
                RefreshRow(rows[i]);
            }
        }

        private void RefreshRow(OptionRow row)
        {
            if (row.Kind == OptionRowKind.Header || row.Kind == OptionRowKind.Action)
            {
                return;
            }

            OptionRowState state = StateOf(row);
            _view.SetRow(in state);
        }

        /// <summary>Lo que muestra la fila ahora (público para las pruebas).</summary>
        public OptionRowState StateOf(OptionRow row)
        {
            var state = new OptionRowState
            {
                Id = row.Id,
                Interactable = true,
                ValueText = string.Empty,
                ChoiceText = string.Empty,
                Note = string.Empty,
                ChoiceIndex = -1,
            };

            switch (row.Kind)
            {
                case OptionRowKind.Toggle:
                    state.IsOn = _settings.GetBool(row.Id);
                    break;
                case OptionRowKind.Slider:
                    state.Value = _settings.GetFloat(row.Id);
                    state.ValueText = SliderFormatter.Format(row.Format, state.Value);
                    break;
                case OptionRowKind.Choice:
                    state.ChoiceIndex = _settings.GetChoice(row.Id);
                    state.ChoiceText = state.ChoiceIndex >= 0 && state.ChoiceIndex < row.Choices.Length
                        ? T(row.Choices[state.ChoiceIndex])
                        : T("Propio");
                    if (row.HasSwatch)
                    {
                        state.Swatch = _settings.GetSwatch(row.Id);
                    }

                    break;
                case OptionRowKind.Info:
                    state.IsOn = _settings.GetBool(row.Id);
                    state.ValueText = state.IsOn ? T("Desbloqueado") : T("Bloqueado");
                    break;
                case OptionRowKind.Effect:
                    state.IsOn = _settings.GetBool(row.Id);
                    state.Value = _settings.GetFloat(row.Id);
                    state.ValueText = SliderFormatter.Format(row.Format, state.Value);
                    state.Interactable = state.IsOn;
                    state.CanPreview = _preview.CanPreview(row.EffectCode);
                    state.Note = _settings.IsCapped(row.EffectCode) ? T("Limitado por «Reducir destellos»") : string.Empty;
                    break;
            }

            return state;
        }

        private void Say(string text)
        {
            _model.SetStatus(text);
            _view.SetStatus(text);
        }

        private string T(string spanish)
        {
            return _text.Text(spanish);
        }
    }
}
