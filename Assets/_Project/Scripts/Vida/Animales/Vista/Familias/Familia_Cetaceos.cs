using UnityEngine;

namespace SP.Vida.Fauna
{
    // Cetaceos (esqueleto Pez, marcha "ondula": la cola es horizontal y bate de arriba a abajo).
    // Color 0 lomo, 1 panza / garganta / manchas, 2 ojos y detalles.
    [FamiliaVida("cetaceos", FamiliasAnimales.Mar)]
    public sealed class FamiliaCetaceos : FamiliaAnimal
    {
        // Medidas del cuerpo, las mismas que usa el esqueleto.
        struct M
        {
            public float H, L, Alto, Ancho, Lh, Seg, Cau, Pec, Dor;
            public M(FichaAnimal f)
            {
                H = f.Alto; L = f.P(0) * H; Alto = f.P(1) * H; Ancho = f.P(2) * H; Cau = f.P(3) * H; Pec = f.P(4) * H; Dor = f.P(5) * H;
                Lh = L * 0.24f * f.Buscar("cabezalarga").NSeguro(0, 1f); Seg = L * 0.56f / 6f;
            }
        }

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var m = new M(f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var mandibula = c.Hueso("mandibula");
            // las piezas de mandibula se miden desde la cabeza, este donde este su bisagra
            var boca = -mandibula.localPosition;
            AletasDelLomo(c, f, m);
            switch (f.Id)
            {
                case "cetaceos-01":   // azul: rostro plano en U, resguardo del espiraculo, garganta con surcos, dorsal minima muy atras
                {
                    c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.44f, m.Alto * 0.14f, m.Lh * 0.62f), new Vector3(0f, m.Alto * 0.04f, m.Lh * 0.78f));
                    c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.1f, m.Alto * 0.1f, m.Lh * 0.18f), new Vector3(0f, m.Alto * 0.42f, m.Lh * 0.42f));
                    var bolsa = c.Hueso("bolsa", mandibula, boca + new Vector3(0f, -m.Alto * 0.24f, m.Lh * 0.35f));
                    c.Elip(bolsa, 1, new Vector3(m.Ancho * 0.42f, m.Alto * 0.22f, m.Lh * 0.95f));
                    for (int i = -3; i <= 3; i++)
                    {
                        float x = i * m.Ancho * 0.1f, y = -m.Alto * 0.21f * Mathf.Sqrt(1f - i * i / 18f);
                        c.Tubo(bolsa, 0, new Vector3(x * 0.6f, y * 0.75f, m.Lh * 0.7f), new Vector3(x, y, 0f), m.Alto * 0.012f, m.Alto * 0.012f);
                        c.Tubo(bolsa, 0, new Vector3(x, y, 0f), new Vector3(x * 0.6f, y * 0.75f, -m.Lh * 0.7f), m.Alto * 0.012f, m.Alto * 0.012f);
                    }
                    c.Lamina(c.Hueso("v4"), 0, m.H * 0.02f, new Vector3(0f, m.Alto * 0.14f, m.Seg * 0.5f), new Vector3(0f, m.Alto * 0.22f + m.Dor, -m.Seg * 0.6f), new Vector3(0f, m.Alto * 0.1f, -m.Seg * 0.5f));
                    break;
                }
                case "cetaceos-02":   // jorobada: tuberculos en cabeza y aletas, joroba, menton, cola dentada
                {
                    for (int i = 0; i < 5; i++)
                        for (int s = -1; s <= 1; s++)
                        {
                            float z = m.Lh * (0.45f + i * 0.13f), dz = (z - m.Lh * 0.38f) / (m.Lh * 0.68f), x = s * m.Ancho * 0.2f * (1f - i * 0.1f);
                            float y = m.Alto * 0.43f * Mathf.Sqrt(Mathf.Max(0.05f, 1f - dz * dz - x * x / (m.Ancho * m.Ancho * 0.19f)));
                            c.Elip(cabeza, 0, Vector3.one * m.Alto * 0.04f, new Vector3(x, y, z));
                        }
                    c.Elip(mandibula, 0, new Vector3(m.Ancho * 0.16f, m.Alto * 0.11f, m.Lh * 0.18f), boca + new Vector3(0f, -m.Alto * 0.28f, m.Lh * 0.95f));
                    c.Elip(c.Hueso("v2"), 0, new Vector3(m.Ancho * 0.18f, m.Alto * 0.22f, m.Seg * 0.9f), new Vector3(0f, m.Alto * 0.34f, -m.Seg * 0.3f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var aleta = c.Hueso("aleta" + i);
                        for (int k = 1; k <= 5; k++)
                        {
                            float u = k / 5.5f;
                            c.Elip(aleta, 0, Vector3.one * m.H * 0.055f, new Vector3(s * m.Pec * u, -m.Pec * 0.35f * u, m.L * (0.05f - 0.13f * u)));
                        }
                    }
                    var caudal = c.Hueso("caudal");
                    for (int k = -4; k <= 4; k++)
                    {
                        float x = k * m.Cau * 0.11f, z = -m.Cau * 0.75f * (0.4f + 0.55f * Mathf.Abs(k) / 4.5f);
                        c.Tubo(caudal, 0, new Vector3(x, 0f, z), new Vector3(x * 1.08f, 0f, z - m.Cau * 0.14f), m.H * 0.03f, 0f);
                    }
                    break;
                }
                case "cetaceos-03":   // cachalote: cabezota cuadrada, mandibula en vara con dientes, lomo arrugado
                {
                    float z0 = m.Lh * 0.1f, z1 = m.Lh * 1.5f, y = m.Alto * 0.08f;
                    c.Caja(cabeza, 0, new Vector3(m.Ancho * 0.66f, m.Alto * 0.72f, z1 - z0), new Vector3(0f, y, (z0 + z1) * 0.5f));
                    c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.34f, m.Alto * 0.37f, m.Lh * 0.18f), new Vector3(0f, y, z1));
                    c.Punta(cabeza, new Vector3(0f, y, z1 + m.Lh * 0.18f));
                    c.Tubo(mandibula, 1, boca + new Vector3(0f, -m.Alto * 0.32f, m.Lh * 0.2f), boca + new Vector3(0f, -m.Alto * 0.36f, m.Lh * 1.3f), m.Alto * 0.085f, m.Alto * 0.045f);
                    for (int i = 0; i < 6; i++)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            var p = boca + new Vector3(s * m.Alto * 0.045f, -m.Alto * 0.28f, m.Lh * (0.6f + i * 0.13f));
                            c.Tubo(mandibula, 1, p, p + new Vector3(0f, m.Alto * 0.09f, 0f), m.Alto * 0.02f, 0f);
                        }
                    c.Elip(cabeza, 2, new Vector3(m.Ancho * 0.06f, m.Alto * 0.02f, m.Lh * 0.08f), new Vector3(-m.Ancho * 0.18f, y + m.Alto * 0.36f, z1 - m.Lh * 0.1f));
                    for (int i = 1; i <= 4; i++)
                    {
                        float k = 1f - i * 0.14f;
                        c.Elip(c.Hueso("v" + i), 0, new Vector3(m.Ancho * 0.1f, m.Alto * (i == 2 ? 0.14f : 0.07f), m.Seg * 0.35f), new Vector3(0f, m.Alto * 0.47f * k, -m.Seg * 0.5f));
                    }
                    break;
                }
                case "cetaceos-04":   // orca: manchas del ojo y del flanco, montura gris, pectorales en remo
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, new Vector3(m.Ancho * 0.05f, m.Alto * 0.09f, m.Lh * 0.24f), new Vector3(s * m.Ancho * 0.4f, m.Alto * 0.16f, m.Lh * 0.32f));
                        c.Elip(c.Hueso("v1"), 1, new Vector3(m.Ancho * 0.07f, m.Alto * 0.18f, m.Seg * 1.1f), new Vector3(s * m.Ancho * 0.43f, -m.Alto * 0.1f, -m.Seg * 0.4f));
                        var aleta = c.Hueso("aleta" + (s < 0 ? 0 : 1));
                        c.Lamina(aleta, 0, m.H * 0.03f, new Vector3(0f, 0f, m.L * 0.05f), new Vector3(s * m.Pec * 0.7f, -m.Pec * 0.3f, m.L * 0.02f),
                            new Vector3(s * m.Pec, -m.Pec * 0.42f, -m.L * 0.07f), new Vector3(s * m.Pec * 0.75f, -m.Pec * 0.34f, -m.L * 0.15f), new Vector3(0f, 0f, -m.L * 0.07f));
                        c.Elip(tronco, 2, new Vector3(m.Ancho * 0.14f, m.Alto * 0.07f, m.L * 0.05f), new Vector3(s * m.Ancho * 0.2f, m.Alto * 0.42f, -m.L * 0.08f));
                    }
                    break;
                }
                case "cetaceos-05":   // nariz de botella: pico, melon suave, dorsal en hoz
                {
                    float y = -m.Alto * 0.08f;
                    c.Tubo(cabeza, 0, new Vector3(0f, y, m.Lh * 0.8f), new Vector3(0f, y - m.Alto * 0.04f, m.Lh * 1.6f), m.Alto * 0.14f, m.Alto * 0.07f);
                    c.Tubo(mandibula, 1, boca + new Vector3(0f, y - m.Alto * 0.12f, m.Lh * 0.7f), boca + new Vector3(0f, y - m.Alto * 0.11f, m.Lh * 1.65f), m.Alto * 0.085f, m.Alto * 0.045f);
                    c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.3f, m.Alto * 0.28f, m.Lh * 0.34f), new Vector3(0f, m.Alto * 0.08f, m.Lh * 0.66f));
                    c.Punta(cabeza, new Vector3(0f, y, m.Lh * 1.65f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        // franja clara del flanco y mancha oscura del ojo
                        c.Elip(tronco, 1, new Vector3(m.Ancho * 0.05f, m.Alto * 0.13f, m.L * 0.14f), new Vector3(s * m.Ancho * 0.47f, -m.Alto * 0.08f, m.L * 0.03f));
                        c.Elip(c.Hueso("v1"), 1, new Vector3(m.Ancho * 0.05f, m.Alto * 0.1f, m.Seg), new Vector3(s * m.Ancho * 0.41f, -m.Alto * 0.05f, -m.Seg * 0.5f));
                        c.Elip(cabeza, 2, new Vector3(m.Ancho * 0.03f, m.Alto * 0.05f, m.Lh * 0.18f), new Vector3(s * m.Ancho * 0.42f, m.Alto * 0.08f, m.Lh * 0.46f));
                    }
                    float ld = m.L * 0.22f, top = m.Alto * 0.45f;
                    var d = c.Hueso("dorsal");
                    c.Lamina(d, 0, m.H * 0.03f, new Vector3(0f, -m.Alto * 0.06f, ld * 0.6f), new Vector3(0f, m.Dor * 0.85f, -ld * 0.2f), new Vector3(0f, m.Dor * 0.55f, -ld * 0.45f), new Vector3(0f, -m.Alto * 0.06f, -ld * 0.2f));
                    c.Lamina(d, 0, m.H * 0.03f, new Vector3(0f, m.Dor * 0.85f, -ld * 0.2f), new Vector3(0f, m.Dor * 1.05f, -ld * 0.9f), new Vector3(0f, m.Dor * 0.55f, -ld * 0.45f));
                    break;
                }
                case "cetaceos-06":   // beluga: melon redondo movil, pico cortito, cresta del lomo, pectorales redondas vueltas hacia arriba
                {
                    var melon = c.Hueso("melon", cabeza, new Vector3(0f, m.Alto * 0.22f, m.Lh * 0.72f));
                    c.Elip(melon, 0, new Vector3(m.Ancho * 0.3f, m.Alto * 0.33f, m.Lh * 0.5f));
                    c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.18f, m.Alto * 0.09f, m.Lh * 0.32f), new Vector3(0f, -m.Alto * 0.13f, m.Lh * 1.12f));
                    c.Elip(mandibula, 1, new Vector3(m.Ancho * 0.16f, m.Alto * 0.07f, m.Lh * 0.3f), boca + new Vector3(0f, -m.Alto * 0.25f, m.Lh * 1.05f));
                    c.Punta(cabeza, new Vector3(0f, -m.Alto * 0.13f, m.Lh * 1.44f));
                    for (int i = 1; i <= 3; i++) c.Elip(c.Hueso("v" + i), 1, new Vector3(m.Ancho * 0.06f, m.Alto * 0.06f, m.Seg * 0.5f), new Vector3(0f, m.Alto * 0.48f * (1f - i * 0.14f), -m.Seg * 0.5f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Elip(c.Hueso("aleta" + i), 1, new Vector3(m.Pec * 0.3f, m.H * 0.04f, m.Pec * 0.45f), new Vector3(s * m.Pec * 0.75f, -m.Pec * 0.2f, -m.L * 0.07f), new Vector3(0f, 0f, s * 25f));
                    }
                    break;
                }
                case "cetaceos-07":   // narval: colmillo en espiral, cola en abanico, motas
                {
                    var a = new Vector3(-m.Ancho * 0.08f, -m.Alto * 0.1f, m.Lh * 0.9f);
                    float largo = m.L * 0.55f, sube = largo * 0.12f;
                    var colmillo = c.Hueso("colmillo", cabeza, a);
                    var fin = new Vector3(0f, sube, largo);
                    c.Tubo(colmillo, 1, Vector3.zero, fin, m.Alto * 0.07f, 0f);
                    for (int i = 0; i < 12; i++)
                    {
                        float u = i / 14f, g = i * 2.1f, r = m.Alto * 0.07f * (1f - u);
                        var p = fin * u + new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f) * r * 0.7f;
                        c.Elip(colmillo, 1, Vector3.one * r * 0.55f, p);
                    }
                    c.Punta(colmillo, fin);
                    var caudal = c.Hueso("caudal");
                    for (int s = -1; s <= 1; s += 2)
                        c.Lamina(caudal, 0, m.H * 0.03f, new Vector3(0f, 0f, 0f), new Vector3(s * m.Cau * 0.5f, 0f, -m.Cau * 0.25f), new Vector3(s * m.Cau * 0.52f, 0f, -m.Cau * 0.55f),
                            new Vector3(s * m.Cau * 0.25f, 0f, -m.Cau * 0.68f), new Vector3(0f, 0f, -m.Cau * 0.45f));
                    c.Punta(caudal, new Vector3(0f, 0f, -m.Cau * 0.68f));
                    for (int i = 0; i < 12; i++)
                    {
                        float z = m.L * (0.15f - 0.024f * i), x = (i % 2 == 0 ? -1f : 1f) * m.Ancho * (0.08f + 0.09f * (i % 3));
                        float u = x / (m.Ancho * 0.5f), v = (z - m.L * 0.05f) / (m.L * 0.22f);
                        c.Elip(tronco, 2, new Vector3(m.Ancho * 0.05f, m.Alto * 0.05f, m.Ancho * 0.06f), new Vector3(x, m.Alto * 0.47f * Mathf.Sqrt(Mathf.Max(0.05f, 1f - u * u - v * v)), z));
                    }
                    break;
                }
                case "cetaceos-08":   // boto: pico fino y larguisimo con cerdas, frente alta, cresta baja y larga, remos anchos
                {
                    float y = -m.Alto * 0.12f, z = m.Lh * 2.1f;
                    c.Tubo(cabeza, 0, new Vector3(0f, y, m.Lh * 0.75f), new Vector3(0f, y - m.Alto * 0.12f, z), m.Alto * 0.1f, m.Alto * 0.045f);
                    c.Tubo(mandibula, 1, boca + new Vector3(0f, y - m.Alto * 0.11f, m.Lh * 0.7f), boca + new Vector3(0f, y - m.Alto * 0.19f, z), m.Alto * 0.065f, m.Alto * 0.04f);
                    c.Punta(cabeza, new Vector3(0f, y - m.Alto * 0.12f, z));
                    for (int i = 2; i <= 3; i++) c.Elip(c.Hueso("v" + i), 1, new Vector3(m.Ancho * 0.3f, m.Alto * 0.16f, m.Seg * 0.8f), new Vector3(0f, -m.Alto * 0.22f, -m.Seg * 0.5f));
                    for (int i = 0; i < 4; i++)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            var p = new Vector3(s * m.Alto * 0.05f, y - m.Alto * 0.04f - i * m.Alto * 0.02f, m.Lh * (1.15f + i * 0.24f));
                            c.Tubo(cabeza, 2, p, p + new Vector3(s * m.Alto * 0.09f, m.Alto * 0.07f, 0f), m.Alto * 0.012f, 0f);
                        }
                    c.Elip(cabeza, 0, new Vector3(m.Ancho * 0.28f, m.Alto * 0.28f, m.Lh * 0.28f), new Vector3(0f, m.Alto * 0.18f, m.Lh * 0.66f));
                    c.Lamina(c.Hueso("v1"), 0, m.H * 0.03f, new Vector3(0f, m.Alto * 0.3f, m.Seg), new Vector3(0f, m.Alto * 0.42f + m.Dor, -m.Seg * 0.6f), new Vector3(0f, m.Alto * 0.22f, -m.Seg * 2f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso("aleta" + i), 0, m.H * 0.035f, new Vector3(0f, 0f, m.L * 0.04f), new Vector3(s * m.Pec * 0.8f, -m.Pec * 0.3f, 0f),
                            new Vector3(s * m.Pec, -m.Pec * 0.38f, -m.L * 0.14f), new Vector3(s * m.Pec * 0.45f, -m.Pec * 0.2f, -m.L * 0.19f), new Vector3(0f, 0f, -m.L * 0.06f));
                    }
                    break;
                }
            }
        }

        // El esqueleto pinta las aletas con el color de la panza; aqui van del color del lomo (menos las blancas de la jorobada):
        // se repiten sus mismos poligonos, apenas mas gruesos, en color 0.
        static void AletasDelLomo(CuerpoAnimal c, FichaAnimal f, M m)
        {
            float g = m.H * 0.022f;
            if (f.Id != "cetaceos-02")
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    c.Lamina(c.Hueso("aleta" + i), 0, g, new Vector3(0f, 0f, m.L * 0.05f), new Vector3(s * m.Pec, -m.Pec * 0.35f, -m.L * 0.08f),
                        new Vector3(s * m.Pec * 0.55f, -m.Pec * 0.25f, -m.L * 0.12f), new Vector3(0f, 0f, -m.L * 0.05f));
                }
            if (m.Dor > 0.001f)
            {
                float ld = m.L * 0.22f;
                c.Lamina(c.Hueso("dorsal"), 0, g, new Vector3(0f, -m.Alto * 0.06f, ld * 0.6f), new Vector3(0f, m.Dor, -ld * 0.35f), new Vector3(0f, -m.Alto * 0.08f, -ld * 0.55f));
            }
            var cola = f.Buscar("cola");
            if (cola != null && cola.S(0, "horquilla") == "horquilla")
            {
                float lc = m.Cau * cola.N(1, 0.8f);
                var caudal = c.Hueso("caudal");
                for (int s = -1; s <= 1; s += 2)
                    c.Lamina(caudal, 0, g, new Vector3(0f, 0f, lc * 0.05f), new Vector3(s * m.Cau * 0.55f, 0f, -lc), new Vector3(s * m.Cau * 0.18f, 0f, -lc * 0.75f), new Vector3(0f, 0f, -lc * 0.4f));
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "engullir_krill_de_costado":   // embiste rolando de lado, abre la boca, la garganta se infla y filtra
                {
                    float u = t % 3.2f;
                    float rola = Suave(0.1f, 0.9f, u) * (1f - Suave(2.3f, 3.1f, u));
                    float abre = Suave(0.5f, 1.1f, u) * (1f - Suave(1.5f, 2.1f, u));
                    float llena = Suave(0.8f, 1.5f, u) * (1f - Suave(2.0f, 3.1f, u));
                    p.Alabeo = 70f * rola; p.Boca = 4f + 52f * abre; p.Cabeza = -14f * abre; p.Dz += 0.14f * abre; p.Cabeceo = -12f * rola;
                    p.Desplazar("bolsa", 0f, -0.3f * llena, 0f);
                    p.Girar("bolsa", 16f * llena);
                    p.Onda = 8f; p.OndaFase = t * 0.625f; p.Aleta = 24f * rola; p.AletaFase = 0.25f;
                    break;
                }
                case "palmear_el_agua_con_la_aleta":   // de costado, levanta la aleta larga y la azota contra la superficie
                {
                    float u = t % 1.6f;
                    float sube = Suave(0f, 0.9f, u) * (1f - Suave(0.95f, 1.3f, u));
                    p.Alabeo = 48f + 10f * sube; p.Aleta = 0f;
                    p.Girar("aleta1", 0f, 0f, -30f + 105f * sube);
                    p.Girar("aleta0", 0f, 0f, 14f * Marchas.Seno(t * 0.625f));
                    p.Dy += 0.12f * sube; p.Cabeza = 6f - 10f * sube; p.Onda = 7f; p.OndaFase = t * 0.625f + 0.2f;
                    break;
                }
                case "dormir_colgado_en_vertical":   // cabeza arriba, inmovil, meciendose apenas y chasqueando
                {
                    float a = Marchas.Seno(t * 0.3125f);
                    p.Cabeceo = -76f + 7f * a; p.Alabeo = 16f * Marchas.Seno(t * 0.3125f + 0.25f); p.Dy += 0.3f + 0.08f * a;
                    p.Boca = 9f + 9f * Marchas.Seno(t * 1.25f); p.Aleta = 20f * a; p.AletaFase = 0.25f;
                    p.Onda = 3f; p.OndaFase = t * 0.3125f; p.Cabeza = 0f;
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), 4f * Marchas.Seno(t * 0.625f - i * 0.1f));
                    break;
                }
                case "coletazo_que_levanta_olas":   // clava la cabeza, alza la cola fuera del agua y la descarga de golpe
                {
                    float u = t % 1.6f;
                    float alza = Suave(0f, 0.75f, u) * (1f - Suave(0.8f, 1.05f, u));
                    float golpe = Suave(0.8f, 1.05f, u) * (1f - Suave(1.15f, 1.6f, u));
                    float k = alza - 0.45f * golpe;
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), 13f * k);
                    p.Girar("caudal", 26f * k);
                    p.Cabeceo = 30f * alza; p.Cabeza = -12f * alza; p.Dy += 0.3f * alza; p.Onda = 0f; p.Aleta = 14f + 24f * golpe; p.AletaFase = 0.25f;
                    p.Boca = 3f + 20f * golpe;
                    break;
                }
                case "caminar_erguido_sobre_la_cola":   // de pie sobre el agua, bate la cola rapido, retrocede y asiente
                {
                    float u = t % 3.2f;
                    float k = Suave(0f, 0.7f, u) * (1f - Suave(2.4f, 3.2f, u));
                    p.Cabeceo = (-68f + 9f * Marchas.Seno(t * 1.25f)) * k; p.Dy += (0.9f + 0.12f * Marchas.Seno(t * 1.25f)) * k; p.Dz += -0.3f * Suave(0.6f, 2.4f, u) * k;
                    p.Onda = 5f + 12f * k; p.OndaFase = t * 1.5625f; p.Cabeza = 17f * k * Marchas.Seno(t * 1.25f + 0.25f); p.Boca = 4f + 20f * k * Mathf.Abs(Marchas.Seno(t * 0.9375f));
                    p.Aleta = 14f + 16f * k; p.AletaFase = t * 1.5625f;
                    break;
                }
                case "cantar_torciendo_el_cuello":   // mira a todos lados torciendo el cuello, el melon cambia de forma y la boca parlotea
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.CabezaGiro = 34f * a; p.CabezaAlabeo = 20f * Marchas.Seno(t * 0.625f + 0.25f); p.Cabeza = -8f + 14f * Marchas.Seno(t * 1.25f);
                    p.Boca = 14f + 14f * Marchas.Seno(t * 1.875f); p.Giro = -9f * a;
                    p.Desplazar("melon", 0f, 0.035f * Marchas.Seno(t * 1.25f), 0.02f * Marchas.Seno(t * 1.25f));
                    p.Girar("melon", 12f * Marchas.Seno(t * 1.25f));
                    p.Onda = 7f; p.OndaFase = t * 0.3125f; p.Aleta = 24f; p.AletaFase = t * 0.9375f;
                    break;
                }
                case "esgrimir_el_colmillo_en_alto":   // cabeza en alto, cruza el colmillo de lado a lado con golpes secos
                {
                    float a = Marchas.Seno(t * 0.9375f), b = Marchas.Seno(t * 1.875f);
                    p.Cabeceo = -24f; p.Cabeza = -13f + 9f * b; p.CabezaGiro = 24f * a; p.Giro = 10f * a; p.CabezaAlabeo = -16f * b;
                    p.Dy += 0.2f; p.Dz += 0.07f * b; p.Onda = 11f; p.OndaFase = t * 0.9375f + 0.5f; p.Aleta = 18f; p.AletaFase = t * 0.9375f;
                    break;
                }
                case "nadar_panza_arriba_hurgando":   // se da vuelta entero y barre el fondo con el pico doblando el cuello
                {
                    float u = t % 3.2f;
                    float vuelta = Suave(0f, 0.8f, u) * (1f - Suave(2.4f, 3.2f, u));
                    p.Alabeo = 175f * vuelta; p.Cabeza = -20f * vuelta + 10f * Marchas.Seno(t * 1.875f) * vuelta;
                    p.CabezaGiro = 28f * vuelta * Marchas.Seno(t * 1.25f); p.Boca = 10f + 10f * Marchas.Seno(t * 1.875f);
                    p.Onda = 10f; p.OndaFase = t * 0.9375f; p.Aleta = 30f; p.AletaFase = t * 0.625f;
                    break;
                }
            }
        }

        // 0 antes de 'desde', 1 despues de 'hasta', con arranque y frenada suaves.
        static float Suave(float desde, float hasta, float x) => Mathf.SmoothStep(0f, 1f, (x - desde) / (hasta - desde));
    }
}
