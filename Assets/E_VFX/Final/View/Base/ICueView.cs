// VFXFinal · WP-14 · contrato v1
namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Algo que <see cref="ViewScope"/> enlaza con el contexto del ámbito. Casi siempre se implementa heredando de
    /// <see cref="CueViewBehaviour"/>, que ya resuelve suscripciones, <c>ResetCue</c> y la baja.
    /// </summary>
    public interface ICueView
    {
        /// <summary>Recibe el contexto y empieza a escuchar. Enlazar una vista ya enlazada la vuelve a enlazar.</summary>
        void Bind(in ViewContext context);

        /// <summary>Deja de escuchar y suelta el contexto. Idempotente.</summary>
        void Unbind();
    }
}
