using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Paredes en ruinas. E: tipo (recto|puerta|ventanas|esquina|arco|pilares|plantas|hastial|curvo|tocones)
    [FamiliaMil("muro_roto", "ruinas")]
    public sealed class Familia_MuroRoto : IFamiliaGeo
    {
        // Paño con borde superior dentado: alturas en x equiespaciadas entre x0 y x1, desde yBase.
        static void Paño(ConstructorGeo c, string mat, float x0, float x1, float yBase, float grosor, float[] altos, int clave, float z = 0f, float zocalo = -1f)
        {
            var r = c.Azar(clave);
            var p = new List<Vector2> { new Vector2(x0, yBase), new Vector2(x1, yBase) };
            int n = altos.Length;
            float paso = (x1 - x0) / (n - 1);
            for (int i = n - 1; i >= 0; i--)
            {
                float x = x0 + paso * i;
                p.Add(new Vector2(x, altos[i]));
                if (i > 0)
                {
                    // Dientes de mampostería entre dos alturas.
                    float medio = (altos[i] + altos[i - 1]) * 0.5f;
                    p.Add(new Vector2(x - paso * r.Azar(0.25f, 0.4f), altos[i] - r.Azar(0f, 0.12f)));
                    p.Add(new Vector2(x - paso * r.Azar(0.45f, 0.55f), medio + r.Azar(0.05f, 0.22f)));
                    p.Add(new Vector2(x - paso * r.Azar(0.65f, 0.75f), medio - r.Azar(0.02f, 0.18f)));
                }
            }
            c.Extrusion(mat, new Vector3(0f, 0f, z), p.ToArray(), grosor, default, 0.03f);
        }

        // Ladrillos a la vista donde cayó el revoque, por ambas caras.
        static void Parche(ConstructorGeo c, float x, float y, float grosor, int filas, int cols, int clave)
        {
            var r = c.Azar(clave);
            using (c.Detalle())
                for (int i = 0; i < filas; i++)
                    for (int j = 0; j < cols; j++)
                    {
                        if (r.Next(5) == 0) continue;
                        c.Caja("ladrillo", new Vector3(x + j * 0.27f + (i % 2) * 0.13f, y + i * 0.13f, 0f), new Vector3(0.24f, 0.1f, grosor + 0.04f), 0.008f);
                    }
        }

        static void Escombro(ConstructorGeo c, string mat, float cx, float cz, float rx, float rz, int cuantos, int clave)
        {
            var r = c.Azar(clave);
            using (c.Detalle())
                for (int i = 0; i < cuantos; i++)
                {
                    float s = r.Azar(0.12f, 0.32f);
                    var p = new Vector3(cx + r.Azar(-rx, rx), s * 0.22f, cz + r.Azar(-rz, rz));
                    if (i % 3 == 0) c.Caja("ladrillo", p, new Vector3(s, s * 0.45f, s * 0.55f), 0.01f, new Vector3(0f, r.Azar(0f, 180f), r.Azar(-12f, 12f)));
                    else c.Roca(mat, p, new Vector3(s, s * 0.55f, s * 0.8f), clave + i, 0.3f, new Vector3(0f, i * 67f, 0f), 0.55f, 0);
                }
        }

        static void Hierro(ConstructorGeo c, Vector3 p, float largo, float desvio) =>
            c.Tubo("oxido", new[] { p - Vector3.up * 0.2f, p + new Vector3(desvio * 0.3f, largo * 0.6f, 0f), p + new Vector3(desvio, largo, desvio * 0.4f) }, 0.022f, 5);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "recto"), muro = c.Mat("m1", "yeso"), base_ = c.Mat("m2", "hormigon_oscuro");
            float w = f.Ancho, a = w * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            const float g = 0.32f;
            void Zocalo(float x0, float x1, float zz = 0f) => c.Caja(base_, new Vector3((x0 + x1) * 0.5f, 0.15f, zz), new Vector3(x1 - x0, 0.3f, g + 0.12f), 0.04f);
            void Col(float x, float y, float ancho, float alto, float zz = 0f) { if (c.Colisiones.Count < 3) c.ColisionCaja(new Vector3(x, y + alto * 0.5f, zz), new Vector3(ancho, alto, g)); }

            switch (tipo)
            {
                case "recto":
                    Paño(c, muro, -a, a, 0f, g, new[] { h * 0.55f, h, h * 0.86f, h * 0.52f, h * 0.68f, h * 0.3f }, 1);
                    Zocalo(-a, a);
                    Parche(c, -a * 0.6f, h * 0.3f, g, 5, 4, 2);
                    Escombro(c, muro, a * 0.3f, 0f, a * 0.6f, z, 12, 3);
                    Col(0f, 0f, w, h * 0.65f);
                    break;
                case "puerta":
                {
                    float vano = 0.65f, dintel = h * 0.68f;
                    Paño(c, muro, -a, -vano, 0f, g, new[] { h * 0.5f, h * 0.82f, h }, 1);
                    Paño(c, muro, vano, a, 0f, g, new[] { h * 0.92f, h * 0.66f, h * 0.34f }, 2);
                    c.Caja("madera_oscura", new Vector3(0f, dintel + 0.12f, 0f), new Vector3(vano * 2f + 0.5f, 0.24f, g + 0.06f), 0.03f);
                    Paño(c, muro, -vano - 0.05f, 0.35f, dintel + 0.22f, g * 0.95f, new[] { h * 0.95f, h * 0.9f, h * 0.76f }, 3);
                    for (int s = -1; s <= 1; s += 2) c.Caja("madera_oscura", new Vector3(s * (vano + 0.04f), dintel * 0.5f, 0f), new Vector3(0.12f, dintel, g + 0.08f), 0.02f);
                    Zocalo(-a, -vano); Zocalo(vano, a);
                    Parche(c, vano + 0.2f, h * 0.25f, g, 4, 3, 4);
                    Escombro(c, muro, -a * 0.55f, 0f, a * 0.3f, z, 9, 5);
                    Col(-(a + vano) * 0.5f, 0f, a - vano, h * 0.75f); Col((a + vano) * 0.5f, 0f, a - vano, h * 0.65f); Col(0f, dintel, vano * 2f, h * 0.2f);
                    break;
                }
                case "ventanas":
                {
                    float antepecho = h * 0.32f, alfeizar = h * 0.68f, luzV = w * 0.16f;
                    Paño(c, muro, -a, a, 0f, g, new[] { antepecho, antepecho, antepecho, antepecho }, 1);
                    float[] xs = { -a, -w * 0.3f, -w * 0.08f, w * 0.14f, w * 0.34f, a };
                    Paño(c, muro, xs[0], xs[1], antepecho - 0.05f, g, new[] { h * 0.8f, h * 0.96f, h * 0.9f }, 2);
                    Paño(c, muro, xs[2], xs[3], antepecho - 0.05f, g, new[] { h * 0.92f, h, h * 0.86f }, 3);
                    Paño(c, muro, xs[4], xs[5], antepecho - 0.05f, g, new[] { h * 0.72f, h * 0.5f, h * 0.42f }, 4);
                    c.Caja(base_, new Vector3((xs[1] + xs[2]) * 0.5f, alfeizar + 0.1f, 0f), new Vector3(xs[2] - xs[1] + 0.3f, 0.2f, g + 0.06f), 0.03f);
                    foreach (var x in new[] { (xs[1] + xs[2]) * 0.5f, (xs[3] + xs[4]) * 0.5f })
                        c.Caja(base_, new Vector3(x, antepecho + 0.02f, 0f), new Vector3(luzV + 0.15f, 0.09f, g + 0.14f), 0.02f);
                    Zocalo(-a, a);
                    Parche(c, -a * 0.95f, h * 0.12f, g, 3, 5, 5);
                    Escombro(c, muro, a * 0.5f, 0f, a * 0.45f, z, 10, 6);
                    Col(0f, 0f, w, antepecho); Col(-w * 0.19f, antepecho, w * 0.6f, h * 0.5f);
                    break;
                }
                case "esquina":
                {
                    float fz = f.Fondo;
                    Paño(c, muro, -a, a, 0f, g, new[] { h, h * 0.88f, h * 0.6f, h * 0.66f, h * 0.3f }, 1, -z);
                    using (c.Grupo(new Vector3(-a + g * 0.5f, 0f, 0f), new Vector3(0f, -90f, 0f)))
                    {
                        Paño(c, muro, -z + g * 0.3f, z, 0f, g, new[] { h * 0.98f, h * 0.7f, h * 0.45f, h * 0.22f }, 2);
                        Zocalo(-z, z);
                        Parche(c, -z * 0.4f, h * 0.2f, g, 4, 4, 3);
                    }
                    Zocalo(-a, a, -z);
                    Parche(c, -a * 0.4f, h * 0.22f, g + z * 0f, 0, 0, 4);
                    using (c.Grupo(new Vector3(0f, 0f, -z))) Parche(c, -a * 0.2f, h * 0.18f, g, 4, 4, 4);
                    Escombro(c, muro, 0f, 0f, a * 0.55f, z * 0.6f, 14, 5);
                    Col(0f, 0f, w, h * 0.7f, -z);
                    c.ColisionCaja(new Vector3(-a + g * 0.5f, h * 0.35f, 0f), new Vector3(g, h * 0.7f, fz));
                    break;
                }
                case "arco":
                {
                    float luz = w * 0.46f, arranque = h * 0.5f, flecha = luz * 0.5f, ext = luz * 0.5f + 0.3f;
                    Paño(c, muro, -a, -luz * 0.5f, 0f, g, new[] { h * 0.34f, h * 0.7f, arranque + 0.2f }, 1);
                    Paño(c, muro, luz * 0.5f, a, 0f, g, new[] { h * 0.94f, h * 0.76f, h * 0.55f }, 2);
                    c.Arco(base_, new Vector3(0f, arranque, 0f), luz, flecha, 0.3f, g + 0.1f, default, 14);
                    // Enjuta derecha todavía en pie sobre el arco.
                    var p = new List<Vector2>();
                    for (int i = 0; i <= 7; i++) { float t = i / 7f * Mathf.PI * 0.5f; p.Add(new Vector2(Mathf.Sin(t) * (ext - 0.06f), arranque + Mathf.Cos(t) * (flecha + 0.24f))); }
                    p.Add(new Vector2(ext + 0.1f, arranque - 0.1f)); p.Add(new Vector2(ext + 0.1f, h * 0.9f)); p.Add(new Vector2(ext * 0.66f, h)); p.Add(new Vector2(ext * 0.5f, h * 0.9f)); p.Add(new Vector2(ext * 0.2f, h * 0.93f));
                    c.Extrusion(muro, Vector3.zero, p.ToArray(), g * 0.92f, default, 0.02f);
                    Zocalo(-a, -luz * 0.5f); Zocalo(luz * 0.5f, a);
                    Parche(c, -a + 0.15f, h * 0.12f, g, 4, 2, 4);
                    Escombro(c, muro, -a * 0.25f, 0f, a * 0.25f, z, 9, 5);
                    Col(-(a + luz * 0.5f) * 0.5f, 0f, a - luz * 0.5f, h * 0.6f); Col((a + luz * 0.5f) * 0.5f, 0f, a - luz * 0.5f, h * 0.75f); Col(0f, arranque + flecha, luz, 0.35f);
                    break;
                }
                case "pilares":
                {
                    float[] altos = { h, h * 0.64f, h * 0.86f, h * 0.34f };
                    Paño(c, muro, -a, a, 0f, g * 0.7f, new[] { h * 0.34f, h * 0.22f, h * 0.3f, h * 0.18f, h * 0.24f, h * 0.14f, h * 0.2f }, 1);
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -a + 0.28f + i * (w - 0.56f) / 3f;
                        Paño(c, base_, x - 0.24f, x + 0.24f, 0f, g + 0.24f, new[] { altos[i], altos[i] - 0.18f }, 10 + i);
                        c.Caja(base_, new Vector3(x, 0.12f, 0f), new Vector3(0.64f, 0.24f, g + 0.4f), 0.04f);
                        for (int s = -1; s <= 1; s += 2) Hierro(c, new Vector3(x + s * 0.12f, altos[i] - 0.24f, s * 0.12f), 0.55f, s * 0.14f);
                        Col(x, 0f, 0.55f, altos[i]);
                    }
                    Escombro(c, muro, 0f, 0f, a * 0.8f, z, 12, 5);
                    break;
                }
                case "plantas": // esquina de dos pisos con losa volada
                {
                    float losa = h * 0.5f;
                    Paño(c, muro, -a, a, 0f, g, new[] { h, h * 0.84f, h * 0.9f, h * 0.45f, h * 0.36f }, 1, -z);
                    using (c.Grupo(new Vector3(-a + g * 0.5f, 0f, 0f), new Vector3(0f, -90f, 0f)))
                        Paño(c, muro, -z + g * 0.3f, z, 0f, g, new[] { h * 0.96f, h * 0.72f, h * 0.55f }, 2);
                    var cont = new[] { new Vector2(-a + g, -z), new Vector2(a * 0.3f, -z), new Vector2(a * 0.12f, -z * 0.45f), new Vector2(a * 0.24f, -z * 0.1f), new Vector2(-a * 0.2f, z * 0.15f), new Vector2(-a * 0.35f, z * 0.8f), new Vector2(-a + g, z * 0.7f) };
                    c.Extrusion(base_, new Vector3(0f, losa, 0f), cont, 0.2f, new Vector3(90f, 0f, 0f), 0.03f);
                    c.Caja(base_, new Vector3(-a * 0.3f, losa * 0.5f, z * 0.55f), new Vector3(0.3f, losa, 0.3f), 0.04f);
                    for (int i = 0; i < 4; i++)
                        c.Tubo("oxido", new[] { new Vector3(a * 0.1f, losa, -z * (0.8f - i * 0.25f)), new Vector3(a * 0.38f, losa - 0.03f, -z * (0.8f - i * 0.25f)), new Vector3(a * 0.45f, losa - 0.3f - 0.05f * i, -z * (0.76f - i * 0.25f)) }, 0.022f, 5);
                    Parche(c, -a * 0.2f, h * 0.1f, 0.01f, 0, 0, 3);
                    using (c.Grupo(new Vector3(0f, 0f, -z))) { Parche(c, -a * 0.6f, h * 0.62f, g, 4, 4, 4); Parche(c, a * 0.25f, h * 0.14f, g, 3, 3, 6); }
                    Escombro(c, muro, a * 0.45f, -z * 0.2f, a * 0.4f, z * 0.55f, 15, 5);
                    Col(0f, 0f, w, h * 0.8f, -z);
                    c.ColisionCaja(new Vector3(-a + g * 0.5f, h * 0.4f, 0f), new Vector3(g, h * 0.8f, z * 2f));
                    c.ColisionCaja(new Vector3(-a * 0.35f, losa, -z * 0.3f), new Vector3(a * 1.1f, 0.2f, z * 1.3f));
                    break;
                }
                case "hastial": // frente de casa a dos aguas con un faldón caído y ojo de buey cuadrado
                {
                    float alero = h * 0.6f;
                    var p = new[] { new Vector2(-a, 0f), new Vector2(a, 0f), new Vector2(a, h * 0.32f), new Vector2(a * 0.74f, h * 0.38f), new Vector2(a * 0.78f, h * 0.52f), new Vector2(a * 0.52f, h * 0.5f),
                        new Vector2(a * 0.48f, h * 0.68f), new Vector2(a * 0.24f, h * 0.66f), new Vector2(a * 0.2f, h * 0.84f), new Vector2(0f, h), new Vector2(-a, alero) };
                    // Vano de puerta como muesca del contorno.
                    var q = new List<Vector2> { p[0], new Vector2(-a * 0.25f, 0f), new Vector2(-a * 0.25f, h * 0.36f), new Vector2(a * 0.2f, h * 0.36f), new Vector2(a * 0.2f, 0f) };
                    for (int i = 1; i < p.Length; i++) q.Add(p[i]);
                    c.Extrusion(muro, Vector3.zero, q.ToArray(), g, default, 0.03f);
                    c.Caja("madera_oscura", new Vector3(-a * 0.025f, h * 0.375f, 0f), new Vector3(a * 0.62f, 0.16f, g + 0.07f), 0.02f);
                    c.Caja("madera_oscura", new Vector3(-a * 0.02f, h * 0.66f, 0f), new Vector3(0.55f, 0.55f, g + 0.03f), 0.03f);
                    float largo = Mathf.Sqrt(a * a + (h - alero) * (h - alero));
                    c.Caja("madera_oscura", new Vector3(-a * 0.5f, (h + alero) * 0.5f + 0.06f, 0f), new Vector3(largo + 0.3f, 0.14f, g + 0.3f), 0.02f, new Vector3(0f, 0f, Mathf.Atan2(h - alero, a) * 57.296f));
                    Zocalo(-a, -a * 0.25f); Zocalo(a * 0.2f, a);
                    Parche(c, a * 0.35f, h * 0.14f, g, 5, 4, 4);
                    Escombro(c, muro, a * 0.65f, 0f, a * 0.35f, z, 12, 5);
                    Col(-a * 0.62f, 0f, a * 0.75f, alero); Col(a * 0.6f, 0f, a * 0.8f, h * 0.4f); Col(0f, h * 0.38f, a * 0.9f, h * 0.4f);
                    break;
                }
                case "curvo": // ábside semicircular roto
                {
                    float[] altos = { 0.3f, 0.52f, 0.8f, 1f, 0.9f, 0.62f, 0.72f, 0.4f, 0.22f };
                    float radio = a - g * 0.5f;
                    for (int i = 0; i < 8; i++)
                    {
                        float g0 = Mathf.PI * i / 8f, g1 = Mathf.PI * (i + 1) / 8f;
                        var p0 = new Vector3(-Mathf.Cos(g0) * radio, 0f, -Mathf.Sin(g0) * radio + z - g);
                        var p1 = new Vector3(-Mathf.Cos(g1) * radio, 0f, -Mathf.Sin(g1) * radio + z - g);
                        var d = p1 - p0; float largo = d.magnitude;
                        using (c.Grupo((p0 + p1) * 0.5f, new Vector3(0f, -Mathf.Atan2(d.z, d.x) * 57.296f, 0f)))
                        {
                            Paño(c, muro, -largo * 0.55f, largo * 0.55f, 0f, g, new[] { altos[i] * h, altos[i + 1] * h }, 20 + i);
                            Zocalo(-largo * 0.55f, largo * 0.55f);
                            if (i == 3) Col(0f, 0f, largo * 2f, h * 0.85f);
                            if (i == 1 || i == 6) Col(0f, 0f, largo * 1.6f, h * 0.55f);
                        }
                    }
                    Escombro(c, muro, 0f, z * 0.1f, a * 0.55f, z * 0.6f, 16, 5);
                    break;
                }
                default: // tocones: cimientos bajos de una habitación
                {
                    Paño(c, muro, -a, -a * 0.15f, 0f, g, new[] { h * 0.55f, h, h * 0.4f }, 1, -z);
                    Paño(c, muro, a * 0.3f, a, 0f, g, new[] { h * 0.3f, h * 0.62f, h * 0.5f }, 2, -z);
                    Paño(c, muro, -a, -a * 0.35f, 0f, g, new[] { h * 0.45f, h * 0.3f }, 3, z);
                    Paño(c, muro, a * 0.05f, a, 0f, g, new[] { h * 0.28f, h * 0.5f, h * 0.36f }, 4, z);
                    for (int s = -1; s <= 1; s += 2)
                        using (c.Grupo(new Vector3(s * (a - g * 0.5f), 0f, 0f), new Vector3(0f, -90f, 0f)))
                        {
                            Paño(c, muro, -z, z, 0f, g, s < 0 ? new[] { h * 0.7f, h * 0.35f, h * 0.45f } : new[] { h * 0.5f, h * 0.2f, h * 0.34f }, 5 + s);
                            Zocalo(-z, z);
                        }
                    Zocalo(-a, -a * 0.15f, -z); Zocalo(a * 0.3f, a, -z); Zocalo(-a, -a * 0.35f, z); Zocalo(a * 0.05f, a, z);
                    Escombro(c, muro, 0f, 0f, a * 0.75f, z * 0.7f, 20, 8);
                    Col(-a * 0.57f, 0f, a * 0.85f, h * 0.6f, -z); Col(a * 0.65f, 0f, a * 0.7f, h * 0.5f, -z); Col(a * 0.5f, 0f, a, h * 0.4f, z);
                    break;
                }
            }
        }
    }
}
