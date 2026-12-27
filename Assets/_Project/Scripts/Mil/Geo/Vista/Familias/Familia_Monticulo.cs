using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Montículos de tierra, arena o escombro. E: tipo (cono|domo|camellon|gemelos|crater|duna|escombro|meseta|racimo|termitero)
    [FamiliaMil("monticulo", "rocas")]
    public sealed class Familia_Monticulo : IFamiliaGeo
    {
        // Montón radial: perfil (radio relativo, altura relativa) de afuera hacia adentro, con ruido.
        static void Monton(ConstructorGeo c, string mat, Vector3 b, float rx, float rz, float h, Vector2[] perfil, int clave, float ruido = 0.16f, int lados = 20, float yaw = 0f)
        {
            int semilla = c.Ficha.Semilla + clave * 37;
            var an = new Vector3[perfil.Length][];
            for (int i = 0; i < perfil.Length; i++)
            {
                an[i] = new Vector3[lados];
                for (int j = 0; j < lados; j++)
                {
                    float g = j * Mathf.PI * 2f / lados;
                    var d = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g));
                    float n = G.Ruido(d * 2.2f + Vector3.up * i * 0.55f, semilla);
                    float k = perfil[i].x * (1f + ruido * n * 1.4f);
                    float y = perfil[i].y * h * (1f + (i > 0 ? ruido * 0.8f * (1f - Mathf.Min(1f, perfil[i].y)) * G.Ruido(d * 3.1f + Vector3.up * i, semilla + 3) : 0f));
                    an[i][j] = new Vector3(d.x * k * rx, y, d.z * k * rz);
                }
            }
            c.Loft(mat, an, b, new Vector3(0f, yaw, 0f));
        }

        static Vector2[] P(params float[] v)
        {
            var r = new Vector2[v.Length / 2];
            for (int i = 0; i < r.Length; i++) r[i] = new Vector2(v[i * 2], v[i * 2 + 1]);
            return r;
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "cono"), tierra = c.Mat("m1", "tierra"), sec = c.Mat("m2", "piedra"), ter = c.Mat("m3", "tierra");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var r = c.Azar(3);
            var cono = P(1f, 0f, 0.82f, 0.12f, 0.6f, 0.37f, 0.42f, 0.62f, 0.27f, 0.85f, 0.14f, 0.97f, 0.05f, 1f);
            var domo = P(1f, 0f, 0.96f, 0.22f, 0.83f, 0.52f, 0.62f, 0.78f, 0.36f, 0.94f, 0.08f, 1f);

            // Terrones y piedras repartidos sobre la falda.
            void Sembrar(int cuantos, float radio, float alto, float tam, string mat, int clave)
            {
                using (c.Detalle())
                    for (int i = 0; i < cuantos; i++)
                    {
                        float g = i * 2.4f + r.Azar(0f, 0.5f), d = r.Azar(radio, radio + 0.14f);
                        float s = tam * r.Azar(0.6f, 1.3f);
                        c.Roca(mat, new Vector3(Mathf.Cos(g) * a * d, alto * Mathf.Max(0f, 1f - d) + s * 0.3f, Mathf.Sin(g) * z * d), new Vector3(s, s * 0.7f, s), clave + i, 0.3f, new Vector3(0f, i * 61f, 0f), 0.5f, 1);
                    }
            }

            switch (tipo)
            {
                case "cono":
                    Monton(c, tierra, Vector3.zero, a, z, h, cono, 1, 0.1f, 22);
                    Sembrar(10, 0.82f, h * 0.55f, h * 0.07f, sec, 40);
                    break;
                case "domo":
                    Monton(c, tierra, Vector3.zero, a, z, h, domo, 1, 0.12f, 22);
                    Sembrar(7, 0.9f, h, h * 0.14f, sec, 40);
                    using (c.Detalle()) c.Roca("musgo", new Vector3(a * 0.1f, h * 0.9f, 0f), new Vector3(a * 0.45f, h * 0.14f, z * 0.45f), 3, 0.25f, default, 0.5f, 1);
                    break;
                case "camellon":
                    Monton(c, tierra, Vector3.zero, a, z, h, P(1f, 0f, 0.95f, 0.2f, 0.86f, 0.55f, 0.76f, 0.84f, 0.62f, 0.98f, 0.4f, 1f), 1, 0.14f, 26);
                    Sembrar(12, 0.88f, h * 0.6f, h * 0.11f, sec, 40);
                    break;
                case "gemelos":
                    Monton(c, tierra, new Vector3(-a * 0.36f, 0f, 0f), a * 0.64f, z, h, cono, 1, 0.14f);
                    Monton(c, tierra, new Vector3(a * 0.44f, 0f, z * 0.1f), a * 0.56f, z * 0.82f, h * 0.68f, cono, 2, 0.14f);
                    Sembrar(9, 0.8f, h * 0.3f, h * 0.08f, sec, 40);
                    break;
                case "crater":
                    Monton(c, tierra, Vector3.zero, a, z, h, P(1f, 0f, 0.82f, 0.6f, 0.68f, 1f, 0.56f, 0.82f, 0.42f, 0.3f, 0.2f, 0.12f), 1, 0.2f, 24);
                    Monton(c, "arena", Vector3.zero, a * 0.34f, z * 0.34f, h * 0.2f, domo, 4, 0.1f, 12);
                    Sembrar(14, 0.86f, h * 0.7f, h * 0.17f, sec, 40);
                    break;
                case "duna":
                {
                    // Barján: una sola cresta en media luna, barlovento tendido y sotavento empinado.
                    string arena = c.Mat("m1", "arena");
                    const int n = 15;
                    var an = new Vector3[n][];
                    for (int i = 0; i < n; i++)
                    {
                        float t = i / (float)(n - 1), sn = Mathf.Max(0.04f, Mathf.Sin(Mathf.PI * t)), g = Mathf.Lerp(-1.25f, 1.25f, t);
                        var radial = new Vector3(Mathf.Sin(g), 0f, -Mathf.Cos(g));
                        var p = new Vector3(Mathf.Sin(g) * a * 0.88f, 0f, -Mathf.Cos(g) * z + z * 0.5f);
                        float an0 = z * 0.62f * Mathf.Pow(sn, 0.7f), alto = h * sn * (1f + 0.08f * Mathf.Sin(t * 17f));
                        an[i] = new[] {
                            p + radial * an0, p + radial * an0 * 0.55f + Vector3.up * alto * 0.55f, p + Vector3.up * alto,
                            p - radial * an0 * 0.2f + Vector3.up * alto * 0.78f, p - radial * an0 * 0.55f };
                    }
                    c.Loft(arena, an);
                    using (c.Detalle())
                        for (int i = 0; i < 3; i++)
                            Monton(c, arena, new Vector3((i - 1) * a * 0.3f, 0f, -z * (i == 1 ? 0.6f : 0.4f)), a * 0.2f, z * 0.2f, h * 0.14f, domo, 8 + i, 0.08f, 10);
                    break;
                }
                case "escombro":
                    Monton(c, "hormigon_oscuro", Vector3.zero, a, z, h * 0.6f, domo, 1, 0.18f, 16);
                    for (int i = 0; i < 13; i++)
                    {
                        float g = i * 2.4f, d = Mathf.Sqrt((i + 0.5f) / 13f) * 0.8f, s = a * r.Azar(0.1f, 0.2f);
                        var p = new Vector3(Mathf.Cos(g) * a * d, h * 0.6f * (1f - d * d * 0.75f), Mathf.Sin(g) * z * d);
                        c.Caja(i % 3 == 0 ? "ladrillo" : "hormigon", p, new Vector3(s * 1.6f, s * 0.6f, s), 0.03f, new Vector3(r.Azar(-30f, 30f), i * 47f, r.Azar(-35f, 35f)));
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        var p = new Vector3(r.Azar(-0.3f, 0.3f) * a, h * 0.45f, r.Azar(-0.3f, 0.3f) * z);
                        c.Tubo("oxido", new[] { p, p + new Vector3(r.Azar(-0.2f, 0.2f) * a, h * 0.45f, 0f), p + new Vector3(r.Azar(-0.5f, 0.5f) * a, h * r.Azar(0.55f, 0.75f), r.Azar(-0.3f, 0.3f) * z) }, 0.03f, 6);
                    }
                    break;
                case "meseta":
                    Monton(c, tierra, Vector3.zero, a, z, h, P(1f, 0f, 0.86f, 0.3f, 0.74f, 0.7f, 0.68f, 0.96f, 0.55f, 1f, 0.2f, 1f), 1, 0.12f, 24);
                    Monton(c, "musgo", new Vector3(0f, h * 0.96f, 0f), a * 0.62f, z * 0.62f, h * 0.1f, domo, 5, 0.18f, 16);
                    Sembrar(8, 0.9f, h * 0.4f, h * 0.14f, sec, 40);
                    break;
                case "racimo":
                    for (int i = 0; i < 6; i++)
                    {
                        float g = i * 1.256f, d = i == 5 ? 0f : 0.66f;
                        var p = new Vector3(Mathf.Cos(g) * a * d, 0f, Mathf.Sin(g) * z * d);
                        float k = i == 5 ? 1f : r.Azar(0.5f, 0.8f);
                        Monton(c, i % 2 == 0 ? tierra : "arena", p, a * 0.36f, z * 0.36f, h * k, domo, i + 1, 0.15f, 12);
                    }
                    Sembrar(6, 0.85f, 0f, h * 0.15f, sec, 40);
                    break;
                default: // termitero: torres de barro con contrafuertes
                    Monton(c, ter, Vector3.zero, a, z, h * 0.18f, domo, 1, 0.15f, 16);
                    Monton(c, ter, Vector3.zero, a * 0.55f, z * 0.55f, h, P(1f, 0f, 0.72f, 0.18f, 0.6f, 0.45f, 0.52f, 0.7f, 0.4f, 0.9f, 0.18f, 1f), 2, 0.22f, 12);
                    Monton(c, ter, new Vector3(a * 0.4f, 0f, z * 0.15f), a * 0.32f, z * 0.32f, h * 0.62f, domo, 3, 0.22f, 10);
                    Monton(c, ter, new Vector3(-a * 0.36f, 0f, -z * 0.2f), a * 0.3f, z * 0.3f, h * 0.45f, domo, 4, 0.22f, 10);
                    Sembrar(5, 0.8f, h * 0.1f, a * 0.1f, tierra, 40);
                    break;
            }
        }
    }
}
