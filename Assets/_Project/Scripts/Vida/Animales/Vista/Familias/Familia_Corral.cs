using UnityEngine;

namespace SP.Vida.Fauna
{
    // Aves de corral: crestas, barbillas, abanicos con huesos propios y colas largas; cada especie tiene un gesto de su conducta real.
    [FamiliaVida("corral", FamiliasAnimales.Aves)]
    public sealed class FamiliaCorral : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;
        const int Plumas = 9;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        // 0..1 suave: sube, se sostiene y baja una vez por periodo.
        static float Alza(float t, float fase = 0f)
        {
            float k = Mathf.Clamp01(0.5f - 0.75f * Mathf.Cos(Vuelta * (t / Periodo + fase)));
            return k * k * (3f - 2f * k);
        }

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, cuello = f.P(3) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f), d = r * 2f;
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f), pata = Mathf.Max(f.P(2) * H + g * 0.45f, g * 1.02f) - g * 0.45f;
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola");

            void Vientre(int color, float k) => c.Elip(tronco, color, new Vector3(g * 0.82f * k, g * 0.8f * k, cl * 0.36f * k), new Vector3(0f, -g * 0.25f, cl * 0.08f), new Vector3(-inc, 0f, 0f));
            // Barbillas que cuelgan bajo el pico.
            void Barbillas(int color, float ancho, float largo)
            {
                var m = c.Hueso("mandibula");
                for (int s = -1; s <= 1; s += 2)
                    c.Elip(m, color, new Vector3(r * ancho, r * largo, r * ancho * 1.4f), new Vector3(s * r * 0.25f, -r * largo * 0.8f, r * 0.05f));
            }
            // Pluma plana en el plano XY del hueso, hacia +Y, angosta en la base.
            void Pluma(Transform h, int color, float largo, float ancho, float z) =>
                c.Lamina(h, color, H * 0.005f, new Vector3(-ancho * 0.18f, 0f, z), new Vector3(-ancho * 0.5f, largo * 0.82f, z), new Vector3(0f, largo, z),
                    new Vector3(ancho * 0.5f, largo * 0.82f, z), new Vector3(ancho * 0.18f, 0f, z));

            switch (f.Id)
            {
                case "corral-01":   // cresta aserrada, barbillas, golilla, espolones y hoces arqueadas
                {
                    Vientre(0, 1.04f);
                    var cresta = c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.75f, 0f));
                    for (int k = 0; k < 5; k++)
                    {
                        float z = r * (0.85f - k * 0.45f), alto = r * (k == 0 || k == 4 ? 0.8f : 1.35f);
                        c.Lamina(cresta, 1, r * 0.28f, new Vector3(0f, -r * 0.15f, z + r * 0.3f), new Vector3(0f, alto, z - r * 0.1f), new Vector3(0f, -r * 0.15f, z - r * 0.3f));
                    }
                    Barbillas(1, 0.22f, 0.7f);
                    var c1 = c.Hueso("cuello1");
                    c.Tubo(c1, 1, new Vector3(0f, -r * 0.15f, -r * 0.3f), new Vector3(0f, 0f, cuello * 0.55f), g * 0.66f, r * 0.85f);
                    for (int i = 0; i < 2; i++)
                        c.Tubo(c.Hueso("pata" + i + "_b"), 1, new Vector3(0f, -pata * 0.4f, 0f), new Vector3(0f, -pata * 0.34f, -H * 0.07f), H * 0.016f, 0f);
                    for (int k = 0; k < 5; k++)   // hoces: suben, se arquean y caen
                    {
                        float x = (k - 2) * g * 0.16f, alto = rabo * (0.85f - Mathf.Abs(k - 2) * 0.12f), largo = rabo * (1f - (k % 2) * 0.18f);
                        var p0 = new Vector3(x * 0.4f, 0f, 0f); var p1 = new Vector3(x, alto * 0.75f, -largo * 0.3f);
                        var p2 = new Vector3(x * 1.5f, alto * 0.7f, -largo * 0.75f); var p3 = new Vector3(x * 1.8f, -alto * 0.05f, -largo);
                        c.Tubo(cola, 2, p0, p1, g * 0.2f, g * 0.17f); c.Tubo(cola, 2, p1, p2, g * 0.17f, g * 0.13f); c.Tubo(cola, 2, p2, p3, g * 0.13f, 0f);
                    }
                    break;
                }

                case "corral-02":   // cresta chica, mullido en la grupa y calzado de plumas
                {
                    var cresta = c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.8f, 0f));
                    for (int k = 0; k < 3; k++)
                        c.Elip(cresta, 2, new Vector3(r * 0.14f, r * 0.34f, r * 0.24f), new Vector3(0f, 0f, r * (0.45f - k * 0.42f)));
                    Barbillas(2, 0.18f, 0.34f);
                    c.Elip(tronco, 0, new Vector3(g * 0.95f, g * 0.9f, cl * 0.3f), new Vector3(0f, g * 0.28f, -cl * 0.27f));
                    Vientre(0, 1.08f);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Elip(c.Hueso("pata" + i + "_b"), 0, new Vector3(g * 0.24f, pata * 0.36f, g * 0.28f), new Vector3(s * g * 0.04f, -pata * 0.34f, 0f));
                        c.Elip(c.Hueso("dedos" + i), 0, new Vector3(g * 0.22f, g * 0.09f, g * 0.3f), new Vector3(s * g * 0.14f, g * 0.12f, g * 0.14f));
                    }
                    break;
                }

                case "corral-03":   // cabeza desnuda, moco, carúncula, barba del pecho y abanico de plumas
                {
                    Vientre(0, 1.05f);
                    c.Elip(cabeza, 1, new Vector3(r * 1.02f, r * 1.05f, r * 1.15f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 0, Vector3.one * r * 0.2f, new Vector3(s * r * 0.95f, r * 0.25f, r * 0.55f));
                    c.Tubo(cabeza, 1, new Vector3(0f, r * 0.8f, r * 0.9f), new Vector3(r * 0.45f, -r * 1.3f, r * 2.1f), r * 0.3f, r * 0.18f);
                    var m = c.Hueso("mandibula");
                    c.Elip(m, 1, new Vector3(r * 0.5f, r * 1.3f, r * 0.55f), new Vector3(0f, -r * 1.2f, -r * 0.45f));
                    c.Tubo(c.Hueso("cuello1"), 1, new Vector3(0f, 0f, cuello * 0.25f), new Vector3(0f, 0f, cuello * 0.36f), r * 1.15f, r);
                    c.Tubo(tronco, 2, new Vector3(0f, -g * 0.1f, cl * 0.5f), new Vector3(0f, -g * 0.95f, cl * 0.58f), g * 0.07f, g * 0.03f);
                    var base_ = c.Hueso("abanico", tronco, new Vector3(0f, g * 0.25f, -cl * 0.42f), new Vector3(-24f, 0f, 0f));
                    for (int k = 0; k < Plumas; k++)
                    {
                        var h = c.Hueso("pluma" + k, base_, new Vector3(0f, 0f, -Mathf.Abs(k - 4) * H * 0.004f), new Vector3(0f, 0f, (k - 4) * 21f));
                        Pluma(h, 0, H * 0.56f, H * 0.21f, 0f);
                        Pluma(h, 2, H * 0.61f, H * 0.16f, -H * 0.008f);
                    }
                    break;
                }

                case "corral-04":   // corona, mejillas claras y cola larga de plumas con ocelos
                {
                    Vientre(0, 1.05f);
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 1, new Vector3(r * 0.2f, r * 0.24f, r * 0.55f), new Vector3(s * r * 0.86f, -r * 0.05f, r * 0.45f));
                    var corona = c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.8f, -r * 0.1f));
                    for (int k = -1; k <= 1; k++)
                    {
                        var punta = new Vector3(k * r * 1.1f, r * 2.3f, -r * 0.3f);
                        c.Tubo(corona, 2, Vector3.zero, punta, r * 0.09f, r * 0.07f);
                        c.Elip(corona, 0, Vector3.one * r * 0.38f, punta);
                    }
                    var base_ = c.Hueso("abanico", tronco, new Vector3(0f, g * 0.45f, -cl * 0.34f), new Vector3(-101f, 0f, 0f));
                    for (int k = 0; k < Plumas; k++)
                    {
                        var h = c.Hueso("pluma" + k, base_, new Vector3(0f, 0f, -Mathf.Abs(k - 4) * H * 0.004f), new Vector3(0f, 0f, (k - 4) * 3.5f));
                        float largo = rabo * (1f - Mathf.Abs(k - 4) * 0.045f) * (k % 2 == 0 ? 1f : 0.82f);
                        Pluma(h, 2, largo, H * 0.17f, 0f);
                        for (int s = -1; s <= 1; s += 2)   // ocelo por las dos caras
                        {
                            c.Elip(h, 1, new Vector3(H * 0.045f, H * 0.055f, H * 0.004f), new Vector3(0f, largo * 0.83f, s * H * 0.005f));
                            c.Elip(h, 0, new Vector3(H * 0.024f, H * 0.03f, H * 0.004f), new Vector3(0f, largo * 0.83f, s * H * 0.01f));
                        }
                    }
                    break;
                }

                case "corral-05":   // lomo abombado, pintas blancas, cara clara, casco y barbillas rojas
                {
                    c.Elip(tronco, 0, new Vector3(g * 1.02f, g * 0.95f, cl * 0.38f), new Vector3(0f, g * 0.3f, -cl * 0.06f));
                    Vientre(0, 1.06f);
                    for (int i = 0; i < 18; i++)
                    {
                        float a = ((i % 3) - 1) * 52f * Mathf.Deg2Rad, z = cl * (0.2f - (i / 3) * 0.095f);
                        float k = Mathf.Sqrt(Mathf.Max(0.1f, 1f - Mathf.Pow((z + cl * 0.06f) / (cl * 0.38f), 2f)));
                        c.Elip(tronco, 1, Vector3.one * g * 0.11f, new Vector3(Mathf.Sin(a) * g * 1.01f * k, g * 0.3f + Mathf.Cos(a) * g * 0.94f * k, z));
                    }
                    c.Elip(cabeza, 1, new Vector3(r * 1.02f, r * 0.8f, r * 0.9f), new Vector3(0f, -r * 0.08f, r * 0.28f));
                    c.Tubo(c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.7f, 0f)), 2, new Vector3(0f, 0f, r * 0.2f), new Vector3(0f, r * 1.4f, -r * 0.5f), r * 0.55f, r * 0.1f);
                    Barbillas(2, 0.2f, 0.6f);
                    break;
                }

                case "corral-06":   // penacho en gota hacia adelante, antifaz negro y ceja clara
                {
                    var p = c.Hueso("penacho", cabeza, new Vector3(0f, r * 0.85f, r * 0.15f));
                    var medio = new Vector3(0f, r * 1.25f, r * 0.15f); var fin = new Vector3(0f, r * 1.5f, r * 1.15f);
                    c.Tubo(p, 2, Vector3.zero, medio, r * 0.14f, r * 0.14f); c.Tubo(p, 2, medio, fin, r * 0.14f, r * 0.18f);
                    c.Elip(p, 2, new Vector3(r * 0.34f, r * 0.62f, r * 0.42f), fin + new Vector3(0f, -r * 0.2f, r * 0.18f), new Vector3(-30f, 0f, 0f));
                    c.Elip(cabeza, 2, new Vector3(r * 0.86f, r * 0.68f, r * 0.62f), new Vector3(0f, -r * 0.28f, r * 0.5f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 1, new Vector3(r * 0.12f, r * 0.14f, r * 0.62f), new Vector3(s * r * 0.82f, r * 0.46f, r * 0.25f));
                    Vientre(1, 1.04f);
                    break;
                }

                case "corral-07":   // cresta peinada hacia atrás, capa listada, grupa dorada y timoneras largas
                {
                    Vientre(0, 1.05f);
                    c.Lamina(cabeza, 1, r * 1.1f, new Vector3(0f, r * 0.55f, r * 0.95f), new Vector3(0f, r * 1.45f, r * 0.1f), new Vector3(0f, r * 0.55f, -r * 2.3f), new Vector3(0f, -r * 0.2f, -r * 1.3f));
                    var capa = c.Hueso("capa", c.Hueso("cuello3"), new Vector3(0f, 0f, cuello * 0.22f));
                    for (int k = 0; k < 3; k++)
                        c.Elip(capa, k == 1 ? 2 : 1, new Vector3(r * (1.15f + k * 0.14f), r * (1.1f + k * 0.14f), r * 0.2f), new Vector3(0f, -r * 0.1f * k, -r * (0.2f + k * 0.42f)), new Vector3(24f, 0f, 0f));
                    c.Elip(tronco, 1, new Vector3(g * 0.9f, g * 0.6f, cl * 0.24f), new Vector3(0f, g * 0.55f, -cl * 0.24f));
                    for (int k = -1; k <= 1; k++)
                    {
                        float largo = rabo * (k == 0 ? 1f : 0.72f);
                        var p0 = new Vector3(k * g * 0.3f, 0f, -rabo * 0.05f); var p1 = new Vector3(k * g * 0.55f, -rabo * 0.02f, -largo * 0.55f);
                        var p2 = new Vector3(k * g * 0.75f, -rabo * 0.13f, -largo);
                        c.Tubo(cola, k == 0 ? 2 : 0, p0, p1, g * 0.26f, g * 0.2f); c.Tubo(cola, k == 0 ? 2 : 0, p1, p2, g * 0.2f, 0f);
                    }
                    break;
                }
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // Quieta, el ave respira, acomoda el cuello y sacude apenas la cola.
            if (clip == Clips.Quieto) { p.Cuello += 10f * Marchas.Seno(t / 3.3f); p.Cabeza += 6f * Marchas.Seno(t / 1.7f); }
            if (f.Id == "corral-02" && (clip == Clips.Caminar || clip == Clips.Correr)) { float k = clip == Clips.Correr ? 0.25f : 0.6f; p.Pie[0].y *= k; p.Pie[1].y *= k; p.Alabeo *= 1.6f; }
            if (f.Id == "corral-05" && clip == Clips.Correr) { p.Pie[0].y *= 0.75f; p.Pie[1].y *= 0.75f; }
            // Patas cortas bajo un cuerpo pesado: al correr casi no se inclinan y van flexionadas (estiradas, la rodilla salta).
            if (clip == Clips.Correr && (f.Id == "corral-02" || f.Id == "corral-05")) { p.Cabeceo *= 0.3f; p.Dy -= 0.08f; }
            // El abanico acompaña la alarma y el golpe.
            if (clip == Clips.Atacar && f.Id == "corral-03")
            {
                Marchas.Ataque(t, out var prep, out var golpe);
                Abanico(p, Mathf.Max(prep, golpe), -14f, 0f);
            }
        }

        static void Abanico(Postura p, float k, float sube, float abre)
        {
            p.Girar("abanico", sube * k);
            for (int i = 0; i < Plumas; i++) p.Girar(Nombres.De("pluma", i), 0f, 0f, (i - 4) * abre * k);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "cantar_al_alba":   // toma aire, se empina, aletea y canta con el cuello estirado
                {
                    float k = Alza(t), aleteo = (1f - k) * (1f - k);
                    p.Cuello += 26f - 66f * k; p.Cabeza += 14f - 46f * k; p.Cabeceo += 8f - 30f * k; p.Cola += -18f * k;
                    p.Boca += k * (34f + 8f * Onda(t, 5));
                    p.AlaPliegue = 1f - 0.7f * aleteo; p.AlaSube = aleteo * (22f + 15f * Onda(t, 4));
                    p.Dy += 0.07f * k - 0.04f;
                    break;
                }
                case "escarbar_y_picotear":   // rasca hacia atrás con una pata y con la otra, luego pica el suelo
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = Onda(t, 3, i * 0.5f), turno = i == 0 ? Mathf.Clamp01(1.5f * Onda(t, 1)) : Mathf.Clamp01(-1.5f * Onda(t, 1));
                        p.AlzarPie(i, 0f, turno * 0.14f * Mathf.Max(0f, Onda(t, 3, i * 0.5f + 0.25f)), turno * 0.2f * s);
                    }
                    float pica = Mathf.Clamp01(1.6f * Onda(t, 2, 0.25f));
                    p.Cabeceo += 12f + 16f * pica; p.Cuello += 8f + 52f * pica; p.Cabeza += 26f * pica; p.Boca += 18f * pica;
                    p.Alabeo += 7f * Onda(t, 1); p.Cola += 20f + 9f * Onda(t, 4); p.CabezaGiro += 26f * Onda(t, 3) * (1f - pica);
                    p.Dy += -0.04f;
                    break;
                }
                case "inflar_abanico_guajolote":   // abre la cola, arrastra las alas, se hincha y gira a paso corto mientras gluglutea
                {
                    float k = Alza(t);
                    Abanico(p, k, 24f + 2f * Onda(t, 6), 6f);
                    p.Girar("abanico", 0f, 5f * k * Onda(t, 6, 0.25f));
                    p.AlaPliegue = 1f - 0.45f * k; p.AlaSube = -26f * k + 3f * k * Onda(t, 7);
                    p.Cuello += -26f * k; p.Cabeza += 24f * k; p.CabezaAlabeo += 18f * Onda(t, 4) * k; p.Boca += 14f * k * (1f + Onda(t, 6));
                    p.Giro += 34f * Onda(t, 1, 0.25f); p.Cabeceo += -9f * k;
                    break;
                }
                case "desplegar_ocelos":   // levanta la cola entera, la abre en rueda y la hace temblar mientras se gira
                {
                    float k = Alza(t);
                    Abanico(p, k, 92f, 18f);
                    for (int i = 0; i < Plumas; i++) p.Girar(Nombres.De("pluma", i), 3f * k * Onda(t, 7, i * 0.17f));
                    p.Giro += 26f * k * Onda(t, 2); p.Cuello += -16f * k; p.Cabeza += 16f * k; p.CabezaGiro += 36f * Onda(t, 2, 0.25f);
                    p.Cabeceo += -8f * k; p.AlaPliegue = 1f - 0.3f * k; p.AlaSube = -14f * k;
                    break;
                }
                case "chillido_de_alarma":   // cuello tieso, cabeza que vigila a ambos lados, brinquitos y matraqueo
                {
                    float grito = Mathf.Abs(Onda(t, 4));
                    p.Cuello += -34f + 14f * Onda(t, 8); p.CuelloGiro += 34f * Onda(t, 2); p.CabezaGiro += 40f * Onda(t, 4, 0.1f);
                    p.Cabeza += 16f - 22f * grito; p.Boca += 36f * grito;
                    p.Dy += 0.09f * grito - 0.05f; p.Cabeceo += -12f + 7f * Onda(t, 8, 0.25f); p.Cola += 26f * Onda(t, 4, 0.25f);
                    p.AlaPliegue = 0.82f; p.AlaSube = 20f * grito;
                    break;
                }
                case "bano_de_polvo":   // se echa en la tierra, rueda de un flanco al otro y sacude alas y cola
                {
                    float rueda = Onda(t, 2), sacude = Onda(t, 6);
                    p.Dy += -0.26f + 0.03f * sacude; p.Alabeo += 27f * rueda; p.Giro += 13f * Onda(t, 2, 0.25f);
                    p.AlaPliegue = 0.6f + 0.08f * sacude; p.AlaSube = 8f + 14f * Onda(t, 4, 0.2f); p.AlaDesfase = -14f * rueda;
                    p.Cuello += 16f + 16f * Onda(t, 2, 0.3f); p.CabezaAlabeo += -30f * rueda; p.Cabeza += 8f;
                    p.Cola += 12f + 8f * sacude; p.ColaGiro += 26f * Onda(t, 5);
                    p.Girar("penacho", 16f * Onda(t, 6, 0.3f));
                    break;
                }
                case "danza_de_capa_dorada":   // pasos de costado, abre la capa sobre la cara, se agacha y luce la cola
                {
                    float k = Alza(t, 0.25f), lado = Onda(t, 1);
                    p.Girar("capa", 0f, 46f * lado, 12f * Onda(t, 4));
                    p.Desplazar("capa", 0f, 0f, 0.14f * k);
                    p.Dx += 0.3f * lado; p.Giro += 38f * lado; p.Alabeo += -20f * lado;
                    p.Cabeceo += 6f + 18f * k; p.Cuello += -18f + 40f * k; p.CabezaGiro += -48f * lado; p.Cabeza += -18f * k; p.Boca += 16f * k;
                    p.Cola += 22f * k; p.ColaGiro += -20f * lado; p.AlaPliegue = 1f - 0.3f * k; p.AlaDesfase = 22f * lado;
                    for (int i = 0; i < 2; i++) p.AlzarPie(i, 0.12f * lado, 0.16f * Mathf.Max(0f, Onda(t, 3, i * 0.5f)), 0f);
                    break;
                }
            }
        }
    }
}
