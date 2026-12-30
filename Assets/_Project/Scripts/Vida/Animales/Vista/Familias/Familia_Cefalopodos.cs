using UnityEngine;

namespace SP.Vida.Fauna
{
    // Cefalopodos sobre el esqueleto Radial. Huesos propios: tentI/tentD (calamar), aleta0_x/aleta1_x (sepia), sifon (nautilo),
    // orejaI/orejaD (dumbo), filamentoI/filamentoD (vampiro).
    // En los brazos, girar en +x los levanta; en +y los lleva hacia -x.
    [FamiliaVida("cefalopodos", FamiliasAnimales.Mar)]
    public sealed class FamiliaCefalopodos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var nucleo = c.Hueso("nucleo"); var manto = c.Hueso("manto");
            float H = f.Alto, largo = f.P(0) * H, grosor = f.P(1) * H, nr = f.P(2) * H * 0.5f, seg = largo / Radial.K;
            int n = Mathf.RoundToInt(f.P(3, 8));
            switch (f.Id)
            {
                case "cefalopodos-01":   // sifon, ventosas claras en el arranque y parpados abultados
                    c.Tubo(nucleo, 1, new Vector3(nr * 0.55f, -nr * 0.05f, nr * 0.2f), new Vector3(nr * 1.15f, -nr * 0.1f, nr * 0.55f), nr * 0.2f, nr * 0.11f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(nucleo, 1, new Vector3(s * nr * 0.55f, nr * 0.6f, nr * 0.45f), new Vector3(s * nr * 0.75f, nr * 1.05f, nr * 0.45f), nr * 0.13f, 0f);
                    for (int j = 0; j < n; j++)
                        for (int k = 1; k < 4; k++)
                            c.Elip(c.Hueso("br" + j + "_" + k), 1, Vector3.one * grosor * (0.24f - k * 0.04f), new Vector3(0f, grosor * (0.38f - k * 0.06f), -seg * 0.5f));
                    break;

                case "cefalopodos-02":   // dos tentaculos largos plegados en zigzag, con maza
                {
                    Abanico(c, n, nr * 0.22f);
                    float t = largo * 0.55f, r = grosor * 0.42f;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        string nombre = s < 0 ? "tentI" : "tentD";
                        var a = c.Hueso(nombre + "0", nucleo, new Vector3(s * nr * 0.35f, -nr * 0.35f, nr * 1.05f), new Vector3(0f, s * 58f, 0f));
                        var b = c.Hueso(nombre + "1", a, new Vector3(0f, 0f, t), new Vector3(0f, -s * 116f, 0f));
                        var d = c.Hueso(nombre + "2", b, new Vector3(0f, 0f, t), new Vector3(0f, s * 58f, 0f));
                        c.Tubo(a, 0, Vector3.zero, new Vector3(0f, 0f, t), r, r * 0.8f);
                        c.Tubo(b, 0, Vector3.zero, new Vector3(0f, 0f, t), r * 0.8f, r * 0.65f);
                        c.Tubo(d, 0, Vector3.zero, new Vector3(0f, 0f, t * 0.45f), r * 0.65f, r * 0.6f);
                        c.Elip(d, 1, new Vector3(r * 2f, r * 0.9f, t * 0.3f), new Vector3(0f, 0f, t * 0.65f));
                        c.Punta(d, new Vector3(0f, 0f, t * 0.95f));
                    }
                    break;
                }

                case "cefalopodos-03":   // manto ovalado y chato con la aleta en faldon (tres tramos por lado)
                {
                    Abanico(c, n, nr * 0.2f);
                    float lm = nr * 3.1f, ancho = nr * 1.25f;
                    c.Elip(manto, 0, new Vector3(ancho, nr * 0.62f, lm * 0.55f), new Vector3(0f, nr * 0.2f, -lm * 0.4f));
                    c.Elip(manto, 1, new Vector3(ancho * 0.55f, nr * 0.2f, lm * 0.36f), new Vector3(0f, nr * 0.68f, -lm * 0.42f));
                    float[] z = { nr * 0.1f, -lm * 0.28f, -lm * 0.62f, -lm * 0.93f };
                    float[] x = { ancho * 0.45f, ancho * 0.88f, ancho * 0.8f, ancho * 0.3f };   // apenas dentro del contorno del manto
                    for (int l = 0; l < 2; l++)
                    {
                        float s = l == 0 ? -1f : 1f;
                        for (int i = 0; i < 3; i++)
                        {
                            float zm = (z[i] + z[i + 1]) * 0.5f, xm = Mathf.Min(x[i], x[i + 1]);
                            var h = c.Hueso("aleta" + l + "_" + i, manto, new Vector3(s * xm, nr * 0.15f, zm));
                            c.Lamina(h, 1, nr * 0.07f,
                                new Vector3(s * (x[i] - xm), 0f, z[i] - zm), new Vector3(s * (x[i] - xm + nr * 0.5f), 0f, z[i] - zm),
                                new Vector3(s * (x[i + 1] - xm + nr * 0.5f), 0f, z[i + 1] - zm), new Vector3(s * (x[i + 1] - xm), 0f, z[i + 1] - zm));
                        }
                    }
                    break;
                }

                case "cefalopodos-04":   // concha enrollada, caperuza, sifon y cirros propios (la ficha pide 0 brazos: los del esqueleto pasan el tope)
                {
                    CrearCirros(c, nucleo, largo, grosor, nr);
                    float R = H * 0.46f, W = H * 0.2f;
                    var o = new Vector3(0f, H * 0.14f, -R * 0.78f);
                    c.Lamina(manto, 0, W * 1.5f, Disco(o, R, 0f, 360f, 12));
                    c.Lamina(manto, 0, W * 2f, Disco(o, R * 0.78f, 15f, 360f, 12));
                    c.Elip(manto, 0, new Vector3(W * 0.95f, R * 0.55f, R * 0.55f), o + new Vector3(0f, -R * 0.36f, R * 0.55f));
                    c.Elip(manto, 2, new Vector3(W * 1.15f, R * 0.13f, R * 0.13f), o);
                    for (int i = 0; i < 5; i++)   // rayas en cuña, de la nuca a la parte de atras, a los dos lados y sobre el canto
                    {
                        float g = -5f + i * 42f;
                        Vector3 P(float r, float a, float x) => o + new Vector3(x, Mathf.Cos(a * Mathf.Deg2Rad) * r, -Mathf.Sin(a * Mathf.Deg2Rad) * r);
                        for (int s = -1; s <= 1; s += 2)
                            c.Lamina(manto, 1, W * 0.1f, P(R * 0.3f, g, s * W * 1.02f), P(R * 0.79f, g - 9f, s * W * 1.02f), P(R * 0.79f, g + 11f, s * W * 1.02f));
                        c.Lamina(manto, 1, H * 0.012f, P(R * 0.99f, g - 7f, -W * 0.76f), P(R * 0.99f, g + 9f, -W * 0.76f), P(R * 0.99f, g + 9f, W * 0.76f), P(R * 0.99f, g - 7f, W * 0.76f));
                    }
                    c.Elip(manto, 1, new Vector3(nr * 0.95f, nr * 0.35f, nr * 1.1f), new Vector3(0f, nr * 0.75f, nr * 0.75f), new Vector3(14f, 0f, 0f));
                    var h = c.Hueso("sifon", nucleo, new Vector3(0f, -nr * 0.6f, nr * 0.5f));
                    c.Tubo(h, 1, Vector3.zero, new Vector3(0f, -nr * 0.55f, nr * 0.75f), nr * 0.35f, nr * 0.18f);
                    break;
                }

                case "cefalopodos-05":   // aletas como orejas y membrana corta entre los brazos
                {
                    float oreja = nr * 1.05f, alto = nr * f.Buscar("manto").NSeguro(0, 1.3f);
                    for (int l = 0; l < 2; l++)
                    {
                        float s = l == 0 ? -1f : 1f;
                        var h = c.Hueso(l == 0 ? "orejaI" : "orejaD", manto, new Vector3(s * nr * 0.7f, alto * 0.95f, -nr * 0.45f), new Vector3(0f, 0f, s * 20f));
                        c.Elip(h, 0, new Vector3(oreja * 0.8f, oreja * 0.16f, oreja * 0.45f), new Vector3(s * oreja * 0.75f, 0f, 0f));
                        c.Elip(h, 1, new Vector3(oreja * 0.45f, oreja * 0.19f, oreja * 0.22f), new Vector3(s * oreja * 0.8f, 0f, 0f));
                        c.Punta(h, new Vector3(s * oreja * 1.55f, 0f, 0f));
                    }
                    Membrana(c, n, nr, seg, grosor, 1, 4);
                    break;
                }

                case "cefalopodos-06":   // capa completa, puas por dentro (salen afuera al darla vuelta), aletas chicas, ojos celestes y dos filamentos
                {
                    float alto = nr * f.Buscar("manto").NSeguro(0, 1.3f);
                    Membrana(c, n, nr, seg, grosor, 0, 4);
                    for (int j = 0; j < n; j++)
                        for (int k = 1; k < Radial.K; k++)
                        {
                            var h = c.Hueso("br" + j + "_" + k);
                            c.Tubo(h, 1, new Vector3(0f, 0f, -seg * 0.5f), new Vector3(0f, -grosor * 1.6f, -seg * 0.65f), grosor * 0.2f, 0f);
                        }
                    for (int l = 0; l < 2; l++)
                    {
                        float s = l == 0 ? -1f : 1f;
                        c.Elip(manto, 0, new Vector3(nr * 0.55f, nr * 0.1f, nr * 0.3f), new Vector3(s * nr * 0.95f, alto * 1.25f, -nr * 0.75f), new Vector3(0f, 0f, s * 25f));
                        var h = c.Hueso(l == 0 ? "filamentoI" : "filamentoD", nucleo, new Vector3(s * nr * 0.75f, nr * 0.2f, nr * 0.2f));
                        c.Tubo(h, 1, Vector3.zero, new Vector3(s * nr * 1.5f, -nr * 0.2f, nr * 0.7f), nr * 0.07f, nr * 0.03f);
                    }
                    break;
                }
            }
        }

        const int NumCirros = 12;

        // Ramillete de cirros de dos tramos (br<j>_0, br<j>_1), hacia adelante; como en el esqueleto, el brazo corre por su -Z.
        static void CrearCirros(CuerpoAnimal c, Transform nucleo, float largo, float grosor, float nr)
        {
            float tramo = largo * 0.5f, r = grosor * 0.5f;
            for (int j = 0; j < NumCirros; j++)
            {
                float rumbo = (j - (NumCirros - 1) * 0.5f) * 10f, g = rumbo * Mathf.Deg2Rad;
                var a = c.Hueso("br" + j + "_0", nucleo, new Vector3(Mathf.Sin(g) * nr * 0.5f, nr * (j % 2 == 0 ? 0.45f : -0.5f), nr * 1.05f), new Vector3(-6f - Mathf.Abs(rumbo) * 0.05f, 180f + rumbo * 0.25f, 0f));
                var b = c.Hueso("br" + j + "_1", a, new Vector3(0f, 0f, -tramo));
                c.Tubo(a, 0, Vector3.zero, new Vector3(0f, 0f, -tramo * 1.06f), r, r * 0.7f);
                c.Tubo(b, 0, Vector3.zero, new Vector3(0f, 0f, -tramo), r * 0.7f, 0f);
                c.Punta(b, new Vector3(0f, 0f, -tramo));
            }
        }

        // Onda de los cirros con la fase y la curvatura que dejo el esqueleto en la pose.
        static void Cirros(Postura p)
        {
            for (int j = 0; j < NumCirros; j++)
            {
                p.Girar(Nombres.De("br", j, "_0"), p.RadOnda * 0.7f * Marchas.Seno(p.RadFase + j * 0.37f));
                p.Girar(Nombres.De("br", j, "_1"), p.RadOnda * Marchas.Seno(p.RadFase - 0.17f + j * 0.37f) - p.Curvar * 0.8f);
            }
        }

        // Contorno de un disco vertical (plano YZ) para la concha.
        static Vector3[] Disco(Vector3 centro, float radio, float desde, float arco, int lados)
        {
            var p = new Vector3[lados];
            for (int i = 0; i < lados; i++)
            {
                float a = (desde + arco * i / lados) * Mathf.Deg2Rad;
                p[i] = centro + new Vector3(0f, Mathf.Cos(a) * radio, -Mathf.Sin(a) * radio);
            }
            return p;
        }

        // Brazos en ramillete (rama calamar): alterna la altura del arranque para que no queden en un mismo plano.
        static void Abanico(CuerpoAnimal c, int n, float salto)
        {
            for (int j = 0; j < n; j++)
            {
                var h = c.Hueso("br" + j + "_0");
                h.localPosition += new Vector3(0f, j % 2 == 0 ? salto : -salto * 0.6f, 0f);
            }
        }

        // Membrana entre brazos: cada eslabon lleva medio paño a cada lado, asi se abre y se cierra con ellos.
        static void Membrana(CuerpoAnimal c, int n, float nr, float seg, float grosor, int color, int tramos)
        {
            float media = Mathf.Sin(Mathf.PI / n);
            for (int j = 0; j < n; j++)
                for (int k = 0; k < tramos; k++)
                {
                    float w0 = (nr * 0.65f + seg * k * 0.68f) * media, w1 = (nr * 0.65f + seg * (k + 1) * 0.68f) * media;
                    if (k == tramos - 1) w1 *= 0.45f;
                    c.Lamina(c.Hueso("br" + j + "_" + k), color, grosor * 0.12f,
                        new Vector3(-w0, 0f, 0f), new Vector3(w0, 0f, 0f), new Vector3(w1, 0f, -seg), new Vector3(-w1, 0f, -seg));
                }
        }

        static float Pulso(float t, float periodo) => Mathf.SmoothStep(0f, 1f, 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / periodo));

        static void Soltar(Postura p) { for (int i = 0; i < Postura.MaxPies; i++) p.Apoyado[i] = false; }

        // Tentaculos del calamar: k = 0 plegados, 1 disparados.
        static void Tentaculos(Postura p, float k)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                string nombre = s < 0 ? "tentI" : "tentD";
                p.Girar(Nombres.Mas(nombre, "0"), 0f, -s * 56f * k);
                p.Girar(Nombres.Mas(nombre, "1"), 0f, s * 112f * k);
                p.Girar(Nombres.Mas(nombre, "2"), 0f, -s * 56f * k);
            }
        }

        // Onda que recorre el faldon de la sepia de adelante hacia atras.
        static void Faldon(Postura p, float ciclos, float grados)
        {
            for (int l = 0; l < 2; l++)
                for (int i = 0; i < 3; i++)
                    p.Girar(Nombres.De("aleta", l, "_", i), 0f, 0f, (l == 0 ? -1f : 1f) * grados * Marchas.Seno(ciclos - i * 0.3f));
        }

        static void Orejas(Postura p, float ciclos, float grados)
        {
            float a = grados * Marchas.Seno(ciclos);
            p.Girar("orejaI", 0f, 0f, -a); p.Girar("orejaD", 0f, 0f, a);
        }

        // La capa del vampiro dada vuelta sobre el manto (postura de "anana"): k 0..1.
        static void Capa(Postura p, float k)
        {
            for (int j = 0; j < 8; j++)
            {
                p.Girar(Nombres.De("br", j, "_0"), 95f * k);
                p.Girar(Nombres.De("br", j, "_1"), 32f * k);
                p.Girar(Nombres.De("br", j, "_2"), 28f * k);
                p.Girar(Nombres.De("br", j, "_3"), 22f * k);
            }
            p.Girar("filamentoI", 0f, 0f, -35f * k); p.Girar("filamentoD", 0f, 0f, 35f * k);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "tantear_grietas":   // los dos brazos delanteros se turnan para meter la punta y enroscarla
                {
                    for (int i = 0; i < 2; i++)
                    {
                        string b = i == 0 ? "br0_" : "br7_";
                        float fase = t / 1.6f + i * 0.5f, a = Marchas.Seno(fase), s = i == 0 ? 1f : -1f;
                        p.Girar(Nombres.Mas(b, "0"), 24f + 14f * a, -s * (14f + 10f * a));
                        p.Girar(Nombres.Mas(b, "2"), 8f + 16f * Marchas.Seno(fase + 0.25f));
                        p.Girar(Nombres.Mas(b, "3"), -18f + 28f * Marchas.Seno(fase + 0.45f), s * 20f * a);
                        p.Girar(Nombres.Mas(b, "4"), -22f + 34f * Marchas.Seno(fase + 0.65f));
                        p.Apoyado[i == 0 ? 0 : 7] = false;
                    }
                    p.Cabeza += 11f * Marchas.Seno(t / 1.6f + 0.25f); p.CabezaGiro += 24f * Marchas.Seno(t / 3.2f);
                    break;
                }
                case "lanzar_tentaculos":   // acecha plegado, dispara los dos tentaculos y los recoge
                {
                    float k = Pulso(t, 1.6f);
                    Tentaculos(p, k);
                    p.Dz += -0.2f + 0.4f * k; p.Cabeza += 9f * (1f - k);
                    for (int j = 0; j < 8; j++) p.Girar(Nombres.De("br", j, "_0"), 0f, (j < 4 ? 1f : -1f) * 16f * k);
                    break;
                }
                case "hipnotizar_presa":   // dos brazos en alto que se mecen mientras el faldon ondula
                {
                    for (int i = 0; i < 2; i++)
                    {
                        string b = i == 0 ? "br3_" : "br4_";
                        float s = i == 0 ? 1f : -1f;
                        p.Girar(Nombres.Mas(b, "0"), 62f, s * 14f);
                        p.Girar(Nombres.Mas(b, "1"), 14f, 24f * Marchas.Seno(t * 0.9375f + i * 0.25f));
                        p.Girar(Nombres.Mas(b, "2"), 10f, 30f * Marchas.Seno(t * 0.9375f + i * 0.25f - 0.2f));
                        p.Girar(Nombres.Mas(b, "3"), -20f * Marchas.Seno(t * 0.9375f + i * 0.5f), 28f * Marchas.Seno(t * 0.9375f - 0.4f));
                    }
                    Faldon(p, t * 1.25f, 26f);
                    p.Alabeo += 8f * Marchas.Seno(t / 1.6f); p.Cabeceo += -7f;
                    break;
                }
                case "mecerse_a_chorro":   // cada chorro del sifon hamaca la concha y empuja hacia atras
                {
                    float a = Marchas.Seno(t / 1.6f);
                    p.Cabeza += 20f * a; p.Dz += -0.3f * Marchas.Seno(t / 1.6f + 0.25f); p.Dy += 0.18f * a;
                    p.Girar("sifon", 30f * Marchas.Seno(t * 1.25f));
                    Cirros(p);
                    for (int j = 0; j < NumCirros; j++)
                        p.Girar(Nombres.De("br", j, "_0"), (j % 2 == 0 ? 1f : -1f) * (10f + 14f * a), (j - 5.5f) * (3f + 3f * a));
                    break;
                }
                case "aletear_orejas":   // flota batiendo las aletas y abre la campana en contratiempo
                {
                    Soltar(p);
                    Orejas(p, t * 1.25f, 34f);
                    float a = Marchas.Seno(t * 0.625f);
                    for (int j = 0; j < 8; j++) p.Girar(Nombres.De("br", j, "_0"), 18f * a);
                    p.Dy += 0.25f + 0.22f * Marchas.Seno(t * 0.625f - 0.25f); p.CabezaAlabeo += 9f * a; p.Cabeza += -6f * a;
                    break;
                }
                case "capa_erizada":   // se envuelve en su propia capa con las puas hacia afuera
                {
                    Soltar(p);
                    float k = Pulso(t, 3.2f);
                    Capa(p, k);
                    p.Cabeza += -10f * k; p.Giro += 14f * Marchas.Seno(t / 3.2f);
                    break;
                }
            }
        }

        // Nadadores de cuerpo largo: en el golpe y la huida cabecean y curvan poco, o manto y brazos atraviesan el fondo.
        static void Recogidos(string clip, Postura p)
        {
            if (clip != SP.Vida.Clips.Dano && clip != CuerpoAnimal.Reaccion) return;
            p.Curvar *= 0.25f; p.Cabeza *= 0.25f; p.Cabeceo = 0f;
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            bool nada = clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr;
            switch (f.Id)
            {
                case "cefalopodos-01":   // apoyado: curvar hacia abajo hundiria las puntas en el piso
                    if (clip == SP.Vida.Clips.Dano) p.Curvar = 0f;
                    else if (clip == CuerpoAnimal.Reaccion) { p.Curvar = 0f; p.Cabeceo = 0f; p.Abrir = -32f; p.Cabeza = 22f + 6f * Marchas.Seno(t / 1.4f); }
                    break;
                case "cefalopodos-02":
                    if (clip == SP.Vida.Clips.Atacar) { Marchas.Ataque(t, out _, out var golpe); Tentaculos(p, golpe); }
                    Recogidos(clip, p);
                    break;
                case "cefalopodos-03":
                    Recogidos(clip, p);
                    Faldon(p, clip == SP.Vida.Clips.Correr ? t * 1.6f : nada ? t : t * 0.6f, nada ? 18f : 9f);
                    break;
                case "cefalopodos-04":
                    Recogidos(clip, p);
                    if (clip == CuerpoAnimal.Reaccion)   // mete los cirros en la concha y baja la caperuza
                    {
                        p.Curvar = 0f; p.RadOnda = 4f; p.Cabeceo = 0f; p.Cabeza = 8f + 3f * Marchas.Seno(t / 1.4f);
                        for (int j = 0; j < NumCirros; j++) { p.Desplazar(Nombres.De("br", j, "_0"), 0f, 0f, -2.1f); p.Girar(Nombres.De("br", j, "_1"), -18f); }
                    }
                    Cirros(p);
                    break;
                case "cefalopodos-05":
                    Soltar(p);
                    if (nada) Orejas(p, clip == SP.Vida.Clips.Correr ? t * 1.8f : t, 26f); else if (clip != SP.Vida.Clips.Morir) Orejas(p, t * 0.5f, 10f);
                    break;
                case "cefalopodos-06":
                    Soltar(p);
                    if (clip == CuerpoAnimal.Reaccion) { p.Curvar = 0f; p.Abrir = 0f; Capa(p, 0.94f + 0.06f * Marchas.Seno(t / 1.4f)); }
                    break;
            }
        }
    }
}
