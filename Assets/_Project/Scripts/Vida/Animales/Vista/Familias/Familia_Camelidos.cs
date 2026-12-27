using UnityEngine;

namespace SP.Vida.Fauna
{
    // Camelidos: jorobas, cuello en S, lana, orejas de banana y pechera; cada especie con su gesto.
    [FamiliaVida("camelidos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaCamelidos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            Transform cabeza = c.Hueso("cabeza"), tronco = c.Hueso("tronco"), c1 = c.Hueso("cuello1"), c2 = c.Hueso("cuello2");
            float H = f.Alto, d = f.P(4) * H * 0.62f, W = f.P(6) * H, L = f.P(2) * H, q = f.P(3) * H, ry = W * 0.55f;
            switch (f.Id)
            {
                case "camelidos-01":   // una joroba alta al medio y cuello que baja y vuelve a subir
                    CuelloEnS(c, -5f, 68f);
                    Joroba(c, "joroba1", 0f, ry * 0.6f, W * 0.55f, H * 0.27f, L * 0.36f);
                    c.Elip(cabeza, 1, new Vector3(d * 0.3f, d * 0.16f, d * 0.3f), new Vector3(0f, -d * 0.3f, d * 1.05f));   // belfo colgante
                    break;
                case "camelidos-02":   // dos jorobas, barba de lana y polainas
                    CuelloEnS(c, -8f, 66f);
                    Joroba(c, "joroba1", L * 0.27f, ry * 0.6f, W * 0.34f, H * 0.34f, L * 0.18f);
                    Joroba(c, "joroba2", -L * 0.27f, ry * 0.55f, W * 0.34f, H * 0.34f, L * 0.18f);
                    for (int i = 0; i < 4; i++)
                    {
                        float z = q * (0.08f + 0.13f * i);
                        c.Tubo(c1, 1, new Vector3(0f, -W * 0.12f, z), new Vector3(0f, -W * 0.62f, z - W * 0.08f), W * 0.14f, 0f);
                    }
                    c.Elip(c2, 1, new Vector3(W * 0.2f, W * 0.3f, q * 0.3f), new Vector3(0f, -W * 0.12f, q * 0.22f));
                    c.Elip(cabeza, 1, new Vector3(d * 0.4f, d * 0.28f, d * 0.4f), new Vector3(0f, d * 0.4f, 0f));
                    for (int i = 0; i < 2; i++) c.Elip(c.Hueso("pata" + i + "_a"), 1, new Vector3(W * 0.2f, H * 0.11f, W * 0.22f), new Vector3(0f, -H * 0.11f, 0f));
                    break;
                case "camelidos-03":   // orejas de banana y manta de lana
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var o = c.Hueso(i == 0 ? "orejaI" : "orejaD", cabeza, new Vector3(s * d * 0.3f, d * 0.34f, -d * 0.1f));
                        var a = new Vector3(s * d * 0.3f, d * 0.6f, -d * 0.05f); var b = new Vector3(s * d * 0.08f, d * 1.25f, -d * 0.02f);
                        c.Tubo(o, 0, Vector3.zero, a, d * 0.13f, d * 0.17f);
                        c.Tubo(o, 1, a, b, d * 0.17f, 0f);
                    }
                    c.Elip(tronco, 1, new Vector3(W * 0.6f, ry * 0.75f, L * 0.27f), new Vector3(0f, ry * 0.45f, -L * 0.12f));
                    break;
                case "camelidos-04":   // vellon en nubes, copete y patas lanudas
                    for (int i = 0; i < 3; i++)
                        c.Elip(tronco, 0, new Vector3(W * 0.62f, ry * 1.2f, L * 0.27f), new Vector3(0f, ry * 0.2f, L * (0.36f - 0.36f * i)));
                    c.Elip(c1, 0, new Vector3(W * 0.33f, W * 0.33f, q * 0.34f), new Vector3(0f, 0f, q * 0.25f));
                    c.Elip(c2, 0, new Vector3(W * 0.28f, W * 0.28f, q * 0.3f), new Vector3(0f, 0f, q * 0.25f));
                    c.Elip(cabeza, 1, new Vector3(d * 0.6f, d * 0.5f, d * 0.55f), new Vector3(0f, d * 0.55f, d * 0.25f));
                    for (int i = 0; i < 4; i++) c.Elip(c.Hueso("pata" + i + "_b"), 0, new Vector3(W * 0.17f, H * 0.12f, W * 0.17f), new Vector3(0f, -H * 0.08f, 0f));
                    break;
                case "camelidos-05":   // cara gris, panza y garganta blancas
                    c.Elip(cabeza, 2, new Vector3(d * 0.47f, d * 0.34f, d * 0.4f), new Vector3(0f, d * 0.04f, d * 0.45f));
                    c.Elip(tronco, 1, new Vector3(W * 0.46f, ry * 0.55f, L * 0.42f), new Vector3(0f, -ry * 0.6f, 0f));
                    c.Tubo(c1, 1, new Vector3(0f, -W * 0.2f, 0f), new Vector3(0f, -W * 0.13f, q * 0.52f), W * 0.2f, W * 0.13f);
                    break;
                case "camelidos-06":   // pechera de mechones largos
                    for (int i = -2; i <= 2; i++)
                    {
                        var raiz = new Vector3(i * W * 0.17f, -ry * 0.1f, L * 0.5f);
                        c.Tubo(c.Hueso("pecho"), 1, new Vector3(raiz.x, raiz.y, 0f), new Vector3(raiz.x * 1.25f, -ry - H * (0.24f - 0.03f * Mathf.Abs(i)), W * 0.35f), W * 0.2f, 0f);
                    }
                    c.Tubo(c1, 1, new Vector3(0f, -W * 0.14f, 0f), new Vector3(0f, -W * 0.1f, q * 0.5f), W * 0.19f, W * 0.1f);
                    break;
            }
        }

