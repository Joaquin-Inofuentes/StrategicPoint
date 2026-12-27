using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Herrajes de muelle. E: tipo (noray|doble|cornamusa|cabrestante|chigre|almirantazgo|ancla|adujas|cadena|roldana), cabo (0/1)
    [FamiliaMil("bita_amarre", "puerto")]
    public sealed class Familia_BitaAmarre : IFamiliaGeo
    {
        ConstructorGeo c;
        string hierro, pintura;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        void Bulones(float y, float rx, float rz, int n)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    var d = G.Eje(Vector3.up, i * 360f / n + 45f) * Vector3.forward;
                    c.Cilindro("oxido", V(d.x * rx, y, d.z * rz), 0.04f, 0.07f, default, 6);
                }
        }

        void Noray(float x, float r, float h)
        {
            c.Revolucion(pintura, V(x, 0.08f, 0f), new[] { new Vector2(r * 1.15f, 0f), new Vector2(r * 0.85f, h * 0.15f), new Vector2(r * 0.7f, h * 0.55f), new Vector2(r * 0.82f, h * 0.68f), new Vector2(r * 1.3f, h * 0.76f), new Vector2(r * 1.2f, h * 0.9f), new Vector2(r * 0.6f, h * 0.98f), new Vector2(0f, h) }, default, 20);
        }

        void Eslabon(Vector3 p, float r, float yaw, bool parado)
        {
            using (c.Grupo(p, V(0f, yaw, 0f), V(1f, 1f, 1f)))
            using (c.Grupo(default, V(parado ? 90f : 0f, 0f, 0f), V(1.5f, 1f, 1f)))
                c.Toro(hierro, default, r, r * 0.27f, default, 10, 5);
        }

        public void Armar(FichaGeo f, ConstructorGeo cc, int lod)
        {
            c = cc;
            string tipo = f.S("tipo", "noray");
            int cabo = f.I("cabo", 0);
            float W = f.Ancho, H = f.Alto, D = f.Fondo;
            pintura = c.Mat("m1", "acero_oscuro"); hierro = c.Mat("m2", "acero_oscuro");

            if (tipo == "noray")
            {
                c.Cilindro(hierro, V(0f, 0.05f, 0f), W * 0.5f, 0.1f, default, 22);
                Bulones(0.12f, W * 0.41f, W * 0.41f, 6);
                Noray(0f, W * 0.34f, H - 0.08f);
                if (cabo > 0)
                {
                    for (int i = 0; i < 3; i++) c.Toro("lona", V(0f, 0.08f + H * (0.2f + i * 0.1f), 0f), W * 0.29f, 0.04f, V(i * 3f, 0f, 0f), 18, 6);
                    c.Tubo("lona", new[] { V(0f, H * 0.4f, W * 0.3f), V(0.1f, 0.12f, W * 0.7f), V(0.5f, 0.05f, W * 0.9f) }, 0.04f, 7);
                }
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), W * 0.4f, H);
            }
            else if (tipo == "doble")
            {
                c.Caja(hierro, V(0f, 0.05f, 0f), V(W, 0.1f, D), 0.03f);
                Bulones(0.12f, W * 0.55f, D * 0.55f, 4);
                for (int s = -1; s <= 1; s += 2) Noray(s * W * 0.28f, D * 0.26f, H - 0.08f);
                c.Cilindro(pintura, V(0f, H * 0.55f, 0f), D * 0.1f, W * 0.86f, V(0f, 0f, 90f), 14);
                if (cabo > 0)
                    for (int i = -1; i <= 1; i += 2)
                        c.Tubo("lona", new[] { V(-W * 0.28f, H * 0.3f, -D * 0.22f), V(0f, H * 0.38f, 0f), V(W * 0.28f, H * 0.45f, i * D * 0.22f), V(W * 0.45f, H * 0.3f, 0f), V(W * 0.28f, H * 0.2f, -i * D * 0.22f) }, 0.035f, 7);
            }
            else if (tipo == "cornamusa")
            {
                c.CajaRedonda("madera_oscura", V(0f, 0.09f, 0f), V(W, 0.18f, D), 0.04f);
                c.CajaRedonda(hierro, V(0f, 0.22f, 0f), V(W * 0.6f, 0.1f, D * 0.55f), 0.04f);
                for (int s = -1; s <= 1; s += 2) c.Tronco(pintura, V(s * W * 0.17f, H * 0.55f, 0f), D * 0.16f, D * 0.11f, H * 0.6f, default, 14);
                c.Tubo(pintura, new[] { V(-W * 0.5f, H * 0.95f, 0f), V(-W * 0.3f, H * 0.82f, 0f), V(0f, H * 0.8f, 0f), V(W * 0.3f, H * 0.82f, 0f), V(W * 0.5f, H * 0.95f, 0f) }, H * 0.13f, 12);
                for (int s = -1; s <= 1; s += 2) c.Esfera(pintura, V(s * W * 0.5f, H * 0.95f, 0f), Vector3.one * H * 0.14f, default, 10);
                if (cabo > 0) for (int i = 0; i < 3; i++) c.Toro("lona", V(0f, 0.3f + i * 0.05f, 0f), W * 0.22f - i * 0.02f, 0.035f, default, 18, 6);
            }
            else if (tipo == "cabrestante")
            {
                c.Cilindro(hierro, V(0f, 0.08f, 0f), W * 0.5f, 0.16f, default, 24);
                Bulones(0.19f, W * 0.43f, W * 0.43f, 8);
                c.Revolucion(pintura, V(0f, 0.15f, 0f), new[] { new Vector2(W * 0.33f, 0f), new Vector2(W * 0.22f, H * 0.14f), new Vector2(W * 0.17f, H * 0.35f), new Vector2(W * 0.22f, H * 0.55f), new Vector2(W * 0.34f, H * 0.62f), new Vector2(W * 0.34f, H * 0.72f), new Vector2(W * 0.15f, H * 0.78f), new Vector2(0f, H * 0.8f) }, default, 22);
                c.Cilindro(hierro, V(0f, H * 0.9f, 0f), W * 0.1f, H * 0.16f, default, 12);
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f) * Vector3.forward;
                    c.Tubo(hierro, new[] { d * W * 0.08f + V(0f, H * 0.92f, 0f), d * W * 0.85f + V(0f, H * 0.92f, 0f) }, 0.035f, 8);
                }
                if (cabo > 0) for (int i = 0; i < 4; i++) c.Toro("lona", V(0f, H * (0.34f + i * 0.07f), 0f), W * 0.2f + 0.02f, 0.035f, default, 18, 6);
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), W * 0.35f, H);
            }
            else if (tipo == "chigre")
            {
                c.Caja(hierro, V(0f, 0.08f, 0f), V(W, 0.16f, D), 0.04f);
                float y = H * 0.55f, r = H * 0.22f;
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Extrusion(pintura, V(s * W * 0.3f, 0.12f, 0f), new[] { new Vector2(-D * 0.45f, 0f), new Vector2(D * 0.45f, 0f), new Vector2(D * 0.15f, y), new Vector2(-D * 0.15f, y) }, 0.12f, V(0f, 90f, 0f));
                    c.Cilindro(pintura, V(s * W * 0.22f, y, 0f), r * 1.55f, 0.1f, V(0f, 0f, 90f), 20);
                    c.Cilindro(hierro, V(s * W * 0.4f, y, 0f), r * 0.6f, W * 0.14f, V(0f, 0f, 90f), 14);
                }
                c.Cilindro(hierro, V(0f, y, 0f), 0.08f, W * 0.96f, V(0f, 0f, 90f), 10);
                c.Cilindro("lona", V(0f, y, 0f), r, W * 0.44f, V(0f, 0f, 90f), 20);
                using (c.Detalle()) for (int i = -2; i <= 2; i++) c.Toro("lona", V(i * W * 0.085f, y, 0f), r, 0.04f, V(0f, 0f, 90f), 18, 5);
                c.Tubo(hierro, new[] { V(W * 0.47f, y, 0f), V(W * 0.5f, H - 0.05f, 0f), V(W * 0.62f, H - 0.05f, 0f) }, 0.045f, 8);
                c.Tubo("lona", new[] { V(0f, y - r, 0f), V(0f, 0.18f, D * 0.55f), V(0.3f, 0.05f, D * 0.9f) }, 0.04f, 7);
            }
            else if (tipo == "almirantazgo")
            {
                // ancla con cepo, parada contra un bloque
                float r = H * 0.045f;
                c.Caja("madera", V(0f, 0.1f, -0.1f), V(W * 0.5f, 0.2f, 0.7f), 0.04f);
                c.Tubo(pintura, new[] { V(0f, 0.2f, 0f), V(0f, H * 0.86f, 0f) }, r, 12, r * 0.75f);
                var brazo = new Vector3[9];
                for (int i = 0; i < 9; i++) { float g = Mathf.Lerp(-1.25f, 1.25f, i / 8f); brazo[i] = V(Mathf.Sin(g) * W * 0.52f, 0.2f + (1f - Mathf.Cos(g)) * H * 0.45f, 0f); }
                c.Tubo(pintura, brazo, r * 1.1f, 12);
                for (int s = -1; s <= 1; s += 2)
                {
                    var p = brazo[s < 0 ? 0 : 8];
                    c.Extrusion(pintura, p, new[] { new Vector2(-H * 0.11f, -H * 0.05f), new Vector2(H * 0.11f, -H * 0.05f), new Vector2(s * H * 0.02f, H * 0.14f) }, r * 1.6f);
                }
                c.Tubo(hierro, new[] { V(0f, H * 0.74f, -D * 0.5f), V(0f, H * 0.74f, D * 0.5f) }, r * 0.7f, 10);
                for (int s = -1; s <= 1; s += 2) c.Esfera(hierro, V(0f, H * 0.74f, s * D * 0.5f), Vector3.one * r * 1.1f, default, 10);
                c.Toro(hierro, V(0f, H * 0.92f, 0f), H * 0.075f, r * 0.5f, V(90f, 0f, 0f), 18, 7);
                c.ColisionCaja(V(0f, H * 0.5f, 0f), V(W, H, 0.4f));
            }
            else if (tipo == "ancla")
            {
                // ancla sin cepo, acostada sobre el muelle
                c.Caja(hierro, V(0f, H * 0.3f, D * 0.33f), V(W * 0.45f, H * 0.6f, D * 0.2f), 0.12f);
                c.Tubo(pintura, new[] { V(0f, H * 0.3f, D * 0.3f), V(0f, H * 0.22f, -D * 0.4f) }, H * 0.17f, 12, H * 0.13f);
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(pintura, V(0f, H * 0.14f, D * 0.33f), new[] { new Vector2(s * W * 0.1f, -0.02f), new Vector2(s * W * 0.34f, -D * 0.06f), new Vector2(s * W * 0.5f, -D * 0.55f), new Vector2(s * W * 0.18f, -D * 0.22f), new Vector2(s * W * 0.1f, -D * 0.18f) }, H * 0.24f, V(90f, 0f, 0f));
                c.Cilindro(hierro, V(0f, H * 0.34f, D * 0.33f), H * 0.2f, W * 0.56f, V(0f, 0f, 90f), 14);
                c.Toro(hierro, V(0f, H * 0.22f, -D * 0.46f), H * 0.22f, H * 0.055f, default, 18, 7);
                using (c.Grupo(V(0f, 0f, -D * 0.46f - H * 0.22f)))
                    for (int i = 1; i <= 4; i++) Eslabon(V(i * 0.04f, 0.06f, -i * H * 0.2f), H * 0.13f, 90f, i % 2 == 0);
            }
            else if (tipo == "adujas")
            {
                // rollos de cabo adujado sobre un palé
                for (int i = -1; i <= 1; i++) c.Caja("madera", V(i * W * 0.36f, 0.05f, 0f), V(W * 0.22f, 0.1f, D), 0.015f);
                c.Caja("madera", V(0f, 0.125f, 0f), V(W, 0.05f, D), 0.012f);
                float t = 0.055f, R = Mathf.Min(W, D) * 0.45f;
                int vueltas = Mathf.Max(2, Mathf.RoundToInt((H - 0.15f) / (t * 1.8f)));
                for (int i = 0; i < vueltas; i++) c.Toro("lona", V(0f, 0.15f + t + i * t * 1.8f, 0f), R - t - (i % 2) * 0.04f, t, default, 22, 6);
                c.Toro("lona", V(0f, 0.15f + t, 0f), R * 0.55f, t, default, 16, 6);
                c.Tubo("lona", new[] { V(R - t, 0.15f + vueltas * t * 1.8f, 0f), V(R * 0.4f, H + 0.08f, R * 0.3f), V(-R * 0.6f, H, R * 0.6f), V(-W * 0.55f, 0.1f, D * 0.55f) }, t * 0.8f, 8);
            }
            else if (tipo == "cadena")
            {
                // cadena gruesa adujada en zigzag, eslabones alternados plano/parado
                float r = 0.12f, paso = r * 1.9f;
                var azar = c.Azar(3);
                int n = Mathf.Max(5, Mathf.RoundToInt(W / paso));
                for (int k = 0; k < 4; k++)
                {
                    float z = (k < 3 ? (k - 1) * D * 0.3f : 0f), y = r * 1.27f + (k == 3 ? r * 1.6f : 0f);
                    int m = k == 3 ? n - 2 : n;
                    for (int i = 0; i < m; i++)
                        Eslabon(V((i - (m - 1) * 0.5f) * paso, y, z + azar.Azar(-0.02f, 0.02f)), r, 0f, i % 2 == 0);
                    if (k < 2) Eslabon(V((k == 0 ? 1f : -1f) * n * paso * 0.5f, y, z + D * 0.15f), r, 90f, false);
                }
                Noray(W * 0.62f, 0.2f, H);
                c.ColisionCaja(V(0f, H * 0.3f, 0f), V(W, H * 0.6f, D));
            }
            else
            {
                // roldana de guía: dos rodillos verticales y uno horizontal
                c.Caja(hierro, V(0f, 0.1f, 0f), V(W, 0.2f, D), 0.05f);
                Bulones(0.21f, W * 0.55f, D * 0.55f, 4);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Revolucion(pintura, V(s * W * 0.3f, 0.19f, 0f), new[] { new Vector2(D * 0.34f, 0f), new Vector2(D * 0.34f, H * 0.1f), new Vector2(D * 0.21f, H * 0.3f), new Vector2(D * 0.21f, H * 0.5f), new Vector2(D * 0.34f, H * 0.66f), new Vector2(D * 0.34f, H * 0.72f), new Vector2(0f, H * 0.75f) }, default, 18);
                    c.Cilindro(hierro, V(s * W * 0.3f, H * 0.94f, 0f), D * 0.1f, H * 0.1f, default, 8);
                }
                c.Cilindro(hierro, V(0f, H * 0.3f, 0f), H * 0.09f, W * 0.4f, V(0f, 0f, 90f), 14);
                c.Tubo("lona", new[] { V(0f, H * 0.4f, -D * 1.3f), V(0f, H * 0.42f, 0f), V(0f, 0.06f, D * 1.3f) }, 0.05f, 8);
            }
        }
    }
}
