using UnityEngine;

namespace SP.Vida.Fauna
{
    // Equidos: cabeza inclinada, quijada, crines y colas de pelo; cada especie suma su pieza propia y un gesto real.
    [FamiliaVida("equidos", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaEquidos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, L = f.P(2) * H, cuello = f.P(3) * H, cab = f.P(4) * H, rabo = f.P(5) * H, W = f.P(6) * H;
            float d = cab * 0.62f, ry = W * 0.55f;
            float r0 = Mathf.Min(ry * 0.72f, Mathf.Max(cab * 0.34f, ry * 0.4f)) * f.Buscar("cuellogrueso").NSeguro(0, 1f);
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza");
            var c1 = c.Hueso("cuello1"); var c2 = c.Hueso("cuello2");

            // la cara de un equido cae en diagonal; las orejas quedan derechas
            cabeza.localRotation *= Quaternion.Euler(32f, 0f, 0f);
            c.Hueso("orejaI").localRotation *= Quaternion.Euler(-26f, 0f, 0f);
            c.Hueso("orejaD").localRotation *= Quaternion.Euler(-26f, 0f, 0f);
            c.Elip(cabeza, 0, new Vector3(d * 0.36f, d * 0.5f, d * 0.46f), new Vector3(0f, -d * 0.22f, d * 0.22f));   // quijada

            switch (f.Id)
            {
                case "equidos-01":   // crin volando hacia un lado y cola de plumero
                    c.Lamina(c1, 2, r0 * 0.2f, new Vector3(r0 * 0.5f, r0 * 1.1f, 0f), new Vector3(r0 * 0.5f, r0 * 1.1f, cuello * 0.55f), new Vector3(r0 * 1.6f, -r0 * 0.2f, cuello * 0.2f), new Vector3(r0 * 1.5f, r0 * 0.1f, -cuello * 0.12f));
                    Cola(c, rabo, H * 0.05f, H * 0.075f, 2);
                    break;
                case "equidos-02":   // "plumas": pelo largo que acampana sobre los cascos
                    for (int i = 0; i < 4; i++)
                    {
                        float h = f.P(i < 2 ? 0 : 1) * H, l3 = h * 1.18f * 0.17f;
                        c.Tubo(c.Hueso("pata" + i + "_c"), 1, new Vector3(0f, -l3 * 0.05f, 0f), new Vector3(0f, -l3 * 0.68f, 0f), H * 0.048f, H * 0.095f);
                    }
                    Cola(c, rabo, H * 0.06f, H * 0.04f, 2);
                    break;
                case "equidos-03":   // melena espesa a los dos lados, flequillo y cola hasta el piso
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(c1, 2, new Vector3(r0 * 0.4f, r0 * 1.15f, cuello * 0.42f), new Vector3(s * r0 * 0.75f, r0 * 0.25f, cuello * 0.28f));
                        c.Elip(c2, 2, new Vector3(r0 * 0.35f, r0 * 1.0f, cuello * 0.38f), new Vector3(s * r0 * 0.6f, r0 * 0.25f, cuello * 0.22f));
                    }
                    c.Elip(cabeza, 2, new Vector3(d * 0.34f, d * 0.2f, d * 0.3f), new Vector3(0f, d * 0.4f, d * 0.42f));
                    Cola(c, rabo, H * 0.085f, H * 0.11f, 2);
                    break;
                case "equidos-04":   // cruz oscura sobre el lomo y ojos con anillo claro
                    c.Elip(tronco, 2, new Vector3(W * 0.06f, ry * 0.12f, L * 0.55f), new Vector3(0f, ry * 0.98f, 0f));
                    c.Elip(tronco, 2, new Vector3(W * 0.55f, ry * 1.04f, L * 0.035f), new Vector3(0f, 0f, L * 0.27f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 1, Vector3.one * d * 0.13f, new Vector3(s * d * 0.28f, d * 0.12f, d * 0.52f));
                    break;
                case "equidos-05":   // rayas: tronco, cuello, patas y cara
                    for (int i = 0; i < 7; i++)
                    {
                        float z = L * (0.52f - i * 0.17f);
                        c.Elip(tronco, 2, new Vector3(W * 0.55f, ry * 1.08f, L * 0.035f), new Vector3(0f, 0f, z), new Vector3(i > 3 ? -14f : 6f, 0f, 0f));
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        float z = cuello * (0.12f + 0.16f * i);
                        c.Tubo(c1, 2, new Vector3(0f, 0f, z), new Vector3(0f, 0f, z + cuello * 0.06f), r0 * 1.04f, r0 * 1.02f);
                        c.Tubo(c2, 2, new Vector3(0f, 0f, z), new Vector3(0f, 0f, z + cuello * 0.06f), r0 * 0.88f, r0 * 0.84f);
                    }
                    float gp = Mathf.Max(W * 0.17f, H * 0.035f);
                    for (int i = 0; i < 4; i++)
                    {
                        float l1 = f.P(i < 2 ? 0 : 1) * H * 1.18f * 0.415f;
                        var b = c.Hueso("pata" + i + "_b");
                        for (int k = 0; k < 3; k++)
                        {
                            float y = -l1 * (0.15f + 0.28f * k), r = Mathf.Lerp(gp * 0.8f, gp * 0.55f, -y / l1) * 1.12f;
                            c.Tubo(b, 2, new Vector3(0f, y, 0f), new Vector3(0f, y - l1 * 0.1f, 0f), r, r);
                        }
                    }
                    c.Elip(cabeza, 2, new Vector3(d * 0.06f, d * 0.08f, d * 0.55f), new Vector3(0f, d * 0.4f, d * 0.35f));
                    break;
                case "equidos-06":   // cola con penacho largo y oscuro solo en la mitad baja
                    for (int i = 3; i <= 4; i++)
                        c.Elip(c.Hueso("cola" + i), 2, new Vector3(H * 0.045f, H * 0.06f, rabo * 0.17f), new Vector3(0f, -H * 0.02f, -rabo * 0.13f));
                    break;
                case "equidos-07":   // aparejo de carga: alforjas, rollo de manta y cinchas
                    for (int s = -1; s <= 1; s += 2)
                        c.Caja(tronco, 1, new Vector3(W * 0.42f, ry * 1.25f, L * 0.46f), new Vector3(s * W * 0.68f, ry * 0.3f, -L * 0.03f), new Vector3(0f, 0f, s * 8f));
                    c.Caja(tronco, 2, new Vector3(W * 1.1f, ry * 0.3f, L * 0.5f), new Vector3(0f, ry * 1.05f, -L * 0.03f));
                    c.Tubo(tronco, 1, new Vector3(-W * 0.75f, ry * 1.55f, -L * 0.03f), new Vector3(W * 0.75f, ry * 1.55f, -L * 0.03f), ry * 0.45f, ry * 0.45f);
                    c.Elip(tronco, 2, new Vector3(W * 0.55f, ry * 1.07f, L * 0.05f), new Vector3(0f, 0f, L * 0.24f));
                    Cola(c, rabo, H * 0.025f, H * 0.045f, 2);
                    break;
            }
        }

        // Mechones de cerda colgando de los ultimos tramos de la cola.
        static void Cola(CuerpoAnimal c, float rabo, float grosor, float punta, int color)
        {
            float seg = rabo / 4f;
            for (int i = 2; i <= 4; i++)
            {
                float t = Mathf.Lerp(grosor, punta, (i - 2) / 2f);
                c.Elip(c.Hueso("cola" + i), color, new Vector3(t * 0.7f, t, seg * 0.85f), new Vector3(0f, -t * 0.4f, -seg * 0.6f));
            }
        }

        // al galope van un poco mas agachados: la pata no llega a estirarse del todo y la rodilla no pega saltos
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == Clips.Correr) p.Dy -= 0.05f;
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "piafar_en_alto":   // trote en el lugar por diagonales, cuello engallado y cola en bandera
                {
                    float a = Marchas.Seno(t * 1.25f), u = Mathf.Max(0f, a), v = Mathf.Max(0f, -a);
                    p.AlzarPie(0, 0f, 0.3f * u * u, 0.06f * u); p.AlzarPie(3, 0f, 0.14f * u * u, 0.05f * u);
                    p.AlzarPie(1, 0f, 0.3f * v * v, 0.06f * v); p.AlzarPie(2, 0f, 0.14f * v * v, 0.05f * v);
                    p.Dy += 0.03f * a * a - 0.02f; p.Cuello += -14f; p.Cabeza += 20f + 6f * Marchas.Seno(t * 2.5f);
                    p.Cola += 24f + 10f * a; p.ColaOnda += 16f; p.ColaFase = t * 1.25f; break;
                }
                case "pisotear_con_fuerza":   // levanta una mano despacio y la clava contra el piso, cabeceando
                {
                    float fase = Mathf.Repeat(t / 1.6f, 1f);
                    float k = fase < 0.7f ? Mathf.SmoothStep(0f, 1f, fase / 0.7f) : Mathf.SmoothStep(1f, 0f, (fase - 0.7f) / 0.3f);
                    p.AlzarPie(0, 0f, 0.55f * k, 0.22f * k);
                    p.Cuello += -20f * k + 14f; p.Cabeza += 18f * k - 6f; p.Cabeceo += -4f * k; p.Cola += 12f * k; p.Orejas += 30f * (1f - k); break;
                }
                case "revolcarse_en_pasto":   // se vuelca de costado y se refriega con las patas en el aire
                {
                    float k = Mathf.SmoothStep(0f, 1f, 1.6f * (0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f)));
                    float a = Marchas.Seno(t * 1.25f), rol = k * (50f + 12f * a);
                    p.Alabeo += rol; p.Dy += -0.42f * k; p.Cuello += 18f * k; p.CuelloGiro += 16f * a * k; p.Cabeza += 14f * k; p.Cola += 20f * k;
                    // los pies acompañan el vuelco (la cadera queda a ~1.2 patas del piso) y pedalean encogidos
                    float c = Mathf.Cos(rol * Mathf.Deg2Rad), sen = Mathf.Sin(rol * Mathf.Deg2Rad);
                    for (int i = 0; i < 4; i++)
                    {
                        float x = i % 2 == 0 ? -0.42f : 0.42f, ciclo = Marchas.Seno(t * 1.25f + i * 0.27f);
                        float y = -1.22f * (1f - k * (0.28f + 0.08f * ciclo));
                        p.AlzarPie(i, x * c - y * sen - x, x * sen + y * c + 1.22f - 0.42f * k, 0.15f * ciclo * k);
                        if (k > 0.02f) p.Apoyado[i] = false;
                    }
                    break;
                }
                case "rebuznar":   // cuello estirado hacia adelante, boca que abre y cierra (i-a) y orejas atras
                {
                    float k = Mathf.SmoothStep(0f, 1f, 2f * (0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f)));
                    float a = Marchas.Seno(t * 1.25f);
                    p.Cuello += -6f * k + 9f * a * k; p.Cabeza += -48f * k - 8f * a * k; p.Boca += k * (30f + 18f * a); p.Orejas += 55f * k;
                    p.Lomo += -5f * k * a; p.Cola += k * (22f + 12f * a); break;
                }
                case "cocear_con_las_dos":   // hunde el pecho y tira las dos patas traseras hacia atras
                {
                    float s = Mathf.Max(0f, Marchas.Seno(t / 1.6f)); float k = s * s;
                    p.Cabeceo += 24f * k; p.Dy += 0.14f * k; p.Dz += 0.08f * k; p.Cuello += 30f * k; p.Cabeza += -10f * k; p.CabezaGiro += 28f * k;
                    p.AlzarPie(2, 0f, 0.8f * k, -0.7f * k); p.AlzarPie(3, 0f, 0.8f * k, -0.7f * k);
                    p.Cola += 45f * k; p.Orejas += 40f * k; p.Boca += 18f * k; break;
                }
                case "arrear_serpenteando":   // semental: cabeza a ras del piso barriendo de lado a lado, orejas pegadas
                {
                    float a = Marchas.Seno(t * 0.9375f);
                    p.Cuello += 40f; p.Cabeza += -34f; p.CuelloGiro += 42f * a; p.CabezaGiro += 18f * Marchas.Seno(t * 0.9375f - 0.2f);
                    p.CabezaAlabeo += 16f * a; p.Orejas += 65f; p.Giro += 6f * a; p.Dy += -0.05f; p.Dx += 0.07f * a;
                    p.ColaGiro += 25f * Marchas.Seno(t * 0.9375f + 0.5f); p.Cola += 18f; break;
                }
                case "espantar_tabanos":   // latigazos de cola, orejas sueltas, mira el ijar y patea con una trasera
                {
                    float a = Marchas.Seno(t * 1.25f), m = Mathf.Max(0f, Marchas.Seno(t / 1.6f + 0.25f));
                    p.ColaGiro += 55f * a; p.Cola += 25f + 12f * Marchas.Seno(t * 1.875f);
                    p.CuelloGiro += 55f * m; p.CabezaGiro += 25f * m; p.Cuello += 10f * m;
                    p.Girar("orejaI", 28f * Marchas.Seno(t * 1.5625f)); p.Girar("orejaD", 28f * Marchas.Seno(t * 1.5625f + 0.5f));
                    float z = Mathf.Max(0f, Marchas.Seno(t * 0.625f + 0.5f));
                    p.AlzarPie(3, 0f, 0.3f * z * z, 0.2f * z * z); break;
                }
            }
        }
    }
}
