using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Barreras viales. E: tipo (simple|fila|chicana|plastico|malla|curva|bloques|concertina|agua|cartel|ele)
    [FamiliaMil("barrera_jersey", "fortificacion")]
    public sealed class Familia_BarreraJersey : IFamiliaGeo
    {
        const string M = "acero_oscuro";
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Vector2[] Perfil(float k) => new[] { new Vector2(-0.31f, 0f), new Vector2(0.31f, 0f), new Vector2(0.31f, 0.08f), new Vector2(0.15f, 0.27f), new Vector2(0.09f, 0.81f * k), new Vector2(-0.09f, 0.81f * k), new Vector2(-0.15f, 0.27f), new Vector2(-0.31f, 0.08f) };

        // Módulo de hormigón: largo sobre X.
        static void Modulo(ConstructorGeo c, string mat, Vector3 pos, float largo, float giro = 0f, float k = 1f, bool reflectores = true)
        {
            using (c.Grupo(pos, V(0f, giro, 0f)))
            {
                c.Extrusion(mat, Vector3.zero, Perfil(k), largo, V(0f, 90f, 0f), 0.02f);
                using (c.Detalle())
                {
                    for (int s = -1; s <= 1; s += 2) c.Toro(M, V(s * largo * 0.3f, 0.81f * k, 0f), 0.06f, 0.015f, V(90f, 0f, 0f), 8, 4, 360f);
                    if (reflectores)
                        for (int s = -1; s <= 1; s += 2) c.Caja("pintura_amarilla", V(s * largo * 0.32f, 0.55f * k, 0.12f), V(0.22f, 0.09f, 0.03f), 0.008f, V(-7f, 0f, 0f));
                }
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "simple"), mat = c.Mat("m1", "hormigon");
            int n = f.I("n", 3);
            float largo = f.F("largo", 2f);
            switch (tipo)
            {
                case "simple":
                    Modulo(c, mat, Vector3.zero, largo);
                    using (c.Detalle())
                    {
                        for (int s = -1; s <= 1; s += 2) c.Caja("hormigon_oscuro", V(s * largo * 0.5f, 0.35f, 0f), V(0.05f, 0.45f, 0.1f), 0.01f);
                    }
                    break;
                case "fila":
                    for (int i = 0; i < n; i++)
                    {
                        float x = (i - (n - 1) * 0.5f) * (largo + 0.05f);
                        Modulo(c, mat, V(x, 0f, 0f), largo);
                        if (i < n - 1) c.Caja(M, V(x + largo * 0.5f + 0.025f, 0.6f, 0f), V(0.2f, 0.06f, 0.1f), 0.01f);
                    }
                    break;
                case "chicana":
                    Modulo(c, mat, V(-largo * 0.55f, 0f, -0.9f), largo, 12f);
                    Modulo(c, mat, V(largo * 0.55f, 0f, 0.9f), largo, 12f);
                    for (int i = 0; i < 3; i++)
                    {
                        var p = V((i - 1) * 0.6f, 0f, -(i - 1) * 0.55f);
                        c.Caja("goma", p + V(0f, 0.03f, 0f), V(0.36f, 0.06f, 0.36f), 0.015f);
                        c.Tronco("pintura_amarilla", p + V(0f, 0.36f, 0f), 0.13f, 0.03f, 0.62f, default, 10);
                    }
                    break;
                case "plastico":
                    for (int i = 0; i < n; i++)
                    {
                        string col = i % 2 == 0 ? "pintura_roja" : "pintura_blanca";
                        float x = (i - (n - 1) * 0.5f) * 1.25f;
                        c.Caja(col, V(x, 0.14f, 0f), V(1.2f, 0.28f, 0.52f), 0.09f);
                        c.Caja(col, V(x, 0.54f, 0f), V(1.14f, 0.54f, 0.26f), 0.1f);
                        c.Cilindro(col, V(x, 0.84f, 0f), 0.11f, 0.1f, default, 10);
                        using (c.Detalle())
                            for (int s = -1; s <= 1; s += 2) c.Cilindro("goma", V(x + s * 0.28f, 0.55f, 0f), 0.13f, 0.28f, V(90f, 0f, 0f), 12);
                    }
                    break;
                case "malla":
                    for (int i = 0; i < n; i++) Modulo(c, mat, V((i - (n - 1) * 0.5f) * (largo + 0.04f), 0f, 0f), largo, 0f, 1f, false);
                    float total = n * (largo + 0.04f);
                    for (int i = 0; i <= n * 2; i++) c.Tubo(M, new[] { V(-total * 0.49f + i * total * 0.49f / n, 0.7f, 0f), V(-total * 0.49f + i * total * 0.49f / n, 2.2f, 0f) }, 0.035f, 6);
                    for (int i = 0; i < 7; i++) c.Tubo(M, new[] { V(-total * 0.49f, 0.95f + i * 0.2f, 0f), V(total * 0.49f, 0.95f + i * 0.2f, 0f) }, 0.012f, 4);
                    using (c.Detalle())
                        for (int i = 0; i < n * 9; i++) c.Tubo(M, new[] { V(-total * 0.49f + (i + 0.5f) * total * 0.98f / (n * 9), 0.95f, 0f), V(-total * 0.49f + (i + 0.5f) * total * 0.98f / (n * 9), 2.15f, 0f) }, 0.008f, 3);
                    break;
                case "curva":
                    {
                        float radio = 3f, paso = 26f;
                        for (int i = 0; i < n; i++)
                        {
                            float a = (i - (n - 1) * 0.5f) * paso;
                            var p = V(Mathf.Sin(a * Mathf.Deg2Rad) * radio, 0f, Mathf.Cos(a * Mathf.Deg2Rad) * radio - radio);
                            Modulo(c, mat, p, radio * paso * Mathf.Deg2Rad * 0.99f, a);
                        }
                    }
                    break;
                case "bloques":
                    for (int k = 0; k < 3; k++)
                        for (int i = 0; i < n - k % 2; i++)
                        {
                            float x = (i - (n - 1 - k % 2) * 0.5f) * 1.22f;
                            c.Caja(mat, V(x, 0.3f + k * 0.6f, 0f), V(1.2f, 0.6f, 0.62f), 0.035f);
                            if (k == 2 || (k == 1 && (i == 0 || i == n - 2)))
                                for (int s = -1; s <= 1; s += 2) c.Cilindro(mat, V(x + s * 0.3f, 0.65f + k * 0.6f, 0f), 0.16f, 0.12f, default, 12);
                        }
                    // medios bloques en las puntas de la hilada del medio: traba sin huecos
                    for (int s = -1; s <= 1; s += 2) c.Caja(mat, V(s * (n * 0.5f - 0.25f) * 1.22f, 0.9f, 0f), V(0.59f, 0.6f, 0.62f), 0.035f);
                    break;
                case "concertina":
                    for (int i = 0; i < n; i++) Modulo(c, mat, V((i - (n - 1) * 0.5f) * (largo + 0.04f), 0f, 0f), largo, 0f, 1f, false);
                    {
                        float t = n * (largo + 0.04f) - 0.2f;
                        int vueltas = n * 6;
                        var p = new Vector3[vueltas * 8 + 1];
                        for (int i = 0; i < p.Length; i++)
                        {
                            float u = i / 8f, a = u * Mathf.PI * 2f;
                            p[i] = V(-t * 0.5f + t * u / vueltas + Mathf.Sin(a) * 0.05f, 1.08f + Mathf.Cos(a) * 0.3f, Mathf.Sin(a) * 0.3f);
                        }
                        using (c.Grupo(Vector3.zero))
                        {
                            if (lod == 0) c.Tubo("metal_claro", p, 0.016f, 3);
                            else for (int i = 0; i <= n * 2; i++) c.Toro("metal_claro", V(-t * 0.5f + i * t / (n * 2), 1.08f, 0f), 0.3f, 0.015f, V(0f, 0f, 90f), 12, 3);
                        }
                    }
                    break;
                case "agua":
                    c.Loft("pintura_roja", new[] { Seccion(largo, 0.64f, 0f), Seccion(largo, 0.66f, 0.16f), Seccion(largo * 0.96f, 0.3f, 0.45f), Seccion(largo * 0.95f, 0.34f, 1f), Seccion(largo * 0.9f, 0.2f, 1.1f) });
                    c.Caja("pintura_blanca", V(0f, 0.72f, 0f), V(largo * 0.8f, 0.2f, 0.36f), 0.02f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Cilindro("acero_oscuro", V(s * largo * 0.3f, 1.14f, 0f), 0.09f, 0.1f, default, 12);
                        c.Cupula("luz_ambar", V(s * largo * 0.3f, 1.18f, 0f), 0.08f, 0.1f, default, 10);
                    }
                    break;
                case "cartel":
                    Modulo(c, mat, V(-largo * 0.52f, 0f, 0f), largo);
                    Modulo(c, mat, V(largo * 0.52f, 0f, 0f), largo);
                    for (int s = -1; s <= 1; s += 2) c.Tubo(M, new[] { V(s * 0.8f, 0.7f, 0f), V(s * 0.8f, 1.9f, 0f) }, 0.045f, 8);
                    c.Caja("pintura_amarilla", V(0f, 1.65f, 0.02f), V(2.4f, 0.8f, 0.07f), 0.02f);
                    for (int i = -1; i <= 1; i++)
                        c.Extrusion(M, V(i * 0.62f, 1.65f, 0.07f), new[] { new Vector2(-0.25f, -0.3f), new Vector2(0.02f, -0.3f), new Vector2(0.27f, 0f), new Vector2(0.02f, 0.3f), new Vector2(-0.25f, 0.3f), new Vector2(0f, 0f) }, 0.035f);
                    break;
                default:   // ele: esquina cerrada con pilar
                    for (int i = 0; i < 2; i++)
                    {
                        Modulo(c, mat, V(0.3f + largo * (i + 0.5f), 0f, 0f), largo - 0.03f);
                        Modulo(c, mat, V(0f, 0f, -0.3f - largo * (i + 0.5f)), largo - 0.03f, -90f);
                    }
                    c.Caja("hormigon_oscuro", V(0f, 0.55f, 0f), V(0.66f, 1.1f, 0.66f), 0.05f);
                    c.Cupula("hormigon_oscuro", V(0f, 1.08f, 0f), 0.3f, 0.2f, default, 12);
                    c.ColisionCaja(V(largo + 0.3f, 0.4f, 0f), V(largo * 2f, 0.8f, 0.5f));
                    c.ColisionCaja(V(0f, 0.4f, -largo - 0.3f), V(0.5f, 0.8f, largo * 2f));
                    break;
            }
        }

        static Vector3[] Seccion(float l, float a, float y) => new[] { V(-l * 0.5f, y, -a * 0.4f), V(-l * 0.5f, y, a * 0.4f), V(-l * 0.46f, y, a * 0.5f), V(l * 0.46f, y, a * 0.5f), V(l * 0.5f, y, a * 0.4f), V(l * 0.5f, y, -a * 0.4f), V(l * 0.46f, y, -a * 0.5f), V(-l * 0.46f, y, -a * 0.5f) };
    }
}
