using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cofres de botin. E: largo(corto|medio|largo), cuerpo(recto|trapecio|panza|octogono), tapa(plana|boveda|aguas|escalonada),
    // herraje(zunchos|esquineros|costillas|liso), asas(argollas|varales|ninguna), cierre(candado|hebillas|gema), patas(ninguna|bolas|garras|patin), botin.
    [FamiliaMil("cofres", "suministro")]
    public sealed class Familia_Cofres : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string largo = f.Texto("largo", "medio"), cuerpo = f.Texto("cuerpo", "recto"), tapa = f.Texto("tapa", "boveda");
            string herraje = f.Texto("herraje", "zunchos"), asas = f.Texto("asas", "argollas"), cierre = f.Texto("cierre", "candado"), patas = f.Texto("patas", "ninguna");
            float w = largo == "corto" ? 0.62f : largo == "largo" ? 1.5f : 1f, d = 0.56f, h = 0.42f;
            float y0 = patas == "ninguna" ? 0f : patas == "patin" ? 0.09f : 0.14f, y1 = y0 + h, t = 0.05f;
            var mad = Mat.Acento; var hie = f.Texto("metal", "oro") == "oro" ? Mat.Laton : Mat.MetalOscuro;

            // cuerpo hueco: piso + 4 paredes (contorno segun tipo)
            float abajo = cuerpo == "trapecio" ? 0.78f : 1f;
            c.Caja(mad, new Vector3(0f, y0 + t * 0.5f, 0f), new Vector3(w * abajo, t, d * abajo));
            if (cuerpo == "octogono")
            {
                float k = 0.14f;
                var pts = new[] { new Vector2(-w / 2 + k, -d / 2), new Vector2(w / 2 - k, -d / 2), new Vector2(w / 2, -d / 2 + k), new Vector2(w / 2, d / 2 - k), new Vector2(w / 2 - k, d / 2), new Vector2(-w / 2 + k, d / 2), new Vector2(-w / 2, d / 2 - k), new Vector2(-w / 2, -d / 2 + k) };
                for (int i = 0; i < 8; i++)
                {
                    Vector2 a = pts[i], b = pts[(i + 1) % 8], m = (a + b) * 0.5f, v = b - a;
                    c.Caja(mad, new Vector3(m.x * 0.96f, y0 + h / 2, m.y * 0.94f), new Vector3(v.magnitude + 0.02f, h, t), 0f, new Vector3(0f, -Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg, 0f));
                }
            }
            else if (cuerpo == "trapecio")
            {
                c.Simetrico(s => c.Frente(mad, new[] { new Vector2(s * w * 0.39f, y0), new Vector2(s * w * 0.5f, y1), new Vector2(s * (w * 0.5f - t), y1), new Vector2(s * (w * 0.39f - t), y0) }, d * 0.9f));
                c.Simetrico(s => c.Frente(mad, new[] { new Vector2(-w * 0.39f, y0), new Vector2(w * 0.39f, y0), new Vector2(w * 0.5f, y1), new Vector2(-w * 0.5f, y1) }, t, s * (d * 0.45f - t / 2)));
            }
            else
            {
                c.Simetrico(s => c.Caja(mad, new Vector3(s * (w - t) / 2, y0 + h / 2, 0f), new Vector3(t, h, d - 0.01f), 0.012f));
                c.Simetrico(s => c.Caja(mad, new Vector3(0f, y0 + h / 2, s * (d - t) / 2), new Vector3(w - 0.02f, h, t), 0.012f));
                if (cuerpo == "panza")
                {
                    c.Simetrico(s => c.Perfil(mad, new[] { new Vector2(s * d * 0.5f, y0 + 0.02f), new Vector2(s * (d * 0.5f + 0.12f), y0 + h * 0.4f), new Vector2(s * d * 0.5f, y1 - 0.06f) }, w * 0.94f));
                    c.Simetrico(s => c.Frente(mad, new[] { new Vector2(s * w * 0.5f, y0 + 0.02f), new Vector2(s * (w * 0.5f + 0.1f), y0 + h * 0.4f), new Vector2(s * w * 0.5f, y1 - 0.06f) }, d * 0.9f));
                }
            }
            float zf = d / 2 + (cuerpo == "panza" ? 0.115f : cuerpo == "trapecio" ? -0.01f : 0f);

            // herrajes del cuerpo
            if (herraje == "zunchos") c.Simetrico(s => c.Caja(hie, new Vector3(s * w * 0.3f, y0 + h / 2, 0f), new Vector3(0.08f, h + 0.012f, d + 0.04f), 0.008f));
            else if (herraje == "esquineros")
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(hie, new Vector3(sx * (w / 2 - 0.035f) * (abajo + 1f) / 2, y0 + h / 2, sz * (d / 2 - 0.035f) * (abajo + 1f) / 2), new Vector3(0.11f, h + 0.02f, 0.11f), 0.025f)));
            else if (herraje == "costillas")
            {
                c.Caja(hie, new Vector3(0f, y0 + 0.07f, 0f), new Vector3(w * abajo + 0.05f, 0.06f, d * abajo + 0.05f), 0.012f);
                c.Caja(hie, new Vector3(0f, y1 - 0.06f, d / 2), new Vector3(w + 0.04f, 0.06f, 0.05f), 0.012f);
                c.Simetrico(s => c.Caja(hie, new Vector3(s * w / 2, y1 - 0.06f, 0f), new Vector3(0.05f, 0.06f, d + 0.03f), 0.012f));
            }

            if (asas == "argollas") c.Simetrico(s => c.Anillo(hie, new Vector3(s * (w / 2 + 0.045f), y0 + h * 0.62f, 0f), 0.09f, 0.03f, Eje.X, 10, 4));
            else if (asas == "varales")
            {
                c.Simetrico(sz => c.Barra(Mat.MaderaOscura, new Vector3(-w / 2 - 0.3f, y0 + h * 0.55f, sz * (d / 2 + 0.07f)), new Vector3(w / 2 + 0.3f, y0 + h * 0.55f, sz * (d / 2 + 0.07f)), 0.032f, 8));
                c.Simetrico(sz => c.Simetrico(sx => c.Caja(hie, new Vector3(sx * w * 0.36f, y0 + h * 0.55f, sz * (d / 2 + 0.04f)), new Vector3(0.09f, 0.11f, 0.1f), 0.015f)));
            }

            if (patas == "bolas") c.Simetrico(sx => c.Simetrico(sz => c.Esfera(hie, new Vector3(sx * (w / 2 * abajo - 0.04f), 0.085f, sz * (d / 2 * abajo - 0.04f)), 0.085f, 8, 5)));
            else if (patas == "garras") c.Simetrico(sx => c.Simetrico(sz => c.Cable(hie, 0.04f, 6, new Vector3(sx * (w / 2 * abajo - 0.06f), y0 + 0.04f, sz * (d / 2 * abajo - 0.06f)), new Vector3(sx * (w / 2 + 0.06f), y0 - 0.04f, sz * (d / 2 + 0.05f)), new Vector3(sx * (w / 2 + 0.03f), 0.04f, sz * (d / 2 + 0.09f)))));
            else if (patas == "patin") c.Simetrico(sx => c.Perfil(Mat.MaderaOscura, new[] { new Vector2(-d / 2 - 0.08f, 0.1f), new Vector2(-d / 2, 0f), new Vector2(d / 2, 0f), new Vector2(d / 2 + 0.14f, 0.13f), new Vector2(d / 2, y0 + 0.01f), new Vector2(-d / 2, y0 + 0.01f) }, 0.09f, sx * (w / 2 - 0.1f)));

            // botin al abrir
            string botin = f.Texto("botin", "monedas");
            var oro = c.NuevoGrupo("Botin", Vector3.zero, Mov.Muestra);
            c.En(oro, () =>
            {
                c.Caja(botin == "gemas" ? Mat.Azul : Mat.Amarillo, new Vector3(0f, y1 - 0.14f, 0f), new Vector3(w * 0.7f, 0.1f, d * 0.65f), 0.04f);
                for (int i = 0; i < 4; i++)
                {
                    var p = new Vector3((i - 1.5f) * w * 0.18f, y1 - 0.06f, c.Rango(-0.12f, 0.12f));
                    if (botin == "lingotes") c.Caja(Mat.Amarillo, p, new Vector3(0.1f, 0.06f, 0.2f), 0.02f, new Vector3(0f, c.Rango(-30f, 30f), 0f));
                    else c.Esfera(botin == "gemas" ? Mat.LuzCian : Mat.Amarillo, p, 0.055f, 6, 3);
                }
            });

            // tapa con bisagra atras
            var bis = new Vector3(0f, y1, -d / 2);
            var g = c.NuevoGrupo("Tapa", bis, Mov.Rota, Vector3.right, -105f);
            float alto = tapa == "plana" ? 0.09f : tapa == "boveda" ? 0.27f : tapa == "aguas" ? 0.3f : 0.22f;
            c.En(g, () =>
            {
                Vector2[] zy;
                if (tapa == "plana") zy = new[] { new Vector2(-d / 2 - 0.02f, y1), new Vector2(d / 2 + 0.02f, y1), new Vector2(d / 2 + 0.02f, y1 + alto), new Vector2(-d / 2 - 0.02f, y1 + alto) };
                else if (tapa == "boveda") zy = new[] { new Vector2(-d / 2, y1), new Vector2(d / 2, y1), new Vector2(d / 2, y1 + 0.08f), new Vector2(d * 0.36f, y1 + 0.2f), new Vector2(d * 0.14f, y1 + alto), new Vector2(-d * 0.14f, y1 + alto), new Vector2(-d * 0.36f, y1 + 0.2f), new Vector2(-d / 2, y1 + 0.08f) };
                else if (tapa == "aguas") zy = new[] { new Vector2(-d / 2 - 0.05f, y1), new Vector2(d / 2 + 0.05f, y1), new Vector2(d / 2 + 0.05f, y1 + 0.05f), new Vector2(0f, y1 + alto), new Vector2(-d / 2 - 0.05f, y1 + 0.05f) };
                else zy = new[] { new Vector2(-d / 2 - 0.03f, y1), new Vector2(d / 2 + 0.03f, y1), new Vector2(d / 2 + 0.03f, y1 + 0.07f), new Vector2(d * 0.34f, y1 + 0.07f), new Vector2(d * 0.34f, y1 + 0.15f), new Vector2(d * 0.18f, y1 + 0.15f), new Vector2(d * 0.18f, y1 + alto), new Vector2(-d * 0.18f, y1 + alto), new Vector2(-d * 0.18f, y1 + 0.15f), new Vector2(-d * 0.34f, y1 + 0.15f), new Vector2(-d * 0.34f, y1 + 0.07f), new Vector2(-d / 2 - 0.03f, y1 + 0.07f) };
                c.Perfil(mad, zy, w + 0.03f);
                Vector2[] Crecido(float k) { var r = new Vector2[zy.Length]; for (int i = 0; i < zy.Length; i++) r[i] = new Vector2(zy[i].x * k, y1 + (zy[i].y - y1) * k); return r; }
                if (herraje == "zunchos") c.Simetrico(s => c.Perfil(hie, Crecido(1.06f), 0.08f, s * w * 0.3f));
                else if (herraje == "esquineros") c.Simetrico(s => c.Perfil(hie, Crecido(1.07f), 0.09f, s * (w / 2 - 0.02f)));
                else if (herraje == "costillas") for (int i = -1; i <= 1; i++) c.Perfil(hie, Crecido(1.09f), 0.045f, i * w * 0.34f);
                else c.Caja(hie, new Vector3(0f, y1 + alto, 0f), new Vector3(w * 0.5f, 0.03f, 0.1f), 0.008f);
                if (cierre == "gema")
                {
                    c.Cilindro(hie, new Vector3(0f, y1 + 0.04f, d / 2 + 0.04f), 0.1f, 0.05f, Eje.Z, 6);
                    c.Cono(Mat.Rojo, new Vector3(0f, y1 + 0.04f, d / 2 + 0.085f), 0.065f, 0.02f, 0.05f, Eje.Z, 6);
                }
                else if (cierre == "hebillas") c.Simetrico(s => c.Caja(Mat.Acero, new Vector3(s * w * 0.18f, y1 - 0.03f, zf + 0.04f), new Vector3(0.06f, 0.16f, 0.03f), 0.008f));
                else c.Caja(hie, new Vector3(0f, y1 + 0.01f, d / 2 + 0.035f), new Vector3(0.11f, 0.08f, 0.03f), 0.008f);
            });
            if (cierre == "candado")
            {
                var candado = c.NuevoGrupo("Candado", new Vector3(0f, y1 - 0.1f, zf + 0.05f), Mov.Oculta);
                c.En(candado, () =>
                {
                    c.Caja(Mat.Acero, new Vector3(0f, y1 - 0.15f, zf + 0.06f), new Vector3(0.17f, 0.15f, 0.07f), 0.025f);
                    c.Cable(Mat.MetalOscuro, 0.018f, 6, new Vector3(-0.045f, y1 - 0.09f, zf + 0.06f), new Vector3(-0.045f, y1 - 0.01f, zf + 0.06f), new Vector3(0.045f, y1 - 0.01f, zf + 0.06f), new Vector3(0.045f, y1 - 0.09f, zf + 0.06f));
                });
            }
            else if (cierre == "hebillas") c.Simetrico(s => c.Caja(hie, new Vector3(s * w * 0.18f, y1 - 0.13f, zf + 0.025f), new Vector3(0.1f, 0.1f, 0.04f), 0.01f));
            else c.Caja(hie, new Vector3(0f, y1 - 0.1f, zf + 0.015f), new Vector3(0.14f, 0.14f, 0.03f), 0.01f);
            c.Colision(new Vector3(0f, (y1 + alto) / 2, 0f), new Vector3(w + 0.1f, y1 + alto, d + 0.1f));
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
