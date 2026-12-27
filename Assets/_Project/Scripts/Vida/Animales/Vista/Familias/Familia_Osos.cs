using UnityEngine;

namespace SP.Vida.Fauna
{
    // Osos. Cada especie suma sus rasgos (joroba, manazas, bambu, lengua, pelambre, anteojos) y un gesto propio de la especie.
    [FamiliaVida("osos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaOsos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, l = f.P(2) * H, w = f.P(6) * H, d = f.P(4) * H * 0.62f;
            float ry = w * 0.55f, hoc = f.Buscar("hocico").NSeguro(0, 0.45f) * f.P(4) * H;
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho");
            var cadera = c.Hueso("cadera"); var cuello = c.Hueso("cuello2");
            var punta = new Vector3(0f, -d * 0.15f, d * 0.55f + hoc);

            // craneo de oso: ancho, con carrillos
            c.Elip(cabeza, 0, new Vector3(d * 0.6f, d * 0.52f, d * 0.55f), new Vector3(0f, d * 0.04f, d * 0.12f));

            switch (f.Id)
            {
                case "osos-01":   // joroba de los hombros
                    c.Elip(pecho, 0, new Vector3(w * 0.36f, ry * 0.78f, l * 0.22f), new Vector3(0f, ry * 0.78f, -l * 0.08f));
                    c.Elip(cabeza, 0, new Vector3(d * 0.4f, d * 0.22f, d * 0.2f), new Vector3(0f, d * 0.3f, d * 0.42f));   // frente alta: cara concava
                    break;

                case "osos-02":   // manazas
                    for (int i = 0; i < 4; i++)
                    {
                        var m = c.Hueso("pata" + i + "_c");
                        float l3 = f.P(i < 2 ? 0 : 1) * H * 1.18f * 0.17f;
                        c.Elip(m, 0, new Vector3(H * 0.13f, H * 0.055f, H * 0.17f), new Vector3(0f, -l3 + H * 0.055f, H * 0.055f));
                    }
                    break;

                case "osos-03":
                {
                    for (int i = 0; i < 2; i++)   // orejas negras y antifaz
                    {
                        float s = i == 0 ? -1f : 1f;
                        var o = c.Hueso(i == 0 ? "panda_orejaI" : "panda_orejaD", cabeza, new Vector3(s * d * 0.44f, d * 0.48f, 0f));
                        c.Elip(o, 1, new Vector3(d * 0.24f, d * 0.24f, d * 0.12f));
                        c.Elip(cabeza, 1, new Vector3(d * 0.15f, d * 0.22f, d * 0.1f), new Vector3(s * d * 0.3f, d * 0.08f, d * 0.58f), new Vector3(0f, s * 20f, s * 35f));
                        c.Elip(cabeza, 0, Vector3.one * d * 0.055f, new Vector3(s * d * 0.27f, d * 0.13f, d * 0.69f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.03f, new Vector3(s * d * 0.27f, d * 0.13f, d * 0.75f));
                    }
                    c.Elip(cabeza, 0, new Vector3(d * 0.3f, d * 0.24f, hoc * 0.6f + d * 0.1f), new Vector3(0f, -d * 0.14f, d * 0.55f + hoc * 0.35f));
                    c.Elip(cabeza, 2, new Vector3(d * 0.11f, d * 0.08f, d * 0.07f), new Vector3(0f, -d * 0.08f, d * 0.68f + hoc));
                    // banda negra de los hombros y patas negras
                    c.Elip(pecho, 1, new Vector3(w * 0.55f, ry * 1.08f, l * 0.15f), new Vector3(0f, 0f, -l * 0.02f));
                    Patas(c, f, 1, 1.12f);
                    // cana de bambu cruzada en la boca, con hojas
                    var cana = c.Hueso("bambu", c.Hueso("mandibula"), new Vector3(0f, 0f, d * 0.25f + hoc * 0.6f));
                    c.Tubo(cana, 1, new Vector3(-d * 1.15f, -d * 0.4f, 0f), new Vector3(d * 1.15f, d * 0.55f, 0f), d * 0.085f, d * 0.07f);
                    for (int i = 0; i < 3; i++)
                    {
                        var b = new Vector3(d * (0.75f + 0.2f * i), d * (0.38f + 0.08f * i), 0f);
                        c.Lamina(cana, 1, d * 0.04f, b, b + new Vector3(d * 0.05f, d * 0.4f, d * 0.1f), b + new Vector3(d * 0.45f, d * (0.6f - 0.2f * i), d * 0.1f));
                    }
                    break;
                }

                case "osos-04":
                {
                    // medialuna del pecho
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(pecho, 1, new Vector3(0f, -ry * 0.55f, l * 0.27f), new Vector3(s * w * 0.3f, ry * 0.05f, l * 0.25f), w * 0.08f, w * 0.03f);
                    // lengua larga, colgando del hocico
                    var len = c.Hueso("lengua", c.Hueso("mandibula"), new Vector3(0f, 0f, d * 0.15f + hoc * 0.7f), new Vector3(30f, 0f, 0f));
                    c.Tubo(len, 1, Vector3.zero, new Vector3(0f, -d * 0.05f, d * 0.55f), d * 0.11f, d * 0.08f);
                    var fin = c.Hueso("lengua2", len, new Vector3(0f, -d * 0.05f, d * 0.55f), new Vector3(35f, 0f, 0f));
                    c.Tubo(fin, 1, Vector3.zero, new Vector3(0f, 0f, d * 0.55f), d * 0.08f, d * 0.035f);
                    c.Punta(fin, new Vector3(0f, 0f, d * 0.55f));
                    Unias(c, f, 1, H * 0.11f);
                    break;
                }

                case "osos-05":
                {
                    // pelambre: mechones largos en la nuca, el lomo y la panza
                    for (int i = 0; i < 7; i++)
                    {
                        float z = l * (0.45f - 0.15f * i), alto = ry * (i % 2 == 0 ? 0.75f : 0.45f);
                        c.Tubo(tronco, 0, new Vector3(0f, ry * 0.55f, z), new Vector3(0f, ry * 0.9f + alto, z - l * 0.14f), w * 0.2f, 0f);
                        for (int s = -1; s <= 1; s += 2)
                            c.Tubo(tronco, 0, new Vector3(s * w * 0.3f, -ry * 0.3f, z), new Vector3(s * w * 0.55f, -ry * 1.3f - alto * 0.5f, z - l * 0.08f), w * 0.17f, 0f);
                    }
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(cuello, 0, new Vector3(0f, 0f, 0f), new Vector3(s * w * 0.75f, -ry * 0.55f, -d * 0.2f), w * 0.26f, 0f);
                        c.Tubo(cuello, 0, new Vector3(0f, ry * 0.2f, 0f), new Vector3(s * w * 0.55f, ry * 0.75f, -d * 0.4f), w * 0.22f, 0f);
                        var o = c.Hueso(s < 0 ? "orejaI" : "orejaD");
                        c.Tubo(o, 0, new Vector3(0f, d * 0.15f, 0f), new Vector3(s * d * 0.55f, d * 0.6f, -d * 0.05f), d * 0.16f, 0f);
                    }
                    // labios sueltos y claros en la punta del hocico
                    c.Elip(cabeza, 1, new Vector3(d * 0.19f, d * 0.16f, d * 0.17f), punta);
                    c.Elip(cabeza, 2, Vector3.one * d * 0.085f, punta + new Vector3(0f, d * 0.08f, d * 0.14f));
                    Unias(c, f, 1, H * 0.17f);
                    break;
                }

                case "osos-06":   // anteojos: dos aros claros y la franja hasta la garganta
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var ojo = new Vector3(s * d * 0.29f, d * 0.12f, d * 0.61f);
                        for (int i = 0; i < 8; i++)
                        {
                            float a = i * Mathf.PI / 4f, b = (i + 1) * Mathf.PI / 4f, r = d * 0.2f;
                            c.Tubo(cabeza, 1, ojo + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f), ojo + new Vector3(Mathf.Cos(b) * r, Mathf.Sin(b) * r, 0f), d * 0.055f, d * 0.055f);
                        }
                        c.Elip(cabeza, 2, Vector3.one * d * 0.075f, ojo + new Vector3(0f, 0f, d * 0.02f));
                        c.Tubo(cabeza, 1, ojo + new Vector3(-s * d * 0.1f, -d * 0.18f, 0f), new Vector3(s * d * 0.08f, -d * 0.5f, d * 0.2f), d * 0.07f, d * 0.06f);
                    }
                    Unias(c, f, 2, H * 0.1f);
                    break;
            }
        }

        // Fundas de color sobre las cuatro patas (y las manos).
        static void Patas(CuerpoAnimal c, FichaAnimal f, int color, float grueso)
        {
            float H = f.Alto, gp = f.Buscar("patas").NSeguro(0, 1f) * Mathf.Max(f.P(6) * H * 0.17f, H * 0.035f) * grueso;
            for (int i = 0; i < 4; i++)
            {
                float total = f.P(i < 2 ? 0 : 1) * H * 1.18f, l3 = total * 0.17f, l12 = (total - l3) * 0.5f, muslo = gp * (i < 2 ? 1.15f : 1.35f);
                c.Tubo(c.Hueso("pata" + i + "_a"), color, new Vector3(0f, muslo * 0.3f, 0f), new Vector3(0f, -l12, 0f), muslo, gp * 0.88f);
                c.Tubo(c.Hueso("pata" + i + "_b"), color, Vector3.zero, new Vector3(0f, -l12, 0f), gp * 0.85f, gp * 0.6f);
                c.Elip(c.Hueso("pata" + i + "_c"), color, new Vector3(gp * 0.85f, gp * 0.75f, gp * 1.05f), new Vector3(0f, -l3 + gp * 0.75f, gp * 0.25f));
            }
        }

        // Unas largas y curvas en las manos.
        static void Unias(CuerpoAnimal c, FichaAnimal f, int color, float largo)
        {
            float H = f.Alto, l3 = f.P(0) * H * 1.18f * 0.17f;
            for (int i = 0; i < 2; i++)
            {
                var m = c.Hueso("pata" + i + "_c");
                for (int k = -1; k <= 1; k++)
                {
                    var a = new Vector3(k * H * 0.04f, -l3 + H * 0.05f, H * 0.07f);
                    var b = a + new Vector3(k * H * 0.008f, 0f, largo * 0.65f);
                    c.Tubo(m, color, a, b, H * 0.022f, H * 0.015f);
                    c.Tubo(m, color, b, new Vector3(b.x, -l3, b.z + largo * 0.35f), H * 0.015f, 0f);
                }
            }
        }

        // El pardo galopa pesado: menos cabeceo y arqueo del lomo (las patas cortas no alcanzan).
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (f.Id == "osos-01" && clip == SP.Vida.Clips.Correr) { p.Cabeceo *= 0.4f; p.Lomo *= 0.4f; }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "atrapar_salmon_en_el_aire":   // espera con la cabeza alta, se lanza de un tarascon y sacude el pez de lado a lado
                {
                    float u = Mathf.Repeat(t / 3.2f, 1f);
                    float espera = u < 0.3f ? Mathf.Sin(u / 0.3f * Mathf.PI) : 0f;
                    float tira = u >= 0.25f && u < 0.55f ? Mathf.Sin((u - 0.25f) / 0.3f * Mathf.PI) : 0f;
                    float sacude = u >= 0.5f ? Mathf.Sin((u - 0.5f) / 0.5f * Mathf.PI) : 0f;
                    float vaiven = Marchas.Seno(t * 1.25f) * sacude;
                    p.Cuello += -20f * espera + 8f * tira - 26f * sacude; p.Cabeza += -8f * espera - 14f * tira + 8f * sacude;
                    p.Boca += 40f * tira + 16f * sacude + 8f * espera;
                    p.Dz += 0.16f * tira - 0.05f * espera; p.Cabeceo += 7f * tira - 5f * sacude;
                    p.CabezaGiro += 36f * vaiven; p.CabezaAlabeo += 24f * vaiven; p.CuelloGiro += 16f * vaiven; p.Giro += -6f * vaiven;
                    p.AlzarPie(0, 0f, 0.3f * tira, 0.35f * tira); p.Orejas += 20f * sacude;
                    break;
                }
                case "romper_hielo_con_las_manos":   // se alza sobre las patas traseras y cae con las dos manos juntas
                {
                    float u = Mathf.Repeat(t / 3.2f, 1f);
                    float alza = u < 0.6f ? Mathf.SmoothStep(0f, 1f, u / 0.6f) : u < 0.78f ? Mathf.SmoothStep(1f, 0f, (u - 0.6f) / 0.18f) : 0f;
                    float choque = u >= 0.78f ? Mathf.Sin((u - 0.78f) / 0.22f * Mathf.PI) : 0f;
                    p.Cabeceo += -34f * alza + 12f * choque; p.Dy += 0.16f * alza - 0.1f * choque; p.Dz += -0.14f * alza + 0.06f * choque;
                    p.Cuello += 24f * alza + 20f * choque; p.Cabeza += 18f * alza + 8f * choque; p.Boca += 18f * alza;
                    p.AlzarPie(0, 0f, 0.75f * alza, 0.1f * alza); p.AlzarPie(1, 0f, 0.75f * alza, 0.1f * alza);
                    break;
                }
                case "masticar_bambu_sentado":   // sentado, sostiene la cana con las dos manos y mastica ladeando la cabeza
                {
                    float muerde = Marchas.Seno(t * 1.25f), lado = Marchas.Seno(t / 3.2f);
                    p.Cabeceo += -30f; p.Dy += -0.14f; p.Cuello += 24f; p.Cabeza += 12f + 7f * muerde;
                    p.CabezaAlabeo += 18f * lado; p.Boca += 14f + 14f * muerde;
                    p.AlzarPie(0, 0.22f, 0.85f + 0.09f * lado, 0.25f); p.AlzarPie(1, -0.22f, 0.85f - 0.09f * lado, 0.25f);
                    p.AlzarPie(2, -0.1f, 0f, 0.4f); p.AlzarPie(3, 0.1f, 0f, 0.4f);
                    p.Girar("pata0_c", -40f); p.Girar("pata1_c", -40f);
                    p.Girar("bambu", 0f, 0f, 9f * muerde);
                    break;
                }
                case "lamer_termitas_con_la_lengua":   // hocico en el tronco caido: la lengua entra y sale, la cabeza ladea
                {
                    float l = Marchas.Seno(t * 1.25f);
                    p.Cuello += 30f; p.Cabeza += 6f; p.CabezaGiro += 34f * Marchas.Seno(t / 3.2f); p.CabezaAlabeo += 22f * Marchas.Seno(t / 3.2f + 0.25f);
                    p.Boca += 16f + 5f * l;
                    p.Girar("lengua", 26f * Marchas.Seno(t * 1.25f + 0.25f), 18f * Marchas.Seno(t / 1.6f));
                    p.Girar("lengua2", 40f * l);
                    p.Desplazar("lengua", 0f, 0f, 0.14f * l);
                    p.AlzarPie(0, -0.05f, 0.24f, 0.22f); p.Girar("pata0_c", -30f + 12f * Marchas.Seno(t / 1.6f));
                    break;
                }
                case "escarbar_termitero_y_aspirar":   // rasca el nido con golpes amplios de las unas, se balancea y hunde el hocico a resoplidos
                {
                    float a = Marchas.Seno(t * 1.25f), sopla = Marchas.Seno(t / 1.6f);
                    float der = Mathf.Max(0f, a), izq = Mathf.Max(0f, -a);
                    p.Cuello += 26f + 28f * sopla; p.Cabeza += 6f - 20f * sopla; p.Dz += 0.12f * sopla; p.Lomo += 12f * sopla;
                    p.Boca += 10f + 12f * sopla; p.Giro += 14f * a; p.Alabeo += 10f * a; p.CabezaGiro += -34f * a; p.Dx += 0.08f * a;
                    p.AlzarPie(0, -0.25f * izq, 0.42f * izq, 0.3f * izq); p.AlzarPie(1, 0.25f * der, 0.42f * der, 0.3f * der);
                    p.Girar("pata0_c", -50f * izq); p.Girar("pata1_c", -50f * der);
                    p.Orejas += 22f * a; p.Cola += 20f + 20f * sopla;
                    break;
                }
                case "trepar_tronco_a_abrazos":   // se abraza al tronco, trepa de a manotazos alternados y se deja resbalar
                {
                    float sube = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f);
                    float a = Marchas.Seno(t * 1.25f), mira = Marchas.Seno(t / 3.2f);
                    p.Cabeceo += -18f - 40f * sube; p.Dy += 0.04f + 0.3f * sube; p.Dz += -0.14f * sube;
                    p.Alabeo += 13f * a; p.Giro += -13f * a; p.Cuello += 4f + 20f * sube; p.Cabeza += 6f + 22f * sube; p.CabezaGiro += 55f * mira;
                    p.AlzarPie(0, 0.22f, 0.55f + 0.6f * sube + 0.35f * a, 0.3f); p.AlzarPie(1, -0.22f, 0.55f + 0.6f * sube - 0.35f * a, 0.3f);
                    p.AlzarPie(2, -0.12f, 0.3f * Mathf.Max(0f, -a), 0.2f * sube); p.AlzarPie(3, 0.12f, 0.3f * Mathf.Max(0f, a), 0.2f * sube);
                    p.Girar("pata0_c", -30f - 25f * a); p.Girar("pata1_c", -30f + 25f * a);
                    break;
                }
            }
        }
    }
}
