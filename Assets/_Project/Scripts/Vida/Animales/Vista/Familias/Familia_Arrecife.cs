using UnityEngine;

namespace SP.Vida.Fauna
{
    // Peces de arrecife (esqueleto Pez).
    // Color 0 cuerpo, 1 panza / bandas / aletas, 2 ojos y detalles.
    [FamiliaVida("arrecife", FamiliasAnimales.Mar)]
    public sealed class FamiliaArrecife : FamiliaAnimal
    {
        // Medidas del pez, las mismas que usa el esqueleto.
        struct M
        {
            public float H, L, Alto, Ancho, Lh, Seg, Cau, Pec, Dor, Fin;
            public M(FichaAnimal f)
            {
                H = f.Alto; L = f.P(0) * H; Alto = f.P(1) * H; Ancho = f.P(2) * H; Cau = f.P(3) * H; Pec = f.P(4) * H; Dor = f.P(5) * H;
                Lh = L * 0.24f * f.Buscar("cabezalarga").NSeguro(0, 1f); Seg = L * 0.56f / 6f; Fin = f.Buscar("pedunculo").NSeguro(0, 0.14f);
            }
            public float K(float i) => Mathf.Lerp(1f, Fin, Mathf.Pow(i / 6f, 1.2f));
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var m = new M(f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var caudal = c.Hueso("caudal");
            float a = m.Alto, w = m.Ancho, L = m.L, lh = m.Lh, g = m.H * 0.02f;
            switch (f.Id)
            {
                case "arrecife-01":   // payaso: tres bandas blancas y aletas naranjas
                    c.Elip(cabeza, 1, V(w * 0.47f, a * 0.455f, lh * 0.14f), V(0f, 0f, lh * 0.18f));
                    c.Elip(c.Hueso("v1"), 1, V(w * 0.52f * m.K(0.5f), a * 0.52f * m.K(0.5f), m.Seg * 0.4f), V(0f, 0f, -m.Seg * 0.4f));
                    c.Elip(c.Hueso("v5"), 1, V(w * 0.54f * m.K(4.5f), a * 0.56f * m.K(4.5f), m.Seg * 0.35f), V(0f, 0f, -m.Seg * 0.5f));
                    ColaRedonda(c, caudal, m, 0.8f, 0, 0.8f);
                    AletaDorsal(c, m, 0, false, 1f);
                    break;
                case "arrecife-02":   // cirujano: cola amarilla, mancha negra en el lomo y bisturies
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(tronco, 2, g, V(s * w * 0.52f, a * 0.3f, L * 0.14f), V(s * w * 0.52f, a * 0.36f, -L * 0.04f), V(s * w * 0.52f, a * 0.05f, -L * 0.14f), V(s * w * 0.52f, a * 0.14f, -L * 0.02f));
                        var h = c.Hueso(s < 0 ? "bisturiI" : "bisturiD", c.Hueso("v5"), V(s * w * 0.1f, 0f, -m.Seg * 0.4f));
                        c.Tubo(h, 1, Vector3.zero, V(s * w * 0.2f, 0f, m.Seg * 1.1f), a * 0.035f, 0f);
                    }
                    c.Lamina(c.Hueso("v1"), 2, g, V(0f, -a * 0.3f, m.Seg), V(0f, -a * 0.62f, -m.Seg * 0.5f), V(0f, -a * 0.45f, -m.Seg * 2.6f), V(0f, -a * 0.15f, -m.Seg * 2.6f));
                    break;
                case "arrecife-03":   // mariposa: hocico de pinza, antifaz y aleta anal alta
                {
                    var man = c.Hueso("mandibula");
                    c.Tubo(cabeza, 0, V(0f, a * 0.02f, lh * 0.8f), V(0f, -a * 0.06f, lh * 2.5f), a * 0.09f, a * 0.02f);
                    c.Tubo(man, 1, V(0f, a * 0.2f, lh * 0.6f), V(0f, a * 0.24f, lh * 2.05f), a * 0.035f, a * 0.012f);
                    c.Punta(cabeza, V(0f, -a * 0.06f, lh * 2.5f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Lamina(cabeza, 2, g * 0.6f, V(s * w * 0.46f, a * 0.34f, lh * 0.1f), V(s * w * 0.3f, a * 0.06f, lh * 1.1f), V(s * w * 0.46f, a * 0.03f, lh * 0.2f));
                    c.Lamina(c.Hueso("v1"), 0, g, V(0f, -a * 0.3f, m.Seg), V(0f, -a * 0.95f, -m.Seg * 1.6f), V(0f, -a * 0.6f, -m.Seg * 2.6f), V(0f, -a * 0.2f, -m.Seg * 2.2f));
                    AletaDorsal(c, m, 0, true, 1f);
                    break;
                }
                case "arrecife-04":   // erizo: cuatro gajos que se hinchan, con sus puas, y motas
                {
                    var dirs = new[] { V(-1f, 0.15f, 0f), V(1f, 0.15f, 0f), V(0f, -1f, 0f), V(0f, 1f, 0f) };
                    var nombres = new[] { "globoI", "globoD", "globoA", "globoL" };
                    for (int i = 0; i < 4; i++)
                    {
                        var h = c.Hueso(nombres[i], tronco, Vector3.zero);
                        var d = dirs[i].normalized;
                        var p = Vector3.Scale(d, V(w * 0.3f, a * 0.3f, 0f));
                        c.Elip(h, i == 2 ? 1 : 0, V(w * 0.27f, a * 0.27f, L * 0.19f), p);
                        for (int k = -1; k <= 1; k++)
                        {
                            var p0 = p + Vector3.Scale(d, V(w * 0.18f, a * 0.18f, 0f)) + V(0f, 0f, k * L * 0.11f);
                            c.Tubo(h, 2, p0, p0 + (d + V(0f, 0f, k * 0.6f)).normalized * a * 0.36f, a * 0.04f, 0f);
                        }
                    }
                    break;
                }
                case "arrecife-05":   // leon: abanicos de radios en las pectorales, espinas y bandas
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso("aleta" + i);
                        for (int k = 0; k < 7; k++)
                        {
                            float g2 = Mathf.Lerp(65f, -70f, k / 6f) * Mathf.Deg2Rad;
                            var fin = V(s * m.Pec * 0.75f * Mathf.Cos(g2), m.Pec * 0.8f * Mathf.Sin(g2), -m.Pec * 0.35f - (k % 2) * m.Pec * 0.12f);
                            c.Tubo(h, k % 2 == 0 ? 0 : 1, Vector3.zero, fin, a * 0.04f, 0f);
                            if (k < 6 && k % 2 == 0) c.Lamina(h, 0, g * 0.5f, Vector3.zero, fin * 0.6f, V(s * m.Pec * 0.45f * Mathf.Cos(g2 - 0.3f), m.Pec * 0.48f * Mathf.Sin(g2 - 0.3f), -m.Pec * 0.25f));
                        }
                        c.Tubo(cabeza, 0, V(s * w * 0.25f, a * 0.3f, lh * 0.6f), V(s * w * 0.6f, a * 0.95f, lh * 0.75f), a * 0.035f, 0f);
                    }
                    for (int i = 0; i < 3; i++)
                        c.Elip(c.Hueso("v" + (i * 2 + 1)), 1, V(w * 0.52f * m.K(i * 2 + 0.5f), a * 0.52f * m.K(i * 2 + 0.5f), m.Seg * 0.25f), V(0f, 0f, -m.Seg * 0.5f));
                    ColaRedonda(c, caudal, m, 0.9f, 0, 0.7f);
                    break;
                }
                case "arrecife-06":   // cofre: caparazon en caja, dos cuernos adelante y dos atras, labios en punta
                {
                    c.Caja(tronco, 0, V(w * 0.92f, a * 0.74f, L * 0.46f), V(0f, -a * 0.04f, L * 0.05f));
                    c.Caja(tronco, 1, V(w * 1.02f, a * 0.1f, L * 0.47f), V(0f, -a * 0.41f, L * 0.05f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(cabeza, 0, V(s * w * 0.34f, a * 0.3f, lh * 0.3f), V(s * w * 0.46f, a * 0.62f, lh * 2.6f), a * 0.085f, 0f);
                        c.Tubo(tronco, 0, V(s * w * 0.4f, -a * 0.4f, -L * 0.12f), V(s * w * 0.5f, -a * 0.44f, -L * 0.45f), a * 0.075f, 0f);
                        for (int k = 0; k < 3; k++)
                            c.Elip(tronco, 2, V(w * 0.03f, a * 0.07f, a * 0.07f), V(s * w * 0.47f, a * (0.15f - 0.22f * (k % 2)), L * (0.18f - 0.13f * k)));
                    }
                    c.Tubo(cabeza, 1, V(0f, -a * 0.22f, lh * 0.8f), V(0f, -a * 0.26f, lh * 1.45f), a * 0.12f, a * 0.06f);
                    ColaRedonda(c, caudal, m, 1f, 1, 0.55f);
                    break;
                }
                case "arrecife-07":   // loro jorobado: frente vertical, pico de dos placas
                {
                    var man = c.Hueso("mandibula");
                    c.Elip(cabeza, 0, V(w * 0.42f, a * 0.5f, lh * 0.34f), V(0f, a * 0.24f, lh * 0.78f));
                    c.Elip(cabeza, 2, V(w * 0.25f, a * 0.11f, lh * 0.2f), V(0f, -a * 0.12f, lh * 1.04f));
                    var bisagra = man.localPosition;
                    c.Elip(man, 2, V(w * 0.22f, a * 0.085f, lh * 0.18f), V(0f, -a * 0.28f, lh * 0.98f) - bisagra);
                    c.Punta(cabeza, V(0f, a * 0.3f, lh * 1.12f));
                    AletaDorsal(c, m, 0, true, 1.1f);
                    break;
                }
                case "arrecife-08":   // morena: aleta continua de la nuca a la cola, colmillos y ojos saltones
                {
                    for (int i = 0; i < 6; i++)
                    {
                        float y0 = a * 0.45f * Mathf.Lerp(1f, m.Fin, Mathf.Pow(i / 6f, 2.5f)), y1 = a * 0.45f * Mathf.Lerp(1f, m.Fin, Mathf.Pow((i + 1) / 6f, 2.5f));
                        c.Lamina(c.Hueso("v" + (i + 1)), 1, g, V(0f, y0 * 0.7f, 0f), V(0f, y0 + m.Dor * 0.55f, 0f), V(0f, y1 + m.Dor * 0.55f, -m.Seg * 1.04f), V(0f, y1 * 0.7f, -m.Seg * 1.04f));
                    }
                    c.Lamina(caudal, 1, g, V(0f, a * 0.3f, 0f), V(0f, a * 0.15f, -m.Cau), V(0f, -a * 0.1f, -m.Cau * 0.7f), V(0f, -a * 0.18f, 0f));
                    var man = c.Hueso("mandibula");
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, Vector3.one * a * 0.13f, V(s * w * 0.33f, a * 0.26f, lh * 0.8f));
                        c.Elip(cabeza, 2, Vector3.one * a * 0.07f, V(s * w * 0.45f, a * 0.29f, lh * 0.85f));
                        for (int k = 0; k < 3; k++)
                        {
                            float z = lh * (0.55f + 0.17f * k);
                            c.Tubo(cabeza, 1, V(s * w * 0.17f, -a * 0.17f, z), V(s * w * 0.18f, -a * 0.36f, z + lh * 0.05f), a * 0.025f, 0f);
                        }
                        c.Tubo(cabeza, 0, V(s * w * 0.1f, a * 0.12f, lh * 1.05f), V(s * w * 0.14f, a * 0.3f, lh * 1.2f), a * 0.035f, a * 0.02f);
                    }
                    c.Elip(man, 0, V(w * 0.28f, a * 0.09f, lh * 0.55f), V(0f, -a * 0.1f, lh * 0.45f));
                    break;
                }
            }
        }

