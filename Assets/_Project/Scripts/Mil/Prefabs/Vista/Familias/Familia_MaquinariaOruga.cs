using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Maquinaria de obra sobre orugas. E: tipo(topadora|excavadora|cargadora|grua|perforadora|barreminas|tiendetubos), cabina(cerrada|techo|jaula),
    // hoja(recta|u|angulada), herramienta(cuchara|martillo|pinza), rodaje(alta|plana|triangular), escarificador, contrapeso, escudo, baliza.
    [FamiliaMil("maquinaria_oruga", "orugas")]
    public sealed class Familia_MaquinariaOruga : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var ac = Mat.Acento;
            string tipo = f.Texto("tipo", "topadora"), rodaje = f.Texto("rodaje", "plana");
            float largo = f.Num("largo", 4f), ancho = f.Num("ancho", 2.6f), r = f.Num("rueda", 0.34f), wo = 0.55f;
            float zc = -largo * 0.5f, zf = largo * 0.5f, xo = ancho * 0.5f - wo * 0.5f;
            c.Simetrico(s => Oruga(c, s, xo, zc, zf, r, f.Entero("ruedas", 4), wo, rodaje, ac));
            float yg = rodaje == "triangular" ? r * 3.0f : r * 2.55f;
            bool gira = tipo == "excavadora" || tipo == "grua";
            c.Caja(Mat.MetalOscuro, new Vector3(0f, r * 1.6f, 0f), new Vector3(ancho - wo * 2f - 0.04f, r * 1.4f, largo * 0.75f), 0.08f);
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (ancho * 0.5f - wo - 0.02f), r * 1.5f, 0f), new Vector3(0.12f, r * 0.8f, largo * 0.8f), 0.03f));
            float yb = yg;
            if (gira)
            {
                yb = yg + 0.18f;
                c.Cilindro(Mat.Metal, new Vector3(0f, yg - 0.02f, 0f), 0.8f, 0.36f, Eje.Y, 16);
                c.Casco(ac, 0f, (zc - 0.15f, ancho * 0.96f, yb, yb + 0.75f, 0.2f), (zc + 0.5f, ancho, yb, yb + 0.95f, 0.1f), (-0.2f, ancho, yb, yb + 0.85f, 0.08f), (zf * 0.55f, ancho * 0.96f, yb, yb + 0.35f, 0.15f));
                c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(ancho * 0.5f - 0.005f, yb + 0.45f, zc + 0.35f + i * 0.17f), new Vector3(0.04f, 0.45f, 0.07f)));
            }
            else
            {
                // bastidor con capo de motor delante y puesto atras
                c.Caja(ac, new Vector3(0f, yb + 0.14f, -0.05f), new Vector3(ancho * 0.72f, 0.3f, largo * 0.9f), 0.07f);
                c.Simetrico(s => c.Caja(ac, new Vector3(s * (ancho * 0.5f - wo * 0.5f), yb + (rodaje == "triangular" ? 0.12f : 0.02f), -0.25f), new Vector3(wo * 0.92f, 0.08f, largo * 0.55f), 0.025f));
            }
            // capo
            string cabina = f.Texto("cabina", "cerrada");
            if (tipo == "topadora" || tipo == "tiendetubos" || tipo == "barreminas")
            {
                c.Casco(ac, 0f, (0.05f, ancho * 0.5f, yb + 0.2f, yb + 1.05f, 0.16f), (zf - 0.15f, ancho * 0.44f, yb + 0.2f, yb + 0.85f, 0.18f));
                c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(0f, yb + 0.34f + i * 0.09f, zf - 0.135f), new Vector3(ancho * 0.3f, 0.045f, 0.04f)));
                c.Cilindro(Mat.MetalOscuro, new Vector3(ancho * 0.13f, yb + 1.45f, 0.45f), 0.08f, 0.9f, Eje.Y, 8);
                c.Cilindro(Mat.Negro, new Vector3(ancho * 0.13f, yb + 1.92f, 0.45f), 0.1f, 0.1f, Eje.Y, 8);
            }
            // puesto del operador
            float xk = gira ? -ancho * 0.23f : 0f, zk = gira ? 0.45f : tipo == "cargadora" ? -0.1f : tipo == "perforadora" ? -0.45f : -0.65f;
            float yk = gira ? yb + 0.55f : yb + 0.28f, an = gira ? ancho * 0.4f : ancho * 0.52f, lk = 1.1f;
            if (gira) yk = yb + 0.3f;
            c.Caja(ac, new Vector3(xk, yk + 0.3f, zk), new Vector3(an, 0.6f, lk), 0.08f);
            c.Caja(Mat.Negro, new Vector3(xk, yk + 0.66f, zk - 0.2f), new Vector3(0.45f, 0.14f, 0.4f), 0.04f);
            float yt = yk + 1.6f;
            if (cabina == "cerrada")
            {
                c.Caja(Mat.Vidrio, new Vector3(xk, yk + 1.06f, zk), new Vector3(an * 0.92f, 0.92f, lk * 0.92f), 0.05f);
                c.Caja(ac, new Vector3(xk, yt, zk), new Vector3(an * 1.04f, 0.14f, lk * 1.1f), 0.05f);
                c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.MetalOscuro, new Vector3(xk + s * an * 0.47f, yk + 0.55f, zk + t * lk * 0.47f), new Vector3(xk + s * an * 0.47f, yt, zk + t * lk * 0.47f), 0.045f, 6)));
            }
            else if (cabina == "techo")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(xk + s * an * 0.45f, yk + 0.5f, zk - 0.45f), new Vector3(xk + s * an * 0.45f, yt + 0.1f, zk - 0.4f), 0.06f));
                c.Caja(ac, new Vector3(xk, yt + 0.14f, zk - 0.1f), new Vector3(an * 1.2f, 0.1f, lk * 1.15f), 0.04f);
            }
            else
            {
                c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.05f, 8, new Vector3(xk + s * an * 0.48f, yk + 0.4f, zk + 0.55f), new Vector3(xk + s * an * 0.48f, yt, zk + 0.4f), new Vector3(xk + s * an * 0.48f, yt, zk - 0.45f), new Vector3(xk + s * an * 0.48f, yk + 0.4f, zk - 0.6f)));
                c.Repetir(3, i => c.Barra(Mat.MetalOscuro, new Vector3(xk - an * 0.48f, yt, zk - 0.45f + i * 0.42f), new Vector3(xk + an * 0.48f, yt, zk - 0.45f + i * 0.42f), 0.04f, 6));
            }
            c.Asiento(new Vector3(xk, yk + 0.75f, zk - 0.2f));
            if (f.Si("baliza")) { c.Cilindro(Mat.MetalOscuro, new Vector3(xk, yt + 0.2f, zk), 0.1f, 0.1f, Eje.Y, 8); c.Cupula(Mat.LuzAmbar, new Vector3(xk, yt + 0.24f, zk), 0.09f, 0.14f, 10, 3); }
            if (f.Si("contrapeso")) c.Casco(Mat.MetalOscuro, 0f, (zc - 0.65f, ancho * 0.7f, yb + 0.1f, yb + 0.6f, 0.25f), (zc + (gira ? -0.1f : 0.25f), ancho * 0.9f, yb, yb + 0.85f, 0.18f));
            if (f.Si("escarificador"))
            {
                c.Caja(Mat.Metal, new Vector3(0f, yb, zc - 0.35f), new Vector3(ancho * 0.7f, 0.2f, 0.25f), 0.04f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.45f, yb, zc + 0.2f), new Vector3(s * 0.45f, yb, zc - 0.35f), 0.08f));
                c.Repetir(3, i => c.Perfil(Mat.MetalOscuro, new[] { new Vector2(zc - 0.45f, yb), new Vector2(zc - 0.25f, yb), new Vector2(zc - 0.35f, 0.3f), new Vector2(zc - 0.2f, 0.05f), new Vector2(zc - 0.6f, 0.3f) }, 0.1f, (i - 1) * 0.6f));
            }

            string herr = f.Texto("herramienta", "cuchara");
            if (tipo == "topadora" || tipo == "tiendetubos")
            {
                string hoja = f.Texto("hoja", "recta");
                if (hoja != "ninguna")
                {
                    float wh = ancho * f.Num("anchohoja", 1.18f), alto = hoja == "u" ? 1.35f : 1.05f, z = zf + 0.45f;
                    var perfil = new[] { new Vector2(z - 0.05f, 0.04f), new Vector2(z + 0.24f, 0.04f), new Vector2(z + 0.06f, 0.35f), new Vector2(z + 0.02f, alto * 0.65f), new Vector2(z + 0.18f, alto), new Vector2(z + 0.02f, alto + 0.03f), new Vector2(z - 0.17f, alto * 0.65f), new Vector2(z - 0.17f, 0.35f) };
                    if (hoja == "angulada")
                        c.Caja(ac, new Vector3(0f, 0.55f, z + 0.1f), new Vector3(wh * 1.05f, 1.0f, 0.16f), 0.05f, new Vector3(0f, 24f, 0f));
                    else c.Perfil(ac, perfil, wh);
                    if (hoja == "u") c.Simetrico(s => c.Caja(ac, new Vector3(s * wh * 0.55f, alto * 0.5f, z + 0.28f), new Vector3(0.14f, alto, 0.75f), 0.04f, new Vector3(0f, s * 25f, 0f)));
                    if (hoja != "angulada") c.Caja(Mat.Metal, new Vector3(0f, 0.09f, z + 0.2f), new Vector3(wh * 0.99f, 0.1f, 0.14f));
                    c.Simetrico(s =>
                    {
                        c.Barra(Mat.MetalOscuro, new Vector3(s * (ancho * 0.5f + 0.06f), r * 1.4f, 0f), new Vector3(s * (ancho * 0.5f + 0.06f), 0.45f, z - 0.05f), 0.09f);
                        c.Barra(Mat.Metal, new Vector3(s * ancho * 0.24f, yb + 0.7f, zf - 0.45f), new Vector3(s * ancho * 0.3f, alto * 0.7f, z - 0.1f), 0.065f);
                    });
                }
                if (tipo == "tiendetubos")
                {
                    float x = -ancho * 0.5f - 0.05f;
                    var a = new Vector3(x, r * 2.4f, 0.55f); var b = new Vector3(x, r * 2.4f, -0.55f); var p = new Vector3(x - 1.7f, yb + 2.4f, 0f);
                    c.Barra(Mat.MetalOscuro, a, p, 0.09f); c.Barra(Mat.MetalOscuro, b, p, 0.09f);
                    c.Barra(Mat.Metal, new Vector3(x + 0.5f, yb + 1.0f, -0.3f), p, 0.03f, 6);
                    c.Barra(Mat.Negro, p, p + new Vector3(0f, -1.6f, 0f), 0.025f, 6);
                    c.Tubo(Mat.Hormigon, new Vector3(p.x, p.y - 1.9f, 0f), 0.34f, 0.26f, 2.4f, Eje.Z, 14);
                    c.Caja(Mat.MetalOscuro, new Vector3(ancho * 0.5f + 0.2f, yb + 0.3f, -0.3f), new Vector3(0.5f, 0.9f, 1.2f), 0.1f);
                }
            }
            else if (tipo == "excavadora")
            {
                float x = ancho * 0.22f;
                var p0 = new Vector3(x, yb + 0.4f, 0.4f); var p1 = new Vector3(x, yb + 2.3f, zf + 0.5f); var p2 = new Vector3(x, 1.15f, zf + 1.6f);
                if (f.Texto("pluma", "curva") == "alta") { p1 = new Vector3(x, yb + 3.3f, zf - 0.1f); p2 = new Vector3(x, yb + 1.5f, zf + 2.2f); }
                var md = (p0 + p1) * 0.5f + new Vector3(0f, 0.45f, -0.1f);
                c.Barra(ac, p0, md, 0.19f); c.Barra(ac, md, p1, 0.17f); c.Barra(ac, p1, p2, 0.12f);
                c.Cilindro(Mat.MetalOscuro, p1, 0.2f, 0.46f, Eje.X, 10); c.Cilindro(Mat.MetalOscuro, md, 0.2f, 0.42f, Eje.X, 10);
                c.Barra(Mat.Metal, new Vector3(x, yb + 0.2f, 1.2f), md, 0.07f);
                c.Barra(Mat.Metal, md + new Vector3(0f, 0.3f, 0f), (p1 + p2) * 0.5f, 0.06f);
                if (herr == "martillo")
                {
                    c.Caja(Mat.MetalOscuro, p2 + new Vector3(0f, -0.2f, 0f), new Vector3(0.4f, 0.75f, 0.4f), 0.08f);
                    c.Cono(Mat.Metal, p2 + new Vector3(0f, -0.82f, 0f), 0.02f, 0.11f, 0.5f, Eje.Y, 8);
                }
                else if (herr == "pinza")
                {
                    c.Cilindro(Mat.MetalOscuro, p2 + new Vector3(0f, -0.1f, 0f), 0.22f, 0.3f, Eje.Y, 10);
                    c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.08f, 6, p2 + new Vector3(0f, -0.2f, s * 0.15f), p2 + new Vector3(0f, -0.55f, s * 0.6f), p2 + new Vector3(0f, -1.05f, s * 0.22f)));
                    c.Barra(Mat.Madera, p2 + new Vector3(-0.9f, -0.85f, 0f), p2 + new Vector3(0.9f, -0.85f, 0f), 0.22f, 10);
                }
                else
                {
                    var z = p2.z; var y = p2.y;
                    c.Perfil(Mat.MetalOscuro, new[] { new Vector2(z - 0.15f, y + 0.12f), new Vector2(z + 0.3f, y + 0.05f), new Vector2(z + 0.5f, y - 0.45f), new Vector2(z + 0.2f, y - 0.8f), new Vector2(z - 0.55f, y - 0.75f), new Vector2(z - 0.25f, y - 0.4f) }, 0.85f, x, 0.9f);
                    c.Repetir(4, i => c.Cono(Mat.Metal, new Vector3(x - 0.3f + i * 0.2f, y - 0.77f, z - 0.66f), 0.01f, 0.06f, 0.24f, Eje.Z, 6));
                }
            }
            else if (tipo == "cargadora")
            {
                c.Casco(ac, 0f, (zc + 0.05f, ancho * 0.6f, yb + 0.2f, yb + 1.0f, 0.18f), (-0.75f, ancho * 0.66f, yb + 0.2f, yb + 1.15f, 0.12f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0.35f, yb + 1.45f, zc + 0.45f), 0.08f, 0.7f, Eje.Y, 8);
                float z = zf + 0.55f, y = f.Si("elevada") ? 1.9f : 0.08f, wh = ancho * 1.05f;
                c.Perfil(ac, new[] { new Vector2(z, y + 0.85f), new Vector2(z - 0.05f, y + 0.25f), new Vector2(z + 0.2f, y), new Vector2(z + 0.95f, y), new Vector2(z + 0.9f, y + 0.1f), new Vector2(z + 0.28f, y + 0.14f), new Vector2(z + 0.12f, y + 0.35f), new Vector2(z + 0.16f, y + 0.85f) }, wh);
                c.Simetrico(s =>
                {
                    c.Perfil(ac, new[] { new Vector2(z, y + 0.85f), new Vector2(z - 0.05f, y + 0.25f), new Vector2(z + 0.2f, y), new Vector2(z + 0.9f, y), new Vector2(z + 0.2f, y + 0.8f) }, 0.08f, s * wh * 0.5f);
                    var piv = new Vector3(s * ancho * 0.4f, yb + 1.0f, -0.6f);
                    c.Cable(ac, 0.1f, 8, piv, new Vector3(s * ancho * 0.4f, y > 1f ? y + 0.8f : yb + 0.9f, zf * 0.7f), new Vector3(s * ancho * 0.4f, y + 0.35f, z));
                    c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.4f, yb + 0.1f, -0.6f), piv, 0.13f);
                    c.Barra(Mat.Metal, new Vector3(s * ancho * 0.32f, yb + 0.3f, zf * 0.3f), new Vector3(s * ancho * 0.4f, y > 1f ? y + 0.6f : yb + 0.7f, zf * 0.75f), 0.07f);
                });
                c.Repetir(6, i => c.Cono(Mat.Metal, new Vector3((i - 2.5f) * wh * 0.17f, y + 0.04f, z + 1.05f), 0.06f, 0.01f, 0.22f, Eje.Z, 6));
            }
            else if (tipo == "grua")
            {
                var p0 = new Vector3(ancho * 0.15f, yb + 0.7f, 0.6f); var p1 = new Vector3(ancho * 0.15f, yb + 4.8f, zf + 1.9f);
                var lado = new Vector3(0.3f, 0f, 0f); var alto = new Vector3(0f, 0.22f, -0.16f);
                c.Simetrico(s => { c.Barra(ac, p0 + lado * s - alto, p1 + lado * s * 0.4f - alto * 0.4f, 0.055f, 6); c.Barra(ac, p0 + lado * s + alto, p1 + lado * s * 0.4f + alto * 0.4f, 0.055f, 6); });
                for (int i = 0; i < 8; i++)
                {
                    float t = i / 8f, u = (i + 1) / 8f;
                    var a = Vector3.Lerp(p0, p1, t); var b = Vector3.Lerp(p0, p1, u);
                    float ka = 1f - 0.6f * t, kb = 1f - 0.6f * u;
                    c.Simetrico(s => c.Barra(ac, a + lado * s * ka - alto * ka, b + lado * s * kb + alto * kb, 0.03f, 5));
                    c.Barra(ac, a - lado * ka + alto * ka, b + lado * kb + alto * kb, 0.03f, 5);
                }
                var cola = new Vector3(ancho * 0.15f, yb + 2.4f, zc + 0.3f);
                c.Barra(Mat.MetalOscuro, new Vector3(ancho * 0.15f, yb + 0.8f, zc + 0.6f), cola, 0.08f);
                c.Barra(Mat.Negro, cola, p1, 0.025f, 5); c.Barra(Mat.Negro, p0, cola, 0.02f, 5);
                c.Cilindro(Mat.Metal, p1, 0.18f, 0.3f, Eje.X, 10);
                var g = p1 + new Vector3(0f, -2.6f, 0.15f);
                c.Barra(Mat.Negro, p1 + new Vector3(0f, 0f, 0.15f), g, 0.02f, 5);
                c.Caja(Mat.MetalOscuro, g, new Vector3(0.3f, 0.4f, 0.22f), 0.08f);
                c.Cable(Mat.Metal, 0.05f, 6, g + new Vector3(0f, -0.2f, 0f), g + new Vector3(0f, -0.45f, 0f), g + new Vector3(0f, -0.55f, 0.15f), g + new Vector3(0f, -0.4f, 0.24f));
            }
            else if (tipo == "perforadora")
            {
                float z = zf + 0.35f, h = 4.6f;
                c.Simetrico(s => c.Barra(ac, new Vector3(s * 0.28f, 0.25f, z), new Vector3(s * 0.28f, h, z), 0.075f, 8));
                for (int i = 0; i < 8; i++) c.Barra(ac, new Vector3(-0.28f, 0.6f + i * 0.5f, z), new Vector3(0.28f, 1.1f + i * 0.5f, z), 0.035f, 6);
                c.Caja(ac, new Vector3(0f, h + 0.05f, z), new Vector3(0.8f, 0.2f, 0.45f), 0.06f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 2.9f, z + 0.18f), new Vector3(0.6f, 0.55f, 0.4f), 0.08f);
                var g = c.NuevoGrupo("Broca", new Vector3(0f, 1.4f, z + 0.3f), Mov.Giro, Vector3.up, 3f);
                c.En(g, () =>
                {
                    c.Cilindro(Mat.Metal, new Vector3(0f, 1.45f, z + 0.3f), 0.09f, 2.4f, Eje.Y, 8);
                    for (int i = 0; i < 9; i++) c.Cono(Mat.Metal, new Vector3(0f, 0.45f + i * 0.24f, z + 0.3f), 0.1f, 0.24f, 0.08f, Eje.Y, 10);
                    c.Cono(Mat.MetalOscuro, new Vector3(0f, 0.15f, z + 0.3f), 0.01f, 0.19f, 0.3f, Eje.Y, 8);
                });
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * 0.4f, r * 2f, zf - 0.6f), new Vector3(s * 0.28f, 1.6f, z), 0.08f); c.Barra(Mat.Metal, new Vector3(s * 0.3f, yb + 0.4f, 0.1f), new Vector3(s * 0.28f, 3.2f, z), 0.06f); });
                c.Casco(ac, 0f, (zc, ancho * 0.66f, yb + 0.25f, yb + 0.9f, 0.18f), (-1.05f, ancho * 0.7f, yb + 0.25f, yb + 1.2f, 0.12f));
                c.Cilindro(Mat.Metal, new Vector3(0f, yb + 0.7f, 0.55f), 0.34f, ancho * 0.7f, Eje.X, 14);
            }
            else if (tipo == "barreminas")
            {
                float z = zf + 1.15f, y = 0.75f;
                c.Simetrico(s => { c.Barra(ac, new Vector3(s * (ancho * 0.5f + 0.1f), r * 2f, 0f), new Vector3(s * (ancho * 0.5f + 0.1f), y, z), 0.12f); c.Caja(ac, new Vector3(s * (ancho * 0.5f + 0.1f), y, z), new Vector3(0.14f, 0.55f, 0.55f), 0.1f); });
                var g = c.NuevoGrupo("Tambor", new Vector3(0f, y, z), Mov.Giro, Vector3.right, 4f);
                c.En(g, () =>
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y, z), 0.22f, ancho + 0.3f, Eje.X, 10);
                    for (int i = 0; i < 16; i++)
                    {
                        float a = i * 2.4f, x = (i / 15f - 0.5f) * ancho;
                        var d = new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a));
                        var p = new Vector3(x, y, z) + d * 0.66f;
                        c.Barra(Mat.Metal, new Vector3(x, y, z) + d * 0.2f, p, 0.03f, 5);
                        c.Esfera(Mat.Metal, p, 0.1f, 6, 4);
                    }
                });
                c.Caja(ac, new Vector3(0f, yb + 1.0f, zf + 0.1f), new Vector3(ancho * 1.05f, 0.95f, 0.1f), 0.03f, new Vector3(-20f, 0f, 0f));
            }
            // tantos puntos de asiento como declara la ficha
            int asientos = Mathf.Clamp(f.Entero("asientos", 2), 1, 4);
            while (c.Plano.Asientos.Count > asientos) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            for (int n = c.Plano.Asientos.Count; n < asientos; n++) c.Asiento(new Vector3(xk + 0.45f, yk + 0.6f, zk - 0.5f));
            c.Colision(new Vector3(0f, (yb + 0.4f) * 0.5f, 0f), new Vector3(ancho, yb + 0.3f, largo));
            c.Colision(new Vector3(xk, yk + 0.8f, zk), new Vector3(an, 1.7f, lk));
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
