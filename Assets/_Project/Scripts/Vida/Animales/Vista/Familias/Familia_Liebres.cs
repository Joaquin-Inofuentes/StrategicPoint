using UnityEngine;

namespace SP.Vida.Fauna
{
    // Liebres, conejos y erizos.
    [FamiliaVida("liebres", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaLiebres : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            switch (f.Id)
            {
                case "liebres-01":   // ancas, pies largos, ojos saltones y puntas negras
                    Ancas(c, f, 0.14f, 0.34f); Ojos(c, cabeza, d, 0.12f); Puntas(c, f, d, 2);
                    Cola(c, H * 0.07f, 1);
                    break;
                case "liebres-02":   // cola de algodon
                    Ancas(c, f, 0.17f, 0.34f); Ojos(c, cabeza, d, 0.10f);
                    Cola(c, H * 0.14f, 1);
                    c.Elip(tronco, 0, new Vector3(w * 0.42f, ry * 0.85f, l * 0.36f), new Vector3(0f, ry * 0.35f, -l * 0.28f));
                    break;
                case "liebres-03":   // flaca, orejas enormes con borde negro, cola oscura arriba
                    Ancas(c, f, 0.12f, 0.40f); Ojos(c, cabeza, d, 0.13f); Puntas(c, f, d, 2);
                    Cola(c, H * 0.07f, 2);
                    break;
                case "liebres-04":   // lana: melena, mejillas, patas peludas y penachos
                {
                    Ancas(c, f, 0.14f, 0.30f); Ojos(c, cabeza, d, 0.09f);
                    Cola(c, H * 0.16f, 0);
                    c.Elip(tronco, 0, new Vector3(w * 0.66f, ry * 1.2f, l * 0.55f), new Vector3(0f, ry * 0.25f, -l * 0.12f));
                    c.Elip(c.Hueso("pecho"), 0, new Vector3(w * 0.42f, ry * 0.8f, l * 0.25f), new Vector3(0f, -ry * 0.25f, l * 0.08f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 0, new Vector3(d * 0.36f, d * 0.3f, d * 0.3f), new Vector3(s * d * 0.38f, -d * 0.18f, d * 0.2f));
                    c.Elip(cabeza, 0, new Vector3(d * 0.3f, d * 0.24f, d * 0.26f), new Vector3(0f, d * 0.4f, d * 0.1f));
                    float t = f.Buscar("orejas").N(1, 0.6f) * d;
                    for (int i = 0; i < 2; i++)
                    {
                        var o = c.Hueso(i == 0 ? "orejaI" : "orejaD"); float s = i == 0 ? -1f : 1f;
                        c.Elip(o, 0, new Vector3(t * 0.28f, t * 0.45f, t * 0.22f), new Vector3(s * t * 0.2f, t * 1.55f, 0f));
                    }
                    for (int i = 0; i < 4; i++) c.Elip(c.Hueso("pata" + i + "_c"), 0, Vector3.one * H * 0.09f, new Vector3(0f, -H * 0.02f, H * 0.02f));
                    break;
                }
                case "liebres-05":   // manto de puas largas que tapa todo
                    Puas(c, tronco, w, ry, l, new Vector3(0.66f, 1.3f, 0.64f), w * 0.34f, 7, 7, 112f);
                    break;
                case "liebres-06":   // puas cortas solo en el lomo trasero
                    Puas(c, tronco, w, ry, l, new Vector3(0.56f, 1.15f, 0.48f), w * 0.2f, 6, 6, 80f);
                    Ojos(c, cabeza, d, 0.11f);
                    break;
            }
        }

        // muslo abultado y pie trasero largo, apoyado hacia adelante
        static void Ancas(CuerpoAnimal c, FichaAnimal f, float muslo, float pie)
        {
            float H = f.Alto, m = muslo * H, largo = pie * H, l3 = f.P(1) * H * 1.18f * 0.17f;
            float gp = Mathf.Max(f.P(6) * H * 0.17f, H * 0.035f);
            for (int i = 2; i < 4; i++)
            {
                float s = i == 2 ? -1f : 1f;
                c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(m * 0.62f, m * 1.35f, m), new Vector3(s * gp * 0.3f, -m * 0.45f, m * 0.15f));
                c.Elip(c.Hueso("pata" + i + "_c"), 0, new Vector3(gp * 0.85f, gp * 0.6f, largo * 0.5f), new Vector3(0f, -l3 + gp * 0.7f, largo * 0.32f), new Vector3(20f, 0f, 0f));
            }
        }

        static void Ojos(CuerpoAnimal c, Transform cabeza, float d, float r)
        {
            for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, new Vector3(d * r * 0.6f, d * r, d * r), new Vector3(s * d * 0.43f, d * 0.12f, d * 0.3f));
        }

