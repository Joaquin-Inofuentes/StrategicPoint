using UnityEngine;

namespace SP.Vida.Fauna
{
    // Cerdos, pecaries y tapires.
    [FamiliaVida("cerdos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaCerdos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho"); var cadera = c.Hueso("cadera");
            float H = f.Alto, L = f.P(2) * H, W = f.P(6) * H, ry = W * 0.55f, cab = f.P(4) * H, d = cab * 0.62f;
            var hoc = f.Buscar("hocico");
            float punta = d * 0.55f + cab * hoc.NSeguro(0, 0.45f), grosor = d * hoc.NSeguro(1, 0.28f);

            // jeta en disco con dos ollares (los cerdos; el tapir lleva trompa)
            if (f.Id != "cerdos-06")
            {
                c.Tubo(cabeza, 1, new Vector3(0f, -d * 0.16f, punta - d * 0.05f), new Vector3(0f, -d * 0.16f, punta + d * 0.1f), grosor * 0.8f, grosor * 0.9f);
                for (int s = -1; s <= 1; s += 2)
                    c.Elip(cabeza, f.Id == "cerdos-02" ? 2 : 0, Vector3.one * grosor * 0.2f, new Vector3(s * grosor * 0.35f, -d * 0.16f, punta + d * 0.11f));
            }

            switch (f.Id)
            {
                case "cerdos-01":   // jabali: cerdas erizadas sobre la cruz
                    c.Lamina(tronco, 1, W * 0.1f, new Vector3(0f, ry * 0.6f, L * 0.5f), new Vector3(0f, ry * 1.75f, L * 0.3f), new Vector3(0f, ry * 1.35f, -L * 0.05f), new Vector3(0f, ry * 0.6f, -L * 0.25f));
                    break;
                case "cerdos-03":   // facoquero: cara ancha, verrugas y colmillos enormes en media luna
                    c.Elip(cabeza, 0, new Vector3(d * 0.62f, d * 0.34f, d * 0.4f), new Vector3(0f, -d * 0.02f, d * 0.45f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(cabeza, 1, new Vector3(s * d * 0.45f, d * 0.02f, d * 0.4f), new Vector3(s * d * 1.02f, d * 0.08f, d * 0.35f), d * 0.17f, d * 0.04f);
                        c.Tubo(cabeza, 1, new Vector3(s * d * 0.3f, -d * 0.05f, d * 0.85f), new Vector3(s * d * 0.66f, -d * 0.03f, d * 0.85f), d * 0.11f, d * 0.02f);
                        Colmillo(c, cabeza, s, d * 0.13f,
                            new Vector3(d * 0.2f, -d * 0.28f, punta - d * 0.25f), new Vector3(d * 0.68f, -d * 0.4f, punta - d * 0.1f),
                            new Vector3(d * 0.95f, -d * 0.08f, punta - d * 0.15f), new Vector3(d * 0.82f, d * 0.38f, punta - d * 0.3f));
                    }
                    break;
                case "cerdos-04":   // babirusa: los colmillos de arriba atraviesan el hocico y vuelven a la frente
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Colmillo(c, cabeza, s, d * 0.12f,
                            new Vector3(d * 0.14f, -d * 0.1f, punta - d * 0.35f), new Vector3(d * 0.28f, d * 0.75f, punta - d * 0.2f),
                            new Vector3(d * 0.42f, d * 1.3f, punta - d * 0.65f), new Vector3(d * 0.46f, d * 1.2f, d * 0.35f), new Vector3(d * 0.45f, d * 0.75f, d * 0.3f));
                        Colmillo(c, cabeza, s, d * 0.09f,
                            new Vector3(d * 0.22f, -d * 0.3f, punta - d * 0.15f), new Vector3(d * 0.42f, d * 0.2f, punta + d * 0.02f), new Vector3(d * 0.48f, d * 0.6f, punta - d * 0.3f));
                    }
                    c.Elip(tronco, 0, new Vector3(W * 0.46f, ry * 0.8f, L * 0.3f), new Vector3(0f, ry * 0.4f, -L * 0.08f));   // lomo arqueado
                    break;
                case "cerdos-05":   // pecari: collar claro y cerdas que se erizan
                {
                    var cuello = c.Hueso("cuello1");
                    float largo = f.P(3) * H;
                    c.Tubo(cuello, 2, new Vector3(0f, 0f, largo * 0.05f), new Vector3(0f, 0f, largo * 0.45f), ry * 0.95f, ry * 0.84f);
                    var cerdas = c.Hueso("cerdas", tronco, new Vector3(0f, ry * 0.65f, 0f));
                    for (int i = 0; i < 6; i++)
                    {
                        float z = L * (0.45f - i * 0.16f);
                        c.Lamina(cerdas, 0, W * 0.1f, new Vector3(0f, 0f, z + L * 0.09f), new Vector3(0f, ry * (0.95f - i * 0.07f), z - L * 0.08f), new Vector3(0f, 0f, z - L * 0.08f));
                    }
                    break;
                }
                case "cerdos-06":   // tapir malayo: silla blanca y cara negra
                    c.Elip(tronco, 1, new Vector3(W * 0.56f, ry * 1.1f, L * 0.3f), new Vector3(0f, 0f, -L * 0.14f));
                    c.Elip(cadera, 1, new Vector3(W * 0.555f, ry * 1.08f, L * 0.25f), new Vector3(0f, 0f, L * 0.12f));
                    c.Elip(cadera, 0, new Vector3(W * 0.42f, ry * 0.8f, L * 0.1f), new Vector3(0f, -ry * 0.05f, -L * 0.14f));
                    c.Elip(cabeza, 0, new Vector3(d * 0.34f, d * 0.34f, d * 0.4f), new Vector3(0f, -d * 0.12f, d * 0.52f));
                    for (int i = 0; i < 2; i++)
                    {
                        var o = c.Hueso(i == 0 ? "orejaI" : "orejaD");
                        float t = 0.55f * d;
                        c.Elip(o, 1, Vector3.one * t * 0.18f, new Vector3((i == 0 ? -1f : 1f) * t * 0.1f, t * 0.72f, 0f));
                    }
                    break;
            }
        }

