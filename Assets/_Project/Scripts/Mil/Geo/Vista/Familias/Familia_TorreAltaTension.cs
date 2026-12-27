using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Torres reticuladas y antenas. E: tipo (celosia|delta|portico|mono|riostra|antena|celular|anclaje|ye|subestacion), brazos, platos
    [FamiliaMil("torre_alta_tension", "industrial")]
    public sealed class Familia_TorreAltaTension : IFamiliaGeo
    {
        ConstructorGeo c;
        string hierro, oscuro, aislante, banda;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        void Barra(Vector3 a, Vector3 b, float r, string m = null) => c.Tubo(m ?? hierro, new[] { a, b }, r, 4);

        // Celosía de 4 montantes entre dos secciones rectangulares.
        void Celosia(float x, float y0, float y1, float a0, float a1, int n, float r, string m = null, float prof = 1f)
        {
            Vector3 E(int i, float t) { float a = Mathf.Lerp(a0, a1, t); return V(x + (i == 0 || i == 3 ? -a : a), Mathf.Lerp(y0, y1, t), (i < 2 ? -a : a) * prof); }
            for (int i = 0; i < 4; i++) Barra(E(i, 0f), E(i, 1f), r, m);
            for (int p = 0; p < n; p++)
            {
                float t0 = p / (float)n, t1 = (p + 1) / (float)n;
                for (int i = 0; i < 4; i++)
                {
                    int j = (i + 1) % 4;
                    using (c.Detalle()) Barra(E(i, t1), E(j, t1), r * 0.6f, m);
                    using (c.Fino()) { Barra(E(i, t0), E(j, t1), r * 0.45f, m); if (i % 2 == 0) Barra(E(j, t0), E(i, t1), r * 0.45f, m); }
                }
            }
        }

        void Aislador(Vector3 p, float largo)
        {
            using (c.Detalle())
            {
                Barra(p, p - Vector3.up * largo, 0.04f, aislante);   // cadena clara: si no, los discos parecen sueltos
                for (int i = 1; i <= 3; i++) c.Cilindro(aislante, p - Vector3.up * (largo * i / 3.4f), 0.13f, 0.07f, default, 8, 0f);
            }
        }

        // Ménsula triangulada a un lado del fuste.
        void Brazo(float lado, float y, float desde, float hasta, float prof, float alza)
        {
            var punta = V(lado * hasta, y, 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                Barra(V(lado * desde, y, s * prof), punta, 0.06f);
                using (c.Detalle()) Barra(V(lado * desde, y + alza, s * prof), punta, 0.04f);
            }
            using (c.Fino()) Barra(V(lado * desde, y + alza, 0f), V(lado * (desde + hasta) * 0.5f, y, 0f), 0.03f);
            Aislador(punta, 0.9f);
        }

        void Zapatas(float a, float prof = 1f)
        {
            for (int i = 0; i < 4; i++) c.Caja("hormigon", V(i % 2 == 0 ? -a : a, 0.15f, (i < 2 ? -a : a) * prof), V(0.6f, 0.3f, 0.6f), 0.06f);
        }

        void Plato(Vector3 p, float r, float yaw)
        {
            using (c.Detalle())
            using (c.Grupo(p, V(0f, yaw, 0f)))
            {
                c.Revolucion(aislante, V(0f, 0f, 0.15f), new[] { new Vector2(r * 0.25f, -r * 0.25f), new Vector2(r * 0.8f, -r * 0.05f), new Vector2(r, r * 0.2f), new Vector2(r * 0.92f, r * 0.24f) }, V(90f, 0f, 0f), 14);
                Barra(V(0f, 0f, -0.3f), V(0f, 0f, 0.15f), 0.07f, oscuro);
                Barra(V(0f, 0f, 0.15f), V(0f, 0f, 0.15f + r * 0.7f), 0.025f, oscuro);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            string tipo = f.S("tipo", "celosia");
            int brazos = f.I("brazos", 3), platos = f.I("platos", 3);
            float W = f.Ancho, H = f.Alto;
            hierro = c.Mat("m1", "acero"); oscuro = c.Mat("m2", "acero_oscuro"); aislante = c.Mat("m3", "metal_claro"); banda = c.Mat("m4", "pintura_roja");
            float col = 1f;
            if (tipo == "riostra") oscuro = aislante;            // máximo 4 materiales
            if (tipo == "antena") { oscuro = hierro; banda = hierro; }

            if (tipo == "celosia")
            {
                float b = W * 0.22f, m = W * 0.08f, hm = H * 0.55f;
                Zapatas(b);
                Celosia(0f, 0.2f, hm, b, m, 4, 0.09f);
                Celosia(0f, hm, H * 0.92f, m, m * 0.7f, 4, 0.08f);
                Celosia(0f, H * 0.92f, H, m * 0.7f, 0.05f, 1, 0.06f);
                for (int i = 0; i < brazos; i++)
                    for (int s = -1; s <= 1; s += 2) Brazo(s, hm + (H * 0.36f) * (i + 0.2f) / brazos, m * 0.75f, W * (i == 1 ? 0.5f : 0.4f), m * 0.7f, 0.9f);
                col = b;
            }
            else if (tipo == "delta")
            {
                float b = W * 0.17f, cint = W * 0.055f, hc = H * 0.55f, hv = H * 0.82f;
                Zapatas(b);
                Celosia(0f, 0.2f, hc, b, cint, 4, 0.1f);
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int z = -1; z <= 1; z += 2)
                    {
                        Barra(V(s * cint, hc, z * cint), V(s * W * 0.3f, hv, z * 0.3f), 0.09f);
                        Barra(V(0f, hc + 0.8f, z * cint), V(s * W * 0.24f, hv, z * 0.3f), 0.06f);
                        Barra(V(s * W * 0.3f, hv, z * 0.3f), V(s * W * 0.3f, H, 0f), 0.05f);
                        Barra(V(s * W * 0.3f, H, 0f), V(s * W * 0.14f, hv + 0.7f, z * 0.3f), 0.04f);
                    }
                }
                for (int z = -1; z <= 1; z += 2)
                {
                    Barra(V(-W * 0.5f, hv, z * 0.3f), V(W * 0.5f, hv, z * 0.3f), 0.08f);
                    Barra(V(-W * 0.45f, hv + 0.7f, z * 0.3f), V(W * 0.45f, hv + 0.7f, z * 0.3f), 0.06f);
                    using (c.Detalle())
                        for (int i = 0; i < 10; i++)
                        {
                            float x0 = -W * 0.45f + W * 0.09f * i;
                            Barra(V(x0, hv, z * 0.3f), V(x0 + W * 0.045f, hv + 0.7f, z * 0.3f), 0.035f);
                            Barra(V(x0 + W * 0.045f, hv + 0.7f, z * 0.3f), V(x0 + W * 0.09f, hv, z * 0.3f), 0.035f);
                        }
                }
                Aislador(V(-W * 0.48f, hv, 0.3f), 1.2f); Aislador(V(0f, hv, 0.3f), 1.2f); Aislador(V(W * 0.48f, hv, 0.3f), 1.2f);
                col = b;
            }
            else if (tipo == "portico" || tipo == "subestacion")
            {
                int n = tipo == "portico" ? 2 : 4;
                float a = tipo == "portico" ? 0.7f : 0.4f, sep = (W - 2f * a - 0.4f) / (n - 1) * (tipo == "portico" ? 0.72f : 1f);
                float x0 = -sep * (n - 1) * 0.5f, yv = tipo == "portico" ? H * 0.83f : H * 0.78f;
                for (int i = 0; i < n; i++)
                {
                    float x = x0 + sep * i;
                    c.Caja("hormigon", V(x, 0.15f, 0f), V(a * 2.4f, 0.3f, a * 2.4f), 0.06f);
                    Celosia(x, 0.2f, yv, a, a * 0.6f, tipo == "portico" ? 6 : 3, 0.07f);
                    if (tipo == "portico" || i % 3 == 0) Celosia(x, yv, H, a * 0.6f, 0.05f, 1, 0.05f);
                }
                float media = tipo == "portico" ? W * 0.5f : -x0 + 0.3f;
                for (int z = -1; z <= 1; z += 2)
                {
                    Barra(V(-media, yv, z * a * 0.6f), V(media, yv, z * a * 0.6f), 0.08f);
                    Barra(V(-media, yv - 0.8f, z * a * 0.6f), V(media, yv - 0.8f, z * a * 0.6f), 0.06f);
                    using (c.Detalle())
                        for (int i = 0; i < 12; i++)
                        {
                            float x = -media + media / 6f * i;
                            Barra(V(x, yv - 0.8f, z * a * 0.6f), V(x + media / 12f, yv, z * a * 0.6f), 0.03f);
                            Barra(V(x + media / 12f, yv, z * a * 0.6f), V(x + media / 6f, yv - 0.8f, z * a * 0.6f), 0.03f);
                        }
                }
                for (int i = 0; i < 3; i++) Aislador(V((i - 1) * media * (tipo == "portico" ? 0.85f : 0.66f), yv - 0.8f, a * 0.6f), tipo == "portico" ? 1.4f : 1f);
                col = W * 0.4f;
            }
            else if (tipo == "mono" || tipo == "ye")
            {
                c.Cilindro("hormigon", V(0f, 0.25f, 0f), 0.75f, 0.5f, default, 10);
                if (tipo == "mono")
                {
                    c.Tronco(hierro, V(0f, H * 0.5f + 0.2f, 0f), 0.42f, 0.16f, H - 0.4f, default, 10);
                    for (int i = 0; i < brazos; i++)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float y = H * (0.62f + 0.32f * i / Mathf.Max(1, brazos - 1)), l = W * 0.5f - i * 0.25f;
                            var p = V(s * l, y + 0.45f, 0f);
                            c.Tubo(hierro, new[] { V(s * 0.15f, y - 0.25f, 0f), V(s * l * 0.55f, y + 0.3f, 0f), p }, 0.11f, 6, 0.06f);
                            Aislador(p, 1f);
                        }
                }
                else
                {
                    float yf = H * 0.55f;
                    c.Tronco(hierro, V(0f, yf * 0.5f + 0.2f, 0f), 0.6f, 0.4f, yf - 0.2f, default, 10);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(hierro, new[] { V(0f, yf - 0.3f, 0f), V(s * W * 0.22f, yf + H * 0.12f, 0f), V(s * W * 0.36f, H, 0f) }, 0.36f, 8, 0.16f);
                        Aislador(V(s * W * 0.33f, H * 0.83f, 0.45f), 1.2f);
                        c.Tubo(hierro, new[] { V(s * W * 0.3f, H * 0.83f, 0f), V(s * W * 0.33f, H * 0.83f, 0.45f) }, 0.07f, 6);
                    }
                    c.Tubo(hierro, new[] { V(-W * 0.33f, H * 0.88f, 0f), V(W * 0.33f, H * 0.88f, 0f) }, 0.13f, 8);
                    Aislador(V(0f, H * 0.87f, 0f), 1.4f);
                }
                col = 0.55f;
            }
            else if (tipo == "riostra")
            {
                float a = 0.28f;
                c.Caja("hormigon", V(0f, 0.15f, 0f), V(1.1f, 0.3f, 1.1f), 0.06f);
                for (int i = 0; i < 6; i++) Celosia(0f, 0.3f + (H - 2.3f) * i / 6f, 0.3f + (H - 2.3f) * (i + 1) / 6f, a, a, 2, 0.055f, i % 2 == 0 ? banda : aislante);
                Barra(V(0f, H - 2.1f, 0f), V(0f, H, 0f), 0.07f, oscuro);
                c.Cilindro(oscuro, V(0f, H - 2f, 0f), 0.44f, 0.1f, default, 8);
                c.Cilindro(oscuro, V(0f, H * 0.9f, 0f), 0.44f, 0.1f, default, 8);
                using (c.Detalle()) c.Cilindro(oscuro, V(0f, H * 0.55f, 0f), 0.44f, 0.1f, default, 8);
                c.Esfera("luz_roja", V(0f, H, 0f), Vector3.one * 0.14f, default, 8);
                for (int i = 0; i < 3; i++)
                {
                    var d = G.Eje(Vector3.up, i * 120f + 30f) * Vector3.forward;
                    var ancla = d * (W * 0.5f) + Vector3.up * 0.3f;
                    c.Caja("hormigon", d * (W * 0.5f) + Vector3.up * 0.2f, V(0.6f, 0.4f, 0.6f), 0.08f);
                    Barra(ancla, d * a + Vector3.up * H * 0.9f, 0.03f, oscuro);
                    using (c.Detalle()) Barra(ancla, d * a + Vector3.up * H * 0.55f, 0.03f, oscuro);
                }
                using (c.Detalle()) for (int i = 0; i < brazos; i++) c.Caja(oscuro, V(0f, H - 2.6f - i * 1.6f, 0.3f), V(0.66f, 1.1f, 0.14f), 0.04f);
                col = 0.35f;
            }
            else if (tipo == "antena")
            {
                float b = W * 0.2f;
                Zapatas(b);
                Celosia(0f, 0.2f, H * 0.6f, b, 0.6f, 4, 0.1f);
                Celosia(0f, H * 0.6f, H * 0.9f, 0.6f, 0.6f, 4, 0.08f);
                c.Caja(oscuro, V(0f, H * 0.9f, 0f), V(2.2f, 0.12f, 2.2f), 0.03f);
                Barra(V(0f, H * 0.9f, 0f), V(0f, H, 0f), 0.08f, banda);
                c.Esfera("luz_roja", V(0f, H, 0f), Vector3.one * 0.15f, default, 8);
                for (int i = 0; i < platos; i++) Plato(G.Eje(Vector3.up, i * 110f) * V(0f, 0f, 1f) + Vector3.up * (H * (0.86f - 0.09f * i)), W * 0.14f, i * 110f);
                col = b;
            }
            else if (tipo == "celular")
            {
                c.Cilindro("hormigon", V(0f, 0.2f, 0f), 0.8f, 0.4f, default, 10);
                c.Tronco(hierro, V(0f, H * 0.48f + 0.2f, 0f), 0.34f, 0.18f, H * 0.96f - 0.4f, default, 10);
                c.Caja(oscuro, V(0.9f, 0.9f, 0f), V(0.9f, 1.4f, 0.7f), 0.08f);
                c.Caja("hormigon", V(0.9f, 0.1f, 0f), V(1.1f, 0.2f, 0.9f), 0.03f);
                for (int k = 0; k < brazos; k++)
                {
                    float y = H - 1.1f - k * 2.6f;
                    c.Toro(oscuro, V(0f, y - 0.5f, 0f), W * 0.3f, 0.05f, default, 3, 4);
                    for (int i = 0; i < 3; i++)
                    {
                        float ang = i * 120f;
                        var d = G.Eje(Vector3.up, ang) * Vector3.forward;
                        Barra(Vector3.up * (y - 0.5f), d * W * 0.42f + Vector3.up * (y - 0.5f), 0.05f, oscuro);
                        using (c.Detalle())
                            for (int s = -1; s <= 1; s++)
                                c.Caja(aislante, d * W * 0.42f + G.Eje(Vector3.up, ang) * V(s * W * 0.18f, 0f, 0f) + Vector3.up * y, V(0.26f, 1.7f, 0.12f), 0.05f, V(0f, ang, 0f));
                        using (c.Detalle()) Barra(d * W * 0.42f + G.Eje(Vector3.up, ang) * V(-W * 0.2f, 0f, 0f) + Vector3.up * (y - 0.5f), d * W * 0.42f + G.Eje(Vector3.up, ang) * V(W * 0.2f, 0f, 0f) + Vector3.up * (y - 0.5f), 0.05f, oscuro);
                    }
                }
                using (c.Detalle()) Barra(V(0f, H * 0.95f, 0f), V(0f, H + 0.8f, 0f), 0.03f, oscuro);
                col = 0.4f;
            }
            else // anclaje: torre baja, ancha y robusta con cuernos
            {
                float b = W * 0.26f, m = W * 0.13f;
                Zapatas(b);
                Celosia(0f, 0.2f, H * 0.5f, b, m, 3, 0.13f);
                Celosia(0f, H * 0.5f, H * 0.8f, m, m, 2, 0.11f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Brazo(s, H * 0.55f, m, W * 0.5f, m * 0.8f, 1.4f);
                    Brazo(s, H * 0.77f, m, W * 0.38f, m * 0.8f, 1.1f);
                    for (int z = -1; z <= 1; z += 2) Barra(V(s * m, H * 0.8f, z * m), V(s * W * 0.25f, H, 0f), 0.08f);
                    Barra(V(0f, H * 0.83f, 0f), V(s * W * 0.25f, H, 0f), 0.06f);
                }
                col = b;
            }
            c.ColisionCaja(V(0f, H * 0.4f, 0f), V(col * 2f, H * 0.8f, Mathf.Min(col * 2f, f.Fondo)));
        }
    }
}
