// VFXFinal · WP-10 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Textos para mostrar (panel de opciones, carteles de logro). La clave es el texto en español, igual que en el
    /// juego (<c>SP.Core.Loc.T</c>); si no hay traducción devuelve el mismo texto. En el juego lo implementa
    /// <c>Integration/SP/UI/SpTextProvider</c>; en el showcase y en las pruebas, uno que devuelve la clave.
    /// </summary>
    public interface ITextProvider
    {
        /// <summary>El texto en el idioma actual; <paramref name="spanish"/> si no hay entrada.</summary>
        string Text(string spanish);

        /// <summary>Cambió el idioma. Quien se suscribe se desuscribe al liberarse.</summary>
        event Action Changed;
    }
}
