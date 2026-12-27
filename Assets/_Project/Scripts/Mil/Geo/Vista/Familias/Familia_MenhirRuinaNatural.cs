using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Piedras erguidas y dólmenes. E: tipo (menhir|gemelos|dolmen|trilito|cromlech|alineamiento|corredor|cairn|caido|horadada)
    [FamiliaMil("menhir_ruina_natural", "rocas")]
    public sealed class Familia_MenhirRuinaNatural : IFamiliaGeo
    {
        // Piedra erguida: sección irregular de 8 lados que se afina, con remate sesgado.
        static void Piedra(ConstructorGeo c, string mat, Vector3 b, float ancho, float fondo, float alto, int clave, Vector3 giro = default, float punta = 0.55f)
        {
            var r = c.Azar(clave);
            float[] ys = { 0f, 0.22f, 0.5f, 0.76f, 0.93f, 1f };
            var an = new Vector3[ys.Length][];
            float sesgo = r.Azar(-0.07f, 0.07f);
            for (int i = 0; i < ys.Length; i++)
            {
                float t = ys[i], k = Mathf.Lerp(1f, punta, t * t) * (i == ys.Length - 1 ? 0.6f : 1f) * (i == 2 ? 1.07f : 1f);
                an[i] = new Vector3[8];
                for (int j = 0; j < 8; j++)
                {
                    float g = (j + 0.5f) * Mathf.PI / 4f, cx = Mathf.Cos(g), cz = Mathf.Sin(g), q = k * r.Azar(0.84f, 1.14f);
                    float x = Mathf.Sign(cx) * Mathf.Pow(Mathf.Abs(cx), 0.65f) * ancho * 0.52f * q;
                    float zz = Mathf.Sign(cz) * Mathf.Pow(Mathf.Abs(cz), 0.65f) * fondo * 0.52f * q;
                    an[i][j] = new Vector3(x, t * alto + (i >= 4 ? x / ancho * sesgo * alto * 2f : 0f), zz);
                }
            }
            c.Loft(mat, an, b, giro);
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "menhir"), mat = c.Mat("m1", "piedra");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var r = c.Azar(11);
            void Cesped(float rx, float rz) { using (c.Detalle()) c.Roca("musgo", new Vector3(0f, 0.01f, 0f), new Vector3(rx, 0.1f, rz), 70, 0.3f, default, 0.5f, 1); }
            void Cascote(float x, float zz, float s, int clave) => c.Roca("piedra_oscura", new Vector3(x, s * 0.35f, zz), new Vector3(s, s * 0.7f, s * 0.9f), clave, 0.3f, new Vector3(0f, clave * 53f, 0f), 0.5f, 1);
            void Pie(Vector3 p, float ancho, float fondo, float alto) { if (c.Colisiones.Count < 3) c.ColisionCaja(p + Vector3.up * alto * 0.5f, new Vector3(ancho, alto, fondo)); }

            switch (tipo)
            {
                case "menhir":
                    Cesped(a * 1.3f, z * 1.5f);
                    Piedra(c, mat, Vector3.zero, a * 1.5f, z * 1.4f, h, 1, new Vector3(0f, 0f, 3f), 0.45f);
                    Pie(Vector3.zero, a * 1.3f, z * 1.2f, h);
                    for (int i = 0; i < 5; i++) Cascote(Mathf.Cos(i * 1.4f) * a, Mathf.Sin(i * 1.4f) * z * 1.3f, a * r.Azar(0.14f, 0.3f), 20 + i);
                    using (c.Detalle())
                        for (int i = 0; i < 3; i++) c.Toro("piedra_oscura", new Vector3(-h * 0.015f * i, h * (0.45f + 0.09f * i), z * 0.66f), a * (0.34f - 0.07f * i), 0.04f, new Vector3(90f, 0f, 0f), 12, 5);
                    break;
                case "gemelos":
                    Cesped(a, z);
                    Piedra(c, mat, new Vector3(-a * 0.45f, 0f, 0f), a * 0.65f, z * 1.5f, h, 2, new Vector3(0f, 8f, -7f));
                    Piedra(c, mat, new Vector3(a * 0.5f, 0f, z * 0.1f), a * 0.75f, z * 1.4f, h * 0.68f, 3, new Vector3(0f, -14f, 9f), 0.75f);
                    Pie(new Vector3(-a * 0.45f, 0f, 0f), a * 0.6f, z * 1.4f, h);
                    Pie(new Vector3(a * 0.5f, 0f, 0f), a * 0.7f, z * 1.3f, h * 0.68f);
                    Cascote(0f, z * 0.6f, a * 0.14f, 20);
                    break;
                case "dolmen":
                    Cesped(a, z);
                    Piedra(c, mat, new Vector3(-a * 0.55f, 0f, z * 0.1f), a * 0.3f, z * 1.3f, h * 0.76f, 4, default, 0.9f);
                    Piedra(c, mat, new Vector3(a * 0.55f, 0f, z * 0.1f), a * 0.3f, z * 1.2f, h * 0.74f, 5, default, 0.9f);
                    Piedra(c, mat, new Vector3(0f, 0f, -z * 0.65f), a * 0.9f, z * 0.34f, h * 0.7f, 6, default, 0.9f);
                    c.Roca(mat, new Vector3(0f, h * 0.84f, 0f), new Vector3(a, h * 0.17f, z), 7, 0.18f, new Vector3(0f, 0f, 3f), 0.55f);
                    Pie(new Vector3(-a * 0.55f, 0f, z * 0.1f), a * 0.3f, z * 1.3f, h * 0.75f);
                    Pie(new Vector3(a * 0.55f, 0f, z * 0.1f), a * 0.3f, z * 1.2f, h * 0.75f);
                    c.ColisionCaja(new Vector3(0f, h * 0.84f, 0f), new Vector3(a * 1.8f, h * 0.24f, z * 1.8f));
                    break;
                case "trilito":
                    Cesped(a, z * 1.3f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Piedra(c, mat, new Vector3(s * a * 0.6f, 0f, 0f), a * 0.46f, z * 1.5f, h * 0.84f, s + 9, default, 0.85f);
                        Pie(new Vector3(s * a * 0.6f, 0f, 0f), a * 0.44f, z * 1.4f, h * 0.83f);
                    }
                    c.Caja(mat, new Vector3(0f, h * 0.9f, 0f), new Vector3(a * 2f, h * 0.18f, z * 1.5f), z * 0.18f, new Vector3(0f, 2f, 1f));
                    c.ColisionCaja(new Vector3(0f, h * 0.9f, 0f), new Vector3(a * 2f, h * 0.18f, z * 1.5f));
                    Cascote(a * 0.15f, z * 0.8f, h * 0.07f, 20);
                    break;
                case "cromlech":
                    Cesped(a * 0.8f, z * 0.8f);
                    for (int i = 0; i < 9; i++)
                    {
                        float g = i * 40f;
                        var d = G.Eje(Vector3.up, g) * Vector3.forward;
                        var p = new Vector3(d.x * a * 0.9f, 0f, d.z * z * 0.9f);
                        float alto = h * r.Azar(0.65f, 1f);
                        Piedra(c, mat, p, a * 0.2f, a * 0.11f, alto, i + 1, new Vector3(0f, g, 0f), 0.65f);
                        if (i % 3 == 0) Pie(p, a * 0.2f, a * 0.2f, alto);
                    }
                    c.Cilindro("piedra_oscura", new Vector3(0f, h * 0.12f, 0f), a * 0.24f, h * 0.24f, default, 10);
                    break;
                case "alineamiento":
                    for (int i = 0; i < 7; i++)
                    {
                        float t = i / 6f, alto = h * (1f - t * 0.65f);
                        var p = new Vector3(Mathf.Lerp(-a, a, t) * 0.9f, 0f, Mathf.Sin(t * 3f) * z * 0.3f);
                        Piedra(c, mat, p, a * 0.13f * (1.3f - t * 0.5f), z * 0.8f, alto, i + 1, new Vector3(0f, r.Azar(-18f, 18f), r.Azar(-5f, 5f)));
                        if (i % 3 == 0) Pie(p, a * 0.16f, z * 0.8f, alto);
                        Cascote(p.x + a * 0.08f, p.z + z * 0.5f, h * 0.06f, 20 + i);
                    }
                    break;
                case "corredor": // dolmen largo de galería
                    Cesped(a, z);
                    for (int i = 0; i < 4; i++)
                    {
                        float zz = -z * 0.75f + i * z * 0.5f;
                        for (int s = -1; s <= 1; s += 2)
                            Piedra(c, mat, new Vector3(s * a * 0.68f, 0f, zz), a * 0.36f, z * 0.42f, h * 0.76f, i * 2 + s + 3, default, 0.9f);
                        c.Roca(mat, new Vector3(0f, h * (0.82f - i * 0.012f), zz), new Vector3(a, h * 0.16f, z * 0.3f), 30 + i, 0.18f, new Vector3(0f, i % 2 == 0 ? 6f : -5f, 0f), 0.6f, 1);
                    }
                    for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * a * 0.68f, h * 0.38f, 0f), new Vector3(a * 0.34f, h * 0.76f, z * 1.9f));
                    c.ColisionCaja(new Vector3(0f, h * 0.85f, 0f), new Vector3(a * 1.8f, h * 0.22f, z * 2f));
                    break;
                case "cairn":
                {
                    float y = 0f;
                    for (int i = 0; i < 6; i++)
                    {
                        float k = 1f - i * 0.13f, ry = h / 6f * 0.62f * (1.15f - i * 0.05f);
                        c.Roca(i % 2 == 0 ? mat : "piedra_oscura", new Vector3(r.Azar(-0.08f, 0.08f) * a, y + ry * 0.35f, r.Azar(-0.08f, 0.08f) * z), new Vector3(a * 0.7f * k, ry, z * 0.7f * k), i + 1, 0.18f, new Vector3(0f, i * 67f, 0f), 0.7f, i < 2 ? 2 : 1);
                        y += ry * 1.15f;
                    }
                    for (int i = 0; i < 8; i++) Cascote(Mathf.Cos(i * 0.785f) * a * 0.75f, Mathf.Sin(i * 0.785f) * z * 0.75f, a * r.Azar(0.14f, 0.25f), 20 + i);
                    break;
                }
                case "caido":
                    Cesped(a, z);
                    Piedra(c, mat, new Vector3(-a * 0.82f, 0f, 0f), a * 0.34f, z, h, 12, default, 0.95f);
                    c.Roca(mat, new Vector3(a * 0.14f, h * 0.06f, z * 0.1f), new Vector3(a * 0.72f, h * 0.2f, z * 0.45f), 13, 0.14f, new Vector3(0f, -10f, 4f), 0.7f);
                    c.Roca(mat, new Vector3(a * 0.86f, h * 0.056f, -z * 0.35f), new Vector3(a * 0.16f, h * 0.14f, z * 0.34f), 14, 0.22f, new Vector3(0f, 30f, 0f), 0.6f, 1);
                    Pie(new Vector3(-a * 0.82f, 0f, 0f), a * 0.32f, z, h);
                    Pie(new Vector3(a * 0.14f, 0f, z * 0.1f), a * 1.3f, z * 0.8f, h * 0.3f);
                    Cascote(-a * 0.45f, z * 0.6f, h * 0.09f, 20);
                    Cascote(-a * 0.5f, -z * 0.5f, h * 0.06f, 21);
                    break;
                default: // horadada: losa redonda con agujero, calzada con dos piedras
                {
                    float re = h * 0.5f, ri = h * 0.2f, cy = h * 0.5f;
                    var an = new Vector3[17][];
                    for (int i = 0; i <= 16; i++)
                    {
                        float g = i * Mathf.PI / 8f, q = re * (1f + 0.08f * G.Ruido(new Vector3(i % 16, 0.5f, 0f), f.Semilla));
                        var d = new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f);
                        an[i] = new[] { d * ri + Vector3.forward * z * 0.3f, d * q * 0.94f + Vector3.forward * z * 0.42f, d * q, d * q * 0.94f - Vector3.forward * z * 0.42f, d * ri - Vector3.forward * z * 0.3f };
                    }
                    c.Loft(mat, an, new Vector3(0f, cy, 0f), default, false);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Piedra(c, "piedra_oscura", new Vector3(s * re * 0.9f, 0f, 0f), a * 0.3f, z * 1.4f, h * 0.34f, s + 4, new Vector3(0f, 0f, s * 14f));
                        Pie(new Vector3(s * re * 0.65f, 0f, 0f), re * 0.55f, z, h * 0.9f);
                    }
                    c.ColisionCaja(new Vector3(0f, h * 0.85f, 0f), new Vector3(re * 1.2f, h * 0.3f, z * 0.85f));
                    Cesped(a, z);
                    break;
                }
            }
        }
    }
}
