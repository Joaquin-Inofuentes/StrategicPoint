using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Carros estáticos, a lo largo de X (varas hacia +X). E: tipo (carga|toldo|heno|carretilla|aguatero|diligencia|rota|plataforma|mano|troncos|volcado)
    [FamiliaMil("carreta", "rural")]
    public sealed class Familia_Carreta : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "carga");
            const string mad = "madera", madO = "madera_oscura", ac = "acero_oscuro";
            var az = c.Azar(1);

            void Aro(Vector3 o, float r, Vector3 giro)
            {
                using (c.Grupo(o, giro))
                {
                    c.Toro(madO, Vector3.zero, r - 0.04f, 0.045f, new Vector3(90f, 0f, 0f), 16, 5);
                    c.Cilindro(ac, Vector3.zero, r * 0.17f, 0.18f, new Vector3(90f, 0f, 0f), 8);
                    using (c.Detalle())
                        for (int i = 0; i < 4; i++) c.Caja(madO, Vector3.zero, new Vector3(0.055f, r * 1.9f, 0.05f), 0.006f, new Vector3(0f, 0f, i * 45f + 10f));
                }
            }
            // Par de ruedas sobre un eje en x.
            void Eje(float x, float r, float z)
            {
                foreach (int s in new[] { -1, 1 }) Aro(new Vector3(x, r, s * z), r, default);
                c.Tubo(ac, new[] { new Vector3(x, r, -z), new Vector3(x, r, z) }, 0.04f, 6);
            }
            void B(string mat, float x, float y, float z, float w, float h, float d, float b = 0.015f) => c.Caja(mat, new Vector3(x, y, z), new Vector3(w, h, d), b);
            void Vara(string mat, float r, params Vector3[] p) => c.Tubo(mat, p, r, 6);
            // Caja de carro: piso y cuatro bordes.
            void Cajon(float x, float y, float w, float d, float h, string mat = mad)
            {
                B(mat, x, y, 0f, w, 0.09f, d);
                foreach (int s in new[] { -1, 1 })
                {
                    B(mat, x, y + h * 0.5f, s * d * 0.5f, w, h, 0.06f);
                    B(mat, x + s * w * 0.5f, y + h * 0.5f, 0f, 0.06f, h, d);
                }
                using (c.Detalle())
                    foreach (int s in new[] { -1, 1 })
                        foreach (float k in new[] { -0.3f, 0.3f }) B(madO, x + k * w, y + h * 0.5f, s * (d * 0.5f + 0.035f), 0.07f, h + 0.08f, 0.03f, 0.006f);
            }

            switch (tipo)
            {
                case "carga":
                    Eje(0f, 0.65f, 0.8f);
                    Cajon(0f, 0.75f, 2f, 1.3f, 0.45f);
                    foreach (int s in new[] { -1, 1 }) Vara(mad, 0.045f, new Vector3(0.9f, 0.73f, s * 0.45f), new Vector3(1.8f, 0.55f, s * 0.4f), new Vector3(2.7f, 0.05f, s * 0.36f));
                    break;
                case "toldo":
                    {
                        Eje(-0.95f, 0.65f, 0.85f); Eje(0.95f, 0.55f, 0.85f);
                        B(madO, 0.95f, 0.68f, 0f, 0.16f, 0.28f, 0.4f);
                        Cajon(0f, 0.85f, 2.8f, 1.35f, 0.5f);
                        B(madO, 0f, 0.65f, 0f, 2.4f, 0.14f, 0.3f);
                        var g = new Vector3[7, 9];
                        for (int i = 0; i < 7; i++)
                            for (int j = 0; j < 9; j++)
                            {
                                float a = j * Mathf.PI / 8f, k = i % 2 == 0 ? 1f : 0.93f;
                                g[i, j] = new Vector3(-1.45f + i * 2.9f / 6f, 1.3f + Mathf.Sin(a) * 1.05f * k, -Mathf.Cos(a) * 0.7f);
                            }
                        c.Lamina("lona", g);
                        Vara(mad, 0.05f, new Vector3(1.4f, 0.7f, 0f), new Vector3(2.2f, 0.45f, 0f), new Vector3(3f, 0.06f, 0f));
                    }
                    break;
                case "heno":
                    Eje(-0.9f, 0.55f, 0.9f); Eje(0.9f, 0.55f, 0.9f);
                    B(mad, 0f, 0.75f, 0f, 3f, 0.12f, 1.4f);
                    foreach (float x in new[] { -0.9f, 0.9f }) B(madO, x, 0.63f, 0f, 0.18f, 0.16f, 0.6f);
                    foreach (int s in new[] { -1, 1 })
                    {
                        Vara(madO, 0.04f, new Vector3(-1.75f, 1.6f, s * 0.95f), new Vector3(1.75f, 1.6f, s * 0.95f));
                        for (int i = 0; i < 6; i++) Vara(madO, 0.028f, new Vector3(-1.45f + i * 0.58f, 0.75f, s * 0.68f), new Vector3(-1.7f + i * 0.68f, 1.6f, s * 0.95f));
                    }
                    c.Roca("hoja_seca", new Vector3(0f, 1.35f, 0f), new Vector3(1.65f, 0.95f, 0.88f), 2, 0.22f, default, 0.4f, 1);
                    Vara(mad, 0.05f, new Vector3(1.45f, 0.65f, 0f), new Vector3(2.9f, 0.06f, 0f));
                    break;
                case "carretilla":
                    {
                        Aro(new Vector3(0.6f, 0.24f, 0f), 0.24f, default);
                        c.Extrusion("pintura_verde", new Vector3(0f, 0f, 0f), new[] { new Vector2(-0.35f, 0.38f), new Vector2(0.35f, 0.38f), new Vector2(0.68f, 0.72f), new Vector2(-0.52f, 0.72f) }, 0.62f, default, 0.04f);
                        foreach (int s in new[] { -1, 1 })
                        {
                            Vara(ac, 0.028f, new Vector3(0.6f, 0.24f, s * 0.12f), new Vector3(0.15f, 0.38f, s * 0.24f), new Vector3(-0.55f, 0.5f, s * 0.28f), new Vector3(-1f, 0.66f, s * 0.3f));
                            Vara(ac, 0.028f, new Vector3(-0.3f, 0.45f, s * 0.26f), new Vector3(-0.4f, 0.01f, s * 0.3f));
                            c.Cilindro("goma", new Vector3(-0.98f, 0.655f, s * 0.3f), 0.04f, 0.18f, new Vector3(0f, 0f, 70f), 8);
                        }
                        c.Roca(madO, new Vector3(0.05f, 0.72f, 0f), new Vector3(0.45f, 0.16f, 0.27f), 4, 0.3f, default, 0.3f, 1);
                    }
                    break;
                case "aguatero":
                    Eje(0f, 0.75f, 0.85f);
                    B(madO, 0f, 0.82f, 0f, 1.9f, 0.14f, 1.1f);
                    c.Revolucion(mad, new Vector3(-1f, 1.45f, 0f), new[] { new Vector2(0.001f, 0f), new Vector2(0.45f, 0f), new Vector2(0.57f, 0.5f), new Vector2(0.6f, 1f), new Vector2(0.57f, 1.5f), new Vector2(0.45f, 2f), new Vector2(0.001f, 2f) }, new Vector3(0f, 0f, -90f), 12);
                    using (c.Detalle()) foreach (float x in new[] { -0.7f, -0.25f, 0.25f, 0.7f }) c.Toro(ac, new Vector3(x, 1.45f, 0f), Mathf.Abs(x) > 0.5f ? 0.535f : 0.595f, 0.025f, new Vector3(0f, 0f, 90f), 14, 4);
                    c.Cilindro(ac, new Vector3(0f, 2.07f, 0f), 0.14f, 0.14f, default, 8);
                    foreach (int s in new[] { -1, 1 }) Vara(mad, 0.045f, new Vector3(0.8f, 0.82f, s * 0.4f), new Vector3(2.4f, 0.05f, s * 0.36f));
                    break;
                case "diligencia":
                    Eje(-0.95f, 0.7f, 0.85f); Eje(1.05f, 0.5f, 0.85f);
                    B(madO, 1.05f, 0.61f, 0f, 0.16f, 0.24f, 0.4f);
                    c.Extrusion("pintura_roja", new Vector3(-0.1f, 0f, 0f), new[] { new Vector2(-0.8f, 0.85f), new Vector2(0.75f, 0.85f), new Vector2(1f, 1.35f), new Vector2(0.9f, 2.2f), new Vector2(-0.95f, 2.2f), new Vector2(-1.05f, 1.35f) }, 1.2f, default, 0.07f);
                    B(madO, -0.12f, 2.25f, 0f, 2.05f, 0.1f, 1.3f, 0.03f);
                    B(madO, 0.05f, 0.75f, 0f, 2.5f, 0.12f, 0.4f);
                    B(madO, 1.15f, 1.45f, 0f, 0.5f, 0.1f, 1.1f); B(madO, 1.1f, 1.1f, 0f, 0.1f, 0.7f, 0.7f);
                    B(mad, -0.3f, 2.5f, 0.1f, 0.8f, 0.4f, 0.7f, 0.06f);
                    using (c.Detalle()) foreach (int s in new[] { -1, 1 }) foreach (float x in new[] { -0.55f, 0.35f }) B(ac, x, 1.75f, s * 0.6f, 0.5f, 0.5f, 0.06f);
                    Vara(mad, 0.05f, new Vector3(1.2f, 0.65f, 0f), new Vector3(2.9f, 0.06f, 0f));
                    break;
                case "rota":
                    Aro(new Vector3(0.1f, 0.65f, -0.8f), 0.65f, default);
                    Aro(new Vector3(-0.5f, 0.07f, 1.35f), 0.65f, new Vector3(90f, 0f, 0f));
                    Vara(ac, 0.045f, new Vector3(0.1f, 0.65f, -0.8f), new Vector3(0.05f, 0.25f, 0.7f));
                    using (c.Grupo(new Vector3(0f, 0.6f, 0f), new Vector3(24f, 0f, 0f))) Cajon(0f, 0f, 2f, 1.25f, 0.4f);
                    foreach (int s in new[] { -1, 1 }) Vara(mad, 0.045f, new Vector3(0.9f, 0.55f - s * 0.18f, s * 0.42f), new Vector3(2.4f, 0.05f, s * 0.5f));
                    B(mad, -1.3f, 0.2f, 0.3f, 0.6f, 0.42f, 0.55f, 0.04f);
                    break;
                case "plataforma":
                    Eje(-1.2f, 0.36f, 0.82f); Eje(1.2f, 0.36f, 0.82f);
                    B(madO, 0f, 0.46f, 0f, 3f, 0.14f, 0.7f);
                    for (int i = 0; i < 6; i++) B(mad, 0f, 0.82f, -0.6f + i * 0.24f, 3.6f, 0.1f, 0.22f);
                    foreach (float x in new[] { -1.2f, 0f, 1.2f }) B(madO, x, 0.65f, 0f, 0.16f, 0.3f, 1.4f);
                    foreach (float x in new[] { -1.35f, -0.65f }) B(mad, x, 1.17f, -0.2f, 0.62f, 0.6f, 0.65f, 0.04f);
                    Vara(ac, 0.04f, new Vector3(1.5f, 0.45f, 0f), new Vector3(2.6f, 0.05f, 0f));
                    break;
                case "mano":
                    Eje(0f, 0.42f, 0.55f);
                    Cajon(0f, 0.52f, 1.2f, 0.82f, 0.28f);
                    foreach (int s in new[] { -1, 1 }) Vara(madO, 0.03f, new Vector3(0.55f, 0.55f, s * 0.36f), new Vector3(1.4f, 0.85f, s * 0.36f));
                    Vara(madO, 0.032f, new Vector3(1.4f, 0.85f, -0.4f), new Vector3(1.4f, 0.85f, 0.4f));
                    Vara(ac, 0.03f, new Vector3(-0.55f, 0.52f, 0f), new Vector3(-0.62f, 0.01f, 0f));
                    B("lona", -0.1f, 0.74f, 0f, 0.75f, 0.36f, 0.6f, 0.14f);
                    break;
                case "troncos":
                    Eje(-1.6f, 0.55f, 0.85f); Eje(1.6f, 0.55f, 0.85f);
                    B(madO, 0f, 0.6f, 0f, 4f, 0.16f, 0.3f);
                    foreach (float x in new[] { -1.6f, 1.6f })
                    {
                        B(madO, x, 0.72f, 0f, 0.22f, 0.18f, 1.5f);
                        foreach (int s in new[] { -1, 1 }) B(madO, x, 1.3f, s * 0.72f, 0.12f, 1.1f, 0.12f);
                    }
                    foreach (var p in new[] { new Vector2(-0.43f, 1.02f), new Vector2(0f, 1.02f), new Vector2(0.43f, 1.02f), new Vector2(-0.22f, 1.39f), new Vector2(0.22f, 1.39f), new Vector2(0f, 1.76f) })
                    {
                        float dx = az.Azar(-0.3f, 0.3f);
                        c.Cilindro("corteza", new Vector3(dx, p.y, p.x), 0.22f, 4.6f, new Vector3(0f, 0f, 90f), 9);
                        using (c.Detalle()) foreach (int s in new[] { -1, 1 }) c.Cilindro(mad, new Vector3(dx + s * 2.3f, p.y, p.x), 0.16f, 0.03f, new Vector3(0f, 0f, 90f), 9);
                    }
                    Vara(mad, 0.06f, new Vector3(1.9f, 0.55f, 0f), new Vector3(3.6f, 0.07f, 0f));
                    break;
                case "volcado":
                    // Carro de dos ruedas basculado hacia atrás, con las varas al aire y la carga caída.
                    Eje(0f, 0.65f, 0.8f);
                    using (c.Grupo(new Vector3(0f, 0.78f, 0f), new Vector3(0f, 0f, 32f)))
                    {
                        Cajon(0f, 0f, 2f, 1.3f, 0.45f);
                        foreach (int s in new[] { -1, 1 }) Vara(mad, 0.045f, new Vector3(0.9f, 0f, s * 0.45f), new Vector3(2.6f, 0f, s * 0.36f));
                    }
                    foreach (var p in new[] { new Vector3(-1.35f, 0.17f, -0.3f), new Vector3(-1.55f, 0.17f, 0.3f), new Vector3(-2f, 0.17f, -0.05f) })
                        c.Bolsa("lona", p, new Vector3(0.7f, 0.32f, 0.42f), new Vector3(0f, az.Azar(0f, 180f), 0f));
                    break;
            }
        }
    }
}
