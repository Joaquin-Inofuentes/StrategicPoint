using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Expendedoras. E: cuerpo(alta|ancha|doble|redonda|inclinada|mostrador), frente(vitrina|latas|botones|pantalla|espiral),
    // copete(ninguno|cartel|domo|alero|antena), base(zocalo|patas|ruedas|pedestal), lateral(ninguno|bidon|fichero|manguera|caja).
    [FamiliaMil("maquinas_expendedoras", "suministro")]
    public sealed class Familia_MaquinasExpendedoras : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string cuerpo = f.Texto("cuerpo", "alta"), frente = f.Texto("frente", "vitrina"), copete = f.Texto("copete", "ninguno"), bas = f.Texto("base", "zocalo"), lat = f.Texto("lateral", "ninguno");
            float w = 0.95f, h = 1.75f, d = 0.7f;
            if (cuerpo == "ancha") { w = 1.5f; h = 1.6f; }
            else if (cuerpo == "doble") { w = 1.7f; h = 1.7f; }
            else if (cuerpo == "redonda") { w = d = 0.9f; h = 1.6f; }
            else if (cuerpo == "inclinada") { w = 0.9f; h = 1.65f; }
            else if (cuerpo == "mostrador") { w = 1.4f; h = 1.1f; }
            float y0 = bas == "zocalo" ? 0.08f : bas == "patas" ? 0.24f : bas == "ruedas" ? 0.22f : 0.34f;
            float y1 = y0 + h, zf = d / 2; var p = Mat.Acento; var z = Mat.MetalOscuro;

            if (cuerpo == "alta" || cuerpo == "ancha") c.Caja(p, new Vector3(0f, y0 + h / 2, 0f), new Vector3(w, h, d), 0.07f);
            else if (cuerpo == "doble")
            {
                c.Caja(p, new Vector3(-w * 0.21f, y0 + h / 2, 0f), new Vector3(w * 0.58f, h, d), 0.06f);
                c.Caja(p, new Vector3(w * 0.3f, y0 + h * 0.39f, 0f), new Vector3(w * 0.4f, h * 0.78f, d - 0.06f), 0.06f);
                zf = d / 2;
            }
            else if (cuerpo == "redonda")
            {
                c.Cilindro(p, new Vector3(0f, y0 + h / 2, 0f), w / 2, h, Eje.Y, 14);
                c.Tubo(z, new Vector3(0f, y0 + 0.08f, 0f), w / 2 + 0.03f, w / 2 - 0.03f, 0.1f, Eje.Y, 14);
                c.Tubo(z, new Vector3(0f, y1 - 0.08f, 0f), w / 2 + 0.03f, w / 2 - 0.03f, 0.1f, Eje.Y, 14);
                c.Caja(p, new Vector3(0f, y0 + h / 2, w * 0.36f), new Vector3(w * 0.72f, h * 0.76f, 0.22f), 0.04f);
                zf = w * 0.36f + 0.11f;
            }
            else if (cuerpo == "inclinada")
            {
                c.Perfil(p, new[] { new Vector2(-d / 2, y0), new Vector2(d / 2 + 0.22f, y0), new Vector2(d / 2 + 0.22f, y0 + 0.5f), new Vector2(d / 2, y0 + 0.62f), new Vector2(d / 2, y1 - 0.25f), new Vector2(d / 2 - 0.2f, y1), new Vector2(-d / 2, y1) }, w, 0f, 0.95f);
            }
            else
            {
                c.Caja(p, new Vector3(0f, y0 + h / 2, -0.05f), new Vector3(w, h, d - 0.1f), 0.05f);
                c.Caja(Mat.Madera, new Vector3(0f, y1 + 0.03f, 0.04f), new Vector3(w + 0.14f, 0.08f, d + 0.12f), 0.025f);
                zf = d / 2 - 0.1f;
            }

            // frente
            float fw = Mathf.Min(w * 0.66f, 1.05f), fh = cuerpo == "mostrador" ? h * 0.55f : h * 0.56f;
            float fx = cuerpo == "doble" ? -w * 0.21f : cuerpo == "redonda" || cuerpo == "mostrador" ? 0f : -w * 0.1f;
            if (cuerpo == "doble") fw = w * 0.46f;
            if (cuerpo == "redonda") fw = w * 0.58f;
            float fy = cuerpo == "mostrador" ? y0 + h * 0.62f : y1 - fh / 2 - 0.14f;
            c.Caja(z, new Vector3(fx, fy, zf), new Vector3(fw + 0.08f, fh + 0.08f, 0.04f), 0.012f);
            c.Caja(frente == "pantalla" ? Mat.LuzCian : Mat.Negro, new Vector3(fx, fy, zf + 0.018f), new Vector3(fw, fh, 0.02f));
            float zi = zf + 0.05f;
            if (frente == "vitrina")
                for (int j = 0; j < 3; j++)
                {
                    float y = fy - fh / 2 + (j + 0.1f) * fh / 3f;
                    c.Caja(Mat.Acero, new Vector3(fx, y, zi), new Vector3(fw, 0.025f, 0.07f));
                    for (int i = 0; i < 4; i++) c.Caja((i + j) % 3 == 0 ? Mat.Rojo : (i + j) % 3 == 1 ? Mat.Amarillo : Mat.Verde, new Vector3(fx + (i - 1.5f) * fw / 4.3f, y + fh * 0.11f, zi), new Vector3(fw / 7f, fh * 0.19f, 0.06f), 0.012f);
                }
            else if (frente == "latas")
                for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++)
                    {
                        var q = new Vector3(fx + (i - 1) * fw / 3f, fy + (j - 1) * fh / 3f, zi);
                        c.Cilindro((i + j) % 2 == 0 ? Mat.Rojo : Mat.Blanco, q, Mathf.Min(fw / 7f, fh / 8f), 0.08f, Eje.Z, 8);
                    }
            else if (frente == "botones")
                for (int j = 0; j < 4; j++)
                {
                    float y = fy + (j - 1.5f) * fh / 4.3f;
                    c.Caja(j % 2 == 0 ? Mat.Blanco : Mat.Amarillo, new Vector3(fx - fw * 0.1f, y, zi), new Vector3(fw * 0.68f, fh / 6f, 0.07f), 0.022f);
                    c.Cilindro(Mat.LuzVerde, new Vector3(fx + fw * 0.36f, y, zi), 0.035f, 0.06f, Eje.Z, 8);
                }
            else if (frente == "pantalla")
            {
                c.Caja(Mat.Rojo, new Vector3(fx, fy + fh * 0.12f, zi - 0.015f), new Vector3(fw * 0.16f, fh * 0.42f, 0.02f));
                c.Caja(Mat.Rojo, new Vector3(fx, fy + fh * 0.12f, zi - 0.015f), new Vector3(fw * 0.46f, fh * 0.14f, 0.022f));
                c.Caja(z, new Vector3(fx, fy - fh / 2 - 0.02f, zf + 0.1f), new Vector3(fw * 0.8f, 0.04f, 0.2f), 0.012f, new Vector3(18f, 0f, 0f));
            }
            else
                for (int i = 0; i < 3; i++)
                {
                    float x = fx + (i - 1) * fw / 3f;
                    c.Tubo(Mat.Vidrio, new Vector3(x, fy + 0.08f, zi + 0.05f), fw / 7.5f, fw / 7.5f - 0.02f, fh * 0.65f, Eje.Y, 10);
                    c.Cilindro(i == 0 ? Mat.Rojo : i == 1 ? Mat.Amarillo : Mat.Verde, new Vector3(x, fy - 0.01f, zi + 0.05f), fw / 8.5f, fh * 0.45f, Eje.Y, 8);
                    c.Cilindro(Mat.Acero, new Vector3(x, fy - fh * 0.31f, zi + 0.05f), fw / 7f, 0.09f, Eje.Y, 10);
                }

            // panel de pago y salida
            float px = cuerpo == "doble" ? w * 0.3f : cuerpo == "ancha" || cuerpo == "alta" || cuerpo == "inclinada" ? w * 0.36f : w * 0.34f;
            float pz = cuerpo == "doble" ? d / 2 - 0.02f : cuerpo == "redonda" ? zf - 0.02f : zf;
            if (cuerpo == "redonda") px = w * 0.3f;
            float py = y0 + Mathf.Min(h * 0.55f, 1f);
            c.Caja(Mat.Acero, new Vector3(px, py, pz + 0.01f), new Vector3(0.14f, 0.34f, 0.04f), 0.012f);
            c.Caja(Mat.LuzAmbar, new Vector3(px, py + 0.1f, pz + 0.035f), new Vector3(0.09f, 0.06f, 0.015f));
            c.Caja(z, new Vector3(px, py - 0.07f, pz + 0.035f), new Vector3(0.025f, 0.09f, 0.015f));
            float sy = cuerpo == "mostrador" ? y0 + 0.17f : y0 + 0.27f, sz = cuerpo == "inclinada" ? d / 2 + 0.22f : zf;
            var luz = c.NuevoGrupo("Producto", new Vector3(fx, sy, sz), Mov.Muestra);
            c.En(luz, () => c.Cilindro(Mat.LuzVerde, new Vector3(fx, sy - 0.03f, sz + 0.07f), 0.05f, 0.18f, Eje.X, 8));
            c.Caja(Mat.Negro, new Vector3(fx, sy, sz), new Vector3(fw * 0.72f, 0.2f, 0.03f));
            var tapa = c.NuevoGrupo("Compuerta", new Vector3(fx, sy + 0.1f, sz + 0.03f), Mov.Rota, Vector3.right, -70f);
            c.En(tapa, () => c.Caja(Mat.Acero, new Vector3(fx, sy, sz + 0.03f), new Vector3(fw * 0.68f, 0.17f, 0.02f), 0.008f));

            float yt = cuerpo == "mostrador" ? y1 + 0.07f : y1;
            float tx = cuerpo == "doble" ? -w * 0.21f : 0f, tw = cuerpo == "doble" ? w * 0.58f : w;
            float tz = cuerpo == "inclinada" ? -0.1f : 0f;
            if (copete == "cartel")
            {
                if (cuerpo == "mostrador") c.Simetrico(s => c.Barra(z, new Vector3(s * w * 0.4f, yt - 0.02f, -0.2f), new Vector3(s * w * 0.4f, yt + 0.45f, -0.2f), 0.025f, 8));
                float yc = cuerpo == "mostrador" ? yt + 0.55f : yt + 0.17f;
                c.Caja(z, new Vector3(tx, yc, tz - 0.1f), new Vector3(tw * 1.08f, 0.34f, 0.16f), 0.04f);
                c.Caja(Mat.LuzAmbar, new Vector3(tx, yc, tz - 0.015f), new Vector3(tw * 0.9f, 0.2f, 0.025f));
            }
            else if (copete == "domo")
            {
                c.Cupula(Mat.Vidrio, new Vector3(tx, yt, tz), Mathf.Min(tw, d) * 0.45f, 0.36f, 12, 4);
                c.Esfera(Mat.Rojo, new Vector3(tx, yt + 0.4f, tz), 0.07f, 8, 4);
            }
            else if (copete == "alero")
            {
                float ya = cuerpo == "mostrador" ? yt + 0.8f : yt + 0.04f;
                if (cuerpo == "mostrador") c.Simetrico(s => c.Barra(z, new Vector3(s * w * 0.46f, yt - 0.02f, -0.25f), new Vector3(s * w * 0.46f, ya, -0.25f), 0.025f, 8));
                for (int i = 0; i < 6; i++) c.Caja(i % 2 == 0 ? Mat.Rojo : Mat.Blanco, new Vector3(tx + (i - 2.5f) * tw * 1.14f / 6f, ya, 0.18f), new Vector3(tw * 1.14f / 6f, 0.05f, d + 0.3f), 0f, new Vector3(16f, 0f, 0f));
            }
            else if (copete == "antena")
            {
                c.Barra(z, new Vector3(tx - 0.2f, yt - 0.02f, -0.15f), new Vector3(tx - 0.2f, yt + 0.55f, -0.15f), 0.022f, 6);
                c.Esfera(Mat.LuzRoja, new Vector3(tx - 0.2f, yt + 0.57f, -0.15f), 0.055f, 8, 4);
                c.Revolucion(Mat.Blanco, new Vector3(tx + 0.2f, yt + 0.22f, -0.1f), new Vector3(0.2f, 0.5f, 1f), 10, new Vector2(0.02f, -0.06f), new Vector2(0.2f, 0.02f), new Vector2(0.18f, 0.035f), new Vector2(0f, -0.03f));
                c.Barra(z, new Vector3(tx + 0.2f, yt - 0.02f, -0.1f), new Vector3(tx + 0.2f, yt + 0.19f, -0.1f), 0.025f, 6);
            }

            if (bas == "zocalo") c.Caja(z, new Vector3(0f, 0.045f, 0f), new Vector3(w * 0.94f, 0.09f, d * 0.94f), 0.015f);
            else if (bas == "patas") c.Simetrico(sx => c.Simetrico(sv => c.Cono(z, new Vector3(sx * w * 0.36f, y0 / 2 + 0.01f, sv * d * 0.32f), 0.04f, 0.085f, y0 + 0.02f, Eje.Y, 8)));
            else if (bas == "ruedas")
            {
                c.Caja(z, new Vector3(0f, y0 - 0.025f, 0f), new Vector3(w * 0.9f, 0.07f, d * 0.85f), 0.015f);
                c.Simetrico(sx => c.Simetrico(sv => { var q = new Vector3(sx * (w * 0.45f + 0.02f), 0.11f, sv * d * 0.3f); c.Cilindro(Mat.Goma, q, 0.11f, 0.08f, Eje.X, 10); c.Barra(z, q, new Vector3(sx * w * 0.35f, y0, sv * d * 0.3f), 0.03f, 6); }));
            }
            else
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.07f, 0.05f), new Vector3(w + 0.3f, 0.14f, d + 0.35f), 0.03f);
                c.Caja(Mat.Hormigon, new Vector3(0f, y0 / 2 + 0.07f, 0f), new Vector3(w + 0.08f, y0 - 0.12f, d + 0.08f), 0.03f);
            }

            float xs = cuerpo == "redonda" ? w / 2 : w / 2;
            float alto = cuerpo == "doble" ? h * 0.5f : h * 0.6f;
            if (lat == "bidon")
            {
                c.Caja(z, new Vector3(xs + 0.1f, y0 + alto - 0.28f, 0f), new Vector3(0.24f, 0.05f, 0.34f), 0.01f);
                c.Revolucion(Mat.Vidrio, new Vector3(xs + 0.17f, y0 + alto - 0.26f, 0f), Eje.Y, 10, new Vector2(0.15f, 0f), new Vector2(0.17f, 0.05f), new Vector2(0.17f, 0.4f), new Vector2(0.06f, 0.48f), new Vector2(0.06f, 0.54f));
            }
            else if (lat == "fichero")
            {
                c.Caja(Mat.Acero, new Vector3(-xs - 0.14f, y0 + alto, 0.05f), new Vector3(0.3f, 0.55f, 0.4f), 0.04f);
                for (int i = 0; i < 3; i++) c.Caja(z, new Vector3(-xs - 0.14f, y0 + alto - 0.15f + i * 0.15f, 0.26f), new Vector3(0.2f, 0.07f, 0.02f));
            }
            else if (lat == "manguera")
            {
                c.Cable(Mat.Negro, 0.035f, 6, new Vector3(xs - 0.05f, y0 + alto + 0.2f, 0f), new Vector3(xs + 0.22f, y0 + alto + 0.15f, 0.05f), new Vector3(xs + 0.3f, y0 + 0.25f, 0.15f), new Vector3(xs + 0.16f, y0 + 0.35f, 0.28f), new Vector3(xs + 0.14f, y0 + alto - 0.1f, 0.3f));
                c.Caja(Mat.Acero, new Vector3(xs + 0.14f, y0 + alto, 0.3f), new Vector3(0.09f, 0.22f, 0.1f), 0.02f);
            }
            else if (lat == "caja")
            {
                c.Caja(Mat.Madera, new Vector3(xs + 0.28f, 0.17f, 0.05f), new Vector3(0.45f, 0.34f, 0.45f), 0.02f);
                c.Caja(Mat.Madera, new Vector3(xs + 0.25f, 0.48f, 0.02f), new Vector3(0.34f, 0.28f, 0.34f), 0.02f, new Vector3(0f, 20f, 0f));
            }
            Reducir(c.Plano);
        }

        // Deja a lo sumo 6 colores visibles: funde los secundarios en su vecino mas cercano.
        static void Reducir(PlanoDePieza p)
        {
            var cambios = new[] {
                (Mat.Negro, Mat.MetalOscuro), (Mat.Goma, Mat.MetalOscuro), (Mat.Metal, Mat.Acero), (Mat.LuzRoja, Mat.Rojo), (Mat.Cuero, Mat.MaderaOscura),
                (Mat.Laton, Mat.Amarillo), (Mat.LuzAmbar, Mat.Amarillo), (Mat.LuzVerde, Mat.Verde), (Mat.Hormigon, Mat.Acero), (Mat.Vidrio, Mat.LuzCian),
                (Mat.MaderaOscura, Mat.Madera), (Mat.Gris, Mat.Acero), (Mat.Naranja, Mat.Amarillo), (Mat.Verde, Mat.Oliva), (Mat.Blanco, Mat.Acero),
                (Mat.Azul, Mat.LuzCian), (Mat.Madera, Mat.Amarillo), (Mat.Oliva, Mat.MetalOscuro), (Mat.LuzCian, Mat.Acero), (Mat.Amarillo, Mat.Acero) };
            foreach (var (de, a) in cambios)
            {
                var vistos = new System.Collections.Generic.HashSet<int>();
                foreach (var g in p.Grupos) if (!g.OcultoEnReposo) foreach (var k in g.PorMaterial.Keys) vistos.Add(k);
                if (vistos.Count <= 6) return;
                foreach (var g in p.Grupos)
                    if (g.PorMaterial.TryGetValue((int)de, out var m))
                    {
                        var d = g.De(a); int n = d.V.Count;
                        d.V.AddRange(m.V); foreach (var i in m.T) d.T.Add(i + n);
                        g.PorMaterial.Remove((int)de);
                    }
            }
        }
    }
}
