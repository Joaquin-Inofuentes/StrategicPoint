using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Semiorugas: ruedas delante, orugas atras. E: capot(largo|corto|cuna|chato), cabina(abierta|cerrada|lona|blindada),
    // trasera(caja|lona|blindada|canon|cisterna|ambulancia|radio|cohetes|grua), rodillo, cabrestante, auxilio, ruedas(3..5).
    [FamiliaMil("semiorugas", "orugas")]
    public sealed class Familia_Semiorugas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var ac = Mat.Acento;
            string capot = f.Texto("capot", "largo"), cabina = f.Texto("cabina", "abierta"), trasera = f.Texto("trasera", "caja");
            float ancho = f.Num("ancho", 2.3f), rf = f.Num("ruedadel", 0.46f), r = f.Num("rueda", 0.32f), wo = 0.42f;
            float cola = f.Num("cola", -2.6f), zo = 0.35f, zr = 2.0f, zf = 2.55f;
            float xo = ancho * 0.5f - wo * 0.5f;
            c.Simetrico(s => Oruga(c, s, xo, cola + 0.1f, zo, r, f.Entero("ruedas", 4), wo, f.Texto("rodaje", "plana"), Mat.Metal));
            float yp = r * 2.75f;
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yp - 0.2f, (cola + zr + 0.4f) * 0.5f), new Vector3(ancho - wo * 2f - 0.06f, 0.28f, zr + 0.4f - cola), 0.04f);
            c.Barra(Mat.MetalOscuro, new Vector3(-ancho * 0.45f, rf, zr), new Vector3(ancho * 0.45f, rf, zr), 0.08f);
            c.Simetrico(s =>
            {
                c.Rueda("Delantera" + (s < 0 ? "I" : "D"), new Vector3(s * (ancho * 0.5f - 0.02f), rf, zr), rf, 0.32f, Mat.Goma, Mat.Metal, 14);
                // guardabarros
                float x = s * (ancho * 0.5f - 0.04f);
                c.Perfil(ac, new[]
                {
                    new Vector2(zr - rf - 0.3f, yp - 0.12f), new Vector2(zr - rf * 0.6f, rf * 2f + 0.14f), new Vector2(zr + rf * 0.6f, rf * 2f + 0.14f), new Vector2(zr + rf + 0.12f, rf + 0.2f),
                    new Vector2(zr + rf, rf + 0.18f), new Vector2(zr + rf * 0.5f, rf * 2f + 0.05f), new Vector2(zr - rf * 0.5f, rf * 2f + 0.05f), new Vector2(zr - rf - 0.2f, yp - 0.22f)
                }, 0.42f, x);
                c.Caja(ac, new Vector3(x, yp - 0.14f, (cola + zr - rf - 0.2f) * 0.5f), new Vector3(0.46f, 0.07f, zr - rf - 0.2f - cola), 0.02f);
            });
            // capo y motor
            float zm = 0.85f, yc = yp + 0.55f, zn = zf;
            if (capot == "corto") zn = 2.1f;
            if (capot == "largo")
                c.Casco(ac, 0f, (zm, ancho * 0.62f, yp - 0.1f, yc + 0.05f, 0.18f), (zf, ancho * 0.5f, yp - 0.1f, yc - 0.1f, 0.22f));
            else if (capot == "corto")
                c.Casco(ac, 0f, (zm, ancho * 0.66f, yp - 0.1f, yc + 0.12f, 0.16f), (zn, ancho * 0.6f, yp - 0.1f, yc + 0.05f, 0.18f));
            else if (capot == "cuna")
                c.Perfil(ac, new[] { new Vector2(zm, yp - 0.12f), new Vector2(zf - 0.1f, yp - 0.12f), new Vector2(zf + 0.2f, yp + 0.16f), new Vector2(zm, yc + 0.2f) }, ancho * 0.66f, 0f, 0.86f);
            else
            {
                c.Caja(ac, new Vector3(0f, (yp - 0.1f + yc + 0.2f) * 0.5f, (zm + zf) * 0.5f), new Vector3(ancho * 0.74f, yc - yp + 0.3f, zf - zm), 0.22f);
            }
            float yn = capot == "cuna" ? yp - 0.05f : yp + 0.05f;
            if (capot != "cuna") c.Repetir(6, i => c.Caja(Mat.MetalOscuro, new Vector3(-0.3f + i * 0.12f, yp + 0.2f, zn + 0.005f), new Vector3(0.055f, 0.38f, 0.04f)));
            else c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, yc + 0.11f - i * 0.085f, zm + 0.35f + i * 0.33f), new Vector3(0.75f, 0.035f, 0.1f), 0f, new Vector3(20f, 0f, 0f)));
            c.Simetrico(s =>
            {
                c.Cilindro(Mat.LuzAmbar, new Vector3(s * ancho * 0.39f, rf * 2f + 0.3f, zr + 0.2f), 0.1f, 0.14f, Eje.Z, 10);
                c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.39f, rf * 2f + 0.05f, zr + 0.17f), new Vector3(s * ancho * 0.39f, rf * 2f + 0.28f, zr + 0.17f), 0.03f, 6);
            });
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yp - 0.2f, zf + 0.08f), new Vector3(ancho * 0.85f, 0.18f, 0.16f), 0.05f);
            if (f.Si("rodillo"))
            {
                var p = new Vector3(0f, 0.3f, zf + 0.42f);
                var g = c.NuevoGrupo("Rodillo_frontal", p, Mov.Rueda, Vector3.right);
                c.En(g, () => { c.Cilindro(Mat.Metal, p, 0.28f, ancho * 0.85f, Eje.X, 12); c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, p + new Vector3(s * ancho * 0.43f, 0f, 0f), 0.12f, 0.06f, Eje.X, 6)); });
                c.Simetrico(s => c.Barra(ac, new Vector3(s * ancho * 0.47f, p.y, p.z), new Vector3(s * ancho * 0.38f, yp - 0.2f, zf), 0.07f));
            }
            if (f.Si("cabrestante"))
            {
                c.Cilindro(Mat.Metal, new Vector3(0f, yp + 0.02f, zf + 0.22f), 0.14f, 0.8f, Eje.X, 10);
                c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.45f, yp + 0.02f, zf + 0.22f), 0.2f, 0.09f, Eje.X, 10));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.4f, yp - 0.14f, zf + 0.2f), new Vector3(0.08f, 0.3f, 0.24f), 0.02f));
            }
            // cabina
            float ya = yp + 0.5f, z0 = -0.3f;
            c.Caja(ac, new Vector3(0f, yp, (z0 + zm) * 0.5f), new Vector3(ancho * 0.86f, 0.22f, zm - z0), 0.05f);
            c.Simetrico(s =>
            {
                c.Caja(Mat.Madera, new Vector3(s * 0.45f, yp + 0.18f, 0.1f), new Vector3(0.5f, 0.16f, 0.46f), 0.05f);
                c.Caja(Mat.Madera, new Vector3(s * 0.45f, yp + 0.52f, -0.15f), new Vector3(0.5f, 0.55f, 0.1f), 0.04f);
            });
            c.Anillo(Mat.MetalOscuro, new Vector3(-0.45f, ya + 0.2f, 0.45f), 0.2f, 0.045f, Eje.Z, 14, 5);
            c.Asiento(new Vector3(-0.45f, yp + 0.35f, 0.1f)); c.Asiento(new Vector3(0.45f, yp + 0.35f, 0.1f));
            c.Simetrico(s => c.Perfil(ac, new[] { new Vector2(z0, yp), new Vector2(zm, yp), new Vector2(zm, ya + 0.15f), new Vector2(zm - 0.3f, ya + 0.15f), new Vector2(zm - 0.6f, yp + 0.3f), new Vector2(z0, yp + 0.3f) }, 0.08f, s * ancho * 0.42f));
            if (cabina == "abierta")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.38f, ya, zm), new Vector3(s * ancho * 0.37f, ya + 0.65f, zm - 0.12f), 0.035f, 6));
                c.Barra(Mat.MetalOscuro, new Vector3(-ancho * 0.37f, ya + 0.65f, zm - 0.12f), new Vector3(ancho * 0.37f, ya + 0.65f, zm - 0.12f), 0.035f, 6);
                c.Caja(Mat.Vidrio, new Vector3(0f, ya + 0.36f, zm - 0.06f), new Vector3(ancho * 0.7f, 0.52f, 0.025f), 0f, new Vector3(-10f, 0f, 0f));
            }
            else if (cabina == "cerrada")
            {
                c.Caja(Mat.Vidrio, new Vector3(0f, ya + 0.45f, (z0 + zm) * 0.5f), new Vector3(ancho * 0.82f, 0.65f, zm - z0 - 0.08f), 0.04f);
                c.Caja(ac, new Vector3(0f, ya + 0.85f, (z0 + zm) * 0.5f - 0.02f), new Vector3(ancho * 0.9f, 0.18f, zm - z0 + 0.12f), 0.07f);
                c.Caja(ac, new Vector3(0f, ya + 0.2f, (z0 + zm) * 0.5f), new Vector3(ancho * 0.86f, 0.55f, zm - z0), 0.05f);
                c.Simetrico(s => c.Repetir(2, i => c.Barra(ac, new Vector3(s * ancho * 0.4f, ya + 0.4f, i == 0 ? z0 + 0.06f : zm - 0.06f), new Vector3(s * ancho * 0.4f, ya + 0.8f, i == 0 ? z0 + 0.06f : zm - 0.06f), 0.055f, 6)));
                c.Barra(ac, new Vector3(0f, ya + 0.4f, zm - 0.03f), new Vector3(0f, ya + 0.8f, zm - 0.03f), 0.04f, 6);
            }
            else if (cabina == "lona")
            {
                c.Casco(Mat.Tela, 0f, (z0, ancho * 0.9f, yp + 0.55f, ya + 0.9f, 0.28f), (zm - 0.45f, ancho * 0.9f, yp + 0.55f, ya + 0.92f, 0.28f), (zm - 0.15f, ancho * 0.8f, ya + 0.55f, ya + 0.78f, 0.2f));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.39f, yp, z0 + 0.05f), new Vector3(s * ancho * 0.39f, yp + 0.7f, z0 + 0.05f), 0.035f, 6));
                c.Caja(Mat.Vidrio, new Vector3(0f, ya + 0.3f, zm - 0.06f), new Vector3(ancho * 0.74f, 0.45f, 0.025f), 0f, new Vector3(-12f, 0f, 0f));
            }
            else
            {
                c.Perfil(ac, new[] { new Vector2(z0, yp), new Vector2(zm + 0.08f, yp), new Vector2(zm + 0.08f, ya + 0.15f), new Vector2(zm - 0.35f, ya + 0.75f), new Vector2(z0, ya + 0.75f) }, ancho * 0.92f, 0f, 0.9f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.4f, ya + 0.49f, zm - 0.14f), new Vector3(0.5f, 0.09f, 0.1f), 0.01f, new Vector3(-35f, 0f, 0f));
                    c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.455f, ya + 0.45f, 0.2f), new Vector3(0.04f, 0.09f, 0.45f));
                });
                c.Cilindro(Mat.MetalOscuro, new Vector3(0.4f, ya + 0.78f, 0f), 0.26f, 0.08f, Eje.Y, 10);
            }
            // parte trasera
            float zb = z0 - 0.08f, lb = zb - cola, zk = (zb + cola) * 0.5f, ys = yp + 0.1f;
            void Caja(float alto)
            {
                c.Simetrico(s => c.Caja(ac, new Vector3(s * (ancho * 0.5f - 0.06f), ys + alto * 0.5f, zk), new Vector3(0.09f, alto, lb), 0.025f));
                c.Caja(ac, new Vector3(0f, ys + alto * 0.5f, cola + 0.04f), new Vector3(ancho - 0.2f, alto, 0.09f), 0.025f);
                c.Caja(ac, new Vector3(0f, ys + alto * 0.5f, zb - 0.04f), new Vector3(ancho - 0.2f, alto, 0.09f), 0.025f);
            }
            c.Caja(ac, new Vector3(0f, ys - 0.05f, zk), new Vector3(ancho - 0.08f, 0.12f, lb), 0.03f);
            if (trasera == "caja")
            {
                Caja(0.45f);
                c.Repetir(6, i => c.Caja(Mat.Madera, new Vector3((i % 2 == 0 ? -0.45f : 0.45f), ys + 0.27f + (i / 4) * 0.45f, zk + ((i / 2) % 2 - 0.5f) * 0.8f), new Vector3(0.65f, 0.44f, 0.6f), 0.04f, new Vector3(0f, c.Rango(-7f, 7f), 0f)));
            }
            else if (trasera == "lona")
            {
                Caja(0.4f);
                c.Casco(Mat.Tela, 0f, (cola + 0.03f, ancho * 0.96f, ys + 0.38f, ys + 1.55f, 0.3f), (zk, ancho * 0.98f, ys + 0.38f, ys + 1.45f, 0.3f), (zb, ancho * 0.96f, ys + 0.38f, ys + 1.55f, 0.3f));
                c.Repetir(3, i => c.Caja(Mat.Madera, new Vector3(0f, ys + 0.92f, cola + 0.15f + i * (lb - 0.3f) * 0.5f), new Vector3(ancho * 0.99f, 0.7f, 0.07f), 0.02f));
            }
            else if (trasera == "blindada")
            {
                c.Simetrico(s => c.Frente(ac, new[] { new Vector2(s * (ancho * 0.5f - 0.1f), ys), new Vector2(s * (ancho * 0.5f + 0.04f), ys + 0.4f), new Vector2(s * (ancho * 0.5f - 0.14f), ys + 0.95f), new Vector2(s * (ancho * 0.5f - 0.24f), ys + 0.95f), new Vector2(s * (ancho * 0.5f - 0.08f), ys + 0.4f), new Vector2(s * (ancho * 0.5f - 0.2f), ys) }, lb, zk));
                c.Caja(ac, new Vector3(0f, ys + 0.45f, cola + 0.05f), new Vector3(ancho * 0.78f, 0.9f, 0.09f), 0.025f);
                c.Simetrico(s => c.Caja(Mat.Madera, new Vector3(s * (ancho * 0.5f - 0.38f), ys + 0.25f, zk), new Vector3(0.32f, 0.14f, lb - 0.3f), 0.04f));
                var (piv, cano) = c.Torreta(new Vector3(0f, ys, zk), new Vector3(0f, ys + 1.25f, zk + 0.3f), true);
                c.En(piv, () =>
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, ys, zk), new Vector3(0f, ys + 1.2f, zk), 0.07f);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, ys + 1.25f, zk + 0.1f), new Vector3(0.18f, 0.18f, 0.5f), 0.04f);
                    c.Caja(ac, new Vector3(0f, ys + 1.3f, zk + 0.36f), new Vector3(0.85f, 0.5f, 0.06f), 0.02f);
                });
                c.En(cano, () => c.Barra(Mat.Metal, new Vector3(0f, ys + 1.25f, zk + 0.3f), new Vector3(0f, ys + 1.25f, zk + 1.2f), 0.04f));
                c.Boca(new Vector3(0f, ys + 1.25f, zk + 1.25f));
                c.Asiento(new Vector3(0.55f, ys + 0.35f, zk - 0.4f)); c.Asiento(new Vector3(0f, ys + 0.1f, zk - 0.5f));
            }
            else if (trasera == "canon")
            {
                c.Simetrico(s => c.Caja(ac, new Vector3(s * (ancho * 0.5f + 0.02f), ys + 0.12f, zk), new Vector3(0.09f, 0.36f, lb), 0.025f, new Vector3(0f, 0f, -s * 30f)));
                var (piv, cano) = c.Torreta(new Vector3(0f, ys, zk), new Vector3(0f, ys + 0.85f, zk + 0.45f));
                var dir = Quaternion.Euler(-10f, 0f, 0f) * Vector3.forward;
                var ini = new Vector3(0f, ys + 0.85f, zk + 0.2f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, ys + 0.1f, zk), 0.55f, 0.2f, Eje.Y, 14);
                c.En(piv, () =>
                {
                    c.Cono(Mat.Metal, new Vector3(0f, ys + 0.45f, zk), 0.3f, 0.2f, 0.55f, Eje.Y, 10);
                    c.Caja(Mat.Metal, ini, new Vector3(0.36f, 0.34f, 0.8f), 0.07f);
                    c.Simetrico(s => c.Caja(ac, ini + new Vector3(s * 0.55f, 0.1f, 0.35f), new Vector3(0.72f, 0.9f, 0.08f), 0.03f, new Vector3(-10f, s * 20f, 0f)));
                });
                c.En(cano, () => { c.Barra(Mat.MetalOscuro, ini, ini + dir * 2.7f, 0.085f, 10); c.Barra(Mat.MetalOscuro, ini + dir * 2.65f, ini + dir * 2.95f, 0.13f, 8); });
                c.Boca(ini + dir * 3.0f);
                c.Asiento(new Vector3(-0.6f, ys + 0.1f, zk - 0.5f));
            }
            else if (trasera == "cisterna")
            {
                c.Revolucion(ac, new Vector3(0f, ys + 0.68f, zk), Eje.Z, 16, new Vector2(0.45f, -lb * 0.5f), new Vector2(0.68f, -lb * 0.42f), new Vector2(0.68f, lb * 0.42f), new Vector2(0.45f, lb * 0.5f));
                c.Repetir(3, i => c.Anillo(Mat.MetalOscuro, new Vector3(0f, ys + 0.68f, zk + (i - 1) * lb * 0.3f), 0.69f, 0.08f, Eje.Z, 16, 5));
                c.Repetir(2, i => c.Cilindro(Mat.Metal, new Vector3(0f, ys + 1.39f, zk + (i - 0.5f) * 0.9f), 0.18f, 0.12f, Eje.Y, 10));
                c.Cable(Mat.MetalOscuro, 0.06f, 6, new Vector3(ancho * 0.3f, ys + 0.4f, cola + 0.15f), new Vector3(ancho * 0.52f, ys + 0.7f, zk - 0.5f), new Vector3(ancho * 0.52f, ys + 0.25f, zk), new Vector3(ancho * 0.52f, ys + 0.6f, zk + 0.5f));
            }
            else if (trasera == "ambulancia")
            {
                c.Casco(Mat.Blanco, 0f, (cola, ancho * 0.96f, ys, ys + 1.45f, 0.12f), (zb, ancho * 0.96f, ys, ys + 1.45f, 0.12f));
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Rojo, new Vector3(s * ancho * 0.485f, ys + 0.75f, zk), new Vector3(0.03f, 0.6f, 0.2f));
                    c.Caja(Mat.Rojo, new Vector3(s * ancho * 0.485f, ys + 0.75f, zk), new Vector3(0.034f, 0.2f, 0.6f));
                });
                c.Caja(Mat.Rojo, new Vector3(0f, ys + 1.46f, zk), new Vector3(0.25f, 0.04f, 0.8f));
                c.Caja(Mat.Rojo, new Vector3(0f, ys + 1.46f, zk), new Vector3(0.8f, 0.044f, 0.25f));
                c.Cupula(Mat.LuzRoja, new Vector3(0.6f, ys + 1.44f, zb - 0.2f), 0.1f, 0.14f, 10, 3);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, ys + 0.7f, cola - 0.01f), new Vector3(0.04f, 1.2f, 0.04f));
                c.Asiento(new Vector3(0f, ys + 0.3f, zk));
            }
            else if (trasera == "radio")
            {
                c.Caja(ac, new Vector3(0f, ys + 0.55f, zk - 0.2f), new Vector3(ancho * 0.88f, 1.05f, lb * 0.7f), 0.08f);
                c.Simetrico(s => c.Caja(Mat.Vidrio, new Vector3(s * ancho * 0.442f, ys + 0.72f, zk - 0.2f), new Vector3(0.03f, 0.3f, 0.5f)));
                float yt = ys + 1.55f;
                c.Simetrico(s =>
                {
                    c.Cable(Mat.Metal, 0.035f, 6, new Vector3(s * ancho * 0.48f, ys + 0.9f, cola + 0.2f), new Vector3(s * ancho * 0.48f, yt, cola + 0.25f), new Vector3(s * ancho * 0.48f, yt, zb - 0.3f), new Vector3(s * ancho * 0.48f, ys + 0.9f, zb - 0.2f));
                });
                c.Repetir(3, i => c.Barra(Mat.Metal, new Vector3(-ancho * 0.48f, yt, cola + 0.25f + i * (lb - 0.55f) * 0.5f), new Vector3(ancho * 0.48f, yt, cola + 0.25f + i * (lb - 0.55f) * 0.5f), 0.035f, 6));
                c.Barra(Mat.MetalOscuro, new Vector3(0.6f, ys + 1f, cola + 0.3f), new Vector3(0.7f, ys + 3.0f, cola + 0.1f), 0.022f, 6);
                c.Revolucion(Mat.Metal, new Vector3(-0.4f, ys + 1.95f, zk - 0.3f), new Vector3(0f, 0.6f, 1f), 14, new Vector2(0.05f, -0.06f), new Vector2(0.44f, 0.1f), new Vector2(0.4f, 0.11f), new Vector2(0f, 0.01f));
                c.Barra(Mat.MetalOscuro, new Vector3(-0.4f, ys + 1f, zk - 0.3f), new Vector3(-0.4f, ys + 1.93f, zk - 0.33f), 0.05f);
                c.Asiento(new Vector3(0f, ys + 0.3f, zk));
            }
            else if (trasera == "cohetes")
            {
                Caja(0.22f);
                var (piv, cano) = c.Torreta(new Vector3(0f, ys, zk), new Vector3(0f, ys + 1f, zk));
                var rot = Quaternion.Euler(-20f, 0f, 0f); var dir = rot * Vector3.forward;
                var o = new Vector3(0f, ys + 1.05f, zk);
                c.En(piv, () => c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * 0.6f, ys, zk + 0.3f), o + new Vector3(s * 0.6f, 0f, 0.1f), 0.07f); c.Barra(Mat.MetalOscuro, new Vector3(s * 0.6f, ys, zk - 0.7f), o + new Vector3(s * 0.6f, 0f, 0.1f), 0.06f); }));
                c.En(cano, () =>
                {
                    c.Repetir(5, i =>
                    {
                        var q = o + new Vector3((i - 2) * 0.34f, 0f, 0f);
                        c.Caja(ac, q, new Vector3(0.08f, 0.1f, 2.5f), 0.02f, new Vector3(-20f, 0f, 0f));
                        var m = q + rot * new Vector3(0f, 0.16f, 0.1f);
                        c.Barra(Mat.Metal, m - dir * 0.8f, m + dir * 0.8f, 0.1f, 8);
                        c.Revolucion(Mat.Rojo, m + dir * 0.8f, dir, 8, new Vector2(0.1f, 0f), new Vector2(0.07f, 0.2f), new Vector2(0f, 0.36f));
                        c.Simetrico(s => c.Caja(Mat.MetalOscuro, m - dir * 0.7f, new Vector3(s > 0 ? 0.3f : 0.02f, s > 0 ? 0.02f : 0.3f, 0.24f), 0f, new Vector3(-20f, 0f, 0f)));
                    });
                    c.Caja(Mat.MetalOscuro, o - dir * 0.3f + new Vector3(0f, -0.08f, 0f), new Vector3(1.75f, 0.1f, 0.14f), 0.02f);
                });
                c.Boca(o + dir * 1.5f);
            }
            else // grua de auxilio
            {
                Caja(0.25f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, ys + 0.2f, zk - 0.2f), 0.4f, 0.4f, Eje.Y, 12);
                var a = new Vector3(0f, ys + 0.4f, zk - 0.1f); var b = new Vector3(0f, ys + 2.2f, cola - 0.9f);
                c.Simetrico(s => c.Barra(Mat.Amarillo, a + new Vector3(s * 0.3f, 0f, 0f), b + new Vector3(s * 0.08f, 0f, 0f), 0.08f));
                c.Repetir(3, i => c.Barra(Mat.Amarillo, Vector3.Lerp(a, b, 0.25f * (i + 1)) + new Vector3(-0.22f, 0f, 0f), Vector3.Lerp(a, b, 0.25f * (i + 1)) + new Vector3(0.22f, 0f, 0f), 0.04f, 6));
                c.Barra(Mat.Metal, new Vector3(0f, ys + 0.3f, cola + 0.5f), Vector3.Lerp(a, b, 0.55f), 0.07f);
                c.Cilindro(Mat.Metal, b, 0.14f, 0.3f, Eje.X, 10);
                c.Barra(Mat.MetalOscuro, b, b + new Vector3(0f, -1.3f, 0f), 0.02f, 5);
                c.Cable(Mat.MetalOscuro, 0.055f, 6, b + new Vector3(0f, -1.3f, 0f), b + new Vector3(0f, -1.55f, 0f), b + new Vector3(0f, -1.68f, 0.15f), b + new Vector3(0f, -1.5f, 0.28f));
            }
            if (f.Si("auxilio")) c.Cilindro(Mat.Goma, new Vector3(0f, yp + 0.05f, cola - 0.16f), rf * 0.9f, 0.24f, Eje.Z, 14);
            // tantos puntos de asiento como declara la ficha
            int asientos = Mathf.Clamp(f.Entero("asientos", 2), 1, 4);
            while (c.Plano.Asientos.Count > asientos) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            for (int n = c.Plano.Asientos.Count; n < asientos; n++) c.Asiento(new Vector3((n % 2 == 0 ? -0.45f : 0.45f), ys + 0.35f, zk));
            c.Colision(new Vector3(0f, yp * 0.7f, (cola + zf) * 0.5f), new Vector3(ancho, yp, zf - cola));
            c.Colision(new Vector3(0f, ys + 0.55f, (cola + zm) * 0.5f), new Vector3(ancho, 1.1f, zm - cola));
        }

        // Oruga de un lado: ruedas (cada una gira), banda por tramos y tacos a paso fijo. forma: alta | plana | triangular.
        static void Oruga(ConstructorDePieza c, float s, float x, float z0, float z1, float r, int n, float ancho, string forma, Mat cubo, float paso = 0f)
        {
            float t = r * 0.2f, yb = t * 1.1f, piso = yb + t * 0.5f;
            float re = forma == "plana" ? r : r * 0.82f, yc = forma == "plana" ? piso + r : piso + r * 1.45f;
            float zr = z0 + re, zf = z1 - re, a = forma == "plana" ? zr : zr + r * 1.3f, b = forma == "plana" ? zf : zf - r * 1.3f;
            string l = s < 0 ? "I" : "D";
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
