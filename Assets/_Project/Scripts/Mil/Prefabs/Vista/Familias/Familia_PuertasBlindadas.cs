using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Puertas blindadas. E: hoja(batiente|doble|guillotina|rodante|boveda), marco(hormigon|acero|bunker|arco),
    // cierre(volante|barra|teclado|pistones), blindaje(remaches|nervios|mirilla|chevron), remate(ninguno|visera|camara|sirena), defensas(0|1).
    [FamiliaMil("puertas_blindadas", "mecanismos")]
    public sealed class Familia_PuertasBlindadas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string hoja = f.Texto("hoja", "batiente"), marco = f.Texto("marco", "hormigon"), cierre = f.Texto("cierre", "volante");
            string blindaje = f.Texto("blindaje", "remaches"), remate = f.Texto("remate", "ninguno");
            float W = f.Num("ancho", 2f), H = f.Num("alto", 2.5f), a = W * 0.5f, T = 0.5f;
            bool boveda = hoja == "boveda";
            float R = H * 0.5f - 0.08f, cy = R + 0.12f;
            float A = (boveda ? R : a) + (marco == "acero" ? 0.28f : 0.6f);
            float top = H + (marco == "acero" ? 0.28f : 0.55f);
            var muro = marco == "acero" ? Mat.MetalOscuro : Mat.Hormigon;

            // ---- marco
            if (boveda)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    var p = new Vector2[15];
                    p[0] = new Vector2(s * A, 0f); p[1] = new Vector2(0f, 0f);
                    for (int i = 0; i <= 8; i++) { float g = -Mathf.PI * 0.5f + Mathf.PI * i / 8f; p[2 + i] = new Vector2(s * Mathf.Cos(g) * R, cy + Mathf.Sin(g) * R); }
                    p[11] = new Vector2(0f, top);
                    if (marco == "arco") { p[12] = new Vector2(s * A * 0.55f, top + 0.3f); p[13] = new Vector2(s * A * 0.9f, top + 0.05f); p[14] = new Vector2(s * A, top - 0.35f); p[11] = new Vector2(0f, top + 0.42f); }
                    else if (marco == "bunker") { p[0] = new Vector2(s * (A + 0.55f), 0f); p[12] = new Vector2(s * A * 0.4f, top); p[13] = new Vector2(s * A * 0.8f, top); p[14] = new Vector2(s * A, top - 0.2f); }
                    else { p[12] = new Vector2(s * A * 0.4f, top); p[13] = new Vector2(s * A * 0.8f, top); p[14] = new Vector2(s * A, top); }
                    c.Frente(muro, p, T);
                }
                c.Anillo(Mat.Acero, new Vector3(0f, cy, T * 0.5f), R + 0.05f, 0.14f, Eje.Z, 24, 5);
            }
            else if (marco == "acero")
            {
                c.Simetrico(s =>
                {
                    c.Caja(muro, new Vector3(s * (a + 0.14f), top * 0.5f, 0f), new Vector3(0.28f, top, T * 0.7f), 0.04f);
                    c.Frente(Mat.Amarillo, new[] { new Vector2(s * (a + 0.25f), 0f), new Vector2(s * (a + 0.62f), 0f), new Vector2(s * (a + 0.25f), 0.8f) }, 0.14f);
                });
                c.Caja(muro, new Vector3(0f, H + 0.14f, 0f), new Vector3(W + 0.7f, 0.28f, T * 0.8f), 0.05f);
            }
            else
            {
                Vector2[] p;
                if (marco == "bunker") p = new[] { new Vector2(-A - 0.6f, 0f), new Vector2(-a, 0f), new Vector2(-a, H), new Vector2(a, H), new Vector2(a, 0f), new Vector2(A + 0.6f, 0f), new Vector2(A - 0.1f, top + 0.15f), new Vector2(-A + 0.1f, top + 0.15f) };
                else if (marco == "arco") p = new[] { new Vector2(-A, 0f), new Vector2(-a, 0f), new Vector2(-a, H), new Vector2(a, H), new Vector2(a, 0f), new Vector2(A, 0f), new Vector2(A, H), new Vector2(A * 0.82f, H + 0.52f), new Vector2(A * 0.45f, H + 0.86f), new Vector2(0f, H + 0.98f), new Vector2(-A * 0.45f, H + 0.86f), new Vector2(-A * 0.82f, H + 0.52f), new Vector2(-A, H) };
                else p = new[] { new Vector2(-A, 0f), new Vector2(-a, 0f), new Vector2(-a, H), new Vector2(a, H), new Vector2(a, 0f), new Vector2(A, 0f), new Vector2(A, top), new Vector2(-A, top) };
                c.Frente(muro, p, T, 0f, 0.97f);
                c.Caja(Mat.Acero, new Vector3(0f, H + 0.05f, T * 0.5f), new Vector3(W + 0.2f, 0.1f, 0.05f), 0.015f);
                c.Simetrico(s => c.Caja(Mat.Acero, new Vector3(s * (a + 0.05f), H * 0.5f, T * 0.5f), new Vector3(0.1f, H, 0.05f), 0.015f));
            }
            c.Caja(Mat.Negro, new Vector3(0f, 0.02f, 0.05f), new Vector3(boveda ? R * 1.2f : W + 0.1f, 0.04f, T + 0.2f), 0.008f);

            // ---- hojas
            float zh = T * 0.5f + 0.02f;
            if (boveda)
            {
                var piv = new Vector3(-R - 0.08f, cy, zh + 0.08f);
                var g = c.NuevoGrupo("Hoja", piv, Mov.Rota, Vector3.up, -105f);
                c.En(g, () =>
                {
                    c.Revolucion(Mat.Acento, new Vector3(0f, cy, zh), Eje.Z, 24, new Vector2(R, 0f), new Vector2(R, 0.14f), new Vector2(R * 0.86f, 0.24f), new Vector2(R * 0.3f, 0.26f));
                    c.Simetrico(sy => c.Caja(Mat.MetalOscuro, new Vector3(-R * 0.55f - 0.1f, cy + sy * R * 0.5f, zh + 0.27f), new Vector3(R * 0.9f, 0.13f, 0.08f), 0.02f));
                    Blindaje(c, blindaje, -R * 0.55f, R * 0.55f, cy - R * 0.62f, cy + R * 0.62f, zh + 0.26f);
                    Cierre(c, cierre, 0.08f, cy, R * 0.55f, zh + 0.26f);
                });
                c.Simetrico(sy => c.Cilindro(Mat.Acero, new Vector3(-R - 0.1f, cy + sy * R * 0.5f, zh + 0.1f), 0.09f, 0.3f, Eje.Y, 10));
            }
            else if (hoja == "doble")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    var g = c.NuevoGrupo(s < 0 ? "HojaIzq" : "HojaDer", new Vector3(s * a, 0f, zh + 0.06f), Mov.Rota, Vector3.up, s * 100f);
                    float x0 = s < 0 ? -a : 0.012f, x1 = s < 0 ? -0.012f : a; int lado = s;
                    c.En(g, () =>
                    {
                        c.Caja(Mat.Acento, new Vector3((x0 + x1) * 0.5f, H * 0.5f, zh), new Vector3(x1 - x0, H - 0.03f, 0.16f), 0.035f);
                        Blindaje(c, blindaje, x0 + 0.08f, x1 - 0.08f, 0.12f, H - 0.14f, zh + 0.08f);
                        if (lado > 0 || cierre == "volante") Cierre(c, cierre, (x0 + x1) * 0.5f, H * 0.46f, (x1 - x0) * 0.42f, zh + 0.08f);
                        c.Caja(Mat.MetalOscuro, new Vector3(lado < 0 ? x1 - 0.06f : x0 + 0.06f, H * 0.5f, zh + 0.09f), new Vector3(0.08f, H - 0.2f, 0.04f), 0.01f);
                    });
                    c.Repetir(3, i => c.Cilindro(Mat.Acero, new Vector3(lado * (a + 0.02f), 0.35f + i * (H - 0.7f) * 0.5f, zh + 0.09f), 0.06f, 0.26f, Eje.Y, 8));
                }
            }
            else
            {
                Vector3 piv = new Vector3(-a, 0f, zh + 0.08f);
                float z = hoja == "batiente" ? zh : zh + 0.1f;
                var g = hoja == "batiente" ? c.NuevoGrupo("Hoja", piv, Mov.Rota, Vector3.up, -105f)
                    : hoja == "guillotina" ? c.NuevoGrupo("Hoja", piv, Mov.Desliza, Vector3.up, H - 0.25f)
                    : c.NuevoGrupo("Hoja", piv, Mov.Desliza, Vector3.right, W + 0.05f);
                c.En(g, () =>
                {
                    c.Caja(Mat.Acento, new Vector3(0f, H * 0.5f, z), new Vector3(W + (hoja == "batiente" ? -0.03f : 0.14f), H - 0.02f, 0.18f), 0.04f);
                    Blindaje(c, blindaje, -a + 0.1f, a - 0.1f, 0.14f, H - 0.16f, z + 0.09f);
                    Cierre(c, cierre, hoja == "batiente" ? a * 0.4f : 0f, H * 0.47f, a * 0.6f, z + 0.09f);
                    if (hoja == "rodante") c.Simetrico(s => { c.Barra(Mat.Acero, new Vector3(s * a * 0.6f, H, z), new Vector3(s * a * 0.6f, H + 0.2f, z), 0.04f, 6); c.Cilindro(Mat.MetalOscuro, new Vector3(s * a * 0.6f, H + 0.24f, z), 0.13f, 0.1f, Eje.Z, 10); });
                    if (hoja == "guillotina") c.Cilindro(Mat.MetalOscuro, new Vector3(0f, H + 0.05f, z), 0.09f, 0.3f, Eje.X, 8);
                });
                if (hoja == "batiente") c.Repetir(3, i => c.Cilindro(Mat.Acero, new Vector3(-a - 0.02f, 0.35f + i * (H - 0.7f) * 0.5f, zh + 0.1f), 0.07f, 0.3f, Eje.Y, 10));
                if (hoja == "guillotina")
                {
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (a + 0.14f), H * 0.95f, zh + 0.1f), new Vector3(0.14f, H * 1.9f, 0.26f), 0.025f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, H * 1.9f, zh + 0.1f), new Vector3(W + 0.55f, 0.22f, 0.34f), 0.04f);
                    c.Cilindro(Mat.Amarillo, new Vector3(0f, H * 1.9f + 0.16f, zh + 0.1f), 0.17f, 0.4f, Eje.X, 12);
                    c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * 0.15f, H * 1.82f, z), new Vector3(s * 0.15f, H - 0.02f, z), 0.02f, 6));
                }
                if (hoja == "rodante")
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(a * 1.05f, H + 0.41f, zh + 0.1f), new Vector3(W * 2.2f, 0.16f, 0.22f), 0.04f);
                    c.Caja(Mat.MetalOscuro, new Vector3(a * 1.05f, 0.03f, zh + 0.1f), new Vector3(W * 2.2f, 0.06f, 0.24f), 0.015f);
                    c.Caja(Mat.Amarillo, new Vector3(W * 1.6f, (H + 0.4f) * 0.5f, zh + 0.1f), new Vector3(0.24f, H + 0.45f, 0.3f), 0.05f);
                    c.Barra(Mat.MetalOscuro, new Vector3(W * 1.6f, H * 0.7f, zh + 0.1f), new Vector3(W * 1.25f, H + 0.38f, zh + 0.1f), 0.05f, 6);
                }
            }

            // ---- remates
            float yr = marco == "arco" ? (boveda ? top + 0.42f : H + 0.98f) : marco == "bunker" && !boveda ? top + 0.15f : marco == "acero" ? H + 0.28f : top;
            if (boveda && marco == "acero") yr = top;
            if (remate == "visera")
            {
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(0f, yr - 0.02f), new Vector2(0.95f, yr - 0.16f), new Vector2(0.95f, yr - 0.06f), new Vector2(0f, yr + 0.16f) }, W + 0.9f);
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * (a + 0.3f), yr - 0.55f, T * 0.45f), new Vector3(s * (a + 0.3f), yr - 0.1f, 0.85f), 0.035f, 6));
            }
            else if (remate == "camara")
            {
                c.Barra(Mat.MetalOscuro, new Vector3(A * 0.55f, yr - 0.05f, 0f), new Vector3(A * 0.55f, yr + 0.4f, 0f), 0.045f, 8);
                c.Caja(Mat.Blanco, new Vector3(A * 0.55f, yr + 0.47f, 0.12f), new Vector3(0.24f, 0.2f, 0.45f), 0.05f, new Vector3(18f, 0f, 0f));
                c.Cilindro(Mat.Negro, new Vector3(A * 0.55f, yr + 0.39f, 0.37f), 0.07f, 0.08f, Eje.Z, 10);
            }
            else if (remate == "sirena")
            {
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * A * 0.6f, yr + 0.06f, 0f);
                    c.Cilindro(Mat.MetalOscuro, p, 0.16f, 0.14f, Eje.Y, 10);
                    c.Cupula(Mat.LuzAmbar, p + Vector3.up * 0.06f, 0.12f, 0.2f, 10, 3);
                });
                c.Cono(Mat.Rojo, new Vector3(0f, yr + 0.18f, 0.1f), 0.07f, 0.22f, 0.45f, Eje.Z, 12);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yr + 0.05f, 0f), new Vector3(0.16f, 0.2f, 0.16f), 0.02f);
            }
            var luz = new Vector3(boveda ? A - 0.2f : a + 0.2f, H * 0.82f, T * 0.5f + 0.04f);
            c.Caja(Mat.LuzRoja, luz, new Vector3(0.12f, 0.18f, 0.08f), 0.02f);
            var on = c.NuevoGrupo("LuzAbierta", luz, Mov.Muestra);
            c.En(on, () => c.Caja(Mat.LuzVerde, luz + Vector3.forward * 0.015f, new Vector3(0.13f, 0.19f, 0.08f), 0.02f));

            if (f.Si("defensas"))
                c.Simetrico(s =>
                {
                    float x = s * (A + (marco == "bunker" ? 0.95f : 0.4f));
                    c.Caja(Mat.Hormigon, new Vector3(x, 0.14f, 0.55f), new Vector3(0.55f, 0.28f, 0.55f), 0.06f);
                    c.Cilindro(Mat.Amarillo, new Vector3(x, 0.68f, 0.55f), 0.14f, 0.85f, Eje.Y, 10);
                    c.Cilindro(Mat.Negro, new Vector3(x, 0.82f, 0.55f), 0.148f, 0.16f, Eje.Y, 10);
                    c.Cupula(Mat.Negro, new Vector3(x, 1.1f, 0.55f), 0.14f, 0.09f, 10, 2);
                });

            float lado2 = A - (boveda ? R : a);
            c.Simetrico(s => c.Colision(new Vector3(s * ((boveda ? R : a) + lado2 * 0.5f), top * 0.5f, 0f), new Vector3(lado2, top, T)));
            c.Colision(new Vector3(0f, H * 0.5f, zh), new Vector3(boveda ? R * 2f : W, H, 0.2f));
        }

        static void Blindaje(ConstructorDePieza c, string tipo, float x0, float x1, float y0, float y1, float z)
        {
            float w = x1 - x0, h = y1 - y0, mx = (x0 + x1) * 0.5f;
            if (tipo == "remaches")
            {
                c.Repetir(4, i => { float t = i / 3f; c.Cilindro(Mat.Acero, new Vector3(x0 + w * t, y0, z), 0.045f, 0.06f, Eje.Z, 8); c.Cilindro(Mat.Acero, new Vector3(x0 + w * t, y1, z), 0.045f, 0.06f, Eje.Z, 8); });
                c.Repetir(3, i => { float y = y0 + h * (i + 1) / 4f; c.Cilindro(Mat.Acero, new Vector3(x0, y, z), 0.045f, 0.06f, Eje.Z, 8); c.Cilindro(Mat.Acero, new Vector3(x1, y, z), 0.045f, 0.06f, Eje.Z, 8); });
            }
            else if (tipo == "nervios") c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(mx, y0 + h * (0.08f + 0.28f * i), z + 0.025f), new Vector3(w, h * 0.09f, 0.08f), 0.025f));
            else if (tipo == "mirilla")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(mx, y0 + h * 0.8f, z + 0.02f), new Vector3(w * 0.6f, 0.34f, 0.08f), 0.03f);
                c.Caja(Mat.Vidrio, new Vector3(mx, y0 + h * 0.8f, z + 0.05f), new Vector3(w * 0.45f, 0.18f, 0.05f), 0.01f);
                c.Caja(Mat.Acero, new Vector3(mx, y0 + h * 0.08f, z + 0.02f), new Vector3(w, h * 0.16f, 0.06f), 0.02f);
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    float y = y0 + h * (0.04f + i * 0.14f);
                    c.Frente(Mat.Amarillo, new[] { new Vector2(x0, y), new Vector2(mx, y + h * 0.13f), new Vector2(x1, y), new Vector2(x1, y + h * 0.07f), new Vector2(mx, y + h * 0.2f), new Vector2(x0, y + h * 0.07f) }, 0.05f, z + 0.01f);
                }
                c.Caja(Mat.MetalOscuro, new Vector3(mx, y1 - h * 0.1f, z + 0.02f), new Vector3(w, h * 0.16f, 0.07f), 0.02f);
            }
        }

        static void Cierre(ConstructorDePieza c, string tipo, float x, float y, float r, float z)
        {
            r = Mathf.Min(r, 0.55f);
            if (tipo == "volante")
            {
                var p = new Vector3(x, y, z + 0.16f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, y, z + 0.08f), 0.07f, 0.18f, Eje.Z, 8);
                c.Anillo(Mat.Rojo, p, r * 0.6f, 0.065f, Eje.Z, 18, 5);
                c.Repetir(3, i => { float g = i * Mathf.PI / 3f; var d = new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f) * r * 0.6f; c.Barra(Mat.Acero, p - d, p + d, 0.024f, 6); });
            }
            else if (tipo == "barra")
            {
                c.Caja(Mat.Acero, new Vector3(x, y, z + 0.14f), new Vector3(r * 2.2f, 0.16f, 0.09f), 0.03f);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(x + s * r * 0.75f, y, z + 0.09f), new Vector3(0.14f, 0.34f, 0.2f), 0.035f));
                c.Barra(Mat.Rojo, new Vector3(x, y, z + 0.2f), new Vector3(x, y - 0.3f, z + 0.24f), 0.035f, 8);
            }
            else if (tipo == "teclado")
            {
                c.Caja(Mat.Negro, new Vector3(x, y, z + 0.05f), new Vector3(0.34f, 0.46f, 0.12f), 0.035f);
                c.Caja(Mat.LuzCian, new Vector3(x, y + 0.13f, z + 0.115f), new Vector3(0.24f, 0.1f, 0.015f), 0.003f);
                c.Repetir(9, i => c.Caja(Mat.Acero, new Vector3(x + (i % 3 - 1) * 0.085f, y - 0.02f - (i / 3) * 0.075f, z + 0.115f), new Vector3(0.06f, 0.05f, 0.025f)));
            }
            else
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    float yy = y + i * 0.34f;
                    c.Cilindro(Mat.MetalOscuro, new Vector3(x, yy, z + 0.1f), 0.085f, r * 1.3f, Eje.X, 10);
                    c.Cilindro(Mat.Acero, new Vector3(x, yy, z + 0.1f), 0.048f, r * 2.3f, Eje.X, 8);
                    c.Simetrico(s => c.Caja(Mat.Rojo, new Vector3(x + s * r * 1.12f, yy, z + 0.06f), new Vector3(0.13f, 0.22f, 0.18f), 0.03f));
                }
                c.Cable(Mat.Negro, 0.022f, 5, new Vector3(x, y + 0.34f, z + 0.18f), new Vector3(x + r * 0.25f, y, z + 0.22f), new Vector3(x, y - 0.34f, z + 0.18f));
            }
        }
    }
}
