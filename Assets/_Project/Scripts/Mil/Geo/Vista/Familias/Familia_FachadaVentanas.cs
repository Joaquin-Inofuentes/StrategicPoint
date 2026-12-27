using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Paño de fachada (frente hacia +Z). E: pisos, cols, ventana (vertical|apaisada|arco|persianas|doble|francesa),
    // remate (cornisa|parapeto|fronton|escalonado|curvo|mansarda|almenas|alero), saliente (nada|central|ala|pilastras)
    [FamiliaMil("fachada_ventanas", "urbano_modular")]
    public sealed class Familia_FachadaVentanas : IFamiliaGeo
    {
        static void B(ConstructorGeo c, string m, float x, float y, float z, float w, float h, float d) =>
            c.Pieza(MallasMil.BiselRedondo(new Vector3(w, h, d), 0f, 0), m, new Vector3(x, y, z));

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string ventana = f.S("ventana", "vertical"), remate = f.S("remate", "cornisa"), saliente = f.S("saliente", "nada");
            int pisos = f.I("pisos", 3), cols = f.I("cols", 3);
            float W = f.Ancho, hp = f.F("hp", 3f), H = pisos * hp, e = 0.36f, bay = W / cols;
            string muro = c.Mat("m1", "yeso"), moldura = c.Mat("m2", "hormigon"), vidrio = "vidrio", madera = c.Mat("m3", "madera_oscura");

            float frac = ventana == "apaisada" ? 0.76f : ventana == "doble" ? 0.72f : ventana == "francesa" ? 0.52f : ventana == "persianas" ? 0.4f : 0.5f;
            float ante = ventana == "francesa" ? 0.25f : ventana == "apaisada" ? 1.1f : 0.85f;
            float hv = ventana == "francesa" ? hp - 0.75f : ventana == "apaisada" ? 1.2f : hp * 0.56f;
            float vw = bay * frac, pilar = bay - vw;

            // Vidrio continuo hundido, franjas de antepecho/dintel y machones.
            B(c, vidrio, 0f, H * 0.5f, -0.08f, W - 0.1f, H - 0.1f, 0.06f);
            for (int p = 0; p <= pisos; p++)
            {
                float y0 = p == 0 ? 0f : (p - 1) * hp + ante + hv, y1 = p == pisos ? H : p * hp + ante;
                B(c, muro, 0f, (y0 + y1) * 0.5f, 0f, W, y1 - y0, e);
            }
            for (int i = 0; i <= cols; i++)
            {
                float x0 = i == 0 ? -W * 0.5f : -W * 0.5f + i * bay - pilar * 0.5f, x1 = i == cols ? W * 0.5f : -W * 0.5f + i * bay + pilar * 0.5f;
                B(c, muro, (x0 + x1) * 0.5f, H * 0.5f, 0.012f, x1 - x0, H - 0.002f, e);
            }
            c.Caja(moldura, new Vector3(0f, 0.2f, 0.03f), new Vector3(W + 0.08f, 0.4f, e + 0.12f), 0.04f);

            for (int p = 0; p < pisos; p++)
                for (int i = 0; i < cols; i++)
                {
                    float x = -W * 0.5f + (i + 0.5f) * bay, yb = p * hp + ante, yt = yb + hv;
                    using (c.Detalle()) B(c, moldura, x, yb - 0.03f, e * 0.5f, vw + 0.16f, 0.09f, 0.18f);
                    using (c.Fino())
                    {
                        B(c, madera, x, (yb + yt) * 0.5f, -0.02f, ventana == "doble" ? 0.18f : 0.06f, hv, 0.07f);
                        B(c, madera, x, yb + hv * 0.66f, -0.025f, vw, 0.05f, 0.05f);
                    }
                    if (ventana == "arco")
                    {
                        float r = vw * 0.5f, fl = Mathf.Min(r, hv * 0.45f);
                        for (int s = -1; s <= 1; s += 2)
                        {
                            var cont = new Vector2[7];
                            cont[0] = new Vector2(s * r, yt + 0.02f);
                            for (int k = 0; k <= 5; k++) { float g = k / 5f * Mathf.PI * 0.5f; cont[k + 1] = new Vector2(s * r * Mathf.Cos(g), yt - fl + fl * Mathf.Sin(g) + (k == 5 ? 0.02f : 0f)); }
                            c.Extrusion(muro, new Vector3(x, 0f, 0.02f), cont, e - 0.08f, default, 0f);
                        }
                        using (c.Detalle()) c.Arco(moldura, new Vector3(x, yt - fl, e * 0.5f + 0.02f), vw - 0.04f, fl, 0.11f, 0.08f, default, 8);
                    }
                    else using (c.Detalle()) B(c, moldura, x, yt + 0.05f, e * 0.5f, vw + 0.1f, 0.12f, 0.1f);
                    if (ventana == "persianas")
                        using (c.Detalle())
                            for (int s = -1; s <= 1; s += 2) B(c, madera, x + s * (vw * 0.75f), (yb + yt) * 0.5f, e * 0.5f + 0.05f, vw * 0.48f, hv, 0.07f);
                    if (ventana == "francesa")
                        using (c.Detalle())
                        {
                            c.Tubo(madera, new[] { new Vector3(x - vw * 0.55f, yb + 0.95f, e * 0.5f + 0.06f), new Vector3(x + vw * 0.55f, yb + 0.95f, e * 0.5f + 0.06f) }, 0.035f, 6);
                            for (int k = 0; k < 4; k++) B(c, madera, x - vw * 0.45f + k * vw * 0.3f, yb + 0.45f, e * 0.5f + 0.06f, 0.035f, 1f, 0.035f);
                            B(c, moldura, x, yb, e * 0.5f, vw + 0.14f, 0.1f, 0.2f);
                        }
                }

            if (saliente == "central")
            {
                float aw = bay * (cols % 2 == 0 ? 2f : 1f) + 0.1f, y0 = hp, h = H - hp;
                c.Caja(muro, new Vector3(0f, y0 + h * 0.5f, 0.55f), new Vector3(aw, h, 0.8f), 0.04f);
                for (int p = 1; p < pisos; p++)
                {
                    B(c, vidrio, 0f, p * hp + hp * 0.55f, 0.96f, aw - 0.45f, hp * 0.56f, 0.04f);
                    using (c.Detalle()) { B(c, moldura, 0f, p * hp + 0.05f, 0.57f, aw + 0.14f, 0.16f, 0.9f); B(c, madera, 0f, p * hp + hp * 0.55f, 0.985f, 0.07f, hp * 0.56f, 0.04f); }
                }
                for (int s = -1; s <= 1; s += 2) c.Extrusion(moldura, new Vector3(s * aw * 0.35f, y0, 0.15f), new[] { new Vector2(0f, 0f), new Vector2(0f, -0.8f), new Vector2(0.75f, 0f) }, 0.2f, new Vector3(0f, -90f, 0f), 0.02f);
            }
            else if (saliente == "ala")
            {
                float aw = bay * 1.05f, x = -W * 0.5f - aw * 0.5f + 0.02f, h = H - hp;
                B(c, muro, x, h * 0.5f, 0.3f, aw, h, 0.9f);
                for (int p = 0; p < pisos - 1; p++) B(c, vidrio, x, p * hp + hp * 0.55f, 0.76f, aw * 0.45f, hp * 0.5f, 0.04f);
                c.Caja(moldura, new Vector3(x, h + 0.08f, 0.3f), new Vector3(aw + 0.14f, 0.2f, 1.04f), 0.04f);
            }
            else if (saliente == "pilastras")
                for (int i = 0; i <= cols; i++)
                {
                    float x = Mathf.Clamp(-W * 0.5f + i * bay, -W * 0.5f + 0.2f, W * 0.5f - 0.2f);
                    c.Cilindro(moldura, new Vector3(x, H * 0.5f, e * 0.5f + 0.1f), 0.17f, H, default, 8);
                    using (c.Detalle()) { B(c, moldura, x, H - 0.1f, e * 0.5f + 0.1f, 0.46f, 0.2f, 0.42f); B(c, moldura, x, 0.45f, e * 0.5f + 0.1f, 0.46f, 0.3f, 0.42f); }
                }

            if (remate == "cornisa")
            {
                B(c, moldura, 0f, H + 0.06f, 0.08f, W + 0.2f, 0.16f, e + 0.22f);
                c.Caja(moldura, new Vector3(0f, H + 0.24f, 0.14f), new Vector3(W + 0.44f, 0.22f, e + 0.42f), 0.07f);
                using (c.Detalle()) for (int i = 0; i < cols * 3; i++) B(c, moldura, -W * 0.5f + (i + 0.5f) * bay / 3f, H - 0.09f, e * 0.5f + 0.09f, 0.14f, 0.18f, 0.2f);
            }
            else if (remate == "parapeto")
            {
                B(c, muro, 0f, H + 0.45f, 0f, W, 0.9f, e * 0.8f);
                c.Caja(moldura, new Vector3(0f, H + 0.95f, 0f), new Vector3(W + 0.16f, 0.16f, e + 0.12f), 0.05f);
                c.Caja(moldura, new Vector3(0f, H, 0.04f), new Vector3(W + 0.1f, 0.18f, e + 0.16f), 0.05f);
                using (c.Detalle()) for (int i = 0; i <= cols; i++) B(c, moldura, Mathf.Clamp(-W * 0.5f + i * bay, -W * 0.5f + 0.18f, W * 0.5f - 0.18f), H + 0.55f, e * 0.5f - 0.04f, 0.34f, 1f, 0.12f);
            }
            else if (remate == "fronton")
            {
                float fh = W * 0.24f;
                c.Extrusion(muro, new Vector3(0f, H, 0f), new[] { new Vector2(-W * 0.5f, 0f), new Vector2(W * 0.5f, 0f), new Vector2(0f, fh) }, e, default, 0.02f);
                c.Barrido(moldura, new[] { new Vector2(-0.3f, -0.08f), new Vector2(0.3f, -0.08f), new Vector2(0.3f, 0.1f), new Vector2(-0.3f, 0.1f) },
                    new[] { new Vector3(-W * 0.5f - 0.2f, H, 0f), new Vector3(0f, H + fh + 0.08f, 0f), new Vector3(W * 0.5f + 0.2f, H, 0f) });
                B(c, moldura, 0f, H + 0.02f, 0.05f, W + 0.3f, 0.18f, e + 0.2f);
                c.Cilindro(vidrio, new Vector3(0f, H + fh * 0.38f, e * 0.5f), fh * 0.18f, 0.06f, new Vector3(90f, 0f, 0f), 14);
                using (c.Detalle()) c.Toro(moldura, new Vector3(0f, H + fh * 0.38f, e * 0.5f + 0.03f), fh * 0.2f, 0.05f, new Vector3(90f, 0f, 0f), 14, 5);
            }
            else if (remate == "escalonado")
            {
                float a = W * 0.5f;
                c.Extrusion(muro, new Vector3(0f, H, 0f), new[] { new Vector2(-a, 0f), new Vector2(a, 0f), new Vector2(a, 0.5f), new Vector2(a * 0.66f, 0.5f), new Vector2(a * 0.66f, 1.2f), new Vector2(a * 0.33f, 1.2f), new Vector2(a * 0.33f, 2f), new Vector2(-a * 0.33f, 2f), new Vector2(-a * 0.33f, 1.2f), new Vector2(-a * 0.66f, 1.2f), new Vector2(-a * 0.66f, 0.5f), new Vector2(-a, 0.5f) }, e, default, 0.03f);
                B(c, moldura, 0f, H, 0.05f, W + 0.2f, 0.2f, e + 0.2f);
                for (int s = -1; s <= 1; s += 2) { B(c, moldura, s * a * 0.83f, H + 0.54f, 0f, a * 0.36f, 0.12f, e + 0.14f); B(c, moldura, s * a * 0.5f, H + 1.24f, 0f, a * 0.36f, 0.12f, e + 0.14f); }
                c.Caja(moldura, new Vector3(0f, H + 2.05f, 0f), new Vector3(a * 0.72f, 0.14f, e + 0.14f), 0.04f);
            }
            else if (remate == "curvo")
            {
                var cont = new Vector2[13];
                for (int k = 0; k <= 12; k++) { float g = Mathf.PI * k / 12f; cont[k] = new Vector2(Mathf.Cos(g) * W * 0.36f, Mathf.Sin(g) * W * 0.2f); }
                c.Extrusion(muro, new Vector3(0f, H + 0.3f, 0f), cont, e, default, 0.02f);
                B(c, muro, 0f, H + 0.15f, 0f, W, 0.34f, e - 0.02f);
                c.Arco(moldura, new Vector3(0f, H + 0.3f, 0f), W * 0.72f - 0.06f, W * 0.2f - 0.03f, 0.16f, e + 0.14f, default, 14);
                B(c, moldura, 0f, H, 0.05f, W + 0.2f, 0.18f, e + 0.2f);
                for (int s = -1; s <= 1; s += 2) c.Esfera(moldura, new Vector3(s * (W * 0.5f - 0.2f), H + 0.52f, 0f), Vector3.one * 0.22f, default, 10);
            }
            else if (remate == "mansarda")
            {
                string teja = c.Mat("m3", "madera_oscura");
                c.Extrusion(teja, new Vector3(0f, H, 0f), new[] { new Vector2(-e * 0.5f, 0f), new Vector2(e * 0.5f + 0.1f, 0f), new Vector2(e * 0.5f - 0.35f, 1.7f), new Vector2(-e * 0.5f - 0.5f, 2.1f), new Vector2(-e * 0.5f - 0.5f, 0f) }, W, new Vector3(0f, -90f, 0f), 0.04f);
                c.Caja(moldura, new Vector3(0f, H, 0.08f), new Vector3(W + 0.3f, 0.2f, e + 0.3f), 0.06f);
                for (int i = 0; i < cols; i++)
                {
                    float x = -W * 0.5f + (i + 0.5f) * bay;
                    B(c, muro, x, H + 0.7f, -0.05f, 0.9f, 1.2f, 0.45f);
                    B(c, vidrio, x, H + 0.72f, 0.19f, 0.55f, 0.75f, 0.04f);
                    c.Extrusion(moldura, new Vector3(x, H + 1.28f, -0.05f), new[] { new Vector2(-0.6f, 0f), new Vector2(0.6f, 0f), new Vector2(0f, 0.45f) }, 0.6f, default, 0f);
                }
            }
            else if (remate == "almenas")
            {
                B(c, muro, 0f, H + 0.2f, 0f, W, 0.4f, e);
                int n = cols * 2 + 1; float aw = W / (n * 2 - 1);
                for (int i = 0; i < n; i++) c.Caja(moldura, new Vector3(-W * 0.5f + aw * (i * 2 + 0.5f), H + 0.72f, 0f), new Vector3(aw, 0.66f, e + 0.04f), 0.03f);
            }
            else
            {
                string teja = c.Mat("m3", "madera_oscura");
                c.Caja(teja, new Vector3(0f, H + 0.3f, 0.45f), new Vector3(W + 0.5f, 0.14f, 1.45f), 0.04f, new Vector3(20f, 0f, 0f));
                B(c, muro, 0f, H + 0.25f, -0.05f, W, 0.5f, e * 0.7f);
                using (c.Detalle())
                    for (int i = 0; i <= cols * 2; i++) B(c, madera, -W * 0.5f + 0.08f + i * (W - 0.16f) / (cols * 2), H + 0.08f, 0.42f, 0.12f, 0.18f, 0.8f);
                for (int i = 0; i <= cols * 3; i++) c.Cilindro(teja, new Vector3(-W * 0.5f - 0.2f + i * (W + 0.4f) / (cols * 3), H + 0.38f, 0.43f), 0.07f, 1.45f, new Vector3(110f, 0f, 0f), 6, 0f);
            }
            c.ColisionCaja(new Vector3(0f, H * 0.5f, 0f), new Vector3(W, H, e));
        }
    }
}
