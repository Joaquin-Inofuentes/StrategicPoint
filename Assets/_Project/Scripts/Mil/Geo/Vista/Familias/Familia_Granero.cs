using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Graneros y establos. E: tipo (gambrel|alero|quonset|establo|silo|redondo|troje|henil|monitor|horreo|ele)
    [FamiliaMil("granero", "rural")]
    public sealed class Familia_Granero : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "gambrel");
            string muro = c.Mat("m1", "pintura_roja"), techo = c.Mat("m2", "acero_oscuro");
            const string madO = "madera_oscura", claro = "pintura_blanca";

            // Faldón: placa entre dos puntos del perfil (x,y), de fondo z.
            void Faldon(Vector2 a, Vector2 b, float z, float fondo, float cz = 0f)
            {
                var d = b - a;
                c.Caja(techo, new Vector3((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, cz + z), new Vector3(d.magnitude + 0.12f, 0.14f, fondo), 0.02f, new Vector3(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            }
            // Nave a dos aguas centrada en o, cumbrera a lo largo de Z.
            void Nave(Vector3 o, float ancho, float fondo, float hm, float hc, string mat)
            {
                float a = ancho * 0.5f;
                using (c.Grupo(o))
                {
                    c.Extrusion(mat, Vector3.zero, new[] { new Vector2(-a, 0f), new Vector2(a, 0f), new Vector2(a, hm), new Vector2(0f, hm + hc), new Vector2(-a, hm) }, fondo, default, 0.04f);
                    float k = 0.35f / a;
                    Faldon(new Vector2(-a - 0.35f, hm - hc * k + 0.08f), new Vector2(0f, hm + hc + 0.08f), 0f, fondo + 0.5f);
                    Faldon(new Vector2(0f, hm + hc + 0.08f), new Vector2(a + 0.35f, hm - hc * k + 0.08f), 0f, fondo + 0.5f);
                }
            }
            void Porton(float x, float z, float w, float h)
            {
                c.Caja(madO, new Vector3(x, h * 0.5f, z), new Vector3(w, h, 0.1f), 0.02f);
                using (c.Detalle())
                {
                    float d = z + 0.07f, ang = Mathf.Atan2(h, w * 0.5f) * Mathf.Rad2Deg, l = Mathf.Sqrt(h * h + w * w * 0.25f) - 0.15f;
                    c.Caja(claro, new Vector3(x, h, d), new Vector3(w + 0.2f, 0.14f, 0.06f), 0.01f);
                    foreach (float s in new[] { -0.5f, 0f, 0.5f }) c.Caja(claro, new Vector3(x + s * w, h * 0.5f, d), new Vector3(0.12f, h, 0.06f), 0.01f);
                    foreach (int s in new[] { -1, 1 }) c.Caja(claro, new Vector3(x + s * w * 0.25f, h * 0.5f, d), new Vector3(l, 0.09f, 0.04f), 0.01f, new Vector3(0f, 0f, s * ang));
                }
            }
            void Ventana(Vector3 p, float w = 0.7f, float h = 0.7f, float giro = 0f)
            {
                using (c.Detalle())
                using (c.Grupo(p, new Vector3(0f, giro, 0f)))
                {
                    c.Caja(claro, Vector3.zero, new Vector3(w + 0.16f, h + 0.16f, 0.08f), 0.015f);
                    c.Caja(madO, new Vector3(0f, 0f, 0.03f), new Vector3(w, h, 0.07f), 0.01f);
                }
            }

            switch (tipo)
            {
                case "gambrel":
                    {
                        const float a = 3.6f, hm = 3.2f, fo = 9f;
                        c.Extrusion(muro, Vector3.zero, new[] { new Vector2(-a, 0f), new Vector2(a, 0f), new Vector2(a, hm), new Vector2(2.4f, 5.1f), new Vector2(0f, 6.1f), new Vector2(-2.4f, 5.1f), new Vector2(-a, hm) }, fo, default, 0.05f);
                        var pts = new[] { new Vector2(-a - 0.3f, hm - 0.3f), new Vector2(-2.45f, 5.18f), new Vector2(0f, 6.2f), new Vector2(2.45f, 5.18f), new Vector2(a + 0.3f, hm - 0.3f) };
                        for (int i = 0; i < 4; i++) Faldon(pts[i], pts[i + 1], 0f, fo + 0.6f);
                        Porton(0f, fo * 0.5f + 0.03f, 3f, 3f);
                        c.Caja(madO, new Vector3(0f, 4.3f, fo * 0.5f + 0.02f), new Vector3(1.3f, 1.1f, 0.1f), 0.02f);
                        foreach (int s in new[] { -1, 1 }) { Ventana(new Vector3(s * 2.6f, 1.8f, fo * 0.5f)); foreach (float z in new[] { -2.5f, 2f }) Ventana(new Vector3(s * a, 1.7f, z), 0.8f, 0.7f, s * 90f); }
                    }
                    break;
                case "alero":
                    Nave(new Vector3(-1.2f, 0f, 0f), 5.2f, 7f, 3.6f, 1.8f, muro);
                    c.Caja(muro, new Vector3(2.4f, 1.15f, -0.5f), new Vector3(2.2f, 2.3f, 5.6f), 0.05f);
                    Faldon(new Vector2(1.3f, 3.15f), new Vector2(3.95f, 2.25f), -0.5f, 6.1f);
                    Porton(-1.2f, 3.53f, 2.4f, 2.6f);
                    Ventana(new Vector3(-1.2f, 4.1f, 3.5f));
                    c.Caja(madO, new Vector3(2.4f, 0.95f, 2.3f), new Vector3(1.1f, 1.9f, 0.1f), 0.02f);
                    foreach (float z in new[] { -2.2f, 0.8f }) Ventana(new Vector3(3.5f, 1.4f, z), 0.7f, 0.5f, 90f);
                    break;
                case "quonset":
                    {
                        const float R = 3.2f, fo = 9f;
                        var arc = new Vector2[13];
                        for (int i = 0; i <= 12; i++) { float g = (180f - i * 15f) * Mathf.Deg2Rad; arc[i] = new Vector2(Mathf.Cos(g) * R, Mathf.Sin(g) * R); }
                        c.Extrusion(techo, Vector3.zero, arc, fo, default, 0.04f);
                        for (int i = 0; i < 7; i++) c.Arco(madO, new Vector3(0f, 0f, -fo * 0.5f + 0.1f + i * (fo - 0.2f) / 6f), R * 2f - 0.1f, R - 0.05f, 0.13f, 0.14f, default, 14);
                        c.Extrusion(muro, new Vector3(0f, 0f, fo * 0.5f), new[] { new Vector2(-2.6f, 0f), new Vector2(2.6f, 0f), new Vector2(2.4f, 1.7f), new Vector2(1.4f, 2.7f), new Vector2(-1.4f, 2.7f), new Vector2(-2.4f, 1.7f) }, 0.1f, default, 0f);
                        Porton(0f, fo * 0.5f + 0.1f, 2.4f, 2.3f);
                        foreach (int s in new[] { -1, 1 }) Ventana(new Vector3(s * 1.9f, 1.4f, fo * 0.5f + 0.05f), 0.6f, 0.6f);
                    }
                    break;
                case "establo":
                    {
                        const float w = 11f, fo = 3.6f;
                        c.Caja(muro, new Vector3(0f, 1.35f, -0.2f), new Vector3(w, 2.7f, fo - 0.4f), 0.05f);
                        c.Caja(techo, new Vector3(0f, 2.95f, 0.15f), new Vector3(w + 0.5f, 0.14f, fo + 1.3f), 0.02f, new Vector3(8f, 0f, 0f));
                        for (int i = 0; i < 6; i++) c.Caja(madO, new Vector3(-w * 0.5f + 0.1f + i * (w - 0.2f) / 5f, 1.38f, fo * 0.5f + 0.4f), new Vector3(0.16f, 2.76f, 0.16f), 0.02f);
                        for (int i = 0; i < 5; i++)
                        {
                            float x = -w * 0.5f + (i + 0.5f) * w / 5f;
                            c.Caja(madO, new Vector3(x, 1.2f, fo * 0.5f - 0.38f), new Vector3(1.2f, 2.1f, 0.08f), 0.02f);
                            c.Caja(techo, new Vector3(x, 0.65f, fo * 0.5f - 0.31f), new Vector3(1.3f, 1.1f, 0.08f), 0.02f);
                            using (c.Detalle()) foreach (int s in new[] { -1, 1 }) c.Caja(claro, new Vector3(x, 0.65f, fo * 0.5f - 0.26f), new Vector3(1.6f, 0.08f, 0.04f), 0.01f, new Vector3(0f, 0f, s * 40f));
                        }
                    }
                    break;
                case "silo":
                    Nave(new Vector3(-1.6f, 0f, 0f), 5f, 6f, 3f, 1.7f, muro);
                    Porton(-1.6f, 3.03f, 2.3f, 2.5f);
                    Ventana(new Vector3(-1.6f, 3.6f, 3f));
                    c.Cilindro(claro, new Vector3(2.8f, 4f, -0.5f), 1.6f, 8f, default, 18, 0.05f);
                    c.Cupula(techo, new Vector3(2.8f, 7.98f, -0.5f), 1.68f, 1.4f, default, 18);
                    using (c.Detalle())
                    {
                        for (int i = 1; i <= 5; i++) c.Toro(techo, new Vector3(2.8f, i * 1.35f, -0.5f), 1.61f, 0.04f, default, 18, 4);
                        c.Caja(techo, new Vector3(2.8f, 4f, 1.14f), new Vector3(0.5f, 7.6f, 0.1f), 0.02f);
                    }
                    c.ColisionCaja(new Vector3(-1.6f, 2.3f, 0f), new Vector3(5f, 4.6f, 6f));
                    c.ColisionCapsula(new Vector3(2.8f, 4.5f, -0.5f), 1.6f, 9f);
                    break;
                case "redondo":
                    {
                        const float R = 4.2f;
                        c.Cilindro(muro, new Vector3(0f, 1.7f, 0f), R, 3.4f, default, 12, 0.05f);
                        c.Revolucion(techo, new Vector3(0f, 3.35f, 0f), new[] { new Vector2(R + 0.4f, 0f), new Vector2(R * 0.82f, 1.3f), new Vector2(R * 0.45f, 2.2f), new Vector2(0.8f, 2.6f) }, default, 12);
                        c.Cilindro(claro, new Vector3(0f, 6.3f, 0f), 0.8f, 0.8f, default, 8);
                        c.Tronco(techo, new Vector3(0f, 7.05f, 0f), 1.05f, 0.05f, 0.75f, default, 8);
                        using (c.Detalle()) c.Toro(claro, new Vector3(0f, 3.3f, 0f), R + 0.02f, 0.1f, default, 24, 4);
                        Porton(0f, R * 0.99f, 1.9f, 2.6f);
                        foreach (float a in new[] { 60f, 120f, 180f, 240f, 300f })
                        {
                            var d = G.Eje(Vector3.up, a) * Vector3.forward;
                            Ventana(d * R * 0.99f + Vector3.up * 1.8f, 0.7f, 0.8f, a);
                        }
                        c.ColisionCapsula(new Vector3(0f, 3f, 0f), R, 7f);
                    }
                    break;
                case "troje":
                    {
                        // Troje de maíz: paredes de listones que se abren hacia arriba, sobre pilotes.
                        const float fo = 6f;
                        foreach (int sx in new[] { -1, 1 })
                        {
                            foreach (float z in new[] { -2.7f, 0f, 2.7f })
                            {
                                c.Caja(madO, new Vector3(sx * 0.8f, 0.3f, z), new Vector3(0.4f, 0.6f, 0.4f), 0.05f);
                                c.Tubo(madO, new[] { new Vector3(sx * 0.95f, 0.6f, z), new Vector3(sx * 1.5f, 3.2f, z) }, 0.08f, 6);
                            }
                            for (int i = 0; i < 9; i++)
                            {
                                float t = i / 8f;
                                c.Caja(muro, new Vector3(sx * Mathf.Lerp(0.95f, 1.5f, t), 0.7f + t * 2.45f, 0f), new Vector3(0.08f, 0.17f, fo), 0.01f, new Vector3(0f, 0f, -sx * 12f));
                            }
                        }
                        c.Caja(madO, new Vector3(0f, 0.65f, 0f), new Vector3(2f, 0.14f, fo), 0.02f);
                        c.Extrusion("hoja_seca", Vector3.zero, new[] { new Vector2(-0.85f, 0.65f), new Vector2(0.85f, 0.65f), new Vector2(1.38f, 3.1f), new Vector2(-1.38f, 3.1f) }, fo - 0.25f, default, 0f);
                        Faldon(new Vector2(-1.95f, 3.1f), new Vector2(0f, 4.2f), 0f, fo + 0.5f);
                        Faldon(new Vector2(0f, 4.2f), new Vector2(1.95f, 3.1f), 0f, fo + 0.5f);
                        c.Extrusion(muro, Vector3.zero, new[] { new Vector2(-1.55f, 3.1f), new Vector2(1.55f, 3.1f), new Vector2(0f, 4.1f) }, fo - 0.1f, default, 0f);
                    }
                    break;
                case "henil":
                    {
                        const float a = 3.5f, b = 4f;
                        foreach (int s in new[] { -1, 1 })
                        {
                            foreach (float z in new[] { -b, 0f, b })
                            {
                                c.Caja(madO, new Vector3(s * a, 1.8f, z), new Vector3(0.24f, 3.6f, 0.24f), 0.03f);
                                using (c.Detalle()) c.Tubo(madO, new[] { new Vector3(s * a, 2.6f, z), new Vector3(s * (a - 0.9f), 3.55f, z) }, 0.07f, 5);
                            }
                            c.Caja(madO, new Vector3(s * a, 3.55f, 0f), new Vector3(0.22f, 0.22f, b * 2f + 0.3f), 0.03f);
                            Faldon(new Vector2(s < 0 ? -a - 0.5f : 0f, s < 0 ? 3.45f : 5.1f), new Vector2(s < 0 ? 0f : a + 0.5f, s < 0 ? 5.1f : 3.45f), 0f, b * 2f + 0.8f);
                        }
                        foreach (float z in new[] { -b, 0f, b })
                        {
                            c.Caja(madO, new Vector3(0f, 3.55f, z), new Vector3(a * 2f, 0.18f, 0.18f), 0.02f);
                            c.Caja(madO, new Vector3(0f, 4.25f, z), new Vector3(0.16f, 1.5f, 0.16f), 0.02f);
                        }
                        foreach (float x in new[] { -2f, -0.3f, 1.4f }) c.Caja("hoja_seca", new Vector3(x, 0.55f, -2f), new Vector3(1.6f, 1.1f, 2.6f), 0.18f);
                        c.Caja("hoja_seca", new Vector3(-1.1f, 1.55f, -2.2f), new Vector3(1.8f, 0.95f, 2f), 0.18f);
                        c.ColisionCaja(new Vector3(-0.3f, 0.9f, -2f), new Vector3(5f, 1.8f, 2.6f));
                        c.ColisionCaja(new Vector3(-a, 1.8f, 0f), new Vector3(0.25f, 3.6f, b * 2f));
                        c.ColisionCaja(new Vector3(a, 1.8f, 0f), new Vector3(0.25f, 3.6f, b * 2f));
                    }
                    break;
                case "monitor":
                    {
                        const float fo = 7.5f;
                        c.Extrusion(muro, Vector3.zero, new[] { new Vector2(-4.5f, 0f), new Vector2(4.5f, 0f), new Vector2(4.5f, 2.3f), new Vector2(1.9f, 3.3f), new Vector2(1.9f, 5f), new Vector2(0f, 5.9f), new Vector2(-1.9f, 5f), new Vector2(-1.9f, 3.3f), new Vector2(-4.5f, 2.3f) }, fo, default, 0.04f);
                        Faldon(new Vector2(-4.85f, 2.24f), new Vector2(-1.9f, 3.4f), 0f, fo + 0.5f);
                        Faldon(new Vector2(1.9f, 3.4f), new Vector2(4.85f, 2.24f), 0f, fo + 0.5f);
                        Faldon(new Vector2(-2.2f, 4.94f), new Vector2(0f, 5.98f), 0f, fo + 0.5f);
                        Faldon(new Vector2(0f, 5.98f), new Vector2(2.2f, 4.94f), 0f, fo + 0.5f);
                        Porton(0f, fo * 0.5f + 0.03f, 2.6f, 2.8f);
                        foreach (float x in new[] { -0.9f, 0.9f }) Ventana(new Vector3(x, 4.2f, fo * 0.5f));
                        foreach (int s in new[] { -1, 1 }) { Ventana(new Vector3(s * 3.1f, 1.3f, fo * 0.5f)); foreach (float z in new[] { -2f, 0f, 2f }) Ventana(new Vector3(s * 1.9f, 4.3f, z), 0.7f, 0.6f, s * 90f); }
                    }
                    break;
                case "horreo":
                    {
                        foreach (int sx in new[] { -1, 1 })
                            foreach (float z in new[] { -2f, 0f, 2f })
                            {
                                c.Tronco("piedra", new Vector3(sx * 0.9f, 0.6f, z), 0.28f, 0.17f, 1.2f, default, 8);
                                c.Cilindro("piedra", new Vector3(sx * 0.9f, 1.26f, z), 0.42f, 0.14f, default, 12);
                            }
                        c.Caja(madO, new Vector3(0f, 1.42f, 0f), new Vector3(2.5f, 0.22f, 5f), 0.03f);
                        Nave(new Vector3(0f, 1.52f, 0f), 2.2f, 4.6f, 1.7f, 0.85f, muro);
                        using (c.Detalle()) for (int i = 0; i < 15; i++) foreach (int s in new[] { -1, 1 }) c.Caja(madO, new Vector3(s * 1.11f, 2.35f, -2f + i * 0.285f), new Vector3(0.05f, 1.45f, 0.08f), 0.01f);
                        c.Caja(madO, new Vector3(0f, 2.3f, 2.31f), new Vector3(0.8f, 1.5f, 0.08f), 0.02f);
                        c.Escalera("piedra", new Vector3(0f, 0f, 3.6f), 1f, 1.4f, 1.3f, 6, new Vector3(0f, 180f, 0f));
                    }
                    break;
                case "ele":
                    Nave(new Vector3(-2f, 0f, 0f), 4.6f, 10f, 2.8f, 1.6f, muro);
                    using (c.Grupo(new Vector3(2f, 0f, -2.8f), new Vector3(0f, 90f, 0f))) Nave(Vector3.zero, 4.4f, 5f, 2.4f, 1.4f, muro);
                    Porton(-2f, 5.03f, 2.2f, 2.4f);
                    Ventana(new Vector3(-2f, 3.4f, 5f));
                    foreach (float x in new[] { 1.2f, 3.2f }) { c.Caja(madO, new Vector3(x, 1f, -0.58f), new Vector3(1.1f, 2f, 0.1f), 0.02f); Ventana(new Vector3(x, 2.25f, -0.58f), 0.8f, 0.2f); }
                    foreach (float z in new[] { 0.8f, 3f }) Ventana(new Vector3(0.32f, 1.5f, z), 0.8f, 0.7f, 90f);
                    c.ColisionCaja(new Vector3(-2f, 2f, 0f), new Vector3(4.6f, 4f, 10f));
                    c.ColisionCaja(new Vector3(2f, 1.8f, -2.8f), new Vector3(5f, 3.6f, 4.4f));
                    break;
            }
        }
    }
}
