using System;
using System.Collections.Generic;
using System.Text;
using SP.Core;
using UnityEngine;

namespace SP.Bestiario
{
    // Formas de cuerpo (cada una es una familia del bestiario) y piezas que se les cuelgan.
    public enum Silueta { Encorvado, Coloso, Zancas, Rastrero, Sabueso, Arana, Gusano, Bola, Medusa, Avispon, Raigon, Jorobado, Cabezon, Centauro }
    public enum Adorno { Cristales, Campana, Cuernos, Sacos, Puas, Escudo, Tubos, Antenas, Farol, Cadenas, Cola, Hongos, Corona, Sierra, Mascara, Velas }

    // Una fila de Resources/Bestiario/enemigos.txt.
    public sealed class FichaDeEnemigo
    {
        public int Indice;
        public string Id, Nombre, Lema, Paleta;
        public Silueta Silueta;
        public Adorno Adorno;
        public Locomocion Locomocion;
        public Ataque Ataque;
        public Defensa Defensa;
        public Habilidad Habilidad;
        public Muerte Muerte;

        // Los numeros de Resources/Bestiario/numeros.txt. Una ficha armada a mano (las pruebas) usa los de su familia y su ataque.
        public int VidaPropia, DanoPropio, TopePropio, CostoPropio; public float VelocidadPropia, TonoPropio;
        public int Vida => VidaPropia > 0 ? VidaPropia : InfectadoDeBestiario.VidaDeFamilia(Silueta);
        public float Velocidad => VelocidadPropia > 0f ? VelocidadPropia : InfectadoDeBestiario.VelocidadDeFamilia(Silueta);
        public int Dano => DanoPropio > 0 ? DanoPropio : InfectadoDeBestiario.Ataques[(int)Ataque].Dano;
        public bool Grande => Silueta == Silueta.Coloso || Silueta == Silueta.Centauro || Silueta == Silueta.Jorobado;
        public int TopeSimultaneo => TopePropio > 0 ? TopePropio : Grande ? 1 : 2;       // cuantos de este tipo puede haber vivos a la vez (R6)
        public int CostoDeDirector => CostoPropio > 0 ? CostoPropio : Grande ? 2 : 1;    // las primeras olas solo pueden pagar 1
        public float Tono => TonoPropio > 0f ? TonoPropio : Voces.TonoDeFamilia(this);   // altura de su voz y de su aviso de ataque

        // La respuesta declarada, en jugadas: las de sus cinco modulos. Sin ninguna, su respuesta es «fuego directo».
        public IEnumerable<Maniobra> Maniobras
        {
            get
            {
                yield return ManiobrasDeModulo.Locomocion[(int)Locomocion]; yield return ManiobrasDeModulo.Ataque[(int)Ataque];
                yield return ManiobrasDeModulo.Defensa[(int)Defensa]; yield return ManiobrasDeModulo.Habilidad[(int)Habilidad];
                yield return ManiobrasDeModulo.Muerte[(int)Muerte];
            }
        }

        public bool FuegoDirecto
        {
            get { foreach (var m in Maniobras) if (m.Que != Tactica.Nada) return false; return true; }
        }

        public string Mecanica => $"{Locomocion}+{Ataque}+{Defensa}+{Habilidad}+{Muerte}";

        public string Descripcion
        {
            get
            {
                var s = new StringBuilder(Lema).Append(". Se mueve: ").Append(TextosDeModulo.Locomocion[(int)Locomocion])
                    .Append(". Ataca: ").Append(TextosDeModulo.Ataque[(int)Ataque]);
                if (Defensa != Defensa.Nada) s.Append(". Defensa: ").Append(TextosDeModulo.Defensa[(int)Defensa]);
                if (Habilidad != Habilidad.Ninguna) s.Append(". Habilidad: ").Append(TextosDeModulo.Habilidad[(int)Habilidad]);
                return s.Append(". ").Append(Mayuscula(TextosDeModulo.Muerte[(int)Muerte])).Append('.').ToString();
            }
        }

        // Lo que importa primero: la defensa, la habilidad, el ataque, el movimiento y la muerte.
        public string Counter
        {
            get
            {
                var s = new StringBuilder();
                // «Dejalo para el final» (los que caminan) se calla si otra parte de la ficha dice a quien tirar primero o ultimo: no se contradicen.
                bool ordenaOtro = false;
                int k = 0;
                foreach (var m in Maniobras) if (k++ > 0 && (m.Que & (Tactica.Primero | Tactica.Ultimo)) != 0) ordenaOtro = true;
                string movimiento = Locomocion == Locomocion.Camina && ordenaOtro ? "" : TextosDeModulo.CounterLocomocion[(int)Locomocion];
                foreach (var c in new[] { TextosDeModulo.CounterDefensa[(int)Defensa], TextosDeModulo.CounterHabilidad[(int)Habilidad],
                    TextosDeModulo.CounterAtaque[(int)Ataque], movimiento, TextosDeModulo.CounterMuerte[(int)Muerte] })
                    if (c.Length > 0) s.Append(s.Length > 0 ? ". " : "").Append(Mayuscula(c));
                return s.Append('.').ToString();
            }
        }

