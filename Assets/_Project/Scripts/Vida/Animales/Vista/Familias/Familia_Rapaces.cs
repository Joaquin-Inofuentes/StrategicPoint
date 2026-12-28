using UnityEngine;

namespace SP.Vida.Fauna
{
    // Aves rapaces: cada especie suma las piezas que la hacen reconocible y un gesto propio de su conducta real.
    [FamiliaVida("rapaces", FamiliasAnimales.Aves)]
    public sealed class FamiliaRapaces : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H, pata = f.P(2) * H;
            float cuello = f.P(3) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f), d = r * 2f;
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f), l1 = pata * 0.52f;
            float gp = Mathf.Max(H * 0.018f, g * 0.13f) * f.Buscar("patas").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola");

            // Calzas de plumas sobre el muslo.
            void Calzas(int color, float ancho, float largo)
            {
                for (int i = 0; i < 2; i++)
                    c.Elip(c.Hueso("pata" + i + "_a"), color, new Vector3(ancho, l1 * largo, ancho * 1.1f), new Vector3(0f, -l1 * 0.55f, 0f));
            }
            // Primarias separadas en la punta del ala (los "dedos" de las planeadoras); 'largo' en fracciones de segmento.
            void Digitadas(int cuantas, float largo, float ancho)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f; var h = c.Hueso("ala" + i + "_3");
                    for (int k = 0; k < cuantas; k++)
                    {
                        float u = cuantas == 1 ? 0f : (float)k / (cuantas - 1);
                        float z = cuerda * (0.14f - 0.6f * u), z2 = z - cuerda * (0.05f + 0.2f * u);
                        c.Lamina(h, 2, H * 0.006f, new Vector3(s * seg * 0.9f, 0f, z + cuerda * ancho), new Vector3(s * seg * (1f + largo), 0f, z2),
                            new Vector3(s * seg * 0.9f, 0f, z - cuerda * ancho));
                    }
                }
            }
            // Capa que cubre el vientre claro del esqueleto.
            void Vientre(int color, float k) => c.Elip(tronco, color, new Vector3(g * 0.82f * k, g * 0.8f * k, cl * 0.36f * k), new Vector3(0f, -g * 0.25f, cl * 0.08f), new Vector3(-inc, 0f, 0f));
            void Capuchon(int color) => c.Elip(cabeza, color, new Vector3(r * 0.98f, r * 0.8f, r * 1.08f), new Vector3(0f, r * 0.27f, -r * 0.06f));

            switch (f.Id)
            {
                case "rapaces-01":   // nuca dorada, golilla, calzas hasta los dedos y primarias digitadas
                    c.Elip(cabeza, 1, new Vector3(r * 0.9f, r * 0.85f, r * 0.9f), new Vector3(0f, r * 0.28f, -r * 0.35f));
                    c.Tubo(c.Hueso("cuello2"), 1, new Vector3(0f, r * 0.25f, 0f), new Vector3(0f, r * 0.2f, cuello * 0.4f), r * 0.95f, r * 0.8f);
                    Calzas(0, g * 0.34f, 0.75f);
                    for (int i = 0; i < 2; i++) c.Tubo(c.Hueso("pata" + i + "_b"), 0, Vector3.zero, new Vector3(0f, -pata * 0.42f, 0f), gp * 2f, gp * 1.3f);
                    Digitadas(5, 0.3f, 0.1f);
                    break;

                case "rapaces-02":   // bigoteras, capucha, pecho de proyectil y alas en hoz
                    Capuchon(2);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 2, new Vector3(r * 0.16f, r * 0.55f, r * 0.22f), new Vector3(s * r * 0.82f, -r * 0.32f, r * 0.38f), new Vector3(-14f, 0f, 0f));
                    c.Elip(tronco, 1, new Vector3(g * 0.86f, g * 0.84f, cl * 0.22f), new Vector3(0f, -g * 0.08f, cl * 0.2f), new Vector3(-inc, 0f, 0f));
                    Digitadas(1, 1.0f, 0.2f);
                    break;

                case "rapaces-03":   // gorguera, cabeza desnuda con cresta carnosa, carúncula y paneles blancos
                {
                    var c1 = c.Hueso("cuello1");
                    for (int k = 0; k < 9; k++)
                    {
                        float a = k * Vuelta / 9f;
                        c.Elip(c1, 1, Vector3.one * r * 0.75f, new Vector3(Mathf.Sin(a) * r * 1.15f, Mathf.Cos(a) * r * 1.15f, cuello * 0.14f));
                    }
                    Vientre(0, 1.04f);
                    c.Elip(cabeza, 2, new Vector3(r * 0.97f, r, r * 1.1f));
                    c.Lamina(cabeza, 2, r * 0.22f, new Vector3(0f, r * 0.7f, r * 1.5f), new Vector3(0f, r * 1.9f, r * 0.9f), new Vector3(0f, r * 1.75f, -r * 0.2f), new Vector3(0f, r * 0.75f, -r * 0.55f));
                    c.Elip(c.Hueso("mandibula"), 2, new Vector3(r * 0.22f, r * 0.75f, r * 0.5f), new Vector3(0f, -r * 0.65f, -r * 0.15f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso("ala" + i + "_2"), 1, g * 0.3f, new Vector3(0f, 0f, cuerda * 0.04f), new Vector3(s * seg, 0f, cuerda * 0.02f),
                            new Vector3(s * seg, 0f, -cuerda * 0.42f), new Vector3(0f, 0f, -cuerda * 0.5f));
                    }
                    Digitadas(5, 0.42f, 0.1f);
                    break;
                }

                case "rapaces-04":   // plumas de la nuca, cara desnuda, pantalón negro y dos timoneras larguísimas
                {
                    Vientre(0, 1.04f); Calzas(2, g * 0.42f, 0.66f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.2f, r * 0.45f, r * 0.55f), new Vector3(s * r * 0.82f, 0f, r * 0.45f));
                    var penacho = c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.35f, -r * 0.7f));
                    for (int k = 0; k < 6; k++)
                    {
                        float a = (10f + k * 17f) * Mathf.Deg2Rad, largo = d * (k % 2 == 0 ? 2.0f : 1.55f), x = (k % 3 - 1) * r * 0.45f;
                        var punta = new Vector3(x, Mathf.Cos(a) * largo, -Mathf.Sin(a) * largo);
                        c.Tubo(penacho, 2, Vector3.zero, punta, r * 0.12f, r * 0.07f);
                        c.Elip(penacho, 2, new Vector3(r * 0.14f, r * 0.55f, r * 0.24f), punta, new Vector3(-(10f + k * 17f), 0f, 0f));
                    }
                    for (int s = -1; s <= 1; s += 2)
                        c.Lamina(cola, 0, H * 0.008f, new Vector3(s * g * 0.05f, H * 0.012f, -rabo * 0.5f), new Vector3(s * g * 0.3f, H * 0.012f, -rabo * 0.5f),
                            new Vector3(s * g * 0.4f, H * 0.012f, -rabo * 1.4f), new Vector3(s * g * 0.12f, H * 0.012f, -rabo * 1.45f));
                    break;
                }

                case "rapaces-05":   // cabeza clara y parche claro bajo el ala
                    c.Elip(cabeza, 1, new Vector3(r * 0.98f, r * 0.98f, r * 1.1f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 2, Vector3.one * d * 0.09f, new Vector3(s * r * 0.94f, r * 0.2f, r * 0.5f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso("ala" + i + "_2"), 1, g * 0.3f, new Vector3(s * seg * 0.55f, 0f, -cuerda * 0.1f), new Vector3(s * seg, 0f, 0f), new Vector3(s * seg, 0f, -cuerda * 0.4f));
                    }
                    Digitadas(3, 0.4f, 0.11f);
                    break;

                case "rapaces-06":   // cuello claro, cara desnuda naranja-crema y mechón trasero de la boina
                    for (int i = 2; i <= 3; i++)
                        c.Tubo(c.Hueso("cuello" + i), 1, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.15f), r * 0.98f, r * 0.9f);
                    c.Elip(cabeza, 1, new Vector3(r, r * 0.75f, r * 0.9f), new Vector3(0f, -r * 0.3f, r * 0.12f));
                    c.Lamina(cabeza, 2, r * 0.7f, new Vector3(0f, r * 0.95f, r * 0.7f), new Vector3(0f, r * 1.05f, -r * 0.7f), new Vector3(0f, r * 0.25f, -r * 1.9f), new Vector3(0f, r * 0.3f, -r * 0.6f));
                    Calzas(0, g * 0.3f, 0.6f);
                    Digitadas(4, 0.22f, 0.1f);
                    break;

                case "rapaces-07":   // cabeza gris, bigotera, lomo moteado y banda ancha al final de la cola
                    Capuchon(2);
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 2, new Vector3(r * 0.12f, r * 0.5f, r * 0.16f), new Vector3(s * r * 0.82f, -r * 0.4f, r * 0.4f));
                    for (int i = 0; i < 4; i++)   // moteado del lomo
                        c.Elip(tronco, 2, Vector3.one * g * 0.14f, new Vector3((i % 2 == 0 ? -1f : 1f) * g * 0.6f, g * 0.68f, cl * (0.18f - i * 0.13f)));
                    c.Elip(cola, 2, new Vector3(g * 0.8f, H * 0.018f, rabo * 0.1f), new Vector3(0f, 0f, -rabo * 0.86f));
                    Digitadas(1, 0.7f, 0.2f);
                    break;

                case "rapaces-08":   // cabeza gris, penacho doble con huesos propios, pechera negra y vientre blanco
                {
                    c.Elip(cabeza, 2, new Vector3(r * 1.06f, r * 1.02f, r * 0.98f), new Vector3(0f, 0f, -r * 0.12f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 0, Vector3.one * d * 0.09f, new Vector3(s * r * 0.9f, r * 0.2f, r * 0.62f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso(i == 0 ? "penachoI" : "penachoD", cabeza, new Vector3(s * r * 0.45f, r * 0.75f, -r * 0.25f), new Vector3(-34f, 0f, -s * 20f));
                        c.Lamina(h, 2, r * 0.18f, new Vector3(0f, -r * 0.1f, r * 0.4f), new Vector3(s * r * 0.25f, r * 1.8f, 0f), new Vector3(0f, -r * 0.1f, -r * 0.5f));
                        c.Lamina(h, 0, r * 0.2f, new Vector3(s * r * 0.15f, r * 1.05f, r * 0.17f), new Vector3(s * r * 0.25f, r * 1.82f, 0f), new Vector3(s * r * 0.15f, r * 1.05f, -r * 0.2f));
                    }
                    c.Elip(tronco, 1, new Vector3(g * 0.93f, g * 0.86f, cl * 0.36f), new Vector3(0f, -g * 0.27f, cl * 0.02f), new Vector3(-inc, 0f, 0f));
                    c.Elip(tronco, 0, new Vector3(g * 0.99f, g * 0.55f, cl * 0.17f), new Vector3(0f, g * 0.13f, cl * 0.32f), new Vector3(-inc, 0f, 0f));
                    Calzas(1, g * 0.4f, 0.75f);
                    Digitadas(4, 0.18f, 0.12f);
                    break;
                }
            }
        }

        // Porte de rapaz posada: cuerpo erguido ('erguido', grados), cabeza nivelada, cola caída y alas plegadas
        // levantadas de atrás ('alzapunta') para que no atraviesen el piso.
        static void Porte(FichaAnimal f, Postura p)
        {
            float e = f.Buscar("erguido").NSeguro(0, 0f);
            p.Cabeceo -= e; p.Cuello += 0.45f * e; p.Cabeza += 0.55f * e; p.Cola += 0.6f * e;
            // Misma cadera que arma Ave; al erguir el cuerpo sube un poco y la pata (1,12 cadera) puede quedar estirada.
            float pata = f.P(2) * f.Alto, g = f.P(7) * f.Alto * 0.5f, rad = e * Mathf.Deg2Rad;
            float yt = Mathf.Max(pata + g * 0.45f, g * 1.02f), cadera = yt - g * 0.45f;
            float alto = yt - g * 0.45f * Mathf.Cos(rad), atras = g * 0.45f * Mathf.Sin(rad), alcance = cadera * 1.05f;
            float falta = alto - Mathf.Sqrt(Mathf.Max(0f, alcance * alcance - atras * atras));
            if (falta > 0f) p.Dy -= falta / Mathf.Max(cadera, f.Alto * 0.2f);
        }

        static void RecogerPuntas(FichaAnimal f, Postura p)
        {
            float a = f.Buscar("alzapunta").NSeguro(0, 0f) * Mathf.Clamp01(p.AlaPliegue);
            p.Girar("ala0_1", 0f, a); p.Girar("ala1_1", 0f, -a);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // Saltito corto: con la pata corta, el rebote entero del esqueleto estira la rodilla de golpe.
            if (clip == Clips.Caminar && f.Marcha == "vuelo") p.Dy *= 0.4f;
            if (p.Patas < 0.5f && clip != Clips.Morir) Porte(f, p);
            // En los clips comunes del esqueleto el ave quieta apenas mueve cabeza y cola: respira y acomoda el cuello.
            if (clip == Clips.Quieto) p.Cuello += 11f * Marchas.Seno(t / 3.3f);
            else if (clip == CuerpoAnimal.Reaccion && f.Reaccion == "ignora")
            {
                p.Cuello += 16f * Marchas.Seno(t / 1.5f + 0.25f); p.Cola += 9f * Marchas.Seno(t / 1.5f);
            }
            // Zancada rasante: con la pata corta y el cuerpo asentado, levantar mucho el pie quiebra la rodilla de golpe.
            if (clip == Clips.Caminar || clip == Clips.Correr) { p.Pie[0].y *= 0.45f; p.Pie[1].y *= 0.45f; }
            RecogerPuntas(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            if (clip != "picado_fulminante" && clip != "timonear_con_cola" && clip != "cernirse_al_viento") Porte(f, p);
            switch (clip)
            {
                case "mantear_presa":   // alas en manto sobre la presa, tirones de pico hacia arriba
                {
                    float tiron = 0.5f - 0.5f * Mathf.Cos(Vuelta * 3f * t / Periodo);
                    p.AlaPliegue = 0.22f; p.AlaSube = -5f + 3f * Onda(t, 3, 0.25f); p.AlaBarrido = -34f;
                    p.Dy += -0.16f - 0.06f * tiron;
                    p.Cabeceo += 17f; p.Cuello += 55f - 48f * tiron; p.Cabeza += 24f - 32f * tiron; p.CabezaGiro += 24f * tiron * Onda(t, 6);
                    p.Cola += 24f - 10f * tiron; p.Boca += 22f * (1f - tiron);
                    break;
                }
                case "picado_fulminante":   // remonta aleteando, pliega las alas y cae de cabeza
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo), rema = (1f - k) * (1f - k);
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 3.4f - 2.7f * k; p.Dz += 1.3f * Onda(t, 1);
                    p.Cabeceo += -28f + 98f * k; p.AlaPliegue = 0.04f + 0.7f * k; p.AlaSube = 34f * rema * Onda(t, 5); p.AlaBarrido = 28f * k;
                    p.Cuello += 8f + 10f * k; p.Cabeza += 8f - 34f * k; p.Cola += -12f + 14f * k;
                    break;
                }
                case "asoleo_de_condor":   // alas abiertas de par en par, mecidas, mirando a un lado y al otro
                    p.AlaPliegue = 0f; p.AlaSube = 17f + 6f * Onda(t, 1); p.AlaDesfase = 11f * Onda(t, 2); p.AlaBarrido = -5f + 6f * Onda(t, 1, 0.25f);
                    p.Cabeceo += -14f; p.Giro += 9f * Onda(t, 1, 0.5f); p.Cuello += -6f + 9f * Onda(t, 1, 0.25f);
                    p.CabezaGiro += 62f * Onda(t, 1, 0.25f); p.Cabeza += 14f; p.Cola += -12f;
                    break;
                case "patear_serpiente":   // pisotones secos con la pata derecha, alas de escudo y cresta erizada
                {
                    float s = Onda(t, 4), alza = s > 0f ? s * s : 0f;
                    p.AlzarPie(1, 0f, 0.42f * alza, 0.16f + 0.06f * alza);
                    p.Dy += -0.035f + 0.02f * Onda(t, 4, 0.25f); p.Cabeceo += 9f; p.Alabeo += -4f * alza;
                    p.AlaPliegue = 0.45f; p.AlaSube = 26f + 13f * Onda(t, 4, 0.1f);
                    p.Cuello += 22f + 8f * Onda(t, 4); p.Cabeza += 34f; p.Cola += 14f + 6f * Onda(t, 4);
                    p.Girar("cresta", -24f - 12f * alza);
                    break;
                }
                case "timonear_con_cola":   // planea casi quieto y gobierna torciendo la horquilla
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 1.6f + 0.15f * Onda(t, 2); p.Dx += 1.4f * Onda(t, 1);
                    p.AlaPliegue = 0.03f; p.AlaSube = 9f + 3f * Onda(t, 2); p.AlaBarrido = 6f;
                    p.Alabeo += 30f * Onda(t, 1); p.Giro += 24f * Onda(t, 1, 0.25f);
                    p.Girar("cola", 6f * Onda(t, 2), 16f * Onda(t, 2, 0.25f), 44f * Onda(t, 2));
                    p.Cuello += 12f; p.Cabeza += 30f; p.CabezaAlabeo += -17f * Onda(t, 1); p.CabezaGiro += 25f * Onda(t, 1, 0.5f);
                    break;
                case "cabeza_sobre_espalda":   // revolea la cabeza hasta apoyarla en el lomo y matraquea
                {
                    float k = Mathf.Clamp01(0.5f - 0.75f * Mathf.Cos(Vuelta * t / Periodo));
                    k = k * k * (3f - 2f * k);
                    p.Cuello += -92f * k; p.Cabeza += -78f * k; p.Boca += k * (20f + 14f * Onda(t, 6));
                    p.Cabeceo += -9f * k; p.Cola += -18f * k; p.AlaSube = 7f * k; p.AlaPliegue = 1f - 0.1f * k;
                    break;
                }
                case "cernirse_al_viento":   // suspendido en un punto: aleteo veloz, cola abajo y cabeza clavada en el suelo
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 2.3f + 0.07f * Onda(t, 6, 0.25f);
                    p.Cabeceo += -26f - 4f * Onda(t, 6); p.AlaPliegue = 0f; p.AlaSube = 12f + 36f * Onda(t, 6); p.AlaBarrido = -6f + 13f * Onda(t, 6, 0.25f);
                    p.Cuello += 30f + 3f * Onda(t, 6); p.Cabeza += 30f + 1f * Onda(t, 6); p.Cola += -34f + 11f * Onda(t, 6, 0.3f);
                    break;
                case "erizar_penacho":   // levanta las dos plumas, ladea la cabeza y ahueca los hombros
                {
                    float k = Mathf.Clamp01(0.5f - 0.7f * Mathf.Cos(Vuelta * 2f * t / Periodo));
                    p.Girar("penachoI", 34f * k, 0f, -20f * k); p.Girar("penachoD", 34f * k, 0f, 20f * k);
                    p.CabezaAlabeo += 34f * Onda(t, 1); p.CabezaGiro += 30f * Onda(t, 1, 0.25f); p.Cabeza += -10f * k;
                    p.Cuello += -14f * k; p.AlaPliegue = 1f - 0.2f * k; p.AlaSube = 27f * k; p.Cola += 13f * Onda(t, 2, 0.25f); p.Boca += 16f * k;
                    break;
                }
            }
            RecogerPuntas(f, p);
        }
    }
}
