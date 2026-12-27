using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Árboles muertos. E: forma (erguido|horquilla|caido|tocon|quebrado|retorcido|ancho|quemado|raices|arbusto)
    [FamiliaMil("arbol_seco", "vegetacion")]
    public sealed class Familia_ArbolSeco : IFamiliaGeo
    {
        string corteza, madera;
        static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        // Rama quebrada en dos tramos, con 'niveles' de subramas.
        void Rama(ConstructorGeo c, Vector3 a, Vector3 b, float r, int niveles, System.Random az)
        {
            float l = (b - a).magnitude;
            var m = Vector3.Lerp(a, b, 0.55f) + P(az.Azar(-0.1f, 0.1f), az.Azar(-0.04f, 0.12f), az.Azar(-0.1f, 0.1f)) * l;
            c.Tubo(corteza, new[] { a, m, b }, r, r > 0.09f ? 8 : 5, Mathf.Max(0.012f, r * 0.35f));
            if (niveles <= 0) return;
            for (int i = 0; i < 2; i++)
            {
                var ini = i == 0 ? m : Vector3.Lerp(m, b, 0.55f);
                var d = (b - a).normalized;
                var lado = Vector3.Cross(d, P(az.Azar(-1f, 1f), az.Azar(-0.3f, 1f), az.Azar(-1f, 1f))).normalized * (i == 0 ? 1f : -1f);
                var fin = ini + (d * 0.5f + lado * 0.8f + Vector3.up * 0.3f).normalized * l * az.Azar(0.35f, 0.55f);
                if (fin.y < 0.05f) fin.y = 0.05f;
                using (c.Detalle()) Rama(c, ini, fin, r * 0.42f, niveles - 1, az);
            }
        }

        void Raiz(ConstructorGeo c, float yaw, float largo, float r)
        {
            var d = G.Eje(Vector3.up, yaw) * Vector3.forward;
            c.Tubo(corteza, new[] { P(0, r * 2.2f, 0) + d * r * 0.3f, d * largo * 0.45f + P(0, r * 0.7f, 0), d * largo + P(0, 0.02f, 0) }, r, 6, 0.015f);
        }

        void Astillas(ConstructorGeo c, Vector3 en, float r, System.Random az, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float g = i * Mathf.PI * 2f / n;
                var p = en + P(Mathf.Cos(g) * r * 0.6f, 0, Mathf.Sin(g) * r * 0.6f);
                c.Tubo(madera, new[] { p - P(0, r, 0), p + P(0, r * az.Azar(0.4f, 2.2f), 0) }, r * 0.4f, 4, 0.008f);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "erguido");
            int ramas = f.I("ramas", 5);
            corteza = c.Mat("m1", "corteza"); madera = c.Mat("m2", "madera");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f, rt = Mathf.Max(0.08f, h * 0.045f);
            var az = c.Azar(3);
            Vector3 Dir(float grados, float k, float y) => P(Mathf.Cos(grados * Mathf.Deg2Rad) * a * k, y, Mathf.Sin(grados * Mathf.Deg2Rad) * z * k);

            if (forma == "erguido")
            {
                c.Tubo(corteza, new[] { default, P(a * 0.05f, h * 0.55f, 0), P(a * 0.08f, h, 0) }, rt, 8, rt * 0.3f);
                for (int i = 0; i < ramas; i++)
                {
                    float t = i / (float)ramas, y = h * (0.35f + 0.5f * t);
                    Rama(c, P(a * 0.05f * t, y, 0), Dir(i * 140f, 0.95f - t * 0.45f, y + h * 0.16f), rt * 0.45f * (1f - t * 0.4f), 1, az);
                }
                for (int i = 0; i < 3; i++) Raiz(c, i * 120f, rt * 5f, rt * 0.5f);
            }
            else if (forma == "horquilla")
            {
                Rama(c, default, P(0, h * 0.38f, 0), rt * 1.3f, 0, az);
                Rama(c, P(0, h * 0.34f, 0), P(-a * 0.7f, h, 0), rt * 0.9f, 2, az);
                Rama(c, P(0, h * 0.34f, 0), P(a * 0.8f, h * 0.86f, z * 0.3f), rt * 0.85f, 2, az);
                for (int i = 0; i < 3; i++) Raiz(c, i * 120f + 40f, rt * 5f, rt * 0.6f);
            }
            else if (forma == "caido")
            {
                float r = h * 0.3f;
                c.Tubo(corteza, new[] { P(-a, r, 0), P(-a * 0.2f, r * 0.9f, z * 0.1f), P(a * 0.45f, r * 0.75f, 0), P(a, r * 0.45f, -z * 0.15f) }, r, 10, r * 0.45f);
                c.Cilindro(madera, P(-a, r, 0), r * 0.82f, 0.08f, P(0, 0, 90), 10);
                for (int i = 0; i < 6; i++) Raiz3(c, P(-a * 0.97f, r, 0), i * 60f, h * 0.85f, r * 0.28f);
                for (int i = 0; i < ramas; i++)
                {
                    float x = Mathf.Lerp(-a * 0.35f, a * 0.8f, i / (float)ramas), s = i % 2 == 0 ? 1f : -1f;
                    Rama(c, P(x, r, 0), P(x + a * 0.2f, i % 3 == 0 ? h : h * 0.3f, s * z * 0.85f), r * 0.3f, 1, az);
                }
                c.ColisionCaja(P(0, r, 0), P(a * 2f, r * 1.8f, r * 2f));
                return;
            }
            else if (forma == "tocon")
            {
                float r = a * 0.5f;
                c.Tronco(corteza, P(0, h * 0.45f, 0), r * 1.2f, r * 0.9f, h * 0.9f, default, 12);
                c.Cilindro(madera, P(0, h * 0.9f, 0), r * 0.8f, 0.07f, default, 12);
                using (c.Detalle()) { c.Toro(corteza, P(0, h * 0.94f, 0), r * 0.5f, 0.015f, default, 12, 4); c.Toro(corteza, P(0, h * 0.94f, 0), r * 0.25f, 0.015f, default, 10, 4); }
                for (int i = 0; i < ramas; i++) Raiz(c, i * 360f / ramas, a * az.Azar(0.85f, 1.1f), r * 0.38f);
                using (c.Grupo(P(r * 0.55f, h * 0.9f, 0))) Astillas(c, default, r * 0.3f, az, 3);
                c.ColisionCapsula(P(0, h * 0.5f, 0), r, h);
                return;
            }
            else if (forma == "quebrado")
            {
                var corte = P(0, h * 0.95f, 0);
                c.Tubo(corteza, new[] { default, P(a * 0.04f, h * 0.45f, 0), corte }, rt * 1.6f, 10, rt * 1.1f);
                Astillas(c, corte, rt * 1.1f, az, 6);
                // copa volcada: cuelga del corte y apoya en el piso
                Rama(c, P(rt, h * 0.85f, 0), P(a * 1.3f, rt * 0.8f, 0), rt * 1.0f, 2, az);
                Rama(c, P(0, h * 0.45f, 0), P(-a * 0.7f, h * 0.68f, z * 0.4f), rt * 0.5f, 1, az);
                for (int i = 0; i < 3; i++) Raiz(c, i * 120f + 60f, rt * 5f, rt * 0.7f);
            }
            else if (forma == "retorcido")
            {
                var p = new Vector3[10];
                for (int i = 0; i < 10; i++)
                {
                    float t = i / 9f, g = t * 7f;
                    p[i] = P(Mathf.Sin(g) * a * 0.38f * t, h * 0.8f * t, (1f - Mathf.Cos(g)) * z * 0.22f);
                }
                c.Tubo(corteza, p, rt * 2f, 10, rt * 0.6f);
                Rama(c, p[9], P(a * 0.2f, h, -z * 0.3f), rt * 0.6f, 1, az);
                for (int i = 0; i < ramas; i++)
                {
                    int k = 4 + i % 5;
                    Rama(c, p[k], Dir(i * 155f, 0.95f, p[k].y + h * az.Azar(-0.02f, 0.14f)), rt * 0.55f, 1, az);
                }
                for (int i = 0; i < 4; i++) Raiz(c, i * 90f + 20f, rt * 6f, rt * 0.8f);
            }
            else if (forma == "ancho")
            {
                Rama(c, default, P(0, h * 0.34f, 0), rt * 1.8f, 0, az);
                for (int i = 0; i < ramas; i++)
                    Rama(c, P(0, h * 0.3f, 0), Dir(i * 360f / ramas + 15f, az.Azar(0.8f, 1f), h * az.Azar(0.65f, 0.95f)), rt * 0.85f, 2, az);
                for (int i = 0; i < 5; i++) Raiz(c, i * 72f, rt * 6f, rt * 0.7f);
            }
            else if (forma == "quemado")
            {
                corteza = c.Mat("m1", "piedra_oscura");
                c.Tubo(corteza, new[] { default, P(a * 0.1f, h * 0.5f, 0), P(-a * 0.05f, h * 0.92f, 0) }, rt * 1.5f, 10, rt * 0.7f);
                using (c.Grupo(P(-a * 0.05f, h * 0.92f, 0))) Astillas(c, default, rt * 0.7f, az, 5);
                for (int i = 0; i < ramas; i++)
                {
                    float y = h * (0.3f + 0.55f * i / ramas), s = i % 2 == 0 ? 1f : -1f;
                    c.Tubo(corteza, new[] { P(a * 0.05f, y, 0), P(s * a * az.Azar(0.55f, 1f), y + h * 0.07f, az.Azar(-0.5f, 0.5f) * z) }, rt * 0.45f, 6, rt * 0.2f);
                }
                using (c.Detalle())
                    for (int i = 0; i < 7; i++)
                        c.Roca("piedra", Dir(i * 51f, az.Azar(0.25f, 0.7f), 0.06f), Vector3.one * az.Azar(0.09f, 0.18f), 10 + i, 0.3f, default, 0.5f, 0);
            }
            else if (forma == "raices")
            {
                var cuello = P(0, h * 0.3f, 0);
                for (int i = 0; i < 7; i++)
                    c.Tubo(corteza, new[] { cuello + P(0, rt, 0), Dir(i * 51f, 0.4f, h * az.Azar(0.2f, 0.34f)), Dir(i * 51f + 10f, az.Azar(0.65f, 0.95f), 0.03f) }, rt * 0.75f, 7, 0.02f);
                Rama(c, cuello, P(a * 0.15f, h * 0.68f, 0), rt * 1.6f, 0, az);
                for (int i = 0; i < ramas; i++)
                    Rama(c, P(a * 0.13f, h * 0.62f, 0), Dir(i * 360f / ramas, 0.65f, h * az.Azar(0.82f, 1f)), rt * 0.7f, 1, az);
            }
            else   // arbusto seco: muchos tallos desde el piso
            {
                c.Roca(corteza, P(0, rt * 0.8f, 0), P(rt * 2.5f, rt * 1.6f, rt * 2.5f), 2, 0.3f, default, 0.5f, 1);
                for (int i = 0; i < ramas; i++)
                    Rama(c, P(0, rt, 0), Dir(i * 137.5f, az.Azar(0.55f, 1f), h * az.Azar(0.45f, 1f)), rt * 0.6f, 2, az);
                c.ColisionCapsula(P(0, h * 0.25f, 0), a * 0.3f, h * 0.5f);
                return;
            }
            c.ColisionCapsula(P(0, h * 0.3f, 0), rt * 1.6f, h * 0.6f);
        }

        // Raíz arrancada: sale en abanico del extremo de un tronco caído (plano YZ).
        void Raiz3(ConstructorGeo c, Vector3 en, float grados, float largo, float r)
        {
            float g = grados * Mathf.Deg2Rad;
            var d = P(0, Mathf.Cos(g), Mathf.Sin(g));
            var fin = en + d * largo + P(-largo * 0.25f, 0, 0);
            if (fin.y < 0.03f) fin.y = 0.03f;
            c.Tubo(corteza, new[] { en, en + d * largo * 0.5f + P(-largo * 0.05f, 0, 0), fin }, r, 6, 0.015f);
        }
    }
}
