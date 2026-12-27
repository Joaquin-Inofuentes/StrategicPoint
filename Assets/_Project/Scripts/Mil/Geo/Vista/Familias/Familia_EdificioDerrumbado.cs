using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Esqueletos de edificios. E: tipo (esqueleto|torre|fachada|esquina|panqueque|cizalla|galpon|nucleo|casa|puente), pisos, vanos
    [FamiliaMil("edificio_derrumbado", "ruinas")]
    public sealed class Familia_EdificioDerrumbado : IFamiliaGeo
    {
        ConstructorGeo c;
        System.Random r;
        string horm, oscuro, muro, hierro;

        public void Armar(FichaGeo f, ConstructorGeo con, int lod)
        {
            c = con; r = c.Azar(3);
            horm = c.Mat("m1", "hormigon"); muro = c.Mat("m2", "ladrillo"); oscuro = "hormigon_oscuro"; hierro = "oxido";
            string tipo = f.S("tipo", "esqueleto");
            int pisos = f.I("pisos", 3), vanos = f.I("vanos", 3);
            float w = f.Ancho, h = f.Alto, d = f.Fondo, x0 = -w * 0.5f, z0 = -d * 0.5f, hp = h / Mathf.Max(1, pisos);

            if (tipo == "esqueleto")
            {
                float paso = w / vanos;
                for (int i = 0; i <= vanos; i++)
                    for (int k = 0; k < 2; k++)
                    {
                        float alto = h * Mathf.Clamp01(1.05f - 0.55f * i / vanos - k * 0.05f + r.Azar(-0.08f, 0.05f));
                        Columna(x0 + i * paso, k == 0 ? z0 + 0.2f : -z0 - 0.2f, 0f, alto, 0.38f);
                    }
                for (int p = 1; p < pisos; p++)
                {
                    float largo = w * (1f - (float)(p - 1) / pisos * 0.8f);
                    Losa(x0, x0 + largo, z0, -z0, p * hp, 0.22f);
                    if (p == 1) Pano(x0 + 0.2f, x0 + paso - 0.2f, 0f, hp, z0 + 0.2f, 1);
                }
                Caida(new Vector3(w * 0.22f, hp * 0.45f, 0f), new Vector3(w * 0.36f, 0.2f, d * 0.8f), new Vector3(0f, 0f, -32f));
                Escombros(Vector3.zero, w * 0.5f, d * 0.55f, 12, 0.5f);
            }
            else if (tipo == "torre")
            {
                for (int i = -1; i <= 1; i += 2)
                    for (int k = -1; k <= 1; k += 2)
                        Columna(i * (w * 0.5f - 0.2f), k * (d * 0.5f - 0.2f), 0f, h * (i + k > 0 ? 0.72f : i + k < 0 ? 1f : 0.88f), 0.4f);
                for (int p = 1; p < pisos; p++)
                {
                    bool alto = p > pisos - 3;
                    Losa(x0, alto ? w * 0.08f : -x0, z0, -z0, p * hp, 0.2f);
                    Pano(x0 + 0.2f, x0 + w * 0.45f, (p - 1) * hp, p * hp - 0.1f, z0 + 0.15f, p % 2);
                }
                Pano(x0 + 0.2f, -x0 - 0.2f, 0f, hp * 0.9f, -z0 - 0.15f, 1);
                Escombros(new Vector3(w * 0.4f, 0f, d * 0.3f), w * 0.45f, d * 0.4f, 10, 0.55f);
            }
            else if (tipo == "fachada")
            {
                float paso = w / vanos;
                for (int i = 0; i <= vanos; i++)
                {
                    float alto = h * (i % 2 == 0 ? 1f : 0.82f) * (i == vanos ? 0.6f : 1f);
                    c.Caja(muro, new Vector3(x0 + i * paso, alto * 0.5f, 0f), new Vector3(paso * 0.34f, alto, 0.45f), 0.04f);
                    Varillas(new Vector3(x0 + i * paso, alto, 0f), 2, 0.5f);
                }
                for (int p = 0; p < pisos; p++)
                    for (int i = 0; i < vanos; i++)
                    {
                        if (p == pisos - 1 && i % 2 == 1) continue;
                        float cx = x0 + (i + 0.5f) * paso;
                        c.Caja(muro, new Vector3(cx, p * hp + 0.4f, 0f), new Vector3(paso * 0.72f, 0.8f, 0.4f), 0.03f);
                        if (i < vanos - 1 || p < pisos - 2) c.Caja(horm, new Vector3(cx, p * hp + 0.83f, 0.06f), new Vector3(paso * 0.72f, 0.12f, 0.58f), 0.02f);
                    }
                // contrafuertes: restos de losas detras
                for (int p = 1; p < pisos; p++) Losa(x0, x0 + w * (0.55f - 0.12f * p), -d * 0.5f, -0.1f, p * hp, 0.18f);
                Columna(x0 + 0.2f, -d * 0.5f + 0.2f, 0f, hp * (pisos - 1) + 0.2f, 0.36f);
                Escombros(new Vector3(0f, 0f, 0.3f), w * 0.5f, d * 0.4f, 12, 0.45f);
            }
            else if (tipo == "esquina")
            {
                int n = vanos * 2;
                for (int lado = 0; lado < 2; lado++)
                {
                    float largo = lado == 0 ? w : d, paso = largo / n;
                    for (int i = 0; i < n; i++)
                    {
                        float alto = h * Mathf.Clamp(1f - 0.8f * i / n + r.Azar(-0.08f, 0.04f), 0.15f, 1f);
                        var p = lado == 0 ? new Vector3(x0 + (i + 0.5f) * paso, 0f, z0) : new Vector3(x0, 0f, z0 + (i + 0.5f) * paso);
                        var t = lado == 0 ? new Vector3(paso * 1.02f, 0f, 0.42f) : new Vector3(0.42f, 0f, paso * 1.02f);
                        if (i % 2 == 0) c.Caja(muro, p + Vector3.up * alto * 0.5f, t + Vector3.up * alto, 0.03f);
                        else
                            for (int q = 0; q < pisos; q++)
                                if (q * hp + 0.9f < alto) c.Caja(muro, p + Vector3.up * (q * hp + 0.45f), t + Vector3.up * 0.9f, 0.03f);
                        if (i % 2 == 1 && alto > hp) c.Caja(horm, p + Vector3.up * (hp - 0.1f), t + Vector3.up * 0.22f, 0.02f);
                    }
                }
                Columna(x0, z0, 0f, h * 1.06f, 0.55f);
                Losa(x0, x0 + w * 0.45f, z0, z0 + d * 0.5f, hp, 0.2f);
                Escombros(new Vector3(-w * 0.1f, 0f, 0f), w * 0.4f, d * 0.4f, 13, 0.5f);
            }
            else if (tipo == "panqueque")
            {
                for (int i = -1; i <= 1; i++) { Columna(i * w * 0.34f, z0 + d * 0.22f, 0f, h * (0.95f - 0.2f * i), 0.4f); Columna(i * w * 0.34f, -z0 - d * 0.22f, 0f, h * (0.55f + 0.1f * i), 0.4f); }
                for (int p = 0; p < pisos; p++)
                {
                    float y = 0.35f + p * h * 0.62f / pisos;
                    using (c.Grupo(new Vector3(r.Azar(-0.6f, 0.6f), y, r.Azar(-0.4f, 0.4f)), new Vector3(r.Azar(-7f, 7f), r.Azar(-12f, 12f), r.Azar(-9f, 9f))))
                    {
                        Losa(x0 * 0.95f, -x0 * (0.95f - 0.08f * p), z0, -z0, 0f, 0.28f);
                        c.Caja(oscuro, new Vector3(x0 * 0.5f, -0.25f, 0f), new Vector3(0.7f, 0.35f, d * 0.6f), 0.05f);
                    }
                    c.Caja(oscuro, new Vector3(w * 0.12f, y - h * 0.31f / pisos, 0f), new Vector3(0.6f, h * 0.62f / pisos, 0.6f), 0.06f);
                }
                Escombros(Vector3.zero, w * 0.55f, d * 0.58f, 14, 0.5f);
            }
            else if (tipo == "cizalla")
            {
                for (int i = 0; i < 2; i++)
                    for (int k = 0; k < 2; k++)
                    {
                        Columna(x0 + 0.2f + i * w * 0.34f, k == 0 ? z0 + 0.2f : -z0 - 0.2f, 0f, h * (1f - 0.12f * i), 0.42f);
                    }
                for (int p = 1; p <= pisos; p++)
                {
                    float y = p * hp - 0.15f;
                    Losa(x0, x0 + w * 0.42f, z0, -z0, y, 0.22f);
                    if (p < pisos)
                    {
                        float caer = Mathf.Min(y * 0.9f, w * 0.5f);
                        float largo = Mathf.Sqrt(caer * caer + w * w * 0.2f), ang = Mathf.Atan2(caer, w * 0.447f) * Mathf.Rad2Deg;
                        Caida(new Vector3(x0 + w * 0.4f + w * 0.223f, y - caer * 0.5f, p * 0.15f - 0.2f), new Vector3(largo, 0.18f, d * (0.95f - 0.1f * p)), new Vector3(0f, 0f, -ang));
                    }
                    Pano(x0 + 0.3f, x0 + w * 0.3f, (p - 1) * hp, p * hp - 0.25f, z0 + 0.15f, p % 2);
                }
                Escombros(new Vector3(w * 0.25f, 0f, 0f), w * 0.35f, d * 0.55f, 14, 0.6f);
            }
            else if (tipo == "galpon")
            {
                float alero = h * 0.65f, paso = d / vanos;
                for (int k = 0; k <= vanos; k++)
                {
                    float z = z0 + k * paso;
                    for (int s = -1; s <= 1; s += 2) c.Caja(hierro, new Vector3(s * w * 0.5f, alero * 0.5f, z), new Vector3(0.22f, alero, 0.26f), 0.02f);
                    if (k == vanos - 1) c.Tubo(hierro, new[] { new Vector3(x0, alero, z), new Vector3(x0 * 0.45f, h * 0.55f, z), new Vector3(x0 * 0.1f, 0.15f, z + 0.3f) }, 0.11f, 6);
                    else
                    {
                        c.Tubo(hierro, new[] { new Vector3(x0, alero, z), new Vector3(0f, h, z), new Vector3(-x0, alero, z) }, 0.11f, 6);
                        c.Tubo(hierro, new[] { new Vector3(x0, alero, z), new Vector3(-x0, alero, z) }, 0.07f, 6);
                        c.Tubo(hierro, new[] { new Vector3(0f, alero, z), new Vector3(0f, h, z) }, 0.05f, 5);
                    }
                }
                c.Tubo(hierro, new[] { new Vector3(x0, alero, z0), new Vector3(x0, alero, -z0) }, 0.08f, 6);
                c.Tubo(hierro, new[] { new Vector3(-x0, alero, z0), new Vector3(-x0, alero, -z0) }, 0.08f, 6);
                c.Tubo(hierro, new[] { new Vector3(0f, h, z0), new Vector3(0f, h, z0 + paso * (vanos - 2)) }, 0.08f, 6);
                float a = Mathf.Atan2(h - alero, w * 0.5f) * Mathf.Rad2Deg;
                for (int k = 0; k < vanos - 1; k++)
                    c.Caja(hierro, new Vector3(-w * 0.25f, (h + alero) * 0.5f + 0.1f, z0 + (k + 0.5f) * paso), new Vector3(w * 0.56f, 0.06f, paso * 0.94f), 0.01f, new Vector3(0f, 0f, a));
                Caida(new Vector3(w * 0.22f, alero * 0.36f, 0f), new Vector3(w * 0.55f, 0.07f, paso * 1.4f), new Vector3(8f, 12f, -28f));
                for (int k = 0; k < vanos; k++) c.Caja(muro, new Vector3(x0, 0.7f + (k % 2) * 0.35f, z0 + (k + 0.5f) * paso), new Vector3(0.3f, 1.4f + (k % 2) * 0.7f, paso), 0.03f);
                Escombros(new Vector3(w * 0.2f, 0f, 0f), w * 0.3f, d * 0.4f, 10, 0.4f);
            }
            else if (tipo == "nucleo")
            {
                float n = w * 0.3f;
                c.Caja(horm, new Vector3(-n * 0.5f, h * 0.5f, 0f), new Vector3(0.35f, h, n), 0.04f);
                c.Caja(horm, new Vector3(n * 0.5f, h * 0.44f, 0f), new Vector3(0.35f, h * 0.88f, n), 0.04f);
                c.Caja(horm, new Vector3(0f, h * 0.47f, -n * 0.5f), new Vector3(n, h * 0.94f, 0.35f), 0.04f);
                for (int p = 0; p < pisos; p++) c.Caja(oscuro, new Vector3(0f, p * hp + hp * 0.82f, n * 0.5f - 0.15f), new Vector3(n, hp * 0.3f, 0.3f), 0.03f);
                Varillas(new Vector3(-n * 0.5f, h, 0f), 5, 1f);
                Varillas(new Vector3(n * 0.5f, h * 0.88f, 0f), 4, 0.8f);
                for (int p = 1; p < pisos; p++)
                {
                    float y = p * hp;
                    if (p % 2 == 1) Losa(n * 0.5f, n * 0.5f + w * 0.35f * (1f - 0.1f * p), z0, -z0 * 0.6f, y, 0.22f);
                    else Losa(x0 * (1f - 0.08f * p), -n * 0.5f, z0 * 0.6f, -z0, y, 0.22f);
                }
                Escombros(Vector3.zero, w * 0.45f, d * 0.45f, 14, 0.65f);
            }
            else if (tipo == "casa")
            {
                float alero = h * 0.62f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.18f), alt = s < 0 ? h : alero * 1.05f;
                    var perfil = s < 0
                        ? new[] { new Vector2(z0, 0f), new Vector2(-z0, 0f), new Vector2(-z0, alero), new Vector2(0f, h), new Vector2(z0, alero) }
                        : new[] { new Vector2(z0, 0f), new Vector2(-z0, 0f), new Vector2(-z0, alt * 0.45f), new Vector2(d * 0.12f, alt * 0.6f), new Vector2(0f, alt * 0.9f), new Vector2(z0, alt) };
                    c.Extrusion(muro, new Vector3(x, 0f, 0f), perfil, 0.36f, new Vector3(0f, -90f, 0f));
                }
                for (int i = 0; i < vanos * 2 - 1; i++)
                {
                    float paso = (w - 0.7f) / (vanos * 2 - 1), x = x0 + 0.35f + (i + 0.5f) * paso;
                    float alt = i % 2 == 0 ? alero * 0.78f : 0.9f;
                    c.Caja(muro, new Vector3(x, alt * 0.5f, z0 + 0.18f), new Vector3(paso * 1.02f, alt, 0.34f), 0.03f);
                    if (i % 2 == 1 && i < vanos) c.Caja(horm, new Vector3(x, alero * 0.74f, z0 + 0.18f), new Vector3(paso * 1.3f, 0.18f, 0.38f), 0.02f);
                }
                c.Tubo("madera_oscura", new[] { new Vector3(x0 + 0.2f, h - 0.1f, 0f), new Vector3(w * 0.1f, h * 0.7f, 0f), new Vector3(w * 0.3f, 0.2f, 0.2f) }, 0.11f, 7);
                for (int i = 0; i < 5; i++)
                {
                    float x = x0 + 0.5f + i * w * 0.11f, y = h - 0.15f - i * h * 0.05f;
                    c.Tubo("madera_oscura", new[] { new Vector3(x, y, 0f), new Vector3(x, alero - i * 0.06f, z0 + 0.1f) }, 0.07f, 6);
                    if (i < 3) c.Tubo("madera_oscura", new[] { new Vector3(x, y, 0f), new Vector3(x + 0.1f, i == 0 ? alero : 0.25f, -z0 - 0.3f) }, 0.07f, 6);
                }
                Escombros(new Vector3(w * 0.1f, 0f, d * 0.2f), w * 0.4f, d * 0.35f, 12, 0.5f);
            }
            else // puente: dos alas unidas por una losa hundida
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float alto = s < 0 ? h : h * 0.7f, xa = s * w * 0.5f, xb = s * w * 0.24f;
                    for (int k = -1; k <= 1; k += 2) { Columna(xa - s * 0.2f, k * (d * 0.5f - 0.2f), 0f, alto, 0.4f); Columna(xb, k * (d * 0.5f - 0.2f), 0f, alto * 0.85f, 0.4f); }
                    for (float y = hp; y < alto * 0.95f; y += hp) Losa(Mathf.Min(xa, xb), Mathf.Max(xa, xb), z0, -z0, y, 0.22f);
                    Pano(Mathf.Min(xa, xb) + 0.2f, Mathf.Max(xa, xb) - 0.2f, 0f, hp - 0.1f, z0 + 0.15f, s < 0 ? 0 : 1);
                }
                Caida(new Vector3(-w * 0.13f, hp * 0.75f, 0f), new Vector3(w * 0.27f, 0.22f, d * 0.85f), new Vector3(0f, 0f, -28f));
                Caida(new Vector3(w * 0.13f, hp * 0.75f, 0f), new Vector3(w * 0.27f, 0.22f, d * 0.85f), new Vector3(0f, 0f, 28f));
                Escombros(Vector3.zero, w * 0.22f, d * 0.5f, 10, 0.5f);
            }

            if (tipo == "galpon" || tipo == "casa" || tipo == "esquina" || tipo == "fachada")
                c.ColisionCaja(new Vector3(x0 + 0.2f, h * 0.35f, 0f), new Vector3(0.45f, h * 0.7f, tipo == "fachada" ? 0.5f : d));
            if (tipo == "galpon") c.ColisionCaja(new Vector3(-x0, h * 0.3f, 0f), new Vector3(0.3f, h * 0.6f, d));
            else if (tipo == "casa") c.ColisionCaja(new Vector3(-x0 - 0.2f, h * 0.25f, 0f), new Vector3(0.45f, h * 0.5f, d));
            else if (tipo == "esquina") c.ColisionCaja(new Vector3(0f, h * 0.3f, z0), new Vector3(w, h * 0.6f, 0.45f));
            else if (tipo == "fachada") c.ColisionCaja(new Vector3(0f, h * 0.4f, 0f), new Vector3(w, h * 0.8f, 0.5f));
        }

        void Columna(float x, float z, float y, float alto, float lado)
        {
            c.Caja(oscuro, new Vector3(x, y + alto * 0.5f, z), new Vector3(lado, alto, lado), 0.04f);
            Varillas(new Vector3(x, y + alto, z), 2, 0.6f);
        }

        void Varillas(Vector3 p, int n, float largo)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    var a = p + new Vector3(r.Azar(-0.13f, 0.13f), -0.08f, r.Azar(-0.13f, 0.13f));
                    var b = a + new Vector3(r.Azar(-0.1f, 0.1f), largo * r.Azar(0.4f, 0.7f), r.Azar(-0.1f, 0.1f));
                    c.Tubo(hierro, new[] { a, b, b + new Vector3(r.Azar(-0.35f, 0.35f), largo * 0.2f, r.Azar(-0.3f, 0.3f)) }, 0.022f, 4);
                }
        }

        // losa horizontal (cara superior en y) con el borde +X quebrado
        void Losa(float xa, float xb, float za, float zb, float y, float esp, bool hierros = true)
        {
            float m = (za + zb) * 0.5f, l = zb - za, j = Mathf.Min(0.7f, (xb - xa) * 0.25f);
            var p = new[] { new Vector2(xa, za), new Vector2(xb - j * r.Azar(0f, 1f), za), new Vector2(xb, za + l * 0.22f), new Vector2(xb - j, za + l * 0.4f),
                new Vector2(xb - j * 0.2f, m + l * 0.08f), new Vector2(xb - j * 1.2f, za + l * 0.75f), new Vector2(xb - j * 0.3f, zb), new Vector2(xa, zb) };
            c.Extrusion(horm, new Vector3(0f, y - esp * 0.5f, 0f), p, esp, new Vector3(90f, 0f, 0f));
            if (hierros)
            using (c.Detalle())
                for (int i = 0; i < 3; i++)
                {
                    var a = new Vector3(xb - j * 1.3f, y - esp * 0.5f, za + l * (0.2f + 0.3f * i));
                    c.Tubo(hierro, new[] { a, a + new Vector3(j * 1.5f, 0f, r.Azar(-0.1f, 0.1f)), a + new Vector3(j * 1.8f, -r.Azar(0.2f, 0.6f), r.Azar(-0.2f, 0.2f)) }, 0.02f, 4);
                }
        }

        void Caida(Vector3 centro, Vector3 tam, Vector3 giro)
        {
            using (c.Grupo(centro, giro)) Losa(-tam.x * 0.5f, tam.x * 0.5f, -tam.z * 0.5f, tam.z * 0.5f, tam.y * 0.5f, tam.y, false);
        }

        // paño de relleno con ventana (hueco) y borde superior roto
        void Pano(float xa, float xb, float ya, float yb, float z, int variante)
        {
            float w = xb - xa, h = yb - ya;
            c.Caja(muro, new Vector3((xa + xb) * 0.5f, ya + h * 0.16f, z), new Vector3(w, h * 0.32f, 0.22f), 0.02f);
            c.Caja(muro, new Vector3(xa + w * 0.14f, ya + h * 0.6f, z), new Vector3(w * 0.28f, h * 0.6f, 0.22f), 0.02f);
            float alto = variante == 0 ? h * 0.7f : h * 0.3f;
            c.Caja(muro, new Vector3(xb - w * 0.14f, ya + h * 0.3f + alto * 0.5f, z), new Vector3(w * 0.28f, alto, 0.22f), 0.02f);
            if (variante == 0) c.Caja(muro, new Vector3((xa + xb) * 0.5f, ya + h * 0.91f, z), new Vector3(w, h * 0.18f, 0.22f), 0.02f);
        }

        void Escombros(Vector3 centro, float rx, float rz, int n, float tam)
        {
            c.Roca(oscuro, centro + new Vector3(0f, tam * 0.25f, 0f), new Vector3(rx * 0.55f, tam * 0.9f, rz * 0.55f), 5, 0.35f, default, 0.6f, 1);
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    float a = r.Azar(0f, 360f), k = Mathf.Sqrt(r.Azar(0.05f, 1f));
                    var p = centro + Vector3.Scale(G.Eje(Vector3.up, a) * Vector3.forward, new Vector3(rx, 0f, rz)) * k;
                    float s = tam * r.Azar(0.4f, 1f);
                    p.y = s * 0.25f + Mathf.Max(0f, 0.55f - k) * tam * 0.8f;
                    c.Caja(i % 3 == 0 ? muro : i % 3 == 1 ? horm : oscuro, p, new Vector3(s, s * 0.55f, s * 0.75f), 0.04f, new Vector3(r.Azar(-20f, 20f), r.Azar(0f, 180f), r.Azar(-20f, 20f)));
                }
        }
    }
}
