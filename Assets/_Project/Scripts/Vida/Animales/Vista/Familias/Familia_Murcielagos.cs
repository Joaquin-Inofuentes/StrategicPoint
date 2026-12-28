using UnityEngine;

namespace SP.Vida.Fauna
{
    // Murcielagos sobre el esqueleto Ave (alas de membrana): hocico, hoja nasal, pulgares, cola y garras propias de cada especie.
    [FamiliaVida("murcielagos", FamiliasAnimales.Primates)]
    public sealed class FamiliaMurcielagos : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H, pata = f.P(2) * H;
            float rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola");

            // Unia del pulgar en la muneca: con ella trepan y caminan.
            void Pulgares(float largo, float grueso)
            {
                for (int i = 0; i < 2; i++)
                    c.Tubo(c.Hueso("ala" + i + "_2"), 2, Vector3.zero, new Vector3(0f, largo * 0.25f, largo), grueso, 0f);
            }

            switch (f.Id)
            {
                case "murcielagos-01":   // hocico largo de zorro y golilla de pelo canela
                    c.Tubo(cabeza, 0, new Vector3(0f, -r * 0.15f, r * 0.5f), new Vector3(0f, -r * 0.45f, r * 2.5f), r * 0.7f, r * 0.28f);
                    c.Elip(cabeza, 1, Vector3.one * r * 0.3f, new Vector3(0f, -r * 0.45f, r * 2.55f));
                    c.Elip(c.Hueso("cuello2"), 2, new Vector3(g * 0.85f, g * 0.8f, g * 0.6f));
                    Pulgares(H * 0.28f, H * 0.025f);
                    break;

                case "murcielagos-02":   // cara chata, colmillos y pulgares largos como patas delanteras
                    c.Elip(cabeza, 2, new Vector3(r * 0.55f, r * 0.45f, r * 0.25f), new Vector3(0f, -r * 0.15f, r * 1.05f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 2, new Vector3(s * r * 0.22f, -r * 0.45f, r * 0.95f), new Vector3(s * r * 0.22f, -r * 1.15f, r * 1.1f), r * 0.13f, 0f);
                    Pulgares(H * 0.6f, H * 0.06f);
                    break;

                case "murcielagos-03":   // trago puntiagudo delante de cada oreja enorme
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Tubo(c.Hueso(i == 0 ? "orejaI" : "orejaD"), 1, new Vector3(0f, 0f, r * 0.25f), new Vector3(s * r * 0.25f, r * 1.5f, r * 0.45f), r * 0.2f, 0f);
                    }
                    Pulgares(H * 0.15f, H * 0.02f);
                    break;

                case "murcielagos-04":   // herradura nasal, lanceta y panza redonda
                    c.Elip(cabeza, 2, new Vector3(r * 0.75f, r * 0.6f, r * 0.2f), new Vector3(0f, -r * 0.25f, r * 1.1f));
                    c.Lamina(cabeza, 2, r * 0.2f, new Vector3(-r * 0.3f, r * 0.15f, r * 1.1f), new Vector3(r * 0.3f, r * 0.15f, r * 1.1f), new Vector3(0f, r * 1.3f, r * 1.05f));
                    c.Elip(tronco, 0, new Vector3(g * 1.1f, g * 1.15f, cl * 0.36f), new Vector3(0f, -g * 0.05f, -cl * 0.05f));
                    Pulgares(H * 0.12f, H * 0.02f);
                    break;

                case "murcielagos-05":   // cola de raton que sale de la membrana y labios arrugados
                    c.Tubo(cola, 0, new Vector3(0f, 0f, -rabo * 0.4f), new Vector3(0f, rabo * 0.45f, -rabo * 1.7f), g * 0.22f, g * 0.1f);
                    c.Elip(cabeza, 1, new Vector3(r * 0.7f, r * 0.4f, r * 0.45f), new Vector3(0f, -r * 0.5f, r * 0.85f));
                    Pulgares(H * 0.1f, H * 0.02f);
                    break;

                case "murcielagos-06":   // patas zancudas, pies enormes con garfios y labio partido
                    for (int i = 0; i < 2; i++)
                    {
                        var h = c.Hueso("dedos" + i);
                        for (int k = -1; k <= 1; k++)
                            c.Tubo(h, 2, new Vector3(k * H * 0.09f, H * 0.04f, H * 0.14f), new Vector3(k * H * 0.11f, 0f, H * 0.3f), H * 0.022f, 0f);
                    }
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.4f, r * 0.55f, r * 0.45f), new Vector3(s * r * 0.4f, -r * 0.55f, r * 0.8f));
                    Pulgares(H * 0.2f, H * 0.025f);
                    break;
            }
        }

        // Porte de cada especie en reposo: cuanto abre y levanta las alas y como sostiene el cuerpo.
        static void Porte(FichaAnimal f, Postura p)
        {
            switch (f.Id)
            {
                case "murcielagos-01": p.AlaPliegue = 0.38f; p.AlaSube = 36f; p.Cabeceo -= 20f; p.Cabeza += 18f; break;
                case "murcielagos-02": p.AlaPliegue = 0.55f; p.AlaSube = -32f; p.AlaBarrido = -30f; p.Cabeceo += 6f; break;
                case "murcielagos-03": p.Cabeceo -= 12f; p.Cabeza += 8f; break;
                case "murcielagos-04": p.AlaPliegue = 0.8f; p.AlaSube = -18f; p.AlaBarrido = -20f; break;
                case "murcielagos-06": p.AlaPliegue = 0.75f; p.AlaSube = 14f; break;
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == Clips.Quieto) { Porte(f, p); p.AlaSube += 3f * Onda(t, 2); p.Cabeza += 6f * Onda(t, 1); }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            Porte(f, p);
            switch (clip)
            {
                case "abanicarse_con_alas":   // colgado al sol: abre las alas a medias y se abanica despacio, jadeando
                    p.AlaPliegue = 0.3f + 0.08f * Onda(t, 2); p.AlaSube = 14f + 24f * Onda(t, 4); p.AlaDesfase = 14f * Onda(t, 4, 0.3f);
                    p.AlaBarrido = -10f + 9f * Onda(t, 4, 0.25f); p.Boca += 14f + 10f * Onda(t, 6); p.CabezaGiro += 28f * Onda(t, 1); p.Cuello += 9f * Onda(t, 2, 0.25f);
                    break;
                case "lamer_herida_sigiloso":   // agazapado, se arrima a la presa y lame con la lengua sin parar
                {
                    float k = Onda(t, 1);
                    p.Dy += -0.14f; p.Dz += 0.16f * k; p.Cabeceo += 12f; p.Cuello += 40f + 8f * Onda(t, 2); p.Cabeza += 18f + 9f * Onda(t, 6, 0.25f);
                    p.Boca += 16f + 14f * Onda(t, 6); p.AlaBarrido += 16f * k; p.AlaSube += 9f * Onda(t, 2, 0.25f);
                    p.Girar("orejaI", 16f * Onda(t, 3)); p.Girar("orejaD", 16f * Onda(t, 3, 0.4f));
                    break;
                }
                case "orientar_orejones":   // gira cada oreja por su lado, ladea la cabeza y las repliega
                    p.Girar("orejaI", 22f * Onda(t, 2), 0f, 24f * Onda(t, 3)); p.Girar("orejaD", 22f * Onda(t, 2, 0.5f), 0f, 24f * Onda(t, 3, 0.35f));
                    p.CabezaAlabeo += 28f * Onda(t, 1); p.CabezaGiro += 36f * Onda(t, 1, 0.25f); p.Cabeza += -10f + 7f * Onda(t, 4); p.Cola += 14f * Onda(t, 2);
                    break;
                case "envolverse_en_alas":   // se arropa con la membrana y barre el entorno girando el cuerpo con el sonar
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo);
                    p.AlaPliegue = 0.8f - 0.55f * (1f - k); p.AlaBarrido = -20f - 38f * k; p.AlaSube = -18f + 26f * (1f - k);
                    p.Giro += 34f * Onda(t, 1, 0.25f); p.Cabeza += 22f * k; p.CabezaGiro += 20f * Onda(t, 3); p.Boca += 14f * Mathf.Max(0f, Onda(t, 6));
                    break;
                }
                case "enjambre_en_espiral":   // sale en remolino: aleteo veloz, rolido y vueltas
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 2.4f + 0.5f * Onda(t, 1); p.Dx += 1.6f * Onda(t, 1, 0.25f); p.Dz += 1.2f * Onda(t, 1);
                    p.AlaPliegue = 0f; p.AlaSube = 30f * Onda(t, 6); p.AlaBarrido = 10f + 8f * Onda(t, 6, 0.25f);
                    p.Giro += 40f * Onda(t, 1); p.Alabeo += 28f * Onda(t, 2, 0.25f); p.Cabeceo += 8f; p.Cuello += 22f; p.Cabeza += -18f; p.Cola += 14f * Onda(t, 2);
                    break;
                case "arrastrar_garras":   // vuelo rasante: hunde las patas estiradas y surca el agua hacia atras
                {
                    float k = Mathf.Max(0f, Onda(t, 1));
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 1.1f - 0.45f * k; p.Dz += 0.8f * Onda(t, 1, 0.25f);
                    p.AlaPliegue = 0.05f; p.AlaSube = 14f + 26f * Onda(t, 4); p.Cabeceo += 10f + 12f * Onda(t, 1, 0.25f);
                    p.Cabeza += 14f * k; p.Cuello += 16f * k; p.Cola += 22f * k;
                    for (int i = 0; i < 2; i++) { p.Girar(Nombres.De("pata", i, "_a"), -50f * k + 10f); p.Girar(Nombres.De("pata", i, "_b"), 30f * k); p.Girar(Nombres.De("dedos", i), -35f * k); }
                    break;
                }
            }
        }
    }
}
