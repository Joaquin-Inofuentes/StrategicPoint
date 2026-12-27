using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Galpones. E: tipo (dosaguas|shed|boveda|monitor|abierta|anexo|muelle|quonset), n (dientes o bóvedas), chimeneas
    [FamiliaMil("nave_industrial", "industrial")]
    public sealed class Familia_NaveIndustrial : IFamiliaGeo
    {
        ConstructorGeo c;
        string muro, chapa, marco;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float x, float y) => new Vector2(x, y);

        // Faldón: una chapa por cada tramo de la línea de techo.
        void Techo(List<Vector2> p, float D, float vuelo)
        {
            for (int i = 0; i + 1 < p.Count; i++)
            {
                var d = p[i + 1] - p[i];
                if (Mathf.Abs(d.x) < 0.01f) continue;
                var m = (p[i] + p[i + 1]) * 0.5f;
                c.Caja(chapa, V(m.x, m.y + 0.07f, 0f), V(d.magnitude + 0.16f, 0.16f, D + vuelo), 0.02f, V(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            }
        }

        void Cuerpo(List<Vector2> techo, float x0, float x1, float D)
        {
            var k = new List<Vector2> { P(x0, 0f), P(x1, 0f) };
            for (int i = techo.Count - 1; i >= 0; i--) if (techo[i].y > 0.01f) k.Add(techo[i]);
            c.Extrusion(muro, Vector3.zero, k.ToArray(), D, default, 0.04f);
        }

        void Porton(float x, float z, float an, float al)
        {
            int s = z > 0f ? 1 : -1;
            c.Caja(marco, V(x, al * 0.5f, z + s * 0.03f), V(an, al, 0.1f), 0.02f);
            using (c.Detalle())
            {
                c.Caja(chapa, V(x, al + 0.14f, z + s * 0.14f), V(an + 0.5f, 0.22f, 0.3f), 0.03f);
                for (int i = 1; i < 4; i++) c.Caja(chapa, V(x, al * i / 4f, z + s * 0.09f), V(an - 0.15f, 0.06f, 0.04f), 0.008f);
            }
        }

        // Ventanas y pilastras en los dos costados largos.
        void Costados(float W, float D, float h, int n, bool vidrios = true)
        {
            using (c.Detalle())
                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i <= n; i++)
                    {
                        float z = -D * 0.5f + D * i / n;
                        c.Caja(marco, V(s * (W * 0.5f + 0.06f), h * 0.5f, z), V(0.22f, h, 0.3f), 0.03f);
                        if (i < n && vidrios) c.Caja("vidrio", V(s * (W * 0.5f + 0.01f), h * 0.62f, z + D * 0.5f / n), V(0.08f, h * 0.3f, D * 0.6f / n), 0.01f);
                    }
        }

        void Chimenea(Vector3 pie, float r, float alto)
        {
            c.Tronco(marco, pie + Vector3.up * alto * 0.5f, r, r * 0.8f, alto, default, 12);
            c.Toro(chapa, pie + Vector3.up * (alto - 0.15f), r * 0.85f, r * 0.14f, default, 12, 5);
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            string tipo = f.S("tipo", "dosaguas");
            int n = f.I("n", 1), chim = f.I("chimeneas", 0);
            float W = f.Ancho, H = f.Alto, D = f.Fondo;
            muro = c.Mat("m1", "ladrillo"); chapa = c.Mat("m2", "acero"); marco = c.Mat("m3", "acero_oscuro");
            var t = new List<Vector2>();
            float h;

            if (tipo == "dosaguas" || tipo == "monitor")
            {
                h = H * (tipo == "monitor" ? 0.6f : 0.7f);
                float cum = tipo == "monitor" ? H * 0.82f : H;
                t.Add(P(-W * 0.5f, h)); t.Add(P(0f, cum)); t.Add(P(W * 0.5f, h));
                Cuerpo(t, -W * 0.5f, W * 0.5f, D); Techo(t, D, 0.7f);
                Porton(0f, D * 0.5f, W * 0.36f, h * 0.75f); Porton(0f, -D * 0.5f, W * 0.36f, h * 0.75f);
                Costados(W, D, h, Mathf.RoundToInt(D / 4.6f));
                if (tipo == "monitor")
                {
                    float a = W * 0.18f, y = cum - 0.5f;
                    c.Caja(muro, V(0f, (y + H) * 0.5f - 0.2f, 0f), V(a * 2f, H - y - 0.3f, D * 0.8f), 0.05f);
                    var tm = new List<Vector2> { P(-a - 0.4f, H - 0.45f), P(0f, H), P(a + 0.4f, H - 0.45f) };
                    c.Extrusion(chapa, Vector3.zero, tm.ToArray(), D * 0.84f, default, 0.03f);
                    using (c.Detalle())
                        for (int s = -1; s <= 1; s += 2)
                            for (int i = 0; i < 6; i++) c.Caja("vidrio", V(s * (a + 0.02f), H - 1f, -D * 0.33f + i * D * 0.132f), V(0.06f, 0.7f, D * 0.1f), 0.01f);
                }
            }
            else if (tipo == "shed")
            {
                h = H * 0.68f;
                float paso = W / n;
                t.Add(P(-W * 0.5f, h));
                for (int i = 0; i < n; i++)
                {
                    float x = -W * 0.5f + paso * i;
                    if (i > 0) t.Add(P(x + 0.001f * paso, h));
                    t.Add(P(x + paso * 0.18f, H)); t.Add(P(x + paso, h));
                }
                Cuerpo(t, -W * 0.5f, W * 0.5f, D); Techo(t, D, 0.5f);
                using (c.Detalle())
                    for (int i = 0; i < n; i++)
                    {
                        float x = -W * 0.5f + paso * i;
                        var d = P(paso * 0.18f, H - h);
                        var m = P(x, h) + d * 0.5f;
                        c.Caja("vidrio", V(m.x - 0.02f, m.y + 0.1f, 0f), V(d.magnitude * 0.7f, 0.1f, D * 0.86f), 0.01f, V(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
                        c.Caja(marco, V(x + paso * 0.18f, H + 0.15f, 0f), V(0.2f, 0.16f, D + 0.5f), 0.03f);
                    }
                Porton(-W * 0.22f, D * 0.5f, Mathf.Min(4f, W * 0.2f), h * 0.75f); Porton(W * 0.22f, D * 0.5f, Mathf.Min(4f, W * 0.2f), h * 0.75f);
                Costados(W, D, h, Mathf.RoundToInt(D / 4.6f));
            }
            else if (tipo == "boveda" || tipo == "quonset")
            {
                bool q = tipo == "quonset";
                h = q ? 0f : H * 0.55f;
                float paso = W / n;
                t.Add(P(-W * 0.5f, h));
                int seg = q ? 12 : n > 1 ? 5 : 10;
                for (int i = 0; i < n; i++)
                    for (int k = 1; k <= seg; k++)
                    {
                        float a = Mathf.PI * (1f - k / (float)seg), x = -W * 0.5f + paso * (i + 0.5f);
                        t.Add(P(x + Mathf.Cos(a) * paso * 0.5f, h + Mathf.Sin(a) * (H - h)));
                    }
                if (q)
                {
                    var k = new List<Vector2>(t); k.Reverse();
                    c.Extrusion(muro, Vector3.zero, k.ToArray(), D - 0.5f, default, 0.04f);
                }
                else Cuerpo(t, -W * 0.5f, W * 0.5f, D);
                Techo(t, D, 0.3f);
                for (int i = 0; i < n; i++)
                {
                    float x = -W * 0.5f + paso * (i + 0.5f);
                    for (int s = n > 1 ? 1 : -1; s <= 1; s += 2) Porton(x, s * (D * 0.5f - (q ? 0.25f : 0f)), paso * 0.42f, q ? H * 0.55f : h * 0.8f);
                    using (c.Detalle()) c.Cilindro("vidrio", V(x, q ? H * 0.76f : h + (H - h) * 0.4f, D * 0.5f - (q ? 0.25f : 0f)), paso * 0.09f, 0.1f, V(90f, 0f, 0f), 12);
                }
                if (!q) Costados(W, D, h, Mathf.RoundToInt(D / 4.6f));
                else
                    using (c.Detalle())
                        for (int i = 0; i <= 4; i++)
                            c.Arco(marco, V(0f, 0f, -D * 0.5f + D * i / 4f), W, H, 0.18f, 0.2f, default, 12);
            }
            else if (tipo == "abierta")
            {
                h = H * 0.72f;
                int v = Mathf.RoundToInt(D / 4.5f);
                for (int i = 0; i <= v; i++)
                {
                    float z = -D * 0.5f + D * i / v;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja("hormigon", V(s * W * 0.48f, 0.2f, z), V(0.6f, 0.4f, 0.6f), 0.05f);
                        c.Caja(marco, V(s * W * 0.48f, h * 0.5f, z), V(0.26f, h, 0.26f), 0.03f);
                        c.Tubo(marco, new[] { V(s * W * 0.48f, h, z), V(0f, H - 0.05f, z) }, 0.09f, 5);
                    }
                    c.Tubo(marco, new[] { V(-W * 0.48f, h, z), V(W * 0.48f, h, z) }, 0.08f, 5);
                    using (c.Detalle())
                        for (int k = -2; k <= 2; k++)
                        {
                            float x = k * W * 0.16f, y = Mathf.Lerp(H, h, Mathf.Abs(x) / (W * 0.48f));
                            c.Tubo(marco, new[] { V(x, h, z), V(x, y, z) }, 0.05f, 4);
                        }
                }
                t.Add(P(-W * 0.5f, h - 0.05f)); t.Add(P(0f, H)); t.Add(P(W * 0.5f, h - 0.05f));
                Techo(t, D, 0.6f);
                using (c.Detalle())
                    for (int i = 0; i < 4; i++) c.Caja("madera", V(-W * 0.22f + (i % 2) * 1.5f, 0.55f + (i / 2) * 1.05f, -D * 0.2f), V(1.3f, 1.1f, 1.3f), 0.05f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * W * 0.48f, h * 0.5f, 0f), V(0.4f, h, D));
                c.ColisionCaja(V(0f, (h + H) * 0.5f, 0f), V(W, H - h, D));
            }
            else if (tipo == "anexo")
            {
                h = H * 0.76f;
                float xa = -W * 0.5f, xm = W * 0.14f, ha = H * 0.34f;
                t.Add(P(xa, h)); t.Add(P((xa + xm) * 0.5f, H)); t.Add(P(xm, h));
                Cuerpo(t, xa, xm, D); Techo(t, D, 0.6f);
                var a = new List<Vector2> { P(xm - 0.05f, ha + 1.3f), P(W * 0.5f, ha) };
                Cuerpo(a, xm - 0.05f, W * 0.5f, D * 0.72f); Techo(a, D * 0.72f, 0.5f);
                Porton((xa + xm) * 0.5f, D * 0.5f, (xm - xa) * 0.4f, h * 0.7f);
                Porton((xm + W * 0.5f) * 0.5f, D * 0.36f, 1.4f, 2.3f);
                using (c.Detalle())
                    for (int i = 0; i < 4; i++) c.Caja("vidrio", V(xa - 0.01f, h * 0.6f, -D * 0.36f + i * D * 0.24f), V(0.08f, h * 0.3f, D * 0.14f), 0.01f);
            }
            else // muelle: techo plano con pretil, andén de carga y equipos
            {
                h = H * 0.82f;
                float yd = 1.1f, zm = -D * 0.14f, dm = D * 0.72f;
                c.Caja(muro, V(0f, h * 0.5f, zm), V(W, h, dm), 0.06f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(marco, V(0f, h + 0.15f, zm + s * dm * 0.5f), V(W + 0.2f, 0.35f, 0.3f), 0.04f);
                    c.Caja(marco, V(s * W * 0.5f, h + 0.15f, zm), V(0.3f, 0.35f, dm), 0.04f);
                }
                float zf = zm + dm * 0.5f;
                c.Caja("hormigon", V(0f, yd * 0.5f, zf + D * 0.11f), V(W, yd, D * 0.24f), 0.08f);
                c.Caja(chapa, V(0f, h * 0.74f, zf + D * 0.12f), V(W, 0.14f, D * 0.27f), 0.02f, V(8f, 0f, 0f));
                for (int i = 0; i < 4; i++)
                {
                    float x = -W * 0.36f + i * W * 0.24f;
                    c.Caja(marco, V(x, yd + h * 0.24f, zf + 0.04f), V(W * 0.13f, h * 0.48f, 0.12f), 0.02f);
                    using (c.Detalle())
                    {
                        c.Tubo(marco, new[] { V(x + W * 0.11f, yd - 0.05f, zf + D * 0.21f), V(x + W * 0.11f, h * 0.72f, zf + D * 0.21f) }, 0.07f, 6);
                        for (int s = -1; s <= 1; s += 2) c.Caja(marco, V(x + s * W * 0.06f, yd * 0.7f, zf + D * 0.23f + 0.06f), V(0.25f, 0.5f, 0.16f), 0.05f);
                    }
                }
                for (int i = 0; i < 3; i++) c.Caja(chapa, V(-W * 0.3f + i * W * 0.28f, H - 0.5f, zm - 1f + i), V(2.2f, H - h + 0.1f, 1.8f), 0.1f);
                using (c.Detalle())
                {
                    c.Tubo(chapa, new[] { V(-W * 0.3f, H - 0.4f, zm - 1f), V(W * 0.26f, H - 0.4f, zm + 1f) }, 0.28f, 8);
                    c.Escalera("hormigon", V(W * 0.5f + 0.7f, 0f, zf + D * 0.11f), D * 0.2f, yd, 1.5f, 5, V(0f, -90f, 0f));
                }
                c.ColisionCaja(V(0f, h * 0.5f, zm), V(W, h, dm));
                c.ColisionCaja(V(0f, yd * 0.5f, zf + D * 0.11f), V(W, yd, D * 0.24f));
            }
            for (int i = 0; i < chim; i++) Chimenea(V(-W * 0.5f - 0.6f, 0f, -D * 0.3f + i * 3f), 0.5f, H * 1.45f);
        }
    }
}
