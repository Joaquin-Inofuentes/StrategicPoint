// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Lo que el controller le pide a la vista y lo que la vista le avisa. La vista no conoce ajustes ni servicios: sólo
    /// pinta lo que recibe y avisa lo que toca el jugador (ratón, teclado o mando).
    /// </summary>
    public interface IOptionsPanelView
    {
        /// <summary>El jugador cambió un interruptor (fila Toggle o Effect).</summary>
        event Action<string, bool> ToggleChanged;

        /// <summary>El jugador movió un deslizador; el valor es real (no la posición). Filas Slider y Effect.</summary>
        event Action<string, float> SliderChanged;

        /// <summary>El jugador recorrió una lista: +1 siguiente, -1 anterior.</summary>
        event Action<string, int> ChoiceStepped;

        /// <summary>Botón: una acción, "fx.CODE.test" o "fx.CODE.reset".</summary>
        event Action<string> ActionInvoked;

        /// <summary>Se tocó una pestaña.</summary>
        event Action<int> PageSelected;

        /// <summary>Hombro del mando o PageUp/PageDown: -1 anterior, +1 siguiente.</summary>
        event Action<int> PageStepRequested;

        /// <summary>Botón cerrar, Esc o B del mando.</summary>
        event Action CloseRequested;

        event Action ConfirmAccepted;

        event Action ConfirmCancelled;

        /// <summary>Arma (o rearma, por ejemplo al cambiar el idioma) todas las pestañas y filas.</summary>
        void Build(IReadOnlyList<OptionsPage> pages, ITextProvider text);

        void SetOpen(bool open);

        void ShowPage(int index);

        /// <summary>Pinta el estado de una fila sin disparar los eventos de arriba.</summary>
        void SetRow(in OptionRowState state);

        void SetStatus(string text);

        void ShowConfirm(string question, string yes, string no);

        void HideConfirm();
    }
}
