// VFXFinal · WP-19 · contrato v1 · esquema 2 y LoadCatalogV2: WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Catalog
{
    // DTO del seed (plan 7.1) para JsonUtility. Los inicializadores son los valores que quedan si la clave falta
    // (y evitan el CS0649 de "campo nunca asignado").

    [Serializable]
    public sealed class SeedDto
    {
        public int schema = 0;
        public string code = string.Empty;
        public int number = 0;
        public string slug = string.Empty;
        public string name = string.Empty;
        public string category = string.Empty;
        public string description = string.Empty;
        public float loopSeconds = 0f;
        public float captureAtSeconds = 0f;
        public bool titular = false;
        public string method = string.Empty;
        public string dynamicDriver = string.Empty;
        public SeedChecksDto checks = new SeedChecksDto();
        public string[] graphs = new string[0];
        public string[] models = new string[0];
        public string[] composes = new string[0];
        public string[] listens = new string[0];
        public SeedStationDto station = new SeedStationDto();
        public SeedCaptureDto capture = new SeedCaptureDto();

        // ---- esquema 2 (contrato v2-SP). JsonUtility siempre crea estos objetos: si la clave falta quedan vacíos, y
        // sólo se miran cuando schema es 2.
        public SeedTuningDto tuning = new SeedTuningDto();
        public SeedGameDto game = new SeedGameDto();

        /// <summary>Archivo de origen (no viene del JSON).</summary>
        [NonSerialized] public string SourcePath = string.Empty;
    }

    [Serializable]
    public sealed class SeedChecksDto
    {
        public string vertexDisplacement = string.Empty;
        public string dynamicByCode = string.Empty;
        public string cursadaMethod = string.Empty;
        public string trigonometry = string.Empty;
        public string vectorOps = string.Empty;
        public string subgraphs = string.Empty;
        public string stickyNotes = string.Empty;
        public string cleanProperties = string.Empty;
        public string playerInteraction = string.Empty;
        public string ownAssets = string.Empty;
    }

    [Serializable]
    public sealed class SeedStationDto
    {
        public int row = 0;
        public int column = 0;
        public string kind = string.Empty;
        public bool interactive = false;
        public int span = 0;   // 0 = no vino en el seed
    }

    [Serializable]
    public sealed class SeedCaptureDto
    {
        public float minChangedVsNeutral = 0f;
        public float minChangedOverTime = 0f;
    }

    /// <summary>Los seeds importados (ordenados por número y código) y los errores encontrados.</summary>
    public sealed class SeedSet
    {
        private readonly List<SeedDto> _seeds = new List<SeedDto>();
        private readonly List<string> _errors = new List<string>();

        public IReadOnlyList<SeedDto> Seeds => _seeds;

        public IReadOnlyList<string> Errors => _errors;

        public bool Ok => _errors.Count == 0;

        public SeedDto Find(string code)
        {
            for (int i = 0; i < _seeds.Count; i++)
            {
                if (string.Equals(_seeds[i].code, code, StringComparison.Ordinal))
                {
                    return _seeds[i];
                }
            }

            return null;
        }

        internal void Add(SeedDto seed)
        {
            _seeds.Add(seed);
        }

        internal void AddError(string error)
        {
            _errors.Add(error);
        }

        internal void Sort()
        {
            _seeds.Sort((a, b) =>
            {
                int byNumber = a.number.CompareTo(b.number);
                return byNumber != 0 ? byNumber : string.CompareOrdinal(a.code, b.code);
            });
        }

        /// <summary>Todos los errores en un texto (uno por línea).</summary>
        public string Describe()
        {
            var text = new StringBuilder();
            for (int i = 0; i < _errors.Count; i++)
            {
                text.Append("  - ").AppendLine(_errors[i]);
            }

            return text.ToString();
        }
    }

    /// <summary>
    /// Lee los seeds (<c>Seeds/&lt;Código&gt;_&lt;Slug&gt;.effect.json</c>, sin entrar en <c>Seeds/Shared/</c>) con
    /// JsonUtility y los convierte a <see cref="EffectDefinition"/>. El esquema completo lo verifica
    /// <c>ArchitectureTests.Seeds_MatchSchema</c>; acá se verifica lo que el pipeline necesita para no mentir.
    /// <para>
    /// Catálogo v2 (contrato v2-SP): acepta esquema 1 y 2. <see cref="LoadDirectory"/> sigue leyendo sólo la carpeta que
    /// recibe (el pipeline de Fase 1 arma los 29); <see cref="LoadCatalogV2"/> suma <c>Seeds/Logros/</c> (los 10 de
    /// logro) con códigos y números únicos entre las dos carpetas.
    /// </para>
    /// </summary>
    public static class SeedImporter
    {
        public const string SeedPattern = "*.effect.json";

        /// <summary>Subcarpeta de <c>Seeds/</c> con las semillas de logro (esquema 2).</summary>
        public const string LogrosFolder = "Logros";

        /// <summary>Lee todos los seeds de una carpeta del disco (ruta absoluta o relativa al proyecto).</summary>
        public static SeedSet LoadDirectory(string directory)
        {
            var set = new SeedSet();
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            {
                set.AddError("No existe la carpeta de seeds " + directory + ".");
                return set;
            }

            LoadInto(set, directory, new Dictionary<string, string>(StringComparer.Ordinal), new Dictionary<int, string>());
            set.Sort();
            return set;
        }

        /// <summary>
        /// Catálogo v2: los seeds de <paramref name="seedsDirectory"/> (los 29 de Fase 1) más los de su subcarpeta
        /// <see cref="LogrosFolder"/> (los 10 de logro). Un código o un número repetido entre las dos es un error. Si la
        /// subcarpeta no existe, es un error (el catálogo v2 sin logros no está completo).
        /// </summary>
        public static SeedSet LoadCatalogV2(string seedsDirectory)
        {
            var set = new SeedSet();
            if (string.IsNullOrEmpty(seedsDirectory) || !Directory.Exists(seedsDirectory))
            {
                set.AddError("No existe la carpeta de seeds " + seedsDirectory + ".");
                return set;
            }

            var codes = new Dictionary<string, string>(StringComparer.Ordinal);
            var numbers = new Dictionary<int, string>();
            LoadInto(set, seedsDirectory, codes, numbers);
            string logros = Path.Combine(seedsDirectory, LogrosFolder);
            if (Directory.Exists(logros))
            {
                LoadInto(set, logros, codes, numbers);
            }
            else
            {
                set.AddError("No existe la carpeta de seeds de logro " + logros + ".");
            }

            set.Sort();
            return set;
        }

        private static void LoadInto(SeedSet set, string directory, Dictionary<string, string> codes, Dictionary<int, string> numbers)
        {
            string[] files = Directory.GetFiles(directory, SeedPattern, SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.Ordinal);
            for (int i = 0; i < files.Length; i++)
            {
                if (!files[i].EndsWith(".effect.json", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string fileName = Path.GetFileName(files[i]);
                SeedDto seed = Parse(File.ReadAllText(files[i], Encoding.UTF8), fileName, set);
                if (seed == null)
                {
                    continue;
                }

                seed.SourcePath = files[i].Replace('\\', '/');
                string expected = seed.code + "_" + seed.slug + ".effect.json";
                if (!string.Equals(fileName, expected, StringComparison.Ordinal))
                {
                    set.AddError(fileName + ": el archivo debe llamarse " + expected + ".");
                }

                if (codes.TryGetValue(seed.code, out string otherCode))
                {
                    set.AddError(fileName + ": código " + seed.code + " repetido (también en " + otherCode + ").");
                    continue;
                }

                if (numbers.TryGetValue(seed.number, out string otherNumber))
                {
                    set.AddError(fileName + ": número " + seed.number + " repetido (también en " + otherNumber + ").");
                }
                else
                {
                    numbers.Add(seed.number, fileName);
                }

                codes.Add(seed.code, fileName);
                set.Add(seed);
            }
        }

        /// <summary>Parsea un seed; si falla o le falta algo obligatorio, anota el error en <paramref name="set"/> y devuelve null.</summary>
        public static SeedDto Parse(string json, string sourceName, SeedSet set)
        {
            SeedDto seed;
            try
            {
                seed = JsonUtility.FromJson<SeedDto>(json);
            }
            catch (ArgumentException exception)
            {
                set.AddError(sourceName + ": JSON inválido (" + exception.Message + ").");
                return null;
            }

            if (seed == null)
            {
                set.AddError(sourceName + ": JSON vacío.");
                return null;
            }

            var errors = new List<string>();
            Validate(seed, errors);
            for (int i = 0; i < errors.Count; i++)
            {
                set.AddError(sourceName + ": " + errors[i]);
            }

            return errors.Count == 0 ? seed : null;
        }

        /// <summary>Lo que el pipeline exige del seed (valores de enums, campos obligatorios, tiempos).</summary>
        public static void Validate(SeedDto seed, List<string> errors)
        {
            if (seed.schema != 1 && seed.schema != 2)
            {
                errors.Add("schema = " + seed.schema + " (se espera 1 o 2)");
            }

            if (seed.schema == 2)
            {
                SeedTuningDto tuning = seed.tuning ?? new SeedTuningDto();
                CheckEnum<EffectControlKind>(tuning.control, "tuning.control", errors);
                SeedGameDto game = seed.game ?? new SeedGameDto();
                if (string.IsNullOrEmpty(game.origin))
                {
                    errors.Add("falta game.origin (esquema 2)");
                }

                if (game.levels == null || game.levels.Length == 0)
                {
                    errors.Add("game.levels está vacío (esquema 2)");
                }
            }

            if (string.IsNullOrEmpty(seed.code))
            {
                errors.Add("falta code");
            }

            if (string.IsNullOrEmpty(seed.slug))
            {
                errors.Add("falta slug");
            }

            if (string.IsNullOrEmpty(seed.name))
            {
                errors.Add("falta name");
            }

            if (seed.number < 1)
            {
                errors.Add("number debe ser 1 o más");
            }

            if (!(seed.loopSeconds > 0f))
            {
                errors.Add("loopSeconds debe ser mayor que 0");
            }

            CheckEnum<EffectCategory>(seed.category, "category", errors);
            CheckEnum<EffectMethod>(seed.method, "method", errors);
            CheckEnum<DynamicDriver>(seed.dynamicDriver, "dynamicDriver", errors);
            CheckEnum<StationKind>(seed.station != null ? seed.station.kind : null, "station.kind", errors);

            SeedChecksDto checks = seed.checks ?? new SeedChecksDto();
            string[] values = CheckValues(checks);
            for (int i = 0; i < values.Length; i++)
            {
                CheckEnum<TriState>(values[i], "checks." + CheckKeys[i], errors);
            }
        }

        /// <summary>Las claves de <c>checks</c> del seed, en el orden de la ficha (ConsignaChecks).</summary>
        public static readonly string[] CheckKeys =
        {
            "vertexDisplacement", "dynamicByCode", "cursadaMethod", "trigonometry", "vectorOps",
            "subgraphs", "stickyNotes", "cleanProperties", "playerInteraction", "ownAssets",
        };

        /// <summary>Copia todo lo declarado del seed a la definición (no toca Measured ni Integrated).</summary>
        public static void Apply(SeedDto seed, EffectDefinition definition)
        {
            definition.Code = seed.code;
            definition.Slug = seed.slug;
            definition.DisplayName = seed.name;
            definition.Description = seed.description ?? string.Empty;
            definition.Number = seed.number;
            definition.Category = ParseEnum<EffectCategory>(seed.category);
            definition.Method = ParseEnum<EffectMethod>(seed.method);
            definition.Driver = ParseEnum<DynamicDriver>(seed.dynamicDriver);
            definition.Titular = seed.titular;
            definition.LoopSeconds = seed.loopSeconds;
            definition.CaptureAtSeconds = seed.captureAtSeconds;
            definition.Declared = ToChecks(seed.checks ?? new SeedChecksDto());
            definition.GraphPaths = Copy(seed.graphs);
            definition.Models = Copy(seed.models);
            definition.Composes = Copy(seed.composes);
            definition.Listens = Copy(seed.listens);
            ApplyV2(seed, definition);

            SeedStationDto station = seed.station ?? new SeedStationDto();
            StationLayout layout = definition.Station;
            layout.Row = station.row;
            layout.Column = station.column;
            layout.Kind = ParseEnum<StationKind>(station.kind);
            layout.Interactive = station.interactive;
            layout.Span = station.span > 0 ? station.span : 1;
            definition.Station = layout;

            SeedCaptureDto capture = seed.capture ?? new SeedCaptureDto();
            CaptureThresholds thresholds = definition.Capture;
            thresholds.MinChangedVsNeutral = capture.minChangedVsNeutral;
            thresholds.MinChangedOverTime = capture.minChangedOverTime;
            definition.Capture = thresholds;
        }

        /// <summary>
        /// Lo del catálogo v2: versión del seed y, con esquema 2, <c>tuning</c> y <c>game</c>. Con esquema 1 la clase de
        /// control sale de <see cref="EffectRoster"/> (encendido por defecto) y no hay datos de juego.
        /// </summary>
        public static void ApplyV2(SeedDto seed, EffectDefinition definition)
        {
            definition.SchemaVersion = seed.schema;
            if (seed.schema >= 2)
            {
                SeedTuningDto tuning = seed.tuning ?? new SeedTuningDto();
                definition.Tuning = new EffectTuningDefaults
                {
                    Control = ParseEnum<EffectControlKind>(tuning.control),
                    WarnWhenDisabled = tuning.warnWhenDisabled,
                    DefaultEnabled = tuning.defaultEnabled,
                };
                SeedGameDto game = seed.game ?? new SeedGameDto();
                definition.Game = new GameUsage { Origin = game.origin ?? string.Empty, Levels = Copy(game.levels) };
                return;
            }

            bool known = EffectRoster.TryFind(seed.code, out EffectRosterEntry entry);
            definition.Tuning = new EffectTuningDefaults
            {
                Control = known ? entry.Control : EffectControlKind.Event,
                WarnWhenDisabled = known && entry.WarnWhenDisabled,
                DefaultEnabled = true,
            };
            definition.Game = new GameUsage { Origin = string.Empty, Levels = new string[0] };
        }

        public static ConsignaChecks ToChecks(SeedChecksDto dto)
        {
            var checks = new ConsignaChecks
            {
                VertexDisplacement = ParseEnum<TriState>(dto.vertexDisplacement),
                DynamicByCode = ParseEnum<TriState>(dto.dynamicByCode),
                CursadaMethod = ParseEnum<TriState>(dto.cursadaMethod),
                Trigonometry = ParseEnum<TriState>(dto.trigonometry),
                VectorOps = ParseEnum<TriState>(dto.vectorOps),
                Subgraphs = ParseEnum<TriState>(dto.subgraphs),
                StickyNotes = ParseEnum<TriState>(dto.stickyNotes),
                CleanProperties = ParseEnum<TriState>(dto.cleanProperties),
                PlayerInteraction = ParseEnum<TriState>(dto.playerInteraction),
                OwnAssets = ParseEnum<TriState>(dto.ownAssets),
            };
            return checks;
        }

        private static string[] CheckValues(SeedChecksDto c)
        {
            return new[]
            {
                c.vertexDisplacement, c.dynamicByCode, c.cursadaMethod, c.trigonometry, c.vectorOps,
                c.subgraphs, c.stickyNotes, c.cleanProperties, c.playerInteraction, c.ownAssets,
            };
        }

        private static void CheckEnum<T>(string value, string field, List<string> errors) where T : struct
        {
            if (string.IsNullOrEmpty(value) || !TryParseEnum(value, out T _))
            {
                errors.Add(field + " = \"" + value + "\" no es un valor de " + typeof(T).Name + " ("
                    + string.Join(", ", Enum.GetNames(typeof(T))) + ")");
            }
        }

        private static bool TryParseEnum<T>(string value, out T result) where T : struct
        {
            result = default;
            if (string.IsNullOrEmpty(value) || char.IsDigit(value[0]) || value[0] == '-')
            {
                return false;   // los seeds usan nombres, nunca números
            }

            return Enum.TryParse(value, false, out result) && Enum.IsDefined(typeof(T), result);
        }

        private static T ParseEnum<T>(string value) where T : struct
        {
            if (!TryParseEnum(value, out T result))
            {
                throw new FormatException("\"" + value + "\" no es un valor de " + typeof(T).Name + ".");
            }

            return result;
        }

        private static string[] Copy(string[] values)
        {
            if (values == null)
            {
                return new string[0];
            }

            var copy = new string[values.Length];
            Array.Copy(values, copy, values.Length);
            return copy;
        }
    }
}
