// VFXFinal · WP-26 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>
    /// Textos del panel con el traductor del juego: la clave es el texto en español y, si el juego no tiene la entrada,
    /// se muestra en español. Avisa cuando el jugador cambia de idioma.
    /// </summary>
    public sealed class SpTextProvider : ITextProvider, IDisposable
    {
        private bool _subscribed;

        public SpTextProvider()
        {
            global::SP.Core.Loc.Cambio += OnLanguageChanged;
            _subscribed = true;
        }

        public event Action Changed;

        public string Text(string spanish)
        {
            return string.IsNullOrEmpty(spanish) ? string.Empty : global::SP.Core.Loc.T(spanish);
        }

        public void Dispose()
        {
            if (_subscribed)
            {
                global::SP.Core.Loc.Cambio -= OnLanguageChanged;
                _subscribed = false;
            }
        }

        private void OnLanguageChanged()
        {
            Changed?.Invoke();
        }
    }
}
