using System;
using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Puentes de arco (a lo largo de X). E: tipo (macizo|doble|tablero|cuerda|roto), n (vanos), arco (medio|rebajado|apuntado),
    // lomo, pretil (muro|baranda|almenas), tajamar
    [FamiliaMil("puente_arco", "vial")]
    public sealed class Familia_PuenteArco : IFamiliaGeo
    {
        ConstructorGeo c;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float x, float y) => new Vector2(x, y);

        // Intradós de izquierda a derecha: medio/rebajado = elipse; apuntado = dos tramos curvos en punta.
        static List<Vector2> Curva(float x0, float x1, float hs, float fl, bool apuntado, int seg)
        {
            var r = new List<Vector2>();
            float cx = (x0 + x1) * 0.5f, a = (x1 - x0) * 0.5f;
            for (int i = 0; i <= seg; i++)
            {
                float t = i / (float)seg;
                if (apuntado)
                {
                    float u = t <= 0.5f ? t * 2f : (1f - t) * 2f;
                    float x = t <= 0.5f ? x0 + a * u : x1 - a * u;
                    r.Add(P(x, hs + fl * Mathf.Sin(u * Mathf.PI * 0.36f) / Mathf.Sin(Mathf.PI * 0.36f)));
                }
                else { float g = Mathf.PI * (1f - t); r.Add(P(cx + Mathf.Cos(g) * a, hs + Mathf.Sin(g) * fl)); }
            }
            return r;
        }

        // Anillo de dovelas sobresaliendo de las caras.
        void Anillo(string m, List<Vector2> curva, float esp, float fondo)
        {
            var k = new List<Vector2>(curva);
            float cx = (curva[0].x + curva[curva.Count - 1].x) * 0.5f, hs = curva[0].y;
            for (int i = curva.Count - 1; i >= 0; i--)
            {
                var d = curva[i] - P(cx, hs - 0.01f);
                k.Add(curva[i] + (i == 0 || i == curva.Count - 1 ? P(Mathf.Sign(d.x), 0f) : d.normalized) * esp);
            }
            c.Extrusion(m, Vector3.zero, k.ToArray(), fondo, default, 0f);
        }

        // Banda que sigue la rasante entre x0 y x1.
        void Banda(string m, Func<float, float> y, float x0, float x1, float abajo, float arriba, float z, float fondo, int seg = 14)
        {
            var k = new List<Vector2>();
            for (int i = 0; i <= seg; i++) { float x = Mathf.Lerp(x0, x1, i / (float)seg); k.Add(P(x, y(x) + abajo)); }
            for (int i = seg; i >= 0; i--) { float x = Mathf.Lerp(x0, x1, i / (float)seg); k.Add(P(x, y(x) + arriba)); }
            c.Extrusion(m, V(0f, 0f, z), k.ToArray(), fondo, default, 0.03f);
        }

        void Pretil(string tipo, string m, Func<float, float> y, float x0, float x1, float W)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                float z = s * (W * 0.5f - 0.18f);
                if (tipo == "baranda")
                {
                    int n = Mathf.RoundToInt((x1 - x0) / 2f);
                    using (c.Detalle())
                        for (int i = 0; i <= n; i++) { float x = Mathf.Lerp(x0 + 0.1f, x1 - 0.1f, i / (float)n); c.Tubo(m, new[] { V(x, y(x), z), V(x, y(x) + 1f, z) }, 0.09f, 4); }
                    Banda(m, y, x0, x1, 0.95f, 1.08f, z, 0.18f, 10);
                }
                else
                {
                    Banda(m, y, x0, x1, -0.05f, tipo == "almenas" ? 0.6f : 0.85f, z, 0.34f);
                    if (tipo == "almenas")
                    {
                        int n = Mathf.RoundToInt((x1 - x0) / 3f);
                        using (c.Detalle()) for (int i = 0; i < n; i++) { float x = Mathf.Lerp(x0, x1, (i + 0.5f) / n); c.Caja(m, V(x, y(x) + 0.82f, z), V(0.8f, 0.5f, 0.34f), 0.04f); }
                    }
                }
            }
        }

        void Tajamar(string m, float x, float ancho, float alto, float W)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                var k = new[] { P(-ancho * 0.5f, -0.05f), P(ancho * 0.5f, -0.05f), P(0f, ancho * 0.85f) };
                c.Extrusion(m, V(x, alto * 0.5f, s * W * 0.5f), k, alto, V(s * 90f, 0f, 0f), 0.05f);
            }
        }

        // Puente macizo: un paño con los vanos calados por debajo. Devuelve la altura de las claves.
        void Macizo(string cuerpo, string dovela, float x0, float x1, int n, float pila, float hs, float fl, bool apunt, float W, float estribo, Func<float, float> y)
        {
            float luz = (x1 - x0 - 2f * estribo - pila * (n - 1)) / n;
            var k = new List<Vector2> { P(x0, 0f) };
            var curvas = new List<List<Vector2>>();
            for (int i = 0; i < n; i++)
            {
                float a = x0 + estribo + i * (luz + pila);
                var cu = Curva(a, a + luz, hs, fl, apunt, n > 3 ? 6 : 12);
                curvas.Add(cu);
                k.Add(P(a, 0f)); k.AddRange(cu); k.Add(P(a + luz, 0f));
            }
            k.Add(P(x1, 0f));
            for (int i = 16; i >= 0; i--) { float x = Mathf.Lerp(x0, x1, i / 16f); k.Add(P(x, y(x))); }
            c.Extrusion(cuerpo, Vector3.zero, k.ToArray(), W, default, 0.05f);
            foreach (var cu in curvas) Anillo(dovela, cu, Mathf.Min(0.45f, pila * 0.45f), W + 0.18f);
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            string tipo = f.S("tipo", "macizo"), arco = f.S("arco", "medio"), pretil = f.S("pretil", "muro");
            int n = f.I("n", 1);
            bool lomo = f.B("lomo"), taja = f.B("tajamar");
            float L = f.Ancho, H = f.Alto, W = f.Fondo, hL = L * 0.5f;
            string cuerpo = c.Mat("m1", "piedra"), dovela = c.Mat("m2", "piedra_oscura"), piso = c.Mat("m3", "asfalto");

            if (tipo == "macizo")
            {
                float hp = pretil == "baranda" ? 1.05f : 0.85f, cima = H - hp;
                Func<float, float> y = x => lomo ? cima - (cima * (n == 1 ? 0.62f : 0.22f)) * (x * x) / (hL * hL) : cima;
                float pila = n == 1 ? 1.6f : Mathf.Max(0.8f, L * 0.2f / n), estribo = n == 1 ? L * (arco == "rebajado" ? 0.1f : 0.18f) : n > 3 ? 0.9f : 1.8f;
                float luz = (L - 2f * estribo - pila * (n - 1)) / n;
                float fl = arco == "rebajado" ? Mathf.Min(luz * 0.22f, cima * 0.55f) : arco == "apuntado" ? cima * 0.62f : Mathf.Min(luz * 0.5f, cima - 0.6f);
                float hs = Mathf.Max(0.3f, cima - fl - (lomo ? 0.55f : 0.65f));
                Macizo(cuerpo, dovela, -hL, hL, n, pila, hs, fl, arco == "apuntado", W, estribo, y);
                Banda(piso, y, -hL, hL, -0.02f, 0.08f, 0f, W - 0.65f);
                Pretil(pretil, dovela, y, -hL, hL, W);
                if (taja) for (int i = 1; i < n; i++) Tajamar(dovela, -hL + estribo + i * (luz + pila) - pila * 0.5f, pila, hs + fl * 0.35f, W);
                c.ColisionCaja(V(0f, cima - 0.3f, 0f), V(L, 0.6f, W));
                c.ColisionCaja(V(-hL + estribo * 0.5f, cima * 0.35f, 0f), V(estribo, cima * 0.7f, W));
                c.ColisionCaja(V(hL - estribo * 0.5f, cima * 0.35f, 0f), V(estribo, cima * 0.7f, W));
            }
            else if (tipo == "doble")
            {
                float y1 = H * 0.56f, cima = H - 0.85f;
                float luz = (L - 1.8f - 1.1f * (n - 1)) / n;
                Macizo(cuerpo, dovela, -hL, hL, n, 1.1f, y1 - luz * 0.5f - 0.7f, luz * 0.5f, false, W, 0.9f, x => y1);
                for (int s = -1; s <= 1; s += 2) c.Caja(dovela, V(0f, y1 + 0.1f, s * W * 0.5f), V(L + 0.1f, 0.25f, 0.3f), 0.04f);
                int m = n * 2;
                float l2 = (L - 1f - 0.6f * (m - 1)) / m;
                var k = new List<Vector2> { P(-hL, y1) };
                for (int i = 0; i < m; i++)
                {
                    float a = -hL + 0.5f + i * (l2 + 0.6f), hs = cima - 0.45f - l2 * 0.5f;
                    k.Add(P(a, y1)); k.AddRange(Curva(a, a + l2, hs, l2 * 0.5f, false, 6)); k.Add(P(a + l2, y1));
                }
                k.Add(P(hL, y1)); k.Add(P(hL, cima)); k.Add(P(-hL, cima));
                c.Extrusion(cuerpo, Vector3.zero, k.ToArray(), W * 0.82f, default, 0.04f);
                Banda(piso, x => cima, -hL, hL, -0.02f, 0.08f, 0f, W - 0.65f, 1);
                Pretil("muro", dovela, x => cima, -hL, hL, W);
                c.ColisionCaja(V(0f, cima - 0.3f, 0f), V(L, 0.6f, W));
                c.ColisionCaja(V(0f, y1 - 0.3f, 0f), V(L, 0.6f, W));
            }
            else if (tipo == "tablero")
            {
                float cima = H - 1.05f, a = hL * 0.82f, fl = cima - 1.5f;
                var cu = Curva(-a, a, 0f, fl, false, 16);
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * (W * 0.5f - 0.7f);
                    var k = new List<Vector2>(cu);
                    for (int i = cu.Count - 1; i >= 0; i--) k.Add(P(cu[i].x * (a - 1.1f) / a, cu[i].y * (fl - 0.75f) / fl));
                    k.Reverse();
                    c.Extrusion(cuerpo, V(0f, 0f, z), k.ToArray(), 0.9f, default, 0f);
                    for (int i = -4; i <= 4; i++)
                    {
                        float x = i * a / 4.6f, pie = Mathf.Sqrt(Mathf.Max(0f, 1f - x * x / (a * a))) * fl - 0.3f;
                        if (cima - pie > 0.6f) c.Caja(cuerpo, V(x, (pie + cima) * 0.5f, z), V(0.4f, cima - pie, 0.5f), 0.05f);
                    }
                }
                using (c.Detalle())
                    for (int i = -2; i <= 2; i++) { float x = i * a * 0.3f; c.Caja(cuerpo, V(x, Mathf.Sqrt(1f - x * x / (a * a)) * fl - 0.35f, 0f), V(0.3f, 0.3f, W - 1.4f), 0.03f); }
                for (int s = -1; s <= 1; s += 2)
                {
                    float ancho = hL - a + 0.6f;
                    c.Caja(dovela, V(s * (hL - ancho * 0.5f), cima * 0.5f, 0f), V(ancho, cima, W + 0.3f), 0.12f);
                    c.ColisionCaja(V(s * (hL - ancho * 0.5f), cima * 0.5f, 0f), V(ancho, cima, W));
                }
                c.Caja(cuerpo, V(0f, cima - 0.2f, 0f), V(L, 0.45f, W), 0.06f);
                Banda(piso, x => cima, -hL, hL, -0.02f, 0.08f, 0f, W - 0.65f, 1);
                Pretil("baranda", dovela, x => cima, -hL, hL, W);
                c.ColisionCaja(V(0f, cima - 0.2f, 0f), V(L, 0.45f, W));
            }
            else if (tipo == "cuerda")
            {
                float yd = H * 0.22f + 0.4f, luz = (L - 1.6f) / n;
                for (int i = 0; i <= n; i++)
                {
                    float x = -hL + 0.8f + i * luz;
                    c.Caja(dovela, V(x, (yd - 0.25f) * 0.5f, 0f), V(1.6f, yd - 0.25f, W + 0.4f), 0.14f);
                }
                c.Caja(cuerpo, V(0f, yd, 0f), V(L, 0.5f, W), 0.06f);
                Banda(piso, x => yd, -hL, hL, 0.2f, 0.32f, 0f, W - 0.9f, 1);
                for (int v = 0; v < n; v++)
                {
                    float x0 = -hL + 0.8f + v * luz, fl = H - yd - 0.35f;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float z = s * (W * 0.5f - 0.2f);
                        var pts = new Vector3[13];
                        for (int i = 0; i <= 12; i++) { float t = i / 12f; pts[i] = V(x0 + luz * t, yd + 0.15f + fl * 4f * t * (1f - t), z); }
                        c.Tubo(cuerpo, pts, 0.24f, 8);
                        int m = Mathf.RoundToInt(luz / 2.4f);
                        for (int i = 1; i < m; i++) { float t = i / (float)m; c.Tubo(dovela, new[] { V(x0 + luz * t, yd + 0.2f, z), V(x0 + luz * t, yd + 0.15f + fl * 4f * t * (1f - t), z) }, 0.07f, 5); }
                    }
                    using (c.Detalle())
                        for (int i = 4; i <= 8; i += 2) { float t = i / 12f; c.Tubo(cuerpo, new[] { V(x0 + luz * t, yd + 0.15f + fl * 4f * t * (1f - t), -W * 0.5f + 0.2f), V(x0 + luz * t, yd + 0.15f + fl * 4f * t * (1f - t), W * 0.5f - 0.2f) }, 0.12f, 6); }
                }
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2) c.Tubo(dovela, new[] { V(-hL, yd + 1.1f, s * (W * 0.5f - 0.45f)), V(hL, yd + 1.1f, s * (W * 0.5f - 0.45f)) }, 0.06f, 6);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 0; i <= 10; i++) c.Tubo(dovela, new[] { V(-hL + 0.1f + i * (L - 0.2f) / 10f, yd + 0.2f, s * (W * 0.5f - 0.45f)), V(-hL + 0.1f + i * (L - 0.2f) / 10f, yd + 1.1f, s * (W * 0.5f - 0.45f)) }, 0.05f, 4);
                c.ColisionCaja(V(0f, yd, 0f), V(L, 0.6f, W));
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * (hL - 0.8f), yd * 0.5f, 0f), V(1.6f, yd, W));
            }
            else // roto: faltan las dovelas del vano central
            {
                float cima = H - 0.85f, pila = 1.3f, estribo = 1.4f;
                float luz = (L - 2f * estribo - 2f * pila) / 3f, fl = Mathf.Min(luz * 0.5f, cima - 0.8f), hs = cima - fl - 0.6f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float a = estribo, b = a + luz, p = b + pila;
                    var cu = Curva(-hL + a, -hL + b, hs, fl, false, 10);
                    var media = Curva(-hL + p, -hL + p + luz, hs, fl, false, 10);
                    var k = new List<Vector2> { P(-hL, 0f), P(-hL + a, 0f) };
                    k.AddRange(cu); k.Add(P(-hL + b, 0f)); k.Add(P(-hL + p, 0f));
                    int corte = s < 0 ? 4 : 2;
                    for (int i = 0; i <= corte; i++) k.Add(media[i]);
                    float xr = media[corte].x;
                    k.Add(P(xr + 0.5f, (media[corte].y + cima) * 0.5f - 0.1f)); k.Add(P(xr - 0.2f, (media[corte].y + cima) * 0.5f + 0.2f)); k.Add(P(xr + 0.25f, cima)); k.Add(P(-hL, cima));
                    using (c.Grupo(Vector3.zero, V(0f, s < 0 ? 0f : 180f, 0f)))
                    {
                        c.Extrusion(cuerpo, Vector3.zero, k.ToArray(), W, default, 0.05f);
                        Anillo(dovela, cu, 0.4f, W + 0.18f);
                        Banda(piso, x => cima, -hL, xr, -0.02f, 0.08f, 0f, W - 0.65f, 1);
                        Pretil("muro", dovela, x => cima, -hL, xr - (s < 0 ? 0.8f : 0.3f), W);
                        Tajamar(dovela, -hL + b + pila * 0.5f, pila, hs + fl * 0.35f, W);
                        c.ColisionCaja(V((-hL + xr) * 0.5f, cima - 0.3f, 0f), V(xr + hL, 0.6f, W));
                    }
                }
                var r = c.Azar(3);
                for (int i = 0; i < 7; i++)
                {
                    var rad = V(r.Azar(0.4f, 1f), r.Azar(0.3f, 0.7f), r.Azar(0.4f, 0.9f));
                    c.Roca(i % 2 == 0 ? cuerpo : dovela, V(r.Azar(-luz * 0.4f, luz * 0.4f), rad.y * 0.45f, r.Azar(-W * 0.55f, W * 0.55f)), rad, i, 0.3f, default, 0.5f, 1);
                }
            }
        }
    }
}
