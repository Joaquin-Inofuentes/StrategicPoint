// VFXFinal · WP-26 · contrato v2-SP
using DaVinci.VFXFinal.Settings;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Almacenamiento de ajustes en memoria: el escenario de prueba del panel no escribe nada en disco.</summary>
    public sealed class MemoryOptionsStorage : ISettingsStorage
    {
        private string _text;

        public StorageRead TryRead(out string text)
        {
            text = _text;
            return _text == null ? StorageRead.Missing : StorageRead.Ok;
        }

        public bool TryWrite(string text)
        {
            _text = text;
            return true;
        }

        public bool TryQuarantine()
        {
            _text = null;
            return true;
        }

        public bool TryBackup(string suffix)
        {
            return true;
        }
    }
}
