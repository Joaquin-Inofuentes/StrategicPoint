// VFXFinal · WP-14 · contrato v1
using System.Collections.Generic;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Registro local del ámbito: permite que una vista "de conjunto" (ej. OutlineRigView) conozca a las vistas "de
    /// objeto" (ej. OutlineTargetView) sin búsquedas globales. Vive y muere con el ámbito.
    /// La clave es el tipo <typeparamref name="T"/> con el que se registra (exacto: registrar como
    /// <c>Register&lt;IFoo&gt;(x)</c> y pedir <c>All&lt;IFoo&gt;()</c>).
    /// </summary>
    public interface IViewRegistry
    {
        /// <summary>Agrega el elemento (registrar dos veces el mismo no lo duplica).</summary>
        void Register<T>(T item) where T : class;

        /// <summary>Quita el elemento (si no estaba, no hace nada).</summary>
        void Unregister<T>(T item) where T : class;

        /// <summary>Los registrados con ese tipo, en orden de alta. Lista viva: no guardarla para iterar mientras se registra.</summary>
        IReadOnlyList<T> All<T>() where T : class;
    }
}
