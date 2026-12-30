using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Losas y techos colapsados. E: tipo (apoyada|en_v|carpa|pilotes|escalera|techo_tejas|apiladas|colgante|partida|chapas|hueco)
    [FamiliaMil("losa_caida", "ruinas")]
    public sealed class Familia_LosaCaida : IFamiliaGeo
    {
        ConstructorGeo c;
        System.Random r;
        string horm, oscuro, muro;
        const string Hierro = "oxido";

        public void Armar(FichaGeo f, ConstructorGeo con, int lod)
        {
            c = con; r = c.Azar(6);
            horm = c.Mat("m1", "hormigon"); oscuro = "hormigon_oscuro"; muro = c.Mat("m2", "ladrillo");
            string tipo = f.S("tipo", "apoyada");
            float w = f.Ancho, h = f.Alto, d = f.Fondo, x0 = -w * 0.5f, e = 0.24f;

            if (tipo == "apoyada")
            {
                c.Caja(oscuro, new Vector3(w * 0.3f, h * 0.42f, 0f), new Vector3(w * 0.16f, h * 0.84f, d * 0.8f), 0.05f);
                Entre(new Vector2(x0, 0.12f), new Vector2(w * 0.45f, h * 0.95f), e, d, 0f);
                Cascotes(w, d, 12, 0.3f);
                c.ColisionCaja(new Vector3(w * 0.3f, h * 0.42f, 0f), new Vector3(w * 0.16f, h * 0.84f, d * 0.8f));
                c.ColisionCaja(new Vector3(-w * 0.03f, h * 0.53f, 0f), new Vector3(Mathf.Sqrt(w * w * 0.9f + h * h * 0.7f), e, d), new Vector3(0f, 0f, Mathf.Atan2(h * 0.95f, w * 0.95f) * Mathf.Rad2Deg));
            }
            else if (tipo == "en_v")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.25f);
                    c.Caja(muro, new Vector3(x, h * 0.5f, 0f), new Vector3(0.4f, h, d), 0.04f);
                    Entre(new Vector2(s * 0.05f, 0.14f), new Vector2(x - s * 0.2f, h * (s < 0 ? 0.85f : 0.7f)), e, d * 0.94f, s * 6f);
                    c.ColisionCaja(new Vector3(x, h * 0.5f, 0f), new Vector3(0.4f, h, d));
                }
                Cascotes(w * 0.5f, d * 1.2f, 10, 0.28f);
            }
            else if (tipo == "carpa")
            {
                Entre(new Vector2(x0, 0.1f), new Vector2(w * 0.04f, h), e, d, 0f);
                Entre(new Vector2(w * 0.5f, 0.1f), new Vector2(-w * 0.04f, h * 0.93f), e, d * 0.8f, 0f);
                c.Roca(oscuro, new Vector3(0f, h * 0.11f, -d * 0.3f), new Vector3(w * 0.14f, h * 0.22f, d * 0.2f), 1, 0.3f, default, 0.5f, 1);
                Cascotes(w, d, 12, 0.25f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * w * 0.25f, h * 0.5f, 0f), new Vector3(Mathf.Sqrt(w * w * 0.29f + h * h), e, d * 0.9f), new Vector3(0f, 0f, -s * Mathf.Atan2(h, w * 0.54f) * Mathf.Rad2Deg));
            }
            else if (tipo == "pilotes")
            {
                for (int i = 0; i < 3; i++)
                    for (int k = -1; k <= 1; k += 2)
                    {
                        float x = (i - 1) * w * 0.38f, alto = h - 0.3f - i * h * 0.09f;
                        c.Cilindro(oscuro, new Vector3(x, alto * 0.5f, k * d * 0.32f), 0.22f, alto, default, 12);
                        Varillas(new Vector3(x, alto + 0.2f, k * d * 0.32f), 2, 0.4f);
                    }
                using (c.Grupo(new Vector3(0f, h - 0.3f - h * 0.09f + 0.1f, 0f), new Vector3(0f, 0f, -Mathf.Atan2(h * 0.09f, w * 0.38f) * Mathf.Rad2Deg))) Placa(-w * 0.5f, w * 0.5f, -d * 0.5f, d * 0.5f, e * 1.3f);
                Cascotes(w, d, 9, 0.3f);
                c.ColisionCaja(new Vector3(0f, h * 0.85f, 0f), new Vector3(w, h * 0.25f, d));
            }
            else if (tipo == "escalera")
            {
                const int n = 11;
                float paso = w * 0.62f / n, sube = h / n;
                for (int i = 0; i < n; i++) c.Caja(horm, new Vector3(x0 + (i + 0.5f) * paso, sube * (i + 0.5f), 0f), new Vector3(paso * 1.15f, sube * 1.1f, d * 0.6f), 0.02f);
                Entre(new Vector2(x0 + paso, 0.15f), new Vector2(x0 + w * 0.62f, h - sube * 1.2f), 0.2f, d * 0.56f, 0f);
                c.Caja(oscuro, new Vector3(x0 + w * 0.66f, h * 0.5f - 0.05f, -d * 0.2f), new Vector3(0.36f, h, 0.36f), 0.04f);
                Placa(x0 + w * 0.6f, x0 + w * 0.82f, -d * 0.5f, d * 0.32f, e, h);
                Entre(new Vector2(w * 0.5f, 0.1f), new Vector2(x0 + w * 0.7f, h * 0.45f), 0.2f, d * 0.7f, 8f);
                c.Roca(oscuro, new Vector3(w * 0.25f, h * 0.1f, 0f), new Vector3(w * 0.16f, h * 0.2f, d * 0.35f), 2, 0.35f, default, 0.5f, 1);
                Cascotes(w, d, 9, 0.22f);
                c.ColisionCaja(new Vector3(x0 + w * 0.31f, h * 0.45f, 0f), new Vector3(Mathf.Sqrt(w * w * 0.38f + h * h), 0.3f, d * 0.6f), new Vector3(0f, 0f, Mathf.Atan2(h, w * 0.62f) * Mathf.Rad2Deg));
            }
            else if (tipo == "techo_tejas")
            {
                // techo a dos aguas apoyado en el piso, con un faldon hundido
                float zc = d * 0.5f;
                for (int i = 0; i < 6; i++)
                {
                    float x = x0 + 0.1f + i * (w - 0.2f) / 5f, cae = i >= 3 ? (i - 2) * h * 0.18f : 0f;
                    c.Tubo("madera_oscura", new[] { new Vector3(x, 0.08f, -zc), new Vector3(x, h - cae, 0f), new Vector3(x, 0.08f, zc) }, 0.08f, 6);
                }
                c.Tubo("madera_oscura", new[] { new Vector3(x0, h, 0f), new Vector3(0f, h, 0f), new Vector3(w * 0.45f, h * 0.45f, 0f) }, 0.1f, 6);
                float ang = Mathf.Atan2(h, zc) * Mathf.Rad2Deg, l = Mathf.Sqrt(h * h + zc * zc);
                for (int s = -1; s <= 1; s += 2)
                    for (int k = 0; k < 4; k++)
                        for (int i = 0; i < 5; i++)
                        {
                            if ((s > 0 && k > 1 && i > 1) || (i == 4 && k > 1) || (s < 0 && i == 2 && k == 1)) continue;
                            float t = (k + 0.5f) / 4f, cae = i >= 3 ? (i - 2) * h * 0.18f : 0f;
                            var p = new Vector3(x0 + (i + 0.5f) * w / 5f, 0.14f + (h - cae - 0.08f) * t, s * zc * (1f - t));
                            float a2 = Mathf.Atan2(h - cae, zc) * Mathf.Rad2Deg;
                            c.Caja(muro, p, new Vector3(w / 5f * 0.96f, 0.07f, l * 0.25f), 0.01f, new Vector3(s * (cae > 0f ? a2 : ang), 0f, r.Azar(-3f, 3f)));
                        }
                Cascotes(w, d * 1.15f, 10, 0.2f);
                c.ColisionCaja(new Vector3(0f, h * 0.35f, 0f), new Vector3(w, h * 0.7f, d * 0.7f));
            }
            else if (tipo == "apiladas")
            {
                float y = 0.3f;
                c.Roca(oscuro, new Vector3(0f, 0.18f, 0f), new Vector3(w * 0.4f, 0.35f, d * 0.4f), 3, 0.3f, default, 0.5f, 1);
                for (int i = 0; i < 4; i++)
                {
                    using (c.Grupo(new Vector3((i % 2 == 0 ? -1f : 1f) * w * 0.07f, y, r.Azar(-0.1f, 0.1f) * d), new Vector3(r.Azar(-5f, 5f), r.Azar(-18f, 18f), r.Azar(-6f, 6f))))
                        Placa(-w * (0.45f - i * 0.04f), w * (0.45f - i * 0.04f), -d * 0.45f, d * 0.45f, e);
                    c.Caja(oscuro, new Vector3(w * 0.08f, y + h * 0.1f, 0f), new Vector3(0.45f, h * 0.22f, 0.45f), 0.05f);
                    y += h * 0.23f;
                }
                Cascotes(w, d, 10, 0.3f);
                c.ColisionCaja(new Vector3(0f, h * 0.45f, 0f), new Vector3(w * 0.85f, h * 0.9f, d * 0.85f));
            }
            else if (tipo == "colgante")
            {
                c.Caja(muro, new Vector3(x0 + 0.2f, h * 0.5f, 0f), new Vector3(0.4f, h, d), 0.04f);
                c.Caja(muro, new Vector3(x0 + 0.2f, h + 0.25f, -d * 0.3f), new Vector3(0.4f, 0.55f, d * 0.4f), 0.04f);
                c.Caja(horm, new Vector3(x0 + 0.65f, h * 0.88f, 0f), new Vector3(0.6f, e, d), 0.03f);
                Varillas(new Vector3(x0 + 0.9f, h * 0.9f, 0f), 3, 0.35f);
                for (int k = -1; k <= 1; k++) c.Tubo(Hierro, new[] { new Vector3(x0 + 0.85f, h * 0.88f, k * d * 0.3f), new Vector3(x0 + 1.15f, h * 0.84f, k * d * 0.3f), new Vector3(x0 + 1.25f, h * 0.76f, k * d * 0.3f) }, 0.028f, 5);
                Entre(new Vector2(x0 + 1.25f, h * 0.76f), new Vector2(w * 0.5f, 0.1f), e, d * 0.92f, 0f);
                Cascotes(w, d, 11, 0.28f);
                c.ColisionCaja(new Vector3(x0 + 0.2f, h * 0.5f, 0f), new Vector3(0.4f, h, d));
            }
            else if (tipo == "partida")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * w * 0.3f;
                    c.Caja(oscuro, new Vector3(x, h * 0.42f, 0f), new Vector3(0.5f, h * 0.84f, d * 0.85f), 0.05f);
                    Entre(new Vector2(s * 0.08f, h * 0.3f), new Vector2(s * w * 0.5f, h), e, d, 0f);
                    c.ColisionCaja(new Vector3(x, h * 0.42f, 0f), new Vector3(0.5f, h * 0.84f, d * 0.85f));
                }
                c.Roca(oscuro, new Vector3(0f, h * 0.15f, 0f), new Vector3(w * 0.14f, h * 0.3f, d * 0.45f), 4, 0.35f, default, 0.5f, 1);
                Varillas(new Vector3(0f, h * 0.3f, 0f), 4, 0.4f);
                Cascotes(w * 0.4f, d * 1.2f, 10, 0.24f);
            }
            else if (tipo == "chapas")
            {
                c.Caja(muro, new Vector3(0f, h * 0.45f, -d * 0.45f), new Vector3(w * 0.8f, h * 0.9f, 0.35f), 0.04f);
                c.Caja(muro, new Vector3(-w * 0.28f, h * 0.95f, -d * 0.45f), new Vector3(w * 0.24f, h * 0.25f, 0.35f), 0.04f);
                for (int k = 0; k < 4; k++)
                {
                    var g = new Vector3[5, 17];
                    float xa = x0 + k * w / 4f, arriba = h * (k == 2 ? 0.45f : 0.92f - 0.05f * k);
                    for (int i = 0; i < 5; i++)
                        for (int j = 0; j < 17; j++)
                        {
                            float t = i / 4f;
                            g[i, j] = new Vector3(xa + j * w / 4f / 16f, Mathf.Lerp(arriba, 0.06f, t) + (j % 2) * 0.07f - Mathf.Sin(t * Mathf.PI) * (k % 2) * 0.2f, Mathf.Lerp(-d * 0.42f, d * (0.5f - 0.07f * k), t));
                        }
                    c.Lamina(k % 2 == 0 ? "acero_oscuro" : Hierro, g);
                    c.Tubo("madera_oscura", new[] { new Vector3(xa + 0.15f, h * 0.92f, -d * 0.43f), new Vector3(xa + 0.3f, 0.07f, d * 0.4f) }, 0.07f, 6);
                }
                Cascotes(w, d, 8, 0.22f, muro);
                c.ColisionCaja(new Vector3(0f, h * 0.45f, -d * 0.45f), new Vector3(w * 0.8f, h * 0.9f, 0.35f));
            }
            else // hueco: losa en el suelo, inclinada apenas, con un boquete y varillas
            {
                using (c.Grupo(new Vector3(0f, h * 0.85f, 0f), new Vector3(7f, 0f, 9f)))
                {
                    Placa(x0, -w * 0.13f, -d * 0.5f, d * 0.5f, e * 1.3f);
                    Placa(w * 0.18f, w * 0.5f, -d * 0.5f, d * 0.5f, e * 1.3f);
                    Placa(-w * 0.16f, w * 0.2f, -d * 0.5f, -d * 0.18f, e * 1.3f);
                    Placa(-w * 0.16f, w * 0.2f, d * 0.22f, d * 0.5f, e * 1.3f);
                    for (int i = -1; i <= 1; i++) c.Tubo(Hierro, new[] { new Vector3(-w * 0.16f, -0.1f, i * d * 0.12f), new Vector3(0f, -0.25f - 0.1f * i, i * d * 0.1f), new Vector3(w * 0.2f, -0.1f, i * d * 0.13f) }, 0.03f, 5);
                }
                for (int i = 0; i < 4; i++) c.Roca(oscuro, new Vector3((i < 2 ? -1f : 1f) * w * 0.33f, h * 0.27f, (i % 2 == 0 ? -1f : 1f) * d * 0.3f), new Vector3(w * 0.14f, h * 0.4f, d * 0.17f), 6 + i, 0.3f, default, 0.4f, 1);
                Cascotes(w, d * 1.1f, 12, 0.25f);
                c.ColisionCaja(new Vector3(0f, h * 0.4f, 0f), new Vector3(w, h * 0.5f, d));
            }
        }

        // losa que va del punto a al punto b (plano XY)
        void Entre(Vector2 a, Vector2 b, float esp, float fondo, float yaw)
        {
            if (a.x > b.x) { var t = a; a = b; b = t; }
            var v = b - a; var m = (a + b) * 0.5f;
            using (c.Grupo(new Vector3(m.x, m.y, 0f), new Vector3(0f, yaw, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg)))
                Placa(-v.magnitude * 0.5f, v.magnitude * 0.5f, -fondo * 0.5f, fondo * 0.5f, esp);
        }

        // losa con bordes quebrados y varillas, centrada en la altura y
        void Placa(float xa, float xb, float za, float zb, float esp, float y = 0f)
        {
            float l = zb - za, j = Mathf.Min(0.45f, (xb - xa) * 0.18f);
            var p = new[] { new Vector2(xa, za), new Vector2(xb - j * r.Azar(0f, 1f), za), new Vector2(xb, za + l * 0.25f), new Vector2(xb - j, za + l * 0.45f),
                new Vector2(xb - j * 0.1f, za + l * 0.7f), new Vector2(xb - j * 0.8f, zb), new Vector2(xa + j * 0.6f, zb), new Vector2(xa, za + l * 0.7f), new Vector2(xa + j * 0.5f, za + l * 0.4f) };
            c.Extrusion(horm, new Vector3(0f, y, 0f), p, esp, new Vector3(90f, 0f, 0f));
            using (c.Detalle())
                for (int i = 0; i < 3; i++)
                {
                    var a = new Vector3(xb - j * 1.2f, y, za + l * (0.2f + 0.3f * i));
                    c.Tubo(Hierro, new[] { a, a + new Vector3(j * 1.4f, 0.02f, 0f), a + new Vector3(j * 1.8f, r.Azar(0f, 0.2f), r.Azar(-0.2f, 0.2f)) }, 0.022f, 4);
                }
        }

        void Varillas(Vector3 p, int n, float largo)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    var a = p + new Vector3(r.Azar(-0.1f, 0.1f), -0.25f, r.Azar(-0.1f, 0.1f));
                    var b = a + new Vector3(r.Azar(-0.1f, 0.1f), largo * r.Azar(0.7f, 1f), r.Azar(-0.1f, 0.1f));
                    c.Tubo(Hierro, new[] { a, b, b + new Vector3(r.Azar(-0.3f, 0.3f), 0.05f, r.Azar(-0.3f, 0.3f)) }, 0.022f, 4);
                }
        }

        void Cascotes(float w, float d, int n, float tam, string solo = null)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    float s = tam * r.Azar(0.5f, 1f);
                    c.Caja(solo ?? (i % 3 == 0 ? muro : i % 3 == 1 ? horm : oscuro), new Vector3(r.Azar(-w, w) * 0.48f, s * 0.3f, r.Azar(-d, d) * 0.55f), new Vector3(s, s * 0.55f, s * 0.75f), 0.03f, new Vector3(r.Azar(-12f, 12f), r.Azar(0f, 180f), r.Azar(-12f, 12f)));
                }
        }
    }
}
