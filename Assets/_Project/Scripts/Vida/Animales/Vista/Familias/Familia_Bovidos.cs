using UnityEngine;

namespace SP.Vida.Fauna
{
    // Bovidos: cada especie se reconoce por su cornamenta y una pieza propia (ubre, morrillo, casco, joroba, barba, falda).
    [FamiliaVida("bovidos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaBovidos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho"); var cadera = c.Hueso("cadera");
            var cuello = c.Hueso("cuello1");
            float H = f.Alto, d = f.P(4) * H * 0.62f, w = f.P(6) * H, l = f.P(2) * H;
            float ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            var cuernos = c.Hueso("cuernos", cabeza, new Vector3(0f, d * 0.34f, 0f));

            // Cuerno par: puntos en unidades de d (x hacia afuera) y radio en la base.
            void Cuerno(float radio, params Vector3[] p)
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i + 1 < p.Length; i++)
                    {
                        float r0 = radio * d * (1f - 0.75f * i / (p.Length - 1));
                        float r1 = i + 2 == p.Length ? 0f : radio * d * (1f - 0.75f * (i + 1) / (p.Length - 1));
                        c.Tubo(cuernos, 2, new Vector3(s * p[i].x, p[i].y, p[i].z) * d, new Vector3(s * p[i + 1].x, p[i + 1].y, p[i + 1].z) * d, r0, r1);
                    }
            }
            Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            // hocico ancho de bovino
            float boca = d * 0.55f + f.P(4) * H * f.Buscar("hocico").NSeguro(0, 0.45f);
            float gh = d * f.Buscar("hocico").NSeguro(1, 0.4f);
            c.Elip(cabeza, 1, new Vector3(gh * 0.95f, gh * 0.7f, gh * 0.6f), new Vector3(0f, -d * 0.17f, boca - gh * 0.15f));

            switch (f.Id)
            {
                case "bovidos-01":   // ubre, manchas y cuernos romos
                    Cuerno(0.1f, V(0.25f, 0f, 0f), V(0.55f, 0.18f, 0f), V(0.6f, 0.34f, 0.08f));
                    c.Elip(tronco, 0, V(w * 0.5f, ry * 0.95f, l * 0.45f), V(0f, 0f, 0f));   // barril: el tronco era un tubo fino y la mancha del lomo flotaba
                    c.Elip(cadera, 2, V(w * 0.3f, ry * 0.55f, l * 0.18f), V(0f, -ry * 0.95f, l * 0.14f));
                    for (int i = -1; i <= 1; i += 2)
                        for (int k = 0; k <= 1; k++)
                            c.Tubo(cadera, 2, V(i * w * 0.13f, -ry * 1.3f, l * (0.08f + 0.13f * k)), V(i * w * 0.15f, -ry * 1.75f, l * (0.08f + 0.13f * k)), w * 0.045f, w * 0.03f);
                    c.Elip(pecho, 1, V(w * 0.14f, ry * 0.55f, l * 0.16f), V(w * 0.46f, ry * 0.15f, -l * 0.08f));
                    c.Elip(cadera, 1, V(w * 0.14f, ry * 0.65f, l * 0.2f), V(-w * 0.42f, ry * 0.2f, l * 0.06f));
                    c.Elip(tronco, 1, V(w * 0.3f, ry * 0.18f, l * 0.15f), V(-w * 0.08f, ry * 0.92f, l * 0.08f));
                    c.Elip(cadera, 1, V(w * 0.12f, ry * 0.4f, l * 0.11f), V(w * 0.44f, ry * 0.35f, -l * 0.02f));
                    break;
                case "bovidos-02":   // morrillo y pitones al frente
                    Cuerno(0.14f, V(0.3f, 0f, 0f), V(0.85f, 0.05f, 0.05f), V(1.1f, 0.35f, 0.4f), V(1.0f, 0.65f, 0.8f));
                    c.Elip(pecho, 0, V(w * 0.34f, ry * 0.75f, l * 0.26f), V(0f, ry * 0.75f, l * 0.02f));
                    break;
                case "bovidos-03":   // casco: dos placas que caen y suben en gancho
                    Cuerno(0.3f, V(0.08f, 0.08f, 0.1f), V(0.6f, 0.05f, 0f), V(1.05f, -0.45f, -0.1f), V(1.45f, -0.35f, -0.1f), V(1.6f, 0.25f, -0.05f));
                    c.Elip(cuernos, 2, V(d * 0.42f, d * 0.2f, d * 0.3f), V(0f, d * 0.08f, d * 0.1f));
                    break;
                case "bovidos-04":   // media luna larga hacia atras, casi horizontal
                    Cuerno(0.2f, V(0.28f, 0f, 0f), V(1.15f, 0.12f, -0.25f), V(1.85f, 0.25f, -0.85f), V(1.95f, 0.45f, -1.6f), V(1.5f, 0.6f, -2.15f));
                    break;
                case "bovidos-05":   // joroba, lana de la cabeza, barba y polainas
                    Cuerno(0.13f, V(0.36f, -0.05f, 0f), V(0.65f, 0.08f, 0f), V(0.68f, 0.45f, 0.05f));
                    c.Elip(pecho, 1, V(w * 0.5f, ry * 1.15f, l * 0.36f), V(0f, ry * 0.8f, -l * 0.04f));
                    c.Elip(cabeza, 1, V(d * 0.62f, d * 0.55f, d * 0.55f), V(0f, d * 0.2f, d * 0.05f));
                    c.Lamina(cabeza, 2, d * 0.3f, V(0f, -d * 0.35f, d * 0.85f), V(0f, -d * 1.45f, d * 0.45f), V(0f, -d * 1.0f, -d * 0.1f), V(0f, -d * 0.3f, 0f));
                    for (int i = 0; i < 2; i++) c.Tubo(c.Hueso("pata" + i + "_a"), 1, V(0f, H * 0.04f, 0f), V(0f, -H * 0.24f, 0f), H * 0.12f, H * 0.085f);
                    break;
                case "bovidos-06":   // falda de pelo y cuernos altos abiertos
                    Cuerno(0.14f, V(0.28f, 0f, 0f), V(0.95f, 0.2f, 0f), V(1.2f, 0.8f, 0.15f), V(0.95f, 1.35f, 0.05f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Lamina(tronco, 0, w * 0.1f, V(s * w * 0.46f, ry * 0.2f, l * 0.55f), V(s * w * 0.6f, -H * 0.35f, l * 0.5f),
                            V(s * w * 0.6f, -H * 0.35f, -l * 0.55f), V(s * w * 0.44f, ry * 0.2f, -l * 0.58f));
                    c.Lamina(tronco, 0, w * 0.1f, V(-w * 0.55f, 0f, l * 0.56f), V(w * 0.55f, 0f, l * 0.56f), V(w * 0.45f, -H * 0.33f, l * 0.6f), V(-w * 0.45f, -H * 0.33f, l * 0.6f));
                    c.Elip(pecho, 0, V(w * 0.42f, ry * 0.6f, l * 0.2f), V(0f, ry * 0.7f, -l * 0.02f));
                    break;
                case "bovidos-07":   // cornamenta descomunal
                    Cuerno(0.34f, V(0.25f, 0f, 0f), V(1.2f, 0.35f, -0.1f), V(2.0f, 1.15f, -0.15f), V(2.3f, 2.2f, -0.1f), V(2.0f, 3.1f, 0.05f));
                    break;
                case "bovidos-08":   // joroba alta, cuernos cortos hacia atras
                    Cuerno(0.13f, V(0.25f, 0f, 0f), V(0.5f, 0.35f, -0.1f), V(0.55f, 0.75f, -0.3f));
                    c.Elip(pecho, 0, V(w * 0.28f, ry * 0.9f, l * 0.17f), V(0f, ry * 1.1f, -l * 0.05f), V(-18f, 0f, 0f));
                    c.Lamina(pecho, 1, w * 0.08f, V(0f, -ry * 0.6f, l * 0.2f), V(0f, -ry * 1.55f, l * 0.05f), V(0f, -ry * 0.8f, -l * 0.3f));
                    break;
            }
        }

        // Los pesados y de patas cortas cabecean menos al atacar: las patas traseras no llegan al piso.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == SP.Vida.Clips.Atacar && (f.Id == "bovidos-03" || f.Id == "bovidos-04" || f.Id == "bovidos-06")) { p.Cabeceo *= 0.2f; p.Dy *= 0.6f; }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            const float F = 1f / 3.2f;   // un ciclo por bucle de 3,2 s
            switch (clip)
            {
                case "rumiar_bolo":   // mandibula en circulo, orejas y cola espantando moscas
                {
                    float a = t * F * 4f;
                    p.Boca += 12f + 10f * Marchas.Seno(a); p.Girar("mandibula", 0f, 18f * Marchas.Seno(a + 0.25f));
                    p.Cabeza += 5f * Marchas.Seno(a); p.CabezaAlabeo += 7f * Marchas.Seno(a + 0.25f);
                    p.Cuello += -6f + 9f * Marchas.Seno(t * F);
                    p.ColaGiro += 40f * Marchas.Seno(t * F * 2f); p.Cola += 16f * Mathf.Abs(Marchas.Seno(t * F * 2f));
                    p.Girar("orejaI", 0f, 0f, 30f * Mathf.Max(0f, Marchas.Seno(t * F * 3f))); p.Girar("orejaD", 0f, 0f, -30f * Mathf.Max(0f, Marchas.Seno(t * F * 3f + 0.5f)));
                    break;
                }
                case "piafar_arena":   // cabeza gacha y una mano raspando hacia atras
                {
                    float a = t * F * 4f, s = Marchas.Seno(a), alza = Mathf.Max(0f, Marchas.Seno(a + 0.25f));
                    p.Cuello += 34f; p.Cabeza += 6f + 5f * s; p.CabezaGiro += 9f * Marchas.Seno(t * F);
                    p.Cabeceo += 5f; p.Dz += -0.04f * s; p.Cola += 45f + 22f * Marchas.Seno(t * F * 2f); p.ColaGiro += 25f * Marchas.Seno(t * F * 3f);
                    p.Orejas += 25f;
                    p.AlzarPie(1, 0f, 0.28f * alza * alza, 0.1f + 0.3f * s);
                    break;
                }
                case "ventear_con_hocico_alto":   // hocico arriba, mira a un lado y a otro, orejas en abanico
                {
                    float barrido = Marchas.Seno(t * F);
                    p.Cuello += -36f; p.Cabeza += -30f + 7f * Marchas.Seno(t * F * 5f); p.CuelloGiro += 38f * barrido; p.CabezaGiro += 14f * barrido;
                    p.Boca += 8f * Mathf.Max(0f, Marchas.Seno(t * F * 5f)); p.Dz += 0.05f;
                    p.Girar("orejaI", 0f, 24f * Marchas.Seno(t * F * 3f), 0f); p.Girar("orejaD", 0f, -24f * Marchas.Seno(t * F * 3f), 0f);
                    p.Cola += 14f + 10f * Marchas.Seno(t * F * 2f);
                    break;
                }
                case "revolcarse_en_barro":   // se hunde y rola de un flanco al otro
                {
                    float a = t * F * 2f, s = Marchas.Seno(a);
                    p.Dy += -0.34f - 0.04f * Marchas.Seno(a * 2f); p.Alabeo += 14f * s; p.Dx += 0.12f * s;
                    p.Cuello += 12f; p.CabezaAlabeo += -20f * Marchas.Seno(a - 0.15f); p.Cabeza += -14f;
                    p.ColaGiro += 45f * Marchas.Seno(a + 0.3f); p.Cola += 20f; p.Boca += 8f; p.Orejas += 15f * s;
                    break;
                }
                case "sacudir_la_barba":   // cabezazo lateral rapido que sacude la lana
                {
                    float s = Marchas.Seno(t * F * 5f), env = 0.55f - 0.45f * Mathf.Cos(t * F * Mathf.PI * 2f);
                    p.Cuello += 16f; p.CabezaGiro += 32f * s * env; p.CabezaAlabeo += 24f * Marchas.Seno(t * F * 5f + 0.25f) * env;
                    p.Alabeo += 5f * Marchas.Seno(t * F * 5f - 0.2f) * env; p.Giro += 6f * s * env;
                    p.Boca += 14f * env; p.Cola += 55f * env; p.Orejas += 20f * s;
                    break;
                }
                case "hozar_bajo_la_nieve":   // hocico al suelo barriendo con todo el cuello
                {
                    float s = Marchas.Seno(t * F * 2f);
                    p.Cuello += 48f + 6f * Marchas.Seno(t * F * 4f); p.Cabeza += -8f; p.CuelloGiro += 46f * s; p.CabezaGiro += 18f * Marchas.Seno(t * F * 2f + 0.2f);
                    p.Giro += -5f * s; p.Dz += 0.07f * Marchas.Seno(t * F); p.Boca += 9f + 7f * Marchas.Seno(t * F * 6f);
                    p.ColaGiro += 18f * Marchas.Seno(t * F * 2f - 0.25f);
                    break;
                }
                case "mecer_la_cornamenta":   // balanceo lento de la cabeza y el peso
                {
                    float s = Marchas.Seno(t * F);
                    p.Cuello += -10f + 10f * Marchas.Seno(t * F * 2f); p.CabezaAlabeo += 34f * s; p.CuelloGiro += -20f * Marchas.Seno(t * F + 0.25f);
                    p.Girar("cuello1", 0f, 0f, 12f * s); p.Dx += 0.09f * s; p.Alabeo += -3f * s;
                    p.Cola += 8f; p.ColaGiro += 30f * Marchas.Seno(t * F * 3f); p.Orejas += 22f * Marchas.Seno(t * F * 4f);
                    break;
                }
                case "lamerse_el_costado":   // cuello doblado hacia atras, lengüetazos
                {
                    float k = Mathf.SmoothStep(0f, 1f, 1.6f * (0.5f - 0.5f * Mathf.Cos(t * F * Mathf.PI * 2f))), s = Marchas.Seno(t * F * 4f);
                    p.CuelloGiro += 112f * k; p.CabezaGiro += 48f * k; p.Cuello += 14f * k + 7f * s * k; p.Cabeza += 16f * k + 14f * s * k;
                    p.Boca += 20f * k * Mathf.Max(0f, -s); p.Giro += -8f * k; p.ColaGiro += -40f * k; p.Cola += 12f * k;
                    p.Girar("orejaI", 20f * k * s); p.Girar("orejaD", 20f * k * s);
                    break;
                }
            }
        }
    }
}
