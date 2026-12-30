using System;
using System.Collections.Generic;
using System.Globalization;

namespace SP.Vida.Fauna
{
    // MODELO: fichas, familias y catalogo. Sin UnityEngine.
    public sealed class DatosDeFamilia
    {
        public readonly string Nombre, Grupo;
        public readonly Esqueleto Esqueleto;
        public readonly int Indice, Candidatos;
        public DatosDeFamilia(int indice, string nombre, string grupo, Esqueleto e, int candidatos)
        { Indice = indice; Nombre = nombre; Grupo = grupo; Esqueleto = e; Candidatos = candidatos; }
    }

    public static class FamiliasAnimales
    {
        public const string Terrestres = "terrestres", Primates = "primates", Reptiles = "reptiles", Aves = "aves", Mar = "mar", Blandos = "artropodos";
        public static readonly DatosDeFamilia[] Todas = Crear();

        static DatosDeFamilia[] Crear()
        {
            var l = new List<DatosDeFamilia>();
            void F(string n, string g, Esqueleto e, int c) => l.Add(new DatosDeFamilia(l.Count, n, g, e, c));
            foreach (var x in new[] { "felinos:8", "gatos:7", "canidos:8", "perros:8", "osos:6", "equidos:7", "bovidos:8", "cervidos:8", "antilopes:8",
                "caprinos:7", "gigantes:7", "camelidos:6", "cerdos:6", "roedores:8", "liebres:6", "mustelidos:8" })
                F(x.Split(':')[0], Terrestres, Esqueleto.Cuadrupedo, int.Parse(x.Split(':')[1]));
            F("marsupiales", Terrestres, Esqueleto.Cuadrupedo, 7);
            F("desdentados", Terrestres, Esqueleto.Cuadrupedo, 6);
            F("simios", Primates, Esqueleto.Bipedo, 6);
            F("monos", Primates, Esqueleto.Cuadrupedo, 8);
            F("murcielagos", Primates, Esqueleto.Ave, 6);
            F("lagartos", Reptiles, Esqueleto.Cuadrupedo, 8);
            F("cocodrilos", Reptiles, Esqueleto.Cuadrupedo, 5);
            F("tortugas", Reptiles, Esqueleto.Cuadrupedo, 6);
            F("serpientes", Reptiles, Esqueleto.Cadena, 8);
            F("anfibios", Reptiles, Esqueleto.Cuadrupedo, 8);
            F("rapaces", Aves, Esqueleto.Ave, 8);
            F("nocturnas", Aves, Esqueleto.Ave, 5);
            F("corral", Aves, Esqueleto.Ave, 7);
            F("acuaticas", Aves, Esqueleto.Ave, 8);
            F("zancudas", Aves, Esqueleto.Ave, 6);
            F("corredoras", Aves, Esqueleto.Ave, 5);
            F("pajaros", Aves, Esqueleto.Ave, 8);
            F("loros", Aves, Esqueleto.Ave, 7);
            F("corvidos", Aves, Esqueleto.Ave, 6);
            F("marinas", Aves, Esqueleto.Ave, 6);
            F("tiburones", Mar, Esqueleto.Pez, 7);
            F("rayas", Mar, Esqueleto.Pez, 5);
            F("arrecife", Mar, Esqueleto.Pez, 8);
            F("rio", Mar, Esqueleto.Pez, 7);
            F("abisales", Mar, Esqueleto.Pez, 6);
            F("cetaceos", Mar, Esqueleto.Pez, 8);
            F("focas", Mar, Esqueleto.Pez, 6);
            F("cefalopodos", Mar, Esqueleto.Radial, 6);
            F("medusas", Mar, Esqueleto.Radial, 6);
            F("crustaceos", Blandos, Esqueleto.Artropodo, 7);
            F("aracnidos", Blandos, Esqueleto.Artropodo, 7);
            F("escarabajos", Blandos, Esqueleto.Artropodo, 7);
            F("voladores", Blandos, Esqueleto.Artropodo, 8);
            F("saltadores", Blandos, Esqueleto.Artropodo, 8);
            F("gusanos", Blandos, Esqueleto.Cadena, 8);
            return l.ToArray();
        }

        public static DatosDeFamilia Por(string nombre)
        {
            foreach (var f in Todas) if (f.Nombre == nombre) return f;
            return null;
        }
    }

