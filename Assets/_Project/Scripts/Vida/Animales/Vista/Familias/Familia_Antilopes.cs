using UnityEngine;

namespace SP.Vida.Fauna
{
    // Antilopes: piezas propias (rayas, barbas, narizota, trompita) y un gesto real por especie.
    [FamiliaVida("antilopes", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaAntilopes : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var cuello1 = c.Hueso("cuello1"); var cuello2 = c.Hueso("cuello2");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, cuello = f.P(3) * H, ry = w * 0.55f;
            float hocico = d * 0.55f + f.P(4) * H * f.Buscar("hocico").NSeguro(0, 0.45f);
            switch (f.Id)
            {
                case "antilopes-01":   // lomo claro abajo y mechones negros en los talones
                    for (int s = -1; s <= 1; s += 2) c.Elip(tronco, 1, new Vector3(w * 0.08f, ry * 0.35f, l * 0.45f), new Vector3(s * w * 0.45f, -ry * 0.45f, 0f));
                    for (int i = 2; i < 4; i++) c.Elip(c.Hueso("pata" + i + "_c"), 2, new Vector3(H * 0.025f, H * 0.045f, H * 0.035f), new Vector3(0f, -H * 0.03f, -H * 0.02f));
                    break;
                case "antilopes-02":   // banda oscura del flanco y abanico blanco del lomo
                    for (int s = -1; s <= 1; s += 2) c.Elip(tronco, 2, new Vector3(w * 0.08f, ry * 0.22f, l * 0.55f), new Vector3(s * w * 0.48f, -ry * 0.15f, 0f));
                    c.Lamina(c.Hueso("cadera"), 1, w * 0.1f, new Vector3(0f, ry * 0.7f, l * 0.45f), new Vector3(0f, ry * 1.75f, l * 0.15f), new Vector3(0f, ry * 1.6f, -l * 0.15f), new Vector3(0f, ry * 0.7f, -l * 0.2f));
                    break;
                case "antilopes-03":   // antifaz y raya del flanco
                    c.Elip(cabeza, 2, new Vector3(d * 0.3f, d * 0.16f, d * 0.45f), new Vector3(0f, d * 0.12f, d * 0.7f));
                    c.Elip(cabeza, 1, new Vector3(d * 0.22f, d * 0.2f, d * 0.25f), new Vector3(0f, -d * 0.1f, hocico * 0.95f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(tronco, 2, new Vector3(w * 0.07f, ry * 0.18f, l * 0.55f), new Vector3(s * w * 0.47f, -ry * 0.4f, 0f));
                    break;
                case "antilopes-04":   // barba colgante y morro ancho
                    c.Lamina(cuello1, 2, w * 0.14f, new Vector3(0f, -ry * 0.4f, 0f), new Vector3(0f, -ry * 1.6f, cuello * 0.35f), new Vector3(0f, -ry * 1.3f, cuello * 0.9f), new Vector3(0f, -ry * 0.3f, cuello * 0.8f));
                    c.Lamina(cabeza, 2, d * 0.2f, new Vector3(0f, -d * 0.3f, d * 0.2f), new Vector3(0f, -d * 1.1f, d * 0.35f), new Vector3(0f, -d * 0.45f, hocico * 0.8f));
                    c.Caja(cabeza, 1, new Vector3(d * 0.7f, d * 0.55f, d * 0.4f), new Vector3(0f, -d * 0.18f, hocico * 0.92f));
                    break;
                case "antilopes-05":   // aros claros de los ojos
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 1, new Vector3(d * 0.1f, d * 0.17f, d * 0.2f), new Vector3(s * d * 0.36f, d * 0.12f, d * 0.42f));
                    break;
                case "antilopes-06":   // ojazos y trompita movil
                {
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.17f, new Vector3(s * d * 0.36f, d * 0.1f, d * 0.4f));
                    var h = c.Hueso("trompita", cabeza, new Vector3(0f, -d * 0.12f, hocico * 0.9f));
                    c.Tubo(h, 0, Vector3.zero, new Vector3(0f, -d * 0.12f, d * 0.5f), d * 0.2f, d * 0.12f);
                    c.Elip(h, 2, Vector3.one * d * 0.13f, new Vector3(0f, -d * 0.12f, d * 0.52f));
                    c.Punta(h, new Vector3(0f, -d * 0.12f, d * 0.6f));
                    break;
                }
                case "antilopes-07":   // narizota abultada que cuelga por delante de la boca
                {
                    var h = c.Hueso("narigon", cabeza, new Vector3(0f, d * 0.02f, d * 0.55f));
                    c.Elip(h, 0, new Vector3(d * 0.36f, d * 0.4f, d * 0.55f), new Vector3(0f, -d * 0.08f, d * 0.4f));
                    c.Tubo(h, 0, new Vector3(0f, -d * 0.1f, d * 0.7f), new Vector3(0f, -d * 0.7f, d * 0.95f), d * 0.34f, d * 0.24f);
                    for (int s = -1; s <= 1; s += 2) c.Elip(h, 2, Vector3.one * d * 0.1f, new Vector3(s * d * 0.12f, -d * 0.75f, d * 1.05f));
                    c.Punta(h, new Vector3(0f, -d * 0.7f, d * 1.1f));
                    break;
                }
                case "antilopes-08":   // rayas verticales y fleco de la garganta
                    for (int i = 0; i < 4; i++)
                        for (int s = -1; s <= 1; s += 2)
                            c.Elip(tronco, 1, new Vector3(w * 0.05f, ry * 0.75f, l * 0.025f), new Vector3(s * w * 0.5f, 0f, l * (0.3f - i * 0.2f)));
                    c.Lamina(cuello1, 2, w * 0.07f, new Vector3(0f, -ry * 0.5f, 0f), new Vector3(0f, -ry * 1.35f, cuello * 0.4f), new Vector3(0f, -ry * 0.4f, cuello * 0.55f));
                    c.Lamina(cuello2, 2, w * 0.06f, new Vector3(0f, -ry * 0.3f, 0f), new Vector3(0f, -ry * 1.0f, cuello * 0.15f), new Vector3(0f, -ry * 0.25f, cuello * 0.5f));
                    break;
            }
        }

        // 0 en reposo, sube suave hasta 1 y vuelve.
        static float Pulso(float t, float periodo, float desde, float dura)
        {
            float k = (Mathf.Repeat(t, periodo) / periodo - desde) / dura;
            if (k <= 0f || k >= 1f) return 0f;
            float s = Mathf.Sin(k * Mathf.PI); return s * s;
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "cocear_en_fuga":   // apoyado en las manos, lanza las dos patas traseras al aire
                {
                    float k = Pulso(t, 1.6f, 0.1f, 0.8f), antes = Pulso(t, 1.6f, 0f, 0.3f);
                    p.Dy += -0.12f * antes + 0.1f * k; p.Cabeceo += 24f * k; p.Lomo += -8f * k; p.Cuello += -22f * k + 16f * antes; p.Cabeza += -14f * k;
                    p.Cola += 75f * k; p.Orejas += 30f * k;
                    p.AlzarPie(2, 0f, 0.85f * k, -0.55f * k); p.AlzarPie(3, 0f, 0.85f * k, -0.55f * k);
                    break;
                }
                case "rebotar_rigido":   // brincos con las cuatro patas tiesas y el lomo arqueado
                {
                    float k = Pulso(t, 0.8f, 0.1f, 0.9f);
                    p.Dy += 0.6f * k; p.Lomo += 24f; p.Cuello += 30f; p.Cabeza += 8f; p.Cola += 60f + 25f * k; p.Orejas += 15f * k;
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, 0f, 0.56f * k, i < 2 ? -0.08f * k : 0.08f * k);
                    break;
                }
                case "esgrimir_sables":   // testuz baja y estocadas de lado a lado
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 1.25f);
                    p.Cuello += 58f; p.Cabeza += 8f + 12f * b; p.CuelloGiro += 34f * a; p.CabezaGiro += 18f * a; p.CabezaAlabeo += -28f * a;
                    p.Giro += -8f * a; p.Dz += 0.1f * b; p.Dy += -0.06f; p.Cola += 14f * b; p.ColaGiro += 30f * a;
                    break;
                }
                case "cabriolar_nu":   // corcoveo: se alza de manos, cabecea en circulos y azota la cola
                {
                    float a = Marchas.Seno(t * 0.9375f), b = Mathf.Cos(t * 0.9375f * Mathf.PI * 2f);
                    float alza = Mathf.Max(0f, a), coz = Mathf.Max(0f, -a);
                    p.Cabeceo += -14f * a; p.Giro += 16f * b; p.Alabeo += 7f * b; p.Dy += 0.05f * Mathf.Abs(a);
                    p.Cuello += 20f + 18f * b; p.Cabeza += 20f * a; p.CabezaAlabeo += 30f * b; p.ColaGiro += 70f * Marchas.Seno(t * 1.25f); p.Cola += 30f;
                    p.AlzarPie(0, 0f, 0.55f * alza, 0.15f * alza); p.AlzarPie(1, 0f, 0.4f * alza, 0.25f * alza);
                    p.AlzarPie(2, 0f, 0.35f * coz, -0.3f * coz); p.AlzarPie(3, 0f, 0.45f * coz, -0.3f * coz);
                    break;
                }
                case "ramonear_en_dos_patas":   // se yergue sobre las traseras y arranca hojas en lo alto
                {
                    float k = Mathf.SmoothStep(0f, 1f, 2f * (0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f)));
                    float m = Marchas.Seno(t * 1.25f);
                    p.Cabeceo += -48f * k; p.Dy += 0.16f * k; p.Dz += -0.18f * k; p.Cuello += -16f * k; p.CuelloGiro += 30f * Marchas.Seno(t * 0.625f) * k; p.Cabeza += 34f * k + 14f * m * k;
                    p.CabezaGiro += 25f * Marchas.Seno(t * 0.625f) * k; p.Boca += (14f + 12f * m) * k; p.Orejas += 20f * m; p.Cola += -15f * k;
                    p.AlzarPie(0, 0f, 0.75f * k, 0.05f * k); p.AlzarPie(1, 0f, 0.55f * k, 0.15f * k);
                    break;
                }
                case "silbar_con_el_hocico":   // hocico arriba que tiembla y silba "dik-dik"
                {
                    float a = Marchas.Seno(t * 1.875f), silbo = Pulso(t, 1.6f, 0f, 0.35f) + Pulso(t, 1.6f, 0.4f, 0.35f);
                    p.Cuello += -16f; p.Cabeza += -18f * silbo; p.Boca += 22f * silbo; p.CabezaGiro += 38f * Marchas.Seno(t * 0.3125f);
                    p.Girar("trompita", -30f * silbo, 22f * a); p.Girar("cresta", 24f * a); p.Girar("orejaI", 0f, 0f, 22f * a); p.Girar("orejaD", 0f, 0f, 22f * a);
                    p.Dy += -0.05f * silbo; p.AlzarPie(1, 0f, 0.3f * silbo, 0.08f * silbo);
                    break;
                }
                case "resoplar_narigon":   // hocico al suelo, sacude la narizota y echa el polvo
                {
                    float a = Marchas.Seno(t * 1.25f), sopla = Pulso(t, 3.2f, 0.55f, 0.4f);
                    p.Cuello += 44f - 50f * sopla; p.Cabeza += 6f + 10f * a - 24f * sopla; p.CabezaAlabeo += 14f * Marchas.Seno(t * 0.625f);
                    p.Girar("narigon", 24f * a, 16f * Marchas.Seno(t * 1.875f)); p.Boca += 26f * sopla; p.Lomo += -5f * a; p.Dy += -0.04f + 0.03f * a;
                    p.Orejas += 25f * sopla; p.Cola += 20f * a;
                    break;
                }
                case "ladrar_alarma":   // dos ladridos secos estirando el cuello, orejas que barren
                {
                    float g = Pulso(t, 1.6f, 0.05f, 0.3f) + Pulso(t, 1.6f, 0.42f, 0.3f), o = Marchas.Seno(t * 0.625f);
                    p.Cuello += -6f - 22f * g; p.Cabeza += -26f * g; p.Boca += 38f * g; p.Dz += 0.08f * g; p.Dy += -0.05f * g;
                    p.CabezaGiro += 42f * o; p.Cola += 45f + 20f * g;
                    p.Girar("orejaI", 0f, 35f * o, 0f); p.Girar("orejaD", 0f, -35f * o, 0f);
                    p.AlzarPie(0, 0f, 0.22f * Pulso(t, 3.2f, 0.5f, 0.45f), 0f);
                    break;
                }
            }
        }
    }
}
