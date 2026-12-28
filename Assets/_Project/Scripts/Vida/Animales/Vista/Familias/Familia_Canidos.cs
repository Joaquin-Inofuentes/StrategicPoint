using UnityEngine;

namespace SP.Vida.Fauna
{
    // Canidos salvajes: piezas propias para la silueta y un gesto real por especie.
    [FamiliaVida("canidos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaCanidos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, rabo = f.P(5) * H, ry = w * 0.55f;
            switch (f.Id)
            {
                case "canidos-01":   // silla oscura y carrillos
                    c.Elip(tronco, 2, new Vector3(w * 0.34f, ry * 0.4f, l * 0.42f), new Vector3(0f, ry * 0.72f, l * 0.08f));
                    Carrillos(c, cabeza, d, 0.75f, 1);
                    break;
                case "canidos-02":   // punta blanca de la cola y babero
                    c.Elip(c.Hueso("cola4"), 1, new Vector3(H * 0.075f, H * 0.075f, rabo * 0.14f), new Vector3(0f, 0f, -rabo * 0.24f));
                    c.Elip(pecho, 1, new Vector3(w * 0.36f, ry * 0.75f, l * 0.16f), new Vector3(0f, -ry * 0.3f, l * 0.16f));
                    Carrillos(c, cabeza, d, 0.6f, 1);
                    break;
                case "canidos-03":   // interior claro de las orejas y punta negra de la cola
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f, t = d * 1.75f;
                        var o = c.Hueso(i == 0 ? "orejaI" : "orejaD");
                        c.Lamina(o, 1, d * 0.04f, new Vector3(-t * 0.16f, t * 0.05f, d * 0.06f), new Vector3(t * 0.16f, t * 0.05f, d * 0.06f), new Vector3(s * t * 0.1f, t * 0.62f, 0f));
                    }
                    c.Elip(c.Hueso("cola4"), 2, new Vector3(H * 0.07f, H * 0.07f, rabo * 0.1f), new Vector3(0f, 0f, -rabo * 0.23f));
                    break;
                case "canidos-04":   // manto de manchas y cola de bandera
                    for (int i = 0; i < 8; i++)
                        c.Elip(tronco, i % 3 == 0 ? 1 : 2, new Vector3(w * 0.14f, w * 0.2f, w * 0.22f),
                            new Vector3((i % 2 == 0 ? 1 : -1) * w * 0.38f, ry * (0.5f - 0.3f * (i % 3)), l * (0.42f - i * 0.12f)));
                    c.Elip(c.Hueso("cola4"), 1, new Vector3(H * 0.07f, H * 0.07f, rabo * 0.3f), new Vector3(0f, 0f, -rabo * 0.2f));
                    c.Elip(cabeza, 2, new Vector3(d * 0.3f, d * 0.24f, d * 0.3f), new Vector3(0f, -d * 0.14f, d * 0.6f));
                    break;
                case "canidos-05":   // crin negra sobre la cruz y babero blanco
                    c.Lamina(pecho, 2, w * 0.16f, new Vector3(0f, ry * 0.6f, -l * 0.35f), new Vector3(0f, ry + H * 0.09f, l * 0.05f), new Vector3(0f, ry + H * 0.07f, l * 0.2f), new Vector3(0f, ry * 0.6f, l * 0.25f));
                    c.Elip(c.Hueso("cola4"), 1, new Vector3(H * 0.045f, H * 0.045f, rabo * 0.2f), new Vector3(0f, 0f, -rabo * 0.2f));
                    break;
                case "canidos-06":   // antifaz y patillas anchas
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 2, new Vector3(d * 0.22f, d * 0.2f, d * 0.14f), new Vector3(s * d * 0.3f, d * 0.04f, d * 0.5f));
                    Carrillos(c, cabeza, d, 1.15f, 0);
                    break;
                case "canidos-07":   // cola de abrigo y collar mullido
                    for (int i = 2; i <= 4; i++)
                        c.Elip(c.Hueso("cola" + i), i == 4 ? 1 : 0, new Vector3(H * 0.16f, H * 0.15f, rabo * 0.17f), new Vector3(0f, 0f, -rabo * 0.13f));
                    Carrillos(c, cabeza, d, 0.7f, 0);
                    break;
                case "canidos-08":   // cabeza clara y cuartos oscuros
                    c.Elip(c.Hueso("cadera"), 1, new Vector3(w * 0.5f, ry * 0.85f, l * 0.22f), new Vector3(0f, -ry * 0.1f, -l * 0.02f));
                    c.Elip(cabeza, 0, new Vector3(d * 0.62f, d * 0.46f, d * 0.5f), new Vector3(0f, 0f, d * 0.1f));
                    break;
            }
        }

        // Mechones puntiagudos a los lados de la cara.
        static void Carrillos(CuerpoAnimal c, Transform cabeza, float d, float largo, int color)
        {
            for (int s = -1; s <= 1; s += 2)
                c.Lamina(cabeza, color, d * 0.12f, new Vector3(s * d * 0.3f, d * 0.1f, d * 0.3f), new Vector3(s * d * (0.35f + 0.55f * largo), -d * 0.3f, -d * 0.05f), new Vector3(s * d * 0.25f, -d * 0.4f, d * 0.3f));
        }

        // Campana suave entre a y b (fraccion del ciclo); 0 fuera.
        static float Campana(float u, float a, float b)
        {
            if (u <= a || u >= b) return 0f;
            float s = Mathf.Sin(Mathf.PI * (u - a) / (b - a)); return s * s;
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float u = Mathf.Repeat(t / 3.2f, 1f);
            switch (clip)
            {
                case "marcar_territorio":   // levanta la pata trasera y mira hacia atras
                {
                    float k = Campana(u, 0.02f, 0.98f); k = Mathf.Sqrt(k) * Mathf.Sqrt(Mathf.Sqrt(k));
                    p.AlzarPie(3, 0.5f * k, 0.55f * k, 0.1f * k); p.Alabeo += 8f * k; p.Dx += -0.08f * k; p.Giro += 9f * k;
                    p.CabezaGiro += 45f * k; p.CuelloGiro += 25f * k; p.Cuello += -16f * k; p.Cola += 48f * k; p.Orejas += -12f * k; break;
                }
                case "cazar_a_saltos":   // se agazapa, salta en arco y clava las manos y el hocico
                {
                    float a = Campana(u, 0f, 0.36f), s = Campana(u, 0.3f, 0.76f), z = Campana(u, 0.68f, 1f);
                    p.Dy += -0.2f * a + 0.5f * s - 0.1f * z; p.Dz += -0.1f * a + 0.3f * s + 0.1f * z;
                    p.Cabeceo += -22f * Campana(u, 0.3f, 0.58f) + 22f * Campana(u, 0.52f, 0.76f) + 9f * z;
                    p.Cuello += -15f * a + 45f * z; p.Cabeza += 22f * z; p.Orejas += -20f * a; p.Cola += 20f * a + 45f * s + 30f * z;
                    if (u > 0.3f && u < 0.76f) for (int i = 0; i < 4; i++) p.AlzarPie(i, 0f, (i < 2 ? 0.63f : 0.6f) * s, (i < 2 ? 0.4f : 0.12f) * s);
                    break;
                }
                case "radar_de_orejas":   // cada oreja gira por su cuenta y la cabeza se ladea
                {
                    float a = Marchas.Seno(t * 0.9375f), b = Marchas.Seno(t * 1.5625f);
                    p.Girar("orejaI", 14f * b, 40f * a, 16f * a); p.Girar("orejaD", -14f * a, 40f * b, -16f * b);
                    p.CabezaAlabeo += 30f * Marchas.Seno(t * 0.625f); p.CabezaGiro += 25f * Marchas.Seno(t * 0.3125f + 0.25f); p.Cuello += -20f;
                    p.Cabeceo += -10f; p.Dy += -0.08f; p.ColaGiro += 40f; break;
                }
                case "saludo_de_manada":   // cabeza gacha, cola en alto y brincos de manos
                {
                    float a = Marchas.Seno(t * 1.5625f);
                    p.Cuello += 30f; p.Cabeza += -26f + 17f * a; p.Boca += 16f + 14f * a; p.Cabeceo += 8f + 4f * a; p.Dy += -0.08f + 0.03f * a;
                    p.Cola += 65f; p.ColaGiro += 32f * Marchas.Seno(t * 1.25f); p.Orejas += 28f;
                    p.AlzarPie(0, 0f, Mathf.Max(0f, a) * 0.16f, 0.1f * Mathf.Max(0f, a)); p.AlzarPie(1, 0f, Mathf.Max(0f, -a) * 0.16f, 0.1f * Mathf.Max(0f, -a)); break;
                }
                case "otear_sobre_el_pastizal":   // cuello estirado, barre el horizonte con una mano en el aire
                {
                    float k = Campana(u, 0.05f, 0.95f);
                    p.Cuello += -30f; p.Cabeza += 10f; p.CabezaGiro += 45f * Marchas.Seno(t * 0.3125f); p.CuelloGiro += 25f * Marchas.Seno(t * 0.3125f);
                    p.AlzarPie(0, 0f, 0.3f * k, 0.18f * k); p.Orejas += -10f + 22f * Marchas.Seno(t * 1.25f); p.Cola += 14f * Marchas.Seno(t * 0.625f); break;
                }
                case "hurgar_hojarasca":   // trufa en el suelo, menea la grupa y raspa con una mano
                {
                    float a = Marchas.Seno(t * 0.9375f), r = 0.5f + 0.5f * Marchas.Seno(t * 1.25f);
                    p.Cuello += 34f; p.Cabeza += 14f + 12f * Marchas.Seno(t * 1.5625f); p.CabezaGiro += 26f * Marchas.Seno(t * 0.625f);
                    p.Cabeceo += 8f; p.Giro += 15f * a; p.Alabeo += 9f * Marchas.Seno(t * 0.9375f + 0.25f); p.Dx += 0.1f * a; p.ColaGiro += -35f * a; p.Boca += 14f * r;
                    p.AlzarPie(1, 0f, 0.22f * r * r, 0.08f * r * r); break;
                }
                case "girar_para_acomodarse":   // pisa en circulo antes de echarse sobre la nieve
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.625f + 0.25f);
                    p.Dy += -0.14f - 0.04f * Marchas.Seno(t * 1.25f); p.Dx += 0.14f * a; p.Dz += 0.1f * b; p.Giro += 20f * a; p.Lomo += 8f * b;
                    p.Cuello += 26f; p.CuelloGiro += 40f * b; p.CabezaGiro += 25f * a; p.ColaGiro += 55f * b; p.Cola += 20f;
                    for (int i = 0; i < 4; i++)
                    {
                        float y = Mathf.Max(0f, Marchas.Seno(t * 0.9375f - (i == 0 ? 0f : i == 3 ? 0.25f : i == 1 ? 0.5f : 0.75f)));
                        p.AlzarPie(i, 0f, 0.28f * y * y, 0f);
                    }
                    break;
                }
                case "marcar_parado_de_manos":   // vertical sobre las manos, grupa en alto
                {
                    float k = Campana(u, 0f, 1f); k = Mathf.Sqrt(k);
                    float a = Marchas.Seno(t * 1.25f);
                    p.Cabeceo += 40f * k; p.Dy += 0.22f * k; p.Dz += 0.1f * k; p.Cuello += -38f * k; p.Cabeza += -20f * k; p.Cola += 45f * k; p.ColaGiro += 25f * a * k;
                    p.AlzarPie(2, 0f, (1.0f + 0.12f * a) * k, -0.25f * k); p.AlzarPie(3, 0f, (1.0f - 0.12f * a) * k, -0.25f * k); break;
                }
            }
        }
    }
}
