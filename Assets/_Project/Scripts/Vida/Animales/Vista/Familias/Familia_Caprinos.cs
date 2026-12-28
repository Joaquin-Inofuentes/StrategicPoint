using SP.Vida;
using UnityEngine;

namespace SP.Vida.Fauna
{
    // Caprinos y ovinos. Cornamentas, lana, barbas y colas propias; cada especie con su gesto.
    [FamiliaVida("caprinos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaCaprinos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, ry = w * 0.55f;
            switch (f.Id)
            {
                case "caprinos-01":   // cimitarras nudosas hacia atras y barba corta
                {
                    var p = new[] { V(0.2f, 0.32f, 0.1f, d), V(0.34f, 1.25f, -0.05f, d), V(0.48f, 1.9f, -0.7f, d), V(0.6f, 1.95f, -1.6f, d), V(0.7f, 1.45f, -2.25f, d) };
                    Cuerno(c, cabeza, p, d * 0.19f, d * 0.04f);
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 1; i < 4; i++)
                        {
                            var q = p[i]; q.x *= s;
                            c.Elip(cabeza, 2, new Vector3(d * 0.2f, d * 0.11f, d * 0.2f) * (1.1f - i * 0.12f), q);
                        }
                    Barba(c, cabeza, d, 0.55f);
                    break;
                }
                case "caprinos-02":   // tirabuzones en V, barba y melena de pecho
                {
                    var p = new Vector3[11];
                    for (int i = 0; i < p.Length; i++)
                    {
                        float u = i / 10f, g = u * Mathf.PI * 4f, r = 0.2f * (1f - u * 0.4f);
                        p[i] = V(0.2f + 0.85f * u + r * Mathf.Cos(g) - r, 0.3f + 2.5f * u, -0.6f * u + r * Mathf.Sin(g), d);
                    }
                    Cuerno(c, cabeza, p, d * 0.18f, d * 0.03f);
                    Barba(c, cabeza, d, 1.1f);
                    var c1 = c.Hueso("cuello1"); float cu = f.P(3) * H;
                    c.Lamina(c1, 1, w * 0.3f, new Vector3(0f, -w * 0.15f, -cu * 0.1f), new Vector3(0f, -w * 0.95f, cu * 0.15f), new Vector3(0f, -w * 0.75f, cu * 0.55f), new Vector3(0f, -w * 0.1f, cu * 0.95f));
                    break;
                }
                case "caprinos-03":   // rosca gruesa a cada lado, silla clara
                {
                    var p = new Vector3[10];
                    for (int i = 0; i < p.Length; i++)
                    {
                        float u = i / 9f, g = Mathf.Lerp(80f, 385f, u) * Mathf.Deg2Rad, r = Mathf.Lerp(0.82f, 0.58f, u);
                        p[i] = V(0.22f + 0.85f * u, -0.22f + r * Mathf.Sin(g), -0.35f + r * Mathf.Cos(g), d);
                    }
                    Cuerno(c, cabeza, p, d * 0.25f, d * 0.05f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(tronco, 1, new Vector3(w * 0.08f, ry * 0.45f, l * 0.16f), new Vector3(s * w * 0.45f, 0f, -l * 0.05f));
                    break;
                }
                case "caprinos-04":   // vellon: copos sobre lomo, flancos, grupa y copete
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float z = l * (0.42f - 0.28f * i);
                        c.Elip(tronco, 0, new Vector3(w * 0.34f, ry * 0.6f, l * 0.18f), new Vector3(0f, ry * 0.7f, z));
                        for (int s = -1; s <= 1; s += 2)
                            c.Elip(tronco, 0, new Vector3(w * 0.26f, ry * 0.72f, l * 0.17f), new Vector3(s * w * 0.36f, -ry * 0.05f, z));
                    }
                    c.Elip(tronco, 0, new Vector3(w * 0.42f, ry * 0.85f, l * 0.18f), new Vector3(0f, ry * 0.1f, -l * 0.58f));
                    c.Elip(cabeza, 0, new Vector3(d * 0.55f, d * 0.38f, d * 0.45f), new Vector3(0f, d * 0.42f, -d * 0.05f));
                    break;
                }
                case "caprinos-05":   // nariz romana y orejas pendulas muy largas
                {
                    c.Elip(cabeza, 0, new Vector3(d * 0.24f, d * 0.28f, d * 0.48f), new Vector3(0f, d * 0.12f, d * 0.72f), new Vector3(20f, 0f, 0f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var o = c.Hueso(i == 0 ? "orejaI" : "orejaD", cabeza, new Vector3(s * d * 0.4f, d * 0.22f, -d * 0.05f));
                        c.Elip(o, 2, new Vector3(d * 0.12f, d * 0.95f, d * 0.34f), new Vector3(s * d * 0.3f, -d * 0.75f, d * 0.05f), new Vector3(0f, 0f, s * 20f));
                    }
                    c.Elip(c.Hueso("cadera"), 1, new Vector3(w * 0.3f, ry * 0.5f, l * 0.13f), new Vector3(0f, -ry * 0.85f, l * 0.02f));
                    break;
                }
                case "caprinos-06":   // cola grasa en dos lobulos, cara oscura
                {
                    var c1 = c.Hueso("cola1"); float seg = f.P(5) * H / 4f;
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(c1, 0, new Vector3(w * 0.34f, w * 0.36f, seg * 1.4f), new Vector3(s * w * 0.2f, 0f, -seg * 0.9f));
                    c.Elip(c.Hueso("cola3"), 0, new Vector3(w * 0.24f, w * 0.2f, seg), new Vector3(0f, 0f, -seg * 0.3f));
                    c.Elip(cabeza, 1, new Vector3(d * 0.48f, d * 0.47f, d * 0.42f), new Vector3(0f, 0f, d * 0.36f));
                    break;
                }
                case "caprinos-07":   // puñales negros, barba y pantalones
                {
                    Cuerno(c, cabeza, new[] { V(0.2f, 0.34f, 0.05f, d), V(0.27f, 0.85f, -0.08f, d), V(0.34f, 1.15f, -0.35f, d) }, d * 0.11f, d * 0.02f);
                    Barba(c, cabeza, d, 0.9f);
                    for (int i = 0; i < 4; i++)
                    {
                        var a = c.Hueso("pata" + i + "_a"); float h = f.P(i < 2 ? 0 : 1) * H;
                        c.Elip(a, 0, new Vector3(w * 0.2f, h * 0.36f, w * 0.26f), new Vector3(0f, -h * 0.28f, 0f));
                    }
                    break;
                }
            }
        }

