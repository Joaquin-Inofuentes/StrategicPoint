using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Espigones y defensas (largo en X, mar hacia +Z). E: tipo (escollera|bloques|tetrapodos|muro|rompeolas|tablestaca|pilotes|gaviones|muelle|talud)
    [FamiliaMil("dique_espigon", "puerto")]
    public sealed class Familia_DiqueEspigon : IFamiliaGeo
    {
        ConstructorGeo c;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        void Tetrapodo(string mat, Vector3 centro, float r, Vector3 giro)
        {
            using (c.Grupo(centro, giro))
            {
                var patas = new[] { V(0f, 1f, 0f), V(0.943f, -0.333f, 0f), V(-0.471f, -0.333f, 0.816f), V(-0.471f, -0.333f, -0.816f) };
                foreach (var d in patas) c.Tubo(mat, new[] { Vector3.zero, d * r }, r * 0.33f, 8, r * 0.2f);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo cc, int lod)
        {
            c = cc;
            string tipo = f.S("tipo", "escollera");
            float L = f.Ancho, H = f.Alto, D = f.Fondo;
            string a = c.Mat("m1", "piedra"), b = c.Mat("m2", "piedra_oscura");
            var azar = c.Azar(1);

            if (tipo == "escollera")
            {
                int n = 7;
                for (int k = 0; k < 3; k++)
                {
                    int filas = 3 - k, cols = n - k;
                    for (int j = 0; j < filas; j++)
                        for (int i = 0; i < cols; i++)
                        {
                            float x = (i - (cols - 1) * 0.5f) * L / n, z = (j - (filas - 1) * 0.5f) * D * 0.3f;
                            var r = V(L / n * 0.68f, H * azar.Azar(0.24f, 0.33f), D * 0.2f);
                            c.Roca((i + j + k) % 3 == 0 ? b : a, V(x, r.y * 0.5f + k * H * 0.28f, z), r, i + j * 10 + k * 100, 0.28f, V(0f, azar.Azar(0f, 180f), 0f), 0.5f, 1);
                        }
                }
            }
            else if (tipo == "bloques")
            {
                for (int k = 0; k < 3; k++)
                {
                    int cols = 6 - k;
                    float t = H / 2.8f;
                    for (int i = 0; i < cols; i++)
                        for (int j = 0; j < 3 - k; j++)
                            c.Caja((i + k) % 3 == 0 ? b : a, V((i - (cols - 1) * 0.5f) * L / 6f, t * 0.48f + k * t * 0.9f, (j - (2 - k) * 0.5f) * D * 0.32f), V(t * 1.15f, t, t * 1.1f), 0.1f,
                                V(azar.Azar(-7f, 7f), azar.Azar(-35f, 35f), azar.Azar(-7f, 7f)));
                }
            }
            else if (tipo == "tetrapodos")
            {
                float r = H * 0.4f;
                c.Caja(b, V(0f, H * 0.12f, 0f), V(L * 0.9f, H * 0.24f, D * 0.55f), 0.2f);
                for (int i = 0; i < 5; i++)
                    for (int j = -1; j <= 1; j += 2)
                        Tetrapodo(a, V((i - 2) * L * 0.2f, r * 0.55f, j * D * 0.27f), r, V(azar.Azar(-15f, 15f), i * 67f + j * 40f, azar.Azar(-15f, 15f)));
                for (int i = 0; i < 4; i++)
                    Tetrapodo(a, V((i - 1.5f) * L * 0.2f, H - r, 0f), r, V(azar.Azar(-40f, 40f), i * 83f, azar.Azar(-40f, 40f)));
            }
            else if (tipo == "muro")
            {
                c.Caja(a, V(0f, H * 0.36f, 0f), V(L, H * 0.72f, D), 0.1f);
                c.Caja(b, V(0f, H * 0.76f, D * 0.32f), V(L, H * 0.3f, D * 0.36f), 0.08f);
                c.Caja(a, V(0f, H * 0.94f, D * 0.32f), V(L, H * 0.12f, D * 0.46f), 0.08f);
                for (int i = -3; i <= 3; i++) c.Caja(b, V(i * L / 7f, H * 0.36f, D * 0.5f), V(L * 0.025f, H * 0.7f, 0.25f), 0.06f);
                for (int i = -2; i <= 2; i++) c.Cilindro("acero_oscuro", V(i * L * 0.19f, H * 0.72f + 0.2f, -D * 0.2f), 0.18f, 0.45f, default, 10);
            }
            else if (tipo == "rompeolas")
            {
                // muro con cara curva que devuelve la ola
                var perfil = new[] { new Vector2(-D * 0.5f, 0f), new Vector2(D * 0.5f, 0f), new Vector2(D * 0.5f, H * 0.14f), new Vector2(D * 0.18f, H * 0.22f), new Vector2(D * 0.03f, H * 0.4f), new Vector2(D * 0.01f, H * 0.62f), new Vector2(D * 0.1f, H * 0.82f), new Vector2(D * 0.3f, H * 0.94f), new Vector2(D * 0.28f, H), new Vector2(-D * 0.22f, H), new Vector2(-D * 0.3f, H * 0.5f), new Vector2(-D * 0.5f, H * 0.3f) };
                c.Extrusion(a, default, perfil, L, V(0f, -90f, 0f), 0.08f);
                for (int i = -3; i <= 3; i++) c.Caja(b, V(i * L / 7.2f, H * 0.11f, D * 0.5f), V(L * 0.06f, H * 0.22f, D * 0.22f), 0.1f);
                for (int i = -4; i <= 4; i++) using (c.Detalle()) c.Caja(b, V(i * L * 0.11f, H * 0.52f, -D * 0.3f), V(0.3f, H * 0.95f, D * 0.14f), 0.05f);
            }
            else if (tipo == "tablestaca")
            {
                int n = 22;
                var perfil = new Vector2[n * 2];
                for (int i = 0; i < n; i++)
                {
                    float x = -L * 0.5f + L * i / (n - 1f), z = (i / 2) % 2 == 0 ? 0.22f : -0.22f;
                    perfil[i] = new Vector2(x, z + 0.07f); perfil[n * 2 - 1 - i] = new Vector2(x, z - 0.07f);
                }
                c.Extrusion(a, V(0f, H * 0.5f, D * 0.25f), perfil, H, V(90f, 0f, 0f), 0f);
                c.Caja(b, V(0f, H - 0.1f, D * 0.25f), V(L + 0.2f, 0.3f, 0.75f), 0.08f);
                c.Caja("tierra", V(0f, H * 0.4f, -D * 0.12f), V(L, H * 0.8f, D * 0.68f), 0.25f);
                c.Caja(b, V(0f, H * 0.45f, D * 0.25f + 0.33f), V(L, 0.25f, 0.18f), 0.04f);
                for (int i = -3; i <= 3; i++) c.Cilindro(b, V(i * L * 0.14f, H * 0.45f, D * 0.25f + 0.44f), 0.14f, 0.12f, V(90f, 0f, 0f), 8);
            }
            else if (tipo == "pilotes")
            {
                // espigón de madera: dos hileras de troncos y tablones
                int n = 11;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * L / n, h = H * azar.Azar(0.82f, 1f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Cilindro(a, V(x, h * 0.5f, s * D * 0.36f), D * 0.14f, h, default, 10, 0.05f);
                        using (c.Detalle()) c.Toro("acero_oscuro", V(x, h * 0.78f, s * D * 0.36f), D * 0.14f, 0.025f, default, 8, 4);
                    }
                }
                for (int k = 0; k < 3; k++) c.Caja(b, V(0f, H * (0.18f + k * 0.22f), 0f), V(L, H * 0.17f, D * 0.6f), 0.04f);
            }
            else if (tipo == "gaviones")
            {
                for (int k = 0; k < 3; k++)
                {
                    int cols = 5 - k % 2;
                    float h = H / 3f, ancho = L / 5f, fondo = D - k * D * 0.25f;
                    for (int i = 0; i < cols; i++)
                    {
                        Vector3 p = V((i - (cols - 1) * 0.5f) * ancho, h * (k + 0.5f), -k * D * 0.125f);
                        c.CajaRedonda(i % 2 == 0 ? a : b, p, V(ancho * 0.94f, h * 0.96f, fondo), 0.1f);
                        using (c.Detalle())
                            for (int s = -1; s <= 1; s++)
                            {
                                float x = p.x + s * ancho * 0.35f;
                                c.Tubo("oxido", new[] { V(x, p.y - h * 0.5f + 0.02f, p.z + fondo * 0.5f + 0.01f), V(x, p.y + h * 0.5f, p.z + fondo * 0.5f + 0.01f), V(x, p.y + h * 0.5f, p.z - fondo * 0.5f) }, 0.022f, 4);
                            }
                    }
                }
            }
            else if (tipo == "muelle")
            {
                // muelle sobre pilas con defensas de neumáticos
                for (int i = -2; i <= 2; i++)
                    for (int s = -1; s <= 1; s += 2) c.Cilindro(b, V(i * L * 0.22f, H * 0.38f, s * D * 0.33f), 0.38f, H * 0.76f, default, 12);
                c.Caja(a, V(0f, H * 0.82f, 0f), V(L, H * 0.16f, D), 0.1f);
                for (int i = -3; i <= 3; i++)
                {
                    float x = i * L * 0.14f;
                    c.Toro("goma", V(x, H * 0.6f, D * 0.5f + 0.16f), 0.45f, 0.18f, V(90f, 0f, 0f), 14, 6);
                    c.Tubo("goma", new[] { V(x, H * 0.6f + 0.45f, D * 0.5f + 0.16f), V(x, H * 0.86f, D * 0.5f - 0.05f) }, 0.04f, 5);
                }
                for (int i = -2; i <= 2; i++) c.Cilindro("goma", V(i * L * 0.2f, H * 0.9f + 0.18f, D * 0.36f), 0.16f, 0.36f, default, 10);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo(b, new[] { V(s * L * 0.33f, H * 0.9f, -D * 0.4f), V(s * L * 0.33f, H - 0.05f, -D * 0.4f) }, 0.08f, 8);
                    c.Caja(a, V(s * L * 0.2f, H * 0.95f, -D * 0.15f), V(1.3f, H * 0.1f, 1f), 0.06f);
                }
            }
            else
            {
                // talud trapezoidal con camino arriba, escollera al pie y baliza en la punta
                c.Extrusion(a, default, new[] { new Vector2(-D * 0.5f, 0f), new Vector2(D * 0.5f, 0f), new Vector2(D * 0.18f, H * 0.5f), new Vector2(-D * 0.18f, H * 0.5f) }, L, V(0f, 90f, 0f), 0.15f);
                c.Caja(b, V(0f, H * 0.52f, 0f), V(L, H * 0.06f, D * 0.3f), 0.04f);
                for (int i = 0; i < 9; i++)
                    for (int s = -1; s <= 1; s += 2)
                        c.Roca(b, V((i - 4) * L * 0.11f + azar.Azar(-0.2f, 0.2f), H * 0.08f, s * D * 0.44f), V(L * 0.06f, H * 0.13f, D * 0.1f), i * 2 + s + 2, 0.3f, V(0f, i * 49f, 0f), 0.5f, 1);
                c.Cilindro(b, V(L * 0.44f, H * 0.74f, 0f), D * 0.06f, H * 0.42f, default, 10);
                c.Cilindro("luz_roja", V(L * 0.44f, H * 0.97f, 0f), D * 0.045f, H * 0.06f, default, 10);
                for (int i = -4; i <= 2; i++) c.Cilindro(b, V(i * L * 0.11f, H * 0.6f, D * 0.12f), 0.1f, H * 0.12f, default, 8);
            }
        }
    }
}
