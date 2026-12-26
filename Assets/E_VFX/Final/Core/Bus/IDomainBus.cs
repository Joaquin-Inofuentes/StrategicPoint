// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Bus de dominio de un ámbito: comandos (entradas) y hechos (salidas de los modelos).
    /// La restricción genérica impide publicar un cue acá: es un error de compilación.
    /// Semántica (reglas B1 a B8): ver <see cref="DomainBus"/>.
    /// </summary>
    public interface IDomainBus
    {
        void Publish<T>(in T message) where T : struct, IDomainMessage;
        ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, IDomainMessage;
    }
}
