// VFXFinal · WP-14 · contrato v2-SP
using DaVinci.VFXFinal.Settings;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Almacenamiento en memoria con fallas inyectables, para las pruebas de ajustes.</summary>
    public sealed class MemorySettingsStorage : ISettingsStorage
    {
        public string Text;
        public bool Unreadable;
        public bool FailWrites;
        public int Writes;
        public bool Quarantined;
        public string BackupSuffix;

        public StorageRead TryRead(out string text)
        {
            text = null;
            if (Unreadable)
            {
                return StorageRead.Unreadable;
            }

            if (Text == null)
            {
                return StorageRead.Missing;
            }

            text = Text;
            return StorageRead.Ok;
        }

        public bool TryWrite(string text)
        {
            if (FailWrites)
            {
                return false;
            }

            Text = text;
            Writes++;
            return true;
        }

        public bool TryQuarantine()
        {
            Quarantined = true;
            Text = null;
            return true;
        }

        public bool TryBackup(string suffix)
        {
            BackupSuffix = suffix;
            return true;
        }
    }
}
