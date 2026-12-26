// VFXFinal · WP-12 · contrato v2-SP
using System.Collections.Generic;
using System.Text;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Parte un nombre de prefab o de objeto en palabras: separa por todo lo que no es letra (guiones bajos, espacios,
    /// números, paréntesis de <c>(Clone)</c> o <c>(3)</c>) y por mayúscula después de minúscula
    /// (<c>ArbustoSeco</c> -> arbusto, seco). Una tira de mayúsculas es una sola palabra (<c>AYUNTAMIENTO</c>).
    /// Devuelve minúsculas sin tildes. Sin estado.
    /// </summary>
    public static class NameTokenizer
    {
        /// <summary>Agrega a <paramref name="into"/> las palabras de <paramref name="name"/>. Devuelve cuántas agregó.</summary>
        public static int Tokenize(string name, List<string> into)
        {
            if (string.IsNullOrEmpty(name))
            {
                return 0;
            }

            int added = 0;
            var current = new StringBuilder(16);
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (!char.IsLetter(c))
                {
                    added += FlushToken(current, into);
                    continue;
                }

                if (current.Length > 0 && char.IsUpper(c))
                {
                    char previous = name[i - 1];
                    bool afterLower = char.IsLower(previous);
                    bool endOfCapsRun = char.IsUpper(previous) && i + 1 < name.Length && char.IsLower(name[i + 1]);
                    if (afterLower || endOfCapsRun)
                    {
                        added += FlushToken(current, into);
                    }
                }

                current.Append(c);
            }

            added += FlushToken(current, into);
            return added;
        }

        /// <summary>Minúsculas y sin tildes (á é í ó ú ü ñ).</summary>
        public static string Normalize(string word)
        {
            if (string.IsNullOrEmpty(word))
            {
                return string.Empty;
            }

            var sb = new StringBuilder(word.Length);
            for (int i = 0; i < word.Length; i++)
            {
                sb.Append(Fold(char.ToLowerInvariant(word[i])));
            }

            return sb.ToString();
        }

        private static int FlushToken(StringBuilder current, List<string> into)
        {
            if (current.Length == 0)
            {
                return 0;
            }

            into.Add(Normalize(current.ToString()));
            current.Length = 0;
            return 1;
        }

        private static char Fold(char c)
        {
            switch (c)
            {
                case 'á':
                case 'à':
                case 'ä':
                    return 'a';
                case 'é':
                case 'è':
                case 'ë':
                    return 'e';
                case 'í':
                case 'ì':
                case 'ï':
                    return 'i';
                case 'ó':
                case 'ò':
                case 'ö':
                    return 'o';
                case 'ú':
                case 'ù':
                case 'ü':
                    return 'u';
                case 'ñ':
                    return 'n';
                default:
                    return c;
            }
        }
    }
}
