using System.Collections.Generic;
using UnityEngine;

namespace SP.Zombis
{
    // Guion original de los capitulos 6 y 7 de "Sal Negra" y del epilogo (Docs/PLAN_FASE_ZOMBIS.md 6).
    public static class HistoriaDelFinal
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static readonly Toma[] IntroDeLaCuenca =
        {
            new Toma("n6_i1", 6.5f, V(-24f, 17f, -8f), V(-10f, 12f, 6f), V(0f, 2f, 50f), V(0f, 3f, 80f), "",
                "El salar. La tormenta llegó un día antes, y el viento ya levanta la sal."),
            new Toma("n6_i2", 6.5f, V(3f, 2f, 17f), V(1.5f, 1.9f, 19f), V(-1f, 1.3f, 11f), V(-1f, 1.3f, 13f), "Inés",
                "Nico lo grabó antes de dormirse: el agua dulce deshace la costra. Y agua es lo que sobra en la represa."),
            new Toma("n6_i3", 6.5f, V(-6f, 2.4f, 16f), V(-9f, 3.4f, 18f), V(-20f, 5f, 24f), V(-20f, 6.5f, 24f), "Vera · radio",
                "...me oyen... entrecortados... las antenas... una con otra... hasta mi luz..."),
            new Toma("n6_i4", 6f, V(-3f, 1.9f, 15f), V(-2f, 1.8f, 17f), V(1f, 1.3f, 11f), V(1f, 1.3f, 13f), "Malena",
                "Cadena de antenas: cada plato mira al siguiente. El último, a la represa."),
            new Toma("n6_i5", 7f, V(10f, 7f, 68f), V(6f, 6f, 76f), V(0f, 3f, 104f), V(0f, 2f, 112f), "Elías",
                "Esa es la estación de bombeo. El sereno nunca salió de ahí. Lo llamábamos el Mojón."),
        };

        public static readonly Toma[] FinalDeLaCuenca =
        {
            new Toma("n6_f1", 6.5f, V(-3.5f, 2.4f, 123.3f), V(-2f, 2.2f, 123.6f), V(0f, 1.3f, 127f), V(0f, 1.3f, 127f), "Vera · radio",
                "Ahora sí. Si abren las compuertas, la represa inunda el salar entero. La veta queda abajo del agua."),
            new Toma("n6_f2", 6.5f, V(3.5f, 2.2f, 123.3f), V(2.5f, 2.1f, 123.8f), V(0f, 1.3f, 127f), V(-1f, 1.3f, 127f), "Lanz · radio",
                "Habla Lanz. Tengo las muestras y un comprador. Quédense quietos y los saco del valle en avioneta."),
            new Toma("n6_f3", 6.5f, V(0f, 2.3f, 123.2f), V(0.5f, 2.1f, 123.6f), V(1.5f, 1.4f, 127f), V(-1f, 1.4f, 127f), "Tano",
                "Toda la vida me fui antes de que se pusiera feo. Esta vez no. El camión va a la represa."),
            new Toma("n6_f4", 6.5f, V(14f, 9f, 112f), V(22f, 16f, 100f), V(-4f, 3f, 135f), V(-16f, 10f, 200f), "",
                "A lo lejos, la luz verde de Vera. Continuará: COMPUERTAS."),
        };

        public static readonly Toma[] IntroDeCompuertas =
        {
            new Toma("n7_i1", 7f, V(-9f, 6f, 6f), V(-4f, 9f, 22f), V(0f, 6f, 60f), V(0f, 8f, 88f), "",
                "Represa de Ombú. Cuatro compuertas cerradas sobre un año entero de lluvia."),
            new Toma("n7_i2", 7f, V(3.5f, 2.3f, 44f), V(2f, 2.1f, 47f), V(0f, 1.5f, 52f), V(0f, 1.5f, 52f), "Vera",
                "Tanta radio y recién nos vemos. Los volantes de maniobra los sacaron ellos. Sin eso no muevo nada."),
            new Toma("n7_i3", 6.5f, V(12f, 3.6f, 70f), V(16f, 3f, 64f), V(22f, 1.6f, 76f), V(30f, 1.6f, 70f), "Lanz · radio",
                "Última oferta. Esa sal vale más que el pueblo. Me llevo las muestras por el camino de la mina."),
            new Toma("n7_i4", 6.5f, V(-4f, 2.2f, 47f), V(-2.5f, 2.1f, 48f), V(1f, 1.4f, 52f), V(-1f, 1.4f, 52f), "Elías",
                "El camino de la mina va por abajo del salar. Yo callé una vez. Vera, grabá todo: quién, cuándo y cuánto."),
            new Toma("n7_i5", 7f, V(-14f, 8f, 52f), V(-6f, 10f, 56f), V(0f, 4f, 84f), V(6f, 4f, 84f), "Vera",
                "Bomba de presión, traba manual y mando. Están lejos una de otra: van a tener que relevarse."),
        };

