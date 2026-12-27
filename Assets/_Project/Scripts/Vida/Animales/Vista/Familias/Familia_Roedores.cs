using UnityEngine;

namespace SP.Vida.Fauna
{
    // Roedores: cada especie suma la pieza que la delata (hocico cuadrado, remo, abanico de púas, pinceles, incisivos) y su gesto.
    [FamiliaVida("roedores", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaRoedores : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, ry = w * 0.55f;
            switch (f.Id)
            {
                case "roedores-01":   // morro cuadrado y alto
                    c.Caja(cabeza, 0, new Vector3(d * 0.72f, d * 0.7f, d * 0.75f), new Vector3(0f, -d * 0.03f, d * 0.72f));
                    c.Elip(cabeza, 2, new Vector3(d * 0.2f, d * 0.14f, d * 0.28f), new Vector3(0f, d * 0.36f, d * 0.82f));
                    c.Elip(c.Hueso("cadera"), 0, new Vector3(w * 0.51f, ry * 1.08f, l * 0.3f), new Vector3(0f, ry * 0.1f, l * 0.06f));
                    c.Caja(cabeza, 2, new Vector3(d * 0.5f, d * 0.22f, d * 0.08f), new Vector3(0f, d * 0.12f, d * 1.11f));
                    break;
                case "roedores-02":   // cola de remo e incisivos
                {
                    float largo = f.P(5) * H / 4f;
                    for (int i = 2; i <= 4; i++)
                        c.Elip(c.Hueso("cola" + i), 1, new Vector3(w * (i == 3 ? 0.46f : 0.34f), H * 0.045f, largo * 0.85f), new Vector3(0f, 0f, -largo * 0.6f));
                    c.Tubo(c.Hueso("cola1"), 0, new Vector3(0f, 0f, l * 0.08f), new Vector3(0f, 0f, -largo * 1.3f), w * 0.2f, w * 0.12f);
                    Incisivos(c, cabeza, d, 0.3f, 0.26f);
                    break;
                }
                case "roedores-03":   // abanico de púas en un hueso propio, y cresta en la nuca
                {
                    var h = c.Hueso("puas", tronco, new Vector3(0f, ry * 0.35f, -l * 0.05f));
                    for (int fila = 0; fila < 3; fila++)
                        for (int i = 0; i < 9; i++)
                        {
                            float a = Mathf.Lerp(-95f, 95f, (i + (fila % 2) * 0.5f) / 8.5f) * Mathf.Deg2Rad;
                            var dir = new Vector3(Mathf.Sin(a) * 0.85f, Mathf.Cos(a) * 0.9f, -0.15f - fila * 0.45f).normalized;
                            var raiz = new Vector3(Mathf.Sin(a) * w * 0.3f, Mathf.Cos(a) * ry * 0.4f, l * (0.16f - fila * 0.2f));
                            float largo = H * (0.56f + 0.1f * fila);
                            var medio = raiz + dir * largo * 0.6f;
                            c.Tubo(h, 1, raiz, medio, H * 0.03f, H * 0.022f);
                            c.Tubo(h, 2, medio, raiz + dir * largo, H * 0.022f, 0f);
                        }
                    for (int i = -1; i <= 1; i++)
                        c.Tubo(cabeza, 2, new Vector3(i * d * 0.2f, d * 0.35f, 0f), new Vector3(i * d * 0.45f, d * 1.25f, -d * 0.7f), d * 0.07f, 0f);
                    break;
                }
                case "roedores-04":   // cola de pluma y pinceles en las orejas
                    for (int i = 1; i <= 4; i++)
                    {
                        float largo = f.P(5) * H / 4f, g = H * (i == 1 ? 0.12f : i == 4 ? 0.15f : 0.19f);
                        c.Elip(c.Hueso("cola" + i), 0, new Vector3(g * 0.85f, g, largo * 0.85f), new Vector3(0f, 0f, -largo * 0.55f));
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Tubo(c.Hueso(i == 0 ? "orejaI" : "orejaD"), 2, new Vector3(s * d * 0.08f, d * 0.55f, 0f), new Vector3(s * d * 0.25f, d * 1.3f, -d * 0.15f), d * 0.12f, 0f);
                    }
                    break;
                case "roedores-05":   // bigotes
                    Bigotes(c, cabeza, d, 1.0f);
                    break;
                case "roedores-06":   // ojazos y bigotes largos
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.14f, new Vector3(s * d * 0.34f, d * 0.12f, d * 0.45f));
                    Bigotes(c, cabeza, d, 1.4f);
                    break;
                case "roedores-07":   // cachetes y punta de cola negra
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 1, new Vector3(d * 0.25f, d * 0.22f, d * 0.28f), new Vector3(s * d * 0.3f, -d * 0.16f, d * 0.4f));
                    c.Tubo(c.Hueso("cola1"), 0, new Vector3(0f, 0f, l * 0.1f), new Vector3(0f, 0f, -f.P(5) * H * 0.3f), H * 0.09f, H * 0.07f);
                    c.Elip(c.Hueso("cola4"), 2, new Vector3(H * 0.07f, H * 0.07f, H * 0.09f), new Vector3(0f, 0f, -f.P(5) * H * 0.22f));
                    break;
                case "roedores-08":   // anca clara y alta
                    c.Elip(c.Hueso("cadera"), 1, new Vector3(w * 0.45f, ry * 0.8f, l * 0.18f), new Vector3(0f, ry * 0.15f, -l * 0.12f));
                    break;
            }
        }

        static void Incisivos(CuerpoAnimal c, Transform cabeza, float d, float largoHocico, float alto)
        {
            for (int s = -1; s <= 1; s += 2)
                c.Caja(cabeza, 2, new Vector3(d * 0.11f, d * alto, d * 0.07f), new Vector3(s * d * 0.07f, -d * 0.46f, d * 0.55f + d / 0.62f * largoHocico * 1.02f));
        }

        static void Bigotes(CuerpoAnimal c, Transform cabeza, float d, float largo)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 2; k++)
                    c.Lamina(cabeza, 1, d * 0.02f, new Vector3(s * d * 0.1f, -d * 0.1f, d * 0.95f), new Vector3(s * d * largo * 0.8f, d * (0.05f - 0.25f * k), d * 0.8f), new Vector3(s * d * 0.1f, -d * 0.16f, d * 0.95f));
        }

        // El jerbo es bípedo: las manitos van recogidas al desplazarse. Ardillas y perritos, de patas cortas, dan zancadas más cortas al correr.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (f.Id == "roedores-06")
            {
                bool anda = clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr;
                if (anda) { p.Dy *= 0.5f; p.Cabeceo *= 0.5f; }
                if (clip != SP.Vida.Clips.Morir) { Erguir(p); Recoger(p); }
                return;
            }
            if (clip != SP.Vida.Clips.Caminar && clip != SP.Vida.Clips.Correr) return;
            if ((f.Id == "roedores-04" || f.Id == "roedores-07") && clip == SP.Vida.Clips.Correr)
            {
                for (int i = 0; i < 4; i++) p.Pie[i].y *= 0.5f;
                p.Dy *= 0.5f; p.Cabeceo *= 0.5f; p.Lomo *= 0.5f;
            }
        }

        // El jerbo se sostiene sobre las traseras con el pecho en alto; cabeza y cola compensan la inclinación.
        static void Erguir(Postura p) { p.Cabeceo += -48f; p.Cuello += 16f; p.Cabeza += 24f; p.Cola += 30f; }

        // Manitos del jerbo: siguen al hombro (sube con el cuerpo y con la nariz) para que el brazo no se pliegue de golpe.
        static void Recoger(Postura p)
        {
            float y = 0.06f + p.Dy - 0.45f * Mathf.Sin(p.Cabeceo * Mathf.Deg2Rad);
            for (int i = 0; i < 2; i++) { p.Pie[i] = Vector3.zero; p.AlzarPie(i, 0f, Mathf.Max(0f, y), 0.08f); }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "rumiar_remojado":   // hundido hasta el lomo, mastica de costado y sacude las orejitas
                {
                    p.Dy += -0.3f + 0.025f * Marchas.Seno(t / 3.2f);
                    p.Cuello += -16f; p.Boca += 14f + 13f * Marchas.Seno(t * 1.875f);
                    p.CabezaAlabeo += 16f * Marchas.Seno(t * 0.9375f); p.CabezaGiro += 8f * Marchas.Seno(t / 3.2f + 0.3f);
                    p.Orejas += 30f * Mathf.Max(0f, Marchas.Seno(t * 1.25f)); break;
                }
                case "golpear_con_la_cola":   // levanta el remo despacio y lo baja de un golpe
                {
                    float u = Mathf.Repeat(t / 1.6f, 1f);
                    float k = u < 0.6f ? Mathf.SmoothStep(0f, 1f, u / 0.6f) : u < 0.8f ? 1f - Mathf.SmoothStep(0f, 1f, (u - 0.6f) / 0.2f) : 0f;
                    float golpe = u >= 0.75f ? Mathf.Sin((u - 0.75f) / 0.25f * Mathf.PI) : 0f;
                    p.Cola += 78f * k; p.Cabeceo += 7f * k; p.Cuello += -26f * k; p.Cabeza += -12f * golpe; p.Dy += -0.08f * golpe; p.Orejas += 25f * golpe; break;
                }
                case "erizar_y_zapatear":   // abre y sacude el abanico y patea con las traseras
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f), a = Marchas.Seno(t * 1.875f);
                    p.Girar("puas", -30f * k, 0f, 13f * a * k);
                    p.Cuello += 26f; p.Cabeza += 10f; p.CabezaGiro += 18f * Marchas.Seno(t * 0.625f); p.Giro += 9f * Marchas.Seno(t * 0.625f);
                    p.Cola += 35f * k; p.ColaGiro += 28f * a;
                    p.AlzarPie(2, 0f, 0.2f * Mathf.Max(0f, a), 0f); p.AlzarPie(3, 0f, 0.2f * Mathf.Max(0f, -a), 0f); break;
                }
                case "roer_bellota":   // sentada, manitos en la boca, roe rápido y sacude la cola
                {
                    float roe = Marchas.Seno(t * 1.875f);
                    p.Cabeceo += -42f; p.Dy += 0.04f; p.Cuello += 30f; p.Cabeza += 30f + 9f * roe; p.Boca += 12f + 12f * Marchas.Seno(t * 1.875f + 0.25f);
                    p.Cola += 16f * Mathf.Max(0f, Marchas.Seno(t * 0.9375f)); p.ColaOnda += 6f;
                    p.AlzarPie(0, 0.12f, 0.6f + 0.06f * roe, 0.1f); p.AlzarPie(1, -0.12f, 0.6f + 0.06f * roe, 0.1f); break;
                }
                case "lavarse_la_cara":   // las dos manos suben por el hocico mientras la cabeza baja a su encuentro
                {
                    float a = Marchas.Seno(t * 1.5625f);
                    p.Cabeceo += -30f; p.Cuello += 26f + 14f * a; p.Cabeza += 18f + 16f * a; p.CabezaAlabeo += 12f * Marchas.Seno(t * 0.625f);
                    p.Orejas += 20f * a; p.ColaGiro += 30f * Marchas.Seno(t * 0.625f);
                    p.AlzarPie(0, 0.08f, 0.48f + 0.13f * a, 0.42f); p.AlzarPie(1, -0.08f, 0.48f + 0.13f * a, 0.42f); break;
                }
                case "brincar_en_el_sitio":   // resorte sobre las traseras, la cola hace de contrapeso
                {
                    float u = Mathf.Repeat(t * 1.25f, 1f), salto = u < 0.35f ? 0f : Mathf.Sin((u - 0.35f) / 0.65f * Mathf.PI);
                    float carga = u < 0.35f ? Mathf.Sin(u / 0.35f * Mathf.PI) : 0f;
                    p.Dy += 0.6f * salto - 0.07f * carga; p.Cabeceo += -16f * salto + 6f * carga; p.Cola += -34f * salto + 22f * carga; p.Orejas += 30f * salto;
                    for (int i = 2; i < 4; i++) p.AlzarPie(i, 0f, 0.48f * salto, -0.2f * salto);
                    Erguir(p); Recoger(p);
                    break;
                }
                case "saltar_y_ladrar":   // se para de golpe, echa la cabeza atrás y grita (dos veces por ciclo)
                {
                    float u = Mathf.Repeat(t / 1.6f, 1f);
                    float k = u < 0.3f ? Mathf.SmoothStep(0f, 1f, u / 0.3f) : u < 0.6f ? 1f : u < 0.9f ? 1f - Mathf.SmoothStep(0f, 1f, (u - 0.6f) / 0.3f) : 0f;
                    p.Cabeceo += -66f * k; p.Dy += 0.34f * k; p.Cuello += 18f * k; p.Cabeza += 8f * k - 24f * k * k * k; p.Boca += 34f * k * k; p.Cola += 30f * k;
                    p.AlzarPie(0, -0.3f * k, 1.1f * k, 0.05f * k); p.AlzarPie(1, 0.3f * k, 1.1f * k, 0.05f * k); break;
                }
                case "vigilar_sentada":   // sentada como perro, barre el horizonte y mueve las orejas por separado
                {
                    float barrido = Marchas.Seno(t * 0.625f);
                    p.Cabeceo += -26f; p.Dy += -0.13f; p.Cuello += 4f; p.Cabeza += 20f; p.CuelloGiro += 24f * barrido; p.CabezaGiro += 32f * barrido;
                    p.Girar("orejaI", 24f * Marchas.Seno(t * 1.25f)); p.Girar("orejaD", 24f * Marchas.Seno(t * 1.25f + 0.5f));
                    float pisa = Mathf.Max(0f, Marchas.Seno(t * 0.9375f));
                    p.AlzarPie(0, 0f, 0.22f * pisa, 0.1f * pisa); break;
                }
            }
        }
    }
}
