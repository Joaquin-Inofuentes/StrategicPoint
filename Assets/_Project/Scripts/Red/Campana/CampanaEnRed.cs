using SP.Actors;
using SP.Campana;

namespace SP.Red
{
    // Misiones que se pueden jugar en cooperativo sobre la misma SesionEnRed que usan los modos de zombis. En Empezar: 1-7 capitulos de
    // Sal Negra, 101-103 olas, 201-205 misiones clasicas y 301 en adelante las de La Libreta. Sumar una mision es sumar un dato: la
    // replica (CoopDeCampana) no sabe de niveles.
    public static class CampanaEnRed
    {
        public const int Primera = 201, PrimeraDeLibreta = 301;
        static readonly (string titulo, string escena)[] clasicas =
        {
            ("STRATEGIC POINT", "SC_Gameplay"),
            ("OPERACION CUARTEL", "SC_Operacion"),
            ("PUENTE CORTADO", "SC_Nivel3"),
            ("REFINERIA EN LLAMAS", "SC_Nivel4"),
            ("LA ANTENA", "SC_Nivel5"),
        };

        public static int Cantidad => clasicas.Length + Libreta.Misiones.Count;
        public static int Partida(int i) => i < clasicas.Length ? Primera + i : PrimeraDeLibreta + i - clasicas.Length;
        public static int Siguiente(int partida) => partida == Primera + clasicas.Length - 1 ? PrimeraDeLibreta : partida == PrimeraDeLibreta + Libreta.Misiones.Count - 1 ? -1 : partida + 1;
        public static bool EsClasica(int partida) => partida >= Primera && partida < Primera + clasicas.Length;
        public static MisionDeActo Mision(int partida) => Libreta.Por(partida - PrimeraDeLibreta);
        public static bool Valida(int partida) => EsClasica(partida) || Mision(partida) != null;
        public static string Titulo(int partida) => EsClasica(partida) ? clasicas[partida - Primera].titulo : Mision(partida).Titulo;
        public static string Escena(int partida) => EsClasica(partida) ? clasicas[partida - Primera].escena : Mision(partida).Mapa;

        public static bool EnCurso => Sesion.Red != null && Valida(Sesion.Red.Capitulo);
        public static bool SoyInvitado => Sesion.EnRed && !Sesion.TengoAutoridad;

        // A ese soldado lo maneja una persona desde otra maquina: ni la IA, ni las ordenes, ni un cambio de cuerpo se lo pueden sacar.
        public static bool EsDeOtroJugador(Soldier s) =>
            Sesion.EnRed && s != null && s.Brain != null && s.Brain.IsPossessedByPlayer && s.Brain.IdDeJugador != Sesion.JugadorLocal;
    }
}
