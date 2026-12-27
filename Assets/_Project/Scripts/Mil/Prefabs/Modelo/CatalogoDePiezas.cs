using System;
using System.Collections.Generic;
using System.Linq;

namespace SP.Mil.Piezas.Modelo
{
    // Lee las fichas de texto (un archivo por familia). El texto lo entrega quien pueda leerlo (Vista/FuenteDeFichas): el modelo no toca el motor.
    public sealed class CatalogoDePiezas : ICatalogo<FichaDePieza>
    {
        public static Func<IReadOnlyDictionary<string, string>> Fuente { get; set; }   // nombre de familia -> contenido
        public static Func<string> FuenteDeConteo { get; set; }
        static CatalogoDePiezas actual;
        public static CatalogoDePiezas Actual
        {
            get
            {
                if (actual == null || actual.todos.Count == 0) actual = new CatalogoDePiezas(Fuente?.Invoke(), FuenteDeConteo?.Invoke());
                return actual;
            }
        }
        public static void Recargar() => actual = null;

        readonly List<FichaDePieza> todos = new List<FichaDePieza>();
        readonly Dictionary<string, FichaDePieza> porId = new Dictionary<string, FichaDePieza>(StringComparer.Ordinal);
        readonly Dictionary<string, List<FichaDePieza>> porFamilia = new Dictionary<string, List<FichaDePieza>>(StringComparer.Ordinal);
        readonly HashSet<string> variantes = new HashSet<string>(StringComparer.Ordinal);
        public readonly List<string> Errores = new List<string>();

        public IReadOnlyList<FichaDePieza> Todos => todos;
        public IReadOnlyList<string> Familias { get; private set; } = new List<string>();
        public int Distintos { get; private set; }
        public FichaDePieza Buscar(string id) => id != null && porId.TryGetValue(id, out var f) ? f : null;
        public IReadOnlyList<FichaDePieza> Familia(string nombre) => porFamilia.TryGetValue(nombre, out var l) ? l : new List<FichaDePieza>();
        public bool EsVariante(string id) => variantes.Contains(id);

        public CatalogoDePiezas(IReadOnlyDictionary<string, string> archivos, string conteo = null)
        {
            if (archivos != null)
                foreach (var nombre in archivos.Keys.OrderBy(k => k, StringComparer.Ordinal))
                    LeerFamilia(nombre, archivos[nombre]);
            Familias = porFamilia.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();
            if (conteo == null) return;
            foreach (var linea in conteo.Split('\n'))
            {
                var t = linea.Trim();
                if (t.StartsWith("distintos=") && int.TryParse(t.Substring(10), out var n)) Distintos = n;
                else if (t.StartsWith("variante ")) { int p = t.IndexOf(':'); if (p > 9) variantes.Add(t.Substring(9, p - 9).Trim()); }
            }
        }

        // Primera linea util: "@clase=Arma". Comentarios con '#'.
        void LeerFamilia(string familia, string contenido)
        {
            ClaseDePieza? clase = null;
            int n = 0;
            foreach (var cruda in contenido.Split('\n'))
            {
                n++;
                var linea = cruda.Trim().TrimStart('\uFEFF');
                if (linea.Length == 0 || linea[0] == '#') continue;
                if (linea.StartsWith("@clase="))
                {
                    if (Enum.TryParse(linea.Substring(7).Trim(), out ClaseDePieza c)) clase = c; else Errores.Add($"{familia}:{n} clase desconocida");
                    continue;
                }
                var p = linea.Split('|');
                if (p.Length != 6 || !int.TryParse(p[1], out var semilla) || !p[2].StartsWith("E:") || !p[3].StartsWith("D:") || !p[4].StartsWith("C:"))
                { Errores.Add($"{familia}:{n} fila mal formada"); continue; }
                if (clase == null) { Errores.Add($"{familia}: falta @clase"); return; }
                var id = p[0].Trim();
                if (!id.StartsWith(familia + "-")) { Errores.Add($"{familia}:{n} id '{id}' no es <familia>-<nn>"); continue; }
                if (porId.ContainsKey(id)) { Errores.Add($"{familia}:{n} id repetido {id}"); continue; }
                var f = new FichaDePieza(id, familia, semilla, clase.Value, Pares(p[2]), Pares(p[3]), Pares(p[4]),
                    p[5].Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray());
                porId[id] = f; todos.Add(f);
                if (!porFamilia.TryGetValue(familia, out var l)) porFamilia[familia] = l = new List<FichaDePieza>();
                l.Add(f);
            }
        }

        static Dictionary<string, string> Pares(string campo)
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var kv in campo.Substring(2).Split(';'))
            {
                int i = kv.IndexOf('=');
                if (i > 0) d[kv.Substring(0, i).Trim()] = kv.Substring(i + 1).Trim();
            }
            return d;
        }
    }
}
