using UnityEngine;

namespace SP.Vida.Fauna
{
    // Peces abisales (esqueleto Pez, marcha "nado").
    // Color 0 cuerpo, 1 panza / membranas, 2 ojos, dientes y luces.
    [FamiliaVida("abisales", FamiliasAnimales.Mar)]
    public sealed class FamiliaAbisales : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, L = f.P(0) * H, alto = f.P(1) * H, ancho = f.P(2) * H;
            float lh = L * 0.24f * f.Buscar("cabezalarga").NSeguro(0, 1f), seg = L * 0.56f / 6f;
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var mandibula = c.Hueso("mandibula");
            switch (f.Id)
            {
                case "abisales-01":   // rape: colmillos de aguja arriba, mandibula saliente, espinitas
                    for (int i = -3; i <= 3; i++)
                    {
                        float x = i * ancho * 0.12f, z = lh * (0.98f - 0.025f * i * i);
                        c.Tubo(cabeza, 2, new Vector3(x, -alto * 0.08f, z), new Vector3(x * 1.1f, -alto * (i % 2 == 0 ? 0.34f : 0.24f), z + lh * 0.08f), alto * 0.028f, 0f);
                    }
                    c.Elip(mandibula, 0, new Vector3(ancho * 0.4f, alto * 0.11f, lh * 0.34f), new Vector3(0f, -alto * 0.09f, lh * 0.45f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(tronco, 1, new Vector3(s * ancho * 0.3f, alto * 0.35f, -L * 0.05f), new Vector3(s * ancho * 0.46f, alto * 0.55f, -L * 0.14f), alto * 0.04f, 0f);
                    break;
                case "abisales-02":   // vibora: radio dorsal con luz, fotoforos, aleta adiposa y anal
                {
                    float t = f.Buscar("radio").NSeguro(0, 1.5f) * H;
                    var radio = c.Hueso("radio", tronco, new Vector3(0f, alto * 0.45f, L * 0.08f));
                    var codo = new Vector3(0f, t, -t * 0.15f); var fin = new Vector3(0f, t * 1.15f, t * 0.6f);
                    c.Tubo(radio, 0, Vector3.zero, codo, alto * 0.07f, alto * 0.04f);
                    c.Tubo(radio, 0, codo, fin, alto * 0.04f, alto * 0.025f);
                    c.Elip(radio, 2, Vector3.one * alto * 0.13f, fin); c.Punta(radio, fin);
                    for (int i = 0; i < 5; i++)
                        c.Elip(c.Hueso("v" + (i + 1)), 2, Vector3.one * alto * 0.055f, new Vector3(0f, -alto * 0.44f * (1f - i * 0.13f), -seg * 0.5f));
                    c.Lamina(c.Hueso("v5"), 1, H * 0.012f, new Vector3(0f, 0f, 0f), new Vector3(0f, -alto * 0.7f, -seg), new Vector3(0f, -alto * 0.1f, -seg * 0.9f));
                    break;
                }
                case "abisales-03":   // pelicano: mandibulas larguisimas y bolsa colgante; luz en la punta del latigo
                {
                    float k = f.Buscar("bolsa").NSeguro(0, 1f);
                    float largo = L * 0.32f * k;
                    var maxilar = c.Hueso("maxilar", cabeza, new Vector3(0f, 0f, lh * 0.5f));
                    c.Tubo(maxilar, 0, Vector3.zero, new Vector3(0f, alto * 0.18f, largo), alto * 0.16f, alto * 0.04f);
                    c.Punta(maxilar, new Vector3(0f, alto * 0.18f, largo));
                    c.Tubo(mandibula, 0, Vector3.zero, new Vector3(0f, -alto * 0.45f, largo * 1.05f), alto * 0.1f, alto * 0.04f);
                    c.Elip(mandibula, 1, new Vector3(ancho * 0.6f, alto * 0.5f, largo * 0.55f), new Vector3(0f, -alto * 0.38f, largo * 0.4f), new Vector3(12f, 0f, 0f));
                    c.Punta(mandibula, new Vector3(0f, -alto * 0.45f, largo * 1.05f));
                    float cau = f.P(3) * H;
                    c.Elip(c.Hueso("caudal"), 2, Vector3.one * alto * 0.14f, new Vector3(0f, 0f, -cau * 2f));
                    c.Punta(c.Hueso("caudal"), new Vector3(0f, 0f, -cau * 2f));
                    break;
                }
                case "abisales-04":   // hacha: quilla ventral filosa, ojos telescopicos hacia arriba y fotoforos en la panza
                {
                    float q = f.Buscar("quilla").NSeguro(0, 0.4f) * H;
                    c.Lamina(tronco, 0, H * 0.035f, new Vector3(0f, -alto * 0.2f, L * 0.3f), new Vector3(0f, -alto * 0.5f - q, L * 0.12f),
                        new Vector3(0f, -alto * 0.5f - q * 0.7f, -L * 0.04f), new Vector3(0f, -alto * 0.2f, -L * 0.14f));
                    for (int i = 0; i < 5; i++)
                        c.Elip(tronco, 2, Vector3.one * alto * 0.05f, new Vector3(0f, -alto * 0.5f - q * (0.95f - i * 0.09f), L * (0.13f - i * 0.04f)));
                    float t = f.Buscar("telescopio").NSeguro(0, 0.25f) * H;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var p0 = new Vector3(s * ancho * 0.25f, alto * 0.22f, lh * 0.55f);
                        var p1 = p0 + new Vector3(s * ancho * 0.12f, t, t * 0.25f);
                        c.Tubo(cabeza, 1, p0, p1, alto * 0.08f, alto * 0.1f);
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.1f, p1);
                    }
                    break;
                }
                case "abisales-05":   // tripode: dos radios pelvicos y uno caudal hasta el fondo; pectorales como antenas
                {
                    float z = f.Buscar("zancos").NSeguro(0, 0.85f) * H;
                    float g = H * 0.012f;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var zanco = c.Hueso(s < 0 ? "zancoI" : "zancoD", tronco, new Vector3(s * ancho * 0.25f, -alto * 0.35f, L * 0.1f));
                        var pie = new Vector3(s * z * 0.34f, -z, L * 0.08f);
                        c.Tubo(zanco, 1, Vector3.zero, pie, g * 1.5f, g);
                        c.Punta(zanco, pie);
                        var antena = c.Hueso(s < 0 ? "antenaI" : "antenaD", tronco, new Vector3(s * ancho * 0.45f, alto * 0.1f, L * 0.15f));
                        for (int i = 0; i < 3; i++)
                        {
                            var fin = new Vector3(s * z * (0.18f + 0.1f * i), z * (0.62f - 0.14f * i), L * (0.14f - 0.05f * i));
                            c.Tubo(antena, 1, Vector3.zero, fin, g, g * 0.4f);
                            if (i == 0) c.Punta(antena, fin);
                        }
                    }
                    float cola = z + alto * 0.05f;
                    var pata = new Vector3(0f, -cola, -seg * 2.2f);
                    c.Tubo(c.Hueso("v5"), 1, new Vector3(0f, -alto * 0.1f, 0f), pata, g * 1.5f, g);
                    c.Punta(c.Hueso("v5"), pata);
                    break;
                }
                case "abisales-06":   // cabeza transparente: cupula, ojos en tubo que giran y aletas anchas y planas
                {
                    float k = f.Buscar("cupula").NSeguro(0, 1f);
                    c.Elip(cabeza, 1, new Vector3(ancho * 0.52f, alto * 0.48f, lh * 0.62f) * k, new Vector3(0f, alto * 0.34f, lh * 0.3f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var ojo = c.Hueso(s < 0 ? "ojoI" : "ojoD", cabeza, new Vector3(s * ancho * 0.2f, alto * 0.45f, lh * 0.3f));
                        var tope = new Vector3(0f, alto * 0.55f, 0f);
                        c.Tubo(ojo, 0, Vector3.zero, tope, alto * 0.11f, alto * 0.15f);
                        c.Elip(ojo, 2, Vector3.one * alto * 0.17f, tope);
                        c.Punta(ojo, tope);
                        c.Lamina(c.Hueso("v2"), 1, H * 0.03f, new Vector3(s * ancho * 0.2f, -alto * 0.3f, 0f), new Vector3(s * ancho * 1.1f, -alto * 0.45f, -seg * 1.5f),
                            new Vector3(s * ancho * 0.7f, -alto * 0.45f, -seg * 2.4f), new Vector3(s * ancho * 0.15f, -alto * 0.25f, -seg * 1.2f));
                    }
                    c.Tubo(cabeza, 0, new Vector3(0f, -alto * 0.12f, lh * 0.7f), new Vector3(0f, -alto * 0.05f, lh * 1.45f), alto * 0.2f, alto * 0.07f);
                    break;
                }
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float u = t % 3.2f;
            switch (clip)
            {
                case "menear_senuelo_luminoso":   // quieto salvo el señuelo; cuando la presa llega, abre la boca de golpe
                {
                    float abre = Suave(2f, 2.3f, u) * (1f - Suave(2.6f, 3.1f, u));
                    p.Girar("linterna", 30f * Marchas.Seno(t * 1.25f), 0f, 34f * Marchas.Seno(t * 0.625f));
                    p.Boca += 3f + 42f * abre; p.Cabeza += -16f * abre; p.Dz += 0.12f * abre;
                    p.Onda = 3f; p.OndaFase = t * 0.3125f; p.Aleta = 24f; p.AletaFase = t * 1.5625f;
                    break;
                }
                case "desencajar_craneo_para_morder":   // levanta el craneo, baja la mandibula y adelanta el radio como caña
                {
                    float a = Suave(0.3f, 1f, u) * (1f - Suave(1.9f, 2.2f, u));
                    float muerde = Suave(1.9f, 2.15f, u) * (1f - Suave(2.5f, 3.1f, u));
                    p.Cabeza += -34f * a + 12f * muerde; p.Boca += 55f * a; p.Girar("radio", 48f * a - 20f * muerde);
                    p.Dz += -0.15f * a + 0.35f * muerde; p.Onda = 5f + 8f * muerde; p.OndaFase = t * 0.9375f;
                    break;
                }
                case "embolsar_agua_con_la_bocaza":   // abre la boca como un paracaidas, la mantiene llena y la estruja; la luz de la cola parpadea
                {
                    float a = Suave(0.2f, 1.2f, u) * (1f - Suave(2f, 2.9f, u));
                    p.Boca += 48f * a; p.Girar("maxilar", -32f * a);
                    p.Cabeceo += -12f * a; p.Dy += 0.12f * a;
                    p.Girar("caudal", 25f * Marchas.Seno(t * 1.25f), 30f * Marchas.Seno(t * 0.625f));
                    p.Onda = 11f; p.OndaFase = t * 0.625f;
                    break;
                }
                case "subir_temblando_hacia_el_plancton":   // sube de nariz, a tirones cortos, con las aletas vibrando
                {
                    float sube = Suave(0f, 1.6f, u) * (1f - Suave(2.1f, 3.2f, u));
                    p.Dy += 1f * sube; p.Cabeceo += -30f * sube; p.Alabeo += 16f * Marchas.Seno(t * 0.625f);
                    p.Giro += 9f * Marchas.Seno(t * 1.875f); p.Aleta = 38f; p.AletaFase = t * 1.875f;
                    p.Onda = 8f; p.OndaFase = t * 1.875f; p.Boca += 10f * sube;
                    break;
                }
                case "otear_corriente_sobre_zancos":   // plantado: abre las antenas pectorales contra la corriente y las repasa
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.9375f);
                    p.Girar("antenaI", 34f * a, 18f * b, 16f * b); p.Girar("antenaD", -34f * a, 18f * b, 16f * b);
                    p.CabezaGiro += 18f * Marchas.Seno(t * 0.3125f); p.Cabeza += -7f * Mathf.Max(0f, a); p.Boca += 8f + 8f * b;
                    p.Dy = 0f; p.Onda = 0f; p.Aleta = 6f; p.AletaFase = t * 0.625f;
                    break;
                }
                case "girar_ojos_tubulares":   // los ojos pasan de mirar arriba a mirar al frente mientras se para casi vertical
                {
                    float k = Suave(0.4f, 1.3f, u) * (1f - Suave(2.2f, 3.1f, u));
                    p.Girar("ojoI", 75f * k); p.Girar("ojoD", 75f * k);
                    p.Cabeceo += -48f * k; p.Dy += 0.3f * k;
                    p.Aleta = 26f; p.AletaFase = t * 0.9375f; p.AlaBarrido = 22f * k; p.Onda = 4f; p.OndaFase = t * 0.625f;
                    break;
                }
            }
        }

        static float Suave(float desde, float hasta, float x) => Mathf.SmoothStep(0f, 1f, (x - desde) / (hasta - desde));
    }
}
