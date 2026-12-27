using System;
using System.Collections.Generic;
using System.Linq;

namespace SP.Mil.Geo.Modelo
{
    // Catálogo leído de texto. El Modelo no sabe de dónde salen los archivos: el Controlador le pone la Fuente.
    // Un archivo por familia. Primera línea útil: @familia|nombre|grupo|Clase|bioma|solida(0/1)|cobertura(0/1)
    // Filas: id|semilla|E:k=v;…|D:k=v;…|C:k=v;…|etiqueta,etiqueta
    public sealed class CatalogoGeo : ICatalogo<FichaGeo>
    {
        public static Func<IEnumerable<string>> Fuente;      // texto de cada archivo de familia
        public static Func<string> FuenteDeConteo;
        static CatalogoGeo actual;
        public static CatalogoGeo Actual => actual ?? (actual = Leer(Fuente != null ? Fuente() : Enumerable.Empty<string>(), FuenteDeConteo?.Invoke()));
        public static void Olvidar() => actual = null;

        readonly List<FichaGeo> todos = new List<FichaGeo>();
        readonly Dictionary<string, FichaGeo> porId = new Dictionary<string, FichaGeo>(StringComparer.Ordinal);
        readonly Dictionary<string, List<FichaGeo>> porFamilia = new Dictionary<string, List<FichaGeo>>(StringComparer.Ordinal);
        readonly HashSet<string> variantes = new HashSet<string>();
        readonly List<string> errores = new List<string>();
        List<string> familias;

        public IReadOnlyList<FichaGeo> Todos => todos;
        public IReadOnlyList<string> Familias => familias;
        public IReadOnlyList<string> Errores => errores;
        public int Distintos { get; private set; }
        public FichaGeo Buscar(string id) => id != null && porId.TryGetValue(id, out var f) ? f : null;
        public IReadOnlyList<FichaGeo> Familia(string nombre) => porFamilia.TryGetValue(nombre, out var l) ? l : (IReadOnlyList<FichaGeo>)Array.Empty<FichaGeo>();
        public bool EsVariante(string id) => variantes.Contains(id);

        public static CatalogoGeo Leer(IEnumerable<string> archivos, string conteo = null)
        {
            var c = new CatalogoGeo();
            foreach (var texto in archivos) c.LeerFamilia(texto);
            c.todos.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            foreach (var l in c.porFamilia.Values) l.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            c.familias = c.porFamilia.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();
            if (conteo != null)
                foreach (var cruda in conteo.Split('\n'))
                {
                    var l = cruda.Trim();
                    if (l.StartsWith("distintos=") && int.TryParse(l.Substring(10), out var n)) c.Distintos = n;
                    else if ((l.StartsWith("variante ") || l.StartsWith("falla ")) && l.IndexOf(':') > 0)
                    { int a = l.IndexOf(' ') + 1; c.variantes.Add(l.Substring(a, l.IndexOf(':') - a)); }
                }
            return c;
        }

        void LeerFamilia(string texto)
        {
            string familia = null, grupo = "", bioma = ""; ClaseGeo clase = ClaseGeo.Prop; bool solida = true, cobertura = false;
            foreach (var cruda in texto.Split('\n'))
            {
                var l = cruda.Trim().TrimStart('\uFEFF');
                if (l.Length == 0 || l[0] == '#') continue;
                var p = l.Split('|');
                if (p[0] == "@familia")
                {
                    if (p.Length < 7 || !Enum.TryParse(p[3], out clase)) { errores.Add("cabecera mala: " + l); return; }
                    familia = p[1]; grupo = p[2]; bioma = p[4]; solida = p[5] == "1"; cobertura = p[6] == "1";
                    continue;
                }
                if (familia == null || p.Length < 6 || !int.TryParse(p[1], out var semilla)) { errores.Add("fila mala: " + l); continue; }
                var f = new FichaGeo(p[0], familia, grupo, semilla, clase, bioma, solida, cobertura,
                    Pares(p[2], "E:"), Pares(p[3], "D:"), Pares(p[4], "C:"),
                    p[5].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                if (porId.ContainsKey(f.Id)) { errores.Add("id repetido: " + f.Id); continue; }
                porId[f.Id] = f; todos.Add(f);
                if (!porFamilia.TryGetValue(familia, out var lista)) porFamilia[familia] = lista = new List<FichaGeo>();
                lista.Add(f);
            }
        }

        Dictionary<string, string> Pares(string campo, string prefijo)
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            if (!campo.StartsWith(prefijo)) { errores.Add("campo sin " + prefijo + " : " + campo); return d; }
            foreach (var par in campo.Substring(prefijo.Length).Split(';'))
            {
                int i = par.IndexOf('=');
                if (i > 0) d[par.Substring(0, i).Trim()] = par.Substring(i + 1).Trim();
            }
            return d;
        }
    }
}
