using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Carpas y refugios. E: forma(canadiense|hospital|tunel|chapa|tipi|yurta|domo|toldo|pabellon|troncos), vientos, cruz, chimenea, sacos, antena, cajas, porche.
    [FamiliaMil("carpas_y_refugios", "desplegables")]
    public sealed class Familia_CarpasYRefugios : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string forma = f.Texto("forma", "canadiense");
            float an = f.Num("ancho", 2.4f), al = f.Num("alto", 1.6f), la = f.Num("largo", 3f);
            var lona = Mat.Acento;
            float h = an * 0.5f, z0 = -la * 0.5f, z1 = la * 0.5f;
            if (forma == "canadiense" || forma == "hospital" || forma == "tunel" || forma == "chapa")
            {
                Vector2[] o;
                if (forma == "canadiense") o = new[] { V(-h, 0), V(0, al), V(h, 0) };
                else if (forma == "hospital") o = new[] { V(-h, 0), V(-h, al * 0.62f), V(0, al), V(h, al * 0.62f), V(h, 0) };
                else
                {
                    o = new Vector2[9];
                    for (int i = 0; i < 9; i++) { float g = Mathf.PI * (1f - i / 8f); o[i] = V(Mathf.Cos(g) * h, i == 0 || i == 8 ? 0f : Mathf.Sin(g) * al); }
                }
                Cascara(c, forma == "chapa" ? Mat.Acento : lona, o, 0.06f, z0, z1);
                // fondo y frente con puerta
                c.Frente(forma == "chapa" ? Mat.MetalOscuro : lona, o, 0.05f, z0 + 0.03f);
                float dw = Mathf.Min(0.55f, h * 0.45f), dh = al * (forma == "canadiense" ? 0.52f : 0.68f);
                var frente = new Vector2[o.Length + 4];
                o.CopyTo(frente, 0);
                frente[o.Length] = V(dw, 0); frente[o.Length + 1] = V(dw, dh); frente[o.Length + 2] = V(-dw, dh); frente[o.Length + 3] = V(-dw, 0);
                var matFrente = forma == "chapa" ? Mat.MetalOscuro : forma == "hospital" ? Mat.Blanco : lona;
                c.Frente(matFrente, frente, 0.05f, z1 - 0.03f);
                Puerta(c, forma == "chapa" ? Mat.Metal : Mat.Tela, dw, dh, z1 - 0.02f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * dw, 0f, z1), new Vector3(s * dw, dh, z1), 0.028f, 6));
                c.Barra(Mat.MetalOscuro, new Vector3(-dw, dh, z1), new Vector3(dw, dh, z1), 0.028f, 6);
                // costillas / cumbrera
                if (forma == "tunel" || forma == "chapa")
                {
                    int n = forma == "chapa" ? 7 : 4;
                    for (int k = 0; k < n; k++)
                    {
                        float z = z0 + la * k / (n - 1);
                        var p = new Vector3[9];
                        for (int i = 0; i < 9; i++) p[i] = new Vector3(o[i].x * 1.015f, o[i].y * 1.015f, z);
                        for (int i = 0; i < 8; i++) c.Barra(forma == "chapa" ? Mat.Metal : Mat.MetalOscuro, p[i], p[i + 1], forma == "chapa" ? 0.045f : 0.032f, 5);
                    }
                }
                else
                {
                    c.Barra(Mat.MaderaOscura, new Vector3(0f, al + 0.02f, z0 - 0.15f), new Vector3(0f, al + 0.02f, z1 + 0.15f), 0.04f, 8);
                    c.Simetrico(s => c.Barra(Mat.MaderaOscura, new Vector3(0f, 0f, s * (la * 0.5f + 0.08f)), new Vector3(0f, al + 0.14f, s * (la * 0.5f + 0.08f)), 0.035f, 8));
                }
                if (forma == "hospital")
                {
                    c.Simetrico(s => c.Repetir(3, i => c.Caja(Mat.Vidrio, new Vector3(s * (h + 0.005f), al * 0.36f, z0 + la * (0.22f + 0.28f * i)), new Vector3(0.03f, al * 0.18f, la * 0.14f), 0.008f)));
                    c.Simetrico(s => c.Barra(Mat.Tela, new Vector3(s * h, al * 0.62f, z0), new Vector3(s * h, al * 0.62f, z1), 0.035f, 6));
                }
                c.Colision(new Vector3(-h + 0.15f, al * 0.35f, 0f), new Vector3(0.3f, al * 0.7f, la));
                c.Colision(new Vector3(h - 0.15f, al * 0.35f, 0f), new Vector3(0.3f, al * 0.7f, la));
                c.Colision(new Vector3(0f, al * 0.4f, z0 + 0.1f), new Vector3(an * 0.7f, al * 0.8f, 0.2f));
            }
            else if (forma == "tipi")
            {
                c.Revolucion(lona, Vector3.zero, Eje.Y, 10, new Vector2(h, 0f), new Vector2(0.14f, al), new Vector2(0.1f, al), new Vector2(h - 0.07f, 0f), new Vector2(h, 0f));
                c.Repetir(6, i => { float g = i * Mathf.PI / 3f + 0.3f; var d = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g)); c.Barra(Mat.Madera, d * h * 1.06f, new Vector3(-d.x * 0.38f, al * 1.33f, -d.z * 0.38f), 0.04f, 7); });
                c.Anillo(Mat.Rojo, new Vector3(0f, al * 0.3f, 0f), h * 0.72f, 0.07f, Eje.Y, 20, 5);
                c.Anillo(Mat.Blanco, new Vector3(0f, al * 0.62f, 0f), h * 0.42f, 0.06f, Eje.Y, 18, 5);
                var puerta = c.NuevoGrupo("Puerta", new Vector3(0f, al * 0.55f, h * 0.55f), Mov.Oculta);
                c.En(puerta, () => Losa(c, Mat.Cuero, 0.05f, new Vector3(-h * 0.33f, 0.02f, h * 0.98f), new Vector3(h * 0.33f, 0.02f, h * 0.98f), new Vector3(0f, al * 0.55f, h * 0.5f)));
                var ab = c.NuevoGrupo("Abierta", new Vector3(0f, al * 0.55f, h * 0.55f), Mov.Muestra);
                c.En(ab, () => Losa(c, Mat.Negro, 0.05f, new Vector3(-h * 0.33f, 0.02f, h * 0.99f), new Vector3(h * 0.33f, 0.02f, h * 0.99f), new Vector3(0f, al * 0.55f, h * 0.51f)));
            }
            else if (forma == "yurta")
            {
                float hw = al * 0.55f;
                c.Cilindro(lona, new Vector3(0f, hw * 0.5f, 0f), h, hw, Eje.Y, 16);
                c.Revolucion(Mat.Blanco, Vector3.zero, Eje.Y, 16, new Vector2(h * 1.1f, hw - 0.04f), new Vector2(h * 0.24f, al), new Vector2(h * 0.24f, al + 0.14f), new Vector2(0f, al + 0.26f));
                c.Anillo(Mat.MaderaOscura, new Vector3(0f, hw, 0f), h * 1.06f, 0.1f, Eje.Y, 20, 6);
                c.Anillo(Mat.Rojo, new Vector3(0f, hw * 0.55f, 0f), h, 0.09f, Eje.Y, 20, 5);
                c.Repetir(8, i => { float g = i * Mathf.PI / 4f; var d = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g)); c.Barra(Mat.MaderaOscura, d * h * 1.09f + Vector3.up * hw, d * h * 0.24f + Vector3.up * (al + 0.02f), 0.025f, 5); });
                c.Caja(Mat.MaderaOscura, new Vector3(0f, hw * 0.48f, h - 0.02f), new Vector3(0.95f, hw * 0.96f, 0.12f), 0.02f);
                var puerta = c.NuevoGrupo("Puerta", new Vector3(-0.38f, 0f, h + 0.07f), Mov.Rota, Vector3.up, -100f);
                c.En(puerta, () => { c.Caja(Mat.Madera, new Vector3(0f, hw * 0.45f, h + 0.065f), new Vector3(0.76f, hw * 0.88f, 0.05f), 0.012f); c.Esfera(Mat.Laton, new Vector3(0.27f, hw * 0.45f, h + 0.11f), 0.035f, 8, 4); });
            }
            else if (forma == "domo")
            {
                c.Cupula(lona, Vector3.zero, h, al, 14, 5);
                c.Repetir(3, i => { float g = i * Mathf.PI / 3f + 0.5f; var d = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g)); Vector3 prev = d * h * 1.02f; for (int k = 1; k <= 10; k++) { float a = k * Mathf.PI / 10f; var p = d * (Mathf.Cos(a) * h * 1.02f) + Vector3.up * (Mathf.Sin(a) * al * 1.02f); c.Barra(Mat.MetalOscuro, prev, p, 0.025f, 5); prev = p; } });
                // tunel de entrada
                var o = new Vector2[7];
                for (int i = 0; i < 7; i++) { float g = Mathf.PI * (1f - i / 6f); o[i] = V(Mathf.Cos(g) * 0.62f, i == 0 || i == 6 ? 0f : Mathf.Sin(g) * al * 0.62f); }
                Cascara(c, lona, o, 0.06f, h * 0.55f, h + 0.55f);
                var puerta = c.NuevoGrupo("Puerta", new Vector3(0f, al * 0.6f, h + 0.55f), Mov.Oculta);
                c.En(puerta, () => c.Frente(Mat.Tela, o, 0.04f, h + 0.52f));
                c.Frente(Mat.Negro, o, 0.03f, h * 0.82f);
            }
            else if (forma == "toldo")
            {
                c.Simetrico(s => c.Barra(Mat.Madera, new Vector3(s * h, 0f, z1), new Vector3(s * h, al, z1), 0.05f, 8));
                c.Barra(Mat.Madera, new Vector3(-h - 0.12f, al, z1), new Vector3(h + 0.12f, al, z1), 0.045f, 8);
                Losa(c, lona, 0.05f, new Vector3(-h, al + 0.05f, z1 + 0.12f), new Vector3(h, al + 0.05f, z1 + 0.12f), new Vector3(h, 0.04f, z0), new Vector3(-h, 0.04f, z0));
                c.Simetrico(s => Losa(c, lona, 0.04f, new Vector3(s * h, al * 0.95f, z1 - 0.1f), new Vector3(s * h, 0.02f, z0 + 0.15f), new Vector3(s * h, 0.02f, z1 - la * 0.4f)));
                c.Caja(Mat.Tela, new Vector3(-h * 0.35f, 0.07f, z1 - la * 0.35f), new Vector3(0.65f, 0.12f, 1.6f), 0.05f);
                c.Cilindro(Mat.Verde, new Vector3(-h * 0.35f, 0.18f, z1 - la * 0.35f - 0.6f), 0.13f, 0.62f, Eje.X, 10);
                var fuego = c.NuevoGrupo("Luz", new Vector3(h * 0.4f, al, z1), Mov.Muestra);
                c.En(fuego, () => c.Esfera(Mat.LuzAmbar, new Vector3(h * 0.4f, al - 0.3f, z1), 0.09f, 8, 4));
                c.Barra(Mat.MetalOscuro, new Vector3(h * 0.4f, al, z1), new Vector3(h * 0.4f, al - 0.2f, z1), 0.012f, 5);
                c.Caja(Mat.MetalOscuro, new Vector3(h * 0.4f, al - 0.3f, z1), new Vector3(0.13f, 0.2f, 0.13f), 0.03f);
            }
            else if (forma == "pabellon")
            {
                var cima = new Vector3(0f, al + al * 0.36f, 0f);
                var e = new[] { new Vector3(-h, al, z0), new Vector3(h, al, z0), new Vector3(h, al, z1), new Vector3(-h, al, z1) };
                c.Simetrico(sx => c.Simetrico(sz => { c.Barra(Mat.Metal, new Vector3(sx * h, 0f, sz * la * 0.5f), new Vector3(sx * h, al, sz * la * 0.5f), 0.045f, 8); c.Cilindro(Mat.MetalOscuro, new Vector3(sx * h, 0.03f, sz * la * 0.5f), 0.14f, 0.06f, Eje.Y, 8); }));
                for (int i = 0; i < 4; i++)
                {
                    var a = e[i]; var b = e[(i + 1) % 4];
                    Losa(c, i % 2 == 0 ? Mat.Blanco : lona, 0.04f, a, b, cima);
                    for (int k = 0; k < 6; k++)
                    {
                        var p = Vector3.Lerp(a, b, k / 6f); var q = Vector3.Lerp(a, b, (k + 1) / 6f);
                        Losa(c, k % 2 == 0 ? lona : Mat.Blanco, 0.04f, p, q, q + Vector3.down * 0.2f, (p + q) * 0.5f + Vector3.down * 0.3f, p + Vector3.down * 0.2f);
                    }
                }
                c.Esfera(Mat.Laton, cima + Vector3.up * 0.06f, 0.09f, 8, 4);
                c.Caja(Mat.Madera, new Vector3(0f, 0.8f, -la * 0.15f), new Vector3(an * 0.55f, 0.07f, 0.7f), 0.02f);
                c.Simetrico(sx => c.Barra(Mat.MetalOscuro, new Vector3(sx * an * 0.23f, 0f, -la * 0.15f), new Vector3(sx * an * 0.23f, 0.79f, -la * 0.15f), 0.04f, 6));
                c.Colision(new Vector3(0f, al + 0.2f, 0f), new Vector3(an, 0.6f, la));
                c.Colision(new Vector3(0f, 0.42f, -la * 0.15f), new Vector3(an * 0.55f, 0.85f, 0.7f));
            }
            else // troncos
            {
                int n = 7; float r = al / (n * 2f) * 1.05f;
                for (int i = 0; i < n; i++)
                {
                    float y = r + i * al / n;
                    var m = i % 2 == 0 ? Mat.Madera : Mat.MaderaOscura;
                    c.Simetrico(s => c.Cilindro(m, new Vector3(s * h, y, 0f), r, la + 0.3f, Eje.Z, 9));
                    c.Cilindro(m, new Vector3(0f, y, z0), r, an + 0.3f, Eje.X, 9);
                    if (y < al * 0.72f) c.Simetrico(s => c.Cilindro(m, new Vector3(s * (h * 0.5f + 0.25f), y, z1), r, h - 0.5f, Eje.X, 9));
                    else c.Cilindro(m, new Vector3(0f, y, z1), r, an + 0.3f, Eje.X, 9);
                }
                Losa(c, lona, 0.09f, new Vector3(-h - 0.25f, al + 0.55f, z1 + 0.35f), new Vector3(h + 0.25f, al + 0.55f, z1 + 0.35f), new Vector3(h + 0.25f, al, z0 - 0.3f), new Vector3(-h - 0.25f, al, z0 - 0.3f));
                c.Repetir(5, i => { float x = -h + i * an / 4f; c.Barra(Mat.MaderaOscura, new Vector3(x, al + 0.62f, z1 + 0.42f), new Vector3(x, al + 0.07f, z0 - 0.37f), 0.055f, 7); });
                c.Simetrico(s => c.Barra(Mat.MaderaOscura, new Vector3(s * h, al - 0.1f, z1), new Vector3(s * h, al + 0.5f, z1), 0.09f, 8));
                var puerta = c.NuevoGrupo("Puerta", new Vector3(-0.5f, al * 0.7f, z1), Mov.Oculta);
                c.En(puerta, () => c.Caja(Mat.Tela, new Vector3(0f, al * 0.36f, z1), new Vector3(0.95f, al * 0.7f, 0.05f), 0.012f));
                var ab = c.NuevoGrupo("Abierta", new Vector3(0f, al * 0.72f, z1), Mov.Muestra);
                c.En(ab, () => c.Cilindro(Mat.Tela, new Vector3(0f, al * 0.7f, z1 + 0.08f), 0.09f, 1f, Eje.X, 8));
                c.Colision(new Vector3(-h, al * 0.5f, 0f), new Vector3(0.3f, al, la));
                c.Colision(new Vector3(h, al * 0.5f, 0f), new Vector3(0.3f, al, la));
                c.Colision(new Vector3(0f, al * 0.5f, z0), new Vector3(an, al, 0.3f));
            }

            // ---- accesorios ----
            if (f.Si("vientos"))
                c.Simetrico(sx => c.Repetir(3, i =>
                {
                    float z = z0 + la * i * 0.5f;
                    var suelo = new Vector3(sx * (h + 0.75f), 0f, z);
                    var alto = forma == "canadiense" ? new Vector3(sx * h * 0.45f, al * 0.55f, z) : new Vector3(sx * h * 0.97f, al * 0.6f, z);
                    c.Barra(Mat.Negro, suelo + Vector3.up * 0.14f, alto, 0.015f, 5);
                    c.Barra(Mat.Metal, suelo, suelo + new Vector3(sx * 0.07f, 0.22f, 0f), 0.03f, 6);
                }));
            if (f.Si("cruz"))
            {
                var p = new Vector3(0f, al * 0.83f, z1 + 0.01f);
                if (forma == "tunel") p.y = al * 0.84f;
                c.Cilindro(Mat.Blanco, p, al * 0.14f, 0.03f, Eje.Z, 16);
                c.Caja(Mat.Rojo, p + Vector3.forward * 0.02f, new Vector3(al * 0.2f, al * 0.065f, 0.02f));
                c.Caja(Mat.Rojo, p + Vector3.forward * 0.02f, new Vector3(al * 0.065f, al * 0.2f, 0.021f));
                var techo = new Vector3(0f, al + 0.09f, 0f);
                c.Caja(Mat.Blanco, techo, new Vector3(0.66f, 0.04f, 0.66f), 0.01f);
                c.Caja(Mat.Rojo, techo + Vector3.up * 0.022f, new Vector3(0.52f, 0.02f, 0.17f));
                c.Caja(Mat.Rojo, techo + Vector3.up * 0.023f, new Vector3(0.17f, 0.02f, 0.52f));
            }
            if (f.Si("chimenea"))
            {
                float x = h * 0.55f, z = z0 + la * 0.25f;
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, al * 0.8f + 0.2f, z), 0.1f, al * 0.8f, Eje.Y, 10);
                c.Cono(Mat.Metal, new Vector3(x, al * 1.2f + 0.3f, z), 0.2f, 0.03f, 0.18f, Eje.Y, 10);
            }
            if (f.Si("sacos"))
                c.Simetrico(sx =>
                {
                    int n = Mathf.Max(3, Mathf.RoundToInt(la / 0.6f));
                    for (int fila = 0; fila < 3; fila++)
                        for (int i = 0; i < n - fila % 2; i++)
                            c.Caja(Mat.Arena, new Vector3(sx * (h + 0.2f - fila * 0.04f), 0.09f + fila * 0.165f, z0 + (i + 0.5f + (fila % 2) * 0.5f) * la / n), new Vector3(0.36f, 0.18f, la / n * 0.97f), 0.07f);
                });
            if (f.Si("antena"))
            {
                var b = new Vector3(-h - 0.45f, 0f, z0);
                c.Barra(Mat.Metal, b, b + Vector3.up * (al * 1.7f), 0.035f, 8);
                c.Repetir(3, i => c.Barra(Mat.MetalOscuro, b + new Vector3(-0.25f, al * (1.3f + i * 0.18f), 0f), b + new Vector3(0.25f, al * (1.3f + i * 0.18f), 0f), 0.022f, 6));
                c.Caja(Mat.Oliva, b + Vector3.up * 0.2f, new Vector3(0.4f, 0.4f, 0.3f), 0.04f);
            }
            if (f.Si("cajas"))
            {
                float x = h + 0.45f, z = z1 - 0.3f;
                c.Caja(Mat.Madera, new Vector3(x, 0.25f, z), new Vector3(0.55f, 0.5f, 0.55f), 0.04f);
                c.Caja(Mat.Oliva, new Vector3(x + 0.05f, 0.22f, z - 0.68f), new Vector3(0.45f, 0.44f, 0.65f), 0.05f);
                c.Caja(Mat.Madera, new Vector3(x, 0.68f, z + 0.02f), new Vector3(0.4f, 0.36f, 0.4f), 0.03f, new Vector3(0f, 18f, 0f));
            }
            if (f.Si("porche"))
            {
                float py = al * 0.72f;
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * h * 0.75f, 0f, z1 + 1.1f), new Vector3(s * h * 0.75f, py, z1 + 1.1f), 0.035f, 8));
                Losa(c, lona, 0.04f, new Vector3(-h * 0.8f, al * 0.83f, z1), new Vector3(h * 0.8f, al * 0.83f, z1), new Vector3(h * 0.8f, py, z1 + 1.15f), new Vector3(-h * 0.8f, py, z1 + 1.15f));
            }
        }

        static Vector2 V(float x, float y) => new Vector2(x, y);

        // Cascara de lona abierta abajo: contorno exterior extruido entre z0 y z1.
        static void Cascara(ConstructorDePieza c, Mat m, Vector2[] o, float g, float z0, float z1)
        {
            int n = o.Length; var p = new Vector2[n * 2]; var centro = new Vector2(0f, 0f);
            for (int i = 0; i < n; i++)
            {
                p[i] = o[i];
                var q = o[i] + (centro - o[i]).normalized * g;
                if (i == 0) q = new Vector2(o[i].x + g * 1.6f, 0f);
                if (i == n - 1) q = new Vector2(o[i].x - g * 1.6f, 0f);
                p[n * 2 - 1 - i] = q;
            }
            c.Frente(m, p, z1 - z0, (z0 + z1) * 0.5f);
        }

        // Puerta de lona: cerrada en reposo, enrollada al abrir.
        static void Puerta(ConstructorDePieza c, Mat m, float dw, float dh, float z)
        {
            var g = c.NuevoGrupo("Puerta", new Vector3(0f, dh, z), Mov.Oculta);
            c.En(g, () =>
            {
                c.Caja(m, new Vector3(0f, dh * 0.5f, z - 0.02f), new Vector3(dw * 2f, dh, 0.03f), 0.006f);
                c.Barra(Mat.Negro, new Vector3(0f, 0.02f, z), new Vector3(0f, dh - 0.02f, z), 0.014f, 5);
            });
            var a = c.NuevoGrupo("Enrollada", new Vector3(0f, dh, z), Mov.Muestra);
            c.En(a, () => c.Cilindro(m, new Vector3(0f, dh - 0.08f, z + 0.08f), 0.09f, dw * 2f, Eje.X, 10));
        }

        // Placa convexa de grosor g a partir de sus vertices.
        static void Losa(ConstructorDePieza c, Mat mat, float g, params Vector3[] p)
        {
            var m = c.Actual.De(mat);
            var centro = Vector3.zero; foreach (var v in p) centro += v; centro /= p.Length;
            var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]).normalized * (g * 0.5f);
            var a = new Vector3[p.Length]; var b = new Vector3[p.Length];
            for (int i = 0; i < p.Length; i++) { a[i] = p[i] + n; b[i] = p[i] - n; }
            m.Cara(centro, a); m.Cara(centro, b);
            for (int i = 0; i < p.Length; i++) { int j = (i + 1) % p.Length; m.Cara(centro, a[i], a[j], b[j], b[i]); }
        }
    }
}
