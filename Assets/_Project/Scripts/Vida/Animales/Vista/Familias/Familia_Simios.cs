using UnityEngine;

namespace SP.Vida.Fauna
{
    // Simios (bipedos sin cola): cada especie con piezas propias de cabeza y cuerpo, y su conducta real como clip.
    // Brazos libres: +x en brazo_a los lleva atras (-x adelante/arriba), el z los abre (izquierdo -, derecho +); en brazo_b, -x dobla el codo.
    [FamiliaVida("simios", FamiliasAnimales.Primates)]
    public sealed class FamiliaSimios : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var cuello = c.Hueso("cuello"); var pecho = c.Hueso("columna2");
            float H = f.Alto, torso = f.P(1) * H, d = f.P(4) * H * 0.85f, ho = f.P(5) * H;
            Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * d;
            switch (f.Id)
            {
                case "simios-01":   // cresta sagital, arco de las cejas, joroba de trapecios, espalda plateada
                    c.Lamina(cabeza, 0, d * 0.22f, V(0f, 0.35f, 0.34f), V(0f, 0.82f, 0.02f), V(0f, 0.86f, -0.26f), V(0f, 0.2f, -0.48f));
                    c.Elip(cabeza, 1, V(0.46f, 0.11f, 0.17f), V(0f, 0.2f, 0.38f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 2, Vector3.one * d * 0.055f, V(s * 0.19f, 0.09f, 0.53f));
                        c.Elip(cabeza, 1, V(0.07f, 0.11f, 0.06f), V(s * 0.51f, 0.05f, 0f));
                        c.Elip(cabeza, 2, V(0.05f, 0.03f, 0.03f), V(s * 0.1f, -0.08f, 0.77f));
                    }
                    c.Elip(pecho, 0, new Vector3(ho * 0.46f, torso * 0.26f, ho * 0.3f), new Vector3(0f, torso * 0.47f, -ho * 0.08f));
                    c.Elip(pecho, 2, new Vector3(ho * 0.42f, torso * 0.3f, ho * 0.15f), new Vector3(0f, torso * 0.19f, -ho * 0.34f));
                    for (int i = 0; i < 2; i++)   // hombros y antebrazos macizos (mas que las piernas)
                    {
                        float br = f.P(2) * H * 0.5f;
                        c.Elip(c.Hueso("brazo" + i + "_a"), 0, new Vector3(H * 0.095f, br * 0.55f, H * 0.095f), new Vector3(0f, -br * 0.35f, 0f));
                        c.Elip(c.Hueso("brazo" + i + "_b"), 0, new Vector3(H * 0.085f, br * 0.45f, H * 0.085f), new Vector3(0f, -br * 0.48f, 0f));
                    }
                    break;
                case "simios-02":   // orejas en pantalla, cara clara
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, V(0.2f, 0.28f, 0.07f), V(s * 0.62f, 0.08f, -0.02f));
                        c.Elip(cabeza, 1, V(0.19f, 0.15f, 0.1f), V(s * 0.16f, 0.07f, 0.39f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.065f, V(s * 0.18f, 0.08f, 0.49f));
                    }
                    c.Elip(cabeza, 0, V(0.42f, 0.09f, 0.18f), V(0f, 0.24f, 0.4f));
                    break;
                case "simios-03":   // raya al medio con mechones a los costados, labios rosados, ojos oscuros
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(cabeza, 0, d * 0.12f, V(s * 0.3f, 0.45f, 0.15f), V(s * 0.95f, 0.5f, -0.1f), V(s * 0.8f, 0.05f, -0.18f), V(s * 0.42f, -0.15f, 0f));
                        c.Elip(cabeza, 0, V(0.2f, 0.12f, 0.3f), V(s * 0.19f, 0.47f, 0f));
                        c.Elip(cabeza, 0, Vector3.one * d * 0.085f, V(s * 0.2f, 0.08f, 0.48f));
                    }
                    c.Elip(cabeza, 2, V(0.21f, 0.05f, 0.08f), V(0f, -0.27f, 0.72f));
                    break;
                case "simios-04":   // discos faciales, papada, barba y flecos colgando de los brazos
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(cabeza, 1, d * 0.1f, V(s * 0.25f, 0.45f, 0.22f), V(s * 0.78f, 0.55f, 0.12f), V(s * 1.0f, 0.05f, 0.1f), V(s * 0.75f, -0.5f, 0.15f), V(s * 0.22f, -0.42f, 0.3f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.06f, V(s * 0.17f, 0.09f, 0.52f));
                    }
                    c.Lamina(cabeza, 2, d * 0.14f, V(-0.3f, -0.42f, 0.42f), V(0.3f, -0.42f, 0.42f), V(0.14f, -0.92f, 0.45f), V(-0.14f, -0.92f, 0.45f));
                    c.Elip(cuello, 1, V(0.46f, 0.36f, 0.3f), V(0f, -0.12f, 0.26f));
                    float br = f.P(2) * H * 0.5f, a = H * 0.11f;
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso("brazo" + i + "_a"), 0, H * 0.025f, new Vector3(0f, -br * 0.1f, 0f), new Vector3(s * a * 0.6f, -br * 0.45f, -a * 0.4f), new Vector3(s * a * 0.8f, -br * 1.05f, -a * 0.6f), new Vector3(0f, -br, 0f));
                        c.Lamina(c.Hueso("brazo" + i + "_b"), 0, H * 0.025f, new Vector3(0f, 0f, 0f), new Vector3(s * a * 0.8f, -br * 0.2f, -a * 0.8f), new Vector3(s * a * 0.45f, -br * 0.75f, -a * 0.5f), new Vector3(0f, -br * 0.8f, 0f));
                    }
                    break;
                }
                case "simios-05":   // anillo blanco, cara negra, copete redondo y manos y pies blancos
                    c.Elip(cabeza, 1, V(0.47f, 0.48f, 0.14f), V(0f, -0.03f, 0.39f));
                    c.Elip(cabeza, 0, V(0.33f, 0.34f, 0.14f), V(0f, -0.04f, 0.47f));
                    c.Elip(cabeza, 0, V(0.44f, 0.24f, 0.42f), V(0f, 0.4f, -0.05f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.085f, V(s * 0.14f, 0.03f, 0.61f));
                    break;
                case "simios-06":   // saco gular (hueso propio: se infla saliendo del cuello), cejas pobladas, ojos oscuros
                {
                    var saco = c.Hueso("saco", cuello, V(0f, 0f, 0.12f));
                    c.Elip(saco, 2, V(0.44f, 0.44f, 0.38f), V(0f, -0.14f, 0.14f));
                    c.Elip(cabeza, 0, V(0.44f, 0.1f, 0.18f), V(0f, 0.22f, 0.4f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 0, Vector3.one * d * 0.085f, V(s * 0.2f, 0.08f, 0.48f));
                        c.Elip(cabeza, 0, V(0.14f, 0.3f, 0.18f), V(s * 0.46f, -0.04f, -0.06f));
                    }
                    break;
                }
            }
        }

        // El gibon anda con los brazos en alto para equilibrarse: asi no le arrastran.
        static void BrazosDeGibon(Postura p)
        {
            p.AlaSube += 88f; p.Pinza += -15f;
            p.Girar("brazo0_b", 0f, 0f, -62f); p.Girar("brazo1_b", 0f, 0f, 62f);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            bool anda = clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr;
            // Los simios andan con las rodillas flexionadas (y sin estirar la pata no hay tirones de rodilla).
            // Sin guiñada ni rolido los nudillos apoyados no se arrastran.
            if (anda) { p.Dy -= 0.09f; p.Giro = 0f; p.Alabeo = 0f; }
            // En quieto, los que apoyan nudillos tienen los brazos fijos: se ve la respiracion en el lomo.
            if (f.Marcha == "nudillos" && clip == SP.Vida.Clips.Quieto) p.Lomo += 12f * Marchas.Seno(t / 3f);
            if (f.Id == "simios-05" && clip != SP.Vida.Clips.Morir && clip != SP.Vida.Clips.Atacar)
            {
                BrazosDeGibon(p);
                if (anda) p.AlaBarrido *= 0.3f;
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            const float Ciclo = 3.2f;
            switch (clip)
            {
                case "tamborilear_pecho":   // se yergue, ulula y golpea el pecho con las manos alternadas
                {
                    float g = Marchas.Seno(t * 6f / Ciclo), der = Mathf.Max(0f, g), izq = Mathf.Max(0f, -g);
                    p.Cabeceo += -34f; p.Dy += 0.07f; p.Cabeza += -6f + 7f * Marchas.Seno(t / Ciclo); p.Boca += 22f + 10f * Marchas.Seno(t * 3f / Ciclo);
                    p.Alabeo += 3f * g; p.CabezaGiro += 14f * Marchas.Seno(t / Ciclo);
                    p.Apoyado[2] = p.Apoyado[3] = false; p.AlaSube = 22f; p.Pinza = 100f;
                    p.Girar("brazo0_a", -18f, 62f - 28f * izq, -12f * izq); p.Girar("brazo1_a", -18f, -62f + 28f * der, 12f * der);
                    p.Girar("brazo0_b", 34f * izq - 10f); p.Girar("brazo1_b", 34f * der - 10f);
                    break;
                }
                case "cascar_nueces":   // en cuclillas: la izquierda sujeta la nuez, la derecha martilla con la piedra
                {
                    float s = Marchas.Seno(t * 3f / Ciclo), alto = 0.5f + 0.5f * s;
                    p.Dy += -0.22f; p.Cabeceo += 13f; p.Cabeza += 16f - 9f * alto; p.CabezaGiro += 10f; p.Giro += -8f * alto;
                    p.Apoyado[3] = false; p.AlaSube = 0f;
                    p.Girar("brazo1_a", -35f - 95f * alto, 0f, 6f); p.Girar("brazo1_b", -10f - 70f * alto);
                    p.Girar("brazo1_c", -30f * alto);
                    p.Boca += 8f * (1f - alto);
                    break;
                }
                case "despiojar_pelaje":   // sentado, separa el pelo con una mano y pellizca con la otra, mirando de cerca
                {
                    float a = Marchas.Seno(t * 4f / Ciclo), b = Marchas.Seno(t * 2f / Ciclo), k = Marchas.Seno(t / Ciclo);
                    p.Dy += -0.42f; p.Cabeceo += 16f; p.Cabeza += 18f + 5f * a; p.CabezaGiro += 22f * k; p.CabezaAlabeo += 17f * b;
                    p.AlaSube = 2f; p.Pinza = 62f; p.Boca += 7f + 7f * a;
                    p.Girar("brazo0_a", -46f + 8f * b, 28f + 16f * k, 0f); p.Girar("brazo1_a", -52f - 8f * b, -28f + 16f * k, 0f);
                    p.Girar("brazo0_b", 16f * a); p.Girar("brazo1_b", -16f * a);
                    p.Girar("brazo0_c", 0f, 0f, 24f * a); p.Girar("brazo1_c", 24f * a);
                    break;
                }
                case "trenzar_nido":   // abre los brazos, agarra ramas y las trae hacia la panza; luego las apisona
                {
                    float s = Marchas.Seno(t * 2f / Ciclo), abre = 0.5f + 0.5f * s, apisona = Marchas.Seno(t * 4f / Ciclo) * (1f - abre);
                    p.Dy += -0.16f - 0.06f * apisona; p.Cabeceo += 6f - 12f * abre; p.Cabeza += 16f - 26f * abre; p.Alabeo += 6f * Marchas.Seno(t / Ciclo);
                    p.Apoyado[2] = p.Apoyado[3] = false; p.AlaSube = 14f + 62f * abre; p.Pinza = 80f - 70f * abre;
                    p.Girar("brazo0_a", -48f, 30f * (1f - abre), 0f); p.Girar("brazo1_a", -48f, -30f * (1f - abre), 0f);
                    p.Girar("brazo0_c", -25f * apisona); p.Girar("brazo1_c", -25f * apisona);
                    break;
                }
                case "braquiacion":   // colgado: pendulo de todo el cuerpo, una mano suelta y va adelante mientras la otra sostiene
                {
                    float s = Marchas.Seno(t * 2f / Ciclo), c = Marchas.Seno(t * 2f / Ciclo + 0.25f), baja = Marchas.Seno(t * 4f / Ciclo);
                    p.Dy += 0.36f + 0.07f * baja; p.Dx += 0.14f * s; p.Alabeo += 15f * s; p.Giro += 16f * c; p.Cabeza += -10f;
                    p.AlzarPie(0, 0.14f * s, 0.62f + 0.12f * c, -0.05f + 0.2f * c); p.AlzarPie(1, 0.14f * s, 0.62f - 0.12f * c, -0.05f - 0.2f * c);
                    p.AlaSube = 150f; p.AlaDesfase = 0f; p.Pinza = -5f;
                    float izq = Mathf.Max(0f, s), der = Mathf.Max(0f, -s);   // la que suelta baja y barre
                    p.Girar("brazo0_a", -15f * c, 0f, 75f * izq * izq); p.Girar("brazo1_a", 15f * c, 0f, -75f * der * der);
                    p.Girar("brazo0_b", -35f * izq * izq); p.Girar("brazo1_b", -35f * der * der);
                    break;
                }
                case "inflar_saco_gular":   // echa la cabeza atras, el saco sale y late, ladra con la boca abierta
                {
                    float infla = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / Ciclo), late = Marchas.Seno(t * 4f / Ciclo);
                    float k = Mathf.Clamp01(infla * 1.4f);
                    p.Cuello += -14f * k; p.Cabeza += -24f * k + 6f * late * k; p.Boca += 30f * k * (0.5f + 0.5f * late);
                    p.Cabeceo += -8f * k; p.Dy += 0.04f * late * k; p.AlaSube = 24f * k; p.Pinza = 35f * k;
                    p.Girar("brazo0_a", -12f * k); p.Girar("brazo1_a", -12f * k);
                    float sale = k * (0.85f + 0.15f * late), d = f.P(4) * f.Alto * 0.85f, u = d / (f.P(0) * f.Alto);
                    p.Desplazar("saco", 0f, -0.12f * u * sale, 0.42f * u * sale);
                    break;
                }
            }
        }
    }
}
