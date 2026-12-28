using System;
using System.Collections.Generic;
using SP.Niveles;
using SP.Tropa;

namespace SP.Campana
{
    public enum TipoDeObjetivo { Llegar, Tomar, Aguantar, Limpiar, Evacuar, Auxiliar, Reconocer, Sabotear }

    // Lugares que tienen todos los mapas con dos bases y cinco puntos. La mision no conoce coordenadas.
    public enum Lugar { Base, Cerca, Oeste, Centro, Este, Lejos, Frente }

    public enum ClimaDeMision { Despejado, Lluvia, Niebla, Polvo, Noche, Humo, Ventisca }

    // Como se ve el acto: luz, bruma y suelo. Los mapas, los soldados y las reglas son los mismos.
    public enum Paisaje { Selva, Turba, Desierto, Ciudad, Valle }

    public sealed class ObjetivoDeMision
    {
        public TipoDeObjetivo Tipo;
        public Lugar Donde;
        public string Texto;                  // HUD
        public int Cantidad;                  // personas a evacuar o auxiliar, puntos a reconocer, tandas a aguantar
        public float Segundos;                // sostener la zona, aguantar o preparar el sabotaje
        public float Limite;                  // 0 = sin reloj
        public ClaseDeTropa[] Rivales = Array.Empty<ClaseDeTropa>();
        public Especial Refuerzo;             // un especial con la ultima tanda

        public ObjetivoDeMision En(float limite) { Limite = limite; return this; }
        public ObjetivoDeMision Con(Especial e) { Refuerzo = e; return this; }
    }

    public sealed class MisionDeActo
    {
        public string Id, Titulo, Mapa, Antes, Despues;
        public ClimaDeMision Clima;
        public ObjetivoDeMision[] Objetivos;
        public int Numero;                    // 0..n-1 en toda la libreta: es lo que viaja por la red
        public CampanaDeActo Campana;
        public Paisaje Paisaje => Campana.Acto.Paisaje;
    }

    public sealed class CampanaDeActo
    {
        public string Titulo, Resumen;
        public MisionDeActo[] Misiones;
        public ActoDeLibreta Acto;
    }

    public sealed class ActoDeLibreta
    {
        public int Numero;
        public string Titulo, Inspiracion, Quien, Contexto, Cierre;
        public Paisaje Paisaje;
        public CampanaDeActo[] Campanas;
    }

    // LA LIBRETA: la misma libreta de sanidad pasa de mano en mano por cinco guerras. Cada acto es ficcion inspirada en un conflicto real:
    // sin personas, unidades ni hechos reales, y contada por quien atiende heridos. Un archivo por acto (Libreta.Acto*.cs).
    public static partial class Libreta
    {
        public const string Titulo = "LA LIBRETA";
        public const string Presentacion = "Una libreta de sanidad pasa de mano en mano por cinco guerras. Quien la recibe anota a los que volvieron. " +
            "Es ficción inspirada en conflictos reales: las personas y las unidades son inventadas; el respeto por quienes los vivieron, no.";

        const string Cruce = "SC_Dominio", Bruma = "SC_DominioBruma", Rio = "SC_Bandera_Rio", Cantera = "SC_Bandera_Cantera";
        public static readonly string[] Mapas = { Cruce, Bruma, Rio, Cantera };

        static ActoDeLibreta[] actos;
        static MisionDeActo[] misiones;

        public static IReadOnlyList<ActoDeLibreta> Actos { get { Armar(); return actos; } }
        public static IReadOnlyList<MisionDeActo> Misiones { get { Armar(); return misiones; } }
        public static MisionDeActo Por(int numero) => numero >= 0 && numero < Misiones.Count ? misiones[numero] : null;
        public static MisionDeActo Por(string id) => Array.Find((MisionDeActo[])Misiones, m => m.Id == id);
        public static MisionDeActo Siguiente(MisionDeActo m) => m == null ? null : Por(m.Numero + 1);

        static void Armar()
        {
            if (actos != null) return;
            var a = new[] { Acto1(), Acto2(), Acto3(), Acto4(), Acto5() };
            var todas = new List<MisionDeActo>();
            for (int i = 0; i < a.Length; i++)
            {
                a[i].Numero = i + 1;
                foreach (var c in a[i].Campanas)
                {
                    c.Acto = a[i];
                    foreach (var m in c.Misiones) { m.Campana = c; m.Numero = todas.Count; todas.Add(m); }
                }
            }
            misiones = todas.ToArray();
            actos = a;
        }

        // ------------------------------------------------------------ vocabulario de las misiones
        static CampanaDeActo C(string titulo, string resumen, params MisionDeActo[] misiones) => new CampanaDeActo { Titulo = titulo, Resumen = resumen, Misiones = misiones };
        static MisionDeActo M(string id, string titulo, string mapa, ClimaDeMision clima, string antes, string despues, params ObjetivoDeMision[] objetivos)
            => new MisionDeActo { Id = id, Titulo = titulo, Mapa = mapa, Clima = clima, Antes = antes, Despues = despues, Objetivos = objetivos };

        static ObjetivoDeMision Ir(Lugar p, string t) => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Llegar, Donde = p, Texto = t };
        static ObjetivoDeMision Tomar(Lugar p, float s, string t, params ClaseDeTropa[] r) => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Tomar, Donde = p, Segundos = s, Texto = t, Rivales = r };
        static ObjetivoDeMision Aguantar(Lugar p, float s, int tandas, string t, params ClaseDeTropa[] r)
            => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Aguantar, Donde = p, Segundos = s, Cantidad = tandas, Texto = t, Rivales = r };
        static ObjetivoDeMision Limpiar(Lugar p, string t, params ClaseDeTropa[] r) => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Limpiar, Donde = p, Texto = t, Rivales = r };
        static ObjetivoDeMision Evacuar(int n, Lugar p, string t) => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Evacuar, Donde = p, Cantidad = n, Texto = t };
        static ObjetivoDeMision Auxiliar(int n, Lugar p, string t) => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Auxiliar, Donde = p, Cantidad = n, Texto = t };
        static ObjetivoDeMision Reconocer(int n, string t) => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Reconocer, Donde = Lugar.Centro, Cantidad = n, Texto = t };
        static ObjetivoDeMision Sabotear(Lugar p, float s, string t, params ClaseDeTropa[] r)
            => new ObjetivoDeMision { Tipo = TipoDeObjetivo.Sabotear, Donde = p, Segundos = s, Texto = t, Rivales = r };

        const ClaseDeTropa Fus = ClaseDeTropa.Fusilero, Asa = ClaseDeTropa.Asalto, Fra = ClaseDeTropa.Francotirador, Exp = ClaseDeTropa.Explorador,
            Ame = ClaseDeTropa.Ametrallador, Esc = ClaseDeTropa.Escopetero, Gra = ClaseDeTropa.Granadero, Mil = ClaseDeTropa.Miliciano, Med = ClaseDeTropa.Medico;
    }
}
