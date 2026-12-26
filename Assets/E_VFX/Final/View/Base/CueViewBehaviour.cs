// VFXFinal · WP-14 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Base de todas las vistas (anexo B, 7.1; plan, 6.1).
    /// <list type="bullet">
    /// <item><see cref="Bind"/> guarda el contexto, llama a <see cref="OnBind"/> y escucha <see cref="ResetCue"/>
    /// (que llama a <see cref="OnReset"/>). Si la vista ya estaba enlazada, primero se desenlaza.</item>
    /// <item><see cref="Unbind"/> libera TODAS las suscripciones hechas con <see cref="Listen{T}"/> y después llama a
    /// <see cref="OnUnbind"/> (con el contexto todavía disponible). Idempotente.</item>
    /// <item>Una vista inactiva también se enlaza: no anima, pero escucha <c>ResetCue</c> y sus cues.</item>
    /// <item>Si la vista tiene <c>Update</c>, tiene que volver temprano con <c>if (!IsBound) return;</c> y medir el
    /// tiempo con <c>Context.Clock</c>.</item>
    /// <item>Si se destruye enlazada, se desenlaza sola (<see cref="OnDestroy"/>). Quien lo sobreescriba tiene que
    /// llamar a <c>base.OnDestroy()</c>.</item>
    /// </list>
    /// </summary>
    public abstract class CueViewBehaviour : MonoBehaviour, ICueView
    {
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private ViewContext _context;
        private bool _isBound;

        /// <summary>Contexto del ámbito. Vale <c>default</c> mientras la vista no está enlazada.</summary>
        protected ViewContext Context => _context;

        /// <summary>true entre <see cref="Bind"/> y <see cref="Unbind"/>.</summary>
        protected bool IsBound => _isBound;

        /// <summary>Suscripciones vivas de esta vista (incluye la de <c>ResetCue</c>). Para tests y diagnóstico.</summary>
        public int SubscriptionCount => _subscriptions.Count;

        public void Bind(in ViewContext context)
        {
            if (!context.IsValid)
            {
                throw new ArgumentException(GetType().Name + ": el contexto no tiene bus de cues, reloj o log.", nameof(context));
            }

            if (_isBound)
            {
                Unbind();
            }

            _context = context;
            _isBound = true;
            try
            {
                OnBind();
                Listen<ResetCue>(HandleReset);
            }
            catch
            {
                // Una vista a medio enlazar no debe quedar escuchando.
                ReleaseSubscriptions();
                _isBound = false;
                _context = default;
                throw;
            }
        }

        public void Unbind()
        {
            if (!_isBound)
            {
                return;
            }

            _isBound = false;
            try
            {
                ReleaseSubscriptions();
                OnUnbind();
            }
            finally
            {
                _context = default;
            }
        }

        /// <summary>
        /// Escucha un cue del bus del ámbito hasta <see cref="Unbind"/>. Sólo se puede llamar con la vista enlazada
        /// (normalmente desde <see cref="OnBind"/>).
        /// </summary>
        protected void Listen<T>(MessageHandler<T> handler) where T : struct, ICue
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            if (!_isBound)
            {
                throw new InvalidOperationException(GetType().Name + ": Listen sólo se puede llamar con la vista enlazada (desde OnBind).");
            }

            _subscriptions.Add(_context.Cues.Subscribe(handler));
        }

        /// <summary>Se llama al enlazar, con <see cref="Context"/> ya disponible: suscribirse acá con <see cref="Listen{T}"/>.</summary>
        protected abstract void OnBind();

        /// <summary>Deja la vista exactamente como al inicio (lo usa el loop del showcase y los tests).</summary>
        protected abstract void OnReset();

        /// <summary>Se llama al desenlazar, con las suscripciones ya liberadas y <see cref="Context"/> todavía disponible.</summary>
        protected virtual void OnUnbind()
        {
        }

        /// <summary>Desenlaza si se destruye enlazada. Al sobreescribirlo, llamar a <c>base.OnDestroy()</c>.</summary>
        protected virtual void OnDestroy()
        {
            Unbind();
        }

        private void HandleReset(in ResetCue cue)
        {
            OnReset();
        }

        private void ReleaseSubscriptions()
        {
            _subscriptions.Dispose();
        }
    }
}
