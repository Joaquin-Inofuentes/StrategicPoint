using UnityEngine;

namespace SP.Estandarte
{
    // Lo que se elige en el menu antes de entrar, y los nombres de escena del modo.
    public static class AjustesDeBandera
    {
        public const string EscenaDeRio = "SC_Bandera_Rio", EscenaDeCantera = "SC_Bandera_Cantera";
        public static readonly string[] Escenas = { EscenaDeRio, EscenaDeCantera };
        public static readonly string[] NombresDeMapa = { "PASO DEL RIO", "LA CANTERA" };
        public const int IdDeProgreso = 40;   // aparte de la campana y de Dominio
        public static readonly int[] Capturas = { 1, 3, 5 };
        public static readonly int[] Rondas = { 1, 2, 3 };       // rondas para ganar
        public static readonly int[] Minutos = { 3, 6, 10 };     // por ronda

        public static int CapturasPorRonda { get => Leer("sp_bandera_capturas", Capturas, 3); set => Guardar("sp_bandera_capturas", value); }
        public static int RondasParaGanar { get => Leer("sp_bandera_rondas", Rondas, 2); set => Guardar("sp_bandera_rondas", value); }
        public static int MinutosPorRonda { get => Leer("sp_bandera_minutos", Minutos, 6); set => Guardar("sp_bandera_minutos", value); }
        public static int Mapa { get => Mathf.Clamp(PlayerPrefs.GetInt("sp_bandera_mapa", 0), 0, Escenas.Length - 1); set => Guardar("sp_bandera_mapa", value); }

        public static int Siguiente(int[] opciones, int actual) => opciones[(System.Array.IndexOf(opciones, actual) + 1) % opciones.Length];

        static int Leer(string clave, int[] opciones, int porDefecto)
        {
            int v = PlayerPrefs.GetInt(clave, porDefecto);
            return System.Array.IndexOf(opciones, v) >= 0 ? v : porDefecto;
        }

        static void Guardar(string clave, int v) { PlayerPrefs.SetInt(clave, v); PlayerPrefs.Save(); }
    }
}
