using UnityEngine;

namespace SP.Vida.Fauna
{
    // Pinguinos y aves marinas: piezas que las hacen reconocibles (aletas, penachos, buche) y un gesto propio de su conducta real.
    [FamiliaVida("marinas", FamiliasAnimales.Aves)]
    public sealed class FamiliaMarinas : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        static bool Pinguino(FichaAnimal f) => f.Id == "marinas-01" || f.Id == "marinas-02";

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H;
            float cuello = f.P(3) * H, pico = f.P(4) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f), d = r * 2f;
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f);
            float ancho = d * f.Buscar("pico").NSeguro(1, 0.2f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var mandibula = c.Hueso("mandibula");
            var raiz = new Vector3(0f, -r * 0.05f, r * 0.8f);

            void Vientre(int color, float k) => c.Elip(tronco, color, new Vector3(g * 0.82f * k, g * 0.8f * k, cl * 0.36f * k), new Vector3(0f, -g * 0.25f, cl * 0.08f), new Vector3(-inc, 0f, 0f));
            // Pico propio que envuelve al del esqueleto (para darle otro color).
            void PicoRecto(int color)
            {
                c.Tubo(cabeza, color, raiz, raiz + new Vector3(0f, -ancho * 0.25f, pico * 1.05f), ancho * 1.15f, ancho * 0.15f);
                c.Tubo(mandibula, color, Vector3.zero, new Vector3(0f, 0f, pico * 0.85f), ancho * 0.7f, ancho * 0.1f);
            }
            // Aleta rigida de pinguino: cuelga al costado con su propio hueso (en el espacio del tronco, -z es hacia abajo al erguirse).
            void Aletas(float largo, float anchoAleta)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    var h = c.Hueso(i == 0 ? "aletaI" : "aletaD", tronco, new Vector3(s * g * 0.9f, cl * 0.22f * Mathf.Sin(inc * Mathf.Deg2Rad), cl * 0.22f * Mathf.Cos(inc * Mathf.Deg2Rad)), new Vector3(-inc, -s * 14f, 0f));
                    c.Lamina(h, 0, g * 0.14f, new Vector3(0f, -anchoAleta * 0.5f, 0f), new Vector3(0f, anchoAleta * 0.5f, 0f),
                        new Vector3(s * g * 0.12f, anchoAleta * 0.45f, -largo * 0.6f), new Vector3(s * g * 0.18f, 0f, -largo),
                        new Vector3(s * g * 0.12f, -anchoAleta * 0.35f, -largo * 0.7f));
                    c.Punta(h, new Vector3(s * g * 0.18f, 0f, -largo));
                }
            }

            switch (f.Id)
            {
                case "marinas-01":   // cuerpo de barril, pliegue del vientre, parches naranjas en el cuello y aletas largas
                    Vientre(1, 1.12f);
                    c.Elip(tronco, 0, new Vector3(g * 1.04f, g * 0.8f, cl * 0.36f), new Vector3(0f, g * 0.24f, -cl * 0.04f), new Vector3(-inc, 0f, 0f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 2, new Vector3(r * 0.2f, r * 0.55f, r * 0.42f), new Vector3(s * r * 0.8f, -r * 0.25f, -r * 0.25f), new Vector3(25f, 0f, 0f));
                    PicoRecto(0);
                    Aletas(cl * 0.56f, g * 0.55f);
                    break;

                case "marinas-02":   // penachos amarillos abiertos hacia los lados y atras, pico naranja
                    Vientre(1, 1.1f);
                    PicoRecto(2);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso(i == 0 ? "penachoI" : "penachoD", cabeza, new Vector3(s * r * 0.55f, r * 0.5f, r * 0.45f));
                        for (int k = 0; k < 4; k++)
                        {
                            var punta = new Vector3(s * r * (0.7f + 0.35f * k), r * (1.35f - 0.35f * k), -r * (0.7f + 0.35f * k));
                            c.Tubo(h, 2, Vector3.zero, punta, r * 0.2f, 0f);
                        }
                    }
                    Aletas(cl * 0.55f, g * 0.6f);
                    break;

                case "marinas-03":   // cuerpo blanco, alas de puntas oscuras muy finas y cuello ancho
                    Vientre(0, 1.05f);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso("ala" + i + "_2"), 2, g * 0.3f, new Vector3(0f, 0f, -cuerda * 0.3f), new Vector3(s * seg, 0f, -cuerda * 0.15f),
                            new Vector3(s * seg, 0f, -cuerda * 0.62f), new Vector3(0f, 0f, -cuerda * 0.66f));
                    }
                    c.Elip(cabeza, 2, new Vector3(r * 0.7f, r * 0.1f, r * 0.3f), new Vector3(0f, r * 0.38f, r * 0.72f));
                    break;

                case "marinas-04":   // bolsa bajo la mandibula, cabeza clara y punta ganchuda
                {
                    Vientre(0, 1.04f);
                    var bolsa = c.Hueso("buche", mandibula, new Vector3(0f, 0f, pico * 0.4f));
                    c.Lamina(bolsa, 1, ancho * 0.9f, new Vector3(0f, 0f, -pico * 0.45f), new Vector3(0f, 0f, pico * 0.55f),
                        new Vector3(0f, -pico * 0.28f, pico * 0.1f), new Vector3(0f, -pico * 0.34f, -pico * 0.25f));
                    c.Elip(cabeza, 2, new Vector3(r * 0.98f, r * 0.75f, r * 1.05f), new Vector3(0f, r * 0.32f, -r * 0.05f));
                    c.Tubo(cabeza, 2, raiz + new Vector3(0f, ancho * 0.5f, 0f), raiz + new Vector3(0f, 0f, pico), ancho * 0.7f, ancho * 0.5f);
                    c.Tubo(cabeza, 2, raiz + new Vector3(0f, 0f, pico), raiz + new Vector3(0f, -ancho * 1.5f, pico * 1.08f), ancho * 0.5f, 0f);
                    break;
                }

                case "marinas-05":   // pico alto y plano de tres bandas, carrillos blancos y capucha negra
                {
                    var p0 = raiz + new Vector3(0f, 0f, -r * 0.1f);
                    c.Lamina(cabeza, 2, r * 0.45f, p0 + new Vector3(0f, r * 0.8f, 0f), p0 + new Vector3(0f, r * 0.45f, pico * 0.8f),
                        p0 + new Vector3(0f, -r * 0.35f, pico * 1.35f), p0 + new Vector3(0f, -r * 0.8f, 0f));
                    c.Lamina(cabeza, 1, r * 0.5f, p0 + new Vector3(0f, r * 0.7f, pico * 0.3f), p0 + new Vector3(0f, r * 0.55f, pico * 0.5f),
                        p0 + new Vector3(0f, -r * 0.7f, pico * 0.5f), p0 + new Vector3(0f, -r * 0.75f, pico * 0.3f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, new Vector3(r * 0.34f, r * 0.64f, r * 0.72f), new Vector3(s * r * 0.68f, -r * 0.08f, r * 0.12f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.07f, new Vector3(s * r * 1.0f, r * 0.2f, r * 0.4f));
                    }
                    break;
                }

                case "marinas-06":   // buche rojo inflable, alas quebradas con primarias largas y tijera muy abierta
                {
                    Vientre(0, 1.04f);
                    var buche = c.Hueso("buche", c.Hueso("cuello1"), new Vector3(0f, -r * 0.9f, cuello * 0.3f));
                    c.Elip(buche, 2, new Vector3(r * 1.15f, r * 1.35f, r * 1.25f), new Vector3(0f, -r * 0.5f, 0f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso("ala" + i + "_3"), 0, H * 0.008f, new Vector3(s * seg * 0.7f, 0f, cuerda * 0.2f), new Vector3(s * seg * 1.35f, 0f, -cuerda * 0.75f),
                            new Vector3(s * seg * 0.6f, 0f, -cuerda * 0.4f));
                        c.Lamina(c.Hueso("cola"), 0, H * 0.008f, new Vector3(s * g * 0.1f, 0f, -rabo * 0.2f), new Vector3(s * g * 0.55f, 0f, -rabo * 0.2f),
                            new Vector3(s * g * 2.1f, 0f, -rabo * 1.25f));
                    }
                    break;
                }
            }
        }

        // Porte erguido: gira el cuerpo nariz arriba, nivela la cabeza y asienta la cadera para que los dedos lleguen al piso.
        static void Porte(FichaAnimal f, Postura p)
        {
            float e = f.Buscar("erguido").NSeguro(0, 0f);
            p.Cabeceo -= e; p.Cuello += 0.45f * e; p.Cabeza += 0.55f * e; p.Cola += (Pinguino(f) ? 0.2f : 0.6f) * e;
            float pata = f.P(2) * f.Alto, g = f.P(7) * f.Alto * 0.5f, rad = e * Mathf.Deg2Rad;
            float alto = pata + g * (0.45f - 0.45f * Mathf.Cos(rad)), atras = g * 0.45f * Mathf.Sin(rad), alcance = pata * 1.06f;
            float falta = alto - Mathf.Sqrt(Mathf.Max(0f, alcance * alcance - atras * atras));
            if (falta > 0f) p.Dy -= falta / Mathf.Max(pata, f.Alto * 0.2f);
        }

        static void RecogerPuntas(FichaAnimal f, Postura p)
        {
            float a = f.Buscar("alzapunta").NSeguro(0, 0f) * Mathf.Clamp01(p.AlaPliegue);
            p.Girar("ala0_1", 0f, a); p.Girar("ala1_1", 0f, -a);
        }

        // Aletas del pinguino: 'abre' las separa del cuerpo, 'adelante' las lleva hacia el pecho.
        static void Aletear(Postura p, float abreI, float abreD, float adelante = 0f)
        {
            p.Girar("aletaI", adelante, abreI); p.Girar("aletaD", adelante, -abreD);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            bool pinguino = Pinguino(f);
            if (p.Patas < 0.5f && (pinguino || clip != Clips.Morir)) Porte(f, p);
            if (clip == Clips.Quieto) p.Cuello += 9f * Marchas.Seno(t / 3.3f + 0.3f);
            // Pasos cortos: con la pata corta, levantar mucho el pie quiebra la rodilla de golpe.
            if (clip == Clips.Caminar || clip == Clips.Correr)
            {
                float k = f.Marcha == "saltitos" ? 0.55f : f.Id == "marinas-05" ? 0.22f : 0.45f;
                p.Pie[0].y *= k; p.Pie[1].y *= k;
                // Rodilla algo flexionada: cerca de la pata estirada el angulo cambia de golpe.
                if (f.Marcha == "saltitos") p.Dy *= 0.4f;
                if (f.Id == "marinas-02" || f.Id == "marinas-05") { p.Dy -= 0.14f; }
            }
            if (pinguino)
            {
                float abre = 6f + Mathf.Clamp(p.AlaSube, -20f, 40f);
                if (clip == Clips.Atacar || clip == Clips.Dano) abre += (1f - p.AlaPliegue) * 45f;
                if (clip == Clips.Caminar || clip == Clips.Correr) { abre += 14f; p.Alabeo *= 1.6f; }
                if (clip == CuerpoAnimal.Reaccion) abre += 22f + 8f * Marchas.Seno(t / 1.5f);
                Aletear(p, abre, abre);
            }
            RecogerPuntas(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            if (clip != "excavar_madriguera") Porte(f, p);
            switch (clip)
            {
                case "incubar_huevo_sobre_las_patas":   // se dobla a mirar el huevo entre los pies, lo acomoda con el pico y se mece
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo);
                    p.Cabeceo += 16f * k; p.Alabeo += 9f * Onda(t, 1); p.Giro += 14f * Onda(t, 2, 0.25f); p.Dz += 0.12f * Onda(t, 1, 0.25f);
                    p.Cuello += 62f * k; p.Cabeza += 34f * k + 9f * k * Onda(t, 4); p.CabezaGiro += 34f * Onda(t, 2);
                    p.Boca += 14f * k * (0.5f + 0.5f * Onda(t, 4, 0.25f));
                    Aletear(p, 4f + 18f * k, 4f + 18f * k, 16f * k);
                    break;
                }
                case "sacudir_penachos_amarillos":   // exhibicion: sacude la cabeza de lado a lado con las aletas abiertas
                {
                    p.CabezaAlabeo += 30f * Onda(t, 4); p.CabezaGiro += 36f * Onda(t, 4, 0.25f);
                    p.Cuello += -16f + 10f * Onda(t, 2); p.Cabeza += -20f; p.Boca += 16f + 14f * Onda(t, 4, 0.5f);
                    p.Girar("penachoI", 18f * Onda(t, 4, 0.3f)); p.Girar("penachoD", -18f * Onda(t, 4, 0.3f));
                    float a = 48f + 24f * Onda(t, 2, 0.25f);
                    Aletear(p, a, a);
                    p.Alabeo += 5f * Onda(t, 2);
                    break;
                }
                case "apuntar_pico_al_cielo":   // cortejo: abre las alas enteras, estira el cuello al cielo y marca el paso
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo);
                    p.AlaPliegue = 0.45f - 0.41f * Mathf.Cos(Vuelta * 2f * t / Periodo); p.AlaSube = 14f + 12f * Onda(t, 2, 0.25f); p.AlaBarrido = -10f * k;
                    p.Cabeceo += 14f - 30f * k; p.Cuello += 40f - 92f * k; p.Cabeza += 22f - 66f * k; p.CabezaGiro += 45f * (1f - k) * Onda(t, 3); p.Giro += 16f * Onda(t, 1); p.Boca += 18f * k * (0.5f + 0.5f * Onda(t, 5));
                    float s = Onda(t, 3);
                    p.AlzarPie(0, 0f, 0.12f * Mathf.Max(0f, s) * Mathf.Max(0f, s), 0f); p.AlzarPie(1, 0f, 0.12f * Mathf.Max(0f, -s) * Mathf.Max(0f, -s), 0f);
                    p.Alabeo += 4f * s; p.Cola += 20f * k;
                    break;
                }
                case "tragar_pez_con_el_buche":   // levanta el pico, abre la bolsa y sacude el pez garganta abajo
                {
                    float k = Mathf.Clamp01(0.5f - 0.75f * Mathf.Cos(Vuelta * t / Periodo));
                    k = k * k * (3f - 2f * k);
                    p.Cuello += -36f * k; p.Cabeza += -44f * k + 8f * k * Onda(t, 4);
                    p.Boca += 34f * k; p.Girar("buche", 16f * k * Onda(t, 4, 0.3f));
                    p.Desplazar("buche", 0f, -0.1f * k, 0f);
                    p.CabezaGiro += 20f * (1f - k) * Onda(t, 2) + 14f * k * Onda(t, 3);
                    p.Cola += 14f * Onda(t, 2, 0.25f); p.AlaPliegue = 1f - 0.22f * k; p.AlaSube = 24f * k;
                    break;
                }
                case "excavar_madriguera":   // cuerpo volcado adelante: picotea la tierra y la patea hacia atras con un pie y con el otro
                {
                    float sale = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo);
                    p.Cabeceo += 16f - 26f * sale; p.Cuello += 44f - 50f * sale + 14f * Onda(t, 5); p.Cabeza += 26f - 30f * sale + 14f * Onda(t, 5, 0.2f); p.Boca += 14f + 12f * Onda(t, 5, 0.5f); p.CabezaGiro += 28f * Onda(t, 1); p.Giro += 16f * Onda(t, 1, 0.25f);
                    p.Dy += -0.1f;
                    float s = Onda(t, 2), a = Mathf.Max(0f, s), b = Mathf.Max(0f, -s);
                    p.AlzarPie(0, 0f, 0.3f * a * a, -0.55f * a * a); p.AlzarPie(1, 0f, 0.3f * b * b, -0.55f * b * b);
                    p.Alabeo += 8f * s; p.Cola += 26f + 12f * Onda(t, 6, 0.3f);
                    p.AlaPliegue = 0.6f; p.AlaSube = 20f + 14f * Onda(t, 4, 0.25f);
                    break;
                }
                case "inflar_buche_rojo":   // cortejo: infla el buche, echa la cabeza atras y hace vibrar las alas abiertas
                {
                    float k = Mathf.Clamp01(0.5f - 0.7f * Mathf.Cos(Vuelta * t / Periodo));
                    p.Desplazar("buche", 0f, -0.55f * k, 0.25f * k); p.Girar("buche", 22f * k * Onda(t, 3));
                    p.Cabeceo += -12f * k; p.Cuello += -30f * k; p.Cabeza += -22f * k; p.CabezaGiro += 24f * Onda(t, 1, 0.25f);
                    p.Boca += k * (12f + 10f * Onda(t, 6));
                    p.AlaPliegue = 1f - 0.82f * k; p.AlaSube = 22f * k + 7f * k * Onda(t, 6); p.AlaDesfase = 6f * k * Onda(t, 6, 0.25f);
                    p.Cola += 10f * Onda(t, 2);
                    break;
                }
            }
            RecogerPuntas(f, p);
        }
    }
}
