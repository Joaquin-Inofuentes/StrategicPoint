// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Game.UI;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Vista falsa: guarda lo que el controller le pide y deja disparar lo que haría el jugador.</summary>
    internal sealed class FakeOptionsView : IOptionsPanelView
    {
        public int BuildCount;
        public IReadOnlyList<OptionsPage> Pages;
        public bool Open;
        public int Page = -1;
        public int SetRowCalls;
        public readonly Dictionary<string, OptionRowState> Rows = new Dictionary<string, OptionRowState>();
        public string Status = string.Empty;
        public bool ConfirmShown;
        public string ConfirmQuestion;
        public int HideConfirmCalls;

        public event Action<string, bool> ToggleChanged;

        public event Action<string, float> SliderChanged;

        public event Action<string, int> ChoiceStepped;

        public event Action<string> ActionInvoked;

        public event Action<int> PageSelected;

        public event Action<int> PageStepRequested;

        public event Action CloseRequested;

        public event Action ConfirmAccepted;

        public event Action ConfirmCancelled;

        public void Build(IReadOnlyList<OptionsPage> pages, ITextProvider text)
        {
            BuildCount++;
            Pages = pages;
            Rows.Clear();
        }

        public void SetOpen(bool open)
        {
            Open = open;
        }

        public void ShowPage(int index)
        {
            Page = index;
        }

        public void SetRow(in OptionRowState state)
        {
            SetRowCalls++;
            Rows[state.Id] = state;
        }

        public void SetStatus(string text)
        {
            Status = text;
        }

        public void ShowConfirm(string question, string yes, string no)
        {
            ConfirmShown = true;
            ConfirmQuestion = question;
        }

        public void HideConfirm()
        {
            HideConfirmCalls++;
            ConfirmShown = false;
        }

        public void RaiseToggle(string id, bool value)
        {
            ToggleChanged?.Invoke(id, value);
        }

        public void RaiseSlider(string id, float value)
        {
            SliderChanged?.Invoke(id, value);
        }

        public void RaiseChoice(string id, int delta)
        {
            ChoiceStepped?.Invoke(id, delta);
        }

        public void RaiseAction(string id)
        {
            ActionInvoked?.Invoke(id);
        }

        public void RaisePage(int index)
        {
            PageSelected?.Invoke(index);
        }

        public void RaisePageStep(int delta)
        {
            PageStepRequested?.Invoke(delta);
        }

        public void RaiseClose()
        {
            CloseRequested?.Invoke();
        }

        public void RaiseConfirmAccepted()
        {
            ConfirmAccepted?.Invoke();
        }

        public void RaiseConfirmCancelled()
        {
            ConfirmCancelled?.Invoke();
        }
    }

    /// <summary>Pruebas de efecto falsas: registra qué se pidió probar.</summary>
    internal sealed class FakeEffectPreview : IEffectPreview
    {
        public readonly HashSet<string> Available = new HashSet<string>();
        public readonly List<string> Fired = new List<string>();
        public PreviewResult Result = PreviewResult.Fired;

        public bool CanPreview(string effectCode)
        {
            return Available.Contains(effectCode);
        }

        public PreviewResult Preview(string effectCode)
        {
            Fired.Add(effectCode);
            return Result;
        }
    }
}
