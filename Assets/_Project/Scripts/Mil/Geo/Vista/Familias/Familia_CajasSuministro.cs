using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Apilados de suministros. E: tipo (piramide|barriles|rack|pallets|municion|bidones|escalon|lonado|bolsas|carrete)
    [FamiliaMil("cajas_suministro", "rural")]
    public sealed class Familia_CajasSuministro : IFamiliaGeo
    {
        // Tabla de canto vivo (12 triángulos) para piezas chicas o repetidas.
        static void Liston(ConstructorGeo c, string mat, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "piramide");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string mad = c.Mat("m1", "madera"), listón = c.Mat("m2", "madera_oscura"), hierro = c.Mat("m3", "acero_oscuro"), pint = c.Mat("m4", "pintura_verde");
            var az = c.Azar(1);

            void Cajon(Vector3 basePos, Vector3 t, float giro, string mat = null)
            {
                using (c.Grupo(basePos, new Vector3(0f, giro, 0f)))
                {
                    c.Caja(mat ?? mad, new Vector3(0f, t.y * 0.5f, 0f), t, 0.022f);
                    using (c.Detalle())
                        for (int s = -1; s <= 1; s += 2)
                        {
                            Liston(c, listón, new Vector3(s * t.x * 0.36f, t.y * 0.5f, 0f), new Vector3(0.07f, t.y + 0.02f, t.z + 0.02f));
                        }
                }
            }
            void Barril(Vector3 basePos, float r, float alto, string mat, Vector3 giro = default)
            {
                using (c.Grupo(basePos, giro))
                {
                    c.Cilindro(mat, new Vector3(0f, alto * 0.5f, 0f), r, alto, default, 12);
                    using (c.Detalle())
                        for (int i = 0; i < 2; i++) c.Toro(hierro, new Vector3(0f, alto * (0.22f + 0.56f * i), 0f), r, 0.018f, default, 10, 3);
                }
            }
            void Pallet(Vector3 p, float ax, float az2)
            {
                for (int i = 0; i < 5; i++) Liston(c, mad, p + new Vector3(0f, 0.125f, -az2 * 0.42f + az2 * 0.21f * i), new Vector3(ax, 0.03f, az2 * 0.15f));
                for (int i = -1; i <= 1; i++) Liston(c, listón, p + new Vector3(i * ax * 0.44f, 0.055f, 0f), new Vector3(ax * 0.1f, 0.11f, az2));
            }
            void Bidon(Vector3 p, float giro)
            {
                using (c.Grupo(p, new Vector3(0f, giro, 0f)))
                {
                    c.Extrusion(pint, new Vector3(0f, 0.24f, 0f), new[] { new Vector2(-0.085f, -0.2f), new Vector2(-0.05f, -0.24f), new Vector2(0.05f, -0.24f), new Vector2(0.085f, -0.2f), new Vector2(0.085f, 0.2f), new Vector2(0.05f, 0.24f), new Vector2(-0.05f, 0.24f), new Vector2(-0.085f, 0.2f) }, 0.34f, default, 0f);
                    c.Cilindro(hierro, new Vector3(0f, 0.51f, 0.1f), 0.035f, 0.08f, default, 6, 0f);
                    using (c.Detalle()) c.Tubo(pint, new[] { new Vector3(0f, 0.47f, -0.13f), new Vector3(0f, 0.57f, -0.05f), new Vector3(0f, 0.47f, 0.04f) }, 0.018f, 4);
                }
            }

            if (tipo == "piramide")
            {
                Pallet(Vector3.zero, w, d);
                for (int j = 0; j < 3; j++)
                    for (int i = 0; i < 3 - j; i++)
                        Cajon(new Vector3((i - (2 - j) * 0.5f) * w * 0.33f, 0.14f + j * h * 0.29f, az.Azar(-0.04f, 0.04f)), new Vector3(w * 0.31f, h * 0.29f, d * 0.8f), az.Azar(-4f, 4f), j == 1 ? pint : null);
            }
            else if (tipo == "barriles")
            {
                float r = 0.3f;
                Barril(new Vector3(-r * 1.05f, 0f, 0f), r, 0.9f, pint);
                Barril(new Vector3(r * 1.05f, 0f, -0.05f), r, 0.9f, pint);
                Barril(new Vector3(0f, 0f, r * 1.75f), r, 0.9f, c.Mat("m1", "oxido"));
                Barril(new Vector3(0.02f, 0.9f, r * 0.5f), r, 0.9f, pint);
                Barril(new Vector3(r * 3.6f, r, 0.5f), r, 0.9f, pint, new Vector3(90f, -25f, 0f));
                c.Caja(listón, new Vector3(-r * 3.2f, 0.18f, 0.2f), new Vector3(0.45f, 0.36f, 0.45f), 0.03f, new Vector3(0f, 18f, 0f));
            }
            else if (tipo == "rack")
            {
                float r = d * 0.22f, largo = 0.95f;
                for (int s = -1; s <= 1; s += 2)
                {
                    Liston(c, listón, new Vector3(0f, 0.06f, s * largo * 0.33f), new Vector3(w, 0.12f, 0.14f));
                    c.Tubo(listón, new[] { new Vector3(-w * 0.48f, 0.05f, s * largo * 0.33f), new Vector3(-w * 0.48f, 0.5f, s * largo * 0.33f) }, 0.05f, 8);
                    c.Tubo(listón, new[] { new Vector3(w * 0.48f, 0.05f, s * largo * 0.33f), new Vector3(w * 0.48f, 0.5f, s * largo * 0.33f) }, 0.05f, 8);
                }
                for (int j = 0; j < 3; j++)
                    for (int i = 0; i < 3 - j; i++)
                    {
                        var p = new Vector3((i - (2 - j) * 0.5f) * r * 2.04f, 0.11f + r + j * r * 1.76f, -largo * 0.5f);
                        Barril(p, r, largo, j == 2 ? c.Mat("m4", "pintura_verde") : mad, new Vector3(90f, 0f, 0f));
                    }
            }
            else if (tipo == "pallets")
            {
                int n = f.I("n", 6);
                for (int i = 0; i < n; i++)
                    using (c.Grupo(new Vector3(az.Azar(-0.05f, 0.05f), i * 0.14f, 0f), new Vector3(0f, az.Azar(-6f, 6f), 0f))) Pallet(Vector3.zero, 1.2f, 1f);
                using (c.Grupo(new Vector3(0.95f, 0.53f, 0f), new Vector3(0f, 0f, 76f))) Pallet(Vector3.zero, 1.15f, 1f);
                Cajon(new Vector3(-0.15f, n * 0.14f, 0f), new Vector3(0.55f, 0.35f, 0.45f), 24f, pint);
            }
            else if (tipo == "municion")
            {
                int filas = f.I("n", 4);
                for (int s = -1; s <= 1; s += 2) Liston(c, listón, new Vector3(s * w * 0.3f, 0.05f, 0f), new Vector3(0.14f, 0.1f, d));
                for (int j = 0; j < filas; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        var p = new Vector3(az.Azar(-0.05f, 0.05f) - (j == filas - 1 && k == 1 ? w * 0.18f : 0f), 0.1f + j * 0.24f, (k - 0.5f) * d * 0.52f);
                        Cajon(p, new Vector3(w * 0.92f, 0.23f, d * 0.46f), az.Azar(-3f, 3f), pint);
                        using (c.Detalle()) Liston(c, hierro, p + new Vector3(0f, 0.14f, d * 0.235f), new Vector3(0.12f, 0.09f, 0.025f));
                    }
                c.Cilindro(hierro, new Vector3(w * 0.3f, 0.19f + filas * 0.24f, -d * 0.2f), 0.09f, 0.18f, default, 12);
            }
            else if (tipo == "bidones")
            {
                Pallet(Vector3.zero, w, d);
                int nx = f.I("n", 4);
                for (int i = 0; i < nx; i++)
                    for (int k = 0; k < 2; k++) Bidon(new Vector3((i - (nx - 1) * 0.5f) * w / nx, 0.14f, (k - 0.5f) * 0.42f), az.Azar(-4f, 4f));
                for (int i = 0; i < 3; i++) Bidon(new Vector3((i - 1) * w / nx, 0.7f, 0f), az.Azar(-10f, 10f));
                Liston(c, mad, new Vector3(0f, 0.65f, 0f), new Vector3(w * 0.75f, 0.05f, 0.9f));
            }
            else if (tipo == "escalon")
            {
                float lx = w / 3f;
                int[] pisos = { 3, 2, 1 };
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < pisos[i]; j++)
                        for (int k = 0; k < (i == 0 ? 2 : 1); k++)
                            Cajon(new Vector3((i - 1) * lx, j * h * 0.33f, (k - 0.5f) * d * (i == 0 ? 0.5f : 0f)), new Vector3(lx * 0.95f, h * 0.33f, i == 0 ? d * 0.48f : d * 0.8f), az.Azar(-5f, 5f), (i + j) % 3 == 2 ? pint : null);
                Barril(new Vector3(w * 0.55f, 0f, d * 0.45f), 0.24f, 0.7f, c.Mat("m4", "pintura_verde"));
            }
            else if (tipo == "lonado")
            {
                string lona = c.Mat("m4", "lona");
                Pallet(new Vector3(-w * 0.25f, 0f, 0f), w * 0.48f, d); Pallet(new Vector3(w * 0.25f, 0f, 0f), w * 0.48f, d);
                c.CajaRedonda(lona, new Vector3(-w * 0.14f, 0.14f + h * 0.43f, 0f), new Vector3(w * 0.62f, h * 0.86f, d * 0.92f), 0.18f);
                c.CajaRedonda(lona, new Vector3(w * 0.28f, 0.14f + h * 0.24f, 0f), new Vector3(w * 0.38f, h * 0.48f, d * 0.88f), 0.14f);
                for (int s = -1; s <= 1; s += 2)
                    c.Tubo(hierro, new[] { new Vector3(s * w * 0.2f - w * 0.14f, 0.12f, d * 0.48f), new Vector3(s * w * 0.2f - w * 0.14f, h * 0.9f, d * 0.47f), new Vector3(s * w * 0.2f - w * 0.14f, h + 0.15f, 0f), new Vector3(s * w * 0.2f - w * 0.14f, h * 0.9f, -d * 0.47f), new Vector3(s * w * 0.2f - w * 0.14f, 0.12f, -d * 0.48f) }, 0.018f, 6);
                Cajon(new Vector3(w * 0.3f, 0.14f + h * 0.48f, 0f), new Vector3(0.5f, 0.3f, 0.4f), 15f);
            }
            else if (tipo == "bolsas")
            {
                Pallet(Vector3.zero, w, d);
                int capas = f.I("n", 5);
                for (int j = 0; j < capas; j++)
                    for (int i = 0; i < 3; i++)
                    {
                        float corr = (i - 1) * (j % 2 == 0 ? w * 0.32f : w * 0.3f);
                        if (j == capas - 1 && i == 2) continue;
                        c.Bolsa(c.Mat("m4", "arena"), new Vector3(corr, 0.23f + j * 0.17f, az.Azar(-0.04f, 0.04f)), new Vector3(w * 0.31f, 0.18f, d * 0.85f), new Vector3(0f, az.Azar(-6f, 6f), 0f));
                    }
                c.Bolsa(c.Mat("m4", "arena"), new Vector3(w * 0.7f, 0.1f, 0.1f), new Vector3(0.7f, 0.2f, 0.4f), new Vector3(0f, 65f, 0f));
            }
            else   // carrete: bobinas de cable
            {
                void Bobina(Vector3 basePos, float r, float ancho, Vector3 giro)
                {
                    using (c.Grupo(basePos, giro))
                    {
                        for (int s = -1; s <= 1; s += 2)
                        {
                            c.Cilindro(mad, new Vector3(s * ancho * 0.5f, r, 0f), r, 0.08f, new Vector3(0f, 0f, 90f), 14);
                            c.Cilindro(hierro, new Vector3(s * (ancho * 0.5f + 0.05f), r, 0f), r * 0.14f, 0.05f, new Vector3(0f, 0f, 90f), 8);
                        }
                        c.Cilindro(hierro, new Vector3(0f, r, 0f), r * 0.6f, ancho, new Vector3(0f, 0f, 90f), 10);
                        using (c.Detalle())
                            for (int i = -2; i <= 2; i++) c.Toro(listón, new Vector3(i * ancho * 0.17f, r, 0f), r * 0.61f, 0.03f, new Vector3(0f, 0f, 90f), 10, 3);
                    }
                }
                Bobina(Vector3.zero, h * 0.5f, w * 0.42f, default);
                Bobina(new Vector3(w * 0.55f, 0f, 0.25f), h * 0.32f, w * 0.3f, new Vector3(0f, 20f, 0f));
                c.Tubo(hierro, new[] { new Vector3(0f, h * 0.2f, h * 0.28f), new Vector3(0.1f, 0.03f, d * 0.7f), new Vector3(w * 0.5f, 0.03f, d * 0.8f) }, 0.028f, 6);
            }
        }
    }
}
