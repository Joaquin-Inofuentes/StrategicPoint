// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Estación LG-07 (fila 8, columna 1, Arena interactiva; loop 8 s). Publica los mismos comandos que el puente del juego
    /// (<c>PickupCollected</c>, que arma la sonda de pickups de WP-13): el <c>PickupModel</c> real (WP-11) los convierte en
    /// <c>ItemPickedUp</c> y el controller en <c>PickupAbsorbCue</c>. Línea de tiempo: 0,1 el jugador entra
    /// (<c>PlayerEntityChanged</c>); 1,0 levanta el fusil; 3,0 el botiquín; 5,0 las granadas. Tecla E: levanta el ítem que
    /// sigue en la rueda (fusil, botiquín, granadas, bengalas, munición) en el ancla del fusil.
    /// Anclas que arma el builder: <see cref="PlayerAnchor"/>, <see cref="WeaponAnchor"/>, <see cref="MedkitAnchor"/>,
    /// <see cref="GrenadesAnchor"/>.
    /// </summary>
    public sealed class Lg07_RecogerItemScenario : TimelineScenario
    {
        public const string PlayerAnchor = "Jugador";
        public const string WeaponAnchor = "Fusil";
        public const string MedkitAnchor = "Botiquin";
        public const string GrenadesAnchor = "Granadas";

        public const float PlayerAt = 0.1f;
        public const float WeaponAt = 1.0f;
        public const float MedkitAt = 3.0f;
        public const float GrenadesAt = 5.0f;

        private static readonly PickupKind[] Wheel =
        {
            PickupKind.Weapon, PickupKind.Medkit, PickupKind.Grenades, PickupKind.Flares, PickupKind.Ammo,
        };

        private EntityId _player;
        private int _wheel;

        /// <summary>Id del jugador en la vuelta en curso (pruebas).</summary>
        public EntityId Player => _player;

        /// <summary>Levantados publicados en la vuelta (pruebas).</summary>
        public int PickupsPublished { get; private set; }

        protected override void Build()
        {
            PickupsPublished = 0;
            _player = Context.World.AddEntity(EntityKind.Soldier, PlayerAnchor, 0.3f);
            At(PlayerAt, () => Context.Domain.Publish(new PlayerEntityChanged(EntityId.None, _player)));
            At(WeaponAt, () => Pick(PickupKind.Weapon, WeaponAnchor));
            At(MedkitAt, () => Pick(PickupKind.Medkit, MedkitAnchor));
            At(GrenadesAt, () => Pick(PickupKind.Grenades, GrenadesAnchor));
        }

        protected override void OnInteraction()
        {
            PickupKind kind = Wheel[_wheel % Wheel.Length];
            _wheel++;
            Pick(kind, WeaponAnchor);
        }

        private void Pick(PickupKind kind, string anchor)
        {
            Vector3 position = Context.Anchors.Has(anchor) ? Context.Anchors.Position(anchor) : Context.Anchors.Center;
            int amount = kind == PickupKind.Weapon ? 1 : 2;
            Context.Domain.Publish(new PickupCollected(_player, kind, amount, position));
            PickupsPublished++;
        }
    }
}
