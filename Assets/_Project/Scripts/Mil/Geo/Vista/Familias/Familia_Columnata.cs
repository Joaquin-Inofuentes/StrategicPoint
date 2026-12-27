using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Recovas y galerías. El frente es +Z. E: tipo (recova|peristilo|curva|doble|templo|pareada|ele|tejas|ruina|boveda), vanos
    [FamiliaMil("columnata", "urbano_modular")]
    public sealed class Familia_Columnata : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "recova"), piedra = c.Mat("m1", "piedra"), muro = c.Mat("m2", "yeso"), techo = c.Mat("m3", "hormigon_oscuro");
            int vanos = f.I("vanos", 4);
            float an = f.Ancho, al = f.Alto, fo = f.Fondo, z = fo * 0.5f - 0.25f, paso = (an - 0.5f) / vanos;
            float Xi(int i) => -an * 0.5f + 0.25f + i * paso;

            void Columna(Vector3 p, float h, float r, bool capitel = true)
            {
                c.Caja(piedra, p + new Vector3(0f, 0.1f, 0f), new Vector3(r * 2.7f, 0.2f, r * 2.7f), 0.02f);
                c.Tronco(piedra, p + new Vector3(0f, h * 0.5f, 0f), r, r * 0.82f, h - 0.3f, default, 12);
                if (capitel) c.Caja(piedra, p + new Vector3(0f, h - 0.09f, 0f), new Vector3(r * 2.8f, 0.18f, r * 2.8f), 0.02f);
            }
            void Pilar(float x, float h, float a)
            {
                c.Caja(piedra, new Vector3(x, h * 0.5f, z), new Vector3(a, h, a), 0.04f);
                using (c.Detalle())
                {
                    c.Caja(piedra, new Vector3(x, 0.14f, z), new Vector3(a + 0.14f, 0.28f, a + 0.14f), 0.03f);
                    c.Caja(piedra, new Vector3(x, h - 0.08f, z), new Vector3(a + 0.14f, 0.16f, a + 0.14f), 0.03f);
                }
            }
            // Paño con un arco calado entre x0 y x1: contorno con la muesca del arco.
            void PanoArco(float x0, float x1, float y0, float y1, float zz, float grosor, bool ojival = false)
            {
                float r = (x1 - x0) * 0.5f - 0.14f, cx = (x0 + x1) * 0.5f;
                float fl = Mathf.Min(r * (ojival ? 1.35f : 1f), y1 - y0 - 0.2f);
                const int n = 10;
                var p = new Vector2[n + 5];
                p[0] = new Vector2(x0, y0);
                for (int i = 0; i <= n; i++)
                {
                    float a = Mathf.PI - Mathf.PI * i / n;
                    float s = Mathf.Sin(a); if (ojival) s = 1f - Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), 1.4f);
                    p[i + 1] = new Vector2(cx + Mathf.Cos(a) * r, y0 + Mathf.Max(0f, s) * fl);
                }
                p[n + 2] = new Vector2(x1, y0); p[n + 3] = new Vector2(x1, y1); p[n + 4] = new Vector2(x0, y1);
                c.Extrusion(muro, new Vector3(0f, 0f, zz), p, grosor, default, 0.01f);
                if (!ojival) c.Arco(piedra, new Vector3(cx, y0, zz + grosor * 0.5f), r * 2f - 0.02f, fl, 0.14f, 0.08f, default, 10);
            }

            if (tipo == "recova")
            {
                float ha = al * 0.55f;
                for (int i = 0; i <= vanos; i++) Pilar(Xi(i), ha, 0.42f);
                for (int i = 0; i < vanos; i++) PanoArco(Xi(i), Xi(i + 1), ha - 0.02f, al - 0.3f, z, 0.36f);
                c.Caja(muro, new Vector3(0f, al * 0.5f - 0.15f, -fo * 0.5f + 0.12f), new Vector3(an, al - 0.3f, 0.24f), 0.02f);
                c.Caja(techo, new Vector3(0f, al - 0.18f, 0f), new Vector3(an + 0.2f, 0.36f, fo + 0.1f), 0.05f);
                c.ColisionCaja(new Vector3(0f, al * 0.5f, -fo * 0.5f + 0.12f), new Vector3(an, al, 0.24f));
            }
            else if (tipo == "peristilo")
            {
                for (int i = 0; i <= vanos; i++) { Columna(new Vector3(Xi(i), 0.18f, z), al - 0.68f, 0.19f); }
                c.Caja(piedra, new Vector3(0f, 0.1f, z), new Vector3(an + 0.3f, 0.2f, 0.9f), 0.04f);
                c.Caja(piedra, new Vector3(0f, al - 0.36f, z), new Vector3(an + 0.1f, 0.3f, 0.55f), 0.03f);
                c.Caja(muro, new Vector3(0f, al - 0.1f, z), new Vector3(an + 0.4f, 0.2f, 0.8f), 0.05f);
                for (int i = 0; i <= vanos * 3; i++) using (c.Detalle()) c.Caja(techo, new Vector3(Mathf.Lerp(Xi(0), Xi(vanos), i / (vanos * 3f)), al - 0.36f, z + 0.29f), new Vector3(0.12f, 0.2f, 0.05f), 0.01f);
                c.ColisionCaja(new Vector3(0f, al - 0.25f, z), new Vector3(an, 0.5f, 0.6f));
                c.ColisionCaja(new Vector3(Xi(0), al * 0.5f, z), new Vector3(0.4f, al, 0.4f));
                c.ColisionCaja(new Vector3(Xi(vanos), al * 0.5f, z), new Vector3(0.4f, al, 0.4f));
            }
            else if (tipo == "curva")
            {
                float r = an * 0.5f - 0.25f;
                Vector3 P(float a, float y) => new Vector3(Mathf.Sin(a) * r, y, fo * 0.5f - 0.3f - Mathf.Cos(a) * r);
                var arriba = new Vector3[vanos * 3 + 1]; var bajo = new Vector3[vanos * 3 + 1];
                for (int i = 0; i <= vanos * 3; i++) { float a = -Mathf.PI * 0.5f + Mathf.PI * i / (vanos * 3); arriba[i] = P(a, al - 0.25f); bajo[i] = P(a, 0.11f); }
                var sec = new[] { new Vector2(-0.3f, -0.24f), new Vector2(0.3f, -0.24f), new Vector2(0.36f, 0.24f), new Vector2(-0.36f, 0.24f) };
                c.Barrido(muro, sec, arriba);
                c.Barrido(techo, new[] { new Vector2(-0.4f, -0.11f), new Vector2(0.4f, -0.11f), new Vector2(0.4f, 0.09f), new Vector2(-0.4f, 0.09f) }, bajo);
                for (int i = 0; i <= vanos; i++) Columna(P(-Mathf.PI * 0.5f + Mathf.PI * i / vanos, 0.15f), al - 0.6f, 0.19f);
                c.ColisionCaja(P(0f, al * 0.5f), new Vector3(an * 0.5f, al, 0.4f));
                c.ColisionCaja(P(-Mathf.PI * 0.4f, al * 0.5f), new Vector3(0.5f, al, 1f));
                c.ColisionCaja(P(Mathf.PI * 0.4f, al * 0.5f), new Vector3(0.5f, al, 1f));
            }
            else if (tipo == "doble")
            {
                float h1 = al * 0.52f;
                for (int i = 0; i <= vanos; i++) { c.Caja(piedra, new Vector3(Xi(i), h1 * 0.3f, z), new Vector3(0.36f, h1 * 0.6f, 0.36f), 0.04f); Columna(new Vector3(Xi(i), h1 + 0.1f, z), al - h1 - 0.45f, 0.13f); }
                for (int i = 0; i < vanos; i++) PanoArco(Xi(i), Xi(i + 1), h1 * 0.6f - 0.02f, h1, z, 0.3f);
                c.Caja(piedra, new Vector3(0f, h1 + 0.08f, 0f), new Vector3(an + 0.1f, 0.18f, fo), 0.03f);
                c.Caja(muro, new Vector3(0f, al * 0.5f - 0.1f, -fo * 0.5f + 0.12f), new Vector3(an, al - 0.2f, 0.24f), 0.02f);
                c.Caja(techo, new Vector3(0f, al - 0.2f, 0.05f), new Vector3(an + 0.4f, 0.4f, fo + 0.3f), 0.1f);
                c.Caja(piedra, new Vector3(0f, h1 + 1f, z + 0.02f), new Vector3(an - 0.4f, 0.09f, 0.09f), 0.02f);
                using (c.Detalle())
                    for (int i = 0; i < vanos * 5; i++)
                    {
                        float x = -an * 0.5f + 0.3f + (i + 0.5f) * (an - 0.6f) / (vanos * 5);
                        c.Tubo(piedra, new[] { new Vector3(x, h1 + 0.15f, z + 0.02f), new Vector3(x, h1 + 1f, z + 0.02f) }, 0.04f, 5);
                    }
                c.ColisionCaja(new Vector3(0f, al * 0.5f, -fo * 0.5f + 0.12f), new Vector3(an, al, 0.24f));
                c.ColisionCaja(new Vector3(0f, h1 + 0.08f, 0f), new Vector3(an, 0.2f, fo));
            }
            else if (tipo == "templo")
            {
                float yc = al * 0.68f;
                for (int e = 0; e < 3; e++) c.Caja(techo, new Vector3(0f, 0.09f + e * 0.18f, 0f), new Vector3(an + 0.6f - e * 0.25f, 0.18f, fo + 0.6f - e * 0.25f), 0.03f);
                for (int i = 0; i <= vanos; i++) { Columna(new Vector3(Xi(i), 0.54f, z - 0.1f), yc - 0.54f, 0.22f); Columna(new Vector3(Xi(i), 0.54f, -z + 0.1f), yc - 0.54f, 0.22f); }
                c.Caja(piedra, new Vector3(0f, yc + 0.22f, 0f), new Vector3(an, 0.44f, fo), 0.04f);
                c.Extrusion(muro, new Vector3(0f, yc + 0.43f, 0f), new[] { new Vector2(-an * 0.52f, 0f), new Vector2(an * 0.52f, 0f), new Vector2(0f, al - yc - 0.43f) }, fo + 0.1f);
                c.ColisionCaja(new Vector3(0f, 0.27f, 0f), new Vector3(an, 0.54f, fo));
                c.ColisionCaja(new Vector3(0f, (yc + al) * 0.5f, 0f), new Vector3(an, al - yc, fo));
            }
            else if (tipo == "pareada")
            {
                float ha = al * 0.62f;
                for (int i = 0; i <= vanos; i++)
                {
                    for (int s = -1; s <= 1; s += 2) Columna(new Vector3(Xi(i) + s * 0.19f, 0.5f, z), ha - 0.5f, 0.11f);
                    c.Caja(piedra, new Vector3(Xi(i), 0.26f, z), new Vector3(0.78f, 0.52f, 0.5f), 0.04f);
                    c.Caja(piedra, new Vector3(Xi(i), ha + 0.08f, z), new Vector3(0.76f, 0.18f, 0.46f), 0.03f);
                }
                for (int i = 0; i < vanos; i++) PanoArco(Xi(i), Xi(i + 1), ha + 0.15f, al - 0.2f, z, 0.34f, true);
                c.Caja(piedra, new Vector3(0f, al - 0.1f, z), new Vector3(an + 0.2f, 0.2f, 0.55f), 0.04f);
                for (int i = 0; i <= vanos; i++) c.Esfera(piedra, new Vector3(Xi(i), al + 0.14f, z), new Vector3(0.11f, 0.2f, 0.11f), default, 6);
                c.ColisionCaja(new Vector3(0f, (ha + al) * 0.5f, z), new Vector3(an, al - ha, 0.4f));
                c.ColisionCaja(new Vector3(Xi(0), ha * 0.5f, z), new Vector3(0.7f, ha, 0.5f));
                c.ColisionCaja(new Vector3(Xi(vanos), ha * 0.5f, z), new Vector3(0.7f, ha, 0.5f));
            }
            else if (tipo == "ele")
            {
                float h = al - 0.45f;
                for (int i = 0; i <= vanos; i++) Columna(new Vector3(Xi(i), 0f, z), h, 0.17f);
                float x0 = Xi(0), largo = fo - 0.5f;
                for (int i = 1; i <= 3; i++) Columna(new Vector3(x0, 0f, z - largo * i / 3f), h, 0.17f);
                c.Caja(muro, new Vector3(0f, al - 0.25f, z), new Vector3(an, 0.42f, 0.5f), 0.04f);
                c.Caja(muro, new Vector3(x0, al - 0.25f, -0.25f), new Vector3(0.5f, 0.42f, fo - 0.5f), 0.04f);
                c.Caja(techo, new Vector3(0f, al, z), new Vector3(an + 0.3f, 0.14f, 0.85f), 0.04f);
                c.Caja(techo, new Vector3(x0, al, -0.3f), new Vector3(0.85f, 0.14f, fo - 0.4f), 0.04f);
                c.ColisionCaja(new Vector3(0f, al - 0.2f, z), new Vector3(an, 0.5f, 0.6f));
                c.ColisionCaja(new Vector3(x0, al - 0.2f, 0f), new Vector3(0.6f, 0.5f, fo));
                c.ColisionCaja(new Vector3(x0, h * 0.5f, z), new Vector3(0.4f, h, 0.4f));
            }
            else if (tipo == "tejas")
            {
                float h = al * 0.68f;
                for (int i = 0; i <= vanos; i++)
                {
                    c.Caja(piedra, new Vector3(Xi(i), 0.18f, z), new Vector3(0.34f, 0.36f, 0.34f), 0.05f);
                    c.Caja("madera_oscura", new Vector3(Xi(i), h * 0.5f + 0.15f, z), new Vector3(0.18f, h - 0.3f, 0.18f), 0.03f);
                    c.Caja("madera_oscura", new Vector3(Xi(i), h - 0.08f, z), new Vector3(0.7f, 0.16f, 0.18f), 0.04f);
                }
                c.Caja("madera_oscura", new Vector3(0f, h + 0.08f, z), new Vector3(an, 0.18f, 0.2f), 0.02f);
                c.Caja(muro, new Vector3(0f, al * 0.5f, -fo * 0.5f), new Vector3(an, al, 0.24f), 0.02f);
                float y0 = h + 0.14f, y1 = al - 0.05f, z0 = -fo * 0.5f, z1 = fo * 0.5f + 0.15f;
                c.Extrusion(techo, Vector3.zero, new[] { new Vector2(z0, y1), new Vector2(z1, y0), new Vector2(z1, y0 + 0.1f), new Vector2(z0, y1 + 0.1f) }, an + 0.3f, new Vector3(0f, -90f, 0f), 0.01f);
                using (c.Detalle())
                    for (int i = 0; i < vanos * 6; i++)
                    {
                        float x = -an * 0.5f + (i + 0.5f) * an / (vanos * 6);
                        c.Tubo(techo, new[] { new Vector3(x, y1 + 0.11f, z0), new Vector3(x, y0 + 0.11f, z1 + 0.04f) }, 0.055f, 5);
                    }
                c.ColisionCaja(new Vector3(0f, al * 0.5f, -fo * 0.5f), new Vector3(an, al, 0.24f));
            }
            else if (tipo == "ruina")
            {
                var r = c.Azar(3);
                c.Caja(techo, new Vector3(0f, 0.12f, 0.1f), new Vector3(an + 0.4f, 0.24f, fo), 0.05f);
                for (int i = 0; i <= vanos; i++)
                {
                    bool entera = i < 2;
                    float h = entera ? al - 0.45f - 0.2f : al * r.Azar(0.18f, 0.7f);
                    Columna(new Vector3(Xi(i), 0.22f, 0f), h, 0.24f, entera);
                    if (!entera) c.Roca(piedra, new Vector3(Xi(i), h + 0.12f, 0f), new Vector3(0.2f, 0.16f, 0.2f), i, 0.3f, default, 0.5f, 1);
                }
                c.Caja(piedra, new Vector3((Xi(0) + Xi(1)) * 0.5f, al - 0.23f, 0f), new Vector3(paso + 0.8f, 0.45f, 0.6f), 0.08f, new Vector3(0f, 0f, 0f));
                c.Cilindro(piedra, new Vector3(Xi(vanos - 1) - 0.3f, 0.45f, fo * 0.35f), 0.22f, 1.1f, new Vector3(0f, 20f, 90f), 12);
                for (int i = 0; i < 5; i++) c.Roca(muro, new Vector3(r.Azar(-an * 0.4f, an * 0.45f), 0.3f, r.Azar(-0.4f, 0.6f)), new Vector3(0.25f, 0.18f, 0.22f) * r.Azar(0.7f, 1.3f), 20 + i, 0.3f, default, 0.5f, 1);
                c.ColisionCaja(new Vector3((Xi(0) + Xi(1)) * 0.5f, al * 0.5f, 0f), new Vector3(paso + 0.5f, al, 0.5f));
                c.ColisionCaja(new Vector3(0f, 0.12f, 0.1f), new Vector3(an + 0.4f, 0.24f, fo));
            }
            else // bóveda: galería profunda con dos filas de columnas y cañón arriba
            {
                float h = al - an * 0.32f, rx = an * 0.5f - 0.3f, ry = al - h - 0.25f;
                int largo = vanos;
                for (int i = 0; i <= largo; i++)
                {
                    float zz = -fo * 0.5f + 0.25f + i * (fo - 0.5f) / largo;
                    for (int s = -1; s <= 1; s += 2) Columna(new Vector3(s * rx, 0f, zz), h, 0.18f);
                    var arco = new Vector3[13];
                    for (int k = 0; k <= 12; k++) { float a = Mathf.PI * k / 12; arco[k] = new Vector3(Mathf.Cos(a) * rx, h + Mathf.Sin(a) * ry, zz); }
                    c.Tubo(piedra, arco, 0.12f, 6);
                }
                for (int s = -1; s <= 1; s += 2) c.Caja(muro, new Vector3(s * rx, h + 0.1f, 0f), new Vector3(0.45f, 0.24f, fo), 0.04f);
                var g = new Vector3[2, 13];
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k <= 12; k++) { float a = Mathf.PI * k / 12; g[j, k] = new Vector3(Mathf.Cos(a) * (rx + 0.12f), h + 0.15f + Mathf.Sin(a) * (ry + 0.06f), j == 0 ? -fo * 0.5f : fo * 0.5f); }
                c.Lamina(techo, g, default, default, 0.06f);
                c.ColisionCaja(new Vector3(-rx, h * 0.5f, 0f), new Vector3(0.4f, h, fo));
                c.ColisionCaja(new Vector3(rx, h * 0.5f, 0f), new Vector3(0.4f, h, fo));
                c.ColisionCaja(new Vector3(0f, (h + al) * 0.5f, 0f), new Vector3(an, al - h, fo));
            }
        }
    }
}
