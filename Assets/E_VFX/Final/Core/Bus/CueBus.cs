// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Bus de cues de un ámbito: lo escriben los controllers y lo escuchan las vistas.
    /// Misma semántica que <see cref="DomainBus"/> (reglas B1 a B8 del anexo B, 2.1); comparten la implementación.
    /// </summary>
    public sealed class CueBus : ICueBus, IBusDiagnostics
    {
        private readonly MessageBusCore _core;

        public CueBus(ILog log)
        {
            _core = new MessageBusCore("CueBus", log);
        }

        public int SubscriptionCount => _core.SubscriptionCount;

        public long PublishedCount => _core.PublishedCount;

        public event System.Action<System.Type> Published
        {
            add => _core.Published += value;
            remove => _core.Published -= value;
        }

        public void Publish<T>(in T cue) where T : struct, ICue
        {
            _core.Publish(in cue);
        }

        public ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, ICue
        {
            return _core.Subscribe(handler);
        }
    }
}
