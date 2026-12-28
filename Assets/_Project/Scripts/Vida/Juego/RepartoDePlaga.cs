using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.Vida.Plaga
{
    // Que familias de La Plaga salen en cada capitulo de Sal Negra y en cada arena de olas: cada lugar tiene las suyas.
    public static class RepartoDePlaga
    {
        static readonly string[][] capitulos =
        {
            new[] { "fisico", "veneno" },                  // 1 turno de noche: el pueblo, lo mas legible
            new[] { "fisico", "agarre", "acido" },         // 2 cordon
            new[] { "emboscada", "sentidos", "sabotaje" }, // 3 archivo
            new[] { "explosivo", "humo", "fisico" },       // 4 via muerta
            new[] { "humo", "explosivo", "emboscada" },    // 5 galeria 9
            new[] { "veneno", "sentidos", "voltio" },      // 6 la cuenca
            new[] { "voltio", "acido", "invocacion" },     // 7 compuertas
        };
        static readonly string[] estacion = { "fuego", "explosivo", "acido", "fisico" };
        static readonly string[] playa = { "sabotaje", "agarre", "humo", "emboscada" };
        static readonly string[] represa = { "voltio", "veneno", "invocacion", "sentidos" };

        public static string[] DeCapitulo(int capitulo) => capitulos[UnityEngine.Mathf.Clamp(capitulo, 1, capitulos.Length) - 1];
        public static string[] DeArena(string id) => id == "Playa" ? playa : id == "Represa" ? represa : estacion;
    }
}
