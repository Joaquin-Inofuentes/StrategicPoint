using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Sauce llorón. E: tronco (recto|inclinado|doble|cabeza), copa (domo|ancha|columna|lateral|doble_piso), largo (suelo|medio|corto), base (nada|raices|agua|musgo)
    [FamiliaMil("sauce_lloron", "vegetacion")]
    public sealed class Familia_SauceLloron : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tronco = f.S("tronco", "recto"), copa = f.S("copa", "domo"), largo = f.S("largo", "medio"), suelo = f.S("base", "nada");
            float H = f.Alto, R = f.Ancho * 0.5f, Rz = f.Fondo * 0.5f, rt = H * 0.055f;
            var az = c.Azar(1);
            float yCopa = H * (copa == "columna" ? 0.82f : 0.72f);
            float yFin = H * (largo == "suelo" ? 0.04f : largo == "medio" ? 0.24f : 0.48f);

            var cima = new Vector3(0f, yCopa, 0f);
            if (tronco == "inclinado") cima.x = R * 0.42f;
            if (tronco == "doble")
            {
                for (int s = -1; s <= 1; s += 2)
                    c.Tubo("corteza", new[] { new Vector3(s * rt * 0.6f, 0f, 0f), new Vector3(s * R * 0.18f, H * 0.28f, 0f), new Vector3(s * R * 0.34f, H * 0.52f, 0f), new Vector3(s * R * 0.36f, yCopa, 0f) }, rt * 0.85f, 9, rt * 0.4f);
            }
            else
            {
                float alto = tronco == "cabeza" ? H * 0.46f : yCopa;
                c.Tubo("corteza", new[] { Vector3.zero, new Vector3(cima.x * 0.2f, alto * 0.3f, rt * 0.3f), new Vector3(cima.x * 0.55f, alto * 0.65f, -rt * 0.2f), new Vector3(cima.x, alto, 0f) },
                    tronco == "cabeza" ? rt * 1.7f : rt * 1.25f, 10, tronco == "cabeza" ? rt * 1.4f : rt * 0.55f);
                if (tronco == "cabeza") c.Roca("corteza", new Vector3(0f, alto, 0f), Vector3.one * rt * 2.2f, 9, 0.3f, default, 0.9f, 1);
            }
            c.ColisionCapsula(new Vector3(cima.x * 0.4f, yCopa * 0.5f, 0f), rt * (tronco == "doble" ? 3f : 1.4f), yCopa);

            int ramas = copa == "columna" ? 6 : 8;
            for (int i = 0; i < ramas; i++)
            {
                float ang = i * 360f / ramas + az.Azar(-12f, 12f);
                var d = G.Eje(Vector3.up, ang) * Vector3.forward;
                float alc = az.Azar(0.8f, 1f), sube = az.Azar(0.1f, 0.24f);
                float rx = R, rz = Rz;
                var origen = new Vector3(cima.x, tronco == "cabeza" ? H * 0.47f : yCopa * 0.88f, 0f);
                if (tronco == "doble") origen.x = d.x >= 0f ? R * 0.36f : -R * 0.36f;
                float yPunta = yCopa;
                if (copa == "columna") { rx *= 0.8f; rz *= 0.8f; yPunta = H * (i % 2 == 0 ? 0.9f : 0.74f); }
                if (copa == "lateral") { float k = d.x > 0f ? 1f + d.x * 0.35f : 0.4f; rx *= k; }
                if (copa == "doble_piso" && i % 2 == 1) { rx *= 0.55f; rz *= 0.55f; yPunta = H * 0.93f; }
                if (copa == "ancha") yPunta = H * 0.66f;
                var medio = new Vector3(origen.x * 0.5f + d.x * rx * 0.42f, yPunta + H * sube, origen.z * 0.5f + d.z * rz * 0.42f);
                var punta = new Vector3(d.x * rx * alc * 0.86f + cima.x * 0.3f, yPunta + H * 0.02f, d.z * rz * alc * 0.86f);
                c.Tubo("corteza", new[] { origen, Vector3.Lerp(origen, medio, 0.55f) + Vector3.up * H * 0.04f, medio, punta }, rt * 0.42f, 5, rt * 0.1f);

                var hojas = new Forma { DosCaras = true };
                const int porRama = 11;
                for (int k = 0; k < porRama; k++)
                {
                    float t = k / (float)(porRama - 1);
                    var p = t < 0.5f ? Vector3.Lerp(medio, punta, t * 2f) : punta + (G.Eje(Vector3.up, ang + 90f) * Vector3.forward) * ((k % 2 == 0 ? 1f : -1f) * R * 0.17f * (1.5f - t));
                    var fuera = new Vector3(d.x, 0f, d.z) * az.Azar(0.02f, 0.14f) * R;
                    float fin = Mathf.Min(p.y - H * 0.12f, yFin + az.Azar(0f, H * 0.14f));
                    var lado = G.Eje(Vector3.up, ang + az.Azar(30f, 150f)) * Vector3.forward;
                    if (lod == 1 && k % 2 == 1) continue;
                    if (lod == 2 && k % 6 != 0) continue;
                    float w = R * 0.055f * (lod == 0 ? 1f : lod == 1 ? 1.7f : 3f);
                    int n = lod == 0 ? 4 : 3;
                    var pts = new Vector3[n]; var ws = new float[n];
                    for (int j = 0; j < n; j++)
                    {
                        float u = j / (float)(n - 1);
                        pts[j] = new Vector3(p.x + fuera.x * Mathf.Sqrt(u), Mathf.Lerp(p.y, fin, u), p.z + fuera.z * Mathf.Sqrt(u));
                        ws[j] = j == n - 1 ? 0f : j == 0 ? w * 0.35f : (j % 2 == 1 ? w * 1.15f : w * 0.65f);
                    }
                    Cinta(hojas, pts, lado, ws);
                }
                c.Pieza(hojas, i % 3 == 0 ? "musgo" : "hoja");
                c.Roca("hoja", Vector3.Lerp(medio, punta, 0.35f), new Vector3(R * 0.25f, H * 0.075f, Rz * 0.25f), i, 0.35f, new Vector3(0f, ang, 0f), 0.6f, 1, 2.6f);
            }
            c.Roca("hoja", new Vector3(cima.x, Mathf.Min(H * 0.9f, yCopa + H * 0.14f), 0f), new Vector3(R * 0.4f, H * 0.1f, Rz * 0.4f), 20, 0.3f, default, 0.6f, 1, 2.4f);
            if (tronco == "cabeza") c.Tubo("corteza", new[] { new Vector3(0f, H * 0.45f, 0f), new Vector3(0f, H * 0.86f, 0f) }, rt * 0.5f, 5);
            else c.Tubo("corteza", new[] { new Vector3(cima.x, yCopa * 0.9f, 0f), new Vector3(cima.x, Mathf.Min(H * 0.9f, yCopa + H * 0.14f), 0f) }, rt * 0.5f, 5);

            using (c.Detalle())
            {
                if (suelo == "raices")
                    for (int i = 0; i < 6; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 60f + 20f) * Vector3.forward;
                        c.Tubo("corteza", new[] { d * rt * 0.3f + Vector3.up * rt * 1.8f, d * rt * 2.2f + Vector3.up * rt * 0.45f, d * rt * az.Azar(4f, 6f) }, rt * 0.55f, 6, rt * 0.1f);
                    }
                if (suelo == "agua") c.Cilindro("agua", new Vector3(R * 0.45f, 0.03f, 0f), R * 0.9f, 0.06f, default, 24);
                if (suelo == "musgo")
                    for (int i = 0; i < 4; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 100f) * Vector3.forward;
                        float s = i == 0 ? rt * 2.6f : rt * az.Azar(1.2f, 2f);
                        c.Roca("musgo", d * (i == 0 ? 0f : rt * 2.8f) + Vector3.up * s * 0.12f, new Vector3(s, s * 0.45f, s), 30 + i, 0.25f, default, 0.5f, 1);
                    }
            }
        }

        static void Cinta(Forma f, Vector3[] p, Vector3 lado, float[] w)
        {
            f.Curva = true;
            for (int s = -1; s <= 1; s += 2)
            {
                int b = f.V.Count;
                for (int i = 0; i < p.Length; i++) { f.P(p[i] - lado * w[i]); f.P(p[i] + lado * w[i]); }
                for (int i = 0; i + 1 < p.Length; i++)
                {
                    int a = b + i * 2;
                    if (s > 0) f.Cuad(a, a + 1, a + 3, a + 2); else f.Cuad(a, a + 2, a + 3, a + 1);
                }
            }
        }
    }
}
