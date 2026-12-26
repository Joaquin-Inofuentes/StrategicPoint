// VFXFinal · WP-27 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Text;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Showcase
{
    /// <summary>Cómo queda una estación de logro en la escena, según lo que haya traído su rebanada.</summary>
    public enum LogroStationState
    {
        /// <summary>No hay prefab de estación: utilería gris y cartel PENDIENTE (la rebanada todavía no llegó).</summary>
        Pending,

        /// <summary>Hay estación y la rebanada trae su propio escenario (<c>Data/Scenarios/&lt;Slug&gt;Scenario.asset</c>).</summary>
        OwnScenario,

        /// <summary>Hay estación sin escenario propio: corre el guion de respaldo con los comandos del contrato.</summary>
        BackupScript,

        /// <summary>Hay estación, sin escenario propio y sin guion de respaldo para ese código: queda sin mock.</summary>
        NoScenario,
    }

    /// <summary>Una fila del registro: qué es la estación de un efecto de logro y de dónde sale cada pieza.</summary>
    public sealed class LogroStationRecord
    {
        public string Code;
        public int Number;
        public string Slug;
        public int Row;
        public int Column;
        public StationKind Kind;
        public string StationPrefabPath;
        public string ScenarioPath;
        public LogroStationState State;

        /// <summary>true si la grilla del seed no coincide con la del contrato (fila 7 o 8, columnas 0 a 4).</summary>
        public bool GridMismatch;
    }

    /// <summary>
    /// Registro por catálogo de las estaciones de logro (contrato v2-SP, sección 6; plan, 8.1). Lee las
    /// <see cref="EffectDefinition"/> de categoría Logro (las 10 semillas LG-01 a LG-10, que vengan de <c>Seeds/Logros/</c> o
    /// de <c>Seeds/</c>) y, para cada una, resuelve POR CONVENCIÓN lo que trajo su rebanada (WP-20 a WP-24):
    /// <list type="bullet">
    /// <item><c>Prefabs/Stations/&lt;C&gt;_&lt;S&gt;_Station.prefab</c>: la estación (si falta, PENDIENTE);</item>
    /// <item><c>Data/Scenarios/&lt;S&gt;Scenario.asset</c>: su escenario (si falta, el guion de respaldo de
    /// <see cref="LogroGuionScenario"/>, un asset por efecto en <c>Data/Scenarios/Logros/</c>).</item>
    /// </list>
    /// No nombra ningún tipo ni archivo de las rebanadas: cuando llega una, regenerar la escena alcanza.
    /// </summary>
    public static class LogroStationRegistry
    {
        public const string BackupScenarioFolder = "Data/Scenarios/Logros/";

        /// <summary>Decide el estado (puro, lo prueban los tests de edición).</summary>
        public static LogroStationState Classify(bool hasStationPrefab, bool hasOwnScenario, bool backupScriptExists)
        {
            if (!hasStationPrefab)
            {
                return LogroStationState.Pending;
            }

            if (hasOwnScenario)
            {
                return LogroStationState.OwnScenario;
            }

            return backupScriptExists ? LogroStationState.BackupScript : LogroStationState.NoScenario;
        }

        /// <summary>true si la grilla declarada en el seed es la del contrato para ese número.</summary>
        public static bool GridMatchesContract(int number, int row, int column)
        {
            return LogroShowcase.IsLogroNumber(number) && row == LogroShowcase.ExpectedRow(number)
                && column == LogroShowcase.ExpectedColumn(number);
        }

        /// <summary>Ruta de proyecto del escenario propio que una rebanada deja para su efecto.</summary>
        public static string OwnScenarioPath(EffectDefinition definition)
        {
            return ShowcaseBuildUtil.FinalRoot + "Data/Scenarios/" + definition.Slug + "Scenario.asset";
        }

        /// <summary>Ruta de proyecto del guion de respaldo de un efecto.</summary>
        public static string BackupScenarioPath(EffectDefinition definition)
        {
            return ShowcaseBuildUtil.FinalRoot + BackupScenarioFolder + definition.Slug + "GuionScenario.asset";
        }

        /// <summary>Los efectos de logro del catálogo, por número.</summary>
        public static List<EffectDefinition> LogroDefinitions(EffectCatalog catalog)
        {
            var result = new List<EffectDefinition>();
            if (catalog == null)
            {
                return result;
            }

            IReadOnlyList<EffectDefinition> effects = catalog.Effects;
            for (int i = 0; i < effects.Count; i++)
            {
                EffectDefinition definition = effects[i];
                if (definition != null && definition.Category == EffectCategory.Logro)
                {
                    result.Add(definition);
                }
            }

            result.Sort((a, b) => a.Number.CompareTo(b.Number));
            return result;
        }

        /// <summary>Lee el catálogo y arma el registro (no crea ni toca assets).</summary>
        public static List<LogroStationRecord> Read(EffectCatalog catalog)
        {
            List<EffectDefinition> definitions = LogroDefinitions(catalog);
            var records = new List<LogroStationRecord>(definitions.Count);
            for (int i = 0; i < definitions.Count; i++)
            {
                EffectDefinition definition = definitions[i];
                string prefabPath = StationBuilder.DefaultPrefabPath(definition);
                bool hasPrefab = AssetDatabase.LoadMainAssetAtPath(prefabPath) != null;
                string ownPath = OwnScenarioPath(definition);
                bool hasOwn = AssetDatabase.LoadAssetAtPath<ScenarioAsset>(ownPath) != null;
                LogroStationState state = Classify(hasPrefab, hasOwn, LogroGuionScenario.Supports(definition.Code));
                records.Add(new LogroStationRecord
                {
                    Code = definition.Code,
                    Number = definition.Number,
                    Slug = definition.Slug,
                    Row = definition.Station.Row,
                    Column = definition.Station.Column,
                    Kind = definition.Station.Kind,
                    StationPrefabPath = prefabPath,
                    ScenarioPath = state == LogroStationState.BackupScript ? BackupScenarioPath(definition) : (hasOwn ? ownPath : string.Empty),
                    State = state,
                    GridMismatch = !GridMatchesContract(definition.Number, definition.Station.Row, definition.Station.Column),
                });
            }

            return records;
        }

        /// <summary>
        /// El escenario que le toca a una estación de logro que trajo su prefab pero no su escenario: el guion de respaldo
        /// de su código (se crea la primera vez y se conserva su GUID). null si el efecto no es de logro o no hay guion.
        /// </summary>
        public static ScenarioAsset BackupScenarioFor(EffectDefinition definition, ILog log)
        {
            if (definition == null || definition.Category != EffectCategory.Logro || !LogroGuionScenario.Supports(definition.Code))
            {
                return null;
            }

            string path = BackupScenarioPath(definition);
            var asset = AssetDatabase.LoadAssetAtPath<LogroGuionScenarioAsset>(path);
            if (asset == null)
            {
                ShowcaseBuildUtil.EnsureFolder(ShowcaseBuildUtil.Directory(path));
                asset = ScriptableObject.CreateInstance<LogroGuionScenarioAsset>();
                asset.name = definition.Slug + "GuionScenario";
                asset.Configure(definition.Code);
                AssetDatabase.CreateAsset(asset, path);
                (log ?? new NullLog()).Info("LogroStationRegistry: creado " + path + ".");
            }
            else if (!string.Equals(asset.EffectCode, definition.Code, StringComparison.Ordinal))
            {
                asset.Configure(definition.Code);
                EditorUtility.SetDirty(asset);
            }

            return asset;
        }

        /// <summary>Texto del registro para el log y el reporte (una línea por efecto).</summary>
        public static string Describe(IReadOnlyList<LogroStationRecord> records)
        {
            var builder = new StringBuilder();
            builder.Append("Estaciones de logro: ").Append(records.Count).Append(" de ").Append(LogroShowcase.LogroStations).Append('.');
            for (int i = 0; i < records.Count; i++)
            {
                LogroStationRecord r = records[i];
                builder.Append("\n  ").Append(r.Code).Append(" N° ").Append(r.Number).Append(" fila ").Append(r.Row).Append(" col ").Append(r.Column)
                    .Append(' ').Append(r.Kind).Append(" · ").Append(r.State);
                if (r.GridMismatch)
                {
                    builder.Append(" · LA GRILLA NO ES LA DEL CONTRATO");
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Revisa el catálogo antes de armar la escena y avisa lo que no cierra (sin cortar: las estaciones pendientes son
        /// válidas hasta la entrega): faltan efectos del listado, no son 39, o la grilla de un logro no es la del contrato.
        /// </summary>
        public static void Audit(EffectCatalog catalog, ILog log)
        {
            log = log ?? new NullLog();
            int total = catalog != null ? catalog.Effects.Count : 0;
            if (total != LogroShowcase.TotalStations)
            {
                log.Warn("LogroStationRegistry: el catálogo tiene " + total + " efectos (el showcase completo tiene " + LogroShowcase.TotalStations
                    + "; ¿el pipeline leyó Seeds/Logros?).");
            }

            List<LogroStationRecord> records = Read(catalog);
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                EffectRosterEntry entry = EffectRoster.At(i);
                if (entry.IsLogro && !records.Exists(r => r.Code == entry.Code))
                {
                    log.Warn("LogroStationRegistry: falta " + entry.Code + " (" + entry.DisplayName + ") en el catálogo.");
                }
            }

            for (int i = 0; i < records.Count; i++)
            {
                if (records[i].GridMismatch)
                {
                    log.Warn("LogroStationRegistry: " + records[i].Code + " está en fila " + records[i].Row + ", columna " + records[i].Column
                        + " y el contrato pide fila " + LogroShowcase.ExpectedRow(records[i].Number) + ", columna "
                        + LogroShowcase.ExpectedColumn(records[i].Number) + ".");
                }
            }

            log.Info(Describe(records));
        }
    }
}
