using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Estalagmitas y cristales. E: tipo (cono|trio|bosque|columna|corona|muro|cristales|monolito|geoda|gotera)
    [FamiliaMil("estalagmita", "rocas")]
    public sealed class Familia_Estalagmita : IFamiliaGeo
    {
        // Cono de calcita con anillos de goteo, levemente torcido.
        static void Pico(ConstructorGeo c, string mat, Vector3 b, float radio, float alto, int clave, int lados = 10)
        {
            var r = c.Azar(clave);
            const int n = 9;
            var anillos = new Vector3[n][];
            float dx = r.Azar(-0.08f, 0.08f) * alto, dz = r.Azar(-0.08f, 0.08f) * alto;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)(n - 1);
                float k = radio * (Mathf.Pow(1f - t, 1.15f) * 0.92f + 0.08f) * (i % 2 == 1 ? 1.18f : 0.95f);
                if (i == 0) k = radio * 1.25f;
                anillos[i] = new Vector3[lados];
                for (int j = 0; j < lados; j++)
                {
                    float g = j * Mathf.PI * 2f / lados, q = k * r.Azar(0.86f, 1.14f);
                    anillos[i][j] = b + new Vector3(Mathf.Cos(g) * q + dx * t * t, alto * t, Mathf.Sin(g) * q + dz * t * t);
                }
            }
            c.Loft(mat, anillos);
        }

        // Prisma hexagonal con punta, inclinado.
        static void Cristal(ConstructorGeo c, string mat, Vector3 b, float radio, float alto, Vector3 giro)
        {
            using (c.Grupo(b, giro))
                c.Pieza(Prisma(radio, alto), mat);
        }
        static Forma Prisma(float radio, float alto) =>
            MallasMil.Revolucion(new[] { new Vector2(0f, -radio * 0.5f), new Vector2(radio * 0.8f, -radio * 0.4f), new Vector2(radio, alto * 0.74f), new Vector2(0f, alto) }, 6);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "cono"), piedra = c.Mat("m1", "piedra"), luz = c.Mat("m2", "luz_cian");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var r = c.Azar(9);
            void Base(float rx, float rz, float alto, int clave) =>
                c.Roca("piedra_oscura", new Vector3(0f, alto * 0.4f, 0f), new Vector3(rx, alto, rz), clave, 0.22f, default, 0.6f, 2);

            switch (tipo)
            {
                case "cono":
                    Base(a, z, h * 0.09f, 1);
                    Pico(c, piedra, Vector3.zero, a * 0.62f, h, 2, 12);
                    Pico(c, piedra, new Vector3(a * 0.6f, 0f, z * 0.2f), a * 0.22f, h * 0.28f, 3);
                    break;
                case "trio":
                    Base(a, z, h * 0.1f, 1);
                    Pico(c, piedra, new Vector3(-a * 0.45f, 0f, 0f), a * 0.34f, h, 2);
                    Pico(c, piedra, new Vector3(a * 0.15f, 0f, z * 0.3f), a * 0.3f, h * 0.7f, 3);
                    Pico(c, piedra, new Vector3(a * 0.62f, 0f, -z * 0.2f), a * 0.24f, h * 0.45f, 4);
                    break;
                case "bosque":
                    Base(a, z, h * 0.12f, 1);
                    for (int i = 0; i < 11; i++)
                    {
                        float g = i * 2.4f, d = Mathf.Sqrt((i + 0.5f) / 11f) * 0.8f;
                        Pico(c, piedra, new Vector3(Mathf.Cos(g) * d * a, 0f, Mathf.Sin(g) * d * z), a * 0.13f, h * r.Azar(0.35f, 1f) * (1.1f - d * 0.4f), 10 + i, 7);
                    }
                    break;
                case "columna":
                    Base(a, z, h * 0.07f, 1);
                    c.Revolucion(piedra, Vector3.zero, new[] { new Vector2(a * 0.7f, 0f), new Vector2(a * 0.42f, h * 0.12f), new Vector2(a * 0.3f, h * 0.2f), new Vector2(a * 0.36f, h * 0.26f),
                        new Vector2(a * 0.2f, h * 0.45f), new Vector2(a * 0.24f, h * 0.52f), new Vector2(a * 0.18f, h * 0.6f), new Vector2(a * 0.34f, h * 0.78f), new Vector2(a * 0.3f, h * 0.83f),
                        new Vector2(a * 0.62f, h * 0.95f), new Vector2(a * 0.5f, h), new Vector2(0f, h) }, default, 11);
                    Pico(c, piedra, new Vector3(a * 0.55f, 0f, z * 0.3f), a * 0.22f, h * 0.36f, 3);
                    Pico(c, piedra, new Vector3(-a * 0.6f, 0f, -z * 0.2f), a * 0.18f, h * 0.22f, 4);
                    break;
                case "corona":
                    c.Revolucion("piedra_oscura", Vector3.zero, new[] { new Vector2(a, 0f), new Vector2(a * 0.86f, h * 0.22f), new Vector2(a * 0.6f, h * 0.2f), new Vector2(a * 0.45f, h * 0.06f), new Vector2(0f, h * 0.06f) }, default, 16);
                    for (int i = 0; i < 9; i++)
                    {
                        float g = i * Mathf.PI * 2f / 9f;
                        Pico(c, piedra, new Vector3(Mathf.Cos(g) * a * 0.73f, h * 0.15f, Mathf.Sin(g) * z * 0.73f), a * 0.14f, h * r.Azar(0.5f, 0.85f), 10 + i, 7);
                    }
                    c.Cilindro("agua", new Vector3(0f, h * 0.08f, 0f), a * 0.55f, h * 0.05f, default, 14);
                    break;
                case "muro":
                    c.Roca("piedra_oscura", new Vector3(0f, h * 0.06f, 0f), new Vector3(a, h * 0.14f, z), 1, 0.2f, default, 0.6f);
                    for (int i = 0; i < 9; i++)
                    {
                        float t = i / 8f, alto = h * (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(t * 5.2f + 0.6f)));
                        Pico(c, piedra, new Vector3(Mathf.Lerp(-a, a, t) * 0.85f, 0f, r.Azar(-0.2f, 0.2f) * z), a * 0.13f, alto, 10 + i, 8);
                    }
                    break;
                case "cristales":
                    Base(a * 0.85f, z * 0.85f, h * 0.2f, 1);
                    Cristal(c, luz, new Vector3(0f, h * 0.08f, 0f), a * 0.2f, h * 0.9f, new Vector3(0f, 0f, 4f));
                    for (int i = 0; i < 7; i++)
                    {
                        float g = i * 360f / 7f;
                        var d = G.Eje(Vector3.up, g) * Vector3.forward;
                        Cristal(c, i % 2 == 0 ? luz : "metal_claro", new Vector3(d.x * a * 0.3f, h * 0.08f, d.z * z * 0.3f), a * r.Azar(0.09f, 0.15f), h * r.Azar(0.35f, 0.65f), new Vector3(r.Azar(25f, 48f), g, 0f));
                    }
                    break;
                case "monolito":
                    Base(a, z, h * 0.12f, 1);
                    Cristal(c, "metal_claro", new Vector3(-a * 0.1f, 0f, 0f), a * 0.42f, h, new Vector3(0f, 10f, -9f));
                    Cristal(c, luz, new Vector3(a * 0.4f, 0f, z * 0.15f), a * 0.2f, h * 0.5f, new Vector3(0f, 40f, -28f));
                    Cristal(c, luz, new Vector3(-a * 0.45f, 0f, -z * 0.2f), a * 0.14f, h * 0.3f, new Vector3(0f, 0f, 30f));
                    break;
                case "geoda":
                {
                    // Media cáscara abierta hacia +Z con cristales en el interior.
                    c.Roca(piedra, new Vector3(0f, h * 0.45f, -z * 0.55f), new Vector3(a * 0.9f, h * 0.55f, z * 0.45f), 2, 0.18f, default, 0.2f);
                    for (int i = 0; i <= 8; i++)
                    {
                        float g = Mathf.PI * i / 8f;
                        c.Roca(piedra, new Vector3(Mathf.Cos(g) * a * 0.8f, h * 0.14f + Mathf.Sin(g) * h * 0.7f, -z * 0.15f), new Vector3(a * 0.24f, h * 0.18f, z * 0.6f), 20 + i, 0.25f, default, 0.25f, 1);
                    }
                    for (int i = 0; i < 16; i++)
                    {
                        float g = i * 2.4f, d = Mathf.Sqrt((i + 0.5f) / 16f) * 0.62f;
                        var p = new Vector3(Mathf.Cos(g) * d * a, h * 0.45f + Mathf.Sin(g) * d * h * 0.55f, -z * 0.25f);
                        Cristal(c, i % 3 == 0 ? "metal_claro" : luz, p, a * 0.08f, z * r.Azar(0.45f, 0.8f), new Vector3(90f - Mathf.Sin(g) * d * 40f, Mathf.Cos(g) * d * 45f, 0f));
                    }
                    break;
                }
                default: // gotera: escalones de calcita en platos con pico central
                    for (int i = 0; i < 4; i++)
                    {
                        float k = 1f - i * 0.22f, y = h * 0.14f * i;
                        c.Revolucion(piedra, new Vector3(i * a * 0.07f, y, 0f), new[] { new Vector2(a * k * 0.72f, 0f), new Vector2(a * k, h * 0.11f), new Vector2(a * k * 0.92f, h * 0.15f), new Vector2(0f, h * 0.14f) }, default, 14);
                    }
                    Pico(c, piedra, new Vector3(a * 0.21f, h * 0.52f, 0f), a * 0.18f, h * 0.48f, 3);
                    c.Cilindro("agua", new Vector3(-a * 0.55f, h * 0.15f, 0f), a * 0.22f, h * 0.02f, default, 10);
                    break;
            }
        }
    }
}