    // Fila: id|nombre|alto_m|p1,p2,...|habitat+marcha+reaccion+social+actividad|clip|vel_paso,vel_corre|vida|dano|color1,color2,color3|adornos|rasgo|contra
    public sealed class FichaAnimal : IFichaVida
    {
        public static readonly string[] Habitats = { "sabana", "selva", "bosque", "montana", "desierto", "pradera", "granja", "hogar", "polar", "humedal", "rio", "mar", "abismo", "arrecife", "cielo", "cueva", "ciudad" };
        public static readonly string[] Marchas = { "paso", "trote", "galope", "salto", "reptar", "nudillos", "vuelo", "planeo", "saltitos", "nado", "ondula", "serpenteo", "acordeon", "tripode", "onda", "lateral", "pulso", "brazos" };
        public static readonly string[] Reacciones = { "huye", "congela", "embiste", "vuela", "sumerge", "enrosca", "ataca", "ignora" };
        public static readonly string[] Sociales = { "solo", "pareja", "manada", "bandada", "cardumen", "enjambre" };
        public static readonly string[] Actividades = { "pasta", "caza", "carronea", "acecha", "anida", "migra" };

        public string Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Familia { get; set; }
        public Esqueleto Esqueleto { get; set; }
        public int Semilla { get; set; }
        public string Firma => Habitat + "+" + Marcha + "+" + Reaccion + "+" + Social + "+" + Actividad + "+" + ClipPropio;
        public string FirmaBase => Habitat + "+" + Marcha + "+" + Reaccion + "+" + Social + "+" + Actividad;
        public IReadOnlyList<float> Proporciones => Props;
        public string ClipPropio { get; set; }
        public IReadOnlyList<string> Etiquetas => new[] { Familia, Habitat, Marcha, Reaccion };

        public float Alto, VelPaso, VelCorre;
        public int Vida, Dano;
        public float[] Props;
        public string Habitat, Marcha, Reaccion, Social, Actividad, Rasgo, Contra;
        public string[] Colores;
        public readonly List<Adorno> Adornos = new List<Adorno>();

        public float P(int i, float porDefecto = 0f) => i < Props.Length ? Props[i] : porDefecto;
        public Adorno Buscar(string nombre) { foreach (var a in Adornos) if (a.Nombre == nombre) return a; return null; }
        public bool Volador => Marcha == "vuelo" || Marcha == "planeo" || Reaccion == "vuela";
        public bool Acuatico => Marcha == "nado" || Marcha == "ondula" || Marcha == "pulso" || Marcha == "brazos";
    }

