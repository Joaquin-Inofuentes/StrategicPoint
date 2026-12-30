using UnityEngine;

namespace SP.Vida.Fauna
{
    // Pajaros chicos: piezas que hacen reconocible a cada especie y un gesto de su conducta real.
    [FamiliaVida("pajaros", FamiliasAnimales.Aves)]
    public sealed class FamiliaPajaros : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H, pico = f.P(4) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f);
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola"); var boca = c.Hueso("mandibula");

            // Capa sobre el pecho.
            void Pechera(int color, float ancho, float largo, float z) =>
                c.Elip(tronco, color, new Vector3(g * ancho, g * ancho, cl * largo), new Vector3(0f, -g * 0.16f, cl * z), new Vector3(-inc, 0f, 0f));
            // Tapa la cola del esqueleto (color de detalle) con el color pedido.
            void ColaDe(int color, float ancho) => c.Lamina(cola, color, H * 0.028f, new Vector3(-g * 0.42f, 0f, 0f), new Vector3(g * 0.42f, 0f, 0f),
                new Vector3(ancho, 0f, -rabo * 1.02f), new Vector3(-ancho, 0f, -rabo * 1.02f));
            // Barra clara o de color sobre el segundo tramo del ala.
            void Barra(int color, float desde, float hasta)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    c.Lamina(c.Hueso("ala" + i + "_2"), color, g * 0.24f, new Vector3(0f, 0f, -cuerda * desde), new Vector3(s * seg, 0f, -cuerda * desde),
                        new Vector3(s * seg, 0f, -cuerda * hasta), new Vector3(0f, 0f, -cuerda * hasta));
                }
            }
            // Pico propio en dos o tres tramos (el del esqueleto queda como base).
            void Pico(int color, float grueso, float caida)
            {
                var a = new Vector3(0f, -r * 0.1f, r * 0.8f);
                var m = a + new Vector3(0f, -pico * caida * 0.25f, pico * 0.55f);
                var b = a + new Vector3(0f, -pico * caida, pico);
                c.Tubo(cabeza, color, a, m, grueso, grueso * 0.65f);
                c.Tubo(cabeza, color, m, b, grueso * 0.65f, 0f);
                c.Tubo(boca, color, Vector3.zero, new Vector3(0f, -pico * caida * 0.3f, pico * 0.6f), grueso * 0.55f, 0f);
                c.Punta(cabeza, b);
            }

            switch (f.Id)
            {
                case "pajaros-01":   // pico de aguja, gorguera de rubi y pecho claro
                    Pico(2, r * 0.17f, 0.06f);
                    c.Elip(cabeza, 2, new Vector3(r * 0.8f, r * 0.55f, r * 0.75f), new Vector3(0f, -r * 0.55f, r * 0.3f));
                    Pechera(1, 0.9f, 0.3f, 0.14f);
                    break;

                case "pajaros-02":   // boina, babero negro, mejillas claras y barra del ala
                    c.Elip(cabeza, 0, new Vector3(r * 0.98f, r * 0.7f, r * 1.05f), new Vector3(0f, r * 0.4f, -r * 0.08f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.3f, r * 0.5f, r * 0.6f), new Vector3(s * r * 0.75f, -r * 0.2f, r * 0.1f));
                    c.Elip(cabeza, 2, new Vector3(r * 0.45f, r * 0.55f, r * 0.45f), new Vector3(0f, -r * 0.65f, r * 0.55f));
                    Barra(1, 0.1f, 0.3f);
                    break;

                case "pajaros-03":   // frente y garganta rojizas, pecho crema
                    c.Elip(cabeza, 2, new Vector3(r * 0.75f, r * 0.55f, r * 0.6f), new Vector3(0f, -r * 0.45f, r * 0.5f));
                    Pechera(1, 0.9f, 0.34f, 0.02f);
                    ColaDe(0, g * 0.2f);
                    break;

                case "pajaros-04":   // ceja clara, cola rojiza y garganta blanca
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.14f, r * 0.18f, r * 0.75f), new Vector3(s * r * 0.82f, r * 0.45f, r * 0.05f));
                    c.Elip(cabeza, 1, new Vector3(r * 0.65f, r * 0.5f, r * 0.65f), new Vector3(0f, -r * 0.55f, r * 0.3f));
                    Barra(2, 0.15f, 0.4f);
                    break;

                case "pajaros-05":   // boina roja en punta, ojo claro y cola rigida negra
                {
                    var h = c.Hueso("cresta", cabeza, new Vector3(0f, r * 0.55f, 0f));
                    c.Lamina(h, 2, r * 0.5f, new Vector3(0f, -r * 0.05f, r * 0.85f), new Vector3(0f, r * 0.75f, -r * 0.2f), new Vector3(0f, r * 0.55f, -r * 1.7f), new Vector3(0f, -r * 0.1f, -r * 0.7f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, Vector3.one * r * 0.26f, new Vector3(s * r * 0.82f, r * 0.18f, r * 0.55f));
                    ColaDe(0, g * 0.3f);
                    break;
                }

                case "pajaros-06":   // pico curvo, abanico de plumas con puntas negras y alas a rayas
                {
                    Pico(1, r * 0.2f, 0.24f);
                    for (int k = 0; k < 5; k++)
                    {
                        float a = -30f + k * 24f;
                        var h = c.Hueso("pluma" + k, cabeza, new Vector3(0f, r * 0.75f, r * (0.45f - k * 0.2f)), new Vector3(-a - 10f, 0f, 0f));
                        float largo = r * (2.1f - Mathf.Abs(k - 2) * 0.2f);
                        c.Lamina(h, 0, r * 0.16f, new Vector3(0f, 0f, r * 0.14f), new Vector3(0f, largo, r * 0.22f), new Vector3(0f, largo, -r * 0.22f), new Vector3(0f, 0f, -r * 0.14f));
                        c.Lamina(h, 1, r * 0.18f, new Vector3(0f, largo, r * 0.22f), new Vector3(0f, largo * 1.22f, 0f), new Vector3(0f, largo, -r * 0.22f));
                    }
                    Barra(2, 0.05f, 0.22f);
                    Barra(1, 0.34f, 0.55f);
                    break;
                }

                case "pajaros-07":   // cara blanca, babero y capucha negros
                    c.Elip(cabeza, 1, new Vector3(r * 1.03f, r * 0.8f, r * 0.85f), new Vector3(0f, 0f, r * 0.28f));
                    c.Elip(cabeza, 2, new Vector3(r * 0.95f, r * 0.65f, r * 0.9f), new Vector3(0f, r * 0.48f, -r * 0.28f));
                    c.Elip(tronco, 2, new Vector3(g * 0.6f, g * 0.55f, cl * 0.14f), new Vector3(0f, -g * 0.3f, cl * 0.34f), new Vector3(-inc, 0f, 0f));
                    Barra(1, 0.2f, 0.42f);
                    break;

                case "pajaros-08":   // cresta de rayas, pechuga naranja, parche blanco del cuello y pez en el pico
                {
                    c.Elip(cabeza, 2, new Vector3(r * 0.8f, r * 0.4f, r * 1.25f), new Vector3(0f, r * 0.68f, -r * 0.35f), new Vector3(12f, 0f, 0f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.16f, r * 0.24f, r * 0.55f), new Vector3(s * r * 0.86f, -r * 0.18f, r * 0.2f));
                    Pechera(1, 0.93f, 0.34f, 0.08f);
                    var pez = c.Hueso("pez", cabeza, new Vector3(0f, -r * 0.2f, r * 0.8f + pico * 0.72f));
                    c.Elip(pez, 1, new Vector3(r * 0.2f, r * 0.75f, r * 0.26f), new Vector3(0f, -r * 0.1f, 0f));
                    c.Lamina(pez, 2, r * 0.1f, new Vector3(0f, -r * 0.7f, 0f), new Vector3(0f, -r * 1.2f, r * 0.35f), new Vector3(0f, -r * 1.2f, -r * 0.35f));
                    break;
                }
            }
        }

        // Porte posado: cuerpo erguido, cabeza nivelada y el cuerpo asentado lo justo para que los dedos lleguen al piso.
        static void Porte(FichaAnimal f, Postura p)
        {
            float e = f.Buscar("erguido").NSeguro(0, 0f);
            p.Cabeceo -= e; p.Cuello += 0.45f * e; p.Cabeza += 0.55f * e; p.Cola += 0.6f * e;
            float H = f.Alto, pata = f.P(2) * H, g = f.P(7) * H * 0.5f, rad = e * Mathf.Deg2Rad;
            float yt = Mathf.Max(pata + g * 0.45f, g * 1.02f), cadera = yt - g * 0.45f;
            float alto = yt - g * 0.45f * Mathf.Cos(rad), atras = g * 0.45f * Mathf.Sin(rad), alcance = cadera * 1.07f;
            float falta = alto - Mathf.Sqrt(Mathf.Max(0f, alcance * alcance - atras * atras));
            if (falta > 0f) p.Dy -= falta / Mathf.Max(cadera, H * 0.2f);
        }

        static void RecogerPuntas(FichaAnimal f, Postura p)
        {
            float a = f.Buscar("alzapunta").NSeguro(0, 0f) * Mathf.Clamp01(p.AlaPliegue);
            p.Girar("ala0_1", 0f, a); p.Girar("ala1_1", 0f, -a);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // Los de patas diminutas no caminan: avanzan con un vuelo bajo.
            if (clip == Clips.Caminar && f.P(2) < 0.12f)
            {
                float o = Marchas.Seno(metros * 1.875f / Mathf.Max(0.05f, f.VelPaso));
                p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false; p.Pie[0] = p.Pie[1] = Vector3.zero;
                p.Dy = 1.2f - 0.1f * o; p.Alabeo = 0f; p.Cabeceo = -10f; p.AlaPliegue = 0f; p.AlaSube = 28f * o; p.Cuello = 14f; p.Cola = 5f * o;
                return;
            }
            if (p.Patas < 0.5f && clip != Clips.Morir) Porte(f, p);
            if (clip == Clips.Quieto) p.Cuello += 11f * Marchas.Seno(t / 3.3f);
            else if (clip == CuerpoAnimal.Reaccion && f.Reaccion == "ignora")
            {
                p.Cuello += 16f * Marchas.Seno(t / 1.5f + 0.25f); p.Cola += 9f * Marchas.Seno(t / 1.5f);
            }
            // Zancada rasante: con patas cortas, saltar o levantar mucho el pie quiebra la rodilla de golpe.
            if (clip == Clips.Caminar || clip == Clips.Correr)
            {
                float k = Mathf.Clamp((f.P(2) - 0.05f) * 1.6f, 0.12f, 0.5f);
                p.Pie[0].y *= k; p.Pie[1].y *= k; if (p.Patas < 0.5f) p.Dy *= k;
            }
            RecogerPuntas(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            if (clip != "libar_flor_suspendido" && clip != "beber_rasando") Porte(f, p);
            switch (clip)
            {
                case "libar_flor_suspendido":   // suspendido, mete el pico en una flor, retrocede y va a la siguiente
                {
                    float entra = 0.5f - 0.5f * Mathf.Cos(Vuelta * 2f * t / Periodo);
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 3.2f + 0.3f * Onda(t, 1); p.Dz += -1.2f + 2.6f * entra; p.Dx += 1.4f * Onda(t, 1, 0.25f);
                    p.Cabeceo += -38f + 9f * entra; p.AlaPliegue = 0f; p.AlaSube = 8f + 28f * Onda(t, 6); p.AlaBarrido = 20f * Onda(t, 6, 0.25f);
                    p.Cuello += 26f; p.Cabeza += 10f + 16f * entra; p.Cola += -24f + 18f * entra; p.Boca += 8f * entra * (0.5f + 0.5f * Onda(t, 6));
                    break;
                }
                case "banarse_en_polvo":   // se echa, rola de lado a lado y bate las alas a medio abrir
                    p.Dy += -0.14f + 0.02f * Onda(t, 4); p.Alabeo += 17f * Onda(t, 4); p.Giro += 14f * Onda(t, 1);
                    p.Cabeceo += 12f; p.AlaPliegue = 0.45f; p.AlaSube = 8f + 18f * Onda(t, 5); p.AlaDesfase = 16f * Onda(t, 5, 0.5f);
                    p.Cuello += -10f; p.CabezaAlabeo += -22f * Onda(t, 4, 0.15f); p.Cabeza += 16f * Onda(t, 2);
                    p.ColaGiro += 28f * Onda(t, 4, 0.3f); p.Cola += 20f;
                    break;
                case "beber_rasando":   // planea, baja en picada suave, roza el agua con el pico abierto y remonta
                {
                    float baja = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo); float toca = baja * baja * baja;
                    p.Patas = 1f; p.Apoyado[0] = p.Apoyado[1] = false;
                    p.Dy += 6f - 4.6f * baja; p.Dz += 4.5f * Onda(t, 1); p.Dx += 2f * Onda(t, 1, 0.25f);
                    p.Cabeceo += 26f * Onda(t, 1) + 6f; p.Alabeo += 24f * Onda(t, 1, 0.25f);
                    p.AlaPliegue = 0.05f + 0.2f * toca; p.AlaSube = 14f + 16f * (1f - toca) * Onda(t, 4); p.AlaBarrido = 8f + 22f * toca;
                    p.Cuello += 30f * toca; p.Cabeza += 22f * toca - 8f; p.Boca += 36f * toca; p.ColaGiro += 18f * Onda(t, 1);
                    break;
                }
                case "amasar_barro":   // pisa el barro alternando las patas y lo acomoda a picotazos a un lado y otro
                {
                    float s = Onda(t, 4), pica = 0.5f - 0.5f * Mathf.Cos(Vuelta * 3f * t / Periodo);
                    p.AlzarPie(0, 0f, 0.28f * Mathf.Max(0f, s), 0.08f * Mathf.Max(0f, s));
                    p.AlzarPie(1, 0f, 0.28f * Mathf.Max(0f, -s), 0.08f * Mathf.Max(0f, -s));
                    p.Dy += -0.05f; p.Alabeo += 8f * s; p.Cabeceo += 6f + 14f * pica; p.Giro += 16f * Onda(t, 1);
                    p.Cuello += 10f + 48f * pica; p.Cabeza += 24f * pica; p.CuelloGiro += 34f * Onda(t, 1, 0.25f); p.Boca += 18f * (1f - pica);
                    p.Cola += 14f * pica; p.AlaPliegue = 0.92f;
                    break;
                }
                case "tamborilear_tronco":   // rafaga de golpes secos de cabeza y despues escucha
                {
                    float k = Mathf.Clamp01(1.6f * Mathf.Sin(Vuelta * t / Periodo) + 0.4f), golpe = Onda(t, 6);
                    p.Cabeceo += -4f + 7f * k * golpe; p.Dz += 0.07f * k * golpe;
                    p.Cuello += -8f + 34f * k * golpe; p.Cabeza += 15f * k * golpe; p.Boca += 3f * k;
                    p.CabezaGiro += 55f * (1f - k) * Onda(t, 2, 0.25f); p.CabezaAlabeo += 18f * (1f - k) * Onda(t, 1);
                    p.Cola += -8f * k; p.AlaPliegue = 0.93f;
                    p.Girar("cresta", -14f * k * Onda(t, 6, 0.25f));
                    break;
                }
                case "abrir_abanico_cresta":   // despliega la corona, hace reverencias y ladea las alas rayadas
                {
                    float abre = Mathf.Clamp01(0.5f - 0.8f * Mathf.Cos(Vuelta * t / Periodo)), venia = 0.5f - 0.5f * Mathf.Cos(Vuelta * 3f * t / Periodo);
                    for (int k = 0; k < 5; k++) p.Girar(Nombres.De("pluma", k), (1f - abre) * (-72f + k * 6f) + abre * (k - 2) * -5f);
                    p.Cuello += -18f + 40f * venia * abre; p.Cabeza += 22f * venia; p.Cabeceo += 16f * venia * abre;
                    p.Giro += 22f * Onda(t, 1, 0.25f); p.AlaPliegue = 1f - 0.45f * abre; p.AlaSube = 22f * abre; p.AlaDesfase = 8f * Onda(t, 3);
                    p.Cola += 30f * abre - 8f * venia; p.Boca += 18f * venia;
                    break;
                }
                case "menear_cola_lavandera":   // carreritas cortas, sube y baja la cola sin parar y atrapa insectos
                {
                    float s = Onda(t, 5), caza = Mathf.Max(0f, Onda(t, 2));
                    p.AlzarPie(0, 0f, 0.18f * Mathf.Max(0f, s), 0.12f * s); p.AlzarPie(1, 0f, 0.18f * Mathf.Max(0f, -s), -0.12f * s);
                    p.Dz += 0.3f * Onda(t, 1); p.Dy += -0.03f;
                    p.Cola += 10f + 28f * Onda(t, 5, 0.25f); p.Cabeceo += 5f * Onda(t, 5);
                    p.Cuello += -16f + 46f * caza * caza; p.Cabeza += 12f * Onda(t, 5, 0.5f); p.Boca += 28f * caza; p.CabezaGiro += 26f * Onda(t, 3);
                    break;
                }
                case "golpear_pez":   // revolea el pez y lo estrella contra la percha de un lado y del otro
                {
                    float s = Onda(t, 3), golpe = Mathf.Abs(s);
                    p.CuelloGiro += 42f * s; p.CabezaGiro += 28f * s; p.CabezaAlabeo += 30f * Onda(t, 3, 0.25f);
                    p.Cuello += -24f + 46f * golpe * golpe; p.Cabeza += 10f * golpe; p.Cabeceo += 10f * golpe;
                    p.Giro += -10f * s; p.Alabeo += 7f * s; p.Cola += 26f * Onda(t, 3, 0.5f); p.Boca += 8f;
                    p.AlaPliegue = 0.85f; p.AlaSube = 12f * golpe;
                    p.Girar("pez", 25f * Onda(t, 3, 0.3f), 0f, 32f * s);
                    break;
                }
            }
            RecogerPuntas(f, p);
        }
    }
}
