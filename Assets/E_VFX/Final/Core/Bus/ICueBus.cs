// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Bus de cues de un ámbito: órdenes de presentación de los controllers a las vistas.
    /// La restricción genérica impide publicar un hecho de dominio acá: es un error de compilación.
    /// Semántica (reglas B1 a B8): ver <see cref="CueBus"/>.
    /// </summary>
    public interface ICueBus
    {
        void Publish<T>(in T cue) where T : struct, ICue;
        ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, ICue;
    }
}
