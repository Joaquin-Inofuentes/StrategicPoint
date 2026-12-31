using UnityEngine;

namespace SP.Core
{
    // Que modo y que mapa eligio el jugador en el menu. Contrato de la fase 3: el menu llama a Elegir justo antes de cargar;
    // el fin de partida lo lee para anotar el record y las metricas. Si la partida no vino del menu (pruebas, pilotos),
    // Modo queda vacio y quien lo lea usa el nombre de la escena.
    public static class PartidaActual
    {
        public static string Modo { get; private set; } = "";
        public static string Mapa { get; private set; } = "";
        public static float ElegidaEn { get; private set; }
        public static bool Hay => !string.IsNullOrEmpty(Modo);

        public static void Elegir(string modo, string mapa)
        {
            Modo = modo ?? "";
            Mapa = mapa ?? "";
            ElegidaEn = Time.realtimeSinceStartup;
        }

        public static void Olvidar()
        {
            Modo = "";
            Mapa = "";
        }
    }
}
