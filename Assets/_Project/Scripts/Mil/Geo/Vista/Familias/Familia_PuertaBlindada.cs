using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Puertas de búnker y esclusas. E: tipo (volante|boveda|corrediza|esclusa|escotilla|arco|persiana|talud|trampilla|guillotina)
    [FamiliaMil("puerta_blindada", "interiores")]
    public sealed class Familia_PuertaBlindada : IFamiliaGeo
    {
        const string Con = "hormigon", Osc = "acero_oscuro", Am = "pintura_amarilla";

        static void Volante(ConstructorGeo c, Vector3 p, float r)
        {
            using (c.Detalle())
            {
                c.Toro(Am, p + Vector3.forward * 0.1f, r, 0.03f, new Vector3(90f, 0f, 0f), 12, 4);
                c.Cilindro(Osc, p + Vector3.forward * 0.05f, r * 0.25f, 0.12f, new Vector3(90f, 0f, 0f), 10);
                for (int i = 0; i < 3; i++) Plana(c, Am, p + Vector3.forward * 0.1f, new Vector3(r * 2f, 0.03f, 0.03f), new Vector3(0f, 0f, i * 60f));
            }
        }

        static void Remaches(ConstructorGeo c, float x, float y, float z, float w, float h, int n)
        {
            using (c.Fino())
                for (int i = 0; i < n; i++)
                    for (int s = -1; s <= 1; s += 2) c.Cilindro(Osc, new Vector3(x + s * w * 0.5f, y + h * i / (n - 1f), z), 0.03f, 0.04f, new Vector3(90f, 0f, 0f), 6, 0f);
        }

        // Puntos de un octógono/óvalo en el plano XY.
        static Vector3[] Anillo(float rx, float ry, float cy, float z, int n)
        {
            var p = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float a = (i + 0.5f) * Mathf.PI * 2f / n;
                p[i] = new Vector3(Mathf.Cos(a) * rx, cy + Mathf.Sin(a) * ry, z);
            }
            return p;
        }

        // Caja sin bisel (12 triángulos) para herrajes y piezas chicas.
        static void Plana(ConstructorGeo c, string m, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "volante"), m = c.Mat("m1", "acero");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            void Jambas(float luz, float alto)
            {
                float j = (w - luz) * 0.5f;
                for (int s = -1; s <= 1; s += 2) c.Caja(Con, new Vector3(s * (luz + j) * 0.5f, alto * 0.5f, 0f), new Vector3(j, alto, d), 0.04f);
                c.Caja(Con, new Vector3(0f, (alto + h) * 0.5f, 0f), new Vector3(w, h - alto, d), 0.04f);
                c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d));
            }
            switch (tipo)
            {
                case "volante":
                    Jambas(1.4f, 2.3f);
                    c.Caja(m, new Vector3(0f, 1.15f, 0.12f), new Vector3(1.36f, 2.26f, 0.18f), 0.05f);
                    c.Caja(m, new Vector3(0f, 1.15f, 0.23f), new Vector3(1.05f, 1.9f, 0.06f), 0.025f);
                    Volante(c, new Vector3(0.1f, 1.15f, 0.26f), 0.27f);
                    for (int i = 0; i < 3; i++) c.Cilindro(Osc, new Vector3(-0.69f, 0.4f + i * 0.75f, 0.27f), 0.055f, 0.28f, default, 10);
                    Remaches(c, 0f, 0.25f, 0.265f, 0.9f, 1.8f, 7);
                    break;
                case "boveda":
                {
                    float r = 1.05f, cy = 1.2f;
                    c.Caja(Con, new Vector3(0f, h * 0.5f, -d * 0.5f + 0.25f), new Vector3(w, h, 0.5f), 0.08f);
                    c.Toro(Osc, new Vector3(0f, cy, -d * 0.5f + 0.52f), r + 0.08f, 0.14f, new Vector3(90f, 0f, 0f), 18, 6);
                    c.Cilindro(Osc, new Vector3(0f, cy, -d * 0.5f + 0.51f), r, 0.03f, new Vector3(90f, 0f, 0f), 24);
                    // Hoja redonda abierta sobre su bisagra izquierda.
                    using (c.Grupo(new Vector3(-r - 0.1f, cy, -d * 0.5f + 0.7f), new Vector3(0f, -115f, 0f)))
                    {
                        c.Cilindro(m, new Vector3(r, 0f, 0f), r, 0.32f, new Vector3(90f, 0f, 0f), 24, 0.07f);
                        c.Toro(Osc, new Vector3(r, 0f, 0.17f), r * 0.72f, 0.05f, new Vector3(90f, 0f, 0f), 18, 4);
                        Volante(c, new Vector3(r, 0f, 0.14f), 0.38f);
                        for (int s = -1; s <= 1; s += 2) c.Caja(Osc, new Vector3(r * 0.4f, s * 0.55f, 0.02f), new Vector3(r * 0.9f, 0.16f, 0.36f), 0.04f);
                        c.Cilindro(Osc, new Vector3(0f, 0f, 0.02f), 0.1f, 1.5f, default, 12);
                    }
                    break;
                }
                case "corrediza":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(Con, new Vector3(s * (w * 0.5f - 0.15f), (h - 0.2f) * 0.5f, 0f), new Vector3(0.3f, h - 0.2f, d), 0.03f);
                        c.Caja(m, new Vector3(s * 0.95f, 1.15f, 0.05f), new Vector3(1.4f, 2.26f, 0.14f), 0.03f);
                        Plana(c, Osc, new Vector3(s * 0.42f, 1.15f, 0.14f), new Vector3(0.1f, 0.9f, 0.08f));
                        Plana(c, "vidrio", new Vector3(s * 0.95f, 1.6f, 0.125f), new Vector3(0.5f, 0.3f, 0.02f));
                        using (c.Detalle())
                            for (int i = 0; i < 4; i++) Plana(c, Am, new Vector3(s * (0.45f + i * 0.32f), 0.35f, 0.125f), new Vector3(0.12f, 0.45f, 0.015f), new Vector3(0f, 0f, -35f * s));
                        c.Cilindro(Am, new Vector3(s * 0.9f, h - 0.13f, 0.1f), 0.11f, 0.1f, new Vector3(90f, 0f, 0f), 12);
                    }
                    c.Caja(Osc, new Vector3(0f, h - 0.13f, 0f), new Vector3(w, 0.26f, d * 0.7f), 0.03f);
                    Plana(c, Osc, new Vector3(0f, 0.025f, 0.05f), new Vector3(w - 0.5f, 0.05f, 0.22f));
                    break;
                case "esclusa":
                    c.Caja(Osc, new Vector3(0f, 0.1f, 0f), new Vector3(w, 0.2f, d), 0.03f);
                    c.Barrido(m, new[] { new Vector2(-0.1f, -0.1f), new Vector2(0.1f, -0.1f), new Vector2(0.1f, 0.1f), new Vector2(-0.1f, 0.1f) },
                        new[] { new Vector3(-1.1f, 0.2f, 0f), new Vector3(-1.1f, 2.1f, 0f), new Vector3(-0.6f, 2.65f, 0f), new Vector3(0.6f, 2.65f, 0f), new Vector3(1.1f, 2.1f, 0f), new Vector3(1.1f, 0.2f, 0f) });
                    for (int i = -2; i <= 2; i++)
                    {
                        float zz = i * (d - 0.2f) / 4f;
                        c.Tubo(Osc, new[] { new Vector3(-1.2f, 0.2f, zz), new Vector3(-1.2f, 2.15f, zz), new Vector3(-0.65f, 2.75f, zz), new Vector3(0.65f, 2.75f, zz), new Vector3(1.2f, 2.15f, zz), new Vector3(1.2f, 0.2f, zz) }, 0.09f, 8);
                    }
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(m, new Vector3(s * 1.1f, 1.15f, 0f), new Vector3(0.12f, 1.9f, d - 0.3f), 0.03f);
                        c.Caja(Osc, new Vector3(s * 0.8f, 1.25f, d * 0.5f - 0.15f), new Vector3(0.5f, 2.1f, 0.14f), 0.03f);
                        Plana(c, "luz_roja", new Vector3(s * 0.8f, 2.4f, d * 0.5f - 0.07f), new Vector3(0.18f, 0.1f, 0.06f));
                    }
                    c.Caja(m, new Vector3(0f, 2.62f, 0f), new Vector3(1.3f, 0.1f, d - 0.3f), 0.03f);
                    c.Caja(m, new Vector3(0f, 1.25f, -d * 0.5f + 0.15f), new Vector3(2.2f, 2.2f, 0.14f), 0.04f);
                    Volante(c, new Vector3(0f, 1.2f, -d * 0.5f + 0.22f), 0.32f);
                    c.ColisionCaja(new Vector3(0f, 1.4f, -d * 0.5f + 0.15f), new Vector3(w, 2.8f, 0.3f));
                    for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * 1.15f, 1.4f, 0f), new Vector3(0.3f, 2.8f, d));
                    break;
                case "escotilla":
                    c.Caja(Osc, new Vector3(0f, 0.08f, 0f), new Vector3(w, 0.16f, 0.3f), 0.03f);
                    c.Barrido(m, new[] { new Vector2(-0.12f, -0.1f), new Vector2(0.12f, -0.1f), new Vector2(0.12f, 0.1f), new Vector2(-0.12f, 0.1f) }, Anillo(0.62f, 0.98f, 1.1f, 0f, 16), true);
                    using (c.Grupo(new Vector3(-0.58f, 1.1f, 0.1f), new Vector3(0f, -65f, 0f)))
                    {
                        var ov = new Vector2[16];
                        for (int i = 0; i < 16; i++) ov[i] = new Vector2(Mathf.Cos(i * Mathf.PI / 8f) * 0.56f + 0.58f, Mathf.Sin(i * Mathf.PI / 8f) * 0.92f);
                        c.Extrusion(m, Vector3.zero, ov, 0.12f, default, 0.03f);
                        Volante(c, new Vector3(0.58f, 0f, 0.03f), 0.22f);
                        c.Cilindro(Osc, new Vector3(0f, 0.45f, 0f), 0.06f, 0.25f, default, 10);
                        c.Cilindro(Osc, new Vector3(0f, -0.45f, 0f), 0.06f, 0.25f, default, 10);
                    }
                    break;
                case "arco":
                {
                    float luz = 2.0f, imp = 2.0f;
                    for (int k = 0; k < 2; k++)
                    {
                        float l = luz + k * 0.5f, z = -k * 0.3f + 0.15f, e = 0.25f;
                        for (int s = -1; s <= 1; s += 2) c.Caja(k == 0 ? Con : Osc, new Vector3(s * (l + e) * 0.5f, imp * 0.5f, z), new Vector3(e, imp, 0.4f), 0.03f);
                        c.Arco(k == 0 ? Con : Osc, new Vector3(0f, imp, z), l, l * 0.5f, e, 0.4f, default, 14);
                    }
                    var hoja = new Vector2[13];
                    hoja[0] = new Vector2(-1.02f, 0f); hoja[1] = new Vector2(1.02f, 0f);
                    for (int i = 0; i <= 10; i++) { float a = i * Mathf.PI / 10f; hoja[i + 2] = new Vector2(Mathf.Cos(a) * 1.02f, imp + Mathf.Sin(a) * 1.02f); }
                    c.Extrusion(m, new Vector3(0f, 0f, -0.05f), hoja, 0.16f, default, 0.02f);
                    Plana(c, Osc, new Vector3(0f, 1.5f, 0.05f), new Vector3(0.08f, 3f, 0.04f));
                    for (int i = 0; i < 3; i++) Plana(c, Osc, new Vector3(0f, 0.4f + i * 0.8f, 0.05f), new Vector3(1.9f, 0.14f, 0.06f));
                    Volante(c, new Vector3(0.45f, 1.6f, 0.04f), 0.25f);
                    c.ColisionCaja(new Vector3(0f, 1.6f, 0f), new Vector3(w, 3.2f, d));
                    break;
                }
                case "persiana":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(Con, new Vector3(s * 1.45f, 1.35f, -0.4f), new Vector3(0.3f, 2.7f, 0.4f), 0.03f);
                        c.Cilindro(Am, new Vector3(s * 1.4f, 0.55f, 0.45f), 0.11f, 1.1f, default, 12, 0.04f);
                    }
                    for (int i = 0; i < 8; i++)
                        c.Caja(m, new Vector3(0f, 0.78f + i * 0.245f, -0.35f + (i % 2) * 0.015f), new Vector3(2.62f, 0.24f, 0.07f), 0.025f);
                    Plana(c, Osc, new Vector3(0f, 0.62f, -0.33f), new Vector3(2.66f, 0.1f, 0.14f));
                    c.Cilindro(Osc, new Vector3(0f, 2.9f, -0.25f), 0.3f, w, new Vector3(0f, 0f, 90f), 14, 0.04f);
                    c.ColisionCaja(new Vector3(0f, 1.6f, -0.35f), new Vector3(w, 3.2f, 0.5f));
                    break;
                case "talud":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Extrusion(Con, Vector3.zero, new[] { new Vector2(s * 2.5f, 0f), new Vector2(s * 1.55f, 0f), new Vector2(s * 1.55f, 2.6f), new Vector2(s * 1.0f, 3.2f), new Vector2(s * 1.6f, 3.2f) }, d, default, 0.04f);
                        c.Extrusion(m, new Vector3(0f, 0f, 0.3f), new[] { new Vector2(0.02f * s, 0f), new Vector2(1.55f * s, 0f), new Vector2(1.55f * s, 2.6f), new Vector2(0.45f * s, 2.6f), new Vector2(0.02f * s, 2.1f) }, 0.3f, default, 0.04f);
                        Plana(c, Am, new Vector3(s * 0.8f, 1.2f, 0.47f), new Vector3(1.3f, 0.18f, 0.04f), new Vector3(0f, 0f, 30f * s));
                        Plana(c, "luz_roja", new Vector3(s * 1.75f, 2.6f, d * 0.5f + 0.02f), new Vector3(0.2f, 0.14f, 0.06f));
                    }
                    c.Caja(Con, new Vector3(0f, 2.9f, 0f), new Vector3(2.4f, 0.6f, d), 0.08f);
                    break;
                case "trampilla":
                    c.Caja(Con, new Vector3(0f, 0.08f, 0f), new Vector3(w, 0.16f, d), 0.04f);
                    c.Toro(Osc, new Vector3(0f, 0.18f, 0f), 0.6f, 0.07f, default, 16, 6);
                    c.Cupula(m, new Vector3(0f, 0.15f, 0f), 0.56f, 0.16f, default, 20);
                    c.Toro(Am, new Vector3(0f, 0.38f, 0f), 0.22f, 0.025f, default, 12, 4);
                    c.Cilindro(Osc, new Vector3(0f, 0.34f, 0f), 0.06f, 0.09f, default, 10);
                    for (int i = 0; i < 3; i++) Plana(c, Am, new Vector3(0f, 0.38f, 0f), new Vector3(0.44f, 0.025f, 0.025f), new Vector3(0f, i * 60f, 0f));
                    for (int s = -1; s <= 1; s += 2) c.Caja(Osc, new Vector3(s * 0.3f, 0.21f, -0.65f), new Vector3(0.14f, 0.12f, 0.24f), 0.025f);
                    break;
                default: // guillotina levantada a medias entre columnas con contrapesos
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(Con, new Vector3(s * 1.2f, h * 0.5f, 0f), new Vector3(0.4f, h, 0.5f), 0.05f);
                        c.Cilindro(Osc, new Vector3(s * 1.2f, 2.4f, 0.36f), 0.13f, 0.8f, default, 12, 0.03f);
                        c.Tubo(Osc, new[] { new Vector3(s * 1.2f, 2.75f, 0.36f), new Vector3(s * 1.2f, h + 0.05f, 0.36f), new Vector3(s * 0.7f, h + 0.1f, 0f), new Vector3(s * 0.7f, 3.3f, 0f) }, 0.03f, 6);
                        c.Toro(Am, new Vector3(s * 1.2f, h, 0.3f), 0.16f, 0.05f, new Vector3(0f, 0f, 90f), 10, 4);
                    }
                    c.Caja(Osc, new Vector3(0f, h - 0.25f, 0f), new Vector3(2.8f, 0.3f, 0.4f), 0.04f);
                    c.Caja(m, new Vector3(0f, 2.3f, 0f), new Vector3(2.1f, 2.1f, 0.18f), 0.04f);
                    for (int i = 0; i < 7; i++) c.Tronco(Osc, new Vector3(-0.9f + i * 0.3f, 1.14f, 0f), 0.01f, 0.09f, 0.24f, default, 6);
                    for (int i = 0; i < 3; i++) Plana(c, Am, new Vector3(0f, 1.6f + i * 0.65f, 0.11f), new Vector3(2.0f, 0.12f, 0.04f));
                    c.ColisionCaja(new Vector3(0f, 2.3f, 0f), new Vector3(2.1f, 2.1f, 0.3f));
                    for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * 1.2f, h * 0.5f, 0f), new Vector3(0.4f, h, 0.5f));
                    break;
            }
        }
    }
}
