using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Tanquetas y robots sobre orugas. E: cuerpo(cuna|caja|capsula|rombo), rodaje(alta|plana|triangular|cuadruple),
    // modulo(torreta|casamata|sensor|brazo|carga|lanzador|radar|demolicion|camilla), faros, antenas(0..2), pala.
    [FamiliaMil("tanquetas_y_drones_tierra", "orugas")]
    public sealed class Familia_TanquetasYDronesTierra : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var ac = Mat.Acento;
            string cuerpo = f.Texto("cuerpo", "cuna"), rodaje = f.Texto("rodaje", "alta"), modulo = f.Texto("modulo", "sensor");
            float largo = f.Num("largo", 1.8f), ancho = f.Num("ancho", 1.3f), r = f.Num("rueda", 0.18f), wo = f.Num("banda", 0.28f);
            float zc = -largo * 0.5f, zf = largo * 0.5f, xo = ancho * 0.5f - wo * 0.5f, wc = ancho - wo * 2f - 0.02f;
            float yg = r * 2.5f;
            if (rodaje == "cuadruple")
            {
                // cuatro orugas triangulares independientes con brazo
                float lp = largo * 0.4f;
                c.Simetrico(s =>
                {
                    Oruga(c, s, xo + 0.06f, zf - lp + 0.08f, zf + 0.08f, r * 0.82f, 2, wo, "triangular", ac, "D");
                    Oruga(c, s, xo + 0.06f, zc - 0.08f, zc + lp - 0.08f, r * 0.82f, 2, wo, "triangular", ac, "T");
                    c.Repetir(2, i => c.Barra(Mat.Metal, new Vector3(s * wc * 0.45f, yg, (i == 0 ? 1f : -1f) * largo * 0.2f), new Vector3(s * (xo + 0.06f), r * 1.8f, (i == 0 ? 1f : -1f) * (largo * 0.5f - lp * 0.5f + 0.08f)), 0.07f));
                });
                yg = r * 3.1f;
            }
            else
                c.Simetrico(s => Oruga(c, s, xo, zc, zf, r, f.Entero("ruedas", 4), wo, rodaje, ac, ""));
            float yb = rodaje == "cuadruple" ? yg - 0.18f : r * 0.9f, yt = yg + f.Num("altocuerpo", 0.24f);
            if (rodaje == "triangular") yt += 0.08f;
            c.Caja(Mat.MetalOscuro, new Vector3(0f, (yb + yg) * 0.5f, 0f), new Vector3(wc, yg - yb + 0.02f, largo * 0.8f), 0.03f);
            if (cuerpo == "cuna")
                c.Perfil(ac, new[] { new Vector2(zc + 0.02f, yg), new Vector2(zf - 0.1f, yg - 0.1f), new Vector2(zf + 0.06f, yg + 0.04f), new Vector2(zf - largo * 0.38f, yt), new Vector2(zc + 0.1f, yt) }, ancho * 0.98f, 0f, 0.9f);
            else if (cuerpo == "caja")
            {
                c.Caja(ac, new Vector3(0f, (yg + yt) * 0.5f, 0f), new Vector3(ancho * 0.98f, yt - yg, largo * 0.94f), 0.05f);
                c.Simetrico(s => c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.49f, (yg + yt) * 0.5f, (i - 1) * largo * 0.28f), new Vector3(0.03f, (yt - yg) * 0.55f, largo * 0.18f), 0.008f)));
            }
            else if (cuerpo == "capsula")
                c.Casco(ac, 0f, (zc - 0.04f, wc, yg - 0.05f, yt, 0.3f), (zc + 0.3f, ancho * 0.98f, yg - 0.02f, yt + 0.14f, 0.32f), (zf - 0.45f, ancho * 0.98f, yg - 0.02f, yt + 0.12f, 0.32f), (zf + 0.04f, wc * 0.8f, yg - 0.05f, yg + 0.14f, 0.3f));
            else
                c.Perfil(ac, new[] { new Vector2(zc - 0.12f, yg + 0.12f), new Vector2(zc + 0.25f, yg - 0.04f), new Vector2(zf - 0.25f, yg - 0.04f), new Vector2(zf + 0.14f, yg + 0.12f), new Vector2(zf - 0.35f, yt + 0.16f), new Vector2(zc + 0.3f, yt + 0.16f) }, ancho * 0.8f, 0f, 0.75f);
            float yd = cuerpo == "capsula" ? yt + 0.11f : cuerpo == "rombo" ? yt + 0.15f : yt;
            c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, yd + 0.008f, zc + 0.16f + i * 0.07f), new Vector3(wc * 0.7f, 0.03f, 0.035f)));
            c.Simetrico(s =>
            {
                c.Cilindro(Mat.LuzAmbar, new Vector3(s * wc * 0.4f, yg + 0.1f, zf + 0.0f), 0.05f, 0.1f, Eje.Z, 8);
                c.Anillo(Mat.MetalOscuro, new Vector3(s * wc * 0.4f, yg + 0.1f, zf + 0.055f), 0.058f, 0.02f, Eje.Z, 10, 5);
                c.Caja(Mat.Rojo, new Vector3(s * wc * 0.38f, yg + 0.08f, zc - 0.015f), new Vector3(0.09f, 0.05f, 0.05f));
            });
            c.Asiento(new Vector3(0f, yd + 0.05f, -0.1f));

            if (modulo == "torreta" || modulo == "casamata")
            {
                bool t = modulo == "torreta"; string armas = f.Texto("armas", "metralleta"); bool canon = armas == "canon";
                float zp = t ? -0.05f : zf - largo * 0.45f, y = yd + (t ? 0.2f : 0.14f);
                var (piv, cano) = c.Torreta(new Vector3(0f, yd, zp), new Vector3(0f, y, zp + 0.25f), !canon);
                if (t)
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yd + 0.03f, zp), 0.34f, 0.07f, Eje.Y, 14);
                    c.En(piv, () =>
                    {
                        c.Cono(ac, new Vector3(0f, yd + 0.22f, zp), 0.33f, 0.24f, 0.34f, Eje.Y, 10);
                        c.Cupula(ac, new Vector3(0f, yd + 0.39f, zp), 0.22f, 0.11f, 10, 3);
                        c.Caja(Mat.LuzCian, new Vector3(0.17f, yd + 0.36f, zp + 0.2f), new Vector3(0.1f, 0.08f, 0.08f), 0.015f);
                    });
                }
                else
                {
                    c.Casco(ac, 0f, (zc + 0.08f, ancho * 0.8f, yd - 0.02f, yd + 0.42f, 0.2f), (zp - 0.2f, ancho * 0.8f, yd - 0.02f, yd + 0.45f, 0.2f), (zp + 0.3f, ancho * 0.6f, yd - 0.02f, yd + 0.24f, 0.2f));
                    c.Cilindro(Mat.MetalOscuro, new Vector3(-0.18f, yd + 0.47f, zp - 0.35f), 0.17f, 0.08f, Eje.Y, 10);
                    c.En(piv, () => c.Esfera(Mat.MetalOscuro, new Vector3(0f, y, zp + 0.27f), 0.13f, 10, 6));
                    c.Asiento(new Vector3(-0.18f, yd + 0.45f, zp - 0.35f));
                }
                float l = f.Num("tubo", canon ? 1.1f : 0.7f);
                c.En(cano, () =>
                {
                    float z0 = zp + 0.25f;
                    if (canon)
                    {
                        c.Tubo(Mat.Metal, new Vector3(0f, y, z0 + l * 0.5f), 0.06f, 0.035f, l, Eje.Z, 10);
                        c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y, z0 + l), 0.09f, 0.14f, Eje.Z, 10);
                        c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y, z0 + 0.14f), 0.1f, 0.24f, Eje.Z, 10);
                    }
                    else
                        c.Simetrico(s =>
                        {
                            c.Barra(Mat.Metal, new Vector3(s * 0.07f, y, z0), new Vector3(s * 0.07f, y, z0 + l), 0.028f, 8);
                            c.Barra(Mat.MetalOscuro, new Vector3(s * 0.07f, y, z0), new Vector3(s * 0.07f, y, z0 + l * 0.45f), 0.05f, 8);
                        });
                });
                c.Boca(new Vector3(0f, y, zp + 0.35f + l));
            }
            else if (modulo == "sensor")
            {
                float h = f.Num("mastil", 0.8f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yd + 0.07f, 0.05f), 0.16f, 0.14f, Eje.Y, 12);
                c.Barra(Mat.Metal, new Vector3(0f, yd, 0.05f), new Vector3(0f, yd + h, 0.05f), 0.045f);
                c.Caja(ac, new Vector3(0f, yd + h + 0.1f, 0.07f), new Vector3(0.48f, 0.22f, 0.26f), 0.06f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(-0.11f, yd + h + 0.1f, 0.23f), 0.085f, 0.1f, Eje.Z, 10);
                c.Cilindro(Mat.LuzCian, new Vector3(-0.11f, yd + h + 0.1f, 0.29f), 0.06f, 0.02f, Eje.Z, 10);
                c.Cilindro(Mat.Rojo, new Vector3(0.12f, yd + h + 0.1f, 0.21f), 0.04f, 0.03f, Eje.Z, 8);
                var g = c.NuevoGrupo("Lidar", new Vector3(0f, yd + h + 0.28f, 0.05f), Mov.Giro, Vector3.up, 1.5f);
                c.En(g, () => { c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yd + h + 0.27f, 0.05f), 0.11f, 0.1f, Eje.Y, 12); c.Caja(Mat.LuzCian, new Vector3(0f, yd + h + 0.27f, 0.155f), new Vector3(0.08f, 0.04f, 0.03f)); });
            }
            else if (modulo == "brazo")
            {
                var p0 = new Vector3(0f, yd + 0.1f, -0.25f); var p1 = new Vector3(0f, yd + 0.95f, -0.45f); var p2 = new Vector3(0f, yd + 0.8f, zf + 0.3f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yd + 0.06f, -0.25f), 0.24f, 0.14f, Eje.Y, 12);
                c.Barra(ac, p0, p1, 0.08f); c.Barra(ac, p1, p2, 0.06f);
                c.Cilindro(Mat.MetalOscuro, p0, 0.12f, 0.24f, Eje.X, 10); c.Cilindro(Mat.MetalOscuro, p1, 0.11f, 0.22f, Eje.X, 10); c.Cilindro(Mat.MetalOscuro, p2, 0.09f, 0.2f, Eje.X, 10);
                c.Simetrico(s => c.Cable(Mat.Metal, 0.03f, 6, p2 + new Vector3(s * 0.05f, 0f, 0f), p2 + new Vector3(s * 0.17f, -0.06f, 0.18f), p2 + new Vector3(s * 0.04f, -0.14f, 0.36f)));
                c.Caja(Mat.MetalOscuro, p1 + new Vector3(0f, 0.18f, 0f), new Vector3(0.18f, 0.14f, 0.16f), 0.03f);
                c.Cilindro(Mat.LuzCian, p1 + new Vector3(0f, 0.18f, 0.095f), 0.045f, 0.03f, Eje.Z, 8);
            }
            else if (modulo == "carga")
            {
                c.Simetrico(s =>
                {
                    c.Cable(Mat.Metal, 0.03f, 6, new Vector3(s * ancho * 0.45f, yd, zc + 0.08f), new Vector3(s * ancho * 0.45f, yd + 0.3f, zc + 0.08f), new Vector3(s * ancho * 0.45f, yd + 0.3f, zf - 0.55f), new Vector3(s * ancho * 0.45f, yd, zf - 0.55f));
                });
                c.Barra(Mat.Metal, new Vector3(-ancho * 0.45f, yd + 0.3f, zc + 0.08f), new Vector3(ancho * 0.45f, yd + 0.3f, zc + 0.08f), 0.03f, 6);
                c.Caja(Mat.Madera, new Vector3(-0.2f, yd + 0.2f, -0.3f), new Vector3(0.42f, 0.38f, 0.5f), 0.03f);
                c.Caja(Mat.Madera, new Vector3(0.27f, yd + 0.15f, -0.35f), new Vector3(0.36f, 0.28f, 0.4f), 0.03f, new Vector3(0f, c.Rango(-12f, 12f), 0f));
                c.Cilindro(Mat.Tela, new Vector3(0f, yd + 0.54f, -0.32f), 0.16f, ancho * 0.8f, Eje.X, 12);
                c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.25f, yd + 0.54f, -0.32f), 0.17f, 0.05f, Eje.X, 12));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yd + 0.2f, 0.12f), 0.14f, 0.4f, Eje.X, 10);
            }
            else if (modulo == "lanzador")
            {
                var (piv, cano) = c.Torreta(new Vector3(0f, yd, -0.1f), new Vector3(0f, yd + 0.45f, 0f));
                var dir = Quaternion.Euler(-14f, 0f, 0f) * Vector3.forward;
                c.En(piv, () => { c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yd + 0.06f, -0.1f), 0.28f, 0.12f, Eje.Y, 12); c.Barra(Mat.Metal, new Vector3(0f, yd, -0.1f), new Vector3(0f, yd + 0.45f, -0.1f), 0.09f); c.Caja(ac, new Vector3(0f, yd + 0.45f, -0.1f), new Vector3(0.3f, 0.2f, 0.3f), 0.05f); });
                c.En(cano, () =>
                {
                    c.Simetrico(s => c.Repetir(2, j =>
                    {
                        var o = new Vector3(s * 0.3f, yd + 0.36f + j * 0.22f, -0.1f);
                        c.Barra(ac, o - dir * 0.55f, o + dir * 0.6f, 0.11f, 8);
                        c.Barra(Mat.MetalOscuro, o + dir * 0.58f, o + dir * 0.63f, 0.085f, 8);
                        c.Barra(Mat.Rojo, o + dir * 0.62f, o + dir * 0.75f, 0.05f, 8);
                    }));
                });
                c.Boca(new Vector3(0f, yd + 0.5f, -0.1f) + dir * 0.8f);
            }
            else if (modulo == "radar")
            {
                c.Caja(ac, new Vector3(0f, yd + 0.13f, -0.2f), new Vector3(wc * 0.9f, 0.28f, 0.5f), 0.06f);
                c.Barra(Mat.Metal, new Vector3(0f, yd + 0.2f, -0.2f), new Vector3(0f, yd + 0.65f, -0.2f), 0.05f);
                var g = c.NuevoGrupo("Plato", new Vector3(0f, yd + 0.7f, -0.2f), Mov.Giro, Vector3.up, 0.5f);
                c.En(g, () =>
                {
                    var o = new Vector3(0f, yd + 0.95f, -0.2f);
                    c.Revolucion(Mat.Blanco, o, new Vector3(0f, 0.3f, 1f), 14, new Vector2(0.05f, -0.06f), new Vector2(0.3f, 0f), new Vector2(0.48f, 0.12f), new Vector2(0.44f, 0.13f), new Vector2(0.27f, 0.04f), new Vector2(0f, 0.01f));
                    c.Barra(Mat.MetalOscuro, o, o + new Vector3(0f, 0.1f, 0.33f), 0.02f, 6);
                    c.Esfera(Mat.Rojo, o + new Vector3(0f, 0.1f, 0.33f), 0.05f, 8, 4);
                });
            }
            else if (modulo == "demolicion")
            {
                c.Repetir(3, i => c.Cilindro(Mat.Rojo, new Vector3((i - 1) * 0.2f, yd + 0.1f, -0.1f), 0.095f, largo * 0.45f, Eje.Z, 10));
                c.Repetir(2, i => c.Cilindro(Mat.Rojo, new Vector3((i - 0.5f) * 0.2f, yd + 0.27f, -0.1f), 0.095f, largo * 0.45f, Eje.Z, 10));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(0f, yd + 0.18f, -0.1f + s * largo * 0.13f), new Vector3(0.65f, 0.38f, 0.07f), 0.02f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yd + 0.45f, -0.1f), new Vector3(0.2f, 0.12f, 0.24f), 0.03f);
                c.Esfera(Mat.Rojo, new Vector3(0f, yd + 0.54f, -0.1f), 0.06f, 8, 4);
                c.Cable(Mat.MetalOscuro, 0.015f, 5, new Vector3(0f, yd + 0.45f, -0.22f), new Vector3(0.2f, yd + 0.4f, zc + 0.3f), new Vector3(0f, yd, zc + 0.1f));
            }
            else if (modulo == "camilla")
            {
                c.Caja(Mat.Blanco, new Vector3(0f, yd + 0.24f, 0f), new Vector3(0.62f, 0.1f, largo * 1.05f), 0.04f);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Metal, new Vector3(s * 0.34f, yd + 0.24f, zc - 0.2f), new Vector3(s * 0.34f, yd + 0.24f, zf + 0.2f), 0.025f, 6);
                    c.Repetir(2, i => c.Barra(Mat.Metal, new Vector3(s * 0.34f, yd, (i - 0.5f) * largo * 0.6f), new Vector3(s * 0.34f, yd + 0.24f, (i - 0.5f) * largo * 0.6f), 0.025f, 6));
                });
                c.Caja(Mat.Tela, new Vector3(0f, yd + 0.33f, -0.15f), new Vector3(0.52f, 0.1f, largo * 0.6f), 0.05f);
                c.Caja(Mat.Blanco, new Vector3(0f, yd + 0.33f, zf - 0.15f), new Vector3(0.36f, 0.1f, 0.26f), 0.05f);
                c.Caja(Mat.Rojo, new Vector3(0f, yd + 0.39f, -0.2f), new Vector3(0.1f, 0.03f, 0.34f));
                c.Caja(Mat.Rojo, new Vector3(0f, yd + 0.39f, -0.2f), new Vector3(0.34f, 0.03f, 0.1f));
            }
            if (f.Si("escudo"))
            {
                c.Caja(ac, new Vector3(0f, yd + 0.32f, zf - 0.12f), new Vector3(ancho * 0.95f, 0.62f, 0.07f), 0.025f, new Vector3(-10f, 0f, 0f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yd + 0.48f, zf - 0.12f), new Vector3(ancho * 0.4f, 0.07f, 0.1f), 0.01f);
            }
            int antenas = f.Entero("antenas", 1);
            for (int i = 0; i < antenas; i++)
            {
                float x = (i == 0 ? -1f : 1f) * ancho * 0.4f;
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, yd + 0.04f, zc + 0.14f), 0.045f, 0.1f, Eje.Y, 8);
                c.Barra(Mat.MetalOscuro, new Vector3(x, yd, zc + 0.14f), new Vector3(x * 1.08f, yd + 0.95f, zc - 0.05f), 0.014f, 5);
                c.Esfera(Mat.LuzAmbar, new Vector3(x * 1.08f, yd + 0.95f, zc - 0.05f), 0.03f, 6, 4);
            }
            if (f.Si("pala"))
            {
                c.Perfil(Mat.Metal, new[] { new Vector2(zf + 0.3f, 0.02f), new Vector2(zf + 0.46f, 0.02f), new Vector2(zf + 0.32f, 0.2f), new Vector2(zf + 0.36f, 0.45f), new Vector2(zf + 0.24f, 0.45f), new Vector2(zf + 0.22f, 0.2f) }, ancho * 1.15f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * wc * 0.45f, yg - 0.05f, zf - 0.2f), new Vector3(s * wc * 0.55f, 0.22f, zf + 0.28f), 0.04f));
            }
            // tantos puntos de asiento como declara la ficha
            int asientos = Mathf.Clamp(f.Entero("asientos", 2), 1, 4);
            while (c.Plano.Asientos.Count > asientos) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            for (int n = c.Plano.Asientos.Count; n < asientos; n++) c.Asiento(new Vector3(0f, yd + 0.05f, -0.45f));
            c.Colision(new Vector3(0f, yd * 0.55f, 0f), new Vector3(ancho, yd * 0.9f, largo));
        }

        // Oruga de un lado: ruedas (cada una gira), banda por tramos y tacos a paso fijo. forma: alta | plana | triangular.
        static void Oruga(ConstructorDePieza c, float s, float x, float z0, float z1, float r, int n, float ancho, string forma, Mat cubo, string suf, float paso = 0f)
        {
            float t = r * 0.2f, yb = t * 1.1f, piso = yb + t * 0.5f;
            float re = forma == "plana" ? r : r * 0.82f, yc = forma == "plana" ? piso + r : piso + r * 1.45f;
            float zr = z0 + re, zf = z1 - re, a = forma == "plana" ? zr : zr + r * 1.3f, b = forma == "plana" ? zf : zf - r * 1.3f;
            string l = (s < 0 ? "I" : "D") + suf;
            void Rodillo(string nombre, float z, float y, float radio)
            {
                var p = new Vector3(s * x, y, z);
                var g = c.NuevoGrupo(nombre + l, p, Mov.Rueda, Vector3.right);
                c.En(g, () =>
                {
                    c.Cilindro(Mat.Goma, p, radio, ancho * 0.66f, Eje.X, 10);
                    c.Cilindro(cubo, p, radio * 0.55f, ancho * 0.82f, Eje.X, 8);
                    c.Caja(Mat.MetalOscuro, p + new Vector3(s * ancho * 0.42f, 0f, 0f), new Vector3(0.03f, radio * 0.7f, radio * 0.22f));
                });
            }
            float rr = Mathf.Min(r, (b - a) / Mathf.Max(1, n - 1) * 0.49f);
            if (forma == "plana") rr = Mathf.Min(r, (zf - zr) / (n + 1) * 0.49f);
            for (int i = 0; i < n; i++)
            {
                float z = forma == "plana" ? Mathf.Lerp(zr, zf, (i + 1f) / (n + 1f)) : Mathf.Lerp(a, b, n == 1 ? 0.5f : i / (n - 1f));
                Rodillo("Rodillo" + i, z, piso + rr, rr);
            }
            Rodillo("Tensora", zr, yc, re); Rodillo("Motriz", zf, yc, re);
            float alto = yc + r * 2.1f, zm = Mathf.Lerp(zr, zf, 0.42f);
            if (forma == "triangular") Rodillo("Alta", zm, alto, re);
            var pts = new System.Collections.Generic.List<Vector2> { new Vector2(a, yb), new Vector2(b, yb) };
            void Arco(float cz, float cy, float a0, float a1)
            {
                for (int i = 0; i <= 3; i++) { float g = Mathf.Lerp(a0, a1, i / 3f) * Mathf.PI / 180f; pts.Add(new Vector2(cz + Mathf.Cos(g) * (re + t * 0.5f), cy + Mathf.Sin(g) * (re + t * 0.5f))); }
            }
            Arco(zf, yc, -60f, forma == "triangular" ? 55f : 90f);
            if (forma == "triangular") Arco(zm, alto, 50f, 130f);
            Arco(zr, yc, forma == "triangular" ? 125f : 90f, 240f);
            float resto = 0f; if (paso <= 0f) paso = r * 0.75f;
            for (int i = 0; i < pts.Count; i++)
            {
                var p = pts[i]; var q = pts[(i + 1) % pts.Count]; var d = q - p; float lar = d.magnitude; if (lar < 0.01f) continue;
                var u = d / lar; float ang = -Mathf.Atan2(u.y, u.x) * 180f / Mathf.PI; var m = (p + q) * 0.5f;
                c.Caja(Mat.MetalOscuro, new Vector3(s * x, m.y, m.x), new Vector3(ancho, t, lar + t * 0.4f), 0f, new Vector3(ang, 0f, 0f));
                float k = resto;
                for (; k < lar; k += paso)
                {
                    var o = p + u * k + new Vector2(u.y, -u.x) * (t * 0.7f);
                    c.Caja(Mat.Goma, new Vector3(s * x, o.y, o.x), new Vector3(ancho * 1.06f, t * 0.55f, paso * 0.45f), 0f, new Vector3(ang, 0f, 0f));
                }
                resto = k - lar;
            }
        }
    }
}
