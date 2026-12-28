using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Edificios de base RTS. E: tipo (cuartel|fabrica|deposito|torre|hangar|generador|radar|refineria|helipuerto|taller)
    [FamiliaMil("edificio_rts", "modo")]
    public sealed class Familia_EdificioRts : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string muro = c.Mat("m1", "hormigon"), osc = "acero_oscuro", vid = "luz_ambar", tec = c.Mat("m2", "pintura_verde");
            System.Action<Vector3, Vector3> B = (p, t) => c.Caja(muro, p, t, 0.08f);
            switch (f.S("tipo", "cuartel"))
            {
                case "cuartel":
                {
                    B(new Vector3(0, h * 0.3f, 0), new Vector3(w * 0.94f, h * 0.6f, d * 0.9f));
                    c.Extrusion(tec, new Vector3(0, h * 0.6f, 0), new[] { new Vector2(-d * 0.5f, 0), new Vector2(d * 0.5f, 0), new Vector2(0, h * 0.34f) }, w, new Vector3(0, 90, 0));
                    for (int i = -3; i <= 3; i++)
                        if (i != 0) c.Caja(vid, new Vector3(i * w * 0.125f, h * 0.36f, d * 0.45f), new Vector3(w * 0.06f, h * 0.16f, 0.06f), 0.01f);
                    c.Caja(osc, new Vector3(0, h * 0.22f, d * 0.46f), new Vector3(w * 0.09f, h * 0.44f, 0.12f), 0.02f);
                    c.Caja(tec, new Vector3(0, h * 0.48f, d * 0.52f), new Vector3(w * 0.16f, 0.12f, d * 0.2f), 0.02f);
                    for (int i = -1; i <= 1; i += 2) c.Cilindro(osc, new Vector3(i * w * 0.28f, h * 0.87f, -d * 0.1f), 0.2f, h * 0.26f, default, 10);
                    break;
                }
                case "fabrica":
                {
                    B(new Vector3(0, h * 0.22f, 0), new Vector3(w * 0.78f, h * 0.44f, d));
                    for (int i = 0; i < 3; i++)
                    {
                        float a = w * 0.26f;
                        c.Extrusion(tec, new Vector3(-w * 0.39f + i * a, h * 0.44f, 0), new[] { new Vector2(0, 0), new Vector2(a, 0), new Vector2(0, h * 0.2f) }, d);
                        c.Caja(vid, new Vector3(-w * 0.39f + i * a + 0.02f, h * 0.52f, 0), new Vector3(0.08f, h * 0.1f, d * 0.85f), 0.01f);
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        float x = w * 0.45f, z = -d * 0.24f + i * d * 0.48f, a = h * (i == 0 ? 1f : 0.84f);
                        c.Tronco(muro, new Vector3(x, a * 0.5f, z), w * 0.055f, w * 0.038f, a, default, 14);
                        c.Toro(osc, new Vector3(x, a - 0.15f, z), w * 0.041f, 0.1f, default, 14, 6);
                    }
                    for (int i = -1; i <= 1; i++) c.Caja(osc, new Vector3(i * w * 0.22f, h * 0.15f, d * 0.5f), new Vector3(w * 0.14f, h * 0.3f, 0.1f), 0.02f);
                    break;
                }
                case "deposito":
                {
                    B(new Vector3(0, 0.15f, 0), new Vector3(w, 0.3f, d));
                    for (int i = 0; i < 3; i++)
                    {
                        float x = -w * 0.32f + i * w * 0.32f;
                        c.Cilindro(tec, new Vector3(x, h * 0.45f, -d * 0.18f), w * 0.14f, h * 0.82f, default, 18, 0.08f);
                        c.Cupula(muro, new Vector3(x, h * 0.85f, -d * 0.18f), w * 0.142f, h * 0.15f, default, 18);
                        c.Toro(osc, new Vector3(x, h * 0.35f, -d * 0.18f), w * 0.142f, 0.07f, default, 18, 5);
                        c.Toro(osc, new Vector3(x, h * 0.65f, -d * 0.18f), w * 0.142f, 0.07f, default, 18, 5);
                    }
                    for (int i = 0; i < 6; i++)
                        c.Caja("madera", new Vector3(-w * 0.36f + (i % 4) * w * 0.2f + (i > 3 ? w * 0.1f : 0), 0.3f + h * 0.09f + (i > 3 ? h * 0.18f : 0), d * 0.28f), new Vector3(w * 0.15f, h * 0.18f, d * 0.24f), 0.05f);
                    break;
                }
                case "torre":
                {
                    B(new Vector3(0, h * 0.09f, 0), new Vector3(w, h * 0.18f, d));
                    c.Tronco(muro, new Vector3(0, h * 0.42f, 0), w * 0.28f, w * 0.2f, h * 0.55f, new Vector3(0, 45, 0), 4);
                    c.Tronco(osc, new Vector3(0, h * 0.72f, 0), w * 0.24f, w * 0.48f, h * 0.08f, new Vector3(0, 45, 0), 4);
                    c.Tronco(vid, new Vector3(0, h * 0.8f, 0), w * 0.44f, w * 0.5f, h * 0.09f, new Vector3(0, 45, 0), 4);
                    c.Tronco(tec, new Vector3(0, h * 0.875f, 0), w * 0.56f, w * 0.3f, h * 0.06f, new Vector3(0, 45, 0), 4);
                    c.Tubo(osc, new[] { new Vector3(w * 0.1f, h * 0.89f, 0), new Vector3(w * 0.1f, h, 0) }, 0.08f, 6);
                    c.Esfera(vid, new Vector3(w * 0.1f, h, 0), Vector3.one * 0.14f, default, 8);
                    for (int i = 0; i < 4; i++)
                    {
                        var q = G.Eje(Vector3.up, i * 90);
                        var giro = new Vector3(0, i * 90, 0);
                        c.Caja(osc, q * new Vector3(0, h * 0.775f, w * 0.34f), new Vector3(w * 0.7f, 0.12f, 0.12f), 0.03f, giro);
                        for (int k = -1; k <= 1; k++) c.Cilindro(osc, q * new Vector3(k * w * 0.18f, h * 0.8f, w * 0.335f), 0.05f, h * 0.1f, default, 6);
                        if (i != 0) c.Caja(vid, q * new Vector3(0, h * 0.45f, w * 0.17f), new Vector3(w * 0.09f, h * 0.07f, 0.12f), 0.02f, giro);
                        c.CajaRedonda(tec, q * new Vector3(w * 0.3f, h * 0.2f, w * 0.44f), new Vector3(w * 0.3f, h * 0.045f, w * 0.14f), 0.1f, giro);
                    }
                    c.Caja(osc, new Vector3(0, h * 0.07f, d * 0.5f), new Vector3(w * 0.2f, h * 0.14f, 0.1f), 0.02f);
                    break;
                }
                case "hangar":
                {
                    var p = new Vector2[26];
                    for (int i = 0; i <= 12; i++)
                    {
                        float a = Mathf.PI * i / 12f;
                        p[i] = new Vector2(Mathf.Cos(a) * w * 0.5f, Mathf.Sin(a) * h);
                        p[25 - i] = new Vector2(Mathf.Cos(a) * w * 0.44f, Mathf.Sin(a) * h * 0.88f);
                    }
                    c.Extrusion(tec, Vector3.zero, p, d);
                    var fondo = new Vector2[13];
                    for (int i = 0; i <= 12; i++) fondo[i] = p[25 - i];
                    c.Extrusion(muro, new Vector3(0, 0, -d * 0.45f), fondo, 0.3f);
                    for (int i = 0; i < 4; i++)
                        c.Barrido(osc, new[] { new Vector2(-0.14f, -0.08f), new Vector2(0.14f, -0.08f), new Vector2(0.14f, 0.1f), new Vector2(-0.14f, 0.1f) },
                            Arco(w * 0.5f, h, -d * 0.46f + i * d * 0.306f));
                    c.Caja(vid, new Vector3(0, h * 0.82f, -d * 0.4f), new Vector3(w * 0.15f, 0.18f, 0.2f), 0.02f);
                    for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * w * 0.45f, h * 0.3f, 0), new Vector3(w * 0.1f, h * 0.6f, d));
                    c.ColisionCaja(new Vector3(0, h * 0.94f, 0), new Vector3(w * 0.6f, h * 0.12f, d));
                    break;
                }
                case "generador":
                {
                    B(new Vector3(0, 0.2f, 0), new Vector3(w, 0.4f, d));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Revolucion(muro, new Vector3(s * w * 0.26f, 0.4f, -d * 0.1f), new[] { new Vector2(w * 0.22f, 0), new Vector2(w * 0.13f, h * 0.55f), new Vector2(w * 0.17f, h - 0.4f), new Vector2(w * 0.14f, h - 0.4f), new Vector2(w * 0.11f, h * 0.6f) }, default, 20);
                        c.Tubo(tec, new[] { new Vector3(s * w * 0.26f, h * 0.25f, d * 0.05f), new Vector3(s * w * 0.26f, h * 0.25f, d * 0.32f), new Vector3(s * w * 0.08f, h * 0.2f, d * 0.32f) }, w * 0.035f, 10);
                    }
                    c.CajaRedonda(tec, new Vector3(0, 0.4f + h * 0.14f, d * 0.32f), new Vector3(w * 0.28f, h * 0.28f, d * 0.3f), 0.25f);
                    c.Caja("luz_cian", new Vector3(0, h * 0.24f, d * 0.475f), new Vector3(w * 0.18f, h * 0.07f, 0.06f), 0.01f);
                    break;
                }
                case "radar":
                {
                    B(new Vector3(0, h * 0.14f, 0), new Vector3(w, h * 0.28f, d));
                    c.Cupula(muro, new Vector3(-w * 0.2f, h * 0.27f, 0), w * 0.26f, h * 0.24f, default, 20);
                    c.Cilindro(osc, new Vector3(w * 0.22f, h * 0.45f, 0), w * 0.06f, h * 0.38f, default, 10);
                    using (c.Grupo(new Vector3(w * 0.22f, h * 0.68f, 0), new Vector3(55, 0, 0)))
                    {
                        c.Revolucion(tec, Vector3.zero, new[] { new Vector2(0.05f, -0.1f), new Vector2(w * 0.2f, h * 0.02f), new Vector2(w * 0.32f, h * 0.14f), new Vector2(w * 0.29f, h * 0.14f), new Vector2(w * 0.17f, h * 0.05f), new Vector2(0.01f, 0.02f) }, default, 20);
                        c.Tubo(osc, new[] { Vector3.zero, Vector3.up * h * 0.3f }, 0.06f, 6);
                        c.Esfera("luz_roja", Vector3.up * h * 0.3f, Vector3.one * 0.16f, default, 8);
                    }
                    c.Caja(osc, new Vector3(-w * 0.2f, h * 0.13f, d * 0.5f), new Vector3(w * 0.14f, h * 0.24f, 0.1f), 0.02f);
                    break;
                }
                case "refineria":
                {
                    B(new Vector3(0, 0.15f, 0), new Vector3(w, 0.3f, d));
                    float[] alt = { 1f, 0.72f, 0.88f };
                    for (int i = 0; i < 3; i++)
                    {
                        float x = -w * 0.38f + i * w * 0.16f, a = h * alt[i];
                        c.Cilindro(tec, new Vector3(x, a * 0.5f, 0), w * 0.055f, a, default, 14, 0.2f);
                        for (int k = 1; k < 4; k++) c.Toro(osc, new Vector3(x, a * k / 4f, 0), w * 0.065f, 0.09f, default, 14, 5);
                    }
                    c.Esfera(muro, new Vector3(w * 0.3f, h * 0.34f, 0), Vector3.one * w * 0.17f, default, 20);
                    for (int i = 0; i < 4; i++)
                        c.Tubo(osc, new[] { new Vector3(w * 0.3f, 0, 0) + G.Eje(Vector3.up, 45 + i * 90) * new Vector3(0, 0, w * 0.16f), new Vector3(w * 0.3f, h * 0.34f, 0) + G.Eje(Vector3.up, 45 + i * 90) * new Vector3(0, 0, w * 0.16f) }, 0.14f, 8);
                    for (int k = 0; k < 2; k++)
                        c.Tubo(osc, new[] { new Vector3(-w * 0.38f, h * (0.55f - k * 0.3f), d * 0.22f), new Vector3(w * 0.3f, h * (0.55f - k * 0.3f), d * 0.22f), new Vector3(w * 0.3f, h * (0.5f - k * 0.2f), 0) }, 0.14f, 8);
                    for (int i = 0; i < 3; i++) c.Tubo(osc, new[] { new Vector3(-w * 0.38f + i * w * 0.16f, h * 0.55f, 0), new Vector3(-w * 0.38f + i * w * 0.16f, h * 0.55f, d * 0.22f) }, 0.1f, 8);
                    break;
                }
                case "helipuerto":
                {
                    c.Cilindro(muro, new Vector3(0, h * 0.2f, 0), w * 0.5f, h * 0.4f, default, 8, 0.12f);
                    float y = h * 0.4f;
                    c.Toro("pintura_amarilla", new Vector3(0, y, 0), w * 0.34f, 0.09f, default, 24, 4);
                    for (int s = -1; s <= 1; s += 2) c.Caja("pintura_amarilla", new Vector3(s * w * 0.11f, y + 0.02f, 0), new Vector3(w * 0.05f, 0.08f, w * 0.34f), 0.01f);
                    c.Caja("pintura_amarilla", new Vector3(0, y + 0.02f, 0), new Vector3(w * 0.2f, 0.08f, w * 0.05f), 0.01f);
                    for (int i = 0; i < 8; i++) c.Esfera(vid, G.Eje(Vector3.up, i * 45 + 22) * new Vector3(0, y, w * 0.42f), Vector3.one * 0.18f, default, 8);
                    c.Caja(tec, new Vector3(-w * 0.4f, h * 0.5f, -d * 0.2f), new Vector3(w * 0.16f, h, d * 0.18f), 0.1f);
                    c.Caja(vid, new Vector3(-w * 0.4f, h * 0.82f, -d * 0.2f + d * 0.092f), new Vector3(w * 0.12f, h * 0.14f, 0.06f), 0.01f);
                    c.Escalera(muro, new Vector3(0, 0, d * 0.56f), w * 0.2f, y, d * 0.18f, 6, new Vector3(0, 180, 0));
                    break;
                }
                default: // taller con grua portico
                {
                    B(new Vector3(0, 0.12f, 0), new Vector3(w, 0.24f, d));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int z = -1; z <= 1; z += 2)
                        {
                            c.Caja("pintura_amarilla", new Vector3(s * w * 0.45f, h * 0.45f, z * d * 0.4f), new Vector3(0.35f, h * 0.9f, 0.35f), 0.05f);
                            c.ColisionCaja(new Vector3(s * w * 0.45f, h * 0.45f, z * d * 0.4f), new Vector3(0.35f, h * 0.9f, 0.35f));
                            if (c.Colisiones.Count >= 3) break;
                        }
                        c.Caja("pintura_amarilla", new Vector3(s * w * 0.45f, h * 0.9f, 0), new Vector3(0.4f, 0.4f, d * 0.95f), 0.05f);
                    }
                    c.Caja("pintura_amarilla", new Vector3(0, h * 0.96f, d * 0.1f), new Vector3(w * 0.98f, h * 0.08f, 0.6f), 0.05f);
                    c.Caja(osc, new Vector3(w * 0.1f, h * 0.89f, d * 0.1f), new Vector3(w * 0.1f, h * 0.08f, 0.8f), 0.05f);
                    c.Tubo(osc, new[] { new Vector3(w * 0.1f, h * 0.88f, d * 0.1f), new Vector3(w * 0.1f, h * 0.55f, d * 0.1f) }, 0.04f, 6);
                    c.Toro(osc, new Vector3(w * 0.1f, h * 0.535f, d * 0.1f), 0.22f, 0.06f, new Vector3(90, 0, 0), 12, 6, 300);
                    B(new Vector3(-w * 0.16f, h * 0.22f, -d * 0.2f), new Vector3(w * 0.36f, h * 0.44f, d * 0.4f));
                    c.Caja("pintura_amarilla", new Vector3(-w * 0.16f, h * 0.47f, -d * 0.2f), new Vector3(w * 0.4f, h * 0.06f, d * 0.46f), 0.05f);
                    c.Caja(vid, new Vector3(-w * 0.16f, h * 0.3f, 0f), new Vector3(w * 0.22f, h * 0.1f, 0.06f), 0.01f);
                    break;
                }
            }
        }

        static Vector3[] Arco(float rx, float ry, float z)
        {
            var p = new Vector3[13];
            for (int i = 0; i <= 12; i++) { float a = Mathf.PI * i / 12f; p[i] = new Vector3(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry, z); }
            return p;
        }
    }
}
