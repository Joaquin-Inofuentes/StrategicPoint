using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Arcos y portadas derruidas. E: tipo (muro|medio|portada|arcada|acueducto|ojival|puerta|puente|oculo|dovelas)
    [FamiliaMil("arco_ruinoso", "ruinas")]
    public sealed class Familia_ArcoRuinoso : IFamiliaGeo
    {
        ConstructorGeo c;
        System.Random r;
        string p, o;

        public void Armar(FichaGeo f, ConstructorGeo con, int lod)
        {
            c = con; r = c.Azar(4);
            p = c.Mat("m1", "piedra"); o = c.Mat("m2", "piedra_oscura");
            string tipo = f.S("tipo", "muro");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;

            if (tipo == "muro")
            {
                float luz = w * 0.45f, pil = w * 0.17f, imp = h * 0.45f;
                for (int s = -1; s <= 1; s += 2) Pilar(s * (luz + pil) * 0.5f, 0f, pil, imp, d * 0.8f);
                Dovelas(0f, imp, luz * 0.5f, luz * 0.5f, pil * 0.6f, d * 0.8f, 0f, 180f, 11);
                Paramento(-w * 0.5f, -(luz * 0.5f + pil), 0f, h * 0.85f, d * 0.7f);
                Paramento(luz * 0.5f + pil, w * 0.5f, 0f, h * 0.45f, d * 0.7f);
                Paramento(-luz * 0.5f - pil, -luz * 0.2f, imp + luz * 0.5f, h - imp - luz * 0.5f, d * 0.7f);
                Cascotes(0f, d, w * 0.5f, 10, pil * 0.4f);
                Colisiones(luz, pil, imp, d);
            }
            else if (tipo == "medio")
            {
                float rad = w * 0.55f, pil = w * 0.26f, imp = h - rad - pil * 0.5f;
                float x = -w * 0.5f + pil * 0.5f;
                Pilar(x, 0f, pil, imp, d);
                Dovelas(x + pil * 0.5f + rad, imp, rad, rad, pil * 0.55f, d * 0.9f, 78f, 180f, 8);
                Pilar(w * 0.5f - pil * 0.5f, 0f, pil, imp * 0.35f, d);
                Dovela(new Vector3(w * 0.05f, pil * 0.45f, d * 0.55f), pil * 0.8f, 25f);
                Cascotes(w * 0.1f, d, w * 0.4f, 11, pil * 0.35f);
                c.ColisionCaja(new Vector3(x, imp * 0.5f, 0f), new Vector3(pil, imp, d));
                c.ColisionCaja(new Vector3(w * 0.5f - pil * 0.5f, imp * 0.2f, 0f), new Vector3(pil, imp * 0.4f, d));
            }
            else if (tipo == "portada")
            {
                float luz = w * 0.4f, pil = w * 0.14f, imp = h * 0.48f, xc = (w - pil) * 0.5f - pil * 0.3f;
                c.Caja(o, new Vector3(0f, 0.12f, d * 0.2f), new Vector3(w * 1.05f, 0.24f, d * 1.2f), 0.04f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Pilar(s * (luz + pil) * 0.5f, 0f, pil, imp, d * 0.6f);
                    c.Cilindro(p, new Vector3(s * xc, h * 0.34f, d * 0.4f), pil * 0.3f, h * 0.68f, default, 12);
                    c.Caja(p, new Vector3(s * xc, h * 0.7f, d * 0.2f), new Vector3(pil * 0.85f, h * 0.04f, d * 0.75f), 0.03f);
                }
                Dovelas(0f, imp, luz * 0.5f, luz * 0.5f, pil * 0.55f, d * 0.6f, 0f, 180f, 9);
                float y = h * 0.72f;
                c.Caja(p, new Vector3(0f, y + h * 0.03f, 0f), new Vector3(w, h * 0.07f, d * 0.85f), 0.03f);
                c.Caja(o, new Vector3(0f, (imp + luz * 0.5f + y) * 0.5f, -d * 0.1f), new Vector3(luz + pil * 2f, y - imp - luz * 0.5f + 0.05f, d * 0.4f), 0.02f);
                for (int s = -1; s <= 1; s += 2) c.Caja(o, new Vector3(s * (luz * 0.5f + pil * 0.55f), (imp + y) * 0.5f, -d * 0.1f), new Vector3(pil * 0.9f, y - imp + 0.05f, d * 0.4f), 0.02f);
                c.Extrusion(p, new Vector3(0f, y + h * 0.06f, 0f), new[] { new Vector2(-w * 0.48f, 0f), new Vector2(w * 0.2f, 0f), new Vector2(w * 0.12f, h * 0.08f), new Vector2(w * 0.17f, h * 0.12f), new Vector2(0f, h * 0.22f) }, d * 0.65f);
                Cascotes(w * 0.2f, d, w * 0.35f, 9, pil * 0.4f);
                Colisiones(luz, pil, imp, d * 0.6f);
            }
            else if (tipo == "arcada")
            {
                float paso = w / 3.2f, pil = paso * 0.22f, luz = paso - pil, imp = h * 0.55f;
                for (int i = 0; i < 4; i++) Pilar(-w * 0.5f + paso * 0.1f + i * paso, 0f, pil, i == 3 ? imp * 0.7f : imp, d);
                for (int i = 0; i < 3; i++)
                {
                    float cx = -w * 0.5f + paso * 0.1f + (i + 0.5f) * paso;
                    Dovelas(cx, imp, luz * 0.5f, luz * 0.45f, pil * 0.7f, d * 0.85f, i == 2 ? 95f : 0f, 180f, i == 2 ? 5 : 9);
                }
                float y = imp + luz * 0.45f + pil * 0.7f;
                c.Caja(p, new Vector3(-w * 0.5f + paso * 0.9f, y + 0.1f, 0f), new Vector3(paso * 1.8f, 0.3f, d), 0.04f);
                Paramento(-w * 0.5f, -w * 0.5f + paso * 1.3f, y + 0.2f, h - y, d * 0.7f);
                Cascotes(w * 0.3f, d, w * 0.2f, 10, pil * 0.55f);
                for (int i = 0; i < 3; i++) c.ColisionCaja(new Vector3(-w * 0.5f + paso * 0.1f + i * paso, imp * 0.5f, 0f), new Vector3(pil, imp, d));
            }
            else if (tipo == "acueducto")
            {
                float paso = w / 3f, pil = paso * 0.25f, luz = paso - pil, imp = h * 0.34f;
                float y1 = imp + luz * 0.5f + pil * 0.55f;
                for (int i = 0; i < 4; i++) Pilar(-w * 0.5f + i * paso, 0f, pil, imp, d, 2);
                for (int i = 0; i < 3; i++)
                {
                    float cx = -w * 0.5f + (i + 0.5f) * paso;
                    Dovelas(cx, imp, luz * 0.5f, luz * 0.5f, pil * 0.55f, d * 0.9f, 0f, 180f, 7);
                    for (int s = -1; s <= 1; s += 2) c.Caja(o, new Vector3(cx + s * paso * 0.37f, (imp + y1) * 0.5f, 0f), new Vector3(paso * 0.26f, y1 - imp, d * 0.7f), 0.02f);
                }
                c.Caja(p, new Vector3(0f, y1 + 0.12f, 0f), new Vector3(w + pil, 0.3f, d * 1.1f), 0.04f);
                // segundo nivel, roto a mitad
                float l2 = paso * 0.5f, r2 = l2 * 0.34f, base2 = y1 + 0.25f, h2 = h - base2 - r2 - 0.4f;
                for (int i = 0; i < 5; i++) Pilar(-w * 0.5f + i * l2, base2, l2 * 0.3f, i == 4 ? h2 * 0.5f : h2, d * 0.7f, 1);
                for (int i = 0; i < 3; i++) Dovelas(-w * 0.5f + (i + 0.5f) * l2, base2 + h2, r2, r2, l2 * 0.15f, d * 0.65f, 0f, 180f, 5);
                c.Caja(p, new Vector3(-w * 0.5f + l2 * 1.4f, base2 + h2 + r2 + l2 * 0.2f, 0f), new Vector3(l2 * 3f, 0.3f, d * 0.85f), 0.04f);
                Cascotes(w * 0.2f, d, w * 0.3f, 5, pil * 0.45f);
                for (int i = 0; i < 3; i++) c.ColisionCaja(new Vector3(-w * 0.5f + i * paso, imp * 0.5f, 0f), new Vector3(pil, imp, d));
            }
            else if (tipo == "ojival")
            {
                float luz = w * 0.55f, pil = w * 0.2f, imp = h * 0.48f, fl = h - imp - pil;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (luz + pil) * 0.5f;
                    Pilar(x, 0f, pil, imp, d);
                    c.Caja(o, new Vector3(x + s * pil * 0.65f, imp * 0.35f, 0f), new Vector3(pil * 0.4f, imp * 0.7f, d * 0.8f), 0.05f);
                    int n = s < 0 ? 7 : 5;
                    for (int i = 0; i < n; i++)
                    {
                        float t0 = i / 7f, t1 = (i + 0.96f) / 7f;
                        Vector2 A(float t, float k) { float a = t * 62f * Mathf.Deg2Rad; float rr = luz + k; return new Vector2(s * (rr * Mathf.Cos(a) - luz * 0.5f), imp + rr * Mathf.Sin(a) * fl / (luz * 0.866f)); }
                        var cont = new[] { A(t0, 0f), A(t0, pil * 0.7f), A(t1, pil * 0.7f), A(t1, 0f) };
                        c.Extrusion(i % 2 == 0 ? p : o, Vector3.zero, cont, d * 0.85f);
                    }
                }
                Cascotes(w * 0.15f, d, w * 0.4f, 12, pil * 0.4f);
                Colisiones(luz, pil, imp, d);
            }
            else if (tipo == "puerta")
            {
                float luz = w * 0.32f, alto = h * 0.62f, lado = (w - luz) * 0.5f;
                Paramento(-w * 0.5f, -luz * 0.5f, 0f, h, d);
                Paramento(luz * 0.5f, w * 0.5f, 0f, h * 0.7f, d);
                c.Caja(o, new Vector3(0f, alto + h * 0.05f, 0f), new Vector3(luz + lado * 0.5f, h * 0.1f, d * 1.25f), 0.04f);
                for (int s = -1; s <= 1; s += 2) c.Caja(o, new Vector3(s * (luz * 0.5f + 0.09f), alto * 0.5f, 0f), new Vector3(0.24f, alto, d * 1.2f), 0.03f);
                c.Extrusion(p, new Vector3(0f, alto + h * 0.09f, 0f), new[] { new Vector2(-luz * 0.7f, 0f), new Vector2(luz * 0.55f, 0f), new Vector2(luz * 0.3f, h * 0.09f), new Vector2(-luz * 0.1f, h * 0.07f), new Vector2(-luz * 0.7f, h * 0.2f) }, d * 0.9f);
                c.Caja(o, new Vector3(0f, 0.1f, d * 0.6f), new Vector3(luz * 1.3f, 0.2f, d), 0.03f);
                Cascotes(w * 0.25f, d * 1.5f, w * 0.25f, 9, w * 0.06f);
                Colisiones(luz, lado, h * 0.6f, d);
            }
            else if (tipo == "puente")
            {
                float luz = w * 0.66f, fl = h * 0.5f, est = (w - luz) * 0.5f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w - est) * 0.5f;
                    Pilar(x, 0f, est, h * 0.3f, d);
                    Paramento(x - est * 0.5f, x + est * 0.5f, h * 0.3f, h * (s < 0 ? 0.62f : 0.5f), d * 0.9f);
                    c.ColisionCaja(new Vector3(x, h * 0.4f, 0f), new Vector3(est, h * 0.8f, d));
                }
                Dovelas(0f, h * 0.3f, luz * 0.5f, fl, h * 0.14f, d, 0f, 180f, 15);
                c.Caja(o, new Vector3(-luz * 0.1f, h * 0.3f + fl + h * 0.17f, 0f), new Vector3(luz * 0.42f, h * 0.1f, d * 1.1f), 0.04f);
                for (int i = 0; i < 4; i++) c.Caja(p, new Vector3(-luz * 0.28f + i * luz * 0.12f, h * 0.3f + fl + h * 0.28f, d * 0.45f), new Vector3(0.3f, h * 0.14f + (i % 2) * 0.1f, 0.25f), 0.03f);
                Cascotes(0f, d, luz * 0.35f, 9, h * 0.1f);
            }
            else if (tipo == "oculo")
            {
                float rad = w * 0.22f, yc = h * 0.62f, esp = rad * 0.35f;
                Dovelas(0f, yc, rad, rad, esp, d, -30f, 250f, 12);
                Paramento(-w * 0.5f, -rad - esp * 0.6f, 0f, h * 0.9f, d * 0.8f);
                Paramento(rad + esp * 0.6f, w * 0.5f, 0f, h * 0.65f, d * 0.8f);
                Paramento(-rad - esp * 0.7f, rad + esp * 0.7f, 0f, yc - rad - esp * 0.6f, d * 0.8f);
                for (int i = 0; i < 3; i++) c.Caja(o, new Vector3(0f, yc, 0f), new Vector3(rad * 2.1f, rad * 0.1f, d * 0.25f), 0.02f, new Vector3(0f, 0f, i * 60f + 30f));
                Cascotes(w * 0.1f, d * 1.4f, w * 0.4f, 10, rad * 0.3f);
                c.ColisionCaja(new Vector3(0f, h * 0.35f, 0f), new Vector3(w, h * 0.7f, d * 0.8f));
            }
            else // dovelas: dos arranques y el arco desparramado en el piso
            {
                float luz = w * 0.55f, pil = w * 0.14f, imp = h - pil * 1.4f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (luz + pil) * 0.5f, alto = s < 0 ? imp : imp * 0.65f;
                    Pilar(x, 0f, pil, alto, d * 0.45f);
                    if (s < 0) Dovelas(0f, alto, luz * 0.5f, luz * 0.5f, pil * 0.65f, d * 0.4f, 147f, 180f, 2);
                    c.ColisionCaja(new Vector3(x, alto * 0.5f, 0f), new Vector3(pil, alto, d * 0.45f));
                }
                for (int i = 0; i < 9; i++)
                    Dovela(new Vector3(Mathf.Lerp(-luz * 0.35f, luz * 0.4f, i / 8f), pil * 0.24f, r.Azar(-0.42f, 0.42f) * d), pil * 0.75f, r.Azar(0f, 180f));
                Cascotes(0f, d, w * 0.5f, 9, pil * 0.3f);
            }
        }

        void Colisiones(float luz, float pil, float alto, float d)
        {
            for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * (luz + pil) * 0.5f, alto * 0.5f, 0f), new Vector3(pil, alto, d));
        }

        void Dovela(Vector3 pos, float tam, float yaw) =>
            c.Extrusion(p, pos, new[] { new Vector2(-tam * 0.35f, -tam * 0.35f), new Vector2(tam * 0.35f, -tam * 0.35f), new Vector2(tam * 0.55f, tam * 0.35f), new Vector2(-tam * 0.55f, tam * 0.35f) }, tam * 0.9f, new Vector3(r.Azar(-12f, 12f), yaw, r.Azar(-12f, 12f)));

        void Pilar(float x, float y, float ancho, float alto, float fondo, int maximo = 5)
        {
            c.Caja(o, new Vector3(x, y + alto * 0.05f, 0f), new Vector3(ancho * 1.15f, alto * 0.1f, fondo * 1.15f), 0.03f);
            int n = Mathf.Clamp(Mathf.RoundToInt(alto / 0.7f), 1, maximo);
            float t = alto * 0.84f / n;
            for (int i = 0; i < n; i++) c.Caja(p, new Vector3(x, y + alto * 0.09f + t * (i + 0.5f), 0f), new Vector3(ancho * (i % 2 == 0 ? 0.98f : 0.93f), t * 0.98f, fondo), 0.04f);
            c.Caja(o, new Vector3(x, y + alto * 0.96f, 0f), new Vector3(ancho * 1.12f, alto * 0.08f, fondo * 1.1f), 0.03f);
        }

        // dovelas sueltas entre los angulos a0..a1 (grados) de una elipse
        void Dovelas(float cx, float cy, float rx, float ry, float esp, float fondo, float a0, float a1, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float u = (a0 + (a1 - a0) * i / n) * Mathf.Deg2Rad, v = (a0 + (a1 - a0) * (i + 0.97f) / n) * Mathf.Deg2Rad;
                float e = esp * (i == n / 2 ? 1.35f : 1f);
                var cont = new[] { new Vector2(Mathf.Cos(u) * rx, Mathf.Sin(u) * ry), new Vector2(Mathf.Cos(u) * (rx + e), Mathf.Sin(u) * (ry + e)), new Vector2(Mathf.Cos(v) * (rx + e), Mathf.Sin(v) * (ry + e)), new Vector2(Mathf.Cos(v) * rx, Mathf.Sin(v) * ry) };
                c.Extrusion(i % 2 == 0 ? p : o, new Vector3(cx, cy, 0f), cont, fondo);
            }
        }

        // muro con la parte superior escalonada y rota
        void Paramento(float xa, float xb, float y, float alto, float fondo)
        {
            float w = xb - xa;
            var q = new List<Vector2> { new Vector2(xa, 0f), new Vector2(xb, 0f) };
            const int n = 5;
            for (int i = n; i >= 0; i--)
            {
                float t = alto * r.Azar(0.68f, 1f);
                q.Add(new Vector2(xa + w * i / n, t));
                if (i > 0) q.Add(new Vector2(xa + w * (i - 0.55f) / n, t * r.Azar(0.93f, 1.02f)));
            }
            c.Extrusion(p, new Vector3(0f, y, 0f), q.ToArray(), fondo);
            using (c.Detalle())
                for (int i = 0; i < 4; i++)
                    c.Caja(o, new Vector3(r.Azar(xa + 0.25f, xb - 0.25f), y + alto * (0.1f + 0.14f * i), 0f), new Vector3(Mathf.Min(0.5f, w * 0.4f), 0.22f, fondo * 1.06f), 0.02f);
        }

        void Cascotes(float cx, float fondo, float rx, int n, float tam)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    float s = tam * r.Azar(0.5f, 1.1f), z = (i % 2 == 0 ? 1f : -1f) * fondo * r.Azar(0.35f, 0.9f);
                    c.Roca(i % 3 == 0 ? o : p, new Vector3(cx + r.Azar(-rx, rx), s * 0.25f, z), new Vector3(s, s * 0.6f, s * 0.8f), 50 + i, 0.3f, new Vector3(0f, i * 67f, 0f), 0.55f, 1);
                }
        }
    }
}
