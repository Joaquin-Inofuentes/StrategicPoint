using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Tramo de trinchera (terraplenes sobre el piso). E: planta, rev (tablones|chapa|troncos|sacos), extra.
    [FamiliaMil("trinchera_tramo", "fortificacion")]
    public sealed class Familia_TrincheraTramo : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string planta = f.S("planta", "recta"), rev = f.S("rev", "tablones"), extra = f.S("extra", "nada");
            float L = f.F("largo", 4f), H = f.F("hondo", 1.3f), h = L * 0.5f;
            const float w = 0.65f;
            var azar = c.Azar(11);
            string poste = rev == "chapa" && extra == "tiro" ? "madera" : "madera_oscura";
            if (rev == "sacos") poste = "madera_oscura";

            // Paredes: cara interior; el terraplén queda a la izquierda del sentido de avance (afuera).
            var paredes = new List<Vector2[]>();
            var pisos = new List<Vector2[]>();
            void P(params float[] v) { var a = new Vector2[v.Length / 2]; for (int i = 0; i < a.Length; i++) a[i] = new Vector2(v[2 * i], v[2 * i + 1]); paredes.Add(a); }
            void S(float ax, float az, float bx, float bz) => pisos.Add(new[] { new Vector2(ax, az), new Vector2(bx, bz) });
            if (planta == "recta") { P(-h, w, h, w); P(h, -w, -h, -w); S(-h, 0, h, 0); }
            else if (planta == "ele") { P(-h, w, w, w, w, -h); P(-w, -h, -w, -w, -h, -w); S(-h, 0, 0, 0); S(0, 0.3f, 0, -h); }
            else if (planta == "te") { P(-h, w, h, w); P(h, -w, w, -w, w, -h); P(-w, -h, -w, -w, -h, -w); S(-h, 0, h, 0); S(0, -w, 0, -h); }
            else if (planta == "cruz") { P(-h, w, -w, w, -w, h); P(w, h, w, w, h, w); P(h, -w, w, -w, w, -h); P(-w, -h, -w, -w, -h, -w); S(-h, 0, h, 0); S(0, -w, 0, -h); S(0, w, 0, h); }
            else if (planta == "fin") { P(-h, w, h, w, h, -w, -h, -w); S(-h, 0, h, 0); }
            else if (planta == "zigzag")
            {
                float a = L / 3f, d = 0.75f;
                P(-1.5f * a, -d + w, -0.5f * a, -d + w, 0.5f * a, d + w, 1.5f * a, d + w);
                P(1.5f * a, d - w, 0.5f * a, d - w, -0.5f * a, -d - w, -1.5f * a, -d - w);
                S(-1.5f * a, -d, -0.5f * a, -d); S(-0.5f * a, -d, 0.5f * a, d); S(0.5f * a, d, 1.5f * a, d);
            }
            else   // curva
            {
                float R = L * 0.62f;
                var a = new Vector2[5]; var b = new Vector2[5];
                Vector2 En(float g, float r) => new Vector2(Mathf.Sin(g) * r, Mathf.Cos(g) * r - R);
                for (int i = 0; i < 5; i++) { float g = -0.85f + i * 0.425f; a[i] = En(g, R + w); b[4 - i] = En(g, R - w); }
                paredes.Add(a); paredes.Add(b);
                for (int i = 0; i < 4; i++) pisos.Add(new[] { En(-0.85f + i * 0.425f, R), En(-0.85f + (i + 1) * 0.425f, R) });
            }

            var segmentos = new List<(Vector3 a, Vector3 b)>();
            foreach (var pared in paredes)
            {
                Terraplen(c, pared, H, azar);
                for (int i = 0; i + 1 < pared.Length; i++)
                {
                    var a = new Vector3(pared[i].x, 0f, pared[i].y); var b = new Vector3(pared[i + 1].x, 0f, pared[i + 1].y);
                    segmentos.Add((a, b));
                    Revestir(a, b);
                }
            }
            // Tres colisiones como máximo: los tramos de pared más largos.
            segmentos.Sort((x, y) => (y.b - y.a).sqrMagnitude.CompareTo((x.b - x.a).sqrMagnitude));
            for (int i = 0; i < Mathf.Min(3, segmentos.Count); i++)
            {
                var (a, b) = segmentos[i]; var d = b - a; var n = new Vector3(-d.z, 0f, d.x).normalized;
                c.ColisionCaja((a + b) * 0.5f + n * 0.45f + Vector3.up * H * 0.5f, new Vector3(0.8f, H, d.magnitude), new Vector3(0f, Rumbo(d), 0f));
            }

            // Enjaretado del piso.
            foreach (var s in pisos)
            {
                var a = new Vector3(s[0].x, 0f, s[0].y); var b = new Vector3(s[1].x, 0f, s[1].y);
                var d = b - a; float largo = d.magnitude;
                using (c.Grupo(a, new Vector3(0f, Rumbo(d), 0f)))
                {
                    for (int k = -1; k <= 1; k += 2) Tabla(poste, new Vector3(k * 0.3f, 0.04f, largo * 0.5f), new Vector3(0.1f, 0.08f, largo));
                    int n = Mathf.Max(2, Mathf.RoundToInt(largo / (lod == 0 ? 0.36f : 0.9f)));
                    using (c.Detalle())
                        for (int i = 0; i < n; i++)
                            Tabla("madera", new Vector3(0f, 0.095f, (i + 0.5f) * largo / n), new Vector3(0.86f, 0.035f, largo / n * 0.72f), azar.Azar(-3f, 3f));
                }
            }
            Extra();

            void Tabla(string mat, Vector3 pos, Vector3 tam, float giro = 0f) => Tablon(c, mat, pos, tam, giro);

            void Revestir(Vector3 a, Vector3 b)
            {
                var d = b - a; float largo = d.magnitude;
                if (largo < 0.15f) return;
                using (c.Grupo(a, new Vector3(0f, Rumbo(d), 0f)))
                {
                    // Local: +z recorre la pared, -x mira hacia afuera (terraplén).
                    int postes = Mathf.Max(1, Mathf.RoundToInt(largo / 1.5f));
                    if (rev != "sacos")
                        for (int i = 0; i <= postes; i++)
                        {
                            float z = Mathf.Clamp(i * largo / postes, 0.07f, largo - 0.07f);
                            c.Cilindro(poste, new Vector3(0.03f, (H + 0.14f) * 0.5f, z), 0.065f, H + 0.14f, default, 6, 0f);
                        }
                    if (rev == "tablones")
                        for (int k = 0; k < 4; k++)
                            Tabla("madera", new Vector3(-0.05f, H * (k + 0.5f) / 4f, largo * 0.5f), new Vector3(0.06f, H / 4f * 0.88f, largo));
                    else if (rev == "troncos")
                    {
                        int n = Mathf.RoundToInt(H / 0.21f);
                        for (int k = 0; k < n; k++)
                            c.Tubo("madera", new[] { new Vector3(-0.08f, H * (k + 0.5f) / n, 0f), new Vector3(-0.08f, H * (k + 0.5f) / n, largo) }, H / n * 0.52f, 8);
                    }
                    else if (rev == "chapa")
                    {
                        int n = Mathf.Max(2, Mathf.RoundToInt(largo / 0.11f));
                        var g = new Vector3[2, n + 1];
                        for (int i = 0; i <= n; i++)
                        {
                            float x = -0.05f + (i % 2) * 0.05f;
                            g[0, i] = new Vector3(x, 0f, i * largo / n); g[1, i] = new Vector3(x, H * 0.96f, i * largo / n);
                        }
                        c.Lamina("oxido", g);
                        using (c.Detalle()) c.Caja(poste, new Vector3(0.02f, H * 0.75f, largo * 0.5f), new Vector3(0.05f, 0.09f, largo), 0.01f);
                    }
                    else
                    {
                        int n = Mathf.RoundToInt(H / 0.42f), m = Mathf.Max(1, Mathf.RoundToInt(largo / 0.95f));
                        for (int k = 0; k < n; k++)
                            for (int i = 0; i < m; i++)
                                c.Bolsa("lona", new Vector3(-0.06f, H * (k + 0.5f) / n, (i + 0.5f) * largo / m), new Vector3(largo / m * 1.02f, H / n * 0.96f, 0.3f), new Vector3(0f, 90f + azar.Azar(-4f, 4f), 0f));
                    }
                }
            }

            void Extra()
            {
                if (extra == "tiro")
                {
                    // Escalón de tiro y parapeto de bolsas sobre el frente.
                    c.Caja("madera", new Vector3(0f, 0.3f, w - 0.22f), new Vector3(L - 0.3f, 0.07f, 0.4f), 0.015f);
                    for (int i = 0; i < 4; i++) c.Caja("madera", new Vector3(-h + 0.4f + i * (L - 0.8f) / 3f, 0.14f, w - 0.22f), new Vector3(0.1f, 0.28f, 0.34f), 0.015f);
                    int n = Mathf.RoundToInt(L / 0.55f);
                    using (c.Detalle())
                        for (int k = 0; k < 2; k++)
                            for (int i = 0; i < n - k; i++)
                            {
                                if (k == 1 && i == n / 2 - 1) continue;
                                c.Bolsa("lona", new Vector3(-h + (i + 0.5f + k * 0.5f) * L / n, H + 0.08f + k * 0.18f, w + 0.32f), new Vector3(L / n * 1.03f, 0.2f, 0.4f), new Vector3(0f, azar.Azar(-5f, 5f), 0f));
                            }
                }
                else if (extra == "refugio")
                {
                    float x0 = -h * 0.95f, x1 = 0f;
                    int n = 8;
                    for (int i = 0; i < n; i++)
                        c.Cilindro("madera", new Vector3(Mathf.Lerp(x0, x1, (i + 0.5f) / n), H + 0.13f, 0f), (x1 - x0) / n * 0.52f, w * 2f + 1f, new Vector3(90f, 0f, 0f), 9);
                    c.Caja("tierra", new Vector3((x0 + x1) * 0.5f, H + 0.45f, 0f), new Vector3(x1 - x0 + 0.1f, 0.45f, w * 2f + 0.8f), 0.18f);
                    for (int s = -1; s <= 1; s += 2) c.Caja("madera_oscura", new Vector3(x1, H * 0.5f + 0.06f, s * (w - 0.14f)), new Vector3(0.18f, H + 0.1f, 0.18f), 0.025f);
                    c.Caja("madera_oscura", new Vector3(x1, H - 0.02f, 0f), new Vector3(0.2f, 0.16f, w * 2f), 0.025f);
                }
                else if (extra == "puente")
                {
                    for (int i = 0; i < 5; i++)
                        c.Caja("madera", new Vector3(-0.5f + i * 0.25f, H + 0.14f, 0f), new Vector3(0.23f, 0.08f, w * 2f + 1.1f), 0.015f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int k = -1; k <= 1; k++) c.Caja("madera_oscura", new Vector3(s * 0.62f, H + 0.45f, k * (w + 0.3f)), new Vector3(0.08f, 0.75f, 0.08f), 0.012f);
                        c.Caja("madera_oscura", new Vector3(s * 0.62f, H + 0.82f, 0f), new Vector3(0.08f, 0.08f, w * 2f + 0.8f), 0.012f);
                        c.Caja("madera_oscura", new Vector3(s * 0.55f, H + 0.1f, 0f), new Vector3(0.18f, 0.1f, w * 2f + 0.6f), 0.012f);
                    }
                    // Escalera de mano apoyada.
                    using (c.Grupo(new Vector3(h - 0.5f, 0.1f, -0.1f), new Vector3(30f, 0f, 0f)))
                    {
                        float alto = (H + 0.35f) / 0.866f;
                        for (int s = -1; s <= 1; s += 2) c.Caja("madera", new Vector3(s * 0.22f, alto * 0.5f - 0.03f, -0.05f), new Vector3(0.07f, alto, 0.05f), 0.01f);
                        for (int i = 1; i < 6; i++) c.Caja("madera", new Vector3(0f, i * alto / 6f, -0.05f), new Vector3(0.44f, 0.05f, 0.05f), 0.01f);
                    }
                }
                else if (extra == "salida")
                {
                    c.Escalera("madera", new Vector3(h - 0.55f, 0f, 0f), w * 1.8f, H, 1.1f, 6, new Vector3(0f, 90f, 0f));
                    // Poste indicador y cajón.
                    c.Caja("madera_oscura", new Vector3(-0.3f, 0.34f, -w + 0.28f), new Vector3(0.55f, 0.46f, 0.36f), 0.03f);
                }
                else if (extra == "pozo")
                {
                    c.Cilindro("madera_oscura", new Vector3(h * 0.5f, 0.3f, -w + 0.3f), 0.24f, 0.55f, default, 12);
                    c.Caja("madera", new Vector3(-h * 0.4f, 0.27f, w - 0.26f), new Vector3(0.7f, 0.34f, 0.34f), 0.03f);
                }
            }
        }

        // Tabla sin bisel (12 triángulos).
        static void Tablon(ConstructorGeo c, string mat, Vector3 pos, Vector3 tam, float giro) => c.Pieza(MallasMil.BiselRedondo(tam, 0f, 0), mat, pos, new Vector3(0f, giro, 0f));

        static float Rumbo(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

        // Montículo irregular a lo largo de la pared, con ingletes en las esquinas.
        static void Terraplen(ConstructorGeo c, Vector2[] p, float H, System.Random azar)
        {
            var anillos = new List<Vector3[]>();
            Vector2 Normal(int i) { var d = (p[i + 1] - p[i]).normalized; return new Vector2(-d.y, d.x); }
            for (int i = 0; i < p.Length; i++)
            {
                Vector2 n0 = Normal(Mathf.Max(0, i - 1)), n1 = Normal(Mathf.Min(p.Length - 2, i));
                var m = (n0 + n1) / Mathf.Max(0.3f, 1f + Vector2.Dot(n0, n1));
                Anillo(p[i], m);
                if (i + 1 == p.Length) break;
                int pasos = Mathf.RoundToInt((p[i + 1] - p[i]).magnitude / 0.55f);
                for (int k = 1; k < pasos; k++)
                {
                    float u = k / (float)pasos;
                    // Cerca de un inglete no se intercalan anillos (evita que se crucen).
                    float dist = Mathf.Min(u, 1f - u) * (p[i + 1] - p[i]).magnitude;
                    if (dist < 0.9f && ((u < 0.5f && i > 0) || (u > 0.5f && i + 2 < p.Length))) continue;
                    Anillo(Vector2.Lerp(p[i], p[i + 1], u), Normal(i));
                }
            }
            void Anillo(Vector2 q, Vector2 n)
            {
                float a = azar.Azar(0.88f, 1.12f), b = azar.Azar(0.85f, 1.2f);
                Vector3 V(float u, float y) => new Vector3(q.x + n.x * u, y, q.y + n.y * u);
                anillos.Add(new[] { V(0.07f, 0f), V(0.07f, H * 0.93f), V(0.22f, H * a), V(0.55f, H * 1.03f * a), V(0.85f * b, H * 0.6f), V(1.15f * b, 0f) });
            }
            c.Loft("tierra", anillos.ToArray());
        }
    }
}
