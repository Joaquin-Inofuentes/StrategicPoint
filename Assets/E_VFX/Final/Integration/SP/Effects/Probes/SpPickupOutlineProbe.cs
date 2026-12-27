// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Logic;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Player;
using global::SP.Vehicles;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Candidatos de outline que <c>SpOutlineProbe</c> (WP-13) no ve (PED-W13-06): armas en el piso
    /// (<c>PlayerInputDriver.Activo.WeaponPickups</c>) como <c>Weapon</c>; cajas de munición y granadas que sueltan los
    /// enemigos (<c>MunicionPickup</c>, raíces de la escena activa) como <c>Item</c>; vehículos enemigos de la Ruta
    /// (<c>Vehicle.Todos</c> con bando enemigo) como <c>Enemy</c>. Mismo rastreador de WP-13 (cupo y radio) y mismos ids
    /// del puente; sólo publica comandos.
    /// </summary>
    public sealed class SpPickupOutlineProbe : ISpProbe, IDisposable
    {
        public const int Quota = 12;
        public const float Radius = 45f;

        private readonly SpBridgeContext _context;
        private readonly OutlineTargetTracker _tracker = new OutlineTargetTracker(Quota, Radius);
        private readonly List<OutlineTargetChange> _changes = new List<OutlineTargetChange>(16);
        private readonly List<GameObject> _roots = new List<GameObject>(256);

        public SpPickupOutlineProbe(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public int RegisteredCount => _tracker.RegisteredCount;

        public void Sample(float now)
        {
            Soldier player = SpPlayerLookup.Possessed();
            if (player == null || _context.Commands.IsMuted)
            {
                return;
            }

            _tracker.Begin();
            AddWeapons();
            AddPickups();
            AddVehicles();
            _changes.Clear();
            _tracker.Resolve(player.transform.position, _changes);
            Publish();
        }

        public void Dispose()
        {
            _tracker.Clear(_changes);
            Publish();
        }

        private void AddWeapons()
        {
            PlayerInputDriver driver = PlayerInputDriver.Activo;
            List<WeaponPickup> weapons = driver != null ? driver.WeaponPickups : null;
            int count = weapons != null ? weapons.Count : 0;
            for (int i = 0; i < count; i++)
            {
                Add(weapons[i], OutlineCategory.Weapon);
            }
        }

        private void AddPickups()
        {
            _roots.Clear();
            SceneManager.GetActiveScene().GetRootGameObjects(_roots);
            for (int i = 0; i < _roots.Count; i++)
            {
                if (_roots[i].TryGetComponent(out MunicionPickup pickup))
                {
                    Add(pickup, OutlineCategory.Item);
                }
            }

            _roots.Clear();
        }

        private void AddVehicles()
        {
            List<Vehicle> vehicles = Vehicle.Todos;
            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle vehicle = vehicles[i];
                if (vehicle != null && vehicle.Bando == TeamId.Enemy && !vehicle.IsDestroyed)
                {
                    // Rendido y en reparación ya no se pinta de enemigo: es el objetivo a cuidar.
                    var rep = global::SP.Operacion.ReparacionDeTanque.Activa;
                    Add(vehicle, rep != null && rep.Tanque == vehicle ? OutlineCategory.Objective : OutlineCategory.Enemy);
                }
            }
        }

        private void Add(Component component, OutlineCategory category)
        {
            if (component != null && component.gameObject.activeInHierarchy)
            {
                _tracker.Add(new OutlineCandidate(_context.Ids.For(component), category, component.transform.position));
            }
        }

        private void Publish()
        {
            for (int i = 0; i < _changes.Count; i++)
            {
                OutlineTargetChange change = _changes[i];
                if (change.Register)
                {
                    _context.Commands.Publish(new OutlineTargetRegistered(change.Id, change.Category, change.Priority));
                }
                else
                {
                    _context.Commands.Publish(new OutlineTargetUnregistered(change.Id));
                }
            }

            _changes.Clear();
        }
    }
}
