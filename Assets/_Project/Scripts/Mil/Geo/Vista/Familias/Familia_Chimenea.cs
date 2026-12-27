using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Chimeneas. E: perfil (cano|conica|cuadrada|escalonada|octogonal), n, vientos (0,3,4), plataformas, base (zocalo|caldera|codo|torre), remate
    [FamiliaMil("chimenea", "industrial")]
    public sealed class Familia_Chimenea : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string perfil = f.S("perfil", "cano"), baseS = f.S("base", "zocalo"), remate = f.S("remate", "aro");
            int n = f.I("n", 1), vientos = f.I("vientos", 0), plat = f.I("plat", 1), aros = f.I("aros", 3);
            float alto = f.Alto, r = f.F("radio", 0.6f);
            string cuerpo = c.Mat("m1", "ladrillo"), herraje = c.Mat("m2", "acero_oscuro"), pintura = c.Mat("m3", "pintura_roja");
            float y0 = baseS == "caldera" ? alto * 0.2f : baseS == "codo" ? 0.3f : alto * 0.09f;
            float paso = r * 3.2f;
            string obra = remate == "baliza" ? herraje : "hormigon";   // máx. 4 materiales

            if (baseS == "zocalo")
            {
                c.Caja(obra, new Vector3(0f, y0 * 0.5f, 0f), new Vector3(paso * (n - 1) + r * 3.2f, y0, r * 3.2f), 0.08f);
                using (c.Detalle()) c.Caja(herraje, new Vector3(0f, Mathf.Min(y0 * 0.45f, 0.9f), r * 1.6f), new Vector3(r * 0.9f, Mathf.Min(y0 * 0.8f, 1.5f), 0.1f), 0.02f);
            }
            else if (baseS == "caldera")
            {
                float w = paso * n + r * 3f;
                c.Caja(obra, new Vector3(0f, y0 * 0.5f, 0f), new Vector3(w, y0, r * 4.6f), 0.06f);
                c.Caja(herraje, new Vector3(0f, y0 + 0.08f, 0f), new Vector3(w + 0.3f, 0.18f, r * 4.9f), 0.03f);
                using (c.Detalle())
                {
                    for (int i = 0; i < 4; i++) c.Caja(herraje, new Vector3((i - 1.5f) * w * 0.22f, y0 * 0.62f, r * 2.3f), new Vector3(w * 0.12f, y0 * 0.3f, 0.08f), 0.02f);
                    c.Caja(herraje, new Vector3(w * 0.36f, y0 * 0.2f, r * 2.3f), new Vector3(w * 0.13f, y0 * 0.4f, 0.1f), 0.02f);
                }
            }

            float tope = 0f;
            for (int k = 0; k < n; k++)
            {
                float a = alto * (1f - f.F("desnivel", 0f) * k);
                var o = new Vector3((k - (n - 1) * 0.5f) * paso, 0f, 0f);
                float h = a - y0, rt = r;
                if (baseS == "codo")
                {
                    float rc = r * 1.6f;
                    c.Tubo(cuerpo, new[] { o + new Vector3(0f, rc + r + 0.5f, 0f), o + new Vector3(0f, r + 0.5f + rc * 0.3f, -rc * 0.3f), o + new Vector3(0f, r + 0.5f, -rc), o + new Vector3(0f, r + 0.5f, -rc * 2.2f) }, r, 16);
                    c.Caja(herraje, o + new Vector3(0f, r + 0.5f, -rc * 2.2f), new Vector3(r * 2.6f, r * 2.6f, r * 1.4f), 0.1f);
                    c.Caja(obra, o + new Vector3(0f, 0.25f, -rc * 2.2f), new Vector3(r * 3f, 0.5f, r * 1.8f), 0.05f);
                    c.Caja(obra, o + new Vector3(0f, 0.3f, 0f), new Vector3(r * 2.6f, 0.6f, r * 2.6f), 0.06f);
                    y0 = rc + r + 0.5f; h = a - y0;
                    c.Cilindro(cuerpo, o + Vector3.up * (0.5f + y0 * 0.5f), r, y0 - 0.5f, default, 16);
                }
                if (perfil == "cano") c.Cilindro(cuerpo, o + Vector3.up * (y0 + h * 0.5f), r, h, default, 18);
                else if (perfil == "conica") { rt = r * 0.55f; c.Tronco(cuerpo, o + Vector3.up * (y0 + h * 0.5f), r, rt, h, default, 18); }
                else if (perfil == "octogonal") { rt = r * 0.72f; c.Tronco(cuerpo, o + Vector3.up * (y0 + h * 0.5f), r * 1.08f, rt * 1.08f, h, default, 8); }
                else if (perfil == "cuadrada") { rt = r * 0.68f; using (c.Grupo(o + Vector3.up * y0)) using (c.Afinar(0.68f, h)) c.Caja(cuerpo, new Vector3(0f, h * 0.5f, 0f), new Vector3(r * 1.8f, h, r * 1.8f), 0.06f); }
                else
                {
                    float y = y0;
                    for (int i = 0; i < 3; i++)
                    {
                        float ri = r * (1f - 0.27f * i), hi = h * (i == 0 ? 0.44f : i == 1 ? 0.32f : 0.24f);
                        c.Cilindro(cuerpo, o + Vector3.up * (y + hi * 0.5f), ri, hi, default, 18);
                        if (i < 2) c.Tronco(herraje, o + Vector3.up * (y + hi + 0.14f), ri * 1.08f, r * (1f - 0.27f * (i + 1)), 0.32f, default, 18);
                        y += hi; rt = ri;
                    }
                }
                float Radio(float t) => perfil == "escalonada" ? r * (t < 0.44f ? 1f : t < 0.76f ? 0.73f : 0.46f) : Mathf.Lerp(r, rt, t);
                var poli = perfil == "cuadrada";
                void Anillo(string mat, float t, float grueso, float extraR)
                {
                    float rr = Radio(t) + extraR, y = y0 + h * t;
                    if (poli) c.Caja(mat, o + Vector3.up * y, new Vector3(rr * 1.9f, grueso * 2f, rr * 1.9f), 0.02f);
                    else c.Toro(mat, o + Vector3.up * y, rr, grueso, default, perfil == "octogonal" ? 8 : 20, 6);
                }
                using (c.Detalle()) for (int i = 0; i < aros; i++) Anillo(herraje, (i + 0.5f) / (aros + 0.5f), 0.05f, 0.01f);
                for (int i = 0; i < 2; i++) using (c.Detalle()) Anillo(pintura, 0.93f - 0.07f * i, 0.09f, -0.02f);

                for (int p = 0; p < plat; p++)
                {
                    float t = plat == 1 ? 0.78f : 0.4f + 0.45f * p / (plat - 1f);
                    float rr = Radio(t), y = y0 + h * t;
                    c.Cilindro(herraje, o + Vector3.up * y, rr + 0.55f, 0.12f, default, 14);
                    using (c.Detalle())
                    {
                        c.Toro(herraje, o + Vector3.up * (y + 0.9f), rr + 0.52f, 0.04f, default, 16, 5);
                        for (int i = 0; i < 8; i++)
                        {
                            var d = G.Eje(Vector3.up, i * 45f) * Vector3.forward * (rr + 0.52f);
                            c.Tubo(herraje, new[] { o + d + Vector3.up * y, o + d + Vector3.up * (y + 0.9f) }, 0.03f, 5);
                        }
                    }
                }

                float yt = a;
                if (remate == "aro") c.Cilindro(herraje, o + Vector3.up * yt, rt * 1.16f, 0.3f, default, perfil == "octogonal" ? 8 : 18, 0.05f);
                else if (remate == "sombrero")
                {
                    for (int i = 0; i < 3; i++) { var d = G.Eje(Vector3.up, i * 120f) * Vector3.forward * rt * 0.9f; c.Tubo(herraje, new[] { o + d + Vector3.up * (yt - 0.1f), o + d + Vector3.up * (yt + rt) }, 0.05f, 6); }
                    c.Tronco(herraje, o + Vector3.up * (yt + rt + 0.15f), rt * 1.6f, rt * 0.2f, rt * 0.8f, default, 16);
                }
                else if (remate == "corona")
                {
                    c.Tronco(cuerpo, o + Vector3.up * (yt - 0.3f), rt * 1.05f, rt * 1.45f, 0.7f, default, 18);
                    c.Toro(herraje, o + Vector3.up * (yt + 0.08f), rt * 1.3f, rt * 0.17f, default, 20, 6);
                }
                else // baliza
                {
                    c.Cilindro(herraje, o + Vector3.up * yt, rt * 1.1f, 0.16f, default, 16);
                    c.Tubo(herraje, new[] { o + new Vector3(rt * 0.8f, yt, 0f), o + new Vector3(rt * 0.8f, yt + 1.6f, 0f) }, 0.06f, 6);
                    c.Esfera("luz_roja", o + new Vector3(rt * 0.8f, yt + 1.65f, 0f), Vector3.one * 0.14f, default, 8);
                }

                if (vientos > 0)
                {
                    float t = 0.72f, ya = y0 + h * t, rr = Radio(t);
                    using (c.Detalle()) Anillo(herraje, t, 0.09f, 0.03f);
                    for (int i = 0; i < vientos; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 360f / vientos + 45f) * Vector3.forward;
                        var pie = o + d * alto * 0.34f;
                        c.Tubo(herraje, new[] { o + d * rr * 0.95f + Vector3.up * ya, pie }, 0.035f, 5);
                        c.Caja(obra, pie + Vector3.up * 0.15f, new Vector3(0.6f, 0.3f, 0.6f), 0.06f);
                    }
                }
                using (c.Detalle())
                    if (f.B("escalera"))
                    {
                        float h2 = h * 0.8f;
                        for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { o + new Vector3(s * 0.22f, y0, Radio(0f) + 0.14f), o + new Vector3(s * 0.22f, y0 + h2, Radio(0.8f) + 0.1f) }, 0.035f, 5);
                        int m = Mathf.Min(24, Mathf.RoundToInt(h2 / 0.5f));
                        for (int i = 0; i <= m; i++)
                        {
                            float t = i / (float)m * 0.8f, z = Mathf.Lerp(Radio(0f) + 0.14f, Radio(0.8f) + 0.1f, t / 0.8f);
                            c.Tubo(herraje, new[] { o + new Vector3(-0.22f, y0 + h * t, z), o + new Vector3(0.22f, y0 + h * t, z) }, 0.02f, 4);
                            if (i % 6 == 0) c.Caja(herraje, o + new Vector3(0f, y0 + h * t, (z + Radio(t) * 0.9f) * 0.5f), new Vector3(0.48f, 0.05f, z - Radio(t) * 0.9f + 0.04f), 0.008f);
                        }
                    }
                if (k < 3) c.ColisionCapsula(o + Vector3.up * a * 0.5f, r, a);
                tope = a;
            }
            if (n > 1)
                using (c.Detalle())
                    c.Caja(herraje, new Vector3(0f, Mathf.Min(tope, alto) * 0.66f, 0f), new Vector3(paso * (n - 1), 0.16f, 0.16f), 0.03f);
        }
    }
}
