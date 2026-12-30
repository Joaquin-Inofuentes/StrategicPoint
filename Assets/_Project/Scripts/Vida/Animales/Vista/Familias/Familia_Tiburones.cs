using UnityEngine;

namespace SP.Vida.Fauna
{
    // Tiburones (esqueleto Pez, marcha "nado": la cola bate de costado).
    // Color 0 lomo, 1 panza / dientes / lunares, 2 ojos y agallas.
    [FamiliaVida("tiburones", FamiliasAnimales.Mar)]
    public sealed class FamiliaTiburones : FamiliaAnimal
    {
        // Medidas del pez, las mismas que usa el esqueleto.
        struct M
        {
            public float H, L, Alto, Ancho, Lh, Seg;
            public M(FichaAnimal f)
            {
                H = f.Alto; L = f.P(0) * H; Alto = f.P(1) * H; Ancho = f.P(2) * H;
                Lh = L * 0.24f * f.Buscar("cabezalarga").NSeguro(0, 1f); Seg = L * 0.56f / 6f;
            }
        }

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var m = new M(f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var mandibula = c.Hueso("mandibula");
            if (f.Id != "tiburones-05" && f.Id != "tiburones-07") AletasDeLomo(c, f, m);
            // las piezas de mandibula se miden desde (0, -0.2 alto, 0.2 lh) de la cabeza, este donde este su bisagra
            var boca = new Vector3(0f, -m.Alto * 0.2f, m.Lh * 0.2f) - mandibula.localPosition;
            switch (f.Id)
            {
                case "tiburones-01":   // blanco: hocico conico, dientes, agallas, segunda dorsal, pelvicas
                    c.Tubo(cabeza, 0, new Vector3(0f, m.Alto * 0.03f, m.Lh * 0.7f), new Vector3(0f, -m.Alto * 0.02f, m.Lh * 1.35f), m.Alto * 0.29f, m.Alto * 0.04f);
                    Dientes(c, cabeza, mandibula, m, 9, m.Alto * 0.09f);
                    Agallas(c, tronco, m, 5);
                    AletasChicas(c, m, 0.20f, 0.24f);
                    break;
                case "tiburones-02":   // martillo festoneado: pala plana hasta los ojos, con la muesca central en el borde
                {
                    float t = f.Buscar("martillo").NSeguro(0, 1f) * m.Ancho, z = m.Lh * 0.75f;
                    for (int s = -1; s <= 1; s += 2)
                        c.Lamina(cabeza, 0, m.Alto * 0.12f, new Vector3(0f, 0f, z - m.Lh * 0.25f), new Vector3(0f, 0f, z + m.Lh * 0.18f), new Vector3(s * t * 0.55f, 0f, z + m.Lh * 0.3f),
                            new Vector3(s * t, 0f, z + m.Lh * 0.14f), new Vector3(s * t, 0f, z - m.Lh * 0.14f));
                    Agallas(c, tronco, m, 5);
                    AletasChicas(c, m, 0.22f, 0.22f);
                    break;
                }
                case "tiburones-03":   // ballena: labio ancho y plano, lunares en hileras, quillas, opercular movil
                    c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.52f, m.Alto * 0.17f, m.Lh * 0.34f), new Vector3(0f, m.Alto * 0.06f, m.Lh * 0.82f));
                    c.Elip(mandibula, 1, new Vector3(m.Ancho * 0.48f, m.Alto * 0.07f, m.Lh * 0.3f), boca + new Vector3(0f, 0f, m.Lh * 0.72f));
                    Lunares(c, f, m);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var agalla = c.Hueso(s < 0 ? "agallaI" : "agallaD", tronco, new Vector3(s * m.Ancho * 0.45f, 0f, m.L * 0.17f));
                        for (int i = 0; i < 4; i++)
                        {
                            float z = -i * m.L * 0.024f, x = s * m.Ancho * (0.045f - i * 0.002f);
                            c.Tubo(agalla, 2, new Vector3(x, m.Alto * 0.18f, z), new Vector3(x, -m.Alto * 0.18f, z - m.L * 0.012f), m.Alto * 0.018f, m.Alto * 0.018f);
                        }
                    }
                    AletasChicas(c, m, 0.14f, 0.18f);
                    break;
                case "tiburones-04":   // zorro: lobulo superior en guadaña, en dos tramos que chicotean
                {
                    var caudal = c.Hueso("caudal");
                    float l = f.P(3) * m.H;
                    c.Lamina(caudal, 0, m.H * 0.012f, new Vector3(0f, m.Alto * 0.1f, m.Seg * 0.3f), new Vector3(0f, l * 0.27f, -l * 0.55f), new Vector3(0f, l * 0.16f, -l * 0.6f), new Vector3(0f, -m.Alto * 0.08f, 0f));
                    c.Lamina(caudal, 0, m.H * 0.012f, new Vector3(0f, 0f, 0f), new Vector3(0f, -l * 0.2f, -l * 0.28f), new Vector3(0f, -m.Alto * 0.02f, -l * 0.16f));
                    var latigo = c.Hueso("latigo", caudal, new Vector3(0f, l * 0.215f, -l * 0.575f));
                    c.Lamina(latigo, 0, m.H * 0.012f, new Vector3(0f, l * 0.055f, 0f), new Vector3(0f, l * 0.3f, -l * 0.5f), new Vector3(0f, l * 0.26f, -l * 0.54f), new Vector3(0f, -l * 0.055f, -l * 0.025f));
                    c.Punta(latigo, new Vector3(0f, l * 0.3f, -l * 0.52f));
                    Agallas(c, tronco, m, 5);
                    AletasChicas(c, m, 0.14f, 0.3f);
                    // morro corto en punta, cejas sobre los ojos grandes, anal y las dos pinzas de las pelvicas
                    c.Tubo(cabeza, 0, new Vector3(0f, 0f, m.Lh * 0.75f), new Vector3(0f, -m.Alto * 0.03f, m.Lh * 1.3f), m.Alto * 0.24f, 0f);
                    c.Lamina(c.Hueso("v4"), 1, m.H * 0.012f, new Vector3(0f, -m.Alto * 0.12f, 0f), new Vector3(0f, -m.Alto * 0.4f, -m.Seg * 1.1f), new Vector3(0f, -m.Alto * 0.1f, -m.Seg));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.1f, m.Alto * 0.06f, m.Lh * 0.2f), new Vector3(s * m.Ancho * 0.36f, m.Alto * 0.23f, m.Lh * 0.53f));
                        c.Tubo(c.Hueso("v2"), 1, new Vector3(s * m.Ancho * 0.18f, -m.Alto * 0.3f, -m.Seg * 0.6f), new Vector3(s * m.Ancho * 0.2f, -m.Alto * 0.46f, -m.Seg * 2f), m.Alto * 0.045f, m.Alto * 0.015f);
                    }
                    break;
                }
                case "tiburones-05":   // duende: pala plana sobre la boca, mandibula superior propia con dientes de aguja, cola baja y larga
                {
                    float y = m.Alto * 0.16f, z = m.Lh * 0.75f, t = m.Lh * 1.25f;
                    c.Lamina(cabeza, 0, m.Alto * 0.07f, new Vector3(-m.Ancho * 0.3f, y, z), new Vector3(-m.Ancho * 0.13f, y + m.Alto * 0.04f, z + t), new Vector3(0f, y + m.Alto * 0.04f, z + t * 1.08f),
                        new Vector3(m.Ancho * 0.13f, y + m.Alto * 0.04f, z + t), new Vector3(m.Ancho * 0.3f, y, z));
                    c.Punta(cabeza, new Vector3(0f, y, z + t * 1.08f));
                    var maxilar = c.Hueso("maxilar", cabeza, new Vector3(0f, -m.Alto * 0.22f, m.Lh * 0.5f));
                    c.Elip(maxilar, 1, new Vector3(m.Ancho * 0.24f, m.Alto * 0.07f, m.Lh * 0.34f), new Vector3(0f, 0f, m.Lh * 0.12f));
                    c.Elip(mandibula, 0, new Vector3(m.Ancho * 0.25f, m.Alto * 0.08f, m.Lh * 0.36f), boca + new Vector3(0f, -m.Alto * 0.04f, m.Lh * 0.47f));
                    for (int i = -3; i <= 3; i++)
                    {
                        float x = i * m.Ancho * 0.065f, fondo = m.Lh * (0.42f - 0.025f * i * i);
                        c.Tubo(maxilar, 1, new Vector3(x, 0f, fondo), new Vector3(x * 1.1f, -m.Alto * 0.17f, fondo + m.Lh * 0.05f), m.Alto * 0.022f, 0f);
                        c.Tubo(mandibula, 1, boca + new Vector3(x, -m.Alto * 0.04f, fondo + m.Lh * 0.35f), boca + new Vector3(x * 1.1f, m.Alto * 0.1f, fondo + m.Lh * 0.4f), m.Alto * 0.02f, 0f);
                    }
                    var caudal = c.Hueso("caudal");
                    float l = f.P(3) * m.H;
                    c.Lamina(caudal, 1, m.H * 0.012f, new Vector3(0f, m.Alto * 0.07f, 0f), new Vector3(0f, l * 0.2f, -l * 1.3f), new Vector3(0f, l * 0.02f, -l * 1.25f), new Vector3(0f, -m.Alto * 0.07f, 0f));
                    c.Lamina(caudal, 1, m.H * 0.012f, new Vector3(0f, 0f, -l * 0.05f), new Vector3(0f, -l * 0.25f, -l * 0.5f), new Vector3(0f, 0f, -l * 0.6f));
                    Agallas(c, tronco, m, 5);
                    AletasChicas(c, m, 0.14f, 0.34f);
                    break;
                }
                case "tiburones-06":   // sierra: dos barbillas a media sierra, dos dorsales, agallas
                {
                    float z = m.Lh * 0.9f + f.Buscar("sierra").NSeguro(0, 0.3f) * m.L * 0.45f;
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 2, new Vector3(s * m.Ancho * 0.1f, 0f, z), new Vector3(s * m.Ancho * 0.45f, -m.Alto * 0.4f, z - m.Alto * 0.15f), m.Alto * 0.04f, 0f);
                    // entre diente y diente grande de la sierra va uno chico
                    float largo = f.Buscar("sierra").NSeguro(0, 0.3f) * m.L;
                    for (int i = 0; i < 6; i++)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float zd = m.Lh + largo * (i + 0.5f) / 6.5f;
                            c.Tubo(cabeza, 2, new Vector3(s * m.Ancho * 0.11f, 0f, zd), new Vector3(s * m.Ancho * 0.21f, 0f, zd), m.Alto * 0.024f, 0f);
                        }
                    Agallas(c, tronco, m, 6);
                    AletasChicas(c, m, 0.42f, 0.2f);
                    break;
                }
                case "tiburones-07":   // angelote: ojos arriba, barbillas, aletas pelvicas anchas, dos dorsales chicas atras, motas
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 2, Vector3.one * m.Alto * 0.11f, new Vector3(s * m.Ancho * 0.18f, m.Alto * 0.4f, m.Lh * 0.55f));
                        c.Tubo(cabeza, 1, new Vector3(s * m.Ancho * 0.12f, -m.Alto * 0.1f, m.Lh), new Vector3(s * m.Ancho * 0.18f, -m.Alto * 0.25f, m.Lh * 1.3f), m.Alto * 0.05f, 0f);
                        c.Lamina(c.Hueso("v1"), 0, m.Alto * 0.12f, new Vector3(s * m.Ancho * 0.12f, 0f, m.Seg * 0.5f), new Vector3(s * m.Ancho * 0.64f, 0f, -m.Seg * 1.2f),
                            new Vector3(s * m.Ancho * 0.45f, 0f, -m.Seg * 2f), new Vector3(s * m.Ancho * 0.08f, 0f, -m.Seg * 1.3f));
                    }
                    for (int i = 3; i <= 4; i++)
                        c.Lamina(c.Hueso("v" + (i + 1)), 0, m.H * 0.03f, new Vector3(0f, m.Alto * 0.1f, 0f), new Vector3(0f, m.Alto * 0.6f, -m.Seg * 0.8f), new Vector3(0f, m.Alto * 0.1f, -m.Seg));
                    for (int i = 0; i < 10; i++)
                    {
                        float x = (i % 2 == 0 ? -1f : 1f) * m.Ancho * (0.1f + 0.08f * (i % 3)), z = m.L * (0.18f - 0.033f * i);
                        c.Elip(tronco, 2, new Vector3(m.Ancho * 0.035f, m.Alto * 0.05f, m.Ancho * 0.035f), new Vector3(x, Lomo(m, x, z), z));
                    }
                    break;
                }
            }
        }

        // El esqueleto pinta las aletas con el color de la panza; en un tiburon van del color del lomo:
        // se repiten sus mismos poligonos, apenas mas gruesos, en color 0.
        static void AletasDeLomo(CuerpoAnimal c, FichaAnimal f, M m)
        {
            float pec = f.P(4) * m.H, dor = f.P(5) * m.H, cau = f.P(3) * m.H, g = m.H * 0.018f;
            float ld = m.L * 0.22f * f.Buscar("dorsal").NSeguro(1, 1f);
            c.Lamina(c.Hueso("dorsal"), 0, g, new Vector3(0f, -m.Alto * 0.06f, ld * 0.6f), new Vector3(0f, dor, -ld * 0.35f), new Vector3(0f, -m.Alto * 0.08f, -ld * 0.55f));
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                c.Lamina(c.Hueso("aleta" + i), 0, m.H * 0.02f, new Vector3(0f, 0f, m.L * 0.05f), new Vector3(s * pec, -pec * 0.35f, -m.L * 0.08f),
                    new Vector3(s * pec * 0.55f, -pec * 0.25f, -m.L * 0.12f), new Vector3(0f, 0f, -m.L * 0.05f));
            }
            var cola = f.Buscar("cola");
            string forma = cola != null ? cola.S(0, "horquilla") : "horquilla";
            float lc = cau * cola.NSeguro(1, 0.8f);
            var caudal = c.Hueso("caudal");
            if (forma == "horquilla")
                for (int s = -1; s <= 1; s += 2) c.Lamina(caudal, 0, g, new Vector3(0f, 0f, lc * 0.05f), new Vector3(0f, s * cau * 0.55f, -lc), new Vector3(0f, s * cau * 0.18f, -lc * 0.75f), new Vector3(0f, 0f, -lc * 0.4f));
            else if (forma == "asimetrica")
            {
                c.Lamina(caudal, 0, g, new Vector3(0f, 0f, lc * 0.1f), new Vector3(0f, cau * 0.85f, -lc * 1.2f), new Vector3(0f, 0f, -lc * 0.45f));
                c.Lamina(caudal, 0, g, new Vector3(0f, 0f, lc * 0.1f), new Vector3(0f, 0f, -lc * 0.45f), new Vector3(0f, -cau * 0.35f, -lc * 0.7f));
            }
        }

        // Altura de la piel del lomo del tronco en (x, z), apenas por dentro para que la mancha apoye.
        static float Lomo(M m, float x, float z)
        {
            float a = x / (m.Ancho * 0.5f), b = (z - m.L * 0.05f) / (m.L * 0.22f);
            return m.Alto * 0.47f * Mathf.Sqrt(Mathf.Max(0.05f, 1f - a * a - b * b));
        }

        // Arco de dientes por debajo del hocico (fijos arriba, moviles en la mandibula).
        static void Dientes(CuerpoAnimal c, Transform cabeza, Transform mandibula, M m, int n, float largo)
        {
            var pivote = mandibula.localPosition;
            for (int i = 0; i < n; i++)
            {
                float a = Mathf.Lerp(-1.25f, 1.25f, i / (n - 1f));
                float x = Mathf.Sin(a) * m.Ancho * 0.34f, z = m.Lh * (0.62f + 0.34f * Mathf.Cos(a));
                float dz = (z - m.Lh * 0.38f) / (m.Lh * 0.68f), dx = x / (m.Ancho * 0.44f);
                float y = -m.Alto * 0.43f * Mathf.Sqrt(Mathf.Max(0.08f, 1f - dz * dz - dx * dx)) * 0.92f;
                c.Tubo(cabeza, 1, new Vector3(x, y, z), new Vector3(x * 1.06f, y - largo, z), largo * 0.34f, 0f);
                var b = new Vector3(x * 0.92f, y - largo * 0.9f, z - m.Lh * 0.05f) - pivote;
                c.Tubo(mandibula, 1, b, b + new Vector3(0f, largo * 0.8f, 0f), largo * 0.28f, 0f);
            }
        }

        static void Agallas(CuerpoAnimal c, Transform tronco, M m, int n)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < n; i++)
                {
                    float z = m.L * (0.175f - i * 0.022f), b = (z - m.L * 0.05f) / (m.L * 0.22f);
                    float x = s * m.Ancho * 0.492f * Mathf.Sqrt(1f - b * b);
                    c.Tubo(tronco, 2, new Vector3(x, m.Alto * 0.12f, z), new Vector3(x, -m.Alto * 0.15f, z - m.L * 0.012f), m.Alto * 0.016f, m.Alto * 0.016f);
                }
        }

        // Segunda dorsal (sobre v4) y aletas pelvicas (bajo v2). tam = alto relativo al del cuerpo.
        static void AletasChicas(CuerpoAnimal c, M m, float dorsal, float pelvica)
        {
            float a = m.Alto;
            c.Lamina(c.Hueso("v4"), 0, m.H * 0.012f, new Vector3(0f, a * 0.12f, 0f), new Vector3(0f, a * (0.22f + dorsal), -m.Seg * 1.1f), new Vector3(0f, a * 0.08f, -m.Seg * 1.2f));
            for (int s = -1; s <= 1; s += 2)
                c.Lamina(c.Hueso("v2"), 1, m.H * 0.012f, new Vector3(s * m.Ancho * 0.18f, -a * 0.25f, 0f), new Vector3(s * (m.Ancho * 0.25f + a * pelvica), -a * (0.3f + pelvica), -m.Seg * 1.2f),
                    new Vector3(s * m.Ancho * 0.15f, -a * 0.22f, -m.Seg * 1.1f));
        }

        // Hileras transversales de lunares claros pegados a la piel del lomo.
        static void Lunares(CuerpoAnimal c, FichaAnimal f, M m)
        {
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza");
            float r = m.Alto * 0.04f;
            var radios = new Vector3(r, r, r);
            for (int fila = 0; fila < 5; fila++)
                for (int k = -2; k <= 2; k++)
                {
                    float z = m.L * (0.14f - fila * 0.065f), x = k * m.Ancho * 0.16f + (fila % 2) * m.Ancho * 0.06f;
                    c.Elip(tronco, 1, radios, new Vector3(x, Lomo(m, x, z), z));
                }
            float frente = f.Buscar("cabezon").NSeguro(0, 1f);
            for (int k = -2; k <= 2; k++)
            {
                float x = k * m.Ancho * 0.14f, dx = x / (m.Ancho * 0.44f * frente);
                c.Elip(cabeza, 1, radios, new Vector3(x, m.Alto * 0.42f * frente * Mathf.Sqrt(1f - dx * dx), m.Lh * 0.38f));
            }
            float fin = f.Buscar("pedunculo").NSeguro(0, 0.14f);
            for (int i = 0; i < 4; i++)
            {
                float k = Mathf.Lerp(1f, fin, Mathf.Pow((i + 0.5f) / 6f, 1.2f));
                var h = c.Hueso("v" + (i + 1));
                for (int s = -1; s <= 1; s += 2) c.Elip(h, 1, radios * k, new Vector3(s * m.Ancho * 0.2f * k, m.Alto * 0.45f * k, -m.Seg * 0.5f));
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "asomar_cabeza_a_espiar":   // se para de cola, saca la cabeza del agua y mira a los costados
                {
                    float k = Suave(0f, 1f, t % 3.2f) * (1f - Suave(2.4f, 3.2f, t % 3.2f));
                    p.Cabeceo += -42f * k; p.Dy += 0.8f * k; p.CabezaGiro += 24f * k * Marchas.Seno(t * 0.625f); p.Cabeza += -8f * k; p.Boca += 16f * k;
                    p.Aleta = 14f + 22f * k; p.AletaFase = t * 0.625f; p.Onda = 5f + 7f * k; p.OndaFase = t * 0.9375f;
                    break;
                }
                case "barrer_fondo_con_martillo":   // cabeza baja que barre de lado a lado buscando rayas bajo la arena
                {
                    float a = Marchas.Seno(t * 0.9375f);
                    p.Cabeceo += 13f; p.Cabeza += 9f; p.CabezaGiro += 30f * a; p.Giro += -11f * Marchas.Seno(t * 0.9375f - 0.12f);
                    p.CabezaAlabeo += 12f * Marchas.Seno(t * 0.9375f + 0.25f); p.Onda = 9f; p.OndaFase = t * 0.9375f + 0.3f;
                    break;
                }
                case "filtrar_plancton_a_bocanadas":   // inclinado hacia arriba, traga agua y la saca por las agallas
                {
                    float a = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 0.625f);
                    float sale = 0.5f - 0.5f * Mathf.Cos((t * 0.625f - 0.3f) * Mathf.PI * 2f);
                    p.Cabeceo += -16f; p.Boca += 34f * a; p.Cabeza += -10f * a; p.Dz += 0.08f * a; p.Dy += 0.06f * a;
                    p.Girar("agallaI", 0f, 26f * sale); p.Girar("agallaD", 0f, -26f * sale);
                    p.Onda = 4f; p.OndaFase = t * 0.3125f; p.Aleta = 10f; p.AletaFase = t * 0.625f;
                    break;
                }
                case "latigazo_de_cola_sobre_la_cabeza":   // toma impulso, clava el morro y revolea la cola por encima para aturdir sardinas
                {
                    float u = t % 1.6f;
                    float carga = Suave(0f, 0.45f, u) * (1f - Suave(0.45f, 0.65f, u));
                    float golpe = Suave(0.45f, 0.85f, u) * (1f - Suave(0.95f, 1.6f, u));
                    float k = golpe - 0.18f * carga;
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), 21f * k);
                    p.Girar("caudal", 18f * k); p.Girar("latigo", 30f * (Suave(0.6f, 0.95f, u) * (1f - Suave(1f, 1.55f, u)) - carga * 0.4f));
                    p.Cabeceo += 24f * golpe - 8f * carga; p.Dy += 0.35f * Mathf.Max(golpe, carga); p.Dz += -0.15f * golpe; p.Cabeza += -8f * golpe;
                    p.Onda *= 1f - golpe; p.Aleta = 14f + 26f * golpe; p.AletaFase = 0.25f;
                    break;
                }
                case "disparar_mandibula":   // resortera: las dos mandibulas salen hacia adelante, muerde y vuelven
                {
                    float u = t % 1.6f;
                    float sale = Suave(0.3f, 0.52f, u) * (1f - Suave(0.9f, 1.3f, u));
                    float abre = Suave(0.2f, 0.45f, u) * (1f - Suave(0.6f, 0.8f, u));
                    p.Desplazar("maxilar", 0f, -0.04f * sale, 0.22f * sale);
                    p.Desplazar("mandibula", 0f, -0.05f * sale, 0.22f * sale);
                    p.Boca += 40f * abre + 6f * sale; p.Girar("maxilar", -12f * abre);
                    p.Cabeza += -18f * abre; p.Dz += 0.1f * sale; p.Onda = 4f; p.OndaFase = t * 0.625f;
                    break;
                }
                case "tajar_arena_con_la_sierra":   // tajos cortos y rapidos con la sierra, rolando la cabeza
                {
                    float a = Marchas.Seno(t * 1.5625f);
                    p.Cabeceo += 9f; p.Cabeza += 8f + 7f * Marchas.Seno(t * 0.625f); p.CabezaGiro += 22f * a;
                    p.CabezaAlabeo += 34f * Marchas.Seno(t * 1.5625f + 0.25f); p.Giro += -5f * a; p.Alabeo += 6f * Marchas.Seno(t * 0.625f);
                    p.Onda = 6f; p.OndaFase = t * 0.9375f;
                    break;
                }
                case "emboscada_desde_la_arena":   // se tapa de arena aleteando, espera quieto y estalla hacia arriba
                {
                    float u = t % 3.2f;
                    float tapa = 1f - Suave(0.8f, 1.2f, u);
                    float salto = Suave(1.7f, 1.95f, u) * (1f - Suave(2.3f, 3f, u));
                    p.Aleta = 11f * tapa * Suave(0f, 0.2f, u) + 14f * salto; p.AletaFase = salto > 0f ? 0.25f : u * 1.875f;
                    p.Onda = 7f * tapa; p.OndaFase = u * 1.875f; p.Dy = 0.55f * salto; p.Dz += 0.2f * salto;
                    p.Cabeceo += -22f * salto; p.Cabeza = -34f * salto; p.Boca = 4f + 48f * salto;
                    break;
                }
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // el angelote es chato y vive apoyado: casi no aletea, se impulsa con la cola
            if (f.Id == "tiburones-07") { p.Aleta *= 0.35f; p.Dy = Mathf.Max(p.Dy, 0f); }
        }

        // 0 antes de 'desde', 1 despues de 'hasta', con arranque y frenada suaves.
        static float Suave(float desde, float hasta, float x) => Mathf.SmoothStep(0f, 1f, (x - desde) / (hasta - desde));
    }
}
