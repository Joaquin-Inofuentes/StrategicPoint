using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Botes, lanchas y barcazas amarrados. E: tipo (remos|pesquero|remolcador|barcaza|patrullera|velero|neumatico|sampan|transbordador|volcado)
    [FamiliaMil("bote_amarrado", "puerto")]
    public sealed class Familia_BoteAmarrado : IFamiliaGeo
    {
        ConstructorGeo c;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static float Manga(float t, float popa) =>
            t < 0.45f ? Mathf.Lerp(popa, 1f, Mathf.Sin(t / 0.45f * Mathf.PI * 0.5f)) : Mathf.Max(0.04f, Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((t - 0.45f) / 0.55f, 2f))));
        static float Borda(float t, float alto, float arrufo) => alto + arrufo * (2f * t - 1f) * (2f * t - 1f) * (t > 0.5f ? 1f : 0.5f);

        // Casco por cuadernas a lo largo de Z (popa -> proa). Abierto: sección en U con espesor.
        void Casco(string mat, float L, float B, float alto, float arrufo, float popa, bool abierto, string regala)
        {
            const int n = 11;
            var s = new Vector3[n][];
            var izq = new Vector3[n]; var der = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)(n - 1), w = B * 0.5f * Manga(t, popa), z = (t - 0.5f) * L;
                float q = Mathf.Max(0f, t - 0.7f) / 0.3f, quilla = q * q * alto * 0.55f, y = Borda(t, alto, arrufo), pant = quilla + (alto - quilla) * 0.3f;
                if (abierto)
                {
                    float e = Mathf.Min(0.09f, w * 0.4f);
                    s[i] = new[] { V(-w, y, z), V(-w * 0.84f, pant, z), V(0f, quilla, z), V(w * 0.84f, pant, z), V(w, y, z),
                                   V(w - e, y, z), V(w * 0.84f - e, pant + e, z), V(0f, quilla + e * 1.3f, z), V(-w * 0.84f + e, pant + e, z), V(-w + e, y, z) };
                }
                else s[i] = new[] { V(-w, y, z), V(-w * 0.86f, pant, z), V(0f, quilla, z), V(w * 0.86f, pant, z), V(w, y, z), V(0f, y + 0.05f, z) };
                izq[i] = V(-w, y, z); der[i] = V(w, y, z);
            }
            c.Loft(mat, s);
            float r = Mathf.Clamp(B * 0.03f, 0.04f, 0.14f);
            c.Tubo(regala, izq, r, 6); c.Tubo(regala, der, r, 6);
        }

        void Defensas(float L, float B, float y, int n, float r)
        {
            for (int i = 0; i < n; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    float t = Mathf.Lerp(0.15f, 0.7f, i / (float)Mathf.Max(1, n - 1));
                    c.Toro("goma", V(s * (B * 0.5f * Manga(t, 0.75f) + r * 0.2f), y, (t - 0.5f) * L), r, r * 0.38f, V(0f, 0f, 90f), 10, 5);
                }
        }

        void Ventanas(Vector3 centro, Vector3 tam)
        {
            using (c.Detalle())
            {
                c.Caja("vidrio", centro, V(tam.x + 0.06f, tam.y, tam.z * 0.78f), 0.02f);
                c.Caja("vidrio", centro, V(tam.x * 0.78f, tam.y, tam.z + 0.06f), 0.02f);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo cc, int lod)
        {
            c = cc;
            string tipo = f.S("tipo", "remos");
            float L = f.Fondo, B = f.Ancho, H = f.Alto;
            string casco = c.Mat("m1", "pintura_azul"), obra = c.Mat("m2", "pintura_blanca");
            const string madera = "madera", oscuro = "acero_oscuro";

            if (tipo == "remos")
            {
                Casco(casco, L, B, H * 0.8f, H * 0.2f, 0.6f, true, madera);
                for (int i = -1; i <= 1; i++) c.Caja(madera, V(0f, H * 0.55f, i * L * 0.2f), V(B * 0.86f, 0.05f, 0.24f), 0.015f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo(madera, new[] { V(s * 0.15f, H * 0.6f, -L * 0.3f), V(s * 0.3f, H * 0.62f, L * 0.22f) }, 0.028f, 8);
                    c.Caja(madera, V(s * 0.32f, H * 0.62f, L * 0.29f), V(0.16f, 0.035f, L * 0.16f), 0.01f, V(0f, s * 7f, 0f));
                    c.Toro(oscuro, V(s * B * 0.49f, H * 0.85f, 0f), 0.06f, 0.018f, V(0f, 0f, 90f), 8, 4);
                }
            }
            else if (tipo == "pesquero")
            {
                float a = H * 0.28f;
                Casco(casco, L, B, a, a * 0.45f, 0.75f, false, obra);
                c.Caja(obra, V(0f, a + 0.95f, -L * 0.2f), V(B * 0.6f, 1.9f, L * 0.24f), 0.12f);
                Ventanas(V(0f, a + 1.35f, -L * 0.2f), V(B * 0.6f, 0.55f, L * 0.24f));
                c.Caja(casco, V(0f, a + 1.98f, -L * 0.2f), V(B * 0.7f, 0.18f, L * 0.3f), 0.06f);
                c.Tubo(oscuro, new[] { V(0f, a, L * 0.14f), V(0f, H, L * 0.14f) }, 0.09f, 8, 0.05f);
                c.Tubo(oscuro, new[] { V(0f, a + 1.4f, L * 0.14f), V(0f, H * 0.75f, L * 0.4f) }, 0.055f, 6);
                using (c.Detalle())
                {
                    c.Tubo(oscuro, new[] { V(0f, a + 1.9f, -L * 0.22f), V(0f, H, L * 0.14f), V(0f, a + 0.6f, L * 0.47f) }, 0.022f, 4);
                    c.Cilindro(oscuro, V(0f, a + 2.4f, -L * 0.26f), 0.14f, 0.8f, default, 10);
                    for (int i = 0; i < 3; i++) c.Caja(oscuro, V((i - 1) * B * 0.22f, a + 0.3f, L * 0.02f - (i % 2) * 0.3f), V(0.6f, 0.45f, 0.7f), 0.05f);
                }
                for (int i = -1; i <= 1; i++)
                    for (int s = -1; s <= 1; s += 2) c.Toro(oscuro, V(s * (B * 0.5f * Manga(0.45f + i * 0.2f, 0.75f) + 0.03f), a * 0.75f, (i * 0.2f - 0.05f) * L), 0.25f, 0.095f, V(0f, 0f, 90f), 10, 5);
            }
            else if (tipo == "remolcador")
            {
                float a = H * 0.3f;
                Casco(casco, L, B, a, a * 0.35f, 0.85f, false, "goma");
                c.Caja(obra, V(0f, a + 0.85f, 0f), V(B * 0.66f, 1.7f, L * 0.42f), 0.2f);
                Ventanas(V(0f, a + 1.05f, 0f), V(B * 0.66f, 0.45f, L * 0.42f));
                c.Caja(obra, V(0f, a + 2.55f, L * 0.07f), V(B * 0.48f, 1.7f, L * 0.2f), 0.25f);
                Ventanas(V(0f, a + 2.8f, L * 0.07f), V(B * 0.48f, 0.65f, L * 0.2f));
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(casco, V(s * B * 0.17f, a + 2.9f, -L * 0.12f), 0.38f, 2.4f, default, 14);
                    c.Cilindro("goma", V(s * B * 0.17f, a + 4.15f, -L * 0.12f), 0.42f, 0.3f, default, 14);
                }
                c.Tubo(obra, new[] { V(0f, a + 3.3f, L * 0.07f), V(0f, H, L * 0.07f) }, 0.07f, 8);
                c.Tubo(obra, new[] { V(-0.8f, H - 0.6f, L * 0.07f), V(0.8f, H - 0.6f, L * 0.07f) }, 0.04f, 6);
                c.Cilindro("goma", V(0f, a + 0.35f, -L * 0.34f), 0.3f, 0.8f, default, 10);
                c.Toro("goma", V(0f, a, L * 0.49f), 0.55f, 0.22f, V(90f, 0f, 0f), 12, 6);
                Defensas(L, B, a * 0.7f, 5, 0.42f);
            }
            else if (tipo == "barcaza")
            {
                float a = H * 0.55f;
                c.Extrusion(casco, V(0f, 0f, 0f), new[] { new Vector2(-L * 0.5f, a * 0.6f), new Vector2(-L * 0.42f, 0f), new Vector2(L * 0.42f, 0f), new Vector2(L * 0.5f, a * 0.6f), new Vector2(L * 0.5f, a), new Vector2(-L * 0.5f, a) }, B, V(0f, 90f, 0f), 0.15f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(oscuro, V(s * (B * 0.5f - 0.2f), a + 0.25f, 0f), V(0.35f, 0.55f, L * 0.82f), 0.08f);
                    c.Caja(oscuro, V(0f, a + 0.25f, s * L * 0.41f), V(B - 0.4f, 0.55f, 0.35f), 0.08f);
                    for (int i = -1; i <= 1; i += 2) c.Cilindro(oscuro, V(s * B * 0.34f, a + 0.3f, i * L * 0.46f), 0.14f, 0.65f, default, 10);
                }
                for (int i = 0; i < 5; i++)
                    c.Roca("tierra", V((i % 2 - 0.5f) * 0.6f, a + (H - a) * 0.3f, (i - 2) * L * 0.15f), V(B * 0.36f, (H - a) * 0.75f, L * 0.11f), i + 1, 0.3f, default, 0.6f, 1);
                for (int i = 0; i < 4; i++)
                    for (int s = -1; s <= 1; s += 2) c.Toro("goma", V(s * (B * 0.5f + 0.1f), a * 0.65f, (i - 1.5f) * L * 0.2f), 0.4f, 0.15f, V(0f, 0f, 90f), 10, 5);
            }
            else if (tipo == "patrullera")
            {
                float a = H * 0.27f;
                Casco(casco, L, B, a, a * 0.4f, 0.85f, false, oscuro);
                c.Extrusion(obra, V(0f, 0f, 0f), new[] { new Vector2(-L * 0.24f, a), new Vector2(L * 0.14f, a), new Vector2(L * 0.04f, a + 1.7f), new Vector2(-L * 0.2f, a + 1.7f) }, B * 0.6f, V(0f, -90f, 0f), 0.12f);
                c.Caja("vidrio", V(0f, a + 1.3f, -L * 0.06f), V(B * 0.62f, 0.4f, L * 0.17f), 0.02f);
                c.Tubo(oscuro, new[] { V(0f, a + 1.6f, -L * 0.16f), V(0f, H, -L * 0.19f) }, 0.08f, 8);
                c.Caja(oscuro, V(0f, H - 0.5f, -L * 0.18f), V(1.4f, 0.14f, 0.25f), 0.04f);
                c.Cilindro(oscuro, V(0f, a + 0.3f, L * 0.24f), 0.55f, 0.6f, default, 14);
                c.Caja(casco, V(0f, a + 0.75f, L * 0.24f), V(0.7f, 0.55f, 0.85f), 0.18f);
                c.Tubo(oscuro, new[] { V(0f, a + 0.8f, L * 0.27f), V(0f, a + 0.95f, L * 0.41f) }, 0.07f, 8);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(oscuro, new[] { V(s * B * 0.44f, a + 0.55f, -L * 0.47f), V(s * B * 0.47f, a + 0.55f, -L * 0.1f), V(s * B * 0.4f, a + 0.6f, L * 0.18f) }, 0.025f, 5);
                        for (int i = 0; i < 4; i++) { float z = -L * 0.45f + i * L * 0.2f; c.Tubo(oscuro, new[] { V(s * B * (i == 3 ? 0.4f : 0.46f), a - 0.05f, z), V(s * B * (i == 3 ? 0.4f : 0.46f), a + 0.6f, z) }, 0.02f, 5); }
                    }
            }
            else if (tipo == "velero")
            {
                float quilla = H * 0.07f, a = H * 0.11f;
                c.Extrusion(oscuro, V(0f, 0f, 0f), new[] { new Vector2(-L * 0.1f, 0f), new Vector2(L * 0.08f, 0f), new Vector2(L * 0.16f, quilla + 0.2f), new Vector2(-L * 0.14f, quilla + 0.2f) }, 0.16f, V(0f, -90f, 0f), 0.05f);
                using (c.Grupo(V(0f, quilla, 0f))) Casco(casco, L, B, a, a * 0.25f, 0.6f, false, madera);
                float y = quilla + a;
                c.CajaRedonda(obra, V(0f, y + 0.2f, -L * 0.08f), V(B * 0.55f, 0.55f, L * 0.3f), 0.18f);
                c.Tubo(madera, new[] { V(0f, y, L * 0.12f), V(0f, H, L * 0.12f) }, 0.09f, 8, 0.05f);
                c.Tubo(madera, new[] { V(0f, y + 1.1f, L * 0.12f), V(0f, y + 1.1f, -L * 0.34f) }, 0.065f, 8);
                c.Tubo("lona", new[] { V(0f, y + 1.28f, L * 0.1f), V(0f, y + 1.28f, -L * 0.1f), V(0f, y + 1.24f, -L * 0.33f) }, 0.19f, 8, 0.1f);
                using (c.Detalle()) c.Tubo(oscuro, new[] { V(0f, y, L * 0.49f), V(0f, H, L * 0.12f), V(0f, y, -L * 0.48f) }, 0.018f, 4);
            }
            else if (tipo == "neumatico")
            {
                float r = H * 0.3f;
                var camino = new[] { V(-B * 0.5f + r, r, -L * 0.5f), V(-B * 0.5f + r, r, L * 0.15f), V(-B * 0.28f, r * 1.15f, L * 0.36f), V(0f, r * 1.3f, L * 0.5f - r), V(B * 0.28f, r * 1.15f, L * 0.36f), V(B * 0.5f - r, r, L * 0.15f), V(B * 0.5f - r, r, -L * 0.5f) };
                c.Tubo(casco, camino, r, 12);
                for (int s = -1; s <= 1; s += 2) c.Esfera(oscuro, V(s * (B * 0.5f - r), r, -L * 0.5f), Vector3.one * r * 0.98f, default, 10);
                // piso: llega hasta la proa para que no quede un hueco entre los tubos
                float m = B * 0.5f - 1.2f * r;
                c.Extrusion(oscuro, V(0f, r * 0.55f, 0f), new[] { new Vector2(-m, -L * 0.41f), new Vector2(m, -L * 0.41f), new Vector2(m, L * 0.15f), new Vector2(B * 0.26f, L * 0.36f), new Vector2(0f, L * 0.5f - r), new Vector2(-B * 0.26f, L * 0.36f), new Vector2(-m, L * 0.15f) }, r * 0.5f, V(90f, 0f, 0f), 0.02f);
                c.Caja(madera, V(0f, r * 1.3f, -L * 0.45f), V(B - r * 1.4f, r * 1.5f, 0.09f), 0.02f);
                c.Caja(madera, V(0f, r * 1.3f, -L * 0.05f), V(B - r * 1.4f, 0.07f, 0.28f), 0.02f);
                c.CajaRedonda(oscuro, V(0f, H * 0.82f, -L * 0.5f - 0.12f), V(0.4f, H * 0.36f, 0.45f), 0.12f);
                c.Tubo(oscuro, new[] { V(0f, H * 0.7f, -L * 0.5f - 0.1f), V(0f, r * 0.2f, -L * 0.52f - 0.12f) }, 0.06f, 8);
            }
            else if (tipo == "sampan")
            {
                float a = H * 0.3f;
                Casco(casco, L, B, a, a * 1.1f, 0.5f, true, madera);
                c.Caja(madera, V(0f, a * 0.45f, -L * 0.02f), V(B * 0.78f, 0.08f, L * 0.62f), 0.02f);
                var toldo = new Vector3[5, 9];
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 9; j++)
                    {
                        float g = j / 8f * Mathf.PI;
                        toldo[i, j] = V(-Mathf.Cos(g) * B * 0.46f, a * 0.85f + Mathf.Sin(g) * (H - a * 0.85f) * (i % 2 == 0 ? 1f : 0.94f), -L * 0.25f + i * L * 0.1f);
                    }
                c.Lamina("lona", toldo, default, default, 0.03f);
                for (int i = 0; i < 3; i++)
                {
                    var aro = new Vector3[9];
                    for (int j = 0; j < 9; j++) aro[j] = toldo[i * 2, j];
                    c.Tubo(madera, aro, 0.04f, 6);
                }
                c.Tubo(madera, new[] { V(0.2f, H * 0.75f, -L * 0.52f), V(0.05f, a * 0.5f, -L * 0.22f) }, 0.035f, 6);
                c.Cilindro(oscuro, V(0f, a * 0.6f, L * 0.24f), 0.2f, 0.3f, default, 12);
            }
            else if (tipo == "transbordador")
            {
                float a = H * 0.24f;
                Casco(casco, L, B, a, a * 0.2f, 0.85f, false, oscuro);
                c.Caja(obra, V(0f, a + 1f, -L * 0.04f), V(B * 0.84f, 2f, L * 0.66f), 0.15f);
                Ventanas(V(0f, a + 1.2f, -L * 0.04f), V(B * 0.84f, 0.65f, L * 0.66f));
                c.Caja(casco, V(0f, a + 2.08f, -L * 0.04f), V(B * 0.94f, 0.18f, L * 0.72f), 0.06f);
                c.Caja(obra, V(0f, a + 2.95f, -L * 0.1f), V(B * 0.64f, 1.6f, L * 0.42f), 0.2f);
                Ventanas(V(0f, a + 3.15f, -L * 0.1f), V(B * 0.64f, 0.55f, L * 0.42f));
                c.Cilindro(casco, V(0f, a + 4.4f, -L * 0.2f), 0.6f, 1.4f, default, 16);
                c.Cilindro(oscuro, V(0f, a + 5.15f, -L * 0.2f), 0.64f, 0.3f, default, 16);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 0; i < 4; i++) c.Toro(casco, V(s * B * 0.44f, a + 1.1f, -L * 0.3f + i * L * 0.18f), 0.3f, 0.08f, V(0f, 0f, 90f), 10, 4);
            }
            else
            {
                // bote volcado sobre tacos en el muelle, con remos apoyados
                for (int i = -1; i <= 1; i += 2) c.Caja(madera, V(0f, 0.15f, i * L * 0.24f), V(B * 1.15f, 0.3f, 0.3f), 0.04f);
                using (c.Grupo(V(0f, H - 0.02f, 0f), V(0f, 0f, 180f))) Casco(casco, L, B, H - 0.28f, 0f, 0.65f, false, obra);
                c.Tubo(obra, new[] { V(0f, H - 0.02f, -L * 0.48f), V(0f, H - 0.02f, L * 0.18f), V(0f, H * 0.6f, L * 0.45f) }, 0.05f, 8);
                for (int s = 0; s < 2; s++)
                {
                    float x = B * 0.62f + s * 0.18f;
                    c.Tubo(madera, new[] { V(x, 0.05f, -L * 0.3f), V(x, 0.05f, L * 0.25f) }, 0.03f, 8);
                    c.Caja(madera, V(x, 0.04f, L * 0.31f), V(0.15f, 0.04f, L * 0.14f), 0.01f);
                }
            }
        }
    }
}