        public static readonly Toma[] FinalDeCompuertas =
        {
            new Toma("n7_f1", 6.5f, V(9f, 5f, 44f), V(7f, 6f, 40f), V(0f, 5f, 88f), V(0f, 3f, 70f), "",
                "Las cuatro compuertas ceden a la vez. El agua baja por el valle."),
            new Toma("n7_f2", 7f, V(7f, 3.6f, 24f), V(6f, 3.2f, 15f), V(0f, 1.8f, 31f), V(0f, 1.6f, 18f), "Tano",
                "¡Agárrense! Este camión aguantó quince años de ripio; aguanta un poco de agua."),
            new Toma("n7_f3", 6.5f, V(8f, 3.4f, 2f), V(7f, 3.2f, 0f), V(0f, 1.8f, 20f), V(0f, 1.8f, 14f), "Lanz · radio",
                "¿Qué hicieron? El camino de la mina se está llenando. ¡Las muestras! Vuelvan por mí..."),
            new Toma("n7_f4", 6.5f, V(-24f, 24f, 46f), V(-30f, 34f, 30f), V(0f, 3f, 74f), V(0f, 0f, 30f), "",
                "La radio de Lanz se apagó bajo el salar. La veta quedó debajo de ocho metros de agua."),
        };

        static readonly Toma[] epilogoEntero =
        {
            new Toma("ep_1", 7f, V(-10f, 19.5f, 80f), V(-6f, 18.6f, 82f), V(0f, 17.6f, 89f), V(2f, 17.6f, 89f), "Vera",
                "Transmitiendo para quien escuche. Tengo planos, partes firmados y una confesión. Nadie pidió ayuda: la pedimos ahora."),
            new Toma("ep_2", 7f, V(4f, 18.6f, 83f), V(2f, 18.4f, 83.5f), V(-1f, 17.5f, 89f), V(0f, 17.5f, 89f), "Inés",
                "Los cuatro. Encontraron a Nico en el refugio alto de la galería. Lavado con agua dulce, volvió a ver."),
            new Toma("ep_3", 7f, V(8f, 20f, 82f), V(10f, 20f, 80f), V(0f, 17f, 89f), V(-6f, 17f, 89f), "Malena",
                "Declaramos los cuatro. Esta vez los planos sí se leyeron, y el nombre de Meridiana salió en todos lados."),
            new Toma("ep_4", 7.5f, V(-20f, 26f, 60f), V(-30f, 40f, 30f), V(0f, 8f, 80f), V(0f, 0f, 20f), "",
                "Donde había sal hay una laguna. En Ombú volvieron a encender las luces. FIN."),
        };

        // Segun cuantos llegaron, cambian lo que se cuenta y quien lo cuenta.
        public static Toma[] Epilogo(int vivos, IReadOnlyList<bool> vivo)
        {
            var t = (Toma[])epilogoEntero.Clone();
            if (vivos >= 4) return t;
            var faltan = new List<string>();
            var nombres = new[] { "Inés", "Tano", "Malena", "Elías" };
            string quedo = "";
            for (int i = 0; i < 4; i++)
                if (!vivo[i]) faltan.Add(nombres[i]);
                else if (quedo.Length == 0) quedo = nombres[i];
            string lista = string.Join(" y ", faltan);
            Toma Con(Toma b, string quien, string texto) => new Toma(b.Voz + "_b", b.Segundos, b.Desde, b.Hasta, b.MiraA, b.MiraB, quien, texto);
            t[1] = Con(t[1], quedo, vivos >= 2
                ? $"No llegamos todos. {lista} se {(faltan.Count > 1 ? "quedaron" : "quedó")} en el valle. A Nico lo encontraron; el agua dulce le devolvió la vista."
                : "Volví solo yo. Cuento por ellos. A Nico lo encontraron en el refugio alto: el agua dulce le devolvió la vista.");
            t[2] = Con(t[2], quedo, vivos >= 2
                ? "Declaramos por los que estamos y por los que no. Meridiana no vuelve a abrir."
                : $"{lista}. Que esos nombres queden en la grabación junto al de Meridiana.");
            return t;
        }
    }
}
