using System.Collections.Generic;
using UnityEngine;
using SP.Tropa;

namespace SP.Rts
{
    public enum TipoDeUnidad { Obrero, Fusilero, Asalto, Francotirador, Medico, Todoterreno, Tanque,
        Explorador, Miliciano, Escopetero, Ametrallador, Granadero, TodoterrenoBlindado, TanquePesado,
        // Tipos especializados, en el orden de ClaseDeTropa (RtsCatalogo.De).
        AmetralladorPesado, Morterista, Antitanque, GranaderoRotativo, ObservadorDeArtilleria, FusileroDeSalto, GranaderoDeMano,
        Brechero, TiradorDesignado, AmetralladorLigero, LanzacohetesMultiple, Rastreador, TiradorDeNido, Telemetrista,
        ComandoNocturno, Paracaidista, Machetero, Minador, Desminador, Demoledor, Fortificador,
        Mecanico, Lanzallamas, Paramedico, Camillero, Municionero, Radiooperador, Abastecedor,
        Teniente, Sargento, Abanderado, PoliciaMilitar, Mensajero, OperadorDeDron, EscuderoDePaves,
        GuiaDePerro, Descontaminador, CazadorDeTanques, GuardiaDeElite, Interrogador, Tanquista, PilotoDerribado,
        ArtilleroDeAfuste, LanzadorDeCarga, VecinoArmado, Guerrillero, Mercenario, Saboteador, Centinela,
        Recluta }   // al final: el numero es el indice
    public enum TipoDeEdificio { Centro, Deposito, Vivienda, Cuartel, Fabrica, Arsenal, Torreta }
    public enum Mejora { Municion1, Municion2, Blindaje1, Blindaje2, Cosecha, Marcha, Optica, Asedio }
    public enum TipoDeRecurso { Chatarra, Combustible }

    public struct Costo
    {
        public int Chatarra, Combustible;
        public Costo(int ch, int co) { Chatarra = ch; Combustible = co; }
        public override string ToString() => Combustible > 0 ? Chatarra + " CH " + Combustible + " CO" : Chatarra + " CH";
    }

    public sealed class FichaDeUnidad
    {
        public TipoDeUnidad Tipo; public string Nombre; public Costo Costo; public int Cupo, Vida; public float Segundos, Vision, Alcance;
        public int DanoAEdificios; public float Cadencia; public TipoDeEdificio Productor; public TipoDeEdificio? Requiere;
        public ClaseDeTropa Clase;            // infanteria: que soldado es (CatalogoDeTropa)
        public bool Vehiculo => Clase == ClaseDeTropa.SinDefinir;
        public bool Ligero;                   // vehiculo sin canon
        public float Escala = 1f, Rapidez = 1f;
    }

    public sealed class FichaDeEdificio
    {
        public TipoDeEdificio Tipo; public string Nombre, Ayuda; public Costo Costo; public int Vida, Cupo; public float Segundos, Vision, Lado, Alto;
        public TipoDeEdificio? Requiere;
    }

    public sealed class FichaDeMejora
    {
        public Mejora Id; public string Nombre, Efecto; public Costo Costo; public float Segundos; public Mejora? Previa; public TipoDeEdificio? Requiere;
    }

    // RTS: todos los numeros del modo en un solo lugar.
    public static class RtsCatalogo
    {
        public const int CupoMaximo = 50, ColaMaxima = 5, CargaBase = 10;
        public const float SegundosDeExtraccion = 2.5f, BonoDeMunicion = 0.2f, BonoDeBlindaje = 0.2f, BonoDeCosecha = 0.5f,
            BonoDeMarcha = 0.2f, BonoDeOptica = 0.25f, BonoDeAsedio = 0.6f;
        public const float AlcanceDeTorreta = 18f, CadenciaDeTorreta = 0.45f; public const int DanoDeTorreta = 14;

        // Combate de la infanteria: fraccion del dano que entra, cobertura, retirada, granadas y francotirador.
        public const float DanoACubierto = 0.5f, DanoAvanzando = 0.25f, AnticipoDeCobertura = 18f, RadioDeLaPelea = 34f, VidaDeRetirada = 0.2f;
        public const float RadioDeCobertura = 12f, RadioAlLlegar = 8f, MinimoEnElPuesto = 6f, SegundosFlanqueado = 3f, SegundosSinTiro = 4f, SegundosSinBlanco = 2.5f;
        public const float SegundosDeGranadaPorBando = 50f, SegundosDeGranadaPorUnidad = 40f, RadioDeGrupo = 4f;
        public const int EnemigosParaGranada = 3;
        public const float CargaDeFrancotirador = 2.5f, EsperaDeFrancotirador = 4f;

