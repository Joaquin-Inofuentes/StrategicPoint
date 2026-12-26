// VFXFinal · WP-26 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Devuelve el texto en español tal cual (el showcase, el escenario de prueba y las pruebas no traducen).</summary>
    public sealed class PassThroughTextProvider : ITextProvider
    {
        public event Action Changed;

        public string Text(string spanish)
        {
            return spanish;
        }

        /// <summary>Avisa un cambio de idioma (para probar que la vista se rearma).</summary>
        public void RaiseChanged()
        {
            Changed?.Invoke();
        }
    }
}
