using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Peajes y controles viales. E: tipo (cabina|plaza|boveda|portico|reten|mariposa|torre|oficina|pasarela|carpa), cabinas
    [FamiliaMil("peaje_control", "vial")]
    public sealed class Familia_PeajeControl : IFamiliaGeo
    {
        string pared, horm, metal, franja;
        static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        // Caja viva (12 triángulos) para piezas chicas.
        static void B(ConstructorGeo c, string mat, Vector3 en, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, en, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        void Isla(ConstructorGeo c, float x, float fondo)
        {
            c.CajaRedonda(horm, P(x, 0.12f, 0), P(1.6f, 0.26f, fondo), 0.12f);
            using (c.Detalle()) c.Cilindro(franja, P(x, 0.55f, fondo * 0.5f - 0.35f), 0.16f, 0.65f, default, 8);
        }

        void Cabina(ConstructorGeo c, float x, float z, float y = 0.24f)
        {
            using (c.Grupo(P(x, y, z)))
            {
                c.Caja(pared, P(0, 0.5f, 0), P(1.3f, 1f, 1.9f), 0.08f);
                c.Caja("vidrio", P(0, 1.45f, 0), P(1.2f, 0.95f, 1.8f), 0.03f);
                c.Caja(pared, P(0, 2.04f, 0), P(1.46f, 0.26f, 2.06f), 0.08f);
                using (c.Detalle())
                    for (int a = -1; a <= 1; a += 2)
                        for (int b = -1; b <= 1; b += 2) B(c, metal, P(a * 0.61f, 1.45f, b * 0.91f), P(0.09f, 0.98f, 0.09f));
            }
        }

        // Brazo de barrera sobre pedestal: arranca en x y se extiende 'largo' (con signo), elevado 'grados'.
        void Barrera(ConstructorGeo c, float x, float z, float largo, float grados = 0f)
        {
            float s = Mathf.Sign(largo), l = Mathf.Abs(largo);
            c.Caja(franja, P(x, 0.55f, z), P(0.35f, 1.1f, 0.35f), 0.06f);
            using (c.Grupo(P(x, 1f, z), P(0, 0, s * grados)))
            {
                int n = 6;
                for (int i = 0; i < n; i++) B(c, i % 2 == 0 ? pared : franja, P(s * l * (i + 0.5f) / n, 0, 0.22f), P(l / n + 0.01f, 0.12f, 0.09f));
                B(c, metal, P(-s * 0.2f, 0, 0.22f), P(0.45f, 0.24f, 0.16f));
                c.Cilindro(metal, P(0, 0, 0.12f), 0.08f, 0.24f, P(90, 0, 0), 8);
            }
        }

        void Columna(ConstructorGeo c, float x, float z, float h, float r = 0.16f)
        {
            c.Cilindro(metal, P(x, h * 0.5f, z), r, h, default, 10);
        }

        void Semaforo(ConstructorGeo c, float x, float y, float z, bool verde)
        {
            using (c.Detalle())
            {
                B(c, metal, P(x, y, z), P(0.55f, 0.4f, 0.16f));
                B(c, verde ? (franja == "pintura_roja" ? pared : "pintura_blanca") : franja, P(x, y, z + 0.09f), P(0.22f, 0.22f, 0.05f));
            }
        }

        void Jersey(ConstructorGeo c, float x, float z, float yaw)
        {
            c.Extrusion(horm, P(x, 0, z), new[] { new Vector2(-0.35f, 0f), new Vector2(0.35f, 0f), new Vector2(0.32f, 0.22f), new Vector2(0.13f, 0.4f), new Vector2(0.1f, 0.95f), new Vector2(-0.1f, 0.95f), new Vector2(-0.13f, 0.4f), new Vector2(-0.32f, 0.22f) }, 2f, P(0, yaw, 0), 0.04f);
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "cabina");
            int n = f.I("cabinas", 1);
            horm = "hormigon"; pared = c.Mat("m1", "hormigon"); metal = "acero_oscuro"; franja = c.Mat("m2", "pintura_roja");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            float paso = w / Mathf.Max(1, n);
            float X(int i) => -w * 0.5f + paso * (i + 0.5f);

            if (tipo == "cabina")
            {
                Isla(c, 0, d); Cabina(c, 0, 0);
                c.Caja(metal, P(0, h - 0.1f, 0), P(2.2f, 0.18f, 2.9f), 0.06f);
                Columna(c, 0, 0, h - 0.15f, 0.07f);
                Barrera(c, 0.9f, 0.6f, w - 1f);
                Semaforo(c, 0, h + 0.2f, 1.1f, false);
            }
            else if (tipo == "plaza" || tipo == "boveda")
            {
                for (int i = 0; i < n; i++)
                {
                    Isla(c, X(i), d); Cabina(c, X(i), 0);
                    Barrera(c, X(i) + 0.85f, d * 0.32f, paso - 1.8f, i == 1 ? 70f : 0f);
                }
                if (tipo == "plaza")
                {
                    for (int i = 0; i < n; i++) { Columna(c, X(i), -d * 0.22f, h - 0.8f); Columna(c, X(i), d * 0.22f, h - 0.8f); Semaforo(c, X(i) + paso * 0.3f, h - 0.4f, d * 0.33f + 0.05f, i % 2 == 0); }
                    c.Caja(pared, P(0, h - 0.4f, 0), P(w + 0.8f, 0.75f, d * 0.66f), 0.15f);
                    using (c.Detalle()) c.Caja(franja, P(0, h - 0.4f, 0), P(w + 0.88f, 0.22f, d * 0.66f + 0.08f), 0.03f);
                }
                else
                {
                    float yb = h * 0.55f;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i <= n; i++) { float x = Mathf.Clamp(-w * 0.5f + paso * i, -w * 0.5f + 0.25f, w * 0.5f - 0.25f); Columna(c, x, s * d * 0.3f, yb + 0.1f, 0.2f); }
                        c.Caja(metal, P(0, yb, s * d * 0.3f), P(w, 0.3f, 0.35f), 0.05f);
                    }
                    var cont = new Vector2[18];
                    for (int k = 0; k <= 8; k++)
                    {
                        float g = Mathf.PI * k / 8f;
                        cont[k] = new Vector2(-Mathf.Cos(g) * d * 0.4f, yb + 0.1f + Mathf.Sin(g) * (h - yb - 0.1f));
                        cont[17 - k] = new Vector2(-Mathf.Cos(g) * (d * 0.4f - 0.25f), yb + 0.1f + Mathf.Sin(g) * (h - yb - 0.35f));
                    }
                    c.Extrusion(pared, P(0, 0, 0), cont, w, P(0, 90, 0));
                }
                c.ColisionCaja(P(X(0), 1.2f, 0), P(1.6f, 2.4f, 2.2f));
                c.ColisionCaja(P(X(n - 1), 1.2f, 0), P(1.6f, 2.4f, 2.2f));
                c.ColisionCaja(P(0, h - 0.4f, 0), P(w, 0.8f, d * 0.66f));
            }
            else if (tipo == "portico")
            {
                franja = "pintura_verde"; pared = "pintura_blanca";
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.25f);
                    c.Caja(horm, P(x, 0.25f, 0), P(0.9f, 0.5f, 0.9f), 0.08f);
                    Columna(c, x, 0, h, 0.2f);
                    c.ColisionCaja(P(x, h * 0.5f, 0), P(0.5f, h, 0.5f));
                }
                c.Tubo(metal, new[] { P(-w * 0.5f + 0.25f, h - 0.1f, 0), P(w * 0.5f - 0.25f, h - 0.1f, 0) }, 0.14f, 8);
                c.Tubo(metal, new[] { P(-w * 0.5f + 0.25f, h - 1f, 0), P(w * 0.5f - 0.25f, h - 1f, 0) }, 0.14f, 8);
                using (c.Detalle())
                    for (int i = 0; i < 10; i++)
                        c.Tubo(metal, new[] { P(-w * 0.5f + 0.25f + (w - 0.5f) * i / 10f, h - (i % 2 == 0 ? 1f : 0.1f), 0), P(-w * 0.5f + 0.25f + (w - 0.5f) * (i + 1) / 10f, h - (i % 2 == 0 ? 0.1f : 1f), 0) }, 0.05f, 5);
                for (int i = 0; i < n; i++)
                {
                    c.Caja(franja, P(X(i) * 0.8f, h - 0.6f, 0.22f), P(paso * 0.55f, 1.15f, 0.14f), 0.04f);
                    using (c.Detalle()) { B(c, pared, P(X(i) * 0.8f, h - 0.45f, 0.3f), P(paso * 0.4f, 0.14f, 0.04f)); B(c, pared, P(X(i) * 0.8f, h - 0.8f, 0.3f), P(paso * 0.28f, 0.14f, 0.04f)); }
                    Semaforo(c, X(i) * 0.8f, h - 1.38f, 0.1f, i % 2 == 1);   // verde = blanco
                }
                c.ColisionCaja(P(0, h - 0.55f, 0), P(w, 1.1f, 0.4f));
            }
            else if (tipo == "reten")
            {
                Cabina(c, -w * 0.5f + 1f, 0, 0f);
                c.Cilindro(metal, P(-w * 0.5f + 1f, 2.24f, 0), 1.3f, 0.2f, default, 10);
                Barrera(c, -w * 0.5f + 2.1f, 0.4f, w - 2.8f);
                c.Caja(metal, P(w * 0.5f - 0.6f, 0.5f, 0.6f), P(0.2f, 1f, 0.2f), 0.04f);
                Jersey(c, -0.6f, d * 0.35f, 90f); Jersey(c, w * 0.28f, -d * 0.35f, 90f);
                var r = c.Azar(2);
                for (int fila = 0; fila < 3; fila++)
                    for (int i = 0; i < 4 - fila; i++)
                        c.Bolsa(pared, P(-w * 0.5f + 0.5f + i * 0.62f + fila * 0.31f, 0.13f + fila * 0.23f, 1.35f), P(0.66f, 0.26f, 0.4f), P(0, r.Azar(-6f, 6f), 0));
                c.ColisionCaja(P(-w * 0.5f + 1.2f, 1.1f, 0.3f), P(2.4f, 2.2f, 2.6f));
                c.ColisionCaja(P(-0.6f, 0.5f, d * 0.35f), P(2f, 1f, 0.7f));
                c.ColisionCaja(P(w * 0.28f, 0.5f, -d * 0.35f), P(2f, 1f, 0.7f));
            }
            else if (tipo == "mariposa")
            {
                for (int i = 0; i < n; i++) { Cabina(c, 0, -d * 0.2f + i * 2.8f); Barrera(c, 0.9f, -d * 0.2f + i * 2.8f, w * 0.5f - 1.1f, 45f); Barrera(c, -0.9f, -d * 0.2f + i * 2.8f, -(w * 0.5f - 1.1f)); }
                Isla(c, 0, d);
                for (int s = -1; s <= 1; s += 2) Columna(c, 0, s * d * 0.36f, h - 1f, 0.25f);
                c.Caja(metal, P(0, h - 1f, 0), P(0.5f, 0.35f, d * 0.85f), 0.08f);
                for (int s = -1; s <= 1; s += 2)
                    c.Caja(pared, P(s * w * 0.25f, h - 0.5f, 0), P(w * 0.53f, 0.16f, d * 0.8f), 0.05f, P(0, 0, s * Mathf.Atan2(1f, w * 0.5f) * Mathf.Rad2Deg));
                c.ColisionCaja(P(0, 1.2f, 0), P(1.6f, 2.4f, d * 0.8f));
                c.ColisionCaja(P(0, h - 0.6f, 0), P(w, 0.7f, d * 0.8f));
            }
            else if (tipo == "torre")
            {
                float piso = h - 2.7f;
                for (int a = -1; a <= 1; a += 2)
                    for (int b = -1; b <= 1; b += 2) c.Tubo(metal, new[] { P(a * 1.3f - 1f, 0, b * 1.3f), P(a * 1f - 1f, piso, b * 1f) }, 0.12f, 8);
                using (c.Detalle())
                    for (int b = -1; b <= 1; b += 2)
                    {
                        c.Tubo(metal, new[] { P(-2.27f, 0.2f, b * 1.27f), P(0.02f, piso * 0.95f, b * 1.02f) }, 0.05f, 5);
                        c.Tubo(metal, new[] { P(0.27f, 0.2f, b * 1.27f), P(-2.02f, piso * 0.95f, b * 1.02f) }, 0.05f, 5);
                    }
                c.Caja(horm, P(-1f, piso + 0.1f, 0), P(2.9f, 0.22f, 2.9f), 0.05f);
                c.Caja(pared, P(-1f, piso + 0.65f, 0), P(2.4f, 0.9f, 2.4f), 0.1f);
                c.Caja("vidrio", P(-1f, piso + 1.55f, 0), P(2.3f, 0.9f, 2.3f), 0.03f);
                c.Tronco(franja, P(-1f, piso + 2.35f, 0), 2.1f, 0.5f, 0.7f, P(0, 45, 0), 4);
                using (c.Detalle())
                    for (int a = -1; a <= 1; a += 2)
                        for (int b = -1; b <= 1; b += 2) c.Caja(metal, P(a * 1.16f - 1f, piso + 1.55f, b * 1.16f), P(0.12f, 0.95f, 0.12f), 0.02f);
                c.Escalera(metal, P(-1f, 0, -d * 0.5f + (d * 0.5f - 1.4f) * 0.5f), 0.9f, piso + 0.2f, d * 0.5f - 1.4f, 10);
                Barrera(c, 0.9f, 1.2f, w * 0.5f + 0.5f);
                c.ColisionCaja(P(-1f, piso + 1.2f, 0), P(2.9f, 2.6f, 2.9f));
                c.ColisionCaja(P(-1f, piso * 0.5f, 0), P(2.4f, piso, 2.4f));
            }
            else if (tipo == "oficina")
            {
                float ow = w * 0.38f, ox = -w * 0.5f + ow * 0.5f, oh = h - 0.5f;
                c.Caja(pared, P(ox, oh * 0.5f, 0), P(ow, oh, d * 0.8f), 0.08f);
                c.Caja(franja, P(ox, oh + 0.15f, 0), P(ow + 0.3f, 0.35f, d * 0.8f + 0.3f), 0.08f);
                using (c.Detalle())
                {
                    for (int i = -1; i <= 1; i++) B(c, "vidrio", P(ox + i * ow * 0.29f, oh * 0.62f, d * 0.4f), P(ow * 0.22f, oh * 0.26f, 0.08f));
                    c.Caja(metal, P(ox, oh * 0.2f, d * 0.4f), P(0.9f, oh * 0.4f, 0.08f), 0.02f);
                    c.Cilindro(metal, P(ox - ow * 0.3f, h + 0.55f, -d * 0.2f), 0.04f, 1.6f, default, 6);
                    c.Caja(metal, P(ox + ow * 0.15f, h + 0.1f, 0), P(1.2f, 0.55f, 0.9f), 0.08f);
                }
                float cx = w * 0.5f - 1.1f;
                Isla(c, cx, d); Cabina(c, cx, 0); Columna(c, cx, -1.3f, h - 0.7f);
                c.Caja(franja, P((ox + ow * 0.5f + w * 0.5f) * 0.5f, h - 0.65f, -0.3f), P(w - ow + 0.2f, 0.3f, 3f), 0.08f);
                Barrera(c, cx - 0.85f, d * 0.3f, -(cx - 0.85f - (ox + ow * 0.5f)) + 0.2f);
                c.ColisionCaja(P(ox, oh * 0.5f, 0), P(ow, oh, d * 0.8f));
                c.ColisionCaja(P(cx, 1.2f, 0), P(1.6f, 2.4f, 2.2f));
            }
            else if (tipo == "pasarela")
            {
                float y = h - 1.6f;
                for (int i = 0; i < n; i++) { Isla(c, X(i) * 0.75f, d); Cabina(c, X(i) * 0.75f, 0.9f); Barrera(c, X(i) * 0.75f + 0.85f, d * 0.4f, paso * 0.75f - 1.8f, 0f); }
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.5f);
                    c.Caja(horm, P(x, y * 0.5f, -1.4f), P(0.8f, y, 1.4f), 0.1f);
                    using (c.Grupo(P(x, 0, d * 0.5f * 0.3f - 0.7f), P(0, 180, 0))) c.Escalera(metal, Vector3.zero, 1f, y + 0.25f, d * 0.6f, 11);
                    c.ColisionCaja(P(x, y * 0.5f, -0.9f), P(1f, y, 3f));
                }
                c.Caja(horm, P(0, y + 0.1f, -1.4f), P(w, 0.35f, 1.5f), 0.06f);
                for (int s = -1; s <= 1; s += 2) c.Caja(pared, P(0, y + 0.85f, -1.4f + s * 0.7f), P(w, 0.5f, 0.08f), 0.02f);
                using (c.Detalle())
                    for (int i = 0; i <= 8; i++)
                        for (int s = -1; s <= 1; s += 2) B(c, metal, P(-w * 0.5f + 0.1f + (w - 0.2f) * i / 8f, y + 0.9f, -1.4f + s * 0.7f), P(0.09f, 1.35f, 0.12f));
                c.Caja(franja, P(0, h - 0.05f, -1.4f), P(w, 0.14f, 1.7f), 0.04f);
                c.ColisionCaja(P(0, y + 0.8f, -1.4f), P(w, 1.6f, 1.6f));
            }
            else   // carpa
            {
                pared = "lona";
                float cw = w * 0.55f, cx = -w * 0.5f + cw * 0.5f, cd = d * 0.62f, alero = h * 0.68f;
                for (int a = -1; a <= 1; a += 2)
                    for (int b = -1; b <= 1; b += 2) Columna(c, cx + a * cw * 0.47f, b * cd * 0.47f, alero, 0.07f);
                var g = new Vector3[5, 5];
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 5; j++)
                    {
                        float u = i / 4f - 0.5f, v = j / 4f - 0.5f;
                        g[i, j] = P(cx + u * cw, alero - 0.02f + (h - alero) * (1f - 2f * Mathf.Abs(u)) - (j % 2 == 1 ? 0.09f : 0f), v * cd);
                    }
                c.Lamina(pared, g, default, default, 0.03f);
                c.Caja(metal, P(cx, 0.8f, -0.3f), P(1.6f, 0.09f, 0.8f), 0.02f);
                c.Caja(metal, P(cx, 0.4f, -0.3f), P(1.4f, 0.8f, 0.1f), 0.02f);
                c.Caja(franja, P(cx - 0.3f, 1.03f, -0.3f), P(0.5f, 0.36f, 0.34f), 0.05f);
                for (int i = 0; i < 4; i++)
                {
                    float x = w * 0.14f + i * 0.2f * w * 0.5f, z = (i % 2 == 0 ? 1 : -1) * d * 0.33f;
                    c.Cilindro(franja, P(x, 0.45f, z), 0.34f, 0.9f, default, 12);
                    using (c.Detalle()) { c.Toro(pared, P(x, 0.62f, z), 0.345f, 0.035f, default, 12, 5); c.Toro(metal, P(x, 0.3f, z), 0.345f, 0.025f, default, 12, 4); }
                }
                Barrera(c, cx + cw * 0.5f + 0.3f, 0, w - cw - 0.6f, 15f);
                c.ColisionCaja(P(cx, 0.6f, -0.3f), P(1.6f, 1.2f, 0.8f));
                c.ColisionCaja(P(w * 0.3f, 0.45f, d * 0.33f), P(w * 0.4f, 0.9f, 0.7f));
                c.ColisionCaja(P(w * 0.3f, 0.45f, -d * 0.33f), P(w * 0.4f, 0.9f, 0.7f));
            }
        }
    }
}
