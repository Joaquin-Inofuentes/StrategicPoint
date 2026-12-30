using UnityEngine;

namespace SP.Vida.Fauna
{
    // Loros y aves tropicales: piezas que hacen reconocible a cada especie y un gesto propio de su conducta real.
    [FamiliaVida("loros", FamiliasAnimales.Aves)]
    public sealed class FamiliaLoros : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H;
            float cuello = f.P(3) * H, pico = f.P(4) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f), d = r * 2f;
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola");

            void Vientre(int color, float k) => c.Elip(tronco, color, new Vector3(g * 0.82f * k, g * 0.8f * k, cl * 0.36f * k), new Vector3(0f, -g * 0.25f, cl * 0.08f), new Vector3(-inc, 0f, 0f));
            // Repinta la punta del ala (el esqueleto la hace con el color de detalle).
            void PuntaDeAla(int color, float largo)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f, c0 = cuerda * 0.8f, c1 = cuerda * 0.25f;
                    c.Lamina(c.Hueso("ala" + i + "_3"), color, g * 0.14f, new Vector3(0f, 0f, c0 * 0.37f), new Vector3(s * seg * largo, 0f, c1 * 0.4f),
                        new Vector3(s * seg * largo, 0f, -c1 * 0.8f), new Vector3(0f, 0f, -c0 * 0.67f));
                }
            }
            // Franja a lo largo del ala, por encima de la lamina.
            void Franja(int hueso, int color, float desde, float hasta)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    c.Lamina(c.Hueso("ala" + i + "_" + hueso), color, g * 0.34f, new Vector3(0f, 0f, cuerda * desde), new Vector3(s * seg, 0f, cuerda * desde),
                        new Vector3(s * seg, 0f, cuerda * hasta), new Vector3(0f, 0f, cuerda * hasta));
                }
            }

            switch (f.Id)
            {
                case "loros-01":   // cara blanca-amarilla, mandibula oscura, franja amarilla y cola escalonada
                    Vientre(0, 1.04f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.22f, r * 0.5f, r * 0.55f), new Vector3(s * r * 0.8f, -r * 0.08f, r * 0.45f));
                    c.Tubo(c.Hueso("mandibula"), 2, Vector3.zero, new Vector3(0f, -r * 0.2f, pico * 0.75f), r * 0.45f, r * 0.12f);
                    Franja(1, 1, 0.1f, -0.3f); Franja(2, 1, 0.1f, -0.3f);
                    c.Lamina(cola, 0, H * 0.03f, new Vector3(-g * 0.45f, 0f, 0f), new Vector3(g * 0.45f, 0f, 0f), new Vector3(g * 0.08f, 0f, -rabo * 0.65f), new Vector3(-g * 0.08f, 0f, -rabo * 0.65f));
                    break;

                case "loros-02":   // babero blanco, rabadilla y punta negra del pico
                    PuntaDeAla(0, 1f); Vientre(0, 1.04f);
                    c.Elip(cabeza, 2, new Vector3(r * 0.92f, r * 0.8f, r * 0.8f), new Vector3(0f, -r * 0.42f, r * 0.2f));
                    c.Tubo(c.Hueso("cuello3"), 2, new Vector3(0f, -r * 0.25f, 0f), new Vector3(0f, -r * 0.3f, cuello / 3f), r * 0.85f, r * 0.8f);
                    c.Elip(cabeza, 0, new Vector3(d * 0.14f, d * 0.2f, pico * 0.07f), new Vector3(0f, -d * 0.06f, r * 0.8f + pico * 0.99f));
                    c.Lamina(cola, 0, H * 0.025f, new Vector3(-g * 0.42f, 0f, 0f), new Vector3(g * 0.42f, 0f, 0f), new Vector3(g, 0f, -rabo), new Vector3(0f, 0f, -rabo * 1.14f), new Vector3(-g, 0f, -rabo));
                    break;

                case "loros-03":   // gorguera rubi y vientre claro
                    c.Elip(cabeza, 2, new Vector3(r * 0.85f, r * 0.6f, r * 0.75f), new Vector3(0f, -r * 0.55f, r * 0.25f));
                    break;

                case "loros-04":   // copete de plumas curvadas hacia adelante, con hueso propio
                {
                    Vientre(0, 1.04f); PuntaDeAla(0, 1f);
                    var h = c.Hueso("copete", cabeza, new Vector3(0f, r * 0.75f, r * 0.15f));
                    for (int k = 0; k < 5; k++)
                    {
                        float a = (-15f + k * 17f) * Mathf.Deg2Rad, largo = d * (1.35f - 0.08f * k), x = (k % 2 == 0 ? 0f : 1f) * r * 0.18f * (k == 1 ? -1f : 1f);
                        var medio = new Vector3(x, Mathf.Cos(a) * largo * 0.7f, -Mathf.Sin(a) * largo * 0.7f);
                        var punta = medio + new Vector3(x, Mathf.Cos(a - 0.8f) * largo * 0.45f, -Mathf.Sin(a - 0.8f) * largo * 0.45f);
                        c.Tubo(h, 2, Vector3.zero, medio, r * 0.2f, r * 0.17f); c.Tubo(h, 2, medio, punta, r * 0.17f, 0f);
                    }
                    break;
                }

                case "loros-05":   // pico amarillo, pecho rojo, cobertoras sueltas y dos plumas larguisimas en arco
                {
                    c.Tubo(cabeza, 2, new Vector3(0f, -r * 0.05f, r * 0.8f), new Vector3(0f, -r * 0.05f, r * 0.8f + pico * 1.05f), d * 0.23f, 0f);
                    PuntaDeAla(0, 1f);
                    c.Lamina(cola, 0, H * 0.02f, new Vector3(-g * 0.45f, H * 0.006f, 0f), new Vector3(g * 0.45f, H * 0.006f, 0f), new Vector3(g * 0.5f, H * 0.006f, -rabo * 0.8f), new Vector3(-g * 0.5f, H * 0.006f, -rabo * 0.8f));
                    Franja(1, 0, -0.45f, -0.95f);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h1 = c.Hueso(i == 0 ? "plumaI" : "plumaD", cola, new Vector3(s * g * 0.25f, 0f, -rabo * 0.3f), new Vector3(16f, 0f, 0f));
                        var h2 = c.Hueso(i == 0 ? "puntaI" : "puntaD", h1, new Vector3(s * g * 0.2f, 0f, -H * 0.75f), new Vector3(-24f, 0f, 0f));
                        c.Lamina(h1, 0, H * 0.012f, new Vector3(-g * 0.22f, 0f, 0f), new Vector3(g * 0.22f, 0f, 0f), new Vector3(s * g * 0.2f + g * 0.2f, 0f, -H * 0.75f), new Vector3(s * g * 0.2f - g * 0.2f, 0f, -H * 0.75f));
                        c.Lamina(h2, 0, H * 0.012f, new Vector3(-g * 0.2f, 0f, 0f), new Vector3(g * 0.2f, 0f, 0f), new Vector3(s * g * 0.15f, 0f, -H * 0.8f));
                        c.Punta(h2, new Vector3(s * g * 0.15f, 0f, -H * 0.8f));
                    }
                    break;
                }

                case "loros-06":   // disco facial de buho, bigotes y panza
                    Vientre(1, 1.08f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, new Vector3(r * 0.55f, r * 0.62f, r * 0.3f), new Vector3(s * r * 0.45f, -r * 0.08f, r * 0.75f), new Vector3(0f, s * 28f, 0f));
                        c.Elip(cabeza, 2, Vector3.one * r * 0.15f, new Vector3(s * r * 0.55f, r * 0.14f, r * 1.04f));
                        for (int k = 0; k < 3; k++)
                            c.Tubo(cabeza, 2, new Vector3(s * r * 0.3f, -r * 0.3f, r * 0.95f), new Vector3(s * r * (1.15f + 0.1f * k), -r * (0.2f + 0.28f * k), r * 1.05f), r * 0.05f, 0f);
                    }
                    for (int i = 0; i < 8; i++)   // moteado del lomo
                        c.Elip(tronco, 2, Vector3.one * g * 0.13f, new Vector3((i % 2 == 0 ? -1f : 1f) * g * (0.3f + 0.1f * (i % 3)), g * 0.85f, cl * (0.22f - i * 0.075f)), null);
                    break;

                case "loros-07":   // casco de dos puntas sobre el pico, cuello claro y banda negra en la cola
                {
                    Vientre(0, 1.04f);
                    for (int i = 1; i <= 3; i++)
                        c.Tubo(c.Hueso("cuello" + i), 2, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.14f), r * (0.86f - 0.08f * i), r * (0.8f - 0.08f * i));
                    var h = c.Hueso("casco", cabeza, new Vector3(0f, r * 0.75f, r * 0.6f));
                    c.Elip(h, 1, new Vector3(r * 0.55f, r * 0.42f, pico * 0.36f), new Vector3(0f, r * 0.12f, pico * 0.14f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(h, 1, new Vector3(s * r * 0.28f, r * 0.2f, pico * 0.3f), new Vector3(s * r * 0.4f, r * 1.0f, pico * 0.56f), r * 0.3f, 0f);
                    c.Elip(cola, 0, new Vector3(g * 0.95f, H * 0.014f, rabo * 0.11f), new Vector3(0f, 0f, -rabo * 0.66f));
                    Franja(2, 2, -0.2f, -0.55f);
                    break;
                }
            }
        }

        // Porte posado: cuerpo erguido, cabeza nivelada, alas plegadas algo levantadas y cuerpo asentado para que los dedos lleguen.
        static void Porte(FichaAnimal f, Postura p)
        {
            float e = f.Buscar("erguido").NSeguro(0, 0f);
            p.Cabeceo -= e; p.Cuello += 0.45f * e; p.Cabeza += 0.55f * e; p.Cola += 0.6f * e;
            float pata = f.P(2) * f.Alto, g = f.P(7) * f.Alto * 0.5f, rad = e * Mathf.Deg2Rad;
            float alto = pata + g * (0.75f - 0.45f * Mathf.Cos(rad)), atras = g * 0.45f * Mathf.Sin(rad), alcance = pata * 1.05f;
            float falta = alto - Mathf.Sqrt(Mathf.Max(0f, alcance * alcance - atras * atras));
            if (falta > 0f) p.Dy -= falta / Mathf.Max(pata, f.Alto * 0.2f);
        }

        static void RecogerPuntas(FichaAnimal f, Postura p)
        {
            float a = f.Buscar("alzapunta").NSeguro(0, 0f) * Mathf.Clamp01(p.AlaPliegue);
            p.Girar("ala0_1", 0f, a); p.Girar("ala1_1", 0f, -a);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // El colibrí no camina: al "caminar" avanza en vuelo lento, con las patas recogidas.
            if (f.Id == "loros-03" && clip == Clips.Caminar)
            {
                p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false; p.Pie[0] = p.Pie[1] = Vector3.zero;
                p.Dy = 2f + 0.15f * Marchas.Seno(t / 1.6f); p.Cabeceo = -25f; p.Cabeza = 20f; p.Cuello = 10f;
                p.AlaPliegue = 0f; p.AlaSube = 10f + 16f * Marchas.Seno(t * 1.875f); p.AlaBarrido = 30f * Marchas.Seno(t * 1.875f + 0.25f); p.Cola = -10f;
            }
            if (p.Patas < 0.5f && clip != Clips.Morir) Porte(f, p);
            if (clip == Clips.Quieto) p.Cuello += 11f * Marchas.Seno(t / 3.3f);
            // Zancada corta: con la pata corta, levantar mucho el pie quiebra la rodilla de golpe.
            if (clip == Clips.Caminar || clip == Clips.Correr) { p.Pie[0].y *= 0.45f; p.Pie[1].y *= 0.45f; }
            RecogerPuntas(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            if (clip != "libar_suspendido") Porte(f, p);
            switch (clip)
            {
                case "partir_nuez_en_la_pata":   // sube la pata izquierda al pico y muele con la mandibula
                {
                    p.AlzarPie(0, 0.25f, 0.55f + 0.08f * Onda(t, 2), 0.45f);
                    p.Alabeo += 7f; p.Dx += 0.12f;
                    p.Cuello += 38f + 9f * Onda(t, 2); p.Cabeza += 30f + 9f * Onda(t, 5);
                    p.CabezaAlabeo += -24f + 12f * Onda(t, 1); p.Boca += 14f + 13f * Onda(t, 5, 0.25f); p.Cola += 12f * Onda(t, 1, 0.25f);
                    break;
                }
                case "lanzar_fruta_al_aire":   // agacha, lanza la cabeza hacia atras con el pico abierto y traga
                {
                    float k = Mathf.Clamp01(0.5f - 0.75f * Mathf.Cos(Vuelta * 2f * t / Periodo));
                    k = k * k * (3f - 2f * k);
                    p.Cuello += 28f - 68f * k; p.Cabeza += 20f - 62f * k; p.Boca += 30f * k;
                    p.Cabeceo += 10f - 18f * k; p.Cola += -8f + 30f * k; p.Dy += -0.07f + 0.06f * k;
                    p.CabezaGiro += 18f * Onda(t, 1);
                    break;
                }
                case "libar_suspendido":   // suspendido frente a la flor: alas en ocho y arremetidas cortas con el pico
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(Vuelta * 2f * t / Periodo);
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 4f + 0.25f * Onda(t, 1); p.Dz += -0.5f + 1.4f * k;
                    p.Cabeceo += -42f + 12f * k; p.AlaPliegue = 0f; p.AlaSube = 10f + 16f * Onda(t, 6, 0.25f); p.AlaBarrido = 32f * Onda(t, 6);
                    p.Cuello += 26f; p.Cabeza += 22f + 14f * k; p.Cola += -18f + 20f * Onda(t, 2, 0.25f); p.Boca += 8f * k;
                    break;
                }
                case "danzar_con_copete":   // cabecea fuerte, cambia de pata y abre el copete
                {
                    float paso = Onda(t, 2), k = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo);
                    p.AlzarPie(0, 0f, 0.3f * Mathf.Max(0f, paso), 0f); p.AlzarPie(1, 0f, 0.3f * Mathf.Max(0f, -paso), 0f);
                    p.Alabeo += 9f * paso; p.Giro += 20f * Onda(t, 1); p.Dy += -0.08f * Mathf.Abs(Onda(t, 4));
                    p.Cuello += 30f * Onda(t, 4); p.Cabeza += 16f * Onda(t, 4, 0.2f); p.Boca += 12f * k;
                    p.AlaPliegue = 0.6f; p.AlaSube = 24f + 14f * Onda(t, 4, 0.5f); p.Cola += 14f * Onda(t, 2, 0.25f);
                    p.Girar("copete", 42f - 72f * k + 10f * Onda(t, 4));
                    break;
                }
                case "ondear_plumas_de_cortejo":   // se estira, sacude las alas apenas y hace serpentear las dos plumas
                {
                    p.Cuello += -16f + 10f * Onda(t, 1); p.CabezaGiro += 45f * Onda(t, 1, 0.25f); p.Cabeza += -6f;
                    p.Cabeceo += 7f * Onda(t, 2); p.Cola += 9f + 9f * Onda(t, 2, 0.25f);
                    p.AlaPliegue = 0.85f; p.AlaSube = 9f + 8f * Onda(t, 3);
                    p.Girar("plumaI", 14f + 14f * Onda(t, 2), 20f * Onda(t, 1)); p.Girar("plumaD", 14f + 14f * Onda(t, 2, 0.2f), 20f * Onda(t, 1, 0.2f));
                    p.Girar("puntaI", 22f * Onda(t, 2, 0.6f)); p.Girar("puntaD", 22f * Onda(t, 2, 0.8f));
                    break;
                }
                case "bramar_con_buche_inflado":   // se aplasta, hunde el pico contra el buche y late con cada bramido
                {
                    float infla = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo), late = Mathf.Abs(Onda(t, 3)) * infla;
                    p.Dy += -0.18f * infla - 0.04f * late; p.Cabeceo += 15f * infla;
                    p.Cuello += -30f * infla + 9f * late; p.Cabeza += 40f * infla + 7f * late; p.Boca += 16f * late;
                    p.AlaPliegue = 1f - 0.3f * infla; p.AlaSube = 20f * infla + 10f * late; p.Cola += -6f * infla + 8f * late;
                    p.Desplazar("cuello1", 0f, -0.08f * late, 0.16f * infla);
                    break;
                }
                case "chocar_el_casco":   // echa la cabeza atras y la descarga de lado como un martillo, dos veces
                {
                    float s = Onda(t, 2), carga = Mathf.Max(0f, -s), golpe = Mathf.Max(0f, s); golpe *= golpe;
                    p.Cuello += -34f * carga + 30f * golpe; p.Cabeza += -18f * carga + 22f * golpe;
                    p.CabezaGiro += 34f * Onda(t, 1); p.CuelloGiro += 22f * Onda(t, 1); p.CabezaAlabeo += 26f * Onda(t, 1, 0.25f) * golpe;
                    p.Dz += -0.1f * carga + 0.16f * golpe; p.Cabeceo += -8f * carga + 9f * golpe;
                    p.AlaPliegue = 1f - 0.45f * golpe; p.AlaSube = 30f * golpe; p.Cola += 18f * golpe - 8f * carga; p.Boca += 14f * carga;
                    break;
                }
            }
            RecogerPuntas(f, p);
        }
    }
}
