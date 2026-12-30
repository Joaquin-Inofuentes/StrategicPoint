using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Azotea (losa baja) con borde y equipos. E: borde (parapeto|baranda|almenas|sin|alto), aires, tanque (nada|patas|cubico|horizontal|gemelos),
    // caseta (0|1), extra (nada|antena|parabolica|paneles|claraboya|ductos|cartel|torre)
    [FamiliaMil("techo_plano_equipos", "urbano_modular")]
    public sealed class Familia_TechoPlanoEquipos : IFamiliaGeo
    {
        static void B(ConstructorGeo c, string m, float x, float y, float z, float w, float h, float d) =>
            c.Pieza(MallasMil.BiselRedondo(new Vector3(w, h, d), 0f, 0), m, new Vector3(x, y, z));

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string borde = f.S("borde", "parapeto"), tanque = f.S("tanque", "nada"), extra = f.S("extra", "nada");
            int aires = f.I("aires", 2), caseta = f.I("caseta", 0);
            float W = f.Ancho, D = f.Fondo, L = 0.4f, a = W * 0.5f, b = D * 0.5f;
            string losa = c.Mat("m1", "hormigon"), oscuro = c.Mat("m2", "acero_oscuro"), chapa = c.Mat("m3", "metal_claro"), rojo = extra == "paneles" ? chapa : c.Mat("m4", "oxido");

            c.Caja(losa, new Vector3(0f, L * 0.5f, 0f), new Vector3(W, L, D), 0.04f);
            if (borde == "parapeto" || borde == "alto")
            {
                float h = borde == "alto" ? 1.5f : 0.6f;
                for (int s = -1; s <= 1; s += 2)
                {
                    B(c, losa, 0f, L + h * 0.5f, s * (b - 0.11f), W, h, 0.22f);
                    B(c, losa, s * (a - 0.11f), L + h * 0.5f, 0f, 0.22f, h, D - 0.4f);
                    c.Caja(oscuro, new Vector3(0f, L + h + 0.04f, s * (b - 0.11f)), new Vector3(W + 0.1f, 0.1f, 0.32f), 0.03f);
                    c.Caja(oscuro, new Vector3(s * (a - 0.11f), L + h + 0.04f, 0f), new Vector3(0.32f, 0.1f, D - 0.3f), 0.03f);
                }
            }
            else if (borde == "baranda")
            {
                var p = new[] { new Vector3(-a + 0.1f, 0f, -b + 0.1f), new Vector3(a - 0.1f, 0f, -b + 0.1f), new Vector3(a - 0.1f, 0f, b - 0.1f), new Vector3(-a + 0.1f, 0f, b - 0.1f) };
                for (int i = 0; i < 4; i++)
                {
                    Vector3 u = p[i], v = p[(i + 1) % 4];
                    c.Tubo(oscuro, new[] { u + Vector3.up * (L + 1f), v + Vector3.up * (L + 1f) }, 0.04f, 6);
                    using (c.Detalle()) c.Tubo(oscuro, new[] { u + Vector3.up * (L + 0.55f), v + Vector3.up * (L + 0.55f) }, 0.025f, 4);
                    int n = Mathf.Max(2, Mathf.RoundToInt((v - u).magnitude / 1.4f));
                    for (int k = 0; k < n; k++) { var q = Vector3.Lerp(u, v, k / (float)n); B(c, oscuro, q.x, L + 0.5f, q.z, 0.06f, 1.04f, 0.06f); }
                }
            }
            else if (borde == "almenas")
            {
                int n = Mathf.RoundToInt(W / 1.2f), m = Mathf.RoundToInt(D / 1.2f);
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int i = 0; i < n; i++) c.Caja(losa, new Vector3(-a + (i + 0.5f) * W / n, L + 0.35f, s * (b - 0.13f)), new Vector3(W / n * 0.55f, 0.72f, 0.26f), 0.03f);
                    for (int i = 1; i < m - 1; i++) c.Caja(losa, new Vector3(s * (a - 0.13f), L + 0.35f, -b + (i + 0.5f) * D / m), new Vector3(0.26f, 0.72f, D / m * 0.55f), 0.03f);
                }
            }
            else
                for (int s = -1; s <= 1; s += 2) { c.Caja(oscuro, new Vector3(0f, L, s * (b - 0.06f)), new Vector3(W + 0.1f, 0.14f, 0.18f), 0.03f); c.Caja(oscuro, new Vector3(s * (a - 0.06f), L, 0f), new Vector3(0.18f, 0.14f, D + 0.1f), 0.03f); }

            // Aires acondicionados en la franja delantera.
            for (int i = 0; i < aires; i++)
            {
                float x = -a + 1f + i * Mathf.Min(1.5f, (W - 2f) / Mathf.Max(1, aires - 1)), z = b - 1.1f;
                B(c, oscuro, x, L + 0.08f, z, 1.05f, 0.18f, 0.6f);
                c.Caja(chapa, new Vector3(x, L + 0.55f, z), new Vector3(1.1f, 0.78f, 0.8f), 0.05f);
                c.Cilindro(oscuro, new Vector3(x, L + 0.97f, z), 0.3f, 0.08f, default, 10);
                using (c.Detalle()) for (int k = 0; k < 4; k++) B(c, oscuro, x, L + 0.33f + k * 0.15f, z + 0.41f, 0.85f, 0.05f, 0.03f);
            }

            float tx = a - 1.5f, tz = -b + 1.5f;
            if (tanque == "patas")
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2) c.Tubo(oscuro, new[] { new Vector3(tx + s * 0.75f, L - 0.05f, tz + t * 0.75f), new Vector3(tx + s * 0.6f, L + 1.7f, tz + t * 0.6f) }, 0.07f, 6);
                B(c, oscuro, tx, L + 1.7f, tz, 1.7f, 0.14f, 1.7f);
                c.Cilindro(rojo, new Vector3(tx, L + 2.6f, tz), 0.9f, 1.7f, default, 16);
                c.Tronco(oscuro, new Vector3(tx, L + 3.65f, tz), 1f, 0.08f, 0.45f, default, 16);
                using (c.Detalle()) for (int k = 0; k < 3; k++) c.Toro(oscuro, new Vector3(tx, L + 2f + k * 0.6f, tz), 0.91f, 0.035f, default, 16, 4);
            }
            else if (tanque == "cubico")
            {
                B(c, oscuro, tx, L + 0.15f, tz, 1.9f, 0.34f, 1.9f);
                c.Caja(chapa, new Vector3(tx, L + 1.2f, tz), new Vector3(2.1f, 1.8f, 2.1f), 0.12f);
                c.Cilindro(oscuro, new Vector3(tx, L + 2.16f, tz), 0.3f, 0.14f, default, 10);
                using (c.Detalle()) for (int s = -1; s <= 1; s++) B(c, chapa, tx + s * 0.6f, L + 1.2f, tz + 1.07f, 0.1f, 1.7f, 0.06f);
            }
            else if (tanque == "horizontal")
            {
                for (int s = -1; s <= 1; s += 2) B(c, oscuro, tx - 0.4f + s * 0.9f, L + 0.45f, tz, 0.25f, 0.95f, 1f);
                c.Cilindro(chapa, new Vector3(tx - 0.4f, L + 1.45f, tz), 0.7f, 2.8f, new Vector3(0f, 0f, 90f), 16, 0.25f);
                using (c.Detalle()) c.Tubo(rojo, new[] { new Vector3(tx - 0.4f, L + 2.1f, tz), new Vector3(tx - 0.4f, L + 2.4f, tz), new Vector3(tx - 0.4f, L + 2.4f, tz + 1.1f), new Vector3(tx - 0.4f, L - 0.05f, tz + 1.1f) }, 0.08f, 8);
            }
            else if (tanque == "gemelos")
                for (int k = 0; k < 2; k++)
                {
                    float x = tx - k * 1.5f;
                    c.Cilindro(oscuro, new Vector3(x, L + 0.1f, tz), 0.7f, 0.24f, default, 14);
                    c.Cilindro(chapa, new Vector3(x, L + 1.1f, tz), 0.65f, 1.8f, default, 14);
                    c.Cupula(chapa, new Vector3(x, L + 1.98f, tz), 0.64f, 0.35f, default, 14);
                }

            float cx = -a + 1.6f, cz = -b + 1.6f;
            if (caseta == 1)
            {
                c.Caja(losa, new Vector3(cx, L + 1.3f, cz), new Vector3(2.4f, 2.6f, 2.4f), 0.05f);
                c.Caja(oscuro, new Vector3(cx, L + 2.66f, cz), new Vector3(2.7f, 0.18f, 2.7f), 0.05f);
                B(c, rojo, cx + 0.3f, L + 1.05f, cz + 1.22f, 0.9f, 2.1f, 0.07f);
                using (c.Detalle()) c.Esfera(chapa, new Vector3(cx + 0.6f, L + 1.05f, cz + 1.29f), Vector3.one * 0.06f, default, 6);
            }

            if (extra == "antena")
            {
                c.Tronco(oscuro, new Vector3(0f, L + 2.4f, -b + 0.9f), 0.09f, 0.04f, 4.8f, default, 8);
                for (int k = 0; k < 4; k++) c.Cilindro(oscuro, new Vector3(0f, L + 2.8f + k * 0.55f, -b + 0.9f), 0.025f, 1.5f - k * 0.25f, new Vector3(0f, 0f, 90f), 6);
                c.Esfera(c.Mat("m4", "oxido"), new Vector3(0f, L + 4.8f, -b + 0.9f), Vector3.one * 0.1f, default, 8);
            }
            else if (extra == "parabolica")
            {
                var o = new Vector3(0.3f, L, 0f);
                c.Cilindro(oscuro, o + Vector3.up * 0.6f, 0.1f, 1.25f, default, 8);
                using (c.Grupo(o + Vector3.up * 1.4f, new Vector3(40f, 20f, 0f)))
                {
                    c.Revolucion(chapa, Vector3.zero, new[] { new Vector2(0.01f, -0.18f), new Vector2(0.5f, -0.08f), new Vector2(0.95f, 0.18f), new Vector2(1.15f, 0.42f), new Vector2(1.05f, 0.42f), new Vector2(0.85f, 0.22f), new Vector2(0.45f, 0.02f), new Vector2(0.01f, -0.06f) }, default, 18);
                    c.Tubo(oscuro, new[] { new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.95f, 0f) }, 0.03f, 6);
                    c.Cilindro(rojo, new Vector3(0f, 0.95f, 0f), 0.09f, 0.2f, default, 8);
                }
            }
            else if (extra == "paneles")
                for (int k = 0; k < 2; k++)
                    for (int i = 0; i < 3; i++)
                    {
                        float x = -1.6f + i * 1.6f, z = -1.4f + k * 1.5f;
                        B(c, oscuro, x, L + 0.28f, z - 0.25f, 0.1f, 0.6f, 0.1f);
                        B(c, oscuro, x, L + 0.08f, z + 0.3f, 0.1f, 0.2f, 0.1f);
                        c.Caja("vidrio", new Vector3(x, L + 0.38f, z), new Vector3(1.4f, 0.07f, 1f), 0.015f, new Vector3(30f, 0f, 0f));
                    }
            else if (extra == "claraboya")
            {
                c.Caja(oscuro, new Vector3(-0.3f, L + 0.2f, 0f), new Vector3(3.4f, 0.42f, 1.9f), 0.04f);
                c.Extrusion("vidrio", new Vector3(-0.3f, L + 0.4f, 0f), new[] { new Vector2(-0.85f, 0f), new Vector2(0.85f, 0f), new Vector2(0f, 0.75f) }, 3.2f, new Vector3(0f, -90f, 0f), 0.02f);
                for (int i = 0; i <= 4; i++)
                    c.Tubo(chapa, new[] { new Vector3(-1.9f + i * 0.8f, L + 0.4f, -0.87f), new Vector3(-1.9f + i * 0.8f, L + 1.17f, 0f), new Vector3(-1.9f + i * 0.8f, L + 0.4f, 0.87f) }, 0.04f, 5);
            }
            else if (extra == "ductos")
            {
                c.Tubo(chapa, new[] { new Vector3(-a + 1f, L - 0.05f, 0f), new Vector3(-a + 1f, L + 0.8f, 0f), new Vector3(-a + 1.4f, L + 1.1f, 0f), new Vector3(0.8f, L + 1.1f, 0f), new Vector3(1.2f, L + 0.8f, 0f), new Vector3(1.2f, L - 0.05f, 0f) }, 0.32f, 10);
                for (int i = 0; i < 3; i++)
                {
                    float x = -0.8f + i * 1.3f;
                    c.Cilindro(chapa, new Vector3(x, L + 0.45f, -1.3f), 0.16f, 0.95f, default, 10);
                    c.Cupula(oscuro, new Vector3(x, L + 1f, -1.3f), 0.3f, 0.2f, default, 10);
                    c.Cilindro(oscuro, new Vector3(x, L + 0.93f, -1.3f), 0.12f, 0.16f, default, 8);
                }
            }
            else if (extra == "cartel")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    B(c, oscuro, s * W * 0.25f, L + 1.3f, b - 0.4f, 0.14f, 2.6f, 0.14f);
                    c.Tubo(oscuro, new[] { new Vector3(s * W * 0.25f, L + 2.2f, b - 0.4f), new Vector3(s * W * 0.25f, L, b - 1.8f) }, 0.05f, 6);
                }
                c.Caja(rojo, new Vector3(0f, L + 3f, b - 0.34f), new Vector3(W * 0.75f, 1.6f, 0.14f), 0.04f);
                using (c.Detalle()) for (int i = 0; i < 6; i++) B(c, chapa, -W * 0.26f + i * W * 0.104f, L + 3f, b - 0.25f, W * 0.06f, i % 2 == 0 ? 1f : 0.7f, 0.05f);
            }
            else if (extra == "torre")
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2) c.Tubo(oscuro, new[] { new Vector3(s * 0.9f, L - 0.05f, t * 0.9f), new Vector3(s * 0.2f, L + 6f, t * 0.2f) }, 0.06f, 5);
                for (int k = 1; k <= 4; k++)
                {
                    float y = k * 1.35f, r = 0.9f - 0.7f * y / 6f;
                    for (int s = -1; s <= 1; s += 2) { B(c, oscuro, 0f, L + y, s * r, r * 2f, 0.07f, 0.07f); B(c, oscuro, s * r, L + y, 0f, 0.07f, 0.07f, r * 2f); }
                }
                c.Cilindro(chapa, new Vector3(0f, L + 6.2f, 0f), 0.35f, 0.5f, default, 10);
                c.Cilindro(rojo, new Vector3(0f, L + 6.8f, 0f), 0.04f, 0.8f, default, 6);
            }
            c.ColisionCaja(new Vector3(0f, L * 0.5f, 0f), new Vector3(W, L, D));
            if (caseta == 1) c.ColisionCaja(new Vector3(cx, L + 1.35f, cz), new Vector3(2.4f, 2.7f, 2.4f));
        }
    }
}
