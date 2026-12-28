using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Tramo de calzada (a lo largo de Z). E: tipo (recta|lomo|baches|curva|te|mediana|zanja|crater|parada|corte)
    [FamiliaMil("calzada_tramo", "vial")]
    public sealed class Familia_CalzadaTramo : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "recta");
            float w = f.F("w", 7f), l = f.F("l", 8f), v = f.F("vereda", 1.5f), h = l * 0.5f, m = w * 0.5f;
            string asf = c.Mat("m1", "asfalto"), horm = c.Mat("m2", "hormigon"), pint = c.Mat("m3", "pintura_blanca"), extra = c.Mat("m4", "tierra");
            const float g = 0.14f;   // espesor de la calzada
            var azar = c.Azar(5);
            void Bx(string mat, Vector3 pos, Vector3 tam, Vector3 giro = default) => c.Pieza(MallasMil.BiselRedondo(tam, 0f, 0), mat, pos, giro);
            // Losa con planta libre (x, z) de 'alto' apoyada en y0.
            void Losa(string mat, List<Vector2> planta, float y0, float alto) =>
                c.Extrusion(mat, new Vector3(0f, y0 + alto * 0.5f, 0f), planta.ToArray(), alto, new Vector3(90f, 0f, 0f), 0.015f);
            void Asfalto(float xa, float xb, float za, float zb) => c.Caja(asf, new Vector3((xa + xb) * 0.5f, g * 0.5f, (za + zb) * 0.5f), new Vector3(xb - xa, g, zb - za), 0.012f);
            // Cordón con canto redondeado a lo largo de un camino.
            void Cordon(params Vector3[] p) => c.Barrido(horm, new[] { new Vector2(-0.12f, 0f), new Vector2(0.12f, 0f), new Vector2(0.12f, 0.24f), new Vector2(0.07f, 0.3f), new Vector2(-0.07f, 0.3f), new Vector2(-0.12f, 0.24f) }, p);
            void Vereda(float x, float ancho, float za, float zb)
            {
                int n = Mathf.Max(1, Mathf.RoundToInt((zb - za) / 1.3f));
                float paso = (zb - za) / n;
                for (int i = 0; i < n; i++) c.Caja(horm, new Vector3(x, 0.12f, za + paso * (i + 0.5f)), new Vector3(ancho, 0.24f, paso - 0.02f), 0.015f);
            }
            void Lados(float za, float zb, int solo = 0)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    if (solo != 0 && s != solo) continue;
                    Cordon(new Vector3(s * (m + 0.1f), 0f, za), new Vector3(s * (m + 0.1f), 0f, zb));
                    if (v > 0f) Vereda(s * (m + 0.2f + v * 0.5f), v, za, zb);
                }
            }
            void Trazos(float x, float za, float zb, float largo = 1.2f, float hueco = 1f)
            {
                using (c.Detalle())
                    for (float z = za + hueco * 0.5f; z + largo <= zb + 0.01f; z += largo + hueco) Bx(pint, new Vector3(x, g + 0.004f, z + largo * 0.5f), new Vector3(0.14f, 0.012f, largo));
            }
            void Poste(Vector3 p, float alto)
            {
                c.Cilindro(horm, p + Vector3.up * alto * 0.5f, 0.09f, alto, default, 8);
                c.Cupula(horm, p + Vector3.up * (alto - 0.02f), 0.09f, 0.08f, default, 8);
            }
            float total = w + 0.44f + v * 2f;

            if (tipo == "baches")
            {
                int n = f.I("n", 3);
                float tramo = l / n;
                for (int i = 0; i < n; i++)
                {
                    float za = -h + i * tramo, zb = za + tramo, pz = (za + zb) * 0.5f, px = azar.Azar(-m * 0.55f, m * 0.55f), r = azar.Azar(0.55f, Mathf.Min(1.1f, tramo * 0.42f));
                    var izq = new List<Vector2> { new Vector2(-m, za), new Vector2(px, za) };
                    for (int k = 0; k <= 6; k++) { float a = (-90f - k * 30f) * Mathf.Deg2Rad, rr = k == 0 || k == 6 ? r : r * azar.Azar(0.65f, 1.25f); izq.Add(new Vector2(px + Mathf.Cos(a) * rr, pz + Mathf.Sin(a) * Mathf.Min(rr, tramo * 0.48f))); }
                    var der = new List<Vector2> { new Vector2(px, za), new Vector2(m, za), new Vector2(m, zb), new Vector2(px, zb) };
                    for (int k = 0; k <= 6; k++) { float a = (90f - k * 30f) * Mathf.Deg2Rad, rr = k == 0 || k == 6 ? r : r * azar.Azar(0.65f, 1.25f); der.Add(new Vector2(px + Mathf.Cos(a) * rr, pz + Mathf.Sin(a) * Mathf.Min(rr, tramo * 0.48f))); }
                    izq.Add(new Vector2(px, zb)); izq.Add(new Vector2(-m, zb));
                    Losa(asf, izq, 0f, g); Losa(asf, der, 0f, g);
                    c.Cilindro(i % 2 == 0 ? "agua" : extra, new Vector3(px, 0.025f, pz), Mathf.Min(r * 1.2f, m - Mathf.Abs(px) - 0.02f), 0.05f, default, 12);
                    for (int k = 0; k < 3; k++) c.Roca(extra, new Vector3(px + azar.Azar(-r, r) * 0.6f, g * 0.5f, pz + azar.Azar(-r, r) * 0.6f), new Vector3(0.14f, 0.08f, 0.14f), i * 3 + k, 0.3f, default, 0.4f, 0);
                }
                Lados(-h, h);
            }
            else if (tipo == "curva")
            {
                float re = f.F("radio", 6f), ang = f.F("grados", 90f) * Mathf.Deg2Rad;
                var centro = new Vector3(re * 0.5f, 0f, -re * 0.5f);
                Vector3[] ArcoR(float r, float y, float de = 0f, float a = 1f)
                {
                    var p = new Vector3[11];
                    for (int i = 0; i <= 10; i++) { float t = ang * Mathf.Lerp(de, a, i / 10f); p[i] = centro + new Vector3(-Mathf.Cos(t) * r, y, Mathf.Sin(t) * r); }
                    return p;
                }
                c.Barrido(asf, new[] { new Vector2(-m, 0f), new Vector2(m, 0f), new Vector2(m, g), new Vector2(-m, g) }, ArcoR(re, 0f));
                Cordon(ArcoR(re + m + 0.1f, 0f)); Cordon(ArcoR(re - m - 0.1f, 0f));
                if (v > 0f) c.Barrido(horm, new[] { new Vector2(-v * 0.5f, 0f), new Vector2(v * 0.5f, 0f), new Vector2(v * 0.5f, 0.24f), new Vector2(-v * 0.5f, 0.24f) }, ArcoR(re + m + 0.2f + v * 0.5f, 0f));
                using (c.Detalle())
                    for (int i = 0; i < 5; i++) c.Barrido(pint, new[] { new Vector2(-0.07f, 0f), new Vector2(0.07f, 0f), new Vector2(0.07f, 0.012f), new Vector2(-0.07f, 0.012f) }, ArcoR(re, g - 0.002f, i / 5f + 0.04f, i / 5f + 0.14f));
                for (int i = 0; i < 4; i++) { float t = ang * (i + 0.5f) / 4f; Poste(centro + new Vector3(-Mathf.Cos(t) * (re + m + 0.2f + v), 0f, Mathf.Sin(t) * (re + m + 0.2f + v)), 0.8f); }
            }
            else if (tipo == "te")
            {
                Asfalto(-m, m, -h, h);
                float brazo = f.F("brazo", 4f), x1 = m + brazo;
                Asfalto(m, x1, -m, m);
                Lados(-h, h, -1);
                for (int s = -1; s <= 1; s += 2)
                {
                    float za = s > 0 ? m + 0.1f : -h, zb = s > 0 ? h : -m - 0.1f;
                    Cordon(new Vector3(m + 0.1f, 0f, za), new Vector3(m + 0.1f, 0f, zb));
                    Cordon(new Vector3(m, 0f, s * (m + 0.1f)), new Vector3(x1, 0f, s * (m + 0.1f)));
                    if (v > 0f) c.Caja(horm, new Vector3(m + 0.2f + (brazo - 0.2f) * 0.5f, 0.12f, s * (m + 0.2f + v * 0.5f)), new Vector3(brazo - 0.2f, 0.24f, v), 0.02f);
                }
                Trazos(0f, -h, h);
                using (c.Detalle())
                    for (int i = 0; i < 6; i++) Bx(pint, new Vector3(m + 0.7f, g + 0.004f, -m + w * (i + 0.5f) / 6f), new Vector3(1f, 0.012f, w / 12f));
                Poste(new Vector3(m + 0.55f, 0.2f, m + 0.55f), 0.9f); Poste(new Vector3(m + 0.55f, 0.2f, -m - 0.55f), 0.9f);
            }
            else if (tipo == "mediana")
            {
                Asfalto(-m, m, -h, h);
                Lados(-h, h);
                var isla = new List<Vector2>();
                float a = 0.7f, z = h - 1f;
                for (int i = 0; i <= 8; i++) { float t = Mathf.PI * i / 8f; isla.Add(new Vector2(Mathf.Cos(t) * a, z + Mathf.Sin(t) * a)); }
                for (int i = 0; i <= 8; i++) { float t = Mathf.PI + Mathf.PI * i / 8f; isla.Add(new Vector2(Mathf.Cos(t) * a, -z + Mathf.Sin(t) * a)); }
                Losa(horm, isla, g - 0.02f, 0.22f);
                c.Caja(extra, new Vector3(0f, g + 0.22f, 0f), new Vector3(1f, 0.08f, z * 2f - 0.3f), 0.02f);
                for (int i = 0; i < 4; i++)
                {
                    float pz = Mathf.Lerp(-z + 0.4f, z - 0.4f, i / 3f);
                    c.Cilindro(extra, new Vector3(0f, g + 0.6f, pz), 0.07f, 0.8f, default, 6);
                    c.Roca("hoja", new Vector3(0f, g + 1.35f, pz), new Vector3(0.6f, 0.65f, 0.6f), i, 0.25f, default, 0.3f, 1);
                }
                c.ColisionCaja(new Vector3(0f, g * 0.5f, 0f), new Vector3(total, g, l));
                c.ColisionCaja(new Vector3(0f, g + 0.15f, 0f), new Vector3(1.4f, 0.3f, l - 1f));
            }
            else if (tipo == "zanja")
            {
                float za = -0.8f, zb = 0.8f, xz = m * f.F("corte", 0.5f);
                Asfalto(-m, m, -h, za); Asfalto(-m, m, zb, h); Asfalto(xz, m, za, zb);
                Lados(-h, h);
                Bx(extra, new Vector3((xz - m) * 0.5f, 0.02f, 0f), new Vector3(xz + m, 0.04f, zb - za));
                for (int i = 0; i < 6; i++) c.Roca(extra, new Vector3(azar.Azar(-m + 0.3f, xz - 0.3f), 0.08f, azar.Azar(-0.4f, 0.4f)), new Vector3(0.3f, 0.16f, 0.3f), i, 0.3f, default, 0.5f, 0);
                c.Roca(extra, new Vector3(-m - 0.2f - v * 0.5f, 0.55f, 0f), new Vector3(v * 0.6f, 0.65f, 1.1f), 9, 0.2f, default, 0.5f, 1);
                c.Cilindro(horm, new Vector3((xz - m) * 0.5f, 0.14f, 0f), 0.13f, xz + m, new Vector3(0f, 0f, 90f), 10);
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * 1.25f;
                    for (int k = 0; k < 2; k++)
                    {
                        float x = k == 0 ? -m + 0.3f : xz;
                        Bx("madera", new Vector3(x, g + 0.5f, z), new Vector3(0.09f, 1f, 0.09f));
                        Bx("madera", new Vector3(x, g + 0.04f, z), new Vector3(0.12f, 0.08f, 0.6f));
                    }
                    for (int k = 0; k < 2; k++) c.Caja("madera", new Vector3((xz - m + 0.3f) * 0.5f, g + 0.55f + k * 0.35f, z), new Vector3(xz + m - 0.2f, 0.17f, 0.05f), 0.01f);
                }
                c.ColisionCaja(new Vector3(0f, g * 0.5f, 0f), new Vector3(total, g, l));
                c.ColisionCaja(new Vector3((xz - m) * 0.5f, g + 0.5f, 0f), new Vector3(xz + m, 1f, 2.6f));
            }
            else if (tipo == "crater")
            {
                float r = f.F("r", 2.2f);
                for (int s = -1; s <= 1; s += 2)
                {
                    // Cuartos izquierdo y derecho de esta mitad, con el borde mordido por el cráter.
                    var borde = new Vector2[11];
                    for (int k = 0; k <= 10; k++) { float t = (180f - k * 18f) * Mathf.Deg2Rad, rr = k % 5 == 0 ? r : r * azar.Azar(0.8f, 1.2f); borde[k] = new Vector2(Mathf.Clamp(Mathf.Cos(t) * rr, -m + 0.1f, m - 0.1f), s * Mathf.Sin(t) * rr); }
                    var p = new List<Vector2> { new Vector2(0f, s * h), new Vector2(-m, s * h), new Vector2(-m, 0f) };
                    for (int k = 0; k <= 5; k++) p.Add(borde[k]);
                    var q = new List<Vector2> { new Vector2(m, 0f), new Vector2(m, s * h), new Vector2(0f, s * h) };
                    for (int k = 5; k <= 10; k++) q.Add(borde[k]);
                    Losa(asf, p, 0f, g); Losa(asf, q, 0f, g);
                }
                Lados(-h, -r * 0.6f); Lados(r * 0.6f, h);
                c.Cilindro(extra, new Vector3(0f, 0.02f, 0f), Mathf.Min(r * 1.15f, m), 0.04f, default, 14);
                for (int i = 0; i < 11; i++)
                {
                    float t = i * Mathf.PI * 2f / 11f;
                    c.Roca(extra, new Vector3(Mathf.Cos(t) * r * 1.05f, 0.14f, Mathf.Sin(t) * r * 1.05f), new Vector3(0.5f, 0.32f, 0.5f) * azar.Azar(0.7f, 1.2f), i, 0.3f, default, 0.5f, 0);
                }
                for (int i = 0; i < 6; i++)
                    c.Caja(asf, new Vector3(azar.Azar(-m * 0.8f, m * 0.8f), 0.3f, (i % 2 == 0 ? 1f : -1f) * r * azar.Azar(0.9f, 1.1f)), new Vector3(azar.Azar(0.6f, 1.1f), 0.12f, azar.Azar(0.4f, 0.8f)), 0.02f, new Vector3(azar.Azar(-30f, 30f), azar.Azar(0f, 180f), azar.Azar(-20f, 20f)));
                c.ColisionCaja(new Vector3(0f, g * 0.5f, 0f), new Vector3(total, g, l));
            }
            else if (tipo == "parada")
            {
                Asfalto(-m, m, -h, h);
                float prof = 2.4f, a = l * 0.32f, b = l * 0.18f;
                Losa(asf, new List<Vector2> { new Vector2(m, -a), new Vector2(m + prof, -b), new Vector2(m + prof, b), new Vector2(m, a) }, 0f, g);
                Lados(-h, h, -1);
                Cordon(new Vector3(m + 0.1f, 0f, -h), new Vector3(m + 0.1f, 0f, -a), new Vector3(m + prof + 0.1f, 0f, -b), new Vector3(m + prof + 0.1f, 0f, b), new Vector3(m + 0.1f, 0f, a), new Vector3(m + 0.1f, 0f, h));
                Losa(horm, new List<Vector2> { new Vector2(m + 0.2f, -h), new Vector2(m + prof + v + 0.4f, -h), new Vector2(m + prof + v + 0.4f, h), new Vector2(m + 0.2f, h), new Vector2(m + 0.2f, a + 0.1f), new Vector2(m + prof + 0.2f, b), new Vector2(m + prof + 0.2f, -b), new Vector2(m + 0.2f, -a - 0.1f) }, 0f, 0.24f);
                Trazos(0f, -h, h);
                float xr = m + prof + v;
                for (int s = -1; s <= 1; s += 2) c.Cilindro("acero_oscuro", new Vector3(xr, 1.4f, s * 1.3f), 0.06f, 2.4f, default, 8);
                c.Caja("acero_oscuro", new Vector3(xr - 0.45f, 2.62f, 0f), new Vector3(1.4f, 0.09f, 3.2f), 0.03f);
                Bx(pint, new Vector3(xr + 0.02f, 1.5f, 0f), new Vector3(0.05f, 1.1f, 2.5f));
                c.Caja("acero_oscuro", new Vector3(xr - 0.3f, 0.7f, 0f), new Vector3(0.4f, 0.08f, 2f), 0.02f);
                for (int s = -1; s <= 1; s += 2) Bx("acero_oscuro", new Vector3(xr - 0.3f, 0.46f, s * 0.8f), new Vector3(0.08f, 0.44f, 0.3f));
                c.ColisionCaja(new Vector3((xr - m) * 0.5f, 0.1f, 0f), new Vector3(xr + m + 0.6f, 0.2f, l));
                c.ColisionCaja(new Vector3(xr, 1.4f, 0f), new Vector3(0.15f, 2.4f, 3f));
            }
            else if (tipo == "corte")
            {
                // Calle cortada: adoquinado, bolardos y bloques de hormigón.
                Asfalto(-m, m, -h, h);
                Lados(-h, h);
                using (c.Detalle())
                    for (int i = 0; i < 9; i++)
                        for (int k = 0; k < 7; k++)
                            Bx(horm, new Vector3(-m + w * (k + 0.5f + (i % 2) * 0.3f) / 7.4f, g + 0.006f, -h * 0.6f + i * h * 1.2f / 9f), new Vector3(w / 7.4f - 0.08f, 0.025f, h * 1.2f / 9f - 0.08f));
                int n = f.I("bolardos", 6);
                for (int i = 0; i < n; i++) Poste(new Vector3(-m + w * (i + 0.5f) / n, g, h - 0.6f), 0.9f);
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(horm, new Vector3(s * m * 0.45f, g, -h + 0.9f), new[] { new Vector2(-0.4f, 0f), new Vector2(0.4f, 0f), new Vector2(0.4f, 0.18f), new Vector2(0.16f, 0.4f), new Vector2(0.12f, 0.95f), new Vector2(-0.12f, 0.95f), new Vector2(-0.16f, 0.4f), new Vector2(-0.4f, 0.18f) }, m * 0.75f, new Vector3(0f, 90f + s * 8f, 0f), 0.03f);
                c.ColisionCaja(new Vector3(0f, g * 0.5f, 0f), new Vector3(total, g, l));
                c.ColisionCaja(new Vector3(0f, g + 0.45f, h - 0.6f), new Vector3(w, 0.9f, 0.2f));
                c.ColisionCaja(new Vector3(0f, g + 0.5f, -h + 0.9f), new Vector3(w * 0.85f, 1f, 0.8f));
            }
            else if (tipo == "lomo")
            {
                Asfalto(-m, m, -h, h);
                Lados(-h, h);
                var perfil = new[] { new Vector2(-0.9f, 0f), new Vector2(0.9f, 0f), new Vector2(0.55f, 0.11f), new Vector2(0.2f, 0.17f), new Vector2(-0.2f, 0.17f), new Vector2(-0.55f, 0.11f) };
                int n = Mathf.RoundToInt(w / 0.6f);
                for (int i = 0; i < n; i++)
                    c.Barrido(i % 2 == 0 ? "pintura_amarilla" : "goma", perfil, new[] { new Vector3(-m + w * i / n, g - 0.01f, 0f), new Vector3(-m + w * (i + 1) / n, g - 0.01f, 0f) });
                for (int s = -1; s <= 1; s += 2)
                {
                    var o = new Vector3(s * (m + 0.55f), 0f, -s * 1.6f);
                    c.Cilindro("goma", o + Vector3.up * 1.15f, 0.05f, 2.3f, default, 8);
                    c.Extrusion("pintura_amarilla", o + Vector3.up * 2.35f, new[] { new Vector2(0f, -0.42f), new Vector2(0.42f, 0f), new Vector2(0f, 0.42f), new Vector2(-0.42f, 0f) }, 0.07f);
                }
                c.ColisionCaja(new Vector3(0f, g * 0.5f, 0f), new Vector3(total, g, l));
                c.ColisionCaja(new Vector3(0f, g + 0.06f, 0f), new Vector3(w, 0.12f, 1.1f));
            }
            else
            {
                Asfalto(-m, m, -h, h);
                Lados(-h, h);
                Trazos(-0.12f, -h, h, l, 0f); Trazos(0.12f, -h, h, l, 0f);
                for (int s = -1; s <= 1; s += 2) Trazos(s * m * 0.5f, -h, h);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2) Bx("acero_oscuro", new Vector3(s * (m - 0.25f), g + 0.003f, s * h * 0.4f), new Vector3(0.35f, 0.012f, 0.6f));
            }

            if (c.Colisiones.Count == 0)
            {
                if (tipo == "curva") { float re = f.F("radio", 6f); c.ColisionCaja(new Vector3(-re * 0.5f - 0.5f, g * 0.5f, -re * 0.25f), new Vector3(w, g, re * 0.6f)); c.ColisionCaja(new Vector3(0f, g * 0.5f, re * 0.3f), new Vector3(re * 1.1f, g, w), new Vector3(0f, -30f, 0f)); }
                else if (tipo == "te") { c.ColisionCaja(new Vector3(0f, g * 0.5f, 0f), new Vector3(total, g, l)); c.ColisionCaja(new Vector3(m + f.F("brazo", 4f) * 0.5f, g * 0.5f, 0f), new Vector3(f.F("brazo", 4f), g, w)); }
                else c.ColisionCaja(new Vector3(0f, g * 0.5f, 0f), new Vector3(total, g, l));
            }
        }
    }
}
