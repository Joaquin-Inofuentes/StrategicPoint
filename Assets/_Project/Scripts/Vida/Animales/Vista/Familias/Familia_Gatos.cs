using UnityEngine;

namespace SP.Vida.Fauna
{
    // Gatos y felinos chicos: bigotes, rayas y manchas, pinceles, patillas y un gesto felino distinto por especie.
    [FamiliaVida("gatos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaGatos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, cola = f.P(5) * H;
            float ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            float grosorH = d * f.Buscar("hocico").NSeguro(1, 0.28f);
            float zn = d * 0.55f + f.P(4) * H * f.Buscar("hocico").NSeguro(0, 0.3f);

            // bigotes (todos menos el esfinge)
            if (f.Id != "gatos-03")
                for (int s = -1; s <= 1; s += 2)
                    for (int k = -1; k <= 1; k += 2)
                        c.Tubo(cabeza, 1, new Vector3(s * grosorH * 0.6f, -d * 0.18f, zn - d * 0.05f),
                            new Vector3(s * d * 0.78f, -d * 0.18f + k * d * 0.1f, zn - d * 0.18f), d * 0.018f, 0f);

            // relleno de la base de la cola
            float rc = H * 0.06f * f.Buscar("rabo").NSeguro(1, 1f);
            c.Elip(c.Hueso("cadera"), 0, new Vector3(rc, rc, rc * 2f), new Vector3(0f, ry * 0.3f, -l * 0.23f));

            switch (f.Id)
            {
                case "gatos-01":   // rayas del atigrado y anillos de la cola
                    for (int i = 0; i < 4; i++)
                        c.Elip(tronco, 2, new Vector3(w * 0.465f, ry * 0.87f, l * 0.035f), new Vector3(0f, ry * 0.02f, l * (0.24f - i * 0.16f)));
                    for (int i = 2; i <= 4; i++)
                        c.Elip(c.Hueso("cola" + i), 2, new Vector3(H * 0.062f, H * 0.062f, cola * 0.035f), new Vector3(0f, 0f, -cola * 0.11f));
                    break;
                case "gatos-02":   // gola y faldon de pelo largo
                    c.Elip(c.Hueso("cuello1"), 0, new Vector3(d * 0.66f, d * 0.6f, d * 0.24f), new Vector3(0f, -d * 0.18f, f.P(3) * H * 0.3f));
                    c.Elip(c.Hueso("cuello1"), 1, new Vector3(d * 0.4f, d * 0.45f, d * 0.2f), new Vector3(0f, -d * 0.48f, f.P(3) * H * 0.45f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(tronco, 0, new Vector3(w * 0.22f, ry * 0.65f, l * 0.46f), new Vector3(s * w * 0.34f, -ry * 0.55f, 0f));
                    break;
                case "gatos-03":   // pliegues de piel
                    for (int i = 0; i < 3; i++)
                        c.Elip(c.Hueso("cuello1"), 1, new Vector3(d * 0.25f, d * 0.25f, d * 0.028f), new Vector3(0f, 0f, f.P(3) * H * (0.12f + i * 0.17f)));
                    break;
                case "gatos-04":   // pinceles largos que cuelgan hacia afuera
                    Pinceles(c, d, f.Buscar("orejas").N(1, 1f) * d, 0.75f);
                    break;
                case "gatos-05":   // manchas
                    for (int i = 0; i < 10; i++)
                        c.Elip(tronco, 2, new Vector3(w * 0.09f, w * 0.12f, w * 0.14f),
                            new Vector3((i % 2 == 0 ? 1 : -1) * w * 0.45f, ry * (0.4f - 0.3f * (i % 3)), l * (0.42f - (i / 2) * 0.21f)));
                    break;
                case "gatos-06":   // orejas diminutas y bajas a los costados, carrillos y anillos
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var o = c.Hueso(i == 0 ? "orejaI" : "orejaD", cabeza, new Vector3(s * d * 0.46f, d * 0.36f, d * 0.05f));
                        c.Elip(o, 0, new Vector3(d * 0.17f, d * 0.16f, d * 0.09f), new Vector3(s * d * 0.04f, d * 0.1f, 0f));
                        c.Lamina(cabeza, 1, d * 0.1f, new Vector3(s * d * 0.34f, -d * 0.02f, d * 0.12f), new Vector3(s * d * 0.85f, -d * 0.3f, -d * 0.1f),
                            new Vector3(s * d * 0.55f, -d * 0.46f, 0f), new Vector3(s * d * 0.3f, -d * 0.35f, d * 0.2f));
                        c.Tubo(cabeza, 2, new Vector3(s * d * 0.34f, d * 0.02f, d * 0.55f), new Vector3(s * d * 0.75f, -d * 0.18f, d * 0.22f), d * 0.04f, d * 0.02f);
                    }
                    for (int i = 2; i <= 4; i++)
                        c.Elip(c.Hueso("cola" + i), 2, new Vector3(H * 0.148f, H * 0.148f, cola * 0.03f), new Vector3(0f, 0f, -cola * 0.12f));
                    break;
                case "gatos-07":   // patillas en punta, pinceles cortos y motas
                    Pinceles(c, d, f.Buscar("orejas").N(1, 0.75f) * d, 0.5f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(cabeza, 1, d * 0.09f, new Vector3(s * d * 0.3f, d * 0.05f, d * 0.2f), new Vector3(s * d * 0.75f, -d * 0.35f, 0f),
                            new Vector3(s * d * 0.55f, -d * 0.95f, d * 0.05f), new Vector3(s * d * 0.25f, -d * 0.4f, d * 0.25f));
                        c.Tubo(cabeza, 2, new Vector3(s * d * 0.55f, -d * 0.6f, d * 0.08f), new Vector3(s * d * 0.6f, -d * 1.1f, d * 0.05f), d * 0.08f, 0f);
                    }
                    for (int i = 0; i < 8; i++)
                        c.Elip(tronco, 2, new Vector3(w * 0.06f, w * 0.07f, w * 0.08f),
                            new Vector3((i % 2 == 0 ? 1 : -1) * w * 0.45f, ry * (0.3f - 0.25f * (i % 3)), l * (0.34f - (i / 2) * 0.22f)));
                    break;
            }
        }

        static void Pinceles(CuerpoAnimal c, float d, float t, float largo)
        {
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                var o = c.Hueso(i == 0 ? "orejaI" : "orejaD");
                var punta = new Vector3(s * t * 0.12f, t * 0.76f, -t * 0.08f);
                var codo = punta + new Vector3(s * d * 0.2f, d * largo * 0.7f, -d * 0.1f);
                c.Tubo(o, 2, punta - new Vector3(0f, t * 0.18f, 0f), codo, d * 0.13f, d * 0.07f);
                c.Tubo(o, 2, codo, codo + new Vector3(s * d * largo * 0.55f, d * largo * 0.05f, -d * 0.15f), d * 0.07f, 0f);
            }
        }

        static float Suave(float a, float b, float x) { float k = Mathf.Clamp01((x - a) / (b - a)); return k * k * (3f - 2f * k); }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float ciclo = Mathf.Repeat(t, 3.2f);
            switch (clip)
            {
                case "lamer_pata_y_frotar_cara":   // mano derecha a la boca, lametazos y pasada por la cara
                {
                    float lame = Marchas.Seno(t * 1.25f), pasa = Marchas.Seno(t / 1.6f);
                    p.Cabeceo += -24f; p.Dy += -0.3f; p.Cuello += 22f + 6f * pasa; p.Cabeza += 26f + 16f * lame; p.CabezaAlabeo += 18f * pasa; p.CabezaGiro += 22f;
                    p.Boca += 14f + 12f * Marchas.Seno(t * 1.25f + 0.25f);
                    p.AlzarPie(1, -0.18f - 0.08f * pasa, 0.82f + 0.09f * lame, 0.12f);
                    p.Cola += -36f; p.ColaGiro += 40f + 8f * pasa; p.Orejas += 8f * lame; break;
                }
                case "amasar_cojin_ronroneando":   // amasa con las dos manos, despacio, y entrecierra
                {
                    float a = Marchas.Seno(t * 0.625f), r = Marchas.Seno(t * 1.875f);
                    p.Dy += -0.16f + 0.015f * r; p.Alabeo += 8f * a; p.Cabeceo += 6f;
                    p.AlzarPie(0, 0f, 0.34f * Mathf.Max(0f, a), 0.16f); p.AlzarPie(1, 0f, 0.34f * Mathf.Max(0f, -a), 0.16f);
                    p.Cuello += -14f; p.Cabeza += 10f * Marchas.Seno(t * 0.625f + 0.25f); p.CabezaAlabeo += -16f * a;
                    p.Cola += 14f; p.ColaOnda += 18f; p.ColaFase = t * 0.625f; p.Orejas += 18f + 3f * r; break;
                }
                case "erizar_lomo_de_costado":   // lomo en arco, patas tiesas, pasitos de costado y bufido
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 1.6f), paso = Marchas.Seno(t * 1.25f);
                    p.Lomo += 18f + 22f * k; p.Dy += 0.04f * k; p.Giro += 24f + 8f * paso; p.Dx += 0.1f * Marchas.Seno(t / 3.2f);
                    p.Cuello += 24f + 14f * k; p.CabezaGiro += -38f; p.Cabeza += -12f * k; p.Boca += 8f + 28f * k;
                    p.Cola += 62f + 14f * k; p.ColaOnda += 8f; p.ColaFase = t * 1.25f; p.Orejas += 25f + 22f * k;
                    p.AlzarPie(0, 0f, 0.1f * Mathf.Max(0f, paso), 0f); p.AlzarPie(3, 0f, 0.1f * Mathf.Max(0f, -paso), 0f); break;
                }
                case "manotear_aves_en_salto":   // se agacha, salta vertical y manotea en el aire
                {
                    float agacha = Suave(0f, 0.6f, ciclo) * (1f - Suave(0.65f, 1.15f, ciclo));
                    float salto = Suave(0.7f, 1.45f, ciclo) * (1f - Suave(2.0f, 2.85f, ciclo));
                    float mano = Marchas.Seno(t * 1.25f);
                    p.Dy += -0.22f * agacha + 0.62f * salto; p.Cabeceo += 8f * agacha - 46f * salto;
                    p.Cuello += 16f * agacha - 8f * salto; p.Cabeza += -26f * agacha + 8f * salto; p.Boca += 30f * salto;
                    p.Cola += 25f * agacha - 45f * salto; p.Orejas += 30f * agacha - 12f * salto;
                    p.AlzarPie(0, -0.1f * salto, salto * (0.95f + 0.18f * mano), 0.25f * salto);
                    p.AlzarPie(1, 0.1f * salto, salto * (0.95f - 0.18f * mano), 0.25f * salto);
                    p.AlzarPie(2, 0f, 0.5f * salto, 0f); p.AlzarPie(3, 0f, 0.5f * salto, 0f); break;
                }
                case "orejear_entre_pastos":   // quieto y alto, triangula el sonido con cabeza y orejas, una mano en el aire
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 1.25f);
                    p.Cuello += -16f + 12f * b; p.CabezaGiro += 34f * a; p.CabezaAlabeo += 26f * Marchas.Seno(t * 0.625f + 0.25f); p.Cabeza += 16f + 8f * b;
                    p.Girar("orejaI", 0f, 34f * b, 0f); p.Girar("orejaD", 0f, 34f * Marchas.Seno(t * 1.25f + 0.3f), 0f);
                    float alza = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f);
                    p.AlzarPie(0, 0f, 0.3f * alza, 0.18f * alza);
                    p.Cola += 6f * a; p.ColaGiro += 16f * Marchas.Seno(t * 0.9375f); break;
                }
                case "espiar_por_encima_de_roca":   // aplastado; asoma la cabeza, mira a los lados y se hunde
                {
                    float asoma = Suave(0.4f, 1.1f, ciclo) * (1f - Suave(2.5f, 3.05f, ciclo));
                    p.Dy += -0.36f + 0.34f * asoma; p.Cuello += 34f - 64f * asoma; p.Cabeza += -22f + 34f * asoma;
                    p.CabezaGiro += 36f * Marchas.Seno((ciclo - 0.8f) * 0.625f) * asoma;
                    p.Orejas += 30f - 40f * asoma; p.Cola += -6f; p.ColaGiro += 45f - 20f * asoma; break;
                }
                case "menear_grupa_al_acecho":   // pecho al piso, grupa arriba meneando antes de saltar
                {
                    float a = Marchas.Seno(t * 1.875f), k = Marchas.Seno(t / 3.2f);
                    p.Cabeceo += 15f; p.Dy += -0.2f; p.Giro += 10f * a; p.Alabeo += 5f * a; p.Dx += 0.08f * a; p.Dz += 0.05f * k;
                    p.Cuello += 8f; p.Cabeza += -24f + 4f * k; p.CabezaGiro += -10f * a;
                    p.Cola += 20f; p.ColaGiro += 40f * Marchas.Seno(t * 1.25f); p.Orejas += -10f;
                    p.AlzarPie(2, 0f, 0.12f * Mathf.Max(0f, a), 0f); p.AlzarPie(3, 0f, 0.12f * Mathf.Max(0f, -a), 0f); break;
                }
            }
        }
    }
}
