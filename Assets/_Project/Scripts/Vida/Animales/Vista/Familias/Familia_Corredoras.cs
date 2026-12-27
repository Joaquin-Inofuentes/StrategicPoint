using UnityEngine;

namespace SP.Vida.Fauna
{
    // Aves corredoras: plumajes, cascos y dedos propios, y un gesto de la conducta real de cada una.
    [FamiliaVida("corredoras", FamiliasAnimales.Aves)]
    public sealed class FamiliaCorredoras : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, seg = f.P(0) * H / 6f, cuerda = f.P(1) * H, pata = f.P(2) * H;
            float cuello = f.P(3) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f);
            float gp = Mathf.Max(H * 0.018f, g * 0.13f) * f.Buscar("patas").NSeguro(0, 1f);
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f), gr = f.Buscar("cuellogrueso").NSeguro(0, 1f);
            float r0 = Mathf.Min(g * 0.6f, r * 1.05f) * gr, r1 = r * 0.55f * gr;
            float l1 = pata * 0.52f, l2 = pata * 0.6f, dedo = Mathf.Max(H * 0.09f, g * 0.55f) * f.Buscar("pie").NSeguro(1, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola");

            // Mechon de plumas sobre el tronco, con la misma inclinacion que el cuerpo.
            void Mata(int color, Vector3 radios, Vector3 pos, float giro = 0f) => c.Elip(tronco, color, radios, pos, new Vector3(giro - inc, 0f, 0f));
            // Piel del cuello de otro color, desde el tramo 'desde'.
            void Piel(int color, int desde, float gordo)
            {
                for (int i = desde; i < 3; i++)
                    c.Tubo(c.Hueso("cuello" + (i + 1)), color, Vector3.zero, new Vector3(0f, 0f, cuello / 3f * 1.14f),
                        Mathf.Lerp(r0, r1, i / 3f) * gordo, Mathf.Lerp(r0, r1, (i + 1) / 3f) * gordo);
            }
            // Iris oscuro delante de los ojos.
            void Pupilas(int color)
            {
                for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, color, Vector3.one * r * 0.13f, new Vector3(s * r * 0.9f, r * 0.2f, r * 0.6f));
            }

            switch (f.Id)
            {
                case "corredoras-01":   // cuello y muslos desnudos, pompon negro, penachos blancos en las alas y dos dedos gruesos
                    Mata(0, new Vector3(g * 1.08f, g * 1.1f, cl * 0.45f), new Vector3(0f, g * 0.12f, -cl * 0.04f));
                    Piel(1, 0, 1.12f);
                    c.Elip(cabeza, 1, new Vector3(r * 0.98f, r * 0.9f, r * 1.08f));
                    Pupilas(0);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Elip(c.Hueso("pata" + i + "_a"), 1, new Vector3(g * 0.3f, l1 * 0.62f, g * 0.38f), new Vector3(0f, -l1 * 0.45f, 0f));
                        c.Tubo(c.Hueso("pata" + i + "_b"), 1, Vector3.zero, new Vector3(0f, -l2, 0f), gp * 1.12f, gp);
                        c.Tubo(c.Hueso("dedos" + i), 1, new Vector3(0f, gp, 0f), new Vector3(0f, gp * 0.8f, dedo * 1.7f), gp, gp * 0.6f);
                        for (int k = 0; k < 3; k++)
                            c.Elip(c.Hueso("ala" + i + "_" + (k + 1)), k == 2 ? 2 : 0, new Vector3(seg * 0.6f, cuerda * 0.22f, cuerda * 0.55f), new Vector3(s * seg * 0.5f, 0f, -cuerda * 0.2f));
                    }
                    break;

                case "corredoras-02":   // coronilla y base del cuello oscuras, alas largas de plumas colgantes, sin cola
                    Mata(0, new Vector3(g * 0.9f, g * 0.85f, cl * 0.4f), new Vector3(0f, g * 0.2f, -cl * 0.12f), -8f);
                    c.Elip(cabeza, 2, new Vector3(r * 0.8f, r * 0.45f, r * 0.9f), new Vector3(0f, r * 0.62f, -r * 0.15f));
                    c.Elip(c.Hueso("cuello1"), 2, new Vector3(r0 * 1.15f, r0 * 1.1f, cuello * 0.16f), new Vector3(0f, 0f, cuello * 0.08f));
                    Pupilas(2);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        for (int k = 1; k <= 3; k++)
                        {
                            var h = c.Hueso("ala" + i + "_" + k);
                            for (int j = 0; j < 3; j++)
                            {
                                float x = s * seg * (0.15f + j * 0.33f), largo = cuerda * (1.05f + 0.18f * ((j + k) % 3));
                                c.Lamina(h, j == 1 ? 1 : 0, H * 0.008f, new Vector3(x - s * seg * 0.2f, 0f, 0f), new Vector3(x + s * seg * 0.2f, 0f, 0f), new Vector3(x + s * seg * 0.08f, 0f, -largo));
                            }
                        }
                        c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(g * 0.26f, l1 * 0.4f, g * 0.32f), new Vector3(0f, -l1 * 0.3f, 0f));
                    }
                    break;

                case "corredoras-03":   // lomo alto con raya, falda de plumas colgantes, saco de la garganta y coronilla oscura
                {
                    Mata(0, new Vector3(g * 1.02f, g * 1.12f, cl * 0.42f), new Vector3(0f, g * 0.2f, -cl * 0.06f), 8f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int k = 0; k < 5; k++)
                        {
                            float z = cl * (0.24f - 0.15f * k), x = s * g * (0.86f - 0.04f * k * k * 0.3f);
                            c.Lamina(tronco, k % 2 == 0 ? 0 : 2, g * 0.1f, new Vector3(x, g * 0.4f, z + cl * 0.08f), new Vector3(x, g * 0.4f, z - cl * 0.09f),
                                new Vector3(x * 1.2f, -g * 1.3f, z - cl * 0.17f));
                        }
                    }
                    Mata(2, new Vector3(g * 0.14f, g * 0.12f, cl * 0.4f), new Vector3(0f, g * 1.22f, -cl * 0.08f), 8f);
                    Piel(1, 1, 1.14f);
                    c.Elip(cabeza, 2, new Vector3(r * 0.85f, r * 0.55f, r * 0.95f), new Vector3(0f, r * 0.55f, -r * 0.2f));
                    Pupilas(2);
                    var saco = c.Hueso("saco", c.Hueso("cuello1"), new Vector3(0f, -r0 * 0.7f, cuello * 0.22f));
                    c.Elip(saco, 1, new Vector3(r0 * 0.7f, r0 * 0.85f, cuello * 0.13f));
                    for (int i = 0; i < 2; i++)
                        c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(g * 0.3f, l1 * 0.5f, g * 0.36f), new Vector3(0f, -l1 * 0.36f, 0f));
                    break;
                }

                case "corredoras-04":   // casco alto, carunculas rojas, nuca roja, cuerpo de pelo negro y garra en daga
                {
                    Mata(0, new Vector3(g * 1.06f, g * 1.04f, cl * 0.46f), new Vector3(0f, g * 0.06f, -cl * 0.05f));
                    Mata(0, new Vector3(g * 0.86f, g * 0.8f, cl * 0.3f), new Vector3(0f, -g * 0.2f, -cl * 0.27f), -18f);
                    Piel(1, 1, 1.15f);
                    c.Elip(c.Hueso("cuello2"), 2, new Vector3(r1 * 1.25f, r1 * 0.8f, cuello * 0.17f), new Vector3(0f, r1 * 0.75f, cuello * 0.1f));
                    c.Elip(cabeza, 1, new Vector3(r * 0.98f, r, r * 1.1f));
                    Pupilas(0);
                    var casco = c.Hueso("casco", cabeza, new Vector3(0f, r * 0.7f, 0f));
                    c.Lamina(casco, 0, r * 0.5f, new Vector3(0f, -r * 0.1f, r * 1.05f), new Vector3(0f, r * 1.7f, r * 0.45f), new Vector3(0f, r * 2.3f, -r * 0.35f),
                        new Vector3(0f, r * 1.1f, -r * 0.9f), new Vector3(0f, -r * 0.1f, -r * 0.8f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso(i == 0 ? "carunculaI" : "carunculaD", c.Hueso("cuello3"), new Vector3(s * r1 * 0.7f, -r1 * 0.8f, cuello * 0.12f));
                        c.Elip(h, 2, new Vector3(r * 0.24f, r * 1.25f, r * 0.34f), new Vector3(0f, -r * 1.05f, 0f));
                        c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(g * 0.34f, l1 * 0.55f, g * 0.4f), new Vector3(0f, -l1 * 0.34f, 0f));
                        c.Tubo(c.Hueso("pata" + i + "_b"), 0, Vector3.zero, new Vector3(0f, -l2, 0f), gp * 1.12f, gp);
                        var d = c.Hueso("dedos" + i);
                        c.Tubo(d, 1, new Vector3(-s * dedo * 0.2f, gp, dedo * 0.25f), new Vector3(-s * dedo * 0.3f, gp * 2f, dedo * 1.25f), gp * 0.7f, 0f);
                        for (int k = 0; k < 4; k++)   // canutos desnudos del ala
                            c.Tubo(c.Hueso("ala" + i + "_2"), 0, new Vector3(s * seg * 0.3f * k, 0f, 0f), new Vector3(s * seg * (0.3f * k + 0.5f), -g * 0.35f, -cuerda * 1.3f), H * 0.005f, 0f);
                    }
                    break;
                }

                case "corredoras-05":   // grupa redonda y caida, pelo que tapa las patas, bigotes y narinas en la punta del pico
                {
                    Mata(0, new Vector3(g * 1.0f, g * 0.98f, cl * 0.4f), new Vector3(0f, -g * 0.03f, -cl * 0.12f), -12f);
                    Mata(0, new Vector3(g * 0.84f, g * 0.82f, cl * 0.37f), new Vector3(0f, -g * 0.2f, cl * 0.08f));
                    Mata(2, new Vector3(g * 0.55f, g * 0.3f, cl * 0.36f), new Vector3(0f, g * 0.8f, -cl * 0.1f), -12f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(cabeza, 2, new Vector3(s * r * 0.5f, -r * 0.2f, r * 0.75f), new Vector3(s * r * 1.5f, -r * 0.45f, r * 1.7f), r * 0.05f, 0f);
                    float pico = f.P(4) * H;
                    c.Elip(cabeza, 2, Vector3.one * r * 0.13f, new Vector3(0f, -r * 0.05f - pico * 0.35f, r * 0.8f + pico * 0.95f));
                    break;
                }
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            // Quieta, el ave respira y acomoda el cuello.
            if (clip == Clips.Quieto) p.Cuello += 9f * Marchas.Seno(t / 3.3f);
            // La que corre a zancadas lleva el cuello tendido hacia adelante.
            if (clip == Clips.Correr) p.Cuello += f.P(3) * 45f;
            // El kiwi corre a pasitos rasantes: con la pata tan corta, levantar mucho el pie quiebra la rodilla de golpe.
            if (clip == Clips.Correr && f.Id == "corredoras-05") { p.Pie[0].y *= 0.55f; p.Pie[1].y *= 0.55f; }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "danza_de_abanicos":   // cortejo: se echa sobre las patas, abre las alas y las bate alternadas mientras mece el cuello
                {
                    float s = Onda(t, 2);
                    p.Dy += -0.42f + 0.04f * Onda(t, 4); p.Cabeceo += 6f; p.Alabeo += 9f * s;
                    p.AlaPliegue = 0.05f; p.AlaSube = 14f + 26f * s; p.AlaDesfase = -52f * s; p.AlaBarrido = -12f;
                    p.CuelloGiro += 48f * Onda(t, 2, 0.25f); p.Cuello += -6f + 14f * Onda(t, 4); p.CabezaAlabeo += 26f * Onda(t, 2, 0.5f);
                    p.Cola += 18f + 10f * Onda(t, 4, 0.25f);
                    break;
                }
                case "gambeta_con_ala":   // gambetea en el lugar: se ladea, levanta un ala de timon y cambia de pata
                {
                    float s = Onda(t, 2), paso = Onda(t, 4);
                    float izq = paso > 0f ? paso * paso : 0f, der = paso < 0f ? paso * paso : 0f;
                    p.AlzarPie(0, 0f, 0.3f * izq, 0.14f * izq); p.AlzarPie(1, 0f, 0.3f * der, 0.14f * der);
                    p.Dy += -0.08f + 0.04f * Onda(t, 4, 0.25f); p.Dx += 0.2f * s; p.Giro += 30f * s; p.Alabeo += -13f * s; p.Cabeceo += 10f;
                    p.AlaPliegue = 0.18f; p.AlaSube = 16f + 30f * s; p.AlaDesfase = -60f * s; p.AlaBarrido = 8f;
                    p.Cuello += 24f; p.CuelloGiro += -34f * s; p.Cabeza += -14f; p.Cola += 12f * paso;
                    break;
                }
                case "bramido_de_saco":   // infla el saco de la garganta, saca pecho y retumba a golpes
                {
                    float golpe = 0.5f - 0.5f * Mathf.Cos(Vuelta * 4f * t / Periodo);
                    float aire = 0.5f - 0.5f * Mathf.Cos(Vuelta * t / Periodo);
                    p.Desplazar("saco", 0f, -0.07f * golpe - 0.05f * aire, 0f);
                    p.Girar("saco", 24f * golpe);
                    p.Cabeceo += -9f * aire; p.Dy += -0.025f * golpe;
                    p.Cuello += -12f + 22f * aire + 7f * golpe; p.Cabeza += 26f * aire - 20f * golpe; p.Boca += 24f * golpe;
                    p.AlaPliegue = 0.82f; p.AlaSube = 14f * golpe; p.Cola += -16f * golpe;
                    break;
                }
                case "retumbo_encorvado":   // hunde la cabeza hacia las patas y el cuerpo entero vibra con el bramido grave
                {
                    float k = Mathf.Clamp01(0.5f - 0.7f * Mathf.Cos(Vuelta * t / Periodo));
                    k = k * k * (3f - 2f * k);
                    float vibra = k * Onda(t, 6);
                    p.Cuello += 98f * k; p.Cabeza += 42f * k; p.Boca += 8f * k;
                    p.Cabeceo += 16f * k + 3f * vibra; p.Dy += -0.12f * k; p.Alabeo += 4f * vibra;
                    p.AlaPliegue = 1f - 0.3f * k; p.AlaSube = 18f * k + 6f * vibra; p.Cola += -20f * k;
                    p.Girar("carunculaI", -70f * k, 0f, 12f * vibra); p.Girar("carunculaD", -70f * k, 0f, 12f * vibra);
                    break;
                }
                case "sondear_hojarasca":   // pico clavado en el suelo: picotazos cortos, olfateo sacudiendo la cabeza y rascado con una pata
                {
                    float pica = 0.5f - 0.5f * Mathf.Cos(Vuelta * 5f * t / Periodo), barre = Onda(t, 1), olfato = Onda(t, 6);
                    float rasca = Onda(t, 3), alza = rasca > 0f ? rasca * rasca : 0f;
                    p.AlzarPie(1, 0f, 0.24f * alza, 0.16f * Onda(t, 3, 0.25f) * alza);
                    p.Cabeceo += 17f + 6f * pica; p.Dz += 0.14f * barre; p.Dx += 0.1f * Onda(t, 1, 0.25f); p.Dy += -0.06f; p.Alabeo += -7f * alza; p.Giro += 16f * barre;
                    p.Cuello += 32f + 16f * pica; p.Cabeza += 6f + 10f * pica; p.CuelloGiro += 34f * Onda(t, 1, 0.25f); p.CabezaGiro += 16f * olfato; p.CabezaAlabeo += 20f * Onda(t, 6, 0.25f);
                    p.Boca += 6f * (1f - pica); p.Cola += 14f * Onda(t, 3, 0.25f);
                    break;
                }
            }
        }
    }
}
