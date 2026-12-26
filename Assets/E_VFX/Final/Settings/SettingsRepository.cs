// VFXFinal · WP-14 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Cómo resultó la carga.</summary>
    public enum LoadStatus
    {
        /// <summary>No había archivo: ajustes de fábrica.</summary>
        Fresh = 0,

        /// <summary>Leído sin cambios.</summary>
        Loaded = 1,

        /// <summary>Se migró de una versión anterior.</summary>
        Migrated = 2,

        /// <summary>Leído, con campos ilegibles o fuera de rango que se corrigieron.</summary>
        Repaired = 3,

        /// <summary>De una versión más nueva: se leyó lo que se entiende y quedó una copia <c>.v{N}.bak</c>.</summary>
        FromNewerVersion = 4,

        /// <summary>No era JSON válido: se apartó como <c>.bad</c> y se usan los de fábrica.</summary>
        Corrupt = 5,

        /// <summary>Existe pero no se pudo leer: se usan los de fábrica y no se toca el archivo.</summary>
        Unreadable = 6,
    }

    /// <summary>Lee y guarda los ajustes en un <see cref="ISettingsStorage"/>. Nunca lanza.</summary>
    public sealed class SettingsRepository
    {
        private readonly ISettingsStorage _storage;
        private readonly SettingsMigrator _migrator;
        private bool _blockWrites;

        public SettingsRepository(ISettingsStorage storage)
            : this(storage, new SettingsMigrator())
        {
        }

        public SettingsRepository(ISettingsStorage storage, SettingsMigrator migrator)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _migrator = migrator ?? throw new ArgumentNullException(nameof(migrator));
        }

        /// <summary>Cantidad de correcciones de la última carga (campos ilegibles + valores corregidos).</summary>
        public int LastFixCount { get; private set; }

        /// <summary>
        /// Carga siempre unos ajustes válidos. Sólo escribe en disco para apartar un archivo roto o para guardar la copia
        /// de uno de versión más nueva; el resto lo guarda <see cref="Save"/>.
        /// </summary>
        public SettingsData Load(out LoadStatus status)
        {
            LastFixCount = 0;
            _blockWrites = false;
            StorageRead read = _storage.TryRead(out string text);
            if (read == StorageRead.Missing)
            {
                status = LoadStatus.Fresh;
                return SettingsDefaults.Create();
            }

            if (read == StorageRead.Unreadable)
            {
                // No se pisa lo que no se pudo leer: podría ser el archivo bueno, bloqueado un momento.
                _blockWrites = true;
                status = LoadStatus.Unreadable;
                return SettingsDefaults.Create();
            }

            if (!SettingsJson.TryRead(text, out SettingsData data, out int ignored, out _))
            {
                _storage.TryQuarantine();
                status = LoadStatus.Corrupt;
                return SettingsDefaults.Create();
            }

            int versionBefore = data.version;
            MigrationOutcome outcome = _migrator.Migrate(data);
            int fixes = ignored + SettingsValidator.Sanitize(data);
            LastFixCount = fixes;

            if (outcome == MigrationOutcome.FromNewer)
            {
                _storage.TryBackup(".v" + versionBefore + ".bak");
                data.version = _migrator.TargetVersion;
                status = LoadStatus.FromNewerVersion;
            }
            else if (outcome == MigrationOutcome.Migrated)
            {
                status = LoadStatus.Migrated;
            }
            else
            {
                status = fixes > 0 ? LoadStatus.Repaired : LoadStatus.Loaded;
            }

            return data;
        }

        /// <summary>Guarda (atómico). false si no se pudo escribir o si la carga dejó el archivo intacto a propósito.</summary>
        public bool Save(SettingsData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (_blockWrites)
            {
                return false;
            }

            data.version = _migrator.TargetVersion;
            return _storage.TryWrite(SettingsJson.Write(data));
        }
    }
}
