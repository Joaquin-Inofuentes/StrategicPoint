// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Suscripción a un bus. <see cref="System.IDisposable.Dispose"/> la da de baja y es idempotente
    /// (regla B8): llamarlo más de una vez no hace nada.
    /// </summary>
    public interface ISubscription : System.IDisposable
    {
        /// <summary>true hasta que se llama a Dispose.</summary>
        bool IsActive { get; }
    }
}