        // Cadena de conos que se afina; x se refleja segun el lado.
        static void Colmillo(CuerpoAnimal c, Transform h, int s, float r, params Vector3[] p)
        {
            for (int i = 0; i + 1 < p.Length; i++)
                c.Tubo(h, 2, new Vector3(s * p[i].x, p[i].y, p[i].z), new Vector3(s * p[i + 1].x, p[i + 1].y, p[i + 1].z),
                    r * (1f - 0.8f * i / (p.Length - 1)), i + 2 == p.Length ? 0f : r * (1f - 0.8f * (i + 1) / (p.Length - 1)));
        }

        // El facoquero corre con la cola tiesa como antena.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (f.Id == "cerdos-03" && clip == SP.Vida.Clips.Correr) p.Cola += 130f;
            // el cerdo, largo y de patas cortas, cabecea menos al atacar (si no, despega las patas)
            if (f.Id == "cerdos-02" && clip == SP.Vida.Clips.Atacar) { p.Cabeceo *= 0.4f; p.Dz *= 0.7f; }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "hozar_raices":   // jeta clavada en la tierra: paletadas cortas hacia arriba mientras barre de lado a lado
                {
                    float a = Marchas.Seno(t * 1.5625f), lado = Marchas.Seno(t * 0.625f);
                    p.Cuello += 36f + 16f * a; p.Cabeza += 6f - 30f * a; p.CabezaGiro += 30f * lado; p.CuelloGiro += 26f * lado; p.CabezaAlabeo += 18f * Marchas.Seno(t * 0.625f + 0.25f);
                    p.Cabeceo += 6f; p.Giro += -10f * lado; p.Dz += 0.1f * Marchas.Seno(t * 1.5625f + 0.25f); p.Boca += 8f + 8f * Marchas.Seno(t * 1.875f);
                    p.Cola += 25f; p.ColaGiro += 30f * Marchas.Seno(t * 1.875f); p.Orejas += 14f * a; break;
                }
                case "revolcarse_en_barro":   // echado, rueda de un flanco al otro pataleando
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.Dy += -0.55f; p.Alabeo += 18f * a; p.Dx += -0.06f * a; p.Cuello += 16f; p.CabezaAlabeo += 18f * Marchas.Seno(t * 0.625f - 0.15f);
                    p.Boca += 10f + 9f * Marchas.Seno(t * 1.25f); p.ColaGiro += 30f * Marchas.Seno(t * 1.25f); p.Orejas += 15f * a;
                    for (int i = 0; i < 4; i++)
                        p.AlzarPie(i, (i % 2 == 0 ? -0.2f : 0.2f) - 0.06f * a, 0.2f + 0.08f * Marchas.Seno(t * 1.25f + i * 0.27f), (i < 2 ? 0.22f : -0.22f) + 0.07f * Marchas.Seno(t * 1.25f + i * 0.4f));
                    break;
                }
                case "arrodillarse_a_pastar":   // hincado sobre las munecas, grupa y cola en alto
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.Cabeceo += 19f; p.Dy += -0.2f; p.Cuello += 26f; p.Cabeza += -6f + 7f * Marchas.Seno(t * 1.5625f); p.CabezaGiro += 30f * a;
                    p.Boca += 10f + 10f * Marchas.Seno(t * 1.5625f); p.Cola += 120f + 14f * Marchas.Seno(t * 1.25f); p.Orejas += 22f * Marchas.Seno(t * 0.9375f);
                    p.AlzarPie(0, 0f, 0.04f, -0.5f); p.AlzarPie(1, 0f, 0.04f, -0.5f); break;
                }
                case "arar_el_fango":   // pecho al suelo, avanza y retrocede empujando con las traseras
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 1.25f);
                    p.Cabeceo += 15f; p.Dy += -0.3f; p.Dz += 0.2f * a; p.Cuello += 30f + 8f * a; p.Cabeza += -26f + 10f * a; p.CabezaAlabeo += 16f * b;
                    p.Cola += 45f; p.ColaOnda += 25f; p.ColaFase = t * 1.25f; p.Lomo += 8f * a;
                    p.AlzarPie(0, 0f, 0.05f, -0.35f); p.AlzarPie(1, 0f, 0.05f, -0.35f);
                    p.AlzarPie(2, 0f, 0.18f * Mathf.Max(0f, b), -0.15f * a); p.AlzarPie(3, 0f, 0.18f * Mathf.Max(0f, -b), -0.15f * a); break;
                }
                case "castanetear_colmillos":   // entrechoca los colmillos, eriza las cerdas y patea
                {
                    float a = Marchas.Seno(t * 1.875f);
                    p.Boca += 18f + 18f * a; p.Cuello += -8f; p.Cabeza += -18f + 7f * Marchas.Seno(t * 1.875f + 0.25f); p.Giro += 9f * Marchas.Seno(t * 0.625f);
                    p.Orejas += 30f + 10f * a; p.Lomo += 7f;
                    p.Desplazar("cerdas", 0f, 0.08f + 0.04f * Marchas.Seno(t * 1.25f), 0f); p.Girar("cerdas", 5f * a);
                    p.AlzarPie(1, 0f, 0.35f * Mathf.Max(0f, Marchas.Seno(t * 1.25f)), 0.1f); break;
                }
                case "husmear_con_trompa":   // estira el cuello, sube y baja la trompa buscando olores (mueca de flehmen)
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 0.625f);
                    p.Cuello += 8f - 36f * k; p.Cabeza += -24f * k; p.CabezaAlabeo += 15f * Marchas.Seno(t * 0.9375f); p.CabezaGiro += 26f * Marchas.Seno(t * 0.3125f + 0.25f);
                    for (int i = 0; i < 4; i++) p.Girar(Nombres.De("trompa", i + 1), -4f - 36f * k + 12f * Marchas.Seno(t * 1.25f - i * 0.18f), 14f * Marchas.Seno(t * 0.9375f - i * 0.12f));
                    p.Boca += 16f * k; p.Orejas += 24f * Marchas.Seno(t * 1.25f); p.Dz += 0.08f * k;
                    p.AlzarPie(0, 0f, 0.22f * k, 0.12f * k); break;
                }
            }
        }
    }
}