        static readonly FichaDeUnidad[] deSiempre =
        {
            U(TipoDeUnidad.Obrero, "Obrero", 50, 0, 1, 80, 8, 12, 0, 0, 1f, TipoDeEdificio.Centro, clase: ClaseDeTropa.Obrero),
            U(TipoDeUnidad.Fusilero, "Fusilero", 60, 0, 1, 150, 9, 18, 13, 10, 0.5f, TipoDeEdificio.Cuartel, clase: ClaseDeTropa.Fusilero),
            U(TipoDeUnidad.Asalto, "Asalto", 75, 25, 2, 210, 13, 18, 12, 30, 1f, TipoDeEdificio.Cuartel, clase: ClaseDeTropa.Asalto),
            U(TipoDeUnidad.Francotirador, "Francotirador", 75, 40, 2, 120, 14, 34, 30, 12, 1.2f, TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal, ClaseDeTropa.Francotirador),
            U(TipoDeUnidad.Medico, "Medico", 60, 30, 1, 130, 11, 18, 11, 6, 0.6f, TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal, ClaseDeTropa.Medico),
            U(TipoDeUnidad.Todoterreno, "Todoterreno", 130, 50, 3, 320, 18, 24, 16, 26, 0.5f, TipoDeEdificio.Fabrica, ligero: true, escala: 0.65f, rapidez: 1.5f),
            U(TipoDeUnidad.Tanque, "Tanque", 220, 120, 5, 650, 28, 24, 19, 90, 1.6f, TipoDeEdificio.Fabrica, TipoDeEdificio.Arsenal, escala: 0.85f),
            U(TipoDeUnidad.Explorador, "Explorador", 45, 0, 1, 110, 8, 24, 12, 6, 0.4f, TipoDeEdificio.Centro, clase: ClaseDeTropa.Explorador),
            U(TipoDeUnidad.Miliciano, "Miliciano", 35, 0, 1, 95, 6, 16, 11, 6, 0.5f, TipoDeEdificio.Centro, clase: ClaseDeTropa.Miliciano),
            U(TipoDeUnidad.Escopetero, "Escopetero", 65, 10, 1, 170, 10, 16, 8, 14, 0.9f, TipoDeEdificio.Centro, TipoDeEdificio.Cuartel, ClaseDeTropa.Escopetero),
            U(TipoDeUnidad.Ametrallador, "Ametrallador", 90, 30, 2, 190, 13, 18, 15, 16, 0.35f, TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal, ClaseDeTropa.Ametrallador),
            U(TipoDeUnidad.Granadero, "Granadero", 90, 45, 2, 140, 14, 18, 17, 55, 2f, TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal, ClaseDeTropa.Granadero),
            U(TipoDeUnidad.TodoterrenoBlindado, "Todoterreno blindado", 190, 80, 3, 480, 22, 22, 16, 30, 0.5f, TipoDeEdificio.Fabrica, ligero: true, escala: 0.72f, rapidez: 1.25f),
            U(TipoDeUnidad.TanquePesado, "Tanque pesado", 340, 200, 7, 1000, 40, 22, 19, 120, 1.9f, TipoDeEdificio.Fabrica, TipoDeEdificio.Arsenal, escala: 0.95f, rapidez: 0.75f),
        };

        // Que edificio entrena a cada familia. El Centro saca gente de los alrededores; el Cuartel, soldados de carrera; la Fabrica, a los de oficio.
        public static TipoDeEdificio ProductorDe(FamiliaDeTropa f)
        {
            switch (f)
            {
                case FamiliaDeTropa.Irregulares: case FamiliaDeTropa.Sanidad: case FamiliaDeTropa.Reconocimiento: return TipoDeEdificio.Centro;
                case FamiliaDeTropa.Ingenieros: case FamiliaDeTropa.Tripulaciones: return TipoDeEdificio.Fabrica;
                default: return TipoDeEdificio.Cuartel;
            }
        }

