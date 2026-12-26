// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Globalization;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Argumentos del arnés de medición del ejecutable (anexo F SP, 6.1), leídos sin Unity:
    /// <code>StrategicPoint.exe -vfxmetrics &lt;tramo&gt; [-vfxmetrics-out &lt;carpeta&gt;] [-vfxmetrics-rep N]
    ///     [-vfxmetrics-seg 30] [-vfxmetrics-espera 8] [-vfxmetrics-carga 0.5] [-vfxoff]</code>
    /// Tramo: <c>cuarteles</c> (o <c>bosque</c>, <c>1</c>) → objetivo 1; <c>ruta</c> (<c>huir</c>, <c>4</c>) → 4;
    /// <c>ciudad</c> (<c>5</c>) → 5. Sin <c>-vfxmetrics</c>, <see cref="Requested"/> es false y el arnés no hace nada (un
    /// jugador nunca lo dispara). Con un valor inválido, <see cref="Error"/> dice cuál.
    /// </summary>
    public sealed class MetricsArguments
    {
        public const string Flag = "-vfxmetrics";
        public const string OutFlag = "-vfxmetrics-out";
        public const string RepetitionFlag = "-vfxmetrics-rep";
        public const string SecondsFlag = "-vfxmetrics-seg";
        public const string WarmupFlag = "-vfxmetrics-espera";
        public const string LoadFlag = "-vfxmetrics-carga";
        public const string OffFlag = "-vfxoff";

        private MetricsArguments()
        {
        }

        public bool Requested { get; private set; }

        /// <summary>Motivo si algo no se pudo leer (null si está bien).</summary>
        public string Error { get; private set; }

        /// <summary>"Cuarteles", "Ruta" o "Ciudad".</summary>
        public string Segment { get; private set; } = string.Empty;

        /// <summary>Objetivo de la Operación al que se salta (1, 4 o 5).</summary>
        public int Objective { get; private set; }

        /// <summary>Carpeta de salida (null = la de datos del producto).</summary>
        public string OutputDirectory { get; private set; }

        public int Repetition { get; private set; } = 1;

        public float MeasureSeconds { get; private set; } = 30f;

        public float WarmupSeconds { get; private set; } = 8f;

        /// <summary>Fracción de la carga del check de estrés (1 = 30 explosiones y 200 impactos por corrida).</summary>
        public float LoadScale { get; private set; } = 0.5f;

        /// <summary>true con <c>-vfxoff</c>: la corrida es la referencia apagada.</summary>
        public bool EffectsOff { get; private set; }

        public string Mode => EffectsOff ? PerfRun.ModeOff : PerfRun.ModeOn;

        public static MetricsArguments Parse(string[] args)
        {
            var result = new MetricsArguments();
            if (args == null)
            {
                return result;
            }

            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (string.Equals(a, OffFlag, StringComparison.OrdinalIgnoreCase))
                {
                    result.EffectsOff = true;
                }
                else if (string.Equals(a, Flag, StringComparison.OrdinalIgnoreCase))
                {
                    result.Requested = true;
                    string value = Next(args, i);
                    if (value == null || !TrySegment(value, out string segment, out int objective))
                    {
                        result.Fail(Flag + " necesita un tramo (cuarteles, ruta o ciudad); llegó '" + (value ?? "nada") + "'");
                    }
                    else
                    {
                        result.Segment = segment;
                        result.Objective = objective;
                        i++;
                    }
                }
                else if (string.Equals(a, OutFlag, StringComparison.OrdinalIgnoreCase))
                {
                    result.OutputDirectory = Next(args, i);
                    if (result.OutputDirectory == null)
                    {
                        result.Fail(OutFlag + " necesita una carpeta");
                    }
                    else
                    {
                        i++;
                    }
                }
                else if (string.Equals(a, RepetitionFlag, StringComparison.OrdinalIgnoreCase))
                {
                    if (TryInt(Next(args, i), 1, 99, out int rep)) { result.Repetition = rep; i++; }
                    else result.Fail(RepetitionFlag + " necesita un entero de 1 a 99");
                }
                else if (string.Equals(a, SecondsFlag, StringComparison.OrdinalIgnoreCase))
                {
                    if (TryFloat(Next(args, i), 5f, 600f, out float s)) { result.MeasureSeconds = s; i++; }
                    else result.Fail(SecondsFlag + " necesita segundos entre 5 y 600");
                }
                else if (string.Equals(a, WarmupFlag, StringComparison.OrdinalIgnoreCase))
                {
                    if (TryFloat(Next(args, i), 0f, 120f, out float s)) { result.WarmupSeconds = s; i++; }
                    else result.Fail(WarmupFlag + " necesita segundos entre 0 y 120");
                }
                else if (string.Equals(a, LoadFlag, StringComparison.OrdinalIgnoreCase))
                {
                    if (TryFloat(Next(args, i), 0f, 4f, out float s)) { result.LoadScale = s; i++; }
                    else result.Fail(LoadFlag + " necesita una fracción entre 0 y 4");
                }
            }

            return result;
        }

        /// <summary>Tramo canónico y objetivo para un nombre o número (sin distinguir mayúsculas).</summary>
        public static bool TrySegment(string value, out string segment, out int objective)
        {
            switch ((value ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "cuarteles":
                case "bosque":
                case "infiltrar":
                case "1":
                    segment = "Cuarteles";
                    objective = 1;
                    return true;
                case "ruta":
                case "huir":
                case "4":
                    segment = "Ruta";
                    objective = 4;
                    return true;
                case "ciudad":
                case "resistir":
                case "5":
                    segment = "Ciudad";
                    objective = 5;
                    return true;
                default:
                    segment = string.Empty;
                    objective = 0;
                    return false;
            }
        }

        private void Fail(string message)
        {
            if (Error == null)
            {
                Error = message;
            }
        }

        private static string Next(string[] args, int i)
        {
            return i + 1 < args.Length && !args[i + 1].StartsWith("-", StringComparison.Ordinal) ? args[i + 1] : null;
        }

        private static bool TryInt(string s, int min, int max, out int value)
        {
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= min && value <= max;
        }

        private static bool TryFloat(string s, float min, float max, out float value)
        {
            return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && !float.IsNaN(value) && value >= min && value <= max;
        }
    }
}
