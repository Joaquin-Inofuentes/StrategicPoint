using UnityEngine;

namespace SP.Vida.Fauna
{
    // Cocodrilos, caimanes y gavial: hocico plano propio, dientes, ojos sobresalientes y cresta de la cola.
    [FamiliaVida("cocodrilos", FamiliasAnimales.Reptiles)]
    public sealed class FamiliaCocodrilos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var mand = c.Hueso("mandibula");
            float H = f.Alto, d = f.P(4) * H * 0.62f, rabo = f.P(5) * H;
            switch (f.Id)
            {
                case "cocodrilos-01":   // hocico en V
                    Fauces(c, cabeza, mand, d, d * 1.9f, d * 0.42f, d * 0.17f, d * 0.28f, 6);
                    Cresta(c, rabo, H * 0.22f, 2);
                    break;
                case "cocodrilos-02":   // hocico de aguja con bulbo (ghara)
                    Fauces(c, cabeza, mand, d, d * 3.4f, d * 0.17f, d * 0.11f, d * 0.12f, 10);
                    c.Elip(cabeza, 0, new Vector3(d * 0.26f, d * 0.3f, d * 0.3f), new Vector3(0f, d * 0.05f, d * 3.8f));
                    Cresta(c, rabo, H * 0.3f, 2);
                    break;
                case "cocodrilos-03":   // hocico ancho en U
                    Fauces(c, cabeza, mand, d, d * 1.35f, d * 0.58f, d * 0.44f, d * 0.24f, 5);
                    Cresta(c, rabo, H * 0.14f, 2);
                    break;
                case "cocodrilos-04":   // craneo alto, hocico corto respingado y cejas
                    Fauces(c, cabeza, mand, d, d * 0.9f, d * 0.4f, d * 0.2f, d * 0.42f, 4);
                    c.Elip(cabeza, 0, new Vector3(d * 0.24f, d * 0.2f, d * 0.22f), new Vector3(0f, d * 0.05f, d * 1.45f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 2, new Vector3(s * d * 0.3f, d * 0.45f, d * 0.35f), new Vector3(s * d * 0.45f, d * 0.95f, -d * 0.1f), d * 0.16f, 0f);
                    for (int i = 0; i < 5; i++)   // coraza de puas altas sobre el lomo
                    {
                        float L = f.P(2) * H, z = L * (0.35f - 0.18f * i), t = H * 0.38f;
                        for (int s = -1; s <= 1; s += 2)
                            c.Tubo(c.Hueso("tronco"), 2, new Vector3(s * f.P(6) * H * 0.22f, H * 0.2f, z), new Vector3(s * f.P(6) * H * 0.4f, H * 0.2f + t, z - t * 0.5f), H * 0.09f, 0f);
                    }
                    Cresta(c, rabo, H * 0.45f, 2);
                    break;
                case "cocodrilos-05":   // cabeza enorme con dos quillas y cola-remo alta
                    Fauces(c, cabeza, mand, d, d * 1.75f, d * 0.56f, d * 0.24f, d * 0.4f, 7);
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 0, new Vector3(s * d * 0.22f, d * 0.34f, d * 0.45f), new Vector3(s * d * 0.1f, d * 0.05f, d * 1.7f), d * 0.14f, d * 0.06f);
                    Cresta(c, rabo, H * 0.6f, 2);
                    break;
            }
        }

        // Mandibulas planas: ancho en la base (a) y en la punta (b), alto del hocico (g); dientes a los lados.
        static void Fauces(CuerpoAnimal c, Transform cabeza, Transform mand, float d, float largo, float a, float b, float g, int dientes)
        {
            float z0 = d * 0.35f, z1 = d * 0.55f + largo, y = -d * 0.08f;
            c.Lamina(cabeza, 0, g, new Vector3(-a, y, z0), new Vector3(a, y, z0), new Vector3(b, y - g * 0.15f, z1), new Vector3(-b, y - g * 0.15f, z1));
            c.Elip(cabeza, 0, new Vector3(b * 1.05f, g * 0.6f, b * 0.9f), new Vector3(0f, y - g * 0.1f, z1));
            // la mandibula cuelga de (0, -0.22d, 0.3d)
            float ym = y - g * 0.75f + d * 0.22f, m0 = z0 - d * 0.3f, m1 = z1 - d * 0.3f;
            c.Lamina(mand, 1, g * 0.55f, new Vector3(-a * 0.92f, ym, m0), new Vector3(a * 0.92f, ym, m0), new Vector3(b * 0.92f, ym, m1), new Vector3(-b * 0.92f, ym, m1));
            for (int i = 0; i < dientes; i++)
            {
                float u = (i + 0.7f) / dientes, x = Mathf.Lerp(a, b, u), z = Mathf.Lerp(z0, z1, u);
                for (int s = -1; s <= 1; s += 2)
                    c.Tubo(cabeza, 1, new Vector3(s * x * 0.96f, y - g * 0.4f, z), new Vector3(s * x * 1.02f, y - g * 0.95f, z), d * 0.04f, 0f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                c.Elip(cabeza, 0, new Vector3(d * 0.17f, d * 0.17f, d * 0.19f), new Vector3(s * d * 0.3f, d * 0.34f, d * 0.3f));
                c.Elip(cabeza, 2, Vector3.one * d * 0.09f, new Vector3(s * d * 0.34f, d * 0.43f, d * 0.4f));
            }
        }

        static void Cresta(CuerpoAnimal c, float rabo, float alto, int color)
        {
            float len = rabo / 4f;
            for (int i = 1; i <= 4; i++)
            {
                var h = c.Hueso("cola" + i);
                float t = alto * (0.6f + 0.13f * i);
                for (int k = 0; k < 2; k++)
                {
                    float z = -len * (0.1f + 0.5f * k);
                    c.Lamina(h, color, len * 0.08f, new Vector3(0f, 0f, z), new Vector3(0f, t, z - len * 0.35f), new Vector3(0f, 0f, z - len * 0.45f));
                }
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float ciclo = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f);
            switch (clip)
            {
                case "bostezo_termorregulador":   // fauces abiertas y quietas al sol
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(ciclo * 1.6f));
                    p.Boca += 46f * k; p.Cabeza += -24f * k; p.Cuello += -12f * k; p.ColaOnda = 3f;
                    break;
                }
                case "barrido_lateral_hocico":   // latigazo de lado a lado para atrapar peces
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.CabezaGiro += 38f * a; p.CuelloGiro += 34f * a; p.Giro += 7f * a; p.ColaGiro += -24f * a;
                    p.Boca += 26f * Mathf.Max(0f, Marchas.Seno(t * 1.25f)); p.Cuello += 8f;
                    break;
                }
                case "bramido_infrasonico":   // cabeza y cola en alto, el agua vibra
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(ciclo * 2f)), v = Marchas.Seno(t * 1.875f);
                    p.Cuello += -30f * k; p.Cabeza += -18f * k; p.Cola += 55f * k; p.Boca += (16f + 9f * v) * k;
                    p.Dy += 0.025f * v * k; p.Alabeo += 1.5f * v * k;
                    break;
                }
                case "flexiones_amenaza":   // sube y baja sobre las patas y azota la cola
                {
                    float a = Marchas.Seno(t * 1.25f);
                    p.Dy += 0.11f * a - 0.08f; p.Cabeceo += 6f * Marchas.Seno(t * 1.25f + 0.25f); p.Cabeza += -16f * a;
                    p.ColaGiro += 40f * Marchas.Seno(t * 0.625f); p.Boca += 18f + 12f * a;
                    break;
                }
                case "giro_de_la_muerte":   // rueda sobre si mismo con la presa en las fauces
                {
                    float fase = t / 3.2f - Mathf.Floor(t / 3.2f);
                    float giro = 360f * (fase - Mathf.Sin(fase * Mathf.PI * 2f) / (Mathf.PI * 2f) * 0.5f);
                    p.Alabeo += giro; p.Boca += 12f; p.Cuello += 8f;
                    p.ColaGiro += 30f * Marchas.Seno(t * 0.9375f); p.CuelloGiro += 14f * Marchas.Seno(t * 0.625f);
                    Rodar(f, giro, p);
                    break;
                }
            }
        }

        static readonly Vector3[] deltas = new Vector3[4];

        // Las cuatro patas giran con el tronco (en unidades de largo de pata) para que no queden clavadas al piso.
        static void Rodar(FichaAnimal f, float giro, Postura p)
        {
            float H = f.Alto, W = f.P(6) * H, s = f.P(7), hf = f.P(0) * H, hr = f.P(1) * H, U = (hf + hr) * 0.5f;
            float eje = U * (1f - 0.55f * s) + W * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f) * 0.35f;
            var q = Quaternion.Euler(0f, 0f, giro);
            float alza = 0f;
            for (int i = 0; i < 4; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f, total = (i < 2 ? hf : hr) * 1.18f, l3 = total * 0.17f * 0.94f;
                // se gira el tobillo (no la planta): el ultimo tramo de la pata siempre cuelga y no se da vuelta de golpe
                var tobillo = new Vector3(lado * (W * 0.36f + s * total * 0.55f), l3 - eje, 0f);
                deltas[i] = (q * tobillo - tobillo) / U;
                alza = Mathf.Max(alza, -deltas[i].y);
            }
            // el cuerpo sube lo justo para que ninguna pata atraviese el piso
            p.Dy += alza;
            for (int i = 0; i < 4; i++) p.AlzarPie(i, deltas[i].x, deltas[i].y + alza, 0f);
        }
    }
}
