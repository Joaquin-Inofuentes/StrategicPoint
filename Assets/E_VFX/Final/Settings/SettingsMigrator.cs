// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Resultado de <see cref="SettingsMigrator.Migrate"/>.</summary>
    public enum MigrationOutcome
    {
        /// <summary>Ya estaba en la versión actual.</summary>
        UpToDate = 0,

        /// <summary>Se aplicó al menos un paso.</summary>
        Migrated = 1,

        /// <summary>El archivo es de una versión más nueva que este código: no se toca (el resto se lee igual).</summary>
        FromNewer = 2,
    }

    /// <summary>
    /// Lleva unos ajustes leídos a la versión actual con una cadena de pasos: el paso <c>i</c> pasa de la versión
    /// <c>i</c> a la <c>i + 1</c> y opera sobre los datos ya leídos (tolerantemente) con la forma actual de
    /// <see cref="SettingsData"/>. Agregar una versión es agregar un paso al final de <see cref="DefaultSteps"/> y subir
    /// <see cref="CurrentVersion"/>; un test comprueba que coincidan.
    /// </summary>
    public sealed class SettingsMigrator
    {
        /// <summary>Versión que escribe este código.</summary>
        public const int CurrentVersion = 1;

        /// <summary>Un paso de migración: <c>versión i</c> a <c>i + 1</c>.</summary>
        public delegate void Step(SettingsData data);

        /// <summary>
        /// Pasos reales. El 0 -> 1 sólo sella la versión: el formato 0 (archivo sin campo de versión) es idéntico al 1.
        /// Aún no existe ningún formato anterior distinto.
        /// </summary>
        public static readonly IReadOnlyList<Step> DefaultSteps = new Step[] { StampOnly };

        private readonly Step[] _steps;

        public SettingsMigrator()
            : this(DefaultSteps)
        {
        }

        public SettingsMigrator(IReadOnlyList<Step> steps)
        {
            if (steps == null)
            {
                throw new ArgumentNullException(nameof(steps));
            }

            _steps = new Step[steps.Count];
            for (int i = 0; i < _steps.Length; i++)
            {
                _steps[i] = steps[i] ?? throw new ArgumentException("paso nulo en " + i, nameof(steps));
            }
        }

        /// <summary>Versión a la que lleva esta cadena.</summary>
        public int TargetVersion => _steps.Length;

        /// <summary>Migra en el lugar; <c>data.version</c> queda en <see cref="TargetVersion"/> salvo si es más nueva.</summary>
        public MigrationOutcome Migrate(SettingsData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (data.version < 0)
            {
                data.version = 0;
            }

            if (data.version > TargetVersion)
            {
                return MigrationOutcome.FromNewer;
            }

            if (data.version == TargetVersion)
            {
                return MigrationOutcome.UpToDate;
            }

            while (data.version < TargetVersion)
            {
                _steps[data.version](data);
                data.version++;
            }

            return MigrationOutcome.Migrated;
        }

        private static void StampOnly(SettingsData data)
        {
        }
    }
}