        static Vector3 V(float x, float y, float z, float d) => new Vector3(x * d, y * d, z * d);

        // Cadena de tubos que se afina, espejada a ambos lados de la cabeza.
        static void Cuerno(CuerpoAnimal c, Transform cabeza, Vector3[] p, float r0, float r1)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i + 1 < p.Length; i++)
                {
                    Vector3 a = p[i], b = p[i + 1]; a.x *= s; b.x *= s;
                    float n = p.Length - 1;
                    c.Tubo(cabeza, 2, a, b, Mathf.Lerp(r0, r1, i / n), Mathf.Lerp(r0, r1, (i + 1) / n));
                }
        }

        static void Barba(CuerpoAnimal c, Transform cabeza, float d, float largo) =>
            c.Tubo(cabeza, 1, V(0f, -0.3f, 0.55f, d), V(0f, -0.3f - largo, 0.4f, d), d * 0.18f, 0f);

        // Cabras de patas cortas delante: al correr van algo agachadas para que la pata no llegue estirada al limite.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == Clips.Correr && (f.Id == "caprinos-01" || f.Id == "caprinos-03")) { p.Cabeceo *= 0.3f; p.Lomo *= 0.4f; p.Dy *= 0.5f; }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            const float T = 3.2f;
            float u = Mathf.Repeat(t / T, 1f);
            switch (clip)
            {
                case "topetazo_en_alto":   // se alza sobre las traseras y cae dando un cabezazo
                {
                    float k = u < 0.45f ? Mathf.SmoothStep(0f, 1f, u / 0.45f) : 1f - Mathf.SmoothStep(0f, 1f, (u - 0.55f) / 0.2f);
                    float g = u > 0.62f && u < 0.92f ? Mathf.Sin((u - 0.62f) / 0.3f * Mathf.PI) : 0f;
                    p.Cabeceo += -36f * k; p.Dy += 0.24f * k; p.Dz += -0.14f * k;
                    p.Cuello += -12f * k + 40f * g; p.Cabeza += 26f * k + 14f * g; p.CabezaAlabeo += 24f * Marchas.Seno(t * 0.625f) * k; p.CabezaGiro += 28f * Marchas.Seno(t * 0.9375f);
                    p.Cola += 25f * k; p.Orejas += 22f * Marchas.Seno(t * 1.25f);
                    p.AlzarPie(0, 0f, 0.75f * k, -0.1f * k); p.AlzarPie(1, 0f, 0.62f * k, 0.05f * k); break;
                }
                case "lucir_cornamenta":   // menton arriba, gira la cornamenta en circulos lentos
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.625f + 0.25f);
                    p.CabezaGiro += 34f * a; p.CabezaAlabeo += 26f * b; p.CuelloGiro += 18f * a;
                    p.Cuello += -14f + 9f * Marchas.Seno(t * 1.25f); p.Cabeza += -10f * b; p.Orejas += 16f * Marchas.Seno(t * 1.875f); break;
                }
                case "carga_de_topetazo":   // retrocede agachando la testuz y arremete
                {
                    float a = Marchas.Seno(t * 0.625f), g = Mathf.Max(0f, a);
                    p.Dz += 0.17f * a; p.Dy += -0.07f; p.Cabeceo += 7f * g;
                    p.Cuello += 26f + 18f * g; p.Cabeza += 30f - 34f * g * g; p.Cola += 30f * g; p.Orejas += 30f;
                    float z = Mathf.Max(0f, -a);
                    p.AlzarPie(1, 0f, 0.24f * z * Mathf.Abs(Marchas.Seno(t * 1.25f)), -0.18f * z * Marchas.Seno(t * 2.5f)); break;
                }
                case "rumiar":   // la mandibula muele de lado a lado
                {
                    float a = Marchas.Seno(t * 1.25f), b = Marchas.Seno(t * 1.25f + 0.25f);
                    p.Girar("mandibula", 0f, 15f * a, 0f); p.Boca += 10f + 8f * b;
                    p.CabezaAlabeo += 9f * b; p.Cabeza += 7f * Marchas.Seno(t * 0.625f); p.Cuello += -6f;
                    p.Orejas += 28f * Mathf.Pow(Mathf.Max(0f, Marchas.Seno(t * 0.625f + 0.3f)), 3f);
                    p.Girar("orejaI", 0f, 0f, 14f * Marchas.Seno(t * 0.9375f)); break;
                }
                case "balar":   // estira el cuello, abre la boca temblando y sacude orejas y cola
                {
                    float e = Mathf.Max(0f, Marchas.Seno(t * 0.625f)); float v = Marchas.Seno(t * 1.875f);
                    p.Cuello += -6f - 20f * e; p.Cabeza += -30f * e; p.Boca += e * (30f + 7f * v);
                    p.Girar("orejaI", 0f, 0f, -18f * v); p.Girar("orejaD", 0f, 0f, 18f * v);
                    p.Cola += 14f * Marchas.Seno(t * 1.875f + 0.3f); p.ColaGiro += 24f * v; break;
                }
                case "menear_cola_grasa":   // bambolea la cola pesada mirando de reojo
                {
                    float a = Marchas.Seno(t * 0.9375f), b = Marchas.Seno(t * 0.9375f - 0.2f);
                    p.Girar("cola1", 0f, 30f * b, 0f); p.Girar("cola3", 0f, 20f * Marchas.Seno(t * 0.9375f - 0.4f), 0f);
                    p.Giro += 8f * a; p.Alabeo += 5f * a; p.CabezaGiro += 40f + 8f * b; p.CuelloGiro += 24f; p.Cabeza += 6f * Marchas.Seno(t * 1.875f); break;
                }
                case "escarbar_nieve":   // una sola mano rasca el hielo con la testuz baja
                {
                    float a = Marchas.Seno(t * 1.5625f), b = Marchas.Seno(t * 1.5625f + 0.25f);
                    p.Cuello += 30f + 6f * a; p.Cabeza += 16f * Marchas.Seno(t * 0.3125f); p.CabezaGiro += -18f;
                    p.Lomo += 7f * a; p.Alabeo += 3f; p.Cola += 16f * a;
                    p.AlzarPie(1, 0f, 0.3f * Mathf.Max(0f, b), 0.24f * a); break;
                }
            }
        }
    }
}
