using UnityEngine;

namespace SP.Vida.Fauna
{
    // Adornos de cabeza comunes (columna 'adornos' de la ficha): orejas, cuernos, colmillos, trompa, cresta.
    public static class Adornos
    {
        // d = diametro de referencia del craneo; la cabeza mira a +Z. Crea los huesos orejaI / orejaD / trompa1..4.
        public static void Cabeza(CuerpoAnimal c, FichaAnimal f, Transform cabeza, float d)
        {
            var o = f.Buscar("orejas");
            if (o != null)
            {
                string tipo = o.S(0, "punta"); float t = o.N(1, 0.6f) * d;
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    var h = c.Hueso(i == 0 ? "orejaI" : "orejaD", cabeza, new Vector3(s * d * 0.32f, d * 0.34f, -d * 0.1f));
                    switch (tipo)
                    {
                        case "redonda": c.Elip(h, 0, new Vector3(t * 0.45f, t * 0.45f, t * 0.12f), new Vector3(s * t * 0.1f, t * 0.3f, 0f)); break;
                        case "larga":
                            c.Elip(h, 0, new Vector3(t * 0.2f, t * 0.8f, t * 0.1f), new Vector3(s * t * 0.1f, t * 0.75f, 0f), new Vector3(0f, 0f, -s * 8f));
                            c.Elip(h, 1, new Vector3(t * 0.1f, t * 0.55f, t * 0.06f), new Vector3(s * t * 0.1f, t * 0.75f, t * 0.07f), new Vector3(0f, 0f, -s * 8f)); break;
                        case "caida": c.Elip(h, 1, new Vector3(t * 0.14f, t * 0.55f, t * 0.3f), new Vector3(s * t * 0.3f, -t * 0.35f, 0f), new Vector3(0f, 0f, s * 14f)); break;
                        case "abanico": c.Lamina(h, 0, d * 0.05f, new Vector3(0, 0, 0), new Vector3(s * t * 0.6f, t * 0.55f, -t * 0.2f), new Vector3(s * t * 1.1f, t * 0.05f, -t * 0.35f), new Vector3(s * t * 0.8f, -t * 0.75f, -t * 0.25f), new Vector3(s * t * 0.1f, -t * 0.55f, 0)); break;
                        default: c.Lamina(h, 0, d * 0.07f, new Vector3(-t * 0.28f, -d * 0.03f, 0), new Vector3(t * 0.28f, -d * 0.03f, 0), new Vector3(s * t * 0.12f, t * 0.8f, -t * 0.08f)); break;
                    }
                }
            }
            var k = f.Buscar("cuernos");
            if (k != null) Cuernos(c, cabeza, d, k.S(0, "cortos"), k.N(1, 0.7f) * d);
            var col = f.Buscar("colmillos");
            if (col != null)
            {
                float t = col.N(0, 0.5f) * d;
                for (int s = -1; s <= 1; s += 2)
                {
                    var a = new Vector3(s * d * 0.2f, -d * 0.3f, d * 0.55f);
                    var b = a + new Vector3(s * t * 0.15f, -t * 0.7f, t * 0.4f);
                    c.Tubo(cabeza, 2, a, b, d * 0.07f, d * 0.04f);
                    c.Tubo(cabeza, 2, b, b + new Vector3(s * t * 0.1f, col.S(1, "") == "curvo" ? t * 0.45f : -t * 0.3f, t * 0.35f), d * 0.04f, 0f);
                }
            }
            var tr = f.Buscar("trompa");
            if (tr != null)
            {
                float largo = tr.N(0, 2.5f) * d, seg = largo / 4f, r = d * tr.N(1, 0.18f);
                var padre = cabeza; var pos = new Vector3(0f, -d * 0.1f, d * 0.55f);
                for (int i = 0; i < 4; i++)
                {
                    var h = c.Hueso("trompa" + (i + 1), padre, pos, i == 0 ? new Vector3(25f, 0f, 0f) : new Vector3(8f, 0f, 0f));
                    c.Tubo(h, 0, Vector3.zero, new Vector3(0f, -seg, seg * 0.15f), r * (1f - i * 0.18f), r * (1f - (i + 1) * 0.18f));
                    padre = h; pos = new Vector3(0f, -seg, seg * 0.15f);
                }
                c.Punta(padre, pos);
            }
            var cr = f.Buscar("cresta");
            if (cr != null)
            {
                float t = cr.N(0, 0.6f) * d;
                var h = c.Hueso("cresta", cabeza, new Vector3(0f, d * 0.42f, -d * 0.05f));
                c.Lamina(h, 2, d * 0.08f, new Vector3(0, -d * 0.05f, d * 0.3f), new Vector3(0, t, d * 0.05f), new Vector3(0, t * 0.8f, -d * 0.35f), new Vector3(0, -d * 0.05f, -d * 0.3f));
            }
        }

