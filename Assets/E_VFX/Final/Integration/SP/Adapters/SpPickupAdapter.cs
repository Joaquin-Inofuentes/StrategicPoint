// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Armas recogidas: <c>WeaponPickedUpEvent</c> (<c>Combat/WeaponPickup.cs:7</c>, publicado en <c>:72</c> al equiparla)
    /// → <c>PickupCollected(Weapon, 1)</c> en la posición del soldado. La munición y las granadas del piso no tienen evento:
    /// las sondea <c>SpAmmoPickupProbe</c>.
    /// </summary>
    public sealed class SpPickupAdapter : IDisposable
    {
        private readonly SpBridgeContext _context;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();

        public SpPickupAdapter(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _subs.Add(EventBus.Instance.Subscribe<WeaponPickedUpEvent>(OnWeaponPickedUp));
        }

        public void Dispose()
        {
            _subs.Dispose();
        }

        private void OnWeaponPickedUp(WeaponPickedUpEvent evt)
        {
            Soldier soldier = SpActors.Find(evt.SoldierId);
            if (soldier != null)
            {
                _context.Commands.Publish(new PickupCollected(SpEntityIds.ForSoldier(soldier), PickupKind.Weapon, 1,
                    soldier.transform.position + soldier.transform.forward * 0.9f));
            }
        }
    }
}
