using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Pasarela peatonal. E: tablero (losa|celosia|arco|cajon), acceso (extremos|lado|opuestos|rampa|uno|torres|dobles|centro),
    // techo (no|plano|curvo|dosaguas), baranda (barrotes|paneles|tubo|vidrio), apoyo (columna|marco|bloque|te|mastil)
    [FamiliaMil("pasarela_peatonal", "vial")]
    public sealed class Familia_PasarelaPeatonal : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tab = f.S("tablero", "losa"), acc = f.S("acceso", "extremos"), techo = f.S("techo", "no");
            string bar = f.S("baranda", "barrotes"), apoyo = f.S("apoyo", "columna");
            string piso = c.Mat("m1", "hormigon"), estr = c.Mat("m2", "acero_oscuro"), color = c.Mat("m3", "pintura_azul");
            float largo = f.F("largo", 12f), h = f.F("altura", 4.6f), w = f.F("ancho_t", 2.2f);
            float joroba = tab == "arco" ? f.F("joroba", 1.1f) : 0f, x0 = -largo * 0.5f, x1 = largo * 0.5f;
            float Y(float x) => h + joroba * (1f - 4f * x * x / (largo * largo));
            Vector3[] Linea(float z, float dy, int n)
            {
                var p = new Vector3[n + 1];
                for (int i = 0; i <= n; i++) { float x = Mathf.Lerp(x0, x1, i / (float)n); p[i] = new Vector3(x, Y(x) + dy, z); }
                return p;
            }
            int tramos = joroba > 0f ? 12 : 1;
            float canto = tab == "cajon" ? 0.7f : 0.28f;
            c.Barrido(piso, new[] { new Vector2(-w * 0.5f, -canto), new Vector2(w * 0.5f, -canto), new Vector2(w * 0.5f, 0f), new Vector2(-w * 0.5f, 0f) }, Linea(0f, 0f, tramos));
            for (int s = -1; s <= 1; s += 2)
                c.Barrido(color, new[] { new Vector2(-0.07f, -canto - 0.06f), new Vector2(0.07f, -canto - 0.06f), new Vector2(0.07f, 0.08f), new Vector2(-0.07f, 0.08f) }, Linea(s * w * 0.5f, 0f, tramos));

            // Caja recta (12 triángulos) para herrajes chicos.
            void Bx(string mat, Vector3 pos, Vector3 tam, Vector3 giro = default) => c.Pieza(MallasMil.BiselRedondo(tam, 0f, 0), mat, pos, giro);
            string zapata = tab == "arco" ? "hormigon_oscuro" : piso;

            // Tramos de baranda a lo largo del tablero, dejando libres las bocas de las escaleras laterales.
            bool lateral = acc == "lado" || acc == "opuestos" || acc == "dobles" || acc == "centro";
            const float boca = 1.5f;
            for (int s = -1; s <= 1; s += 2)
            {
                float a = x0, b = x1;
                if (lateral && acc != "centro")
                {
                    bool izq = acc == "lado" ? s > 0 : acc == "dobles" || (acc == "opuestos" && s > 0);
                    bool der = acc == "lado" ? s > 0 : acc == "dobles" || (acc == "opuestos" && s < 0);
                    if (izq) a += boca; if (der) b -= boca;
                }
                if (acc == "centro" && s > 0) { Baranda(x0, -boca * 0.55f, s); Baranda(boca * 0.55f, x1, s); }
                else Baranda(a, b, s);
            }
            void Baranda(float a, float b, int s)
            {
                float z = s * (w * 0.5f - 0.06f), alt = 1.05f;
                int n = Mathf.Max(2, Mathf.RoundToInt((b - a) / 1.4f));
                var pas = new Vector3[n + 1];
                for (int i = 0; i <= n; i++)
                {
                    float x = Mathf.Lerp(a, b, i / (float)n);
                    pas[i] = new Vector3(x, Y(x) + alt, z);
                    using (c.Detalle()) Bx(estr, new Vector3(x, Y(x) + alt * 0.5f, z), new Vector3(0.07f, alt, 0.07f));
                }
                c.Tubo(color, pas, 0.05f, 4);
                using (c.Detalle())
                    for (int i = 0; i < n; i++)
                    {
                        Vector3 p = pas[i], q = pas[i + 1], m = (p + q) * 0.5f;
                        var giro = new Vector3(0f, 0f, Mathf.Atan2(q.y - p.y, q.x - p.x) * Mathf.Rad2Deg);
                        float d = (q - p).magnitude;
                        if (bar == "paneles") Bx(color, m + Vector3.down * 0.55f, new Vector3(d - 0.14f, 0.75f, 0.04f), giro);
                        else if (bar == "vidrio") Bx("vidrio", m + Vector3.down * 0.5f, new Vector3(d - 0.1f, 0.85f, 0.025f), giro);
                        else if (bar == "tubo") c.Tubo(estr, new[] { p + Vector3.down * 0.45f, q + Vector3.down * 0.45f }, 0.03f, 4);
                        else
                            for (int k = 1; k < 3; k++)
                            {
                                var t = Vector3.Lerp(p, q, k / 3f);
                                Bx(estr, t + Vector3.down * 0.52f, new Vector3(0.03f, 1f, 0.03f));
                            }
                    }
            }

            if (tab == "celosia")
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * (w * 0.5f + 0.02f), alto = 1.7f;
                    float a = x0 + (acc == "lado" && s > 0 ? boca : 0f), b = x1 - (acc == "lado" && s > 0 ? boca : 0f);
                    c.Tubo(color, new[] { new Vector3(a, h, z), new Vector3(a + 0.9f, h + alto, z), new Vector3(b - 0.9f, h + alto, z), new Vector3(b, h, z) }, 0.1f, 8);
                    int n = Mathf.Max(3, Mathf.RoundToInt((b - a) / 1.7f));
                    float paso = (b - a - 1.8f) / n;
                    for (int i = 0; i <= n; i++)
                    {
                        float x = a + 0.9f + i * paso;
                        c.Tubo(color, new[] { new Vector3(x, h, z), new Vector3(x, h + alto, z) }, 0.06f, 4);
                        if (i < n) c.Tubo(color, new[] { new Vector3(x, i % 2 == 0 ? h : h + alto, z), new Vector3(x + paso, i % 2 == 0 ? h + alto : h, z) }, 0.05f, 4);
                    }
                }
            if (tab == "arco")
                for (int s = -1; s <= 1; s += 2)
                {
                    var arco = new Vector3[13];
                    for (int i = 0; i <= 12; i++)
                    {
                        float x = Mathf.Lerp(x0 * 0.85f, x1 * 0.85f, i / 12f), t = x / (x1 * 0.85f);
                        arco[i] = new Vector3(x, 0.5f + (Y(0f) - 1f) * (1f - t * t), s * w * 0.45f);
                    }
                    c.Tubo(color, arco, 0.16f, 8);
                    for (int i = 2; i <= 10; i += 2) c.Tubo(estr, new[] { arco[i], new Vector3(arco[i].x, Y(arco[i].x) - 0.2f, arco[i].z) }, 0.06f, 4);
                    c.Caja(zapata, new Vector3(x0 * 0.85f, 0.3f, s * w * 0.45f), new Vector3(0.8f, 0.6f, 0.6f), 0.05f);
                    c.Caja(zapata, new Vector3(x1 * 0.85f, 0.3f, s * w * 0.45f), new Vector3(0.8f, 0.6f, 0.6f), 0.05f);
                }

            void Apoyo(float x)
            {
                float alt = Y(x) - canto;
                c.Caja(zapata, new Vector3(x, 0.15f, 0f), new Vector3(0.7f, 0.3f, apoyo == "marco" ? w + 0.4f : 0.8f), 0.05f);
                if (apoyo == "marco")
                {
                    for (int s = -1; s <= 1; s += 2) c.Caja(estr, new Vector3(x, alt * 0.5f, s * w * 0.42f), new Vector3(0.24f, alt, 0.24f), 0.03f);
                    c.Caja(estr, new Vector3(x, alt - 0.15f, 0f), new Vector3(0.3f, 0.3f, w), 0.03f);
                    using (c.Detalle()) c.Tubo(estr, new[] { new Vector3(x, 0.4f, -w * 0.42f), new Vector3(x, alt - 0.3f, w * 0.42f) }, 0.05f, 4);
                }
                else if (apoyo == "bloque") c.Caja(piso, new Vector3(x, alt * 0.5f, 0f), new Vector3(1.1f, alt + 0.05f, w * 0.95f), 0.08f);
                else if (apoyo == "te")
                {
                    c.Cilindro(piso, new Vector3(x, alt * 0.5f, 0f), 0.28f, alt, default, 12);
                    c.Extrusion(piso, new Vector3(x, alt - 0.3f, 0f), new[] { new Vector2(-w * 0.55f, 0.35f), new Vector2(-0.3f, -0.35f), new Vector2(0.3f, -0.35f), new Vector2(w * 0.55f, 0.35f) }, 0.6f, new Vector3(0f, 90f, 0f));
                }
                else c.Cilindro(piso, new Vector3(x, alt * 0.5f, 0f), 0.3f, alt + 0.04f, default, 14);
            }
            if (tab != "arco")
            {
                if (acc == "centro") { Apoyo(x0 + 0.5f); Apoyo(x1 - 0.5f); Apoyo(0f); }
                else if (acc != "torres" && apoyo != "mastil") { Apoyo(x0 + (lateral ? 1.9f : 0.4f)); if (acc != "uno") Apoyo(x1 - (lateral ? 1.9f : 0.4f)); if (largo > 17f) Apoyo(0f); }
            }
            if (apoyo == "mastil")
            {
                float alt = h + f.F("mastil", 6f);
                float mz = -w * 0.5f - 0.3f;
                c.Tronco(color, new Vector3(0f, alt * 0.5f, mz), 0.35f, 0.16f, alt, default, 12);
                c.Caja(estr, new Vector3(0f, h - canto - 0.1f, -0.15f), new Vector3(0.5f, 0.24f, w + 0.5f), 0.03f);
                foreach (float k in new[] { -0.95f, -0.6f, -0.3f, 0.3f, 0.6f, 0.95f })
                    c.Tubo(estr, new[] { new Vector3(0f, alt - 0.3f - (1f - Mathf.Abs(k)) * 2f, mz), new Vector3(k * x1, h, -w * 0.5f) }, 0.035f, 4);
                Apoyo(x0 + 0.4f); Apoyo(x1 - 0.4f);
            }

            // Escalera abierta: nace en 'pie' (suelo) y sube 'h' hacia 'dir'.
            float run = h * 1.45f;
            const float ae = 1.4f;
            void Escalera(Vector3 llegada, Vector3 dir, float corre)
            {
                var pie = new Vector3(llegada.x, 0f, llegada.z) - dir * corre;
                var lado = new Vector3(dir.z, 0f, -dir.x);
                float rumbo = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                for (int s = -1; s <= 1; s += 2)
                {
                    var o = lado * (s * ae * 0.5f);
                    c.Barrido(color, new[] { new Vector2(-0.05f, -0.28f), new Vector2(0.05f, -0.28f), new Vector2(0.05f, 0.06f), new Vector2(-0.05f, 0.06f) }, new[] { pie + o + Vector3.up * 0.22f, llegada + o });
                    c.Tubo(color, new[] { pie + o + Vector3.up * 1.2f, llegada + o + Vector3.up * 1.05f }, 0.045f, 4);
                    using (c.Detalle())
                        for (int i = 0; i <= 3; i++)
                        {
                            var p = Vector3.Lerp(pie + Vector3.up * 0.1f, llegada, i / 3.05f) + o;
                            c.Tubo(estr, new[] { p, p + Vector3.up * 1.12f }, 0.035f, 4);
                        }
                }
                int n = Mathf.RoundToInt(h / 0.3f);
                for (int i = 1; i <= n; i++)
                    Bx(piso, Vector3.Lerp(pie, llegada, (i - 0.5f) / n) + Vector3.up * 0.06f, new Vector3(ae, 0.09f, corre / n * 1.15f), new Vector3(0f, rumbo, 0f));
                var m = (pie + llegada) * 0.5f;
                c.Caja(zapata, pie + dir * 0.2f + Vector3.up * 0.1f, new Vector3(ae + 0.3f, 0.2f, 0.7f), 0.03f, new Vector3(0f, rumbo, 0f));
                if (corre > 4f) c.Caja(estr, new Vector3(m.x, llegada.y * 0.25f, m.z), new Vector3(0.18f, llegada.y * 0.5f, 0.18f), 0.02f);
            }
            void Torre(float x, int s)
            {
                float lt = 2.2f, alt = h + 2.6f;
                float cx = x + s * lt * 0.5f;
                for (int i = -1; i <= 1; i += 2)
                    for (int k = -1; k <= 1; k += 2) c.Caja(estr, new Vector3(cx + i * (lt * 0.5f - 0.08f), alt * 0.5f, k * (w * 0.5f - 0.08f)), new Vector3(0.16f, alt, 0.16f), 0.02f);
                c.Caja("vidrio", new Vector3(cx, alt * 0.5f, 0f), new Vector3(lt - 0.3f, alt - 0.1f, w - 0.3f), 0.02f);
                c.Caja(piso, new Vector3(cx, alt + 0.1f, 0f), new Vector3(lt + 0.3f, 0.25f, w + 0.3f), 0.06f);
                using (c.Detalle())
                {
                    c.Caja(color, new Vector3(cx, h - 0.14f, 0f), new Vector3(lt + 0.05f, 0.28f, w + 0.05f), 0.03f);
                    c.Caja(color, new Vector3(cx, 1.2f, w * 0.5f - 0.1f), new Vector3(1.1f, 2.3f, 0.12f), 0.02f);
                    Bx(estr, new Vector3(cx, 1.15f, w * 0.5f - 0.04f), new Vector3(0.04f, 2.1f, 0.03f));
                }
            }
            if (acc == "extremos" || (acc == "rampa"))
            {
                float corre = acc == "rampa" ? h * 2.6f : run;
                if (acc == "extremos") { Escalera(new Vector3(x0, h, 0f), Vector3.right, corre); Escalera(new Vector3(x1, h, 0f), Vector3.left, corre); }
                else
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float xa = s * x1, xb = s * (x1 + corre);
                        c.Extrusion(piso, Vector3.zero, new[] { new Vector2(xa, h), new Vector2(xa, h - 0.4f), new Vector2(xb, 0f), new Vector2(xb, 0.12f) }, w, default, 0.02f);
                        for (int k = 1; k <= 2; k++) { float t = k / 3f, alt = h * (1f - t) - 0.3f; c.Cilindro(piso, new Vector3(Mathf.Lerp(xa, xb, t), alt * 0.5f, 0f), 0.2f, alt, default, 10); }
                        for (int z = -1; z <= 1; z += 2)
                        {
                            c.Tubo(color, new[] { new Vector3(xa, h + 1.05f, z * w * 0.45f), new Vector3(xb, 1.15f, z * w * 0.45f) }, 0.05f, 4);
                            using (c.Detalle())
                                for (int i = 0; i <= 5; i++) { var p = new Vector3(Mathf.Lerp(xa, xb, i / 5f), h * (1f - i / 5f), z * w * 0.45f); c.Tubo(estr, new[] { p, p + Vector3.up * 1.1f }, 0.035f, 4); }
                        }
                    }
            }
            else if (acc == "lado") { Escalera(new Vector3(x0 + 0.75f, h, w * 0.5f), Vector3.back, run); Escalera(new Vector3(x1 - 0.75f, h, w * 0.5f), Vector3.back, run); }
            else if (acc == "opuestos") { Escalera(new Vector3(x0 + 0.75f, h, w * 0.5f), Vector3.back, run); Escalera(new Vector3(x1 - 0.75f, h, -w * 0.5f), Vector3.forward, run); }
            else if (acc == "dobles")
                for (int s = -1; s <= 1; s += 2) { Escalera(new Vector3(s * (x1 - 0.75f), h, w * 0.5f), Vector3.back, run); Escalera(new Vector3(s * (x1 - 0.75f), h, -w * 0.5f), Vector3.forward, run); }
            else if (acc == "centro") Escalera(new Vector3(0f, h, w * 0.5f), Vector3.back, run);
            else if (acc == "uno") { Escalera(new Vector3(x0, h, 0f), Vector3.right, run); Torre(x1, 1); }
            else if (acc == "torres") { Torre(x0, -1); Torre(x1, 1); }

            if (techo != "no")
            {
                float yt = h + 2.6f, lt = largo - 0.4f;
                int n = Mathf.Max(2, Mathf.RoundToInt(largo / 3f));
                for (int i = 0; i <= n; i++)
                    for (int s = -1; s <= 1; s += 2) Bx(estr, new Vector3(Mathf.Lerp(x0 + 0.3f, x1 - 0.3f, i / (float)n), h + 1.3f, s * (w * 0.5f - 0.06f)), new Vector3(0.09f, 2.62f, 0.09f));
                if (techo == "plano") c.Caja(color, new Vector3(0f, yt + 0.05f, 0f), new Vector3(lt + 0.4f, 0.14f, w + 0.5f), 0.04f);
                else
                {
                    var per = techo == "dosaguas"
                        ? new[] { new Vector2(-w * 0.62f, -0.05f), new Vector2(0f, 0.62f), new Vector2(w * 0.62f, -0.05f), new Vector2(w * 0.62f, 0.05f), new Vector2(0f, 0.74f), new Vector2(-w * 0.62f, 0.05f) }
                        : new[] { new Vector2(-w * 0.6f, -0.06f), new Vector2(-w * 0.35f, 0.42f), new Vector2(0f, 0.6f), new Vector2(w * 0.35f, 0.42f), new Vector2(w * 0.6f, -0.06f), new Vector2(w * 0.6f, 0.06f), new Vector2(w * 0.35f, 0.54f), new Vector2(0f, 0.72f), new Vector2(-w * 0.35f, 0.54f), new Vector2(-w * 0.6f, 0.06f) };
                    c.Barrido(color, per, new[] { new Vector3(x0, yt, 0f), new Vector3(x1, yt, 0f) });
                    for (int s = -1; s <= 1; s += 2) c.Caja(estr, new Vector3(0f, yt, s * (w * 0.5f - 0.06f)), new Vector3(lt, 0.1f, 0.1f), 0.012f);
                }
            }

            // Colisión: el tablero y las dos subidas; abajo queda libre.
            c.ColisionCaja(new Vector3(0f, h - canto * 0.5f + joroba * 0.6f, 0f), new Vector3(largo, canto + joroba * 0.5f, w));
            float diag(float corre) => Mathf.Sqrt(corre * corre + h * h);
            float ang = Mathf.Atan2(h, run) * Mathf.Rad2Deg;
            if (acc == "extremos" || acc == "rampa")
            {
                float corre = acc == "rampa" ? h * 2.6f : run, a2 = Mathf.Atan2(h, corre) * Mathf.Rad2Deg;
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * (x1 + corre * 0.5f), h * 0.5f - 0.1f, 0f), new Vector3(diag(corre), 0.25f, acc == "rampa" ? w : ae), new Vector3(0f, 0f, -s * a2));
            }
            else if (acc == "centro") c.ColisionCaja(new Vector3(0f, h * 0.5f - 0.1f, w * 0.5f + run * 0.5f), new Vector3(ae, 0.25f, diag(run)), new Vector3(ang, 0f, 0f));
            else if (acc == "torres") for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * (x1 + 1.1f), (h + 2.8f) * 0.5f, 0f), new Vector3(2.3f, h + 2.8f, w + 0.2f));
            else
            {
                float xa = acc == "uno" ? x0 - run * 0.5f : x0 + 0.75f;
                if (acc == "uno") { c.ColisionCaja(new Vector3(xa, h * 0.5f - 0.1f, 0f), new Vector3(diag(run), 0.25f, ae), new Vector3(0f, 0f, ang)); c.ColisionCaja(new Vector3(x1 + 1.1f, (h + 2.8f) * 0.5f, 0f), new Vector3(2.3f, h + 2.8f, w + 0.2f)); }
                else
                {
                    c.ColisionCaja(new Vector3(xa, h * 0.5f - 0.1f, w * 0.5f + run * 0.5f), new Vector3(ae, 0.25f, diag(run)), new Vector3(ang, 0f, 0f));
                    float s = acc == "opuestos" ? -1f : 1f;
                    c.ColisionCaja(new Vector3(x1 - 0.75f, h * 0.5f - 0.1f, s * (w * 0.5f + run * 0.5f)), new Vector3(ae, 0.25f, diag(run)), new Vector3(s * ang, 0f, 0f));
                }
            }
        }
    }
}
