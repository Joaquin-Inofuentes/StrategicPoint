using System;
using System.Collections.Generic;

namespace SP.Vida.Tropa
{
    // Catalogo de soldados. No sabe leer archivos: el controlador le pasa el texto de cada familia y el de conteo.txt.
    public sealed class CatalogoDeTropa : ICatalogoVida<FichaDeSoldado>
    {
        // Familias del plan §6.3. El orden fija el orden del catalogo.
        public static readonly string[] NombresDeFamilia = { "apoyo", "asalto", "recon", "ingenieros", "sanidad", "mando", "especiales", "terreno", "tripulaciones", "irregulares" };

        readonly List<FichaDeSoldado> todos = new List<FichaDeSoldado>();
        readonly Dictionary<string, FichaDeSoldado> porId = new Dictionary<string, FichaDeSoldado>(StringComparer.Ordinal);
        readonly Dictionary<string, FichaDeSoldado> porCodigo = new Dictionary<string, FichaDeSoldado>(StringComparer.Ordinal);
        readonly Dictionary<string, List<FichaDeSoldado>> porFamilia = new Dictionary<string, List<FichaDeSoldado>>(StringComparer.Ordinal);
        readonly List<string> familias = new List<string>();
        readonly HashSet<string> variantes = new HashSet<string>(StringComparer.Ordinal);
        public readonly List<string> Errores = new List<string>();

        public CatalogoDeTropa(Func<string, string> textoDeFamilia, string conteo)
        {
            foreach (var familia in NombresDeFamilia)
            {
                var fichas = LectorDeTropa.Leer(familia, textoDeFamilia(familia), Errores);
                if (fichas.Count == 0) continue;
                familias.Add(familia);
                porFamilia[familia] = fichas;
                foreach (var f in fichas)
                {
                    if (porId.ContainsKey(f.Id) || porCodigo.ContainsKey(f.Codigo)) { Errores.Add("repetido: " + f.Id + " " + f.Codigo); continue; }
                    porId[f.Id] = f; porCodigo[f.Codigo] = f; todos.Add(f);
                }
            }
            LeerConteo(conteo);
        }

        // conteo.txt: "distintos=N", "verificados=N", "variante=<id>". Lo escribe solo VIDA-SOL-CONTEO -escribirConteo.
        void LeerConteo(string conteo)
        {
            if (conteo == null) return;
            foreach (var cruda in conteo.Split('\n'))
            {
                var partes = cruda.Trim().Split('=');
                if (partes.Length != 2) continue;
                if (partes[0] == "variante") variantes.Add(partes[1]);
                else if (partes[0] == "distintos" && int.TryParse(partes[1], out var d)) Distintos = d;
                else if (partes[0] == "verificados" && int.TryParse(partes[1], out var v)) Verificados = v;
            }
        }

        public IReadOnlyList<FichaDeSoldado> Todos => todos;
        public IReadOnlyList<string> Familias => familias;
        public FichaDeSoldado Buscar(string id) => id != null && porId.TryGetValue(id, out var f) ? f : null;
        public FichaDeSoldado PorCodigo(string codigo) => codigo != null && porCodigo.TryGetValue(codigo, out var f) ? f : null;
        public IReadOnlyList<FichaDeSoldado> Familia(string nombre) => porFamilia.TryGetValue(nombre, out var l) ? l : (IReadOnlyList<FichaDeSoldado>)Array.Empty<FichaDeSoldado>();
        public int Distintos { get; private set; }
        public int Verificados { get; private set; }
        public bool EsVariante(string id) => variantes.Contains(id);
    }
}
