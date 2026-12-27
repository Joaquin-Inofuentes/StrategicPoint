using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Pórticos grúa y monorrieles. E: tipo (portico|semiportico|nave|monorriel|taller|contenedores|muelle|reticulado|voladizos|curvo)
    [FamiliaMil("puente_grua", "industrial")]
    public sealed class Familia_PuenteGrua : IFamiliaGeo
    {
        ConstructorGeo c;
        string pint, herraje, peso;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        void Viga(string m, Vector3 a, Vector3 b, float w, float h)
        {
            var p = new[] { new Vector2(-w / 2, -h / 2), new Vector2(w / 2, -h / 2), new Vector2(w / 2, -h * 0.32f), new Vector2(w * 0.12f, -h * 0.32f), new Vector2(w * 0.12f, h * 0.32f), new Vector2(w / 2, h * 0.32f),
                new Vector2(w / 2, h / 2), new Vector2(-w / 2, h / 2), new Vector2(-w / 2, h * 0.32f), new Vector2(-w * 0.12f, h * 0.32f), new Vector2(-w * 0.12f, -h * 0.32f), new Vector2(-w / 2, -h * 0.32f) };
            c.Barrido(m, p, new[] { a, b });
        }

        // Carro bajo la viga (y = cara inferior) con cable y gancho.
        void Carro(Vector3 p, float bajada, float tam = 1f)
        {
            c.Caja(herraje, p + V(0f, -0.2f * tam, 0f), V(1f, 0.4f, 0.8f) * tam, 0.08f);
            c.Cilindro(pint, p + V(0f, -0.5f * tam, 0f), 0.22f * tam, 0.7f * tam, V(90f, 0f, 0f), 12);
            var g = p + V(0f, -bajada, 0f);
            c.Tubo(herraje, new[] { p + V(0f, -0.6f * tam, 0f), g }, 0.03f, 4);
            c.Caja(pint, g, V(0.3f, 0.36f, 0.22f) * tam, 0.07f);
            c.Toro(herraje, g + V(0f, -0.32f * tam, 0f), 0.15f * tam, 0.045f * tam, V(90f, 0f, 0f), 12, 5, 290f);
        }

        void Boje(Vector3 p, float largo, float r = 0.3f)
        {
            c.Caja(pint, p + V(0f, r * 1.7f, 0f), V(0.5f, r * 1.4f, largo), 0.08f);
            for (int s = -1; s <= 1; s += 2) c.Cilindro(herraje, p + V(0f, r, s * (largo * 0.5f - r)), r, 0.3f, V(0f, 0f, 90f), 14, 0.05f);
        }

        void Riel(float x, float largo) => Viga(herraje, V(x, 0.06f, -largo / 2), V(x, 0.06f, largo / 2), 0.2f, 0.12f);

        void Zigzag(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1, int n, float r)
        {
            var z = new Vector3[n + 1];
            for (int i = 0; i <= n; i++) z[i] = i % 2 == 0 ? Vector3.Lerp(a0, a1, i / (float)n) : Vector3.Lerp(b0, b1, i / (float)n);
            using (c.Detalle()) c.Tubo(pint, z, r, 4);
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            pint = c.Mat("m1", "pintura_amarilla"); herraje = c.Mat("m2", "acero_oscuro"); peso = c.Mat("m3", "hormigon");
            string tipo = f.S("tipo", "portico");
            if (tipo == "portico")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Riel(s * 5f, 6f); Boje(V(s * 5f, 0.1f, 0f), 3.4f);
                    for (int k = -1; k <= 1; k += 2) c.Tubo(pint, new[] { V(s * 5f, 0.8f, k * 1.4f), V(s * 5f, 6.4f, k * 0.25f) }, 0.18f, 8);
                    c.Caja(pint, V(s * 5f, 3f, 0f), V(0.2f, 0.2f, 2.1f), 0.03f);
                    c.Caja(pint, V(s * 5f, 6.5f, 0f), V(0.7f, 0.4f, 1.1f), 0.08f);
                }
                Viga(pint, V(-6f, 7.1f, 0f), V(6f, 7.1f, 0f), 0.7f, 0.85f);
                Carro(V(1.5f, 6.65f, 0f), 3.4f);
                c.Caja(herraje, V(-4.7f, 1.8f, 0.9f), V(0.4f, 0.7f, 0.4f), 0.06f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * 5f, 3.3f, 0f), V(0.8f, 6.6f, 3.4f));
                c.ColisionCaja(V(0f, 7.1f, 0f), V(12f, 0.9f, 0.8f));
            }
            else if (tipo == "semiportico")
            {
                Riel(4f, 6f); Boje(V(4f, 0.1f, 0f), 3f);
                for (int k = -1; k <= 1; k += 2) c.Tubo(pint, new[] { V(4f, 0.8f, k * 1.2f), V(4f, 5.2f, k * 0.3f) }, 0.17f, 8);
                for (int k = -1; k <= 1; k++)
                {
                    c.Caja(peso, V(-4.3f, 2.8f, k * 2.7f), V(0.6f, 5.6f, 0.6f), 0.06f);
                    c.Caja(peso, V(-3.9f, 5f, k * 2.7f), V(0.9f, 0.4f, 0.45f), 0.05f);
                }
                Viga(herraje, V(-3.75f, 5.4f, -3f), V(-3.75f, 5.4f, 3f), 0.3f, 0.45f);
                for (int s = -1; s <= 1; s += 2) c.Caja(pint, V(0.15f, 5.85f, s * 0.35f), V(8.4f, 0.6f, 0.3f), 0.06f);
                c.Caja(herraje, V(-3.75f, 5.75f, 0f), V(0.55f, 0.35f, 1.4f), 0.06f);
                c.Caja(pint, V(4f, 5.35f, 0f), V(0.7f, 0.45f, 1f), 0.08f);
                Carro(V(0f, 5.6f, 0f), 3f);
                c.ColisionCaja(V(-4.3f, 2.8f, 0f), V(0.7f, 5.6f, 6f)); c.ColisionCaja(V(4f, 2.8f, 0f), V(0.6f, 5.6f, 3f));
            }
            else if (tipo == "nave")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int k = -2; k <= 2; k++)
                    {
                        c.Caja(peso, V(s * 4.5f, 0.1f, k * 3f), V(0.9f, 0.2f, 0.9f), 0.04f);
                        Viga(herraje, V(s * 4.5f, 0.2f, k * 3f), V(s * 4.5f, 5f, k * 3f), 0.45f, 0.45f);
                        c.Caja(herraje, V(s * 4.5f, 5.05f, k * 3f), V(0.6f, 0.18f, 0.6f), 0.03f);
                    }
                    Viga(herraje, V(s * 4.5f, 5.35f, -6.4f), V(s * 4.5f, 5.35f, 6.4f), 0.35f, 0.45f);
                    c.Caja(pint, V(s * 4.5f, 5.75f, 1f), V(0.6f, 0.35f, 2.2f), 0.08f);
                }
                for (int k = -1; k <= 1; k += 2) Viga(pint, V(-4.6f, 6.2f, 1f + k * 0.7f), V(4.6f, 6.2f, 1f + k * 0.7f), 0.45f, 0.65f);
                c.Caja(herraje, V(-1f, 6.65f, 1f), V(1.2f, 0.4f, 1.9f), 0.1f);
                Carro(V(-1f, 6.47f, 1f), 3.7f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * 4.5f, 2.8f, 0f), V(0.6f, 5.6f, 12.8f));
            }
            else if (tipo == "monorriel")
            {
                for (int i = -2; i <= 2; i++)
                {
                    float x = i * 3f;
                    for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { V(x, 0f, s * 1.1f), V(x, 4.3f, s * 0.2f) }, 0.1f, 8);
                    c.Caja(herraje, V(x, 4.35f, 0f), V(0.25f, 0.2f, 0.65f), 0.03f);
                    using (c.Detalle()) c.Tubo(herraje, new[] { V(x, 2f, -0.69f), V(x, 2f, 0.69f) }, 0.05f, 6);
                }
                Viga(pint, V(-6.8f, 4.7f, 0f), V(6.8f, 4.7f, 0f), 0.3f, 0.55f);
                for (int s = -1; s <= 1; s += 2) c.Caja(herraje, V(s * 6.8f, 4.5f, 0f), V(0.15f, 0.5f, 0.45f), 0.03f);
                Carro(V(-1.4f, 4.42f, 0f), 2.6f, 0.8f); Carro(V(3.8f, 4.42f, 0f), 1.4f, 0.8f);
                c.ColisionCaja(V(0f, 4.6f, 0f), V(13.6f, 0.7f, 0.7f));
            }
            else if (tipo == "taller")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * 1.7f;
                    c.Caja(pint, V(x, 0.26f, 0f), V(0.16f, 0.14f, 2.1f), 0.03f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        c.Cilindro("goma", V(x, 0.11f, k * 0.95f), 0.11f, 0.09f, V(0f, 0f, 90f), 12);
                        c.Tubo(pint, new[] { V(x, 0.28f, k * 0.7f), V(x, 2.9f, k * 0.05f) }, 0.065f, 8);
                    }
                    c.Tubo(pint, new[] { V(x, 0.3f, 0f), V(x, 2.95f, 0f) }, 0.07f, 8);
                    c.Tubo(pint, new[] { V(x, 2.2f, 0f), V(x - s * 0.7f, 3f, 0f) }, 0.05f, 6);
                }
                Viga(pint, V(-2f, 3.1f, 0f), V(2f, 3.1f, 0f), 0.2f, 0.32f);
                Carro(V(0.2f, 2.95f, 0f), 1.5f, 0.55f);
                c.Tubo(herraje, new[] { V(0.4f, 2.8f, 0.1f), V(0.75f, 1.2f, 0.2f), V(0.55f, 2.8f, 0.1f) }, 0.015f, 4);
                // Motor colgado del gancho.
                c.Caja(herraje, V(0.2f, 0.95f, 0f), V(0.7f, 0.45f, 0.45f), 0.1f);
                c.Cilindro(herraje, V(0.2f, 1.2f, 0f), 0.08f, 0.2f, default, 8);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * 1.7f, 1.5f, 0f), V(0.3f, 3f, 2.1f));
            }
            else if (tipo == "contenedores")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int k = -1; k <= 1; k += 2)
                    {
                        c.Caja(pint, V(s * 4.3f, 5.6f, k * 2.6f), V(0.5f, 9.2f, 0.5f), 0.08f);
                        c.Cilindro("goma", V(s * 4.3f, 0.65f, k * 2.6f), 0.65f, 0.55f, V(0f, 0f, 90f), 16, 0.1f);
                        c.Caja(herraje, V(s * 4.3f, 1.25f, k * 2.6f), V(0.6f, 0.4f, 0.8f), 0.07f);
                    }
                    c.Caja(pint, V(s * 4.3f, 1.55f, 0f), V(0.45f, 0.5f, 5.6f), 0.08f);
                    c.Caja(pint, V(s * 4.3f, 9.9f, 0f), V(0.55f, 0.6f, 5.8f), 0.1f);
                    Zigzag(V(s * 4.3f, 2f, -2.4f), V(s * 4.3f, 9.6f, -2.4f), V(s * 4.3f, 2f, 2.4f), V(s * 4.3f, 9.6f, 2.4f), 4, 0.06f);
                }
                for (int k = -1; k <= 1; k += 2) c.Caja(pint, V(0f, 10.4f, k * 1.2f), V(9.6f, 0.9f, 0.4f), 0.08f);
                c.Caja(herraje, V(0f, 11.1f, 0f), V(2f, 0.55f, 2.9f), 0.14f);
                c.Caja(herraje, V(1.4f, 9.4f, 0f), V(1.1f, 1f, 1.1f), 0.18f);
                c.Caja(herraje, V(1.4f, 10.2f, 0f), V(0.3f, 0.7f, 2.4f), 0.03f);
                for (int k = -1; k <= 1; k += 2) c.Tubo(herraje, new[] { V(-1f, 11f, k * 0.8f), V(-1f, 6.4f, k * 0.8f) }, 0.035f, 4);
                c.Caja(herraje, V(-1f, 6.3f, 0f), V(2.3f, 0.25f, 5.2f), 0.05f);
                c.Caja(peso, V(-1f, 4.95f, 0f), V(2.4f, 2.45f, 5.6f), 0.06f);
                using (c.Detalle()) for (int i = -4; i <= 4; i++) for (int s = -1; s <= 1; s += 2) c.Caja(peso, V(-1f + s * 1.22f, 4.95f, i * 0.6f), V(0.06f, 2.2f, 0.2f), 0.01f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * 4.3f, 5f, 0f), V(1f, 10f, 6f));
                c.ColisionCaja(V(-1f, 5f, 0f), V(2.4f, 2.5f, 5.6f));
            }
            else if (tipo == "muelle")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Boje(V(k * 4f, 0f, s * 3f), 1.8f, 0.35f);
                        c.Tubo(pint, new[] { V(k * 4f, 0.75f, s * 3f), V(k * 2.8f, 13.25f, s * 2f) }, 0.35f, 8);
                    }
                    c.Caja(pint, V(0f, 5f, s * 2.65f), V(7.2f, 0.5f, 0.4f), 0.08f);
                    Zigzag(V(-3.6f, 5.2f, s * 2.65f), V(3.6f, 5.2f, s * 2.65f), V(-2.9f, 12.8f, s * 2f), V(2.9f, 12.8f, s * 2f), 2, 0.14f);
                    c.Caja(pint, V(3f, 13.4f, s * 1.3f), V(22f, 1f, 0.5f), 0.1f);
                    c.Tubo(pint, new[] { V(-2.8f, 13.6f, s * 2f), V(1f, 20f, s * 0.4f) }, 0.24f, 8);
                    c.Tubo(pint, new[] { V(2.8f, 13.6f, s * 2f), V(1f, 20f, s * 0.4f) }, 0.24f, 8);
                    c.Tubo(herraje, new[] { V(1f, 20f, s * 0.4f), V(13f, 14f, s * 1.3f) }, 0.07f, 4);
                    c.Tubo(herraje, new[] { V(1f, 20f, s * 0.4f), V(-8f, 14f, s * 1.3f) }, 0.07f, 4);
                }
                foreach (var x in new[] { -7.8f, -2.8f, 2.8f, 8f, 13.8f }) c.Caja(pint, V(x, 13.4f, 0f), V(0.4f, 0.6f, x < 3f && x > -3f ? 4.6f : 3f), 0.06f);
                c.Caja(pint, V(1f, 20f, 0f), V(0.7f, 0.5f, 1.3f), 0.12f);
                c.Caja(peso, V(-5.8f, 14.9f, 0f), V(3.6f, 2f, 3.2f), 0.25f);
                Carro(V(10f, 12.9f, 0f), 6f, 1.5f);
                c.Caja(pint, V(10f, 12.9f, 0f), V(1.6f, 0.2f, 3f), 0.04f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * 3.6f, 6.5f, 0f), V(1.6f, 13f, 6.6f));
                c.ColisionCaja(V(3f, 14f, 0f), V(22f, 2f, 3.4f));
            }
            else if (tipo == "reticulado")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * 7f;
                    Riel(x, 7f); Boje(V(x, 0.1f, 0f), 5f, 0.35f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        c.Tubo(pint, new[] { V(x, 0.9f, k * 2.1f), V(x, 8f, k * 0.8f) }, 0.14f, 6);
                        c.Tubo(pint, new[] { V(x, 0.9f, k * 0.7f), V(x, 8f, k * 0.5f) }, 0.1f, 6);
                    }
                    Zigzag(V(x, 1f, -2.1f), V(x, 8f, -0.8f), V(x, 1f, -0.7f), V(x, 8f, -0.5f), 9, 0.05f);
                    Zigzag(V(x, 1f, 2.1f), V(x, 8f, 0.8f), V(x, 1f, 0.7f), V(x, 8f, 0.5f), 9, 0.05f);
                }
                for (int k = -1; k <= 1; k += 2)
                {
                    float z = k * 0.8f;
                    c.Tubo(pint, new[] { V(-10f, 8.1f, z), V(10f, 8.1f, z) }, 0.13f, 6);
                    c.Tubo(pint, new[] { V(-9f, 9.6f, z), V(9f, 9.6f, z) }, 0.11f, 6);
                    for (int s = -1; s <= 1; s += 2) c.Tubo(pint, new[] { V(s * 10f, 8.1f, z), V(s * 9f, 9.6f, z) }, 0.11f, 6);
                    Zigzag(V(-9f, 8.1f, z), V(9f, 8.1f, z), V(-9f, 9.6f, z), V(9f, 9.6f, z), 22, 0.05f);
                }
                for (int i = -3; i <= 3; i++) c.Caja(pint, V(i * 3f, 9.6f, 0f), V(0.14f, 0.14f, 1.7f), 0.02f);
                c.Caja(herraje, V(-2.5f, 7.9f, 0f), V(1.4f, 0.2f, 1.8f), 0.04f);
                Carro(V(-2.5f, 7.85f, 0f), 4.5f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * 7f, 4f, 0f), V(0.6f, 8f, 4.6f));
                c.ColisionCaja(V(0f, 8.9f, 0f), V(20f, 1.8f, 1.8f));
            }
            else if (tipo == "voladizos")
            {
                // Monorriel excéntrico sobre columnas en L.
                for (int i = -2; i <= 2; i++)
                {
                    float z = i * 3.2f;
                    c.Caja(peso, V(0f, 0.25f, z), V(1.6f, 0.5f, 1f), 0.08f);
                    Viga(herraje, V(-0.3f, 0.4f, z), V(-0.3f, 5.6f, z), 0.4f, 0.4f);
                    c.Caja(herraje, V(0.9f, 5.6f, z), V(2.8f, 0.3f, 0.25f), 0.04f);
                    c.Tubo(herraje, new[] { V(-0.2f, 3.9f, z), V(1.5f, 5.5f, z) }, 0.08f, 6);
                }
                Viga(pint, V(1.8f, 5.2f, -7f), V(1.8f, 5.2f, 7f), 0.3f, 0.5f);
                using (c.Detalle()) c.Tubo(herraje, new[] { V(-0.3f, 5.8f, -6.4f), V(-0.3f, 5.8f, 6.4f) }, 0.07f, 6);
                Carro(V(1.8f, 4.95f, 1.5f), 2.8f, 0.85f);
                c.Caja(peso, V(1.8f, 1.7f, 1.5f), V(1f, 0.6f, 1.4f), 0.08f);
                for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { V(1.8f, 2.25f, 1.5f), V(1.8f, 2f, 1.5f + s * 0.6f) }, 0.02f, 4);
                c.ColisionCaja(V(-0.3f, 2.9f, 0f), V(0.5f, 5.8f, 13.4f)); c.ColisionCaja(V(1.8f, 5.3f, 0f), V(0.6f, 0.8f, 14f));
            }
            else // curvo: monorriel colgado en curva
            {
                var via = new Vector3[13];
                for (int i = 0; i <= 12; i++) { float a = i * 7.5f * Mathf.Deg2Rad; via[i] = V(Mathf.Sin(a) * 8f - 4f, 4.2f, Mathf.Cos(a) * 8f - 4f); }
                var perfil = new[] { new Vector2(-0.16f, -0.24f), new Vector2(0.16f, -0.24f), new Vector2(0.16f, -0.14f), new Vector2(0.05f, -0.14f), new Vector2(0.05f, 0.24f), new Vector2(-0.05f, 0.24f), new Vector2(-0.05f, -0.14f), new Vector2(-0.16f, -0.14f) };
                c.Barrido(pint, perfil, via);
                for (int i = 0; i <= 12; i += 3)
                {
                    var r = (via[i] - V(-4f, 4.2f, -4f)).normalized;
                    var pie = via[i] + r * 1.1f; pie.y = 0f;
                    c.Cilindro(peso, pie + V(0f, 0.15f, 0f), 0.45f, 0.3f, default, 12);
                    c.Tubo(herraje, new[] { pie, pie + V(0f, 5f, 0f) }, 0.17f, 10);
                    c.Tubo(herraje, new[] { pie + V(0f, 4.85f, 0f), via[i] + V(0f, 0.55f, 0f) - r * 0.2f }, 0.11f, 6);
                    c.Tubo(herraje, new[] { via[i] + V(0f, 0.6f, 0f), via[i] + V(0f, 0.15f, 0f) }, 0.09f, 6);
                    if (i % 6 == 0) c.ColisionCapsula(pie + V(0f, 2.5f, 0f), 0.25f, 5f);
                }
                Carro(via[5] + V(0f, -0.2f, 0f), 2.4f, 0.8f);
            }
        }
    }
}
