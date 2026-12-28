using UnityEngine;

namespace SP.Vida.Fauna
{
    // Aves zancudas: cada especie suma su silueta propia y un gesto de su conducta real.
    [FamiliaVida("zancudas", FamiliasAnimales.Aves)]
    public sealed class FamiliaZancudas : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));
        // Subida suave de 0 a 1 entre a y b (segundos).
        static float Tramo(float t, float a, float b) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - a) / (b - a)));

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H, pata = f.P(2) * H;
            float cuello = f.P(3) * H, pico = f.P(4) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f), d = r * 2f;
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f);
            float gp = Mathf.Max(H * 0.018f, g * 0.13f) * f.Buscar("patas").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza");
            var inclinado = new Vector3(-inc, 0f, 0f);

            // Cañas de la pata de un color propio, encima de las del esqueleto.
            void Canillas(int color)
            {
                for (int i = 0; i < 2; i++)
                    c.Tubo(c.Hueso("pata" + i + "_b"), color, Vector3.zero, new Vector3(0f, -pata * 0.59f, 0f), gp * 1.15f, gp);
            }
            void Vientre(int color) => c.Elip(tronco, color, new Vector3(g * 0.87f, g * 0.85f, cl * 0.38f), new Vector3(0f, -g * 0.24f, cl * 0.08f), inclinado);
            // Mechón de plumas que cae sobre la cola.
            void Cortina(int color, float largo, float caida)
            {
                for (int k = -1; k <= 1; k++)
                    c.Lamina(tronco, color, H * 0.01f, new Vector3(k * g * 0.45f - g * 0.22f, g * 0.6f, -cl * 0.2f), new Vector3(k * g * 0.45f + g * 0.22f, g * 0.6f, -cl * 0.2f),
                        new Vector3(k * g * 0.7f, g * 0.6f - caida, -cl * 0.2f - largo));
            }

            switch (f.Id)
            {
                case "zancudas-01":   // joroba de plumas, punta negra del pico y canillas rosadas con la rodilla marcada
                {
                    Canillas(1);
                    for (int i = 0; i < 2; i++) c.Elip(c.Hueso("pata" + i + "_b"), 1, Vector3.one * gp * 1.7f);
                    var doblez = new Vector3(0f, -r * 0.05f - pico * 0.12f, r * 0.8f + pico * 0.62f);
                    c.Tubo(cabeza, 2, doblez, new Vector3(0f, -r * 0.05f - pico * 0.55f, r * 0.8f + pico * 0.98f), d * 0.2f, d * 0.05f);
                    c.Elip(tronco, 1, new Vector3(g * 0.75f, g * 0.7f, cl * 0.33f), new Vector3(0f, g * 0.55f, -cl * 0.08f), new Vector3(6f, 0f, 0f));
                    Cortina(0, cl * 0.45f, g * 0.9f);
                    break;
                }
                case "zancudas-02":   // moño de dos plumas, ceja negra y plumas colgantes del pecho
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 2, new Vector3(r * 0.18f, r * 0.24f, r * 0.9f), new Vector3(s * r * 0.72f, r * 0.55f, -r * 0.1f));
                        c.Tubo(cabeza, 2, new Vector3(s * r * 0.35f, r * 0.55f, -r * 0.6f), new Vector3(s * r * 0.55f, r * 0.15f, -r * 0.6f - H * 0.15f), r * 0.2f, 0f);
                    }
                    var c1 = c.Hueso("cuello1");
                    for (int k = -1; k <= 1; k++)
                        c.Tubo(c1, 0, new Vector3(k * r * 0.5f, -r * 0.3f, cuello * 0.05f), new Vector3(k * r * 0.8f, -r * 3f, -cuello * 0.04f), r * 0.35f, 0f);
                    Vientre(0);
                    Cortina(0, cl * 0.35f, g * 0.6f);
                    break;
                }
                case "zancudas-03":   // gran penacho negro de las alas sobre la cola, canillas rojas y gola de plumas
                {
                    Canillas(1); Vientre(0);
                    c.Elip(tronco, 2, new Vector3(g * 0.9f, g * 0.55f, cl * 0.3f), new Vector3(0f, g * 0.2f, -cl * 0.36f), inclinado);
                    Cortina(2, cl * 0.55f, g * 1.0f);
                    var c1 = c.Hueso("cuello1");
                    for (int k = -1; k <= 1; k++)
                        c.Tubo(c1, 0, new Vector3(k * r * 0.45f, -r * 0.4f, cuello * 0.12f), new Vector3(k * r * 0.7f, -r * 2.2f, cuello * 0.08f), r * 0.4f, 0f);
                    break;
                }
                case "zancudas-04":   // pico de zueco abultado con gancho, mechón corto y papada
                {
                    float ancho = d * 0.42f;
                    var medio = new Vector3(0f, -r * 0.25f, r * 0.8f + pico * 0.5f);
                    c.Elip(cabeza, 1, new Vector3(ancho * 1.35f, ancho * 0.8f, pico * 0.55f), medio);
                    c.Elip(c.Hueso("mandibula"), 1, new Vector3(ancho * 1.2f, ancho * 0.55f, pico * 0.48f), new Vector3(0f, -ancho * 0.35f, pico * 0.45f));
                    c.Tubo(cabeza, 2, new Vector3(0f, ancho * 0.45f, r * 0.8f), new Vector3(0f, -r * 0.2f + ancho * 0.5f, r * 0.8f + pico * 0.95f), ancho * 0.18f, ancho * 0.14f);
                    c.Tubo(cabeza, 2, new Vector3(0f, -r * 0.2f + ancho * 0.5f, r * 0.8f + pico * 0.95f), new Vector3(0f, -r * 0.25f - ancho * 0.9f, r * 0.8f + pico * 1.08f), ancho * 0.2f, 0f);
                    c.Tubo(cabeza, 0, new Vector3(0f, r * 0.8f, -r * 0.3f), new Vector3(0f, r * 1.75f, -r * 0.9f), r * 0.3f, 0f);
                    Vientre(0);
                    Cortina(0, cl * 0.3f, g * 0.4f);
                    break;
                }
                case "zancudas-05":   // corona en abanico, mejillas, carúncula del cuello y cola en cortina dorada
                {
                    var corona = c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.8f, -r * 0.25f));
                    for (int k = 0; k < 14; k++)
                    {
                        float a = k * Vuelta / 14f, abre = k % 2 == 0 ? 1.7f : 1.25f;
                        var punta = new Vector3(Mathf.Sin(a) * r * abre, r * (k % 2 == 0 ? 1.5f : 2.1f), Mathf.Cos(a) * r * abre);
                        c.Tubo(corona, 1, Vector3.zero, punta, r * 0.14f, r * 0.05f);
                        c.Elip(corona, 1, Vector3.one * r * 0.13f, punta);
                    }
                    c.Elip(cabeza, 2, new Vector3(r * 0.85f, r * 0.55f, r * 0.6f), new Vector3(0f, r * 0.6f, r * 0.5f));
                    c.Elip(c.Hueso("mandibula"), 2, new Vector3(r * 0.22f, r * 0.8f, r * 0.35f), new Vector3(0f, -r * 0.85f, -r * 0.2f));
                    Vientre(0);
                    Cortina(1, rabo * 0.75f, g * 1.6f);
                    break;
                }
                case "zancudas-06":   // cuello blanco, mechón en la nuca y hombros encendidos
                {
                    for (int i = 1; i <= 3; i++)
                        c.Tubo(c.Hueso("cuello" + i), 1, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.14f), r * 0.8f, r * 0.75f);
                    for (int s = -1; s <= 1; s++)
                        c.Tubo(cabeza, 0, new Vector3(s * r * 0.3f, r * 0.5f, -r * 0.6f), new Vector3(s * r * 0.6f, r * 0.45f, -r * 2.3f), r * 0.25f, 0f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(tronco, 0, new Vector3(g * 0.3f, g * 0.55f, cl * 0.3f), new Vector3(s * g * 0.82f, g * 0.25f, -cl * 0.02f), inclinado);
                    Cortina(0, cl * 0.3f, g * 0.5f);
                    break;
                }
            }
        }

        // Porte comun a todos los clips: alas recogidas con las puntas en alto y cuello con la curva de cada especie.
        static void Porte(FichaAnimal f, Postura p)
        {
            float a = f.Buscar("alzapunta").NSeguro(0, 0f) * Mathf.Clamp01(p.AlaPliegue);
            p.Girar("ala0_1", 0f, a); p.Girar("ala1_1", 0f, -a);
            if (f.Id == "zancudas-01") { p.Girar("cuello2", 22f); p.Girar("cuello3", 24f); p.Girar("cabeza", -18f); }   // gancho
            else if (f.Id == "zancudas-02") { p.Girar("cuello1", -12f); p.Girar("cuello2", 58f); p.Girar("cuello3", -52f); p.Girar("cabeza", 6f); }   // ese
            else if (f.Id == "zancudas-04") { p.Girar("cabeza", 30f); }   // el pico descansa sobre el pecho
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == Clips.Caminar || clip == Clips.Correr) { p.Pie[0].y *= 0.7f; p.Pie[1].y *= 0.7f; }
            Porte(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            t = Mathf.Repeat(t, Periodo);
            switch (clip)
            {
                case "filtrar_con_cabeza_invertida":   // cabeza dada vuelta en el agua, barriendo y pisoteando el fondo
                {
                    p.Cabeceo += 24f; p.Dy += -0.1f;
                    p.Girar("cuello1", 74f); p.Girar("cuello2", 30f, 0f, 0f); p.Girar("cuello3", -2f);
                    p.Girar("cabeza", 8f, 24f * Onda(t, 3, 0.25f));
                    p.CuelloGiro += 45f * Onda(t, 3);
                    p.Boca += 9f + 8f * Onda(t, 6);
                    float a = Onda(t, 4);
                    p.AlzarPie(0, 0f, 0.14f * Mathf.Max(0f, a) * Mathf.Max(0f, a), 0f); p.AlzarPie(1, 0f, 0.14f * Mathf.Min(0f, a) * Mathf.Min(0f, a), 0f);
                    p.Cola += 14f * Onda(t, 4, 0.25f); p.Alabeo += 4f * Onda(t, 2);
                    break;
                }
                case "arponear_pez":   // acecha alzando despacio una pata, recoge el cuello y dispara el pico
                {
                    float paso = Tramo(t, 0f, 0.6f) - Tramo(t, 0.9f, 1.5f);
                    float carga = Tramo(t, 1.2f, 2f) - Tramo(t, 2.1f, 2.4f);
                    float golpe = Tramo(t, 2.1f, 2.4f) - Tramo(t, 2.65f, 3.2f);
                    p.AlzarPie(0, 0f, 0.4f * paso, 0.22f * paso);
                    p.Dz += -0.08f * carga + 0.12f * golpe; p.Dy += -0.06f * carga - 0.14f * golpe;
                    p.Cabeceo += -5f * carga + 30f * golpe;
                    p.Girar("cuello1", -10f * carga + 62f * golpe); p.Girar("cuello2", 30f * carga - 28f * golpe);
                    p.Girar("cuello3", -34f * carga + 52f * golpe); p.Girar("cabeza", 12f * carga - 22f * golpe);
                    p.CabezaGiro += 16f * paso; p.Boca += 26f * (Tramo(t, 2.15f, 2.35f) - Tramo(t, 2.45f, 2.65f));
                    p.Cola += -8f * carga + 18f * golpe; p.AlaPliegue = 1f - 0.25f * golpe; p.AlaSube = 20f * golpe;
                    break;
                }
                case "crotorar_en_el_nido":   // reverencia y cabeza echada atras, castañeteando el pico
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo);
                    p.Cuello += 20f - 105f * k; p.Cabeza += 14f - 70f * k;
                    p.Boca += 15f + 14f * Onda(t, 6);
                    p.Cabeceo += 14f - 24f * k; p.Dy += -0.08f * (1f - k) + 0.02f * Onda(t, 6, 0.25f);
                    p.AlaPliegue = 0.6f; p.AlaSube = -8f + 16f * Onda(t, 2); p.AlaBarrido = 12f;
                    p.Cola += 30f * k + 8f * Onda(t, 6); p.CabezaAlabeo += 9f * Onda(t, 3);
                    break;
                }
                case "zambullida_de_zueco":   // quieto y de golpe se desploma sobre el pez, con las alas abiertas, y sacude el bocado
                {
                    float cae = Tramo(t, 0.7f, 1.25f) - Tramo(t, 2.4f, 3.1f);
                    float sacude = Tramo(t, 1.3f, 1.6f) - Tramo(t, 2f, 2.4f);
                    p.Dy += -0.24f * cae; p.Dz += 0.2f * cae; p.Cabeceo += 32f * cae;
                    p.Cuello += 30f * cae; p.Cabeza += -20f * cae;
                    p.AlaPliegue = 1f - 0.85f * cae; p.AlaSube = 30f * cae; p.AlaBarrido = -30f * cae;
                    p.Boca += 34f * (Tramo(t, 0.6f, 1f) - Tramo(t, 1.15f, 1.4f)) + 10f * sacude * (1f + Onda(t, 6));
                    p.CabezaGiro += 28f * sacude * Onda(t, 5); p.CabezaAlabeo += 18f * sacude * Onda(t, 5, 0.25f);
                    p.Cola += 26f * cae;
                    break;
                }
                case "danza_de_saltos":   // se agacha, salta con las alas abiertas y cabecea
                {
                    float s = Onda(t, 2), salto = s > 0f ? s * s : 0f, agacha = s < 0f ? s * s : 0f;
                    float alto = 0.85f * salto;
                    p.Dy += alto - 0.16f * agacha;
                    if (s > 0f) for (int i = 0; i < 2; i++) p.AlzarPie(i, 0f, alto, (i == 0 ? 0.2f : -0.1f) * salto);
                    p.AlaPliegue = 0.12f; p.AlaSube = 14f + 30f * Onda(t, 4, 0.1f); p.AlaBarrido = -8f;
                    p.Cuello += 30f * agacha - 22f * salto; p.Cabeza += 24f * Onda(t, 4);
                    p.Giro += 28f * Onda(t, 1); p.Cabeceo += 14f * agacha - 8f * salto; p.Cola += 16f * Onda(t, 2, 0.25f);
                    break;
                }
                case "barrer_con_la_espatula":   // barre el agua de lado a lado avanzando y despues alza la cabeza para tragar
                {
                    float baja = 1f - Tramo(t, 1.9f, 2.35f) + Tramo(t, 2.75f, 3.2f);
                    float traga = Tramo(t, 2.05f, 2.5f) - Tramo(t, 2.75f, 3.15f);
                    float barre = Mathf.Sin(Vuelta * 2f * t / 2.1f) * (1f - Tramo(t, 1.8f, 2.1f));
                    p.Cabeceo += 20f * baja - 12f * traga; p.Dy += -0.08f * baja;
                    p.Cuello += 66f * baja - 44f * traga; p.Cabeza += 8f * baja - 46f * traga;
                    p.CuelloGiro += 66f * barre; p.CabezaGiro += 24f * barre; p.CabezaAlabeo += -10f * barre;
                    p.Giro += 10f * barre; p.Dx += 0.1f * barre;
                    float paso = Mathf.Max(0f, barre), otro = Mathf.Max(0f, -barre);
                    p.AlzarPie(0, 0f, 0.24f * paso * paso, 0.12f * paso); p.AlzarPie(1, 0f, 0.24f * otro * otro, 0.12f * otro);
                    p.Boca += 14f * baja + traga * (16f + 12f * Onda(t, 6));
                    p.AlaPliegue = 1f - 0.3f * traga; p.AlaSube = 24f * traga; p.Cola += 26f * traga; p.ColaGiro += 22f * barre;
                    break;
                }
            }
            Porte(f, p);
        }
    }
}
