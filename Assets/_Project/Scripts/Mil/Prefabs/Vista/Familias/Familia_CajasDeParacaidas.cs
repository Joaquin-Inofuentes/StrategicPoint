using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Suministro lanzado. E: contenedor(caja|tambor|capsula|pallet|larga), vela(cupula|triple|ala|cruz|caida|empacada),
    // amortiguador(ninguno|colchon|patin|patas|aro), marca(cruz|municion|estrella|rayo), baliza(ninguna|luz|antena|bengala).
    [FamiliaMil("cajas_de_paracaidas", "suministro")]
    public sealed class Familia_CajasDeParacaidas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string cont = f.Texto("contenedor", "caja"), vela = f.Texto("vela", "cupula"), amort = f.Texto("amortiguador", "ninguno"), marca = f.Texto("marca", "cruz"), baliza = f.Texto("baliza", "ninguna");
            float y0 = amort == "ninguno" ? 0f : amort == "patas" ? 0.3f : amort == "colchon" ? 0.2f : 0.12f;
            float w = 0.9f, h = 0.7f, d = 0.9f;
            if (cont == "tambor") { w = d = 0.74f; h = 1.0f; }
            else if (cont == "capsula") { w = d = 0.8f; h = 1.15f; }
            else if (cont == "pallet") { w = 1.3f; h = 0.8f; d = 1.0f; }
            else if (cont == "larga") { w = 1.9f; h = 0.45f; d = 0.6f; }
            float y1 = y0 + h; var p = Mat.Acento; var z = Mat.MetalOscuro;

            if (cont == "caja" || cont == "larga")
            {
                c.Caja(p, new Vector3(0f, y0 + h / 2, 0f), new Vector3(w, h, d), 0.05f);
                c.Simetrico(s => c.Caja(z, new Vector3(s * w * 0.32f, y0 + h / 2, 0f), new Vector3(0.09f, h + 0.02f, d + 0.02f), 0.012f));
                c.Simetrico(s => c.Caja(z, new Vector3(s * (w / 2 + 0.02f), y0 + h * 0.6f, 0f), new Vector3(0.05f, 0.08f, d * 0.45f), 0.012f));
            }
            else if (cont == "tambor")
            {
                c.Cilindro(p, new Vector3(0f, y0 + h / 2, 0f), w / 2, h, Eje.Y, 14);
                for (int i = 0; i < 3; i++) c.Tubo(z, new Vector3(0f, y0 + h * (0.12f + i * 0.38f), 0f), w / 2 + 0.03f, w / 2 - 0.02f, 0.07f, Eje.Y, 14);
            }
            else if (cont == "capsula")
            {
                c.Revolucion(p, new Vector3(0f, y0, 0f), Eje.Y, 12, new Vector2(0.22f, 0f), new Vector2(0.4f, 0.18f), new Vector2(0.4f, 0.75f), new Vector2(0.28f, 1.0f), new Vector2(0.1f, h));
                c.Repetir(4, i => c.Caja(z, Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, y0 + 0.45f, 0.4f), new Vector3(0.08f, 0.6f, 0.06f), 0.015f, new Vector3(0f, i * 90f + 45f, 0f)));
            }
            else
            {
                c.Caja(Mat.Madera, new Vector3(0f, y0 + 0.13f, 0f), new Vector3(w, 0.06f, d), 0.01f);
                for (int i = -1; i <= 1; i++) c.Caja(Mat.MaderaOscura, new Vector3(i * w * 0.42f, y0 + 0.055f, 0f), new Vector3(0.14f, 0.11f, d), 0.01f);
                c.Caja(p, new Vector3(-0.3f, y0 + 0.37f, 0f), new Vector3(0.6f, 0.42f, 0.84f), 0.04f);
                c.Caja(p, new Vector3(0.34f, y0 + 0.32f, 0f), new Vector3(0.52f, 0.32f, 0.8f), 0.04f);
                c.Caja(p, new Vector3(-0.2f, y0 + 0.69f, 0f), new Vector3(0.66f, 0.22f, 0.7f), 0.04f);
                c.Simetrico(s => c.Caja(z, new Vector3(-0.2f + s * 0.2f, y0 + 0.48f, 0f), new Vector3(0.06f, 0.66f, 0.87f), 0.008f));
            }

            // marca en relieve al frente
            float zf = cont == "pallet" ? 0.42f : d / 2 + (cont == "tambor" ? 0.0f : 0.005f);
            var mc = new Vector3(cont == "pallet" ? -0.3f : 0f, cont == "pallet" ? y0 + 0.37f : y0 + h * 0.5f, zf + 0.012f);
            float r = Mathf.Min(h, 0.7f) * 0.28f;
            if (cont != "pallet") c.Caja(Mat.Blanco, mc - new Vector3(0f, 0f, 0.008f), new Vector3(r * 2.5f, r * 2.5f, 0.02f), 0.006f);
            var mf = mc + new Vector3(0f, 0f, 0.012f);
            if (marca == "cruz") { c.Caja(Mat.Rojo, mf, new Vector3(r * 2f, r * 0.65f, 0.025f)); c.Caja(Mat.Rojo, mf, new Vector3(r * 0.65f, r * 2f, 0.027f)); }
            else if (marca == "municion") for (int i = -1; i <= 1; i++) { c.Caja(Mat.Laton, mf + new Vector3(i * r * 0.62f, -r * 0.2f, 0f), new Vector3(r * 0.42f, r * 1.3f, 0.04f), 0.008f); c.Cono(Mat.Negro, mf + new Vector3(i * r * 0.62f, r * 0.68f, 0f), r * 0.21f, 0.005f, r * 0.45f, Eje.Y, 6); }
            else if (marca == "estrella") { var e = new Vector2[10]; for (int i = 0; i < 10; i++) { float a = i * Mathf.PI / 5f + Mathf.PI / 2f, q = i % 2 == 0 ? r * 1.15f : r * 0.48f; e[i] = new Vector2(mf.x + Mathf.Cos(a) * q, mf.y + Mathf.Sin(a) * q); } c.Frente(Mat.Azul, e, 0.03f, mf.z); }
            else c.Frente(Mat.Amarillo, new[] { new Vector2(mf.x + r * 0.2f, mf.y + r * 1.2f), new Vector2(mf.x - r * 0.7f, mf.y - r * 0.1f), new Vector2(mf.x - r * 0.05f, mf.y - r * 0.1f), new Vector2(mf.x - r * 0.3f, mf.y - r * 1.2f), new Vector2(mf.x + r * 0.7f, mf.y + r * 0.2f), new Vector2(mf.x + r * 0.05f, mf.y + r * 0.2f) }, 0.03f, mf.z);

            if (amort == "colchon") for (int i = -1; i <= 1; i++) c.Barra(Mat.Arena, new Vector3(i * w * 0.34f, 0.11f, -d / 2 - 0.1f), new Vector3(i * w * 0.34f, 0.11f, d / 2 + 0.1f), 0.115f, 10);
            else if (amort == "patin")
            {
                c.Simetrico(s => c.Cable(Mat.Acero, 0.035f, 6, new Vector3(s * w * 0.4f, 0.035f, -d / 2 - 0.1f), new Vector3(s * w * 0.4f, 0.035f, d / 2 + 0.15f), new Vector3(s * w * 0.4f, 0.18f, d / 2 + 0.3f)));
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.Acero, new Vector3(sx * w * 0.4f, 0.04f, sz * d * 0.3f), new Vector3(sx * w * 0.3f, y0 + 0.03f, sz * d * 0.3f), 0.025f, 6)));
            }
            else if (amort == "patas") c.Simetrico(sx => c.Simetrico(sz => { var pie = new Vector3(sx * (w / 2 + 0.22f), 0.03f, sz * (d / 2 + 0.22f)); c.Barra(Mat.Acero, new Vector3(sx * w * 0.3f, y0 + 0.2f, sz * d * 0.3f), pie, 0.035f, 6); c.Cilindro(z, pie, 0.09f, 0.06f, Eje.Y, 8); }));
            else if (amort == "aro") { c.Anillo(Mat.Goma, new Vector3(0f, 0.12f, 0f), w * 0.52f, 0.24f, Eje.Y, 14, 6); c.Cilindro(z, new Vector3(0f, 0.11f, 0f), w * 0.4f, 0.06f, Eje.Y, 10); }

            if (baliza == "luz") { c.Cilindro(z, new Vector3(w * 0.3f, y1 + 0.04f, d * 0.25f), 0.07f, 0.08f, Eje.Y, 8); c.Cupula(Mat.LuzAmbar, new Vector3(w * 0.3f, y1 + 0.08f, d * 0.25f), 0.065f, 0.1f, 8, 3); }
            else if (baliza == "antena") { var a = new Vector3(-w * 0.36f, y1 - 0.02f, d * 0.3f); c.Barra(z, a, a + new Vector3(-0.1f, 0.75f, 0f), 0.018f, 6); c.Esfera(Mat.LuzRoja, a + new Vector3(-0.1f, 0.77f, 0f), 0.05f, 8, 4); }
            else if (baliza == "bengala") { var a = new Vector3(w / 2 + 0.3f, 0.05f, d * 0.3f); c.Barra(Mat.Rojo, a, a + new Vector3(0.08f, 0.3f, 0f), 0.04f, 8); c.Cono(Mat.LuzRoja, a + new Vector3(0.11f, 0.42f, 0f), 0.09f, 0.01f, 0.26f, Eje.Y, 6); }

            // paracaidas
            if (vela == "empacada")
            {
                c.Caja(Mat.Oliva, new Vector3(0f, y1 + 0.13f, 0f), new Vector3(Mathf.Min(w * 0.7f, 0.9f), 0.26f, d * 0.6f), 0.1f);
                c.Caja(Mat.Naranja, new Vector3(0f, y1 + 0.13f, 0f), new Vector3(0.1f, 0.28f, d * 0.62f), 0.02f);
            }
            else if (vela == "caida")
            {
                var g = c.NuevoGrupo("Vela", new Vector3(0f, y1, 0f), Mov.Oculta);
                c.En(g, () =>
                {
                    // tela arrugada: tira sobre la carga que cae hacia atras y pliegues en el suelo
                    c.Perfil(Mat.Blanco, new[] { new Vector2(d * 0.1f, y1 - 0.005f), new Vector2(d * 0.08f, y1 + 0.05f), new Vector2(-d * 0.15f, y1 + 0.03f), new Vector2(-d * 0.3f, y1 + 0.11f), new Vector2(-d / 2 - 0.06f, y1 + 0.02f), new Vector2(-d / 2 - 0.3f, 0.12f), new Vector2(-d / 2 - 0.55f, 0f), new Vector2(-d / 2 - 0.34f, 0f), new Vector2(-d / 2 - 0.02f, y1 - 0.02f) }, w * 0.42f, -w * 0.08f);
                    for (int i = 0; i < 7; i++)
                    {
                        float a = i * 0.9f, x = Mathf.Cos(a) * w * 0.55f, zz = -d / 2 - 0.75f + Mathf.Sin(a) * 0.38f;
                        var q = i == 6 ? new Vector3(0f, 0.02f, -d / 2 - 0.75f) : new Vector3(x, 0.02f, zz);
                        c.Cupula(i % 3 == 1 ? Mat.Naranja : Mat.Blanco, q, c.Rango(0.27f, 0.4f), c.Rango(0.09f, 0.26f), 7, 2);
                    }
                    c.Simetrico(s => c.Cable(z, 0.012f, 5, new Vector3(s * w * 0.3f, y1, -d / 2), new Vector3(s * w * 0.35f, 0.08f, -d / 2 - 0.3f), new Vector3(s * w * 0.2f, 0.06f, -d / 2 - 0.8f)));
                });
            }
            else
            {
                var g = c.NuevoGrupo("Vela", new Vector3(0f, y1, 0f), Mov.Oculta);
                c.En(g, () =>
                {
                    float yv = y1 + 1.0f;
                    void Domo(Vector3 o, float R, float alto, int lados)
                    {
                        c.Revolucion(Mat.Blanco, o, Eje.Y, lados, new Vector2(R, 0f), new Vector2(R * 0.82f, alto * 0.6f), new Vector2(R * 0.45f, alto * 0.92f), new Vector2(R * 0.41f, alto * 0.84f), new Vector2(R * 0.76f, alto * 0.54f), new Vector2(R * 0.93f, 0f), new Vector2(R, 0f));
                        c.Revolucion(Mat.Naranja, o, Eje.Y, lados, new Vector2(R * 0.45f, alto * 0.92f), new Vector2(0f, alto * 1.05f));
                    }
                    void Cuerda(Vector3 a) => c.Barra(z, new Vector3(a.x * 0.15f, y1 - 0.02f, a.z * 0.15f), a, 0.01f, 5);
                    if (vela == "cupula")
                    {
                        Domo(new Vector3(0f, yv, 0f), 1.05f, 0.6f, 12);
                        c.Repetir(6, i => Cuerda(Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0f, yv + 0.01f, 1.01f)));
                    }
                    else if (vela == "triple")
                    {
                        c.Repetir(3, i =>
                        {
                            var o = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, yv + 0.3f, 0.66f);
                            Domo(o, 0.62f, 0.42f, 9);
                            Cuerda(o + new Vector3(0.55f, 0.01f, 0f)); Cuerda(o + new Vector3(-0.55f, 0.01f, 0f));
                        });
                    }
                    else if (vela == "ala")
                    {
                        for (int i = -3; i <= 3; i++)
                        {
                            float x = i * 0.4f, y = yv + 0.45f - i * i * 0.045f;
                            c.Caja(i % 2 == 0 ? Mat.Naranja : Mat.Blanco, new Vector3(x, y, 0f), new Vector3(0.43f, 0.11f, 0.85f - Mathf.Abs(i) * 0.05f), 0.04f, new Vector3(0f, 0f, -i * 7f));
                            if (i % 3 == 0) { Cuerda(new Vector3(x, y - 0.04f, 0.3f)); Cuerda(new Vector3(x, y - 0.04f, -0.3f)); }
                        }
                    }
                    else
                    {
                        float yc = yv + 0.3f;
                        c.Caja(Mat.Blanco, new Vector3(0f, yc, 0f), new Vector3(2.1f, 0.07f, 0.7f), 0.02f);
                        c.Caja(Mat.Naranja, new Vector3(0f, yc + 0.005f, 0f), new Vector3(0.7f, 0.075f, 2.1f), 0.02f);
                        c.Simetrico(s => { c.Caja(Mat.Blanco, new Vector3(s * 1.1f, yc - 0.17f, 0f), new Vector3(0.07f, 0.36f, 0.7f), 0.02f); c.Caja(Mat.Naranja, new Vector3(0f, yc - 0.17f, s * 1.1f), new Vector3(0.7f, 0.36f, 0.07f), 0.02f); });
                        c.Simetrico(s => { Cuerda(new Vector3(s * 1.1f, yc - 0.33f, 0.3f)); Cuerda(new Vector3(s * 1.1f, yc - 0.33f, -0.3f)); Cuerda(new Vector3(0.3f, yc - 0.33f, s * 1.1f)); Cuerda(new Vector3(-0.3f, yc - 0.33f, s * 1.1f)); });
                    }
                });
            }
            var listo = c.NuevoGrupo("Senal", new Vector3(0f, y1, 0f), Mov.Muestra);
            c.En(listo, () => c.Cilindro(Mat.LuzVerde, new Vector3(-w * 0.3f, y1 + 0.04f, -d * 0.25f), 0.07f, 0.08f, Eje.Y, 8));
            c.Colision(new Vector3(0f, y1 / 2, 0f), new Vector3(w, y1, d));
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
