using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Obstáculos antitanque de vigas. E: modelo, viga (i|l|riel|tronco), cantidad.
    [FamiliaMil("erizo_checo", "fortificacion")]
    public sealed class Familia_ErizoCheco : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string modelo = f.S("modelo", "clasico"), viga = f.S("viga", "i"), mat = c.Mat("m1", "oxido");
            float L = f.F("viga_largo", 1.8f);
            var azar = c.Azar(7);
            float ancho = viga == "tronco" ? 0.2f : 0.15f;

            void Viga(Vector3 a, Vector3 b, float e = 1f)
            {
                float w = ancho * 0.5f * e, t = 0.016f * e;
                if (viga == "tronco") { c.Tubo("madera", new[] { a, b }, w * 0.9f, 10); return; }
                Vector2[] p =
                    lod > 0 ? new[] { new Vector2(-w, -w), new Vector2(w, -w), new Vector2(w, w), new Vector2(-w, w) } :
                    viga == "l" ? new[] { new Vector2(-w, -w), new Vector2(w, -w), new Vector2(w, -w + 2 * t), new Vector2(-w + 2 * t, -w + 2 * t), new Vector2(-w + 2 * t, w), new Vector2(-w, w) } :
                    viga == "riel" ? new[] { new Vector2(-w, -w), new Vector2(w, -w), new Vector2(w, -w + t), new Vector2(t, -w + 2 * t), new Vector2(t, w * 0.5f), new Vector2(w * 0.55f, w * 0.6f), new Vector2(w * 0.55f, w), new Vector2(-w * 0.55f, w), new Vector2(-w * 0.55f, w * 0.6f), new Vector2(-t, w * 0.5f), new Vector2(-t, -w + 2 * t), new Vector2(-w, -w + t) } :
                    new[] { new Vector2(-w, -w), new Vector2(w, -w), new Vector2(w, -w + 1.5f * t), new Vector2(t, -w + 1.5f * t), new Vector2(t, w - 1.5f * t), new Vector2(w, w - 1.5f * t), new Vector2(w, w), new Vector2(-w, w), new Vector2(-w, w - 1.5f * t), new Vector2(-t, w - 1.5f * t), new Vector2(-t, -w + 1.5f * t), new Vector2(-w, -w + 1.5f * t) };
                c.Barrido(mat, p, new[] { a, b });
                if (lod == 0)
                    using (c.Fino())
                        for (int i = 0; i < 3; i++)
                        {
                            var q = Vector3.Lerp(a, b, 0.14f + i * 0.09f);
                            c.Esfera("acero_oscuro", q, Vector3.one * (w * 0.55f), default, 6);
                        }
            }

            void Erizo(Vector3 pos, float rumbo, float largo, int patas)
            {
                using (c.Grupo(pos, new Vector3(0f, rumbo, 0f)))
                {
                    float sube = patas == 3 ? 0.577f : 0.5f, plano = Mathf.Sqrt(1f - sube * sube), cy = largo * 0.5f * sube + ancho * 0.45f;
                    var centro = Vector3.up * cy;
                    for (int i = 0; i < patas; i++)
                    {
                        float g = i * (patas == 3 ? 120f : 90f);
                        var d = G.Eje(Vector3.up, g) * new Vector3(0f, sube, plano);
                        // Con cuatro patas, las vigas se cruzan alternando la pendiente.
                        if (patas == 4) { if (i > 1) break; d = G.Eje(Vector3.up, g) * new Vector3(0f, sube, plano); Viga(centro - d * largo * 0.5f, centro + d * largo * 0.5f); d = G.Eje(Vector3.up, g + 180f) * new Vector3(0f, sube, plano); }
                        Viga(centro - d * largo * 0.5f, centro + d * largo * 0.5f);
                    }
                    using (c.Detalle())
                    {
                        if (viga == "tronco")
                        {
                            c.Toro("lona", centro, ancho * 0.85f, 0.028f, new Vector3(12f, 0f, 8f), 14, 6);
                            c.Toro("lona", centro + Vector3.up * 0.07f, ancho * 0.75f, 0.028f, new Vector3(-14f, 0f, -6f), 14, 6);
                            c.Toro("lona", centro - Vector3.up * 0.07f, ancho * 0.75f, 0.028f, new Vector3(5f, 0f, -16f), 14, 6);
                        }
                        else
                        {
                            for (int i = 0; i < 3; i++)
                                c.Caja("acero_oscuro", centro, new Vector3(ancho * 2f, 0.02f, ancho * 1.3f), 0.005f, new Vector3(35f, i * 120f, 0f));
                            c.Esfera("acero_oscuro", centro, Vector3.one * (ancho * 0.55f), default, 8);
                        }
                    }
                }
            }

            void Cadena(Vector3 a, Vector3 b)
            {
                int n = lod == 0 ? 8 : 3;
                var p = new Vector3[n + 1];
                for (int i = 0; i <= n; i++) { float t = i / (float)n; p[i] = Vector3.Lerp(a, b, t) + Vector3.down * (0.18f * 4f * t * (1f - t)); }
                using (c.Detalle()) c.Tubo("acero_oscuro", p, 0.02f, 4);
            }

            if (modelo == "clasico" || modelo == "cuatro") { Erizo(Vector3.zero, f.F("rumbo", 15f), L, modelo == "cuatro" ? 4 : 3); c.ColisionEsfera(new Vector3(0f, L * 0.3f, 0f), L * 0.36f); }
            else if (modelo == "linea")
            {
                int n = f.I("cantidad", 3);
                float paso = L * 1.05f;
                for (int i = 0; i < n; i++) Erizo(new Vector3((i - (n - 1) * 0.5f) * paso, 0f, azar.Azar(-0.15f, 0.15f)), azar.Azar(0f, 120f), L, 3);
                if (f.B("cadena")) for (int i = 0; i < n - 1; i++) Cadena(new Vector3((i - (n - 1) * 0.5f) * paso, L * 0.33f, 0f), new Vector3((i + 1 - (n - 1) * 0.5f) * paso, L * 0.33f, 0f));
                c.ColisionCaja(new Vector3(0f, L * 0.3f, 0f), new Vector3(n * paso, L * 0.6f, L * 0.7f));
            }
            else if (modelo == "grupo")
            {
                Vector3 a = new Vector3(-L * 0.7f, 0f, -L * 0.4f), b = new Vector3(L * 0.7f, 0f, -L * 0.4f), d = new Vector3(0f, 0f, L * 0.75f);
                Erizo(a, 10f, L, 3); Erizo(b, 65f, L, 3); Erizo(d, 40f, L * 1.25f, 3);
                foreach (var p in new[] { a, b, d }) c.ColisionEsfera(p + Vector3.up * L * 0.3f, L * 0.33f);
                Cadena(a + Vector3.up * L * 0.33f, b + Vector3.up * L * 0.33f); Cadena(b + Vector3.up * L * 0.33f, d + Vector3.up * L * 0.4f); Cadena(d + Vector3.up * L * 0.4f, a + Vector3.up * L * 0.33f);
            }
            else if (modelo == "zapata")
            {
                c.Caja("hormigon", new Vector3(0f, 0.14f, 0f), new Vector3(L * 1.05f, 0.28f, L * 1.05f), 0.06f);
                Erizo(new Vector3(0f, 0.24f, 0f), 45f, L, 3);
                using (c.Detalle()) for (int i = 0; i < 4; i++)
                    c.Toro("acero_oscuro", new Vector3((i % 2 * 2 - 1) * L * 0.42f, 0.29f, (i / 2 * 2 - 1) * L * 0.42f), 0.07f, 0.018f, default, 10, 6);
                c.ColisionCaja(new Vector3(0f, 0.14f, 0f), new Vector3(L * 1.05f, 0.28f, L * 1.05f));
                c.ColisionEsfera(new Vector3(0f, 0.25f + L * 0.3f, 0f), L * 0.33f);
            }
            else if (modelo == "caballete")
            {
                // Dos aspas unidas por un larguero.
                int n = f.I("cantidad", 2);
                float largo = L * 1.5f, alto = L * 0.55f;
                for (int i = 0; i < n; i++)
                {
                    float x = -largo * 0.5f + 0.15f + i * (largo - 0.3f) / (n - 1);
                    Viga(new Vector3(x - 0.07f, 0.05f, -alto * 0.75f), new Vector3(x - 0.07f, alto * 1.3f, alto * 0.55f));
                    Viga(new Vector3(x + 0.07f, 0.05f, alto * 0.75f), new Vector3(x + 0.07f, alto * 1.3f, -alto * 0.55f));
                    using (c.Detalle()) c.Caja("acero_oscuro", new Vector3(x, alto * 0.62f, 0f), new Vector3(0.34f, 0.24f, 0.16f), 0.02f);
                }
                Viga(new Vector3(-largo * 0.5f, alto * 0.62f, 0f), new Vector3(largo * 0.5f, alto * 0.62f, 0f), 1.2f);
                c.ColisionCaja(new Vector3(0f, alto * 0.65f, 0f), new Vector3(largo, alto * 1.3f, alto));
            }
            else if (modelo == "belga")
            {
                // Puerta belga: bastidor vertical con puntales traseros sobre patines.
                float a = L * 1.5f, h = L * 1.05f;
                for (int i = 0; i < 5; i++) { float x = -a * 0.5f + i * a / 4f; Viga(new Vector3(x, 0.1f, 0f), new Vector3(x, h * (i % 4 == 0 ? 1f : 1.08f), 0f), 0.65f); }
                Viga(new Vector3(-a * 0.55f, h * 0.45f, 0f), new Vector3(a * 0.55f, h * 0.45f, 0f), 0.65f);
                Viga(new Vector3(-a * 0.55f, h * 0.88f, 0f), new Vector3(a * 0.55f, h * 0.88f, 0f), 0.65f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * a * 0.45f;
                    Viga(new Vector3(x, 0.06f, 0.15f), new Vector3(x, 0.06f, -h * 0.9f), 0.7f);
                    Viga(new Vector3(x, 0.08f, -h * 0.82f), new Vector3(x, h * 0.85f, -0.04f), 0.65f);
                    using (c.Detalle()) c.Cilindro("acero_oscuro", new Vector3(x + s * 0.08f, 0.12f, -h * 0.75f), 0.12f, 0.08f, new Vector3(0f, 0f, 90f), 12);
                }
                c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(a * 1.1f, h, 0.2f));
            }
            else   // hincadas: vigas clavadas en hormigón, inclinadas hacia el enemigo
            {
                int n = f.I("cantidad", 5);
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 0.75f, z = (i % 2) * 0.55f - 0.27f, h = L * azar.Azar(0.72f, 0.82f);
                    c.Tronco("hormigon", new Vector3(x, 0.11f, z), 0.3f, 0.2f, 0.22f, default, 10);
                    Viga(new Vector3(x, 0.12f, z), new Vector3(x + azar.Azar(-0.1f, 0.1f), h, z + h * 0.62f));
                }
                c.ColisionCaja(new Vector3(0f, L * 0.4f, L * 0.25f), new Vector3(n * 0.75f, L * 0.8f, L * 0.8f));
            }
        }
    }
}
