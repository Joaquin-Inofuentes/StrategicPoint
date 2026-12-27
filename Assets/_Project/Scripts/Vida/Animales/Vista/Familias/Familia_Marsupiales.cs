using UnityEngine;

namespace SP.Vida.Fauna
{
    // Marsupiales. Las especies erguidas (canguro, koala) tienen un porte propio que se aplica en todas las poses.
    [FamiliaVida("marsupiales", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaMarsupiales : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, rabo = f.P(5) * H, ry = w * 0.55f;
            switch (f.Id)
            {
                case "marsupiales-01":   // pies largos, brazos fuertes y vientre claro
                    for (int i = 2; i < 4; i++)
                        c.Elip(c.Hueso("pata" + i + "_c"), 0, new Vector3(H * 0.045f, H * 0.03f, H * 0.2f), new Vector3(0f, -f.P(1) * H * 1.18f * 0.17f + H * 0.03f, H * 0.13f));
                    c.Elip(c.Hueso("pecho"), 1, new Vector3(w * 0.34f, ry * 0.8f, l * 0.22f), new Vector3(0f, -ry * 0.4f, -l * 0.06f));
                    break;
                case "marsupiales-02":   // nariz ovalada y orejas con pelusa
                    c.Elip(cabeza, 2, new Vector3(d * 0.17f, d * 0.3f, d * 0.14f), new Vector3(0f, -d * 0.04f, d * 0.74f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(c.Hueso(s < 0 ? "orejaI" : "orejaD"), 1, new Vector3(d * 0.24f, d * 0.24f, d * 0.08f), new Vector3(s * d * 0.14f, d * 0.29f, d * 0.08f));
                    break;
                case "marsupiales-03":   // hocico ancho y chato, anca acorazada
                    c.Elip(cabeza, 2, new Vector3(d * 0.3f, d * 0.2f, d * 0.12f), new Vector3(0f, -d * 0.12f, d * 0.7f));
                    c.Elip(c.Hueso("cadera"), 1, new Vector3(w * 0.5f, ry * 0.95f, l * 0.2f), new Vector3(0f, ry * 0.12f, -l * 0.1f));
                    break;
                case "marsupiales-04":   // collar blanco y mancha en el anca
                    c.Elip(c.Hueso("pecho"), 1, new Vector3(w * 0.68f, ry * 0.4f, l * 0.08f), new Vector3(0f, -ry * 0.3f, l * 0.2f));
                    c.Elip(c.Hueso("cadera"), 1, new Vector3(w * 0.52f, ry * 0.2f, l * 0.07f), new Vector3(0f, ry * 0.15f, 0f));
                    break;
                case "marsupiales-05":   // cola pelada y cara clara
                    for (int i = 1; i <= 4; i++)
                        c.Tubo(c.Hueso("cola" + i), 1, Vector3.zero, new Vector3(0f, 0f, -rabo * 0.26f), H * (0.05f - 0.007f * i), H * (0.043f - 0.007f * i));
                    c.Elip(cabeza, 1, new Vector3(d * 0.34f, d * 0.26f, d * 0.3f), new Vector3(0f, -d * 0.14f, d * 0.55f));
                    break;
                case "marsupiales-06":   // raya dorsal y ojazos
                    c.Elip(tronco, 2, new Vector3(w * 0.1f, w * 0.08f, l * 0.55f), new Vector3(0f, ry * 1.02f, 0f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.17f, new Vector3(s * d * 0.3f, d * 0.08f, d * 0.55f));
                    break;
                case "marsupiales-07":   // cola negra de punta clara en cepillo
                    c.Elip(c.Hueso("cola3"), 2, new Vector3(H * 0.05f, H * 0.05f, rabo * 0.16f), new Vector3(0f, 0f, -rabo * 0.12f));
                    c.Elip(c.Hueso("cola4"), 1, new Vector3(H * 0.07f, H * 0.09f, rabo * 0.14f), new Vector3(0f, 0f, -rabo * 0.18f));
                    break;
            }
        }

        // Porte de reposo de las especies erguidas: tronco inclinado hacia arriba y manos colgando.
        static void Porte(FichaAnimal f, Postura p)
        {
            if (f.Id == "marsupiales-01")
            {
                p.Cabeceo += -36f; p.Cabeza += 30f; p.Cola += -4f;
                p.AlzarPie(0, 0f, 0.38f, -0.08f); p.AlzarPie(1, 0f, 0.38f, -0.08f);
            }
            else if (f.Id == "marsupiales-02")
            {
                p.Cabeceo += -42f; p.Cabeza += 38f; p.Cuello += 6f; p.Dy += -0.06f;
                p.AlzarPie(0, -0.1f, 0.6f, 0.1f); p.AlzarPie(1, 0.1f, 0.6f, 0.1f);
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // manos cortas y ancas altas: con menos vaiven al correr no pegan tirones
            if (f.Id == "marsupiales-07" && clip == SP.Vida.Clips.Correr) { p.Dy *= 0.2f; p.Cabeceo *= 0.2f; }
            if (f.Id == "marsupiales-01" && clip != SP.Vida.Clips.Morir)
            {   // salta solo con las traseras: las manos quedan recogidas
                float sube = p.Dy - p.Cabeceo * 0.0087f;
                p.Pie[0] = p.Pie[1] = Vector3.zero; Porte(f, p);
                p.Pie[0].y += sube; p.Pie[1].y += sube;
            }
            else if (f.Id == "marsupiales-02" && (clip == SP.Vida.Clips.Quieto || clip == CuerpoAnimal.Reaccion)) Porte(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            Porte(f, p);
            switch (clip)
            {
                case "boxear_erguido":   // golpes alternados, cabeza hacia atras
                {
                    float a = Marchas.Seno(t * 1.25f);
                    p.Cabeceo += -12f + 4f * Marchas.Seno(t * 2.5f); p.Cabeza += -4f; p.CabezaGiro = 16f * a; p.Giro += 10f * a; p.Orejas += 30f;
                    p.AlzarPie(0, 0f, 0.3f + 0.1f * a, 0.16f + 0.24f * a); p.AlzarPie(1, 0f, 0.3f - 0.1f * a, 0.16f - 0.24f * a); break;
                }
                case "trepar_abrazado":   // brazos alternados subiendo por un tronco, mira a los lados
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.625f + 0.25f);
                    p.Cabeceo += -16f; p.Dy += 0.05f * b; p.Alabeo += 9f * a; p.CabezaGiro = 35f * b; p.CabezaAlabeo += 14f * a; p.Orejas += 22f * Marchas.Seno(t * 1.25f);
                    p.AlzarPie(0, 0f, 0.3f * a, 0.15f); p.AlzarPie(1, 0f, -0.3f * a, 0.15f);
                    p.AlzarPie(2, -0.15f, 0.12f * Mathf.Max(0f, -a), 0.1f * -a); p.AlzarPie(3, 0.15f, 0.12f * Mathf.Max(0f, a), 0.1f * a); break;
                }
                case "taponar_con_grupa":   // cabeza adentro, anca que se menea de lado y patea tierra hacia atras
                {
                    float a = Marchas.Seno(t * 0.9375f), b = Marchas.Seno(t * 1.875f);
                    p.Cuello += 30f; p.Cabeza += 14f + 6f * b; p.Cabeceo += 9f; p.Dy += -0.09f; p.Giro += 14f * a; p.Onda = 1f; p.Alabeo += 5f * a;
                    p.Cola += 20f * b; p.Orejas += 35f + 15f * b; p.Lomo += 9f * b;
                    p.AlzarPie(2, 0f, 0.14f * Mathf.Max(0f, a), -0.28f * Mathf.Max(0f, a)); p.AlzarPie(3, 0f, 0.14f * Mathf.Max(0f, -a), -0.28f * Mathf.Max(0f, -a)); break;
                }
                case "chillar_fauces_abiertas":   // boca enorme a pulsos, cabeza que amenaza a un lado y otro
                {
                    float a = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 0.9375f), b = Marchas.Seno(t * 1.875f);
                    p.Boca += 8f + 40f * a; p.Cuello += -18f * a; p.Cabeza += -12f * a; p.CabezaGiro = 24f * b; p.Giro += -7f * b;
                    p.Orejas += 40f * a; p.Cola += 35f; p.ColaGiro += 30f * b; p.Dz += -0.06f * a;
                    p.AlzarPie(0, 0f, 0.2f * Mathf.Max(0f, b), 0.1f * Mathf.Max(0f, b)); break;
                }
                case "hacerse_la_muerta":   // se desploma de costado con la boca abierta y queda tiesa
                {
                    float k = Mathf.SmoothStep(0f, 1f, 1.6f * (0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f)));
                    p.Alabeo += 68f * k; p.Dy += -0.3f * k; p.Cuello += 24f * k; p.Cabeza += 14f * k; p.Boca += 34f * k; p.Cola += -28f * k; p.ColaGiro += 40f * k;
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, -0.45f * k, (i % 2 == 0 ? 0.12f : 0.55f) * k, (i < 2 ? 0.25f : -0.25f) * k);
                    break;
                }
                case "planear_desplegado":   // salta, abre las cuatro patas y timonea con la cola
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f);
                    float a = Marchas.Seno(t * 0.9375f);
                    p.Dy += 1.1f * k; p.Cabeceo += 10f * a * k; p.Alabeo += 18f * Marchas.Seno(t * 0.625f) * k; p.Cabeza += -14f * k;
                    p.ColaGiro += 28f * a; p.Cola += 20f * k;
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, (i % 2 == 0 ? -0.55f : 0.55f) * k, 0.9f * k, (i < 2 ? 0.35f : -0.35f) * k);
                    break;
                }
                case "escuchar_bajo_la_arena":   // orejas que giran cada una por su lado, hocico al suelo y una mano que rasca
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 1.875f);
                    p.Girar("orejaI", 0f, 40f * a, 24f * Mathf.Max(0f, a)); p.Girar("orejaD", 0f, 40f * Marchas.Seno(t * 0.625f + 0.35f), -24f * Mathf.Max(0f, -a));
                    p.Cuello += 26f + 18f * Marchas.Seno(t * 1.25f); p.Cabeza += 16f + 8f * b; p.CabezaAlabeo += 20f * a; p.Cola += 25f * Marchas.Seno(t * 0.9375f + 0.25f); p.Cabeceo += 8f; p.CabezaGiro = 30f * Marchas.Seno(t * 0.9375f);
                    p.AlzarPie(1, 0f, 0.14f * Mathf.Max(0f, b), 0.16f * b); break;
                }
            }
        }
    }
}
