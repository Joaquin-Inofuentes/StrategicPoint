using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cráter en calle: borde levantado, losas de asfalto volcadas y caños. E: planta (redondo|oval|doble|zanja), canos (0..3), extra
    [FamiliaMil("crater_urbano", "ruinas")]
    public sealed class Familia_CraterUrbano : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string planta = f.S("planta", "redondo"), extra = f.S("extra", "nada");
            int canos = f.I("canos", 1), losas = f.I("losas", 9);
            float a = f.Ancho * 0.5f, b = f.Fondo * 0.5f, h = f.F("borde", 0.5f);
            var azar = c.Azar(2);
            const string asfalto = "asfalto", tierra = "tierra", cano = "oxido";
            string cuarto = extra == "agua" ? "agua" : "hormigon";

            void Hoyo(Vector3 o, float rx, float rz, int n)
            {
                using (c.Grupo(o, default, new Vector3(rx, 1f, rz)))
                    c.Revolucion(tierra, Vector3.zero, new[] { new Vector2(0.98f, 0f), new Vector2(0.78f, h * 0.55f), new Vector2(0.65f, h * 0.7f), new Vector2(0.48f, h * 0.25f), new Vector2(0.25f, 0.07f), new Vector2(0f, 0.05f) }, default, 20);
                for (int i = 0; i < n; i++)
                {
                    float g = (i + azar.Azar(-0.2f, 0.2f)) / n * Mathf.PI * 2f;
                    var d = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g));
                    var p = o + new Vector3(d.x * rx * 0.83f, h * 0.55f, d.z * rz * 0.83f);
                    float rumbo = -Mathf.Atan2(d.z / rz, d.x / rx) * Mathf.Rad2Deg;
                    float tang = Mathf.PI * (rx + rz) / n * azar.Azar(0.65f, 0.9f), radial = Mathf.Min(rx, rz) * azar.Azar(0.3f, 0.44f);
                    using (c.Grupo(p, new Vector3(0f, rumbo, 0f)))
                        c.Caja(asfalto, Vector3.zero, new Vector3(radial, 0.13f, tang), 0.03f, new Vector3(azar.Azar(-6f, 6f), 0f, -Mathf.Atan2(h * azar.Azar(0.5f, 1.1f), radial) * Mathf.Rad2Deg));
                }
                using (c.Detalle())
                    for (int i = 0; i < 7; i++)
                    {
                        float g = azar.Azar(0f, 6.28f), k = i < 4 ? azar.Azar(0.1f, 0.4f) : azar.Azar(1f, 1.15f), t = azar.Azar(0.1f, 0.22f);
                        c.Roca(cuarto == "agua" ? tierra : cuarto, o + new Vector3(Mathf.Cos(g) * rx * k, t * 0.4f + (k < 0.5f ? 0.04f : 0f), Mathf.Sin(g) * rz * k), new Vector3(t * 1.3f, t * 0.7f, t), i, 0.3f, default, 0.5f, 1);
                    }
            }

            if (planta == "doble") { Hoyo(new Vector3(-a * 0.42f, 0f, -b * 0.25f), a * 0.55f, b * 0.7f, losas); Hoyo(new Vector3(a * 0.45f, 0f, b * 0.3f), a * 0.45f, b * 0.6f, losas - 2); }
            else Hoyo(Vector3.zero, a, b, losas);

            float yc = h * 0.72f, rt = Mathf.Min(a, b) * 0.075f + 0.04f;
            for (int i = 0; i < canos; i++)
            {
                bool cruz = i == 2;
                float z = canos == 1 ? 0.1f * b : i == 0 ? -0.28f * b : i == 1 ? 0.3f * b : 0f;
                using (c.Grupo(Vector3.zero, new Vector3(0f, cruz ? 90f : 0f, 0f)))
                {
                    float largo = cruz ? b : a;
                    float r = rt * (i == 1 ? 0.7f : 1f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float corte = 0.12f + i * 0.08f;
                        var punta = new Vector3(s * largo * corte, yc + (s > 0 ? h * 0.55f : -h * 0.25f), z + s * 0.1f);
                        c.Tubo(cano, new[] { new Vector3(s * largo * 1.02f, r, z), new Vector3(s * largo * 0.75f, yc, z), new Vector3(s * largo * 0.4f, yc, z), punta }, r, 9);
                        using (c.Detalle())
                        {
                            c.Toro(cano, new Vector3(s * largo * 0.58f, yc, z), r * 1.15f, r * 0.25f, new Vector3(0f, 0f, 90f), 10, 5);
                            c.Cilindro(tierra, new Vector3(s * largo * 0.58f, yc * 0.45f, z), r * 0.8f, yc * 0.9f, default, 8);
                        }
                    }
                }
            }

            if (extra == "poste")
            {
                c.Tubo(cano, new[] { new Vector3(-a * 0.8f, 0f, -b * 0.3f), new Vector3(-a * 0.82f, 2.2f, -b * 0.3f), new Vector3(-a * 0.55f, 3.4f, -b * 0.2f), new Vector3(-a * 0.05f, 3.7f, 0f) }, 0.09f, 8, 0.06f);
                c.Caja(cuarto, new Vector3(0f, 3.66f, 0f), new Vector3(0.5f, 0.16f, 0.24f), 0.05f);
                c.Cilindro(cuarto, new Vector3(-a * 0.8f, 0.15f, -b * 0.3f), 0.28f, 0.3f, default, 10);
            }
            else if (extra == "poste_caido")
            {
                // farola volteada: cruza el hoyo y la cabeza queda apoyada en el borde opuesto
                var pie = new Vector3(-a * 0.8f, 0f, -b * 0.3f);
                var cabeza = new Vector3(a * 0.55f, h * 0.75f, b * 0.75f);
                c.Tubo(cano, new[] { pie, pie + new Vector3(a * 0.08f, 1.3f, 0f), new Vector3(a * 0.05f, 1.5f, b * 0.35f), cabeza }, 0.09f, 8, 0.06f);
                c.Caja(cuarto, cabeza, new Vector3(0.5f, 0.16f, 0.24f), 0.05f, new Vector3(0f, -20f, -15f));
                c.Cilindro(cuarto, new Vector3(pie.x, 0.15f, pie.z), 0.28f, 0.3f, default, 10);
            }
            else if (extra == "agua")
            {
                void Charco(Vector3 o, float rx, float rz) { using (c.Grupo(o, default, new Vector3(rx, 1f, rz))) c.Cilindro("agua", new Vector3(0f, h * 0.22f, 0f), 0.52f, 0.05f, default, 20, 0f); }
                if (planta == "doble") { Charco(new Vector3(-a * 0.42f, 0f, -b * 0.25f), a * 0.55f, b * 0.7f); Charco(new Vector3(a * 0.45f, 0f, b * 0.3f), a * 0.45f, b * 0.6f); }
                else Charco(Vector3.zero, a, b);
            }
            else if (extra == "tapa")
            {
                c.Cilindro(cano, new Vector3(a * 0.95f, 0.08f, b * 0.55f), 0.4f, 0.07f, new Vector3(8f, 0f, 0f), 16);
                c.Cilindro(cuarto, new Vector3(-a * 0.15f, h * 0.9f, -b * 0.1f), 0.45f, h * 1.8f, default, 12);
                c.Toro(cano, new Vector3(-a * 0.15f, h * 1.8f, -b * 0.1f), 0.38f, 0.07f, default, 14, 6);
            }
            else if (extra == "cables")
            {
                for (int i = 0; i < 4; i++)
                {
                    float z = (i - 1.5f) * b * 0.22f;
                    c.Tubo(asfalto, new[] { new Vector3(a * 0.8f, h * 0.5f, z), new Vector3(a * 0.45f, h * (1.3f + 0.3f * i), z * 1.2f), new Vector3(a * 0.1f, h * 0.6f, z * 0.6f), new Vector3(-a * 0.1f, 0.06f, z * 1.4f) }, 0.035f, 6);
                }
                c.Caja(cuarto, new Vector3(a * 0.85f, h * 0.7f, 0f), new Vector3(0.3f, h * 1.4f, b * 0.8f), 0.05f);
            }
            else if (extra == "vereda")
            {
                for (int i = 0; i < 5; i++)
                {
                    float x = (i - 2) * a * 0.46f;
                    c.Caja(cuarto, new Vector3(x, 0.12f + (i == 2 ? h * 0.2f : 0f), b * 1.02f), new Vector3(a * 0.44f, 0.24f, 0.35f), 0.05f, new Vector3(i == 2 ? 25f : 0f, 0f, i == 1 ? 14f : i == 3 ? -12f : 0f));
                }
                c.Tronco(cano, new Vector3(a * 0.9f, 0.6f, b), 0.16f, 0.13f, 1.2f, default, 10);
                c.Cupula(cano, new Vector3(a * 0.9f, 1.18f, b), 0.15f, 0.14f, default, 10);
            }
            c.ColisionCaja(new Vector3(0f, h * 0.35f, 0f), new Vector3(f.Ancho * 0.9f, h * 0.7f, f.Fondo * 0.9f));
        }
    }
}
