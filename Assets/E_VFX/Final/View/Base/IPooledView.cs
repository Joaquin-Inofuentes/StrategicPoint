// VFXFinal · WP-14 · contrato v1
namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Vista que vive en un pool (anexo B, 7.1; plan, 4.5). Ciclo: Prewarmed -> (Rent) Rented -> (terminó o venció
    /// <c>MaxLifetimeSeconds</c>) Finishing -> (Return) Prewarmed.
    /// </summary>
    public interface IPooledView
    {
        /// <summary>Se llama al alquilarla, ya activa y en su posición: arrancar el efecto acá.</summary>
        void OnRent();

        /// <summary>
        /// true cuando el efecto terminó (por tiempo del <c>IClock</c> o por partículas vivas en cero). El pool la
        /// consulta en cada Tick y, si es true, la devuelve.
        /// </summary>
        bool IsFinished { get; }

        /// <summary>
        /// Se llama al devolverla, antes de desactivarla: cortar emisión y volver al estado inicial. En el cierre del
        /// ámbito puede llegar con la vista ya desenlazada: no usar <c>Context</c> acá.
        /// </summary>
        void OnReturn();
    }
}
