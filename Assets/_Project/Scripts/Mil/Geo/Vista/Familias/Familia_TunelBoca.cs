using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Boca de túnel mirando a +Z, transitable. E: arco (medio|rebajado|recto|herradura|trapecio), bocas (1|2), remate
    // (plano|hastial|escalonado|curvo|roca|almenas), aletas (no|rectas|escalonadas), monte (no|tierra|roca), via (no|riel|asfalto)
    [FamiliaMil("tunel_boca", "vial")]
    public sealed class Familia_TunelBoca : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string arco = f.S("arco", "medio"), remate = f.S("remate", "plano"), aletas = f.S("aletas", "no");
            string monte = f.S("monte", "no"), via = f.S("via", "asfalto");
            int bocas = f.I("bocas", 1);
            float luz = f.F("luz", 5f), h = f.F("h", 4.5f), ancho = f.F("frente", 9f), alto = f.F("muro", 6.5f), prof = f.F("prof", 4f);
            string muro = c.Mat("m1", "piedra"), orla = c.Mat("m2", "hormigon"), suelo = c.Mat("m3", "asfalto"), tierra = c.Mat("m4", "tierra");
            var azar = c.Azar(2);
            void Bx(string mat, Vector3 pos, Vector3 tam) => c.Pieza(MallasMil.BiselRedondo(tam, 0f, 0), mat, pos);

            // Contorno del hueco, de la base izquierda a la base derecha pasando por arriba, centrado en x = 0.
            Vector2[] Hueco(float a, float alt)
            {
                var p = new List<Vector2>();
                float m = a * 0.5f;
                if (arco == "recto") { p.Add(new Vector2(-m, 0f)); p.Add(new Vector2(-m, alt - 0.3f)); p.Add(new Vector2(-m + 0.3f, alt)); p.Add(new Vector2(m - 0.3f, alt)); p.Add(new Vector2(m, alt - 0.3f)); p.Add(new Vector2(m, 0f)); }
                else if (arco == "trapecio") { p.Add(new Vector2(-m, 0f)); p.Add(new Vector2(-m, alt * 0.55f)); p.Add(new Vector2(-m * 0.45f, alt)); p.Add(new Vector2(m * 0.45f, alt)); p.Add(new Vector2(m, alt * 0.55f)); p.Add(new Vector2(m, 0f)); }
                else if (arco == "herradura")
                {
                    float r = m * 1.12f, cy = alt - r;
                    p.Add(new Vector2(-m * 0.9f, 0f));
                    for (int i = 0; i <= 12; i++) { float g = Mathf.Lerp(200f, -20f, i / 12f) * Mathf.Deg2Rad; p.Add(new Vector2(Mathf.Cos(g) * r, cy + Mathf.Sin(g) * r)); }
                    p.Add(new Vector2(m * 0.9f, 0f));
                }
                else
                {
                    float fl = arco == "rebajado" ? a * 0.22f : m;
                    p.Add(new Vector2(-m, 0f));
                    for (int i = 0; i <= 10; i++) { float g = Mathf.PI * (1f - i / 10f); p.Add(new Vector2(Mathf.Cos(g) * m, alt - fl + Mathf.Sin(g) * fl)); }
                    p.Add(new Vector2(m, 0f));
                }
                return p.ToArray();
            }

            float sep = bocas > 1 ? luz + 1.2f : 0f;
            var centros = bocas > 1 ? new[] { -sep * 0.5f, sep * 0.5f } : new[] { 0f };
            var hueco = Hueco(luz, h);

            // Paño frontal con las muescas de las bocas y el remate.
            var cont = new List<Vector2> { new Vector2(-ancho * 0.5f, 0f) };
            foreach (float x in centros) foreach (var q in hueco) cont.Add(q + new Vector2(x, 0f));
            cont.Add(new Vector2(ancho * 0.5f, 0f));
            float W = ancho * 0.5f;
            if (remate == "hastial") { cont.Add(new Vector2(W, alto - 1.2f)); cont.Add(new Vector2(0f, alto + 1f)); cont.Add(new Vector2(-W, alto - 1.2f)); }
            else if (remate == "escalonado")
                foreach (var q in new[] { new Vector2(1f, -2f), new Vector2(0.68f, -2f), new Vector2(0.68f, -1f), new Vector2(0.36f, -1f), new Vector2(0.36f, 0f), new Vector2(-0.36f, 0f), new Vector2(-0.36f, -1f), new Vector2(-0.68f, -1f), new Vector2(-0.68f, -2f), new Vector2(-1f, -2f) })
                    cont.Add(new Vector2(q.x * W, alto + q.y * 0.8f));
            else if (remate == "curvo")
                for (int i = 0; i <= 10; i++) { float g = Mathf.PI * i / 10f; cont.Add(new Vector2(Mathf.Cos(g) * W, alto - 1.8f + Mathf.Sin(g) * 1.8f)); }
            else if (remate == "roca")
                for (int i = 0; i <= 8; i++) cont.Add(new Vector2(W - ancho * i / 8f, alto + azar.Azar(-1.1f, 0.6f)));
            else { cont.Add(new Vector2(W, alto)); cont.Add(new Vector2(-W, alto)); }
            c.Extrusion(muro, new Vector3(0f, 0f, -0.45f), cont.ToArray(), 0.9f, default, 0.05f);

            if (remate == "plano") c.Caja(orla, new Vector3(0f, alto + 0.17f, -0.35f), new Vector3(ancho + 0.5f, 0.36f, 1.3f), 0.08f);
            if (remate == "almenas")
            {
                c.Caja(orla, new Vector3(0f, alto + 0.1f, -0.4f), new Vector3(ancho + 0.3f, 0.24f, 1.15f), 0.05f);
                int n = Mathf.RoundToInt(ancho / 1.5f);
                for (int i = 0; i <= n; i++) c.Caja(muro, new Vector3(-W + 0.35f + (ancho - 0.7f) * i / n, alto + 0.6f, -0.3f), new Vector3(0.7f, 0.8f, 0.6f), 0.06f);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(muro, new Vector3(s * (W + 0.3f), (alto + 1.6f) * 0.5f, -0.45f), 0.8f, alto + 1.6f, default, 12);
            }
            if (remate == "escalonado")
                for (int k = -1; k <= 1; k++) c.Caja(orla, new Vector3(k * W * 0.68f * 1.22f, alto + (k == 0 ? 0.08f : -1.52f), -0.4f), new Vector3(k == 0 ? W * 0.76f : W * 0.34f, 0.18f, 1.1f), 0.04f);
            if (remate == "hastial")
                for (int s = -1; s <= 1; s += 2) c.Barrido(orla, new[] { new Vector2(-0.55f, -0.1f), new Vector2(0.55f, -0.1f), new Vector2(0.55f, 0.2f), new Vector2(-0.55f, 0.2f) }, new[] { new Vector3(s * (W + 0.2f), alto - 1.25f, -0.4f), new Vector3(0f, alto + 1f, -0.4f) });

            foreach (float x in centros)
            {
                // Orla (dovelas) y revestimiento interior.
                var exterior = Hueco(luz + 0.8f, h + 0.4f);
                var aro = new List<Vector2>(hueco);
                for (int i = exterior.Length - 1; i >= 0; i--) aro.Add(exterior[i]);
                c.Extrusion(orla, new Vector3(x, 0f, 0.08f), aro.ToArray(), 0.22f, default, 0.03f);
                var inner = Hueco(luz + 0.5f, h + 0.25f);
                var rev = new List<Vector2>(hueco);
                for (int i = inner.Length - 1; i >= 0; i--) rev.Add(inner[i]);
                c.Extrusion(suelo, new Vector3(x, 0f, -0.8f - prof * 0.5f), rev.ToArray(), prof, default, 0f);
                c.Extrusion(suelo, new Vector3(x, 0f, -0.75f - prof), Hueco(luz + 0.3f, h + 0.15f), 0.12f, default, 0f);
                using (c.Detalle())
                    if (arco == "medio" || arco == "rebajado" || arco == "herradura")
                        c.Extrusion(muro, new Vector3(x, h + 0.2f, 0.14f), new[] { new Vector2(-0.22f, -0.35f), new Vector2(0.22f, -0.35f), new Vector2(0.36f, 0.45f), new Vector2(-0.36f, 0.45f) }, 0.26f);
                if (via == "riel")
                    for (int s = -1; s <= 1; s += 2) Bx(orla, new Vector3(x + s * 0.72f, 0.14f, 1.2f - (prof + 2f) * 0.5f), new Vector3(0.09f, 0.14f, prof + 2f));
                if (via != "no") c.Caja(suelo, new Vector3(x, 0.04f, 1.2f - (prof + 2f) * 0.5f), new Vector3(luz * (arco == "herradura" ? 0.9f : 1f), 0.08f, prof + 2f), 0.01f);
            }

            float borde = remate == "almenas" ? W + 0.9f : W;
            if (aletas != "no")
                for (int s = -1; s <= 1; s += 2)
                {
                    using (c.Grupo(new Vector3(s * borde, 0f, -0.3f), new Vector3(0f, -s * f.F("abre", 35f), 0f)))
                    {
                        float l = f.F("largo_aleta", 4f), y0 = alto * 0.75f;
                        if (aletas == "rectas")
                            c.Extrusion(muro, Vector3.zero, s > 0 ? new[] { new Vector2(-0.2f, 0f), new Vector2(l, 0f), new Vector2(l, 0.9f), new Vector2(-0.2f, y0) }
                                : new[] { new Vector2(-l, 0f), new Vector2(0.2f, 0f), new Vector2(0.2f, y0), new Vector2(-l, 0.9f) }, 0.7f, default, 0.05f);
                        else
                            for (int i = 0; i < 3; i++)
                            {
                                float yy = y0 * (1f - i * 0.3f);
                                c.Caja(muro, new Vector3(s * (l * (i + 0.5f) / 3f), yy * 0.5f, 0f), new Vector3(l / 3f + 0.05f, yy, 0.75f), 0.05f);
                                c.Caja(orla, new Vector3(s * (l * (i + 0.5f) / 3f), yy + 0.08f, 0f), new Vector3(l / 3f + 0.1f, 0.18f, 0.95f), 0.04f);
                            }
                    }
                }

            if (monte != "no")
            {
                string mm = monte == "roca" ? muro : tierra;
                float zc = -0.8f - prof * 0.5f;
                // Las rocas quedan fuera del paso: laterales corridos según la luz y la de arriba apoyada sobre el dintel.
                float libre = centros[centros.Length - 1] + luz * 0.5f + 0.25f;
                float rx = Mathf.Clamp((W * 0.9f - libre) / 1.18f, W * 0.4f, W * 0.55f);
                for (int s = -1; s <= 1; s += 2)
                    c.Roca(mm, new Vector3(s * Mathf.Max(W * 0.9f, libre + rx * 1.18f), h * 0.45f, zc), new Vector3(rx, h * 1.18f, prof * 0.55f), s + 3, 0.18f, default, 0.55f, 2);
                float base_ = h + 0.2f, ry = (alto - base_) * 0.6f + 1.6f;
                c.Roca(mm, new Vector3(0f, base_ + ry * 0.25f, zc), new Vector3(W * 1.2f, ry, prof * 0.52f), 9, 0.14f, default, 0.75f, 2);
            }

            // Colisión: dos estribos y el dintel; el paso queda libre.
            float ext = centros[centros.Length - 1] + luz * 0.5f, lado = W - ext;
            float zf = -0.45f - prof * 0.5f, pz = prof + 0.9f;
            c.ColisionCaja(new Vector3(-ext - lado * 0.5f, alto * 0.5f, zf), new Vector3(lado, alto, pz));
            c.ColisionCaja(new Vector3(ext + lado * 0.5f, alto * 0.5f, zf), new Vector3(lado, alto, pz));
            c.ColisionCaja(new Vector3(0f, (alto + h) * 0.5f, zf), new Vector3(ext * 2f, alto - h, pz));
        }
    }
}
