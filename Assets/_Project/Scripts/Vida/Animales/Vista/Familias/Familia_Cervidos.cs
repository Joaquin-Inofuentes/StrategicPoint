using UnityEngine;

namespace SP.Vida.Fauna
{
    // Ciervos: cada especie con su cornamenta, marcas y gesto propio.
    [FamiliaVida("cervidos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaCervidos : FamiliaAnimal
    {
        // Rama de asta: tubos encadenados (x hacia afuera segun 'lado'), afinados hasta la punta.
        static void Rama(CuerpoAnimal c, Transform h, float lado, float r, params Vector3[] p)
        {
            int n = p.Length - 1;
            for (int i = 0; i < n; i++)
                c.Tubo(h, 2, new Vector3(lado * p[i].x, p[i].y, p[i].z), new Vector3(lado * p[i + 1].x, p[i + 1].y, p[i + 1].z),
                    r * (1f - 0.5f * i / n), i == n - 1 ? 0f : r * (1f - 0.5f * (i + 1) / n));
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var cadera = c.Hueso("cadera"); var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            var asta = c.Hueso("astas", cabeza, V(0f, d * 0.36f, -d * 0.02f));
            var b = V(d * 0.2f, 0f, 0f);
            float t = d;

            // escudo claro en la grupa
            void Escudo(float k) => c.Elip(cadera, 1, V(w * 0.34f * k, ry * 0.55f * k, l * 0.07f), V(0f, ry * 0.15f, -l * 0.23f));

            switch (f.Id)
            {
                case "cervidos-01":
                    Escudo(1f);
                    break;

                case "cervidos-02":   // campanilla bajo la garganta y belfo colgante
                    c.Tubo(cabeza, 0, V(0f, -d * 0.3f, d * 0.15f), V(0f, -d * 1.25f, d * 0.05f), d * 0.14f, d * 0.19f);
                    c.Elip(cabeza, 1, V(d * 0.3f, d * 0.27f, d * 0.3f), V(0f, -d * 0.26f, d * 0.55f + f.P(4) * H * 0.66f));
                    break;

                case "cervidos-03":   // vara larga en C hacia atras y adelante, pala frontal
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Rama(c, asta, s, t * 0.11f, b, b + V(t * 0.45f, t * 0.6f, -t * 0.8f), b + V(t * 0.8f, t * 1.4f, -t * 1.0f), b + V(t * 0.85f, t * 2.1f, -t * 0.55f), b + V(t * 0.7f, t * 2.4f, t * 0.25f));
                        Rama(c, asta, s, t * 0.07f, b + V(t * 0.8f, t * 1.4f, -t * 1.0f), b + V(t * 0.95f, t * 1.55f, -t * 1.6f));
                        Rama(c, asta, s, t * 0.06f, b + V(t * 0.85f, t * 2.1f, -t * 0.55f), b + V(t * 1.05f, t * 2.55f, -t * 0.65f));
                    }
                    c.Lamina(asta, 2, d * 0.07f, V(d * 0.08f, t * 0.05f, t * 0.1f), V(d * 0.08f, t * 0.55f, t * 0.95f), V(d * 0.08f, t * 0.15f, t * 1.2f), V(d * 0.08f, -t * 0.05f, t * 0.85f));
                    c.Elip(cadera, 1, V(w * 0.3f, ry * 0.45f, l * 0.06f), V(0f, ry * 0.1f, -l * 0.23f));
                    break;

                case "cervidos-04":   // astas cortas, verticales, de tres puntas
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Rama(c, asta, s, t * 0.11f, b, b + V(t * 0.1f, t * 0.65f, 0f), b + V(t * 0.18f, t * 1.3f, -t * 0.12f));
                        Rama(c, asta, s, t * 0.07f, b + V(t * 0.08f, t * 0.55f, 0f), b + V(t * 0.1f, t * 0.8f, t * 0.4f));
                        Rama(c, asta, s, t * 0.06f, b + V(t * 0.13f, t * 0.9f, -t * 0.05f), b + V(t * 0.15f, t * 1.05f, -t * 0.45f));
                    }
                    Escudo(1.25f);
                    break;

                case "cervidos-05":   // vara y pala vertical hacia atras; motas
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Rama(c, asta, s, t * 0.11f, b, b + V(t * 0.35f, t * 0.75f, -t * 0.15f), b + V(t * 0.6f, t * 1.35f, -t * 0.2f));
                        Rama(c, asta, s, t * 0.07f, b + V(t * 0.1f, t * 0.22f, 0f), b + V(t * 0.25f, t * 0.45f, t * 0.6f));
                        c.Lamina(asta, 2, d * 0.09f, V(s * t * 0.55f, t * 1.15f, 0f), V(s * t * 0.75f, t * 1.9f, t * 0.2f), V(s * t * 1.0f, t * 2.4f, -t * 0.25f),
                            V(s * t * 0.9f, t * 2.1f, -t * 0.9f), V(s * t * 0.6f, t * 1.3f, -t * 0.6f));
                    }
                    for (int i = 0; i < 8; i++)
                        for (int s = -1; s <= 1; s += 2)
                            c.Elip(tronco, 1, V(w * 0.05f, w * 0.06f, w * 0.07f), V(s * w * 0.43f, ry * (i % 2 == 0 ? 0.45f : 0.05f), l * (0.3f - i * 0.085f)));
                    Escudo(1f);
                    break;

                case "cervidos-06":   // vara que se curva hacia adelante con puntas paradas; bandera blanca bajo la cola
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Rama(c, asta, s, t * 0.11f, b, b + V(t * 0.55f, t * 0.55f, -t * 0.3f), b + V(t * 0.95f, t * 0.85f, t * 0.2f), b + V(t * 0.75f, t * 1.0f, t * 0.9f), b + V(t * 0.3f, t * 1.1f, t * 1.2f));
                        Rama(c, asta, s, t * 0.065f, b + V(t * 0.55f, t * 0.55f, -t * 0.3f), b + V(t * 0.55f, t * 1.25f, -t * 0.3f));
                        Rama(c, asta, s, t * 0.065f, b + V(t * 0.95f, t * 0.85f, t * 0.2f), b + V(t * 0.98f, t * 1.55f, t * 0.25f));
                    }
                    {
                        float largo = f.P(5) * H / 4f;
                        for (int i = 0; i < 4; i++)
                            c.Elip(c.Hueso("cola" + (i + 1)), 1, V(H * 0.07f * (1f - i * 0.12f), H * 0.03f, largo * 0.75f), V(0f, -H * 0.045f, -largo * 0.5f));
                    }
                    break;

                case "cervidos-07":   // vientre y hocico oscuros, pelaje denso en la nuca
                    c.Elip(cabeza, 1, V(d * 0.3f, d * 0.22f, d * 0.3f), V(0f, d * 0.3f, d * 0.2f));
                    c.Elip(pecho, 0, V(w * 0.4f, ry * 0.7f, l * 0.2f), V(0f, ry * 0.35f, -l * 0.12f));
                    break;

                case "cervidos-08":   // pediculos largos, ganchos, colmillos y lengua
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(asta, 0, V(s * d * 0.14f, -d * 0.2f, d * 0.55f), V(s * d * 0.3f, d * 0.75f, -d * 0.45f), d * 0.09f, d * 0.09f);
                        Rama(c, asta, s, d * 0.08f, V(d * 0.3f, d * 0.75f, -d * 0.45f), V(d * 0.38f, d * 1.25f, -d * 0.75f), V(d * 0.3f, d * 1.35f, -d * 1.1f), V(d * 0.18f, d * 1.15f, -d * 1.2f));
                        c.Tubo(cabeza, 1, V(s * d * 0.2f, -d * 0.18f, d * 0.75f), V(s * d * 0.3f, -d * 0.75f, d * 0.82f), d * 0.07f, 0f);
                    }
                    var lengua = c.Hueso("lengua", cabeza, V(0f, -d * 0.24f, d * 0.55f + f.P(4) * H * 0.3f));
                    c.Tubo(lengua, 1, Vector3.zero, V(0f, -d * 0.04f, d * 0.55f), d * 0.11f, d * 0.07f);
                    break;
                }
            }
        }

        // 0 -> 1 -> 0 suave entre los instantes a y b del ciclo.
        static float Pulso(float u, float a, float b) => u <= a || u >= b ? 0f : 0.5f - 0.5f * Mathf.Cos((u - a) / (b - a) * Mathf.PI * 2f);
        static float Meseta(float u, float subeDe, float subeA, float bajaDe, float bajaA) =>
            Mathf.SmoothStep(0f, 1f, (u - subeDe) / (subeA - subeDe)) * (1f - Mathf.SmoothStep(0f, 1f, (u - bajaDe) / (bajaA - bajaDe)));

        // Carrera de patas largas: menos rebote y pezuna mas baja, para que las articulaciones no den tirones.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip != SP.Vida.Clips.Correr) return;
            p.Dy = p.Dy * 0.4f - 0.06f; p.Cabeceo *= 0.5f; p.Lomo *= 0.6f;
            for (int i = 0; i < 4; i++) p.Pie[i] = new Vector3(0f, p.Pie[i].y * 0.3f, p.Pie[i].z);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float u = Mathf.Repeat(t / 3.2f, 1f);
            switch (clip)
            {
                case "bramar_en_berrea":   // cuello estirado, astas sobre el lomo, bramido entrecortado
                {
                    float k = Meseta(u, 0.02f, 0.28f, 0.75f, 0.98f), q = Marchas.Seno(t * 1.875f);
                    p.Cuello += 16f * (1f - k) - 22f * k; p.Cabeza += 14f * (1f - k) - 40f * k; p.Boca += (24f + 14f * q) * k;
                    p.Cabeceo += -8f * k; p.Dz += 0.07f * k; p.Cola += 25f * k; p.Orejas += 30f * k; p.Lomo += -5f * k;
                    p.Girar("cuello1", 0f, 9f * Marchas.Seno(t / 3.2f) * k);
                    break;
                }
                case "bucear_plantas_acuaticas":   // hunde la cabeza hasta el agua, la saca y la sacude masticando
                {
                    float abajo = Meseta(u, 0.02f, 0.25f, 0.45f, 0.65f), sac = Pulso(u, 0.62f, 0.98f), q = Marchas.Seno(t * 1.875f);
                    p.Cuello += 72f * abajo - 10f * sac; p.Cabeza += 18f * abajo; p.Cabeceo += 10f * abajo; p.Dy += -0.07f * abajo;
                    p.CabezaAlabeo += 26f * q * sac; p.Orejas += 30f * Marchas.Seno(t * 1.25f) * sac; p.Boca += 10f * (1f - abajo) * (1f + Marchas.Seno(t * 1.5625f));
                    break;
                }
                case "escarbar_nieve_reno":   // dos tandas de manotazos, una con cada mano, y hunde el hocico entre ambas
                {
                    float izq = Meseta(u, 0f, 0.08f, 0.26f, 0.34f), der = Meseta(u, 0.5f, 0.58f, 0.76f, 0.84f);
                    float come = Pulso(u, 0.3f, 0.52f) + Pulso(u, 0.8f, 1f), q = Marchas.Seno(t * 1.875f), a = Marchas.Seno(t * 1.25f);
                    for (int i = 0; i < 2; i++)
                    {
                        float k = i == 0 ? izq : der;
                        p.AlzarPie(i, 0f, k * 0.22f * Mathf.Max(0f, a), k * (0.05f + 0.14f * Marchas.Seno(t * 1.25f + 0.25f)));
                    }
                    p.Cuello += 8f + 48f * come; p.Cabeza += -6f + 20f * come; p.CabezaGiro += 24f * (der - izq);
                    p.Alabeo += 5f * (der - izq); p.Dx += 0.05f * (der - izq); p.Boca += 22f * come; p.Cola += 25f * (izq + der);
                    p.Orejas += 20f * q * come;
                    break;
                }
                case "ladrido_de_corzo":   // dos ladridos secos con sacudon de cabeza y grupa
                {
                    float k = Pulso(u, 0.08f, 0.33f) + Pulso(u, 0.52f, 0.77f);
                    p.Cuello += -14f - 16f * k; p.Cabeza += 8f - 30f * k; p.Boca += 34f * k; p.Cabeceo += -9f * k; p.Dz += -0.09f * k;
                    p.Orejas += -20f + 45f * k; p.Cola += 40f * k; p.CabezaGiro += 25f * Marchas.Seno(t / 3.2f);
                    break;
                }
                case "brinco_en_pogo":   // salta con las cuatro patas juntas y tiesas
                {
                    float fase = Mathf.Repeat(t / 1.6f, 1f);
                    float salto = fase < 0.3f ? 0f : Mathf.Sin((fase - 0.3f) / 0.7f * Mathf.PI), agacha = Pulso(fase, 0f, 0.3f);
                    p.Dy += 0.4f * salto - 0.12f * agacha;
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, 0f, 0.4f * salto, (i < 2 ? 0.08f : -0.08f) * salto);
                    p.Cuello += -18f * salto + 14f * agacha; p.Cabeza += 10f * salto; p.Cola += 55f * salto; p.Cabeceo += 6f * Marchas.Seno(fase);
                    p.Orejas += 25f * salto;
                    break;
                }
                case "bandera_de_cola_blanca":   // cola parada que ondea, mira atras y golpea el suelo
                {
                    float golpe = Pulso(u, 0.1f, 0.3f) + Pulso(u, 0.6f, 0.8f), v = Marchas.Seno(t * 1.25f);
                    p.Cola += 110f; p.ColaGiro += 36f * v; p.CabezaGiro += 45f; p.CuelloGiro += 25f; p.Cuello += -12f; p.Orejas += -18f * Marchas.Seno(t / 1.6f);
                    p.Giro += 4f * v; p.AlzarPie(0, 0f, 0.32f * golpe, 0.12f * golpe);
                    break;
                }
                case "erguirse_a_ramonear_pudu":   // se para sobre las patas traseras y mordisquea en alto
                {
                    // dos intentos: uno corto y otro largo
                    float k = 0.6f * Pulso(u, 0f, 0.3f) + Meseta(u, 0.34f, 0.54f, 0.82f, 0.98f), q = Marchas.Seno(t * 1.875f);
                    p.Cabeceo += -46f * k; p.Dy += 0.2f * k; p.Dz += -0.15f * k; p.Cuello += -12f * k; p.Cabeza += 6f * k + 12f * q * k;
                    p.Boca += 14f * k * (1f + q); p.CabezaGiro += 22f * Marchas.Seno(t / 1.6f) * k; p.Orejas += 20f * q * k;
                    p.AlzarPie(0, 0f, 0.75f * k, 0.1f * k); p.AlzarPie(1, 0f, 0.65f * k, 0.1f * k);
                    break;
                }
                case "lamerse_la_cara_muntiaco":   // ladea la cabeza y la lengua sube hasta los ojos
                {
                    float v = Marchas.Seno(t * 0.625f), sale = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 1.25f);
                    p.Cuello += 12f; p.Cabeza += -14f + 9f * sale; p.CabezaAlabeo += 28f * v; p.CabezaGiro += -20f * v; p.Boca += 10f + 16f * sale;
                    p.Girar("lengua", -115f * sale * sale, 35f * v);
                    p.Orejas += 22f * Marchas.Seno(t * 1.25f + 0.25f); p.Cola += 20f + 15f * Marchas.Seno(t * 0.9375f);
                    break;
                }
            }
        }
    }
}
