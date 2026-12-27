using UnityEngine;

namespace SP.Vida.Fauna
{
    // Felinos grandes. Construir agrega pelaje y rasgos de cada especie; Gesto define su clip propio sobre la pose 'quieto'.
    [FamiliaVida("felinos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaFelinos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco");
            float d = f.P(4) * f.Alto * 0.62f, w = f.P(6) * f.Alto, l = f.P(2) * f.Alto, largoCola = f.P(5) * f.Alto;
            float ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);

            // mancha chata sobre el costado del tronco: 'angulo' 0 = flanco, 90 = lomo
            void Mancha(float lado, float angulo, float z, float alto, float largo)
            {
                float a = angulo * Mathf.Deg2Rad;
                c.Caja(tronco, 2, new Vector3(w * 0.05f, alto, largo), new Vector3(lado * Mathf.Cos(a) * w * 0.49f, Mathf.Sin(a) * ry * 0.99f, z), new Vector3(0f, 0f, lado * angulo));
            }
            void Motas(int filas, int porFila, float tam)
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i < filas; i++)
                        for (int k = 0; k < porFila; k++)
                            Mancha(s, -5f + i * 30f, l * (0.36f - 0.72f * (k + 0.5f * (i % 2)) / porFila), tam, tam);
            }
            void Anillo(int segmento, float z, float radio, float ancho)
            {
                var h = c.Hueso("cola" + segmento);
                c.Tubo(h, 2, new Vector3(0f, 0f, z), new Vector3(0f, 0f, z - ancho), radio, radio);
            }
            float g0 = f.Alto * 0.06f * f.Buscar("rabo").NSeguro(1, 1f), g1 = f.Alto * 0.06f * f.Buscar("rabo").NSeguro(2, 0.4f);

            switch (f.Id)
            {
                case "felinos-01":   // la melena envuelve la cara y baja al pecho
                    c.Elip(cabeza, 2, new Vector3(d * 0.98f, d * 1.05f, d * 0.42f), new Vector3(0f, -d * 0.08f, -d * 0.12f));
                    c.Elip(c.Hueso("pecho"), 2, new Vector3(w * 0.5f, ry * 0.95f, l * 0.2f), new Vector3(0f, -ry * 0.3f, l * 0.04f));
                    break;
                case "felinos-02":   // rayas y carrilleras
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i < 6; i++) Mancha(s, 30f, l * (0.34f - i * 0.135f), ry * (i % 2 == 0 ? 1.05f : 0.8f), l * 0.035f);
                        c.Lamina(cabeza, 1, d * 0.08f, new Vector3(s * d * 0.35f, d * 0.15f, d * 0.1f), new Vector3(s * d * 0.92f, -d * 0.2f, -d * 0.05f), new Vector3(s * d * 0.65f, -d * 0.55f, 0f), new Vector3(s * d * 0.25f, -d * 0.35f, d * 0.25f));
                        c.Caja(cabeza, 2, new Vector3(d * 0.3f, d * 0.07f, d * 0.08f), new Vector3(s * d * 0.22f, d * 0.34f, d * 0.6f), new Vector3(0f, 0f, s * 20f));
                    }
                    for (int i = 1; i <= 4; i++) Anillo(i, -largoCola * 0.09f, Mathf.Lerp(g0, g1, (i - 0.5f) / 4f) * 1.08f, largoCola * 0.05f);
                    break;
                case "felinos-03":   // rosetas
                    Motas(3, 5, w * 0.13f);
                    for (int i = 1; i <= 4; i++) Anillo(i, -largoCola * 0.1f, Mathf.Lerp(g0, g1, (i - 0.5f) / 4f) * 1.08f, largoCola * 0.04f);
                    break;
                case "felinos-04":   // motas chicas y lagrimal
                    Motas(3, 6, w * 0.11f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 2, new Vector3(s * d * 0.3f, d * 0.08f, d * 0.66f), new Vector3(s * d * 0.14f, -d * 0.28f, d * 0.66f), d * 0.045f, d * 0.045f);
                    Anillo(4, -largoCola * 0.08f, g1 * 1.15f, largoCola * 0.05f);
                    break;
                case "felinos-05":   // rosetas grandes con centro, quijada y cuello de toro
                    Motas(3, 4, w * 0.17f);
                    c.Elip(c.Hueso("mandibula"), 1, new Vector3(d * 0.42f, d * 0.2f, d * 0.32f), new Vector3(0f, -d * 0.08f, d * 0.2f));
                    c.Elip(c.Hueso("cuello1"), 0, new Vector3(w * 0.42f, ry * 0.75f, f.Alto * 0.16f), new Vector3(0f, f.Alto * 0.02f, f.Alto * 0.06f));
                    break;
                case "felinos-06":   // liso: muslos potentes y orejas oscuras
                    for (int i = 2; i < 4; i++) c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(w * 0.2f, f.Alto * 0.22f, f.Alto * 0.16f), new Vector3(0f, -f.Alto * 0.12f, 0f));
                    for (int i = -1; i <= 1; i += 2) c.Elip(cabeza, 1, new Vector3(d * 0.2f, d * 0.16f, d * 0.14f), new Vector3(i * d * 0.16f, -d * 0.22f, d * 0.68f));
                    break;
                case "felinos-07":   // pelaje largo: cola como bufanda, pecho y manchas
                    for (int i = 1; i <= 4; i++)
                    {
                        c.Elip(c.Hueso("cola" + i), 0, new Vector3(g0 * 1.25f, g0 * 1.25f, largoCola * 0.16f), new Vector3(0f, 0f, -largoCola * 0.125f));
                        Anillo(i, -largoCola * 0.11f, g0 * 1.3f, largoCola * 0.035f);
                    }
                    c.Elip(c.Hueso("pecho"), 1, new Vector3(w * 0.42f, ry * 0.8f, l * 0.18f), new Vector3(0f, -ry * 0.55f, l * 0.06f));
                    Motas(3, 4, w * 0.11f);
                    break;
                case "felinos-08":   // nubes y colmillos
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i < 4; i++) Mancha(s, 20f + 18f * (i % 2), l * (0.3f - i * 0.2f), ry * 0.6f, l * 0.13f);
                        c.Tubo(cabeza, 1, new Vector3(s * d * 0.17f, -d * 0.18f, d * 0.82f), new Vector3(s * d * 0.2f, -d * 0.72f, d * 0.8f), d * 0.085f, 0f);
                    }
                    for (int i = 1; i <= 4; i++) Anillo(i, -largoCola * 0.1f, Mathf.Lerp(g0, g1, (i - 0.5f) / 4f) * 1.1f, largoCola * 0.06f);
                    break;
            }
        }

        // Las patas largas o desparejas levantan menos y cabecean menos al correr: sin tirones de rodilla.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip != SP.Vida.Clips.Correr || (f.Id != "felinos-04" && f.Id != "felinos-06" && f.Id != "felinos-07")) return;
            for (int i = 0; i < 4; i++) p.Pie[i].y *= 0.55f;
            p.Cabeceo *= 0.4f;
            p.Dy = p.Dy * 0.3f - 0.05f;   // grupa estable: la pata no llega a estirarse ni a plegarse del todo
        }

        // Todos los periodos dividen 3,2 s.
        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float u = t / 3.2f;
            switch (clip)
            {
                case "rugir_a_la_sabana":   // toma aire y suelta tres bramidos con la cabeza en alto
                {
                    float k = 0.5f - 0.5f * Marchas.Seno(u + 0.25f), pulso = Mathf.Abs(Marchas.Seno(u * 3f));
                    p.Cuello += -30f * k; p.Cabeza += -14f * k - 16f * pulso * k; p.Boca += 46f * pulso * k;
                    p.CabezaAlabeo += 7f * k * Marchas.Seno(u * 5f); p.Dz += 0.08f * pulso * k; p.Cabeceo += -5f * k;
                    p.Cola += 25f * k; p.ColaGiro += 20f * Marchas.Seno(u * 2f); p.Orejas += 30f * k;
                    break;
                }
                case "zarpazo_de_costado":   // carga el peso y barre con la mano derecha de fuera hacia dentro
                {
                    float a = Marchas.Seno(u * 2f), alza = Mathf.Max(0f, a);
                    p.AlzarPie(1, alza * 0.45f * Marchas.Seno(u * 4f), alza * 0.6f, alza * 0.35f);
                    p.Alabeo += 8f * a; p.Giro += -12f * alza * Marchas.Seno(u * 4f); p.Dx += -0.08f * alza;
                    p.CabezaGiro += 26f * a; p.Cuello += 18f; p.Boca += 30f * alza; p.Orejas += 40f * alza;
                    p.ColaGiro += 30f * Marchas.Seno(u * 2f + 0.3f); p.Cola += 14f;
                    break;
                }
                case "sestear_en_la_rama":   // echado, las manos al frente y la cola colgando en pendulo
                {
                    float r = Marchas.Seno(u * 2f);
                    p.Dy += -0.44f + 0.02f * r; p.AlzarPie(0, 0f, 0f, 0.4f); p.AlzarPie(1, 0f, 0f, 0.4f); p.Apoyado[0] = p.Apoyado[1] = true;
                    p.Cuello += 6f; p.Cabeza += 8f * Marchas.Seno(u); p.CabezaGiro += 40f * Marchas.Seno(u);
                    p.Cola += -38f; p.ColaGiro += 40f * r; p.Orejas += 22f * Mathf.Max(0f, Marchas.Seno(u * 3f));
                    break;
                }
                case "otear_desde_el_termitero":   // manos en alto, cuello estirado y la cabeza que barre el horizonte
                {
                    float m = Marchas.Seno(u);
                    p.Cabeceo += -19f; p.Dy += 0.02f; p.AlzarPie(0, 0f, 0.3f, 0.12f); p.AlzarPie(1, 0f, 0.3f, 0.12f);
                    p.Cuello += -24f - 6f * Marchas.Seno(u * 2f); p.Cabeza += 26f; p.CabezaGiro += 62f * m; p.CuelloGiro += 24f * m;
                    p.Cola += -8f; p.ColaGiro += 16f * Marchas.Seno(u * 4f); p.Orejas += -18f;
                    break;
                }
                case "pescar_a_zarpazos":   // asomado al agua, golpetea con la cola y saca el pez con la mano izquierda
                {
                    float golpe = Mathf.Pow(Mathf.Max(0f, Marchas.Seno(u * 2f)), 2f);
                    p.Cabeceo += 11f; p.Dy += -0.17f; p.Cuello += 34f - 14f * golpe; p.Cabeza += 14f - 30f * golpe; p.CabezaGiro += -30f * golpe;
                    p.AlzarPie(0, -0.08f * golpe, 0.34f * golpe, 0.18f * golpe);
                    p.Cola += 20f + 16f * Marchas.Seno(u * 6f); p.Boca += 24f * golpe; p.Alabeo += -7f * golpe;
                    break;
                }
                case "menear_antes_de_saltar":   // agazapado, menea la grupa y patea antes de lanzarse
                {
                    float a = Marchas.Seno(u * 5f);
                    p.Dy += -0.24f; p.Cabeceo += 7f; p.Lomo += 7f; p.Giro += 11f * a; p.Alabeo += 1.5f * a; p.Onda = 1f;
                    p.Cuello += 22f; p.Cabeza += -30f; p.CabezaGiro += -11f * a; p.Orejas += -20f;
                    p.Cola += 34f; p.ColaGiro += 26f * Marchas.Seno(u * 3f);
                    p.AlzarPie(2, 0f, 0.1f * Mathf.Max(0f, a), 0.08f * a); p.AlzarPie(3, 0f, 0.1f * Mathf.Max(0f, -a), -0.08f * a);
                    break;
                }
                case "abrigarse_con_la_cola":   // se enrosca y hunde el hocico en la cola
                {
                    float r = Marchas.Seno(u * 2f), k = 0.5f - 0.5f * Marchas.Seno(u + 0.25f);
                    p.Dy += -0.38f + 0.03f * r; p.Lomo += 8f + 4f * r; p.Giro += 8f;
                    p.ColaGiro += 62f + 10f * k; p.Cola += -6f + 14f * k;
                    p.Cuello += 16f + 14f * k; p.CuelloGiro += 36f + 14f * k; p.CabezaGiro += 34f + 16f * k; p.CabezaAlabeo += -20f * k; p.Cabeza += 20f * k;
                    p.Orejas += 18f * r;
                    break;
                }
                case "bostezar_los_colmillos":   // abre las fauces al maximo, ladea la cabeza y se relame
                {
                    float k = Mathf.Pow(0.5f - 0.5f * Mathf.Cos(u * Mathf.PI * 2f), 2f);
                    p.Boca += 68f * k + 8f * (1f - k) * Mathf.Max(0f, Marchas.Seno(u * 6f)); p.Cabeza += -36f * k; p.Cuello += -16f * k;
                    p.CabezaAlabeo += 32f * Marchas.Seno(u) * (0.4f + k); p.Lomo += 14f * k; p.Dz += -0.1f * k; p.Cabeceo += 9f * k; p.Dy += -0.1f * k;
                    p.Cola += 30f * Marchas.Seno(u * 2f); p.ColaGiro += 14f * Marchas.Seno(u * 3f); p.Orejas += 45f * k;
                    break;
                }
            }
        }
    }
}
