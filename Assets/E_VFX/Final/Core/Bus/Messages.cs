// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>Raíz de todos los mensajes. Todo mensaje es un <c>readonly struct</c> (lo verifica un test).</summary>
    public interface IMessage { }

    /// <summary>Mensaje del bus de dominio: un comando o un hecho de juego.</summary>
    public interface IDomainMessage : IMessage { }

    /// <summary>Pedido al dominio: "que pase X". Lo publican los escenarios (Fase 1) o los adaptadores (Fase 2).</summary>
    public interface IDomainCommand : IDomainMessage { }

    /// <summary>Hecho del dominio: "pasó X". Lo publican los modelos; lo escuchan los controllers.</summary>
    public interface IDomainEvent : IDomainMessage { }

    /// <summary>Orden de presentación (controller a vista). Lleva datos listos para dibujar, nunca reglas de juego.</summary>
    public interface ICue : IMessage { }

    /// <summary>
    /// Firma de los handlers de los buses. El mensaje llega por referencia de sólo lectura (<c>in</c>):
    /// no se copia ni se encajona.
    /// </summary>
    public delegate void MessageHandler<T>(in T message) where T : struct, IMessage;
}
