using SP.Core;

namespace SP.Dominio
{
    // Cuanto aprieta el rival en una partida real (lo aplica el director al arrancar; las reglas puras no lo ven).
    public sealed class DesafioDeDominio
    {
        public float VidaDelRival = 1f;       // aguante de su infanteria
        public float VidaDeTuTropa = 1f;      // aguante de la tuya: escuadra inicial y reclutas por igual
        public float ProteccionDelJugador = 1f;   // divide el dano que recibe el soldado que manejas
        public int BanderasParaContraofensiva = 3;   // banderas tuyas (yendo ganando) a partir de las que el rival contraataca
        public int TropaExtraDelRival, VehiculosExtraDelRival;   // por encima del tope que dan sus banderas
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
                return new DesafioDeDominio { VidaDeTuTropa = 1.8f, ProteccionDelJugador = 2.5f, AyudaPorBanderaDeDesventaja = 10, BonoPorBanderaDeVentaja = 3, DefensoresEnBase = 1, SegundosEntreContraofensivas = 80f, TamanoDeContraofensiva = 2, SegundosParaDominioTotal = 45f };
            if (d == NivelDificultad.Dificil)
                return new DesafioDeDominio { VidaDelRival = 1.45f, VidaDeTuTropa = 1f, TropaExtraDelRival = 5, VehiculosExtraDelRival = 1, ProteccionDelJugador = 1.3f, CreditosExtra = 250, ApoyoPorCiclo = 10, BonoPorBanderaDeVentaja = 9, AyudaPorBanderaDeDesventaja = 4, DefensoresEnCentro = 2, DefensoresEnBase = 2, SegundosEntreContraofensivas = 30f, TamanoDeContraofensiva = 5, SegundosParaDominioTotal = 75f };
            return new DesafioDeDominio { VidaDelRival = 1.25f, VidaDeTuTropa = 1.1f, ProteccionDelJugador = 1.8f, CreditosExtra = 150, ApoyoPorCiclo = 6, BonoPorBanderaDeVentaja = 6, AyudaPorBanderaDeDesventaja = 6, DefensoresEnCentro = 1, DefensoresEnBase = 2, SegundosEntreContraofensivas = 40f, TamanoDeContraofensiva = 4, TropaExtraDelRival = 3, VehiculosExtraDelRival = 1, SegundosParaDominioTotal = 75f };
        }
    }
}
