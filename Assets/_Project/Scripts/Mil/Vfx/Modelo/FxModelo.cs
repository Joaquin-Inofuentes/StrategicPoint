using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Modelo de los efectos "mil": datos puros, sin UnityEngine, sin escena y sin azar global.
namespace SP.Mil.Fx.Modelo
{
    public enum TipoDePaso { Chorro, Corona, Bola, Lluvia, Espiral, Figura, Rayo, Luz, Cinta, MallaQueCrece, Sello, Sonido }

    public sealed class PasoFx
    {
        public TipoDePaso Tipo;
        public string Capa = "Brillo";      // capa de particulas (las 12 de SP.Vfx o las nuevas de la vista)
        public string Forma = "";           // figura, malla, textura de sello, camino de cinta o id de sonido
        public string Paleta = "blanco";    // clave de color
        public string Patron = "";          // reparto del origen: punto|aro|poligono|estrella|linea|cruz|grilla|arco|fibonacci|columna|cono|disco|esfera|helice
        public int Cuenta = 10;
        public int Lados = 0;               // brazos, lados del poligono, puntas
        public int Pulsos = 1;              // en cuantas rafagas se reparte la Duracion
        public float Retardo, Duracion;
        public float Velocidad = 2f, Abanico = 0.5f, Tamano = 0.2f, Vida = 0.6f;
        public float Gravedad;              // se suma a la de la capa
        public float Arrastre;              // 0..1: frenado
        public float Radio = 0.3f, Alto, Giro;
        public float Subida;                // velocidad vertical extra (negativa: cae)

        public PasoFx Copia() => (PasoFx)MemberwiseClone();
    }

    public sealed class FichaFx : IFichaMil
    {
        public string Id { get; internal set; }
        public string Familia { get; internal set; }
        public string Grupo { get; internal set; }
        public int Semilla { get; internal set; }
        public string Firma { get; internal set; }
        public IReadOnlyList<string> Etiquetas { get; internal set; }
        public string Uso = "";
        public float Duracion;
        public bool Sigue;
        public IReadOnlyList<PasoFx> Pasos { get; internal set; }
        public ParamsFx Parametros { get; internal set; }

        // Estructura de los pasos: dos fichas con la misma cuentan como la misma.
        public string FirmaDePasos()
        {
            var s = new StringBuilder();
            foreach (var p in Pasos)
                s.Append((int)p.Tipo).Append(':').Append(p.Tipo <= TipoDePaso.Espiral ? p.Capa : "").Append(':').Append(p.Forma)
                 .Append(':').Append(p.Cuenta).Append(':').Append(p.Patron).Append(':').Append(p.Lados).Append(':').Append(p.Pulsos).Append(';');
            return s.ToString();
        }
    }

    // Los tres grupos de parametros de una fila: E estructural, D dimension continua, C cosmetico.
    public sealed class ParamsFx
    {
        public readonly Dictionary<string, string> E = new Dictionary<string, string>(), D = new Dictionary<string, string>(), C = new Dictionary<string, string>();
        public string Id = "";

