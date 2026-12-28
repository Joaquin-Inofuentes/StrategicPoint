using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Árboles de copa redondeada. E: forma (redondo|ancho|alto|doble|racimos|lloron|sombrilla|multi|podado|joven)
    [FamiliaMil("arbol_frondoso", "vegetacion")]
    public sealed class Familia_ArbolFrondoso : IFamiliaGeo
    {
        string tronco, verde, verde2;
        static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        void Mata(ConstructorGeo c, Vector3 en, Vector3 r, int clave, int subdiv = 1, bool claro = false) =>
            c.Roca(claro ? verde2 : verde, en, r, clave, 0.3f, P(0, clave * 67f, 0), 0.9f, subdiv, 2.3f);

        void Rama(ConstructorGeo c, Vector3 a, Vector3 b, float r)
        {
            var m = Vector3.Lerp(a, b, 0.5f) + P(0, (b - a).magnitude * 0.1f, 0);
            c.Tubo(tronco, new[] { a, m, b }, r, 6, r * 0.45f);
        }

        // Grupo de matas repartidas sobre un elipsoide, unidas al centro por ramas.
        void Copa(ConstructorGeo c, Vector3 centro, Vector3 radios, int cuantas, float tam, int clave)
        {
            var r = c.Azar(clave);
            Mata(c, centro, radios * 0.68f, clave, cuantas >= 8 ? 2 : 1);
            for (int i = 0; i < cuantas; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / cuantas, rr = Mathf.Sqrt(1f - y * y), g = i * 2.4f;
                var p = centro + Vector3.Scale(P(Mathf.Cos(g) * rr, y * 0.85f, Mathf.Sin(g) * rr), radios * 0.72f);
                float k = tam * r.Azar(0.85f, 1.15f);
                Mata(c, p, P(radios.x * k, radios.y * k * 0.9f, radios.z * k), clave + i + 1, 1, i % 3 == 0);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "redondo");
            tronco = c.Mat("m1", "corteza"); verde = c.Mat("m2", "hoja"); verde2 = c.Mat("m3", "musgo");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var azar = c.Azar(99);
            float rt = Mathf.Max(0.07f, h * 0.045f), alturaTronco = h * 0.45f;

            void Fuste(Vector3 pie, Vector3 punta, float r)
            {
                c.Tubo(tronco, new[] { pie, Vector3.Lerp(pie, punta, 0.12f), Vector3.Lerp(pie, punta, 0.55f) + P(r * 0.4f, 0, 0), punta }, r, 8, r * 0.55f);
                using (c.Detalle()) c.Tronco(tronco, pie + P(0, r, 0), r * 1.9f, r * 0.9f, r * 2f, default, 8);
            }

            if (forma == "redondo")
            {
                Fuste(default, P(0, h * 0.55f, 0), rt);
                Copa(c, P(0, h * 0.66f, 0), P(a, h * 0.34f, z), 10, 0.45f, 1);
            }
            else if (forma == "ancho")
            {
                alturaTronco = h * 0.35f;
                Fuste(default, P(0, h * 0.4f, 0), rt * 1.6f);
                for (int i = 0; i < 4; i++)
                {
                    float g = i * Mathf.PI * 0.5f + 0.5f;
                    var p = P(Mathf.Cos(g) * a * 0.62f, h * 0.62f, Mathf.Sin(g) * z * 0.62f);
                    Rama(c, P(0, h * 0.34f, 0), p, rt);
                    Copa(c, p, P(a * 0.42f, h * 0.22f, z * 0.42f), 3, 0.55f, 10 + i * 10);
                }
                Copa(c, P(0, h * 0.77f, 0), P(a * 0.55f, h * 0.23f, z * 0.55f), 4, 0.5f, 60);
                Rama(c, P(0, h * 0.38f, 0), P(0, h * 0.72f, 0), rt);
            }
            else if (forma == "alto")
            {
                Fuste(default, P(0, h * 0.5f, 0), rt * 0.8f);
                Copa(c, P(0, h * 0.62f, 0), P(a, h * 0.38f, z), 12, 0.42f, 1);
            }
            else if (forma == "doble")
            {
                Fuste(default, P(0, h * 0.38f, 0), rt * 1.1f);
                Rama(c, P(0, h * 0.34f, 0), P(-a * 0.5f, h * 0.6f, 0), rt * 0.8f);
                Rama(c, P(0, h * 0.34f, 0), P(a * 0.45f, h * 0.82f, 0), rt * 0.8f);
                Copa(c, P(-a * 0.55f, h * 0.6f, 0), P(a * 0.45f, h * 0.2f, z * 0.7f), 6, 0.5f, 1);
                Copa(c, P(a * 0.45f, h * 0.8f, 0), P(a * 0.52f, h * 0.2f, z * 0.85f), 7, 0.5f, 20);
            }
            else if (forma == "racimos")
            {
                Fuste(default, P(0, h * 0.9f, 0), rt);
                for (int i = 0; i < 6; i++)
                {
                    float g = i * 2.5f, y = h * (0.42f + i * 0.09f), k = 0.72f - i * 0.04f;
                    var p = P(Mathf.Cos(g) * a * k, y, Mathf.Sin(g) * z * k);
                    Rama(c, P(0, y - h * 0.14f, 0), p, rt * 0.45f);
                    Copa(c, p, P(a * 0.32f, h * 0.1f, z * 0.32f), 3, 0.55f, 10 + i * 8);
                }
                Copa(c, P(0, h * 0.91f, 0), P(a * 0.34f, h * 0.1f, z * 0.34f), 2, 0.55f, 80);
            }
            else if (forma == "lloron")
            {
                Fuste(default, P(0, h * 0.68f, 0), rt * 1.3f);
                Copa(c, P(0, h * 0.77f, 0), P(a * 0.8f, h * 0.23f, z * 0.8f), 8, 0.45f, 1);
                int n = 30;
                for (int i = 0; i < n; i++)
                {
                    float g = i * Mathf.PI * 2f / n, k = azar.Azar(0.72f, 1f), bajo = azar.Azar(0.12f, 0.32f) * h;
                    var d = P(Mathf.Cos(g), 0, Mathf.Sin(g));
                    var p0 = P(d.x * a * 0.55f, h * 0.78f, d.z * z * 0.55f);
                    var p1 = P(d.x * a * k, h * 0.66f, d.z * z * k);
                    var p2 = P(d.x * a * k * 1.02f, bajo, d.z * z * k * 1.02f);
                    c.Tubo(i % 3 == 0 ? verde2 : verde, new[] { p0, p1, Vector3.Lerp(p1, p2, 0.5f) + d * 0.08f, p2 }, a * 0.07f, 4, 0.015f);
                }
            }
            else if (forma == "sombrilla")
            {
                alturaTronco = h * 0.75f;
                Fuste(default, P(a * 0.12f, h * 0.62f, 0), rt);
                for (int i = 0; i < 5; i++)
                {
                    float g = i * Mathf.PI * 0.4f;
                    var p = P(Mathf.Cos(g) * a * 0.6f, h * 0.84f, Mathf.Sin(g) * z * 0.6f);
                    Rama(c, P(a * 0.1f, h * 0.55f, 0), p, rt * 0.55f);
                    Mata(c, p, P(a * 0.42f, h * 0.09f, z * 0.42f), 5 + i, 2, i % 2 == 0);
                }
                Rama(c, P(a * 0.12f, h * 0.6f, 0), P(0, h * 0.9f, 0), rt * 0.5f);
                Mata(c, P(0, h * 0.9f, 0), P(a * 0.55f, h * 0.11f, z * 0.55f), 30, 2);
            }
            else if (forma == "multi")
            {
                for (int i = 0; i < 3; i++)
                {
                    float g = i * Mathf.PI * 2f / 3f + 0.3f, alt = h * (i == 0 ? 0.78f : i == 1 ? 0.6f : 0.5f);
                    var p = P(Mathf.Cos(g) * a * 0.55f, alt, Mathf.Sin(g) * z * 0.55f);
                    Fuste(P(Mathf.Cos(g) * 0.15f, 0, Mathf.Sin(g) * 0.15f), p, rt * 0.75f);
                    Copa(c, p + P(0, h * 0.04f, 0), P(a * 0.45f, h * 0.19f, z * 0.45f), 5, 0.52f, 10 + i * 10);
                }
                c.ColisionCapsula(P(0, h * 0.25f, 0), rt * 2f, h * 0.5f);
                return;
            }
            else if (forma == "podado")
            {
                // desmochado: tronco grueso, brazos cortos con muñón y un penacho chico en cada punta
                alturaTronco = h * 0.5f;
                Fuste(default, P(0, h * 0.52f, 0), rt * 1.5f);
                for (int i = 0; i < 5; i++)
                {
                    float g = i * Mathf.PI * 0.4f + 0.2f, k = i % 2 == 0 ? 0.74f : 0.62f;
                    var p = P(Mathf.Cos(g) * a * k, h * (i % 2 == 0 ? 0.72f : 0.8f), Mathf.Sin(g) * z * k);
                    Rama(c, P(0, h * 0.48f, 0), p, rt * 0.9f);
                    c.Esfera(tronco, p, Vector3.one * rt * 0.85f, default, 8);
                    Mata(c, p + P(0, h * 0.07f, 0), P(a * 0.3f, h * 0.1f, z * 0.3f), 40 + i, 1, i % 2 == 0);
                }
                Rama(c, P(0, h * 0.5f, 0), P(0, h * 0.89f, 0), rt);
                Mata(c, P(0, h * 0.9f, 0), P(a * 0.34f, h * 0.11f, z * 0.34f), 50, 1);
            }
            else   // joven: tutor y copa chica
            {
                Fuste(default, P(0, h * 0.72f, 0), rt * 0.8f);
                Copa(c, P(0, h * 0.76f, 0), P(a, h * 0.22f, z), 5, 0.55f, 1);
                c.Cilindro(tronco, P(a * 0.45f, h * 0.27f, 0), 0.05f, h * 0.54f, default, 6);
                c.Caja(tronco, P(a * 0.23f, h * 0.45f, 0), P(a * 0.5f, 0.07f, 0.06f), 0.01f);
            }
            c.ColisionCapsula(P(0, alturaTronco * 0.5f, 0), rt * 1.4f, alturaTronco);
        }
    }
}
