using UnityEngine;

namespace SP.Vida.Fauna
{
    // Corvidos y carroñeras: piezas que hacen reconocible a cada especie y un gesto propio de su conducta real.
    [FamiliaVida("corvidos", FamiliasAnimales.Aves)]
    public sealed class FamiliaCorvidos : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H, pata = f.P(2) * H;
            float cuello = f.P(3) * H, pico = f.P(4) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f), d = r * 2f;
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f), ancho = d * f.Buscar("pico").NSeguro(1, 0.2f);
            float gp = Mathf.Max(H * 0.018f, g * 0.13f) * f.Buscar("patas").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola"); var boca = c.Hueso("mandibula");
            var raizPico = new Vector3(0f, -r * 0.05f, r * 0.8f);

            void Calzas(int color, float a, float largo)
            {
                for (int i = 0; i < 2; i++)
                    c.Elip(c.Hueso("pata" + i + "_a"), color, new Vector3(a, pata * 0.52f * largo, a * 1.1f), new Vector3(0f, -pata * 0.28f, 0f));
            }
            // Primarias separadas en la punta del ala; 'largo' en fracciones de segmento.
            void Digitadas(int cuantas, float largo, float grueso)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f; var h = c.Hueso("ala" + i + "_3");
                    for (int k = 0; k < cuantas; k++)
                    {
                        float u = cuantas == 1 ? 0f : (float)k / (cuantas - 1);
                        float z = cuerda * (0.14f - 0.6f * u), z2 = z - cuerda * (0.05f + 0.2f * u);
                        c.Lamina(h, 2, H * 0.006f, new Vector3(s * seg * 0.9f, 0f, z + cuerda * grueso), new Vector3(s * seg * (1f + largo), 0f, z2),
                            new Vector3(s * seg * 0.9f, 0f, z - cuerda * grueso));
                    }
                }
            }
            // Parche de color sobre un tramo del ala (desde/hasta en fraccion del segmento, atras en cuerdas).
            void Parche(int tramo, int color, float desde, float hasta, float adelante, float atras)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    c.Lamina(c.Hueso("ala" + i + "_" + tramo), color, g * 0.34f, new Vector3(s * seg * desde, 0f, cuerda * adelante), new Vector3(s * seg * hasta, 0f, cuerda * adelante),
                        new Vector3(s * seg * hasta, 0f, -cuerda * atras), new Vector3(s * seg * desde, 0f, -cuerda * atras));
                }
            }
            void Vientre(int color, float k) => c.Elip(tronco, color, new Vector3(g * 0.82f * k, g * 0.8f * k, cl * 0.36f * k), new Vector3(0f, -g * 0.25f, cl * 0.08f), new Vector3(-inc, 0f, 0f));
            void Ojos(int color, float k)
            {
                for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, color, Vector3.one * d * k, new Vector3(s * r * 0.9f, r * 0.22f, r * 0.52f));
            }
            // Tapa el pico claro del esqueleto con el color que corresponde.
            void Pico(int color)
            {
                c.Tubo(cabeza, color, raizPico, raizPico + new Vector3(0f, 0f, pico * 1.04f), ancho * 1.12f, 0f);
                c.Tubo(boca, color, Vector3.zero, new Vector3(0f, 0f, pico * 0.83f), ancho * 0.68f, 0f);
            }

            switch (f.Id)
            {
                case "corvidos-01":   // culmen macizo, cerdas nasales, golilla de plumas en punta y cola en rombo
                    Pico(0);
                    c.Tubo(cabeza, 0, raizPico + new Vector3(0f, ancho * 0.5f, 0f), raizPico + new Vector3(0f, ancho * 0.05f, pico * 0.85f), ancho, 0f);
                    for (int k = -2; k <= 2; k++)
                        c.Tubo(c.Hueso("cuello3"), k % 2 == 0 ? 0 : 2, new Vector3(k * r * 0.28f, -r * 0.55f, cuello * 0.15f), new Vector3(k * r * 0.5f, -r * (1.9f - 0.2f * Mathf.Abs(k)), -cuello * 0.05f), r * 0.28f, 0f);
                    Ojos(2, 0.08f);
                    c.Lamina(cola, 0, H * 0.012f, new Vector3(0f, H * 0.01f, -rabo * 0.5f), new Vector3(g * 0.75f, H * 0.01f, -rabo * 0.95f), new Vector3(0f, H * 0.01f, -rabo * 1.35f), new Vector3(-g * 0.75f, H * 0.01f, -rabo * 0.95f));
                    Digitadas(4, 0.3f, 0.1f);
                    break;

                case "corvidos-02":   // pico y vientre, hombreras blancas y cola escalonada irisada
                    Pico(0); Ojos(1, 0.07f);
                    Vientre(1, 1.08f);
                    Parche(1, 1, 0.1f, 1f, 0.3f, 0.3f);
                    c.Lamina(cola, 0, H * 0.02f, new Vector3(-g * 0.3f, H * 0.012f, -rabo * 0.75f), new Vector3(g * 0.3f, H * 0.012f, -rabo * 0.75f), new Vector3(0f, H * 0.012f, -rabo * 1.15f));
                    Digitadas(1, 0.3f, 0.22f);
                    break;

                case "corvidos-03":   // cresta propia, bigoteras, parche azul barrado y rabadilla blanca
                {
                    Pico(2); Vientre(0, 1.06f); Ojos(1, 0.1f);
                    var cresta = c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.6f, r * 0.2f), new Vector3(-12f, 0f, 0f));
                    for (int k = 0; k < 4; k++)
                        c.Tubo(cresta, k % 2 == 0 ? 0 : 2, new Vector3(0f, 0f, r * (0.3f - 0.3f * k)), new Vector3(0f, r * (1.2f + 0.12f * k), -r * (0.1f + 0.45f * k)), r * 0.3f, 0f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 2, new Vector3(r * 0.18f, r * 0.2f, r * 0.62f), new Vector3(s * r * 0.72f, -r * 0.45f, r * 0.45f), new Vector3(20f, 0f, 0f));
                    Parche(1, 1, 0.3f, 1f, 0.45f, 0.05f);
                    Parche(2, 2, 0.2f, 0.45f, 0.4f, 0.6f);
                    c.Elip(tronco, 1, new Vector3(g * 0.6f, g * 0.45f, cl * 0.14f), new Vector3(0f, g * 0.45f, -cl * 0.34f));
                    break;
                }

                case "corvidos-04":   // gorguera, cabeza y cuello de plumon claro, lomo encorvado y manos oscuras
                {
                    var c1 = c.Hueso("cuello1");
                    for (int k = 0; k < 10; k++)
                    {
                        float a = k * Vuelta / 10f;
                        c.Elip(c1, 1, Vector3.one * r * 0.85f, new Vector3(Mathf.Sin(a) * r * 1.15f, Mathf.Cos(a) * r * 1.15f, cuello * 0.08f));
                    }
                    c.Elip(cabeza, 1, new Vector3(r * 0.98f, r * 0.98f, r * 1.1f));
                    for (int i = 1; i <= 3; i++)
                        c.Tubo(c.Hueso("cuello" + i), 1, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.14f), r * (0.92f - 0.07f * i), r * (0.86f - 0.07f * i));
                    Ojos(2, 0.09f);
                    c.Elip(tronco, 0, new Vector3(g * 0.85f, g * 0.75f, cl * 0.24f), new Vector3(0f, g * 0.5f, cl * 0.12f));
                    Vientre(0, 1.05f);
                    Calzas(1, g * 0.28f, 0.65f);
                    Digitadas(6, 0.4f, 0.09f);
                    break;
                }

                case "corvidos-05":   // cabeza pelada roja, pico de marfil, secundarias plateadas y cola larga redondeada
                    c.Elip(cabeza, 1, new Vector3(r * 0.97f, r * 0.98f, r * 1.12f));
                    c.Tubo(c.Hueso("cuello3"), 1, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.15f), r * 0.75f, r * 0.72f);
                    Ojos(2, 0.1f);
                    Vientre(0, 1.05f);
                    Parche(2, 2, 0f, 1f, -0.15f, 0.75f);
                    c.Elip(cola, 0, new Vector3(g * 0.7f, H * 0.014f, rabo * 0.22f), new Vector3(0f, 0f, -rabo * 0.98f));
                    Digitadas(6, 0.55f, 0.07f);
                    break;

                case "corvidos-06":   // antifaz y barbas, pecho anaranjado, cola en cuña, calzas y el hueso
                {
                    c.Elip(cabeza, 1, new Vector3(r, r * 0.98f, r * 1.1f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 2, new Vector3(r * 0.14f, r * 0.24f, r * 0.75f), new Vector3(s * r * 0.9f, r * 0.2f, r * 0.45f), new Vector3(18f, 0f, 0f));
                        c.Tubo(boca, 2, new Vector3(s * r * 0.2f, -r * 0.1f, pico * 0.15f), new Vector3(s * r * 0.3f, -r * 1.7f, pico * 0.4f), r * 0.2f, 0f);
                    }
                    c.Elip(c.Hueso("cuello2"), 1, new Vector3(r * 1.05f, r * 1.05f, cuello * 0.4f), new Vector3(0f, 0f, cuello * 0.1f));
                    Vientre(1, 1.05f);
                    c.Lamina(cola, 2, H * 0.012f, new Vector3(-g * 0.55f, H * 0.012f, -rabo * 0.7f), new Vector3(g * 0.55f, H * 0.012f, -rabo * 0.7f), new Vector3(0f, H * 0.012f, -rabo * 1.3f));
                    Calzas(1, g * 0.42f, 0.8f);
                    Digitadas(2, 0.75f, 0.14f);
                    var hueso = c.Hueso("osamenta", c.Hueso("dedos1"), new Vector3(0f, H * 0.035f, H * 0.05f));
                    float l = H * 0.17f, rh = H * 0.018f;
                    c.Tubo(hueso, 1, new Vector3(-l, 0f, 0f), new Vector3(l, 0f, 0f), rh, rh);
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = -1; k <= 1; k += 2) c.Elip(hueso, 1, Vector3.one * rh * 1.6f, new Vector3(s * l, 0f, k * rh));
                    break;
                }
            }
        }

        // Porte de ave posada: cuerpo erguido ('erguido', grados), cabeza nivelada y cola caida; asienta el cuerpo para que los dedos lleguen.
        static void Porte(FichaAnimal f, Postura p)
        {
            float e = f.Buscar("erguido").NSeguro(0, 0f);
            p.Cabeceo -= e; p.Cuello += 0.45f * e; p.Cabeza += 0.55f * e; p.Cola += 0.6f * e;
            float pata = f.P(2) * f.Alto, g = f.P(7) * f.Alto * 0.5f, rad = e * Mathf.Deg2Rad;
            float alto = pata + g * (0.75f - 0.45f * Mathf.Cos(rad)), atras = g * 0.45f * Mathf.Sin(rad), alcance = pata * 1.05f;
            float falta = alto - Mathf.Sqrt(Mathf.Max(0f, alcance * alcance - atras * atras));
            if (falta > 0f) p.Dy -= falta / Mathf.Max(pata, f.Alto * 0.2f);
        }

        // Las puntas de las alas plegadas se levantan para que no atraviesen el piso.
        static void RecogerPuntas(FichaAnimal f, Postura p)
        {
            float a = f.Buscar("alzapunta").NSeguro(0, 0f) * Mathf.Clamp01(p.AlaPliegue);
            p.Girar("ala0_1", 0f, a); p.Girar("ala1_1", 0f, -a);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (p.Patas < 0.5f && clip != Clips.Morir) Porte(f, p);
            if (clip == Clips.Quieto) p.Cuello += 11f * Marchas.Seno(t / 3.3f);
            else if (clip == CuerpoAnimal.Reaccion && f.Reaccion == "ignora")
            {
                p.Cuello += 16f * Marchas.Seno(t / 1.5f + 0.25f); p.Cola += 9f * Marchas.Seno(t / 1.5f);
            }
            if (clip == Clips.Caminar || clip == Clips.Correr) { p.Pie[0].y *= 0.45f; p.Pie[1].y *= 0.45f; }
            RecogerPuntas(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            if (clip != "planear_en_uve" && clip != "soltar_hueso_desde_lo_alto") Porte(f, p);
            switch (clip)
            {
                case "croar_erizando_golilla":   // tres graznidos: estira el cuello adelante y abajo, abre alas en hombreras y abre la cola
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(Vuelta * 3f * t / Periodo);
                    p.Cuello += -14f + 42f * k; p.Cabeza += 6f - 34f * k; p.Boca += 36f * k;
                    p.Cabeceo += 16f * k; p.Cola += 26f * k; p.AlaPliegue = 1f - 0.3f * k; p.AlaSube = 24f * k;
                    p.CabezaGiro += 28f * Onda(t, 1); p.Girar("cuello3", 0f, 0f, 16f * Onda(t, 6));
                    break;
                }
                case "balancear_cola_larga":   // cola que sube y baja y barre, con el cuerpo que gira a saltitos
                    p.Cola += 14f + 34f * Onda(t, 3); p.ColaGiro += 30f * Onda(t, 2);
                    p.Cabeceo += -7f * Onda(t, 3); p.Giro += 26f * Onda(t, 1); p.Cabeza += 8f * Onda(t, 3);
                    p.CabezaGiro += -36f * Onda(t, 1, 0.2f); p.CabezaAlabeo += 18f * Onda(t, 2, 0.25f);
                    break;
                case "enterrar_bellota":   // clava el pico en el suelo, lo sacude de lado y mira si lo vieron
                {
                    float k = Mathf.Clamp01(0.5f + 1.1f * Onda(t, 1)), mira = 1f - k;
                    p.Cabeceo += 34f * k; p.Cuello += 62f * k; p.Cabeza += 22f * k + 9f * k * Onda(t, 6);
                    p.CabezaGiro += 34f * k * Onda(t, 4) + 62f * mira * Onda(t, 2);
                    p.Cola += 34f * k; p.Boca += 14f * k;
                    p.Girar("cresta", -35f * mira + 20f * k);
                    break;
                }
                case "hundir_cuello_en_carronia":   // agachado, mete todo el cuello y tira hacia atras con las alas entreabiertas
                {
                    float tiron = 0.5f - 0.5f * Mathf.Cos(Vuelta * 2f * t / Periodo);
                    p.Dy += -0.12f; p.Dz += 0.2f - 0.45f * tiron; p.Cabeceo += 30f - 24f * tiron;
                    p.Cuello += 70f - 52f * tiron; p.Cabeza += -8f - 20f * tiron;
                    p.CabezaAlabeo += 30f * Onda(t, 3) * tiron; p.CuelloGiro += 24f * Onda(t, 1);
                    p.AlaPliegue = 0.85f - 0.35f * tiron; p.AlaSube = 14f + 24f * tiron; p.Cola += 6f + 22f * tiron; p.Boca += 26f * (1f - tiron);
                    break;
                }
                case "planear_en_uve":   // planeo tambaleante del jote: alas en V que se hamacan sin aletear
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 0.8f + 0.18f * Onda(t, 3, 0.25f); p.Dx += 1.1f * Onda(t, 2); p.Dz += 0.35f * Onda(t, 1, 0.25f);
                    p.AlaPliegue = 0f; p.AlaSube = 24f + 4f * Onda(t, 3); p.AlaDesfase = 9f * Onda(t, 3, 0.25f);
                    p.Cabeceo += -4f + 5f * Onda(t, 2); p.Alabeo += 22f * Onda(t, 2, 0.25f) + 9f * Onda(t, 3);
                    p.Cuello += 26f; p.Cabeza += 22f + 18f * Onda(t, 1, 0.25f); p.CabezaGiro += 34f * Onda(t, 1); p.Cola += -8f + 7f * Onda(t, 3, 0.5f);
                    break;
                case "soltar_hueso_desde_lo_alto":   // sube aleteando lento, suelta el hueso, lo sigue con la vista y se lanza detras
                {
                    float u = Mathf.Repeat(t / Periodo, 1f);
                    float cae = Mathf.SmoothStep(0f, 1f, (u - 0.34f) / 0.36f), vuelve = Mathf.SmoothStep(0f, 1f, (u - 0.84f) / 0.16f);
                    float pica = Mathf.SmoothStep(0f, 1f, (u - 0.5f) / 0.3f) * (1f - vuelve);
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 3f - 1.2f * pica; p.Dz += 0.4f * Onda(t, 1);
                    p.AlaPliegue = 0.45f * pica; p.AlaSube = 28f * (1f - pica) * Onda(t, 3); p.AlaBarrido = 24f * pica;
                    p.Cabeceo += -12f + 46f * pica; p.Cuello += 14f + 30f * cae * (1f - vuelve); p.Cabeza += 16f + 26f * cae * (1f - vuelve);
                    p.Cola += -14f + 24f * pica; p.Boca += 20f * cae * (1f - vuelve);
                    // el hueso cae y vuelve a las garras al cerrar el ciclo
                    float caida = cae * (1f - vuelve);
                    p.Desplazar("osamenta", 0f, -2.6f * caida, 0f);
                    p.Girar("osamenta", 0f, 70f * Onda(t, 2) * caida, 40f * caida);
                    break;
                }
            }
            RecogerPuntas(f, p);
        }
    }
}
