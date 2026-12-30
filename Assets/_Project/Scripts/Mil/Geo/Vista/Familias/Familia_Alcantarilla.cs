using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Obras de desagüe (boca mirando a +Z). E: tipo (cabecera|cajon|apilados|tubo|boca_tormenta|camara|canaleta|vertedero),
    // bocas, aletas (0|1), largo, r (radio interior)
    [FamiliaMil("alcantarilla", "vial")]
    public sealed class Familia_Alcantarilla : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "cabecera");
            int bocas = f.I("bocas", 1);
            float r = f.F("r", 0.6f), largo = f.F("largo", 2.5f), alto = f.Alto;
            string horm = c.Mat("m1", "hormigon"), oscuro = c.Mat("m2", "hormigon_oscuro"), met = c.Mat("m3", "oxido"), extra = c.Mat("m4", "agua");
            var azar = c.Azar(4);
            void Bx(string mat, Vector3 pos, Vector3 tam, Vector3 giro = default) => c.Pieza(MallasMil.BiselRedondo(tam, 0f, 0), mat, pos, giro);

            // Caño hueco acostado sobre Z, centrado en p.
            void Cano(string mat, Vector3 p, float ri, float l, float rumbo = 0f)
            {
                float ro = ri * 1.18f + 0.03f;
                using (c.Grupo(p, new Vector3(0f, rumbo, 0f)))
                {
                    c.Revolucion(mat, new Vector3(0f, 0f, -l * 0.5f), new[] { new Vector2(ri, 0f), new Vector2(ro, 0f), new Vector2(ro, l), new Vector2(ri, l), new Vector2(ri, 0.001f) }, new Vector3(90f, 0f, 0f), 18);
                    using (c.Detalle())
                        for (int s = -1; s <= 1; s += 2) c.Toro(mat, new Vector3(0f, 0f, s * (l * 0.5f - 0.1f)), ro, 0.05f, new Vector3(90f, 0f, 0f), 18, 5);
                }
            }
            // Medio paño (entre dos ejes de boca) con las medias circunferencias recortadas.
            void Muro(float xa, float xb, bool huecoA, bool huecoB, float hh, float cy, float ro, float z, float esp)
            {
                var p = new List<Vector2> { new Vector2(xa, 0f), new Vector2(xb, 0f) };
                if (huecoB) for (int i = 0; i <= 8; i++) { float g = (-90f - i * 22.5f) * Mathf.Deg2Rad; p.Add(new Vector2(xb + Mathf.Cos(g) * ro, cy + Mathf.Sin(g) * ro)); }
                p.Add(new Vector2(xb, hh)); p.Add(new Vector2(xa, hh));
                if (huecoA) for (int i = 0; i <= 8; i++) { float g = (90f - i * 22.5f) * Mathf.Deg2Rad; p.Add(new Vector2(xa + Mathf.Cos(g) * ro, cy + Mathf.Sin(g) * ro)); }
                c.Extrusion(horm, new Vector3(0f, 0f, z), p.ToArray(), esp, default, 0f);
            }

            if (tipo == "cabecera")
            {
                float ro = r * 1.18f + 0.03f, paso = ro * 2f + 0.25f, cy = ro + 0.12f, ancho = f.Ancho * (f.I("aletas", 0) > 0 ? 0.62f : 1f);
                var ejes = new float[bocas];
                for (int i = 0; i < bocas; i++) ejes[i] = (i - (bocas - 1) * 0.5f) * paso;
                for (int i = 0; i <= bocas; i++)
                    Muro(i == 0 ? -ancho * 0.5f : ejes[i - 1], i == bocas ? ancho * 0.5f : ejes[i], i > 0, i < bocas, alto - 0.15f, cy, ro - 0.02f, 0f, 0.35f);
                c.Caja(horm, new Vector3(0f, alto - 0.08f, 0f), new Vector3(ancho + 0.16f, 0.18f, 0.55f), 0.05f);
                foreach (var x in ejes) Cano(oscuro, new Vector3(x, cy, -largo * 0.5f + 0.2f), r, largo);
                c.Caja(horm, new Vector3(0f, 0.06f, 0.75f), new Vector3(ancho, 0.12f, 1.2f), 0.03f);
                using (c.Detalle()) c.Caja(extra, new Vector3(0f, 0.13f, 0.75f), new Vector3(bocas * paso * 0.7f, 0.04f, 1.15f), 0.008f);
                int al = f.I("aletas", 0);
                if (al > 0)
                    for (int s = -1; s <= 1; s += 2)
                        using (c.Grupo(new Vector3(s * ancho * 0.5f, 0f, 0.05f), new Vector3(0f, -s * 45f, 0f)))
                        {
                            float l = f.Ancho * 0.27f;
                            c.Extrusion(horm, Vector3.zero, s > 0 ? new[] { new Vector2(-0.1f, 0f), new Vector2(l, 0f), new Vector2(l, 0.3f), new Vector2(-0.1f, alto) }
                                : new[] { new Vector2(-l, 0f), new Vector2(0.1f, 0f), new Vector2(0.1f, alto), new Vector2(-l, 0.3f) }, 0.28f, default, 0.04f);
                        }
                if (f.B("reja"))
                    foreach (var x in ejes)
                    {
                        for (int k = -2; k <= 2; k++) { float dx = k * r * 0.38f, hh = Mathf.Sqrt(ro * ro - dx * dx); c.Tubo(met, new[] { new Vector3(x + dx, cy - hh, 0.22f), new Vector3(x + dx, cy + hh, 0.22f) }, 0.028f, 5); }
                        c.Toro(met, new Vector3(x, cy, 0.2f), ro, 0.045f, new Vector3(90f, 0f, 0f), 18, 5);
                    }
                c.ColisionCaja(new Vector3(0f, alto * 0.5f, -0.1f), new Vector3(ancho, alto, 0.6f));
                c.ColisionCaja(new Vector3(0f, cy, -largo * 0.5f), new Vector3(bocas * paso, ro * 2f, largo - 0.3f));
            }
            else if (tipo == "cajon")
            {
                float luz = r * 2f, hi = f.F("h", 1.2f), m = 0.28f, total = bocas * luz + (bocas + 1) * m;
                c.Caja(horm, new Vector3(0f, 0.1f, -largo * 0.5f), new Vector3(total, 0.2f, largo), 0.03f);
                c.Caja(horm, new Vector3(0f, 0.2f + hi + 0.17f, -largo * 0.5f), new Vector3(total, 0.34f, largo), 0.05f);
                for (int i = 0; i <= bocas; i++) c.Caja(horm, new Vector3(-total * 0.5f + m * 0.5f + i * (luz + m), 0.2f + hi * 0.5f, -largo * 0.5f), new Vector3(m, hi + 0.04f, largo), 0.03f);
                Bx(oscuro, new Vector3(0f, 0.2f + hi * 0.5f, -largo + 0.1f), new Vector3(total - m, hi, 0.08f));
                c.Caja(horm, new Vector3(0f, hi + 0.66f, -0.12f), new Vector3(total + 0.2f, 0.3f, 0.3f), 0.05f);
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(horm, new Vector3(s * (total * 0.5f - 0.12f), 0f, 0f), new[] { new Vector2(0f, 0f), new Vector2(1.4f, 0f), new Vector2(1.4f, 0.25f), new Vector2(0f, hi + 0.5f) }, 0.24f, new Vector3(0f, -90f, 0f), 0.03f);
                c.Caja(extra, new Vector3(0f, 0.21f, -largo * 0.5f + 0.4f), new Vector3(total - m * 2f, 0.04f, largo), 0.008f);
                using (c.Detalle())
                {
                    for (int i = 0; i <= 4; i++) c.Tubo(met, new[] { new Vector3(-total * 0.5f + i * total / 4f, hi + 0.75f, -0.12f), new Vector3(-total * 0.5f + i * total / 4f, hi + 1.5f, -0.12f) }, 0.035f, 5);
                    c.Tubo(met, new[] { new Vector3(-total * 0.5f, hi + 1.5f, -0.12f), new Vector3(total * 0.5f, hi + 1.5f, -0.12f) }, 0.04f, 6);
                }
            }
            else if (tipo == "apilados")
            {
                int n = f.I("base", 3);
                float ro = r * 1.18f + 0.03f, paso = ro * 2f + 0.01f;
                for (int fila = 0; fila < f.I("filas", 2); fila++)
                    for (int i = 0; i < n - fila; i++)
                        Cano(fila % 2 == 0 ? horm : oscuro, new Vector3((i - (n - fila - 1) * 0.5f) * paso, 0.12f + ro + fila * paso * 0.866f, azar.Azar(-0.1f, 0.1f)), r, largo);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja("madera", new Vector3(0f, 0.07f, s * largo * 0.3f), new Vector3(n * paso + 0.4f, 0.14f, 0.22f), 0.02f);
                    for (int k = -1; k <= 1; k += 2) c.Extrusion("madera", new Vector3(k * (n * paso * 0.5f + 0.06f), 0.26f, s * largo * 0.3f), new[] { new Vector2(-0.14f, -0.14f), new Vector2(0.14f, -0.14f), new Vector2(k * 0.14f, 0.14f) }, 0.2f);
                }
            }
            else if (tipo == "tubo")
            {
                // Caño corrugado de chapa atravesando un terraplén.
                float ro = r * 1.08f, cy = ro + 0.05f;
                c.Revolucion(met, new Vector3(0f, cy, -largo * 0.5f), new[] { new Vector2(r, 0f), new Vector2(ro, 0f), new Vector2(ro, largo), new Vector2(r, largo), new Vector2(r, 0.001f) }, new Vector3(90f, 0f, 0f), 18);
                int n = Mathf.RoundToInt(largo / 0.4f);
                for (int i = 0; i <= n; i++) c.Toro(met, new Vector3(0f, cy, -largo * 0.5f + i * largo / n), ro, 0.045f, new Vector3(90f, 0f, 0f), 18, 4);
                float ht = cy + ro + 0.35f, lt = largo * 0.62f;
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion("tierra", new Vector3(0f, 0f, 0f), s > 0
                        ? new[] { new Vector2(ro * 0.85f, 0f), new Vector2(ro + 2.2f, 0f), new Vector2(ro + 0.5f, ht), new Vector2(0f, ht), new Vector2(0f, cy + ro * 0.95f), new Vector2(ro * 0.6f, cy + ro * 0.75f), new Vector2(ro * 0.95f, cy) }
                        : new[] { new Vector2(-ro - 2.2f, 0f), new Vector2(-ro * 0.85f, 0f), new Vector2(-ro * 0.95f, cy), new Vector2(-ro * 0.6f, cy + ro * 0.75f), new Vector2(0f, cy + ro * 0.95f), new Vector2(0f, ht), new Vector2(-ro - 0.5f, ht) }, lt, default, 0.06f);
                c.Caja(oscuro, new Vector3(0f, ht + 0.04f, 0f), new Vector3(ro * 2f + 1.2f, 0.1f, lt), 0.02f);
                c.Caja(extra, new Vector3(0f, 0.08f, largo * 0.5f + 0.3f), new Vector3(r * 1.3f, 0.04f, 1.6f), 0.008f);
                Bx(extra, new Vector3(0f, cy - r * 0.9f, 0f), new Vector3(r * 0.8f, 0.03f, largo));
                c.ColisionCaja(new Vector3(0f, ht * 0.5f, 0f), new Vector3(ro * 2f + 2.6f, ht, lt));
            }
            else if (tipo == "boca_tormenta")
            {
                float w = f.Ancho;
                c.Caja(oscuro, new Vector3(0f, 0.03f, 0.55f), new Vector3(w + 0.6f, 0.06f, 0.9f), 0.01f);
                for (int s = -1; s <= 1; s += 2) c.Caja(horm, new Vector3(s * (w * 0.5f + 0.15f), 0.17f, -0.25f), new Vector3(0.3f, 0.34f, 0.7f), 0.06f);
                c.Caja(horm, new Vector3(0f, 0.37f, -0.25f), new Vector3(w + 0.6f, 0.12f, 0.75f), 0.04f);
                Bx("goma", new Vector3(0f, 0.17f, -0.4f), new Vector3(w + 0.05f, 0.34f, 0.35f));
                for (int i = 1; i < f.I("barras", 3); i++) c.Tubo(met, new[] { new Vector3(-w * 0.5f + i * w / f.I("barras", 3), 0.03f, 0f), new Vector3(-w * 0.5f + i * w / f.I("barras", 3), 0.35f, 0f) }, 0.022f, 6);
                c.Cilindro(met, new Vector3(0f, 0.44f, -0.3f), 0.22f, 0.04f, default, 16);
                for (int i = -4; i <= 4; i++) Bx(met, new Vector3(i * w / 9.5f, 0.075f, 0.3f), new Vector3(0.05f, 0.035f, 0.38f));
                for (int s = -1; s <= 1; s += 2) Bx(met, new Vector3(0f, 0.07f, 0.3f + s * 0.2f), new Vector3(w, 0.04f, 0.05f));
            }
            else if (tipo == "camara")
            {
                // Cámara de inspección prefabricada: aros apilados, cono y tapa (abierta o cerrada).
                float ro = r * 1.2f;
                int aros = f.I("aros", 2);
                c.Cilindro(oscuro, new Vector3(0f, 0.1f, 0f), ro * 1.15f, 0.2f, default, 18);
                float y = 0.2f;
                for (int i = 0; i < aros; i++)
                {
                    c.Cilindro(horm, new Vector3(0f, y + 0.24f, 0f), ro, 0.48f, default, 18, 0.04f);
                    using (c.Detalle()) c.Toro(oscuro, new Vector3(0f, y + 0.48f, 0f), ro, 0.03f, default, 18, 4);
                    y += 0.48f;
                }
                c.Tronco(horm, new Vector3(0f, y + 0.22f, 0f), ro, 0.46f, 0.44f, default, 18);
                y += 0.44f;
                c.Toro(met, new Vector3(0f, y + 0.02f, 0f), 0.38f, 0.055f, default, 18, 6);
                if (f.B("abierta"))
                {
                    c.Cilindro("goma", new Vector3(0f, y + 0.005f, 0f), 0.34f, 0.02f, default, 16);
                    c.Cilindro(met, new Vector3(ro + 0.25f, 0.36f, 0f), 0.4f, 0.07f, new Vector3(0f, 0f, 65f), 16);
                }
                else c.Cupula(met, new Vector3(0f, y, 0f), 0.37f, 0.09f, default, 16);
                for (int i = 1; i <= aros + 1; i++)
                    c.Tubo(met, new[] { new Vector3(-0.18f, i * 0.34f, ro - 0.06f), new Vector3(-0.16f, i * 0.34f, ro + 0.08f), new Vector3(0.16f, i * 0.34f, ro + 0.08f), new Vector3(0.18f, i * 0.34f, ro - 0.06f) }, 0.018f, 5);
                Cano(oscuro, new Vector3(0f, 0.42f, -ro - 0.2f), 0.2f, 0.7f);
            }
            else if (tipo == "canaleta")
            {
                float w = r * 2f, hh = f.F("h", 0.4f);
                int tramos = Mathf.RoundToInt(largo / 1.2f);
                float lt = largo / tramos;
                for (int i = 0; i < tramos; i++)
                {
                    float z = -largo * 0.5f + lt * (i + 0.5f);
                    c.Extrusion(horm, new Vector3(0f, 0f, z), new[] { new Vector2(-w * 0.5f - 0.22f, 0f), new Vector2(w * 0.5f + 0.22f, 0f), new Vector2(w * 0.5f + 0.22f, hh), new Vector2(w * 0.5f, hh), new Vector2(w * 0.32f, 0.1f), new Vector2(-w * 0.32f, 0.1f), new Vector2(-w * 0.5f, hh), new Vector2(-w * 0.5f - 0.22f, hh) }, lt - 0.03f, default, 0.02f);
                    if (f.B("reja") && i % 2 == 0)
                    {
                        for (int k = 0; k < 6; k++) Bx(met, new Vector3(0f, hh + 0.015f, z - lt * 0.5f + lt * (k + 0.5f) / 6f), new Vector3(w + 0.16f, 0.04f, 0.06f));
                        for (int s = -1; s <= 1; s += 2) Bx(met, new Vector3(s * w * 0.45f, hh + 0.01f, z), new Vector3(0.06f, 0.035f, lt - 0.08f));
                    }
                }
                c.Caja(extra, new Vector3(0f, 0.13f, 0f), new Vector3(w * 0.66f, 0.06f, largo - 0.05f), 0.01f);
            }
            else   // vertedero escalonado
            {
                float w = f.Ancho - 0.6f;
                int n = f.I("escalones", 4);
                float paso = largo / n, he = (alto - 0.3f) / n;
                for (int i = 0; i < n; i++)
                {
                    float yy = he * (n - i), z = -largo * 0.5f + paso * (i + 0.5f);
                    c.Caja(horm, new Vector3(0f, yy * 0.5f, z), new Vector3(w, yy, paso + 0.02f), 0.05f);
                    for (int s = -1; s <= 1; s += 2) c.Caja(horm, new Vector3(s * (w * 0.5f + 0.15f), (yy + 0.3f) * 0.5f, z), new Vector3(0.32f, yy + 0.3f, paso + 0.02f), 0.04f);
                    c.Caja(extra, new Vector3(0f, yy + 0.02f, z), new Vector3(w * 0.55f, 0.05f, paso), 0.01f);
                }
                Cano(oscuro, new Vector3(0f, alto - 0.3f + r * 1.2f, -largo * 0.5f - 0.1f), r, 1f);
                c.Caja(horm, new Vector3(0f, (alto - 0.3f) * 0.5f, -largo * 0.5f - 0.35f), new Vector3(w + 0.6f, alto - 0.3f, 0.7f), 0.05f);
                c.Caja(horm, new Vector3(0f, 0.08f, largo * 0.5f + 0.5f), new Vector3(w + 0.6f, 0.16f, 1f), 0.04f);
            }
        }
    }
}
