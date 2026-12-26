// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.IO;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Carga y guardado: primer arranque, archivo roto, versión nueva, falla de escritura, disco real.</summary>
    [Category("Settings")]
    public sealed class SettingsRepositoryTests
    {
        private MemorySettingsStorage _mem;
        private SettingsRepository _repo;

        [SetUp]
        public void SetUp()
        {
            _mem = new MemorySettingsStorage();
            _repo = new SettingsRepository(_mem);
        }

        [Test]
        public void NoFile_GivesFactoryDefaults_AndWritesNothing()
        {
            SettingsData d = _repo.Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.Fresh));
            Assert.That(d.effects.Count, Is.EqualTo(39));
            Assert.That(_mem.Writes, Is.EqualTo(0));
        }

        [Test]
        public void SaveThenLoad_IsAnExactRoundTrip()
        {
            SettingsData d = SettingsDefaults.Create();
            d.masterVolume = 0.3f;
            d.effects[7].enabled = false;
            d.unlockedMask = 5;

            Assert.That(_repo.Save(d), Is.True);
            SettingsData back = new SettingsRepository(_mem).Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.Loaded));
            Assert.That(back.masterVolume, Is.EqualTo(0.3f));
            Assert.That(back.effects[7].enabled, Is.False);
            Assert.That(back.unlockedMask, Is.EqualTo(5));
            Assert.That(SettingsJson.Write(back), Is.EqualTo(SettingsJson.Write(d)));
        }

        [Test]
        public void Save_StampsTheCurrentVersion()
        {
            SettingsData d = SettingsDefaults.Create();
            d.version = 0;
            _repo.Save(d);
            Assert.That(d.version, Is.EqualTo(SettingsMigrator.CurrentVersion));
            Assert.That(_mem.Text, Does.Contain("\"version\": " + SettingsMigrator.CurrentVersion));
        }

        [TestCase("{ esto no es json")]
        [TestCase("")]
        [TestCase("[1,2,3]")]
        public void BrokenFile_IsQuarantined_AndDefaultsAreUsed(string content)
        {
            _mem.Text = content;

            SettingsData d = _repo.Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.Corrupt));
            Assert.That(_mem.Quarantined, Is.True);
            Assert.That(d.effects.Count, Is.EqualTo(39));
        }

        [Test]
        public void UnreadableFile_UsesDefaults_AndNeverOverwritesIt()
        {
            _mem.Text = SettingsJson.Write(SettingsDefaults.Create());
            _mem.Unreadable = true;

            SettingsData d = _repo.Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.Unreadable));
            Assert.That(_repo.Save(d), Is.False);
            Assert.That(_mem.Writes, Is.EqualTo(0));
            Assert.That(_mem.Quarantined, Is.False);
        }

        [Test]
        public void OutOfRangeValues_AreRepaired_AndReported()
        {
            SettingsData bad = SettingsDefaults.Create();
            string text = SettingsJson.Write(bad).Replace("\"masterVolume\": 1", "\"masterVolume\": 7");
            _mem.Text = text;

            SettingsData d = _repo.Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.Repaired));
            Assert.That(d.masterVolume, Is.EqualTo(1f));
            Assert.That(_repo.LastFixCount, Is.EqualTo(1));
        }

        [Test]
        public void UnversionedFile_IsMigrated()
        {
            _mem.Text = SettingsJson.Write(SettingsDefaults.Create()).Replace("\"version\": " + SettingsMigrator.CurrentVersion + ",\n", string.Empty);

            _repo.Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.Migrated));
        }

        [Test]
        public void NewerVersion_ReadsWhatItCan_AndKeepsABackupBeforeBeingOverwritten()
        {
            _mem.Text = SettingsJson.Write(SettingsDefaults.Create()).Replace("\"version\": 1", "\"version\": 7");

            SettingsData d = _repo.Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.FromNewerVersion));
            Assert.That(_mem.BackupSuffix, Is.EqualTo(".v7.bak"));
            Assert.That(d.version, Is.EqualTo(SettingsMigrator.CurrentVersion));
        }

        [Test]
        public void FailedWrite_ReturnsFalse_AndDoesNotThrow()
        {
            _mem.FailWrites = true;
            Assert.That(_repo.Save(SettingsDefaults.Create()), Is.False);
        }

        [Test]
        public void Constructor_AndSave_RejectNull()
        {
            Assert.Throws<ArgumentNullException>(() => new SettingsRepository(null));
            Assert.Throws<ArgumentNullException>(() => _repo.Save(null));
        }

        // ---------------------------------------------------------------- disco real

        private string _dir;

        [TearDown]
        public void TearDown()
        {
            if (_dir != null && Directory.Exists(_dir))
            {
                Directory.Delete(_dir, true);
            }
        }

        private FileSettingsStorage NewDisk()
        {
            _dir = Path.Combine(Path.GetTempPath(), "vfxf_w14_" + Guid.NewGuid().ToString("N"), "sub");
            return new FileSettingsStorage(SettingsPaths.FileIn(_dir));
        }

        [Test]
        public void Disk_WriteCreatesFolders_ReplacesAtomically_AndLeavesNoTempFile()
        {
            FileSettingsStorage disk = NewDisk();

            Assert.That(disk.TryRead(out _), Is.EqualTo(StorageRead.Missing));
            Assert.That(disk.TryWrite("{\"a\":1}"), Is.True);
            Assert.That(disk.TryWrite("{\"a\":2}"), Is.True);

            Assert.That(disk.TryRead(out string text), Is.EqualTo(StorageRead.Ok));
            Assert.That(text, Is.EqualTo("{\"a\":2}"));
            Assert.That(File.Exists(disk.Path + ".tmp"), Is.False);
            Assert.That(Path.GetFileName(disk.Path), Is.EqualTo("vfxfinal_ajustes.json"));
            byte[] raw = File.ReadAllBytes(disk.Path);
            Assert.That(raw[0], Is.EqualTo((byte)'{'), "UTF-8 sin BOM");
        }

        [Test]
        public void Disk_CorruptFile_GoesToBad_AndAnOlderBadIsReplaced()
        {
            FileSettingsStorage disk = NewDisk();
            var repo = new SettingsRepository(disk);
            disk.TryWrite("primero roto {");
            repo.Load(out LoadStatus first);
            disk.TryWrite("segundo roto [");
            repo.Load(out LoadStatus second);

            Assert.That(first, Is.EqualTo(LoadStatus.Corrupt));
            Assert.That(second, Is.EqualTo(LoadStatus.Corrupt));
            Assert.That(File.Exists(disk.Path), Is.False);
            Assert.That(File.ReadAllText(disk.Path + ".bad"), Is.EqualTo("segundo roto ["));
        }

        [Test]
        public void Disk_FullCycle_ThroughRepository()
        {
            FileSettingsStorage disk = NewDisk();
            var repo = new SettingsRepository(disk);
            SettingsData d = repo.Load(out _);
            d.effects[2].intensity = 0.75f;
            Assert.That(repo.Save(d), Is.True);

            SettingsData back = new SettingsRepository(new FileSettingsStorage(disk.Path)).Load(out LoadStatus status);

            Assert.That(status, Is.EqualTo(LoadStatus.Loaded));
            Assert.That(back.effects[2].intensity, Is.EqualTo(0.75f));
        }

        [Test]
        public void Disk_LockedFile_ReadReportsUnreadable_AndWriteFailsWithoutThrowing()
        {
            FileSettingsStorage disk = NewDisk();
            disk.TryWrite("{}");
            using (var hold = new FileStream(disk.Path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                Assert.That(disk.TryRead(out _), Is.EqualTo(StorageRead.Unreadable));
                Assert.That(disk.TryWrite("{\"x\":1}"), Is.False);
                Assert.That(hold.CanRead, Is.True);
            }

            Assert.That(disk.TryRead(out string text), Is.EqualTo(StorageRead.Ok));
            Assert.That(text, Is.EqualTo("{}"), "la escritura fallida no tocó el archivo");
            Assert.That(File.Exists(disk.Path + ".tmp"), Is.False);
        }

        [Test]
        public void Paths_FileIn_AndProductFolderCheck()
        {
            Assert.That(SettingsPaths.FileIn("C:/datos"), Does.EndWith("vfxfinal_ajustes.json"));
            Assert.Throws<ArgumentException>(() => SettingsPaths.FileIn(string.Empty));
            Assert.That(SettingsPaths.LooksLikeVfxProduct(@"C:\Users\x\AppData\LocalLow\JOACO\Strategic Point VFX"), Is.True);
            Assert.That(SettingsPaths.LooksLikeVfxProduct("C:/Users/x/AppData/LocalLow/JOACO/Strategic Point VFX/"), Is.True);
            Assert.That(SettingsPaths.LooksLikeVfxProduct(@"C:\Users\x\AppData\LocalLow\JOACO\Strategic Point"), Is.False);
            Assert.That(SettingsPaths.LooksLikeVfxProduct(null), Is.False);
            Assert.Throws<ArgumentException>(() => new FileSettingsStorage(string.Empty));
        }
    }
}
