using UnityEngine;

namespace SP.Zombis.Olas
{
    public enum Marea { Ninguna, Niebla, Campaneros, Escasez, Salmuera }

    // Numeros de la supervivencia (PLAN_FASE_ZOMBIS §10): sin estado. Cantidad, salud, ritmo y mezcla crecen con la ola y con los jugadores.
    public static class FormulaDeOlas
    {
        public const int CadaCuantoJefe = 5, ChapasIniciales = 60;
        public const int ChapasPorBaja = 1, ChapasPorEspecial = 6, ChapasPorJefe = 60;
        public const int PrecioDeMunicion = 30, PrecioDeBotiquin = 60, PrecioDeBarricada = 45, PrecioDeArreglo = 20, PrecioDeTorreta = 250, PrecioDeBalasDeTorreta = 110;

        static float Equipo(int jugadores) => 0.4f + 0.15f * Mathf.Clamp(jugadores, 1, 4);   // 4 jugadores = 1

        public static int Cantidad(int ola, int jugadores) => Mathf.RoundToInt((8 + 5 * ola) * Equipo(jugadores));
        public static int Salud(int ola, int jugadores, Marea marea) =>
            Mathf.RoundToInt(Infectado.VidaMaxima * (1f + 0.09f * (ola - 1)) * (0.85f + 0.0375f * Mathf.Clamp(jugadores, 1, 4)) * (marea == Marea.Salmuera ? 1.25f : 1f));
        public static float Intervalo(int ola) => Mathf.Max(0.25f, 1.0f - 0.08f * ola);
        public static int Anzuelos(int ola) => ola < 3 ? 0 : 1 + (ola - 3) / 4;
        public static int Campaneros(int ola, Marea marea) => (ola < 2 ? 0 : 1 + (ola - 2) / 5) + (marea == Marea.Campaneros ? 1 : 0);
        public static int Zancudos(int ola) => ola < 4 ? 0 : 1 + (ola - 4) / 3;
        public static int Odres(int ola) => ola < 3 ? 0 : 1 + (ola - 3) / 3;
        // Golpe y paso de los infectados: las olas altas pegan bastante mas fuerte y apuran.
        public static float Fuerza(int ola) => 1.3f + 0.11f * (ola - 1);
        public static float Prisa(int ola) => Mathf.Min(1.45f, 1.05f + 0.035f * (ola - 1));
        public static bool HayJefe(int ola) => ola > 0 && ola % CadaCuantoJefe == 0;
        public static int SaludDelJefe(int ola, int jugadores) => Mathf.RoundToInt(1400 * (ola / CadaCuantoJefe) * Equipo(jugadores));
        public static int Premio(int ola) => 15 + 3 * ola;
        public static int Precio(int baseDePrecio, Marea marea) => marea == Marea.Escasez ? baseDePrecio * 3 / 2 : baseDePrecio;

        // Cada 5 olas (despues del jefe) entra una marea nueva, que dura hasta la siguiente.
        public static Marea MareaDe(int ola, int semilla)
        {
            int tanda = (ola - 1) / CadaCuantoJefe;
            return tanda <= 0 ? Marea.Ninguna : (Marea)(1 + (Mathf.Abs(semilla % 4) + tanda - 1) % 4);
        }

        public static string Nombre(Marea m) => m == Marea.Niebla ? "NIEBLA DE SAL" : m == Marea.Campaneros ? "MAS CAMPANEROS"
            : m == Marea.Escasez ? "ESCASEZ (todo mas caro)" : m == Marea.Salmuera ? "SALMUERA (aguantan mas)" : "";
    }
}