        public static readonly FichaDeUnidad[] Unidades = Juntar();
        static FichaDeUnidad[] Juntar()
        {
            var l = new List<FichaDeUnidad>(deSiempre);
            foreach (var f in CatalogoDeTropa.Tipos)
            {
                // El valor de la ficha se reparte: hasta 60 en chatarra pelada y de ahi para arriba, dos tercios y un tercio.
                int extra = Mathf.Max(0, f.Valor - 60), co = Mathf.RoundToInt(extra / 3f / 5f) * 5;
                var productor = ProductorDe(f.Familia);
                // Los caros piden el Arsenal; en el Centro alcanza con el Cuartel.
                TipoDeEdificio? pide = f.Valor < 90 ? (TipoDeEdificio?)null : productor == TipoDeEdificio.Centro ? TipoDeEdificio.Cuartel : TipoDeEdificio.Arsenal;
                float alcance = Mathf.Clamp(f.Tipo.Alcance, 6f, 21f);
                l.Add(U(De(f.Clase), char.ToUpperInvariant(f.Nombre[0]) + f.Nombre.Substring(1).ToLowerInvariant(), 60 + extra - co - (f.Valor < 60 ? 60 - f.Valor : 0), co, f.Valor >= 110 ? 2 : 1,
                    Mathf.RoundToInt(VidaBase * f.Aguante), 6 + f.Valor / 12, Mathf.Clamp(f.Tipo.Alcance, 16f, 26f), alcance, Mathf.Clamp(f.Tipo.Arma.Dano * Mathf.Max(1, f.Tipo.Arma.Perdigones) / 2, 6, 55),
                    Mathf.Clamp(f.Tipo.Arma.Cadencia, 0.4f, 2f), productor, pide, f.Clase));
            }
            return l.ToArray();
        }
        const int VidaBase = 150;
        public static TipoDeUnidad De(ClaseDeTropa tipo) => (TipoDeUnidad)((int)TipoDeUnidad.TanquePesado + (int)tipo - CatalogoDeTropa.Comunes);
        // Familia con la que aparece en el panel del edificio.
        public static FamiliaDeTropa FamiliaDe(FichaDeUnidad f) => f.Vehiculo ? FamiliaDeTropa.Linea : CatalogoDeTropa.De(f.Clase).Familia;

        public static readonly FichaDeEdificio[] Edificios =
        {
            E(TipoDeEdificio.Centro, "Centro de mando", "Entrena obreros y recibe recursos. Si cae el ultimo, se pierde.", 400, 0, 1800, 12, 60, 22, 7f, 3.6f),
            E(TipoDeEdificio.Deposito, "Deposito", "Punto de entrega avanzado.", 100, 0, 500, 0, 20, 14, 3.5f, 2f),
            E(TipoDeEdificio.Vivienda, "Vivienda", "+8 de cupo.", 80, 0, 400, 8, 16, 12, 3.5f, 2.2f),
            E(TipoDeEdificio.Cuartel, "Cuartel", "Infanteria.", 150, 0, 900, 0, 28, 14, 6f, 3f),
            E(TipoDeEdificio.Fabrica, "Fabrica", "Todoterrenos y tanques.", 220, 80, 1100, 0, 36, 14, 7f, 3.4f, TipoDeEdificio.Cuartel),
            E(TipoDeEdificio.Arsenal, "Arsenal", "Arbol de mejoras.", 140, 50, 700, 0, 28, 14, 5f, 2.8f, TipoDeEdificio.Cuartel),
            E(TipoDeEdificio.Torreta, "Torreta", "Defensa fija.", 120, 30, 600, 0, 22, 20, 2.5f, 1.8f, TipoDeEdificio.Cuartel),
        };

        public static readonly FichaDeMejora[] Mejoras =
        {
            M(Mejora.Municion1, "Municion I", "+20% de dano", 120, 60, 30),
            M(Mejora.Municion2, "Municion II", "+20% de dano mas", 200, 120, 45, Mejora.Municion1, TipoDeEdificio.Fabrica),
            M(Mejora.Blindaje1, "Blindaje I", "-17% de dano recibido", 120, 60, 30),
            M(Mejora.Blindaje2, "Blindaje II", "mas blindaje", 200, 120, 45, Mejora.Blindaje1, TipoDeEdificio.Fabrica),
            M(Mejora.Cosecha, "Cosecha", "obreros +50% de carga", 150, 0, 30),
            M(Mejora.Marcha, "Marcha", "infanteria +20% veloz", 100, 50, 25),
            M(Mejora.Optica, "Optica", "+25% de vision", 100, 40, 25, Mejora.Marcha),
            M(Mejora.Asedio, "Asedio", "+60% contra edificios", 180, 100, 40, Mejora.Municion1, TipoDeEdificio.Fabrica),
        };

        public static FichaDeUnidad De(TipoDeUnidad t) => Unidades[(int)t];
        public static FichaDeEdificio De(TipoDeEdificio t) => Edificios[(int)t];
        public static FichaDeMejora De(Mejora m) => Mejoras[(int)m];

