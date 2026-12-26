// VFXFinal · WP-28 · efectos de cursada (U-03)
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Cursada.Controller
{
    /// <summary>Salida de una pasada de cursada hacia el renderer. La implementa la vista URP o un doble de prueba.</summary>
    public interface ICursadaPassOutput
    {
        /// <summary>Muestra u oculta la pasada con esa intensidad (0..1).</summary>
        void Apply(CursadaPass pass, bool visible, float amount01);
    }
}
