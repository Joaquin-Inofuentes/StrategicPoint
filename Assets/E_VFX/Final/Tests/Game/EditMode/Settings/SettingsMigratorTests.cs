// VFXFinal · WP-14 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Cadena de migración por versión.</summary>
    [Category("Settings")]
    public sealed class SettingsMigratorTests
    {
        [Test]
        public void DefaultChain_ReachesCurrentVersion()
        {
            Assert.That(new SettingsMigrator().TargetVersion, Is.EqualTo(SettingsMigrator.CurrentVersion));
            Assert.That(SettingsMigrator.DefaultSteps.Count, Is.EqualTo(SettingsMigrator.CurrentVersion));
        }

        [Test]
        public void UnversionedFile_IsMigratedToCurrent_WithoutLosingData()
        {
            SettingsData d = SettingsDefaults.Create();
            d.version = 0;
            d.masterVolume = 0.4f;

            MigrationOutcome outcome = new SettingsMigrator().Migrate(d);

            Assert.That(outcome, Is.EqualTo(MigrationOutcome.Migrated));
            Assert.That(d.version, Is.EqualTo(SettingsMigrator.CurrentVersion));
            Assert.That(d.masterVolume, Is.EqualTo(0.4f));
        }

        [Test]
        public void CurrentVersion_IsLeftAlone()
        {
            SettingsData d = SettingsDefaults.Create();
            Assert.That(new SettingsMigrator().Migrate(d), Is.EqualTo(MigrationOutcome.UpToDate));
        }

        [Test]
        public void NewerVersion_IsReportedAndNotTouched()
        {
            SettingsData d = SettingsDefaults.Create();
            d.version = 99;
            d.masterVolume = 0.4f;

            Assert.That(new SettingsMigrator().Migrate(d), Is.EqualTo(MigrationOutcome.FromNewer));
            Assert.That(d.version, Is.EqualTo(99));
            Assert.That(d.masterVolume, Is.EqualTo(0.4f));
        }

        [Test]
        public void NegativeVersion_IsTreatedAsZero()
        {
            SettingsData d = SettingsDefaults.Create();
            d.version = -3;
            Assert.That(new SettingsMigrator().Migrate(d), Is.EqualTo(MigrationOutcome.Migrated));
            Assert.That(d.version, Is.EqualTo(SettingsMigrator.CurrentVersion));
        }

        [Test]
        public void InjectedChain_RunsEachStepOnce_InOrder_FromTheFileVersion()
        {
            var calls = new List<string>();
            var chain = new SettingsMigrator(new SettingsMigrator.Step[]
            {
                d => calls.Add("0->1"),
                d => { calls.Add("1->2"); d.masterVolume = 0.5f; },
                d => calls.Add("2->3"),
            });
            SettingsData data = SettingsDefaults.Create();
            data.version = 1;

            Assert.That(chain.Migrate(data), Is.EqualTo(MigrationOutcome.Migrated));

            Assert.That(calls, Is.EqualTo(new[] { "1->2", "2->3" }));
            Assert.That(data.version, Is.EqualTo(3));
            Assert.That(data.masterVolume, Is.EqualTo(0.5f));
        }

        [Test]
        public void Constructor_RejectsNullChainOrStep()
        {
            Assert.Throws<System.ArgumentNullException>(() => new SettingsMigrator(null));
            Assert.Throws<System.ArgumentException>(() => new SettingsMigrator(new SettingsMigrator.Step[] { null }));
            Assert.Throws<System.ArgumentNullException>(() => new SettingsMigrator().Migrate(null));
        }
    }
}
