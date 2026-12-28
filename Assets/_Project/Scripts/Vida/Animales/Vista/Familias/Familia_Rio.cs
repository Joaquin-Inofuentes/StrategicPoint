using UnityEngine;

namespace SP.Vida.Fauna
{
    // Peces de rio (esqueleto Pez, marcha "nado"). Color 0 lomo, 1 panza y aletas, 2 ojos y detalles.
    [FamiliaVida("rio", FamiliasAnimales.Mar)]
    public sealed class FamiliaRio : FamiliaAnimal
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
            float g = m.H * 0.02f, a = m.Alto, w = m.Ancho;
            switch (f.Id)
            {
                case "rio-01":   // piraña: quilla de panza, nuca alta, anal larga y aleta adiposa
                    c.Elip(tronco, 0, new Vector3(w * 0.42f, a * 0.52f, m.L * 0.19f), new Vector3(0f, a * 0.08f, m.L * 0.02f));
                    c.Elip(tronco, 1, new Vector3(w * 0.36f, a * 0.42f, m.L * 0.2f), new Vector3(0f, -a * 0.2f, m.L * 0.04f));
                    c.Elip(mandibula, 1, new Vector3(w * 0.32f, a * 0.11f, m.Lh * 0.32f), new Vector3(0f, -a * 0.02f, m.Lh * 0.62f));
                    c.Lamina(c.Hueso("v1"), 1, g, new Vector3(0f, -a * 0.3f, m.Seg * 0.6f), new Vector3(0f, -a * 0.72f, -m.Seg * 0.8f), new Vector3(0f, -a * 0.2f, -m.Seg * 2.4f));
                    c.Lamina(c.Hueso("v4"), 0, g, new Vector3(0f, a * 0.15f, 0f), new Vector3(0f, a * 0.38f, -m.Seg * 0.7f), new Vector3(0f, a * 0.1f, -m.Seg * 0.8f));
                    break;
                case "rio-02":   // anguila: aleta anal continua como una cinta bajo todo el cuerpo, cabeza chata y garganta naranja
                {
                    for (int i = 1; i <= 6; i++)
                    {
                        float k = Mathf.Lerp(1f, 0.3f, Mathf.Pow((i - 0.5f) / 6f, 1.2f));
                        c.Lamina(c.Hueso("v" + i), 0, g, new Vector3(0f, -a * 0.35f * k, 0f), new Vector3(0f, -a * 0.95f, -m.Seg * 0.1f),
                            new Vector3(0f, -a * 0.95f, -m.Seg * 1.05f), new Vector3(0f, -a * 0.3f * k, -m.Seg));
                    }
                    c.Elip(cabeza, 0, new Vector3(w * 0.58f, a * 0.3f, m.Lh * 0.6f), new Vector3(0f, a * 0.04f, m.Lh * 0.7f));
                    c.Elip(cabeza, 1, new Vector3(w * 0.45f, a * 0.24f, m.Lh * 0.65f), new Vector3(0f, -a * 0.24f, m.Lh * 0.35f));
                    for (int i = 1; i <= 6; i++)   // poros sensoriales a los lados
                    {
                        float k = Mathf.Lerp(1f, 0.3f, Mathf.Pow((i - 0.5f) / 6f, 1.2f));
                        for (int s = -1; s <= 1; s += 2) c.Elip(c.Hueso("v" + i), 1, new Vector3(w * 0.05f, a * 0.07f, a * 0.07f), new Vector3(s * w * 0.49f * k, a * 0.08f * k, -m.Seg * 0.5f));
                    }
                    break;
                }
                case "rio-03":   // siluro: cabeza de pala, dos bigotes largos con hueso, barbillas en el menton y anal larga
                {
                    c.Elip(cabeza, 0, new Vector3(w * 0.66f, a * 0.24f, m.Lh * 0.55f), new Vector3(0f, -a * 0.04f, m.Lh * 0.75f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var b = c.Hueso(s < 0 ? "bigoteI" : "bigoteD", cabeza, new Vector3(s * w * 0.42f, -a * 0.05f, m.Lh * 1.05f));
                        var codo = new Vector3(s * w * 0.75f, a * 0.15f, m.Lh * 0.15f);
                        var fin = new Vector3(s * w * 1.15f, -a * 0.3f, -m.Lh * 0.8f);
                        c.Tubo(b, 2, Vector3.zero, codo, a * 0.05f, a * 0.035f);
                        c.Tubo(b, 2, codo, fin, a * 0.035f, 0f);
                        c.Punta(b, fin);
                        for (int i = 0; i < 2; i++)
                            c.Tubo(mandibula, 2, new Vector3(s * w * (0.1f + 0.13f * i), -a * 0.05f, m.Lh * 0.7f), new Vector3(s * w * (0.16f + 0.2f * i), -a * 0.45f, m.Lh * 0.6f), a * 0.028f, 0f);
                    }
                    for (int i = 1; i <= 5; i++)   // moteado del lomo
                    {
                        float k = Mathf.Lerp(1f, 0.12f, Mathf.Pow((i - 0.5f) / 6f, 1.2f));
                        for (int s = -1; s <= 1; s += 2) c.Elip(c.Hueso("v" + i), 2, new Vector3(w * 0.07f * k, a * 0.08f * k, m.Seg * 0.22f), new Vector3(s * w * 0.36f * k, a * 0.33f * k, -m.Seg * (i % 2 == 0 ? 0.3f : 0.7f)));
                    }
                    for (int i = 1; i <= 4; i++)
                        c.Lamina(c.Hueso("v" + i), 1, g, new Vector3(0f, -a * 0.2f, 0f), new Vector3(0f, -a * 0.62f, -m.Seg * 0.3f), new Vector3(0f, -a * 0.56f, -m.Seg * 1.1f), new Vector3(0f, -a * 0.16f, -m.Seg));
                    break;
                }
                case "rio-04":   // esturion: hocico en lanza, boca en tubo abajo, barbillas, escudos en tres hileras
                {
                    c.Tubo(cabeza, 0, new Vector3(0f, 0f, m.Lh * 0.7f), new Vector3(0f, a * 0.06f, m.Lh * 2.1f), a * 0.3f, a * 0.03f);
                    c.Punta(cabeza, new Vector3(0f, a * 0.06f, m.Lh * 2.1f));
                    var tubo = c.Hueso("tubo_boca", cabeza, new Vector3(0f, -a * 0.2f, m.Lh * 0.8f));
                    c.Tubo(tubo, 1, new Vector3(0f, a * 0.1f, 0f), new Vector3(0f, -a * 0.18f, 0f), a * 0.14f, a * 0.11f);
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 0; i < 2; i++)
                            c.Tubo(cabeza, 2, new Vector3(s * w * (0.08f + 0.12f * i), -a * 0.18f, m.Lh * 1.3f), new Vector3(s * w * (0.12f + 0.16f * i), -a * 0.62f, m.Lh * 1.3f), a * 0.035f, 0f);
                    for (int i = 0; i < 4; i++) Escudo(c, tronco, m, new Vector3(0f, a * 0.45f, m.L * (0.19f - 0.085f * i)));
                    for (int i = 1; i <= 5; i++)
                    {
                        float k = Mathf.Lerp(1f, 0.18f, Mathf.Pow((i - 0.5f) / 6f, 1.2f));
                        var v = c.Hueso("v" + i);
                        Escudo(c, v, m, new Vector3(0f, a * 0.45f * k, -m.Seg * 0.5f));
                        for (int s = -1; s <= 1; s += 2) c.Elip(v, 1, new Vector3(w * 0.05f, a * 0.08f, m.Seg * 0.3f), new Vector3(s * w * 0.49f * k, 0f, -m.Seg * 0.5f));
                    }
                    break;
                }
                case "rio-05":   // salmon rojo: joroba de desove, cabeza verde, gancho en las dos mandibulas, adiposa y anal
                    c.Elip(tronco, 0, new Vector3(w * 0.32f, a * 0.46f, m.L * 0.14f), new Vector3(0f, a * 0.35f, m.L * 0.01f));
                    c.Elip(cabeza, 1, new Vector3(w * 0.47f, a * 0.34f, m.Lh * 0.55f), new Vector3(0f, -a * 0.02f, m.Lh * 0.52f));
                    c.Tubo(cabeza, 1, new Vector3(0f, a * 0.02f, m.Lh * 0.8f), new Vector3(0f, -a * 0.04f, m.Lh * 1.45f), a * 0.17f, a * 0.06f);
                    c.Tubo(cabeza, 1, new Vector3(0f, -a * 0.04f, m.Lh * 1.45f), new Vector3(0f, -a * 0.2f, m.Lh * 1.52f), a * 0.06f, 0f);
                    c.Tubo(mandibula, 1, new Vector3(0f, 0f, m.Lh * 0.6f), new Vector3(0f, a * 0.04f, m.Lh * 1.05f), a * 0.09f, a * 0.05f);
                    c.Tubo(mandibula, 1, new Vector3(0f, a * 0.04f, m.Lh * 1.05f), new Vector3(0f, a * 0.2f, m.Lh * 1.08f), a * 0.05f, 0f);
                    c.Lamina(c.Hueso("v4"), 0, g, new Vector3(0f, a * 0.15f, 0f), new Vector3(0f, a * 0.45f, -m.Seg), new Vector3(0f, a * 0.1f, -m.Seg * 0.9f));
                    c.Lamina(c.Hueso("v3"), 1, g, new Vector3(0f, -a * 0.3f, 0f), new Vector3(0f, -a * 0.75f, -m.Seg * 1.2f), new Vector3(0f, -a * 0.2f, -m.Seg * 1.6f));
                    break;
                case "rio-06":   // arapaima: cabeza de placa, dorsal y anal largas muy atras formando un remo, escamas rojas en la cola
                {
                    c.Elip(cabeza, 2, new Vector3(w * 0.36f, a * 0.14f, m.Lh * 0.55f), new Vector3(0f, a * 0.3f, m.Lh * 0.55f));
                    c.Tubo(mandibula, 0, new Vector3(0f, 0f, m.Lh * 0.3f), new Vector3(0f, a * 0.2f, m.Lh * 0.95f), a * 0.14f, a * 0.08f);
                    for (int i = 3; i <= 6; i++)
                    {
                        float k = Mathf.Lerp(1f, 0.35f, Mathf.Pow((i - 0.5f) / 6f, 1.2f)), alza = a * (0.18f + 0.1f * (i - 2));
                        var v = c.Hueso("v" + i);
                        for (int s = -1; s <= 1; s += 2)
                        {
                            c.Lamina(v, 1, g, new Vector3(0f, s * a * 0.4f * k, 0f), new Vector3(0f, s * (a * 0.4f * k + alza), -m.Seg * 0.5f),
                                new Vector3(0f, s * (a * 0.4f * k + alza), -m.Seg * 1.15f), new Vector3(0f, s * a * 0.35f * k, -m.Seg));
                            c.Elip(v, 1, new Vector3(w * 0.06f, a * 0.11f * k, m.Seg * 0.3f), new Vector3(s * w * 0.47f * k, 0f, -m.Seg * 0.5f));
                        }
                    }
                    break;
                }
                case "rio-07":   // arquero: lomo recto, hocico que apunta arriba, dorsal y anal atras, bandas negras y el chorro escondido
                {
                    c.Lamina(tronco, 0, w * 0.5f, new Vector3(0f, a * 0.1f, m.L * 0.42f), new Vector3(0f, a * 0.55f, -m.L * 0.12f), new Vector3(0f, a * 0.1f, -m.L * 0.14f));
                    c.Tubo(cabeza, 0, new Vector3(0f, a * 0.02f, m.Lh * 0.6f), new Vector3(0f, a * 0.3f, m.Lh * 1.45f), a * 0.2f, a * 0.04f);
                    c.Tubo(mandibula, 1, new Vector3(0f, a * 0.06f, m.Lh * 0.3f), new Vector3(0f, a * 0.55f, m.Lh * 1.2f), a * 0.11f, a * 0.04f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float alto = s > 0 ? 0.95f : 0.85f;
                        c.Lamina(c.Hueso("v1"), 1, g, new Vector3(0f, s * a * 0.35f, 0f), new Vector3(0f, s * a * alto, -m.Seg * 2.1f), new Vector3(0f, s * a * 0.55f, -m.Seg * 2.5f), new Vector3(0f, s * a * 0.22f, -m.Seg * 1.9f));
                        for (int i = 0; i < 3; i++)
                        {
                            float z = m.L * (0.15f - 0.11f * i), k = (z - m.L * 0.05f) / (m.L * 0.22f);
                            c.Elip(tronco, 2, new Vector3(w * 0.06f, a * 0.2f, m.L * 0.028f), new Vector3(s * w * 0.47f * Mathf.Sqrt(1f - k * k), a * 0.2f, z));
                        }
                    }
                    var chorro = c.Hueso("chorro", cabeza, new Vector3(0f, 0f, m.Lh * 0.5f));
                    for (int i = 0; i < 4; i++) c.Elip(chorro, 1, Vector3.one * a * (0.075f - 0.01f * i), new Vector3(0f, 0f, -i * a * 0.09f));
                    c.Punta(chorro, Vector3.zero);
                    break;
                }
            }
        }

        static void Escudo(CuerpoAnimal c, Transform h, M m, Vector3 p) =>
            c.Tubo(h, 1, p - new Vector3(0f, m.Alto * 0.06f, 0f), p + new Vector3(0f, m.Alto * 0.2f, -m.Alto * 0.08f), m.Alto * 0.13f, 0f);

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "castanetear_mandibulas_en_frenesi":   // dentelladas rapidas y sacudones de lado a lado para arrancar bocados
                {
                    float muerde = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 1.875f);
                    float a = Marchas.Seno(t * 1.25f);
                    p.Boca = 4f + 40f * muerde; p.Cabeza += -9f * muerde; p.Giro += 20f * a; p.CabezaAlabeo += 18f * Marchas.Seno(t * 1.25f + 0.25f);
                    p.Alabeo += 14f * Marchas.Seno(t * 0.625f); p.Dz += 0.14f * Marchas.Seno(t * 0.625f + 0.2f);
                    p.Onda = 14f; p.OndaFase = t * 1.875f; p.Aleta = 28f; p.AletaFase = t * 1.875f;
                    break;
                }
                case "descarga_electrica_enroscada":   // se cierra en U hasta acercar la cola a la cabeza y tiembla al descargar
                {
                    float u = t % 3.2f;
                    float k = Suave(0.1f, 1f, u) * (1f - Suave(2.4f, 3.1f, u));
                    float descarga = Suave(1f, 1.2f, u) * (1f - Suave(2.2f, 2.4f, u));
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), 0f, 27f * k + 5f * descarga * Marchas.Seno(t * 1.875f - i * 0.25f));
                    p.CabezaGiro += -22f * k + 7f * descarga * Marchas.Seno(t * 1.875f); p.Giro += -30f * k; p.Boca += 22f * descarga;
                    p.Onda *= 1f - k; p.Dy += 0.04f * k;
                    break;
                }
                case "varar_en_la_orilla_por_palomas":   // acecha, se lanza fuera del agua, atrapa y vuelve retorciendose
                {
                    float u = t % 3.2f;
                    float acecha = Suave(0f, 0.5f, u) * (1f - Suave(0.8f, 1f, u));
                    float sale = Suave(0.8f, 1.2f, u) * (1f - Suave(2.1f, 3.1f, u));
                    float abre = Suave(0.75f, 1f, u) * (1f - Suave(1.25f, 1.45f, u));
                    float retuerce = Suave(1.4f, 1.7f, u) * (1f - Suave(2.6f, 3f, u));
                    p.Dz += -0.12f * acecha + 0.6f * sale; p.Dy += 0.16f * sale; p.Cabeceo += -14f * sale; p.Cabeza += -16f * sale;
                    p.Boca = 4f + 40f * abre; p.Giro += 17f * retuerce * Marchas.Seno(u * 1.25f); p.Alabeo += 28f * retuerce * Marchas.Seno(u * 0.625f);
                    p.Onda = 5f + 18f * retuerce; p.OndaFase = t * 1.25f;
                    float bigote = 28f * sale - 18f * acecha;
                    p.Girar("bigoteI", 0f, -bigote - 12f * Marchas.Seno(t * 0.9375f)); p.Girar("bigoteD", 0f, bigote - 12f * Marchas.Seno(t * 0.9375f));
                    break;
                }
                case "hozar_el_lecho_con_barbillas":   // nariz abajo, avanza tanteando y saca la boca en tubo para aspirar
                {
                    float aspira = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 1.25f);
                    float a = Marchas.Seno(t * 0.625f);
                    p.Cabeceo += 17f; p.Cabeza += 8f + 9f * Marchas.Seno(t * 1.25f + 0.25f); p.CabezaGiro += 15f * a; p.Dz += 0.12f * Marchas.Seno(t * 0.3125f);
                    p.Desplazar("tubo_boca", 0f, -0.045f * aspira, 0f); p.Girar("tubo_boca", 25f * aspira); p.Boca += 18f * aspira;
                    for (int i = 4; i <= 6; i++) p.Girar(Nombres.De("v", i), 9f);
                    p.Onda = 8f; p.OndaFase = t * 0.625f; p.Aleta = 22f; p.AletaFase = t * 0.9375f;
                    break;
                }
                case "remontar_cascada_de_un_salto":   // carga doblado, sale disparado en arco y cae de cabeza coleando
                {
                    float u = t % 3.2f;
                    float carga = Suave(0f, 0.5f, u) * (1f - Suave(0.6f, 0.85f, u));
                    float aire = Mathf.Clamp01((u - 0.7f) / 1.8f);
                    float arco = Mathf.Sin(aire * Mathf.PI);
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), 0f, 10f * carga);
                    p.Dy += 1.4f * arco - 0.1f * carga; p.Dz += -0.25f * carga + 0.3f * arco;
                    p.Cabeceo += -48f * Mathf.Sin(aire * Mathf.PI * 2f); p.Alabeo += 20f * arco;
                    p.Onda = 5f + 17f * arco; p.OndaFase = t * 1.875f; p.Aleta = 14f - 30f * arco; p.AletaFase = 0.25f; p.Boca = 4f + 18f * arco;
                    break;
                }
                case "boquear_aire_en_la_superficie":   // sube en diagonal, traga aire de golpe y se hunde con un coletazo
                {
                    float u = t % 3.2f;
                    float sube = Suave(0f, 1.2f, u) * (1f - Suave(1.9f, 3.1f, u));
                    float boqueo = Suave(1f, 1.25f, u) * (1f - Suave(1.4f, 1.65f, u));
                    float coletazo = Suave(1.6f, 1.95f, u) * (1f - Suave(2.1f, 2.7f, u));
                    p.Dy += 0.5f * sube; p.Cabeceo += -30f * sube + 52f * coletazo; p.Cabeza += -15f * boqueo; p.Boca = 4f + 42f * boqueo;
                    p.Alabeo += 24f * coletazo;
                    for (int i = 3; i <= 6; i++) p.Girar(Nombres.De("v", i), 16f * coletazo);
                    p.Girar("caudal", 20f * coletazo);
                    p.Onda = 6f; p.OndaFase = t * 0.625f; p.Aleta = 24f; p.AletaFase = t * 0.625f;
                    break;
                }
                case "escupir_chorro_a_un_insecto":   // apunta quieto hacia arriba, aprieta las agallas y escupe dos chorros
                {
                    float u = t % 1.6f;
                    float apunta = Suave(0f, 0.6f, t % 3.2f) * (1f - Suave(2.7f, 3.2f, t % 3.2f));
                    float golpe = Suave(0.4f, 0.55f, u) * (1f - Suave(0.7f, 1f, u));
                    float vuelo = u > 0.5f && u < 1.2f ? (u - 0.5f) / 0.7f : 0f;
                    p.Cabeceo += -40f * apunta; p.Dy += 0.25f * apunta; p.Cabeza += -12f * golpe; p.Dz += -0.14f * golpe; p.Boca = 4f + 24f * golpe;
                    p.Desplazar("chorro", 0f, 0.25f * vuelo * vuelo, 2.2f * vuelo);
                    p.Aleta = 30f; p.AletaFase = t * 1.875f; p.Onda = 3f + 8f * golpe; p.OndaFase = t * 0.9375f;
                    break;
                }
            }
        }

        // 0 antes de 'desde', 1 despues de 'hasta', con arranque y frenada suaves.
        static float Suave(float desde, float hasta, float x) => Mathf.SmoothStep(0f, 1f, (x - desde) / (hasta - desde));
    }
}
