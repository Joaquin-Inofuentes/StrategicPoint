// VFXFinal · WP-15 · contrato v1
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Controller
{
    /// <summary>
    /// Base de todos los controllers: traducen hechos de dominio en cues. Reglas (anexo B, sección 6):
    /// <list type="bullet">
    /// <item>Un controller por efecto, <c>sealed</c>, que hereda de esta clase y se suscribe en su constructor con
    /// <see cref="On{T}"/>.</item>
    /// <item>No guarda estado de juego; puede guardar estado de presentación (el último valor enviado).</item>
    /// <item>No publica el mismo cue si sus valores normalizados cambiaron menos de 0,01.</item>
    /// <item>Si necesita tiempo, implementa <see cref="ITickable"/> y usa <see cref="Clock"/>.</item>
    /// </list>
    /// </summary>
    public abstract class ControllerBase : IDisposable
    {
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        protected ControllerBase(IDomainBus domain, ICueBus cues, IClock clock, ILog log)
        {
            Domain = domain ?? throw new ArgumentNullException(nameof(domain));
            Cues = cues ?? throw new ArgumentNullException(nameof(cues));
            Clock = clock ?? throw new ArgumentNullException(nameof(clock));
            Log = log ?? throw new ArgumentNullException(nameof(log));
        }

        protected IDomainBus Domain { get; }

        protected ICueBus Cues { get; }

        protected IClock Clock { get; }

        protected ILog Log { get; }

        /// <summary>Se suscribe al bus de dominio y registra la suscripción para liberarla en <see cref="Dispose"/>.</summary>
        protected void On<T>(MessageHandler<T> handler) where T : struct, IDomainMessage
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            if (_disposed)
            {
                throw new ObjectDisposedException(GetType().Name, "No se puede suscribir un controller ya liberado.");
            }

            _subscriptions.Add(Domain.Subscribe(handler));
        }

        /// <summary>Libera todas las suscripciones (en orden inverso) y después llama a <see cref="OnDispose"/>. Idempotente.</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            OnDispose();
        }

        /// <summary>Gancho opcional para liberar recursos propios; se llama una sola vez, con las suscripciones ya liberadas.</summary>
        protected virtual void OnDispose()
        {
        }
    }
}
