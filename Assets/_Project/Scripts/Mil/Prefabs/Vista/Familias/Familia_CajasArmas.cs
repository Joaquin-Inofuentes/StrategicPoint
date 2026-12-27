using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cajones y armeros. E: forma(cajon|cajon_abierto|armero|pared|gabinete|pabellon|mesa|tubos|carro), arma(fusil|escopeta|pistola|lanzador), cantidad.
    [FamiliaMil("cajas_armas", "suministro")]
    public sealed class Familia_CajasArmas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string forma = f.Texto("forma", "cajon"), arma = f.Texto("arma", "fusil");
            int n = f.Entero("cantidad_armas", 3);
            if (forma == "cajon")
            {
                Cuerpo(c, 0f, 1.5f, 0.36f, 0.55f);
                var t = c.NuevoGrupo("Tapa", new Vector3(0f, 0.36f, -0.275f), Mov.Rota, Vector3.right, -105f);
                c.En(t, () =>
                {
                    c.Caja(Mat.Acento, new Vector3(0f, 0.415f, 0f), new Vector3(1.54f, 0.11f, 0.58f), 0.03f);
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.5f, 0.415f, 0f), new Vector3(0.08f, 0.125f, 0.595f), 0f));
                    Arma(c, new Vector3(0f, 0.482f, 0.02f), Vector3.right, Vector3.back, arma, 0.8f);
                });
                for (int i = 0; i < n; i++) Arma(c, new Vector3(0f, 0.3f, (i - (n - 1) * 0.5f) * 0.14f), Vector3.right, Vector3.back, arma, 1f);
            }
            else if (forma == "cajon_abierto")
            {
                Cuerpo(c, 0f, 1.35f, 0.34f, 0.6f);
                // armas paradas de punta, asomando
                for (int i = 0; i < n; i++) if (i == 0) c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Arma(c, new Vector3((i - (n - 1) * 0.5f) * 0.24f, 0.55f, -0.03f), new Vector3(0.08f, 1f, -0.12f).normalized, Vector3.forward, arma, 0.95f)); else Arma(c, new Vector3((i - (n - 1) * 0.5f) * 0.24f, 0.55f, -0.03f), new Vector3(0.08f, 1f, -0.12f).normalized, Vector3.forward, arma, 0.95f);
                var giro = new Vector3(66f, 0f, 0f);
                var p = new Vector3(0f, 0.29f, 0.47f);
                c.Caja(Mat.Acento, p, new Vector3(1.35f, 0.05f, 0.6f), 0.012f, giro);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, p + new Vector3(s * 0.45f, 0f, 0f), new Vector3(0.07f, 0.065f, 0.62f), 0f, giro));
            }
            else if (forma == "armero")
            {
                float an = 0.3f * n + 0.14f;
                c.Caja(Mat.Acento, new Vector3(0f, 0.11f, 0f), new Vector3(an, 0.14f, 0.5f), 0.03f);
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * an * 0.5f, 0.55f, -0.08f), new Vector3(0.07f, 1.1f, 0.1f), 0.015f));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * an * 0.5f, 0.025f, 0f), new Vector3(0.1f, 0.05f, 0.66f), 0.012f));
                c.Caja(Mat.Acento, new Vector3(0f, 0.95f, -0.12f), new Vector3(an, 0.1f, 0.08f), 0.015f);
                for (int i = 0; i < n; i++) Arma(c, new Vector3((i - (n - 1) * 0.5f) * 0.3f, 0.7f, 0f), Vector3.up, Vector3.forward, arma, 1.1f);
                var t = c.NuevoGrupo("Traba", new Vector3(-an * 0.5f, 0.82f, 0.09f), Mov.Rota, Vector3.forward, 85f);   // barrera que se levanta
                c.En(t, () => { c.Barra(Mat.Amarillo, new Vector3(-an * 0.5f, 0.82f, 0.09f), new Vector3(an * 0.5f, 0.82f, 0.09f), 0.022f, 6); c.Caja(Mat.MetalOscuro, new Vector3(an * 0.5f - 0.04f, 0.82f, 0.09f), new Vector3(0.09f, 0.11f, 0.07f), 0.01f); });
                c.Caja(Mat.Acento, new Vector3(-an * 0.5f, 0.82f, 0.02f), new Vector3(0.06f, 0.06f, 0.16f), 0.008f);
            }
            else if (forma == "pared")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), new Vector3(1.7f, 0.1f, 0.4f), 0.02f);
                c.Caja(Mat.Acento, new Vector3(0f, 1.0f, -0.08f), new Vector3(1.55f, 1.8f, 0.1f), 0.02f);
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.78f, 1.0f, -0.05f), new Vector3(0.09f, 1.9f, 0.18f), 0.015f));
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 1.95f, -0.02f), new Vector3(1.75f, 0.1f, 0.26f), 0.025f);
                for (int i = 0; i < n; i++)
                {
                    float y = 0.45f + i * (1.3f / n) + 0.1f;
                    if (i == 0) c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Arma(c, new Vector3(0f, y, 0.06f), Vector3.right, Vector3.up, arma, 1.15f)); else Arma(c, new Vector3(0f, y, 0.06f), Vector3.right, Vector3.up, arma, 1.15f);
                    c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.2f, y - 0.06f, -0.05f), new Vector3(s * 0.2f, y - 0.05f, 0.1f), 0.015f, 6));
                }
            }
            else if (forma == "gabinete")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.06f, 0f), new Vector3(1.04f, 0.12f, 0.46f), 0.02f);
                c.Caja(Mat.Acento, new Vector3(0f, 1.02f, -0.19f), new Vector3(1.0f, 1.8f, 0.05f), 0.01f);
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * 0.48f, 1.02f, 0f), new Vector3(0.05f, 1.8f, 0.42f), 0.01f));
                c.Caja(Mat.Acento, new Vector3(0f, 1.95f, 0.01f), new Vector3(1.08f, 0.09f, 0.5f), 0.025f);
                for (int i = 0; i < n; i++) Arma(c, new Vector3((i - (n - 1) * 0.5f) * 0.28f, 0.9f, -0.06f), Vector3.up, Vector3.forward, arma, 1.15f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float sx = s;
                    var p = c.NuevoGrupo(s < 0 ? "PuertaI" : "PuertaD", new Vector3(sx * 0.5f, 1f, 0.22f), Mov.Rota, Vector3.up, sx * 115f);
                    c.En(p, () =>
                    {
                        float x = sx * 0.25f;
                        c.Caja(Mat.Acento, new Vector3(x, 0.45f, 0.22f), new Vector3(0.49f, 0.62f, 0.035f), 0.008f);
                        c.Caja(Mat.Acento, new Vector3(x, 1.86f, 0.22f), new Vector3(0.49f, 0.1f, 0.035f), 0f);
                        for (int k = 0; k < 4; k++) c.Barra(Mat.Metal, new Vector3(sx * (0.04f + k * 0.14f), 0.75f, 0.22f), new Vector3(sx * (0.04f + k * 0.14f), 1.82f, 0.22f), 0.012f, 5);
                        c.Cilindro(Mat.Amarillo, new Vector3(sx * 0.07f, 0.68f, 0.25f), 0.028f, 0.04f, Eje.Z, 8);
                    });
                }
            }
            else if (forma == "pabellon")
            {
                // armas apoyadas en circulo, con las bocas juntas
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.04f, 0f), 0.58f, 0.08f, Eje.Y, 12);
                for (int i = 0; i < n; i++)
                {
                    float g = i * Mathf.PI * 2f / n;
                    var fuera = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g));
                    var pie = fuera * 0.42f + new Vector3(0f, 0.1f, 0f);
                    var dir = (new Vector3(0f, 1.05f, 0f) - pie).normalized;
                    if (i == 0) c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Arma(c, pie + dir * 0.52f, dir, fuera, arma, 1.1f)); else Arma(c, pie + dir * 0.52f, dir, fuera, arma, 1.1f);
                }
                c.Anillo(Mat.Cuero, new Vector3(0f, 0.93f, 0f), 0.07f, 0.04f, Eje.Y, 10, 5);
            }
            else if (forma == "mesa")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.82f, 0f), new Vector3(1.6f, 0.08f, 0.8f), 0.02f);
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.MetalOscuro, new Vector3(sx * 0.72f, 0.39f, sz * 0.32f), new Vector3(0.08f, 0.78f, 0.08f), 0.015f)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.25f, 0f), new Vector3(1.45f, 0.04f, 0.6f), 0f);
                for (int i = 0; i < n; i++) if (i == 0) c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Arma(c, new Vector3((i - (n - 1) * 0.5f) * 0.34f, 0.89f, 0f), Vector3.forward, Vector3.right, arma, 1f)); else Arma(c, new Vector3((i - (n - 1) * 0.5f) * 0.34f, 0.89f, 0f), Vector3.forward, Vector3.right, arma, 1f);
                c.Caja(Mat.Oliva, new Vector3(-0.4f, 0.39f, 0f), new Vector3(0.45f, 0.24f, 0.4f), 0.03f);
                c.Caja(Mat.Oliva, new Vector3(0.3f, 0.36f, 0f), new Vector3(0.6f, 0.18f, 0.45f), 0.03f);
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 1.0f, -0.39f), new Vector3(1.6f, 0.3f, 0.04f), 0.008f);
            }
            else if (forma == "tubos")
            {
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.5f, 0.06f, 0f), new Vector3(0.12f, 0.12f, 0.8f), 0.02f));
                int[] filas = { 3, 2, 1 };
                var arriba = c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta);
                for (int k = 0; k < filas.Length; k++)
                    for (int i = 0; i < filas[k]; i++) c.En(k == 2 ? arriba : c.Raiz, () =>
                    {
                        var p = new Vector3(0f, 0.24f + k * 0.21f, (i - (filas[k] - 1) * 0.5f) * 0.25f);
                        c.Cilindro(Mat.Acento, p, 0.12f, 1.4f, Eje.X, 9);
                        c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, p + new Vector3(s * 0.69f, 0f, 0f), 0.133f, 0.08f, Eje.X, 9));
                        c.Cilindro(Mat.Amarillo, p + new Vector3(0.3f, 0f, 0f), 0.126f, 0.07f, Eje.X, 9);
                    });
                c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.018f, 5, new Vector3(s * 0.5f, 0.1f, -0.39f), new Vector3(s * 0.5f, 0.48f, -0.25f), new Vector3(s * 0.5f, 0.8f, 0f), new Vector3(s * 0.5f, 0.48f, 0.25f), new Vector3(s * 0.5f, 0.1f, 0.39f)));
            }
            else
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.36f, 0f), new Vector3(1.2f, 0.1f, 0.6f), 0.025f);
                c.Simetrico(sx => c.Simetrico(sz => c.Rueda("rueda_" + (sx < 0 ? "i" : "d") + (sz < 0 ? "t" : "f"), new Vector3(sx * 0.45f, 0.17f, sz * 0.34f), 0.17f, 0.09f, Mat.Goma, Mat.Metal, 9)));
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * 0.55f, 0.72f, 0f), new Vector3(0.06f, 0.65f, 0.08f), 0.012f));
                c.Caja(Mat.Acento, new Vector3(0f, 1.02f, 0f), new Vector3(1.16f, 0.06f, 0.08f), 0.012f);
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 0.25f;
                    if (i == 0) c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Arma(c, new Vector3(x, 0.9f, 0.13f), new Vector3(0f, 1f, -0.14f).normalized, Vector3.forward, arma, 1f)); else Arma(c, new Vector3(x, 0.9f, 0.13f), new Vector3(0f, 1f, -0.14f).normalized, Vector3.forward, arma, 1f);
                    Arma(c, new Vector3(x + 0.12f, 0.9f, -0.13f), new Vector3(0f, 1f, 0.14f).normalized, Vector3.back, arma, 1f);
                }
                c.Cable(Mat.MetalOscuro, 0.022f, 6, new Vector3(-0.6f, 0.38f, -0.15f), new Vector3(-0.95f, 0.75f, -0.15f), new Vector3(-0.95f, 0.75f, 0.15f), new Vector3(-0.6f, 0.38f, 0.15f));
            }
        }

        static void Cuerpo(ConstructorDePieza c, float x, float an, float al, float fo)
        {
            c.Caja(Mat.MaderaOscura, new Vector3(x, 0.03f, 0f), new Vector3(an, 0.06f, fo), 0f);
            c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(x, al * 0.5f, s * (fo * 0.5f - 0.025f)), new Vector3(an, al, 0.05f), 0.012f));
            c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(x + s * (an * 0.5f - 0.025f), al * 0.5f, 0f), new Vector3(0.05f, al, fo - 0.1f), 0f));
            c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.MetalOscuro, new Vector3(x + sx * (an * 0.5f - 0.03f), al * 0.5f, sz * (fo * 0.5f - 0.03f)), new Vector3(0.075f, al + 0.012f, 0.075f), 0.008f)));
            c.Simetrico(s => c.Cable(Mat.Cuero, 0.02f, 5, new Vector3(x + s * an * 0.5f, al * 0.75f, -0.11f), new Vector3(x + s * (an * 0.5f + 0.09f), al * 0.55f, 0f), new Vector3(x + s * an * 0.5f, al * 0.75f, 0.11f)));
        }

        // Arma simplificada: 'd' = hacia la boca, 'u' = arriba del arma; centrada en p.
        static void Arma(ConstructorDePieza c, Vector3 p, Vector3 d, Vector3 u, string tipo, float e)
        {
            d = d.normalized; u = (u - d * Vector3.Dot(u, d)).normalized;
            Vector3 P(float a, float b) => p + d * (a * e) + u * (b * e);
            if (tipo == "pistola")
            {
                c.Barra(Mat.MetalOscuro, P(-0.11f, 0.02f), P(0.14f, 0.02f), 0.038f * e, 4);
                c.Barra(Mat.Negro, P(-0.08f, 0f), P(-0.13f, -0.15f), 0.033f * e, 4);
                c.Barra(Mat.Metal, P(0.14f, 0.02f), P(0.18f, 0.02f), 0.022f * e, 6);
                return;
            }
            if (tipo == "lanzador")
            {
                c.Barra(Mat.Oliva, P(-0.45f, 0f), P(0.35f, 0f), 0.062f * e, 7);
                c.Revolucion(Mat.MetalOscuro, P(0.43f, 0f), d, 7, new Vector2(0.05f * e, -0.09f * e), new Vector2(0.1f * e, 0f), new Vector2(0f, 0.15f * e));
                c.Barra(Mat.Negro, P(-0.05f, -0.03f), P(-0.09f, -0.16f), 0.026f * e, 4);
                c.Barra(Mat.Negro, P(0.18f, -0.03f), P(0.16f, -0.15f), 0.026f * e, 4);
                return;
            }
            bool esc = tipo == "escopeta";
            // culata, cajon, cano, cargador o bomba
            c.Barra(esc ? Mat.Madera : Mat.Negro, P(-0.46f, -0.07f), P(-0.19f, 0f), 0.045f * e, 4);
            c.Barra(Mat.MetalOscuro, P(-0.2f, 0f), P(0.14f, 0f), 0.048f * e, 4);
            c.Barra(Mat.Metal, P(0.14f, 0.015f), P(0.48f, 0.015f), (esc ? 0.028f : 0.02f) * e, 6);
            if (esc) c.Barra(Mat.Madera, P(0.19f, -0.035f), P(0.34f, -0.035f), 0.033f * e, 6);
            else { c.Barra(Mat.Negro, P(0.04f, -0.02f), P(0.09f, -0.19f), 0.033f * e, 4); c.Barra(Mat.Negro, P(-0.08f, 0.075f), P(0.07f, 0.075f), 0.022f * e, 6); }
            c.Barra(Mat.Negro, P(-0.11f, -0.02f), P(-0.15f, -0.13f), 0.025f * e, 4);
        }
    }
}
