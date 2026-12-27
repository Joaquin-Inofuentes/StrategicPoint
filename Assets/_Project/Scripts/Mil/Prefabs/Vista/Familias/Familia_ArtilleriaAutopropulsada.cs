using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Obus autopropulsado. E: casco(bajo|alto|cuna), montaje(torreta|casamata|abierto|cohetes|mortero), torreta(caja|redonda|facetada), tubos(1|2),
    // boca(freno|lisa|funda), ruedas(4..7), rodaje(alta|plana), faldon, patas, grua, cajones, antena.
    [FamiliaMil("artilleria_autopropulsada", "orugas")]
    public sealed class Familia_ArtilleriaAutopropulsada : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var ac = Mat.Acento;
            float largo = f.Num("largo", 6f), ancho = f.Num("ancho", 2.9f), r = f.Num("rueda", 0.36f);
            string casco = f.Texto("casco", "bajo"), montaje = f.Texto("montaje", "torreta");
            float zc = -largo * 0.5f, zf = largo * 0.5f, wo = 0.55f, xo = ancho * 0.5f - wo * 0.5f, wc = ancho - wo * 2f - 0.04f;
            c.Simetrico(s => Oruga(c, s, xo, zc, zf, r, f.Entero("ruedas", 6), wo, f.Texto("rodaje", "alta"), Mat.Metal));
            float yg = r * 2.55f, y0 = r * 0.9f, yt = yg + (casco == "alto" ? 0.65f : 0.22f);
            // cuba entre orugas y casco sobre los guardabarros
            c.Caja(Mat.MetalOscuro, new Vector3(0f, (y0 + yg) * 0.5f, 0f), new Vector3(wc, yg - y0, largo * 0.86f), 0.05f);
            if (casco == "cuna")
                c.Perfil(ac, new[] { new Vector2(zc, yg - 0.05f), new Vector2(zf - 0.1f, yg - 0.3f), new Vector2(zf + 0.2f, yg - 0.02f), new Vector2(zf - 1.6f, yt + 0.2f), new Vector2(zc, yt + 0.2f) }, ancho * 0.96f, 0f, 0.93f);
            else
                c.Perfil(ac, new[] { new Vector2(zc, yg), new Vector2(zf - 0.25f, yg), new Vector2(zf + 0.05f, yg + 0.14f), new Vector2(zf - 0.7f, yt), new Vector2(zc + 0.08f, yt) }, ancho * 0.96f, 0f, 0.93f);
            float yd = casco == "cuna" ? yt + 0.2f : yt;
            c.Simetrico(s =>
            {
                c.Caja(ac, new Vector3(s * (ancho * 0.5f - 0.24f), yg - 0.02f, 0f), new Vector3(0.52f, 0.07f, largo * 0.98f), 0.02f);
                c.Cilindro(Mat.LuzAmbar, new Vector3(s * ancho * 0.34f, yg + 0.16f, zf - 0.17f), 0.09f, 0.12f, Eje.Z, 8);
                c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.28f, yg + 0.02f, zc - 0.05f), new Vector3(0.3f, 0.22f, 0.14f), 0.04f);
                if (f.Si("faldon")) c.Repetir(4, i => c.Caja(ac, new Vector3(s * (ancho * 0.5f + 0.04f), yg - 0.3f, zc + (i + 0.5f) * largo / 4f), new Vector3(0.06f, 0.55f, largo / 4f - 0.05f), 0.02f));
                if (f.Si("patas"))
                {
                    c.Barra(Mat.Metal, new Vector3(s * wc * 0.4f, yg - 0.15f, zc + 0.15f), new Vector3(s * ancho * 0.48f, 0.2f, zc - 0.95f), 0.1f, 8);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.48f, 0.22f, zc - 1.02f), new Vector3(0.55f, 0.5f, 0.1f), 0.03f, new Vector3(22f, 0f, 0f));
                }
            });
            c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(-ancho * 0.22f, yd + 0.012f, zc + 0.25f + i * 0.14f), new Vector3(0.6f, 0.03f, 0.07f)));
            c.Asiento(new Vector3(-ancho * 0.22f, yd + 0.05f, zf - 1.2f));
            c.Cilindro(Mat.MetalOscuro, new Vector3(-ancho * 0.22f, yd + 0.05f, zf - 1.2f), 0.3f, 0.12f, Eje.Y, 10);

            // armamento
            float zp = montaje == "casamata" ? zf - 1.9f : montaje == "torreta" ? -largo * 0.12f : -largo * 0.18f;
            float elev = f.Num("elevacion", 18f), tubo = f.Num("tubo", 3.6f), cal = f.Num("calibre", 0.12f);
            var pivote = new Vector3(0f, yd, zp);
            float yArma = yd + (montaje == "torreta" ? 0.55f : montaje == "casamata" ? 0.45f : 0.85f);
            float zArma = zp + (montaje == "torreta" ? 0.95f : montaje == "casamata" ? 1.05f : 0.1f);
            var ini = new Vector3(0f, yArma, zArma);
            var (piv, cano) = c.Torreta(pivote, ini);
            var dir = Quaternion.Euler(-elev, 0f, 0f) * Vector3.forward;
            string forma = f.Texto("torreta", "caja");
            if (montaje == "torreta")
            {
                c.Cilindro(Mat.MetalOscuro, pivote + new Vector3(0f, 0.05f, 0f), ancho * 0.36f, 0.16f, Eje.Y, 14);
                c.En(piv, () =>
                {
                    if (forma == "redonda") { c.Cilindro(ac, new Vector3(0f, yd + 0.38f, zp), ancho * 0.42f, 0.55f, Eje.Y, 16); c.Cupula(ac, new Vector3(0f, yd + 0.65f, zp), ancho * 0.42f, 0.42f, 16); c.Caja(ac, new Vector3(0f, yArma, zp + 0.95f), new Vector3(0.7f, 0.55f, 0.6f), 0.14f); }
                    else if (forma == "facetada") c.Perfil(ac, new[] { new Vector2(zp - 1.5f, yd + 0.3f), new Vector2(zp - 0.9f, yd + 0.1f), new Vector2(zp + 0.7f, yd + 0.1f), new Vector2(zp + 1.45f, yArma), new Vector2(zp + 0.45f, yd + 1.05f), new Vector2(zp - 1.5f, yd + 0.95f) }, ancho * 0.84f, 0f, 0.84f);
                    else c.Caja(ac, new Vector3(0f, yd + 0.62f, zp - 0.15f), new Vector3(ancho * 0.9f, 1.0f, 2.3f), 0.14f);
                    float alto = forma == "redonda" ? 1.05f : forma == "facetada" ? 1.02f : 1.12f;
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0.45f, yd + alto, zp - 0.3f), 0.26f, 0.14f, Eje.Y, 10);
                    c.Caja(Mat.Negro, new Vector3(-0.5f, yd + alto + 0.04f, zp + 0.15f), new Vector3(0.24f, 0.16f, 0.18f), 0.03f);
                });
                c.Asiento(new Vector3(0.45f, yd + 1.0f, zp - 0.3f));
            }
            else if (montaje == "casamata")
            {
                c.Perfil(ac, new[] { new Vector2(zc + 0.15f, yd - 0.05f), new Vector2(zf - 0.75f, yd - 0.05f), new Vector2(zf - 1.55f, yd + 1.0f), new Vector2(zc + 0.5f, yd + 1.0f) }, ancho * 0.9f, 0f, 0.9f);
                c.En(piv, () => { c.Cilindro(ac, ini, 0.38f, 0.75f, Eje.X, 12); c.Caja(ac, ini + new Vector3(0f, 0f, 0.3f), new Vector3(0.5f, 0.45f, 0.35f), 0.1f); });
                c.Cilindro(Mat.MetalOscuro, new Vector3(0.55f, yd + 1.05f, zp - 1.0f), 0.3f, 0.14f, Eje.Y, 10);
                c.Asiento(new Vector3(0.55f, yd + 1.05f, zp - 1.0f));
            }
            else
            {
                // plataforma abierta: borde bajo y pedestal
                c.Simetrico(s => c.Caja(ac, new Vector3(s * ancho * 0.45f, yd + 0.22f, zc + largo * 0.3f), new Vector3(0.08f, 0.45f, largo * 0.55f), 0.025f));
                c.Caja(ac, new Vector3(0f, yd + 0.22f, zc + 0.08f), new Vector3(ancho * 0.9f, 0.45f, 0.08f), 0.025f);
                c.Cono(Mat.Metal, new Vector3(0f, yd + 0.3f, zp), 0.55f, 0.32f, 0.6f, Eje.Y, 12);
                c.En(piv, () =>
                {
                    c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(s * 0.34f, yd + 0.72f, zp), new Vector3(0.1f, 0.55f, 0.5f), 0.03f));
                    if (montaje == "abierto")
                        c.Simetrico(s => { c.Caja(ac, new Vector3(s * 0.66f, yArma + 0.2f, zp + 0.45f), new Vector3(0.75f, 1.1f, 0.09f), 0.03f, new Vector3(-12f, s * 14f, 0f)); c.Cilindro(Mat.Metal, new Vector3(s * 0.45f, yArma - 0.1f, zp - 0.1f), 0.14f, 0.08f, Eje.X, 10); });
                });
                c.Asiento(new Vector3(0.7f, yd + 0.1f, zp - 0.6f));
            }
            int tubos = f.Entero("tubos", 1);
            string boca = f.Texto("boca", "freno");
            if (montaje == "cohetes")
            {
                int filas = f.Entero("filas", 3), cols = f.Entero("columnas", 4); float paso = 0.34f;
                var q = new Vector3(-elev, 0f, 0f); var rot = Quaternion.Euler(-elev, 0f, 0f);
                var centro = new Vector3(0f, yArma + 0.3f, zp + 0.1f);
                c.En(cano, () =>
                {
                    for (int i = 0; i < cols; i++)
                        for (int j = 0; j < filas; j++)
                        {
                            var o = centro + rot * new Vector3((i - (cols - 1) * 0.5f) * paso, (j - (filas - 1) * 0.5f) * paso, 0f);
                            if (boca == "funda") c.Caja(Mat.Metal, o, new Vector3(paso * 0.94f, paso * 0.94f, tubo), 0.03f, q);
                            else c.Barra(Mat.Metal, o - dir * tubo * 0.5f, o + dir * tubo * 0.5f, paso * 0.45f, 8);
                            c.Barra(Mat.Negro, o + dir * (tubo * 0.5f - 0.02f), o + dir * (tubo * 0.5f + 0.02f), paso * 0.32f, 8);
                        }
                    c.Simetrico(s => c.Caja(ac, centro + rot * new Vector3(s * (cols * paso * 0.5f + 0.05f), 0f, 0f), new Vector3(0.1f, filas * paso + 0.12f, tubo * 0.45f), 0.03f, q));
                });
                c.Boca(centro + dir * (tubo * 0.5f + 0.1f));
            }
            else
            {
                if (montaje == "mortero") { cal = Mathf.Max(cal, 0.24f); }
                c.En(cano, () =>
                {
                    for (int k = 0; k < tubos; k++)
                    {
                        var o = ini + new Vector3(tubos == 1 ? 0f : (k - 0.5f) * 0.5f, 0f, 0f);
                        var fin = o + dir * tubo;
                        c.Barra(Mat.Metal, o - dir * (montaje == "torreta" || montaje == "casamata" ? 0.1f : 0.7f), o + dir * tubo * 0.38f, cal * 1.45f, 10);
                        c.Barra(Mat.MetalOscuro, o + dir * tubo * 0.3f, fin, cal, 10);
                        if (boca == "freno") { c.Barra(Mat.MetalOscuro, fin - dir * 0.05f, fin + dir * 0.4f, cal * 1.7f, 8); c.Barra(Mat.Negro, fin + dir * 0.1f, fin + dir * 0.2f, cal * 1.85f, 8); }
                        else if (boca == "funda") c.Barra(ac, o + dir * tubo * 0.5f, o + dir * tubo * 0.72f, cal * 1.7f, 10);
                        else { c.Barra(Mat.Metal, fin - dir * 0.16f, fin, cal * 1.3f, 10); c.Barra(Mat.Negro, fin, fin + dir * 0.02f, cal * 0.75f, 8); }
                    }
                });
                c.Boca(ini + dir * (tubo + 0.4f));
                // cilindros de retroceso
                if (montaje != "torreta") c.En(piv, () => c.Simetrico(s => c.Barra(Mat.Metal, ini + new Vector3(s * cal * 1.6f, -cal * 1.6f, -0.3f), ini + new Vector3(s * cal * 1.6f, -cal * 1.6f, -0.3f) + dir * 1.3f, cal * 0.55f, 8)));
            }
            // accesorios
            if (f.Si("grua"))
            {
                var p0 = new Vector3(ancho * 0.36f, yd, zc + 0.45f); var p1 = p0 + new Vector3(0f, 1.9f, 0f); var p2 = p1 + new Vector3(0.1f, 0.25f, -1.3f);
                c.Barra(ac, p0, p1, 0.09f); c.Barra(ac, p1, p2, 0.075f); c.Barra(ac, p0 + new Vector3(0f, 0.7f, 0f), (p1 + p2) * 0.5f, 0.05f);
                c.Barra(Mat.Negro, p2, p2 + new Vector3(0f, -0.9f, 0f), 0.015f, 6);
                c.Cilindro(Mat.Metal, p2 + new Vector3(0f, -1.1f, 0f), 0.13f, 0.5f, Eje.Y, 10);
            }
            if (f.Si("cajones"))
                c.Repetir(montaje == "torreta" || montaje == "casamata" ? 3 : 6, i =>
                {
                    bool fuera = montaje == "torreta" || montaje == "casamata";
                    var p = fuera ? new Vector3((i - 1) * 0.62f, yg + 0.1f, zc - 0.2f) : new Vector3((i % 2 == 0 ? -1f : 1f) * ancho * 0.31f, yd + 0.14f + (i / 4) * 0.27f, zc + 0.35f + ((i / 2) % 2) * 0.6f);
                    c.Caja(Mat.Madera, p, new Vector3(0.55f, 0.26f, 0.46f), 0.03f);
                    c.Caja(Mat.Metal, p + new Vector3(0f, 0f, -0.235f), new Vector3(0.4f, 0.08f, 0.02f));
                });
            if (f.Si("antena")) c.Barra(Mat.Negro, new Vector3(-ancho * 0.4f, yd, zc + 0.2f), new Vector3(-ancho * 0.43f, yd + 2.3f, zc - 0.1f), 0.022f, 6);
            // tantos puntos de asiento como declara la ficha
            int asientos = Mathf.Clamp(f.Entero("asientos", 2), 1, 4);
            while (c.Plano.Asientos.Count > asientos) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            for (int n = c.Plano.Asientos.Count; n < asientos; n++) c.Asiento(new Vector3((n % 2 == 0 ? -0.6f : 0.6f), yd + 0.1f, zc + 0.5f));
            c.Colision(new Vector3(0f, (yd + 0.2f) * 0.5f, 0f), new Vector3(ancho, yd - 0.2f, largo));
            c.Colision(new Vector3(0f, yd + 0.55f, zp), new Vector3(ancho * 0.85f, 1.1f, largo * 0.45f));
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
