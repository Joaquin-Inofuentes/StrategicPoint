using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Generadores. E: motor(jaula|carenado|contenedor|volante|turbina), base(patin|ruedas|remolque|patas), tanque(arriba|lateral|trasero|ninguno),
    // escape(vertical|lateral|doble|ninguno), extra(mastil|bobinas|solar|manivela|cables|bidones|ninguno).
    [FamiliaMil("generadores", "mecanismos")]
    public sealed class Familia_Generadores : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string motor = f.Texto("motor", "jaula"), bas = f.Texto("base", "patin"), tanque = f.Texto("tanque", "arriba");
            string escape = f.Texto("escape", "vertical"), extra = f.Texto("extra", "ninguno");
            float W = f.Num("largo", 1.4f), D = 0.7f, a = W * 0.5f;
            float y = bas == "patin" ? 0.16f : bas == "ruedas" ? 0.3f : bas == "remolque" ? 0.52f : 0.42f;   // piso del equipo
            float top;
            var tablero = new Vector3(0f, y + 0.4f, D * 0.5f);

            // ---- base
            if (bas == "patin")
            {
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.05f, s * D * 0.36f), new Vector3(W + 0.24f, 0.1f, 0.12f), 0.03f);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * a * 0.7f, 0.12f, 0f), new Vector3(0.12f, 0.08f, D), 0.02f);
                });
            }
            else if (bas == "ruedas")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y - 0.05f, 0f), new Vector3(W + 0.06f, 0.09f, D * 0.9f), 0.025f);
                c.Simetrico(s => c.Rueda(s < 0 ? "RuedaTras" : "RuedaDel", new Vector3(-a * 0.7f, 0.17f, s * (D * 0.5f + 0.05f)), 0.17f, 0.1f, Mat.Goma, Mat.Amarillo, 8));
                c.Barra(Mat.Acero, new Vector3(-a * 0.7f, 0.17f, -D * 0.5f), new Vector3(-a * 0.7f, 0.17f, D * 0.5f), 0.025f, 6);
                c.Barra(Mat.MetalOscuro, new Vector3(a * 0.8f, y - 0.05f, 0f), new Vector3(a * 0.8f, 0f, 0f), 0.045f, 6);
                c.Cable(Mat.Acero, 0.028f, 6, new Vector3(-a, y - 0.04f, -D * 0.25f), new Vector3(-a - 0.3f, y + 0.4f, -D * 0.25f), new Vector3(-a - 0.3f, y + 0.4f, D * 0.25f), new Vector3(-a, y - 0.04f, D * 0.25f));
            }
            else if (bas == "remolque")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y - 0.06f, 0f), new Vector3(W + 0.2f, 0.12f, D));
                c.Simetrico(s =>
                {
                    var p = new Vector3(-a * 0.2f, 0.3f, s * (D * 0.5f + 0.13f));
                    var g = c.NuevoGrupo(s < 0 ? "RuedaTras" : "RuedaDel", p, Mov.Rueda, Vector3.forward);
                    c.En(g, () => { c.Cilindro(Mat.Goma, p, 0.3f, 0.18f, Eje.Z, 10); c.Cilindro(Mat.Acero, p, 0.16f, 0.2f, Eje.Z, 6); });
                    c.Caja(Mat.Oliva, new Vector3(p.x, 0.64f, p.z), new Vector3(0.66f, 0.06f, 0.24f));
                    c.Barra(Mat.MetalOscuro, new Vector3(a, y - 0.06f, s * D * 0.3f), new Vector3(a + 0.6f, y - 0.06f, 0f), 0.04f, 6);
                });
                c.Cilindro(Mat.Acero, new Vector3(a + 0.62f, y - 0.06f, 0f), 0.07f, 0.1f, Eje.Y, 8);
                c.Barra(Mat.Acero, new Vector3(a + 0.45f, y - 0.06f, 0f), new Vector3(a + 0.45f, 0f, 0f), 0.035f, 6);
            }
            else
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y - 0.05f, 0f), new Vector3(W, 0.1f, D), 0.03f);
                c.Simetrico(sx => c.Simetrico(sz =>
                {
                    var pie = new Vector3(sx * (a + 0.1f), 0.03f, sz * (D * 0.5f + 0.08f));
                    c.Barra(Mat.Acero, new Vector3(sx * (a - 0.1f), y - 0.06f, sz * (D * 0.5f - 0.1f)), pie, 0.045f, 6);
                    c.Cilindro(Mat.Amarillo, pie, 0.1f, 0.06f, Eje.Y, 8);
                }));
            }

            // ---- maquina
            if (motor == "carenado")
            {
                top = y + 0.82f;
                c.Caja(Mat.Acento, new Vector3(0f, y + 0.4f, 0f), new Vector3(W, 0.8f, D), 0.15f);
                c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(-a * 0.62f + i * 0.09f, y + 0.4f, D * 0.5f), new Vector3(0.04f, 0.42f, 0.02f)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, top, 0f), new Vector3(W * 0.5f, 0.06f, D * 0.5f), 0.02f);
                tablero = new Vector3(a * 0.45f, y + 0.45f, D * 0.5f);
            }
            else if (motor == "contenedor")
            {
                top = y + 1.2f;
                c.Caja(Mat.Acento, new Vector3(0f, y + 0.6f, 0f), new Vector3(W, 1.2f, D), 0.04f);
                int n = (int)(W / 0.22f);
                for (int i = 0; i < n; i++) c.Caja(Mat.Acento, new Vector3(-a + W * (i + 0.5f) / n, y + 0.6f, -D * 0.5f), new Vector3(0.09f, 1.06f, 0.05f));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (a - 0.02f), y + 0.6f, 0f), new Vector3(0.08f, 1.24f, D + 0.05f), 0.02f));
                var rc = new Vector3(-a * 0.48f, y + 0.62f, D * 0.5f);
                c.Cilindro(Mat.Negro, rc, 0.3f, 0.03f, Eje.Z, 14);
                Ventilador(c, rc + Vector3.forward * 0.03f, 0.27f, Eje.Z);
                c.Anillo(Mat.Acero, rc + Vector3.forward * 0.05f, 0.3f, 0.04f, Eje.Z, 14, 4);
                tablero = new Vector3(a * 0.4f, y + 0.65f, D * 0.5f);
            }
            else if (motor == "volante")
            {
                top = y + 0.68f;
                c.Caja(Mat.Acento, new Vector3(-a * 0.35f, y + 0.22f, 0f), new Vector3(W * 0.42f, 0.44f, D * 0.6f), 0.08f);
                c.Cilindro(Mat.Acero, new Vector3(-a * 0.35f, y + 0.55f, 0f), 0.15f, 0.26f, Eje.Y, 10);
                c.Repetir(3, i => c.Cilindro(Mat.MetalOscuro, new Vector3(-a * 0.35f, y + 0.49f + i * 0.07f, 0f), 0.19f, 0.025f, Eje.Y, 8));
                c.Cilindro(Mat.Laton, new Vector3(a * 0.42f, y + 0.3f, 0f), 0.24f, W * 0.34f, Eje.X, 12);
                c.Barra(Mat.Acero, new Vector3(-a * 0.35f, y + 0.3f, 0f), new Vector3(a * 0.45f, y + 0.3f, 0f), 0.05f, 8);
                var p = new Vector3(a * 0.05f, y + 0.4f, D * 0.42f);
                c.Barra(Mat.MetalOscuro, new Vector3(p.x, y + 0.4f, -0.1f), p, 0.04f, 6);
                c.Caja(Mat.MetalOscuro, new Vector3(p.x, y + 0.2f, 0f), new Vector3(0.1f, 0.42f, 0.16f), 0.02f);
                var g = c.NuevoGrupo("Volante", p, Mov.Giro, Vector3.forward, 1.5f);
                c.En(g, () =>
                {
                    c.Anillo(Mat.Rojo, p, 0.36f, 0.09f, Eje.Z, 16, 4);
                    c.Repetir(3, i => { float an = i * Mathf.PI / 3f; var d = new Vector3(Mathf.Cos(an), Mathf.Sin(an), 0f) * 0.34f; c.Barra(Mat.Rojo, p - d, p + d, 0.028f, 6); });
                    c.Cilindro(Mat.Acero, p, 0.08f, 0.14f, Eje.Z, 8);
                });
                tablero = new Vector3(a * 0.72f, y + 0.58f, D * 0.2f);
                c.Caja(Mat.MetalOscuro, new Vector3(tablero.x, y + 0.3f, tablero.z - 0.1f), new Vector3(0.08f, 0.6f, 0.08f), 0.015f);
            }
            else if (motor == "turbina")
            {
                top = y + 0.8f;
                c.Revolucion(Mat.Acento, new Vector3(0f, y + 0.42f, 0f), Eje.X, 12, new Vector2(0.3f, -a), new Vector2(0.38f, -a * 0.7f), new Vector2(0.27f, -a * 0.25f), new Vector2(0.27f, a * 0.45f), new Vector2(0.34f, a * 0.65f), new Vector2(0.22f, a));
                c.Cilindro(Mat.Negro, new Vector3(-a - 0.005f, y + 0.42f, 0f), 0.26f, 0.02f, Eje.X, 10);
                Ventilador(c, new Vector3(-a - 0.03f, y + 0.42f, 0f), 0.24f, Eje.X);
                c.Repetir(2, i => c.Anillo(Mat.Acero, new Vector3(-a * 0.1f + i * a * 0.38f, y + 0.42f, 0f), 0.29f, 0.06f, Eje.X, 10, 3));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * a * 0.45f, y + 0.08f, 0f), new Vector3(0.14f, 0.2f, D * 0.55f), 0.03f));
                tablero = new Vector3(a * 0.15f, y + 0.22f, D * 0.5f - 0.03f);
            }
            else   // jaula abierta con motor a la vista
            {
                top = y + 0.84f;
                c.Simetrico(sz => c.Cable(Mat.Amarillo, 0.034f, 5, new Vector3(-a, y, sz * D * 0.48f), new Vector3(-a, top, sz * D * 0.48f), new Vector3(a, top, sz * D * 0.48f), new Vector3(a, y, sz * D * 0.48f)));
                c.Simetrico(sx => c.Barra(Mat.Amarillo, new Vector3(sx * a, top, -D * 0.48f), new Vector3(sx * a, top, D * 0.48f), 0.032f, 5));
                c.Caja(Mat.MetalOscuro, new Vector3(-a * 0.45f, y + 0.22f, -0.02f), new Vector3(W * 0.36f, 0.42f, D * 0.6f), 0.08f);
                c.Cilindro(Mat.Acero, new Vector3(-a * 0.45f, y + 0.5f, -0.02f), 0.14f, 0.2f, Eje.Y, 8);
                c.Repetir(3, i => c.Cilindro(Mat.Gris, new Vector3(-a * 0.45f, y + 0.44f + i * 0.06f, -0.02f), 0.175f, 0.022f, Eje.Y, 8));
                c.Cilindro(Mat.Acento, new Vector3(a * 0.3f, y + 0.24f, -0.02f), 0.23f, W * 0.36f, Eje.X, 10);
                c.Cilindro(Mat.MetalOscuro, new Vector3(a * 0.72f, y + 0.24f, -0.02f), 0.14f, 0.1f, Eje.X, 10);
                tablero = new Vector3(a * 0.35f, y + 0.34f, D * 0.42f);
            }

            // ---- tablero con piloto
            c.Caja(Mat.Gris, tablero + new Vector3(0f, 0f, 0.015f), new Vector3(0.34f, 0.26f, 0.07f), 0.022f);
            c.Cilindro(Mat.Blanco, tablero + new Vector3(-0.08f, 0.04f, 0.055f), 0.055f, 0.015f, Eje.Z, 6);
            c.Caja(Mat.Negro, tablero + new Vector3(0.07f, -0.04f, 0.06f), new Vector3(0.07f, 0.1f, 0.03f), 0.008f);
            var luz = tablero + new Vector3(0.08f, 0.075f, 0.055f);
            c.Esfera(Mat.LuzRoja, luz, 0.03f, 6, 3);
            var on = c.NuevoGrupo("Piloto", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0f, 0.008f), 0.036f, 6, 3));

            // ---- tanque
            if (tanque == "arriba")
            {
                float r = 0.18f;
                var p = new Vector3(motor == "turbina" || motor == "volante" ? -a * 0.2f : 0f, top + r + 0.04f, -0.08f);
                if (motor == "volante") p.y = y + 0.95f;
                c.Revolucion(Mat.Rojo, p, Eje.X, 10, new Vector2(0f, -W * 0.34f), new Vector2(r, -W * 0.29f), new Vector2(r, W * 0.29f), new Vector2(0f, W * 0.34f));
                c.Cilindro(Mat.Negro, p + Vector3.up * r, 0.055f, 0.06f, Eje.Y, 8);
                float yb = motor == "volante" ? y : top - 0.02f;
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(p.x + s * W * 0.22f, (yb + p.y - r * 0.6f) * 0.5f, p.z - (motor == "volante" ? 0.25f : 0f)), new Vector3(0.06f, p.y - r * 0.6f - yb, 0.14f), 0.01f));
                if (motor == "volante") c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(p.x + s * W * 0.22f, p.y - r * 0.8f, p.z - 0.12f), new Vector3(0.06f, 0.05f, 0.3f)));
                if (motor == "jaula") c.Simetrico(s => c.Caja(Mat.Amarillo, new Vector3(p.x + s * W * 0.22f, yb, 0f), new Vector3(0.09f, 0.05f, D * 0.96f)));
                top = p.y + r;
            }
            else if (tanque == "lateral")
            {
                float x = -a - 0.3f;
                c.Cilindro(Mat.Rojo, new Vector3(x, y + 0.42f, 0f), 0.21f, 0.74f, Eje.Y, 8);
                c.Cupula(Mat.Rojo, new Vector3(x, y + 0.79f, 0f), 0.21f, 0.09f, 8, 2);
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, y + 0.03f, 0f), 0.23f, 0.06f, Eje.Y, 8);
                c.Caja(Mat.MetalOscuro, new Vector3(x + 0.15f, y, 0f), new Vector3(0.34f, 0.06f, 0.24f));
                c.Cable(Mat.Negro, 0.025f, 4, new Vector3(x, y + 0.86f, 0f), new Vector3(x + 0.18f, y + 0.95f, 0f), new Vector3(-a + 0.06f, y + 0.5f, 0f));
            }
            else if (tanque == "trasero")
            {
                float z = -D * 0.5f - 0.17f;
                c.Caja(Mat.Rojo, new Vector3(0f, y + 0.3f, z), new Vector3(W * 0.72f, 0.56f, 0.3f), 0.1f);
                c.Cilindro(Mat.Negro, new Vector3(W * 0.2f, y + 0.6f, z), 0.06f, 0.07f, Eje.Y, 8);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * W * 0.25f, y - 0.02f, z + 0.09f), new Vector3(0.08f, 0.05f, 0.34f)));
            }

            // ---- escape
            if (escape == "vertical")
            {
                var p = new Vector3(a * 0.78f, 0f, -D * 0.34f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(p.x, y + 0.75f, p.z), 0.055f, 1.3f, Eje.Y, 8);
                c.Cilindro(Mat.Acero, new Vector3(p.x, y + 1.05f, p.z), 0.095f, 0.42f, Eje.Y, 8);
                c.Caja(Mat.MetalOscuro, new Vector3(p.x, y + 1.44f, p.z + 0.05f), new Vector3(0.16f, 0.03f, 0.2f), 0.008f, new Vector3(-20f, 0f, 0f));
            }
            else if (escape == "lateral")
            {
                c.Cable(Mat.MetalOscuro, 0.055f, 6, new Vector3(a * 0.4f, y + 0.18f, -0.1f), new Vector3(a + 0.22f, y + 0.18f, -0.1f), new Vector3(a + 0.36f, y + 0.36f, -0.1f));
                c.Cilindro(Mat.Acero, new Vector3(a + 0.12f, y + 0.18f, -0.1f), 0.1f, 0.24f, Eje.X, 8);
            }
            else if (escape == "doble")
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * a * 0.6f, y + 0.4f, -D * 0.5f - 0.06f);
                    c.Cable(Mat.Acero, 0.065f, 5, p + new Vector3(0f, 0f, 0.14f), p, p + new Vector3(0f, 1.15f, 0f));
                    c.Cilindro(Mat.Negro, p + new Vector3(0f, 1.17f, 0f), 0.082f, 0.1f, Eje.Y, 6);
                });

            // ---- extra
            if (extra == "mastil")
            {
                var p = new Vector3(-a * 0.7f, 0f, -D * 0.3f);
                c.Cilindro(Mat.Acero, new Vector3(p.x, y + 1.35f, p.z), 0.04f, 2.3f, Eje.Y, 6);
                c.Barra(Mat.MetalOscuro, new Vector3(p.x - 0.34f, y + 2.45f, p.z), new Vector3(p.x + 0.34f, y + 2.45f, p.z), 0.028f, 6);
                c.Simetrico(s =>
                {
                    var q = new Vector3(p.x + s * 0.3f, y + 2.56f, p.z + 0.03f);
                    c.Caja(Mat.MetalOscuro, q, new Vector3(0.28f, 0.2f, 0.14f), 0f, new Vector3(20f, s * 18f, 0f));
                    var foco = c.NuevoGrupo(s < 0 ? "FocoIzq" : "FocoDer", q, Mov.Muestra);
                    c.En(foco, () => c.Caja(Mat.LuzAmbar, q + new Vector3(0f, -0.03f, 0.08f), new Vector3(0.22f, 0.14f, 0.03f), 0.006f, new Vector3(20f, s * 18f, 0f)));
                    c.Caja(Mat.Blanco, q + new Vector3(0f, -0.025f, 0.07f), new Vector3(0.21f, 0.13f, 0.025f), 0f, new Vector3(20f, s * 18f, 0f));
                });
            }
            else if (extra == "bobinas")
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * a * 0.55f, top, 0.08f);
                    c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.22f, 0.04f, 0.46f, Eje.Y, 6);
                    c.Repetir(3, i => c.Cilindro(Mat.Laton, p + Vector3.up * (0.12f + i * 0.09f), 0.13f - i * 0.02f, 0.04f, Eje.Y, 8));
                    c.Esfera(Mat.LuzCian, p + Vector3.up * 0.5f, 0.09f, 8, 4);
                });
            else if (extra == "solar")
            {
                float ys = top + 0.5f;
                c.Barra(Mat.Acero, new Vector3(0f, top - 0.04f, -0.1f), new Vector3(0f, ys, -0.1f), 0.045f, 6);
                var giro = new Vector3(28f, 0f, 0f); var q = Quaternion.Euler(giro); var o = new Vector3(0f, ys + 0.04f, -0.1f);
                c.Caja(Mat.Blanco, o, new Vector3(W * 1.35f, 0.05f, 0.9f), 0.015f, giro);
                c.Repetir(4, i => c.Simetrico(s => c.Caja(Mat.Azul, o + q * new Vector3((i - 1.5f) * W * 0.32f, 0.033f, s * 0.21f), new Vector3(W * 0.29f, 0.012f, 0.39f), 0f, giro)));
            }
            else if (extra == "manivela")
            {
                var p = new Vector3(-a - 0.06f, y + 0.34f, 0f);
                c.Cilindro(Mat.MetalOscuro, p, 0.09f, 0.14f, Eje.X, 8);
                var g = c.NuevoGrupo("Manivela", p, Mov.Rota, Vector3.right, 270f);
                c.En(g, () =>
                {
                    var q = p + new Vector3(-0.1f, 0.32f, 0.14f);
                    c.Cable(Mat.Acero, 0.028f, 6, p, p + new Vector3(-0.1f, 0f, 0f), q, q + new Vector3(-0.2f, 0f, 0f));
                    c.Barra(Mat.Rojo, q + new Vector3(-0.04f, 0f, 0f), q + new Vector3(-0.2f, 0f, 0f), 0.05f, 8);
                });
            }
            else if (extra == "cables")
            {
                var rc = new Vector3(a + 0.55f, 0.3f, 0.2f);
                c.Simetrico(s => c.Cilindro(Mat.Amarillo, rc + new Vector3(0f, 0f, s * 0.13f), 0.27f, 0.035f, Eje.Z, 7));
                c.Cilindro(Mat.Negro, rc, 0.19f, 0.23f, Eje.Z, 8);
                c.Caja(Mat.MetalOscuro, new Vector3(rc.x, 0.03f, rc.z), new Vector3(0.44f, 0.06f, 0.34f));
                c.Cable(Mat.Negro, 0.028f, 4, rc + new Vector3(0f, 0.2f, 0f), new Vector3(a + 0.3f, 0.6f, 0.34f), new Vector3(a * 0.8f, y + 0.1f, D * 0.45f));
            }
            else if (extra == "bidones")
                c.Repetir(3, i =>
                {
                    var p = new Vector3(a + 0.3f + (i == 2 ? 0.24f : 0f), 0f, i == 0 ? -0.2f : i == 1 ? 0.22f : 0.02f);
                    c.Caja(i == 1 ? Mat.Rojo : Mat.Oliva, p + Vector3.up * 0.24f, new Vector3(0.22f, 0.48f, 0.34f), i == 1 ? 0.05f : 0f);
                    c.Barra(Mat.MetalOscuro, p + new Vector3(0f, 0.51f, -0.08f), p + new Vector3(0f, 0.51f, 0.06f), 0.025f, 5);
                    c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, 0.5f, 0.11f), 0.035f, 0.07f, Eje.Y, 5);
                });

            c.Colision(new Vector3(0f, (y + 0.9f) * 0.5f, 0f), new Vector3(W + 0.1f, y + 0.9f, D + 0.1f));
        }

        static void Ventilador(ConstructorDePieza c, Vector3 p, float r, Eje eje)
        {
            var dir = eje == Eje.X ? Vector3.right : Vector3.forward;
            var lado = eje == Eje.X ? Vector3.forward : Vector3.right;
            var g = c.NuevoGrupo("Ventilador", p, Mov.Giro, dir, 2f);
            c.En(g, () =>
            {
                c.Cilindro(Mat.Acero, p, r * 0.22f, 0.05f, eje, 8);
                for (int i = 0; i < 4; i++)
                {
                    float an = i * Mathf.PI * 0.5f + 0.5f;
                    var d = lado * Mathf.Cos(an) + Vector3.up * Mathf.Sin(an);
                    c.Barra(Mat.Acero, p, p + d * r * 0.9f, r * 0.11f, 4);
                }
            });
        }
    }
}
