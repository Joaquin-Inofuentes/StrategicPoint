using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Mochilas y bolsos. E: tipo(mochila|asalto|petate|marinero|morral|maletin), cierre(solapa|enrollado|cremallera),
    // bolsillos(ninguno|frontal|laterales|todos|cartucheras), extra(ninguno|esterilla|saco|cantimplora|pala|radio|casco), marco(0|1), correa(hombros|asa|bandolera).
    [FamiliaMil("mochilas_y_bolsos", "suministro")]
    public sealed class Familia_MochilasYBolsos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "mochila"), cierre = f.Texto("cierre", "solapa"), bol = f.Texto("bolsillos", "frontal"), extra = f.Texto("extra", "ninguno"), correa = f.Texto("correa", "hombros");
            var t = Mat.Acento; var cu = Mat.Cuero; var z = Mat.MetalOscuro;
            float w = 0.42f, h = 0.55f, d = 0.26f, y0 = 0f;
            if (tipo == "asalto") { w = 0.32f; h = 0.42f; d = 0.18f; }
            else if (tipo == "petate") { w = 0.75f; h = 0.3f; d = 0.3f; }
            else if (tipo == "marinero") { w = d = 0.34f; h = 0.8f; }
            else if (tipo == "morral") { w = 0.46f; h = 0.3f; d = 0.14f; }
            else if (tipo == "maletin") { w = 0.55f; h = 0.34f; d = 0.2f; }
            if (f.Si("marco")) y0 = 0.1f;
            float y1 = y0 + h;

            if (tipo == "petate")
            {
                c.Cilindro(t, new Vector3(0f, y0 + h / 2, 0f), h / 2, w, Eje.X, 12);
                c.Simetrico(s => c.Cono(t, new Vector3(s * (w / 2 + 0.035f), y0 + h / 2, 0f), s < 0 ? h * 0.3f : h / 2, s < 0 ? h / 2 : h * 0.3f, 0.07f, Eje.X, 12));
                c.Simetrico(s => c.Tubo(cu, new Vector3(s * w * 0.24f, y0 + h / 2, 0f), h / 2 + 0.012f, h / 2 - 0.02f, 0.05f, Eje.X, 12));
            }
            else if (tipo == "marinero")
            {
                // saco de lona: panza caida, pliegues y boca fruncida
                c.Revolucion(t, new Vector3(0f, y0, 0f), Eje.Y, 9, new Vector2(0.17f, 0f), new Vector2(0.235f, h * 0.12f), new Vector2(0.21f, h * 0.38f), new Vector2(0.15f, h * 0.62f), new Vector2(0.17f, h * 0.76f), new Vector2(0.045f, h * 0.9f), new Vector2(0.07f, h * 0.94f), new Vector2(0.15f, h * 1.05f), new Vector2(0.06f, h * 1.01f));
                c.Anillo(cu, new Vector3(0f, y0 + h * 0.905f, 0f), 0.055f, 0.035f, Eje.Y, 10, 4);
                c.Simetrico(s => c.Cable(cu, 0.012f, 5, new Vector3(s * 0.05f, y0 + h * 0.9f, 0.04f), new Vector3(s * 0.14f, y0 + h * 0.84f, 0.14f), new Vector3(s * 0.13f, y0 + h * 0.68f, 0.18f)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + h * 0.5f, 0.175f), new Vector3(0.14f, 0.07f, 0.03f), 0.008f);
            }
            else if (tipo == "mochila")
            {
                c.Perfil(t, new[] { new Vector2(-d / 2, y0), new Vector2(d / 2 - 0.03f, y0), new Vector2(d / 2, y0 + 0.08f), new Vector2(d / 2 - 0.01f, y1 - 0.12f), new Vector2(d / 2 - 0.08f, y1), new Vector2(-d / 2 + 0.04f, y1), new Vector2(-d / 2, y1 - 0.05f) }, w, 0f, 0.86f);
            }
            else if (tipo == "asalto")
            {
                c.Frente(t, new[] { new Vector2(-w / 2, y0), new Vector2(w / 2, y0), new Vector2(w / 2, y0 + h * 0.65f), new Vector2(w * 0.28f, y1), new Vector2(-w * 0.28f, y1), new Vector2(-w / 2, y0 + h * 0.65f) }, d, 0f, 0.88f);
            }
            else if (tipo == "morral")
            {
                c.Frente(t, new[] { new Vector2(-w * 0.43f, y0), new Vector2(w * 0.43f, y0), new Vector2(w / 2, y0 + 0.07f), new Vector2(w / 2, y1), new Vector2(-w / 2, y1), new Vector2(-w / 2, y0 + 0.07f) }, d, 0f, 0.9f);
            }
            else
            {
                c.Caja(t, new Vector3(0f, y0 + h / 2, 0f), new Vector3(w, h, d), 0.05f);
                c.Simetrico(sx => c.Simetrico(sy => c.Caja(z, new Vector3(sx * (w / 2 - 0.03f), y0 + h / 2 + sy * (h / 2 - 0.03f), 0f), new Vector3(0.08f, 0.08f, d + 0.015f), 0.015f)));
            }

            float zf = tipo == "petate" ? h / 2 : tipo == "marinero" ? 0.19f : d / 2;
            float ytop = tipo == "marinero" ? y0 + h * 0.82f : y1;

            // cierre / apertura
            if (cierre == "solapa")
            {
                var g = c.NuevoGrupo("Solapa", new Vector3(0f, ytop, -d * 0.35f), Mov.Rota, Vector3.right, -115f);
                float aw = tipo == "petate" ? w * 0.5f : w * 1.04f, caida = tipo == "maletin" ? h * 0.55f : h * 0.36f;
                if (tipo == "marinero") { aw = 0.3f; caida = 0.22f; }
                c.En(g, () =>
                {
                    c.Perfil(cu, new[] { new Vector2(-d * 0.42f, ytop - 0.01f), new Vector2(-d * 0.3f, ytop + 0.045f), new Vector2(zf * 0.6f, ytop + 0.05f), new Vector2(zf + 0.035f, ytop - 0.03f), new Vector2(zf + 0.03f, ytop - caida), new Vector2(zf - 0.005f, ytop - caida), new Vector2(zf - 0.005f, ytop - 0.01f) }, aw);
                    c.Simetrico(s => c.Caja(Mat.Laton, new Vector3(s * aw * 0.28f, ytop - caida + 0.02f, zf + 0.04f), new Vector3(0.04f, 0.055f, 0.02f), 0.005f));
                });
            }
            else if (cierre == "enrollado")
            {
                float rw = tipo == "petate" ? w * 0.6f : tipo == "marinero" ? 0.24f : w * 0.9f;
                float yr = tipo == "marinero" ? y0 + h * 1.04f : ytop + 0.045f;
                c.Barra(t, new Vector3(-rw / 2, yr, 0f), new Vector3(rw / 2, yr, 0f), 0.06f, 10);
                c.Simetrico(s => c.Tubo(cu, new Vector3(s * rw * 0.3f, yr, 0f), 0.07f, 0.04f, 0.04f, Eje.X, 10));
            }
            else
            {
                c.Caja(z, new Vector3(0f, ytop + 0.004f, 0f), new Vector3(tipo == "marinero" ? 0.14f : w * 0.82f, 0.018f, 0.035f), 0.005f);
                c.Caja(Mat.Laton, new Vector3(tipo == "marinero" ? 0.05f : w * 0.34f, ytop + 0.015f, 0.025f), new Vector3(0.025f, 0.015f, 0.07f), 0.004f);
            }
            var cont = c.NuevoGrupo("Contenido", new Vector3(0f, ytop, 0f), Mov.Muestra);
            c.En(cont, () => { c.Caja(Mat.Laton, new Vector3(-0.05f, ytop + 0.02f, 0f), new Vector3(0.09f, 0.11f, 0.06f), 0.01f); c.Caja(Mat.Rojo, new Vector3(0.07f, ytop + 0.01f, 0f), new Vector3(0.1f, 0.08f, 0.07f), 0.01f); });

            void Bolsillo(Vector3 p, Vector3 tam) { c.Caja(t, p, tam, 0.028f); c.Caja(cu, p + new Vector3(0f, tam.y * 0.38f, 0f), tam + new Vector3(0.014f, -tam.y * 0.7f, 0.014f), 0.008f); }
            float xl = tipo == "petate" ? w / 2 + 0.08f : w / 2 + 0.035f;
            if (bol == "frontal" || bol == "todos") Bolsillo(new Vector3(0f, y0 + h * 0.27f, zf + 0.035f), new Vector3(w * (tipo == "marinero" ? 0.55f : 0.66f), h * 0.36f, 0.09f));
            if (bol == "laterales" || bol == "todos") c.Simetrico(s => Bolsillo(new Vector3(s * (xl + 0.015f), y0 + h * 0.36f, 0f), new Vector3(0.1f, h * 0.52f, Mathf.Min(d * 0.7f, 0.18f))));
            if (bol == "cartucheras") for (int i = -1; i <= 1; i++) Bolsillo(new Vector3(i * w * 0.31f, y0 + h * 0.25f, zf + 0.025f), new Vector3(w * 0.25f, h * 0.38f, 0.08f));

            if (correa == "hombros")
                c.Simetrico(s => { float zb = tipo == "petate" ? -h / 2 : tipo == "marinero" ? -0.17f : -d / 2; c.Cable(cu, 0.022f, 6, new Vector3(s * w * 0.22f, ytop - 0.04f, zb + 0.02f), new Vector3(s * w * 0.27f, ytop - 0.1f, zb - 0.09f), new Vector3(s * w * 0.3f, y0 + h * 0.4f, zb - 0.11f), new Vector3(s * w * 0.3f, y0 + 0.05f, zb + 0.01f)); });
            else if (correa == "asa")
            {
                if (tipo == "marinero") c.Cable(cu, 0.02f, 6, new Vector3(-0.16f, y0 + h * 0.7f, 0f), new Vector3(-0.26f, y0 + h * 0.62f, 0f), new Vector3(-0.26f, y0 + h * 0.3f, 0f), new Vector3(-0.16f, y0 + h * 0.22f, 0f));
                else c.Cable(cu, 0.022f, 6, new Vector3(-w * 0.2f, ytop - 0.02f, 0f), new Vector3(-w * 0.14f, ytop + 0.13f, 0f), new Vector3(w * 0.14f, ytop + 0.13f, 0f), new Vector3(w * 0.2f, ytop - 0.02f, 0f));
            }
            else
            {
                float xa = tipo == "marinero" ? 0.17f : w * 0.47f, ya = tipo == "petate" ? y0 + h * 0.8f : ytop - 0.04f;
                c.Cable(cu, 0.018f, 6, new Vector3(-xa, ya, 0f), new Vector3(-xa * 0.9f, ya + 0.3f, -0.02f), new Vector3(-xa * 0.2f, ya + 0.42f, -0.02f), new Vector3(xa * 0.5f, ya + 0.38f, -0.02f), new Vector3(xa, ya, 0f));
                c.Caja(Mat.Goma, new Vector3(-xa * 0.55f, ya + 0.36f, -0.02f), new Vector3(0.14f, 0.045f, 0.075f), 0.015f, new Vector3(0f, 0f, 27f));
            }

            float zt = tipo == "petate" ? 0f : -0.02f;
            if (extra == "esterilla" || extra == "saco")
            {
                float ye = extra == "esterilla" ? ytop + (cierre == "enrollado" ? 0.17f : 0.12f) : y0 + 0.085f;
                float ze = extra == "esterilla" ? zt : zf + 0.08f;
                float re = extra == "esterilla" ? 0.08f : 0.095f, le = w * 1.3f;
                c.Barra(Mat.Verde, new Vector3(-le / 2, ye, ze), new Vector3(le / 2, ye, ze), re, 10);
                c.Simetrico(s => c.Tubo(z, new Vector3(s * w * 0.3f, ye, ze), re + 0.012f, re - 0.02f, 0.035f, Eje.X, 10));
            }
            else if (extra == "cantimplora")
            {
                var p = new Vector3(xl + 0.14f, y0 + h * 0.5f, 0.03f);
                c.Cilindro(Mat.Oliva, p, 0.1f, 0.08f, Eje.X, 10); c.Cilindro(z, p + new Vector3(0f, 0.12f, 0f), 0.03f, 0.05f, Eje.Y, 8);
                c.Barra(cu, p, new Vector3(w * 0.3f, p.y + 0.02f, 0f), 0.02f, 6);
            }
            else if (extra == "pala")
            {
                float x = -xl - 0.08f;
                c.Barra(Mat.Madera, new Vector3(x, y0 + 0.14f, 0f), new Vector3(x, ytop + 0.2f, 0f), 0.022f, 8);
                c.Barra(Mat.Madera, new Vector3(x - 0.06f, ytop + 0.2f, 0f), new Vector3(x + 0.06f, ytop + 0.2f, 0f), 0.022f, 8);
                c.Frente(Mat.Acero, new[] { new Vector2(x - 0.09f, y0 + 0.2f), new Vector2(x - 0.075f, y0 + 0.04f), new Vector2(x, y0), new Vector2(x + 0.075f, y0 + 0.04f), new Vector2(x + 0.09f, y0 + 0.2f) }, 0.03f);
                c.Barra(cu, new Vector3(x, y0 + h * 0.5f, 0f), new Vector3(-w * 0.3f, y0 + h * 0.5f, 0f), 0.02f, 6);
            }
            else if (extra == "radio")
            {
                var p = new Vector3(-w * 0.3f, ytop + 0.07f, -d * 0.25f);
                c.Caja(z, p, new Vector3(0.14f, 0.17f, 0.09f), 0.02f);
                c.Barra(Mat.Negro, p + new Vector3(-0.03f, 0.05f, 0f), p + new Vector3(-0.1f, 0.42f, -0.04f), 0.011f, 6);
                c.Cilindro(Mat.LuzVerde, p + new Vector3(0.03f, 0.03f, 0.05f), 0.015f, 0.012f, Eje.Z, 8);
            }
            else if (extra == "casco")
            {
                var p = new Vector3(0.02f, y0 + h * 0.62f, zf + 0.06f);
                c.Revolucion(Mat.Oliva, p, Eje.Z, 12, new Vector2(0.17f, 0f), new Vector2(0.15f, 0.015f), new Vector2(0.13f, 0.08f), new Vector2(0.08f, 0.125f), new Vector2(0f, 0.14f));
            }

            if (f.Si("marco"))
            {
                float zb = -(tipo == "petate" ? h / 2 : d / 2) - 0.035f, ym = ytop + 0.09f;
                c.Simetrico(s => c.Cable(Mat.Acero, 0.02f, 6, new Vector3(s * w * 0.42f, 0.02f, zb + 0.1f), new Vector3(s * w * 0.42f, 0.04f, zb), new Vector3(s * w * 0.42f, ym, zb), new Vector3(0f, ym + 0.06f, zb)));
                c.Barra(Mat.Acero, new Vector3(-w * 0.42f, y0 - 0.02f, zb), new Vector3(w * 0.42f, y0 - 0.02f, zb), 0.02f, 6);
                c.Barra(Mat.Acero, new Vector3(-w * 0.42f, y0 - 0.02f, zb), new Vector3(-w * 0.42f, y0 - 0.02f, zf), 0.02f, 6);
                c.Barra(Mat.Acero, new Vector3(w * 0.42f, y0 - 0.02f, zb), new Vector3(w * 0.42f, y0 - 0.02f, zf), 0.02f, 6);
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
