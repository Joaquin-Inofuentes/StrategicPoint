// VFXFinal · WP-19 · contrato v1
using System;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>Códigos de salida de <see cref="BatchEntry"/> (anexo D, sección 4).</summary>
    public static class ExitCodes
    {
        /// <summary>Todo correcto.</summary>
        public const int Ok = 0;

        /// <summary>Excepción no atrapada (la da Unity por su cuenta; el pipeline intenta no llegar acá).</summary>
        public const int Unhandled = 1;

        /// <summary>Un paso o un builder de la generación falló (lo nombra el reporte <c>generate_*.json</c>).</summary>
        public const int Generation = 10;

        /// <summary>La generación terminó, pero hay errores de shader/VFX, grafos con faltas o checks que mienten.</summary>
        public const int Validation = 11;

        /// <summary>El build de humo falló.</summary>
        public const int Build = 12;

        /// <summary>Las capturas (o su lista de pendientes) fallaron.</summary>
        public const int Capture = 13;

        /// <summary>Texto corto para el log.</summary>
        public static string Describe(int code)
        {
            switch (code)
            {
                case Ok: return "0 (correcto)";
                case Unhandled: return "1 (excepción no atrapada)";
                case Generation: return "10 (error de generación)";
                case Validation: return "11 (error de validación)";
                case Build: return "12 (error de build)";
                case Capture: return "13 (error de captura)";
                default: return code + " (desconocido)";
            }
        }
    }

    /// <summary>
    /// Argumentos propios de la línea de comandos (<c>-vfxOnly</c>, <c>-vfxOut</c>, <c>-vfxReports</c>), leídos de
    /// <c>System.Environment.GetCommandLineArgs()</c> (anexo D, sección 4).
    /// </summary>
    public static class CommandLineArgs
    {
        public const string Only = "-vfxOnly";
        public const string Out = "-vfxOut";
        public const string Reports = "-vfxReports";

        /// <summary>INT-3: bandera sin valor; la generación no corta en el primer builder que lanza (sigue y sale 10 al final).</summary>
        public const string Continue = "-vfxContinue";

        /// <summary>Valor que sigue a <paramref name="name"/> en la línea de comandos actual; null si no está.</summary>
        public static string Value(string name)
        {
            return Value(Environment.GetCommandLineArgs(), name);
        }

        /// <summary>INT-3: true si la bandera <paramref name="name"/> está en la línea de comandos actual.</summary>
        public static bool Has(string name)
        {
            return Has(Environment.GetCommandLineArgs(), name);
        }

        /// <summary>INT-3: true si la bandera <paramref name="name"/> está en <paramref name="args"/> (sin distinguir mayúsculas).</summary>
        public static bool Has(string[] args, string name)
        {
            if (args == null || string.IsNullOrEmpty(name))
            {
                return false;
            }

            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Valor que sigue a <paramref name="name"/> en <paramref name="args"/> (sin distinguir mayúsculas); null si no
        /// está, si es el último argumento o si lo que sigue es otra opción (empieza con '-').
        /// </summary>
        public static string Value(string[] args, string name)
        {
            if (args == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    string value = args[i + 1];
                    if (string.IsNullOrEmpty(value) || (value.Length > 1 && value[0] == '-' && !char.IsDigit(value[1])))
                    {
                        return null;
                    }

                    return value.Trim().Trim('"');
                }
            }

            return null;
        }
    }

    /// <summary>
    /// INT-3: lista de códigos de <c>-vfxOnly</c> separados por coma ("SH-OP-01,PP-03"). Un texto vacío = todos.
    /// </summary>
    public static class EffectCodeList
    {
        /// <summary>Códigos sin espacios ni repetidos, en el orden dado; vacío si <paramref name="list"/> es vacío.</summary>
        public static string[] Parse(string list)
        {
            if (string.IsNullOrWhiteSpace(list))
            {
                return Array.Empty<string>();
            }

            string[] parts = list.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            var result = new System.Collections.Generic.List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                string code = parts[i].Trim().Trim('"');
                if (code.Length > 0 && !result.Contains(code))
                {
                    result.Add(code);
                }
            }

            return result.ToArray();
        }

        /// <summary>true si <paramref name="list"/> está vacío (= todos) o contiene <paramref name="code"/> (ordinal).</summary>
        public static bool Matches(string list, string code)
        {
            string[] codes = Parse(list);
            if (codes.Length == 0)
            {
                return true;
            }

            return Array.IndexOf(codes, code ?? string.Empty) >= 0;
        }
    }
}
