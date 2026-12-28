using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Esquina de edificio (la esquina mira a +X +Z). E: planta (recta|ochava|redonda|torreta|ele|proa|diente|entrante),
    // pisos, remate (cornisa|parapeto|techo|cupula|almenas|retiro)
    [FamiliaMil("esquina_edificio", "urbano_modular")]
    public sealed class Familia_EsquinaEdificio : IFamiliaGeo
    {
        static readonly Vector3 Acostado = new Vector3(90f, 0f, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string planta = f.S("planta", "recta"), remate = f.S("remate", "cornisa");
            int pisos = f.I("pisos", 3);
            float a = f.Ancho * 0.5f, b = f.Fondo * 0.5f, hp = 3f, H = pisos * hp;
            string muro = c.Mat("m1", "ladrillo"), moldura = c.Mat("m2", "hormigon"), techo = c.Mat("m3", "oxido"), vidrio = "vidrio";

            // Cara visible: de (+a,-b) a (-a,+b). p[0..n-1] son esos puntos; detrás queda (-a,-b).
            var p = new List<Vector2> { new Vector2(a, -b) };
            float r = Mathf.Min(a, b);
            if (planta == "ochava") { p.Add(new Vector2(a, b - r * 0.9f)); p.Add(new Vector2(a - r * 0.9f, b)); }
            else if (planta == "redonda")
                for (int k = 0; k <= 8; k++) { float g = Mathf.PI * 0.5f * k / 8f; p.Add(new Vector2(a - r * 1.2f + Mathf.Cos(g) * r * 1.2f, b - r * 1.2f + Mathf.Sin(g) * r * 1.2f)); }
            else if (planta == "ele") { p.Add(new Vector2(a, b * -0.1f)); p.Add(new Vector2(a * -0.1f, b * -0.1f)); p.Add(new Vector2(a * -0.1f, b)); }
            else if (planta == "proa") { p.Add(new Vector2(a, -b * 0.55f)); p.Add(new Vector2(-a * 0.45f, b)); }
            else if (planta == "diente") { p.Add(new Vector2(a, -b * 0.2f)); p.Add(new Vector2(a * 0.4f, -b * 0.2f)); p.Add(new Vector2(a * 0.4f, b * 0.4f)); p.Add(new Vector2(-a * 0.2f, b * 0.4f)); p.Add(new Vector2(-a * 0.2f, b)); }
            else if (planta == "entrante") { p.Add(new Vector2(a, b * 0.15f)); p.Add(new Vector2(a * 0.55f, b * 0.15f)); p.Add(new Vector2(a * 0.55f, b * 0.55f)); p.Add(new Vector2(a * 0.15f, b * 0.55f)); p.Add(new Vector2(a * 0.15f, b)); }
            else p.Add(new Vector2(a, b));
            p.Add(new Vector2(-a, b));

            Prisma(c, muro, p, a, b, 0f, H, 0f, 0f);
            Prisma(c, moldura, p, a, b, 0f, 0.45f, 0.09f, 0.02f);
            for (int q = 1; q < pisos; q++) Prisma(c, moldura, p, a, b, q * hp - 0.08f, 0.16f, 0.1f, 0.02f);

            for (int i = 0; i + 1 < p.Count; i++)
            {
                Vector2 u = p[i], v = p[i + 1], d = v - u;
                float L = d.magnitude;
                var n = new Vector2(d.y, -d.x).normalized;
                if (n.x + n.y < 0f) n = -n;
                bool curvo = planta == "redonda" && L < 1.2f;
                int cant = curvo ? (i % 2 == 0 ? 1 : 0) : L < 1.3f ? (L > 0.8f ? 1 : 0) : Mathf.Max(1, Mathf.RoundToInt(L / 2.1f));
                for (int k = 0; k < cant; k++)
                {
                    var m = curvo ? (u + v) * 0.5f : u + d * ((k + 0.5f) / cant);
                    float vw = curvo ? L * 0.95f : Mathf.Min(1.2f, L / cant * 0.56f);
                    var giro = new Vector3(0f, Mathf.Atan2(n.x, n.y) * Mathf.Rad2Deg, 0f);
                    for (int q = 0; q < pisos; q++)
                    {
                        float y = q * hp + (q == 0 ? 1.45f : 1.6f);
                        using (c.Grupo(new Vector3(m.x, y, m.y), giro))
                        {
                            c.Pieza(MallasMil.BiselRedondo(new Vector3(vw, 1.55f, 0.06f), 0f, 0), vidrio, new Vector3(0f, 0f, 0.01f));
                            using (c.Detalle())
                            {
                                c.Pieza(MallasMil.BiselRedondo(new Vector3(vw + 0.16f, 0.1f, 0.18f), 0f, 0), moldura, new Vector3(0f, -0.82f, 0.05f));
                                c.Pieza(MallasMil.BiselRedondo(new Vector3(vw + 0.12f, 0.14f, 0.1f), 0f, 0), moldura, new Vector3(0f, 0.84f, 0.03f));
                            }
                            using (c.Fino()) c.Pieza(MallasMil.BiselRedondo(new Vector3(0.06f, 1.55f, 0.04f), 0f, 0), moldura, new Vector3(0f, 0f, 0.05f));
                        }
                    }
                }
            }

            if (planta == "torreta")
            {
                var o = new Vector3(a - 0.15f, 0f, b - 0.15f);
                float rt = Mathf.Min(1.5f, r * 0.55f), y0 = hp, top = H + 0.9f;
                c.Revolucion(moldura, o + Vector3.up * (y0 - 1.1f), new[] { new Vector2(0.05f, 0f), new Vector2(rt * 0.35f, 0.3f), new Vector2(rt * 0.6f, 0.75f), new Vector2(rt * 1.08f, 1.1f) }, default, 14);
                c.Cilindro(muro, o + Vector3.up * ((y0 + top) * 0.5f), rt, top - y0, default, 16);
                for (int q = 1; q < pisos; q++)
                {
                    c.Cilindro(vidrio, o + Vector3.up * (q * hp + 1.6f), rt + 0.02f, 1.4f, default, 16, 0f);
                    using (c.Detalle())
                    {
                        c.Cilindro(moldura, o + Vector3.up * (q * hp + 0.85f), rt + 0.1f, 0.14f, default, 16, 0f);
                        for (int k = -1; k <= 2; k++) { var dir = G.Eje(Vector3.up, k * 50f + 10f) * Vector3.forward; c.Pieza(MallasMil.BiselRedondo(new Vector3(0.14f, 1.45f, 0.1f), 0f, 0), muro, o + dir * (rt + 0.02f) + Vector3.up * (q * hp + 1.6f), new Vector3(0f, k * 50f + 10f, 0f)); }
                    }
                }
                c.Cilindro(moldura, o + Vector3.up * top, rt + 0.18f, 0.22f, default, 16);
                c.Tronco(techo, o + Vector3.up * (top + 1.2f), rt + 0.12f, 0.04f, 2.3f, default, 16, 0f);
                using (c.Detalle()) c.Esfera(moldura, o + Vector3.up * (top + 2.38f), Vector3.one * 0.14f, default, 8);
            }

            if (remate == "cornisa")
            {
                Prisma(c, moldura, p, a, b, H - 0.05f, 0.2f, 0.18f, 0.03f);
                Prisma(c, moldura, p, a, b, H + 0.12f, 0.22f, 0.36f, 0.06f);
            }
            else if (remate == "parapeto")
            {
                Prisma(c, moldura, p, a, b, H - 0.05f, 0.18f, 0.14f, 0.03f);
                Pretil(c, muro, moldura, p, a, b, H, 1f);
            }
            else if (remate == "techo")
            {
                Prisma(c, moldura, p, a, b, H - 0.02f, 0.2f, 0.2f, 0.03f);
                var cim = new Vector3(-a * 0.35f, H + 2.1f, -b * 0.35f);
                var anillos = new Vector3[2][];
                anillos[0] = new Vector3[p.Count + 1]; anillos[1] = new Vector3[p.Count + 1];
                for (int i = 0; i <= p.Count; i++)
                {
                    var q = i < p.Count ? p[i] : new Vector2(-a, -b);
                    anillos[0][i] = new Vector3(q.x, H + 0.15f, q.y);
                    anillos[1][i] = new Vector3(cim.x + q.x * 0.22f, cim.y, cim.z + q.y * 0.22f);
                }
                c.Loft(techo, anillos);
                c.Caja(moldura, new Vector3(-a * 0.55f, H + 1.6f, -b * 0.55f), new Vector3(0.5f, 2f, 0.5f), 0.04f);
            }
            else if (remate == "cupula")
            {
                Prisma(c, moldura, p, a, b, H - 0.02f, 0.24f, 0.24f, 0.05f);
                float rc = r * 0.62f;
                var o = new Vector3(a - r * 0.85f, H + 0.2f, b - r * 0.85f);
                c.Cilindro(muro, o + Vector3.up * 0.55f, rc, 1.1f, default, 14);
                c.Cilindro(moldura, o + Vector3.up * 1.15f, rc + 0.14f, 0.16f, default, 14);
                c.Cupula(techo, o + Vector3.up * 1.2f, rc, rc * 1.15f, default, 16);
                c.Tronco(moldura, o + Vector3.up * (1.2f + rc * 1.15f + 0.4f), 0.1f, 0.02f, 0.9f, default, 8);
            }
            else if (remate == "almenas")
            {
                for (int i = 0; i + 1 < p.Count; i++)
                {
                    Vector2 u = p[i], v = p[i + 1], d = v - u;
                    float giro = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
                    int n = Mathf.Max(1, Mathf.RoundToInt(d.magnitude / 1.1f));
                    for (int k = 0; k < n; k++)
                    {
                        var m = u + d * ((k + 0.5f) / n);
                        var hacia = new Vector2(m.x * (1f - 0.17f / Mathf.Max(1f, m.magnitude)), m.y * (1f - 0.17f / Mathf.Max(1f, m.magnitude)));
                        c.Caja(muro, new Vector3(hacia.x, H + 0.35f, hacia.y), new Vector3(0.3f, 0.74f, d.magnitude / n * 0.55f), 0.03f, new Vector3(0f, giro, 0f));
                    }
                }
                Prisma(c, moldura, p, a, b, H - 0.08f, 0.18f, 0.16f, 0.04f);
            }
            else if (remate == "retiro")
            {
                Pretil(c, muro, moldura, p, a, b, H, 0.6f);
                var o = new Vector3(-a * 0.3f, H + 1.3f, -b * 0.3f);
                c.Caja(muro, o, new Vector3(a * 1.1f, 2.6f, b * 1.1f), 0.04f);
                c.Caja(moldura, o + Vector3.up * 1.36f, new Vector3(a * 1.1f + 0.4f, 0.18f, b * 1.1f + 0.4f), 0.06f);
                c.Pieza(MallasMil.BiselRedondo(new Vector3(a * 0.7f, 1.4f, 0.05f), 0f, 0), vidrio, o + new Vector3(0f, -0.1f, b * 0.55f));
            }
            c.ColisionCaja(new Vector3(-a * 0.25f, H * 0.5f, -b * 0.25f), new Vector3(a * 1.5f, H, b * 1.5f));
        }

        // Prisma de la planta; 'sale' desplaza hacia afuera solo la cara visible.
        static void Prisma(ConstructorGeo c, string mat, List<Vector2> p, float a, float b, float y, float alto, float sale, float bisel)
        {
            var q = new Vector2[p.Count + 1];
            for (int i = 0; i < p.Count; i++)
            {
                Vector2 n = Vector2.zero;
                if (i > 0) n += Normal(p[i] - p[i - 1]);
                if (i + 1 < p.Count) n += Normal(p[i + 1] - p[i]);
                if (i > 0 && i + 1 < p.Count) n /= Mathf.Max(0.5f, 1f + Vector2.Dot(Normal(p[i] - p[i - 1]), Normal(p[i + 1] - p[i])));
                q[i] = p[i] + n * sale;
            }
            q[p.Count] = new Vector2(-a, -b);
            c.Extrusion(mat, new Vector3(0f, y + alto * 0.5f, 0f), q, alto, Acostado, bisel);
        }
        static Vector2 Normal(Vector2 d) { d.Normalize(); return new Vector2(d.y, -d.x); }   // recorrido (+a,-b)->(-a,+b): afuera

        static void Pretil(ConstructorGeo c, string muro, string tapa, List<Vector2> p, float a, float b, float H, float alto)
        {
            var todos = new List<Vector2>(p) { new Vector2(-a, -b), p[0] };
            for (int i = 0; i + 1 < todos.Count; i++)
            {
                Vector2 u = todos[i], v = todos[i + 1], d = v - u;
                var dentro = new Vector2(-d.y, d.x).normalized * 0.12f;
                var m = (u + v) * 0.5f + dentro;
                var giro = new Vector3(0f, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 0f);
                c.Pieza(MallasMil.BiselRedondo(new Vector3(0.24f, alto, d.magnitude), 0f, 0), muro, new Vector3(m.x, H + alto * 0.5f, m.y), giro);
                c.Pieza(MallasMil.BiselRedondo(new Vector3(0.34f, 0.12f, d.magnitude + 0.1f), 0f, 0), tapa, new Vector3(m.x, H + alto + 0.05f, m.y), giro);
            }
        }
    }
}
