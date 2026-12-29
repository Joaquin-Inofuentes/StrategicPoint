using SP.Actors;
using SP.Campana;

namespace SP.Red
{
    // Misiones que se pueden jugar en cooperativo sobre la misma SesionEnRed que usan los modos de zombis. En Empezar: 1-7 capitulos de
    // Sal Negra, 101-103 olas, 201-205 misiones clasicas, 301 en adelante las de La Libreta y 401 en adelante los modos (410 a 413: olas con tu escuadra). Sumar una mision es sumar un dato: la
    // replica (CoopDeCampana) no sabe de niveles.
    public static class CampanaEnRed
    {
        public const int Primera = 201, PrimeraDeLibreta = 301, PrimerModo = 401;
        static readonly (string titulo, string escena)[] clasicas =
        {
            ("STRATEGIC POINT", "SC_Gameplay"),
            ("OPERACION CUARTEL", "SC_Operacion"),
            ("PUENTE CORTADO", "SC_Nivel3"),
            ("REFINERIA EN LLAMAS", "SC_Nivel4"),
            ("LA ANTENA", "SC_Nivel5"),
        };

        static readonly (string titulo, string escena)[] modos =
        {
            ("PUESTOS · CRUCE DE CAMINOS", "SC_Dominio"),
            ("PUESTOS · BRUMA", "SC_DominioBruma"),
            ("BANDERA · PASO DEL RIO", "SC_Bandera_Rio"),
            ("BANDERA · LA CANTERA", "SC_Bandera_Cantera"),
            ("RTS EN EQUIPO · VALLE PARTIDO", SP.Rts.RtsDirector.Escena),
            ("RTS EN EQUIPO · CANTERA ROJA", SP.Rts.RtsDirector.Escena),
            ("RTS DUELO · VALLE PARTIDO", SP.Rts.RtsDirector.Escena),
            ("RTS DUELO · CANTERA ROJA", SP.Rts.RtsDirector.Escena),
            ("CRUCE DE VIAS (MOBA)", SP.Moba.JuegoMoba.Escena),
            ("OLAS CON TU ESCUADRA · " + SP.Horda.HordaActiva.Titulos[0], SP.Horda.HordaActiva.Mapas[0]),
            ("OLAS CON TU ESCUADRA · " + SP.Horda.HordaActiva.Titulos[1], SP.Horda.HordaActiva.Mapas[1]),
            ("OLAS CON TU ESCUADRA · " + SP.Horda.HordaActiva.Titulos[2], SP.Horda.HordaActiva.Mapas[2]),
            ("OLAS CON TU ESCUADRA · " + SP.Horda.HordaActiva.Titulos[3], SP.Horda.HordaActiva.Mapas[3]),
        };

        public static int Cantidad => clasicas.Length + Libreta.Misiones.Count + modos.Length;
        public static int Partida(int i) => i < clasicas.Length ? Primera + i : i < clasicas.Length + Libreta.Misiones.Count ? PrimeraDeLibreta + i - clasicas.Length : PrimerModo + i - clasicas.Length - Libreta.Misiones.Count;
        public static int Siguiente(int partida) => partida == Primera + clasicas.Length - 1 ? PrimeraDeLibreta : partida == PrimeraDeLibreta + Libreta.Misiones.Count - 1 ? PrimerModo : partida == PrimerModo + modos.Length - 1 ? -1 : partida + 1;
        public static bool EsClasica(int partida) => partida >= Primera && partida < Primera + clasicas.Length;
        public const int PrimerRts = PrimerModo + 4, PrimerDuelo = PrimerRts + 2;
        public const int PrimeraSupervivencia = PrimerDuelo + 3;
        public static bool EsSupervivencia(int partida) => partida >= PrimeraSupervivencia && partida < PrimerModo + modos.Length;
        // Antes de cargar: que arranca en ese mapa (la mision, las olas o la partida de siempre).
        public static void Preparar(int partida)
        {
            SP.Horda.HordaActiva.Elegir(EsSupervivencia(partida) ? Escena(partida) : null);
            MisionActiva.Elegir(Mision(partida));
        }
        public static int MapaDeRts(int partida) => partida >= PrimerRts && partida < PrimerDuelo + 2 ? (partida - PrimerRts) % 2 : 0;
        public static bool EsDuelo(int partida) => partida >= PrimerDuelo && partida < PrimerDuelo + 2;
        public static bool EsModo(int partida) => partida >= PrimerModo && partida < PrimerModo + modos.Length;
        public static MisionDeActo Mision(int partida) => Libreta.Por(partida - PrimeraDeLibreta);
        // Sal Negra con la escuadra: el numero de partida es el del capitulo.
        public static bool EsSalNegra(int partida) => partida >= 1 && partida <= SP.Zombis.ModoZombi.CantidadDeCapitulos;
        public static bool Valida(int partida) => EsSalNegra(partida) || EsClasica(partida) || EsModo(partida) || Mision(partida) != null;
        public static string Titulo(int partida) => EsSalNegra(partida) ? "SAL NEGRA · " + SP.Zombis.MenuZombi.Titulos[partida - 1] : EsClasica(partida) ? clasicas[partida - Primera].titulo : EsModo(partida) ? modos[partida - PrimerModo].titulo : Mision(partida).Titulo;
        public static string Escena(int partida) => EsSalNegra(partida) ? SP.Zombis.ModoZombi.Escena(partida) : EsClasica(partida) ? clasicas[partida - Primera].escena : EsModo(partida) ? modos[partida - PrimerModo].escena : Mision(partida).Mapa;

        public static bool EnCurso => Sesion.Red != null && Valida(Sesion.Red.Capitulo);
        public static bool SoyInvitado => Sesion.EnRed && !Sesion.TengoAutoridad;

        // A ese soldado lo maneja una persona desde otra maquina: ni la IA, ni las ordenes, ni un cambio de cuerpo se lo pueden sacar.
        public static bool EsDeOtroJugador(Soldier s) =>
            Sesion.EnRed && s != null && s.Brain != null && s.Brain.IsPossessedByPlayer && s.Brain.IdDeJugador != Sesion.JugadorLocal;
    }
}
