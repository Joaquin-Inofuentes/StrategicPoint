// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Presentation;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Munición y granadas del piso → <c>PickupCollected</c> (anexo D SP, 4; 10 Hz). <c>MunicionPickup</c> no publica
    /// evento: al recoger repone (<c>Player/MunicionPickup.cs:96-98</c>) y arranca la animación
    /// <c>TipoAccion.RecogerMunicion</c> (<c>:100</c>; en juego sólo la usa este pickup). La sonda ve el flanco de subida
    /// de <c>AnimacionDeAccion.TipoActivo(jugador)</c> (<c>Presentation/AnimacionDeAccion.cs:98</c>) y decide granada si
    /// <c>WeaponHolder.Granadas</c> (<c>Combat/WeaponHolder.cs:972</c>) subió desde la muestra anterior; si no, munición.
    /// Dos recogidas dentro de los 0,6 s de una misma animación cuentan como una (límite conocido).
    /// </summary>
    public sealed class SpAmmoPickupProbe : ISpProbe
    {
        private readonly SpBridgeContext _context;
        private Soldier _player;
        private bool _wasPicking;
        private int _grenades;

        public SpAmmoPickupProbe(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void Sample(float now)
        {
            Soldier player = SpPlayerLookup.Possessed();
            if (player == null || _context.Commands.IsMuted)
            {
                _player = null;
                _wasPicking = false;
                return;
            }

            int grenades = player.Weapon != null ? player.Weapon.Granadas : 0;
            bool picking = AnimacionDeAccion.TipoActivo(player) == TipoAccion.RecogerMunicion;
            if (ReferenceEquals(player, _player) && picking && !_wasPicking)
            {
                PickupKind kind = grenades > _grenades ? PickupKind.Grenades : PickupKind.Ammo;
                _context.Commands.Publish(new PickupCollected(SpEntityIds.ForSoldier(player), kind, 1, player.transform.position + player.transform.forward * 0.9f));
            }

            _player = player;
            _wasPicking = picking;
            _grenades = grenades;
        }
    }
}