        // Mismos poligonos que las aletas del esqueleto, apenas mas gruesos, para pintarlas de otro color.
        static void AletaDorsal(CuerpoAnimal c, M m, int color, bool larga, float escala)
        {
            float ld = m.L * 0.22f * escala, d = m.Dor, a = m.Alto;
            var h = c.Hueso("dorsal");
            if (larga) c.Lamina(h, color, m.H * 0.02f, V(0f, -a * 0.08f, ld), V(0f, d, ld * 0.6f), V(0f, d * 0.8f, -ld * 1.4f), V(0f, -a * 0.2f, -ld * 1.6f));
            else c.Lamina(h, color, m.H * 0.02f, V(0f, -a * 0.06f, ld * 0.6f), V(0f, d, -ld * 0.35f), V(0f, -a * 0.08f, -ld * 0.55f));
        }

        static void ColaRedonda(CuerpoAnimal c, Transform caudal, M m, float largo, int color, float tam)
        {
            float l = m.Cau * largo, k = m.Cau * tam, a = m.Alto;
            c.Lamina(caudal, color, m.H * 0.022f, V(0f, a * 0.06f, 0f), V(0f, k * 0.4f, -l * 0.5f), V(0f, k * 0.3f, -l), V(0f, 0f, -l * 1.15f), V(0f, -k * 0.3f, -l), V(0f, -k * 0.4f, -l * 0.5f), V(0f, -a * 0.06f, 0f));
        }