        static FichaDeUnidad U(TipoDeUnidad t, string n, int ch, int co, int cupo, int vida, float seg, float vision, float alcance, int danoEdif, float cadencia, TipoDeEdificio productor, TipoDeEdificio? requiere = null,
            ClaseDeTropa clase = ClaseDeTropa.SinDefinir, bool ligero = false, float escala = 1f, float rapidez = 1f)
            => new FichaDeUnidad { Tipo = t, Nombre = n, Costo = new Costo(ch, co), Cupo = cupo, Vida = vida, Segundos = seg, Vision = vision, Alcance = alcance, DanoAEdificios = danoEdif, Cadencia = cadencia, Productor = productor, Requiere = requiere,
                Clase = clase, Ligero = ligero, Escala = escala, Rapidez = rapidez };
        static FichaDeEdificio E(TipoDeEdificio t, string n, string ayuda, int ch, int co, int vida, int cupo, float seg, float vision, float lado, float alto, TipoDeEdificio? requiere = null)
            => new FichaDeEdificio { Tipo = t, Nombre = n, Ayuda = ayuda, Costo = new Costo(ch, co), Vida = vida, Cupo = cupo, Segundos = seg, Vision = vision, Lado = lado, Alto = alto, Requiere = requiere };
        static FichaDeMejora M(Mejora id, string n, string efecto, int ch, int co, float seg, Mejora? previa = null, TipoDeEdificio? requiere = null)
            => new FichaDeMejora { Id = id, Nombre = n, Efecto = efecto, Costo = new Costo(ch, co), Segundos = seg, Previa = previa, Requiere = requiere };
    }

    // Recursos y arbol de mejoras de un bando (sin escena).
    public sealed class RtsBando
    {
        public int Chatarra = 250, Combustible = 50;
        public float FactorDeIngreso = 1f;
        public int Recolectado, UnidadesCreadas, UnidadesPerdidas, EdificiosPerdidos, Bajas;
        public readonly HashSet<Mejora> Hechas = new HashSet<Mejora>();
        public readonly HashSet<Mejora> EnCurso = new HashSet<Mejora>();
        float restoCh, restoCo;

        public bool Alcanza(Costo c) => Chatarra >= c.Chatarra && Combustible >= c.Combustible;
        public bool Cobrar(Costo c)
        {
            if (!Alcanza(c)) return false;
            Chatarra -= c.Chatarra; Combustible -= c.Combustible;
            return true;
        }
        public void Devolver(Costo c) { Chatarra += c.Chatarra; Combustible += c.Combustible; }
        public void Ingresar(TipoDeRecurso tipo, int cantidad)
        {
            if (tipo == TipoDeRecurso.Chatarra)
            {
                restoCh += cantidad * FactorDeIngreso; int n = Mathf.FloorToInt(restoCh); restoCh -= n; Chatarra += n; Recolectado += n;
            }
            else
            {
                restoCo += cantidad * FactorDeIngreso; int n = Mathf.FloorToInt(restoCo); restoCo -= n; Combustible += n; Recolectado += n;
            }
        }
        public bool Tiene(Mejora m) => Hechas.Contains(m);
        public bool PuedeInvestigar(Mejora m, System.Func<TipoDeEdificio, bool> tiene)
        {
            var f = RtsCatalogo.De(m);
            return !Hechas.Contains(m) && !EnCurso.Contains(m) && (!f.Previa.HasValue || Hechas.Contains(f.Previa.Value))
                && (!f.Requiere.HasValue || tiene(f.Requiere.Value)) && Alcanza(f.Costo);
        }
        public float FactorDeDano => 1f + (Tiene(Mejora.Municion1) ? RtsCatalogo.BonoDeMunicion : 0f) + (Tiene(Mejora.Municion2) ? RtsCatalogo.BonoDeMunicion : 0f);
        public float FactorDeBlindaje => 1f + (Tiene(Mejora.Blindaje1) ? RtsCatalogo.BonoDeBlindaje : 0f) + (Tiene(Mejora.Blindaje2) ? RtsCatalogo.BonoDeBlindaje : 0f);
        public float FactorDeVision => Tiene(Mejora.Optica) ? 1f + RtsCatalogo.BonoDeOptica : 1f;
        public int Carga => Mathf.RoundToInt(RtsCatalogo.CargaBase * (Tiene(Mejora.Cosecha) ? 1f + RtsCatalogo.BonoDeCosecha : 1f));
    }
}
