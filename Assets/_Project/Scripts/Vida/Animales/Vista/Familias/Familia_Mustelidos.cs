using UnityEngine;

namespace SP.Vida.Fauna
{
    // Mustelidos: cada especie agrega su rasgo de silueta y color, y un gesto propio de su conducta real.
    [FamiliaVida("mustelidos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaMustelidos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H, ry = w * 0.55f, cola = f.P(5) * H;
            switch (f.Id)
            {
                case "mustelidos-01":   // garganta y vientre claros hasta el cuello
                    c.Tubo(c.Hueso("cuello1"), 1, new Vector3(0f, -ry * 0.28f, 0f), new Vector3(0f, -ry * 0.2f, f.P(3) * H * 0.5f), ry * 0.5f, ry * 0.4f);
                    break;
                case "mustelidos-02":   // carota clara, bigotera, aletas traseras y la piedra con la almeja
                    c.Elip(cabeza, 1, new Vector3(d * 0.54f, d * 0.46f, d * 0.4f), new Vector3(0f, -d * 0.04f, d * 0.36f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 1, new Vector3(d * 0.24f, d * 0.18f, d * 0.2f), new Vector3(s * d * 0.18f, -d * 0.2f, d * 0.72f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.07f, new Vector3(s * d * 0.24f, d * 0.12f, d * 0.74f));
                    }
                    for (int i = 2; i < 4; i++)
                        c.Lamina(c.Hueso("pata" + i + "_c"), 0, H * 0.04f, new Vector3(-H * 0.06f, -H * 0.06f, 0f), new Vector3(H * 0.06f, -H * 0.06f, 0f),
                            new Vector3(H * 0.2f, -H * 0.085f, -H * 0.36f), new Vector3(-H * 0.2f, -H * 0.085f, -H * 0.36f));
                    c.Elip(pecho, 2, new Vector3(w * 0.17f, w * 0.09f, w * 0.17f), new Vector3(0f, -ry * 1.02f, -l * 0.08f));
                    break;
                case "mustelidos-03":   // cara blanca con dos franjas negras de la nariz a las orejas
                    c.Elip(cabeza, 1, new Vector3(d * 0.47f, d * 0.47f, d * 0.54f), new Vector3(0f, d * 0.01f, d * 0.23f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(cabeza, 2, new Vector3(s * d * 0.16f, d * 0.02f, d * 1.02f), new Vector3(s * d * 0.34f, d * 0.34f, d * 0.05f), d * 0.09f, d * 0.17f);
                        c.Elip(cabeza, 2, Vector3.one * d * 0.08f, new Vector3(s * d * 0.3f, d * 0.2f, d * 0.66f));
                    }
                    break;
                case "mustelidos-04":   // carrillos hirsutos y banda clara de flanco a cadera
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Lamina(cabeza, 0, d * 0.12f, new Vector3(s * d * 0.3f, d * 0.2f, d * 0.2f), new Vector3(s * d * 0.85f, -d * 0.2f, -d * 0.15f), new Vector3(s * d * 0.3f, -d * 0.4f, d * 0.2f));
                        c.Elip(tronco, 1, new Vector3(w * 0.06f, ry * 0.3f, l * 0.48f), new Vector3(s * w * 0.46f, ry * 0.22f, -l * 0.08f), new Vector3(-6f, 0f, 0f));
                    }
                    break;
                case "mustelidos-05":   // manto plano claro y hocico negro
                    c.Caja(tronco, 1, new Vector3(w * 1.08f, ry * 0.3f, l * 1.32f), new Vector3(0f, ry * 0.95f, 0f));
                    c.Elip(c.Hueso("cuello1"), 1, new Vector3(w * 0.34f, ry * 0.34f, f.P(3) * H * 0.7f), new Vector3(0f, ry * 0.55f, f.P(3) * H * 0.45f));
                    c.Elip(cabeza, 1, new Vector3(d * 0.52f, d * 0.2f, d * 0.62f), new Vector3(0f, d * 0.36f, d * 0.12f));
                    c.Tubo(cabeza, 0, new Vector3(0f, -d * 0.1f, d * 0.55f), new Vector3(0f, -d * 0.17f, d * 0.93f), d * 0.39f, d * 0.24f);
                    break;
                case "mustelidos-06":   // babero amarillo
                    c.Elip(pecho, 1, new Vector3(w * 0.36f, ry * 0.75f, l * 0.13f), new Vector3(0f, -ry * 0.15f, l * 0.2f));
                    break;
                case "mustelidos-07":   // cola de remo aplanada, babero y bigoteras
                    for (int i = 2; i <= 4; i++)
                    {
                        float a0 = w * (i == 2 ? 0.25f : i == 3 ? 0.62f : 0.7f), a1 = w * (i == 2 ? 0.62f : i == 3 ? 0.7f : 0.12f);
                        c.Lamina(c.Hueso("cola" + i), 0, H * 0.035f, new Vector3(-a0, 0f, 0f), new Vector3(a0, 0f, 0f), new Vector3(a1, 0f, -cola * 0.26f), new Vector3(-a1, 0f, -cola * 0.26f));
                    }
                    c.Elip(pecho, 1, new Vector3(w * 0.3f, ry * 0.45f, l * 0.11f), new Vector3(0f, -ry * 0.45f, l * 0.18f));
                    c.Elip(cabeza, 1, new Vector3(d * 0.42f, d * 0.24f, d * 0.24f), new Vector3(0f, -d * 0.24f, d * 0.62f));
                    break;
                case "mustelidos-08":   // cabeza y nuca claras, mancha de garganta
                    c.Elip(cabeza, 1, new Vector3(d * 0.48f, d * 0.48f, d * 0.55f), new Vector3(0f, d * 0.01f, d * 0.18f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.09f, new Vector3(s * d * 0.33f, d * 0.13f, d * 0.62f));
                    c.Tubo(c.Hueso("cuello2"), 1, Vector3.zero, new Vector3(0f, 0f, f.P(3) * H * 0.5f), d * 0.36f, d * 0.34f);
                    break;
            }
        }

        // Patas cortisimas bajo un lomo largo: el balanceo comun del galope les queda grande.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip != "correr") return;
            float k = f.Id == "mustelidos-01" ? 0.25f : f.Id == "mustelidos-06" ? 0.6f : 1f;
            p.Cabeceo *= k; p.Lomo *= k; p.Dy *= k;
        }

        static float Ola(float t, float hz, float fase = 0f) => Mathf.Sin((t * hz + fase) * Mathf.PI * 2f);

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "danza_de_guerra":   // brincos con el lomo arqueado, retorciendose y sacudiendo la cabeza
                {
                    float salto = Mathf.Max(0f, Ola(t, 1.25f)); salto *= salto;
                    float dx = 0.25f * Ola(t, 0.625f), giro = 18f * Ola(t, 0.625f, 0.25f);
                    float medio = f.P(2) * 0.5f / ((f.P(0) + f.P(1)) * 0.5f);
                    p.Dy += 0.45f * salto; p.Dx += dx; p.Giro += giro;
                    p.Lomo += 24f * Ola(t, 1.25f, 0.2f); p.Alabeo += 12f * Ola(t, 0.625f);
                    p.Cuello += -22f + 20f * Ola(t, 1.25f, 0.45f); p.CabezaAlabeo += 45f * Ola(t, 0.9375f); p.CabezaGiro += 30f * Ola(t, 0.9375f, 0.25f);
                    p.Boca += 22f; p.Cola += 45f + 25f * Ola(t, 1.25f); p.ColaGiro += 25f * Ola(t, 0.625f);
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, dx + (i < 2 ? 1f : -1f) * medio * Mathf.Sin(giro * Mathf.Deg2Rad), 0.5f * salto, 0f);
                    break;
                }
                case "golpear_almeja_en_el_pecho":   // flota de espaldas y martilla la almeja contra la piedra
                {
                    float hf = f.P(0) * f.Alto * (1f - 0.55f * f.P(7)), hr = f.P(1) * f.Alto * (1f - 0.55f * f.P(7));
                    float W = f.P(6) * f.Alto, ry = W * 0.55f, L = f.P(2) * f.Alto, U = (f.P(0) + f.P(1)) * f.Alto * 0.5f;
                    float yT = (hf + hr) * 0.5f + ry * 0.35f, meceo = Ola(t, 0.625f);
                    float golpe = Mathf.Abs(Ola(t, 0.9375f));
                    p.Dy += (ry * 1.08f - yT) / U + 0.025f * meceo;
                    p.Alabeo += 180f + 5f * meceo;
                    p.Cuello += 92f; p.Cabeza += -62f + 12f * golpe; p.CabezaAlabeo += 180f; p.CabezaGiro += 8f * Ola(t, 0.3125f);
                    p.Cola += 6f + 10f * meceo; p.Boca += 14f * (1f - golpe);
                    for (int i = 0; i < 4; i++)
                    {
                        float lado = i % 2 == 0 ? -1f : 1f, hx = lado * W * 0.36f / U;
                        if (i < 2) p.AlzarPie(i, -1.75f * hx, (ry * 2.2f) / U + 0.42f * golpe, -0.3f * L / U);
                        else p.AlzarPie(i, -2f * hx, (ry * 1.5f) / U + 0.1f * Ola(t, 0.625f, i * 0.5f), -0.15f);
                    }
                    break;
                }
                case "arrastrar_cama_de_hojas":   // recula encorvado, barriendo hojas contra el pecho con las dos manos
                {
                    float o = Ola(t, 0.9375f), junta = Ola(t, 0.9375f, 0.25f);
                    p.Cuello += 26f + 14f * o; p.Cabeza += 22f + 14f * junta; p.CabezaGiro += 26f * Ola(t, 0.625f); p.Cabeceo += 3f + 4f * junta; p.Lomo += 9f + 10f * o;
                    p.Dz += -0.08f * o; p.Dy += 0f; p.Alabeo += 7f * Ola(t, 0.625f, 0.25f);
                    p.Cola += 30f; p.ColaGiro += 18f * junta;
                    for (int i = 0; i < 2; i++) p.AlzarPie(i, 0f, 0.12f * Mathf.Max(0f, junta), 0.2f + 0.12f * o);
                    p.AlzarPie(2, 0f, 0.14f * Mathf.Max(0f, Ola(t, 0.9375f, 0.5f)), -0.08f * o);
                    p.AlzarPie(3, 0f, 0.14f * Mathf.Max(0f, o), -0.08f * o);
                    break;
                }
                case "desgarrar_carrona_helada":   // pisa la presa y tira de costado con todo el cuerpo
                {
                    float tiron = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * 0.625f), sac = Ola(t, 1.25f);
                    p.Cuello += 48f - 36f * tiron; p.Cabeza += 20f - 30f * tiron; p.CabezaGiro += 26f * sac; p.CabezaAlabeo += 34f * Ola(t, 1.25f, 0.25f);
                    p.CuelloGiro += 24f * Ola(t, 0.625f); p.Dz += 0.06f - 0.2f * tiron; p.Dy += -0.08f; p.Cabeceo += 8f - 12f * tiron; p.Giro += 9f * sac;
                    p.Boca += 18f; p.Cola += 25f * tiron; p.ColaOnda += 18f; p.ColaFase = t * 1.25f; p.Orejas += 40f;
                    p.AlzarPie(0, 0f, 0f, 0.3f); p.AlzarPie(1, 0.1f, 0f, 0.18f);
                    break;
                }
                case "plantar_cara_cola_en_alto":   // cola parada como estandarte y embestidas cortas rugiendo
                {
                    float a = Mathf.Max(0f, Ola(t, 0.9375f)), k = a * a, pisa = Ola(t, 0.625f);
                    p.Cola += 68f + 10f * Ola(t, 1.875f); p.ColaGiro += 16f * Ola(t, 0.9375f);
                    p.Dz += -0.08f + 0.18f * k; p.Dy += -0.06f; p.Cabeceo += -5f + 11f * k; p.Cuello += -16f + 26f * k; p.Cabeza += -18f + 12f * k;
                    p.Boca += 10f + 34f * k; p.Orejas += 40f; p.CabezaGiro += 24f * pisa;
                    p.AlzarPie(0, 0f, 0.24f * Mathf.Max(0f, pisa), 0.12f * pisa); p.AlzarPie(1, 0f, 0.24f * Mathf.Max(0f, -pisa), -0.12f * pisa);
                    break;
                }
                case "salto_de_caza_en_arco":   // se agazapa, salta en arco y cae de cabeza con las manos juntas
                {
                    float u = Ola(t, 0.625f), aire = Mathf.Max(0f, u), agacha = Mathf.Max(0f, -u), punta = Ola(t, 0.625f, 0.25f) * aire;
                    p.Dy += 0.48f * aire * aire - 0.24f * agacha; p.Dz += 0.12f * punta;
                    p.Cabeceo += -26f * punta; p.Lomo += 22f * aire - 6f * agacha; p.Cuello += 30f * agacha - 14f * punta; p.Cabeza += 18f * aire - 10f * agacha;
                    p.CabezaGiro += 18f * agacha * Ola(t, 1.875f); p.ColaGiro += 40f * agacha * Ola(t, 1.875f); p.Cola += 50f * aire; p.Orejas += -20f * agacha;
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, 0f, (i < 2 ? 0.55f : 0.4f) * aire * aire, (i < 2 ? 0.25f : -0.25f) * aire);
                    break;
                }
                case "revolcarse_en_la_orilla":   // se frota de lomo y flancos para secarse, patas al aire
                {
                    float r = Ola(t, 0.625f), rolido = 70f * r, sube = Mathf.Abs(r);
                    float hf = f.P(0) * (1f - 0.55f * f.P(7)), hr = f.P(1) * (1f - 0.55f * f.P(7)), W = f.P(6), ry = W * 0.55f, U = (f.P(0) + f.P(1)) * 0.5f;
                    float yT = (hf + hr) * 0.5f + ry * 0.35f, abajo = ry * 1.1f + 0.05f * sube, c = Mathf.Cos(rolido * Mathf.Deg2Rad), s = Mathf.Sin(rolido * Mathf.Deg2Rad);
                    p.Alabeo += rolido; p.Dy += (abajo - yT) / U;
                    p.Lomo += 10f * Ola(t, 1.25f);
                    p.Cuello += -14f + 14f * Ola(t, 1.25f); p.CabezaAlabeo += 30f * Ola(t, 0.625f, 0.2f); p.CabezaGiro += 28f * Ola(t, 0.625f, 0.5f); p.Boca += 10f;
                    p.ColaGiro += 30f * Ola(t, 0.625f, 0.35f); p.Cola += 8f;
                    for (int i = 0; i < 4; i++)
                    {
                        float lado = i % 2 == 0 ? -1f : 1f, h = i < 2 ? hf : hr, x = lado * W * 0.36f, y = -ry * 0.35f, z = (i < 2 ? 1f : -1f) * h * (0.6f + 0.15f * Ola(t, 1.25f, i * 0.25f));
                        float px = x * c - y * s, py = Mathf.Max(0.05f, abajo + x * s + y * c - h * 0.35f);
                        p.AlzarPie(i, (px - x) / U, py / U, z / U);
                    }
                    break;
                }
                case "alcanzar_fruta_madura":   // tantea arriba con una mano, muerde y arranca de un tiron hacia abajo
                {
                    float mano = Ola(t, 0.9375f), tiron = Ola(t, 0.625f, 0.4f);
                    p.Cabeceo += -12f + 10f * tiron; p.Dy += 0.05f - 0.05f * tiron;
                    p.Cuello += -18f + 28f * tiron; p.Cabeza += -10f + 26f * tiron; p.CabezaAlabeo += 30f * Ola(t, 0.625f); p.Boca += 16f - 16f * tiron;
                    p.Cola += 12f - 30f * tiron; p.ColaGiro += 36f * Ola(t, 0.625f);
                    p.AlzarPie(0, 0f, 0.55f + 0.25f * mano, 0.75f + 0.12f * Ola(t, 0.9375f, 0.25f));
                    p.AlzarPie(1, 0f, 0.18f, 0.2f);
                    break;
                }
            }
        }
    }
}
