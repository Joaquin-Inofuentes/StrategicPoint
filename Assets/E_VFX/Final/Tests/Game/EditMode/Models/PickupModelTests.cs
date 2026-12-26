// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Game;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>PickupModel: levantados, duplicados, quién cuenta, saneado y reinicio.</summary>
    [Category("GameModels")]
    public sealed class PickupModelTests
    {
        private ModelRig _rig;
        private PickupModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new PickupModel(_rig.Bus, _rig.Clock, PickupSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        [Test]
        public void Collected_IsPublishedAsItemPickedUp()
        {
            _rig.Player(1);
            _rig.Pickup(1, PickupKind.Ammo, 30, new Vector3(2f, 0f, 3f));

            ItemPickedUp item = _rig.Facts.Last<ItemPickedUp>();
            Assert.That(item.Collector, Is.EqualTo(new EntityId(1)));
            Assert.That(item.Kind, Is.EqualTo(PickupKind.Ammo));
            Assert.That(item.Amount, Is.EqualTo(30));
            Assert.That(item.Position, Is.EqualTo(new Vector3(2f, 0f, 3f)));
        }

        [Test]
        public void TheSamePickupReportedTwice_CountsOnce_EventPlusProbe()
        {
            _rig.Player(1);
            _rig.Pickup(1, PickupKind.Weapon, 1, Vector3.zero);
            _rig.Advance(0.1f);
            _rig.Pickup(1, PickupKind.Weapon, 1, new Vector3(0.4f, 0f, 0f));

            Assert.That(_rig.Facts.Count<ItemPickedUp>(), Is.EqualTo(1));
        }

        [Test]
        public void DifferentKind_FarAway_OrLater_AreDifferentPickups()
        {
            _rig.Player(1);
            _rig.Pickup(1, PickupKind.Weapon, 1, Vector3.zero);
            _rig.Pickup(1, PickupKind.Grenades, 2, Vector3.zero);
            _rig.Pickup(1, PickupKind.Weapon, 1, new Vector3(5f, 0f, 0f));
            _rig.Advance(1f);
            _rig.Pickup(1, PickupKind.Weapon, 1, Vector3.zero);

            Assert.That(_rig.Facts.Count<ItemPickedUp>(), Is.EqualTo(4));
        }

        [Test]
        public void OnlyThePlayersPickups_WhenThePlayerIsKnown()
        {
            _rig.Pickup(7, PickupKind.Medkit, 1, Vector3.zero);   // jugador desconocido: cuenta
            _rig.Player(1);
            _rig.Pickup(7, PickupKind.Medkit, 1, Vector3.one);    // otro soldado: no

            Assert.That(_rig.Facts.Count<ItemPickedUp>(), Is.EqualTo(1));
        }

        [Test]
        public void IncludeOtherCollectors_CountsEveryone()
        {
            _model.Dispose();
            PickupSettings settings = PickupSettings.CreateDefault();
            settings.IncludeOtherCollectors = true;
            _model = new PickupModel(_rig.Bus, _rig.Clock, settings);
            _rig.Player(1);

            _rig.Pickup(7, PickupKind.Medkit, 1, Vector3.zero);

            Assert.That(_rig.Facts.Count<ItemPickedUp>(), Is.EqualTo(1));
        }

        [Test]
        public void InvalidInput_IsDropped_AndNonPositiveAmountsCountAsOne()
        {
            _rig.Pickup(0, PickupKind.Ammo, 5, Vector3.zero);
            _rig.Pickup(1, PickupKind.Ammo, 5, new Vector3(float.NaN, 0f, 0f));
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _rig.Pickup(1, PickupKind.Weapon, 0, Vector3.zero);
            Assert.That(_rig.Facts.Last<ItemPickedUp>().Amount, Is.EqualTo(1));
        }

        [Test]
        public void HardResync_ForgetsTheDuplicateMemory()
        {
            _rig.Pickup(1, PickupKind.Weapon, 1, Vector3.zero);
            _rig.Resync(ResyncReason.SectorLoaded);
            _rig.Pickup(1, PickupKind.Weapon, 1, Vector3.zero);
            Assert.That(_rig.Facts.Count<ItemPickedUp>(), Is.EqualTo(1));

            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Pickup(1, PickupKind.Weapon, 1, Vector3.zero);
            Assert.That(_rig.Facts.Count<ItemPickedUp>(), Is.EqualTo(2));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Pickup(1, PickupKind.Weapon, 1, Vector3.zero);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }
    }
}
