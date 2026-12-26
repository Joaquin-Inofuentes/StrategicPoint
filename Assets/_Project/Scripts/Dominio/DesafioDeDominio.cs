using SP.Core;

namespace SP.Dominio
{
    // Cuanto aprieta el rival en una partida real (lo aplica el director al arrancar; las reglas puras no lo ven).
    public sealed class DesafioDeDominio
    {
        public int CreditosExtra;             // para sacar un vehiculo en los primeros segundos
        public int ApoyoPorCiclo;             // ingreso fijo extra cada 5 s
        public int BonoPorBanderaDeVentaja;   // ingreso extra del rival por cada bandera que el jugador le saca (anti bola de nieve)
        public int AyudaPorBanderaDeDesventaja;   // lo mismo para el jugador cuando va atras
        public int DefensoresEnCentro, DefensoresEnBase;
        public float SegundosEntreContraofensivas;
        public int TamanoDeContraofensiva;
        public float SegundosParaDominioTotal = 60f;

        public static DesafioDeDominio De(NivelDificultad d)
        {
            if (d == NivelDificultad.Facil)
                return new DesafioDeDominio { CreditosExtra = 0, ApoyoPorCiclo = 0, BonoPorBanderaDeVentaja = 3, AyudaPorBanderaDeDesventaja = 8, DefensoresEnCentro = 0, DefensoresEnBase = 1, SegundosEntreContraofensivas = 80f, TamanoDeContraofensiva = 2, SegundosParaDominioTotal = 45f };
            if (d == NivelDificultad.Dificil)
                return new DesafioDeDominio { CreditosExtra = 200, ApoyoPorCiclo = 7, BonoPorBanderaDeVentaja = 8, AyudaPorBanderaDeDesventaja = 4, DefensoresEnCentro = 2, DefensoresEnBase = 2, SegundosEntreContraofensivas = 40f, TamanoDeContraofensiva = 3, SegundosParaDominioTotal = 75f };
            return new DesafioDeDominio { CreditosExtra = 120, ApoyoPorCiclo = 4, BonoPorBanderaDeVentaja = 6, AyudaPorBanderaDeDesventaja = 6, DefensoresEnCentro = 1, DefensoresEnBase = 2, SegundosEntreContraofensivas = 40f, TamanoDeContraofensiva = 3 };
        }
    }
}
