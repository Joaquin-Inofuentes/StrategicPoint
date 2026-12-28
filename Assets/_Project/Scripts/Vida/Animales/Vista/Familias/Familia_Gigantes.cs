using UnityEngine;

namespace SP.Vida.Fauna
{
    // Elefantes, jirafa, rinocerontes, hipopótamo y okapi: piezas propias y un gesto de cada animal.
    [FamiliaVida("gigantes", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaGigantes : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var mandibula = c.Hueso("mandibula");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H;
            float ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            // patas en columna: se engrosan muslo y caña sin tocar el pie
            float columna = f.Id == "gigantes-01" || f.Id == "gigantes-02" ? 1.5f : f.Id == "gigantes-04" || f.Id == "gigantes-05" || f.Id == "gigantes-06" ? 1.35f : 0f;
            if (columna > 0f)
            {
                float g = f.Buscar("patas").NSeguro(0, 1f) * Mathf.Max(w * 0.17f, H * 0.035f) * columna;
                for (int i = 0; i < 4; i++)
                {
                    float largo = f.P(i < 2 ? 0 : 1) * H * 1.18f * 0.415f;
                    c.Tubo(c.Hueso("pata" + i + "_a"), 0, Vector3.zero, new Vector3(0f, -largo, 0f), g * 1.05f, g * 0.82f);
                    c.Tubo(c.Hueso("pata" + i + "_b"), 0, Vector3.zero, new Vector3(0f, -largo * 0.9f, 0f), g * 0.82f, g * 0.66f);
                }
            }
            switch (f.Id)
            {
                case "gigantes-01":   // africano: cruz y grupa altas (lomo hundido), ojos y mechón
                    c.Elip(tronco, 0, new Vector3(w * 0.34f, ry * 0.5f, l * 0.22f), new Vector3(0f, ry * 0.72f, l * 0.36f));
                    c.Elip(tronco, 0, new Vector3(w * 0.32f, ry * 0.4f, l * 0.2f), new Vector3(0f, ry * 0.68f, -l * 0.42f));
                    Ojos(c, cabeza, 1, d * 0.09f, new Vector3(d * 0.34f, d * 0.12f, d * 0.58f));
                    Mechon(c, f, 1, H * 0.035f);
                    break;
                case "gigantes-02":   // asiático: lomo convexo y dos cúpulas en la frente
                    c.Elip(tronco, 0, new Vector3(w * 0.44f, ry * 0.75f, l * 0.42f), new Vector3(0f, ry * 0.68f, -l * 0.04f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 0, new Vector3(d * 0.28f, d * 0.34f, d * 0.32f), new Vector3(s * d * 0.2f, d * 0.42f, d * 0.2f));
                    Ojos(c, cabeza, 1, d * 0.085f, new Vector3(d * 0.36f, d * 0.08f, d * 0.56f));
                    Mechon(c, f, 1, H * 0.035f);
                    break;
                case "gigantes-03":   // jirafa: parches en cuerpo, cuello y muslos
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i < 4; i++)
                            for (int j = 0; j < 2; j++)
                                c.Elip(tronco, 1, new Vector3(w * 0.07f, ry * 0.26f, l * 0.11f), new Vector3(s * w * 0.5f, ry * (0.3f - j * 0.62f), l * (0.45f - i * 0.3f - j * 0.08f)));
                        float largo = f.P(3) * H, r = ry * 0.55f;
                        for (int n = 1; n <= 2; n++)
                            for (int i = 0; i < 3; i++)
                                c.Elip(c.Hueso("cuello" + n), 1, new Vector3(r * 0.22f, r * (0.42f - n * 0.07f), largo * 0.065f),
                                    new Vector3(s * r * (0.86f - (n - 1) * 0.26f - i * 0.07f), i % 2 == 0 ? r * 0.2f : -r * 0.25f, largo * (0.08f + i * 0.15f)));
                    }
                    for (int i = 0; i < 4; i++)
                        c.Elip(c.Hueso("pata" + i + "_a"), 1, Vector3.one * H * 0.042f, new Vector3((i % 2 == 0 ? -1 : 1) * H * 0.02f, -H * 0.1f, 0f));
                    break;
                }
                case "gigantes-04":   // blanco: dos cuernos en fila y labio ancho cuadrado
                {
                    float z = d * 0.55f + f.P(4) * H * 0.6f;
                    c.Tubo(cabeza, 2, new Vector3(0f, d * 0.1f, z - d * 0.12f), new Vector3(0f, d * 1.25f, z + d * 0.22f), d * 0.17f, 0f);
                    c.Tubo(cabeza, 2, new Vector3(0f, d * 0.25f, d * 0.62f), new Vector3(0f, d * 0.82f, d * 0.64f), d * 0.13f, 0f);
                    c.Caja(cabeza, 1, new Vector3(d * 0.82f, d * 0.4f, d * 0.34f), new Vector3(0f, -d * 0.2f, z));
                    break;
                }
                case "gigantes-05":   // indio: un cuerno y corazas plegadas en paleta y anca
                {
                    float z = d * 0.55f + f.P(4) * H * 0.38f;
                    c.Tubo(cabeza, 2, new Vector3(0f, d * 0.05f, z), new Vector3(0f, d * 1.05f, z + d * 0.12f), d * 0.19f, 0f);
                    var pecho = c.Hueso("pecho"); var cadera = c.Hueso("cadera");
                    c.Elip(pecho, 0, new Vector3(w * 0.62f, ry * 1.14f, l * 0.15f), new Vector3(0f, 0f, -l * 0.04f));
                    c.Elip(cadera, 0, new Vector3(w * 0.6f, ry * 1.1f, l * 0.17f), new Vector3(0f, 0f, l * 0.03f));
                    c.Elip(tronco, 1, new Vector3(w * 0.5f, ry * 1.0f, l * 0.025f), new Vector3(0f, 0f, l * 0.2f));
                    c.Elip(tronco, 1, new Vector3(w * 0.48f, ry * 0.98f, l * 0.025f), new Vector3(0f, 0f, -l * 0.2f));
                    break;
                }
                case "gigantes-06":   // hipopótamo: morro enorme, ojos y narinas arriba, quijada con colmillos
                {
                    float z = d * 0.55f + f.P(4) * H * 0.35f;
                    c.Elip(cabeza, 0, new Vector3(d * 0.6f, d * 0.3f, d * 0.46f), new Vector3(0f, -d * 0.02f, z));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 0, Vector3.one * d * 0.13f, new Vector3(s * d * 0.3f, d * 0.4f, d * 0.28f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.05f, new Vector3(s * d * 0.34f, d * 0.44f, d * 0.4f));
                        c.Elip(cabeza, 0, Vector3.one * d * 0.11f, new Vector3(s * d * 0.3f, d * 0.26f, z + d * 0.26f));
                        c.Tubo(mandibula, 2, new Vector3(s * d * 0.3f, -d * 0.04f, z - d * 0.12f), new Vector3(s * d * 0.34f, d * 0.24f, z - d * 0.06f), d * 0.065f, d * 0.02f);
                    }
                    c.Elip(mandibula, 1, new Vector3(d * 0.52f, d * 0.17f, d * 0.6f), new Vector3(0f, -d * 0.1f, z - d * 0.42f));
                    break;
                }
                case "gigantes-07":   // okapi: rayas blancas en patas y ancas, y lengua larga
                {
                    float gp = f.Buscar("patas").NSeguro(0, 1f) * Mathf.Max(w * 0.17f, H * 0.035f);
                    for (int i = 0; i < 4; i++)
                    {
                        float largo = f.P(i < 2 ? 0 : 1) * H * 1.18f * 0.415f;
                        c.Tubo(c.Hueso("pata" + i + "_b"), 1, new Vector3(0f, -largo * 0.3f, 0f), new Vector3(0f, -largo, 0f), gp * 0.86f, gp * 0.66f);
                        for (int k = 0; k < 3; k++)
                            c.Tubo(c.Hueso("pata" + i + "_a"), 1, new Vector3(0f, -largo * (0.45f + k * 0.2f), 0f), new Vector3(0f, -largo * (0.53f + k * 0.2f), 0f), gp * 1.22f, gp * 1.18f);
                    }
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = 0; k < 3; k++)
                            c.Elip(c.Hueso("cadera"), 1, new Vector3(w * 0.04f, ry * 0.07f, l * (0.2f - k * 0.04f)), new Vector3(s * w * 0.47f, -ry * (0.05f + k * 0.28f), l * 0.02f));
                    var lengua = c.Hueso("lengua", cabeza, new Vector3(0f, -d * 0.2f, d * 0.55f + f.P(4) * H * 0.55f));
                    c.Tubo(lengua, 2, new Vector3(0f, 0f, -d * 0.3f), new Vector3(0f, 0f, d * 0.2f), d * 0.09f, d * 0.05f);
                    break;
                }
            }
        }

        static void Ojos(CuerpoAnimal c, Transform cabeza, int color, float r, Vector3 p)
        {
            for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, color, Vector3.one * r, new Vector3(s * p.x, p.y, p.z));
        }

        static void Mechon(CuerpoAnimal c, FichaAnimal f, int color, float r)
        {
            float len = f.P(5) * f.Alto / 4f;
            c.Elip(c.Hueso("cola4"), color, new Vector3(r, r, r * 2f), new Vector3(0f, 0f, -len));
        }

        // Ciclo suave 0..1..0 cada 'periodo' segundos.
        static float Vaiven(float t, float periodo) => 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / periodo);

        // Con el lomo largo y las patas cortas, la embestida cabecea menos para no despegar los pies.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip != SP.Vida.Clips.Atacar || f.Id == "gigantes-03" || f.Id == "gigantes-07") return;
            p.Cabeceo *= 0.3f; p.Dz *= 0.5f;
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "barritar_orejas_desplegadas":   // trompa en alto sobre la cabeza y orejas abiertas
                {
                    float k = Vaiven(t, 3.2f), a = Marchas.Seno(t * 1.25f);
                    p.Girar("trompa1", -105f * k); p.Girar("trompa2", -40f * k); p.Girar("trompa3", -35f * k); p.Girar("trompa4", -30f * k + 16f * a * k);
                    p.Girar("orejaI", 0f, 22f * k + 14f * a); p.Girar("orejaD", 0f, -22f * k - 14f * a);
                    p.Cuello += -18f * k; p.Cabeza += -16f * k; p.Boca += 28f * k; p.Cola += 25f * k;
                    break;
                }
                case "columpiar_trompa_balanceo":   // vaivén de lado a lado, trompa péndulo y patas que se turnan
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.625f - 0.2f);
                    p.Dx += 0.09f * a; p.Alabeo += 3f * a; p.CabezaGiro += 16f * a; p.CabezaAlabeo += -10f * a;
                    p.Girar("trompa1", 0f, 0f, 20f * b); p.Girar("trompa2", -6f, 0f, 16f * b); p.Girar("trompa3", -18f * Vaiven(t, 1.6f), 0f, 14f * b); p.Girar("trompa4", -36f * Vaiven(t, 1.6f));
                    p.ColaGiro += 28f * b;
                    p.AlzarPie(0, 0f, Mathf.Max(0f, a) * 0.18f, 0f); p.AlzarPie(1, 0f, Mathf.Max(0f, -a) * 0.18f, 0f);
                    break;
                }
                case "abrir_patas_para_beber":   // separa las manos, baja el cuello hasta el agua y vuelve
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1.6f * Vaiven(t, 3.2f))), trago = Marchas.Seno(t * 1.9f) * k * k;
                    p.AlzarPie(0, -0.34f * k, 0f, 0.12f * k); p.AlzarPie(1, 0.34f * k, 0f, 0.12f * k);
                    p.Dy += -0.14f * k; p.Cabeceo += 14f * k; p.Cuello += 122f * k; p.Cabeza += -62f * k + 9f * trago; p.Boca += 10f * k + 9f * trago; p.Orejas += 15f * trago;
                    break;
                }
                case "segar_pasto_a_ras":   // morro a ras del suelo que barre de lado a lado, avanzando una mano y luego la otra
                {
                    float a = Marchas.Seno(t * 0.625f), paso = Marchas.Seno(t * 0.625f + 0.25f);
                    p.Cuello += 30f; p.Cabeza += 6f; p.CuelloGiro += 34f * a; p.CabezaGiro += 16f * a; p.CabezaAlabeo += -12f * a; p.Boca += 9f + 9f * Marchas.Seno(t * 1.875f);
                    p.Girar("orejaI", 0f, 26f * Marchas.Seno(t * 1.25f)); p.Girar("orejaD", 0f, 26f * Marchas.Seno(t * 1.25f));
                    p.ColaGiro += 24f * Marchas.Seno(t * 0.9375f); p.Giro += 3f * a;
                    p.AlzarPie(0, 0f, Mathf.Max(0f, paso) * 0.14f, 0.1f * a); p.AlzarPie(1, 0f, Mathf.Max(0f, -paso) * 0.14f, -0.1f * a);
                    break;
                }
                case "cornear_hacia_lo_alto":   // agacha la testuz y lanza el cuerno hacia arriba, rascando con una mano
                {
                    float a = Marchas.Seno(t * 0.9375f), raspa = Marchas.Seno(t * 1.875f);
                    p.Cuello += 8f - 34f * a; p.Cabeza += 4f - 24f * a; p.Cabeceo += 4f * a; p.Dz += 0.07f * a; p.Boca += 8f + 8f * a;
                    p.Orejas += 30f * a; p.Cola += 40f + 14f * raspa;
                    p.AlzarPie(0, 0f, Mathf.Max(0f, raspa) * 0.12f, 0.14f * Marchas.Seno(t * 1.875f + 0.25f));
                    break;
                }
                case "bostezo_de_amenaza":   // fauces abiertas de par en par y cola que revolea
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1.5f * Vaiven(t, 3.2f)));
                    p.Boca += 85f * k; p.Cabeza += -34f * k; p.Cuello += -16f * k; p.Orejas += 35f * Marchas.Seno(t * 1.875f);
                    p.ColaGiro += 42f * Marchas.Seno(t * 1.5625f); p.Cola += 20f;
                    break;
                }
                case "lamerse_el_flanco":   // dobla el cuello hacia atrás y se lame la paleta con su lengua larga
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1.5f * Vaiven(t, 3.2f))), lame = Marchas.Seno(t * 1.875f) * k;
                    p.CuelloGiro += 125f * k; p.CabezaGiro += 45f * k; p.Cuello += 30f * k; p.Cabeza += 14f * k + 10f * lame; p.CabezaAlabeo += 18f * k;
                    p.Boca += 14f * k; p.Girar("lengua", 24f * lame); p.Desplazar("lengua", 0f, 0f, 0.1f * k + 0.05f * lame);
                    p.Orejas += 20f * lame; p.ColaGiro += 20f * Marchas.Seno(t * 0.9375f);
                    break;
                }
            }
        }
    }
}
