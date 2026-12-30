namespace SP.Red
{
    public static class IdsDeJugador
    {
        public const int Local = 0;
        public const int Maximo = 4;   // supervivientes por partida (PLAN_FASE_ZOMBIS 5.2)
    }

    // Capa entre la entrada local y la simulacion. SesionLocal (solo/bots) o SesionEnRed (anfitrion o cliente sobre un ITransporte).
    public interface ISesion
    {
        bool EnRed { get; }
        // true en la maquina que decide el juego (dano, muertes, apariciones). En local, siempre.
        bool TengoAutoridad { get; }
        int JugadorLocal { get; }
        // true si ese puesto lo maneja una persona desde otra maquina: ahi no escribe ningun bot.
        bool EsRemoto(int jugador);
        void EnviarComando(int jugador, in ComandoDeJugador comando);
        bool TryComando(int jugador, out ComandoDeJugador comando);
    }
}
