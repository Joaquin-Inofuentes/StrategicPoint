// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Bus de dominio de un ámbito (uno por estación del showcase o por escena de juego; nunca global).
    /// Reglas B1 a B8 del anexo B, 2.1:
    /// entrega síncrona en orden de suscripción; sin reentrancia (lo publicado durante un despacho se encola y se
    /// entrega al terminar, en orden); tope de 256 mensajes encadenados por publicación raíz; una excepción en un
    /// handler se registra y no corta a los demás; suscribirse o desuscribirse durante un despacho rige desde el
    /// próximo mensaje; <c>Publish</c> no asigna memoria en régimen; un solo hilo (el que lo creó); la baja de una
    /// suscripción es idempotente.
    /// </summary>
    public sealed class DomainBus : IDomainBus, IBusDiagnostics
    {
        private readonly MessageBusCore _core;

        public DomainBus(ILog log)
        {
            _core = new MessageBusCore("DomainBus", log);
        }

        public int SubscriptionCount => _core.SubscriptionCount;

        public long PublishedCount => _core.PublishedCount;

        public event System.Action<System.Type> Published
        {
            add => _core.Published += value;
            remove => _core.Published -= value;
        }

        public void Publish<T>(in T message) where T : struct, IDomainMessage
        {
            _core.Publish(in message);
        }

        public ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, IDomainMessage
        {
            return _core.Subscribe(handler);
        }
    }
}
