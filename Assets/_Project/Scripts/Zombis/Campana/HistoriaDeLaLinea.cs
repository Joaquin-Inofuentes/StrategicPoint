using UnityEngine;

namespace SP.Zombis
{
    // Guion original de los capitulos 4 y 5 de "Sal Negra" (Docs/PLAN_FASE_ZOMBIS.md 6).
    public static class HistoriaDeLaLinea
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static readonly Toma[] IntroDeLaVia =
        {
            new Toma("n4_i1", 7f, V(-14f, 13f, -2f), V(-9f, 9f, 8f), V(0f, 1f, 40f), V(0f, 2f, 62f), "",
                "Playa de cargas de Meridiana. De aquí salía la sal en tren, de noche."),
            new Toma("n4_i2", 6.5f, V(3f, 2.2f, 14f), V(2f, 2f, 18f), V(-1f, 1.2f, 10f), V(-1f, 1.3f, 16f), "Tano",
                "La locomotora está entera. Le falta la batería, que pesa como un muerto. La llevamos entre dos."),
            new Toma("n4_i3", 6f, V(-4f, 1.8f, 20f), V(-3f, 1.9f, 23f), V(8f, 1.4f, 36f), V(2f, 1.2f, 30f), "Inés",
                "¡Ahí hay uno acorazado! No lo encaren: la costra no le cubre la espalda."),
            new Toma("n4_i4", 7f, V(-10f, 5f, 34f), V(-12f, 4f, 40f), V(-19f, 1.5f, 47f), V(-19f, 1.3f, 48f), "Elías",
                "Los cambios se mueven desde la cabina, pero el tablero miente. Alguien tiene que mirar cada poste."),
            new Toma("n4_i5", 6f, V(9f, 6f, 46f), V(8f, 5f, 52f), V(0f, 2f, 62f), V(0f, 2.5f, 66f), "Vera · radio",
                "Cuando enciendan ese motor los va a oír todo el valle. No suban hasta que tome temperatura."),
        };

        public static readonly Toma[] FinalDeLaVia =
        {
            new Toma("n4_f1", 7.5f, V(2.3f, 2.4f, 89f), V(1.6f, 2.2f, 89.6f), V(-0.6f, 1.3f, 93f), V(-0.6f, 1.3f, 93f), "Elías",
                "El perforista era Ramón Paz. Lo encerré en la enfermería y firmé que fue insolación."),
            new Toma("n4_f2", 7f, V(-2.3f, 2.3f, 89f), V(-1.8f, 2.2f, 89.6f), V(0.6f, 1.3f, 93f), V(0.6f, 1.3f, 93f), "Inés",
                "Mi hermano bajó tres semanas después. Si hablabas, Nico no bajaba."),
            new Toma("n4_f3", 6.5f, V(12f, 4f, 80f), V(13f, 4.5f, 82f), V(0f, 2f, 92f), V(0f, 2f, 96f), "Elías",
                "Ya lo sé. Por eso voy adelante en la Galería 9. Ese es mi turno."),
            new Toma("n4_f4", 7f, V(16f, 8f, 86f), V(22f, 14f, 80f), V(0f, 2f, 100f), V(0f, 1f, 125f), "",
                "El ramal termina en la boca de la mina. Quedan dos días. Continuará: GALERÍA 9."),
        };

        public static readonly Toma[] IntroDeLaGaleria =
        {
            new Toma("n5_i1", 7f, V(-4f, 3.4f, 9.5f), V(-2f, 3f, 14f), V(2f, 1.6f, 28f), V(0f, 1.4f, 40f), "",
                "Galería 9. Sin ventilación el aire dura una hora. Sin luz, se oye todo."),
            new Toma("n5_i2", 6.5f, V(3.5f, 2.3f, 13f), V(2.5f, 2.2f, 15f), V(-1f, 1.2f, 10f), V(-1f, 1.3f, 12f), "Malena",
                "Las compuertas del aire siguen un orden. El capataz lo dejaba anotado en su tablero."),
            new Toma("n5_i3", 7f, V(-3f, 1.9f, 36f), V(-2.4f, 1.8f, 38f), V(1.5f, 1.5f, 44f), V(1.5f, 1.5f, 44f), "Elías",
                "Faroleros. Mientras no les pegue la luz, no se mueven. Linternas abajo."),
            new Toma("n5_i4", 6.5f, V(1.6f, 2f, 17f), V(1f, 1.9f, 18f), V(-1f, 1.4f, 13f), V(-1f, 1.4f, 13f), "Inés",
                "Nico grababa sus turnos. Si sigue aquí abajo, las cintas me van a decir dónde."),
        };

        // Se leen al juntar cada una.
        public static readonly string[] Grabaciones =
        {
            "NICO: \"La sal de abajo es negra. Paz tose cristales.\"",
            "NICO: \"Se me nubla la vista. Oigo las gotas desde la otra punta.\"",
            "NICO: \"Donde cae agua dulce, la costra se deshace. Anótenlo.\"",
        };

        public static readonly Toma[] FinalDeLaGaleria =
        {
            new Toma("n5_f1", 7f, V(2.2f, 6.5f, 101f), V(1.4f, 6.3f, 101.8f), V(0f, 5.3f, 106f), V(0f, 5.4f, 106f), "Nico",
                "Inés... no te acerques. Ya casi no veo. Te reconozco por cómo respirás."),
            new Toma("n5_f2", 7.5f, V(-3.6f, 6.4f, 104f), V(-3f, 6.3f, 104.6f), V(0f, 5.3f, 106f), V(0.4f, 5.3f, 105.5f), "Nico",
                "El agua dulce disuelve la costra. Toda. La represa de Vera alcanza para inundar el salar."),
            new Toma("n5_f3", 6.5f, V(-2.6f, 6.6f, 101.4f), V(-2f, 6.4f, 101.8f), V(0.5f, 5.2f, 104.5f), V(0.5f, 5.2f, 105f), "Inés",
                "Voy a volver con esa agua. No te muevas de acá. ¿Me oís? Voy a volver."),
            new Toma("n5_f4", 7f, V(4.5f, 6.8f, 101f), V(3.5f, 6.6f, 101.4f), V(-1f, 5.2f, 105f), V(-2f, 5.4f, 106f), "Vera · radio",
                "Se levantó el viento. Tienen que cruzar la cuenca con la tormenta encima. Continuará: LA CUENCA."),
        };
    }
}
