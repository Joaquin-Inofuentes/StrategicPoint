using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Restos de aeronaves. E: tipo (nariz|central|cola|heli|heli_cola|ala|turbina|caza|dron|rotor)
    [FamiliaMil("fuselaje_derribado", "ruinas")]
    public sealed class Familia_FuselajeDerribado : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "nariz");
            float L = f.Ancho, H = f.Alto, D = f.Fondo;
            string piel = c.Mat("m1", "metal_claro"), negro = c.Mat("m2", "acero_oscuro");
            var r = c.Azar(9);
            int lados = lod == 0 ? 16 : lod == 1 ? 10 : 6;

            // Casco elíptico a lo largo de X: cada estación = (x, centroY, radioY, radioZ).
            void Casco(string m, Vector4[] est, bool rasgarIni, bool rasgarFin)
            {
                var s = new Vector3[est.Length][];
                for (int i = 0; i < est.Length; i++)
                {
                    s[i] = new Vector3[lados];
                    bool roto = (i == 0 && rasgarIni) || (i == est.Length - 1 && rasgarFin);
                    for (int j = 0; j < lados; j++)
                    {
                        float g = j * Mathf.PI * 2f / lados;
                        float dx = roto ? ((j * 7) % 5 - 2) * est[i].z * 0.17f : 0f;
                        s[i][j] = new Vector3(est[i].x + dx, est[i].y + Mathf.Cos(g) * est[i].z, Mathf.Sin(g) * est[i].w);
                    }
                }
                c.Loft(m, s);
            }
            // Superficie alar: planta (x, z) con raíz en z = 0, extruida con poco espesor.
            void Ala(string m, Vector3 pos, Vector2[] planta, float espesor, Vector3 giro = default)
            {
                using (c.Grupo(pos, giro)) c.Extrusion(m, Vector3.zero, planta, espesor, new Vector3(90f, 0f, 0f), espesor * 0.3f);
            }
            void Costillas(float x, float cy, float rad)
            {
                using (c.Detalle())
                {
                    c.Toro(negro, new Vector3(x, cy, 0f), rad * 0.9f, rad * 0.07f, new Vector3(0f, 0f, 90f), 16, 5);
                    for (int i = 0; i < 6; i++)
                    {
                        float g = i * Mathf.PI / 3f + 0.3f;
                        var p = new Vector3(x, cy + Mathf.Cos(g) * rad * 0.9f, Mathf.Sin(g) * rad * 0.9f);
                        var q = p + new Vector3(r.Azar(-0.6f, 0.6f), r.Azar(-0.4f, 0.4f), r.Azar(-0.4f, 0.4f)) * rad * 0.6f;
                        q.y = Mathf.Max(q.y, 0.03f);
                        c.Tubo(negro, new[] { p, q }, 0.025f, 5);
                    }
                }
            }
            void Ventanas(float x0, float x1, float cy, float rz, int n, float alto)
            {
                using (c.Detalle())
                    for (int i = 0; i < n; i++)
                        for (int s = -1; s <= 1; s += 2)
                            c.Caja(negro, new Vector3(Mathf.Lerp(x0, x1, i / (float)Math.Max(1, n - 1)), cy, s * rz * 0.975f), new Vector3(alto * 0.75f, alto, 0.09f), 0.04f);
            }
            void Restos(float rx, float rz, int n)
            {
                float suelo = float.MaxValue;
                foreach (var pz in c.Piezas) suelo = Mathf.Min(suelo, pz.Min.y);
                using (c.Detalle())
                    for (int i = 0; i < n; i++)
                        c.Caja(i % 2 == 0 ? piel : negro, new Vector3(r.Azar(-rx, rx), suelo + 0.027f, r.Azar(-rz, rz)), new Vector3(r.Azar(0.3f, 0.9f), 0.05f, r.Azar(0.2f, 0.6f)), 0.012f, new Vector3(0f, r.Azar(0f, 180f), 0f));
            }

            if (tipo == "nariz")
            {
                float R = H * 0.5f;
                Casco(piel, new[] { new Vector4(-L * 0.5f, R, R, R), new Vector4(-L * 0.1f, R, R, R), new Vector4(L * 0.2f, R, R * 0.97f, R * 0.96f), new Vector4(L * 0.38f, R * 0.86f, R * 0.74f, R * 0.72f), new Vector4(L * 0.47f, R * 0.75f, R * 0.42f, R * 0.4f), new Vector4(L * 0.5f, R * 0.7f, R * 0.1f, R * 0.1f) }, true, false);
                Costillas(-L * 0.52f, R, R);
                using (c.Detalle()) for (int s = -1; s <= 1; s += 2) c.Caja(negro, new Vector3(L * 0.33f, R * 1.45f, s * R * 0.4f), new Vector3(R * 0.45f, R * 0.3f, R * 0.5f), 0.05f, new Vector3(s * 28f, 0f, -26f));
                Ventanas(-L * 0.4f, L * 0.12f, R * 1.15f, R, 7, R * 0.24f);
                Restos(L * 0.6f, D * 0.6f, 6);
                c.ColisionCaja(new Vector3(0f, R, 0f), new Vector3(L * 0.95f, H * 0.95f, R * 1.8f));
            }
            else if (tipo == "central")
            {
                float R = H * 0.4f;
                Casco(piel, new[] { new Vector4(-L * 0.45f, R, R, R), new Vector4(0f, R, R, R), new Vector4(L * 0.45f, R, R, R) }, true, true);
                Costillas(-L * 0.47f, R, R); Costillas(L * 0.47f, R, R);
                Ala(piel, new Vector3(0f, R * 0.7f, R * 0.7f), new[] { new Vector2(L * 0.22f, 0f), new Vector2(-L * 0.18f, D * 0.55f), new Vector2(-L * 0.34f, D * 0.52f), new Vector2(-L * 0.18f, 0f) }, 0.22f, new Vector3(7f, 0f, 0f));
                Ala(piel, new Vector3(0f, R * 0.5f, -R * 0.7f), new[] { new Vector2(L * 0.22f, 0f), new Vector2(L * 0.02f, -D * 0.18f), new Vector2(-L * 0.1f, -D * 0.12f), new Vector2(-L * 0.2f, -D * 0.19f), new Vector2(-L * 0.18f, 0f) }, 0.22f);
                c.Cilindro(negro, new Vector3(-L * 0.02f, R * 0.4f, D * 0.26f), R * 0.38f, L * 0.24f, new Vector3(0f, 0f, 90f), 14);
                Ventanas(-L * 0.36f, L * 0.36f, R * 1.2f, R, 8, R * 0.24f);
                Restos(L * 0.6f, D * 0.4f, 7);
                c.ColisionCaja(new Vector3(0f, R, 0f), new Vector3(L * 0.9f, R * 2f, R * 2f));
            }
            else if (tipo == "cola")
            {
                float R = H * 0.2f;
                Casco(piel, new[] { new Vector4(-L * 0.5f, R * 1.35f, R * 0.2f, R * 0.15f), new Vector4(-L * 0.25f, R * 1.15f, R * 0.6f, R * 0.55f), new Vector4(L * 0.15f, R, R * 0.92f, R * 0.9f), new Vector4(L * 0.5f, R, R, R) }, false, true);
                Costillas(L * 0.52f, R, R);
                var deriva = new[] { new Vector2(-L * 0.06f, 0f), new Vector2(-L * 0.36f, H - R * 1.6f), new Vector2(-L * 0.5f, H - R * 1.6f), new Vector2(-L * 0.4f, 0f) };
                c.Extrusion(piel, new Vector3(0f, R * 1.6f, 0f), deriva, 0.2f, default, 0.06f);
                using (c.Detalle()) c.Extrusion("pintura_roja", new Vector3(0f, R * 1.6f, 0f), new[] { new Vector2(-L * 0.25f, (H - R * 1.6f) * 0.55f), new Vector2(-L * 0.33f, (H - R * 1.6f) * 0.85f), new Vector2(-L * 0.46f, (H - R * 1.6f) * 0.85f), new Vector2(-L * 0.445f, (H - R * 1.6f) * 0.55f) }, 0.24f, default, 0.02f);
                for (int s = -1; s <= 1; s += 2)
                    Ala(piel, new Vector3(-L * 0.28f, R * 1.15f, 0f), new[] { new Vector2(L * 0.12f, 0f), new Vector2(-L * 0.1f, s * D * 0.5f), new Vector2(-L * 0.18f, s * D * 0.49f), new Vector2(-L * 0.1f, 0f) }, 0.14f);
                Restos(L * 0.6f, D * 0.5f, 6);
                c.ColisionCaja(new Vector3(L * 0.1f, R, 0f), new Vector3(L * 0.8f, R * 2f, R * 2f));
            }
            else if (tipo == "heli")
            {
                float R = H * 0.36f, y = R + 0.35f;
                using (c.Grupo(Vector3.zero, default))
                {
                    Casco(piel, new[] { new Vector4(-L * 0.28f, y + R * 0.2f, R * 0.45f, R * 0.45f), new Vector4(-L * 0.1f, y, R, R * 0.95f), new Vector4(L * 0.14f, y, R, R * 0.95f), new Vector4(L * 0.27f, y - R * 0.2f, R * 0.7f, R * 0.7f), new Vector4(L * 0.33f, y - R * 0.35f, R * 0.2f, R * 0.25f) }, false, false);
                    c.Esfera(negro, new Vector3(L * 0.17f, y + R * 0.1f, 0f), new Vector3(R * 0.9f, R * 0.75f, R * 0.94f), default, 12);
                    c.Tubo(piel, new[] { new Vector3(-L * 0.24f, y + R * 0.2f, 0f), new Vector3(-L * 0.5f, y + R * 0.45f, 0f) }, R * 0.28f, 10, R * 0.16f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(negro, new[] { new Vector3(-L * 0.22f, 0.05f, s * R), new Vector3(L * 0.2f, 0.05f, s * R), new Vector3(L * 0.28f, 0.25f, s * R) }, 0.06f, 7);
                        for (int i = -1; i <= 1; i += 2) c.Tubo(negro, new[] { new Vector3(i * L * 0.1f, 0.05f, s * R), new Vector3(i * L * 0.08f, y - R * 0.6f, s * R * 0.5f) }, 0.05f, 6);
                    }
                    var cubo = new Vector3(0f, y + R * 1.35f, 0f);
                    c.Cilindro(negro, new Vector3(0f, y + R * 1.1f, 0f), R * 0.16f, R * 0.55f, default, 10);
                    // palas: dos rotas, una caída hasta el suelo
                    c.Barrido(negro, Rect(0.16f, 0.025f), new[] { cubo, new Vector3(L * 0.2f, cubo.y - 0.15f, D * 0.14f), new Vector3(L * 0.46f, 0.05f, D * 0.42f) });
                    c.Barrido(negro, Rect(0.16f, 0.025f), new[] { cubo, new Vector3(-L * 0.18f, cubo.y - 0.1f, -D * 0.2f), new Vector3(-L * 0.3f, cubo.y - 0.5f, -D * 0.48f) });
                    c.Barrido(negro, Rect(0.16f, 0.025f), new[] { cubo, new Vector3(-L * 0.07f, cubo.y + 0.1f, D * 0.14f) });
                }
                Restos(L * 0.5f, D * 0.5f, 5);
                c.ColisionCaja(new Vector3(0f, y, 0f), new Vector3(L * 0.6f, R * 2f, R * 2f));
            }
            else if (tipo == "heli_cola")
            {
                float R = D * 0.22f;
                Casco(piel, new[] { new Vector4(-L * 0.42f, H * 0.42f, R * 0.4f, R * 0.35f), new Vector4(L * 0.1f, R * 1.7f, R * 0.7f, R * 0.65f), new Vector4(L * 0.5f, R, R, R) }, false, true);
                Costillas(L * 0.5f, R, R);
                c.Extrusion(piel, Vector3.zero, new[] { new Vector2(-L * 0.36f, H * 0.4f), new Vector2(-L * 0.44f, H), new Vector2(-L * 0.52f, H), new Vector2(-L * 0.47f, H * 0.4f), new Vector2(-L * 0.42f, 0f), new Vector2(-L * 0.36f, 0f) }, 0.14f, default, 0.04f);
                var cubo = new Vector3(-L * 0.45f, H * 0.66f, R * 0.7f);
                c.Cilindro(negro, cubo, 0.14f, 0.5f, new Vector3(90f, 0f, 0f), 10);
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.forward, 25f + i * 90f) * Vector3.up;
                    c.Barrido(negro, Rect(0.09f, 0.018f), new[] { cubo + Vector3.forward * 0.2f, cubo + Vector3.forward * 0.2f + d * H * (i == 2 ? 0.14f : 0.32f) });
                }
                Ala(piel, new Vector3(-L * 0.08f, R * 1.9f, 0f), new[] { new Vector2(0.35f, -D * 0.5f), new Vector2(0.35f, D * 0.5f), new Vector2(-0.25f, D * 0.5f), new Vector2(-0.25f, -D * 0.5f) }, 0.08f);
                Restos(L * 0.45f, D * 0.6f, 6);
                c.ColisionCaja(new Vector3(L * 0.1f, R * 1.4f, 0f), new Vector3(L * 0.8f, R * 2f, R * 1.6f));
            }
            else if (tipo == "ala")
            {
                // ala clavada de punta
                var p = new[] { new Vector2(-D * 0.18f, 0f), new Vector2(D * 0.18f, 0f), new Vector2(D * 0.5f, H * 0.14f), new Vector2(D * 0.16f, H * 0.55f), new Vector2(-D * 0.02f, H), new Vector2(-D * 0.24f, H * 0.98f), new Vector2(-D * 0.34f, H * 0.5f), new Vector2(-D * 0.5f, H * 0.12f) };
                using (c.Grupo(new Vector3(-L * 0.2f, D * 0.055f, 0f), new Vector3(0f, 0f, -18f)))
                {
                    c.Extrusion(piel, new Vector3(0f, -0.05f, 0f), p, 0.34f, default, 0.12f);
                    using (c.Detalle())
                    {
                        c.Extrusion("pintura_roja", new Vector3(0f, -0.05f, 0f), new[] { new Vector2(-D * 0.28f, H * 0.72f), new Vector2(D * 0.08f, H * 0.72f), new Vector2(D * 0.03f, H * 0.82f), new Vector2(-D * 0.265f, H * 0.82f) }, 0.38f, default, 0.02f);
                        for (int i = 0; i < 3; i++) c.Tubo(negro, new[] { new Vector3(-D * 0.1f + i * D * 0.12f, H * 0.12f, 0.19f), new Vector3(-D * 0.18f + i * D * 0.07f, H * 0.7f - i * H * 0.1f, 0.19f) }, 0.02f, 5);
                    }
                }
                c.Cilindro(negro, new Vector3(L * 0.18f, 0.55f, D * 0.1f), 0.55f, L * 0.28f, new Vector3(0f, 25f, 90f), 14);
                c.Toro(piel, new Vector3(L * 0.18f, 0.55f, D * 0.1f), 0.55f, 0.08f, new Vector3(0f, 25f, 90f), 16, 6);
                c.Roca("tierra", new Vector3(-L * 0.2f, 0.18f, 0f), new Vector3(D * 0.6f, 0.45f, 0.9f), 2, 0.3f, default, 0.4f, 1);
                Restos(L * 0.5f, D * 0.5f, 7);
                c.ColisionCaja(new Vector3(-L * 0.12f, H * 0.45f, 0f), new Vector3(D * 0.6f, H * 0.9f, 0.4f), new Vector3(0f, 0f, -18f));
            }
            else if (tipo == "turbina")
            {
                float R = H * 0.5f;
                using (c.Grupo(new Vector3(0f, R * 1.02f + 0.03f, 0f), new Vector3(0f, 0f, -2f)))
                {
                    var tubo = new[] { new Vector2(R * 0.78f, -L * 0.32f), new Vector2(R * 0.93f, -L * 0.25f), new Vector2(R, L * 0.2f), new Vector2(R * 0.95f, L * 0.32f), new Vector2(R * 0.82f, L * 0.3f), new Vector2(R * 0.84f, L * 0.15f) };
                    c.Revolucion(piel, Vector3.zero, tubo, new Vector3(0f, 0f, -90f), 20);
                    c.Cilindro(negro, new Vector3(L * 0.17f, 0f, 0f), R * 0.85f, 0.1f, new Vector3(0f, 0f, 90f), 20);
                    c.Tronco(piel, new Vector3(L * 0.27f, 0f, 0f), R * 0.25f, 0.03f, L * 0.2f, new Vector3(0f, 0f, -90f), 12);
                    for (int i = 0; i < 14; i++)
                        using (c.Grupo(new Vector3(L * 0.235f, 0f, 0f), new Vector3(i * 360f / 14f, 0f, 0f)))
                            c.Caja(negro, new Vector3(0f, R * 0.52f, 0f), new Vector3(0.05f, R * 0.62f, R * 0.17f), 0.01f, new Vector3(0f, 32f, 0f));
                    c.Tronco(negro, new Vector3(-L * 0.4f, 0f, 0f), R * 0.45f, R * 0.66f, L * 0.2f, new Vector3(0f, 0f, -90f), 14);
                    Ala(piel, new Vector3(-L * 0.05f, R * 0.95f, 0f), new[] { new Vector2(L * 0.12f, -0.1f), new Vector2(-L * 0.02f, H * 0.3f), new Vector2(-L * 0.15f, -0.1f) }, 0.14f, new Vector3(-55f, 0f, 0f));
                }
                Restos(L * 0.7f, D * 0.7f, 6);
                c.ColisionCaja(new Vector3(0f, R, 0f), new Vector3(L * 0.9f, H * 0.95f, H * 0.95f));
            }
            else if (tipo == "caza")
            {
                // caza clavado de nariz
                float R = H * 0.09f, l = H * 1.12f;
                using (c.Grupo(new Vector3(-L * 0.2f, 0.3f, 0f), new Vector3(0f, 0f, 58f)))
                {
                    Casco(piel, new[] { new Vector4(-0.2f, 0f, R * 0.35f, R * 0.35f), new Vector4(l * 0.18f, 0f, R * 0.85f, R * 0.85f), new Vector4(l * 0.55f, 0f, R, R * 1.15f), new Vector4(l * 0.95f, 0f, R * 0.8f, R) }, false, false);
                    c.Cilindro(negro, new Vector3(l * 0.98f, 0f, 0f), R * 0.65f, l * 0.08f, new Vector3(0f, 0f, 90f), 14);
                    c.Esfera(negro, new Vector3(l * 0.3f, R * 0.8f, 0f), new Vector3(R * 2f, R * 0.65f, R * 0.65f), default, 12);
                    for (int s = -1; s <= 1; s += 2)
                        Ala(piel, new Vector3(l * 0.62f, 0f, s * R * 0.8f), new[] { new Vector2(-l * 0.18f, 0f), new Vector2(l * 0.18f, s * D * 0.42f), new Vector2(l * 0.28f, s * D * 0.42f), new Vector2(l * 0.24f, 0f) }, 0.12f);
                    c.Extrusion(piel, new Vector3(l * 0.72f, R * 0.7f, 0f), new[] { new Vector2(0f, 0f), new Vector2(l * 0.19f, R * 3.4f), new Vector2(l * 0.28f, R * 3.4f), new Vector2(l * 0.24f, 0f) }, 0.1f, default, 0.03f);
                }
                c.Roca("tierra", new Vector3(-L * 0.2f, 0.22f, 0f), new Vector3(1.6f, 0.55f, 1.4f), 5, 0.3f, default, 0.4f, 1);
                Restos(L * 0.5f, D * 0.4f, 7);
                c.ColisionCaja(new Vector3(-L * 0.2f + l * 0.26f, l * 0.42f + 0.3f, 0f), new Vector3(l, R * 2f, R * 2.2f), new Vector3(0f, 0f, 58f));
            }
            else if (tipo == "dron")
            {
                float R = H * 0.24f, y = R * 1.1f;
                Casco(piel, new[] { new Vector4(-L * 0.45f, y, R * 0.35f, R * 0.35f), new Vector4(-L * 0.15f, y, R * 0.65f, R * 0.7f), new Vector4(L * 0.2f, y, R * 0.7f, R * 0.75f), new Vector4(L * 0.34f, y + R * 0.25f, R, R * 0.85f), new Vector4(L * 0.46f, y, R * 0.35f, R * 0.35f) }, false, false);
                Ala(piel, new Vector3(0f, y, 0f), new[] { new Vector2(L * 0.1f, 0f), new Vector2(0f, D * 0.5f), new Vector2(-L * 0.08f, D * 0.5f), new Vector2(-L * 0.09f, 0f) }, 0.08f, new Vector3(6f, 0f, 0f));
                Ala(piel, new Vector3(0f, y, 0f), new[] { new Vector2(L * 0.1f, 0f), new Vector2(L * 0.04f, -D * 0.2f), new Vector2(-L * 0.04f, -D * 0.16f), new Vector2(-L * 0.09f, 0f) }, 0.08f);
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(piel, new Vector3(-L * 0.38f, y, s * R * 0.3f), new[] { new Vector2(L * 0.07f, 0f), new Vector2(-L * 0.05f, H - y), new Vector2(-L * 0.11f, H - y), new Vector2(-L * 0.05f, 0f) }, 0.05f, new Vector3(s * 38f, 0f, 0f), 0.015f);
                c.Esfera(negro, new Vector3(L * 0.32f, y - R * 0.6f, 0f), Vector3.one * R * 0.55f, default, 10);
                c.Cilindro(negro, new Vector3(-L * 0.47f, y, 0f), 0.08f, 0.2f, new Vector3(0f, 0f, 90f), 8);
                for (int s = -1; s <= 1; s += 2) c.Caja(negro, new Vector3(-L * 0.49f, y + s * R * 0.55f, 0f), new Vector3(0.05f, R * 1.1f, 0.1f), 0.015f);
                Restos(L * 0.5f, D * 0.4f, 5);
                c.ColisionCaja(new Vector3(0f, y, 0f), new Vector3(L * 0.9f, R * 1.6f, R * 1.6f));
            }
            else   // rotor: cabezal de helicóptero con palas dobladas sobre el terreno
            {
                c.Roca("tierra", new Vector3(0f, 0.12f, 0f), new Vector3(1.1f, 0.35f, 1.1f), 3, 0.25f, default, 0.4f, 1);
                c.Tubo(negro, new[] { new Vector3(0f, 0.1f, 0f), new Vector3(0.25f, H * 0.8f, 0.1f) }, 0.2f, 10, 0.14f);
                var cubo = new Vector3(0.25f, H * 0.8f, 0.1f);
                c.Cilindro(piel, cubo, 0.45f, 0.3f, new Vector3(0f, 0f, -12f), 14);
                c.Cupula(negro, cubo + Vector3.up * 0.1f, 0.25f, 0.22f, default, 10);
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f + 20f) * Vector3.forward;
                    float largo = L * 0.5f * (i == 3 ? 0.4f : 1f);
                    var fin = d * largo; fin.y = i == 1 ? H : i == 3 ? H * 0.7f : 0.04f;
                    var medio = d * largo * 0.5f; medio.y = H * (i == 1 ? 0.75f : 0.62f);
                    c.Barrido(piel, Rect(0.22f, 0.03f), new[] { cubo, medio, fin });
                    c.Tubo(negro, new[] { cubo, cubo + d * 0.9f - Vector3.up * 0.04f }, 0.09f, 8);
                }
                Restos(L * 0.3f, D * 0.3f, 7);
                c.ColisionCapsula(new Vector3(0f, H * 0.4f, 0f), 0.4f, H * 0.8f);
            }
        }

        static Vector2[] Rect(float w, float h) => new[] { new Vector2(-w, -h), new Vector2(w, -h), new Vector2(w * 1.05f, 0f), new Vector2(w, h), new Vector2(-w, h), new Vector2(-w * 1.05f, 0f) };
    }
}
