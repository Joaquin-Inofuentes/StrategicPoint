using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Banderas y estandartes de captura.
    // E: base(disco|tripode|roca|cruz|sacos|pedestal), asta(recta|travesano|curva|doble), pano(rect|triangulo|estandarte|golondrina|gallardetes|rasgada|doble),
    //    remate(punta|bola|alas|aro|hoja), extra(nada|tensores|lampara|escudo|lanzas).
    [FamiliaMil("banderas", "objetivos")]
    public sealed class Familia_Banderas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string bas = f.Texto("base", "disco"), asta = f.Texto("asta", "recta"), pano = f.Texto("pano", "rect"), remate = f.Texto("remate", "punta"), extra = f.Texto("extra", "nada");
            float h = f.Num("alto", 3f);
            float y0 = Base(c, bas);
            var tope = new Vector3(0f, h, 0f);
            if (asta == "doble")
            {
                c.Simetrico(s => { c.Barra(Mat.Madera, new Vector3(s * 0.55f, y0 * 0.4f, 0f), new Vector3(s * 0.55f, h, 0f), 0.04f); Remate(c, remate, new Vector3(s * 0.55f, h, 0f)); });
                c.Barra(Mat.Madera, new Vector3(-0.66f, h - 0.12f, 0f), new Vector3(0.66f, h - 0.12f, 0f), 0.035f);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.55f, y0, 0f), new Vector3(0.55f, y0, 0f), 0.05f);
            }
            else if (asta == "curva")
            {
                c.Cable(Mat.MetalOscuro, 0.045f, 8, new Vector3(0f, y0 * 0.4f, 0f), new Vector3(0f, h * 0.6f, 0f), new Vector3(0.1f, h * 0.86f, 0f), new Vector3(0.32f, h * 0.98f, 0f), new Vector3(0.62f, h, 0f), new Vector3(0.85f, h * 0.93f, 0f));
                Remate(c, remate, new Vector3(0.85f, h * 0.93f - 0.12f, 0f));
            }
            else
            {
                c.Barra(asta == "travesano" ? Mat.Madera : Mat.Acero, new Vector3(0f, y0 * 0.4f, 0f), tope, 0.045f);
                c.Cilindro(Mat.Laton, new Vector3(0f, y0 + 0.14f, 0f), 0.065f, 0.12f);
                if (asta == "travesano")
                {
                    c.Barra(Mat.Madera, new Vector3(-0.5f, h - 0.1f, 0f), new Vector3(0.5f, h - 0.1f, 0f), 0.035f);
                    c.Simetrico(s => c.Esfera(Mat.Laton, new Vector3(s * 0.52f, h - 0.1f, 0f), 0.06f, 8, 4));
                }
                Remate(c, remate, tope);
            }
            var g = c.NuevoGrupo("Pano", new Vector3(0f, h, 0f), Mov.Desliza, Vector3.down, h * 0.35f);
            c.En(g, () =>
            {
                float top = h - 0.08f;
                if (pano == "rect") Ondas(c, Mat.Acento, 0.04f, 1.15f, x => top, x => top - 0.72f, true);
                else if (pano == "triangulo") Ondas(c, Mat.Acento, 0.04f, 1.35f, x => top - x * 0.36f, x => top - 0.95f + x * 0.36f, true);
                else if (pano == "golondrina") Ondas(c, Mat.Acento, 0.04f, 1.3f, x => top, x => x < 0.6f ? top - 0.6f : top - 0.6f + (x - 0.6f) * 0.0f, false, true);
                else if (pano == "estandarte")
                {
                    float ya = h - 0.14f;
                    c.Frente(Mat.Acento, new[] { new Vector2(-0.4f, ya), new Vector2(0.4f, ya), new Vector2(0.4f, ya - 1.2f), new Vector2(0f, ya - 1.55f), new Vector2(-0.4f, ya - 1.2f) }, 0.04f, 0.06f);
                    c.Frente(Mat.Laton, new[] { new Vector2(0f, ya - 0.3f), new Vector2(0.2f, ya - 0.6f), new Vector2(0f, ya - 0.9f), new Vector2(-0.2f, ya - 0.6f) }, 0.02f, 0.09f);
                    c.Simetrico(s => c.Barra(Mat.Laton, new Vector3(s * 0.33f, ya + 0.08f, 0f), new Vector3(s * 0.33f, ya - 0.05f, 0.06f), 0.02f, 6));
                }
                else if (pano == "gallardetes")
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float yy = top - i * 0.46f, l = 1.1f - i * 0.2f;
                        c.Frente(i == 1 ? Mat.Blanco : Mat.Acento, new[] { new Vector2(0.03f, yy), new Vector2(l, yy - 0.16f), new Vector2(0.03f, yy - 0.32f) }, 0.035f, i * 0.01f);
                    }
                }
                else if (pano == "rasgada")
                    c.Frente(Mat.Acento, new[] { new Vector2(0.03f, top), new Vector2(0.5f, top - 0.05f), new Vector2(0.62f, top - 0.3f), new Vector2(0.78f, top - 0.08f), new Vector2(1.15f, top - 0.2f), new Vector2(0.85f, top - 0.45f), new Vector2(1.05f, top - 0.82f), new Vector2(0.6f, top - 0.68f), new Vector2(0.45f, top - 1.05f), new Vector2(0.3f, top - 0.74f), new Vector2(0.03f, top - 0.85f) }, 0.035f);
                else
                {
                    // dos panos a los lados del asta
                    c.Simetrico(s => c.Frente(s > 0 ? Mat.Acento : Mat.Blanco, new[] { new Vector2(s * 0.08f, h - 0.2f), new Vector2(s * 0.5f, h - 0.2f), new Vector2(s * 0.5f, h - 1.7f), new Vector2(s * 0.29f, h - 1.45f), new Vector2(s * 0.08f, h - 1.7f) }, 0.04f, 0f));
                    c.Barra(Mat.Madera, new Vector3(-0.55f, h - 0.18f, 0f), new Vector3(0.55f, h - 0.18f, 0f), 0.03f);
                }
                if (pano == "rect" || pano == "triangulo" || pano == "golondrina")
                    c.Frente(Mat.Blanco, new[] { new Vector2(0.3f, top - 0.2f), new Vector2(0.48f, top - 0.36f), new Vector2(0.3f, top - 0.52f), new Vector2(0.14f, top - 0.36f) }, 0.19f);
                // el pano se exagera desde su amarre
                float k = asta == "doble" ? 1.1f : 1.3f;
                foreach (var m in g.PorMaterial.Values)
                    for (int i = 0; i < m.V.Count; i++) m.V[i] = new Vector3(m.V[i].x * k, h - (h - m.V[i].y) * k, m.V[i].z);
                // al arriarse, el borde inferior queda por encima de la base (no la atraviesa ni se hunde en el piso)
                float bajo = h;
                foreach (var m in g.PorMaterial.Values)
                    foreach (var v in m.V) bajo = Mathf.Min(bajo, v.y);
                g.Cantidad = Mathf.Min(h * 0.35f, Mathf.Max(0.2f, bajo - y0 - 0.1f));
            });
            if (extra == "tensores")
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, 60f + i * 120f, 0f) * Vector3.forward;
                    c.Barra(Mat.Negro, new Vector3(0f, h * 0.55f, 0f), d * 1.1f + Vector3.up * 0.02f, 0.012f, 5);
                    c.Cono(Mat.MetalOscuro, d * 1.1f + Vector3.up * 0.08f, 0.05f, 0.02f, 0.16f, Eje.Y, 6);
                }
            else if (extra == "lampara")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.55f, 0.16f), new Vector3(0.22f, 0.3f, 0.2f), 0.03f);
                c.Caja(Mat.LuzAmbar, new Vector3(0f, y0 + 0.55f, 0.26f), new Vector3(0.14f, 0.2f, 0.04f), 0.01f);
                c.Cupula(Mat.Laton, new Vector3(0f, y0 + 0.7f, 0.16f), 0.14f, 0.1f, 8, 2);
            }
            else if (extra == "escudo")
            {
                float ye = y0 + 0.75f;
                c.Frente(Mat.Laton, new[] { new Vector2(-0.32f, ye + 0.3f), new Vector2(0.32f, ye + 0.3f), new Vector2(0.3f, ye - 0.08f), new Vector2(0f, ye - 0.4f), new Vector2(-0.3f, ye - 0.08f) }, 0.07f, 0.09f, 0.9f);
                c.Cupula(Mat.Acento, new Vector3(0f, ye - 0.02f, 0.12f), 0.1f, 0.08f, 10, 3);
            }
            else if (extra == "lanzas")
                c.Simetrico(s =>
                {
                    var a = new Vector3(s * 0.5f, y0 * 0.3f, 0f); var b = new Vector3(-s * 0.3f, h * 0.62f, 0.03f * s);
                    c.Barra(Mat.Madera, a, b, 0.025f, 6);
                    c.Esfera(Mat.Acero, b, 0.06f, 6, 4);
                });
            c.Colision(new Vector3(0f, h * 0.5f, 0f), new Vector3(0.6f, h, 0.6f));
        }

        static float Base(ConstructorDePieza c, string bas)
        {
            if (bas == "disco")
            {
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.06f, 0f), 0.55f, 0.12f, Eje.Y, 16);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.17f, 0f), 0.3f, 0.12f, Eje.Y, 12);
                return 0.22f;
            }
            if (bas == "tripode")
            {
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward;
                    c.Barra(Mat.MetalOscuro, d * 0.65f + Vector3.up * 0.04f, new Vector3(0f, 0.65f, 0f), 0.035f);
                    c.Cilindro(Mat.Goma, d * 0.65f + Vector3.up * 0.03f, 0.08f, 0.06f, Eje.Y, 8);
                }
                c.Cilindro(Mat.Metal, new Vector3(0f, 0.65f, 0f), 0.09f, 0.16f);
                return 0.6f;
            }
            if (bas == "roca")
            {
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 7, new Vector2(0.75f, 0f), new Vector2(0.62f, 0.22f), new Vector2(0.3f, 0.4f), new Vector2(0.12f, 0.46f));
                c.Caja(Mat.Hormigon, new Vector3(0.45f, 0.16f, 0.25f), new Vector3(0.4f, 0.32f, 0.35f), 0.08f, new Vector3(12f, 30f, 15f));
                c.Caja(Mat.Hormigon, new Vector3(-0.48f, 0.12f, -0.2f), new Vector3(0.34f, 0.26f, 0.4f), 0.08f, new Vector3(-10f, 55f, 8f));
                return 0.4f;
            }
            if (bas == "cruz")
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.07f, 0f), new Vector3(1.4f, 0.12f, 0.2f), 0.02f);
                c.Caja(Mat.Madera, new Vector3(0f, 0.08f, 0f), new Vector3(0.2f, 0.12f, 1.4f), 0.02f);
                c.Simetrico(s => { c.Barra(Mat.Madera, new Vector3(s * 0.5f, 0.1f, 0f), new Vector3(0f, 0.6f, 0f), 0.035f, 6); c.Barra(Mat.Madera, new Vector3(0f, 0.1f, s * 0.5f), new Vector3(0f, 0.6f, 0f), 0.035f, 6); });
                return 0.14f;
            }
            if (bas == "sacos")
            {
                for (int k = 0; k < 2; k++)
                    for (int i = 0; i < 6 - k * 2; i++)
                    {
                        float a = i * 360f / (6 - k * 2) + k * 45f;
                        var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                        c.Caja(Mat.Arena, d * (0.5f - k * 0.2f) + Vector3.up * (0.11f + k * 0.2f), new Vector3(0.48f, 0.22f, 0.28f), 0.09f, new Vector3(0f, a, 0f));
                    }
                return 0.42f;
            }
            c.Caja(Mat.Hormigon, new Vector3(0f, 0.1f, 0f), new Vector3(1.2f, 0.2f, 1.2f), 0.03f);
            c.Caja(Mat.Hormigon, new Vector3(0f, 0.32f, 0f), new Vector3(0.85f, 0.25f, 0.85f), 0.04f);
            c.Caja(Mat.Hormigon, new Vector3(0f, 0.6f, 0f), new Vector3(0.55f, 0.32f, 0.55f), 0.05f);
            c.Caja(Mat.Laton, new Vector3(0f, 0.6f, 0.285f), new Vector3(0.3f, 0.18f, 0.02f), 0.005f);
            return 0.76f;
        }

        static void Remate(ConstructorDePieza c, string remate, Vector3 p)
        {
            if (remate == "punta") c.Revolucion(Mat.Laton, p, Eje.Y, 8, new Vector2(0.04f, 0f), new Vector2(0.09f, 0.1f), new Vector2(0f, 0.36f));
            else if (remate == "bola") { c.Cilindro(Mat.Laton, p + Vector3.up * 0.03f, 0.07f, 0.06f); c.Esfera(Mat.Laton, p + Vector3.up * 0.16f, 0.12f, 10, 6); }
            else if (remate == "alas")
            {
                c.Esfera(Mat.Laton, p + Vector3.up * 0.1f, 0.1f, 8, 5);
                c.Simetrico(s => c.Frente(Mat.Laton, new[] { new Vector2(p.x + s * 0.05f, p.y + 0.08f), new Vector2(p.x + s * 0.42f, p.y + 0.36f), new Vector2(p.x + s * 0.34f, p.y + 0.2f), new Vector2(p.x + s * 0.3f, p.y + 0.14f), new Vector2(p.x + s * 0.24f, p.y + 0.08f), new Vector2(p.x + s * 0.06f, p.y + 0.02f) }, 0.05f, p.z));
                c.Cono(Mat.Laton, p + new Vector3(0f, 0.2f, 0.08f), 0.05f, 0.005f, 0.14f, Eje.Z, 6);
            }
            else if (remate == "aro") { Aro(c, Mat.Laton, p + Vector3.up * 0.2f, 0.17f, 0.055f, Eje.Z, 14, 5); c.Esfera(Mat.LuzCian, p + Vector3.up * 0.2f, 0.07f, 8, 4); c.Barra(Mat.Laton, p, p + Vector3.up * 0.04f, 0.04f); }
            else c.Frente(Mat.Acero, new[] { new Vector2(p.x - 0.05f, p.y), new Vector2(p.x + 0.05f, p.y), new Vector2(p.x + 0.07f, p.y + 0.18f), new Vector2(p.x + 0.24f, p.y + 0.22f), new Vector2(p.x + 0.12f, p.y + 0.38f), new Vector2(p.x, p.y + 0.5f), new Vector2(p.x - 0.09f, p.y + 0.24f) }, 0.035f, p.z);
        }

        // Pano ondulado en tramos; arriba/abajo dan el contorno segun x.
        static void Ondas(ConstructorDePieza c, Mat m, float x0, float x1, System_Curva arriba, System_Curva abajo, bool punta, bool muesca = false)
        {
            const int n = 6;
            float paso = (x1 - x0) / n;
            for (int i = 0; i < n; i++)
            {
                float a = x0 + i * paso, b = a + paso + 0.004f, z = Mathf.Sin(i * 1.5f) * 0.07f;
                if (muesca && i >= 4)
                {
                    float ya = arriba(a), yb = abajo(a), med = (ya + yb) * 0.5f;
                    float k0 = i == 4 ? 0f : 0.5f, k1 = k0 + 0.5f;
                    c.Frente(m, new[] { new Vector2(a, ya), new Vector2(b, ya), new Vector2(b, Mathf.Lerp(ya, med, 1f - k1 * 0.8f)) , new Vector2(a, Mathf.Lerp(med, ya, k0 * 0.8f)) }, 0.035f, z);
                    c.Frente(m, new[] { new Vector2(a, Mathf.Lerp(med, yb, k0 * 0.8f)), new Vector2(b, Mathf.Lerp(med, yb, k1 * 0.8f)), new Vector2(b, yb), new Vector2(a, yb) }, 0.035f, z);
                }
                else c.Frente(m, new[] { new Vector2(a, abajo(a)), new Vector2(b, abajo(b)), new Vector2(b, arriba(b)), new Vector2(a, arriba(a)) }, 0.035f, z);
            }
        }

        delegate float System_Curva(float x);

        // Aro hueco por sectores (el Anillo compartido tapa el hueco).
        static void Aro(ConstructorDePieza c, Mat m, Vector3 o, float radio, float grosor, Eje eje = Eje.Y, int lados = 16, int seccion = 4)
        {
            float re = radio + grosor * 0.5f, ri = radio - grosor * 0.5f, paso = Mathf.PI * 2f / lados;
            float u = eje == Eje.X ? o.z : o.x, v = eje == Eje.Y ? o.z : o.y;
            for (int i = 0; i < lados; i++)
            {
                float a = i * paso, b = a + paso;
                var q = new[] { new Vector2(u + Mathf.Cos(a) * ri, v + Mathf.Sin(a) * ri), new Vector2(u + Mathf.Cos(a) * re, v + Mathf.Sin(a) * re), new Vector2(u + Mathf.Cos(b) * re, v + Mathf.Sin(b) * re), new Vector2(u + Mathf.Cos(b) * ri, v + Mathf.Sin(b) * ri) };
                if (eje == Eje.Y) c.Planta(m, q, grosor, o.y);
                else if (eje == Eje.Z) c.Frente(m, q, grosor, o.z);
                else c.Perfil(m, q, grosor, o.x);
            }
        }
    }
}
