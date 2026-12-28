using SP.Actors;

namespace SP.Red
{
    // Misiones que se pueden jugar en cooperativo sobre la misma SesionEnRed que usan los modos de zombis. En Empezar: 1-7 capitulos de
    // Sal Negra, 101-103 olas, 201 en adelante estas. Agregar una mision es agregar una linea: la replica (CoopDeCampana) no sabe de niveles.
    public static class CampanaEnRed
    {
        public const int Primera = 201;
        static readonly (string titulo, string escena)[] misiones =
        {
            ("STRATEGIC POINT", "SC_Gameplay"),
            ("OPERACION CUARTEL", "SC_Operacion"),
            ("PUENTE CORTADO", "SC_Nivel3"),
            ("REFINERIA EN LLAMAS", "SC_Nivel4"),
            ("LA ANTENA", "SC_Nivel5"),
        };

        public static int Cantidad => misiones.Length;
        public static bool Valida(int partida) => partida >= Primera && partida < Primera + misiones.Length;
        public static string Titulo(int partida) => misiones[partida - Primera].titulo;
        public static string Escena(int partida) => misiones[partida - Primera].escena;

        public static bool EnCurso => Sesion.Red != null && Valida(Sesion.Red.Capitulo);
        public static bool SoyInvitado => Sesion.EnRed && !Sesion.TengoAutoridad;

        // A ese soldado lo maneja una persona desde otra maquina: ni la IA, ni las ordenes, ni un cambio de cuerpo se lo pueden sacar.
        public static bool EsDeOtroJugador(Soldier s) =>
            Sesion.EnRed && s != null && s.Brain != null && s.Brain.IsPossessedByPlayer && s.Brain.IdDeJugador != Sesion.JugadorLocal;
    }
}
