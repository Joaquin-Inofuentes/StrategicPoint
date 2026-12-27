using UnityEngine;

namespace SP.Zombis
{
    // Una toma de cinematica: la camara va de 'Desde' a 'Hasta' mirando de 'MiraA' a 'MiraB' mientras se lee el subtitulo.
    public readonly struct Toma
    {
        public readonly Vector3 Desde, Hasta, MiraA, MiraB;
        public readonly float Segundos;
        public readonly string Quien, Texto, Voz;
        public Toma(string voz, float segundos, Vector3 desde, Vector3 hasta, Vector3 miraA, Vector3 miraB, string quien, string texto)
        { Voz = voz; Segundos = segundos; Desde = desde; Hasta = hasta; MiraA = miraA; MiraB = miraB; Quien = quien; Texto = texto; }
    }

    // Guion original del capitulo 1 de "Sal Negra" (Docs/PLAN_FASE_ZOMBIS.md 6). Las voces, si existen, van en Resources/Audio/Zombis/<id>.
    public static class HistoriaSalNegra
    {
        public const string Titulo = "SAL NEGRA";
        public const string Capitulo = "CAPITULO 1 · TURNO DE NOCHE";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static readonly Toma[] Intro =
        {
            new Toma("n1_i1", 6f, V(-6f, 20f, -6f), V(4f, 17f, 8f), V(0f, 2f, 30f), V(20f, 2f, 52f), "",
                "Valle de Ombú. Aquí todos viven de la Salinera Meridiana."),
            new Toma("n1_i2", 7f, V(12f, 7f, 40f), V(30f, 6f, 46f), V(38f, 2f, 60f), V(44f, 2f, 70f), "",
                "Hace tres noches la mina tocó una veta profunda. La llaman sal negra."),
            new Toma("n1_i3", 7f, V(3f, 1.7f, 22f), V(1f, 1.7f, 33f), V(-2f, 1.2f, 40f), V(0f, 1.2f, 46f), "",
                "Se cristaliza sobre los nervios. Quedan casi ciegos, se guían por el oído... y atacan."),
            new Toma("n1_i4", 6.5f, V(-3f, 2.6f, 1.5f), V(2.5f, 2.2f, 2.5f), V(1f, 1.2f, 6f), V(-1f, 1.2f, 6f), "Inés",
                "Mi hermano Nico hacía el turno de noche. No me voy del valle sin saber de él."),
            new Toma("n1_i5", 7.5f, V(2.6f, 2.4f, 6.5f), V(-2.4f, 2.4f, 6.5f), V(-1f, 1.3f, 2f), V(1f, 1.3f, 2f), "Vera · radio",
                "Habla Vera, desde la represa. La comisaría tiene persiana y radio. Sin luz no abre: faltan tres fusibles."),
            new Toma("n1_i6", 5f, V(0f, 2.3f, 3f), V(0f, 1.8f, 6.5f), V(0f, 1.6f, 14f), V(0f, 1.6f, 20f), "Tano",
                "Yo arreglo lo que sea. Después me voy en mi camión, ¿estamos?"),
        };

        public static readonly Toma[] Final =
        {
            new Toma("n1_f1", 6f, V(36f, 2.7f, 79.5f), V(38f, 2.5f, 80.5f), V(43f, 1.2f, 85f), V(43f, 1.2f, 85f), "Vera · radio",
                "¿Me reciben? Revisé los registros de la represa y de la central de emergencias."),
            new Toma("n1_f2", 6.5f, V(44f, 2.5f, 80f), V(42f, 2.3f, 81f), V(38f, 1.3f, 85f), V(39f, 1.3f, 85f), "Vera · radio",
                "Nadie pidió la evacuación. Ni la comisaría ni el municipio. Nadie va a venir."),
            new Toma("n1_f3", 6f, V(38f, 2.2f, 85f), V(40f, 2.2f, 84f), V(41f, 1.4f, 80f), V(40f, 1.4f, 80f), "Malena",
                "Yo avisé que esa veta seguía hasta debajo del pueblo. Tengo que recuperar mis planos."),
            new Toma("n1_f4", 5.5f, V(44f, 2.4f, 86f), V(43f, 2.2f, 85f), V(37f, 1.5f, 81f), V(37f, 1.5f, 81f), "Elías",
                "Antes de los planos hay que cruzar el control de la ruta. Conozco las garitas."),
            new Toma("n1_f5", 7f, V(40f, 9f, 70f), V(40f, 30f, 45f), V(40f, 3f, 85f), V(10f, 0f, 120f), "",
                "Viene una tormenta de viento. En cuatro días la sal llega a todos los pueblos. Continuará: CORDON."),
        };
    }
}