        static float Onda(float t, float hz, float fase = 0f) => Marchas.Seno(t * hz + fase);
        static float Suave(float desde, float hasta, float x) => Mathf.SmoothStep(0f, 1f, (x - desde) / (hasta - desde));

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float u = t % 3.2f;
            float k = Suave(0f, 0.5f, u) * (1f - Suave(2.7f, 3.2f, u));   // entra y sale del gesto
            switch (clip)
            {
                case "zambullirse_entre_tentaculos":   // se frota en la anemona: baja meneandose y rolando
                    p.Dy += -0.22f * k; p.Giro += 28f * k * Onda(t, 1.25f); p.Alabeo += 24f * k * Onda(t, 1.25f, 0.25f);
                    p.Cabeceo += 18f * k * Onda(t, 0.625f); p.Onda = 5f + 12f * k; p.OndaFase = t * 1.25f + 0.2f; p.Aleta = 30f; p.AletaFase = t * 1.875f;
                    break;
                case "desplegar_bisturi_caudal":   // se pone de costado, saca los bisturies y da coletazos secos
                {
                    float golpe = Onda(t, 1.5625f);
                    p.Giro += 40f * k; p.Dx += 0.1f * k * Onda(t, 0.625f); p.Orejas += -20f * k;
                    for (int i = 3; i <= 6; i++) p.Girar(Nombres.De("v", i), 0f, 13f * k * golpe);
                    p.Girar("caudal", 0f, 20f * k * golpe);
                    p.Girar("bisturiI", 0f, -45f * k); p.Girar("bisturiD", 0f, 45f * k);
                    p.Onda = 3f; p.Aleta = 20f; p.AletaFase = t * 0.9375f;
                    break;
                }
                case "picotear_polipos_con_la_pinza":   // cabeza abajo, picotazos cortos con el hocico
                {
                    float pico = Mathf.Max(0f, Onda(t, 1.25f));
                    p.Cabeceo += 34f * k; p.Cabeza += 17f * k * pico; p.Dz += 0.16f * k * pico; p.Dy += -0.08f * k * pico;
                    p.Boca += 14f * k * Mathf.Max(0f, Onda(t, 1.25f, 0.3f)); p.Aleta = 26f; p.AletaFase = t * 1.5625f; p.Onda = 4f; p.OndaFase = t * 0.625f;
                    break;
                }
                case "inflar_el_cuerpo_de_puas":   // traga agua, se hincha y queda flotando panza arriba a medias
                {
                    float n = Suave(0.2f, 0.9f, u) * (1f - Suave(2.3f, 3.1f, u));
                    p.Desplazar("globoI", -0.24f * n, 0.03f * n, 0f); p.Desplazar("globoD", 0.24f * n, 0.03f * n, 0f);
                    p.Desplazar("globoA", 0f, -0.2f * n, 0f); p.Desplazar("globoL", 0f, 0.2f * n, 0f);
                    p.Girar("globoI", 0f, 0f, 22f * n * Onda(t, 0.625f)); p.Girar("globoD", 0f, 0f, -22f * n * Onda(t, 0.625f));
                    p.Cabeceo += -24f * n; p.Alabeo += 17f * n * Onda(t, 0.625f, 0.2f); p.Dy += 0.3f * n;
                    p.Boca += 24f * Mathf.Abs(Onda(t, 0.9375f)) * (1f - n); p.Aleta = 14f + 22f * n; p.AletaFase = t * 1.875f; p.Onda = 5f * (1f - n);
                    break;
                }
                case "desplegar_abanicos_venenosos":   // abre las pectorales hacia adelante, eriza las espinas y avanza cabeza abajo
                    p.AlaBarrido += -38f * k; p.AlaSube += 22f * k * Onda(t, 0.625f); p.Cabeceo += 26f * k; p.Orejas += -16f * k - 8f * k * Onda(t, 0.9375f);
                    p.Dz += 0.2f * k * Suave(1.6f, 2.2f, u); p.Alabeo += 9f * k * Onda(t, 0.3125f); p.Onda = 4f; p.OndaFase = t * 0.625f; p.Aleta = 8f; p.AletaFase = t * 0.625f;
                    break;
                case "soplar_la_arena_del_fondo":   // se inclina y sopla chorros que lo empujan hacia atras
                {
                    float chorro = Mathf.Pow(Mathf.Max(0f, Onda(t, 0.9375f)), 2f);
                    p.Cabeceo += 30f * k - 9f * chorro * k; p.Boca += 26f * chorro * k; p.Dz += -0.2f * chorro * k; p.Dy += -0.1f * k + 0.1f * chorro * k;
                    p.CabezaGiro += 17f * k * Onda(t, 0.3125f); p.Aleta = 34f; p.AletaFase = t * 1.875f + 0.25f; p.Onda = 2f;
                    p.ColaGiro += 24f * k * Onda(t, 0.625f, 0.25f);
                    break;
                }
                case "triturar_coral_con_el_pico":   // embiste el coral con la frente y muele con el pico
                {
                    float muele = Onda(t, 1.875f);
                    p.Cabeceo += 14f * k; p.Cabeza += 8f * k * Onda(t, 0.9375f); p.Boca += k * (13f + 13f * muele); p.CabezaAlabeo += 18f * k * Onda(t, 0.9375f, 0.25f);
                    p.Alabeo += -15f * k * Onda(t, 0.625f); p.Dz += 0.12f * k * Mathf.Max(0f, Onda(t, 0.9375f));
                    p.Onda = 7f; p.OndaFase = t * 0.9375f + 0.5f; p.Aleta = 24f; p.AletaFase = t * 0.9375f;
                    break;
                }
                case "asomar_de_la_grieta_boqueando":   // cuerpo en S, adelanta la cabeza, boquea y vigila a los lados
                {
                    float sale = k * (0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 0.625f));
                    p.Girar("v1", -12f * k, 24f * k); p.Girar("v2", 0f, -30f * k); p.Girar("v3", 0f, -28f * k); p.Girar("v4", 0f, 26f * k); p.Girar("v5", 0f, 24f * k);
                    p.Dz += 0.35f * sale; p.Cabeza += -18f * k; p.CabezaGiro += 26f * k * Onda(t, 0.3125f);
                    p.Boca += 8f + 24f * Mathf.Abs(Onda(t, 0.625f)); p.Onda = 3f; p.OndaFase = t * 0.625f;
                    break;
                }
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // el cofre y el erizo son rigidos: casi no ondulan, reman con las aletas
            if (f.Id == "arrecife-06" || f.Id == "arrecife-04") { p.Onda *= 0.4f; p.Aleta *= 1.4f; }
            if (f.Id == "arrecife-08") { p.Onda *= 1.4f; if (clip == SP.Vida.Clips.Quieto) p.Boca += 10f + 8f * Marchas.Seno(t * 0.625f); }
        }
    }
}
