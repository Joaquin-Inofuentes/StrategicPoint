using UnityEngine;

namespace SP.Vida.Fauna
{
    // Aves nocturnas (búhos y lechuzas): cara de disco, ojos al frente y un gesto propio de su conducta real.
    [FamiliaVida("nocturnas", FamiliasAnimales.Aves)]
    public sealed class FamiliaNocturnas : FamiliaAnimal
    {
        const float Vuelta = Mathf.PI * 2f, Periodo = 3.2f;

        // Onda que cierra justo en 3,2 s: n ciclos por periodo, fase en ciclos.
        static float Onda(float t, int n, float fase = 0f) => Mathf.Sin(Vuelta * (n * t / Periodo + fase));
        // Pulso suave 0..1, n veces por periodo.
        static float Pulso(float t, int n) => 0.5f - 0.5f * Mathf.Cos(Vuelta * n * t / Periodo);

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, g = f.P(7) * H * 0.5f, pata = f.P(2) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            float r = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f);
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f), l1 = pata * 0.52f;
            float gp = Mathf.Max(H * 0.018f, g * 0.13f) * f.Buscar("patas").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var cola = c.Hueso("cola");

            // Ojos grandes y frontales por delante del disco facial: iris y pupila.
            void Ojos(int iris, float tam, float sep, float alto, float z)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Elip(cabeza, iris, new Vector3(r * tam, r * tam, r * tam * 0.5f), new Vector3(s * r * sep, r * alto, r * z));
                    if (iris != 2) c.Elip(cabeza, 2, new Vector3(r * tam * 0.5f, r * tam * 0.5f, r * tam * 0.3f), new Vector3(s * r * sep, r * alto, r * (z + tam * 0.4f)));
                }
            }
            // Calzas de plumas sobre muslo y tarso.
            void Calzas(int color, float ancho, bool hastaLosDedos)
            {
                for (int i = 0; i < 2; i++)
                {
                    c.Elip(c.Hueso("pata" + i + "_a"), color, new Vector3(ancho, l1 * 0.7f, ancho * 1.1f), new Vector3(0f, -l1 * 0.55f, 0f));
                    if (hastaLosDedos) c.Tubo(c.Hueso("pata" + i + "_b"), color, Vector3.zero, new Vector3(0f, -pata * 0.48f, 0f), gp * 1.9f, gp * 1.6f);
                }
            }
            // Manchas oscuras repartidas por el lomo.
            void Moteado(int cuantas, float tam)
            {
                for (int i = 0; i < cuantas; i++)
                    c.Elip(tronco, 2, Vector3.one * g * tam, new Vector3((i % 2 == 0 ? -1f : 1f) * g * (0.45f + 0.15f * (i % 3)), g * 0.72f, cl * (0.22f - i * 0.075f)));
            }

            switch (f.Id)
            {
                case "nocturnas-01":   // penachos con huesos propios, cejas, garganta blanca y vientre listado
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso(i == 0 ? "penachoI" : "penachoD", cabeza, new Vector3(s * r * 0.55f, r * 0.68f, r * 0.1f), new Vector3(-12f, 0f, -s * 30f));
                        c.Lamina(h, 2, r * 0.22f, new Vector3(0f, -r * 0.1f, r * 0.4f), new Vector3(s * r * 0.15f, r * 1.35f, 0f), new Vector3(0f, -r * 0.1f, -r * 0.45f));
                        c.Lamina(h, 0, r * 0.18f, new Vector3(s * r * 0.1f, 0f, r * 0.45f), new Vector3(s * r * 0.45f, r * 0.9f, 0f), new Vector3(s * r * 0.1f, 0f, -r * 0.3f));
                        c.Elip(cabeza, 1, new Vector3(r * 0.46f, r * 0.44f, r * 0.18f), new Vector3(s * r * 0.4f, r * 0.05f, r * 0.86f));
                    }
                    Ojos(2, 0.1f, 0.4f, 0.12f, 1.1f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, new Vector3(r * 0.26f, r * 0.26f, r * 0.14f), new Vector3(s * r * 0.4f, r * 0.12f, r * 1.02f));
                        c.Elip(cabeza, 2, new Vector3(r * 0.13f, r * 0.13f, r * 0.1f), new Vector3(s * r * 0.4f, r * 0.12f, r * 1.14f));
                    }
                    var garganta = c.Hueso("garganta", c.Hueso("cuello2"), new Vector3(0f, -r * 0.55f, r * 0.25f));
                    c.Elip(garganta, 1, new Vector3(r * 0.55f, r * 0.45f, r * 0.45f));
                    for (int k = -1; k <= 1; k++)
                        c.Elip(tronco, 2, new Vector3(g * 0.08f, g * 0.45f, cl * 0.05f), new Vector3(k * g * 0.38f, -g * 0.5f, cl * 0.3f), new Vector3(-inc, 0f, 0f));
                    Calzas(1, g * 0.34f, true);
                    Moteado(6, 0.15f);
                    break;
                }

                case "nocturnas-02":   // disco facial blanco en corazón con borde pardo, pecho claro y zancas finas
                {
                    c.Lamina(cabeza, 2, r * 0.16f, new Vector3(0f, r * 0.62f, r * 0.84f), new Vector3(r * 0.62f, r * 1.04f, r * 0.84f), new Vector3(r * 1.1f, r * 0.5f, r * 0.84f),
                        new Vector3(r * 0.85f, -r * 0.45f, r * 0.84f), new Vector3(0f, -r * 1.22f, r * 0.84f), new Vector3(-r * 0.85f, -r * 0.45f, r * 0.84f),
                        new Vector3(-r * 1.1f, r * 0.5f, r * 0.84f), new Vector3(-r * 0.62f, r * 1.04f, r * 0.84f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.52f, r * 0.72f, r * 0.14f), new Vector3(s * r * 0.4f, r * 0.14f, r * 0.94f), new Vector3(0f, 0f, -s * 18f));
                    c.Elip(cabeza, 1, new Vector3(r * 0.4f, r * 0.62f, r * 0.13f), new Vector3(0f, -r * 0.45f, r * 0.92f));
                    Ojos(2, 0.17f, 0.36f, 0.14f, 1.08f);
                    c.Tubo(cabeza, 0, new Vector3(0f, r * 0.55f, r * 1.0f), new Vector3(0f, -r * 0.2f, r * 1.25f), r * 0.07f, r * 0.04f);
                    c.Elip(tronco, 1, new Vector3(g * 0.9f, g * 0.86f, cl * 0.34f), new Vector3(0f, -g * 0.22f, cl * 0.1f), new Vector3(-inc, 0f, 0f));
                    break;
                }

                case "nocturnas-03":   // todo blanco, barrado oscuro, pantuflas de plumas hasta las uñas y ojos amarillos
                {
                    Ojos(2, 0.17f, 0.42f, 0.14f, 0.96f);
                    c.Elip(tronco, 0, new Vector3(g * 0.9f, g * 0.88f, cl * 0.38f), new Vector3(0f, -g * 0.22f, cl * 0.06f), new Vector3(-inc, 0f, 0f));
                    Calzas(0, g * 0.46f, true);
                    for (int i = 0; i < 2; i++)
                        c.Elip(c.Hueso("dedos" + i), 0, new Vector3(gp * 1.7f, gp * 1.1f, gp * 2.6f), new Vector3(0f, gp * 1.1f, gp * 0.8f));
                    Moteado(8, 0.12f);
                    c.Elip(cola, 2, new Vector3(g * 0.75f, H * 0.018f, rabo * 0.07f), new Vector3(0f, H * 0.004f, -rabo * 0.7f));
                    break;
                }

                case "nocturnas-04":   // cejas y babero claros, ojos amarillos y piernas largas peladas
                {
                    for (int s = -1; s <= 1; s += 2)
                        c.Elip(cabeza, 1, new Vector3(r * 0.5f, r * 0.13f, r * 0.2f), new Vector3(s * r * 0.42f, r * 0.52f, r * 0.85f), new Vector3(0f, 0f, s * 16f));
                    c.Elip(cabeza, 1, new Vector3(r * 0.55f, r * 0.24f, r * 0.3f), new Vector3(0f, -r * 0.62f, r * 0.66f));
                    Ojos(1, 0.25f, 0.4f, 0.16f, 0.9f);
                    for (int i = 0; i < 2; i++)
                        c.Elip(c.Hueso("pata" + i + "_a"), 0, new Vector3(g * 0.26f, l1 * 0.42f, g * 0.3f), new Vector3(0f, -l1 * 0.3f, 0f));
                    break;
                }

                case "nocturnas-05":   // disco facial enorme con anillos, "bigote" blanco y collar; cabeza sin penachos
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var centro = new Vector3(s * r * 0.5f, r * 0.08f, r * 0.72f);
                        c.Elip(cabeza, 2, new Vector3(r * 0.74f, r * 0.98f, r * 0.28f), centro);
                        c.Elip(cabeza, 1, new Vector3(r * 0.62f, r * 0.84f, r * 0.24f), centro + new Vector3(0f, 0f, r * 0.12f));
                        c.Elip(cabeza, 0, new Vector3(r * 0.38f, r * 0.5f, r * 0.14f), centro + new Vector3(-s * r * 0.08f, 0f, r * 0.3f));
                        c.Elip(cabeza, 1, new Vector3(r * 0.34f, r * 0.11f, r * 0.14f), new Vector3(s * r * 0.3f, -r * 0.55f, r * 1.08f), new Vector3(0f, 0f, s * 30f));
                    }
                    Ojos(2, 0.11f, 0.3f, 0.12f, 1.19f);
                    Calzas(0, g * 0.38f, true);
                    for (int k = 0; k < 3; k++)
                        c.Elip(cola, 2, new Vector3(g * (0.42f - k * 0.04f), H * 0.016f, rabo * 0.05f), new Vector3(0f, H * 0.004f, -rabo * (0.35f + k * 0.25f)));
                    break;
                }
            }
        }

        // Porte erguido con la cabeza nivelada; baja el cuerpo lo necesario para que las patas lleguen al piso.
        static void Porte(FichaAnimal f, Postura p)
        {
            float e = f.Buscar("erguido").NSeguro(0, 0f);
            p.Cabeceo -= e; p.Cuello += 0.45f * e; p.Cabeza += 0.55f * e; p.Cola += 0.6f * e;
            float pata = f.P(2) * f.Alto, g = f.P(7) * f.Alto * 0.5f, rad = e * Mathf.Deg2Rad;
            float alto = pata + g * (0.75f - 0.45f * Mathf.Cos(rad)), atras = g * 0.45f * Mathf.Sin(rad), alcance = pata * 1.05f;
            float falta = alto - Mathf.Sqrt(Mathf.Max(0f, alcance * alcance - atras * atras));
            if (falta > 0f) p.Dy -= falta / Mathf.Max(pata, f.Alto * 0.2f);
        }

        // Con el cuerpo erguido las puntas de las alas plegadas se levantan para no atravesar el piso.
        static void RecogerPuntas(FichaAnimal f, Postura p)
        {
            float a = f.Buscar("alzapunta").NSeguro(0, 0f) * Mathf.Clamp01(p.AlaPliegue);
            p.Girar("ala0_1", 0f, a); p.Girar("ala1_1", 0f, -a);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (p.Patas < 0.5f && clip != Clips.Morir) Porte(f, p);
            if (clip == Clips.Quieto) { p.Cuello += 8f * Marchas.Seno(t / 3.3f); p.CabezaGiro *= 1.6f; }
            // Zancada baja: con el cuerpo asentado, levantar mucho el pie quiebra la rodilla de golpe.
            if (clip == Clips.Caminar || clip == Clips.Correr) { p.Pie[0].y *= 0.45f; p.Pie[1].y *= 0.45f; }
            RecogerPuntas(f, p);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            Porte(f, p);
            switch (clip)
            {
                case "ulular_inflando_garganta":   // dos ululatos: se inclina, levanta la cola e hincha la garganta blanca
                {
                    float k = Pulso(t, 2);
                    p.Cabeceo += 30f * k; p.Cuello += -10f * k; p.Cabeza += -16f * k; p.Cola += 42f * k; p.Boca += 16f * k;
                    p.AlaPliegue = 1f - 0.08f * k;
                    float r = f.Alto * 0.1f;
                    p.Desplazar("garganta", 0f, -0.12f * k * r / Mathf.Max(0.01f, f.P(2) * f.Alto), 0.45f * k * r / Mathf.Max(0.01f, f.P(2) * f.Alto));
                    p.Girar("penachoI", -30f * k, 0f, -14f * k); p.Girar("penachoD", -30f * k, 0f, 14f * k);
                    break;
                }
                case "balancear_cabeza_en_circulos":   // dibuja círculos con la cabeza para medir la distancia a la presa
                    p.CabezaAlabeo += 36f * Onda(t, 2); p.CabezaGiro += 26f * Onda(t, 2, 0.25f); p.Cabeza += 18f * Onda(t, 4);
                    p.Cuello += 22f * Onda(t, 2, 0.25f); p.CuelloGiro += 24f * Onda(t, 2);
                    p.Alabeo += 13f * Onda(t, 2, 0.5f); p.Dx += 0.1f * Onda(t, 2); p.Dy += -0.08f + 0.05f * Onda(t, 2, 0.25f);
                    break;
                case "girar_cabeza_hacia_atras":   // el cuerpo no se mueve y la cabeza mira la espalda, a un lado y al otro
                {
                    float g = Mathf.Clamp(1.6f * Onda(t, 1), -1f, 1f);
                    g *= 1.5f - 0.5f * g * g;
                    p.CuelloGiro += 75f * g; p.CabezaGiro += 90f * g; p.Cabeza += -9f * Mathf.Abs(g); p.Cola += 8f * g;
                    break;
                }
                case "reverencia_de_alarma":   // sube y baja sobre los zancos, cuatro reverencias secas
                {
                    float k = Pulso(t, 4);
                    p.Dy += -0.3f * k; p.Cabeceo += 26f * k; p.Cuello += -18f * k; p.Cabeza += -8f * k; p.Cola += 20f * k;
                    p.CabezaGiro += 28f * Onda(t, 1); p.Boca += 14f * k;
                    break;
                }
                case "escrutar_bajo_la_nieve":   // cabeza hacia el suelo, ladeándola, y amago de zambullida con alas abiertas
                {
                    float k = Mathf.Clamp01(0.5f - 0.75f * Mathf.Cos(Vuelta * t / Periodo));
                    float salto = k * k * k * k;
                    p.Cuello += 40f * k; p.Cabeza += 42f * k; p.Cabeceo += 18f * k; p.Cola += 14f * k;
                    p.CabezaAlabeo += 30f * Onda(t, 3) * (1f - salto); p.Dy += -0.07f * k;
                    p.AlaPliegue = 1f - 0.4f * salto; p.AlaSube = 30f * salto;
                    break;
                }
            }
            RecogerPuntas(f, p);
        }
    }
}