    // "nombre:v1:v2;otro" dentro de la columna de adornos.
    public sealed class Adorno
    {
        public string Nombre;
        public string[] Args;
        public float N(int i, float porDefecto)
        {
            if (i >= Args.Length) return porDefecto;
            return float.TryParse(Args[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : porDefecto;
        }
        public string S(int i, string porDefecto) => i < Args.Length && Args[i].Length > 0 ? Args[i] : porDefecto;
    }

    public static class LectorDeFichas
    {
        static float Num(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);

        // A mas de ~6 largos de pata por segundo la pata gira mas de 20 grados por cuadro (30 cps): la velocidad se topa por tamaño.
        static void Topar(FichaAnimal f)
        {
            float pata = f.Esqueleto == Esqueleto.Cuadrupedo ? Math.Min(f.P(0), f.P(1)) * (1f - 0.3f * f.P(7)) : f.Esqueleto == Esqueleto.Bipedo ? f.P(0)
                : f.Esqueleto == Esqueleto.Artropodo ? f.P(0) : f.Esqueleto == Esqueleto.Ave && !f.Volador ? f.P(2) : 0f;
            if (pata <= 0f) return;
            float tope = Math.Max(0.15f, pata * f.Alto * (f.Esqueleto == Esqueleto.Artropodo ? 4f : 6f));
            f.VelCorre = Math.Min(f.VelCorre, tope);
            f.VelPaso = Math.Min(f.VelPaso, f.VelCorre * 0.6f);
        }

        public static List<FichaAnimal> Leer(DatosDeFamilia familia, string texto, List<string> errores)
        {
            var lista = new List<FichaAnimal>();
            if (texto == null) return lista;
            foreach (var cruda in texto.Split('\n'))
            {
                var linea = cruda.Trim();
                if (linea.Length == 0 || linea[0] == '#') continue;
                var c = linea.Split('|');
                if (c.Length != 13) { errores?.Add(familia.Nombre + ": la fila tiene " + c.Length + " columnas (van 13): " + linea); continue; }
                try
                {
                    var f = new FichaAnimal
                    {
                        Id = c[0].Trim(), Nombre = c[1].Trim(), Familia = familia.Nombre, Esqueleto = familia.Esqueleto,
                        Alto = Num(c[2]), ClipPropio = c[5].Trim(), Vida = (int)Num(c[7]), Dano = (int)Num(c[8]),
                        Rasgo = c[11].Trim(), Contra = c[12].Trim()
                    };
                    var p = c[3].Split(',');
                    f.Props = new float[p.Length];
                    for (int i = 0; i < p.Length; i++) f.Props[i] = Num(p[i]);
                    var fi = c[4].Trim().Split('+');
                    f.Habitat = fi[0]; f.Marcha = fi[1]; f.Reaccion = fi[2]; f.Social = fi[3]; f.Actividad = fi[4];
                    var v = c[6].Split(','); f.VelPaso = Num(v[0]); f.VelCorre = Num(v[1]);
                    f.Colores = c[9].Trim().Split(',');
                    Topar(f);
                    foreach (var a in c[10].Split(';'))
                    {
                        var t = a.Trim(); if (t.Length == 0 || t == "-") continue;
                        var partes = t.Split(':');
                        var args = new string[partes.Length - 1];
                        Array.Copy(partes, 1, args, 0, args.Length);
                        f.Adornos.Add(new Adorno { Nombre = partes[0], Args = args });
                    }
                    int nn = int.Parse(f.Id.Substring(f.Id.LastIndexOf('-') + 1));
                    f.Codigo = "ANI-" + (familia.Indice * 8 + nn).ToString("000");
                    f.Semilla = familia.Indice * 1000 + nn;
                    if (!f.Id.StartsWith(familia.Nombre + "-") || nn < 1 || nn > 8) errores?.Add(f.Id + ": el id debe ser " + familia.Nombre + "-01..08");
                    if (Array.IndexOf(FichaAnimal.Habitats, f.Habitat) < 0) errores?.Add(f.Id + ": habitat " + f.Habitat);
                    if (Array.IndexOf(FichaAnimal.Marchas, f.Marcha) < 0) errores?.Add(f.Id + ": marcha " + f.Marcha);
                    if (Array.IndexOf(FichaAnimal.Reacciones, f.Reaccion) < 0) errores?.Add(f.Id + ": reaccion " + f.Reaccion);
                    if (Array.IndexOf(FichaAnimal.Sociales, f.Social) < 0) errores?.Add(f.Id + ": vida social " + f.Social);
                    if (Array.IndexOf(FichaAnimal.Actividades, f.Actividad) < 0) errores?.Add(f.Id + ": actividad " + f.Actividad);
                    if (f.Rasgo.Length < 8 || f.Contra.Length < 4) errores?.Add(f.Id + ": falta rasgo o contra");
                    lista.Add(f);
                }
                catch (Exception e) { errores?.Add(familia.Nombre + ": " + e.Message + " en: " + linea); }
            }
            return lista;
        }
    }

    public sealed class CatalogoAnimales : ICatalogoVida<FichaAnimal>
    {
        readonly List<FichaAnimal> todos = new List<FichaAnimal>();
        readonly Dictionary<string, FichaAnimal> porId = new Dictionary<string, FichaAnimal>();
        readonly List<string> familias = new List<string>();
        public readonly List<string> Errores = new List<string>();
        readonly HashSet<string> variantes = new HashSet<string>();
        readonly HashSet<string> verificados = new HashSet<string>();
        readonly Func<int> distintos;

        // leer(nombre de familia) devuelve el texto de su archivo de fichas, o null.
        public CatalogoAnimales(Func<string, string> leer, string conteo = null)
        {
            foreach (var fam in FamiliasAnimales.Todas)
            {
                var fichas = LectorDeFichas.Leer(fam, leer(fam.Nombre), Errores);
                if (fichas.Count > 0) familias.Add(fam.Nombre);
                foreach (var f in fichas)
                {
                    if (porId.ContainsKey(f.Id)) { Errores.Add("id repetido " + f.Id); continue; }
                    porId[f.Id] = f; todos.Add(f);
                }
            }
            // conteo.txt: "variante|id" y "verificado|id".
            if (conteo != null)
                foreach (var l in conteo.Split('\n'))
                {
                    var c = l.Trim().Split('|'); if (c.Length < 2) continue;
                    if (c[0] == "variante") variantes.Add(c[1]); else if (c[0] == "verificado") verificados.Add(c[1]);
                }
            distintos = () => { int n = 0; foreach (var f in todos) if (!variantes.Contains(f.Id)) n++; return n; };
        }

        public IReadOnlyList<FichaAnimal> Todos => todos;
        public IReadOnlyList<string> Familias => familias;
        public FichaAnimal Buscar(string id) => id != null && porId.TryGetValue(id, out var f) ? f : null;
        public IReadOnlyList<FichaAnimal> Familia(string nombre) => todos.FindAll(f => f.Familia == nombre);
        public int Distintos => distintos();
        public int Verificados => verificados.Count;
        public bool EsVariante(string id) => variantes.Contains(id);
    }
}
