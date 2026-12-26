// VFXFinal · G2b (Integrador) · PED-G2a-02 · contrato v2-SP
// Subgrafos F2 estables al regenerar. Shader Graph le da a cada propiedad un GUID aleatorio y el SubGraphNode de un grafo
// padre guarda m_PropertyIds derivados de ese GUID: al regenerar un SGS_* suelto (menú, batch o la prueba de EditMode), los
// grafos LG que lo usan perdían conexiones. Acá: (1) el GUID de cada propiedad pasa a ser función del nombre del subgrafo
// y de la referencia de la propiedad; (2) si lo regenerado es igual al archivo anterior salvo los m_ObjectId aleatorios y
// el orden de m_Edges, se deja el archivo anterior byte a byte (git no ve cambios). Sólo texto: no toca el DSL de Fase 1.
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace DaVinci.VFXFinal.Editor.F2
{
    public static class F2StableIds
    {
        private static readonly Regex Hex = new Regex("\"([0-9a-f]{32})\"", RegexOptions.CultureInvariant);
        private static readonly Regex ObjectId = new Regex("\"m_ObjectId\"\\s*:\\s*\"([0-9a-f]{32})\"", RegexOptions.CultureInvariant);
        private static readonly Regex PropertyGuid = new Regex(
            "\"m_GuidSerialized\"\\s*:\\s*\"([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12})\"", RegexOptions.CultureInvariant);
        private static readonly Regex DefaultReference = new Regex("\"m_DefaultReferenceName\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.CultureInvariant);
        private static readonly Regex OverrideReference = new Regex("\"m_OverrideReferenceName\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.CultureInvariant);

        /// <summary>GUID fijo de una propiedad: MD5 de "VFXF.F2/&lt;subgrafo&gt;/&lt;referencia&gt;".</summary>
        public static string GuidFor(string graphName, string reference)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes("VFXF.F2/" + graphName + "/" + reference));
                return new Guid(hash).ToString("D");
            }
        }

        /// <summary>El texto del subgrafo con el GUID de cada propiedad reemplazado por <see cref="GuidFor"/>.</summary>
        public static string WithStableGuids(string text, string graphName)
        {
            var replacements = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string document in SplitObjects(text))
            {
                Match guid = PropertyGuid.Match(document);
                if (!guid.Success)
                {
                    continue;
                }

                Match custom = OverrideReference.Match(document);
                Match generated = DefaultReference.Match(document);
                string reference = custom.Success && custom.Groups[1].Value.Length > 0 ? custom.Groups[1].Value
                    : generated.Success ? generated.Groups[1].Value : null;
                if (!string.IsNullOrEmpty(reference))
                {
                    replacements[guid.Groups[1].Value] = GuidFor(graphName, reference);
                }
            }

            foreach (KeyValuePair<string, string> pair in replacements)
            {
                text = text.Replace(pair.Key, pair.Value);
            }

            return text;
        }

        /// <summary>Iguales salvo los m_ObjectId (que se renumeran recorriendo desde GraphData) y el orden de m_Edges.</summary>
        public static bool SameStructure(string a, string b)
        {
            return string.Equals(Canonical(a), Canonical(b), StringComparison.Ordinal);
        }

        /// <summary>Forma canónica: documentos en orden de descubrimiento desde el primero, ids como fichas, aristas ordenadas.</summary>
        public static string Canonical(string text)
        {
            List<string> documents = SplitObjects(text);
            if (documents.Count == 0)
            {
                return string.Empty;
            }

            var byId = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string document in documents)
            {
                Match id = ObjectId.Match(document);
                if (id.Success && !byId.ContainsKey(id.Groups[1].Value))
                {
                    byId.Add(id.Groups[1].Value, document);
                }
            }

            Match rootId = ObjectId.Match(documents[0]);
            if (!rootId.Success)
            {
                return text;
            }

            var tokens = new Dictionary<string, int>(StringComparer.Ordinal) { { rootId.Groups[1].Value, 0 } };
            var queue = new List<string> { rootId.Groups[1].Value };
            for (int q = 0; q < queue.Count; q++)
            {
                foreach (Match match in Hex.Matches(byId[queue[q]]))
                {
                    string id = match.Groups[1].Value;
                    if (byId.ContainsKey(id) && !tokens.ContainsKey(id))
                    {
                        tokens.Add(id, tokens.Count);
                        queue.Add(id);
                    }
                }
            }

            var builder = new StringBuilder();
            for (int q = 0; q < queue.Count; q++)
            {
                string document = Hex.Replace(byId[queue[q]], m => tokens.TryGetValue(m.Groups[1].Value, out int t) ? "\"T" + t + "\"" : "\"??\"");
                if (q == 0)
                {
                    document = SortArray(document, "m_Edges");
                }

                builder.Append(document).Append('\n');
            }

            builder.Append("sueltos=").Append(byId.Count - queue.Count);
            return builder.ToString();
        }

        /// <summary>Los objetos {…} de primer nivel del texto (fuera de cadenas).</summary>
        public static List<string> SplitObjects(string text)
        {
            var result = new List<string>();
            int depth = 0;
            int start = -1;
            bool inString = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (inString)
                {
                    if (c == '\\')
                    {
                        i++;
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }
                }
                else if (c == '"')
                {
                    inString = true;
                }
                else if (c == '{')
                {
                    if (depth == 0)
                    {
                        start = i;
                    }

                    depth++;
                }
                else if (c == '}')
                {
                    depth--;
                    if (depth == 0 && start >= 0)
                    {
                        result.Add(text.Substring(start, i - start + 1));
                    }
                }
            }

            return result;
        }

        private static string SortArray(string document, string key)
        {
            int k = document.IndexOf("\"" + key + "\"", StringComparison.Ordinal);
            int open = k < 0 ? -1 : document.IndexOf('[', k);
            if (open < 0)
            {
                return document;
            }

            int depth = 0;
            bool inString = false;
            for (int i = open; i < document.Length; i++)
            {
                char c = document[i];
                if (inString)
                {
                    if (c == '\\')
                    {
                        i++;
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }
                }
                else if (c == '"')
                {
                    inString = true;
                }
                else if (c == '[')
                {
                    depth++;
                }
                else if (c == ']' && --depth == 0)
                {
                    List<string> items = SplitObjects(document.Substring(open + 1, i - open - 1));
                    for (int n = 0; n < items.Count; n++)
                    {
                        items[n] = items[n].Trim();
                    }

                    items.Sort(StringComparer.Ordinal);
                    return document.Substring(0, open) + "[" + string.Join(",", items) + "]" + document.Substring(i + 1);
                }
            }

            return document;
        }
    }
}
