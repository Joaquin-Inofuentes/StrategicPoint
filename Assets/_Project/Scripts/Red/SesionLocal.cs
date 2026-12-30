namespace SP.Red
{
    // Sin red: guarda el ultimo comando de cada jugador y esta maquina tiene la autoridad.
    public sealed class SesionLocal : ISesion
    {
        readonly ComandoDeJugador[] comandos = new ComandoDeJugador[IdsDeJugador.Maximo];
        readonly bool[] hay = new bool[IdsDeJugador.Maximo];

        public bool EnRed => false;
        public bool TengoAutoridad => true;
        public int JugadorLocal => IdsDeJugador.Local;
        public bool EsRemoto(int jugador) => false;

        public void EnviarComando(int jugador, in ComandoDeJugador comando)
        {
            if (jugador < 0 || jugador >= comandos.Length) return;
            comandos[jugador] = comando; hay[jugador] = true;
        }

        public bool TryComando(int jugador, out ComandoDeJugador comando)
        {
            bool ok = jugador >= 0 && jugador < comandos.Length && hay[jugador];
            comando = ok ? comandos[jugador] : default;
            return ok;
        }
    }
}
