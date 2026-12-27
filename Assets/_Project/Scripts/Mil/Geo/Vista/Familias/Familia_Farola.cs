using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Alumbrado público. E: tipo (brazo|doble|farol|cisne|globos|reflectores|baliza|madera|led|solar)
    [FamiliaMil("farola", "mobiliario")]
    public sealed class Familia_Farola : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "brazo");
            float w = f.Ancho, h = f.Alto;
            string m = c.Mat("m1", "acero_oscuro"), luz = c.Mat("m2", "luz_ambar");
            float rp = Mathf.Clamp(h * 0.015f, 0.05f, 0.14f);

            if (tipo != "baliza" && tipo != "madera" && tipo != "reflectores")
            {
                c.Cilindro("hormigon", new Vector3(0f, 0.08f, 0f), rp * 2.8f, 0.16f, default, 12, 0.03f);
                c.Cilindro(m, new Vector3(0f, 0.4f, 0f), rp * 1.7f, 0.55f, default, 12, 0.03f);
            }
            if (tipo == "brazo")
            {
                c.Tronco(m, new Vector3(0f, h * 0.5f, 0f), rp, rp * 0.65f, h, default, 10);
                c.Tubo(m, new[] { new Vector3(0f, h - 0.1f, 0f), new Vector3(w * 0.45f, h + 0.15f, 0f), new Vector3(w * 0.75f, h + 0.15f, 0f) }, rp * 0.55f, 8);
                Cabeza(c, m, luz, new Vector3(w * 0.85f, h + 0.13f, 0f), 0.6f);
            }
            else if (tipo == "doble")
            {
                c.Tronco(m, new Vector3(0f, h * 0.5f, 0f), rp, rp * 0.7f, h, default, 10);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo(m, new[] { new Vector3(0f, h - 0.5f, 0f), new Vector3(s * w * 0.2f, h, 0f), new Vector3(s * w * 0.42f, h + 0.05f, 0f) }, rp * 0.5f, 8);
                    Cabeza(c, m, luz, new Vector3(s * w * 0.45f, h + 0.02f, 0f), 0.65f);
                }
                c.Esfera(m, new Vector3(0f, h, 0f), Vector3.one * rp, default, 8);
            }
            else if (tipo == "farol")
            {
                c.Revolucion(m, Vector3.zero, new[] { new Vector2(0f, 0.6f), new Vector2(rp * 1.6f, 0.62f), new Vector2(rp, 0.9f), new Vector2(rp * 0.7f, h - 0.7f), new Vector2(rp * 1.3f, h - 0.6f), new Vector2(0f, h - 0.55f) }, default, 12);
                c.Tubo(m, new[] { new Vector3(-0.35f, h - 0.9f, 0f), new Vector3(0.35f, h - 0.9f, 0f) }, 0.025f, 6);
                c.Tronco(luz, new Vector3(0f, h - 0.36f, 0f), 0.14f, 0.24f, 0.46f, new Vector3(0f, 45f, 0f), 4);
                for (int i = 0; i < 4; i++) { var d = G.Eje(Vector3.up, i * 90f) * Vector3.forward; c.Tubo(m, new[] { d * 0.145f + Vector3.up * (h - 0.6f), d * 0.248f + Vector3.up * (h - 0.13f) }, 0.018f, 5); }
                c.Tronco(m, new Vector3(0f, h - 0.02f, 0f), 0.34f, 0.04f, 0.24f, new Vector3(0f, 45f, 0f), 4);
                c.Esfera(m, new Vector3(0f, h + 0.14f, 0f), Vector3.one * 0.06f, default, 8);
            }
            else if (tipo == "cisne")
            {
                var cam = new Vector3[13];
                cam[0] = Vector3.zero;
                float r = w * 0.45f;
                for (int i = 0; i <= 11; i++) { float a = Mathf.PI * i / 11f; cam[i + 1] = new Vector3(r - Mathf.Cos(a) * r, h - r + Mathf.Sin(a) * r, 0f); }
                c.Tubo(m, cam, rp, 10, rp * 0.45f);
                var p = cam[12];
                c.Tubo(m, new[] { p, p + Vector3.down * 0.3f }, rp * 0.45f, 8);
                c.Cupula(m, p + Vector3.down * 0.55f, 0.36f, 0.3f, default, 14);
                c.Esfera(luz, p + Vector3.down * 0.57f, new Vector3(0.2f, 0.14f, 0.2f), default, 10);
                c.Toro(m, new Vector3(0f, h * 0.45f, 0f), rp * 1.2f, 0.03f, default, 12, 6);
            }
            else if (tipo == "globos")
            {
                c.Tronco(m, new Vector3(0f, (h - 0.3f) * 0.5f, 0f), rp, rp * 0.7f, h - 0.3f, default, 10);
                for (int i = 0; i < 2; i++)
                {
                    float s = i * 2 - 1;
                    var fin = new Vector3(s * w * 0.36f, h - 0.55f, 0f);
                    c.Tubo(m, new[] { new Vector3(0f, h - 1.1f, 0f), new Vector3(s * w * 0.3f, h - 0.95f, 0f), fin }, 0.035f, 8);
                    c.Esfera(luz, fin + Vector3.up * 0.19f, Vector3.one * 0.21f, default, 12);
                    c.Cilindro(m, fin, 0.09f, 0.1f, default, 10);
                }
                c.Esfera(luz, new Vector3(0f, h, 0f), Vector3.one * 0.3f, default, 14);
                c.Cilindro(m, new Vector3(0f, h - 0.3f, 0f), 0.13f, 0.14f, default, 10);
            }
            else if (tipo == "reflectores")
            {
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, 45f + i * 90f) * Vector3.forward;
                    var d2 = G.Eje(Vector3.up, 135f + i * 90f) * Vector3.forward;
                    c.Cilindro("hormigon", d * 0.9f + Vector3.up * 0.1f, 0.22f, 0.2f, default, 8, 0f);
                    c.Tubo(m, new[] { d * 0.9f, d * 0.35f + Vector3.up * h }, 0.06f, 5);
                    for (int k = 0; k < 2; k++)
                    {
                        float t0 = k / 2f, t1 = (k + 1) / 2f;
                        c.Tubo(m, new[] { d * Mathf.Lerp(0.9f, 0.35f, t0) + Vector3.up * (h * t0 + 0.1f), d2 * Mathf.Lerp(0.9f, 0.35f, t1) + Vector3.up * h * t1 }, 0.025f, 4);
                    }
                }
                c.Caja(m, new Vector3(0f, h + 0.05f, 0f), new Vector3(w, 0.1f, 0.9f), 0.02f);
                for (int i = 0; i < 4; i++)
                {
                    float x = (-0.375f + i * 0.25f) * w;
                    c.Caja(m, new Vector3(x, h + 0.35f, 0.3f), new Vector3(w * 0.2f, 0.45f, 0.25f), 0f, new Vector3(20f, 0f, 0f));
                    c.Caja(luz, new Vector3(x, h + 0.3f, 0.43f), new Vector3(w * 0.16f, 0.34f, 0.05f), 0.01f, new Vector3(20f, 0f, 0f));
                }
                c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(1.3f, h, 1.3f));
                return;
            }
            else if (tipo == "baliza")
            {
                c.Cilindro(m, new Vector3(0f, h * 0.36f, 0f), w * 0.4f, h * 0.72f, default, 16, 0.03f);
                c.Cilindro(luz, new Vector3(0f, h * 0.8f, 0f), w * 0.33f, h * 0.18f, default, 16);
                for (int i = 0; i < 6; i++) { var d = G.Eje(Vector3.up, i * 60f) * Vector3.forward * w * 0.36f; c.Cilindro(m, d + Vector3.up * h * 0.8f, 0.014f, h * 0.2f, default, 5); }
                c.Cupula(m, new Vector3(0f, h * 0.88f, 0f), w * 0.5f, h * 0.14f, default, 16);
                c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), w * 0.4f, h);
                return;
            }
            else if (tipo == "madera")
            {
                c.Tronco("madera", new Vector3(0f, h * 0.5f, 0f), 0.17f, 0.11f, h, default, 10);
                c.Caja("madera", new Vector3(0f, h - 0.3f, 0f), new Vector3(0.12f, 0.12f, 1.6f), 0.02f);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(m, new Vector3(0f, h - 0.17f, s * 0.7f), 0.05f, 0.18f, default, 8);
                c.Cilindro(m, new Vector3(-0.3f, h * 0.68f, 0f), 0.25f, 0.6f, default, 12, 0.05f);
                c.Tubo(m, new[] { new Vector3(0f, h * 0.84f, 0f), new Vector3(w * 0.8f, h * 0.84f, 0f) }, 0.035f, 8);
                c.Tubo(m, new[] { new Vector3(0f, h * 0.75f, 0f), new Vector3(w * 0.55f, h * 0.84f, 0f) }, 0.022f, 6);
                c.Cupula(m, new Vector3(w * 0.8f, h * 0.84f - 0.18f, 0f), 0.24f, 0.2f, default, 12);
                c.Esfera(luz, new Vector3(w * 0.8f, h * 0.84f - 0.2f, 0f), Vector3.one * 0.11f, default, 8);
                c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), 0.17f, h);
                return;
            }
            else if (tipo == "led")
            {
                c.Caja(m, new Vector3(0f, h * 0.5f, 0f), new Vector3(rp * 2f, h, rp * 3f), 0.03f);
                c.Caja(m, new Vector3(w * 0.5f, h - 0.04f, 0f), new Vector3(w, 0.09f, 0.3f), 0.03f);
                c.Caja(luz, new Vector3(w * 0.62f, h - 0.095f, 0f), new Vector3(w * 0.65f, 0.03f, 0.2f), 0.005f);
                c.Caja(luz, new Vector3(rp + 0.005f, h * 0.55f, 0f), new Vector3(0.02f, h * 0.35f, 0.05f), 0.004f);
            }
            else
            {
                c.Tronco(m, new Vector3(0f, h * 0.5f, 0f), rp, rp * 0.7f, h, default, 10);
                c.Caja(m, new Vector3(0f, h + 0.1f, 0f), new Vector3(w, 0.08f, w * 0.65f), 0.015f, new Vector3(28f, 0f, 0f));
                for (int i = -1; i <= 1; i++) c.Caja("vidrio", new Vector3(i * w * 0.32f, h + 0.14f, 0.02f), new Vector3(w * 0.29f, 0.04f, w * 0.57f), 0.005f, new Vector3(28f, 0f, 0f));
                c.Tubo(m, new[] { new Vector3(0f, h * 0.8f, 0f), new Vector3(0f, h * 0.8f, 0.55f) }, 0.04f, 8);
                Cabeza(c, m, luz, new Vector3(0f, h * 0.8f, 0.65f), 0.45f);
                c.Caja(m, new Vector3(0f, h * 0.55f, -rp), new Vector3(0.3f, 0.5f, 0.22f), 0.04f);
            }
            c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), rp * 1.5f, h);
        }

        static void Cabeza(ConstructorGeo c, string m, string luz, Vector3 p, float largo)
        {
            c.CajaRedonda(m, p, new Vector3(largo, largo * 0.3f, largo * 0.5f), largo * 0.12f);
            c.Caja(luz, p + Vector3.down * largo * 0.16f, new Vector3(largo * 0.65f, 0.05f, largo * 0.34f), 0.01f);
        }
    }
}
