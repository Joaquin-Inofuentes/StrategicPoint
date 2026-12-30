using UnityEngine;

namespace SP.Vida.Fauna
{
    // Rayas y peces planos (esqueleto Pez). Las rayas baten las pectorales; el lenguado ondula de arriba a abajo.
    // Color 0 lomo, 1 panza, 2 ojos, motas y aguijon.
    [FamiliaVida("rayas", FamiliasAnimales.Mar)]
    public sealed class FamiliaRayas : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, L = f.P(0) * H, alto = f.P(1) * H, ancho = f.P(2) * H, pec = f.P(4) * H;
            float lh = L * 0.24f * f.Buscar("cabezalarga").NSeguro(0, 1f), seg = L * 0.56f / 6f;
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza");
            switch (f.Id)
            {
                case "rayas-01":   // manta: puntas de ala en guadaña, aletas cefalicas, hombros anchos
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var ala = c.Hueso("aleta" + i);
                        c.Lamina(ala, 0, alto * 0.12f, new Vector3(s * pec * 0.55f, alto * 0.2f, L * 0.09f), new Vector3(s * pec * 1.18f, alto * 0.2f, -L * 0.2f),
                            new Vector3(s * pec * 0.6f, alto * 0.2f, -L * 0.08f));
                        var cef = c.Hueso(i == 0 ? "cefalicaI" : "cefalicaD", cabeza, new Vector3(s * ancho * 0.34f, -alto * 0.1f, lh * 0.95f));
                        c.Tubo(cef, 0, Vector3.zero, new Vector3(s * ancho * 0.06f, 0f, lh * 0.8f), alto * 0.16f, alto * 0.1f);
                        c.Tubo(cef, 1, new Vector3(s * ancho * 0.06f, 0f, lh * 0.8f), new Vector3(-s * ancho * 0.08f, -alto * 0.08f, lh * 1.25f), alto * 0.1f, alto * 0.02f);
                        c.Punta(cef, new Vector3(-s * ancho * 0.08f, -alto * 0.08f, lh * 1.25f));
                        // manchas claras de los hombros
                        c.Elip(tronco, 1, new Vector3(ancho * 0.17f, alto * 0.06f, L * 0.08f), new Vector3(s * ancho * 0.24f, alto * 0.47f, L * 0.08f));
                    }
                    Agallas(c, tronco, ancho, alto, L, 0.475f);
                    break;
                case "rayas-02":   // latigo: morro en punta, ojos y espiraculos arriba, aguijon aserrado en la cola
                {
                    c.Lamina(cabeza, 0, alto * 0.25f, new Vector3(-ancho * 0.42f, 0f, lh * 0.2f), new Vector3(0f, 0f, lh * 1.55f), new Vector3(ancho * 0.42f, 0f, lh * 0.2f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.13f, new Vector3(s * ancho * 0.2f, alto * 0.42f, lh * 0.55f));
                        c.Elip(cabeza, 1, new Vector3(alto * 0.1f, alto * 0.05f, alto * 0.14f), new Vector3(s * ancho * 0.2f, alto * 0.44f, lh * 0.2f));
                    }
                    var v3 = c.Hueso("v3");
                    c.Tubo(v3, 2, new Vector3(0f, alto * 0.2f, 0f), new Vector3(0f, alto * 0.75f, -seg * 2.6f), alto * 0.09f, 0f);
                    c.Punta(v3, new Vector3(0f, alto * 0.75f, -seg * 2.6f));
                    break;
                }
                case "rayas-03":   // torpedo: disco redondo, motas, dos dorsales y cola gruesa
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var ala = c.Hueso("aleta" + i);
                        var p = new Vector3[9];
                        for (int k = 0; k < 9; k++)
                        {
                            float a = Mathf.PI * k / 8f;
                            var enTronco = new Vector3(s * (ancho * 0.3f + Mathf.Sin(a) * (pec + ancho * 0.1f)), 0f, L * 0.1f + Mathf.Cos(a) * L * 0.4f);
                            p[k] = enTronco - new Vector3(ala.localPosition.x, 0f, ala.localPosition.z) + new Vector3(0f, alto * 0.22f, 0f);
                        }
                        c.Lamina(ala, 0, alto * 0.3f, p);
                        for (int k = 0; k < 5; k++)
                        {
                            float a = Mathf.PI * (k + 0.5f) / 5f, r = k % 2 == 0 ? 0.7f : 0.4f;
                            c.Elip(ala, 2, new Vector3(alto * 0.13f, alto * 0.05f, alto * 0.13f),
                                new Vector3(s * Mathf.Sin(a) * pec * r, alto * 0.39f, Mathf.Cos(a) * L * 0.4f * r));
                        }
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.08f, new Vector3(s * ancho * 0.14f, alto * 0.42f, lh * 0.5f));
                    }
                    c.Lamina(c.Hueso("v5"), 0, H * 0.03f, new Vector3(0f, alto * 0.1f, 0f), new Vector3(0f, alto * 0.65f, -seg * 0.9f), new Vector3(0f, alto * 0.1f, -seg * 1.1f));
                    break;
                }
                case "rayas-04":   // guitarra: morro en cuña, segunda dorsal y espinas en el lomo
                {
                    c.Lamina(cabeza, 0, alto * 0.24f, new Vector3(-ancho * 0.55f, 0f, lh * 0.1f), new Vector3(-ancho * 0.07f, 0f, lh * 2.1f),
                        new Vector3(ancho * 0.07f, 0f, lh * 2.1f), new Vector3(ancho * 0.55f, 0f, lh * 0.1f));
                    c.Punta(cabeza, new Vector3(0f, 0f, lh * 2.1f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.1f, new Vector3(s * ancho * 0.22f, alto * 0.4f, lh * 0.55f));
                        c.Elip(cabeza, 1, new Vector3(alto * 0.1f, alto * 0.05f, alto * 0.14f), new Vector3(s * ancho * 0.22f, alto * 0.43f, lh * 0.2f));   // espiraculos
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.04f, new Vector3(s * ancho * 0.1f, -alto * 0.2f, lh * 1.2f));   // narinas
                    }
                    c.Lamina(c.Hueso("v4"), 1, H * 0.02f, new Vector3(0f, alto * 0.15f, 0f), new Vector3(0f, alto * 0.95f, -seg * 1.1f), new Vector3(0f, alto * 0.1f, -seg * 1.2f));
                    Agallas(c, tronco, ancho, alto, L, 0.4f);
                    for (int s = -1; s <= 1; s += 2)   // aletas pelvicas
                        c.Lamina(c.Hueso("v1"), 0, H * 0.02f, new Vector3(s * ancho * 0.2f, -alto * 0.2f, seg * 0.3f), new Vector3(s * ancho * 0.85f, -alto * 0.3f, -seg * 1.4f),
                            new Vector3(s * ancho * 0.15f, -alto * 0.2f, -seg * 1.2f));
                    for (int i = 0; i < 9; i++)
                    {
                        float z = L * (0.14f - i * 0.03f);
                        c.Tubo(tronco, 2, new Vector3(0f, alto * 0.44f, z), new Vector3(0f, alto * 0.62f, z - L * 0.02f), alto * 0.07f, 0f);
                    }
                    break;
                }
                case "rayas-05":   // lenguado: ovalo chato con aleta todo el borde (en tramos, que ondulan con la columna)
                {
                    float W = ancho * 0.72f;
                    float Borde(float z) { float k = (z + L * 0.11f) / (L * 0.6f); return W * Mathf.Sqrt(Mathf.Max(0.06f, 1f - k * k)); }
                    void Tramo(Transform h, float origen, float desde, float hasta)
                    {
                        float medio = (desde + hasta) * 0.5f, g = alto * 0.45f;
                        c.Lamina(h, 0, g, new Vector3(-Borde(desde), 0f, desde - origen), new Vector3(-Borde(medio), 0f, medio - origen), new Vector3(-Borde(hasta), 0f, hasta - origen),
                            new Vector3(Borde(hasta), 0f, hasta - origen), new Vector3(Borde(medio), 0f, medio - origen), new Vector3(Borde(desde), 0f, desde - origen));
                    }
                    Tramo(cabeza, L * 0.17f, L * 0.17f, L * 0.47f);
                    Tramo(tronco, 0f, -L * 0.1f, L * 0.17f);
                    for (int i = 0; i < 6; i++) Tramo(c.Hueso("v" + (i + 1)), -L * 0.1f - i * seg, -L * 0.1f - (i + 1) * seg, -L * 0.1f - i * seg);
                    c.Elip(cabeza, 2, Vector3.one * alto * 0.2f, new Vector3(ancho * 0.08f, alto * 0.52f, lh * 0.75f));
                    c.Elip(cabeza, 2, Vector3.one * alto * 0.2f, new Vector3(ancho * 0.3f, alto * 0.5f, lh * 0.3f));
                    for (int i = 0; i < 4; i++)
                        c.Elip(tronco, 2, new Vector3(ancho * 0.07f, alto * 0.05f, ancho * 0.07f),
                            new Vector3((i % 2 == 0 ? -1f : 1f) * ancho * (0.15f + 0.08f * (i % 3)), alto * 0.5f, L * (0.12f - 0.04f * i)));
                    break;
                }
            }
        }

        // Cinco pares de agallas en la panza.
        static void Agallas(CuerpoAnimal c, Transform tronco, float ancho, float alto, float L, float hondo)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 5; i++)
                {
                    float z = L * (0.15f - i * 0.028f);
                    c.Tubo(tronco, 2, new Vector3(s * ancho * 0.12f, -alto * hondo, z), new Vector3(s * ancho * 0.28f, -alto * hondo * 0.9f, z - L * 0.012f), alto * 0.02f, alto * 0.02f);
                }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "voltereta_filtradora":   // vuelta completa hacia atras, boca abierta, para juntar plancton
                {
                    float u = (t % 3.2f) / 3.2f, s = Mathf.SmoothStep(0f, 1f, u), abre = Mathf.Sin(u * Mathf.PI);
                    p.Cabeceo += -360f * s; p.Dy += 0.45f * (1f - Mathf.Cos(s * Mathf.PI * 2f)); p.Dz += 0.35f * Mathf.Sin(s * Mathf.PI * 2f);
                    p.Boca += 34f * abre; p.Girar("cefalicaI", 26f * abre, -20f * abre); p.Girar("cefalicaD", 26f * abre, 20f * abre);
                    p.Aleta = 24f; p.AletaFase = t * 0.625f; p.Onda = 3f;
                    break;
                }
                case "arquear_aguijon_sobre_lomo":   // levanta la cola por encima del lomo y clava dos veces
                {
                    float u = t % 1.6f, k = Suave(0.1f, 0.55f, u) * (1f - Suave(0.95f, 1.5f, u));
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), 22f * k);
                    p.Girar("caudal", 18f * Suave(0.5f, 0.75f, u) * (1f - Suave(0.8f, 1.2f, u)));
                    p.Cabeceo += 9f * k; p.Dy += 0.12f * k;
                    p.Aleta = 16f; p.AletaFase = t * 1.25f; p.AlaDesfase = 10f * Marchas.Seno(t * 0.625f); p.Onda *= 1f - k;
                    break;
                }
                case "envolver_y_electrocutar":   // se abalanza, envuelve con el disco y tiembla mientras descarga
                {
                    float u = t % 3.2f;
                    float envuelve = Suave(0.3f, 0.8f, u) * (1f - Suave(2.4f, 3f, u));
                    float descarga = Suave(0.7f, 0.95f, u) * (1f - Suave(2.2f, 2.5f, u));
                    p.Aleta *= 1f - envuelve;
                    p.AlaSube += -42f * envuelve + 11f * descarga * Marchas.Seno(t * 1.875f);
                    p.AlaBarrido += -24f * envuelve;
                    p.Dz += 0.5f * envuelve; p.Dy += 0.3f * envuelve; p.Cabeceo += 22f * envuelve;
                    p.Alabeo += 10f * descarga * Marchas.Seno(t * 1.875f + 0.25f); p.Boca += 30f * descarga;
                    p.Girar("v4", 0f, 14f * descarga * Marchas.Seno(t * 1.875f));
                    break;
                }
                case "hozar_almejas_con_el_morro":   // morro clavado, empuja a golpecitos y tritura conchas
                {
                    p.Cabeceo += 24f; p.Dy += 0.22f + 0.12f * Marchas.Seno(t * 1.25f); p.Dz += 0.1f * Marchas.Seno(t * 1.25f + 0.25f);
                    p.Cabeza += 13f * Marchas.Seno(t * 1.25f + 0.25f); p.CabezaGiro += 15f * Marchas.Seno(t * 0.625f);
                    p.Boca = 18f + 15f * Marchas.Seno(t * 1.875f);
                    p.Onda = 11f; p.OndaFase = t * 0.625f; p.Aleta = 20f; p.AletaFase = t * 1.25f;
                    break;
                }
                case "sacudir_arena_para_enterrarse":   // olas rapidas de todo el cuerpo mientras gira despacio y se asienta
                {
                    p.Onda = 16f; p.OndaFase = t * 1.5625f;
                    p.Cabeza += -15f * Marchas.Seno(t * 1.5625f + 0.3f); p.Cabeceo += 7f * Marchas.Seno(t * 1.5625f);
                    p.Alabeo += 9f * Marchas.Seno(t * 0.625f); p.Giro += 24f * Marchas.Seno(t * 0.3125f);
                    p.Aleta = 30f; p.AletaFase = t * 1.5625f; p.Dy += 0.05f * Mathf.Abs(Marchas.Seno(t * 0.78125f));
                    break;
                }
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // la manta vuela con las alas; las demas rayas casi no mueven la cola al nadar
            if (f.Id == "rayas-01") { p.Aleta *= 1.3f; p.Onda *= 0.4f; }
            else if (f.Id == "rayas-02" || f.Id == "rayas-03") p.Onda *= 0.6f;
        }

        // 0 antes de 'desde', 1 despues de 'hasta', con arranque y frenada suaves.
        static float Suave(float desde, float hasta, float x) => Mathf.SmoothStep(0f, 1f, (x - desde) / (hasta - desde));
    }
}
