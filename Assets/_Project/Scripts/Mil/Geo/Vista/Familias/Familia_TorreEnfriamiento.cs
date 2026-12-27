using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Torres de refrigeración y ventiladores. E: tipo (hiper|doble|cono|celdas|redonda|madera|aero|mural), n (celdas/ventiladores)
    [FamiliaMil("torre_enfriamiento", "industrial")]
    public sealed class Familia_TorreEnfriamiento : IFamiliaGeo
    {
        ConstructorGeo c;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Cáscara abierta (cara exterior, interior y los dos labios) a partir de radios por altura.
        void Cascara(string m, Vector3 pos, float[] radios, float[] ys, float esp, int lados)
        {
            var f = new Forma { Curva = true };
            int n = c.Lados(lados), k = radios.Length, vueltas = 2 * k;
            for (int a = 0; a < vueltas; a++)
            {
                int j = a < k ? a : vueltas - 1 - a;
                float r = radios[j] - (a < k ? 0f : esp);
                for (int i = 0; i < n; i++) { var d = G.Eje(Vector3.up, i * 360f / n) * Vector3.forward; f.P(d * r + Vector3.up * ys[j]); }
            }
            for (int a = 0; a < vueltas; a++)
                for (int i = 0; i < n; i++)
                {
                    int b = (a + 1) % vueltas, i1 = (i + 1) % n;
                    f.Cuad(a * n + i, a * n + i1, b * n + i1, b * n + i);
                }
            c.Pieza(f.Orientar(), m, pos);
        }

        void Hiperboloide(Vector3 centro, float rb, float H, float cintura, float boca, int pilares, int lados, string cuerpo, string oscuro, string banda)
        {
            float y0 = H * 0.09f, yc = H * 0.74f;
            const int N = 9;
            var rs = new float[N]; var ys = new float[N];
            for (int i = 0; i < N; i++)
            {
                float y = Mathf.Lerp(y0, H, i / (float)(N - 1));
                float t = y < yc ? (yc - y) / (yc - y0) : (y - yc) / (H - yc);
                float borde = y < yc ? rb * 0.93f : boca;
                rs[i] = Mathf.Sqrt(cintura * cintura + (borde * borde - cintura * cintura) * t * t); ys[i] = y;
            }
            Cascara(cuerpo, centro, rs, ys, rb * 0.05f, lados);
            c.Toro(oscuro, centro + Vector3.up * H, boca - rb * 0.02f, rb * 0.035f, default, lados, 5);
            using (c.Detalle()) c.Toro(banda, centro + Vector3.up * (H * 0.9f), rs[N - 2] + 0.03f, rb * 0.025f, default, lados, 4);
            c.Cilindro(oscuro, centro + Vector3.up * 0.12f, rb * 1.06f, 0.24f, default, lados, 0.04f);
            c.Cilindro("agua", centro + Vector3.up * 0.27f, rb * 0.9f, 0.06f, default, lados, 0f);
            for (int i = 0; i < pilares; i++)
            {
                var a = G.Eje(Vector3.up, i * 360f / pilares) * Vector3.forward;
                var b = G.Eje(Vector3.up, (i + 0.7f) * 360f / pilares) * Vector3.forward;
                var d = G.Eje(Vector3.up, (i - 0.7f) * 360f / pilares) * Vector3.forward;
                c.Tubo(cuerpo, new[] { centro + a * rb + Vector3.up * 0.2f, centro + b * rs[0] * 0.98f + Vector3.up * (y0 + 0.1f) }, rb * 0.028f, 5);
                using (c.Detalle()) c.Tubo(cuerpo, new[] { centro + a * rb + Vector3.up * 0.2f, centro + d * rs[0] * 0.98f + Vector3.up * (y0 + 0.1f) }, rb * 0.028f, 5);
            }
            c.ColisionCapsula(centro + Vector3.up * H * 0.5f, rb * 0.85f, H);
        }

        // Boca de ventilador mirando hacia arriba, con aspas y cubo.
        void Ventilador(Vector3 p, float r, float alto, string boca, string oscuro, Vector3 giro = default, int aspas = 5, int lados = 14)
        {
            using (c.Grupo(p, giro))
            {
                Cascara(boca, Vector3.zero, new[] { r * 1.08f, r, r * 1.05f }, new[] { 0f, alto * 0.45f, alto }, r * 0.09f, lados);
                c.Cilindro(oscuro, V(0f, alto * 0.55f, 0f), r * 0.18f, alto * 0.3f, default, 8);
                c.Cilindro(oscuro, V(0f, alto * 0.12f, 0f), r * 0.98f, alto * 0.08f, default, lados, 0f);
                using (c.Detalle())
                {
                    c.Cilindro(oscuro, V(0f, alto * 0.3f, 0f), r * 0.07f, alto * 0.4f, default, 6, 0f);
                    for (int i = 0; i < aspas; i++)
                        using (c.Grupo(V(0f, alto * 0.62f, 0f), V(0f, i * 360f / aspas, 0f))) c.Caja(boca, V(0f, 0f, r * 0.52f), V(r * 0.3f, 0.04f, r * 0.8f), 0.01f, V(0f, 0f, 18f));
                    c.Caja(oscuro, V(0f, alto, 0f), V(r * 2f, 0.05f, 0.07f), 0.01f);
                    c.Caja(oscuro, V(0f, alto, 0f), V(0.07f, 0.05f, r * 2f), 0.01f);
                }
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            string tipo = f.S("tipo", "hiper");
            int n = f.I("n", 2), patas = f.I("patas", 12);
            float W = f.Ancho, H = f.Alto, D = f.Fondo;
            string cuerpo = c.Mat("m1", "hormigon"), oscuro = c.Mat("m2", "hormigon_oscuro"), banda = c.Mat("m3", "pintura_roja");

            if (tipo == "hiper")
                Hiperboloide(Vector3.zero, W * 0.47f, H, W * 0.47f * f.F("cintura", 0.58f), W * 0.47f * f.F("boca", 0.66f), patas, 24, cuerpo, oscuro, banda);
            else if (tipo == "doble")
            {
                float r = D * 0.47f;
                Hiperboloide(V(-W * 0.5f + r * 1.06f, 0f, 0f), r, H, r * 0.56f, r * 0.64f, 8, 18, cuerpo, oscuro, banda);
                Hiperboloide(V(W * 0.5f - r * 0.85f, 0f, 0f), r * 0.78f, H * 0.66f, r * 0.45f, r * 0.52f, 8, 16, cuerpo, oscuro, banda);
                c.Tubo(oscuro, new[] { V(-W * 0.5f + r * 1.9f, 0.55f, 0f), V(W * 0.5f - r * 1.5f, 0.55f, 0f) }, 0.35f, 8);
            }
            else if (tipo == "cono")
            {
                float r = W * 0.5f;
                c.Cilindro(oscuro, V(0f, H * 0.08f, 0f), r, H * 0.16f, default, 16);
                using (c.Detalle())
                    for (int i = 0; i < 8; i++) { var d = G.Eje(Vector3.up, i * 45f) * Vector3.forward; c.Caja("acero_oscuro", d * r * 0.99f + Vector3.up * H * 0.08f, V(r * 0.45f, H * 0.11f, 0.12f), 0.02f, V(0f, i * 45f, 0f)); }
                Cascara(cuerpo, Vector3.zero, new[] { r * 0.95f, r * 0.82f, r * 0.7f, r * 0.62f }, new[] { H * 0.15f, H * 0.42f, H * 0.7f, H }, r * 0.07f, 20);
                for (int i = 0; i < 3; i++) c.Toro(i == 2 ? banda : oscuro, V(0f, H * (0.42f + 0.28f * i), 0f), r * (i == 0 ? 0.82f : i == 1 ? 0.7f : 0.62f) + 0.02f, 0.1f, default, 20, 5);
                using (c.Detalle()) c.Escalera("acero_oscuro", V(0f, 0f, r + 0.7f), 0.9f, H * 0.16f, 1.4f, 6, V(0f, 180f, 0f));
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), r * 0.85f, H);
            }
            else if (tipo == "celdas")
            {
                float paso = W / n, hc = H * 0.74f;
                c.Caja(oscuro, V(0f, 0.25f, 0f), V(W + 0.3f, 0.5f, D + 0.3f), 0.08f);
                for (int i = 0; i < n; i++)
                {
                    float x = -W * 0.5f + paso * (i + 0.5f);
                    c.Caja(cuerpo, V(x, hc * 0.5f + 0.4f, 0f), V(paso - 0.12f, hc - 0.8f, D - 0.3f), 0.05f);
                    c.Caja(oscuro, V(x, hc + 0.02f, 0f), V(paso - 0.04f, 0.18f, D), 0.04f);
                    Ventilador(V(x, hc + 0.1f, 0f), Mathf.Min(paso, D) * 0.4f, H - hc - 0.1f, cuerpo, "acero_oscuro", default, n > 2 ? 4 : 5, n > 2 ? 10 : 14);
                    using (c.Detalle())
                        for (int s = -1; s <= 1; s += 2)
                            for (int k = 0; k < 3; k++) c.Caja("acero_oscuro", V(x, 0.8f + k * hc * 0.17f, s * (D * 0.5f - 0.13f)), V(paso - 0.55f, hc * 0.09f, 0.14f), 0.01f, V(s * 30f, 0f, 0f));
                }
                using (c.Detalle()) c.Tubo(banda, new[] { V(-W * 0.5f - 0.3f, 0.3f, D * 0.5f + 0.2f), V(-W * 0.5f - 0.3f, hc * 0.85f, D * 0.5f + 0.2f), V(W * 0.45f, hc * 0.85f, D * 0.5f + 0.2f), V(W * 0.45f, hc * 0.85f, D * 0.3f) }, 0.18f, 8);
                c.ColisionCaja(V(0f, hc * 0.5f, 0f), V(W, hc, D));
            }
            else if (tipo == "redonda")
            {
                float r = W * 0.5f;
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f + 45f) * Vector3.forward;
                    c.Tubo("acero_oscuro", new[] { d * r * 0.9f, d * r * 0.75f + Vector3.up * H * 0.3f }, 0.1f, 8);
                }
                c.Cilindro(oscuro, V(0f, 0.12f, 0f), r * 1.05f, 0.24f, default, 16);
                c.Revolucion(cuerpo, V(0f, H * 0.26f, 0f), new[] { new Vector2(r * 0.55f, 0f), new Vector2(r * 0.95f, H * 0.08f), new Vector2(r, H * 0.2f), new Vector2(r * 0.82f, H * 0.3f), new Vector2(r, H * 0.42f), new Vector2(r * 0.95f, H * 0.52f), new Vector2(r * 0.68f, H * 0.58f) }, default, 20);
                Ventilador(V(0f, H * 0.82f, 0f), r * 0.66f, H * 0.18f, cuerpo, "acero_oscuro");
                using (c.Detalle()) c.Tubo(banda, new[] { V(r + 0.3f, 0f, 0f), V(r + 0.3f, H * 0.55f, 0f), V(r * 0.85f, H * 0.62f, 0f) }, 0.12f, 8);
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), r * 0.95f, H);
            }
            else if (tipo == "madera")
            {
                string mad = c.Mat("m1", "madera"), viga = c.Mat("m2", "madera_oscura");
                for (int sx = -1; sx <= 1; sx++)
                    for (int sz = -1; sz <= 1; sz += 2) c.Tubo(viga, new[] { V(sx * W * 0.48f, 0f, sz * D * 0.48f), V(sx * W * 0.34f, H * 0.82f, sz * D * 0.34f) }, 0.13f, 6);
                c.Caja("agua", V(0f, 0.15f, 0f), V(W * 1.05f, 0.3f, D * 1.05f), 0.04f);
                for (int k = 0; k < 7; k++)
                {
                    float t = (k + 1) / 8f, a = Mathf.Lerp(W * 0.49f, W * 0.35f, t), b = Mathf.Lerp(D * 0.49f, D * 0.35f, t), y = H * 0.82f * t;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(mad, V(0f, y, s * b), V(a * 2f + 0.2f, H * 0.055f, 0.08f), 0.01f, V(s * 32f, 0f, 0f));
                        c.Caja(mad, V(s * a, y, 0f), V(0.08f, H * 0.055f, b * 2f + 0.2f), 0.01f, V(0f, 0f, -s * 32f));
                    }
                }
                c.Caja(viga, V(0f, H * 0.83f, 0f), V(W * 0.78f, 0.18f, D * 0.78f), 0.04f);
                using (c.Detalle())
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        c.Tubo(viga, new[] { V(-W * 0.38f, H * 0.95f, sz * D * 0.38f), V(W * 0.38f, H * 0.95f, sz * D * 0.38f) }, 0.04f, 5);
                        for (int sx = -1; sx <= 1; sx++) c.Tubo(viga, new[] { V(sx * W * 0.38f, H * 0.84f, sz * D * 0.38f), V(sx * W * 0.38f, H * 0.95f, sz * D * 0.38f) }, 0.04f, 5);
                    }
                }
                Ventilador(V(0f, H * 0.83f, 0f), Mathf.Min(W, D) * 0.24f, H * 0.17f, mad, viga);
                c.ColisionCaja(V(0f, H * 0.42f, 0f), V(W * 0.85f, H * 0.84f, D * 0.85f));
            }
            else if (tipo == "aero")
            {
                float paso = W / n, ym = H * 0.58f;
                for (int i = 0; i <= n; i++)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float x = -W * 0.5f + paso * i;
                        c.Caja("hormigon", V(x, 0.15f, s * D * 0.45f), V(0.6f, 0.3f, 0.6f), 0.05f);
                        c.Caja("acero_oscuro", V(x, ym * 0.5f, s * D * 0.45f), V(0.22f, ym, 0.22f), 0.03f);
                        using (c.Detalle()) if (i < n) c.Tubo("acero_oscuro", new[] { V(x, 0.3f, s * D * 0.45f), V(x + paso, ym, s * D * 0.45f) }, 0.05f, 5);
                    }
                for (int i = 0; i < n; i++) Ventilador(V(-W * 0.5f + paso * (i + 0.5f), ym - H * 0.14f, 0f), Mathf.Min(paso, D) * 0.4f, H * 0.14f, cuerpo, "acero_oscuro");
                c.Caja(cuerpo, V(0f, ym + H * 0.06f, 0f), V(W + 0.4f, H * 0.12f, D), 0.06f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(cuerpo, V(0f, H * 0.85f, s * D * 0.25f), V(W, 0.14f, D * 0.6f), 0.03f, V(s * Mathf.Atan2(H * 0.3f, D * 0.5f) * Mathf.Rad2Deg, 0f, 0f));
                    c.Tubo(banda, new[] { V(-W * 0.5f, H * 0.73f, s * D * 0.52f), V(W * 0.5f, H * 0.73f, s * D * 0.52f) }, H * 0.035f, 8);
                }
                c.Tubo(banda, new[] { V(-W * 0.55f, H, 0f), V(W * 0.55f, H, 0f) }, H * 0.05f, 10);
                c.ColisionCaja(V(0f, H * 0.75f, 0f), V(W, H * 0.5f, D));
            }
            else // mural: pared de ventiladores grandes mirando al frente
            {
                float paso = W / n, r = Mathf.Min(paso, H - 0.8f) * 0.43f, cy = H - paso * 0.5f;
                c.Caja(oscuro, V(0f, 0.2f, 0f), V(W + 0.2f, 0.4f, D * 1.3f), 0.06f);
                for (int i = 0; i <= n; i++) c.Caja(cuerpo, V(-W * 0.5f + paso * i, H * 0.5f + 0.1f, 0f), V(0.22f, H - 0.2f, D * 0.8f), 0.03f);
                c.Caja(cuerpo, V(0f, H, 0f), V(W + 0.3f, 0.22f, D), 0.05f);
                c.Caja(cuerpo, V(0f, cy - paso * 0.5f, 0f), V(W, 0.16f, D * 0.8f), 0.03f);
                c.Caja("acero_oscuro", V(0f, (cy - paso * 0.5f) * 0.5f + 0.2f, 0f), V(W - 0.2f, cy - paso * 0.5f - 0.2f, D * 0.3f), 0.03f);
                for (int i = 0; i < n; i++)
                {
                    float x = -W * 0.5f + paso * (i + 0.5f);
                    for (int s = -1; s <= 1; s += 2) c.Caja(cuerpo, V(x, cy + s * (r + paso * 0.04f), 0f), V(paso, paso * 0.14f, D * 0.35f), 0.02f);
                    Ventilador(V(x, cy, -D * 0.2f), r, D * 0.4f, banda, "acero_oscuro", V(90f, 0f, 0f));
                }
                c.ColisionCaja(V(0f, H * 0.5f, 0f), V(W, H, D));
            }
        }
    }
}
