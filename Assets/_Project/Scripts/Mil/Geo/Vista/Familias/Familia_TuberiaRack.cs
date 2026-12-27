using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Parral de tuberias (corre en X). E: forma (recta|ele|puente|lira|sube|baja|te), porticos, niveles, tubos, portico (marco|te|a), valvulas
    [FamiliaMil("tuberia_rack", "industrial")]
    public sealed class Familia_TuberiaRack : IFamiliaGeo
    {
        // Camino con codos redondeados y bridas en las puntas.
        static void Cano(ConstructorGeo c, string mat, string brida, float radio, params Vector3[] v)
        {
            var p = new List<Vector3> { v[0] };
            for (int i = 1; i < v.Length - 1; i++)
            {
                var a = (v[i - 1] - v[i]).normalized; var b = (v[i + 1] - v[i]).normalized;
                float d = Mathf.Min(radio * 3f, (v[i - 1] - v[i]).magnitude * 0.45f, (v[i + 1] - v[i]).magnitude * 0.45f);
                Vector3 s = v[i] + a * d, e = v[i] + b * d;
                for (int k = 0; k <= 4; k++) { float t = k / 4f; p.Add(Vector3.Lerp(Vector3.Lerp(s, v[i], t), Vector3.Lerp(v[i], e, t), t)); }
            }
            p.Add(v[v.Length - 1]);
            c.Tubo(mat, p.ToArray(), radio, 10);
            using (c.Detalle())
                for (int i = 0; i < 2; i++)
                {
                    int q = i == 0 ? 0 : p.Count - 1;
                    var dir = (p[q] - p[i == 0 ? 1 : q - 1]).normalized;
                    c.Tubo(brida, new[] { p[q] - dir * 0.1f, p[q] + dir * 0.02f }, radio * 1.35f, 10);
                }
        }

        string zapata;

        void Portico(ConstructorGeo c, string tipo, string mat, Vector3 pos, float giro, float ancho, float[] ys)
        {
            using (c.Grupo(pos, new Vector3(0f, giro, 0f)))
            {
                float top = ys[ys.Length - 1];
                if (tipo == "te")
                {
                    c.Caja(mat, new Vector3(0f, top * 0.5f, 0f), new Vector3(0.28f, top, 0.28f), 0.03f);
                    c.Caja(zapata, new Vector3(0f, 0.15f, 0f), new Vector3(0.7f, 0.3f, 0.7f), 0.05f);
                }
                else
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float z = s * ancho * 0.5f, zp = tipo == "a" ? z * 2f : z;
                        c.Tubo(mat, new[] { new Vector3(0f, 0.1f, zp), new Vector3(0f, top, z) }, 0.11f, 8);
                        c.Caja(zapata, new Vector3(0f, 0.14f, zp), new Vector3(0.48f, 0.28f, 0.48f), 0.05f);
                        if (c.Lod == 0 && c.Colisiones.Count < 3) c.ColisionCaja(pos + G.Euler(new Vector3(0f, giro, 0f)) * new Vector3(0f, top * 0.5f, z), new Vector3(0.3f, top, 0.3f));
                    }
                foreach (var y in ys)
                {
                    c.Caja(mat, new Vector3(0f, y, 0f), new Vector3(0.2f, 0.18f, ancho + 0.25f), 0.025f);
                    if (tipo == "te") using (c.Detalle()) for (int s = -1; s <= 1; s += 2) c.Tubo(mat, new[] { new Vector3(0f, y - 0.6f, 0f), new Vector3(0f, y, s * ancho * 0.42f) }, 0.05f, 6);
                }
                if (tipo == "marco") using (c.Detalle()) c.Tubo(mat, new[] { new Vector3(0f, 0.4f, -ancho * 0.5f), new Vector3(0f, ys[0] - 0.1f, ancho * 0.5f) }, 0.05f, 6);
            }
        }

        static void Valvula(ConstructorGeo c, string cuerpo, string volante, Vector3 p, float r)
        {
            c.Esfera(cuerpo, p, Vector3.one * r * 1.65f, default, 10);
            using (c.Detalle())
            {
                for (int s = -1; s <= 1; s += 2) c.Cilindro(cuerpo, p + new Vector3(s * r * 1.6f, 0f, 0f), r * 1.4f, 0.09f, new Vector3(0f, 0f, 90f), 10);
                c.Cilindro(cuerpo, p + Vector3.up * (r + 0.22f), 0.035f, 0.44f, default, 6);
                c.Toro(volante, p + Vector3.up * (r + 0.43f), 0.2f, 0.028f, default, 14, 5);
                c.Caja(volante, p + Vector3.up * (r + 0.43f), new Vector3(0.4f, 0.03f, 0.04f), 0.006f);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "recta"), tipo = f.S("portico", "marco");
            int porticos = f.I("porticos", 3), niveles = f.I("niveles", 1), tubos = f.I("tubos", 3), valv = f.I("valvulas", 1);
            string hierro = c.Mat("m1", "acero_oscuro"), cA = c.Mat("m2", "metal_claro"), cB = c.Mat("m3", "oxido");
            float largo = f.Ancho, alto = f.F("h", 2.6f), ancho = f.F("trocha", 1.6f);
            zapata = valv > 0 || f.B("bajante") ? hierro : "hormigon";   // máx. 4 materiales
            var ys = new float[niveles];
            for (int i = 0; i < niveles; i++) ys[i] = alto + i * 1f;

            for (int i = 0; i < porticos; i++)
            {
                float x = -largo * 0.5f + 0.5f + (largo - 1f) * (porticos == 1 ? 0.5f : i / (porticos - 1f));
                if (forma == "puente" && i > 0 && i < porticos - 1) continue;
                Portico(c, tipo, hierro, new Vector3(x, 0f, 0f), 0f, ancho, ys);
            }
            if (forma == "puente")
            {
                float y = ys[niveles - 1] + 1.1f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * ancho * 0.5f;
                    foreach (var yy in new[] { ys[0], y }) c.Caja(hierro, new Vector3(0f, yy, z), new Vector3(largo - 0.9f, 0.14f, 0.12f), 0.02f);
                    for (int i = 0; i <= 8; i++)
                    {
                        float x = -largo * 0.5f + 0.5f + (largo - 1f) * i / 8f;
                        c.Tubo(hierro, new[] { new Vector3(x, ys[0], z), new Vector3(x, y, z) }, 0.05f, 6);
                        if (i < 8) c.Tubo(hierro, new[] { new Vector3(x, i % 2 == 0 ? ys[0] : y, z), new Vector3(x + (largo - 1f) / 8f, i % 2 == 0 ? y : ys[0], z) }, 0.04f, 5);
                    }
                }
            }
            if (forma == "ele" || forma == "te")
                for (int i = 1; i <= 2; i++) Portico(c, tipo, hierro, new Vector3(forma == "ele" ? largo * 0.5f - 0.5f : 0f, 0f, -ancho - i * largo * 0.2f), 90f, ancho, ys);

            float x0 = -largo * 0.5f, x1 = largo * 0.5f;
            for (int n = 0; n < niveles; n++)
                for (int t = 0; t < tubos; t++)
                {
                    float r = t % 3 == 0 ? 0.17f : t % 3 == 1 ? 0.11f : 0.08f;
                    float z = tubos == 1 ? 0f : Mathf.Lerp(ancho * 0.42f, -ancho * 0.42f, t / (tubos - 1f));
                    float y = ys[n] + 0.08f + r;
                    string mat = (t + n) % 2 == 0 ? cA : cB;
                    if (forma == "ele")
                    {
                        float xc = largo * 0.5f - 0.5f - z, fin = -ancho - largo * 0.4f - 0.4f;
                        Cano(c, mat, hierro, r, new Vector3(x0, y, z), new Vector3(xc, y, z), new Vector3(xc, y, fin));
                    }
                    else if (forma == "lira")
                    {
                        float a = largo * 0.14f + z * 0.5f, s = f.F("lira", 1.6f);
                        Cano(c, mat, hierro, r, new Vector3(x0, y, z), new Vector3(-a, y, z), new Vector3(-a, y + s, z), new Vector3(a, y + s, z), new Vector3(a, y, z), new Vector3(x1, y, z));
                    }
                    else if (forma == "sube")
                    {
                        float xs = x0 + t * 0.35f + (niveles - 1 - n) * (tubos * 0.35f + 0.1f);   // cada nivel sube por su lugar
                        Cano(c, mat, hierro, r, new Vector3(xs, 0f, z), new Vector3(xs, y, z), new Vector3(x1, y, z));
                    }
                    else if (forma == "baja")
                    {
                        float a = x1 - 0.3f - t * 0.3f;
                        Cano(c, mat, hierro, r, new Vector3(x0 + t * 0.3f, 0f, z), new Vector3(x0 + t * 0.3f, y, z), new Vector3(a, y, z), new Vector3(a, 0f, z));
                    }
                    else Cano(c, mat, hierro, r, new Vector3(x0, y, z), new Vector3(x1, y, z));
                    if (forma == "te" && n == 0)
                    {
                        float xb = z * 0.6f;
                        Cano(c, mat, hierro, r * 0.9f, new Vector3(xb, y, z), new Vector3(xb, y + 0.55f, z), new Vector3(xb, y + 0.55f, -ancho - largo * 0.4f - 0.4f));
                    }
                }
            for (int v = 0; v < valv; v++)
            {
                float r = 0.17f, x = largo * (valv == 1 ? -0.3f : -0.36f + 0.72f * v / (valv - 1f));
                Valvula(c, hierro, c.Mat("m4", "pintura_roja"), new Vector3(x, ys[niveles - 1] + 0.08f + r, tubos == 1 ? 0f : ancho * 0.42f), r);
            }
            if (f.B("bajante"))
            {
                float z = ancho * 0.5f + 0.45f, x = largo * 0.12f, y = ys[0] + 0.25f;
                Cano(c, cB, hierro, 0.11f, new Vector3(x, y, ancho * 0.42f), new Vector3(x, y, z), new Vector3(x, 0.7f, z), new Vector3(x + 1f, 0.7f, z), new Vector3(x + 1f, 0f, z));
                Valvula(c, hierro, c.Mat("m4", "pintura_roja"), new Vector3(x + 0.5f, 0.7f, z), 0.11f);
            }
            if (c.Colisiones.Count == 0) c.ColisionCaja(new Vector3(0f, alto * 0.5f, 0f), new Vector3(0.35f, alto, 0.35f));
        }
    }
}