        static void Puntas(CuerpoAnimal c, FichaAnimal f, float d, int color)
        {
            float t = f.Buscar("orejas").N(1, 0.6f) * d;
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                c.Elip(c.Hueso(i == 0 ? "orejaI" : "orejaD"), color, new Vector3(t * 0.16f, t * 0.24f, t * 0.12f), new Vector3(s * t * 0.19f, t * 1.42f, 0f));
            }
        }

        static void Cola(CuerpoAnimal c, float r, int color) =>
            c.Elip(c.Hueso("cola3"), color, new Vector3(r, r, r * 1.1f), Vector3.zero);

        // cupula de puas: 'filas' a lo largo del lomo, 'porFila' de flanco a flanco
        static void Puas(CuerpoAnimal c, Transform tronco, float w, float ry, float l, Vector3 k, float largo, int filas, int porFila, float arco)
        {
            var centro = new Vector3(0f, ry * 0.2f, -l * 0.1f);
            var radio = new Vector3(w * k.x, ry * k.y, l * k.z);
            c.Elip(tronco, 1, radio, centro);
            for (int j = 0; j < filas; j++)
            {
                float z = Mathf.Lerp(0.6f, -0.92f, (float)j / (filas - 1)), corte = Mathf.Sqrt(1f - z * z);
                for (int i = 0; i < porFila; i++)
                {
                    float g = Mathf.Lerp(-arco, arco, (i + (j % 2) * 0.5f) / (porFila - 0.5f)) * Mathf.Deg2Rad;
                    var u = new Vector3(Mathf.Sin(g) * corte, Mathf.Cos(g) * corte, z);
                    var p = centro + Vector3.Scale(u, radio) * 0.92f;
                    var dir = (u + new Vector3(0f, 0f, -0.55f)).normalized;
                    c.Tubo(tronco, (i + j) % 3 == 0 ? 0 : 1, p, p + dir * largo, w * 0.075f, 0f);
                }
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            const float Vuelta = 3.2f;
            switch (clip)
            {
                case "boxear_de_pie":   // medio erguida, brinca de lado a lado y suelta golpes alternos
                {
                    float a = Marchas.Seno(t * 1.25f), b = Marchas.Seno(t * 0.625f);
                    p.Cabeceo += -28f; p.Dy += 0.1f + 0.14f * Mathf.Abs(a); p.Dz += -0.08f + 0.1f * a; p.Dx += 0.12f * b; p.Giro += 26f * b; p.Alabeo += 9f * a;
                    p.Cuello += 16f; p.Cabeza += 14f - 10f * a; p.CabezaGiro += -24f * b; p.Orejas += 25f + 25f * a;
                    p.AlzarPie(0, 0f, 0.4f + 0.07f * a, 0.4f + 0.11f * a); p.AlzarPie(1, 0f, 0.4f - 0.07f * a, 0.4f - 0.11f * a);
                    break;
                }
                case "tamborilear_alarma":   // golpea el suelo con las dos traseras y levanta la cola blanca
                {
                    float s = Mathf.Max(0f, Marchas.Seno(t * 1.25f)), golpe = s * s;
                    p.Cabeceo += 6f + 11f * golpe; p.Dy += 0.04f + 0.1f * golpe; p.Cuello += -22f; p.Cabeza += 6f;
                    p.Orejas += -20f; p.Cola += 25f + 30f * golpe; p.CabezaGiro += 24f * Marchas.Seno(t / Vuelta);
                    p.AlzarPie(2, 0f, 0.42f * golpe, -0.22f * golpe); p.AlzarPie(3, 0f, 0.42f * golpe, -0.22f * golpe);
                    break;
                }
                case "sondear_con_orejas":   // quieta y erguida: cada oreja gira por su cuenta
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.9375f + 0.2f);
                    p.Cuello += -20f; p.Cabeza += 12f; p.CabezaGiro += 30f * Marchas.Seno(t / Vuelta + 0.25f); p.Dy += 0.05f;
                    p.Girar("orejaI", 30f * a, 45f * b, -28f - 22f * a);
                    p.Girar("orejaD", -30f * b, -45f * a, 28f - 22f * b);
                    break;
                }
                case "atusarse_la_oreja":   // sentado, se baja una oreja con las manos y la peina
                {
                    float a = Marchas.Seno(t * 1.25f), k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / Vuelta);
                    p.Cabeceo += -18f; p.Dy += 0.1f; p.Alabeo += 10f; p.Cuello += 20f + 8f * a; p.Cabeza += 24f + 9f * a;
                    p.CabezaAlabeo += 20f; p.CabezaGiro += 14f;
                    p.Girar("orejaD", 55f + 40f * k, 0f, -25f); p.Girar("orejaI", -8f * a, 0f, -10f);
                    p.AlzarPie(0, 0.08f, 0.5f + 0.09f * a, 0.45f); p.AlzarPie(1, -0.08f, 0.5f - 0.07f * a, 0.45f);
                    break;
                }
                case "hacerse_bola":   // mete la cara y las patas bajo las puas y vuelve a asomar
                {
                    float k = Mathf.Clamp01(0.8f - Mathf.Cos(t * Mathf.PI * 2f / Vuelta) * 0.9f);
                    k = k * k * (3f - 2f * k);
                    p.Dy += -0.3f * k; p.Lomo += 24f * k; p.Cuello += 78f * k; p.Cabeza += 62f * k; p.Cabeceo += 8f * k;
                    p.Cola += -30f * k; p.Orejas += 40f * k; p.Alabeo += 5f * k * Marchas.Seno(t * 1.25f);
                    break;
                }
                case "rascarse_el_costado":   // una pata trasera raspa rapido, cabeza ladeada hacia ella
                {
                    float a = Marchas.Seno(t * 1.5625f);
                    p.Alabeo += -15f; p.Giro += 12f; p.CuelloGiro += 34f; p.CabezaAlabeo += -30f + 6f * a; p.CabezaGiro += 22f;
                    p.Dy += -0.06f; p.Orejas += 20f + 16f * a; p.Boca += 10f + 8f * a;
                    p.AlzarPie(3, 0.3f, 0.4f + 0.07f * a, 0.45f + 0.16f * a);
                    break;
                }
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // al correr las liebres llevan las orejas echadas sobre el lomo
            if (clip != SP.Vida.Clips.Correr || f.Marcha != "salto") return;
            p.Orejas += 25f;
            // patas delanteras cortas: brinco mas rasante para que no den tirones
            p.Dy *= 0.35f; p.Cabeceo *= 0.35f; p.Lomo *= 0.3f;
            for (int i = 0; i < 2; i++) p.Pie[i] = new Vector3(p.Pie[i].x, p.Pie[i].y * 0.3f, p.Pie[i].z * 0.93f);
        }
    }
}
