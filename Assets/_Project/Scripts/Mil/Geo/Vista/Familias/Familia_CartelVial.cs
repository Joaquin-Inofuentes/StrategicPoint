using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Señales de tránsito. E: tipo (pare|ceda|velocidad|peligro|flechas|informativo|voladizo|chevron|cruz|mojon)
    [FamiliaMil("cartel_vial", "mobiliario")]
    public sealed class Familia_CartelVial : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "pare");
            float w = f.Ancho, h = f.Alto;
            string fondo = c.Mat("m1", "pintura_roja"), blanco = c.Mat("m2", "pintura_blanca"), poste = c.Mat("m3", "acero"), tinta = "acero_oscuro";
            const float z = 0.07f;

            if (tipo == "pare" || tipo == "ceda" || tipo == "velocidad" || tipo == "peligro")
            {
                float r = w * 0.5f, y = h - r;
                Poste(c, poste, 0f, y, 0.045f);
                int n = tipo == "pare" ? 8 : tipo == "ceda" ? 3 : tipo == "peligro" ? 4 : 24;
                float giro = tipo == "pare" ? 22.5f : -90f;
                if (tipo == "ceda") { r = w / 1.732f; y = h - r * 0.5f; }
                Poligono(c, tipo == "velocidad" ? fondo : blanco, new Vector3(0f, y, z), r, n, giro, 0.04f);
                Poligono(c, tipo == "velocidad" ? blanco : fondo, new Vector3(0f, y, z + 0.022f), r * (tipo == "ceda" ? 0.82f : tipo == "velocidad" ? 0.78f : 0.9f), n, giro, 0.02f);
                if (tipo == "velocidad")
                {
                    Poligono(c, fondo, new Vector3(0f, y - r * 2.05f, z), r * 0.72f, 24, 0f, 0.04f);
                    Poligono(c, blanco, new Vector3(0f, y - r * 2.05f, z + 0.022f), r * 0.55f, 24, 0f, 0.02f);
                    c.Caja(fondo, new Vector3(0f, y - r * 2.05f, z + 0.035f), new Vector3(r * 1.2f, r * 0.14f, 0.02f), 0.004f, new Vector3(0f, 0f, -45f));
                }
                if (tipo == "pare") c.Caja(blanco, new Vector3(0f, y, z + 0.035f), new Vector3(r * 1.3f, r * 0.34f, 0.02f), 0.004f);
                else if (tipo == "ceda") Poligono(c, blanco, new Vector3(0f, y, z + 0.035f), r * 0.45f, 3, -90f, 0.02f);
                else if (tipo == "velocidad")
                {
                    // "60": dos aros y el rabo del 6 (de frente, +x queda a la izquierda).
                    for (int s = -1; s <= 1; s += 2) c.Toro(tinta, new Vector3(s * r * 0.24f, y - r * 0.08f, z + 0.03f), r * 0.18f, r * 0.055f, new Vector3(90f, 0f, 0f), 14, 6);
                    c.Tubo(tinta, new[] { new Vector3(r * 0.42f, y - r * 0.08f, z + 0.03f), new Vector3(r * 0.37f, y + r * 0.2f, z + 0.03f), new Vector3(r * 0.24f, y + r * 0.33f, z + 0.03f), new Vector3(r * 0.1f, y + r * 0.34f, z + 0.03f) }, r * 0.055f, 6);
                }
                else
                {
                    c.Caja(tinta, new Vector3(0f, y + r * 0.12f, z + 0.035f), new Vector3(r * 0.16f, r * 0.55f, 0.02f), 0.004f);
                    c.Cilindro(tinta, new Vector3(0f, y - r * 0.35f, z + 0.035f), r * 0.1f, 0.02f, new Vector3(90f, 0f, 0f), 10);
                    c.Caja(blanco, new Vector3(0f, y - r - 0.22f, z), new Vector3(w * 0.7f, 0.28f, 0.04f), 0.01f);
                }
            }
            else if (tipo == "flechas")
            {
                Poste(c, poste, 0f, h, 0.06f);
                float l = w * 0.5f;
                var fl = new[] { new Vector2(-0.1f, -0.18f), new Vector2(l - 0.25f, -0.18f), new Vector2(l, 0f), new Vector2(l - 0.25f, 0.18f), new Vector2(-0.1f, 0.18f) };
                float[] rumbos = { 0f, 180f, 35f, 270f };
                for (int i = 0; i < 4; i++)
                    using (c.Grupo(new Vector3(0f, h - 0.25f - i * 0.42f, 0f), new Vector3(0f, rumbos[i], 0f)))
                    {
                        string mat = i % 2 == 0 ? fondo : blanco;
                        c.Extrusion(mat, Vector3.zero, fl, 0.05f, default, 0.008f);
                        c.Caja(i % 2 == 0 ? blanco : tinta, new Vector3(l * 0.42f, 0f, 0f), new Vector3(l * 0.55f, 0.08f, 0.07f), 0.005f);
                    }
                c.Esfera(tinta, new Vector3(0f, h + 0.05f, 0f), Vector3.one * 0.09f, default, 10);
            }
            else if (tipo == "informativo")
            {
                float alto = h * 0.45f;
                for (int s = -1; s <= 1; s += 2) Poste(c, poste, s * w * 0.32f, h - 0.1f, 0.07f);
                Panel(c, fondo, blanco, new Vector3(0f, h - alto * 0.5f, 0.1f), w, alto);
            }
            else if (tipo == "voladizo")
            {
                float x0 = -w * 0.5f;
                Poste(c, poste, x0, h, 0.17f);
                for (int k = 0; k < 2; k++) c.Tubo(poste, new[] { new Vector3(x0, h - 0.15f - k * 0.8f, 0f), new Vector3(w * 0.48f, h - 0.15f - k * 0.8f, 0f) }, 0.07f, 8);
                Panel(c, fondo, blanco, new Vector3(w * 0.17f, h - 0.55f, 0.11f), w * 0.62f, 1.6f);
            }
            else if (tipo == "chevron")
            {
                for (int s = -1; s <= 1; s += 2) Poste(c, poste, s * w * 0.38f, h - 0.2f, 0.05f);
                float alto = h * 0.5f, y = h - alto * 0.5f;
                c.Caja(fondo, new Vector3(0f, y, 0.07f), new Vector3(w, alto, 0.05f), 0.015f);
                float a = alto * 0.42f, e = alto * 0.35f;
                var v = new[] { new Vector2(-a * 0.5f, -a), new Vector2(-a * 0.5f + e, -a), new Vector2(a * 0.5f + e * 0.5f, 0f), new Vector2(-a * 0.5f + e, a), new Vector2(-a * 0.5f, a), new Vector2(a * 0.5f - e * 0.5f, 0f) };
                for (int i = -1; i <= 1; i++) c.Extrusion(blanco, new Vector3(i * w * 0.3f, y, 0.1f), v, 0.025f, default, 0.004f);
            }
            else if (tipo == "cruz")
            {
                Poste(c, poste, 0f, h - 0.2f, 0.08f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(blanco, new Vector3(0f, h - 0.55f, 0.1f + s * 0.02f), new Vector3(w, 0.2f, 0.04f), 0.01f, new Vector3(0f, 0f, s * 35f));
                    c.Caja(tinta, new Vector3(s * 0.3f, h - 1.45f, 0.14f), new Vector3(0.34f, 0.34f, 0.12f), 0.06f);
                    c.Cilindro(fondo, new Vector3(s * 0.3f, h - 1.45f, 0.21f), 0.12f, 0.05f, new Vector3(90f, 0f, 0f), 12);
                }
                c.Caja(tinta, new Vector3(0f, h - 1.45f, 0.08f), new Vector3(0.7f, 0.09f, 0.07f), 0.01f);
            }
            else
            {
                var p = new Vector2[11];
                p[0] = new Vector2(-w * 0.5f, 0f); p[1] = new Vector2(w * 0.5f, 0f);
                for (int i = 0; i <= 8; i++) { float a = Mathf.PI * i / 8f; p[i + 2] = new Vector2(Mathf.Cos(a) * w * 0.5f, h - w * 0.5f + Mathf.Sin(a) * w * 0.5f); }
                c.Extrusion(blanco, Vector3.zero, p, w * 0.5f, default, 0.02f);
                c.Caja(fondo, new Vector3(0f, h * 0.62f, 0f), new Vector3(w + 0.02f, h * 0.18f, w * 0.52f), 0.008f);
                c.Caja(tinta, new Vector3(0f, h * 0.35f, w * 0.26f), new Vector3(w * 0.6f, h * 0.14f, 0.025f), 0.004f);
                c.Caja("hormigon", new Vector3(0f, 0.05f, 0f), new Vector3(w * 1.4f, 0.1f, w * 0.9f), 0.02f);
            }
        }

        static void Poste(ConstructorGeo c, string m, float x, float h, float r)
        {
            c.Cilindro(m, new Vector3(x, 0.05f, 0f), r * 2.5f, 0.1f, default, 10, 0.015f);
            c.Cilindro(m, new Vector3(x, h * 0.5f, 0f), r, h, default, 10);
            c.ColisionCapsula(new Vector3(x, h * 0.5f, 0f), r * 1.6f, h);
        }

        static void Poligono(ConstructorGeo c, string m, Vector3 p, float r, int n, float giro, float esp)
        {
            var v = new Vector2[n];
            for (int i = 0; i < n; i++) { float a = (giro + i * 360f / n) * Mathf.Deg2Rad; v[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r); }
            c.Extrusion(m, p, v, esp, default, 0.004f);
        }

        static void Panel(ConstructorGeo c, string fondo, string blanco, Vector3 p, float w, float h)
        {
            c.Caja(blanco, p, new Vector3(w, h, 0.07f), 0.02f);
            c.Caja(fondo, p + Vector3.forward * 0.03f, new Vector3(w - 0.14f, h - 0.14f, 0.04f), 0.008f);
            for (int i = 0; i < 2; i++) c.Caja(blanco, p + new Vector3(-w * 0.08f, h * (0.18f - 0.34f * i), 0.055f), new Vector3(w * (0.62f - 0.18f * i), h * 0.14f, 0.02f), 0.004f);
            var fl = new[] { new Vector2(-0.07f, -0.2f), new Vector2(0.07f, -0.2f), new Vector2(0.07f, 0.02f), new Vector2(0.18f, 0.02f), new Vector2(0f, 0.25f), new Vector2(-0.18f, 0.02f), new Vector2(-0.07f, 0.02f) };
            c.Extrusion(blanco, p + new Vector3(w * 0.37f, 0f, 0.055f), fl, 0.02f, default, 0.003f);
        }
    }
}
