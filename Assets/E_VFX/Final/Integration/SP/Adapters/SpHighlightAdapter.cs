// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Core;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Realce del soldado al que se puede cambiar → <c>OutlineHighlightRequested</c> (anexo D SP, 4, parte de la sonda de
    /// contorno): <c>SwapTargetHighlightedEvent</c> (<c>Core/Events.cs:107</c>, publicado en
    /// <c>Player/AimTargeting.cs:299</c>, ya sin repetir el mismo id) enciende el realce del nuevo y apaga el del anterior;
    /// <c>SwapTargetClearedEvent</c> (<c>Core/Events.cs:113</c>, en <c>Player/AimTargeting.cs:306</c>) lo apaga. <c>OutlineModel</c> ignora el realce de un
    /// objetivo que no está registrado o está deshabilitado.
    /// </summary>
    public sealed class SpHighlightAdapter : IDisposable
    {
        private readonly SpBridgeContext _context;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private EntityId _current = EntityId.None;

        public SpHighlightAdapter(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _subs.Add(EventBus.Instance.Subscribe<SwapTargetHighlightedEvent>(OnHighlighted));
            _subs.Add(EventBus.Instance.Subscribe<SwapTargetClearedEvent>(OnCleared));
        }

        public EntityId Current => _current;

        public void Dispose()
        {
            _subs.Dispose();
        }

        private void OnHighlighted(SwapTargetHighlightedEvent evt)
        {
            Switch(SpEntityIds.ForSoldier(evt.ActorId));
        }

        private void OnCleared(SwapTargetClearedEvent evt)
        {
            Switch(EntityId.None);
        }

        private void Switch(EntityId next)
        {
            if (!_current.IsNone)
            {
                _context.Commands.Publish(new OutlineHighlightRequested(_current, false));
            }

            _current = next;
            if (!next.IsNone)
            {
                _context.Commands.Publish(new OutlineHighlightRequested(next, true));
            }
        }
    }
}
