using System;
using System.Collections.Generic;

namespace SP.Vida.Gente
{
    // Catalogo desde texto. 'variantes' y 'verificados' los dan las pruebas (conteo.txt / play.tsv); aca no se decide nada.
    public sealed class CatalogoCiviles : ICatalogoVida<FichaCivil>
    {
        readonly List<FichaCivil> todos = new List<FichaCivil>();
        readonly List<string> familias = new List<string>();
        readonly Dictionary<string, FichaCivil> porId = new Dictionary<string, FichaCivil>();
        readonly Dictionary<string, List<FichaCivil>> porFamilia = new Dictionary<string, List<FichaCivil>>();
        readonly HashSet<string> variantes = new HashSet<string>(), verificados = new HashSet<string>();

        public IReadOnlyList<FichaCivil> Todos => todos;
        public IReadOnlyList<string> Familias => familias;
        public FichaCivil Buscar(string id) => id != null && porId.TryGetValue(id, out var f) ? f : null;
        public IReadOnlyList<FichaCivil> Familia(string nombre) => porFamilia.TryGetValue(nombre, out var l) ? l : (IReadOnlyList<FichaCivil>)Array.Empty<FichaCivil>();
        public int Distintos => todos.Count - variantes.Count;
        public int Verificados
        {
            get { int n = 0; foreach (var id in verificados) if (porId.ContainsKey(id) && !variantes.Contains(id)) n++; return n; }
        }
        public bool EsVariante(string id) => variantes.Contains(id);

        public void AgregarFamilia(string familia, string texto)
        {
            foreach (var cruda in texto.Split('\n'))
            {
                var fila = cruda.Trim();
                if (fila.Length == 0 || fila[0] == '#') continue;
                var f = FichaCivil.Leer(familia, fila);
                if (porId.ContainsKey(f.Id)) throw new FormatException("id repetido " + f.Id);
                porId[f.Id] = f; todos.Add(f);
                if (!porFamilia.TryGetValue(familia, out var l)) { porFamilia[familia] = l = new List<FichaCivil>(); familias.Add(familia); }
                l.Add(f);
            }
        }

        // conteo.txt: lineas "variante<TAB>id"
        public void MarcarVariantes(string conteo)
        {
            variantes.Clear();
            foreach (var l in (conteo ?? "").Split('\n')) { var c = l.Trim().Split('\t'); if (c.Length >= 2 && c[0] == "variante") variantes.Add(c[1]); }
        }

        // play.tsv: id<TAB>resultado<TAB>...; cuenta solo resultado == OK
        public void MarcarVerificados(string tsv)
        {
            verificados.Clear();
            foreach (var l in (tsv ?? "").Split('\n')) { var c = l.Trim().Split('\t'); if (c.Length >= 2 && c[1] == "OK") verificados.Add(c[0]); }
        }
    }
}