        static string Mayuscula(string t) => t.Length == 0 ? t : char.ToUpperInvariant(t[0]) + t.Substring(1);
    }

    public static class CatalogoDeEnemigos
    {
        public const string Recurso = "Bestiario/enemigos", RecursoDeNumeros = "Bestiario/numeros";
        static List<FichaDeEnemigo> todos;

        public static IReadOnlyList<FichaDeEnemigo> Todos => todos ?? (todos = ConNumeros(Leer(RecursosCache.Cargar<TextAsset>(Recurso).text), RecursosCache.Cargar<TextAsset>(RecursoDeNumeros).text));

        // El conteo medido (criterio D1-D4, PLAN_FASE_TOTAL §5.2). Lo escribe TOT-BES-CONTEO; la misma prueba falla si queda viejo.
        public const string RecursoDeConteo = "Bestiario/conteo";
        static int distintos = -1;
        static HashSet<string> variantes;

        public static int Distintos { get { LeerConteo(); return distintos; } }
        public static bool EsVariante(string id) { LeerConteo(); return variantes.Contains(id); }

        static void LeerConteo()
        {
            if (variantes != null) return;
            variantes = new HashSet<string>();
            var a = RecursosCache.Cargar<TextAsset>(RecursoDeConteo);
            if (a == null) return;
            foreach (var cruda in a.text.Split('\n'))
            {
                var l = cruda.Trim();
                if (l.StartsWith("distintos=")) int.TryParse(l.Substring(10), out distintos);
                else if (l.StartsWith("variante ")) variantes.Add(l.Substring(9, l.IndexOf(':') - 9));
            }
        }

        // id|vida|velocidad|dano|tope|costo|tono. Una fila por tipo: si falta o sobra una, no carga.
        public static List<FichaDeEnemigo> ConNumeros(List<FichaDeEnemigo> fichas, string texto)
        {
            var faltan = new Dictionary<string, FichaDeEnemigo>();
            foreach (var f in fichas) faltan.Add(f.Id, f);
            foreach (var cruda in texto.Split('\n'))
            {
                var l = cruda.Trim();
                if (l.Length == 0 || l[0] == '#') continue;
                var c = l.Split('|');
                if (c.Length != 7) throw new FormatException("bestiario: fila de numeros con " + c.Length + " campos: " + l);
                if (!faltan.TryGetValue(c[0], out var f)) throw new FormatException("bestiario: numeros de un tipo que no existe o repetido: " + c[0]);
                faltan.Remove(c[0]);
                var fijo = System.Globalization.CultureInfo.InvariantCulture;
                f.VidaPropia = int.Parse(c[1], fijo); f.VelocidadPropia = float.Parse(c[2], fijo); f.DanoPropio = int.Parse(c[3], fijo);
                f.TopePropio = int.Parse(c[4], fijo); f.CostoPropio = int.Parse(c[5], fijo); f.TonoPropio = float.Parse(c[6], fijo);
            }
            foreach (var id in faltan.Keys) throw new FormatException("bestiario: faltan los numeros de " + id);
            return fichas;
        }

        // id|nombre|silueta|adorno|paleta|locomocion|ataque|defensa|habilidad|muerte|lema. Lineas vacias o con # no cuentan.
        public static List<FichaDeEnemigo> Leer(string texto)
        {
            var lista = new List<FichaDeEnemigo>();
            foreach (var cruda in texto.Split('\n'))
            {
                var l = cruda.Trim();
                if (l.Length == 0 || l[0] == '#') continue;
                var c = l.Split('|');
                if (c.Length != 11) throw new FormatException("bestiario: fila con " + c.Length + " campos: " + l);
                lista.Add(new FichaDeEnemigo
                {
                    Indice = lista.Count, Id = c[0], Nombre = c[1], Silueta = E<Silueta>(c[2]), Adorno = E<Adorno>(c[3]), Paleta = c[4],
                    Locomocion = E<Locomocion>(c[5]), Ataque = E<Ataque>(c[6]), Defensa = E<Defensa>(c[7]), Habilidad = E<Habilidad>(c[8]), Muerte = E<Muerte>(c[9]), Lema = c[10]
                });
            }
            return lista;
        }

        public static FichaDeEnemigo Por(string id)
        {
            foreach (var f in Todos) if (f.Id == id) return f;
            return null;
        }

        static T E<T>(string v) where T : struct => (T)Enum.Parse(typeof(T), v, false);
    }
}
