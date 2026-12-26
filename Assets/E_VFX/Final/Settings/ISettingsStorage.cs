// VFXFinal · WP-14 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Resultado de leer el archivo.</summary>
    public enum StorageRead
    {
        /// <summary>No existe (primer arranque).</summary>
        Missing = 0,

        /// <summary>Se leyó.</summary>
        Ok = 1,

        /// <summary>Existe pero no se pudo leer (bloqueado, sin permiso).</summary>
        Unreadable = 2,
    }

    /// <summary>Dónde viven los ajustes. Ninguna operación lanza: devuelven el resultado.</summary>
    public interface ISettingsStorage
    {
        StorageRead TryRead(out string text);

        /// <summary>Escritura atómica: o queda el contenido nuevo completo o queda el anterior.</summary>
        bool TryWrite(string text);

        /// <summary>Aparta el archivo actual como <c>.bad</c> (pisa un <c>.bad</c> anterior).</summary>
        bool TryQuarantine();

        /// <summary>Copia el archivo actual con el sufijo dado (por ejemplo <c>.v7.bak</c>).</summary>
        bool TryBackup(string suffix);
    }
}
