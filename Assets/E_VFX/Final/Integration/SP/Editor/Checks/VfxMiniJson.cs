// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Lector de JSON mínimo y sin dependencias de Unity (así lo prueban la autoprueba y la verificación fuera del
    /// Editor). Devuelve <c>Dictionary&lt;string, object&gt;</c>, <c>List&lt;object&gt;</c>, <c>string</c>, <c>double</c>,
    /// <c>bool</c> o <c>null</c>. Lanza <see cref="FormatException"/> si el texto no es JSON válido.
    /// </summary>
    public static class VfxMiniJson
    {
        public static object Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            int i = 0;
            object value = Value(text, ref i);
            Skip(text, ref i);
            if (i != text.Length)
            {
                throw new FormatException("JSON: sobra texto en la posición " + i);
            }

            return value;
        }

        /// <summary>Texto JSON de una cadena (con comillas y escapes).</summary>
        public static string Quote(string s)
        {
            if (s == null)
            {
                return "null";
            }

            var sb = new StringBuilder(s.Length + 2);
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                        {
                            sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            sb.Append(c);
                        }

                        break;
                }
            }

            sb.Append('"');
            return sb.ToString();
        }

        private static void Skip(string t, ref int i)
        {
            while (i < t.Length && char.IsWhiteSpace(t[i]))
            {
                i++;
            }
        }

        private static object Value(string t, ref int i)
        {
            Skip(t, ref i);
            if (i >= t.Length)
            {
                throw new FormatException("JSON: terminó antes de tiempo");
            }

            char c = t[i];
            if (c == '{')
            {
                return Obj(t, ref i);
            }

            if (c == '[')
            {
                return Arr(t, ref i);
            }

            if (c == '"')
            {
                return Str(t, ref i);
            }

            if (Matches(t, i, "true"))
            {
                i += 4;
                return true;
            }

            if (Matches(t, i, "false"))
            {
                i += 5;
                return false;
            }

            if (Matches(t, i, "null"))
            {
                i += 4;
                return null;
            }

            return Num(t, ref i);
        }

        private static bool Matches(string t, int i, string word) => string.CompareOrdinal(t, i, word, 0, word.Length) == 0;

        private static Dictionary<string, object> Obj(string t, ref int i)
        {
            var d = new Dictionary<string, object>(StringComparer.Ordinal);
            i++;
            Skip(t, ref i);
            if (i < t.Length && t[i] == '}')
            {
                i++;
                return d;
            }

            while (true)
            {
                Skip(t, ref i);
                if (i >= t.Length || t[i] != '"')
                {
                    throw new FormatException("JSON: se esperaba una clave en " + i);
                }

                string key = Str(t, ref i);
                Skip(t, ref i);
                if (i >= t.Length || t[i] != ':')
                {
                    throw new FormatException("JSON: se esperaba ':' en " + i);
                }

                i++;
                d[key] = Value(t, ref i);
                Skip(t, ref i);
                if (i < t.Length && t[i] == ',')
                {
                    i++;
                    continue;
                }

                if (i < t.Length && t[i] == '}')
                {
                    i++;
                    return d;
                }

                throw new FormatException("JSON: se esperaba ',' o '}' en " + i);
            }
        }

        private static List<object> Arr(string t, ref int i)
        {
            var l = new List<object>();
            i++;
            Skip(t, ref i);
            if (i < t.Length && t[i] == ']')
            {
                i++;
                return l;
            }

            while (true)
            {
                l.Add(Value(t, ref i));
                Skip(t, ref i);
                if (i < t.Length && t[i] == ',')
                {
                    i++;
                    continue;
                }

                if (i < t.Length && t[i] == ']')
                {
                    i++;
                    return l;
                }

                throw new FormatException("JSON: se esperaba ',' o ']' en " + i);
            }
        }

        private static string Str(string t, ref int i)
        {
            var sb = new StringBuilder();
            i++;
            while (i < t.Length)
            {
                char c = t[i++];
                if (c == '"')
                {
                    return sb.ToString();
                }

                if (c != '\\')
                {
                    sb.Append(c);
                    continue;
                }

                if (i >= t.Length)
                {
                    break;
                }

                char e = t[i++];
                switch (e)
                {
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u':
                        if (i + 4 > t.Length)
                        {
                            throw new FormatException("JSON: escape \\u corto");
                        }

                        sb.Append((char)int.Parse(t.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                        i += 4;
                        break;
                    default: sb.Append(e); break;
                }
            }

            throw new FormatException("JSON: cadena sin cerrar");
        }

        private static double Num(string t, ref int i)
        {
            int start = i;
            while (i < t.Length && "+-0123456789.eE".IndexOf(t[i]) >= 0)
            {
                i++;
            }

            if (i == start)
            {
                throw new FormatException("JSON: valor inesperado en " + start);
            }

            return double.Parse(t.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture);
        }
    }
}
