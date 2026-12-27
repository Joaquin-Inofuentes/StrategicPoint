using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Alambradas y concertinas. E: tipo, largo y cantidad de cada montaje.
    [FamiliaMil("alambre_puas", "fortificacion")]
    public sealed class Familia_AlambrePuas : IFamiliaGeo
    {
        ConstructorGeo c; int lod; System.Random azar;

        public void Armar(FichaGeo f, ConstructorGeo constructor, int nivel)
        {
            var yo = new Familia_AlambrePuas { c = constructor, lod = nivel, azar = constructor.Azar(5) };
            yo.Armar(f);
        }

        void Armar(FichaGeo f)
        {
            string tipo = f.S("tipo", "concertina");
            float L = f.F("largo", 4f), h = L * 0.5f;
            var X = Vector3.right; var Z = Vector3.forward;
            if (tipo == "concertina")
            {
                Rollo(new Vector3(-h, 0f, 0f), new Vector3(h, 0f, 0f), 0.45f, 0f);
                Estaca(new Vector3(-h, 0f, 0f), 1.15f); Estaca(new Vector3(h, 0f, 0f), 1.15f);
                c.ColisionCaja(new Vector3(0f, 0.45f, 0f), new Vector3(L, 0.9f, 0.9f));
            }
            else if (tipo == "piramide")
            {
                Rollo(new Vector3(-h, 0f, 0.44f), new Vector3(h, 0f, 0.44f), 0.42f, 0f);
                Rollo(new Vector3(-h, 0f, -0.44f), new Vector3(h, 0f, -0.44f), 0.42f, 1.7f);
                Rollo(new Vector3(-h, 0.7f, 0f), new Vector3(h, 0.7f, 0f), 0.42f, 3.1f);
                for (int i = 0; i < 3; i++) Estaca(new Vector3(-h + i * h, 0f, 0f), 1.6f);
                c.ColisionCaja(new Vector3(0f, 0.75f, 0f), new Vector3(L, 1.5f, 1.7f));
            }
            else if (tipo == "cerco")
            {
                int n = f.I("postes", 4);
                for (int i = 0; i < n; i++) Estaca(new Vector3(-h + i * L / (n - 1), 0f, 0f), 1.5f);
                for (int k = 0; k < 5; k++) Hilo(new Vector3(-h, 0.28f + k * 0.28f, 0f), new Vector3(h, 0.28f + k * 0.28f, 0f), 0.03f);
                for (int i = 0; i < n - 1; i++)
                {
                    float a = -h + i * L / (n - 1), b = a + L / (n - 1);
                    Hilo(new Vector3(a, 0.2f, 0f), new Vector3(b, 1.4f, 0f), 0.01f); Hilo(new Vector3(a, 1.4f, 0f), new Vector3(b, 0.2f, 0f), 0.01f);
                }
                c.ColisionCaja(new Vector3(0f, 0.75f, 0f), new Vector3(L, 1.5f, 0.1f));
            }
            else if (tipo == "perimetral")
            {
                int n = f.I("postes", 4);
                for (int i = 0; i < n; i++)
                {
                    var p = new Vector3(-h + i * L / (n - 1), 0f, 0f);
                    c.Cilindro("hormigon", p + Vector3.up * 1.2f, 0.07f, 2.4f, default, 8);
                    Barra("acero_oscuro", p + Vector3.up * 2.35f, p + new Vector3(0f, 2.9f, 0.45f), 0.035f);
                }
                for (int k = 0; k < 8; k++) Hilo(new Vector3(-h, 0.3f + k * 0.28f, 0f), new Vector3(h, 0.3f + k * 0.28f, 0f), 0.01f);
                for (int k = 1; k <= 3; k++) Hilo(new Vector3(-h, 2.35f + k * 0.183f, k * 0.15f), new Vector3(h, 2.35f + k * 0.183f, k * 0.15f), 0.008f);
                Rollo(new Vector3(-h, 2.3f, 0.02f), new Vector3(h, 2.3f, 0.02f), 0.28f, 0f, 0.45f);
                c.ColisionCaja(new Vector3(0f, 1.35f, 0f), new Vector3(L, 2.7f, 0.2f));
            }
            else if (tipo == "frisia")
            {
                c.Cilindro("madera", new Vector3(0f, 0.6f, 0f), 0.09f, L, new Vector3(0f, 0f, 90f), 10);
                int n = f.I("cruces", 5);
                for (int i = 0; i < n; i++)
                {
                    float x = -h + 0.25f + i * (L - 0.5f) / (n - 1);
                    Palo(new Vector3(x - 0.05f, 0.02f, -0.6f), new Vector3(x - 0.05f, 1.18f, 0.6f));
                    Palo(new Vector3(x + 0.05f, 0.02f, 0.6f), new Vector3(x + 0.05f, 1.18f, -0.6f));
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    Hilo(new Vector3(-h + 0.2f, 1.05f, s * 0.47f), new Vector3(h - 0.2f, 1.05f, s * 0.47f), 0.02f);
                    Hilo(new Vector3(-h + 0.2f, 0.16f, s * 0.47f), new Vector3(h - 0.2f, 0.16f, s * 0.47f), 0.02f);
                }
                c.ColisionCaja(new Vector3(0f, 0.6f, 0f), new Vector3(L, 1.2f, 1.2f));
            }
            else if (tipo == "tropiezo")
            {
                int nx = f.I("columnas", 5), nz = f.I("filas", 4);
                Vector3 P(int i, int k) => new Vector3(-h + i * L / (nx - 1) + (k % 2) * 0.3f, 0.34f, (k - (nz - 1) * 0.5f) * 1f);
                for (int k = 0; k < nz; k++)
                    for (int i = 0; i < nx; i++) Estaca(P(i, k) - Vector3.up * 0.34f, 0.42f);
                for (int k = 0; k < nz; k++)
                    for (int i = 0; i < nx; i++)
                    {
                        if (i + 1 < nx) Hilo(P(i, k), P(i + 1, k), 0.02f);
                        if (k + 1 < nz) Hilo(P(i, k), P(i, k + 1), 0.02f);
                        if (k + 1 < nz && i + 1 < nx) Hilo(P(i, k), P(i + 1, k + 1), 0.04f);
                    }
                c.ColisionCaja(new Vector3(0f, 0.18f, 0f), new Vector3(L, 0.36f, nz - 1f));
            }
            else if (tipo == "delantal")
            {
                int n = f.I("postes", 4);
                for (int i = 0; i < n; i++)
                {
                    float x = -h + i * L / (n - 1);
                    Estaca(new Vector3(x, 0f, 0f), 1.45f);
                    for (int s = -1; s <= 1; s += 2) { Estaca(new Vector3(x, 0f, s * 1.3f), 0.35f); Hilo(new Vector3(x, 1.4f, 0f), new Vector3(x, 0.3f, s * 1.3f), 0f); }
                }
                for (int k = 0; k < 4; k++) Hilo(new Vector3(-h, 0.45f + k * 0.3f, 0f), new Vector3(h, 0.45f + k * 0.3f, 0f), 0.02f);
                for (int s = -1; s <= 1; s += 2)
                    for (int k = 1; k <= 3; k++)
                    {
                        float t = k / 4f;
                        Hilo(new Vector3(-h, Mathf.Lerp(0.3f, 1.4f, t), s * 1.3f * (1f - t)), new Vector3(h, Mathf.Lerp(0.3f, 1.4f, t), s * 1.3f * (1f - t)), 0.015f);
                    }
                c.ColisionCaja(new Vector3(0f, 0.72f, 0f), new Vector3(L, 1.45f, 0.5f));
            }
            else if (tipo == "arco")
            {
                float R = L / 2.2f;
                Vector3 P(float a) => new Vector3(Mathf.Sin(a) * R, 0f, Mathf.Cos(a) * R - R * 0.5f);
                for (int i = 0; i < 4; i++)
                {
                    float a = -1.35f + i * 0.675f;
                    Rollo(P(a), P(a + 0.675f), 0.5f, i);
                }
                for (int i = 0; i <= 4; i++) Estaca(P(-1.35f + i * 0.675f), 1.2f);
                c.ColisionCaja(new Vector3(0f, 0.5f, R * 0.4f), new Vector3(R * 1.4f, 1f, 0.9f));
            }
            else if (tipo == "bobinas")
            {
                // Rollos sin desplegar, apilados en tarima.
                c.Caja("madera", new Vector3(0f, 0.06f, 0f), new Vector3(2.1f, 0.12f, 1.1f), 0.015f);
                void Bobina(Vector3 centro, float gira)
                {
                    for (int k = 0; k < 5; k++)
                    {
                        var p = new Vector3[lod == 0 ? 17 : 9];
                        for (int i = 0; i < p.Length; i++)
                        {
                            float a = i * Mathf.PI * 2f / (p.Length - 1), r = 0.42f + Mathf.Sin(a * 3f + k * 1.9f) * 0.035f;
                            p[i] = centro + G.Euler(new Vector3(0f, gira, 0f)) * new Vector3(Mathf.Cos(a) * r, k * 0.08f + Mathf.Sin(a * 2f + k) * 0.025f, Mathf.Sin(a) * r);
                        }
                        c.Tubo("metal_claro", p, 0.02f, 4);
                        Puas(p, 5);
                    }
                    using (c.Grupo(centro, new Vector3(0f, gira, 0f)))
                        for (int i = 0; i < 4; i++)
                        {
                            float a = i * Mathf.PI * 0.5f;
                            c.Caja("oxido", new Vector3(Mathf.Cos(a) * 0.42f, 0.17f, Mathf.Sin(a) * 0.42f), new Vector3(0.06f, 0.4f, 0.06f), 0.008f);
                        }
                }
                Bobina(new Vector3(-0.52f, 0.14f, 0f), 0f); Bobina(new Vector3(0.52f, 0.14f, 0f), 30f); Bobina(new Vector3(0f, 0.53f, 0f), 15f);
                c.ColisionCaja(new Vector3(0f, 0.48f, 0f), new Vector3(2.1f, 0.96f, 1.1f));
            }
            else   // portón con concertina a los lados
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro("madera", new Vector3(s * 1.3f, 1.1f, 0f), 0.11f, 2.2f, default, 10);
                    Rollo(new Vector3(s * 1.4f, 0f, 0f), new Vector3(s * h, 0f, 0f), 0.45f, s);
                    Estaca(new Vector3(s * h, 0f, 0f), 1.2f);
                    c.ColisionCaja(new Vector3(s * (h + 1.3f) * 0.5f, 0.6f, 0f), new Vector3(h - 1.3f, 1.2f, 0.9f));
                }
                // Hoja entreabierta.
                using (c.Grupo(new Vector3(-1.18f, 0f, 0f), new Vector3(0f, 28f, 0f)))
                {
                    Barra("madera", new Vector3(0f, 0.3f, 0f), new Vector3(2.3f, 0.3f, 0f), 0.06f);
                    Barra("madera", new Vector3(0f, 1.6f, 0f), new Vector3(2.3f, 1.6f, 0f), 0.06f);
                    Barra("madera", new Vector3(0.04f, 0.25f, 0f), new Vector3(0.04f, 1.66f, 0f), 0.06f);
                    Barra("madera", new Vector3(2.28f, 0.25f, 0f), new Vector3(2.28f, 1.66f, 0f), 0.06f);
                    Barra("madera", new Vector3(0.04f, 0.3f, 0f), new Vector3(2.28f, 1.6f, 0f), 0.045f);
                    for (int k = 1; k < 5; k++) Hilo(new Vector3(0f, 0.3f + k * 0.26f, 0f), new Vector3(2.3f, 0.3f + k * 0.26f, 0f), 0f);
                    Barra("madera", new Vector3(0.04f, 0.3f, 0f), new Vector3(-0.12f, 0.3f, 0f), 0.04f);
                }
                c.ColisionCaja(new Vector3(-0.17f, 0.95f, -0.54f), new Vector3(2.3f, 1.4f, 0.12f), new Vector3(0f, 28f, 0f));
            }
        }

        // Concertina: hélice apoyada entre a y b.
        void Rollo(Vector3 a, Vector3 b, float R, float fase, float paso = 0.36f)
        {
            var d = b - a; float largo = d.magnitude; var u = d / largo; var lado = Vector3.Cross(Vector3.up, u);
            int vueltas = Mathf.Max(2, Mathf.RoundToInt(largo / paso)), n = vueltas * (lod == 0 ? 9 : 5);
            var p = new Vector3[n + 1];
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, g = t * vueltas * Mathf.PI * 2f + fase;
                float r = R * (1f + 0.07f * Mathf.Sin(g * 0.37f));
                p[i] = a + u * (t * largo + Mathf.Sin(g) * paso * 0.3f) + lado * (Mathf.Cos(g) * r) + Vector3.up * (R + Mathf.Sin(g) * r);
                p[i].y = Mathf.Max(p[i].y, a.y + 0.015f);
            }
            using (c.Detalle()) c.Tubo("metal_claro", p, 0.017f, 4);
            Puas(p, 3);
        }

        void Puas(Vector3[] p, int cada)
        {
            if (lod > 0) return;
            using (c.Fino())
                for (int i = 1; i < p.Length - 1; i += cada)
                {
                    var q = new Forma();
                    var e = new Vector3(azar.Azar(-1f, 1f), azar.Azar(-1f, 1f), azar.Azar(-1f, 1f)).normalized * 0.05f;
                    var o = Vector3.Cross(e, p[i + 1] - p[i - 1]).normalized * 0.012f; var w = Vector3.Cross(o, e).normalized * 0.012f;
                    q.P(p[i] + e); q.P(p[i] - e); q.P(p[i] + o); q.P(p[i] + w);
                    q.Tri(0, 2, 3); q.Tri(1, 3, 2); q.Tri(0, 1, 2); q.Tri(0, 3, 1);
                    c.Pieza(q.Orientar(), "acero_oscuro");
                }
        }

        // Alambre de púas tenso con algo de flecha.
        void Hilo(Vector3 a, Vector3 b, float flecha)
        {
            if (lod > 1) return;
            int n = lod == 0 ? 4 : 2;
            var p = new Vector3[n + 1];
            for (int i = 0; i <= n; i++) { float t = i / (float)n; p[i] = Vector3.Lerp(a, b, t) + Vector3.down * (flecha * 4f * t * (1f - t)); }
            using (c.Detalle()) c.Tubo("metal_claro", p, 0.012f, 3);
            if (lod > 0) return;
            int puas = Mathf.Min(14, (int)((b - a).magnitude / 0.3f));
            var q = new Vector3[puas + 2];
            for (int i = 0; i < q.Length; i++) { float t = i / (float)(q.Length - 1); q[i] = Vector3.Lerp(a, b, t) + Vector3.down * (flecha * 4f * t * (1f - t)); }
            Puas(q, 1);
        }

        void Barra(string mat, Vector3 a, Vector3 b, float r) => c.Tubo(mat, new[] { a, b }, r, 6);
        void Estaca(Vector3 pie, float alto) => c.Tubo("oxido", new[] { pie, pie + new Vector3(azar.Azar(-0.02f, 0.02f), alto, azar.Azar(-0.02f, 0.02f)) }, 0.035f, 6);
        void Palo(Vector3 a, Vector3 b) => c.Tubo("madera", new[] { a, b }, 0.045f, 7, 0.028f);
    }
}
