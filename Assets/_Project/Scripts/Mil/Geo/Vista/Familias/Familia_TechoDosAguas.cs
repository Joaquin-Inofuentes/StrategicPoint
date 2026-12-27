using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cubierta inclinada sobre un zócalo de muro. Cumbrera a lo largo de X. E: forma (dosaguas|cuatroaguas|mansarda|asimetrico|sierra|cruz|mediagua|gambrel|piramide),
    // chimeneas, buhardillas, tipo de buhardilla (dos|plana|redonda)
    [FamiliaMil("techo_dos_aguas", "urbano_modular")]
    public sealed class Familia_TechoDosAguas : IFamiliaGeo
    {
        static readonly Vector3 Lado = new Vector3(0f, -90f, 0f);   // contorno (z, y) extruido a lo largo de X

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "dosaguas"), buh = f.S("buh", "dos");
            int chim = f.I("chimeneas", 1), nb = f.I("buhardillas", 0);
            float W = f.Ancho, D = f.Fondo, hm = f.F("zocalo", 0.7f), h = f.F("h", 2f), a = D * 0.5f, al = 0.35f;
            string muro = c.Mat("m1", "yeso"), teja = c.Mat("m2", "oxido"), madera = c.Mat("m3", "madera_oscura"), vidrio = "vidrio";

            c.Caja(muro, new Vector3(0f, hm * 0.5f, 0f), new Vector3(W, hm, D), 0.03f);
            c.Caja(madera, new Vector3(0f, hm, 0f), new Vector3(W + 0.16f, 0.14f, D + 0.16f), 0.03f);
            float y = hm + 0.05f, cumbre = y + h;

            if (forma == "cuatroaguas" || forma == "piramide")
            {
                float rx = forma == "piramide" ? 0.04f : Mathf.Max(0.3f, W * 0.5f - a);
                var anillos = new[] {
                    Rect(W * 0.5f + al, a + al, y), Rect(W * 0.5f + al, a + al, y + 0.12f), Rect(rx, 0.04f, cumbre) };
                c.Loft(teja, anillos);
                if (forma == "cuatroaguas") c.Cilindro(madera, new Vector3(0f, cumbre, 0f), 0.11f, rx * 2f + 0.2f, new Vector3(0f, 0f, 90f), 8);
                else c.Tronco(madera, new Vector3(0f, cumbre + 0.35f, 0f), 0.14f, 0.02f, 0.9f, default, 8);
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                        c.Tubo(madera, new[] { new Vector3(sx * (W * 0.5f + al), y + 0.12f, sz * (a + al)), new Vector3(sx * rx, cumbre, sz * 0.04f) }, 0.08f, 6);
            }
            else if (forma == "sierra")
            {
                int n = f.I("dientes", 3); float t = W / n;
                for (int i = 0; i < n; i++)
                {
                    float x0 = -W * 0.5f + i * t;
                    c.Extrusion(muro, new Vector3(0f, y, 0f), new[] { new Vector2(x0, 0f), new Vector2(x0 + t, 0f), new Vector2(x0 + t, h) }, D, default, 0f);
                    float ang = Mathf.Atan2(h, t) * Mathf.Rad2Deg, L = Mathf.Sqrt(t * t + h * h);
                    c.Caja(teja, new Vector3(x0 + t * 0.5f, y + h * 0.5f + 0.06f, 0f), new Vector3(L + 0.12f, 0.12f, D + al), 0.02f, new Vector3(0f, 0f, ang));
                    c.Caja(vidrio, new Vector3(x0 + t + 0.01f, y + h * 0.5f, 0f), new Vector3(0.05f, h * 0.72f, D * 0.86f), 0.005f);
                    using (c.Detalle())
                    {
                        for (int k = 0; k <= 4; k++) c.Caja(madera, new Vector3(x0 + t + 0.03f, y + h * 0.5f, -D * 0.43f + k * D * 0.215f), new Vector3(0.07f, h * 0.76f, 0.08f), 0.01f);
                        c.Cilindro(madera, new Vector3(x0 + t, cumbre + 0.06f, 0f), 0.09f, D + al, new Vector3(90f, 0f, 0f), 8);
                    }
                }
            }
            else
            {
                // Perfil (z, y) de la cubierta, de alero a alero.
                Vector2[] p;
                if (forma == "mansarda") p = new[] { new Vector2(-a, 0f), new Vector2(-a * 0.72f, h * 0.82f), new Vector2(0f, h), new Vector2(a * 0.72f, h * 0.82f), new Vector2(a, 0f) };
                else if (forma == "gambrel") p = new[] { new Vector2(-a, 0f), new Vector2(-a * 0.66f, h * 0.6f), new Vector2(0f, h), new Vector2(a * 0.66f, h * 0.6f), new Vector2(a, 0f) };
                else if (forma == "asimetrico") p = new[] { new Vector2(-a, 0f), new Vector2(-a * 0.45f, h), new Vector2(a, h * 0.18f) };
                else if (forma == "mediagua") p = new[] { new Vector2(-a, h), new Vector2(a, h * 0.08f) };
                else p = new[] { new Vector2(-a, 0f), new Vector2(0f, h), new Vector2(a, 0f) };

                var hast = new System.Collections.Generic.List<Vector2>(p);
                if (forma == "mediagua") { hast.Add(new Vector2(a, 0f)); hast.Add(new Vector2(-a, 0f)); }
                c.Extrusion(muro, new Vector3(0f, y, 0f), hast.ToArray(), W - 0.1f, Lado, 0f);
                for (int i = 0; i + 1 < p.Length; i++)
                {
                    Vector2 u = p[i], v = p[i + 1], d = (v - u).normalized;
                    if (i == 0 && u.y < h * 0.9f) u -= d * al;
                    if (i + 2 == p.Length) v += d * al;
                    c.Extrusion(teja, new Vector3(0f, y, 0f), new[] { u, v, v + Vector2.up * 0.14f, u + Vector2.up * 0.14f }, W + al, Lado, 0.02f);
                    using (c.Detalle())
                    {
                        int filas = Mathf.Max(2, Mathf.RoundToInt((v - u).magnitude / 0.55f));
                        for (int k = 0; k < filas; k++)
                        {
                            var q = Vector2.Lerp(u, v, (k + 0.5f) / filas);
                            c.Cilindro(teja, new Vector3(0f, y + q.y + 0.14f, q.x), 0.045f, W + al, new Vector3(0f, 0f, 90f), 6, 0f);
                        }
                    }
                }
                foreach (var q in p)
                    if (q.y > h * 0.5f) c.Cilindro(madera, new Vector3(0f, y + q.y + 0.15f, q.x), 0.09f, W + al + 0.06f, new Vector3(0f, 0f, 90f), 8);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2) c.Caja(vidrio, new Vector3(s * (W * 0.5f - 0.05f), y + h * 0.34f, forma == "asimetrico" ? -a * 0.3f : 0f), new Vector3(0.05f, h * 0.3f, D * 0.14f), 0.005f);
                if (forma == "cruz")
                {
                    float w = W * 0.2f, fin = a + 1.1f;
                    var g = new[] { new Vector2(-w, 0f), new Vector2(w, 0f), new Vector2(0f, h * 0.85f) };
                    c.Caja(muro, new Vector3(0f, hm * 0.5f, a * 0.5f + 0.5f), new Vector3(w * 2f, hm, fin - a + 1f), 0.03f);
                    c.Extrusion(muro, new Vector3(0f, y, fin * 0.5f), g, fin, default, 0f);
                    for (int s = -1; s <= 1; s += 2)
                        c.Extrusion(teja, new Vector3(0f, y, (fin + 0.25f) * 0.5f), new[] { new Vector2(s * (w + 0.25f), -0.2f), new Vector2(0f, h * 0.85f), new Vector2(0f, h * 0.85f + 0.14f), new Vector2(s * (w + 0.25f), -0.06f) }, fin + 0.25f, default, 0.02f);
                    c.Caja(vidrio, new Vector3(0f, y + h * 0.3f, fin + 0.01f), new Vector3(w * 0.6f, h * 0.3f, 0.05f), 0.005f);
                }
            }

            // Buhardillas sobre el faldón +Z (se hunden hasta el zócalo).
            for (int i = 0; i < nb; i++)
            {
                float x = -W * 0.5f + (i + 0.5f) * W / nb, bw = Mathf.Min(1.2f, W / nb * 0.55f), z1 = a * (forma == "mansarda" ? 0.98f : 0.85f), z0 = a * 0.1f;
                float top = y + h * 0.62f + 0.15f, zm = (z0 + z1) * 0.5f;
                c.Caja(muro, new Vector3(x, (y + top) * 0.5f, zm), new Vector3(bw, top - y, z1 - z0), 0.02f);
                c.Caja(vidrio, new Vector3(x, top - 0.42f, z1 + 0.01f), new Vector3(bw * 0.62f, 0.55f, 0.05f), 0.005f);
                if (buh == "plana") c.Caja(teja, new Vector3(x, top + 0.07f, zm + 0.08f), new Vector3(bw + 0.3f, 0.14f, z1 - z0 + 0.3f), 0.04f, new Vector3(6f, 0f, 0f));
                else if (buh == "redonda") c.Extrusion(teja, new Vector3(x, top - 0.02f, zm + 0.08f), MedioCirculo(bw * 0.6f), z1 - z0 + 0.2f, default, 0.02f);
                else c.Extrusion(teja, new Vector3(x, top - 0.02f, zm + 0.08f), new[] { new Vector2(-bw * 0.65f, 0f), new Vector2(bw * 0.65f, 0f), new Vector2(0f, bw * 0.55f) }, z1 - z0 + 0.25f, default, 0.02f);
            }

            float alt = f.F("altchim", 0.6f);
            for (int i = 0; i < chim; i++)
            {
                float x = chim == 1 ? W * 0.28f : -W * 0.36f + i * W * 0.72f / (chim - 1), z = forma == "mediagua" ? -a * 0.55f : -a * 0.22f;
                float top = cumbre + alt;
                c.Caja(muro, new Vector3(x, (y + top) * 0.5f, z), new Vector3(0.5f, top - y, 0.5f), 0.03f);
                c.Caja(madera, new Vector3(x, top + 0.04f, z), new Vector3(0.66f, 0.14f, 0.66f), 0.03f);
                c.Cilindro(teja, new Vector3(x, top + 0.24f, z), 0.13f, 0.3f, default, 8);
            }
            c.ColisionCaja(new Vector3(0f, hm * 0.5f, 0f), new Vector3(W, hm, D));
            c.ColisionCaja(new Vector3(0f, y + h * 0.35f, 0f), new Vector3(W, h * 0.7f, D * 0.6f));
        }

        static Vector2[] MedioCirculo(float r)
        {
            var p = new Vector2[9];
            for (int i = 0; i < p.Length; i++) { var v = G.Eje(Vector3.forward, i * 22.5f) * Vector3.right * r; p[i] = new Vector2(v.x, v.y); }
            return p;
        }

        static Vector3[] Rect(float x, float z, float y) => new[] { new Vector3(-x, y, -z), new Vector3(x, y, -z), new Vector3(x, y, z), new Vector3(-x, y, z) };
    }
}
