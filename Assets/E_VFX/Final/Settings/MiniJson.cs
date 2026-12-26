// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Lector JSON mínimo y estricto, sin dependencias del motor (se prueba fuera de Unity). Árbol: objeto =
    /// <c>Dictionary&lt;string, object&gt;</c>, arreglo = <c>List&lt;object&gt;</c>, número = <c>double</c>, texto =
    /// <c>string</c>, <c>bool</c>, <c>null</c>. Rechaza lo que no es JSON válido (comas finales, NaN, texto después del
    /// valor, anidado de más de <see cref="MaxDepth"/>).
    /// </summary>
    public static class MiniJson
    {
        /// <summary>Profundidad máxima de anidado.</summary>
        public const int MaxDepth = 32;

        /// <summary>Lee un documento. false (y <paramref name="error"/>) si no es JSON válido.</summary>
        public static bool TryParse(string text, out object value, out string error)
        {
            value = null;
            error = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                error = "vacío";
                return false;
            }

            var parser = new Parser(text);
            try
            {
                value = parser.ParseDocument();
                return true;
            }
            catch (FormatException e)
            {
                error = e.Message;
                value = null;
                return false;
            }
        }

        /// <summary>Escribe <paramref name="s"/> entre comillas, con escapes.</summary>
        public static void WriteString(StringBuilder sb, string s)
        {
            sb.Append('"');
            if (s != null)
            {
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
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
            }

            sb.Append('"');
        }

        /// <summary>Escribe un número; un valor no finito se escribe como 0 (nunca NaN ni infinito).</summary>
        public static void WriteNumber(StringBuilder sb, float v)
        {
            if (float.IsNaN(v) || float.IsInfinity(v))
            {
                v = 0f;
            }

            sb.Append(v.ToString("R", CultureInfo.InvariantCulture));
        }

        private sealed class Parser
        {
            private readonly string _s;
            private int _i;

            public Parser(string s)
            {
                _s = s;
            }

            public object ParseDocument()
            {
                if (_s.Length > 0 && _s[0] == '\uFEFF')
                {
                    _i = 1;
                }

                object v = ParseValue(0);
                SkipWs();
                if (_i != _s.Length)
                {
                    throw Fail("texto después del valor");
                }

                return v;
            }

            private FormatException Fail(string what) => new FormatException(what + " (posición " + _i + ")");

            private void SkipWs()
            {
                while (_i < _s.Length && (_s[_i] == ' ' || _s[_i] == '\t' || _s[_i] == '\n' || _s[_i] == '\r'))
                {
                    _i++;
                }
            }

            private object ParseValue(int depth)
            {
                if (depth > MaxDepth)
                {
                    throw Fail("anidado excesivo");
                }

                SkipWs();
                if (_i >= _s.Length)
                {
                    throw Fail("fin inesperado");
                }

                char c = _s[_i];
                if (c == '{')
                {
                    return ParseObject(depth);
                }

                if (c == '[')
                {
                    return ParseArray(depth);
                }

                if (c == '"')
                {
                    return ParseString();
                }

                if (c == 't')
                {
                    Expect("true");
                    return true;
                }

                if (c == 'f')
                {
                    Expect("false");
                    return false;
                }

                if (c == 'n')
                {
                    Expect("null");
                    return null;
                }

                return ParseNumber();
            }

            private void Expect(string word)
            {
                if (string.CompareOrdinal(_s, _i, word, 0, word.Length) != 0)
                {
                    throw Fail("valor desconocido");
                }

                _i += word.Length;
            }

            private object ParseObject(int depth)
            {
                var map = new Dictionary<string, object>();
                _i++;
                SkipWs();
                if (_i < _s.Length && _s[_i] == '}')
                {
                    _i++;
                    return map;
                }

                while (true)
                {
                    SkipWs();
                    if (_i >= _s.Length || _s[_i] != '"')
                    {
                        throw Fail("se esperaba un nombre");
                    }

                    string key = ParseString();
                    SkipWs();
                    if (_i >= _s.Length || _s[_i] != ':')
                    {
                        throw Fail("se esperaba ':'");
                    }

                    _i++;
                    map[key] = ParseValue(depth + 1);
                    SkipWs();
                    if (_i >= _s.Length)
                    {
                        throw Fail("objeto sin cerrar");
                    }

                    if (_s[_i] == ',')
                    {
                        _i++;
                        continue;
                    }

                    if (_s[_i] == '}')
                    {
                        _i++;
                        return map;
                    }

                    throw Fail("se esperaba ',' o '}'");
                }
            }

            private object ParseArray(int depth)
            {
                var list = new List<object>();
                _i++;
                SkipWs();
                if (_i < _s.Length && _s[_i] == ']')
                {
                    _i++;
                    return list;
                }

                while (true)
                {
                    list.Add(ParseValue(depth + 1));
                    SkipWs();
                    if (_i >= _s.Length)
                    {
                        throw Fail("arreglo sin cerrar");
                    }

                    if (_s[_i] == ',')
                    {
                        _i++;
                        continue;
                    }

                    if (_s[_i] == ']')
                    {
                        _i++;
                        return list;
                    }

                    throw Fail("se esperaba ',' o ']'");
                }
            }

            private string ParseString()
            {
                var sb = new StringBuilder();
                _i++;
                while (true)
                {
                    if (_i >= _s.Length)
                    {
                        throw Fail("texto sin cerrar");
                    }

                    char c = _s[_i++];
                    if (c == '"')
                    {
                        return sb.ToString();
                    }

                    if (c < 0x20)
                    {
                        throw Fail("carácter de control en texto");
                    }

                    if (c != '\\')
                    {
                        sb.Append(c);
                        continue;
                    }

                    if (_i >= _s.Length)
                    {
                        throw Fail("escape incompleto");
                    }

                    char e = _s[_i++];
                    switch (e)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (_i + 4 > _s.Length
                                || !int.TryParse(_s.Substring(_i, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int code))
                            {
                                throw Fail("escape \\u inválido");
                            }

                            sb.Append((char)code);
                            _i += 4;
                            break;
                        default:
                            throw Fail("escape desconocido");
                    }
                }
            }

            private object ParseNumber()
            {
                int start = _i;
                if (_i < _s.Length && _s[_i] == '-')
                {
                    _i++;
                }

                int digits = 0;
                while (_i < _s.Length && _s[_i] >= '0' && _s[_i] <= '9')
                {
                    _i++;
                    digits++;
                }

                if (digits == 0)
                {
                    throw Fail("número inválido");
                }

                if (_i < _s.Length && _s[_i] == '.')
                {
                    _i++;
                    int frac = 0;
                    while (_i < _s.Length && _s[_i] >= '0' && _s[_i] <= '9')
                    {
                        _i++;
                        frac++;
                    }

                    if (frac == 0)
                    {
                        throw Fail("número inválido");
                    }
                }

                if (_i < _s.Length && (_s[_i] == 'e' || _s[_i] == 'E'))
                {
                    _i++;
                    if (_i < _s.Length && (_s[_i] == '+' || _s[_i] == '-'))
                    {
                        _i++;
                    }

                    int exp = 0;
                    while (_i < _s.Length && _s[_i] >= '0' && _s[_i] <= '9')
                    {
                        _i++;
                        exp++;
                    }

                    if (exp == 0)
                    {
                        throw Fail("número inválido");
                    }
                }

                if (!double.TryParse(_s.Substring(start, _i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out double d)
                    || double.IsInfinity(d))
                {
                    throw Fail("número fuera de rango");
                }

                return d;
            }
        }
    }
}
