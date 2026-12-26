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
    /// Quién es el jugador → <c>PlayerEntityChanged</c> (anexo D SP, 4). Escucha <c>PossessionChangedEvent</c>
    /// (<c>Core/Events.cs:96</c>, publicado en <c>Player/PossessionService.cs:23</c>) y además mira cada cuadro el soldado
    /// del conductor activo, porque la primera posesión de la escena no se anuncia (<c>Player/PlayerInputDriver.cs:587</c>):
    /// así el comando sale al arrancar, antes del primer combate (PED-W11-05). Si el comando no sale (partida
    /// restaurándose) no se da por cambiado y se reintenta.
    /// </summary>
    public sealed class SpPlayerAdapter : ISpProbe, IDisposable
    {
        private readonly SpCommandPublisher _commands;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private EntityId _current;

        public SpPlayerAdapter(SpCommandPublisher commands)
        {
            _commands = commands ?? throw new ArgumentNullException(nameof(commands));
            _subs.Add(EventBus.Instance.Subscribe<PossessionChangedEvent>(OnPossessionChanged));
        }

        /// <summary>El jugador publicado (None si todavía no hay).</summary>
        public EntityId Current => _current;

        public void Sample(float now)
        {
            Change(SpEntityIds.ForSoldier(SpPlayerLookup.Possessed()));
        }

        /// <summary>Partida restaurada: se vuelve a anunciar el jugador actual.</summary>
        public void Forget()
        {
            _current = EntityId.None;
        }

        public void Dispose()
        {
            _subs.Dispose();
        }

        private void OnPossessionChanged(PossessionChangedEvent evt)
        {
            Change(SpEntityIds.ForSoldier(evt.ToId));
        }

        private void Change(EntityId next)
        {
            if (next == _current || next.IsNone)
            {
                return;
            }

            if (_commands.Publish(new PlayerEntityChanged(_current, next)))
            {
                _current = next;
            }
        }
    }
}