        string Crudo(string k) => E.TryGetValue(k, out var v) || D.TryGetValue(k, out v) || C.TryGetValue(k, out v) ? v : null;
        public bool Tiene(string k) => Crudo(k) != null;
        public string S(string k, string def = "") => Crudo(k) ?? def;
        public float F(string k, float def = 0f)
        {
            var v = Crudo(k);
            if (v == null) return def;
            if (float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) && !float.IsNaN(f) && !float.IsInfinity(f)) return f;
            throw new FormatException(Id + ": '" + k + "' no es un numero: " + v);
        }
        public int N(string k, int def = 0) => (int)Math.Round(F(k, def));
        public bool B(string k, bool def = false) => Tiene(k) ? S(k) == "1" || S(k) == "si" || S(k) == "true" : def;
    }

    // Cada familia convierte sus parametros en pasos. La implementan las clases de Vista/Familias (se descubren por reflexion).
    public interface IFamiliaFx
    {
        string Uso { get; }
        bool Sigue { get; }
        void Construir(ParamsFx p, List<PasoFx> pasos);
    }

    // Quien sabe leer los textos (lo implementa el Controlador; el arnes sin Unity tiene la suya).
    public interface IFuenteDeFichas
    {
        string Leer(string nombre);   // "fichas/<familia>" o "conteo"; null si no existe
    }

    public static class LectorDeFichas
    {
        static void Grupo(Dictionary<string, string> d, string texto, char letra, string id)
        {
            if (texto.Length < 2 || texto[0] != letra || texto[1] != ':') throw new FormatException(id + ": falta el grupo " + letra + ":");
            foreach (var par in texto.Substring(2).Split(';'))
            {
                if (par.Trim().Length == 0) continue;
                int i = par.IndexOf('=');
                if (i <= 0) throw new FormatException(id + ": par sin '=': " + par);
                d[par.Substring(0, i).Trim()] = par.Substring(i + 1).Trim();
            }
        }

        public static FichaFx Fila(string linea, string familia, string grupo, IFamiliaFx receta)
        {
            var c = linea.Split('|');
            if (c.Length != 6) throw new FormatException(familia + ": la fila no tiene 6 columnas: " + linea);
            var p = new ParamsFx { Id = c[0].Trim() };
            Grupo(p.E, c[2].Trim(), 'E', p.Id);
            Grupo(p.D, c[3].Trim(), 'D', p.Id);
            Grupo(p.C, c[4].Trim(), 'C', p.Id);
            var claves = new List<string>(p.E.Keys);
            claves.Sort(StringComparer.Ordinal);
            var firma = new StringBuilder(familia);
            foreach (var k in claves) firma.Append(';').Append(k).Append('=').Append(p.E[k]);
            var pasos = new List<PasoFx>();
            receta.Construir(p, pasos);
            var f = new FichaFx
            {
                Id = p.Id, Familia = familia, Grupo = grupo, Semilla = int.Parse(c[1].Trim(), CultureInfo.InvariantCulture), Firma = firma.ToString(),
                Etiquetas = c[5].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries), Uso = receta.Uso, Sigue = receta.Sigue, Pasos = pasos, Parametros = p,
            };
            foreach (var paso in pasos) f.Duracion = Math.Max(f.Duracion, paso.Retardo + paso.Duracion + paso.Vida);
            return f;
        }
    }

    public sealed class CatalogoFx : ICatalogo<FichaFx>
    {
        static CatalogoFx actual;
        public static CatalogoFx Actual => actual ?? (actual = Cargar(Fuente()));
        public static void Olvidar() => actual = null;

        readonly List<FichaFx> todos = new List<FichaFx>();
        readonly List<string> familias = new List<string>();
        readonly Dictionary<string, FichaFx> porId = new Dictionary<string, FichaFx>(StringComparer.Ordinal);
        readonly Dictionary<string, List<FichaFx>> porFamilia = new Dictionary<string, List<FichaFx>>(StringComparer.Ordinal);
        readonly Dictionary<string, object> recetas = new Dictionary<string, object>(StringComparer.Ordinal);
        readonly HashSet<string> variantes = new HashSet<string>(StringComparer.Ordinal);
        public readonly List<string> Errores = new List<string>();
        public int Distintos { get; private set; }

        public IReadOnlyList<FichaFx> Todos => todos;
        public IReadOnlyList<string> Familias => familias;
        public FichaFx Buscar(string id) => id != null && porId.TryGetValue(id, out var f) ? f : null;
        public IReadOnlyList<FichaFx> Familia(string nombre) => porFamilia.TryGetValue(nombre, out var l) ? l : (IReadOnlyList<FichaFx>)Array.Empty<FichaFx>();
        public bool EsVariante(string id) => variantes.Contains(id);
        // El objeto de la familia (la vista lo usa como reproductor si sabe serlo).
        public object Receta(string familia) => recetas.TryGetValue(familia, out var r) ? r : null;

        static IEnumerable<Type> Tipos()
        {
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
            {
                var n = a.GetName().Name;
                if (!n.StartsWith("Assembly-CSharp", StringComparison.Ordinal) && !n.StartsWith("MilArnes", StringComparison.Ordinal)) continue;
                Type[] tipos;
                try { tipos = a.GetTypes(); }
                catch (System.Reflection.ReflectionTypeLoadException e) { tipos = e.Types; }
                foreach (var t in tipos) if (t != null && !t.IsAbstract) yield return t;
            }
        }

        static IFuenteDeFichas Fuente()
        {
            foreach (var t in Tipos())
                if (typeof(IFuenteDeFichas).IsAssignableFrom(t)) return (IFuenteDeFichas)Activator.CreateInstance(t);
            throw new InvalidOperationException("no hay ninguna IFuenteDeFichas");
        }

        public static CatalogoFx Cargar(IFuenteDeFichas fuente, Predicate<string> soloFamilia = null)
        {
            var cat = new CatalogoFx();
            var halladas = new SortedDictionary<string, (Type, string)>(StringComparer.Ordinal);
            foreach (var t in Tipos())
            {
                var at = (FamiliaMilAttribute)Attribute.GetCustomAttribute(t, typeof(FamiliaMilAttribute));
                if (at == null || !typeof(IFamiliaFx).IsAssignableFrom(t)) continue;
                if (halladas.ContainsKey(at.Nombre)) cat.Errores.Add("familia repetida: " + at.Nombre);
                halladas[at.Nombre] = (t, at.Grupo);
            }
            foreach (var par in halladas)
            {
                if (soloFamilia != null && !soloFamilia(par.Key)) continue;
                var receta = (IFamiliaFx)Activator.CreateInstance(par.Value.Item1);
                var texto = fuente.Leer("fichas/" + par.Key);
                if (texto == null) { cat.Errores.Add("familia sin fichas: " + par.Key); continue; }
                cat.recetas[par.Key] = receta;
                cat.familias.Add(par.Key);
                var lista = cat.porFamilia[par.Key] = new List<FichaFx>();
                foreach (var cruda in texto.Split('\n'))
                {
                    var linea = cruda.Trim();
                    if (linea.Length == 0 || linea[0] == '#') continue;
                    try
                    {
                        var f = LectorDeFichas.Fila(linea, par.Key, par.Value.Item2, receta);
                        if (cat.porId.ContainsKey(f.Id)) { cat.Errores.Add("id repetido: " + f.Id); continue; }
                        cat.porId[f.Id] = f;
                        cat.todos.Add(f);
                        lista.Add(f);
                    }
                    catch (Exception e) { cat.Errores.Add(e.Message); }
                }
            }
            var conteo = fuente.Leer("conteo");
            if (conteo != null)
                foreach (var cruda in conteo.Split('\n'))
                {
                    var l = cruda.Trim();
                    if (l.StartsWith("distintos=", StringComparison.Ordinal)) cat.Distintos = int.Parse(l.Substring(10), CultureInfo.InvariantCulture);
                    else if (l.StartsWith("variante ", StringComparison.Ordinal)) cat.variantes.Add(l.Substring(9).Split(':')[0].Trim());
                }
            return cat;
        }
    }
}
