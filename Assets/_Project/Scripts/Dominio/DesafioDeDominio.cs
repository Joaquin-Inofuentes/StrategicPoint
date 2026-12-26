using SP.Core;

namespace SP.Dominio
{
    // Cuanto aprieta el rival en una partida real (lo aplica el director al arrancar; las reglas puras no lo ven).
    public sealed class DesafioDeDominio
    {
        public float VidaDelRival = 1f;       // aguante de su infanteria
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
                return new DesafioDeDominio { VidaDelRival = 1.4f, CreditosExtra = 250, ApoyoPorCiclo = 10, BonoPorBanderaDeVentaja = 9, AyudaPorBanderaDeDesventaja = 4, DefensoresEnCentro = 2, DefensoresEnBase = 2, SegundosEntreContraofensivas = 30f, TamanoDeContraofensiva = 5, SegundosParaDominioTotal = 75f };
            return new DesafioDeDominio { VidaDelRival = 1.2f, CreditosExtra = 150, ApoyoPorCiclo = 6, BonoPorBanderaDeVentaja = 7, AyudaPorBanderaDeDesventaja = 5, DefensoresEnCentro = 1, DefensoresEnBase = 2, SegundosEntreContraofensivas = 35f, TamanoDeContraofensiva = 4 };
        }
    }
}
