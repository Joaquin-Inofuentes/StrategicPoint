namespace SP.Red
{
    public static class IdsDeJugador
    {
        public const int Local = 0;
        public const int Maximo = 4;   // supervivientes por partida (PLAN_FASE_ZOMBIS 5.2)
    }

    // Capa entre la entrada local y la simulacion. SesionLocal (solo/bots) es la unica implementacion hoy; SesionFusion llegara tras SP_FUSION.
    public interface ISesion
    {
        bool EnRed { get; }
        // true en la maquina que decide el juego (dano, muertes, apariciones). En local, siempre.
        bool TengoAutoridad { get; }
        int JugadorLocal { get; }
        void EnviarComando(int jugador, in ComandoDeJugador comando);
        bool TryComando(int jugador, out ComandoDeJugador comando);
    }
}
