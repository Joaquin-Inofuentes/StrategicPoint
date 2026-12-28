using UnityEngine;

namespace SP.Vida.Fauna
{
    // Monos (cuadrupedos): cada especie con sus rasgos de cabeza, cuerpo y cola, y una conducta real como clip.
    [FamiliaVida("monos", FamiliasAnimales.Primates)]
    public sealed class FamiliaMonos : FamiliaAnimal
    {
        const float Ciclo = 3.2f;

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var cadera = c.Hueso("cadera");
            float H = f.Alto, cab = f.P(4) * H, d = cab * 0.62f, W = f.P(6) * H, L = f.P(2) * H;
            float largoH = cab * f.Buscar("hocico").NSeguro(0, 0.45f);
            Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * d;
            switch (f.Id)
            {
                case "monos-01":   // capa sobre los hombros, patillas y callosidades rosadas
                    c.Elip(c.Hueso("pecho"), 0, new Vector3(W * 0.75f, W * 0.72f, L * 0.3f), new Vector3(0f, W * 0.16f, -L * 0.08f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(cabeza, 0, d * 0.18f, V(s * 0.3f, 0.45f, 0.1f), V(s * 1.0f, 0.3f, -0.2f), V(s * 1.05f, -0.35f, -0.25f), V(s * 0.35f, -0.4f, 0.1f));
                        c.Elip(cadera, 1, new Vector3(W * 0.22f, W * 0.26f, W * 0.16f), new Vector3(s * W * 0.2f, -W * 0.05f, -L * 0.36f));
                    }
                    break;
                case "monos-02":   // surcos azules a lo largo del hocico, nariz roja, barba amarilla y grupa de color
                {
                    float z = d * 0.55f + largoH;
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 1, V(s * 0.3f, 0f, 0.35f), new Vector3(s * d * 0.22f, -d * 0.04f, z), d * 0.2f, d * 0.14f);
                    c.Tubo(cabeza, 2, V(0f, 0.14f, 0.45f), new Vector3(0f, d * 0.04f, z + d * 0.04f), d * 0.09f, d * 0.17f);
                    c.Lamina(cabeza, 0, d * 0.16f, V(-0.3f, -0.45f, 0.5f), V(0.3f, -0.45f, 0.5f), V(0f, -1.15f, 0.75f));
                    c.Lamina(cabeza, 0, d * 0.2f, V(0f, 0.3f, 0.45f), V(0f, 0.85f, 0.05f), V(0f, 0.3f, -0.4f));
                    c.Elip(cadera, 1, new Vector3(W * 0.36f, W * 0.34f, W * 0.2f), new Vector3(0f, -W * 0.02f, -L * 0.36f));
                    break;
                }
                case "monos-03":   // cara rosada en medio de una golilla de pelo
                    c.Elip(cabeza, 0, V(0.78f, 0.7f, 0.42f), V(0f, -0.02f, 0.02f));
                    c.Elip(cabeza, 1, V(0.34f, 0.38f, 0.16f), V(0f, -0.03f, 0.55f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.075f, V(s * 0.15f, 0.09f, 0.7f));
                    break;
                case "monos-04":   // copete en punta y antiparras claras
                    c.Lamina(cabeza, 0, d * 0.25f, V(0f, 0.3f, 0.35f), V(0f, 0.95f, 0.35f), V(0f, 0.3f, -0.35f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, V(0.15f, 0.12f, 0.07f), V(s * 0.24f, 0.1f, 0.53f));
                    break;
                case "monos-05":   // capucha con dos mechones y cara y pechera crema
                    c.Elip(cabeza, 0, V(0.4f, 0.2f, 0.45f), V(0f, 0.4f, 0.1f));
                    for (int s = -1; s <= 1; s += 2) c.Tubo(cabeza, 0, V(s * 0.2f, 0.45f, 0.2f), V(s * 0.45f, 0.9f, 0.15f), d * 0.17f, 0f);
                    c.Elip(cabeza, 1, V(0.38f, 0.36f, 0.14f), V(0f, -0.06f, 0.52f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.08f, V(s * 0.16f, 0.07f, 0.68f));
                    c.Elip(c.Hueso("pecho"), 1, new Vector3(W * 0.42f, W * 0.45f, L * 0.18f), new Vector3(0f, -W * 0.12f, L * 0.1f));
                    break;
                case "monos-06":   // penachos blancos en las orejas, frente clara y cola anillada
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(cabeza, 1, d * 0.14f, V(s * 0.38f, 0.45f, -0.05f), V(s * 1.15f, 0.75f, -0.1f), V(s * 0.95f, 0.3f, -0.12f), V(s * 1.25f, -0.05f, -0.1f), V(s * 0.4f, 0.05f, -0.05f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.09f, V(s * 0.2f, 0.1f, 0.62f));
                    }
                    c.Elip(cabeza, 1, V(0.14f, 0.16f, 0.08f), V(0f, 0.3f, 0.5f));
                    float len = f.P(5) * H / 4f, g = H * 0.06f * 1.95f;
                    for (int i = 1; i <= 4; i++)
                        c.Tubo(c.Hueso("cola" + i), 1, new Vector3(0f, 0f, -len * 0.35f), new Vector3(0f, 0f, -len * 0.65f), g, g);
                    break;
                }
                case "monos-07":   // nariz colgante con hueso propio y gorro rojizo
                {
                    var nariz = c.Hueso("nariz", cabeza, V(0f, 0.02f, 0.66f));
                    c.Tubo(nariz, 1, Vector3.zero, V(0f, -0.35f, 0.55f), d * 0.17f, d * 0.26f);
                    c.Elip(nariz, 1, V(0.27f, 0.42f, 0.27f), V(0f, -0.62f, 0.6f));
                    c.Elip(cabeza, 0, V(0.5f, 0.22f, 0.5f), V(0f, 0.34f, 0.08f));
                    c.Punta(nariz, V(0f, -1.0f, 0.6f));
                    break;
                }
                case "monos-08":   // bigotes y patillas blancas, gorra oscura
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(cabeza, 1, d * 0.12f, V(s * 0.15f, -0.2f, 0.75f), V(s * 0.95f, -0.45f, 0.35f), V(s * 0.3f, -0.4f, 0.55f));
                        c.Lamina(cabeza, 1, d * 0.12f, V(s * 0.35f, 0.15f, 0.2f), V(s * 0.85f, 0f, -0.05f), V(s * 0.35f, -0.3f, 0.15f));
                    }
                    c.Elip(cabeza, 2, V(0.3f, 0.12f, 0.38f), V(0f, 0.42f, 0.18f));
                    break;
            }
        }

