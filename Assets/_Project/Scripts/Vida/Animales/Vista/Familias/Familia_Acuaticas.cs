using UnityEngine;

namespace SP.Vida.Fauna
{
    // Aves de agua dulce y costa: piezas que hacen reconocible a cada especie y un gesto propio de su conducta real.
    [FamiliaVida("acuaticas", FamiliasAnimales.Aves)]
    public sealed class FamiliaAcuaticas : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));
        // 0..1..0, n veces por periodo.
        static float Vaiven(float t, int n) => 0.5f - 0.5f * Mathf.Cos(Vuelta * n * t / Periodo);

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H, pata = f.P(2) * H;
            float cuello = f.P(3) * H, pico = f.P(4) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f);
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f);
            float gp = Mathf.Max(H * 0.018f, g * 0.13f) * f.Buscar("patas").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola");

            // Capa que cubre el vientre del esqueleto (que usa el color del pico).
            void Vientre(int color, float k) => c.Elip(tronco, color, new Vector3(g * 0.82f * k, g * 0.8f * k, cl * 0.36f * k), new Vector3(0f, -g * 0.25f, cl * 0.08f), new Vector3(-inc, 0f, 0f));
            void Capuchon(int color) => c.Elip(cabeza, color, new Vector3(r * 1.0f, r * 1.02f, r * 1.1f), new Vector3(0f, r * 0.04f, -r * 0.03f));

            switch (f.Id)
            {
                case "acuaticas-01":   // cabeza verde, collar blanco, pecho oscuro, popa alta y rizo de la cola
                {
                    Vientre(0, 1.05f); Capuchon(2);
                    var c3 = c.Hueso("cuello3");
                    c.Tubo(c3, 2, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.15f), r * 0.86f, r * 0.92f);
                    c.Elip(c3, 1, new Vector3(r * 0.95f, r * 0.95f, r * 0.2f));
                    c.Elip(tronco, 0, new Vector3(g * 0.8f, g * 0.62f, cl * 0.2f), new Vector3(0f, g * 0.28f, -cl * 0.34f), new Vector3(16f, 0f, 0f));
                    var a = new Vector3(0f, H * 0.02f, -rabo * 0.55f); var b = a + new Vector3(0f, g * 0.55f, -rabo * 0.25f);
                    c.Tubo(cola, 2, a, b, g * 0.09f, g * 0.07f); c.Tubo(cola, 2, b, b + new Vector3(0f, g * 0.1f, rabo * 0.35f), g * 0.07f, 0f);
                    break;
                }

                case "acuaticas-02":   // carúncula negra sobre el pico, antifaz, alas en bóveda y cola en punta blanca
                {
                    Vientre(0, 1.05f);
                    c.Elip(cabeza, 2, new Vector3(r * 0.42f, r * 0.55f, r * 0.5f), new Vector3(0f, r * 0.55f, r * 0.95f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var h = c.Hueso(s < 0 ? "bovedaI" : "bovedaD", tronco, new Vector3(s * g * 0.55f, g * 0.45f, 0f));
                        c.Lamina(h, 0, g * 0.22f, new Vector3(0f, 0f, cl * 0.3f), new Vector3(s * g * 0.45f, g * 0.95f, cl * 0.06f), new Vector3(s * g * 0.4f, g * 1.05f, -cl * 0.3f),
                            new Vector3(s * g * 0.1f, g * 0.45f, -cl * 0.62f), new Vector3(0f, -g * 0.05f, -cl * 0.35f));
                    }
                    c.Tubo(cola, 0, Vector3.zero, new Vector3(0f, g * 0.25f, -rabo * 1.3f), g * 0.5f, 0f);
                    for (int i = 0; i < 2; i++)   // puntas de ala blancas
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso("ala" + i + "_3"), 0, g * 0.14f, new Vector3(0f, 0f, cuerda * 0.3f), new Vector3(s * seg * 1.08f, 0f, cuerda * 0.1f),
                            new Vector3(s * seg * 1.08f, 0f, -cuerda * 0.2f), new Vector3(0f, 0f, -cuerda * 0.55f));
                    }
                    break;
                }

                case "acuaticas-03":   // pechuga y popa blanca, barriga colgante y tarsos naranjas
                {
                    c.Elip(tronco, 2, new Vector3(g * 0.78f, g * 0.62f, cl * 0.3f), new Vector3(0f, -g * 0.52f, -cl * 0.12f));
                    c.Elip(tronco, 2, new Vector3(g * 0.55f, g * 0.45f, cl * 0.18f), new Vector3(0f, -g * 0.1f, -cl * 0.44f));
                    for (int i = 0; i < 2; i++) c.Tubo(c.Hueso("pata" + i + "_b"), 1, Vector3.zero, new Vector3(0f, -pata * 0.58f, 0f), gp * 1.15f, gp);
                    break;
                }

                case "acuaticas-04":   // velas del lomo, melena que cae a la nuca, ceja clara y patillas
                {
                    Vientre(0, 1.05f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var h = c.Hueso(s < 0 ? "velaI" : "velaD", tronco, new Vector3(s * g * 0.45f, g * 0.65f, -cl * 0.12f));
                        c.Lamina(h, 0, g * 0.14f, new Vector3(0f, -g * 0.1f, cl * 0.17f), new Vector3(s * g * 0.3f, g * 1.35f, -cl * 0.04f), new Vector3(s * g * 0.22f, g * 1.1f, -cl * 0.25f),
                            new Vector3(0f, -g * 0.1f, -cl * 0.17f));
                        c.Elip(cabeza, 1, new Vector3(r * 0.14f, r * 0.2f, r * 0.85f), new Vector3(s * r * 0.82f, r * 0.45f, -r * 0.1f), new Vector3(-16f, 0f, 0f));
                        c.Lamina(cabeza, 0, r * 0.16f, new Vector3(s * r * 0.7f, -r * 0.1f, r * 0.4f), new Vector3(s * r * 1.5f, -r * 1.25f, -r * 0.5f), new Vector3(s * r * 0.7f, -r * 0.45f, -r * 0.5f));
                    }
                    c.Lamina(cabeza, 2, r * 0.8f, new Vector3(0f, r * 0.8f, r * 0.7f), new Vector3(0f, r * 1.5f, -r * 0.4f), new Vector3(0f, r * 0.2f, -r * 2.3f), new Vector3(0f, -r * 0.6f, -r * 1.5f), new Vector3(0f, 0f, -r * 0.4f));
                    break;
                }

                case "acuaticas-05":   // penacho negro doble, gorguera abierta y garganta blanca
                {
                    c.Elip(cabeza, 1, new Vector3(r * 0.94f, r * 0.7f, r * 0.98f), new Vector3(0f, -r * 0.34f, r * 0.08f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var p = c.Hueso(s < 0 ? "penachoI" : "penachoD", cabeza, new Vector3(s * r * 0.4f, r * 0.7f, -r * 0.3f));
                        c.Lamina(p, 2, r * 0.2f, new Vector3(0f, -r * 0.1f, r * 0.4f), new Vector3(s * r * 0.55f, r * 1.7f, -r * 1.0f), new Vector3(0f, -r * 0.2f, -r * 0.5f));
                        var go = c.Hueso(s < 0 ? "gorgueraI" : "gorgueraD", cabeza, new Vector3(s * r * 0.55f, -r * 0.15f, -r * 0.2f));
                        c.Lamina(go, 2, r * 0.22f, new Vector3(0f, r * 0.5f, r * 0.3f), new Vector3(s * r * 1.15f, r * 0.15f, -r * 0.35f), new Vector3(s * r * 0.9f, -r * 0.9f, -r * 0.45f), new Vector3(0f, -r * 0.75f, 0f));
                    }
                    break;
                }

                case "acuaticas-06":   // escudo frontal y dedos con lóbulos
                {
                    Vientre(0, 1.05f);
                    c.Elip(cabeza, 1, new Vector3(r * 0.42f, r * 0.72f, r * 0.24f), new Vector3(0f, r * 0.55f, r * 0.9f), new Vector3(-22f, 0f, 0f));
                    float dedo = Mathf.Max(H * 0.09f, g * 0.55f) * f.Buscar("pie").NSeguro(1, 1f);
                    for (int i = 0; i < 2; i++)
                    {
                        var h = c.Hueso("dedos" + i);
                        for (int k = -1; k <= 1; k++)
                        {
                            float largo = dedo * (k == 0 ? 1f : 0.8f), x = k * dedo * 0.45f, ancho = gp * 1.5f;
                            c.Lamina(h, 2, gp * 0.5f, new Vector3(0f, gp * 0.5f, 0f), new Vector3(x * 0.6f - ancho, gp * 0.5f, largo * 0.6f),
                                new Vector3(x, gp * 0.5f, largo * 1.05f), new Vector3(x * 0.6f + ancho, gp * 0.5f, largo * 0.6f));
                        }
                    }
                    break;
                }

                case "acuaticas-07":   // cabeza verde, pecho claro y cuchara ancha al final del pico
                {
                    Vientre(0, 1.05f); Capuchon(2);
                    float ancho = r * 2f * 0.32f;
                    c.Elip(cabeza, 1, new Vector3(ancho * 1.7f, ancho * 0.4f, pico * 0.27f), new Vector3(0f, -r * 0.08f, r * 0.8f + pico * 0.8f));
                    c.Tubo(c.Hueso("cuello3"), 2, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.15f), r * 0.8f, r * 0.9f);
                    break;
                }

                case "acuaticas-08":   // bolsa amarilla de la garganta, mejilla, copete corto y muslos negros
                {
                    Vientre(0, 1.05f);
                    c.Elip(c.Hueso("mandibula"), 1, new Vector3(r * 0.55f, r * 0.62f, r * 0.8f), new Vector3(0f, -r * 0.3f, -r * 0.1f));
                    c.Lamina(cabeza, 2, r * 0.4f, new Vector3(0f, r * 0.8f, r * 0.2f), new Vector3(0f, r * 1.4f, -r * 1.3f), new Vector3(0f, r * 0.3f, -r * 0.8f));
                    for (int i = 0; i < 2; i++)
                        c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(g * 0.34f, pata * 0.34f, g * 0.4f), new Vector3(0f, -pata * 0.2f, 0f));
                    break;
                }
            }
        }

        // Porte erguido ('erguido', grados): cabeza nivelada, cola caída y cuerpo asentado para que los pies lleguen al piso.
        static void Porte(FichaAnimal f, Postura p)
        {
            float e = f.Buscar("erguido").NSeguro(0, 0f);
            if (e <= 0f) return;
            p.Cabeceo -= e; p.Cuello += 0.45f * e; p.Cabeza += 0.55f * e; p.Cola += 0.5f * e;
            float pata = f.P(2) * f.Alto, g = f.P(7) * f.Alto * 0.5f, rad = e * Mathf.Deg2Rad;
            float alto = pata + g * (0.45f - 0.45f * Mathf.Cos(rad)), atras = g * 0.45f * Mathf.Sin(rad), alcance = pata * 1.05f;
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
            if (p.Patas < 0.5f && clip != Clips.Morir) Porte(f, p);
            // Zancada baja: con la pata corta, levantar mucho el pie quiebra la rodilla de golpe.
            if (clip == Clips.Caminar || clip == Clips.Correr) { p.Pie[0].y *= 0.2f; p.Pie[1].y *= 0.2f; }
            RecogerPuntas(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            if (clip != "patear_recostada_en_el_agua" && clip != "chapuzar_cola_arriba") Porte(f, p);
            switch (clip)
            {
                case "chapuzar_cola_arriba":   // hunde la cabeza, queda con la popa al cielo, menea la cola y patalea
                {
                    float k = Mathf.Clamp01(0.5f - 0.8f * Mathf.Cos(Vuelta * t / Periodo));
                    p.Cabeceo += 68f * k; p.Dy += 0.2f * k; p.Cuello += 62f * k; p.Cabeza += 20f * k;
                    p.Cola += 20f * k; p.ColaGiro += 24f * k * Onda(t, 5);
                    for (int i = 0; i < 2; i++)
                    {
                        float rema = Onda(t, 3, i * 0.5f);
                        p.AlzarPie(i, 0f, k * (0.55f + 0.25f * rema), -k * (0.3f + 0.2f * Onda(t, 3, i * 0.5f + 0.25f)));
                    }
                    break;
                }
                case "arquear_alas_de_cisne":   // alas en bóveda, cuello echado atrás en ese y empujones de pecho
                {
                    float k = Vaiven(t, 2);
                    p.AlaPliegue = 1f - 0.5f * k; p.AlaSube = 48f * k; p.AlaBarrido = 18f * k;
                    p.Girar("cuello1", -14f - 16f * k); p.Girar("cuello2", 8f * k); p.Girar("cuello3", 24f + 18f * k); p.Cabeza += 26f + 6f * k;
                    p.Girar("bovedaI", 0f, 0f, 20f * k); p.Girar("bovedaD", 0f, 0f, -20f * k);
                    p.Dz += 0.7f * Onda(t, 1, 0.25f); p.Cabeceo += -10f * k; p.Giro += 28f * Onda(t, 1); p.CabezaGiro += 30f * Onda(t, 1, 0.5f);
                    break;
                }
                case "sisear_cuello_tendido":   // cuello rastrero que barre, pico abierto, aletazos y pisadas
                {
                    p.Cabeceo += 12f; p.Cuello += 62f + 6f * Onda(t, 4); p.Cabeza += -38f; p.CuelloGiro += 36f * Onda(t, 1); p.CabezaGiro += 14f * Onda(t, 2);
                    p.Boca += 24f + 12f * Onda(t, 5);
                    float aleteo = Onda(t, 3);
                    p.AlaPliegue = 0.55f - 0.25f * aleteo; p.AlaSube = 16f + 24f * aleteo; p.Dz += 0.35f * Onda(t, 1); p.Giro += 16f * Onda(t, 1, 0.25f); p.Cola += 12f + 8f * Onda(t, 3, 0.25f);
                    for (int i = 0; i < 2; i++)
                    {
                        float alza = Mathf.Max(0f, Onda(t, 3, i * 0.5f));
                        p.AlzarPie(i, 0f, 0.22f * alza * alza, 0.1f * alza);
                    }
                    break;
                }
                case "alzar_velas_de_cortejo":   // bebe, se vuelve a acicalar detrás de la vela y la despliega
                {
                    float k = Vaiven(t, 1), bebe = Vaiven(t, 3) * (1f - k);
                    p.Cuello += 58f * bebe - 16f * k; p.Cabeza += 26f * bebe + 24f * k; p.CuelloGiro += 62f * k; p.CabezaGiro += 75f * k;
                    p.Boca += 14f * Vaiven(t, 6); p.Cola += 18f * k + 9f * Onda(t, 5) * k; p.Cabeceo += 10f * bebe - 9f * k;
                    p.Girar("velaI", 0f, 0f, 16f * k); p.Girar("velaD", -10f * k, 0f, -34f * k);
                    p.AlaPliegue = 1f - 0.22f * k; p.AlaSube = 20f * k;
                    break;
                }
                case "sacudir_gorguera":   // cuello estirado, gorguera abierta y sacudidas rápidas de cabeza
                {
                    float k = Vaiven(t, 1);
                    p.Cuello += -16f - 8f * k; p.Cabeza += 14f + 10f * Onda(t, 2);
                    p.CabezaGiro += 44f * Onda(t, 5) * (0.4f + 0.6f * k); p.CuelloGiro += 12f * Onda(t, 1, 0.25f);
                    p.Girar("gorgueraI", 0f, 26f + 14f * k, 0f); p.Girar("gorgueraD", 0f, -26f - 14f * k, 0f);
                    p.Girar("penachoI", 22f * k, 0f, 18f * k); p.Girar("penachoD", 22f * k, 0f, -18f * k);
                    p.Boca += 14f * Vaiven(t, 3); p.Dy += 0.12f * Onda(t, 2);
                    break;
                }
                case "patear_recostada_en_el_agua":   // se echa atrás sobre la cola, bate las alas y lanza patadas alternas
                {
                    p.Cabeceo += -44f + 6f * Onda(t, 2); p.Dy += 0.12f + 0.04f * Onda(t, 5);
                    p.Cuello += 30f + 10f * Onda(t, 5, 0.25f); p.Cabeza += 24f - 14f * Onda(t, 5); p.Boca += 18f * Vaiven(t, 4);
                    p.AlaPliegue = 0.25f; p.AlaSube = 12f + 26f * Onda(t, 4); p.AlaBarrido = 16f; p.Cola += 34f;
                    for (int i = 0; i < 2; i++)
                    {
                        float golpe = 0.5f + 0.5f * Onda(t, 5, i * 0.5f);
                        p.AlzarPie(i, 0f, 0.25f + 0.55f * golpe, 0.15f + 0.65f * golpe);
                    }
                    break;
                }
                case "filtrar_barriendo_el_agua":   // pico a ras del agua barriendo de lado a lado, con castañeteo
                    p.Cabeceo += 15f; p.Dy += -0.12f + 0.03f * Onda(t, 4); p.Dz += 0.18f * Onda(t, 1);
                    p.Cuello += 50f + 5f * Onda(t, 4); p.Cabeza += -12f; p.CuelloGiro += 48f * Onda(t, 2); p.CabezaGiro += 22f * Onda(t, 2, 0.15f);
                    p.Boca += 8f + 8f * Onda(t, 6); p.Giro += 9f * Onda(t, 2, 0.25f); p.Cola += 10f * Onda(t, 4, 0.25f); p.ColaGiro += 20f * Onda(t, 2, 0.5f);
                    break;
                case "secar_alas_abiertas":   // posado erguido, alas colgando abiertas que abanica, mirando alrededor
                {
                    float abanico = Onda(t, 3);
                    p.AlaPliegue = 0.08f + 0.45f * Vaiven(t, 1); p.AlaSube = -4f + 22f * abanico; p.Giro += 26f * Onda(t, 1, 0.5f); p.Alabeo += 7f * Onda(t, 2); p.AlaBarrido = -12f + 5f * Onda(t, 3, 0.25f);
                    p.Cabeceo += -5f + 3f * abanico; p.Cuello += -10f + 9f * Onda(t, 1, 0.25f); p.CabezaGiro += 58f * Onda(t, 1);
                    p.Cabeza += 8f * Onda(t, 2); p.Boca += 20f * Vaiven(t, 2); p.Cola += -8f + 7f * Onda(t, 3, 0.4f);
                    break;
                }
            }
            RecogerPuntas(f, p);
        }
    }
}
