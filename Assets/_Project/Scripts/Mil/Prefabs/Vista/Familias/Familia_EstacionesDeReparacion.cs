using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Estaciones de reparacion. E: mueble(banco|carro|cajonera|caballetes|fosa|yunque), fondo(nada|tablero|estanteria|monitor|toldo),
    // brazo(nada|lampara|grua|robot|prensa), equipo(tornillo|amoladora|soldadora|motor|compresor), suelto(nada|bidon|neumaticos|garrafas|cajon).
    [FamiliaMil("estaciones_de_reparacion", "suministro")]
    public sealed class Familia_EstacionesDeReparacion : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string mueble = f.Texto("mueble", "banco"), fondo = f.Texto("fondo", "tablero"), brazo = f.Texto("brazo", "nada"), equipo = f.Texto("equipo", "tornillo"), suelto = f.Texto("suelto", "nada");
            var p = Mat.Acento; var z = Mat.MetalOscuro; var a = Mat.Acero;
            float w = 1.5f, d = 0.7f, y = 0.9f;
            if (mueble == "carro") { w = 0.9f; d = 0.55f; y = 0.95f; }
            else if (mueble == "cajonera") { w = 1.8f; }
            else if (mueble == "caballetes") { w = 1.7f; y = 0.8f; }
            else if (mueble == "fosa") { w = 2.0f; d = 1.1f; y = 0.35f; }
            else if (mueble == "yunque") { w = 1.0f; d = 0.6f; y = 0.75f; }

            if (mueble == "banco")
            {
                c.Caja(Mat.Madera, new Vector3(0f, y - 0.05f, 0f), new Vector3(w, 0.1f, d), 0.025f);
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(p, new Vector3(sx * (w / 2 - 0.08f), (y - 0.09f) / 2, sz * (d / 2 - 0.08f)), new Vector3(0.09f, y - 0.09f, 0.09f), 0.012f)));
                c.Caja(p, new Vector3(0f, 0.25f, 0f), new Vector3(w - 0.12f, 0.05f, d - 0.12f), 0.01f);
                c.Caja(p, new Vector3(0f, y - 0.19f, d / 2 - 0.07f), new Vector3(w - 0.12f, 0.16f, 0.04f), 0.01f);
            }
            else if (mueble == "carro")
            {
                c.Caja(p, new Vector3(0f, 0.53f, 0f), new Vector3(w, 0.7f, d), 0.04f);
                for (int i = 0; i < 4; i++) c.Caja(a, new Vector3(0f, 0.3f + i * 0.155f, d / 2 + 0.012f), new Vector3(w * 0.82f, 0.035f, 0.03f), 0.008f);
                c.Caja(z, new Vector3(0f, y - 0.04f, 0f), new Vector3(w + 0.06f, 0.08f, d + 0.05f), 0.02f);
                c.Simetrico(sx => c.Simetrico(sz => c.Cilindro(Mat.Goma, new Vector3(sx * (w / 2 - 0.1f), 0.1f, sz * (d / 2 - 0.06f)), 0.1f, 0.07f, Eje.X, 10)));
                c.Cable(a, 0.022f, 6, new Vector3(w / 2, 0.85f, -0.18f), new Vector3(w / 2 + 0.14f, 0.85f, -0.18f), new Vector3(w / 2 + 0.14f, 0.85f, 0.18f), new Vector3(w / 2, 0.85f, 0.18f));
            }
            else if (mueble == "cajonera")
            {
                c.Caja(a, new Vector3(0f, y - 0.035f, 0f), new Vector3(w + 0.06f, 0.07f, d + 0.04f), 0.015f);
                c.Simetrico(s => c.Caja(p, new Vector3(s * (w / 2 - 0.28f), (y - 0.06f) / 2, 0f), new Vector3(0.54f, y - 0.06f, d - 0.04f), 0.03f));
                c.Simetrico(s => { for (int i = 0; i < 3; i++) c.Caja(z, new Vector3(s * (w / 2 - 0.28f), 0.18f + i * 0.24f, d / 2 - 0.01f), new Vector3(0.36f, 0.05f, 0.04f), 0.01f); });
                c.Caja(z, new Vector3(0f, 0.35f, -0.2f), new Vector3(w - 1f, 0.06f, 0.2f));
            }
            else if (mueble == "caballetes")
            {
                c.Caja(Mat.Madera, new Vector3(0f, y - 0.035f, 0f), new Vector3(w, 0.07f, d), 0.018f);
                c.Simetrico(sx => { c.Simetrico(sz => c.Barra(p, new Vector3(sx * w * 0.34f, y - 0.08f, 0f), new Vector3(sx * w * 0.34f, 0.03f, sz * d * 0.46f), 0.035f, 6)); c.Barra(p, new Vector3(sx * w * 0.34f, 0.35f, -d * 0.29f), new Vector3(sx * w * 0.34f, 0.35f, d * 0.29f), 0.025f, 6); c.Caja(p, new Vector3(sx * w * 0.34f, y - 0.1f, 0f), new Vector3(0.1f, 0.08f, d * 0.8f), 0.015f); });
            }
            else if (mueble == "fosa")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.04f, 0f), new Vector3(w + 0.2f, 0.08f, d + 0.2f), 0.02f);
                c.Simetrico(s => { c.Perfil(p, new[] { new Vector2(-d / 2, 0.06f), new Vector2(d / 2 + 0.35f, 0.06f), new Vector2(d / 2 - 0.1f, y), new Vector2(-d / 2, y) }, 0.42f, s * (w / 2 - 0.35f)); c.Caja(Mat.Amarillo, new Vector3(s * (w / 2 - 0.35f), y + 0.035f, -d / 2 + 0.05f), new Vector3(0.44f, 0.09f, 0.08f), 0.02f); });
                c.Caja(z, new Vector3(0f, 0.2f, -0.2f), new Vector3(w - 1.0f, 0.1f, 0.18f), 0.02f);
            }
            else
            {
                c.Cilindro(Mat.MaderaOscura, new Vector3(0f, 0.22f, 0f), 0.3f, 0.44f, Eje.Y, 12);
                c.Tubo(z, new Vector3(0f, 0.36f, 0f), 0.315f, 0.28f, 0.05f, Eje.Y, 12);
                c.Frente(p, new[] { new Vector2(-0.24f, 0.43f), new Vector2(0.24f, 0.43f), new Vector2(0.11f, 0.53f), new Vector2(0.11f, 0.6f), new Vector2(0.34f, 0.66f), new Vector2(0.34f, y), new Vector2(-0.34f, y), new Vector2(-0.6f, y - 0.03f), new Vector2(-0.34f, 0.66f), new Vector2(-0.11f, 0.6f), new Vector2(-0.11f, 0.53f) }, 0.26f, 0f, 0.9f);
            }

            // equipo sobre la mesa (la fosa y el yunque lo llevan al costado)
            var o = new Vector3(-w * 0.28f, y, 0.06f);
            if (mueble == "yunque") o = new Vector3(0.75f, 0f, 0.05f);
            if (mueble == "fosa") o = new Vector3(w / 2 - 0.35f, y, -0.15f);
            if (equipo == "tornillo")
            {
                if (mueble == "yunque") { o = new Vector3(0.08f, y, 0f); c.Barra(Mat.Madera, o + new Vector3(-0.25f, 0.04f, 0.02f), o + new Vector3(0.2f, 0.04f, 0.02f), 0.028f, 8); c.Caja(z, o + new Vector3(-0.25f, 0.08f, 0.02f), new Vector3(0.11f, 0.15f, 0.2f), 0.025f); }
                else
                {
                    c.Caja(z, o + new Vector3(0f, 0.04f, 0f), new Vector3(0.22f, 0.08f, 0.2f), 0.02f);
                    c.Simetrico(s => c.Caja(Mat.Azul, o + new Vector3(0f, 0.16f, s * 0.075f), new Vector3(0.24f, 0.17f, 0.07f), 0.02f));
                    c.Barra(a, o + new Vector3(0f, 0.11f, 0f), o + new Vector3(0f, 0.11f, 0.23f), 0.03f, 8);
                    c.Barra(a, o + new Vector3(-0.13f, 0.11f, 0.22f), o + new Vector3(0.13f, 0.11f, 0.22f), 0.014f, 6);
                }
            }
            else if (equipo == "amoladora")
            {
                c.Caja(z, o + new Vector3(0f, 0.05f, 0f), new Vector3(0.18f, 0.1f, 0.18f), 0.02f);
                c.Cilindro(Mat.Verde, o + new Vector3(0f, 0.19f, 0f), 0.1f, 0.26f, Eje.X, 10);
                var m = c.NuevoGrupo("Piedras", o + new Vector3(0f, 0.19f, 0f), Mov.Giro, Vector3.right, 4f);
                c.En(m, () => c.Simetrico(s => c.Cilindro(Mat.Hormigon, o + new Vector3(s * 0.19f, 0.19f, 0f), 0.15f, 0.07f, Eje.X, 10)));
                c.Barra(a, o + new Vector3(-0.2f, 0.19f, 0f), o + new Vector3(0.2f, 0.19f, 0f), 0.025f, 6);
            }
            else if (equipo == "soldadora")
            {
                c.Caja(Mat.Rojo, o + new Vector3(0f, 0.15f, -0.03f), new Vector3(0.34f, 0.28f, 0.28f), 0.05f);
                c.Cilindro(z, o + new Vector3(-0.07f, 0.17f, 0.12f), 0.04f, 0.04f, Eje.Z, 8);
                c.Cilindro(Mat.LuzAmbar, o + new Vector3(0.08f, 0.2f, 0.12f), 0.025f, 0.02f, Eje.Z, 8);
                c.Cable(Mat.Negro, 0.018f, 5, o + new Vector3(0.14f, 0.1f, 0.1f), o + new Vector3(0.3f, 0.03f, 0.2f), o + new Vector3(0.5f, 0.03f, 0.1f));
                c.Barra(a, o + new Vector3(0.48f, 0.03f, 0.1f), o + new Vector3(0.62f, 0.06f, 0.08f), 0.022f, 6);
            }
            else if (equipo == "motor")
            {
                var q = o + new Vector3(0.08f, 0f, -0.02f);
                c.Caja(z, q + new Vector3(0f, 0.12f, 0f), new Vector3(0.4f, 0.22f, 0.28f), 0.05f);
                c.Simetrico(s => c.Caja(a, q + new Vector3(0f, 0.28f, s * 0.08f), new Vector3(0.36f, 0.14f, 0.1f), 0.03f, new Vector3(s * 20f, 0f, 0f)));
                c.Cilindro(Mat.Laton, q + new Vector3(0.23f, 0.12f, 0f), 0.09f, 0.07f, Eje.X, 10);
                for (int i = -1; i <= 1; i++) c.Barra(Mat.Rojo, q + new Vector3(i * 0.11f, 0.32f, -0.08f), q + new Vector3(i * 0.11f, 0.42f, 0.02f), 0.018f, 5);
            }
            else
            {
                var q = mueble == "yunque" ? o : new Vector3(w / 2 + 0.34f, 0f, 0.05f);
                c.Barra(Mat.Rojo, q + new Vector3(0f, 0.3f, -0.28f), q + new Vector3(0f, 0.3f, 0.28f), 0.18f, 12);
                c.Simetrico(s => { c.Cilindro(Mat.Goma, q + new Vector3(s * 0.15f, 0.1f, -0.18f), 0.1f, 0.06f, Eje.X, 10); });
                c.Caja(z, q + new Vector3(0f, 0.07f, 0.2f), new Vector3(0.22f, 0.14f, 0.07f));
                c.Caja(z, q + new Vector3(0f, 0.55f, 0.03f), new Vector3(0.2f, 0.18f, 0.24f), 0.04f);
                c.Cable(Mat.Negro, 0.02f, 5, q + new Vector3(0f, 0.6f, -0.08f), q + new Vector3(0f, 0.78f, -0.22f), q + new Vector3(-0.2f, y + 0.06f, -0.12f), q + new Vector3(-0.45f, y + 0.03f, 0.1f));
            }

            float zb = -d / 2 + 0.03f;
            if (fondo == "tablero")
            {
                c.Simetrico(s => c.Caja(z, new Vector3(s * (w / 2 - 0.05f), y + 0.3f, zb), new Vector3(0.06f, 0.62f, 0.05f)));
                c.Caja(p, new Vector3(0f, y + 0.55f, zb), new Vector3(w, 0.55f, 0.04f), 0.01f);
                float k = w / 1.5f;
                c.Barra(a, new Vector3(-0.45f * k, y + 0.36f, zb + 0.04f), new Vector3(-0.45f * k, y + 0.72f, zb + 0.04f), 0.022f, 6);
                c.Anillo(a, new Vector3(-0.45f * k, y + 0.75f, zb + 0.04f), 0.045f, 0.028f, Eje.Z, 6, 4);
                c.Barra(Mat.Madera, new Vector3(-0.12f * k, y + 0.35f, zb + 0.045f), new Vector3(-0.12f * k, y + 0.68f, zb + 0.045f), 0.022f, 6);
                c.Caja(z, new Vector3(-0.12f * k, y + 0.7f, zb + 0.05f), new Vector3(0.18f, 0.08f, 0.06f), 0.01f);
                c.Caja(Mat.Negro, new Vector3(0.28f * k, y + 0.54f, zb + 0.03f), new Vector3(0.38f * k, 0.16f, 0.02f), 0f, new Vector3(0f, 0f, 24f));
                c.Caja(Mat.Rojo, new Vector3(0.45f * k, y + 0.48f, zb + 0.045f), new Vector3(0.14f, 0.08f, 0.04f), 0.01f, new Vector3(0f, 0f, 24f));
            }
            else if (fondo == "estanteria")
            {
                c.Simetrico(s => c.Caja(z, new Vector3(s * (w / 2 + 0.01f), (y + 1.05f) / 2, -d / 2 - 0.03f), new Vector3(0.05f, y + 1.05f, 0.08f)));
                for (int i = 0; i < 2; i++)
                {
                    float ye = y + 0.55f + i * 0.45f;
                    c.Caja(a, new Vector3(0f, ye, -d / 2 + 0.06f), new Vector3(w, 0.04f, 0.28f), 0.008f);
                    for (int j = 0; j < 3; j++) c.Caja(j == i ? p : Mat.Oliva, new Vector3((j - 1) * w * 0.29f, ye + 0.11f, -d / 2 + 0.06f), new Vector3(w * 0.22f, 0.18f, 0.22f));
                }
            }
            else if (fondo == "monitor")
            {
                c.Barra(z, new Vector3(w * 0.12f, y - 0.02f, zb), new Vector3(w * 0.12f, y + 0.4f, zb), 0.03f, 8);
                c.Caja(z, new Vector3(w * 0.12f, y + 0.55f, zb + 0.02f), new Vector3(0.66f, 0.42f, 0.07f), 0.025f);
                c.Caja(Mat.LuzCian, new Vector3(w * 0.12f, y + 0.55f, zb + 0.06f), new Vector3(0.57f, 0.33f, 0.012f));
                c.Caja(z, new Vector3(w * 0.12f, y + 0.015f, 0.18f), new Vector3(0.34f, 0.03f, 0.13f), 0.008f);
            }
            else if (fondo == "toldo")
            {
                float yt = 2.1f;
                c.Simetrico(sx => { c.Barra(a, new Vector3(sx * (w / 2 + 0.12f), 0f, -d / 2 - 0.08f), new Vector3(sx * (w / 2 + 0.12f), yt, -d / 2 - 0.08f), 0.035f, 8); c.Barra(a, new Vector3(sx * (w / 2 + 0.12f), yt - 0.5f, -d / 2 - 0.08f), new Vector3(sx * (w / 2 + 0.12f), yt, 0.1f), 0.025f, 6); });
                c.Caja(p, new Vector3(0f, yt + 0.02f, 0f), new Vector3(w + 0.4f, 0.06f, d + 0.45f), 0.02f, new Vector3(10f, 0f, 0f));
                c.Caja(Mat.Amarillo, new Vector3(0f, yt - 0.11f, d / 2 + 0.22f), new Vector3(w + 0.4f, 0.13f, 0.03f), 0.008f);
            }

            float xb = w / 2 - 0.12f;
            if (brazo == "lampara")
            {
                var m = new Vector3(xb, y, zb + 0.06f);
                c.Cilindro(z, m + new Vector3(0f, 0.03f, 0f), 0.09f, 0.06f, Eje.Y, 10);
                c.Cable(Mat.Amarillo, 0.022f, 6, m, m + new Vector3(0.05f, 0.45f, 0f), m + new Vector3(-0.25f, 0.68f, 0.2f));
                c.Cono(Mat.Amarillo, m + new Vector3(-0.3f, 0.63f, 0.23f), 0.14f, 0.04f, 0.15f, Eje.Y, 10);
                var on = c.NuevoGrupo("Luz", m, Mov.Muestra);
                c.En(on, () => c.Cilindro(Mat.LuzAmbar, m + new Vector3(-0.3f, 0.545f, 0.23f), 0.11f, 0.02f, Eje.Y, 10));
            }
            else if (brazo == "grua")
            {
                var m = new Vector3(w / 2 + 0.14f, 0f, -d / 2 + 0.05f);
                c.Caja(z, m + new Vector3(0f, 0.04f, 0.15f), new Vector3(0.22f, 0.08f, 0.6f), 0.02f);
                c.Barra(Mat.Amarillo, m, m + new Vector3(0f, 2.0f, 0f), 0.06f, 10);
                var g = c.NuevoGrupo("Pluma", m + new Vector3(0f, 1.95f, 0f), Mov.Rota, Vector3.up, 75f);
                c.En(g, () =>
                {
                    c.Barra(Mat.Amarillo, m + new Vector3(0.08f, 1.95f, 0f), m + new Vector3(-0.85f, 1.95f, 0.25f), 0.045f, 8);
                    c.Barra(z, m + new Vector3(0f, 1.55f, 0f), m + new Vector3(-0.45f, 1.93f, 0.13f), 0.028f, 6);
                    var u = m + new Vector3(-0.8f, 1.93f, 0.235f);
                    c.Barra(z, u, u + new Vector3(0f, -0.4f, 0f), 0.01f, 5);
                    c.Caja(z, u + new Vector3(0f, -0.43f, 0f), new Vector3(0.11f, 0.09f, 0.08f), 0.02f);
                    c.Cable(a, 0.016f, 5, u + new Vector3(0f, -0.47f, 0f), u + new Vector3(0f, -0.56f, 0f), u + new Vector3(0.06f, -0.56f, 0f), u + new Vector3(0.06f, -0.51f, 0f));
                });
            }
            else if (brazo == "robot")
            {
                var m = new Vector3(xb - 0.05f, y, -d * 0.2f);
                c.Cilindro(z, m + new Vector3(0f, 0.06f, 0f), 0.13f, 0.12f, Eje.Y, 10);
                var g = c.NuevoGrupo("Robot", m + new Vector3(0f, 0.12f, 0f), Mov.Rota, Vector3.up, 90f);
                c.En(g, () =>
                {
                    Vector3 h0 = m + new Vector3(0f, 0.14f, 0f), h1 = m + new Vector3(0.12f, 0.68f, -0.05f), h2 = m + new Vector3(-0.38f, 0.66f, 0.2f);
                    c.Barra(Mat.Naranja, h0, h1, 0.06f, 8); c.Barra(Mat.Naranja, h1, h2, 0.048f, 8);
                    c.Esfera(z, h0, 0.085f, 6, 3); c.Esfera(z, h1, 0.08f, 6, 3); c.Esfera(z, h2, 0.06f, 6, 3);
                    c.Simetrico(s => c.Barra(a, h2, h2 + new Vector3(s * 0.06f, -0.17f, 0.02f), 0.018f, 5));
                });
            }
            else if (brazo == "prensa")
            {
                var m = new Vector3(w * 0.22f, y, -0.04f);
                c.Simetrico(s => c.Caja(Mat.Azul, m + new Vector3(s * 0.19f, 0.34f, 0f), new Vector3(0.07f, 0.7f, 0.1f), 0.015f));
                c.Caja(Mat.Azul, m + new Vector3(0f, 0.72f, 0f), new Vector3(0.52f, 0.14f, 0.18f), 0.03f);
                var g = c.NuevoGrupo("Piston", m + new Vector3(0f, 0.6f, 0f), Mov.Desliza, Vector3.down, 0.25f);
                c.En(g, () => { c.Cilindro(a, m + new Vector3(0f, 0.52f, 0f), 0.04f, 0.28f, Eje.Y, 8); c.Cilindro(z, m + new Vector3(0f, 0.37f, 0f), 0.11f, 0.05f, Eje.Y, 10); });
                c.Caja(z, m + new Vector3(0f, 0.04f, 0f), new Vector3(0.3f, 0.08f, 0.22f), 0.015f);
            }

            float xs = -w / 2 - 0.34f;
            if (suelto == "bidon") { c.Cilindro(Mat.Azul, new Vector3(xs, 0.42f, 0f), 0.26f, 0.84f, Eje.Y, 12); for (int i = 0; i < 2; i++) c.Tubo(z, new Vector3(xs, 0.26f + i * 0.32f, 0f), 0.278f, 0.24f, 0.05f, Eje.Y, 10); }
            else if (suelto == "neumaticos") for (int i = 0; i < 3; i++) c.Tubo(Mat.Goma, new Vector3(xs - 0.04f + i * 0.02f, 0.11f + i * 0.215f, 0f), 0.34f, 0.17f, 0.2f, Eje.Y, 10);
            else if (suelto == "garrafas")
                c.Simetrico(s => { var q = new Vector3(xs + 0.04f, 0f, s * 0.14f); c.Revolucion(s < 0 ? Mat.Verde : Mat.Blanco, q, Eje.Y, 10, new Vector2(0.11f, 0f), new Vector2(0.11f, 1.0f), new Vector2(0.04f, 1.12f), new Vector2(0.04f, 1.18f)); c.Cilindro(Mat.Laton, q + new Vector3(0f, 1.2f, 0f), 0.06f, 0.04f, Eje.Y, 8); });
            else if (suelto == "cajon")
            {
                var q = new Vector3(xs - 0.02f, 0.13f, 0.1f);
                c.Caja(Mat.Rojo, q, new Vector3(0.5f, 0.26f, 0.26f), 0.04f);
                c.Caja(z, q + new Vector3(0f, 0.14f, 0f), new Vector3(0.52f, 0.04f, 0.27f), 0.01f);
                c.Cable(a, 0.018f, 6, q + new Vector3(-0.14f, 0.15f, 0f), q + new Vector3(-0.14f, 0.26f, 0f), q + new Vector3(0.14f, 0.26f, 0f), q + new Vector3(0.14f, 0.15f, 0f));
            }
            var chispa = c.NuevoGrupo("Chispas", new Vector3(0f, y, 0.1f), Mov.Muestra);
            c.En(chispa, () => c.Repetir(5, i => c.Barra(Mat.LuzAmbar, new Vector3(0f, y + 0.08f, 0.15f), new Vector3((i - 2) * 0.09f, y + 0.22f - Mathf.Abs(i - 2) * 0.03f, 0.2f), 0.008f, 4)));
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