        // Sentado sobre las ancas: el pecho sube y la grupa baja.
        static void Sentar(FichaAnimal f, Postura p, float grados, float baja)
        {
            p.Cabeceo += -grados; p.Dy += -baja; p.Cuello += grados * 0.7f;
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float w = t / Ciclo;   // 1 = un ciclo de 3,2 s; Seno(n * w) = n ciclos
            switch (clip)
            {
                case "bostezar_colmillos":   // papion: sentado, echa la cabeza atras y abre las fauces
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(w * Mathf.PI * 2f);
                    Sentar(f, p, 20f, 0.18f);
                    p.Cuello += -34f * k; p.Cabeza += -30f * k; p.Boca += 55f * k; p.Orejas += 40f * k; p.Cola += 25f * k;
                    break;
                }
                case "sacudir_mejillas":   // mandril: cabeza gacha que niega rapido y palmada al suelo
                {
                    float s = Marchas.Seno(4f * w), golpe = Mathf.Max(0f, Marchas.Seno(2f * w));
                    p.Cuello += 16f; p.CabezaGiro += 30f * s; p.CabezaAlabeo += 16f * s; p.Boca += 22f + 10f * Marchas.Seno(2f * w);
                    p.Cabeceo += 7f; p.Dy += -0.06f;
                    p.AlzarPie(0, -0.12f * golpe, 0.45f * golpe, 0.18f * golpe);
                    break;
                }
                case "amasar_nieve":   // macaco: sentado, las dos manos ruedan una bola delante
                {
                    float a = Marchas.Seno(3f * w), b = Marchas.Seno(3f * w + 0.25f);
                    Sentar(f, p, 26f, 0.16f);
                    p.Cuello += 22f; p.Cabeza += 16f + 9f * Marchas.Seno(3f * w); p.CabezaGiro += 18f * Marchas.Seno(w);
                    p.Giro += 7f * a;
                    p.AlzarPie(0, 0.1f + 0.16f * a, 0.3f + 0.2f * b, 0.22f + 0.14f * a);
                    p.AlzarPie(1, -0.1f + 0.16f * a, 0.3f - 0.2f * b, 0.22f - 0.14f * a);
                    break;
                }
                case "enroscar_cola":   // mono arana: cola en arco por encima, se enrosca, y un brazo alcanza lo alto
                {
                    float s = Marchas.Seno(w), k = Marchas.Seno(2f * w);
                    p.Cabeceo += -18f; p.Cuello += -6f + 10f * s; p.Cabeza += -12f * s; p.Alabeo += 9f * s; p.Dy += -0.05f;
                    p.Cola += 30f + 28f * k; p.ColaGiro += 30f * s;
                    p.Girar("cola3", 30f * k); p.Girar("cola4", 40f * k);
                    p.AlzarPie(1, 0.1f, 0.85f + 0.25f * s, 0.25f + 0.2f * Marchas.Seno(w + 0.25f));
                    break;
                }
                case "golpear_nuez":   // capuchino: levanta una piedra con las dos manos y la descarga
                {
                    float alto = 0.5f - 0.5f * Mathf.Cos(w * Mathf.PI * 6f);
                    Sentar(f, p, 22f + 14f * alto, 0.14f);
                    p.Cuello += 26f - 24f * alto; p.Cabeza += 14f - 16f * alto; p.Boca += 10f * alto; p.Cola += -18f * alto;
                    p.AlzarPie(0, 0.14f, 0.08f + 0.75f * alto, 0.25f); p.AlzarPie(1, -0.14f, 0.08f + 0.75f * alto, 0.25f);
                    break;
                }
                case "roer_corteza":   // titi: pegado a la rama, cabeza ladeada royendo y cola que ondea
                {
                    float muerde = Marchas.Seno(5f * w);
                    p.Dy += -0.14f; p.Cabeceo += 9f; p.Cuello += 30f + 8f * muerde; p.Cabeza += 14f - 6f * muerde;
                    p.CabezaAlabeo += 32f * Marchas.Seno(w); p.Boca += 16f + 16f * muerde;
                    p.Cola += 20f; p.ColaOnda += 28f; p.ColaFase = w; p.Orejas += 15f * muerde;
                    break;
                }
                case "resoplar_nariz":   // narigudo: hocico en alto, la nariz se hamaca e infla mientras muge
                {
                    float s = Marchas.Seno(3f * w), k = 0.5f - 0.5f * Mathf.Cos(w * Mathf.PI * 4f);
                    Sentar(f, p, 14f, 0.08f);
                    p.Cuello += -20f * k; p.Cabeza += -18f * k; p.Boca += 28f * k; p.Alabeo += 7f * Marchas.Seno(w);
                    p.Girar("nariz", -55f * k + 14f * s, 22f * s, 0f);
                    p.Cola += 14f * s; p.ColaGiro += 24f * s;
                    break;
                }
                case "otear_erguido":   // patas: se para sobre las traseras, apoyado en la cola, y mira a los lados
                {
                    float s = Marchas.Seno(w);
                    float k = 0.85f + 0.15f * Marchas.Seno(2f * w);
                    p.Cabeceo += -55f * k; p.Dy += 0.14f; p.Dz += -0.2f; p.Cuello += 34f * k; p.Cabeza += 20f;
                    p.CabezaGiro += 62f * s; p.CuelloGiro += 22f * s; p.Cola += -28f * k;
                    p.AlzarPie(0, 0.08f, 0.85f * k, -0.25f); p.AlzarPie(1, -0.08f, 0.85f * k, -0.25f);
                    break;
                }
            }
        }
    }
}
