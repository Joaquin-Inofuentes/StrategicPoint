using System;

namespace SP.Moba
{
    // Todo texto que el HUD cambia durante la partida, ya armado: mostrarlo no pide memoria (presupuesto: 0 B por cuadro).
    // Las tablas se llenan una sola vez, al armar la primera partida (no en combate).
    public static class RotulosMoba
    {
        static string[] Tabla(int cuantas, Func<int, string> f)
        {
            var t = new string[cuantas];
            for (int i = 0; i < cuantas; i++) t[i] = f(i);
            return t;
        }

        public static string De(string[] tabla, int i) => tabla[i < 0 ? 0 : i >= tabla.Length ? tabla.Length - 1 : i];

        public static readonly string[] Numeros = Tabla(30001, i => i.ToString());
        public static readonly string[] Oro = Tabla(30001, i => i + " oro");
        public static readonly string[] Reloj = Tabla(3600, i => (i / 60).ToString("00") + ":" + (i % 60).ToString("00"));
        public static readonly string[] Torres = Tabla(8, i => "torres " + i);
        public static readonly string[] Nivel = Tabla(DatosMoba.NivelMaximo + 1, i => "NV " + i);
        public static readonly string[] Ultimos = Tabla(1000, i => "·  " + i + " ult.");
        public static readonly string[] Casillas = Tabla(DatosMoba.Casillas + 1, i => "·  " + i + "/" + DatosMoba.Casillas);
        public static readonly string[] Rangos = Tabla(5, i => new string('|', i));
        public static readonly string[] DesdeNivel = Tabla(DatosMoba.NivelMaximo + 1, i => "nivel " + i);
        public static readonly string[] Recarga = Tabla(121, i => "<size=20><color=#FFD452>" + i + " s</color></size>");
        public static readonly string[] Cayo = Tabla(121, i => "cayo · " + i + " s");
        public static readonly string[] Espera = Tabla(16, i => "espera " + i + " s");
        public static readonly string[] Vida = Tabla(101, i => "vida " + i + "%");
        public static readonly string[] Tren = Tabla(121, i => "Tren en " + i + " s");
        public static readonly string[] ConvoyEn = Tabla(201, i => "Convoy en " + i + " s");
        public static readonly string[][] Convoy =
        {
            Tabla(101, i => "CONVOY AURORA " + i + "%"), Tabla(101, i => "CONVOY EN EL CRUCE " + i + "%"), Tabla(101, i => "CONVOY CENIZA " + i + "%")
        };
        public static readonly string[] Muerte = Tabla(151, i => "CAISTE\nVolves en " + i + " s  ·  podés comprar mientras esperás");
        public static readonly string[] Volviendo = Tabla(61, i => "Volviendo a la base... " + i / 10 + "." + i % 10);
        // [F1|F2][heroe][nivel]
        public static readonly string[] Companero = Tabla(2 * 8 * 16, i =>
            "[F" + (i / 128 + 1) + "] " + DatosMoba.Heroes[i / 16 % 8 % DatosMoba.Heroes.Length].Nombre.ToUpperInvariant() + " " + i % 16);
        // [vos][heroe][nivel][aturdido]
        public static readonly string[] Barra = Tabla(2 * 8 * 16 * 2, i =>
            (i / 256 == 1 ? "VOS · " : "") + DatosMoba.Heroes[i / 32 % 8 % DatosMoba.Heroes.Length].Nombre + " " + i / 2 % 16 + (i % 2 == 1 ? "  ATURDIDO" : ""));

        public static string DeCompanero(int ranura, int heroe, int nivel) => De(Companero, ranura * 128 + heroe * 16 + nivel);
        public static string DeBarra(bool vos, int heroe, int nivel, bool aturdido) => De(Barra, (vos ? 256 : 0) + heroe * 32 + nivel * 2 + (aturdido ? 1 : 0));
    }
}
