using UnityEngine;

namespace SP.Vida.Fauna
{
    // Desdentados (y pangolin): caparazones con bandas, escamas, hocicos en tubo, colas y garras propias.
    [FamiliaVida("desdentados", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaDesdentados : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, L = f.P(2) * H, W = f.P(6) * H, rabo = f.P(5) * H, seg = rabo / 4f;
            float ry = W * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            float cab = f.P(4) * H, d = cab * 0.62f, hocico = cab * f.Buscar("hocico").NSeguro(0, 0.45f), punta = d * 0.55f + hocico;
            var tronco = c.Hueso("tronco"); var pecho = c.Hueso("pecho"); var cabeza = c.Hueso("cabeza");
            switch (f.Id)
            {
                case "desdentados-01":   // nueve bandas sobre el caparazon y anillos en la cola
                {
                    var cap = f.Buscar("caparazon");
                    float alto = cap.N(0, 1f) * ry * 1.25f, rz = cap.N(1, 1f) * L * 0.72f;
                    for (int i = 0; i < 9; i++)
                    {
                        float z = Mathf.Lerp(rz * 0.45f, -rz * 0.45f, i / 8f), k = Mathf.Sqrt(1f - z * z / (rz * rz)) * 1.05f;
                        c.Elip(tronco, 1, new Vector3(W * 0.66f * k, alto * k, L * 0.014f), new Vector3(0f, ry * 0.35f, z));
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        var h = c.Hueso("cola" + (i + 1)); float r = H * 0.06f * Mathf.Lerp(1.6f, 0.3f, (i + 0.5f) / 4f) * 1.25f;
                        c.Tubo(h, 2, new Vector3(0f, 0f, -seg * 0.35f), new Vector3(0f, 0f, -seg * 0.6f), r, r);
                    }
                    break;
                }
                case "desdentados-02":   // escudo de la cabeza y borde del caparazon
                    c.Lamina(cabeza, 2, d * 0.14f, new Vector3(-d * 0.45f, d * 0.4f, -d * 0.1f), new Vector3(d * 0.45f, d * 0.4f, -d * 0.1f), new Vector3(d * 0.2f, d * 0.15f, punta), new Vector3(-d * 0.2f, d * 0.15f, punta));
                    for (int i = -1; i <= 1; i++)
                        c.Elip(tronco, 1, new Vector3(W * 0.68f, ry * 1.85f, L * 0.025f), new Vector3(0f, ry * 0.35f, i * L * 0.16f));
                    break;
                case "desdentados-03":   // cola de plumero, banda diagonal del hombro y lengua
                {
                    for (int i = 0; i < 4; i++)
                    {
                        var h = c.Hueso("cola" + (i + 1)); float a = H * (0.16f + 0.07f * i), b = H * (0.23f + 0.07f * i);
                        c.Lamina(h, i % 2 == 0 ? 1 : 0, H * 0.09f, new Vector3(0f, H * 0.04f, 0f), new Vector3(0f, a * 0.55f, -seg * 0.5f), new Vector3(0f, b * 0.5f, -seg * 1.15f),
                            new Vector3(0f, -b, -seg * 1.15f), new Vector3(0f, -a, -seg * 0.3f));
                    }
                    for (int s = -1; s <= 1; s += 2)
                        c.Lamina(pecho, 2, W * 0.08f, new Vector3(s * W * 0.56f, -ry * 0.7f, L * 0.22f), new Vector3(s * W * 0.6f, -ry * 0.1f, L * 0.2f), new Vector3(s * W * 0.34f, ry * 0.95f, -L * 0.38f), new Vector3(s * W * 0.5f, ry * 0.1f, -L * 0.18f));
                    var lengua = c.Hueso("lengua", cabeza, new Vector3(0f, -d * 0.16f, punta - H * 0.36f));
                    c.Tubo(lengua, 1, Vector3.zero, new Vector3(0f, -d * 0.02f, H * 0.34f), H * 0.012f, H * 0.008f);
                    break;
                }
                case "desdentados-04":   // chaleco negro y punta de la cola enroscada
                {
                    c.Elip(pecho, 2, new Vector3(W * 0.55f, ry * 1.08f, L * 0.17f), new Vector3(0f, 0f, -L * 0.14f));
                    c.Elip(tronco, 2, new Vector3(W * 0.5f, ry * 1.04f, L * 0.2f));
                    var fin = c.Hueso("cola4"); float r = H * 0.04f;
                    var p0 = new Vector3(0f, 0f, -seg); var p1 = p0 + new Vector3(0f, -seg * 0.55f, -seg * 0.35f); var p2 = p1 + new Vector3(0f, -seg * 0.3f, seg * 0.5f); var p3 = p2 + new Vector3(0f, seg * 0.35f, seg * 0.3f);
                    c.Tubo(fin, 0, p0, p1, r, r * 0.85f); c.Tubo(fin, 0, p1, p2, r * 0.85f, r * 0.7f); c.Tubo(fin, 0, p2, p3, r * 0.7f, r * 0.35f);
                    break;
                }
                case "desdentados-05":   // escamas en tejas: lomo y cola
                {
                    void Escama(Transform h, int color, Vector3 p, Vector3 fuera, float ancho, float largo)
                    {
                        var lado = Vector3.Cross(fuera, Vector3.forward).normalized * ancho;
                        c.Lamina(h, color, ancho * 0.22f, p + lado, p - lado, p + fuera * (largo * 0.45f) + Vector3.back * largo);
                    }
                    for (int fila = 0; fila < 7; fila++)
                        for (int k = 0; k < 7; k++)
                        {
                            float g = Mathf.Lerp(-105f, 105f, (k + (fila % 2) * 0.5f) / 6.5f) * Mathf.Deg2Rad;
                            float z = Mathf.Lerp(L * 0.62f, -L * 0.62f, fila / 6f), e = 1f - 0.25f * Mathf.Abs(fila - 3) / 3f;
                            var fuera = new Vector3(Mathf.Sin(g), Mathf.Cos(g), 0f);
                            Escama(tronco, (fila + k) % 2 == 0 ? 1 : 2, new Vector3(fuera.x * W * 0.5f * e, fuera.y * ry * e, z), fuera, W * 0.13f, L * 0.24f);
                        }
                    for (int i = 0; i < 4; i++)
                    {
                        var h = c.Hueso("cola" + (i + 1)); float r = H * 0.06f * Mathf.Lerp(3.4f, 1.2f, i / 4f);
                        for (int k = -2; k <= 2; k++)
                        {
                            float g = k * 50f * Mathf.Deg2Rad; var fuera = new Vector3(Mathf.Sin(g), Mathf.Cos(g), 0f);
                            Escama(h, (i + k + 2) % 2 == 0 ? 2 : 1, fuera * r * 0.85f + Vector3.back * (seg * 0.2f), fuera, r * 0.65f, seg * 1.05f);
                        }
                    }
                    break;
                }
                case "desdentados-06":   // antifaz, hocico claro y tres garras en gancho por pata
                {
                    c.Elip(cabeza, 1, new Vector3(d * 0.42f, d * 0.4f, d * 0.2f), new Vector3(0f, 0f, d * 0.58f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(cabeza, 2, new Vector3(d * 0.2f, d * 0.09f, d * 0.08f), new Vector3(s * d * 0.27f, d * 0.04f, d * 0.75f), new Vector3(0f, 0f, s * 25f));
                        c.Elip(cabeza, 2, Vector3.one * d * 0.06f, new Vector3(s * d * 0.18f, d * 0.07f, d * 0.82f));
                    }
                    c.Elip(cabeza, 2, new Vector3(d * 0.12f, d * 0.08f, d * 0.08f), new Vector3(0f, -d * 0.12f, d * 0.8f));
                    for (int i = 0; i < 4; i++)
                    {
                        var h = c.Hueso("pata" + i + "_c"); float l3 = f.P(i < 2 ? 0 : 1) * H * 1.18f * 0.17f, u = H * 0.07f;
                        for (int k = -1; k <= 1; k++)
                        {
                            var a = new Vector3(k * u * 0.55f, -l3 + u * 0.5f, u * 0.4f); var b = new Vector3(k * u * 0.8f, -l3 + u * 0.75f, u * 2f); var e = new Vector3(k * u * 0.85f, -l3, u * 2.9f);
                            c.Tubo(h, 2, a, b, u * 0.24f, u * 0.2f); c.Tubo(h, 2, b, e, u * 0.2f, 0f);
                        }
                    }
                    break;
                }
            }
        }

        static float Suave(float t, float periodo) => 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / periodo);

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "salto_de_susto":   // salta recto hacia arriba, dos veces por ciclo
                {
                    float u = Mathf.Repeat(t / 1.6f, 1f);
                    float h = u < 0.55f ? Mathf.Sin(Mathf.PI * u / 0.55f) : 0f, agache = u < 0.55f ? 0f : Mathf.Sin(Mathf.PI * (u - 0.55f) / 0.45f);
                    p.Dy += 1.5f * h - 0.18f * agache; p.Lomo += 24f * h; p.Cabeza += 22f * h; p.Cuello += -18f * h + 16f * agache; p.Cola += -32f * h + 10f * agache; p.Orejas += -28f * h + 30f * agache; p.Boca += 16f * h;
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, 0f, 1.25f * h, (i < 2 ? -0.15f : 0.15f) * h);
                    break;
                }
                case "cerrarse_en_bola":   // mete cabeza, patas y cola bajo la cupula y vuelve a asomar
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1.5f * Suave(t, 3.2f)));
                    p.Dy += -0.34f * k; p.Lomo += 46f * k; p.Cuello += 82f * k; p.Cabeza += 55f * k; p.Cola += -62f * k; p.Orejas += 55f * k;
                    p.CabezaGiro += 30f * (1f - k) * Marchas.Seno(t * 1.25f);
                    p.Desplazar("cabeza", 0f, 0.1f * k, -0.45f * k);
                    for (int i = 0; i < 4; i++) p.Pie[i] += new Vector3((i % 2 == 0 ? 0.15f : -0.15f) * k, 0f, (i < 2 ? -0.55f : 0.55f) * k);
                    break;
                }
                case "lamer_termitero":   // hocico al piso, lengua veloz y las dos garras que rompen el monticulo por turnos
                {
                    float l = 0.5f + 0.5f * Marchas.Seno(t * 1.875f), g = Marchas.Seno(t * 0.9375f), der = Mathf.Max(0f, g), izq = Mathf.Max(0f, -g);
                    p.Cuello += 32f + 5f * g; p.Cabeza += 16f + 6f * Marchas.Seno(t * 1.875f); p.CabezaGiro += 14f * Marchas.Seno(t * 0.9375f + 0.25f);
                    p.Desplazar("lengua", 0f, 0f, 0.5f * l);
                    p.Alabeo += 5f * g; p.Cola += 16f * Marchas.Seno(t * 1.875f + 0.25f); p.ColaGiro += 18f * g;
                    p.AlzarPie(1, 0f, 0.35f * der, 0.5f * der); p.AlzarPie(0, 0f, 0.35f * izq, 0.5f * izq);
                    break;
                }
                case "abrazo_defensivo":   // sube a tripode sobre la cola con los brazos en cruz, cierra el abrazo y baja
                {
                    float H = f.Alto, a = 0.35f * f.P(6) * H * 0.55f, b = f.P(2) * H * 0.5f, U = (f.P(0) + f.P(1)) * 0.5f * H;
                    float k = Suave(t + 0.8f, 3.2f), cierra = Marchas.Seno(t * 1.25f), grados = 66f * k, rad = grados * Mathf.Deg2Rad, s = Mathf.Sin(rad), co = Mathf.Cos(rad);
                    p.Cabeceo += -grados; p.Dy += (b * s + a * (co - 1f)) / U; p.Dz += -(a * s + b * (1f - co)) / U;
                    p.Cuello += 34f * k; p.Cabeza += 22f * k; p.Boca += 20f * k; p.Cola += 0.85f * grados;
                    p.CabezaGiro += 30f * Marchas.Seno(t * 0.9375f); p.Giro += 10f * cierra * k;
                    for (int i = 0; i < 2; i++) p.AlzarPie(i, (i == 0 ? -1f : 1f) * (0.55f + 0.35f * cierra) * k, 1.9f * k, -0.1f * cierra * k);
                    break;
                }
                case "latigazo_escamoso":   // se arquea, esconde la cabeza y barre con la cola
                {
                    float a = Marchas.Seno(t * 1.25f);
                    p.Lomo += 24f; p.Cuello += 40f; p.Cabeza += 30f; p.CabezaGiro += -30f * a; p.Dy += -0.12f;
                    p.ColaGiro += 46f * a; p.Cola += 12f + 8f * Marchas.Seno(t * 2.5f); p.Giro += -13f * a; p.Alabeo += 6f * a;
                    break;
                }
                case "brazada_perezosa":   // alcanza muy lento con un brazo y luego con el otro, girando la cabeza
                {
                    float a = Marchas.Seno(t / 3.2f), der = Mathf.Max(0f, a), izq = Mathf.Max(0f, -a);
                    p.CabezaGiro += 85f * Marchas.Seno(t / 3.2f + 0.25f); p.CabezaAlabeo += 18f * a; p.Alabeo += -10f * a; p.Cuello += -14f; p.Boca += 6f;
                    p.AlzarPie(0, -0.25f * izq, 0.9f * izq, 0.45f * izq); p.AlzarPie(1, 0.25f * der, 0.9f * der, 0.45f * der);
                    break;
                }
            }
        }
    }
}