        // Cambia la pose de reposo del cuello: angulo de la base y del tramo alto (grados sobre la horizontal); la cabeza queda nivelada.
        static void CuelloEnS(CuerpoAnimal c, float abajo, float arriba)
        {
            c.Hueso("cuello1").localRotation = Quaternion.Euler(-abajo, 0f, 0f);
            c.Hueso("cuello2").localRotation = Quaternion.Euler(abajo - arriba, 0f, 0f);
            c.Hueso("cabeza").localRotation = Quaternion.Euler(arriba, 0f, 0f);
        }

        static void Joroba(CuerpoAnimal c, string nombre, float z, float y, float ancho, float alto, float largo)
        {
            var h = c.Hueso(nombre, c.Hueso("tronco"), new Vector3(0f, y, z));
            c.Elip(h, 0, new Vector3(ancho, alto * 0.62f, largo * 1.15f), new Vector3(0f, alto * 0.2f, 0f));
            c.Tubo(h, 0, new Vector3(0f, alto * 0.3f, 0f), new Vector3(0f, alto * 0.88f, -largo * 0.1f), Mathf.Min(ancho, largo) * 0.95f, ancho * 0.42f);
            c.Elip(h, 1, new Vector3(ancho * 0.46f, alto * 0.18f, largo * 0.46f), new Vector3(0f, alto * 0.88f, -largo * 0.1f));
        }

        // Campana suave 0..1..0 entre a y b.
        static float Campana(float u, float a, float b)
        {
            if (u <= a || u >= b) return 0f;
            float s = Mathf.Sin((u - a) / (b - a) * Mathf.PI); return s * s;
        }

