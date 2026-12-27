using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Matas de pasto y juncos. E: tipo (mata|cortadera|espadana|hilera|pradera|viento|canas|rocas|corona|trigo|loma)
    [FamiliaMil("pasto_alto", "vegetacion")]
    public sealed class Familia_PastoAlto : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "mata"), verde = c.Mat("m1", "hoja"), seco = c.Mat("m2", "hoja_seca");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var az = c.Azar(1);
            void Suelo(string m, float rx, float rz) => c.Roca(m, new Vector3(0f, h * 0.012f, 0f), new Vector3(rx, Mathf.Max(0.05f, h * 0.05f), rz), 3, 0.18f, default, 0.35f, 1);

            if (tipo == "mata")
            {
                Suelo("tierra", a * 0.45f, z * 0.45f);
                Mata(c, verde, Vector3.zero, a, z, h, 75, 2);
                Mata(c, seco, Vector3.zero, a * 0.8f, z * 0.8f, h * 0.85f, 25, 3);
            }
            else if (tipo == "cortadera")
            {
                Suelo("tierra", a * 0.45f, z * 0.45f);
                Mata(c, verde, Vector3.zero, a, z, h * 0.55f, 70, 2);
                for (int i = 0; i < 9; i++)
                {
                    var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float r = Mathf.Sqrt((i + 0.3f) / 9f), al = az.Azar(0.72f, 0.88f) * (1.05f - r * 0.2f);
                    var p = new Vector3(d.x * a * r * 0.6f, h * al, d.z * z * r * 0.6f);
                    c.Tubo(seco, new[] { Vector3.zero, new Vector3(p.x * 0.4f, p.y * 0.6f, p.z * 0.4f), p }, h * 0.008f, 3);
                    Huso(c, "lona", p + Vector3.up * h * 0.09f, h * 0.038f, h * 0.24f, new Vector3(d.z * 14f, 0f, -d.x * 14f));
                }
            }
            else if (tipo == "espadana")
            {
                c.Cilindro("agua", new Vector3(0f, 0.025f, 0f), 1f * Mathf.Min(a, z), 0.05f, default, 20);
                for (int i = 0; i < 14; i++)
                {
                    var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float r = Mathf.Sqrt((i + 0.3f) / 14f) * 0.75f, al = az.Azar(0.65f, 0.95f);
                    var b = new Vector3(d.x * a * r, 0f, d.z * z * r);
                    var p = b + new Vector3(az.Azar(-0.08f, 0.08f) * h, h * al, az.Azar(-0.08f, 0.08f) * h);
                    c.Tubo(verde, new[] { b, p }, h * 0.009f, 4);
                    c.Cilindro("corteza", p - (p - b) * 0.04f, h * 0.026f, h * 0.17f, default, 8, h * 0.012f);
                    c.Tubo(seco, new[] { p, p + Vector3.up * h * 0.11f }, h * 0.005f, 3, h * 0.002f);
                }
                Mata(c, verde, Vector3.zero, a, z, h * 0.75f, 45, 2);
            }
            else if (tipo == "hilera")
            {
                c.Caja("tierra", new Vector3(0f, h * 0.02f, 0f), new Vector3(a * 1.9f, h * 0.08f, z), 0.03f);
                for (int i = 0; i < 6; i++)
                    Mata(c, i % 3 == 2 ? seco : verde, new Vector3(-a * 0.82f + i * a * 0.328f, 0f, az.Azar(-0.2f, 0.2f) * z), a * 0.22f, z, h * az.Azar(0.75f, 1f), 24, 10 + i);
            }
            else if (tipo == "pradera")
            {
                Suelo("musgo", a, z);
                for (int i = 0; i < 16; i++)
                {
                    var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float r = Mathf.Sqrt((i + 0.3f) / 16f) * 0.85f;
                    Mata(c, i % 4 == 1 ? seco : verde, new Vector3(d.x * a * r, 0f, d.z * z * r), a * 0.24f, z * 0.24f, h * az.Azar(0.7f, 1f), 10, 10 + i);
                }
            }
            else if (tipo == "viento")
            {
                Suelo("arena", a * 0.8f, z);
                for (int i = 0; i < 7; i++)
                {
                    var b = new Vector3(-a * 0.75f + az.Azar(0f, a * 0.7f), 0f, az.Azar(-0.7f, 0.7f) * z);
                    var lam = new Forma { DosCaras = true };
                    for (int k = 0; k < 15; k++)
                    {
                        float al = az.Azar(0.5f, 1f) * h, dx = az.Azar(0.4f, 0.75f) * a * 0.95f, dz = az.Azar(-0.2f, 0.2f) * z, ox = az.Azar(-0.08f, 0.08f) * a, oz = az.Azar(-0.08f, 0.08f) * z;
                        if (lod == 1 && k % 3 != 0) continue;
                        if (lod == 2 && k % 7 != 0) continue;
                        Brizna(lam, b + new Vector3(ox, 0f, oz), new Vector3(dx, 0f, dz), al, al * 0.55f, h * 0.045f * (lod == 0 ? 1f : 1.6f), lod);
                    }
                    c.Pieza(lam, seco);
                }
            }
            else if (tipo == "canas")
            {
                Suelo("barro", a * 0.9f, z * 0.9f);
                for (int i = 0; i < 16; i++)
                {
                    var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float r = Mathf.Sqrt((i + 0.3f) / 16f) * 0.75f, al = az.Azar(0.7f, 1f);
                    var b = new Vector3(d.x * a * r, 0f, d.z * z * r);
                    var p = b + new Vector3(d.x * a * 0.22f, h * al, d.z * z * 0.22f);
                    c.Tubo(seco, new[] { b, p }, h * 0.011f, 5, h * 0.007f);
                    var lam = new Forma { DosCaras = true };
                    for (int k = 0; k < 6; k++)
                    {
                        var dh = G.Eje(Vector3.up, i * 50f + k * 130f) * Vector3.forward;
                        var q = Vector3.Lerp(b, p, 0.35f + k * 0.13f);
                        if (lod == 1 && k % 2 == 1) continue;
                        if (lod == 2 && k != 5) continue;
                        Brizna(lam, q, dh * a * 0.3f, h * 0.14f, h * 0.05f, h * 0.022f * (lod == 0 ? 1f : 1.8f), lod);
                    }
                    c.Pieza(lam, verde);
                }
            }
            else if (tipo == "rocas")
            {
                c.Roca("piedra", new Vector3(-a * 0.35f, h * 0.2f, 0f), new Vector3(a * 0.5f, h * 0.4f, z * 0.6f), 1, 0.28f);
                c.Roca("piedra", new Vector3(a * 0.55f, h * 0.08f, z * 0.3f), new Vector3(a * 0.3f, h * 0.17f, z * 0.4f), 2, 0.28f, default, 0.5f, 1);
                Mata(c, verde, new Vector3(a * 0.3f, 0f, -z * 0.15f), a * 0.62f, z * 0.8f, h, 55, 4);
                Mata(c, seco, new Vector3(-a * 0.6f, 0f, z * 0.6f), a * 0.35f, z * 0.4f, h * 0.55f, 22, 5);
                Mata(c, verde, new Vector3(-a * 0.55f, 0f, -z * 0.6f), a * 0.3f, z * 0.35f, h * 0.45f, 18, 6);
            }
            else if (tipo == "corona")
            {
                Suelo("tierra", a * 0.75f, z * 0.75f);
                for (int i = 0; i < 10; i++)
                {
                    var d = G.Eje(Vector3.up, i * 36f) * Vector3.forward;
                    Mata(c, i % 2 == 0 ? verde : seco, new Vector3(d.x * a * 0.65f, 0f, d.z * z * 0.65f), a * 0.34f, z * 0.34f, h * az.Azar(0.8f, 1f), 16, 10 + i);
                }
            }
            else if (tipo == "trigo")
            {
                c.Caja("tierra", new Vector3(0f, h * 0.02f, 0f), new Vector3(a * 2f, h * 0.05f, z * 2f), 0.02f);
                for (int i = 0; i < 7; i++)
                {
                    var tallos = new Forma { DosCaras = true }; var espigas = new Forma();
                    for (int k = 0; k < 10; k++)
                    {
                        var b = new Vector3(-a * 0.86f + i * a * 0.287f + az.Azar(-0.06f, 0.06f) * a, 0f, -z * 0.88f + k * z * 0.195f);
                        var p = b + new Vector3(az.Azar(-0.07f, 0.07f) * h, h * az.Azar(0.7f, 0.86f), az.Azar(-0.07f, 0.07f) * h);
                        if (lod == 1 && k % 3 != 0) continue;
                        if (lod == 2 && k % 5 != 0) continue;
                        float g = lod == 0 ? 1f : lod == 1 ? 1.8f : 3f, w = h * 0.014f * g;
                        int v = tallos.V.Count;
                        for (int s = 0; s < 2; s++)
                        {
                            tallos.P(b - Vector3.right * w); tallos.P(b + Vector3.right * w); tallos.P(p);
                        }
                        tallos.Tri(v, v + 2, v + 1); tallos.Tri(v + 3, v + 4, v + 5);
                        Grano(espigas, p + Vector3.up * h * 0.06f, h * 0.034f * g, h * 0.11f);
                    }
                    c.Pieza(tallos, seco); c.Pieza(espigas, "arena");
                }
            }
            else   // loma
            {
                c.Roca("musgo", new Vector3(0f, h * 0.06f, 0f), new Vector3(a, h * 0.45f, z), 5, 0.14f, default, 0.4f, 2);
                for (int i = 0; i < 9; i++)
                {
                    var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float r = Mathf.Sqrt(i / 9f) * 0.72f;
                    Mata(c, i % 3 == 1 ? seco : verde, new Vector3(d.x * a * r, h * 0.45f * (1f - r * r * 0.75f), d.z * z * r), a * 0.34f, z * 0.34f, h * 0.62f * az.Azar(0.8f, 1f), 17, 10 + i);
                }
            }
        }

        static void Mata(ConstructorGeo c, string mat, Vector3 centro, float rx, float rz, float h, int n, int clave)
        {
            var az = c.Azar(clave + 50);
            var f = new Forma { DosCaras = true };
            for (int i = 0; i < n; i++)
            {
                float r = Mathf.Sqrt((i + 0.5f) / n), g = i * 2.39996f + az.Azar(-0.3f, 0.3f);
                var d = new Vector3(Mathf.Cos(g) * r, 0f, Mathf.Sin(g) * r);
                float al = h * az.Azar(0.78f, 1f) * (1f - r * r * 0.4f);
                if (c.Lod == 1 && i % 3 != 0) continue;
                if (c.Lod == 2 && i % 8 != 0) continue;
                var b = centro + new Vector3(d.x * rx * 0.3f, 0f, d.z * rz * 0.3f);
                Brizna(f, b, new Vector3(d.x * rx * 0.72f, 0f, d.z * rz * 0.72f), al, al * 0.25f * r, Mathf.Max(0.014f, h * 0.022f) * (c.Lod == 0 ? 1f : 2.2f), c.Lod);
            }
            c.Pieza(f, mat);
        }

        // Hoja angosta de dos caras: sube, se abre hacia 'fuera' y cae 'caida' en la punta.
        static void Brizna(Forma f, Vector3 b, Vector3 fuera, float alto, float caida, float ancho, int lod)
        {
            f.Curva = true;
            int n = lod == 0 ? 4 : lod == 1 ? 2 : 1;
            var lado = Vector3.Cross(Vector3.up, fuera.sqrMagnitude < 1e-6f ? Vector3.forward : fuera).normalized;
            for (int s = 0; s < 2; s++)
            {
                int v = f.V.Count;
                for (int i = 0; i <= n; i++)
                {
                    float t = i / (float)n;
                    var p = b + fuera * (t * t * 0.7f + t * 0.3f) + Vector3.up * (alto * (1.25f * t - 0.25f * t * t) - caida * t * t * t);
                    var w = lado * ancho * (i == n ? 0f : 1f - t * 0.55f);
                    f.P(p - w); f.P(p + w);
                }
                for (int i = 0; i < n; i++)
                {
                    int a = v + i * 2;
                    if (s == 0) f.Cuad(a, a + 1, a + 3, a + 2); else f.Cuad(a, a + 2, a + 3, a + 1);
                }
            }
        }

        static void Grano(Forma f, Vector3 p, float r, float medio)
        {
            f.Curva = true;
            int b = f.P(p + Vector3.up * medio); f.P(p - Vector3.up * medio);
            f.P(p + Vector3.right * r); f.P(p + Vector3.forward * r); f.P(p - Vector3.right * r); f.P(p - Vector3.forward * r);
            for (int i = 0; i < 4; i++)
            {
                int u = b + 2 + i, v = b + 2 + (i + 1) % 4;
                f.Tri(b, v, u); f.Tri(b + 1, u, v);
            }
        }

        static void Huso(ConstructorGeo c, string mat, Vector3 centro, float r, float alto, Vector3 giro) =>
            c.Revolucion(mat, centro, new[] { new Vector2(0f, -alto * 0.5f), new Vector2(r * 0.8f, -alto * 0.3f), new Vector2(r, 0f), new Vector2(r * 0.6f, alto * 0.3f), new Vector2(0f, alto * 0.5f) }, giro, 7);
    }
}