        static void Cuernos(CuerpoAnimal c, Transform cabeza, float d, string tipo, float t)
        {
            var h = c.Hueso("cuernos", cabeza, new Vector3(0f, d * 0.38f, 0f));
            float r = d * 0.1f;
            void Cadena(float s, params Vector3[] p)
            {
                for (int i = 0; i + 1 < p.Length; i++)
                    c.Tubo(h, 2, new Vector3(s * p[i].x, p[i].y, p[i].z), new Vector3(s * p[i + 1].x, p[i + 1].y, p[i + 1].z), r * (1f - (float)i / p.Length), i + 2 == p.Length ? 0f : r * (1f - (float)(i + 1) / p.Length));
            }
            if (tipo == "unico")
            {
                c.Tubo(h, 2, new Vector3(0f, -d * 0.2f, d * 0.75f), new Vector3(0f, -d * 0.2f + t, d * 0.9f), d * 0.14f, 0f);
                return;
            }
            var b = new Vector3(d * 0.22f, 0f, 0f);
            for (int s = -1; s <= 1; s += 2)
                switch (tipo)
                {
                    case "curvos": Cadena(s, b, b + new Vector3(t * 0.6f, t * 0.15f, 0), b + new Vector3(t * 0.8f, t * 0.6f, t * 0.15f), b + new Vector3(t * 0.65f, t * 0.95f, t * 0.3f)); break;
                    case "lira": Cadena(s, b, b + new Vector3(t * 0.3f, t * 0.45f, -t * 0.1f), b + new Vector3(t * 0.25f, t * 0.9f, -t * 0.25f), b + new Vector3(t * 0.05f, t * 1.25f, -t * 0.1f)); break;
                    case "espiral": Cadena(s, b, b + new Vector3(t * 0.25f, t * 0.35f, -t * 0.15f), b + new Vector3(t * 0.1f, t * 0.65f, -t * 0.05f), b + new Vector3(t * 0.4f, t * 0.9f, -t * 0.2f), b + new Vector3(t * 0.3f, t * 1.25f, -t * 0.25f)); break;
                    case "carnero": Cadena(s, b, b + new Vector3(t * 0.35f, t * 0.3f, -t * 0.4f), b + new Vector3(t * 0.55f, -t * 0.05f, -t * 0.65f), b + new Vector3(t * 0.6f, -t * 0.45f, -t * 0.4f), b + new Vector3(t * 0.65f, -t * 0.4f, t * 0.05f)); break;
                    case "rectos": Cadena(s, b, b + new Vector3(t * 0.08f, t * 0.6f, -t * 0.3f), b + new Vector3(t * 0.16f, t * 1.3f, -t * 0.7f)); break;
                    case "atras": Cadena(s, b, b + new Vector3(t * 0.15f, t * 0.5f, -t * 0.4f), b + new Vector3(t * 0.25f, t * 0.55f, -t * 0.95f), b + new Vector3(t * 0.3f, t * 0.25f, -t * 1.3f)); break;
                    case "astas":
                    {
                        var p1 = b + new Vector3(t * 0.35f, t * 0.5f, -t * 0.15f); var p2 = p1 + new Vector3(t * 0.25f, t * 0.5f, 0); var p3 = p2 + new Vector3(t * 0.05f, t * 0.45f, t * 0.1f);
                        Cadena(s, b, p1, p2, p3); Cadena(s, b + (p1 - b) * 0.4f, b + new Vector3(t * 0.15f, t * 0.35f, t * 0.45f));
                        Cadena(s, p1, p1 + new Vector3(-t * 0.05f, t * 0.45f, t * 0.3f)); Cadena(s, p2, p2 + new Vector3(t * 0.4f, t * 0.25f, t * 0.1f)); break;
                    }
                    case "palas":
                        c.Tubo(h, 2, new Vector3(s * b.x, 0, 0), new Vector3(s * t * 0.55f, t * 0.35f, 0), r, r * 0.8f);
                        c.Lamina(h, 2, d * 0.07f, new Vector3(s * t * 0.5f, t * 0.25f, t * 0.15f), new Vector3(s * t * 1.2f, t * 0.5f, t * 0.35f), new Vector3(s * t * 1.35f, t * 0.95f, 0), new Vector3(s * t * 0.95f, t * 0.85f, -t * 0.3f), new Vector3(s * t * 0.55f, t * 0.45f, -t * 0.15f)); break;
                    case "jirafa": c.Tubo(h, 0, new Vector3(s * b.x, 0, 0), new Vector3(s * b.x, t, 0), r * 0.6f, r * 0.5f); c.Elip(h, 2, Vector3.one * r * 0.9f, new Vector3(s * b.x, t, 0)); break;
                    default: Cadena(s, b, b + new Vector3(t * 0.12f, t * 0.5f, 0)); break;
                }
        }
    }
}
