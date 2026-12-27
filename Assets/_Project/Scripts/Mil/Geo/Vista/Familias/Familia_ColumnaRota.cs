using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Columnas partidas y capiteles. E: tipo (fuste|tambores|capitel|trio|dintel|pilar|tumbada|jonico|hilera|apilada)
    [FamiliaMil("columna_rota", "ruinas")]
    public sealed class Familia_ColumnaRota : IFamiliaGeo
    {
        ConstructorGeo c;
        System.Random r;
        string p, o;

        public void Armar(FichaGeo f, ConstructorGeo con, int lod)
        {
            c = con; r = c.Azar(2);
            p = c.Mat("m1", "piedra"); o = c.Mat("m2", "piedra_oscura");
            string tipo = f.S("tipo", "fuste");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;

            if (tipo == "fuste")
            {
                float rad = w * 0.28f;
                Base(Vector3.zero, rad);
                Fuste(Vector3.up * rad * 0.7f, rad, h - rad * 0.7f, rad * 0.9f);
                Trozos(Vector3.zero, w * 0.55f, d * 0.55f, 7, rad * 0.55f);
                c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), rad, h);
            }
            else if (tipo == "tambores")
            {
                float rad = h * 0.22f;
                Base(new Vector3(-w * 0.36f, 0f, 0f), rad);
                Fuste(new Vector3(-w * 0.36f, rad * 0.7f, 0f), rad, h - rad * 0.7f, rad * 0.6f);
                for (int i = 0; i < 4; i++)
                {
                    float x = -w * 0.36f + rad * 2.1f + i * rad * 1.55f;
                    Tambor(new Vector3(x, rad * (i == 3 ? 1.12f : 1.03f), r.Azar(-0.3f, 0.3f) * rad * 2f), rad, rad * 1.3f, new Vector3(i == 3 ? 24f : 0f, r.Azar(-25f, 25f), i == 3 ? 62f : 90f));
                }
                Trozos(Vector3.zero, w * 0.45f, d * 0.5f, 5, rad * 0.45f);
            }
            else if (tipo == "capitel")
            {
                // capitel dorico volcado sobre su cornisa
                float s = w * 0.62f;
                c.Caja(p, new Vector3(-w * 0.1f, s * 0.14f, 0f), new Vector3(s, s * 0.28f, s), 0.04f);
                c.Revolucion(p, new Vector3(-w * 0.1f, s * 0.27f, 0f), new[] { new Vector2(0.01f, 0f), new Vector2(s * 0.49f, 0f), new Vector2(s * 0.44f, s * 0.14f), new Vector2(s * 0.34f, s * 0.24f), new Vector2(s * 0.32f, s * 0.3f), new Vector2(s * 0.34f, s * 0.33f), new Vector2(0.01f, s * 0.33f) }, default, 18);
                Fuste(new Vector3(-w * 0.1f, s * 0.58f, 0f), s * 0.3f, s * 0.36f, s * 0.22f);
                Tambor(new Vector3(w * 0.36f, s * 0.34f, d * 0.22f), s * 0.28f, s * 0.3f, new Vector3(12f, 30f, 72f));
                Trozos(Vector3.zero, w * 0.5f, d * 0.5f, 8, s * 0.18f);
            }
            else if (tipo == "trio")
            {
                float rad = w * 0.085f;
                c.Caja(o, new Vector3(0f, 0.15f, 0f), new Vector3(w, 0.3f, d), 0.05f);
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * w * 0.33f, alto = h * (i == 0 ? 1f : i == 1 ? 0.42f : 0.7f);
                    using (c.Grupo(new Vector3(x, 0.28f, (i == 1 ? 0.18f : -0.1f) * d)))
                    {
                        Base(Vector3.zero, rad);
                        Fuste(Vector3.up * rad * 0.7f, rad, alto - rad, rad * 1.1f);
                    }
                    c.ColisionCapsula(new Vector3(x, h * 0.3f, 0f), rad, h * 0.6f);
                }
                Trozos(Vector3.up * 0.28f, w * 0.45f, d * 0.4f, 5, rad * 0.7f);
            }
            else if (tipo == "dintel")
            {
                float rad = h * 0.075f, x = w * 0.5f - rad * 1.6f;
                for (int s = -1; s <= 1; s += 2)
                {
                    Base(new Vector3(s * x, 0f, 0f), rad);
                    Liso(new Vector3(s * x, rad * 0.7f, 0f), rad, h * 0.82f - rad * 0.7f);
                    Capitel(new Vector3(s * x, h * 0.82f, 0f), rad);
                    c.ColisionCapsula(new Vector3(s * x, h * 0.45f, 0f), rad * 1.2f, h * 0.9f);
                }
                float y = h * 0.82f + rad * 0.95f;
                c.Extrusion(p, new Vector3(0f, y, 0f), new[] { new Vector2(-w * 0.5f, 0f), new Vector2(w * 0.5f, 0f), new Vector2(w * 0.5f, rad * 1.5f), new Vector2(w * 0.16f, rad * 1.5f), new Vector2(w * 0.08f, rad * 0.8f), new Vector2(-w * 0.04f, rad * 2f), new Vector2(-w * 0.5f, rad * 2f) }, rad * 2.2f);
                c.Caja(o, new Vector3(-w * 0.2f, y + rad * 2.3f, 0f), new Vector3(w * 0.52f, rad * 0.7f, rad * 2.7f), 0.04f);
                Trozos(Vector3.zero, w * 0.3f, d * 0.55f, 8, rad * 0.9f);
            }
            else if (tipo == "pilar")
            {
                float s = w * 0.45f;
                c.Caja(o, new Vector3(0f, 0.18f, 0f), new Vector3(s * 1.6f, 0.36f, s * 1.6f), 0.05f);
                c.Caja(p, new Vector3(0f, 0.46f, 0f), new Vector3(s * 1.3f, 0.22f, s * 1.3f), 0.05f);
                float y = 0.56f, bloque = (h - 0.56f) / 4f;
                for (int i = 0; i < 3; i++)
                    c.Caja(p, new Vector3(r.Azar(-0.04f, 0.04f), y + bloque * (i + 0.5f), 0f), new Vector3(s, bloque * 0.98f, s), 0.05f, new Vector3(0f, r.Azar(-5f, 5f), 0f));
                y += bloque * 3f;
                c.Extrusion(p, new Vector3(0f, y - 0.03f, 0f), new[] { new Vector2(-s * 0.49f, 0f), new Vector2(s * 0.49f, 0f), new Vector2(s * 0.49f, bloque * 0.3f), new Vector2(s * 0.15f, bloque * 0.5f), new Vector2(0f, bloque * 0.35f), new Vector2(-s * 0.49f, bloque) }, s * 0.97f);
                c.Caja(p, new Vector3(w * 0.42f, s * 0.36f, d * 0.2f), new Vector3(s * 0.85f, s * 0.75f, s * 1.2f), 0.06f, new Vector3(8f, 34f, 14f));
                Trozos(Vector3.zero, w * 0.55f, d * 0.5f, 7, s * 0.35f);
            }
            else if (tipo == "tumbada")
            {
                float rad = d * 0.28f, paso = (w - rad * 3f) / 6f;
                for (int i = 0; i < 6; i++)
                {
                    float x = -w * 0.5f + paso * (i + 0.5f);
                    Tambor(new Vector3(x, rad * 1.04f, Mathf.Sin(i * 0.9f) * d * 0.16f), rad, paso * 0.93f, new Vector3(0f, -Mathf.Cos(i * 0.9f) * 12f, 90f + r.Azar(-3f, 3f)));
                }
                using (c.Grupo(new Vector3(w * 0.5f - rad * 1.2f, rad * 1.62f, Mathf.Sin(5.6f) * d * 0.16f), new Vector3(0f, 14f, 90f))) Capitel(Vector3.zero, rad);
                Trozos(Vector3.zero, w * 0.45f, d * 0.55f, 9, rad * 0.45f);
            }
            else if (tipo == "jonico")
            {
                float rad = w * 0.2f;
                Base(Vector3.zero, rad);
                Fuste(Vector3.up * rad * 0.7f, rad, h * 0.3f, rad * 0.5f);
                // capitel jonico con volutas apoyado encima
                float y = h * 0.3f + rad * 0.5f;
                Liso(new Vector3(0f, y, 0f), rad * 0.82f, h - y - rad * 0.8f);
                float yc = h - rad * 0.8f;
                c.Caja(p, new Vector3(0f, yc + rad * 0.55f, 0f), new Vector3(w, rad * 0.4f, rad * 2.1f), 0.04f);
                c.Caja(p, new Vector3(0f, yc + rad * 0.1f, 0f), new Vector3(w * 0.75f, rad * 0.6f, rad * 1.8f), 0.06f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(p, new Vector3(s * w * 0.37f, yc, 0f), rad * 0.62f, rad * 1.9f, new Vector3(90f, 0f, 0f), 16);
                    c.Toro(o, new Vector3(s * w * 0.37f, yc, rad * 0.96f), rad * 0.34f, rad * 0.08f, new Vector3(90f, 0f, 0f), 14, 5);
                }
                Trozos(Vector3.zero, w * 0.6f, d * 0.55f, 7, rad * 0.55f);
                c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), rad, h);
            }
            else if (tipo == "hilera")
            {
                float paso = w / 5f, rad = paso * 0.24f;
                c.Caja(o, new Vector3(0f, 0.2f, 0f), new Vector3(w, 0.4f, rad * 3f), 0.05f);
                c.Caja(p, new Vector3(0f, 0.08f, rad * 1.8f), new Vector3(w, 0.16f, rad * 0.8f), 0.03f);
                for (int i = 0; i < 5; i++)
                {
                    float x = (i - 2) * paso, alto = h * (i == 0 || i == 1 ? 0.88f : i == 2 ? 0.55f : i == 3 ? 0.25f : 0.4f);
                    if (i < 2) { Liso(new Vector3(x, 0.4f, 0f), rad, alto - 0.4f); Capitel(new Vector3(x, alto, 0f), rad); }
                    else Fuste(new Vector3(x, 0.38f, 0f), rad, alto, rad);
                    if (i % 2 == 0)
                    c.ColisionCapsula(new Vector3(x, h * 0.3f, 0f), rad, h * 0.6f);
                }
                c.Caja(p, new Vector3(-paso * 1.5f, h * 0.88f + rad * 1.35f, 0f), new Vector3(paso * 1.5f, rad * 0.9f, rad * 2.4f), 0.05f);
                Tambor(new Vector3(paso * 1.5f, rad * 0.9f, rad * 3f), rad, rad * 2.4f, new Vector3(0f, 25f, 90f));
            }
            else // apilada: tambores desalineados a punto de caer
            {
                float rad = w * 0.36f, y = 0.3f, t = (h - 0.3f) / 5f;
                c.Caja(o, new Vector3(0f, 0.15f, 0f), new Vector3(w * 0.95f, 0.3f, w * 0.95f), 0.05f);
                float[] dx = { 0f, 0.14f, -0.06f, 0.22f, 0.4f };
                for (int i = 0; i < 5; i++) Tambor(new Vector3(dx[i] * rad, y + t * (i + 0.5f), dx[(i + 2) % 5] * rad * 0.5f), rad * (1f - i * 0.035f), t * 1.02f, new Vector3(0f, i * 17f, i == 4 ? -7f : 0f));
                Tambor(new Vector3(-rad * 1.55f, rad * 0.95f, rad * 0.8f), rad * 0.85f, t, new Vector3(28f, 40f, 24f));
                Trozos(Vector3.zero, w * 0.65f, d * 0.55f, 6, rad * 0.4f);
                c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), rad, h);
            }
        }

        void Base(Vector3 pos, float rad)
        {
            c.Caja(o, pos + Vector3.up * rad * 0.18f, new Vector3(rad * 2.8f, rad * 0.36f, rad * 2.8f), 0.03f);
            c.Toro(p, pos + Vector3.up * rad * 0.52f, rad * 1.02f, rad * 0.2f, default, 18, 6);
        }

        void Capitel(Vector3 pos, float rad)
        {
            c.Tronco(p, pos + Vector3.up * rad * 0.28f, rad * 0.95f, rad * 1.4f, rad * 0.56f, default, 16);
            c.Caja(p, pos + Vector3.up * rad * 0.76f, new Vector3(rad * 3f, rad * 0.42f, rad * 3f), 0.03f);
        }

        // fuste estriado entero
        void Liso(Vector3 pos, float rad, float alto) => Estriado(pos, rad, alto, 0f);
        // fuste estriado con la punta partida en bisel irregular
        void Fuste(Vector3 pos, float rad, float alto, float rotura) => Estriado(pos, rad, alto, Mathf.Min(rotura, alto * 0.6f));

        void Estriado(Vector3 pos, float rad, float alto, float rotura)
        {
            const int m = 24;
            var s = new Vector3[3][];
            float fase = r.Azar(0f, 6.28f);
            for (int k = 0; k < 3; k++)
            {
                s[k] = new Vector3[m];
                for (int i = 0; i < m; i++)
                {
                    float a = -i * Mathf.PI * 2f / m, q = rad * (i % 2 == 0 ? 1f : 0.89f) * (k == 0 ? 1.04f : 0.95f);
                    float y = k == 0 ? 0f : alto - rotura + (rotura > 0f ? Mathf.Cos(a + fase) * rotura * 0.3f : 0f);
                    if (k == 2) y += rotura > 0f ? rotura * (0.45f + 0.35f * Mathf.Cos(a + fase) + r.Azar(-0.2f, 0.25f)) : 0.001f;
                    if (k == 1 && rotura <= 0f) y = alto * 0.5f;
                    if (k == 2 && rotura <= 0f) y = alto;
                    s[k][i] = new Vector3(Mathf.Cos(a) * q, y, Mathf.Sin(a) * q);
                }
            }
            c.Loft(p, s, pos);
        }

        void Tambor(Vector3 centro, float rad, float largo, Vector3 giro)
        {
            using (c.Grupo(centro, giro)) Liso(Vector3.down * largo * 0.5f, rad, largo);
        }

        void Trozos(Vector3 centro, float rx, float rz, int n, float tam)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    var q = G.Eje(Vector3.up, i * 360f / n + r.Azar(-20f, 20f)) * Vector3.forward;
                    float s = tam * r.Azar(0.45f, 1f), k = r.Azar(0.7f, 1f);
                    c.Roca(i % 2 == 0 ? p : o, centro + new Vector3(q.x * rx * k, s * 0.25f, q.z * rz * k), new Vector3(s, s * 0.6f, s * 0.8f), 30 + i, 0.3f, new Vector3(0f, i * 67f, 0f), 0.55f, 1);
                }
        }
    }
}
