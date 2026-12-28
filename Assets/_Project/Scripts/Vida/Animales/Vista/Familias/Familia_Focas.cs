using UnityEngine;

namespace SP.Vida.Fauna
{
    // Focas y sirenios. Las focas (marcha paso) se arrastran; manati y dugongo (marcha ondula) nadan con la cola horizontal.
    [FamiliaVida("focas", FamiliasAnimales.Mar)]
    public sealed class FamiliaFocas : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, L = f.P(0) * H, alto = f.P(1) * H, ancho = f.P(2) * H;
            float lh = L * 0.24f * f.Buscar("cabezalarga").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var v1 = c.Hueso("v1");
            float piso = -(alto * 0.5f + H * 0.02f);   // altura del suelo vista desde el tronco
            switch (f.Id)
            {
                case "focas-01":   // foca: manchas en el lomo y cuello corto y gordo
                    c.Elip(tronco, 0, new Vector3(ancho * 0.46f, alto * 0.45f, L * 0.1f), new Vector3(0f, alto * 0.02f, L * 0.18f));
                    for (int i = 0; i < 9; i++)
                    {
                        float x = (i % 3 - 1) * ancho * 0.22f, z = L * (0.18f - 0.03f * i);
                        c.Elip(tronco, 2, new Vector3(ancho * 0.05f, alto * 0.04f, ancho * 0.06f), new Vector3(x, alto * (i % 3 == 1 ? 0.48f : 0.43f), z));
                    }
                    break;

                case "focas-02":   // leon marino: cuello erguido y aletas delanteras largas en las que se apoya
                {
                    var alta = new Vector3(0f, alto * 1.15f, L * 0.22f);
                    c.Tubo(tronco, 0, new Vector3(0f, 0f, L * 0.08f), alta, alto * 0.48f, alto * 0.3f);
                    cabeza.localPosition = alta;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        // ojos grandes, almohadillas del hocico y hombros
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.09f, new Vector3(s * ancho * 0.36f, alto * 0.13f, lh * 0.6f));
                        c.Elip(cabeza, 1, new Vector3(ancho * 0.14f, alto * 0.11f, lh * 0.2f), new Vector3(s * ancho * 0.11f, -alto * 0.1f, lh * 0.95f));
                        c.Elip(tronco, 0, new Vector3(ancho * 0.22f, alto * 0.3f, L * 0.08f), new Vector3(s * ancho * 0.3f, -alto * 0.05f, L * 0.1f));
                        c.Tubo(cabeza, 1, new Vector3(s * ancho * 0.36f, alto * 0.2f, lh * 0.15f), new Vector3(s * ancho * 0.62f, alto * 0.38f, -lh * 0.15f), alto * 0.07f, 0f);
                        var aleta = c.Hueso(s < 0 ? "aleta0" : "aleta1");
                        float y = piso - aleta.localPosition.y;
                        c.Tubo(aleta, 1, Vector3.zero, new Vector3(s * ancho * 0.45f, y + H * 0.04f, L * 0.03f), alto * 0.17f, alto * 0.11f);
                        c.Lamina(aleta, 1, H * 0.035f, new Vector3(s * ancho * 0.3f, y, 0f), new Vector3(s * ancho * 0.55f, y, L * 0.16f), new Vector3(s * ancho * 1.0f, y, L * 0.1f), new Vector3(s * ancho * 0.65f, y, -L * 0.02f));
                    }
                    break;
                }

                case "focas-03":   // morsa: joroba, pliegues del cuello y almohadilla de bigotes
                    c.Elip(tronco, 0, new Vector3(ancho * 0.45f, alto * 0.5f, L * 0.15f), new Vector3(0f, alto * 0.3f, L * 0.08f));
                    for (int i = 0; i < 2; i++)
                        c.Elip(tronco, 1, new Vector3(ancho * (0.44f - 0.05f * i), alto * (0.48f - 0.05f * i), L * 0.022f), new Vector3(0f, alto * 0.05f, L * (0.19f + 0.045f * i)));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, new Vector3(ancho * 0.19f, alto * 0.17f, lh * 0.3f), new Vector3(s * ancho * 0.14f, -alto * 0.12f, lh * 0.92f));
                        var aleta = c.Hueso(s < 0 ? "aleta0" : "aleta1");
                        float y = piso - aleta.localPosition.y;
                        c.Lamina(aleta, 1, H * 0.05f, new Vector3(0f, 0f, L * 0.04f), new Vector3(s * ancho * 0.45f, y, L * 0.12f), new Vector3(s * ancho * 0.55f, y, -L * 0.02f), new Vector3(0f, 0f, -L * 0.05f));
                    }
                    break;

                case "focas-04":   // elefante marino: pecho alzado y trompa que cuelga
                {
                    var alta = new Vector3(0f, alto * 0.85f, L * 0.2f);
                    c.Tubo(tronco, 0, new Vector3(0f, -alto * 0.05f, L * 0.06f), alta, alto * 0.5f, alto * 0.36f);
                    cabeza.localPosition = alta;
                    var trompa = c.Hueso("trompa", cabeza, new Vector3(0f, 0f, lh * 0.95f));
                    c.Tubo(trompa, 1, Vector3.zero, new Vector3(0f, -alto * 0.12f, lh * 0.45f), alto * 0.2f, alto * 0.16f);
                    c.Tubo(trompa, 1, new Vector3(0f, -alto * 0.12f, lh * 0.45f), new Vector3(0f, -alto * 0.5f, lh * 0.55f), alto * 0.16f, alto * 0.09f);
                    c.Punta(trompa, new Vector3(0f, -alto * 0.5f, lh * 0.55f));
                    for (int i = 0; i < 3; i++)   // pliegues del pecho
                        c.Elip(tronco, 1, new Vector3(ancho * 0.42f, alto * (0.44f - 0.05f * i), L * 0.012f), new Vector3(0f, alto * (0.08f + 0.16f * i), L * (0.14f + 0.022f * i)));
                    break;
                }

                case "focas-05":   // manati: hocico ancho de dos labios y arrugas
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(ancho * 0.17f, alto * 0.15f, lh * 0.25f), new Vector3(s * ancho * 0.12f, -alto * 0.13f, lh * 0.98f));
                    for (int s = -1; s <= 1; s += 2)   // unas en el borde de las aletas
                        for (int i = 0; i < 2; i++)
                            c.Elip(c.Hueso(s < 0 ? "aleta0" : "aleta1"), 2, Vector3.one * alto * 0.045f, new Vector3(s * f.P(4) * H * (0.95f - 0.12f * i), -f.P(4) * H * (0.34f - 0.03f * i), -L * (0.082f + 0.012f * i)));
                    for (int i = 0; i < 3; i++)
                        c.Elip(tronco, 1, new Vector3(ancho * 0.51f, alto * 0.51f, L * 0.012f), new Vector3(0f, 0f, L * (0.12f - 0.07f * i)));
                    break;

                case "focas-06":   // dugongo: hocico doblado hacia abajo, colmillitos y aleta caudal ancha en media luna
                {
                    c.Tubo(cabeza, 0, new Vector3(0f, -alto * 0.05f, lh * 0.8f), new Vector3(0f, -alto * 0.45f, lh * 1.25f), alto * 0.27f, alto * 0.22f);
                    c.Elip(cabeza, 1, new Vector3(ancho * 0.36f, alto * 0.1f, lh * 0.22f), new Vector3(0f, -alto * 0.5f, lh * 1.28f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        // fosas nasales, labios, ojos y hombros
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.04f, new Vector3(s * ancho * 0.1f, -alto * 0.3f, lh * 1.38f));
                        c.Elip(cabeza, 1, new Vector3(ancho * 0.17f, alto * 0.12f, lh * 0.18f), new Vector3(s * ancho * 0.16f, -alto * 0.45f, lh * 1.33f));
                        c.Elip(cabeza, 2, Vector3.one * alto * 0.055f, new Vector3(s * ancho * 0.4f, alto * 0.1f, lh * 0.56f));
                        c.Elip(tronco, 0, new Vector3(ancho * 0.2f, alto * 0.28f, L * 0.07f), new Vector3(s * ancho * 0.31f, -alto * 0.08f, L * 0.1f));
                        c.Elip(c.Hueso(s < 0 ? "aleta0" : "aleta1"), 1, new Vector3(alto * 0.14f, alto * 0.09f, L * 0.03f), new Vector3(s * alto * 0.1f, -alto * 0.05f, 0f));
                        c.Tubo(cabeza, 1, new Vector3(s * ancho * 0.12f, -alto * 0.45f, lh * 1.25f), new Vector3(s * ancho * 0.14f, -alto * 0.72f, lh * 1.3f), alto * 0.035f, 0f);
                        c.Lamina(c.Hueso("caudal"), 1, H * 0.035f, new Vector3(0f, 0f, 0f), new Vector3(s * alto * 0.95f, 0f, -L * 0.14f), new Vector3(s * alto * 0.55f, 0f, -L * 0.12f), new Vector3(0f, 0f, -L * 0.07f));
                    }
                    break;
                }
            }
            if (f.Marcha == "paso")   // la parte de atras baja hasta el suelo, con las aletas traseras anchas
            {
                var p = v1.localPosition; p.y -= alto * 0.06f; v1.localPosition = p;
                for (int i = 2; i <= 6; i++) { var h = c.Hueso("v" + i); var q = h.localPosition; q.y -= alto * 0.06f; h.localPosition = q; }
                float cau = f.P(3) * H;
                for (int s = -1; s <= 1; s += 2)
                {
                    var t = c.Hueso(s < 0 ? "trasera0" : "trasera1");
                    c.Lamina(t, 1, H * 0.035f, Vector3.zero, new Vector3(s * cau * 0.75f, 0f, -cau * 0.55f), new Vector3(s * cau * 0.55f, 0f, -cau * 0.95f), new Vector3(s * cau * 0.1f, 0f, -cau * 0.6f));
                }
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            const float ciclo = 3.2f;
            switch (clip)
            {
                case "arquearse_como_banana":   // cabeza y cola al aire, apoyada en la panza
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t / ciclo * Mathf.PI * 2f), a = Marchas.Seno(t * 0.625f);
                    p.Cabeza += -38f * k; p.Cabeceo += 4f * a;
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), 9f * k);
                    p.Girar("trasera0", 22f * a * k, -18f * k); p.Girar("trasera1", 22f * a * k, 18f * k);
                    p.CabezaGiro += 16f * Marchas.Seno(t * 0.9375f); p.Alabeo += 7f * a;
                    break;
                }
                case "ladrar_con_el_cuello_erguido":   // ladridos secos, cabeceando y abriendo la boca
                {
                    float a = Marchas.Seno(t * 1.5625f), golpe = Mathf.Max(0f, a);
                    p.Cabeza += -14f - 24f * golpe; p.Boca += 40f * golpe; p.CabezaGiro += 30f * Marchas.Seno(t * 0.3125f);
                    p.Girar("aleta0", 0f, 0f, -16f * Mathf.Max(0f, Marchas.Seno(t * 0.625f))); p.Girar("aleta1", 0f, 0f, 16f * Mathf.Max(0f, -Marchas.Seno(t * 0.625f)));
                    p.Girar("trasera0", 0f, 20f * a); p.Girar("trasera1", 0f, 20f * a);
                    break;
                }
                case "izarse_con_los_colmillos":   // clava los colmillos y arrastra el cuerpo hacia adelante
                {
                    float a = Marchas.Seno(t * 0.625f), tiron = Mathf.Max(0f, -a);
                    p.Cabeza += 22f * a - 8f; p.Cabeceo += 9f * a; p.Dz += 0.22f * tiron; p.Dy += 0.07f * tiron;
                    p.Aleta = 28f; p.AletaFase = t * 0.625f + 0.25f;
                    for (int i = 1; i <= 6; i++) p.Girar(Nombres.De("v", i), -5f * tiron);
                    break;
                }
                case "desafiar_con_la_trompa_en_alto":   // alza el pecho, ruge y sacude la trompa
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(t / (ciclo * 0.5f), 1f)), a = Marchas.Seno(t * 1.25f);
                    p.Cabeceo += -20f * k; p.Cabeza += -34f * k; p.Boca += 45f * k; p.CabezaGiro += 18f * a * k;
                    p.Girar("trompa", -35f * k + 18f * a, 20f * Marchas.Seno(t * 0.9375f));
                    p.Girar("v1", 10f * k); p.Girar("v2", 8f * k);
                    p.Girar("aleta0", 0f, 0f, -22f * k); p.Girar("aleta1", 0f, 0f, 22f * k);
                    break;
                }
                case "llevarse_pasto_a_los_labios":   // las dos aletas van a la boca por turnos mientras mastica
                {
                    float a = Marchas.Seno(t * 0.9375f);
                    p.Girar("aleta0", 0f, 40f * Mathf.Max(0f, a), -22f * Mathf.Max(0f, a)); p.Girar("aleta1", 0f, -40f * Mathf.Max(0f, -a), 22f * Mathf.Max(0f, -a));
                    p.Boca += 14f + 14f * Marchas.Seno(t * 1.875f); p.Cabeza += 16f + 8f * Marchas.Seno(t * 1.875f + 0.25f);
                    p.CabezaAlabeo += 12f * a; p.OndaVertical = 7f; p.OndaFase = t * 0.3125f;
                    break;
                }
                case "arar_la_pradera_marina":   // hocico al fondo, barre de lado a lado y avanza con la cola
                {
                    float a = Marchas.Seno(t * 0.625f);
                    p.Cabeceo += 16f; p.Cabeza += 18f; p.CabezaGiro += 30f * a; p.Giro += 9f * Marchas.Seno(t * 0.625f - 0.2f);
                    p.Dz += 0.12f * Marchas.Seno(t * 0.3125f); p.Boca += 10f + 10f * Marchas.Seno(t * 1.875f);
                    p.OndaVertical = 13f; p.OndaFase = t * 1.25f; p.ColaGiro += 18f * Marchas.Seno(t * 1.25f - 0.85f);
                    p.Girar("aleta0", 0f, 18f * a); p.Girar("aleta1", 0f, 18f * a);
                    break;
                }
            }
        }
    }
}
