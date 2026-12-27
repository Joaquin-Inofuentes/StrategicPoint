using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Escaleras de incendio y exteriores. Frente +Z; el muro de apoyo (si hay) queda atrás.
    // E: tipo (incendio|caracol|recta|ele|doble_u|gato|torre|imperial|escalinata|colonial), pisos
    [FamiliaMil("escalera_exterior", "urbano_modular")]
    public sealed class Familia_EscaleraExterior : IFamiliaGeo
    {
        const float Piso = 2.8f;

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "incendio"), muro = c.Mat("m1", "ladrillo"), hierro = c.Mat("m2", "acero_oscuro"), losa = c.Mat("m3", "acero");
            int pisos = f.I("pisos", 2);
            float an = f.Ancho, al = f.Alto, fo = f.Fondo;

            void Baranda(Vector3 a, Vector3 b, int n = 4)
            {
                c.Tubo(hierro, new[] { a + Vector3.up * 0.95f, b + Vector3.up * 0.95f }, 0.035f, 6);
                using (c.Detalle())
                    for (int i = 0; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); c.Tubo(hierro, new[] { p + Vector3.down * 0.03f, p + Vector3.up * 0.95f }, 0.022f, 4); }
            }
            // Tramo de chapa: dos zancas y peldaños, de a (abajo) hasta b (arriba).
            void Tramo(Vector3 a, Vector3 b, float ancho, bool barandas = true)
            {
                var plano = new Vector3(b.x - a.x, 0f, b.z - a.z);
                var lado = Vector3.Cross(Vector3.up, plano.normalized) * ancho * 0.5f;
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo(hierro, new[] { a + lado * s, b + lado * s }, 0.06f, 6);
                    if (barandas) Baranda(a + lado * s, b + lado * s, 3);
                }
                int n = Mathf.Clamp(Mathf.RoundToInt((b.y - a.y) / 0.25f), 3, 12);
                float giro = Mathf.Atan2(plano.x, plano.z) * Mathf.Rad2Deg;
                for (int i = 0; i < n; i++)
                    c.Pieza(MallasMil.BiselRedondo(new Vector3(ancho, 0.05f, 0.28f), 0f, 0), losa, Vector3.Lerp(a, b, (i + 0.6f) / n), new Vector3(0f, giro, 0f));
            }

            if (tipo == "incendio")
            {
                float zm = -fo * 0.5f, zc = zm + 0.7f, x = an * 0.5f - 0.45f;
                c.Caja(muro, new Vector3(0f, al * 0.5f, zm - 0.15f), new Vector3(an, al, 0.3f), 0.03f);
                c.Caja(losa, new Vector3(0f, al + 0.08f, zm - 0.15f), new Vector3(an + 0.2f, 0.16f, 0.42f), 0.03f);
                for (int p = 1; p <= pisos; p++)
                {
                    float y = p * Piso, s = p % 2 == 0 ? 1f : -1f;
                    c.Caja(losa, new Vector3(0f, y, zm + 0.6f), new Vector3(an - 0.1f, 0.08f, 1.2f), 0.015f);
                    Baranda(new Vector3(-an * 0.5f + 0.1f, y, zm + 1.17f), new Vector3(an * 0.5f - 0.1f, y, zm + 1.17f), 6);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Baranda(new Vector3(k * (an * 0.5f - 0.1f), y, zm + 0.1f), new Vector3(k * (an * 0.5f - 0.1f), y, zm + 1.17f), 2);
                        c.Tubo(hierro, new[] { new Vector3(k * (an * 0.5f - 0.2f), y - 0.8f, zm - 0.02f), new Vector3(k * (an * 0.5f - 0.2f), y - 0.03f, zm + 1.05f) }, 0.04f, 6);
                    }
                    using (c.Detalle()) c.Caja("vidrio", new Vector3(s * an * 0.18f, y + 1.1f, zm + 0.02f), new Vector3(0.9f, 1.5f, 0.06f), 0.01f);
                    if (p > 1) Tramo(new Vector3(s * -x * 0.7f, y - Piso, zc), new Vector3(s * x * 0.7f, y, zc), 0.6f);
                }
                // Escalera plegable hasta la calle.
                for (int k = -1; k <= 1; k += 2) c.Tubo(hierro, new[] { new Vector3(-x + k * 0.22f, 0f, zm + 1.25f), new Vector3(-x + k * 0.22f, Piso + 0.9f, zm + 1.18f) }, 0.028f, 5);
                for (int i = 1; i < 10; i++) c.Tubo(hierro, new[] { new Vector3(-x - 0.22f, i * 0.28f, zm + 1.245f), new Vector3(-x + 0.22f, i * 0.28f, zm + 1.245f) }, 0.018f, 4);
                c.ColisionCaja(new Vector3(0f, al * 0.5f, zm - 0.15f), new Vector3(an, al, 0.3f));
                c.ColisionCaja(new Vector3(0f, (Piso + al) * 0.5f, zm + 0.6f), new Vector3(an, al - Piso + 0.1f, 1.2f));
            }
            else if (tipo == "caracol")
            {
                float r = an * 0.5f - 0.08f, h = pisos * Piso;
                int n = pisos * 14;
                c.Cilindro(hierro, new Vector3(0f, (h + 1f) * 0.5f, 0f), 0.1f, h + 1f, default, 10);
                c.Cilindro("hormigon", new Vector3(0f, 0.06f, 0f), r, 0.12f, default, 18);
                var pasamanos = new Vector3[n + 1];
                for (int i = 0; i <= n; i++)
                {
                    float a = i * 27f, y = h * i / n;
                    var d = G.Eje(Vector3.up, a) * Vector3.forward;
                    pasamanos[i] = d * r + Vector3.up * (y + 1.05f);
                    if (i == 0) continue;
                    c.Pieza(MallasMil.BiselRedondo(new Vector3(0.36f, 0.06f, r), 0f, 0), losa, d * r * 0.52f + Vector3.up * y, new Vector3(0f, a, 0f));
                    using (c.Detalle()) c.Tubo(hierro, new[] { d * r + Vector3.up * (y - 0.02f), pasamanos[i] }, 0.02f, 4);
                }
                c.Tubo(hierro, pasamanos, 0.035f, 6);
                c.ColisionCapsula(new Vector3(0f, (h + 1f) * 0.5f, 0f), r, h + 1f);
            }
            else if (tipo == "recta")
            {
                float alto = Piso * pisos, largo = fo - 1.4f, z0 = fo * 0.5f;
                int n = Mathf.RoundToInt(alto / 0.2f);
                c.Escalera(muro, new Vector3(0f, 0f, z0 + largo * 0.5f), an, alto, largo, n, new Vector3(0f, 180f, 0f));
                c.Caja(muro, new Vector3(0f, alto * 0.5f, -fo * 0.5f + 0.7f), new Vector3(an, alto, 1.4f), 0.03f);
                c.Caja(losa, new Vector3(0f, alto + 0.04f, -fo * 0.5f + 0.7f), new Vector3(an + 0.12f, 0.1f, 1.45f), 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (an * 0.5f - 0.05f);
                    Baranda(new Vector3(x, 0.15f, z0 - 0.1f), new Vector3(x, alto, z0 - largo), 7);
                    Baranda(new Vector3(x, alto + 0.08f, z0 - largo), new Vector3(x, alto + 0.08f, -fo * 0.5f + 0.05f), 3);
                }
                c.ColisionCaja(new Vector3(0f, alto * 0.5f, -fo * 0.5f + 0.7f), new Vector3(an, alto, 1.4f));
                float ang = Mathf.Atan2(alto, largo) * Mathf.Rad2Deg;
                c.ColisionCaja(new Vector3(0f, alto * 0.5f - 0.2f, z0 - largo * 0.5f), new Vector3(an, 0.3f, Mathf.Sqrt(alto * alto + largo * largo)), new Vector3(ang, 0f, 0f));
            }
            else if (tipo == "ele")
            {
                float h = Piso, x0 = -an * 0.5f + 0.6f, z0 = -fo * 0.5f + 0.6f;
                var des = new Vector3(x0, h * 0.5f, z0);
                c.Caja(losa, des, new Vector3(1.2f, 0.12f, 1.2f), 0.02f);
                c.Caja(losa, new Vector3(an * 0.5f - 0.6f, h, z0), new Vector3(1.2f, 0.12f, 1.2f), 0.02f);
                Tramo(new Vector3(x0, 0f, fo * 0.5f), new Vector3(x0, h * 0.5f, z0 + 0.6f), 1.1f);
                Tramo(new Vector3(x0 + 0.6f, h * 0.5f, z0), new Vector3(an * 0.5f - 1.2f, h, z0), 1.1f);
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2)
                    {
                        c.Tubo(hierro, new[] { des + new Vector3(s * 0.52f, -h * 0.5f, t * 0.52f), des + new Vector3(s * 0.52f, 0f, t * 0.52f) }, 0.06f, 8);
                        c.Tubo(hierro, new[] { new Vector3(an * 0.5f - 0.6f + s * 0.52f, 0f, z0 + t * 0.52f), new Vector3(an * 0.5f - 0.6f + s * 0.52f, h, z0 + t * 0.52f) }, 0.06f, 8);
                    }
                Baranda(new Vector3(x0 - 0.56f, h * 0.5f, z0 - 0.56f), new Vector3(x0 + 0.56f, h * 0.5f, z0 - 0.56f));
                Baranda(new Vector3(x0 - 0.56f, h * 0.5f, z0 - 0.56f), new Vector3(x0 - 0.56f, h * 0.5f, z0 + 0.56f));
                Baranda(new Vector3(an * 0.5f - 1.15f, h, z0 - 0.56f), new Vector3(an * 0.5f - 0.05f, h, z0 - 0.56f));
                Baranda(new Vector3(an * 0.5f - 0.05f, h, z0 - 0.56f), new Vector3(an * 0.5f - 0.05f, h, z0 + 0.56f));
                Baranda(new Vector3(an * 0.5f - 1.15f, h, z0 + 0.56f), new Vector3(an * 0.5f - 0.05f, h, z0 + 0.56f));
                c.ColisionCaja(des, new Vector3(1.2f, 0.12f, 1.2f));
                c.ColisionCaja(new Vector3(an * 0.5f - 0.6f, h, z0), new Vector3(1.2f, 0.12f, 1.2f));
            }
            else if (tipo == "doble_u")
            {
                float x = an * 0.25f, zf = fo * 0.5f, zb = -fo * 0.5f + 1.1f, medio = Piso * 0.5f;
                for (int p = 0; p < pisos; p++)
                {
                    float y = p * Piso;
                    Tramo(new Vector3(-x, y, zf - 1.1f), new Vector3(-x, y + medio, zb), an * 0.4f);
                    c.Caja(losa, new Vector3(0f, y + medio, zb - 0.55f), new Vector3(an, 0.12f, 1.1f), 0.02f);
                    Baranda(new Vector3(-an * 0.48f, y + medio, -fo * 0.5f + 0.05f), new Vector3(an * 0.48f, y + medio, -fo * 0.5f + 0.05f), 4);
                    Tramo(new Vector3(x, y + medio, zb), new Vector3(x, y + Piso, zf - 1.1f), an * 0.4f);
                    c.Caja(losa, new Vector3(0f, y + Piso, zf - 0.55f), new Vector3(an, 0.12f, 1.1f), 0.02f);
                    Baranda(new Vector3(-an * 0.48f, y + Piso, zf - 0.05f), new Vector3(an * 0.48f, y + Piso, zf - 0.05f), 4);
                }
                for (int s = -1; s <= 1; s += 2)
                    foreach (var z in new[] { -fo * 0.5f + 0.1f, zf - 0.1f })
                        c.Caja(hierro, new Vector3(s * (an * 0.5f - 0.06f), (pisos * Piso + 1f) * 0.5f, z), new Vector3(0.12f, pisos * Piso + 1f, 0.12f), 0.02f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * (an * 0.5f - 0.06f), al * 0.5f, 0f), new Vector3(0.14f, al, fo));
                c.ColisionCaja(new Vector3(0f, pisos * Piso, zf - 0.55f), new Vector3(an, 0.12f, 1.1f));
            }
            else if (tipo == "gato")
            {
                float zm = -fo * 0.5f + 0.3f, ze = zm + 0.22f;
                c.Caja(muro, new Vector3(0f, al * 0.5f - 0.5f, zm - 0.15f), new Vector3(an, al - 1f, 0.3f), 0.03f);
                c.Caja("hormigon", new Vector3(0f, al - 0.95f, zm - 0.15f), new Vector3(an + 0.16f, 0.14f, 0.44f), 0.03f);
                for (int s = -1; s <= 1; s += 2) c.Tubo(hierro, new[] { new Vector3(s * 0.26f, 0f, ze), new Vector3(s * 0.26f, al - 0.2f, ze), new Vector3(s * 0.26f, al, ze - 0.2f), new Vector3(s * 0.26f, al - 0.9f, zm - 0.1f) }, 0.035f, 8);
                for (int i = 1; i * 0.3f < al - 0.3f; i++) c.Tubo(hierro, new[] { new Vector3(-0.26f, i * 0.3f, ze), new Vector3(0.26f, i * 0.3f, ze) }, 0.02f, 5);
                int aros = Mathf.RoundToInt((al - 2.4f) / 0.8f);
                for (int i = 0; i <= aros; i++) c.Toro(losa, new Vector3(0f, 2.3f + i * (al - 2.4f) / aros, ze + 0.02f), 0.45f, 0.025f, new Vector3(0f, -90f, 0f), 12, 5, 180f);
                for (int k = 0; k <= 4; k++)
                {
                    var d = G.Eje(Vector3.up, -90f + k * 45f) * Vector3.forward * 0.45f;
                    c.Tubo(losa, new[] { new Vector3(d.x, 2.3f, ze + 0.02f + d.z), new Vector3(d.x, al - 0.1f, ze + 0.02f + d.z) }, 0.018f, 5);
                }
                for (int i = 1; i < al / 1.6f; i++) c.Caja(hierro, new Vector3(0f, i * 1.5f, zm + 0.11f), new Vector3(0.56f, 0.05f, 0.24f), 0.008f);
                c.ColisionCaja(new Vector3(0f, al * 0.5f - 0.5f, zm - 0.15f), new Vector3(an, al - 1f, 0.3f));
                c.ColisionCaja(new Vector3(0f, al * 0.5f, ze + 0.1f), new Vector3(0.9f, al, 0.6f));
            }
            else if (tipo == "torre")
            {
                float h = pisos * Piso, x = an * 0.5f - 0.1f, z = fo * 0.5f - 0.1f;
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2) c.Tubo(hierro, new[] { new Vector3(s * x, 0f, t * z), new Vector3(s * x, h + 2.1f, t * z) }, 0.07f, 8);
                for (int p = 0; p < pisos; p++)
                {
                    float y = p * Piso, s = p % 2 == 0 ? 1f : -1f;
                    Tramo(new Vector3(-s * (x - 0.6f), y, s * z * 0.45f), new Vector3(s * (x - 0.9f), y + Piso, s * z * 0.45f), z * 0.85f, false);
                    c.Caja(losa, new Vector3(s * (x - 0.45f), y + Piso, 0f), new Vector3(0.9f, 0.08f, z * 2f), 0.015f);
                    for (int t = -1; t <= 1; t += 2)
                    {
                        Baranda(new Vector3(-x, y + Piso, t * z), new Vector3(x, y + Piso, t * z), 3);
                        using (c.Detalle()) c.Tubo(hierro, new[] { new Vector3(-x, y, t * z), new Vector3(x, y + Piso, t * z) }, 0.03f, 5);
                    }
                }
                c.Extrusion(muro, new Vector3(0f, h + 2.05f, 0f), new[] { new Vector2(-x - 0.3f, 0f), new Vector2(x + 0.3f, 0f), new Vector2(0f, 0.8f) }, z * 2f + 0.4f);
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * x, (h + 2.1f) * 0.5f, 0f), new Vector3(0.16f, h + 2.1f, fo));
                c.ColisionCaja(new Vector3(0f, h, 0f), new Vector3(an, 0.1f, fo));
            }
            else if (tipo == "imperial")
            {
                float h = Piso, xa = an * 0.5f, zb = -fo * 0.5f;
                c.Caja(muro, new Vector3(0f, h * 0.5f, zb + 0.8f), new Vector3(3f, h, 1.6f), 0.04f);
                c.Caja(losa, new Vector3(0f, h + 0.05f, zb + 0.85f), new Vector3(3.15f, 0.12f, 1.75f), 0.02f);
                c.Caja("madera_oscura", new Vector3(0f, 1f, zb + 1.62f), new Vector3(1.3f, 2f, 0.1f), 0.02f);
                c.Arco(losa, new Vector3(0f, 1.9f, zb + 1.66f), 1.3f, 0.5f, 0.18f, 0.14f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float largo = xa - 1.5f;
                    c.Escalera(muro, new Vector3(s * (1.5f + largo), 0f, zb + 0.8f + largo * 0.5f), 1.5f, h, largo, 14, new Vector3(0f, -90f * s, 0f));
                    foreach (var z in new[] { zb + 1.48f, zb + 0.12f }) Baranda(new Vector3(s * (xa - 0.1f), 0.15f, z), new Vector3(s * 1.5f, h + 0.05f, z), 6);
                    c.Caja(losa, new Vector3(s * (xa + 0.05f), 0.6f, zb + 1.48f), new Vector3(0.28f, 1.2f, 0.28f), 0.05f);
                }
                Baranda(new Vector3(-1.5f, h + 0.1f, zb + 1.66f), new Vector3(1.5f, h + 0.1f, zb + 1.66f), 10);
                c.ColisionCaja(new Vector3(0f, h * 0.5f, zb + 0.8f), new Vector3(3f, h, 1.6f));
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * (xa + 1.5f) * 0.5f, h * 0.25f, zb + 0.8f), new Vector3(xa - 1.5f, h * 0.5f, 1.5f));
            }
            else if (tipo == "escalinata")
            {
                int n = 9;
                float h = al - 1.1f, largo = fo;
                c.Escalera(muro, new Vector3(0f, 0f, largo), an - 1f, h, largo, n, new Vector3(0f, 180f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (an * 0.5f - 0.3f);
                    c.Extrusion(losa, new Vector3(x, 0f, 0f), new[] { new Vector2(-largo * 0.5f, 0f), new Vector2(largo * 0.5f, 0f), new Vector2(largo * 0.5f, h + 0.45f), new Vector2(largo * 0.18f, h + 0.45f), new Vector2(-largo * 0.5f, 0.55f) }, 0.6f, new Vector3(0f, 90f, 0f), 0.04f);
                    c.Cilindro(losa, new Vector3(x, h + 0.55f, -largo * 0.33f), 0.24f, 0.2f, default, 12);
                    c.Esfera(losa, new Vector3(x, h + 0.88f, -largo * 0.33f), Vector3.one * 0.24f, default, 12);
                }
                Baranda(new Vector3(0f, 0.1f, largo * 0.45f), new Vector3(0f, h, -largo * 0.45f), 6);
                c.ColisionCaja(new Vector3(0f, h * 0.5f - 0.2f, 0f), new Vector3(an - 1f, 0.3f, Mathf.Sqrt(h * h + largo * largo)), new Vector3(Mathf.Atan2(h, largo) * Mathf.Rad2Deg, 0f, 0f));
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * (an * 0.5f - 0.3f), h * 0.4f, 0f), new Vector3(0.6f, h * 0.8f, largo));
            }
            else // colonial: balcón de madera techado con escalera lateral
            {
                float h = Piso, zm = -fo * 0.5f, x0 = -an * 0.5f, ancho = an * 0.55f;
                c.Caja(muro, new Vector3(0f, (al - 0.3f) * 0.5f, zm + 0.15f), new Vector3(an, al - 0.3f, 0.3f), 0.03f);
                c.Caja(hierro, new Vector3(an * 0.5f - ancho * 0.5f, h, zm + 1f), new Vector3(ancho, 0.16f, 1.5f), 0.03f);
                for (int i = 0; i < 3; i++)
                {
                    float x = an * 0.5f - 0.1f - i * (ancho - 0.2f) * 0.5f;
                    c.Caja(hierro, new Vector3(x, (h + 2.2f) * 0.5f, zm + 1.65f), new Vector3(0.14f, h + 2.2f, 0.14f), 0.025f);
                }
                Baranda(new Vector3(an * 0.5f - ancho, h, zm + 1.7f), new Vector3(an * 0.5f, h, zm + 1.7f), 10);
                Tramo(new Vector3(x0, 0f, zm + 0.95f), new Vector3(an * 0.5f - ancho, h, zm + 0.95f), 1.1f);
                c.Extrusion(losa, new Vector3(an * 0.5f - ancho * 0.5f, 0f, 0f), new[] { new Vector2(zm, h + 2.6f), new Vector2(zm + 2f, h + 2.1f), new Vector2(zm + 2f, h + 2.24f), new Vector2(zm, h + 2.74f) }, ancho + 0.4f, new Vector3(0f, -90f, 0f), 0.01f);
                c.Caja(hierro, new Vector3(an * 0.5f - ancho * 0.5f, h + 2.15f, zm + 1.65f), new Vector3(ancho, 0.12f, 0.12f), 0.02f);
                c.Caja("madera", new Vector3(an * 0.5f - ancho * 0.5f, h + 1.05f, zm + 0.32f), new Vector3(1f, 2f, 0.08f), 0.02f);
                c.ColisionCaja(new Vector3(0f, (al - 0.3f) * 0.5f, zm + 0.15f), new Vector3(an, al - 0.3f, 0.3f));
                c.ColisionCaja(new Vector3(an * 0.5f - ancho * 0.5f, h, zm + 1f), new Vector3(ancho, 0.16f, 1.5f));
            }
        }
    }
}
