using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SP.Galerias
{
    // Una entrada de catalogo tal como la ve la galeria.
    public struct Entrada
    {
        public string Id, Nombre;
        public Entrada(string id, string nombre) { Id = id; Nombre = nombre; }
    }

    // Adaptador de un catalogo: familias, elementos y como mostrar y probar cada uno. No copia datos: lee del catalogo real.
    public abstract class Exhibidor
    {
        List<string> familias;
        Dictionary<string, List<Entrada>> porFamilia;
        int total;

        public abstract string Clave { get; }
        public abstract string Titulo { get; }
        public abstract string Unidad { get; }
        public abstract Color Color { get; }

        // (familia, elemento) en el orden del catalogo.
        protected abstract IEnumerable<KeyValuePair<string, Entrada>> Leer();
        // Lo que el catalogo dice tener (lo que se compara en las pruebas).
        public abstract int CuentaDelCatalogo { get; }

        void Indexar()
        {
            if (familias != null) return;
            familias = new List<string>(); porFamilia = new Dictionary<string, List<Entrada>>(); total = 0;
            foreach (var par in Leer())
            {
                if (!porFamilia.TryGetValue(par.Key, out var l)) { porFamilia[par.Key] = l = new List<Entrada>(); familias.Add(par.Key); }
                l.Add(par.Value); total++;
            }
        }

        public IReadOnlyList<string> Familias { get { Indexar(); return familias; } }
        public IReadOnlyList<Entrada> De(string familia) { Indexar(); return porFamilia[familia]; }
        public int Cuenta { get { Indexar(); return total; } }
        // Los que no son variante (mismo diseno con otro color o tamano).
        public int Distintos { get { Indexar(); return familias.Sum(f => porFamilia[f].Count(e => !EsVariante(e.Id))); } }
        protected abstract bool EsVariante(string id);
        public virtual float? RumboInicial => null;
        // Renglon extra de la tarjeta (por ejemplo, lo que todavia no se muestra).
        public virtual string Nota => "";

        // ---- escena ----
        protected Transform Raiz { get; private set; }
        public string Aviso { get; protected set; } = "";
        public virtual void Entrar(Transform raiz) { Raiz = raiz; }
        public abstract void Mostrar(string id);
        public virtual void Paso(float dt) { }
        public abstract void Limpiar();

        // Acciones que la persona puede pedir (teclas 1..9); la 0 es la que repite ESPACIO si no se eligio otra.
        public virtual IReadOnlyList<string> Acciones => System.Array.Empty<string>();
        public virtual void Hacer(int accion) { }
        // Manejo libre (vehiculos): acelerador y giro en -1..1.
        public virtual bool Conducible => false;
        public virtual void Conducir(float acelerador, float giro, float dt) { }

        // Que encuadrar y desde que distancia minima.
        public virtual Bounds Encuadre() => Medir(Objeto, new Bounds(new Vector3(0f, 1f, 0f), Vector3.one * 2f));
        public GameObject Objeto { get; protected set; }

        public static Bounds Medir(GameObject go, Bounds siNo)
        {
            if (go == null) return siNo;
            var todos = go.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !(r is ParticleSystemRenderer)).ToList();
            if (todos.Count == 0) return siNo;
            var b = todos[0].bounds;
            foreach (var r in todos) b.Encapsulate(r.bounds);
            return b;
        }

        public static string Legible(string id) => string.IsNullOrEmpty(id) ? "" : SinTildes(id.Replace('_', ' ').Replace('-', ' '));

        // Los avisos se repiten (un efecto en bucle vuelve a ponerlos): cada texto se convierte una vez.
        static readonly Dictionary<string, string> sinTildes = new Dictionary<string, string>();

        // R11: el texto en pantalla va en mayusculas y sin tildes; varios catalogos traen nombres y frases con ellas.
        public static string SinTildes(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (sinTildes.TryGetValue(s, out var hecho)) return hecho;
            var sb = new System.Text.StringBuilder(s.Length);
            foreach (var c in s.Normalize(System.Text.NormalizationForm.FormD))
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark) sb.Append(char.ToUpperInvariant(c));
            return sinTildes[s] = sb.ToString();
        }

        protected static void Borrar(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) { if (o is GameObject g) g.SetActive(false); Object.Destroy(o); }
            else Object.DestroyImmediate(o);
        }
    }

    // Lista de galerias: el menu y las pruebas salen de aqui. Para sumar Soldados basta un adaptador mas.
    public static class ListaDeGalerias
    {
        // Encendidas de fabrica; se apagan en CONFIGURACIONES > CONTENIDO.
        public const string Preferencia = "sp_gal_activas";
        public static bool Activas
        {
            get => PlayerPrefs.GetInt(Preferencia, 1) == 1;
            set => PlayerPrefs.SetInt(Preferencia, value ? 1 : 0);
        }

        static Exhibidor[] todas;
        public static IReadOnlyList<Exhibidor> Todas => todas ?? (todas = new Exhibidor[]
        {
            new ExhibidorDeEfectos(), new ExhibidorDeGeometria(), new ExhibidorDePiezas(), new ExhibidorDePlaga(), new ExhibidorDeAnimales(), new ExhibidorDeCiviles(),
        });
        public static Exhibidor Buscar(string clave) => Todas.FirstOrDefault(e => e.Clave == clave);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => todas = null;
    }
}
