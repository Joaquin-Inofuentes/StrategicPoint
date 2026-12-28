using System.Collections.Generic;
using UnityEngine;

namespace SP.Rts
{
    public enum TipoDeUnidad { Obrero, Fusilero, Asalto, Francotirador, Medico, Todoterreno, Tanque }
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
        public bool Vehiculo => Tipo == TipoDeUnidad.Todoterreno || Tipo == TipoDeUnidad.Tanque;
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

        public static readonly FichaDeUnidad[] Unidades =
        {
            U(TipoDeUnidad.Obrero, "Obrero", 50, 0, 1, 80, 8, 12, 0, 0, 1f, TipoDeEdificio.Centro),
            U(TipoDeUnidad.Fusilero, "Fusilero", 60, 0, 1, 150, 9, 18, 13, 10, 0.5f, TipoDeEdificio.Cuartel),
            U(TipoDeUnidad.Asalto, "Asalto", 75, 25, 2, 210, 13, 18, 12, 30, 1f, TipoDeEdificio.Cuartel),
            U(TipoDeUnidad.Francotirador, "Francotirador", 75, 40, 2, 120, 14, 26, 21, 12, 1.2f, TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal),
            U(TipoDeUnidad.Medico, "Medico", 60, 30, 1, 130, 11, 18, 11, 6, 0.6f, TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal),
            U(TipoDeUnidad.Todoterreno, "Todoterreno", 130, 50, 3, 320, 18, 24, 16, 26, 0.5f, TipoDeEdificio.Fabrica),
            U(TipoDeUnidad.Tanque, "Tanque", 220, 120, 5, 650, 28, 24, 19, 90, 1.6f, TipoDeEdificio.Fabrica, TipoDeEdificio.Arsenal),
        };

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

        static FichaDeUnidad U(TipoDeUnidad t, string n, int ch, int co, int cupo, int vida, float seg, float vision, float alcance, int danoEdif, float cadencia, TipoDeEdificio productor, TipoDeEdificio? requiere = null)
            => new FichaDeUnidad { Tipo = t, Nombre = n, Costo = new Costo(ch, co), Cupo = cupo, Vida = vida, Segundos = seg, Vision = vision, Alcance = alcance, DanoAEdificios = danoEdif, Cadencia = cadencia, Productor = productor, Requiere = requiere };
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
