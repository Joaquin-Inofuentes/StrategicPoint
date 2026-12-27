using UnityEngine;

namespace SP.Zombis
{
    // Guion original de los capitulos 2 y 3 de "Sal Negra" (Docs/PLAN_FASE_ZOMBIS.md 6).
    public static class HistoriaDeCampana
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static readonly Toma[] IntroDelCordon =
        {
            new Toma("n2_i1", 6.5f, V(-18f, 16f, -2f), V(-8f, 12f, 14f), V(0f, 1f, 45f), V(0f, 2f, 66f), "",
                "Ruta 14. El ejército cerró el valle la segunda noche. Después dejó de contestar."),
            new Toma("n2_i2", 6f, V(5f, 2.2f, 27f), V(3f, 2f, 31f), V(-1f, 1.2f, 20f), V(-1f, 1.2f, 26f), "Elías",
                "El portón se abre con dos llaves, una en cada garita. Las llaves quedaban en el armero."),
            new Toma("n2_i3", 6f, V(-6f, 1.6f, 28f), V(-4f, 1.7f, 31f), V(6f, 2.4f, 42f), V(1f, 1.4f, 38f), "Tano",
                "¿Y eso qué fue? Saltó el camión entero. Eso no estaba en el pueblo."),
            new Toma("n2_i4", 6.5f, V(2.5f, 2f, 24f), V(1.5f, 2f, 27f), V(-1f, 1.3f, 17f), V(0f, 1.3f, 21f), "Elías",
                "La clave del armero está en los partes de la guardia. Yo los escribí mil veces."),
            new Toma("n2_i5", 6f, V(-2f, 3.5f, 48f), V(2f, 5f, 54f), V(0f, 2f, 68f), V(0f, 3f, 68f), "Vera · radio",
                "Del otro lado hay un galpón de Vialidad. Lleguen ahí y busco una salida hacia la oficina de Malena."),
        };

        public static readonly Toma[] FinalDelCordon =
        {
            new Toma("n2_f1", 6f, V(-5f, 2.8f, 94.7f), V(-3f, 2.4f, 95.2f), V(0f, 1.2f, 98f), V(0f, 1.2f, 98f), "Inés",
                "Elías... esos partes. Hay una firma tuya de hace tres semanas. Antes de la veta."),
            new Toma("n2_f2", 7f, V(4f, 2f, 94.7f), V(3f, 1.9f, 95.3f), V(1f, 1.4f, 98f), V(0f, 1.4f, 98f), "Elías",
                "Hubo un primer caso. Un perforista. Me ordenaron callarlo y lo callé."),
            new Toma("n2_f3", 6.5f, V(0f, 2.4f, 94.6f), V(0f, 2.2f, 95f), V(-2f, 1.3f, 99f), V(2f, 1.3f, 99f), "Malena",
                "Lo discutimos vivos. Mis planos están en el archivo de Meridiana, y la planta baja se está inundando."),
            new Toma("n2_f4", 5.5f, V(10f, 8f, 90f), V(14f, 16f, 76f), V(0f, 1f, 98f), V(0f, 0f, 120f), "",
                "Quedan tres días para la tormenta. Continuará: EL ARCHIVO."),
        };

        public static readonly Toma[] IntroDelArchivo =
        {
            new Toma("n3_i1", 6.5f, V(-14f, 9f, -4f), V(-6f, 7f, 2f), V(0f, 2f, 20f), V(0f, 2f, 30f), "",
                "Archivo de Salinera Meridiana. Aquí guardan lo que firman."),
            new Toma("n3_i2", 6f, V(3f, 2.1f, 14f), V(2f, 2f, 17f), V(-1f, 1.2f, 9f), V(-1f, 1.3f, 14f), "Malena",
                "La bóveda está en el subsuelo, bajo agua. Con la corriente conectada, el que pise mal no vuelve."),
            new Toma("n3_i3", 6f, V(-4f, 1.8f, 15f), V(-3f, 1.7f, 18f), V(3f, 1.2f, 32f), V(1f, 1.2f, 27f), "Tano",
                "Válvulas, bomba y afuera. Uno lee el plano y otro gira. Yo giro."),
            new Toma("n3_i4", 6.5f, V(3.5f, 2.8f, 11f), V(2f, 2.6f, 13f), V(0f, 1.3f, 19f), V(0f, 1.6f, 22f), "Vera · radio",
                "Cuando abran la bóveda va a sonar la sirena. La salida segura es por el techo."),
        };

        public static readonly Toma[] FinalDelArchivo =
        {
            new Toma("n3_f1", 6.5f, V(-4.5f, 6.7f, 76.6f), V(-2.5f, 6.4f, 76.8f), V(0f, 5.2f, 79.5f), V(0f, 5.2f, 79.5f), "Malena",
                "Están los planos. La veta pasa bajo el pueblo, la ruta y llega al salar."),
            new Toma("n3_f2", 6.5f, V(3.5f, 6.3f, 76.6f), V(2.5f, 6.2f, 76.8f), V(0f, 5.4f, 79f), V(-1f, 5.4f, 79f), "Inés",
                "En el margen hay una lista de turnos. Nico bajó a la Galería 9 la noche del derrame."),
            new Toma("n3_f3", 6f, V(0f, 6.6f, 76.5f), V(0f, 6.4f, 76.8f), V(-2f, 5.3f, 80f), V(2f, 5.3f, 80f), "Elías",
                "La Galería se entra desde la playa de carga. Lanz sacaba la sal en tren."),
            new Toma("n3_f4", 6f, V(12f, 9f, 70f), V(20f, 18f, 52f), V(0f, 4f, 82f), V(-10f, 0f, 130f), "",
                "A lo lejos, una locomotora encendida. Continuará: VÍA MUERTA."),
        };
    }
}
