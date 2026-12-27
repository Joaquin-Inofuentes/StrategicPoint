using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Portales y puntos de aparicion. E: tipo (arco|anillo|plataforma|marco|pilones|grieta|tumba|boca|capsula|tubo)
    [FamiliaMil("portal_aparicion", "modo")]
    public sealed class Familia_PortalAparicion : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string bas = c.Mat("m1", "piedra"), luz = c.Mat("m2", "luz_cian"), det = "acero_oscuro";
            var r = c.Azar(1);
            switch (f.S("tipo", "arco"))
            {
                case "arco":
                {
                    c.Caja("piedra_oscura", new Vector3(0, 0.1f, 0), new Vector3(w, 0.2f, d), 0.05f);
                    float luzw = w * 0.56f, jamba = h * 0.55f, fle = h * 0.27f;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i < 4; i++)
                            c.Caja(bas, new Vector3(s * w * 0.37f, 0.18f + jamba * (i + 0.5f) / 4f, 0), new Vector3(w * 0.18f + (i % 2) * 0.08f, jamba / 4f, d * 0.55f), 0.07f);
                        c.ColisionCaja(new Vector3(s * w * 0.37f, h * 0.4f, 0), new Vector3(w * 0.2f, h * 0.8f, d * 0.55f));
                    }
                    c.Arco(bas, new Vector3(0, jamba + 0.15f, 0), luzw, fle, w * 0.17f, d * 0.55f, default, 14);
                    var p = new Vector2[15];
                    for (int i = 0; i <= 12; i++) { float a = Mathf.PI * i / 12f; p[i] = new Vector2(Mathf.Cos(a) * luzw * 0.5f, jamba + Mathf.Sin(a) * fle); }
                    p[13] = new Vector2(-luzw * 0.5f, 0.18f); p[14] = new Vector2(luzw * 0.5f, 0.18f);
                    c.Extrusion(luz, Vector3.zero, p, 0.08f);
                    break;
                }
                case "anillo":
                {
                    float R = h * 0.44f, cy = h * 0.54f;
                    c.Caja(det, new Vector3(0, h * 0.07f, 0), new Vector3(w * 0.7f, h * 0.14f, d), 0.08f);
                    c.Toro(bas, new Vector3(0, cy, 0), R, h * 0.065f, new Vector3(90, 0, 0), 32, 10);
                    c.Toro(luz, new Vector3(0, cy, 0), R * 0.82f, h * 0.02f, new Vector3(90, 0, 0), 32, 6);
                    c.Cilindro(luz, new Vector3(0, cy, 0), R * 0.55f, 0.05f, new Vector3(90, 0, 0), 28, 0f);
                    c.Toro(luz, new Vector3(0, cy, 0), R * 0.68f, h * 0.012f, new Vector3(90, 0, 0), 28, 5);
                    for (int i = 0; i < 8; i++)
                    {
                        var q = G.Eje(Vector3.forward, i * 45);
                        c.Caja(det, new Vector3(0, cy, 0) + q * new Vector3(0, R, 0), new Vector3(h * 0.09f, h * 0.16f, h * 0.17f), 0.04f, new Vector3(0, 0, i * 45));
                        c.Tubo(det, new[] { new Vector3(0, cy, 0) + q * new Vector3(0, R, 0), new Vector3(0, cy, 0) + q * new Vector3(0, R * 0.5f, 0) }, 0.035f, 5);
                    }
                    break;
                }
                case "plataforma":
                {
                    c.Cilindro(det, new Vector3(0, h * 0.2f, 0), w * 0.5f, h * 0.4f, default, 24, 0.08f);
                    c.Cilindro(bas, new Vector3(0, h * 0.5f, 0), w * 0.38f, h * 0.25f, default, 24, 0.04f);
                    c.Toro(luz, new Vector3(0, h * 0.63f, 0), w * 0.3f, 0.05f, default, 28, 6);
                    c.Toro(luz, new Vector3(0, h * 0.63f, 0), w * 0.16f, 0.04f, default, 20, 6);
                    for (int i = 0; i < 6; i++)
                    {
                        var p = G.Eje(Vector3.up, i * 60) * new Vector3(0, 0, w * 0.44f);
                        c.Caja(det, p + Vector3.up * h * 0.65f, new Vector3(w * 0.1f, h * 0.7f, w * 0.07f), 0.04f, new Vector3(0, i * 60, 0));
                        c.Esfera(luz, p + Vector3.up * h, Vector3.one * w * 0.03f, default, 8);
                    }
                    break;
                }
                case "marco":
                {
                    c.Caja(det, new Vector3(0, 0.08f, d * 0.05f), new Vector3(w, 0.16f, d), 0.03f);
                    var p = new[] { new Vector2(-w * 0.45f, 0), new Vector2(-w * 0.3f, 0), new Vector2(-w * 0.3f, h * 0.78f), new Vector2(-w * 0.2f, h * 0.86f), new Vector2(w * 0.2f, h * 0.86f), new Vector2(w * 0.3f, h * 0.78f), new Vector2(w * 0.3f, 0), new Vector2(w * 0.45f, 0), new Vector2(w * 0.45f, h * 0.84f), new Vector2(w * 0.3f, h), new Vector2(-w * 0.3f, h), new Vector2(-w * 0.45f, h * 0.84f) };
                    c.Extrusion(bas, Vector3.zero, p, d * 0.4f, default, 0.05f);
                    c.Caja(luz, new Vector3(0, h * 0.44f, 0), new Vector3(w * 0.61f, h * 0.84f, 0.05f), 0.01f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i < 4; i++) c.Caja("pintura_amarilla", new Vector3(s * w * 0.375f, h * (0.14f + i * 0.17f), d * 0.21f), new Vector3(w * 0.11f, h * 0.05f, 0.05f), 0.01f, new Vector3(0, 0, s * 25));
                        c.Tubo(det, new[] { new Vector3(s * w * 0.4f, h * 0.7f, -d * 0.15f), new Vector3(s * w * 0.46f, 0.1f, -d * 0.45f) }, 0.09f, 8);
                        c.ColisionCaja(new Vector3(s * w * 0.375f, h * 0.45f, 0), new Vector3(w * 0.15f, h * 0.9f, d * 0.4f));
                    }
                    break;
                }
                case "pilones":
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float x = s * w * 0.4f;
                        c.Tronco(bas, new Vector3(x, h * 0.45f, 0), w * 0.12f, w * 0.05f, h * 0.9f, default, 6);
                        for (int i = 0; i < 3; i++) c.Toro(det, new Vector3(x, h * (0.3f + i * 0.22f), 0), w * (0.11f - i * 0.02f), 0.06f, default, 14, 6);
                        c.Esfera(luz, new Vector3(x, h * 0.95f, 0), Vector3.one * w * 0.07f, default, 12);
                        c.ColisionCapsula(new Vector3(x, h * 0.5f, 0), w * 0.1f, h);
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        var p = new Vector3[11];
                        for (int i = 0; i <= 10; i++) p[i] = new Vector3(-w * 0.4f + w * 0.08f * i, h * (0.95f - k * 0.22f) + (i == 0 || i == 10 ? 0 : r.Azar(-0.16f, 0.16f)), 0);
                        if (k > 0) { p[0].y = p[10].y = h * (0.95f - k * 0.22f); }
                        c.Tubo(luz, p, 0.028f, 5);
                    }
                    break;
                }
                case "grieta":
                {
                    c.Cilindro("tierra", new Vector3(0, 0.06f, 0), w * 0.42f, 0.12f, default, 14);
                    c.Extrusion(luz, new Vector3(0, 0, 0), new[] { new Vector2(-w * 0.05f, 0.08f), new Vector2(w * 0.08f, 0.08f), new Vector2(w * 0.22f, h * 0.35f), new Vector2(w * 0.08f, h * 0.5f), new Vector2(w * 0.2f, h * 0.72f), new Vector2(-w * 0.02f, h), new Vector2(w * 0.02f, h * 0.75f), new Vector2(-w * 0.2f, h * 0.55f), new Vector2(-w * 0.08f, h * 0.42f), new Vector2(-w * 0.18f, h * 0.25f) }, 0.1f);
                    for (int i = 0; i < 10; i++)
                    {
                        var q = G.Eje(Vector3.up, i * 36 + 10);
                        c.Roca("piedra_oscura", q * new Vector3(0, 0.22f, w * 0.4f), new Vector3(w * 0.09f, r.Azar(0.2f, 0.55f), w * 0.07f), i, 0.35f, new Vector3(r.Azar(-15, 15), i * 36, 0), 0.4f, 1);
                    }
                    break;
                }
                case "tumba":
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(bas, new Vector3(s * w * 0.28f, 0.14f, d * 0.08f), new Vector3(w * 0.1f, 0.28f, d * 0.75f), 0.04f);
                        c.Roca("tierra", new Vector3(s * w * 0.42f, 0.12f, d * 0.1f), new Vector3(w * 0.14f, 0.28f, d * 0.3f), s + 3);
                    }
                    c.Caja(bas, new Vector3(0, 0.14f, d * 0.42f), new Vector3(w * 0.46f, 0.28f, d * 0.08f), 0.04f);
                    c.Caja(luz, new Vector3(0, 0.06f, d * 0.08f), new Vector3(w * 0.48f, 0.12f, d * 0.62f), 0.01f);
                    var p = new Vector2[11];
                    for (int i = 0; i <= 8; i++) { float a = Mathf.PI * i / 8f; p[i] = new Vector2(Mathf.Cos(a) * w * 0.3f, h * 0.68f + Mathf.Sin(a) * h * 0.32f); }
                    p[9] = new Vector2(-w * 0.3f, 0); p[10] = new Vector2(w * 0.3f, 0);
                    c.Extrusion(bas, new Vector3(0, 0, -d * 0.36f), p, d * 0.13f, default, 0.04f);
                    c.Caja(det, new Vector3(0, h * 0.68f, -d * 0.29f), new Vector3(w * 0.06f, h * 0.36f, 0.06f), 0.01f);
                    c.Caja(det, new Vector3(0, h * 0.74f, -d * 0.29f), new Vector3(w * 0.26f, h * 0.07f, 0.06f), 0.01f);
                    c.ColisionCaja(new Vector3(0, h * 0.5f, -d * 0.36f), new Vector3(w * 0.6f, h, d * 0.13f));
                    break;
                }
                case "boca":
                {
                    c.Revolucion("hormigon", Vector3.zero, new[] { new Vector2(w * 0.5f, 0), new Vector2(w * 0.46f, h * 0.35f), new Vector2(w * 0.34f, h * 0.35f), new Vector2(w * 0.32f, 0.04f), new Vector2(0.01f, 0.04f) }, default, 20);
                    c.Cilindro(luz, new Vector3(0, 0.07f, 0), w * 0.3f, 0.06f, default, 20, 0f);
                    using (c.Grupo(new Vector3(0, h * 0.33f, -w * 0.34f), new Vector3(-70, 0, 0)))
                    {
                        c.Cilindro(det, new Vector3(0, 0, w * 0.34f), w * 0.36f, 0.1f, default, 20, 0.02f);
                        c.Toro(bas, new Vector3(0, 0.08f, w * 0.34f), w * 0.2f, 0.04f, default, 16, 6);
                    }
                    for (int s = -1; s <= 1; s += 2) c.Tubo(det, new[] { new Vector3(s * 0.22f, 0.05f, w * 0.27f), new Vector3(s * 0.22f, h * 0.55f, w * 0.3f), new Vector3(s * 0.22f, h * 0.55f, w * 0.44f), new Vector3(s * 0.22f, h * 0.3f, w * 0.46f) }, 0.03f, 6);
                    break;
                }
                case "capsula":
                {
                    for (int i = 0; i < 4; i++)
                    {
                        var q = G.Eje(Vector3.up, 45 + i * 90);
                        c.Tubo(det, new[] { q * new Vector3(0, h * 0.34f, w * 0.25f), q * new Vector3(0, 0.06f, w * 0.48f) }, w * 0.05f, 8);
                        c.Cilindro(det, q * new Vector3(0, 0.05f, w * 0.48f), w * 0.09f, 0.1f, default, 10);
                    }
                    c.Revolucion(bas, new Vector3(0, h * 0.14f, 0), new[] { new Vector2(0.01f, 0), new Vector2(w * 0.3f, h * 0.06f), new Vector2(w * 0.38f, h * 0.3f), new Vector2(w * 0.32f, h * 0.6f), new Vector2(w * 0.17f, h * 0.78f), new Vector2(0.01f, h * 0.84f) }, default, 20);
                    c.CajaRedonda(luz, new Vector3(0, h * 0.45f, w * 0.34f), new Vector3(w * 0.26f, h * 0.3f, w * 0.1f), 0.06f);
                    c.Toro(det, new Vector3(0, h * 0.64f, 0), w * 0.355f, 0.04f, default, 22, 6);
                    c.Cilindro(det, new Vector3(0, h * 0.99f, 0), 0.05f, h * 0.06f, default, 6);
                    break;
                }
                default: // tubo de aparicion
                {
                    c.Cilindro(det, new Vector3(0, h * 0.09f, 0), w * 0.5f, h * 0.18f, default, 16, 0.05f);
                    c.Cilindro(det, new Vector3(0, h * 0.88f, 0), w * 0.46f, h * 0.14f, default, 16, 0.05f);
                    c.Cupula(bas, new Vector3(0, h * 0.94f, 0), w * 0.36f, h * 0.06f, default, 16);
                    for (int i = 0; i < 5; i++)
                    {
                        var q = G.Eje(Vector3.up, 72 * i + 36);
                        c.Tubo(bas, new[] { q * new Vector3(0, h * 0.15f, w * 0.4f), q * new Vector3(0, h * 0.85f, w * 0.4f) }, 0.07f, 7);
                    }
                    c.Cilindro(luz, new Vector3(0, h * 0.49f, 0), w * 0.14f, h * 0.68f, default, 12);
                    for (int i = 0; i < 3; i++) c.Toro(luz, new Vector3(0, h * (0.3f + i * 0.2f), 0), w * 0.3f, 0.03f, default, 18, 5);
                    for (int i = 0; i < 3; i++) c.Tubo(det, new[] { new Vector3(0, h * (0.3f + i * 0.2f), -w * 0.3f), new Vector3(0, h * (0.3f + i * 0.2f), -w * 0.4f) }, 0.05f, 6);
                    c.Tubo(det, new[] { new Vector3(0, h * 0.15f, -w * 0.4f), new Vector3(0, h * 0.85f, -w * 0.4f) }, 0.07f, 7);
                    break;
                }
            }
        }
    }
}
