using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Lajas y escalones naturales. E: tipo (escalera|espiral|terraza|voladizo|torre|puente|rampa|cumbre|medialuna|sendero)
    [FamiliaMil("laja_escalonada", "rocas")]
    public sealed class Familia_LajaEscalonada : IFamiliaGeo
    {
        // Losa de piedra de contorno irregular, apoyada en b.y. Colisión aparte.
        static void Laja(ConstructorGeo c, string mat, Vector3 b, float rx, float rz, float alto, int clave, Vector3 giro = default)
        {
            var r = c.Azar(clave);
            const int n = 11;
            var k = new float[n];
            for (int j = 0; j < n; j++) k[j] = r.Azar(0.82f, 1.12f);
            float[] ys = { 0f, alto * 0.2f, alto * 0.82f, alto };
            float[] es = { 0.88f, 1f, 0.98f, 0.9f };
            var an = new Vector3[4][];
            for (int i = 0; i < 4; i++)
            {
                an[i] = new Vector3[n];
                for (int j = 0; j < n; j++)
                {
                    float g = j * Mathf.PI * 2f / n;
                    an[i][j] = new Vector3(Mathf.Cos(g) * rx * k[j] * es[i], ys[i], Mathf.Sin(g) * rz * k[j] * es[i]);
                }
            }
            c.Loft(mat, an, b, giro);
        }

        // Pila de lajas delgadas hasta la altura pedida (estratos visibles).
        static void Estratos(ConstructorGeo c, string m1, string m2, Vector3 b, float rx, float rz, float alto, int clave)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(alto / 0.46f));
            var r = c.Azar(clave + 100);
            for (int i = 0; i < n; i++)
            {
                float k = i == n - 1 ? 1.06f : r.Azar(0.86f, 1f);
                Laja(c, (n - 1 - i) % 2 == 0 ? m1 : m2, b + new Vector3(r.Azar(-0.05f, 0.05f) * rx, alto * i / n, r.Azar(-0.05f, 0.05f) * rz), rx * k, rz * k, alto / n * 1.05f, clave + i * 13, new Vector3(0f, r.Azar(-12f, 12f), 0f));
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "escalera"), piedra = c.Mat("m1", "piedra");
            const string osc = "piedra_oscura";
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var r = c.Azar(5);
            void Caja(Vector3 b, float rx, float rz, float alto) { if (c.Colisiones.Count < 3) c.ColisionCaja(b + Vector3.up * alto * 0.5f, new Vector3(rx * 1.6f, alto, rz * 1.6f)); }
            void Bloque(string m, Vector3 b, float rx, float rz, float alto, int clave, Vector3 giro = default) { Laja(c, m, b, rx, rz, alto, clave, giro); Caja(b, rx, rz, alto); }
            void Piedrita(float x, float zz, float s, int clave) => c.Roca(osc, new Vector3(x, s * 0.35f, zz), new Vector3(s, s * 0.7f, s), clave, 0.3f, default, 0.5f, 1);

            switch (tipo)
            {
                case "escalera":
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -a + a * 0.34f + i * a * 0.44f, alto = h * (i + 1) / 4f;
                        var p = new Vector3(x, 0f, r.Azar(-0.08f, 0.08f) * z);
                        Estratos(c, piedra, osc, p, a * 0.36f, z * (1f - i * 0.07f), alto, i + 1);
                        Caja(p, a * 0.36f, z * (1f - i * 0.07f), alto);
                    }
                    Piedrita(-a, z * 0.6f, z * 0.22f, 30);
                    break;
                case "espiral":
                    Laja(c, osc, Vector3.zero, a * 0.28f, z * 0.28f, h, 9);
                    for (int i = 0; i < 6; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 55f) * Vector3.forward;
                        var p = new Vector3(d.x * a * 0.62f, 0f, d.z * z * 0.62f);
                        Estratos(c, piedra, osc, p, a * 0.34f, z * 0.34f, h * (i + 1) / 7f, i + 1);
                    }
                    Laja(c, piedra, new Vector3(0f, h * 0.94f, 0f), a * 0.42f, z * 0.42f, h * 0.1f, 20);
                    c.ColisionCaja(new Vector3(0f, h * 0.3f, 0f), new Vector3(a * 1.5f, h * 0.6f, z * 1.5f));
                    break;
                case "terraza":
                    Bloque(osc, Vector3.zero, a, z, h * 0.32f, 1);
                    Bloque(piedra, new Vector3(-a * 0.18f, h * 0.3f, -z * 0.12f), a * 0.7f, z * 0.72f, h * 0.34f, 2);
                    Bloque(osc, new Vector3(-a * 0.34f, h * 0.62f, -z * 0.22f), a * 0.42f, z * 0.45f, h * 0.38f, 3);
                    Piedrita(a * 0.85f, z * 0.6f, h * 0.2f, 30);
                    Piedrita(a * 0.6f, z * 0.85f, h * 0.13f, 31);
                    break;
                case "voladizo":
                    Laja(c, osc, new Vector3(-a * 0.45f, 0f, 0f), a * 0.4f, z * 0.7f, h * 0.3f, 1);
                    Laja(c, osc, new Vector3(-a * 0.42f, h * 0.28f, 0f), a * 0.3f, z * 0.55f, h * 0.28f, 2);
                    Laja(c, osc, new Vector3(-a * 0.36f, h * 0.54f, 0f), a * 0.34f, z * 0.6f, h * 0.26f, 3);
                    Laja(c, piedra, new Vector3(a * 0.08f, h * 0.78f, 0f), a * 0.92f, z, h * 0.2f, 4);
                    c.ColisionCaja(new Vector3(-a * 0.42f, h * 0.4f, 0f), new Vector3(a * 0.6f, h * 0.8f, z));
                    c.ColisionCaja(new Vector3(a * 0.08f, h * 0.88f, 0f), new Vector3(a * 1.6f, h * 0.2f, z * 1.6f));
                    Piedrita(a * 0.5f, z * 0.3f, h * 0.12f, 30);
                    break;
                case "torre":
                    float y = 0f;
                    for (int i = 0; i < 9; i++)
                    {
                        float k = i == 0 ? 1f : r.Azar(0.55f, 0.82f), alto = h / 9f * (i % 2 == 0 ? 1.2f : 0.8f);
                        Laja(c, i % 2 == 0 ? piedra : osc, new Vector3(r.Azar(-0.12f, 0.12f) * a, y, r.Azar(-0.12f, 0.12f) * z), a * k, z * k, alto * 1.04f, i + 1, new Vector3(0f, i * 40f, 0f));
                        y += alto;
                    }
                    c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(a * 1.3f, h, z * 1.3f));
                    break;
                case "puente":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Laja(c, osc, new Vector3(s * a * 0.68f, 0f, 0f), a * 0.3f, z * 0.85f, h * 0.42f, s + 3);
                        Laja(c, osc, new Vector3(s * a * 0.68f, h * 0.4f, 0f), a * 0.24f, z * 0.7f, h * 0.4f, s + 8);
                        c.ColisionCaja(new Vector3(s * a * 0.68f, h * 0.4f, 0f), new Vector3(a * 0.45f, h * 0.8f, z * 1.3f));
                    }
                    Laja(c, piedra, new Vector3(0f, h * 0.78f, 0f), a, z * 0.75f, h * 0.22f, 2);
                    c.ColisionCaja(new Vector3(0f, h * 0.89f, 0f), new Vector3(a * 1.8f, h * 0.22f, z * 1.2f));
                    Piedrita(a * 0.15f, z * 0.3f, h * 0.14f, 30);
                    break;
                case "rampa":
                    for (int i = 0; i < 4; i++)
                        Laja(c, i % 2 == 0 ? piedra : osc, new Vector3(0f, h * 0.05f + i * h * 0.19f, -z * 0.45f + i * z * 0.3f), a, z * 0.52f, h * 0.12f, i + 1, new Vector3(-Mathf.Atan2(h * 0.7f, z * 1.6f) * 57.3f, 0f, 0f));
                    Laja(c, osc, new Vector3(0f, 0f, z * 0.35f), a * 0.75f, z * 0.4f, h * 0.55f, 9);
                    Laja(c, osc, new Vector3(0f, 0f, -z * 0.1f), a * 0.65f, z * 0.4f, h * 0.28f, 10);
                    c.ColisionCaja(new Vector3(0f, h * 0.42f, 0f), new Vector3(a * 1.6f, h * 0.2f, z * 1.9f), new Vector3(-Mathf.Atan2(h * 0.7f, z * 1.6f) * 57.3f, 0f, 0f));
                    break;
                case "cumbre": // pirámide escalonada por los dos lados
                    for (int i = 0; i < 5; i++)
                    {
                        float k = 1f - i * 0.17f;
                        Bloque(i % 2 == 0 ? osc : piedra, new Vector3(0f, h * i / 5f, 0f), a * k, z * (1f - i * 0.11f), h / 5f * 1.06f, i + 1);
                    }
                    break;
                case "medialuna":
                    for (int i = 0; i < 7; i++)
                    {
                        float g = Mathf.PI * i / 6f, alto = h * (0.3f + 0.7f * Mathf.Sin(g * 0.5f + 0.15f));
                        var p = new Vector3(Mathf.Cos(g) * a * 0.78f, 0f, Mathf.Sin(g) * z * 1.4f - z * 0.7f);
                        Estratos(c, piedra, osc, p, a * 0.24f, z * 0.4f, alto, i + 1);
                        if (i % 3 == 0) Caja(p, a * 0.25f, z * 0.4f, alto);
                    }
                    break;
                default: // sendero de pasaderas
                    for (int i = 0; i < 6; i++)
                    {
                        float t = i / 5f;
                        var p = new Vector3(Mathf.Lerp(-a, a, t) * 0.85f, 0f, Mathf.Sin(t * 6f) * z * 0.55f);
                        Laja(c, i % 2 == 0 ? piedra : osc, p, a * 0.14f, z * 0.38f, h * r.Azar(0.6f, 1f), i + 1);
                        if (i % 2 == 0) Piedrita(p.x + a * 0.1f, p.z - z * 0.35f, h * 0.4f, 30 + i);
                    }
                    c.ColisionCaja(new Vector3(0f, h * 0.3f, 0f), new Vector3(a * 1.8f, h * 0.6f, z));
                    break;
            }
        }
    }
}