        static float Suave(float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(x));

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "barracar_de_rodillas":   // primero dobla las de adelante, despues las de atras; se levanta al reves
                {
                    float u = Mathf.Repeat(t / 3.2f, 1f);
                    float del = Suave(u / 0.28f) * Suave((1f - u) / 0.25f), tras = Suave((u - 0.2f) / 0.28f) * Suave((0.88f - u) / 0.25f);
                    p.Cabeceo += 17f * (del - tras); p.Dy += -0.17f * (del + tras);
                    p.Cuello += -24f * del + 14f * tras; p.Cabeza += 14f * del; p.Cola += 25f * tras;
                    p.Boca += 9f * tras * (1f + Marchas.Seno(t * 1.25f)); break;
                }
                case "bramar_contra_la_ventisca":   // cuello alto que barre de lado a lado, jorobas que tiemblan
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.Cuello += -26f; p.CuelloGiro += 32f * a; p.CabezaGiro += 18f * Marchas.Seno(t * 0.625f - 0.2f); p.Cabeza += -18f - 10f * a * a;
                    p.Boca += 16f + 18f * Marchas.Seno(t * 1.25f); p.Cola += 20f; p.ColaGiro += 35f * Marchas.Seno(t * 0.9375f); p.Alabeo += 4f * a;
                    p.Girar("joroba1", 0f, 0f, 11f * Marchas.Seno(t * 1.875f)); p.Girar("joroba2", 0f, 0f, -11f * Marchas.Seno(t * 1.875f)); break;
                }
                case "escupir_con_orejas_gachas":   // carga la cabeza atras, orejas pegadas, y dispara
                {
                    float u = Mathf.Repeat(t / 1.6f, 1f);
                    float carga = Campana(u, 0f, 0.68f), tiro = Campana(u, 0.55f, 0.92f);
                    p.Cuello += -24f * carga + 32f * tiro; p.Cabeza += -30f * carga + 6f * tiro; p.Boca += 34f * tiro;
                    p.Orejas += 75f * Mathf.Max(carga, tiro); p.Dz += -0.08f * carga + 0.12f * tiro; p.Cola += 45f * carga;
                    p.Cabeceo += -6f * carga + 5f * tiro; break;
                }
                case "revolcarse_en_polvo":   // echada, gira sobre el lomo pataleando
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.Dy += -0.3f; p.Alabeo += 36f * a; p.Cuello += 18f; p.CuelloGiro += -22f * a; p.CabezaAlabeo += 24f * Marchas.Seno(t * 0.625f - 0.15f);
                    p.Cola += 30f * Marchas.Seno(t * 1.25f);
                    for (int i = 0; i < 4; i++)
                    {
                        float k = Marchas.Seno(t * 1.25f + i * 0.27f);
                        p.AlzarPie(i, (i % 2 == 0 ? -0.34f : 0.34f) + 0.14f * a, 0.1f + 0.08f * k, (i < 2 ? 0.34f : -0.34f) + 0.14f * k);
                    }
                    break;
                }
                case "forcejear_con_el_cuello":   // duelo de cuellos: golpes laterales bajos y mordiscos a las manos
                {
                    float a = Marchas.Seno(t * 0.9375f), b = Marchas.Seno(t * 1.875f);
                    p.Cuello += 30f + 22f * b; p.CuelloGiro += 42f * a; p.CabezaGiro += 22f * Marchas.Seno(t * 0.9375f + 0.22f); p.CabezaAlabeo += 18f * a;
                    p.Giro += 10f * Marchas.Seno(t * 0.9375f - 0.18f); p.Boca += 16f + 14f * b; p.Orejas += 45f; p.Cola += 35f;
                    p.AlzarPie(0, 0f, 0.14f * Mathf.Max(0f, a), 0f); p.AlzarPie(1, 0f, 0.14f * Mathf.Max(0f, -a), 0f); break;
                }
                case "zapatear_de_centinela":   // cuello estirado, mira a un lado y a otro y golpea el suelo con la mano
                {
                    float mira = Mathf.Clamp(1.7f * Marchas.Seno(t * 0.3125f), -1f, 1f);
                    float golpe = Mathf.Max(0f, Marchas.Seno(t * 1.25f));
                    p.Cuello += -16f + 5f * golpe; p.CuelloGiro += 20f * mira; p.CabezaGiro += 45f * mira; p.Cabeza += 10f * golpe;
                    p.Orejas += -20f + 22f * golpe; p.Cola += 55f + 15f * Marchas.Seno(t * 1.875f);
                    p.AlzarPie(1, 0f, 0.3f * golpe * golpe, 0.12f * golpe); break;
                }
            }
        }
    }
}
