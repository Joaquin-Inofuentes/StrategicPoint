using System;
using System.Collections.Generic;
using System.Globalization;

namespace SP.Vida.Plaga
{
    // Contra declarado de cada tipo: la politica que sigue el bot en VIDA-ZOM-CONTRA.
    public enum Contra { Alejarse, Salir, Flanquear, MatarLejos, Lateral, Quieto, DispararObjeto, Cubrirse, NoMirar, Sacudir, MatarAntes, Acercarse, Espalda }

    // Una fila de Resources/Vida/Zombis/fichas/<familia>.txt. 15 columnas separadas por '|':
    // id|codigo|nombre|numeroDeAtaque|esqueleto|alto|proporciones(;)|firma(entrega+efecto+forma+disparador+contra)|clipPropio|vida|velocidad|dano|contra|rasgo|comoGanarle
    public sealed class FichaZombi : IFichaVida
    {
        public string Id { get; private set; }
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        public string Familia { get; private set; }
        public Esqueleto Esqueleto { get; private set; }
        public int Semilla { get; private set; }
        public string Firma { get; private set; }
        public IReadOnlyList<float> Proporciones { get; private set; }
        public string ClipPropio { get; private set; }
        public IReadOnlyList<string> Etiquetas { get; private set; }

        public int Ataque { get; private set; }        // numero de PLAN_FASE_VIDA §7
        public float Alto { get; private set; }        // metros
        public int Vida { get; private set; }
        public float Velocidad { get; private set; }
        public int Dano { get; private set; }          // dano declarado por golpe (o por segundo en zonas)
        public Contra Contra { get; private set; }
        public string Rasgo { get; private set; }
        public string ComoGanarle { get; private set; }
        public string Entrega => Casilla(0);
        public string Efecto => Casilla(1);
        string Casilla(int i) { var p = Firma.Split('+'); return i < p.Length ? p[i] : ""; }

        public static FichaZombi Leer(string linea, string familia)
        {
            var c = linea.Split('|');
            if (c.Length != 15) throw new FormatException($"ficha de {familia}: {c.Length} columnas (van 15): {linea}");
            var inv = CultureInfo.InvariantCulture;
            var prop = c[6].Split(';');
            var p = new float[prop.Length];
            for (int i = 0; i < p.Length; i++) p[i] = float.Parse(prop[i], inv);
            int semilla = 17;
            foreach (var ch in c[0]) semilla = unchecked(semilla * 31 + ch);
            return new FichaZombi
            {
                Id = c[0].Trim(), Codigo = c[1].Trim(), Nombre = c[2].Trim(), Familia = familia, Ataque = int.Parse(c[3], inv),
                Esqueleto = (Esqueleto)Enum.Parse(typeof(Esqueleto), c[4].Trim()), Alto = float.Parse(c[5], inv), Proporciones = p, Firma = c[7].Trim(),
                ClipPropio = c[8].Trim(), Vida = int.Parse(c[9], inv), Velocidad = float.Parse(c[10], inv), Dano = int.Parse(c[11], inv),
                Contra = (Contra)Enum.Parse(typeof(Contra), c[12].Trim()), Rasgo = c[13].Trim(), ComoGanarle = c[14].Trim(), Semilla = semilla,
                Etiquetas = new[] { familia }
            };
        }
    }

    public sealed class CatalogoZombi : ICatalogoVida<FichaZombi>
    {
        readonly List<FichaZombi> todos = new List<FichaZombi>();
        readonly List<string> familias = new List<string>();
        readonly Dictionary<string, FichaZombi> porId = new Dictionary<string, FichaZombi>();
        readonly HashSet<string> variantes = new HashSet<string>();

        public IReadOnlyList<FichaZombi> Todos => todos;
        public IReadOnlyList<string> Familias => familias;
        public int Distintos { get; set; }
        public int Verificados { get; set; }

        public void Agregar(string familia, string texto)
        {
            if (!familias.Contains(familia)) familias.Add(familia);
            foreach (var cruda in texto.Split('\n'))
            {
                var linea = cruda.Trim();
                if (linea.Length == 0 || linea[0] == '#') continue;
                var f = FichaZombi.Leer(linea, familia);
                if (porId.ContainsKey(f.Id)) throw new FormatException("id repetido " + f.Id);
                porId[f.Id] = f; todos.Add(f);
            }
        }

        public void MarcarVariante(string id) => variantes.Add(id);
        public FichaZombi Buscar(string id) => id != null && porId.TryGetValue(id, out var f) ? f : null;
        public IReadOnlyList<FichaZombi> Familia(string nombre) => todos.FindAll(f => f.Familia == nombre);
        public bool EsVariante(string id) => variantes.Contains(id);
    }
}
