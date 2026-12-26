// VFXFinal · WP-10 · contrato v1
using System;
using System.Collections.Generic;
using System.Threading;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Implementación compartida de <see cref="DomainBus"/> y <see cref="CueBus"/>. Cumple las reglas B1 a B8
    /// del anexo B (sección 2.1):
    /// <list type="bullet">
    /// <item>B1: entrega síncrona, en orden de suscripción.</item>
    /// <item>B2: publicar dentro de un handler no reentra; el mensaje se encola y se entrega al terminar el
    /// despacho en curso, en orden de publicación.</item>
    /// <item>B3: como máximo <see cref="MaxChainedPerRoot"/> mensajes encadenados por publicación raíz; después,
    /// un <c>ILog.Error</c> y se descarta el resto.</item>
    /// <item>B4: la excepción de un handler se registra con <c>ILog.Error</c> y no corta la entrega a los demás.</item>
    /// <item>B5: suscribirse o desuscribirse durante un despacho es seguro; rige desde el próximo mensaje
    /// (cada despacho recorre una foto del arreglo de handlers; los arreglos se reemplazan, no se modifican).</item>
    /// <item>B6: <c>Publish</c> no asigna memoria en régimen: un canal por tipo con su arreglo de handlers y su
    /// cola circular; el índice de tipo es un diccionario de la instancia.</item>
    /// <item>B7: un solo hilo; publicar o suscribirse desde otro hilo lanza <see cref="InvalidOperationException"/>.</item>
    /// <item>B8: <c>Dispose</c> de la suscripción es idempotente.</item>
    /// </list>
    /// </summary>
    internal sealed class MessageBusCore
    {
        /// <summary>Tope de mensajes encadenados (publicados durante un despacho) por cada publicación raíz (B3).</summary>
        internal const int MaxChainedPerRoot = 256;

        private const int InitialPendingCapacity = 16;   // potencia de 2: la cola circular usa máscara

        private readonly string _name;
        private readonly ILog _log;
        private readonly Thread _ownerThread;

        // Índice de tipo DENTRO de la instancia (B6): nada de estado estático mutable.
        private readonly Dictionary<Type, ChannelBase> _channels = new Dictionary<Type, ChannelBase>();

        // Cola de despacho: qué canal tiene el próximo mensaje pendiente (el mensaje vive en la cola tipada del canal).
        private ChannelBase[] _pending = new ChannelBase[InitialPendingCapacity];
        private int _pendingHead;
        private int _pendingCount;

        private bool _dispatching;
        private int _chainedInRoot;
        private bool _overflowReported;

        private int _subscriptionCount;
        private long _publishedCount;

        internal MessageBusCore(string name, ILog log)
        {
            _name = name;
            _log = log ?? throw new ArgumentNullException(nameof(log));
            _ownerThread = Thread.CurrentThread;
        }

        internal int SubscriptionCount => _subscriptionCount;

        internal long PublishedCount => _publishedCount;

        internal event Action<Type> Published;

        internal void Publish<T>(in T message) where T : struct, IMessage
        {
            EnsureOwnerThread();
            Channel<T> channel = GetOrCreateChannel<T>();

            if (_dispatching)
            {
                // B2: sin reentrancia; se entrega cuando termine el despacho en curso.
                Enqueue(channel, in message);
                return;
            }

            // Publicación raíz. Se copia el mensaje: los handlers ven una foto estable aunque el llamador
            // reasigne la variable que pasó por "in".
            T root = message;
            _dispatching = true;
            _chainedInRoot = 0;
            _overflowReported = false;
            try
            {
                channel.Dispatch(in root);
                while (_pendingCount > 0)
                {
                    ChannelBase next = _pending[_pendingHead];
                    _pending[_pendingHead] = null;
                    _pendingHead = (_pendingHead + 1) & (_pending.Length - 1);
                    _pendingCount--;
                    next.DispatchNext();
                }
            }
            finally
            {
                // Sólo queda algo pendiente si se escapó una excepción (por ejemplo, del propio ILog).
                if (_pendingCount > 0)
                {
                    DropPending();
                }

                _pendingHead = 0;
                _dispatching = false;
            }
        }

        internal ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, IMessage
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            EnsureOwnerThread();
            return GetOrCreateChannel<T>().Add(handler);
        }

        private Channel<T> GetOrCreateChannel<T>() where T : struct, IMessage
        {
            Type key = TypeKey<T>.Value;
            if (_channels.TryGetValue(key, out ChannelBase existing))
            {
                return (Channel<T>)existing;
            }

            var created = new Channel<T>(this);
            _channels.Add(key, created);
            return created;
        }

        private void Enqueue<T>(Channel<T> channel, in T message) where T : struct, IMessage
        {
            if (_chainedInRoot >= MaxChainedPerRoot)
            {
                // B3: protección contra bucles. Un solo error por publicación raíz; el resto se descarta en silencio.
                if (!_overflowReported)
                {
                    _overflowReported = true;
                    _log.Error(_name + ": se superó el tope de " + MaxChainedPerRoot
                        + " mensajes encadenados en una sola publicación raíz. Se descarta " + typeof(T).Name
                        + " y todo lo que se publique hasta que termine este despacho (¿hay un bucle entre handlers?).");
                }

                return;
            }

            _chainedInRoot++;
            channel.Enqueue(in message);

            if (_pendingCount == _pending.Length)
            {
                GrowPending();
            }

            _pending[(_pendingHead + _pendingCount) & (_pending.Length - 1)] = channel;
            _pendingCount++;
        }

        private void GrowPending()
        {
            var bigger = new ChannelBase[_pending.Length * 2];
            for (int i = 0; i < _pendingCount; i++)
            {
                bigger[i] = _pending[(_pendingHead + i) & (_pending.Length - 1)];
            }

            _pending = bigger;
            _pendingHead = 0;
        }

        private void DropPending()
        {
            while (_pendingCount > 0)
            {
                _pending[_pendingHead].ClearQueue();
                _pending[_pendingHead] = null;
                _pendingHead = (_pendingHead + 1) & (_pending.Length - 1);
                _pendingCount--;
            }
        }

        private void OnDispatching(Type messageType)
        {
            _publishedCount++;
            Action<Type> listeners = Published;
            if (listeners == null)
            {
                return;
            }

            try
            {
                listeners(messageType);
            }
            catch (Exception exception)
            {
                _log.Error(_name + ": un oyente de Published lanzó una excepción con " + messageType.Name + ". " + exception);
            }
        }

        private void ReportHandlerException(Type messageType, Exception exception)
        {
            // B4: se registra y se sigue con los demás handlers.
            _log.Error(_name + ": un handler de " + messageType.Name + " lanzó una excepción; se sigue con los demás. " + exception);
        }

        private void EnsureOwnerThread()
        {
            if (!ReferenceEquals(Thread.CurrentThread, _ownerThread))
            {
                ThrowWrongThread();
            }
        }

        private void ThrowWrongThread()
        {
            // B7: se verifica siempre (no sólo en editor), porque Core no ve UNITY_EDITOR de forma fiable.
            throw new InvalidOperationException(_name + ": se usó desde el hilo " + Thread.CurrentThread.ManagedThreadId
                + " pero pertenece al hilo " + _ownerThread.ManagedThreadId + ". El bus es de un solo hilo.");
        }

        /// <summary>Clave de tipo cacheada en un genérico estático de sólo lectura (no es estado global mutable).</summary>
        private static class TypeKey<T>
        {
            internal static readonly Type Value = typeof(T);
        }

        private abstract class ChannelBase
        {
            internal abstract void DispatchNext();

            internal abstract void ClearQueue();
        }

        private sealed class Channel<T> : ChannelBase where T : struct, IMessage
        {
            private readonly MessageBusCore _owner;
            private Subscription<T>[] _subscriptions = Array.Empty<Subscription<T>>();
            private T[] _queue = Array.Empty<T>();
            private int _queueHead;
            private int _queueCount;

            internal Channel(MessageBusCore owner)
            {
                _owner = owner;
            }

            internal Subscription<T> Add(MessageHandler<T> handler)
            {
                var subscription = new Subscription<T>(this, handler);
                Subscription<T>[] current = _subscriptions;
                var next = new Subscription<T>[current.Length + 1];
                Array.Copy(current, next, current.Length);
                next[current.Length] = subscription;
                _subscriptions = next;   // B5: el despacho en curso sigue con su foto
                _owner._subscriptionCount++;
                return subscription;
            }

            internal void Remove(Subscription<T> subscription)
            {
                Subscription<T>[] current = _subscriptions;
                int index = Array.IndexOf(current, subscription);
                if (index < 0)
                {
                    return;
                }

                Subscription<T>[] next;
                if (current.Length == 1)
                {
                    next = Array.Empty<Subscription<T>>();
                }
                else
                {
                    next = new Subscription<T>[current.Length - 1];
                    Array.Copy(current, 0, next, 0, index);
                    Array.Copy(current, index + 1, next, index, current.Length - index - 1);
                }

                _subscriptions = next;   // B5
                _owner._subscriptionCount--;
            }

            internal void Dispatch(in T message)
            {
                _owner.OnDispatching(TypeKey<T>.Value);
                Subscription<T>[] snapshot = _subscriptions;
                for (int i = 0; i < snapshot.Length; i++)
                {
                    try
                    {
                        snapshot[i].Handler(in message);
                    }
                    catch (Exception exception)
                    {
                        _owner.ReportHandlerException(TypeKey<T>.Value, exception);
                    }
                }
            }

            internal void Enqueue(in T message)
            {
                if (_queueCount == _queue.Length)
                {
                    GrowQueue();
                }

                _queue[(_queueHead + _queueCount) & (_queue.Length - 1)] = message;
                _queueCount++;
            }

            internal override void DispatchNext()
            {
                T message = _queue[_queueHead];
                _queue[_queueHead] = default;
                _queueHead = (_queueHead + 1) & (_queue.Length - 1);
                _queueCount--;
                Dispatch(in message);
            }

            internal override void ClearQueue()
            {
                if (_queue.Length > 0)
                {
                    Array.Clear(_queue, 0, _queue.Length);
                }

                _queueHead = 0;
                _queueCount = 0;
            }

            private void GrowQueue()
            {
                var bigger = new T[_queue.Length == 0 ? 4 : _queue.Length * 2];
                for (int i = 0; i < _queueCount; i++)
                {
                    bigger[i] = _queue[(_queueHead + i) & (_queue.Length - 1)];
                }

                _queue = bigger;
                _queueHead = 0;
            }
        }

        private sealed class Subscription<T> : ISubscription where T : struct, IMessage
        {
            internal readonly MessageHandler<T> Handler;
            private Channel<T> _channel;

            internal Subscription(Channel<T> channel, MessageHandler<T> handler)
            {
                _channel = channel;
                Handler = handler;
            }

            public bool IsActive => _channel != null;

            public void Dispose()
            {
                // B8: idempotente.
                Channel<T> channel = _channel;
                if (channel == null)
                {
                    return;
                }

                _channel = null;
                channel.Remove(this);
            }
        }
    }
}
