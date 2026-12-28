using UnityEngine;

namespace SP.Vida.Fauna
{
    // Ranas, sapos, salamandras, tritones y ajolote.
    [FamiliaVida("anfibios", FamiliasAnimales.Reptiles)]
    public sealed class FamiliaAnfibios : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, rabo = f.P(5) * H;
            float ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            switch (f.Id)
            {
                case "anfibios-01":
                    CabezaAncha(c, cabeza, d, 0.62f, 0.34f);
                    Ojos(c, cabeza, d, 0.2f);
                    Muslos(c, f, 0.2f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(c.Hueso(s < 0 ? "sacoI" : "sacoD", cabeza, new Vector3(s * d * 0.5f, -d * 0.2f, d * 0.05f)), 1, Vector3.one * d * 0.2f);
                    break;
                case "anfibios-02":
                    CabezaAncha(c, cabeza, d, 0.75f, 0.38f);
                    Ojos(c, cabeza, d, 0.17f);
                    for (int s = -1; s <= 1; s += 2)   // glandulas parotidas
                        c.Caja(pecho, 1, new Vector3(w * 0.2f, ry * 0.4f, l * 0.4f), new Vector3(s * w * 0.3f, ry * 0.95f, l * 0.02f), new Vector3(0f, s * 20f, 0f));
                    for (int i = 0; i < 6; i++)        // verrugas
                    {
                        var v = new Vector3((i % 2 == 0 ? 1 : -1) * w * (0.14f + 0.07f * (i % 3)), ry * 0.8f, l * (0.25f - i * 0.11f));
                        c.Tubo(tronco, 1, v, v + Vector3.up * w * 0.12f, w * 0.07f, 0f);
                    }
                    break;
                case "anfibios-03":
                    CabezaAncha(c, cabeza, d, 0.55f, 0.32f);
                    Ojos(c, cabeza, d, 0.27f);
                    for (int i = 0; i < 4; i++)        // discos adhesivos
                    {
                        var h = c.Hueso("pata" + i + "_c");
                        float largo = (i < 2 ? f.P(0) : f.P(1)) * H * 1.18f * 0.17f;
                        for (int k = -1; k <= 1; k += i < 2 ? 2 : 1)
                        {
                            var fin = new Vector3(k * H * 0.16f, -largo + H * 0.03f, H * (0.22f - 0.04f * k * k));
                            c.Tubo(h, 1, fin, fin + Vector3.up * H * 0.06f, H * 0.08f, 0f);
                        }
                    }
                    break;
                case "anfibios-04":
                    CabezaAncha(c, cabeza, d, 0.82f, 0.55f);
                    c.Elip(tronco, 0, new Vector3(w * 0.55f, ry * 0.7f, l * 0.55f), new Vector3(0f, ry * 0.1f, 0f));   // tronco ancho sin panza hundida
                    Ojos(c, cabeza, d, 0.14f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 2, new Vector3(s * d * 0.34f, d * 0.55f, d * 0.3f), new Vector3(s * d * 0.6f, d * 1.25f, d * 0.05f), d * 0.17f, 0f);
                    c.Lamina(c.Hueso("mandibula"), 2, d * 0.06f, new Vector3(-d * 0.75f, -d * 0.05f, d * 0.05f), new Vector3(d * 0.75f, -d * 0.05f, d * 0.05f), new Vector3(0f, -d * 0.05f, d * 0.75f));
                    c.Tubo(c.Hueso("dedo", c.Hueso("pata3_c"), new Vector3(0f, -f.P(1) * H * 0.18f, H * 0.05f)), 2, Vector3.zero, new Vector3(H * 0.05f, H * 0.03f, H * 0.3f), H * 0.035f, 0f);
                    break;
                case "anfibios-05":
                    CabezaAncha(c, cabeza, d, 0.6f, 0.36f);
                    Ojos(c, cabeza, d, 0.15f, false);
                    for (int s = -1; s <= 1; s += 2)
                        c.Caja(cabeza, 1, new Vector3(d * 0.22f, d * 0.16f, d * 0.5f), new Vector3(s * d * 0.34f, d * 0.34f, -d * 0.05f));
                    for (int i = 0; i < 4; i++)
                        c.Caja(tronco, 1, new Vector3(w * 0.3f, ry * 0.2f, l * 0.12f), new Vector3((i % 2 == 0 ? 1 : -1) * w * 0.2f, ry * 0.85f, l * (0.4f - i * 0.26f)), new Vector3(0f, i * 20f, (i % 2 == 0 ? -1 : 1) * 22f));
                    break;
                case "anfibios-06":
                    CabezaAncha(c, cabeza, d, 0.72f, 0.36f);
                    Ojos(c, cabeza, d, 0.11f, false);
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 0; i < 3; i++)
                        {
                            var h = c.Hueso((s < 0 ? "branquiaI" : "branquiaD") + i, cabeza, new Vector3(s * d * 0.55f, d * (0.25f - 0.2f * i), -d * 0.05f - d * 0.1f * i));
                            var punta = new Vector3(s * d * (0.75f + 0.1f * i), d * (0.7f - 0.45f * i), -d * 0.55f);
                            c.Lamina(h, 1, d * 0.09f, Vector3.zero, punta * 1.1f, punta * 0.75f + new Vector3(0f, -d * 0.35f, -d * 0.1f));
                            c.Punta(h, punta);
                        }
                    Aleta(c, H, rabo, 0.3f, 1, 2);
                    break;
                case "anfibios-07":
                    CabezaAncha(c, cabeza, d, 0.46f, 0.34f);
                    Ojos(c, cabeza, d, 0.15f, false);
                    for (int i = 0; i < 5; i++)
                    {
                        float z = l * (0.45f - i * 0.22f), alto = H * (i % 2 == 0 ? 0.7f : 0.5f);
                        c.Lamina(tronco, 0, H * 0.03f, new Vector3(0f, ry * 0.7f, z + l * 0.1f), new Vector3(0f, ry + alto, z - l * 0.03f), new Vector3(0f, ry * 0.7f, z - l * 0.11f));
                    }
                    Aleta(c, H, rabo, 0.42f, 1, 1);
                    break;
                case "anfibios-08":
                    CabezaAncha(c, cabeza, d, 0.88f, 0.26f);
                    c.Elip(tronco, 0, new Vector3(w * 0.52f, ry * 0.75f, l * 0.55f));   // cuerpo chato y ancho
                    Ojos(c, cabeza, d, 0.07f);
                    for (int s = -1; s <= 1; s += 2)   // pliegues de piel
                    {
                        var pl = c.Hueso(s < 0 ? "pliegueI" : "pliegueD", tronco, new Vector3(s * w * 0.42f, -ry * 0.1f, 0f));
                        for (int i = 0; i < 3; i++)
                            c.Elip(pl, 1, new Vector3(w * (i == 1 ? 0.18f : 0.13f), ry * 0.3f, l * 0.2f), new Vector3(0f, 0f, l * (0.3f - i * 0.3f)));
                    }
                    Aleta(c, H, rabo, 0.35f, 0, 1);
                    break;
            }
        }

        static void CabezaAncha(CuerpoAnimal c, Transform cabeza, float d, float ancho, float alto) =>
            c.Elip(cabeza, 0, new Vector3(d * ancho, d * alto, d * 0.62f), new Vector3(0f, 0f, d * 0.35f));

        // Ojos saltones sobre el craneo.
        static void Ojos(CuerpoAnimal c, Transform cabeza, float d, float r, bool saltones = true)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                var p = new Vector3(s * d * 0.36f, d * (0.28f + r * 0.6f), d * 0.42f);
                if (saltones) c.Elip(cabeza, 0, Vector3.one * d * r, p);
                c.Caja(cabeza, 2, new Vector3(d * r * 0.7f, d * r * 0.9f, d * r * 0.9f), p + new Vector3(s * d * r * 0.7f, d * r * 0.2f, d * r * 0.35f));
            }
        }

        // Muslos gruesos de saltador.
        static void Muslos(CuerpoAnimal c, FichaAnimal f, float grosor)
        {
            float H = f.Alto, largo = f.P(1) * H * 1.18f * 0.415f;
            for (int i = 2; i < 4; i++)
                c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(H * grosor, largo * 0.6f, H * grosor * 1.1f), new Vector3(0f, -largo * 0.45f, 0f));
        }

        // Aleta vertical de la cola (arriba y abajo).
        static void Aleta(CuerpoAnimal c, float H, float rabo, float alto, int color, int desde)
        {
            float seg = rabo / 4f;
            for (int i = desde; i <= 4; i++)
            {
                var h = c.Hueso("cola" + i);
                float a = H * alto * (i == 4 ? 0.6f : 1f), b = H * alto * (i == 4 ? 0.1f : 1f);
                c.Lamina(h, color, H * 0.025f, new Vector3(0f, a, 0f), new Vector3(0f, b, -seg), new Vector3(0f, -b * 0.6f, -seg), new Vector3(0f, -a * 0.6f, 0f));
            }
        }

        // Patas cortas frente al cuerpo: al correr se amortigua el vaiven y se levanta menos el pie (sin tocar la zancada).
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip != SP.Vida.Clips.Correr) return;
            p.Dy *= 0.4f; p.Cabeceo *= 0.4f; p.Lomo *= 0.4f; p.Giro *= 0.6f;
            for (int i = 0; i < 4; i++) p.Pie[i].y *= 0.5f;
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            // Frecuencias multiplo de 0,3125 Hz: cierran en 3,2 s.
            switch (clip)
            {
                case "croar_con_sacos_laterales":   // pecho alto, hocico arriba y sacos que se inflan a golpes
                {
                    float k = Mathf.Max(0f, Marchas.Seno(t * 1.25f));
                    p.Cabeceo += -12f - 5f * k; p.Cabeza += -6f - 18f * k; p.Boca += 14f * k; p.Cuello += -8f * k;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        string h = s < 0 ? "sacoI" : "sacoD";
                        p.Desplazar(h, s * 0.3f * k, 0f, 0f); p.Girar(h, 0f, 0f, s * 30f * k);
                    }
                    break;
                }
                case "hincharse_de_puntillas":   // defensa: se alza sobre las patas, agacha la cabeza y se mece
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 0.3125f);
                    p.Dy += 0.3f * k; p.Cabeceo += 20f * k; p.Cuello += 24f * k; p.Cabeza += 14f * k;
                    p.Alabeo += 9f * k * Marchas.Seno(t * 0.9375f); p.CabezaAlabeo += -15f * k * Marchas.Seno(t * 0.9375f); break;
                }
                case "trepar_con_ventosas":   // manos alternadas buscando agarre hacia arriba
                {
                    float a = Marchas.Seno(t * 0.9375f);
                    p.Cabeceo += -28f; p.Dy += 0.12f; p.Cabeza += -8f; p.CabezaGiro += 25f * Marchas.Seno(t * 0.3125f); p.Giro += 9f * a;
                    p.AlzarPie(0, 0f, 0.14f + 0.2f * Mathf.Max(0f, a), 0.18f + 0.12f * a);
                    p.AlzarPie(1, 0f, 0.14f + 0.2f * Mathf.Max(0f, -a), 0.18f - 0.12f * a); break;
                }
                case "senuelo_con_dedo_trasero":   // quieto y hundido; solo vibra un dedo y al final abre la boca
                {
                    float a = Marchas.Seno(t * 1.875f), m = Mathf.Pow(Mathf.Max(0f, Marchas.Seno(t * 0.3125f - 0.5f)), 3f);
                    p.Dy += -0.12f; p.AlzarPie(3, 0.15f + 0.1f * a, 0.2f + 0.15f * a, 0.1f);
                    p.Girar("dedo", -30f * a, 25f * a, 0f); p.Boca += 45f * m; p.Cabeza += -22f * m; p.CabezaGiro += 10f * Marchas.Seno(t * 0.625f); break;
                }
                case "arquear_lomo_toxico":   // baja la cabeza, arquea el lomo y levanta la cola mostrando las glandulas
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 0.625f);
                    p.Lomo += 22f * k; p.Cuello += 30f * k; p.Cabeza += 22f * k; p.Cola += 55f * k;
                    p.ColaGiro += 18f * Marchas.Seno(t * 0.625f + 0.25f); p.Dy += 0.14f * k; break;
                }
                case "batir_branquias_y_sorber":   // sacude las branquias y aspira con la boca abierta de golpe
                {
                    float a = Marchas.Seno(t * 1.25f), m = Mathf.Pow(Mathf.Max(0f, Marchas.Seno(t * 0.625f)), 2f);
                    for (int i = 0; i < 3; i++)
                    {
                        float g = 30f * Marchas.Seno(t * 1.25f - i * 0.12f);
                        p.Girar(Nombres.De("branquiaI", i), 0f, g, g * 0.6f); p.Girar(Nombres.De("branquiaD", i), 0f, -g, -g * 0.6f);
                    }
                    p.Boca += 36f * m; p.Cabeza += -14f * m; p.Dz += 0.12f * m; p.CabezaAlabeo += 7f * a; p.ColaOnda += 12f; p.ColaFase = t * 0.625f; break;
                }
                case "abanicar_cola_en_cortejo":   // cola doblada contra el flanco, vibrando rapido
                {
                    float a = Marchas.Seno(t * 1.875f);
                    p.ColaGiro += 55f; p.Cola += 8f; p.Girar("cola2", 0f, 22f * a, 0f); p.Girar("cola3", 0f, 24f * Marchas.Seno(t * 1.875f - 0.2f), 0f); p.Girar("cola4", 0f, 26f * Marchas.Seno(t * 1.875f - 0.4f), 0f);
                    p.Giro += -14f; p.CabezaGiro += 30f + 8f * Marchas.Seno(t * 0.625f); p.Lomo += 6f * Marchas.Seno(t * 0.625f); break;
                }
                case "balancearse_para_respirar":   // mece el cuerpo de lado a lado para que ondeen los pliegues
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.Alabeo += 16f * a; p.Dx += 0.18f * a; p.CabezaAlabeo += -10f * a;
                    p.Girar("pliegueI", 0f, 0f, 24f * Marchas.Seno(t * 0.625f - 0.25f)); p.Girar("pliegueD", 0f, 0f, 24f * Marchas.Seno(t * 0.625f - 0.25f));
                    p.Girar("cola2", 0f, -12f * a, 0f); p.Girar("cola3", 0f, -12f * a, 0f); break;
                }
            }
        }
    }
}
