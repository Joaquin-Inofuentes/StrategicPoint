using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Casilleros y cajas fuertes. E: columnas(1..4), filas(1..4), puerta(rejilla|lisa|malla|volante|teclado), base(ninguna|patas|zocalo|banco|ruedas),
    // techo(plano|inclinado|cornisa|domo), encima(nada|casco|cajas|foco|conducto), porte(alto|medio|bajo).
    [FamiliaMil("casilleros", "suministro")]
    public sealed class Familia_Casilleros : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            int cols = Mathf.Clamp(f.Entero("columnas", 2), 1, 4), filas = Mathf.Clamp(f.Entero("filas", 1), 1, 4);
            string puerta = f.Texto("puerta", "rejilla"), bas = f.Texto("base", "zocalo"), techo = f.Texto("techo", "plano"), encima = f.Texto("encima", "nada"), porte = f.Texto("porte", "alto");
            float h = porte == "alto" ? 1.8f : porte == "medio" ? 1.25f : 0.8f, d = porte == "bajo" ? 0.65f : 0.5f;
            float cw = puerta == "volante" ? 0.72f : puerta == "malla" ? 0.55f : 0.42f;
            float w = cols * cw + 0.06f;
            float y0 = bas == "ninguna" ? 0f : bas == "patas" ? 0.22f : bas == "banco" ? 0.4f : bas == "ruedas" ? 0.18f : 0.1f;
            float y1 = y0 + h; var p = Mat.Acento; var z = Mat.MetalOscuro;
            float t = puerta == "volante" ? 0.08f : 0.03f;

            // carcasa abierta al frente
            c.Caja(p, new Vector3(0f, y0 + h / 2, -d / 2 + 0.02f), new Vector3(w, h, 0.04f));
            c.Simetrico(s => c.Caja(p, new Vector3(s * (w - t) / 2, y0 + h / 2, 0f), new Vector3(t, h, d), 0.01f));
            c.Caja(p, new Vector3(0f, y0 + t / 2, 0f), new Vector3(w, t, d), 0.008f);
            c.Caja(p, new Vector3(0f, y1 - t / 2, 0f), new Vector3(w, t, d), 0.008f);
            for (int i = 1; i < cols; i++) c.Caja(p, new Vector3(-w / 2 + 0.03f + i * cw, y0 + h / 2, -0.01f), new Vector3(0.025f, h - t, d - 0.04f));
            float fh = (h - t * 2f) / filas;
            float bis = cols * filas > 6 ? 0f : 0.012f;
            for (int j = 1; j < filas; j++) c.Caja(p, new Vector3(0f, y0 + t + j * fh, -0.01f), new Vector3(w - t, 0.025f, d - 0.04f));

            var cont = c.NuevoGrupo("Contenido", new Vector3(0f, y0, 0f), Mov.Muestra);
            c.En(cont, () => c.Caja(Mat.Oliva, new Vector3(-w / 2 + 0.03f + cw / 2, y0 + t + fh * 0.18f, 0f), new Vector3(cw * 0.6f, fh * 0.36f, d * 0.55f), 0.03f));

            float zp = d / 2 + 0.005f;
            for (int i = 0; i < cols; i++)
                for (int j = 0; j < filas; j++)
                {
                    float x = -w / 2 + 0.03f + (i + 0.5f) * cw, y = y0 + t + (j + 0.5f) * fh, pw = cw - 0.035f, ph = fh - 0.035f;
                    // solo la primera puerta (arriba a la izquierda) se abre
                    Grupo g = c.Actual;
                    if (i == 0 && j == filas - 1) g = c.NuevoGrupo("Puerta", new Vector3(x - pw / 2, y, zp), Mov.Rota, Vector3.up, -105f);
                    c.En(g, () =>
                    {
                        if (puerta == "malla")
                        {
                            c.Simetrico(s => c.Caja(z, new Vector3(x + s * (pw / 2 - 0.02f), y, zp), new Vector3(0.04f, ph, 0.035f)));
                            c.Simetrico(s => c.Caja(z, new Vector3(x, y + s * (ph / 2 - 0.02f), zp), new Vector3(pw, 0.04f, 0.035f)));
                            for (int k = 1; k < 4; k++) c.Caja(Mat.Acero, new Vector3(x - pw / 2 + k * pw / 4f, y, zp), new Vector3(0.014f, ph, 0.012f));
                            for (int k = 1; k < 4; k++) c.Caja(Mat.Acero, new Vector3(x, y - ph / 2 + k * ph / 4f, zp), new Vector3(pw, 0.014f, 0.014f));
                        }
                        else
                        {
                            c.Caja(p, new Vector3(x, y, zp), new Vector3(pw, ph, puerta == "volante" ? 0.08f : 0.03f), bis);
                            if (puerta == "rejilla")
                            {
                                for (int k = 0; k < 3; k++) c.Caja(Mat.Negro, new Vector3(x, y + ph * 0.32f - k * Mathf.Min(0.055f, ph * 0.11f), zp + 0.017f), new Vector3(pw * 0.6f, Mathf.Min(0.022f, ph * 0.05f), 0.008f));
                                c.Caja(Mat.Acero, new Vector3(x + pw * 0.3f, y - ph * 0.08f, zp + 0.035f), new Vector3(0.035f, Mathf.Min(0.14f, ph * 0.3f), 0.04f), 0.01f);
                            }
                            else if (puerta == "lisa")
                            {
                                c.Caja(z, new Vector3(x, y + ph * 0.25f, zp + 0.02f), new Vector3(pw * 0.45f, Mathf.Min(0.08f, ph * 0.2f), 0.012f));
                                c.Cilindro(Mat.Laton, new Vector3(x + pw * 0.3f, y - ph * 0.05f, zp + 0.035f), 0.035f, 0.04f, Eje.Z, 6);
                            }
                            else if (puerta == "teclado")
                            {
                                float kw = Mathf.Min(pw * 0.45f, 0.18f), kh = Mathf.Min(ph * 0.55f, 0.24f);
                                c.Caja(z, new Vector3(x + pw * 0.14f, y, zp + 0.025f), new Vector3(kw, kh, 0.025f), bis * 0.6f);
                                c.Caja(Mat.LuzRoja, new Vector3(x + pw * 0.14f, y + kh * 0.3f, zp + 0.04f), new Vector3(kw * 0.7f, kh * 0.2f, 0.01f));
                                for (int k = 0; k < 3; k++) c.Caja(Mat.Blanco, new Vector3(x + pw * 0.14f + (k - 1) * kw * 0.28f, y - kh * 0.18f, zp + 0.04f), new Vector3(kw * 0.18f, kh * 0.34f, 0.01f));
                            }
                            else
                            {
                                float r = Mathf.Min(pw, ph) * 0.24f; var o = new Vector3(x + pw * 0.05f, y, zp + 0.11f);
                                c.Anillo(Mat.Acero, o, r, 0.035f, Eje.Z, 12, 4);
                                c.Repetir(3, k => { var v = Quaternion.Euler(0f, 0f, k * 60f) * new Vector3(r, 0f, 0f); c.Barra(Mat.Acero, o - v, o + v, 0.013f, 5); });
                                c.Cilindro(Mat.Laton, o - new Vector3(0f, 0f, 0.035f), r * 0.3f, 0.09f, Eje.Z, 8);
                                c.Simetrico(s => c.Cilindro(z, new Vector3(x - pw / 2 + 0.03f, y + s * ph * 0.32f, zp + 0.05f), 0.03f, ph * 0.16f, Eje.Y, 8));
                            }
                        }
                    });
                }

            if (bas == "zocalo") c.Caja(z, new Vector3(0f, 0.052f, -0.02f), new Vector3(w - 0.04f, 0.104f, d - 0.06f), 0.01f);
            else if (bas == "patas") c.Simetrico(sx => c.Simetrico(sz => { c.Barra(z, new Vector3(sx * (w / 2 - 0.05f), y0 + 0.02f, sz * (d / 2 - 0.06f)), new Vector3(sx * (w / 2 + 0.03f), 0.02f, sz * (d / 2 - 0.02f)), 0.03f, 8); }));
            else if (bas == "ruedas") c.Simetrico(sx => c.Simetrico(sz => { c.Cilindro(Mat.Goma, new Vector3(sx * (w / 2 - 0.08f), 0.08f, sz * (d / 2 - 0.06f)), 0.08f, 0.07f, Eje.X, 10); c.Caja(z, new Vector3(sx * (w / 2 - 0.08f), 0.14f, sz * (d / 2 - 0.06f)), new Vector3(0.11f, 0.09f, 0.06f)); }));
            else if (bas == "banco")
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.34f, d / 2 + 0.22f), new Vector3(w + 0.2f, 0.07f, 0.34f), 0.02f);
                c.Simetrico(s => { c.Caja(z, new Vector3(s * (w / 2 - 0.05f), 0.16f, d / 2 + 0.22f), new Vector3(0.06f, 0.32f, 0.26f), 0.01f); c.Caja(z, new Vector3(s * (w / 2 - 0.05f), 0.2f, 0f), new Vector3(0.06f, 0.4f, d - 0.06f), 0.01f); c.Caja(z, new Vector3(s * (w / 2 - 0.05f), 0.04f, d / 2), new Vector3(0.06f, 0.08f, 0.5f)); });
            }

            float yt = y1;
            if (techo == "inclinado") { c.Perfil(p, new[] { new Vector2(-d / 2, y1), new Vector2(d / 2, y1), new Vector2(-d / 2, y1 + 0.3f) }, w); yt = y1 + 0.14f; }
            else if (techo == "cornisa") { c.Caja(z, new Vector3(0f, y1 + 0.04f, 0.02f), new Vector3(w + 0.14f, 0.08f, d + 0.12f), 0.025f); c.Caja(p, new Vector3(0f, y1 + 0.12f, 0f), new Vector3(w * 0.85f, 0.09f, d * 0.8f), 0.03f); yt = y1 + 0.165f; }
            else if (techo == "domo") { c.Frente(p, new[] { new Vector2(-w / 2, y1), new Vector2(w / 2, y1), new Vector2(w * 0.34f, y1 + 0.17f), new Vector2(0f, y1 + 0.24f), new Vector2(-w * 0.34f, y1 + 0.17f) }, d); yt = y1 + 0.21f; }

            if (encima == "casco") { var q = new Vector3(w * 0.18f, yt - 0.01f, 0f); c.Cupula(Mat.Oliva, q, 0.17f, 0.16f, 10, 3); c.Cilindro(Mat.Oliva, q + new Vector3(0f, 0.012f, 0f), 0.2f, 0.025f, Eje.Y, 10); }
            else if (encima == "cajas") { c.Caja(Mat.Madera, new Vector3(-w * 0.18f, yt + 0.13f, 0f), new Vector3(0.36f, 0.26f, 0.32f), 0.015f); c.Caja(Mat.Oliva, new Vector3(w * 0.22f, yt + 0.09f, 0.02f), new Vector3(0.26f, 0.18f, 0.28f), 0.02f, new Vector3(0f, 18f, 0f)); c.Caja(Mat.Madera, new Vector3(-w * 0.15f, yt + 0.34f, 0f), new Vector3(0.26f, 0.16f, 0.24f), 0.012f, new Vector3(0f, -15f, 0f)); }
            else if (encima == "foco") { c.Barra(z, new Vector3(0f, yt - 0.02f, -0.1f), new Vector3(0f, yt + 0.22f, -0.1f), 0.03f, 8); c.Cono(z, new Vector3(0f, yt + 0.26f, -0.02f), 0.06f, 0.12f, 0.18f, Eje.Z, 10); c.Cilindro(Mat.LuzAmbar, new Vector3(0f, yt + 0.26f, 0.075f), 0.095f, 0.02f, Eje.Z, 10); }
            else if (encima == "conducto") { c.Cable(Mat.Acero, 0.075f, 8, new Vector3(-w * 0.25f, yt - 0.02f, -0.05f), new Vector3(-w * 0.25f, yt + 0.4f, -0.05f), new Vector3(w / 2 + 0.25f, yt + 0.4f, -0.05f)); c.Cilindro(z, new Vector3(w / 2 + 0.27f, yt + 0.4f, -0.05f), 0.1f, 0.06f, Eje.X, 10); }
            c.Colision(new Vector3(0f, y1 / 2, 0f), new Vector3(w, y1, d + 0.05f));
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
