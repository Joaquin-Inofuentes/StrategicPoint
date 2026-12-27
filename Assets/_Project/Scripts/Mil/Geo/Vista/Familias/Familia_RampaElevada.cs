using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Rampas y viaductos con pilas. E: tipo (recto|portico|rampa|doble|arco|curva|lomo|roto|te|espiral), pilas, borde (muro|baranda), farolas
    [FamiliaMil("rampa_elevada", "vial")]
    public sealed class Familia_RampaElevada : IFamiliaGeo
    {
        string horm, oscuro, asf, metal;

        static Vector2[] Rect(float x0, float x1, float y0, float y1) =>
            new[] { new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1) };

        // Tablero siguiendo un camino (y = cara superior de la calzada).
        void Tablero(ConstructorGeo c, Vector3[] p, float w, string borde)
        {
            float h = w * 0.5f;
            c.Barrido(horm, new[] { new Vector2(-h, -0.3f), new Vector2(-h * 0.6f, -0.75f), new Vector2(h * 0.6f, -0.75f), new Vector2(h, -0.3f), new Vector2(h, -0.04f), new Vector2(-h, -0.04f) }, p);
            c.Barrido(asf, Rect(-h + 0.3f, h - 0.3f, -0.08f, 0.02f), p);
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * (h - 0.17f);
                if (borde == "muro")
                    c.Barrido(horm, new[] { new Vector2(x - 0.2f, -0.06f), new Vector2(x + 0.2f, -0.06f), new Vector2(x + 0.09f, 0.3f), new Vector2(x + 0.08f, 0.75f), new Vector2(x - 0.08f, 0.75f), new Vector2(x - 0.09f, 0.3f) }, p);
                else
                {
                    c.Barrido(metal, Rect(x - 0.05f, x + 0.05f, 0.85f, 0.97f), p);
                    using (c.Detalle())
                    {
                        float acum = 0f;
                        for (int i = 0; i + 1 < p.Length; i++)
                        {
                            var d = p[i + 1] - p[i]; float l = d.magnitude;
                            var lado = Vector3.Cross(Vector3.up, d).normalized;
                            for (; acum < l; acum += 3f)
                            {
                                var q = p[i] + d * (acum / l) + lado * x;
                                c.Cilindro(metal, q + Vector3.up * 0.42f, 0.06f, 0.92f, default, 5, 0f);
                            }
                            acum -= l;
                        }
                    }
                }
            }
        }

        // Pila: fuste desde el piso con capitel; yTope = cara inferior del tablero.
        void Pila(ConstructorGeo c, Vector3 en, float yTope, float w, float r, float yaw = 0f)
        {
            if (yTope < 0.25f) return;
            float cap = Mathf.Min(0.5f, yTope * 0.4f);
            using (c.Grupo(new Vector3(en.x, 0f, en.z), new Vector3(0f, yaw, 0f)))
            {
                c.Caja(oscuro, new Vector3(0f, 0.12f, 0f), new Vector3(r * 3f, 0.24f, r * 3f), 0.05f);
                c.Cilindro(horm, new Vector3(0f, (yTope - cap) * 0.5f + 0.05f, 0f), r, yTope - cap + 0.05f, default, 12, 0.04f);
                c.Extrusion(horm, new Vector3(0f, yTope - cap * 0.5f, 0f), new[] { new Vector2(-r * 1.2f, -cap * 0.5f), new Vector2(r * 1.2f, -cap * 0.5f), new Vector2(w * 0.4f, cap * 0.2f), new Vector2(w * 0.4f, cap * 0.55f), new Vector2(-w * 0.4f, cap * 0.55f), new Vector2(-w * 0.4f, cap * 0.2f) }, r * 2.1f);
            }
        }

        void Estribo(ConstructorGeo c, float z, float y, float w) =>
            c.Caja(oscuro, new Vector3(0f, (y - 0.5f) * 0.5f, z), new Vector3(w * 0.9f, y - 0.5f, 0.9f), 0.08f);

        void Farola(ConstructorGeo c, Vector3 pie, float dir)
        {
            using (c.Detalle())
            {
                c.Tubo(metal, new[] { pie, pie + Vector3.up * 2.8f, pie + new Vector3(dir * 0.25f, 3.3f, 0f), pie + new Vector3(dir * 0.9f, 3.4f, 0f) }, 0.07f, 6, 0.045f);
                c.Caja("luz_ambar", pie + new Vector3(dir * 0.95f, 3.34f, 0f), new Vector3(0.4f, 0.1f, 0.2f), 0.03f);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "recto"), borde = f.S("borde", "muro");
            int pilas = f.I("pilas", 2), farolas = f.I("farolas", 0);
            horm = c.Mat("m1", "hormigon"); oscuro = c.Mat("m2", "hormigon_oscuro"); asf = oscuro; metal = "acero_oscuro";
            float w = f.Ancho, alto = f.Alto, largo = f.Fondo, L = largo * 0.5f;
            Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

            if (tipo == "recto" || tipo == "portico" || tipo == "doble")
            {
                float[] niveles = tipo == "doble" ? new[] { alto * 0.5f, alto } : new[] { alto };
                foreach (var y in niveles) Tablero(c, new[] { P(0, y, -L), P(0, y, L) }, w, borde);
                for (int i = 0; i < pilas; i++)
                {
                    float z = -L + largo * (i + 0.5f) / pilas;
                    if (tipo == "recto") Pila(c, P(0, 0, z), alto - 0.72f, w, 0.55f);
                    else
                    {
                        float yc = alto - 0.72f;
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float x = s * (w * 0.5f + 0.35f);
                            c.Cilindro(horm, P(x, (tipo == "doble" ? yc : yc - 0.3f) * 0.5f, z), 0.38f, tipo == "doble" ? yc : yc - 0.3f, default, 12, 0.05f);
                            c.Caja(oscuro, P(x, 0.15f, z), P(1.1f, 0.3f, 1.1f), 0.05f);
                        }
                        foreach (var y in niveles) c.Caja(horm, P(0, y - 0.98f, z), P(w + 1.3f, 0.55f, 0.85f), 0.1f);
                    }
                }
                for (int i = 0; i < farolas; i++) Farola(c, P(-w * 0.5f + 0.18f, alto, -L + largo * (i + 0.5f) / farolas), 1f);
                c.ColisionCaja(P(0, alto - 0.3f, 0), P(w, 0.9f, largo));
                c.ColisionCaja(P(0, alto * 0.4f, -L * 0.5f), P(1.1f, alto * 0.8f, 1.1f));
                c.ColisionCaja(P(0, alto * 0.4f, L * 0.5f), P(1.1f, alto * 0.8f, 1.1f));
            }
            else if (tipo == "rampa")
            {
                var p = new[] { P(0, 0.12f, -L), P(0, alto, L) };
                // cuerpo macizo de tierra armada hasta la mitad, después pilas
                float corte = 0.5f;
                c.Extrusion(oscuro, P(0, 0, 0), new[] { new Vector2(-L, 0f), new Vector2(-L + largo * corte, 0f), new Vector2(-L + largo * corte, alto * corte - 0.55f), new Vector2(-L + 0.8f, 0.05f) }, w * 0.92f, P(0, -90f, 0));
                Tablero(c, p, w, borde);
                for (int i = 0; i < pilas; i++)
                {
                    float t = corte + (1f - corte) * (i + 1f) / (pilas + 0.4f);
                    Pila(c, P(0, 0, -L + largo * t), Mathf.Lerp(0.12f, alto, t) - 0.72f, w, 0.45f);
                }
                for (int i = 0; i < farolas; i++) { float t = (i + 0.7f) / (farolas + 0.4f); Farola(c, P(w * 0.5f - 0.18f, Mathf.Lerp(0.12f, alto, t), -L + largo * t), -1f); }
                float ang = -Mathf.Atan2(alto, largo) * Mathf.Rad2Deg;
                c.ColisionCaja(P(0, alto * 0.5f - 0.3f, 0), P(w, 0.7f, Mathf.Sqrt(largo * largo + alto * alto)), P(ang, 0, 0));
            }
            else if (tipo == "arco")
            {
                Tablero(c, new[] { P(0, alto, -L), P(0, alto, L) }, w, borde);
                float claro = largo / pilas, pie = 0.9f;
                for (int i = 0; i <= pilas; i++)
                {
                    float z = -L + claro * i;
                    float zz = Mathf.Clamp(z, -L + pie * 0.5f, L - pie * 0.5f);
                    c.Caja(oscuro, P(0, (alto - 0.5f) * 0.5f, zz), P(w * 0.82f, alto - 0.5f, pie), 0.1f);
                }
                for (int i = 0; i < pilas; i++)
                {
                    float z = -L + claro * (i + 0.5f), a = (claro - pie) * 0.5f + 0.05f, arranque = alto * 0.25f, flecha = alto - 0.95f - arranque;
                    var cont = new List<Vector2>();
                    cont.Add(new Vector2(-a, alto - 0.55f));
                    for (int k = 0; k <= 10; k++) { float g = Mathf.PI * (1f - k / 10f); cont.Add(new Vector2(Mathf.Cos(g) * a, arranque + Mathf.Sin(g) * flecha)); }
                    cont.Add(new Vector2(a, alto - 0.55f));
                    c.Extrusion(horm, P(0, 0, z), cont.ToArray(), w * 0.74f, P(0, -90f, 0));
                }
                c.ColisionCaja(P(0, alto - 0.4f, 0), P(w, 1.1f, largo));
            }
            else if (tipo == "curva")
            {
                float R = largo * 0.7f;
                Vector3 En(float t) { float g = Mathf.Lerp(-45f, 45f, t) * Mathf.Deg2Rad; return P(R * Mathf.Cos(g) - R * 0.85f, alto, R * Mathf.Sin(g)); }
                var p = new Vector3[15];
                for (int i = 0; i < p.Length; i++) p[i] = En(i / 14f);
                Tablero(c, p, w, borde);
                for (int i = 0; i < pilas; i++) { float t = (i + 0.5f) / pilas; Pila(c, En(t), alto - 0.72f, w, 0.55f, -Mathf.Lerp(-45f, 45f, t)); }
                for (int i = 0; i < farolas; i++) { var q = En((i + 0.5f) / farolas); Farola(c, q + P(w * 0.45f, 0, 0), -1f); }
                c.ColisionCaja(En(0.5f) + P(-0.6f, -0.3f, 0), P(w + 1.4f, 0.9f, largo * 0.9f));
            }
            else if (tipo == "lomo")
            {
                var p = new[] { P(0, 0.12f, -L), P(0, alto * 0.75f, -L * 0.42f), P(0, alto, -L * 0.22f), P(0, alto, L * 0.22f), P(0, alto * 0.75f, L * 0.42f), P(0, 0.12f, L) };
                Tablero(c, p, w, borde);
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(oscuro, P(0, 0, 0), new[] { new Vector2(s * (L - 0.8f), 0f), new Vector2(s * L * 0.55f, 0f), new Vector2(s * L * 0.55f, alto * 0.57f - 0.5f) }, w * 0.9f, P(0, -90f, 0));
                for (int i = 0; i < pilas; i++)
                {
                    float z = pilas == 1 ? 0f : Mathf.Lerp(-L * 0.3f, L * 0.3f, i / (pilas - 1f));
                    Pila(c, P(0, 0, z), (Mathf.Abs(z) > L * 0.23f ? alto * 0.9f : alto) - 0.72f, w, 0.5f);
                }
                c.ColisionCaja(P(0, alto - 0.3f, 0), P(w, 0.8f, L * 0.6f));
                float len = new Vector2(L * 0.7f, alto).magnitude, ang = Mathf.Atan2(alto, L * 0.7f) * Mathf.Rad2Deg;
                c.ColisionCaja(P(0, alto * 0.5f - 0.3f, -L * 0.65f), P(w, 0.6f, len), P(-ang, 0, 0));
                c.ColisionCaja(P(0, alto * 0.5f - 0.3f, L * 0.65f), P(w, 0.6f, len), P(ang, 0, 0));
            }
            else if (tipo == "roto")
            {
                Tablero(c, new[] { P(0, alto, -L), P(0, alto, -L * 0.16f) }, w, borde);
                Tablero(c, new[] { P(0, alto, L * 0.42f), P(0, alto, L) }, w, borde);
                // paño caído: desde el borde roto hasta el piso
                Tablero(c, new[] { P(0.5f, alto * 0.62f, -L * 0.08f), P(0.7f, 0.75f, L * 0.34f) }, w * 0.85f, "muro");
                Pila(c, P(0, 0, -L * 0.65f), alto - 0.72f, w, 0.55f);
                Pila(c, P(0, 0, -L * 0.24f), alto - 0.72f, w, 0.55f);
                Pila(c, P(0, 0, L * 0.68f), alto - 0.72f, w, 0.55f);
                c.Roca(oscuro, P(0.3f, alto * 0.32f, -L * 0.04f), P(w * 0.3f, alto * 0.36f, 1.3f), 3, 0.3f);
                using (c.Detalle())
                {
                    var r = c.Azar(5);
                    for (int i = 0; i < 12; i++)
                    {
                        float x = r.Azar(-0.4f, 0.4f) * w, z0 = i < 7 ? -L * 0.16f : L * 0.42f, d = i < 7 ? 1f : -1f, y = alto - r.Azar(0.15f, 0.6f);
                        c.Tubo("oxido", new[] { P(x, y, z0 - d * 0.1f), P(x, y, z0 + d * 0.5f), P(x + r.Azar(-0.3f, 0.3f), y - r.Azar(0.2f, 0.8f), z0 + d * 0.9f) }, 0.035f, 4);
                    }
                    for (int i = 0; i < 6; i++)
                        c.Roca(horm, P(r.Azar(-0.6f, 0.6f) * w, 0.25f, r.Azar(-0.1f, 0.45f) * L), Vector3.one * r.Azar(0.25f, 0.6f), 10 + i, 0.3f, default, 0.5f, 1);
                }
                c.ColisionCaja(P(0, alto - 0.3f, -L * 0.58f), P(w, 0.9f, L * 0.84f));
                c.ColisionCaja(P(0, alto - 0.3f, L * 0.71f), P(w, 0.9f, L * 0.58f));
                c.ColisionCaja(P(0.4f, alto * 0.3f, L * 0.13f), P(w * 0.7f, alto * 0.6f, L * 0.45f));
            }
            else if (tipo == "te")
            {
                Tablero(c, new[] { P(0, alto, -L), P(0, alto, L) }, w, borde);
                Tablero(c, new[] { P(w * 0.4f, alto - 0.03f, 0), P(w * 0.9f, alto - 0.05f, 0), P(largo * 0.75f, 0.15f, 0) }, w * 0.7f, borde);
                Pila(c, P(0, 0, -L * 0.6f), alto - 0.72f, w, 0.55f);
                Pila(c, P(0, 0, L * 0.6f), alto - 0.72f, w, 0.55f);
                Pila(c, P(0, 0, 0), alto - 0.72f, w, 0.65f);
                Pila(c, P(w * 1.3f, 0, 0), Mathf.Lerp(alto, 0.15f, (w * 0.4f) / (largo * 0.75f - w * 0.9f)) - 0.72f, w * 0.7f, 0.4f, 90f);
                for (int i = 0; i < farolas; i++) Farola(c, P(-w * 0.5f + 0.18f, alto, -L + largo * (i + 0.5f) / farolas), 1f);
                c.ColisionCaja(P(0, alto - 0.3f, 0), P(w, 0.9f, largo));
                float x0 = w * 0.9f, x1 = largo * 0.75f;
                c.ColisionCaja(P((x0 + x1) * 0.5f, alto * 0.5f - 0.3f, 0), P(new Vector2(x1 - x0, alto).magnitude, 0.6f, w * 0.7f), P(0, 0, -Mathf.Atan2(alto, x1 - x0) * Mathf.Rad2Deg));
            }
            else   // espiral
            {
                float R = largo * 0.5f - w * 0.5f, vueltas = 1.25f;
                Vector3 En(float t) { float g = t * vueltas * Mathf.PI * 2f; return P(Mathf.Cos(g) * R, Mathf.Lerp(0.15f, alto, t), Mathf.Sin(g) * R); }
                var p = new Vector3[31];
                for (int i = 0; i < p.Length; i++) p[i] = En(i / 30f);
                Tablero(c, p, w, borde);
                c.Cilindro(oscuro, P(0, alto * 0.55f, 0), R * 0.28f, alto * 1.1f, default, 16, 0.1f);
                for (int i = 0; i < pilas; i++)
                {
                    float t = 0.2f + 0.8f * i / pilas;
                    var q = En(t);
                    Pila(c, q, q.y - 0.75f, w, 0.35f, -t * vueltas * 360f);
                    c.Caja(horm, P(q.x * 0.5f, q.y - 0.8f, q.z * 0.5f), P(R, 0.3f, 0.45f), 0.05f, P(0, -t * vueltas * 360f, 0));
                }
                c.ColisionCapsula(P(0, alto * 0.55f, 0), R * 0.28f, alto * 1.1f);
                c.ColisionCaja(P(0, alto * 0.55f, R), P(R, 0.8f, w));
                c.ColisionCaja(P(-R, alto * 0.65f, 0), P(w, 0.8f, R));
            }
        }
    }
}
