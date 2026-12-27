using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cestos, contenedores y volquetes. E: tipo
    [FamiliaMil("cesto_contenedor", "mobiliario")]
    public sealed class Familia_CestoContenedor : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "poste");
            string cuerpo = c.Mat("m1", "pintura_verde"), herraje = "acero_oscuro";
            float a = f.Ancho, h = f.Alto, z = f.Fondo;
            var azar = c.Azar(3);
            var x90 = new Vector3(0f, 0f, 90f);

            void Rueda(float x, float zz, float r) => c.Cilindro("goma", new Vector3(x, r, zz), r, r * 0.7f, x90, 10);

            if (tipo == "poste")
            {
                c.Cilindro("hormigon", new Vector3(0f, 0.03f, -z * 0.4f), 0.12f, 0.06f, default, 10);
                c.Cilindro(herraje, new Vector3(0f, h * 0.5f, -z * 0.4f), 0.035f, h, default, 8);
                float r = a * 0.5f;
                c.Tronco(cuerpo, new Vector3(0f, h * 0.62f, z * 0.12f), r * 0.75f, r, h * 0.5f, default, 14);
                c.Toro(herraje, new Vector3(0f, h * 0.87f, z * 0.12f), r, 0.022f, default, 16, 6);
                c.Caja(herraje, new Vector3(0f, h * 0.7f, -z * 0.34f), new Vector3(0.14f, 0.1f, 0.1f));
                c.Cupula(herraje, new Vector3(0f, h, -z * 0.4f), 0.05f, 0.05f, default, 8);
            }
            else if (tipo == "malla")
            {
                float r = a * 0.5f;
                c.Cilindro(herraje, new Vector3(0f, 0.04f, 0f), r * 0.75f, 0.08f, default, 14);
                for (int i = 0; i < 14; i++)
                {
                    var d = G.Eje(Vector3.up, i * 360f / 14) * Vector3.forward;
                    c.Tubo(cuerpo, new[] { d * r * 0.7f + Vector3.up * 0.05f, d * r + Vector3.up * h }, 0.012f, 4);
                }
                for (int i = 1; i <= 3; i++) c.Toro(herraje, new Vector3(0f, h * i / 3f, 0f), Mathf.Lerp(r * 0.7f, r, i / 3f), i == 3 ? 0.025f : 0.012f, default, 16, 5);
                using (c.Detalle())
                    for (int i = 0; i < 4; i++)
                        c.Roca("lona", new Vector3(azar.Azar(-0.08f, 0.08f), 0.18f + i * 0.14f, azar.Azar(-0.08f, 0.08f)), Vector3.one * r * 0.55f, i, 0.3f, default, 0.5f, 1);
            }
            else if (tipo == "ruedas2")
            {
                using (c.Afinar(1.25f, h)) c.Caja(cuerpo, new Vector3(0f, 0.08f + (h - 0.2f) * 0.5f, 0f), new Vector3(a * 0.8f, h - 0.2f, z * 0.7f), 0.05f);
                c.Caja(cuerpo, new Vector3(0f, h - 0.08f, 0.02f), new Vector3(a * 1.04f, 0.1f, z * 0.92f), 0.04f, new Vector3(-6f, 0f, 0f));
                c.Tubo(herraje, new[] { new Vector3(-a * 0.4f, h - 0.1f, -z * 0.45f), new Vector3(-a * 0.4f, h - 0.02f, -z * 0.58f), new Vector3(a * 0.4f, h - 0.02f, -z * 0.58f), new Vector3(a * 0.4f, h - 0.1f, -z * 0.45f) }, 0.022f, 6);
                Rueda(-a * 0.4f, -z * 0.34f, 0.12f); Rueda(a * 0.4f, -z * 0.34f, 0.12f);
                using (c.Detalle()) c.Caja("pintura_blanca", new Vector3(0f, h * 0.55f, z * 0.4f), new Vector3(a * 0.4f, h * 0.18f, 0.02f), 0.004f);
            }
            else if (tipo == "ruedas4")
            {
                float base_ = 0.24f, tapa = h * 0.2f;
                using (c.Afinar(1.1f, h)) c.Caja(cuerpo, new Vector3(0f, base_ + (h - tapa - base_) * 0.5f, 0f), new Vector3(a * 0.9f, h - tapa - base_, z * 0.88f), 0.06f);
                var p = new Vector2[9];
                for (int i = 0; i < 9; i++) { float t = i / 8f * Mathf.PI; p[i] = new Vector2(Mathf.Cos(t) * z * 0.52f, Mathf.Sin(t) * tapa); }
                c.Extrusion(herraje, new Vector3(0f, h - tapa - 0.01f, 0f), p, a * 1.02f, new Vector3(0f, 90f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    Rueda(s * a * 0.36f, z * 0.3f, 0.12f); Rueda(s * a * 0.36f, -z * 0.3f, 0.12f);
                    c.Caja(herraje, new Vector3(s * a * 0.36f, 0.24f, 0f), new Vector3(0.1f, 0.08f, z * 0.7f));
                    using (c.Detalle()) c.Cilindro(herraje, new Vector3(s * a * 0.52f, h * 0.55f, 0f), 0.04f, 0.14f, x90, 8);
                }
            }
            else if (tipo == "volquete")
            {
                float l = a * 0.5f, y0 = 0.14f, w = 0.07f;
                var perfil = new[] { new Vector2(-l * 0.6f, 0f), new Vector2(l * 0.6f, 0f), new Vector2(l, h - y0), new Vector2(-l, h - y0) };
                var fondoP = new[] { new Vector2(-l * 0.6f, 0f), new Vector2(l * 0.6f, 0f), new Vector2(l * 0.72f, (h - y0) * 0.35f), new Vector2(-l * 0.72f, (h - y0) * 0.35f) };
                c.Extrusion(cuerpo, new Vector3(0f, y0, 0f), fondoP, z * 0.94f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Extrusion(cuerpo, new Vector3(0f, y0, s * (z * 0.5f - w * 0.5f)), perfil, w);
                    float ang = Mathf.Atan2(l * 0.4f, h - y0) * Mathf.Rad2Deg;
                    c.Caja(cuerpo, new Vector3(s * l * 0.8f, y0 + (h - y0) * 0.5f, 0f), new Vector3(w, (h - y0) * 1.07f, z * 0.94f), 0.02f, new Vector3(0f, 0f, -s * ang));
                    c.Caja(herraje, new Vector3(0f, 0.08f, s * z * 0.3f), new Vector3(a * 0.62f, 0.16f, 0.12f));
                    c.Caja(herraje, new Vector3(0f, h, s * (z * 0.5f - w * 0.5f)), new Vector3(a, 0.08f, 0.11f));
                    using (c.Detalle())
                        for (int k = -1; k <= 1; k += 2) c.Cilindro(herraje, new Vector3(k * l * 0.8f, h * 0.68f, s * (z * 0.5f + 0.05f)), 0.05f, 0.12f, new Vector3(90f, 0f, 0f), 8);
                }
                for (int i = 0; i < 6; i++)
                    c.Roca(i % 2 == 0 ? "ladrillo" : "hormigon", new Vector3(azar.Azar(-l * 0.55f, l * 0.55f), y0 + (h - y0) * 0.5f, azar.Azar(-z * 0.25f, z * 0.25f)), new Vector3(0.34f, 0.32f, 0.28f), i, 0.35f, default, 0.5f, 1);
            }
            else if (tipo == "rolloff")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(herraje, new Vector3(0f, 0.2f, s * z * 0.3f), new Vector3(a, 0.14f, 0.14f));
                    c.Cilindro(herraje, new Vector3(-a * 0.46f, 0.13f, s * z * 0.3f), 0.13f, 0.18f, new Vector3(90f, 0f, 0f), 10);
                }
                c.Caja(cuerpo, new Vector3(0f, 0.26f + (h - 0.26f) * 0.5f, 0f), new Vector3(a * 0.92f, h - 0.26f, z * 0.92f), 0.04f);
                for (int i = 0; i < 6; i++)
                {
                    float x = -a * 0.4f + i * a * 0.16f;
                    c.Caja(cuerpo, new Vector3(x, h * 0.55f, 0f), new Vector3(0.1f, h * 0.85f, z), 0.02f);
                }
                c.Caja(herraje, new Vector3(0f, h, 0f), new Vector3(a * 0.95f, 0.1f, z * 0.98f));
                c.Tubo(herraje, new[] { new Vector3(a * 0.45f, 0.3f, 0f), new Vector3(a * 0.52f, h * 0.9f, 0f), new Vector3(a * 0.5f, h * 1.12f, 0f), new Vector3(a * 0.42f, h * 1.08f, 0f) }, 0.05f, 6);
            }
            else if (tipo == "campana")
            {
                float r = a * 0.5f;
                c.Cilindro("hormigon", new Vector3(0f, 0.05f, 0f), r * 0.85f, 0.1f, default, 14);
                c.Revolucion(cuerpo, new Vector3(0f, 0.08f, 0f), new[] { new Vector2(0f, 0f), new Vector2(r * 0.78f, 0f), new Vector2(r, h * 0.2f), new Vector2(r * 0.98f, h * 0.5f), new Vector2(r * 0.8f, h * 0.72f), new Vector2(r * 0.45f, h * 0.84f), new Vector2(0f, h * 0.87f) }, default, 16);
                c.Toro(herraje, new Vector3(0f, h * 0.93f + 0.04f, 0f), 0.11f, 0.025f, x90, 12, 6);
                c.Cilindro(herraje, new Vector3(0f, h * 0.93f - 0.03f, 0f), 0.13f, 0.1f, default, 10);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Toro(herraje, new Vector3(0f, h * 0.6f, s * r * 0.91f), 0.14f, 0.035f, new Vector3(90f, 0f, 0f), 12, 6);
                        c.Cilindro("goma", new Vector3(0f, h * 0.6f, s * r * 0.86f), 0.13f, 0.1f, new Vector3(90f, 0f, 0f), 12);
                    }
            }
            else if (tipo == "tacho")
            {
                float r = a * 0.45f, hc = h * 0.82f;
                c.Cilindro(cuerpo, new Vector3(0f, hc * 0.5f, 0f), r, hc, default, 16);
                for (int i = 0; i < 3; i++) c.Toro(cuerpo, new Vector3(0f, hc * (0.15f + 0.35f * i), 0f), r, 0.02f, default, 16, 5);
                c.Cilindro(herraje, new Vector3(0f, hc + 0.02f, 0f), r * 1.1f, 0.06f, default, 16);
                c.Cupula(herraje, new Vector3(0f, hc + 0.04f, 0f), r * 1.04f, h * 0.12f, default, 16);
                c.Toro(herraje, new Vector3(0f, hc + h * 0.14f, 0f), 0.07f, 0.015f, x90, 10, 5, 360f);
                using (c.Detalle()) for (int s = -1; s <= 1; s += 2) c.Toro(herraje, new Vector3(s * r, hc * 0.72f, 0f), 0.07f, 0.014f, default, 10, 5);
            }
            else if (tipo == "estacion")
            {
                string[] col = { "pintura_verde", "pintura_azul", "pintura_amarilla" };
                float paso = a / 3f;
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * paso;
                    c.Caja(col[i], new Vector3(x, 0.45f, 0f), new Vector3(paso * 0.8f, 0.8f, z * 0.8f), 0.07f);
                    c.Caja(col[i], new Vector3(x, 0.9f, 0f), new Vector3(paso * 0.86f, 0.12f, z * 0.88f), 0.05f);
                    using (c.Detalle()) c.Caja(herraje, new Vector3(x, 0.72f, z * 0.4f), new Vector3(paso * 0.45f, 0.1f, 0.03f));
                    c.Caja(herraje, new Vector3(x, 0.03f, 0f), new Vector3(paso * 0.6f, 0.06f, z * 0.6f));
                }
                for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { new Vector3(s * a * 0.52f, 0f, -z * 0.45f), new Vector3(s * a * 0.52f, h, -z * 0.45f) }, 0.04f, 8);
                c.Caja(herraje, new Vector3(0f, h, -z * 0.15f), new Vector3(a * 1.14f, 0.07f, z * 1.05f), 0.02f, new Vector3(8f, 0f, 0f));
            }
            else // vaiven: pedestal con tapa abovedada y boca
            {
                c.Caja("hormigon", new Vector3(0f, 0.06f, 0f), new Vector3(a, 0.12f, z), 0.03f);
                c.Caja(cuerpo, new Vector3(0f, h * 0.38f, 0f), new Vector3(a * 0.86f, h * 0.6f, z * 0.86f), 0.04f);
                for (int sx = -1; sx <= 1; sx += 2) for (int sz = -1; sz <= 1; sz += 2)
                    c.Caja(herraje, new Vector3(sx * a * 0.4f, h * 0.73f, sz * z * 0.4f), new Vector3(0.06f, h * 0.16f, 0.06f));
                var p = new Vector2[9];
                for (int i = 0; i < 9; i++) { float t = i / 8f * Mathf.PI; p[i] = new Vector2(Mathf.Cos(t) * a * 0.5f, Mathf.Sin(t) * h * 0.2f); }
                c.Extrusion(cuerpo, new Vector3(0f, h * 0.8f, 0f), p, z * 0.94f);
                using (c.Detalle()) c.Caja("madera", new Vector3(0f, h * 0.4f, z * 0.44f), new Vector3(a * 0.6f, h * 0.45f, 0.03f), 0.006f);
            }
        }
    }
}
