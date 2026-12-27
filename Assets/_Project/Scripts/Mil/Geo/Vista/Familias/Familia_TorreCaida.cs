using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Torres y chimeneas derribadas. E: tipo (munon|tumbada|reticulada|tanque|campanario|antena|silo|vigia|poste|cuadrada)
    [FamiliaMil("torre_caida", "ruinas")]
    public sealed class Familia_TorreCaida : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "munon");
            float L = f.Ancho, H = f.Alto, D = f.Fondo;
            var r = c.Azar(6);

            void Escombro(string m, float cx, float rx, float rz, int n)
            {
                using (c.Detalle())
                    for (int i = 0; i < n; i++)
                    {
                        float t = r.Azar(0.18f, 0.45f);
                        c.Roca(m, new Vector3(cx + r.Azar(-rx, rx), t * 0.3f, r.Azar(-rz, rz)), new Vector3(t * 1.4f, t * 0.65f, t), i + 3, 0.35f, new Vector3(0f, r.Azar(0f, 180f), 0f), 0.5f, 1);
                    }
            }
            // Borde superior quebrado de un tubo redondo.
            void Dientes(string m, Vector3 centro, float radio, float alto, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    float g = i * 360f / n, hh = alto * r.Azar(0.2f, 0.75f);
                    using (c.Grupo(centro, new Vector3(0f, g, 0f)))
                        c.Extrusion(m, new Vector3(0f, 0f, radio * 0.92f), new[] { new Vector2(-radio * 3.3f / n, -0.1f), new Vector2(radio * 3.3f / n, -0.1f), new Vector2(radio * r.Azar(-1f, 2f) / n, hh) }, radio * 0.14f, default, 0.015f);
                }
            }
            // Celosía cuadrada entre dos secciones.
            void Celosia(Vector3 a, Vector3 b, float wa, float wb, int tramos, float rad)
            {
                var eje = (b - a).normalized;
                var u = Vector3.Cross(eje, Vector3.forward).normalized; if (u.sqrMagnitude < 0.1f) u = Vector3.right;
                var v = Vector3.Cross(u, eje).normalized;
                Vector3 P(int k, float t) { float w = Mathf.Lerp(wa, wb, t) * 0.5f; return Vector3.Lerp(a, b, t) + u * ((k == 0 || k == 3) ? -w : w) + v * (k < 2 ? -w : w); }
                for (int k = 0; k < 4; k++) c.Tubo("oxido", new[] { P(k, 0f), P(k, 1f) }, rad, 6);
                for (int i = 0; i < tramos; i++)
                    for (int k = 0; k < 4; k++)
                    {
                        float t0 = i / (float)tramos, t1 = (i + 1f) / tramos;
                        c.Tubo("acero_oscuro", new[] { P(k, t0), P((k + 1) % 4, t1) }, rad * 0.5f, 4);
                        using (c.Detalle()) c.Tubo("acero_oscuro", new[] { P(k, t1), P((k + 1) % 4, t1) }, rad * 0.45f, 3);
                    }
            }

            if (tipo == "munon")
            {
                float R = D * 0.28f;
                c.Cilindro("hormigon", new Vector3(0f, 0.3f, 0f), R * 1.4f, 0.6f, default, 16);
                c.Tronco("ladrillo", new Vector3(0f, 0.5f + H * 0.35f, 0f), R, R * 0.82f, H * 0.7f, default, 18);
                using (c.Detalle()) for (int i = 1; i <= 3; i++) c.Toro("acero_oscuro", new Vector3(0f, 0.6f + H * 0.2f * i, 0f), R * (1f - 0.06f * i), 0.06f, default, 20, 5);
                Dientes("ladrillo", new Vector3(0f, 0.5f + H * 0.7f, 0f), R * 0.82f, H * 0.28f, 8);
                Escombro("ladrillo", L * 0.22f, L * 0.25f, D * 0.35f, 9);
                c.ColisionCapsula(new Vector3(0f, H * 0.45f, 0f), R, H * 0.9f);
            }
            else if (tipo == "tumbada")
            {
                float R = H * 0.42f, x = -L * 0.5f;
                c.Cilindro("hormigon", new Vector3(x + R, 0.25f, 0f), R * 1.35f, 0.5f, default, 16);
                c.Tronco("ladrillo", new Vector3(x + R, 0.4f + R * 0.9f, 0f), R, R * 0.92f, R * 1.8f, default, 18);
                Dientes("ladrillo", new Vector3(x + R, 0.4f + R * 1.8f, 0f), R * 0.92f, R * 0.8f, 7);
                float ini = x + R * 2.6f, paso = (L * 0.5f - ini) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    float rr = R * (0.85f - i * 0.1f);
                    var p = new Vector3(ini + paso * (i + 0.5f), rr + 0.03f, (i - 1) * D * 0.14f);
                    var giro = new Vector3(0f, (i - 1) * -9f + 3f, -90f);
                    c.Tronco("ladrillo", p, rr, rr * 0.9f, paso * 0.82f, giro, 16);
                    using (c.Detalle()) c.Toro("acero_oscuro", p, rr * 0.97f, 0.07f, giro, 18, 5);
                }
                Escombro("ladrillo", L * 0.1f, L * 0.38f, D * 0.45f, 12);
                c.ColisionCaja(new Vector3(x + R, R * 1.1f, 0f), new Vector3(R * 2f, R * 2.2f, R * 2f));
                c.ColisionCaja(new Vector3((ini + L * 0.5f) * 0.5f, R * 0.7f, 0f), new Vector3(L * 0.5f - ini, R * 1.4f, R * 2f));
            }
            else if (tipo == "reticulada")
            {
                var codo = new Vector3(-L * 0.28f, H * 0.82f, 0f);
                Celosia(new Vector3(-L * 0.38f, 0f, 0f), codo, D * 0.8f, D * 0.5f, 4, 0.1f);
                Celosia(codo, new Vector3(L * 0.5f, 0.35f, 0f), D * 0.5f, D * 0.22f, 7, 0.08f);
                for (int i = -1; i <= 1; i += 2) c.Caja("hormigon", new Vector3(-L * 0.38f, 0.15f, i * D * 0.4f), new Vector3(D, 0.3f, 0.6f), 0.06f);
                c.ColisionCaja(new Vector3(-L * 0.35f, H * 0.42f, 0f), new Vector3(D, H * 0.84f, D * 0.8f));
            }
            else if (tipo == "tanque")
            {
                float R = D * 0.42f;
                for (int i = 0; i < 4; i++)
                {
                    float x = i < 2 ? -L * 0.45f : -L * 0.12f, z = i % 2 == 0 ? -D * 0.35f : D * 0.35f;
                    float alto = i < 2 ? H : H * 0.45f;
                    c.Tubo("oxido", new[] { new Vector3(x, 0f, z), new Vector3(x + (i < 2 ? 0.5f : 0.9f), alto, z * 0.75f) }, 0.12f, 8);
                    c.Caja("hormigon", new Vector3(x, 0.12f, z), new Vector3(0.6f, 0.24f, 0.6f), 0.05f);
                }
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2) c.Tubo("acero_oscuro", new[] { new Vector3(-L * 0.45f, 0.3f, s * D * 0.35f), new Vector3(-L * 0.45f + 0.4f, H * 0.8f, -s * D * 0.28f) }, 0.05f, 6);
                var p = new Vector3(L * 0.22f, R * 0.98f + 0.208f * L * 0.225f, 0f);
                c.Cilindro("metal_claro", p, R, L * 0.45f, new Vector3(0f, 0f, -102f), 18, 0.1f);
                using (c.Detalle()) for (int i = -1; i <= 1; i++) c.Toro("oxido", p + G.Euler(new Vector3(0f, 0f, -102f)) * new Vector3(0f, i * L * 0.16f, 0f), R, 0.07f, new Vector3(0f, 0f, -102f), 18, 5);
                c.Tubo("oxido", new[] { new Vector3(-L * 0.45f + 0.5f, H, -D * 0.26f), new Vector3(-L * 0.45f + 0.5f, H, D * 0.26f), new Vector3(-L * 0.12f + 0.9f, H * 0.45f, D * 0.2625f) }, 0.08f, 6);
                c.ColisionCaja(p, new Vector3(L * 0.45f, R * 1.8f, R * 2f));
            }
            else if (tipo == "campanario")
            {
                float W = D * 0.7f, x = -L * 0.2f;
                c.Caja("piedra", new Vector3(x, H * 0.3f, 0f), new Vector3(W, H * 0.6f, W), 0.08f);
                using (c.Detalle()) { c.Caja("piedra_oscura", new Vector3(x, H * 0.6f, 0f), new Vector3(W * 1.12f, 0.22f, W * 1.12f), 0.05f); c.Arco("piedra_oscura", new Vector3(x, 0f, W * 0.52f), W * 0.34f, W * 0.25f, 0.18f, 0.12f); }
                for (int i = 0; i < 3; i++) c.Caja("piedra", new Vector3(x + (i == 1 ? W : -W) * 0.38f, H * 0.6f + H * (i == 0 ? 0.18f : 0.11f), (i == 2 ? W : -W) * 0.38f), new Vector3(W * 0.22f, H * (i == 0 ? 0.36f : 0.22f), W * 0.22f), 0.05f);
                using (c.Grupo(new Vector3(L * 0.25f, W * 0.43f, W * 0.15f), new Vector3(0f, 15f, -99f)))
                {
                    c.Tronco("madera", new Vector3(0f, 0f, 0f), W * 0.55f, 0.06f, H * 0.5f, default, 4);
                    c.Esfera("oxido", new Vector3(0f, H * 0.27f, 0f), Vector3.one * 0.2f, default, 8);
                }
                c.Revolucion("oxido", new Vector3(x + W * 0.9f, 0f, W * 0.55f), new[] { new Vector2(0.5f, 0f), new Vector2(0.38f, 0.14f), new Vector2(0.3f, 0.55f), new Vector2(0.12f, 0.72f), new Vector2(0f, 0.74f) }, default, 14);
                Escombro("piedra", 0f, L * 0.4f, D * 0.45f, 10);
                c.ColisionCaja(new Vector3(x, H * 0.3f, 0f), new Vector3(W, H * 0.6f, W));
            }
            else if (tipo == "antena")
            {
                var a = new Vector3(-L * 0.5f, 0.5f, 0f);
                c.Caja("hormigon", new Vector3(a.x, 0.25f, 0f), new Vector3(0.9f, 0.5f, 0.9f), 0.08f);
                Celosia(a, new Vector3(-L * 0.1f, H * 0.35f, 0f), 0.6f, 0.5f, 5, 0.05f);
                Celosia(new Vector3(-L * 0.1f, H * 0.35f, 0f), new Vector3(L * 0.45f, 0.3f, D * 0.2f), 0.5f, 0.35f, 7, 0.045f);
                c.Revolucion("metal_claro", new Vector3(L * 0.3f, 0.75f, -D * 0.2f), new[] { new Vector2(0.05f, 0f), new Vector2(0.55f, 0.12f), new Vector2(0.85f, 0.34f), new Vector2(0.8f, 0.37f), new Vector2(0f, 0.08f) }, new Vector3(-55f, 20f, 0f), 16);
                c.Tubo("acero_oscuro", new[] { new Vector3(L * 0.3f, 0f, -D * 0.3f), new Vector3(L * 0.3f, 0.82f, -D * 0.19f), new Vector3(L * 0.2f, H * 0.14f, D * 0.04f) }, 0.05f, 6);
                c.ColisionCaja(new Vector3(-L * 0.25f, H * 0.18f, 0f), new Vector3(L * 0.5f, H * 0.36f, 0.6f));
            }
            else if (tipo == "silo")
            {
                float R = D * 0.45f;
                var giro = new Vector3(0f, 0f, -76f);
                var centro = new Vector3(0.3f, R * 1.25f, 0f);
                c.Cilindro("metal_claro", centro, R, L * 0.72f, giro, 18, 0.1f);
                var eje = G.Euler(giro) * Vector3.up;
                c.Cupula("oxido", centro + eje * (L * 0.36f - 0.05f), R * 0.98f, R * 0.75f, giro, 18);
                using (c.Detalle()) for (int i = -2; i <= 2; i++) c.Toro("oxido", centro + eje * (i * L * 0.15f), R, 0.07f, giro, 20, 5);
                c.Cilindro("hormigon", new Vector3(-L * 0.42f, H * 0.2f, 0f), R * 1.05f, H * 0.4f, default, 18);
                Dientes("hormigon", new Vector3(-L * 0.42f, H * 0.4f, 0f), R, H * 0.55f, 8);
                Escombro("hormigon", -L * 0.1f, L * 0.3f, D * 0.5f, 8);
                c.ColisionCaja(centro, new Vector3(L * 0.75f, R * 2f, R * 2f));
            }
            else if (tipo == "vigia")
            {
                for (int i = 0; i < 4; i++)
                {
                    var p = new Vector3(i < 2 ? -D * 0.5f : D * 0.5f, 0f, i % 2 == 0 ? -D * 0.45f : D * 0.45f);
                    float alto = i == 0 ? H : i == 1 ? H * 0.8f : H * 0.4f;
                    c.Tubo("madera", new[] { p + new Vector3(-L * 0.2f, 0f, 0f), p * 0.75f + new Vector3(-L * 0.2f, alto, 0f) }, 0.11f, 8);
                }
                c.Tubo("madera_oscura", new[] { new Vector3(-L * 0.2f - D * 0.5f, 0.2f, -D * 0.45f), new Vector3(-L * 0.2f - D * 0.38f, H * 0.7f, D * 0.33f) }, 0.06f, 6);
                using (c.Grupo(new Vector3(L * 0.22f, D * 0.56f, 0f), new Vector3(8f, -12f, -38f)))
                {
                    c.Caja("madera", Vector3.zero, new Vector3(D * 1.4f, 0.16f, D * 1.4f), 0.03f);
                    for (int s = -1; s <= 1; s += 2) c.Caja("madera", new Vector3(0f, 0.55f, s * D * 0.66f), new Vector3(D * 1.3f, 0.9f, 0.08f), 0.02f);
                    c.Caja("madera", new Vector3(D * 0.66f, 0.55f, 0f), new Vector3(0.08f, 0.9f, D * 1.25f), 0.02f);
                    for (int s = -1; s <= 1; s += 2) c.Tubo("madera_oscura", new[] { new Vector3(-D * 0.6f, 0f, s * D * 0.6f), new Vector3(-D * 0.6f, 1.9f, s * D * 0.6f) }, 0.07f, 6);
                    c.Caja("oxido", new Vector3(-D * 0.25f, 2f, 0f), new Vector3(D * 1.1f, 0.07f, D * 1.6f), 0.015f, new Vector3(0f, 0f, 12f));
                }
                c.ColisionCaja(new Vector3(L * 0.22f, D * 0.45f, 0f), new Vector3(D * 1.4f, D * 0.9f, D * 1.4f));
            }
            else if (tipo == "poste")
            {
                c.Tronco("hormigon", new Vector3(-L * 0.45f, H * 0.2f, 0f), 0.24f, 0.21f, H * 0.4f, default, 12);
                var quiebre = new Vector3(-L * 0.45f, H * 0.4f, 0f);
                c.Tubo("hormigon", new[] { quiebre, new Vector3(L * 0.42f, 0.2f, 0f) }, 0.2f, 12, 0.13f);
                using (c.Detalle()) for (int i = 0; i < 4; i++) c.Tubo("oxido", new[] { quiebre + new Vector3(0f, -0.1f, (i - 1.5f) * 0.09f), quiebre + new Vector3(-0.15f + i * 0.1f, 0.6f, (i - 1.5f) * 0.3f) }, 0.022f, 5);
                c.Caja("madera_oscura", new Vector3(L * 0.36f, 0.45f, 0f), new Vector3(0.16f, 0.16f, D), 0.03f, new Vector3(6f, 0f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro("oxido", new Vector3(L * 0.36f, 0.6f, s * D * 0.42f), 0.08f, 0.2f, default, 8);
                    c.Tubo("oxido", new[] { new Vector3(L * 0.36f, 0.62f, s * D * 0.42f), new Vector3(L * 0.1f, 0.05f, s * D * 0.5f), new Vector3(-L * 0.2f, 0.05f, s * D * 0.2f), quiebre + new Vector3(0f, -0.2f, s * 0.2f) }, 0.025f, 5);
                }
                c.ColisionCapsula(new Vector3(-L * 0.45f, H * 0.2f, 0f), 0.24f, H * 0.4f);
            }
            else   // cuadrada: torre de ladrillo partida, la mitad superior apoyada en el muñón
            {
                float W = D * 0.62f, x = -L * 0.25f;
                var perfil = new[] { new Vector2(-W * 0.5f, 0f), new Vector2(W * 0.5f, 0f), new Vector2(W * 0.5f, H * 0.34f), new Vector2(W * 0.22f, H * 0.3f), new Vector2(W * 0.1f, H * 0.45f), new Vector2(-W * 0.16f, H * 0.42f), new Vector2(-W * 0.3f, H * 0.6f), new Vector2(-W * 0.5f, H * 0.55f) };
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Extrusion("ladrillo", new Vector3(x, 0f, s * W * 0.44f), perfil, W * 0.12f, default, 0.04f);
                    c.Extrusion("ladrillo", new Vector3(x + s * W * 0.44f, 0f, 0f), perfil, W * 0.12f, new Vector3(0f, 90f, 0f), 0.04f);
                }
                using (c.Grupo(new Vector3(x + W * 0.55f, H * 0.4f, 0f), new Vector3(0f, 0f, -112f)))
                {
                    c.Caja("ladrillo", new Vector3(0f, H * 0.3f, 0f), new Vector3(W * 0.85f, H * 0.55f, W * 0.85f), 0.08f);
                    c.Caja("hormigon", new Vector3(0f, H * 0.58f, 0f), new Vector3(W * 1.05f, 0.28f, W * 1.05f), 0.06f);
                    using (c.Detalle()) for (int i = 0; i < 2; i++) c.Caja("acero_oscuro", new Vector3(0f, H * (0.2f + 0.2f * i), W * 0.43f), new Vector3(W * 0.22f, H * 0.11f, 0.05f), 0.012f);
                }
                Escombro("ladrillo", x + W, L * 0.3f, D * 0.45f, 12);
                c.ColisionCaja(new Vector3(x, H * 0.22f, 0f), new Vector3(W, H * 0.44f, W));
            }
        }
    }
}
