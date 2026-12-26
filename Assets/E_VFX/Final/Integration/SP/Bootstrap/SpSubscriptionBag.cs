// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Bolsa de suscripciones al <c>SP.Core.EventBus</c> del juego (contrato v2-SP, 8: <c>_subs.Add(EventBus.Instance.Subscribe&lt;T&gt;(H))</c>;
    /// I-8). <c>EventBus.Subscribe</c> devuelve un <c>IDisposable</c> (<c>Core/EventBus.cs:26</c>); al desarmar el puente
    /// se liberan todas, una por una (si una falla, las demás se liberan igual).
    /// </summary>
    public sealed class SpSubscriptionBag : IDisposable
    {
        private readonly List<IDisposable> _items = new List<IDisposable>();

        /// <summary>Suscripciones vivas.</summary>
        public int Count => _items.Count;

        /// <summary>Guarda una suscripción para liberarla después.</summary>
        public void Add(IDisposable subscription)
        {
            if (subscription != null)
            {
                _items.Add(subscription);
            }
        }

        public void Dispose()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                try
                {
                    _items[i].Dispose();
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[VFXFinal] Falló al liberar una suscripción al EventBus del juego: " + exception.Message);
                }
            }

            _items.Clear();
        }
    }
}
