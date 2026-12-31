using UnityEngine;
using UnityEngine.UI;
using SP.Red;
using SP.UI.Lobby;

namespace SP.Zombis
{
    // Entrada al lobby desde los menus de siempre (Sal Negra, modos y La Libreta) y numeros de partida que se pueden jugar en red.
    // La pantalla es PantallaDeLobby: una sola para todo lo que es en linea.
    public static class MenuSalaZombi
    {
        public const int PrimeraArena = 101;   // en Empezar: 1-7 capitulos, 101-103 arenas de olas

        public static bool Valida(int p) => (p >= 1 && p <= ModoZombi.CantidadDeCapitulos) || (p >= PrimeraArena && p < PrimeraArena + Olas.MenuDeOlas.Arenas.Length) || CampanaEnRed.Valida(p);
        public static string Titulo(int p) => CampanaEnRed.EsModo(p) || CampanaEnRed.EsSalNegra(p) ? CampanaEnRed.Titulo(p) : CampanaEnRed.Valida(p) ? "CAMPAÑA · " + CampanaEnRed.Titulo(p) : !Valida(p) ? "?" : p >= PrimeraArena ? "OLAS · " + Olas.MenuDeOlas.Titulos[p - PrimeraArena] : MenuZombi.Titulos[p - 1];
        public static string Escena(int p) => CampanaEnRed.Valida(p) ? CampanaEnRed.Escena(p) : p >= PrimeraArena ? Olas.MenuDeOlas.Escena(Olas.MenuDeOlas.Arenas[p - PrimeraArena]) : ModoZombi.Escena(p);

        // Campana, capitulos 1 a 7 y despues las tres arenas.
        public static int Siguiente(int p) =>
            p == ModoZombi.CantidadDeCapitulos ? PrimeraArena : p == PrimeraArena + Olas.MenuDeOlas.Arenas.Length - 1 ? CampanaEnRed.Primera
                : CampanaEnRed.Valida(p) ? (CampanaEnRed.Siguiente(p) > 0 ? CampanaEnRed.Siguiente(p) : 1) : p + 1;

        // Primera partida de cada grupo: Sal Negra, olas, campana clasica, La Libreta y los modos.
        static readonly int[] grupos = { 1, PrimeraArena, CampanaEnRed.Primera, CampanaEnRed.PrimeraDeLibreta, CampanaEnRed.PrimerModo, CampanaEnRed.PrimerModo + 2, CampanaEnRed.PrimerRts, CampanaEnRed.PrimerDuelo, CampanaEnRed.PrimerDuelo + 2, CampanaEnRed.PrimeraSupervivencia };

        static int Grupo(int p) { int g = 0; for (int i = 0; i < grupos.Length; i++) if (grupos[i] <= p) g = i; return g; }
        public static int OtroModo(int p, int paso) => grupos[(Grupo(p) + paso + grupos.Length) % grupos.Length];

        // Otra partida del mismo grupo (da la vuelta adentro del grupo).
        public static int OtroMapa(int p, int paso)
        {
            int g = Grupo(p), desde = grupos[g], hasta = desde;
            while (Valida(hasta + 1) && Grupo(hasta + 1) == g) hasta++;
            int n = hasta - desde + 1;
            return desde + (p - desde + paso + n) % n;
        }

        // 'modelo' queda por los menus que ya lo pasan: los botones son los del estilo nuevo.
        public static PantallaDeLobby Abrir(Transform raiz, Button modelo, int partida = 1)
        {
            var p = PantallaDeLobby.Abrir(raiz, partida);
            SP.UI.Inicio.Atras.Primero = p.gameObject;   // ESC es de la sala, no del menu que queda atras
            return p;
        }
    }
}
