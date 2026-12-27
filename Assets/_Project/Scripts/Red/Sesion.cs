namespace SP.Red
{
    // La sesion en curso. Por defecto local: la campana no necesita abrir nada.
    public static class Sesion
    {
        public static ISesion Actual { get; private set; } = new SesionLocal();
        public static bool EnRed => Actual.EnRed;
        public static bool TengoAutoridad => Actual.TengoAutoridad;
        public static int JugadorLocal => Actual.JugadorLocal;

        public static SesionEnRed Red => Actual as SesionEnRed;

        public static void Abrir(ISesion sesion)
        {
            UnityEngine.Time.timeScale = 1f;   // en red nadie mas puede tocar el reloj: se entra con el normal
            Actual = sesion ?? new SesionLocal();
        }

        // Al salir de una sesion de red se limpian los estaticos del juego (la campana tiene que quedar como recien abierta).
        public static void Cerrar()
        {
            bool eraRed = Actual.EnRed;
            Red?.Cerrar();
            Reiniciar();
            if (eraRed) SP.Core.ReinicioDeEstaticos.Restablecer();
        }

        public static void Reiniciar() { Red?.Cerrar(); Actual = new SesionLocal(); }
    }
}
