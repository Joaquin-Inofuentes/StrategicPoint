using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Columnas de proceso. E: tipo (simple|escalonada|gemela|encajonada|vacio|rehervidor|bateria|aeroenfriada|antorcha|helicoidal)
    [FamiliaMil("torre_destilacion", "industrial")]
    public sealed class Familia_TorreDestilacion : IFamiliaGeo
    {
        ConstructorGeo c;
        string cuerpo, herraje, acento, base_;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector3 Dir(float a) => G.Eje(Vector3.up, a) * Vector3.forward;

        void Cano(string m, float r, params Vector3[] p) => c.Tubo(m, p, r, 8);

        // Fuste con faldón, fondo abombado y aros de brida.
        void Columna(Vector3 p, float r, float y0, float y1, int aros, bool domo = true)
        {
            c.Cilindro(cuerpo, p + V(0f, (y0 + y1) * 0.5f, 0f), r, y1 - y0, default, 16, 0.04f);
            if (domo) c.Cupula(cuerpo, p + V(0f, y1 - 0.02f, 0f), r * 0.98f, r * 0.6f, default, 16);
            for (int i = 1; i <= aros; i++)
                using (c.Detalle()) c.Toro(herraje, p + V(0f, Mathf.Lerp(y0, y1, i / (aros + 1f)), 0f), r + 0.01f, 0.04f, default, 16, 4);
        }

        void Faldon(Vector3 p, float r, float h)
        {
            c.Cilindro(base_, p + V(0f, 0.12f, 0f), r * 1.5f, 0.24f, default, 16);
            c.Tronco(herraje, p + V(0f, h * 0.5f + 0.18f, 0f), r * 1.18f, r * 0.98f, h - 0.3f, default, 16);
        }

        // Plataforma anular (o en arco) con baranda.
        void Plataforma(Vector3 p, float r, float y, float ancho, float arco = 360f, float giro = 0f)
        {
            float R = r + ancho;
            c.Revolucion(herraje, p + V(0f, y, 0f), new[] { new Vector2(r - 0.03f, 0f), new Vector2(R, 0f), new Vector2(R, 0.09f), new Vector2(r - 0.03f, 0.09f) }, V(0f, giro, 0f), 18, arco);
            using (c.Detalle())
            {
                c.Toro(acento, p + V(0f, y + 0.75f, 0f), R - 0.04f, 0.035f, V(0f, giro, 0f), 18, 4, arco);
                int n = Mathf.Max(3, Mathf.RoundToInt(8f * arco / 360f));
                for (int i = 0; i <= n; i++)
                {
                    if (arco >= 360f && i == n) break;
                    var d = Dir(giro + i * arco / n) * (R - 0.04f);
                    c.Tubo(herraje, new[] { p + d + V(0f, y, 0f), p + d + V(0f, y + 0.75f, 0f) }, 0.025f, 4);
                }
            }
        }

        void EscaleraGato(Vector3 p, float r, float y0, float y1, float ang)
        {
            using (c.Grupo(p, V(0f, ang, 0f)))
            using (c.Detalle())
            {
                for (int s = -1; s <= 1; s += 2) c.Tubo(acento, new[] { V(s * 0.22f, y0, r + 0.14f), V(s * 0.22f, y1, r + 0.14f) }, 0.028f, 4);
                int n = Mathf.Min(34, Mathf.RoundToInt((y1 - y0) / 0.35f));
                for (int i = 1; i < n; i++) { float y = Mathf.Lerp(y0, y1, i / (float)n); c.Tubo(herraje, new[] { V(-0.22f, y, r + 0.14f), V(0.22f, y, r + 0.14f) }, 0.018f, 4); }
                for (int i = 0; i < 4; i++) { float y = Mathf.Lerp(y0, y1, (i + 0.5f) / 4f); c.Tubo(herraje, new[] { V(0f, y, r - 0.02f), V(0f, y, r + 0.14f) }, 0.03f, 4); c.Tubo(herraje, new[] { V(-0.22f, y, r + 0.14f), V(0.22f, y, r + 0.14f) }, 0.025f, 4); }
            }
        }

        // Tambor horizontal (eje X) sobre dos cunas.
        void Tambor(Vector3 p, float r, float largo, float apoyo)
        {
            c.Cilindro(cuerpo, p, r, largo, V(0f, 0f, 90f), 14, 0.05f);
            c.Cupula(cuerpo, p + V(largo * 0.5f - 0.02f, 0f, 0f), r * 0.98f, r * 0.45f, V(0f, 0f, -90f), 14);
            c.Cupula(cuerpo, p + V(-largo * 0.5f + 0.02f, 0f, 0f), r * 0.98f, r * 0.45f, V(0f, 0f, 90f), 14);
            for (int s = -1; s <= 1; s += 2)
                c.Caja(herraje, V(p.x + s * largo * 0.3f, (apoyo + p.y - r * 0.7f) * 0.5f, p.z), V(0.25f, p.y - r * 0.7f - apoyo, r * 1.5f), 0.03f);
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            cuerpo = c.Mat("m1", "metal_claro"); herraje = c.Mat("m2", "acero_oscuro"); acento = c.Mat("m3", "pintura_amarilla");
            string tipo = f.S("tipo", "simple");
            var o = Vector3.zero;
            base_ = tipo == "antorcha" ? cuerpo : "hormigon";
            if (tipo == "simple")
            {
                Faldon(o, 0.8f, 1.6f);
                Columna(o, 0.8f, 1.6f, 13f, 6);
                foreach (var y in new[] { 4.5f, 8f, 11.8f }) Plataforma(o, 0.8f, y, 0.75f);
                EscaleraGato(o, 0.8f, 0.2f, 12.5f, 0f);
                Cano(acento, 0.16f, V(0f, 13.4f, 0f), V(0f, 14f, 0f), V(-1.1f, 14f, 0f), V(-1.1f, 0f, 0f));
                c.ColisionCapsula(V(0f, 7f, 0f), 1f, 14f);
            }
            else if (tipo == "escalonada")
            {
                Faldon(o, 1.5f, 1.4f);
                Columna(o, 1.5f, 1.4f, 5.6f, 2, false);
                c.Tronco(cuerpo, V(0f, 6.1f, 0f), 1.52f, 0.8f, 1.05f, default, 16);
                Columna(o, 0.8f, 6.55f, 11.5f, 4);
                Plataforma(o, 1.5f, 5.45f, 0.8f); Plataforma(o, 0.8f, 10.2f, 0.7f);
                EscaleraGato(o, 1.5f, 0.2f, 5.6f, 30f); EscaleraGato(o, 0.8f, 5.6f, 10.8f, 30f);
                Cano(acento, 0.2f, V(-1.45f, 2.4f, 0f), V(-2.2f, 2.4f, 0f), V(-2.2f, 0f, 0f));
                Cano(herraje, 0.14f, V(0f, 11.9f, 0f), V(0f, 12.5f, 0f), V(0f, 12.5f, -1.5f), V(0f, 6f, -1.5f), V(0f, 4f, -1.45f));
                c.ColisionCapsula(V(0f, 6f, 0f), 1.5f, 12f);
            }
            else if (tipo == "gemela")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    var p = V(s * 1.7f, 0f, 0f); float h = s < 0 ? 12f : 9.5f;
                    Faldon(p, 0.7f, 1.3f); Columna(p, 0.7f, 1.3f, h, 4);
                    Plataforma(p, 0.7f, h - 1f, 0.55f);
                    c.ColisionCapsula(p + V(0f, h * 0.5f, 0f), 0.8f, h);
                }
                foreach (var y in new[] { 4f, 7.4f })
                {
                    c.Caja(herraje, V(0f, y, 0f), V(2.1f, 0.12f, 1f), 0.02f);
                    for (int s = -1; s <= 1; s += 2) Cano(acento, 0.04f, V(-1.05f, y, s * 0.45f), V(-1.05f, y + 0.8f, s * 0.45f), V(1.05f, y + 0.8f, s * 0.45f), V(1.05f, y, s * 0.45f));
                }
                Cano(acento, 0.17f, V(-1.7f, 12.3f, 0f), V(-1.7f, 12.9f, 0f), V(0f, 12.9f, 0f), V(0f, 9f, 0f), V(1.1f, 8.4f, 0f));
                EscaleraGato(V(-1.7f, 0f, 0f), 0.7f, 0.2f, 11.4f, -90f);
            }
            else if (tipo == "encajonada")
            {
                const float w = 1.7f, alto = 11f;
                c.Caja(base_, V(0f, 0.15f, 0f), V(w * 2 + 0.8f, 0.3f, w * 2 + 0.8f), 0.05f);
                Columna(o, 0.85f, 0.3f, 12.4f, 4);
                for (int i = 0; i < 4; i++)
                {
                    float x = (i & 1) == 0 ? -w : w, z = i < 2 ? -w : w;
                    c.Caja(acento, V(x, alto * 0.5f + 0.65f, z), V(0.2f, alto + 0.9f, 0.2f), 0.02f);
                }
                for (int n = 1; n <= 3; n++)
                {
                    float y = n * alto / 3f + 0.1f;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(herraje, V(0f, y, s * w), V(w * 2 + 0.2f, 0.18f, 0.6f), 0.02f);
                        c.Caja(herraje, V(s * w, y, 0f), V(0.6f, 0.18f, w * 2 - 0.5f), 0.02f);
                        using (c.Detalle()) { c.Tubo(acento, new[] { V(-w, y + 0.9f, s * w), V(w, y + 0.9f, s * w) }, 0.035f, 4); c.Tubo(acento, new[] { V(s * w, y + 0.9f, -w), V(s * w, y + 0.9f, w) }, 0.035f, 4); }
                    }
                }
                for (int n = 0; n < 3; n++)
                    using (c.Detalle())
                    {
                        float y0 = n * alto / 3f + 0.2f, y1 = y0 + alto / 3f - 0.1f;
                        for (int s = -1; s <= 1; s += 2) { c.Tubo(herraje, new[] { V(-w, y0, s * w), V(w, y1, s * w) }, 0.05f, 4); c.Tubo(herraje, new[] { V(s * w, y0, w), V(s * w, y1, -w) }, 0.05f, 4); }
                    }
                c.ColisionCaja(V(0f, 6f, 0f), V(w * 2 + 0.3f, 12f, w * 2 + 0.3f));
            }
            else if (tipo == "vacio")
            {
                c.Caja(base_, V(0f, 0.15f, 0f), V(4.2f, 0.3f, 4.2f), 0.05f);
                for (int i = 0; i < 6; i++) { var d = Dir(i * 60f) * 1.7f; c.Caja(herraje, d + V(0f, 1.35f, 0f), V(0.28f, 2.2f, 0.28f), 0.03f, V(0f, i * 60f, 0f)); }
                c.Tronco(cuerpo, V(0f, 2.9f, 0f), 1.1f, 2.1f, 1.2f, default, 18);
                Columna(o, 2.1f, 3.45f, 6.6f, 3);
                Plataforma(o, 2.1f, 5.6f, 0.75f);
                Cano(cuerpo, 0.55f, V(0f, 7.4f, 0f), V(0f, 8.7f, 0f), V(2.6f, 8.7f, 0f), V(3.3f, 8f, 0f), V(3.3f, 0.3f, 0f));
                c.Toro(herraje, V(3.3f, 4f, 0f), 0.58f, 0.09f, default, 14, 5);
                EscaleraGato(o, 2.1f, 0.3f, 6.4f, -90f);
                c.ColisionCapsula(V(0f, 4f, 0f), 2.1f, 8f);
            }
            else if (tipo == "rehervidor")
            {
                Faldon(o, 0.7f, 1.8f); Columna(o, 0.7f, 1.8f, 9f, 4);
                Plataforma(o, 0.7f, 7.6f, 0.65f, 260f, 50f);
                Tambor(V(3f, 1.4f, 0f), 0.75f, 2.6f, 0f);
                Cano(acento, 0.14f, V(0.6f, 2.4f, 0f), V(2.2f, 2.4f, 0f), V(2.2f, 2f, 0f));
                // Condensador elevado sobre pórtico.
                for (int i = 0; i < 4; i++) c.Caja(herraje, V((i & 1) == 0 ? -3.6f : -1.6f, 4.3f, i < 2 ? -0.6f : 0.6f), V(0.16f, 8.6f, 0.16f), 0.02f);
                c.Caja(herraje, V(-2.6f, 8.55f, 0f), V(2.3f, 0.15f, 1.5f), 0.02f);
                Tambor(V(-2.6f, 9.4f, 0f), 0.55f, 1.9f, 8.6f);
                Cano(acento, 0.15f, V(0f, 9.4f, 0f), V(0f, 10.4f, 0f), V(-2.4f, 10.4f, 0f), V(-2.4f, 9.9f, 0f));
                using (c.Detalle()) { c.Tubo(herraje, new[] { V(-3.6f, 0.2f, 0.6f), V(-1.6f, 4f, 0.6f), V(-3.6f, 8.4f, 0.6f) }, 0.05f, 4); c.Tubo(herraje, new[] { V(-3.6f, 0.2f, -0.6f), V(-1.6f, 4f, -0.6f), V(-3.6f, 8.4f, -0.6f) }, 0.05f, 4); }
                c.ColisionCapsula(V(0f, 5f, 0f), 0.8f, 10f); c.ColisionCaja(V(3f, 1.1f, 0f), V(3.2f, 2.2f, 1.6f)); c.ColisionCaja(V(-2.6f, 5f, 0f), V(2.2f, 10f, 1.4f));
            }
            else if (tipo == "bateria")
            {
                c.Caja(base_, V(0.3f, 0.2f, 0f), V(8.4f, 0.4f, 3f), 0.06f);
                float[] x = { -2.8f, 0f, 3f }, r = { 0.6f, 1f, 0.75f }, h = { 7f, 11f, 9f };
                for (int i = 0; i < 3; i++)
                {
                    var p = V(x[i], 0f, 0f);
                    Columna(p, r[i], 0.4f, h[i], 3);
                    Plataforma(p, r[i], h[i] - 0.9f, 0.45f);
                    Cano(acento, 0.1f, p + V(0f, h[i] + r[i] * 0.5f, 0f), p + V(0f, h[i] + 1.1f, 0f), p + V(0f, h[i] + 1.1f, r[i] + 0.55f), p + V(0f, 0.4f, r[i] + 0.55f));
                    c.ColisionCapsula(p + V(0f, h[i] * 0.5f, 0f), r[i], h[i]);
                }
                foreach (var y in new[] { 2.2f, 3f }) Cano(herraje, 0.13f, V(-3.8f, y, -1.2f), V(4f, y, -1.2f));
                for (int i = -1; i <= 1; i++) c.Caja(herraje, V(i * 3.6f, 1.65f, -1.2f), V(0.18f, 2.9f, 0.18f), 0.02f);
            }
            else if (tipo == "aeroenfriada")
            {
                Faldon(o, 0.9f, 1.2f); Columna(o, 0.9f, 1.2f, 7f, 3);
                for (int i = 0; i < 4; i++) c.Caja(herraje, V((i & 1) == 0 ? -2.4f : 2.4f, 4.3f, i < 2 ? -1.3f : 1.3f), V(0.22f, 8.6f, 0.22f), 0.03f);
                c.Caja(cuerpo, V(0f, 8.95f, 0f), V(5.6f, 0.8f, 3.2f), 0.06f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(herraje, V(s * 1.35f, 9.75f, 0f), 1.15f, 0.85f, default, 18);
                    using (c.Detalle()) { c.Toro(acento, V(s * 1.35f, 10.18f, 0f), 1.15f, 0.07f, default, 18, 5); c.Cilindro(acento, V(s * 1.35f, 10.2f, 0f), 0.2f, 0.16f, default, 10); c.Caja(cuerpo, V(s * 1.35f, 10.2f, 0f), V(2.2f, 0.04f, 0.3f), 0.01f); }
                }
                for (int s = -1; s <= 1; s += 2) using (c.Detalle()) { c.Tubo(herraje, new[] { V(-2.4f, 0.1f, s * 1.3f), V(2.4f, 8.4f, s * 1.3f) }, 0.06f, 4); c.Tubo(herraje, new[] { V(2.4f, 0.1f, s * 1.3f), V(-2.4f, 8.4f, s * 1.3f) }, 0.06f, 4); }
                Cano(acento, 0.2f, V(0f, 7.4f, 0f), V(0f, 8.6f, 0f));
                c.ColisionCaja(V(0f, 5f, 0f), V(5.6f, 10f, 3.2f));
            }
            else if (tipo == "antorcha")
            {
                c.Cilindro(base_, V(0f, 0.2f, 0f), 1f, 0.4f, default, 16);
                c.Tronco(cuerpo, V(0f, 7.6f, 0f), 0.42f, 0.28f, 14.6f, default, 12);
                c.Revolucion(herraje, V(0f, 14.8f, 0f), new[] { new Vector2(0.28f, 0f), new Vector2(0.55f, 0.35f), new Vector2(0.55f, 1.3f), new Vector2(0.42f, 1.3f), new Vector2(0.36f, 0.9f) }, default, 14);
                c.Revolucion("luz_ambar", V(0f, 15.9f, 0f), new[] { new Vector2(0.3f, 0f), new Vector2(0.45f, 0.4f), new Vector2(0.18f, 1f), new Vector2(0f, 1.5f) }, V(0f, 0f, -12f), 8);
                for (int i = 0; i < 3; i++)
                {
                    var d = Dir(i * 120f + 30f) * 5f;
                    c.Caja(base_, d + V(0f, 0.2f, 0f), V(0.7f, 0.4f, 0.7f), 0.06f);
                    c.Tubo(herraje, new[] { d + V(0f, 0.3f, 0f), V(0f, 11f, 0f) }, 0.04f, 4);
                }
                for (int i = 1; i <= 4; i++) using (c.Detalle()) c.Toro(acento, V(0f, i * 2.9f, 0f), 0.43f - i * 0.03f, 0.06f, default, 12, 5);
                Plataforma(o, 0.3f, 13.5f, 0.6f);
                Tambor(V(1.9f, 0.9f, 0f), 0.5f, 1.4f, 0f);
                Cano(herraje, 0.14f, V(1.3f, 0.9f, 0f), V(0.2f, 0.9f, 0f));
                c.ColisionCapsula(V(0f, 7.5f, 0f), 0.5f, 15f); c.ColisionCaja(V(1.9f, 0.7f, 0f), V(2f, 1.4f, 1.1f));
            }
            else // helicoidal
            {
                Faldon(o, 1.2f, 0.9f); Columna(o, 1.2f, 0.9f, 8f, 2);
                var baranda = new Vector3[37];
                for (int i = 0; i <= 36; i++)
                {
                    float t = i / 36f; var d = Dir(t * 450f); float y = 0.2f + t * 7.3f;
                    var q = d * 1.6f + V(0f, y, 0f);
                    c.Caja(herraje, q, V(0.55f, 0.09f, 0.85f), 0.01f, V(0f, t * 450f + 90f, 0f));
                    baranda[i] = d * 1.98f + V(0f, y + 0.85f, 0f);
                    if (i % 3 == 0) using (c.Detalle()) c.Tubo(herraje, new[] { d * 1.98f + V(0f, y - 0.02f, 0f), baranda[i] }, 0.03f, 4);
                }
                using (c.Detalle()) c.Tubo(acento, baranda, 0.05f, 4);
                Plataforma(o, 1.2f, 7.5f, 0.8f);
                Cano(cuerpo, 0.3f, V(0f, 8.6f, 0f), V(0f, 9.6f, 0f), V(0f, 9.6f, -2.3f), V(0f, 0f, -2.3f));
                c.ColisionCapsula(V(0f, 4.5f, 0f), 1.6f, 9f);
            }
        }
    }
}
