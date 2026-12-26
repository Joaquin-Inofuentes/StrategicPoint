using UnityEngine;

namespace SP.Dominio
{
    // DOMINIO (7.H, P5.9): lo que se elige en el menu antes de entrar (duracion y meta; la dificultad es la del juego).
    public static class AjustesDePartida
    {
        public const string ClaveDeMeta = "sp_dominio_meta", ClaveDeMinutos = "sp_dominio_minutos";
        public static readonly int[] Metas = { ReglasDeDominio.MetaCorta, ReglasDeDominio.MetaNormal, 4000 };
        public static readonly int[] Duraciones = { 6, 12, 18 };   // minutos

        // Con 2500 una partida se resolvia antes de los 5 minutos: por defecto, la larga.
        public const int MetaPorDefecto = 4000;

        public static int Meta
        {
            get => Valida(Metas, PlayerPrefs.GetInt(ClaveDeMeta, MetaPorDefecto), MetaPorDefecto);
            set { PlayerPrefs.SetInt(ClaveDeMeta, value); PlayerPrefs.Save(); }
        }

        public static int Minutos
        {
            get => Valida(Duraciones, PlayerPrefs.GetInt(ClaveDeMinutos, 12), 12);
            set { PlayerPrefs.SetInt(ClaveDeMinutos, value); PlayerPrefs.Save(); }
        }

        public static float Segundos => Minutos * 60f;

        public static int Siguiente(int[] opciones, int actual) => opciones[(System.Array.IndexOf(opciones, actual) + 1) % opciones.Length];

        static int Valida(int[] opciones, int valor, int porDefecto) => System.Array.IndexOf(opciones, valor) >= 0 ? valor : porDefecto;
    }
}
