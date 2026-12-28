using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Gaviones de malla rellenos. E: planta, niveles, celdas, celda (chica|media|grande), remate (nada|sacos|concertina|techo)
    [FamiliaMil("gaviones", "fortificacion")]
    public sealed class Familia_Gaviones : IFamiliaGeo
    {
        struct Tramo { public Vector3 Origen; public float Rumbo; public int Celdas, Niveles, Paso; public bool Angosto; }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string planta = f.S("planta", "recta"), remate = f.S("remate", "nada"), celda = f.S("celda", "media");
            int niveles = f.I("niveles", 1), n = f.I("celdas", 4);
            float w = celda == "chica" ? 0.7f : celda == "grande" ? 1.2f : 1f;
            float h = celda == "chica" ? 0.65f : celda == "grande" ? 1.35f : 1f;
            var azar = c.Azar(3);
            var tramos = new List<Tramo>();
            void T(float x, float z, float rumbo, int cel, int niv, int paso = 0, bool angosto = false) =>
                tramos.Add(new Tramo { Origen = new Vector3(x, 0f, z), Rumbo = rumbo, Celdas = cel, Niveles = niv, Paso = paso, Angosto = angosto });
            float largo = n * w;
            if (planta == "ele") { T(-largo * 0.5f, 0f, 0f, n, niveles); T(largo * 0.5f - w * 0.5f, -w * 0.5f, 90f, Mathf.Max(2, n - 2), niveles); }
            else if (planta == "u") { T(-largo * 0.5f, 0f, 0f, n, niveles); T(-largo * 0.5f + w * 0.5f, -w * 0.5f, 90f, 2, niveles); T(largo * 0.5f - w * 0.5f, -w * 0.5f, 90f, 2, niveles); }
            else if (planta == "chicana") { T(-largo, w * 1.1f, 0f, n, niveles); T(0f, -w * 1.1f, 0f, n, niveles); T(-w * 0.5f, w * 0.6f, 90f, 1, niveles); }
            else if (planta == "escalera") T(-largo * 0.5f, 0f, 0f, n, 1, 1);
            else if (planta == "torre") { T(-w, w * 0.5f, 0f, 2, niveles); T(-w, -w * 0.5f, 0f, 2, niveles); }
            else T(-largo * 0.5f, 0f, 0f, n, niveles, 0, remate != "techo" && f.B("piramide"));

            int colisiones = 0;
            foreach (var t in tramos)
            {
                using (c.Grupo(t.Origen, new Vector3(0f, t.Rumbo, 0f)))
                {
                    int maximo = t.Niveles;
                    for (int i = 0; i < t.Celdas; i++)
                    {
                        int niv = t.Paso > 0 ? 1 + i * 3 / t.Celdas : t.Niveles;
                        maximo = Mathf.Max(maximo, niv);
                        for (int v = 0; v < niv; v++)
                        {
                            bool arriba = v == niv - 1;
                            if (planta == "tronera" && arriba && i == t.Celdas / 2) continue;
                            // Perfil pirámide: la base va doble y el último nivel, angosto y corrido medio módulo.
                            if (t.Angosto && arriba && i == t.Celdas - 1) continue;
                            float x = (i + 0.5f) * w + (t.Angosto && arriba ? w * 0.5f : 0f);
                            int fondos = t.Angosto && !arriba ? 2 : 1;
                            for (int k = 0; k < fondos; k++)
                            {
                                float z = fondos == 2 ? (k - 0.5f) * w : 0f;
                                Celda(c, lod, new Vector3(x + azar.Azar(-0.015f, 0.015f), v * h, z), w, h, arriba, azar);
                            }
                        }
                    }
                    if (colisiones++ < 3)
                        c.ColisionCaja(new Vector3(t.Celdas * w * 0.5f, maximo * h * 0.5f, 0f), new Vector3(t.Celdas * w, maximo * h, t.Angosto ? w * 2f : w));
                    float tope = t.Niveles * h;
                    if (remate == "sacos")
                        using (c.Detalle())
                        {
                            int m = Mathf.RoundToInt(t.Celdas * w / 0.56f);
                            for (int i = 0; i < m; i++)
                                c.Bolsa("arena", new Vector3((i + 0.5f) * t.Celdas * w / m, tope + 0.11f, w * 0.18f), new Vector3(t.Celdas * w / m * 1.04f, 0.22f, 0.36f), new Vector3(0f, azar.Azar(-6f, 6f), 0f));
                            for (int i = 0; i < m - 1; i++)
                                c.Bolsa("arena", new Vector3((i + 1f) * t.Celdas * w / m, tope + 0.3f, w * 0.18f), new Vector3(t.Celdas * w / m, 0.2f, 0.32f), new Vector3(0f, azar.Azar(-6f, 6f), 0f));
                        }
                    if (remate == "concertina")
                        using (c.Detalle())
                        {
                            float L = t.Celdas * w, R = 0.32f;
                            int m = Mathf.RoundToInt(L / 0.32f) * (lod == 0 ? 9 : 5);
                            var p = new Vector3[m + 1];
                            for (int i = 0; i <= m; i++)
                            {
                                float u = i / (float)m, a = u * Mathf.RoundToInt(L / 0.32f) * Mathf.PI * 2f;
                                p[i] = new Vector3(u * L + Mathf.Sin(a) * 0.07f, tope + R + Mathf.Sin(a) * R, Mathf.Cos(a) * R);
                            }
                            c.Tubo("metal_claro", p, 0.016f, 4);
                        }
                }
            }
            if (remate == "techo")
            {
                float tope = niveles * h, x0 = -largo * 0.5f;
                for (int s = 0; s < 2; s++)
                    for (int i = 0; i <= 2; i++)
                        c.Caja("madera_oscura", new Vector3(x0 + 0.15f + i * (largo - 0.3f) * 0.5f, (tope + 0.9f) * 0.5f, s == 0 ? 0.25f : -1.9f), new Vector3(0.14f, tope + 0.9f - s * 0f, 0.14f), 0.02f);
                int vigas = lod == 0 ? 11 : 4;
                for (int i = 0; i < vigas; i++)
                    c.Cilindro("madera_oscura", new Vector3(x0 + (i + 0.5f) * largo / vigas, tope + 0.97f, -0.8f), 0.09f, 2.7f, new Vector3(90f, 0f, 0f), 8);
                c.Caja("tierra", new Vector3(0f, tope + 1.17f, -0.8f), new Vector3(largo + 0.2f, 0.24f, 2.5f), 0.1f);
                using (c.Detalle())
                    for (int i = 0; i < 6; i++)
                        c.Bolsa("lona", new Vector3(x0 + (i + 0.5f) * largo / 6f, tope + 1.38f, 0.25f), new Vector3(largo / 6f, 0.2f, 0.4f), new Vector3(0f, azar.Azar(-8f, 8f), 0f));
            }
        }

        static void Celda(ConstructorGeo c, int lod, Vector3 p, float w, float h, bool arriba, System.Random azar)
        {
            float m = w * 0.48f;
            c.Caja("lona", p + new Vector3(0f, h * 0.485f, 0f), new Vector3(w * 0.93f, h * 0.97f, w * 0.93f), w * 0.09f);
            if (arriba) c.Bolsa("tierra", p + new Vector3(0f, h * 0.97f, 0f), new Vector3(w * 0.84f, h * azar.Azar(0.1f, 0.17f), w * 0.84f), new Vector3(0f, azar.Azar(-12f, 12f), 0f));
            using (c.Detalle())
            {
                if (lod > 1) return;
                for (int s = -1; s <= 1; s += 2)
                    for (int i = -1; i <= 1; i++)
                    {
                        if (lod == 1 && i == 0) continue;
                        c.Tubo("metal_claro", new[] { p + new Vector3(i * m, 0f, s * m), p + new Vector3(i * m, h * 1.02f, s * m) }, w * 0.014f, 3);
                    }
                for (int k = 1; k <= 3; k++)
                {
                    float y = h * (k / 3f) - 0.015f;
                    if (lod == 1 && k < 3) continue;
                    c.Tubo("metal_claro", new[] { p + new Vector3(-m, y, m), p + new Vector3(m, y, m) }, w * 0.012f, 3);
                    c.Tubo("metal_claro", new[] { p + new Vector3(-m, y, -m), p + new Vector3(m, y, -m) }, w * 0.012f, 3);
                    c.Tubo("metal_claro", new[] { p + new Vector3(-m, y, -m), p + new Vector3(-m, y, m) }, w * 0.012f, 3);
                    c.Tubo("metal_claro", new[] { p + new Vector3(m, y, -m), p + new Vector3(m, y, m) }, w * 0.012f, 3);
                }
            }
        }
    }
}
