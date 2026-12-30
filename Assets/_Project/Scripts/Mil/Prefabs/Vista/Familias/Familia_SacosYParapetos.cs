using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Parapetos desplegables. E: material(sacos|bloques|gaviones|placas|neumaticos|troncos|jersey), planta(recto|curvo|ele|u|anillo|uve),
    // altura(baja|media|alta), tronera, techo(ninguno|chapa|troncos), frente(nada|estacas|alambre), bandera.
    [FamiliaMil("sacos_y_parapetos", "desplegables")]
    public sealed class Familia_SacosYParapetos : IFamiliaDePieza
    {
        struct Tramo { public Vector3 O; public float Yaw, Largo; public Tramo(float x, float z, float yaw, float largo) { O = new Vector3(x, 0f, z); Yaw = yaw; Largo = largo; } }

        static Vector3 P(Tramo t, float x, float y, float z) => t.O + Quaternion.Euler(0f, t.Yaw, 0f) * new Vector3(x, y, z);

        static Tramo[] Trazar(string planta)
        {
            if (planta == "curvo" || planta == "anillo")
            {
                bool anillo = planta == "anillo";
                float r = anillo ? 1.15f : 1.7f, abre = anillo ? 140f : 54f; int n = anillo ? 8 : 4;
                var t = new Tramo[n]; float paso = abre * 2f / n;
                for (int i = 0; i < n; i++)
                {
                    float a = -abre + paso * (i + 0.5f), g = a * Mathf.Deg2Rad;
                    t[i] = new Tramo(Mathf.Sin(g) * r, Mathf.Cos(g) * r - r, a, r * paso * Mathf.Deg2Rad);
                }
                return t;
            }
            if (planta == "ele") return new[] { new Tramo(0f, 0f, 0f, 1.9f), new Tramo(-1.1f, -0.75f, -90f, 1.2f) };
            if (planta == "u") return new[] { new Tramo(0f, 0f, 0f, 1.8f), new Tramo(-1.05f, -0.75f, -90f, 1.2f), new Tramo(1.05f, -0.75f, 90f, 1.2f) };
            if (planta == "uve") return new[] { new Tramo(-0.72f, -0.45f, -32f, 1.7f), new Tramo(0.72f, -0.45f, 32f, 1.7f) };
            return new[] { new Tramo(0f, 0f, 0f, 2.4f) };
        }

        // aro hueco de alambre (c.Anillo sale con tapa maciza)
        static void Aro(ConstructorDePieza c, Mat m, Vector3 centro, Vector3 eje, float r, float g, int n)
        {
            var w = eje.normalized; var u = Vector3.Cross(w, Vector3.up).normalized; var v = Vector3.Cross(w, u);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, b = (i + 1) * Mathf.PI * 2f / n;
                Vector3 p = centro + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * r, q = centro + (u * Mathf.Cos(b) + v * Mathf.Sin(b)) * r, d = q - p;
                float l = d.magnitude;
                c.Caja(m, (p + q) * 0.5f, new Vector3(g, g, l + g * 0.5f), 0f, new Vector3(-Mathf.Asin(d.y / l) * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f));
            }
        }

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string mat = f.Texto("material", "sacos"), planta = f.Texto("planta", "recto"), altura = f.Texto("altura", "media");
            bool tronera = f.Si("tronera");
            var tramos = Trazar(planta);
            float alto = altura == "baja" ? 0.45f : altura == "alta" ? 1.0f : 0.8f;
            bool unico = tramos.Length == 1;

            for (int s = 0; s < tramos.Length; s++)
            {
                var t = tramos[s];
                bool conTronera = tronera && s == (planta == "curvo" || planta == "anillo" ? tramos.Length / 2 : 0);
                var giro = new Vector3(0f, t.Yaw, 0f);
                if (mat == "sacos" || mat == "bloques")
                {
                    bool sacos = mat == "sacos";
                    float hu = sacos ? 0.19f : 0.22f, ancho = sacos ? 0.34f : 0.26f;
                    int filas = Mathf.Max(2, Mathf.RoundToInt(alto / hu));
                    int n = Mathf.Max(1, Mathf.RoundToInt(t.Largo / (sacos ? (altura == "alta" ? 0.75f : 0.58f) : 0.56f)));
                    float paso = t.Largo / n;
                    for (int k = 0; k < filas; k++)
                    {
                        bool medio = k % 2 == 1 && unico;
                        for (int i = 0; i < n + (medio ? 1 : 0); i++)
                        {
                            float x0 = -t.Largo * 0.5f + i * paso - (medio ? paso * 0.5f : 0f), x1 = x0 + paso;
                            x0 = Mathf.Max(x0, -t.Largo * 0.5f); x1 = Mathf.Min(x1, t.Largo * 0.5f);
                            float x = (x0 + x1) * 0.5f, w = x1 - x0;
                            if (conTronera && k == filas - 2 && Mathf.Abs(x) < paso * 0.6f)
                            {
                                // hueco de tiro: la unidad del centro se parte en dos tacos
                                c.Simetrico(sx => c.Caja(Mat.Acento, P(t, x + sx * w * 0.42f, hu * (k + 0.5f), 0f), new Vector3(w * 0.18f, hu * 1.04f, ancho * 0.9f), 0.04f, giro));
                                continue;
                            }
                            float j = sacos ? c.Rango(-4f, 4f) : 0f;
                            c.Caja(Mat.Acento, P(t, x, hu * (k + 0.5f), sacos ? c.Rango(-0.02f, 0.02f) : 0f),
                                new Vector3(w * (sacos ? 1.01f : 0.96f), hu * (sacos ? 1.08f : 0.95f), ancho - (sacos ? k * 0.008f : 0f)), sacos ? 0.075f : 0.018f, new Vector3(0f, t.Yaw + j, 0f));
                        }
                    }
                    alto = filas * hu;
                }
                else if (mat == "gaviones")
                {
                    int n = Mathf.Max(1, Mathf.RoundToInt(t.Largo / 0.66f));
                    float paso = t.Largo / n;
                    for (int i = 0; i < n; i++)
                    {
                        float x = -t.Largo * 0.5f + (i + 0.5f) * paso, w = paso * 0.92f;
                        float h = conTronera && Mathf.Abs(x) < paso * 0.6f ? alto * 0.6f : alto;
                        c.Caja(Mat.Acento, P(t, x, h * 0.5f, 0f), new Vector3(w, h, 0.56f), 0.09f, giro);
                        c.Caja(Mat.MaderaOscura, P(t, x, h + 0.02f, 0f), new Vector3(w * 0.72f, 0.09f, 0.4f), 0.04f, giro);
                        for (int sx = -1; sx <= 1; sx += 2) c.Barra(Mat.Metal, P(t, x + sx * w * 0.5f, 0f, 0.29f), P(t, x + sx * w * 0.5f, h + 0.07f, 0.29f), 0.018f, 5);
                        c.Barra(Mat.Metal, P(t, x - w * 0.5f, h * 0.5f, 0.29f), P(t, x + w * 0.5f, h * 0.5f, 0.29f), 0.013f, 5);
                        c.Barra(Mat.Metal, P(t, x - w * 0.5f, h - 0.02f, 0.29f), P(t, x + w * 0.5f, h - 0.02f, 0.29f), 0.013f, 5);
                    }
                }
                else if (mat == "placas")
                {
                    int n = Mathf.Max(1, Mathf.RoundToInt(t.Largo / 0.8f));
                    float paso = t.Largo / n, h = alto + 0.12f;
                    for (int i = 0; i < n; i++)
                    {
                        float x = -t.Largo * 0.5f + (i + 0.5f) * paso, w = paso - 0.05f;
                        if (conTronera && Mathf.Abs(x) < paso * 0.6f)
                        {
                            c.Caja(Mat.Acento, P(t, x, h * 0.3f, 0f), new Vector3(w, h * 0.6f, 0.07f), 0.02f, giro);
                            c.Simetrico(sx => c.Caja(Mat.Acento, P(t, x + sx * w * 0.36f, h * 0.8f, 0f), new Vector3(w * 0.28f, h * 0.4f, 0.07f), 0.015f, giro));
                            c.Caja(Mat.Acento, P(t, x, h - 0.04f, 0f), new Vector3(w, 0.09f, 0.08f), 0.015f, giro);
                        }
                        else c.Caja(Mat.Acento, P(t, x, h * 0.5f, 0f), new Vector3(w, h, 0.07f), 0.02f, giro);
                        c.Caja(Mat.MetalOscuro, P(t, x, h * 0.28f, 0.045f), new Vector3(w * 1.01f, 0.09f, 0.03f), 0.008f, giro);
                        c.Barra(Mat.MetalOscuro, P(t, x, h * 0.72f, -0.03f), P(t, x, 0.02f, -0.5f), 0.028f, 6);
                        c.Caja(Mat.MetalOscuro, P(t, x, 0.025f, -0.24f), new Vector3(0.12f, 0.05f, 0.62f), 0.01f, giro);
                    }
                }
                else if (mat == "neumaticos")
                {
                    float h = 0.23f;
                    int filas = Mathf.Max(2, Mathf.RoundToInt(alto / h));
                    int n = Mathf.Max(1, Mathf.RoundToInt(t.Largo / 0.68f));
                    float paso = t.Largo / n, r = Mathf.Min(0.39f, paso * 0.49f);
                    for (int i = 0; i < n; i++)
                    {
                        float x = -t.Largo * 0.5f + (i + 0.5f) * paso;
                        int alt = conTronera && Mathf.Abs(x) < paso * 0.6f ? filas - 2 : filas - (i % 2);
                        for (int k = 0; k < alt; k++)
                            c.Tubo(k == alt - 1 ? Mat.Acento : Mat.Goma, P(t, x + c.Rango(-0.02f, 0.02f), h * (k + 0.5f), c.Rango(-0.025f, 0.025f)), r, r * 0.55f, h * 0.94f, Eje.Y, 7);
                    }
                }
                else if (mat == "troncos")
                {
                    float r = 0.11f;
                    int filas = Mathf.Max(2, Mathf.RoundToInt(alto / (r * 1.9f)));
                    float l = t.Largo * 0.5f;
                    for (int k = 0; k < filas; k++)
                    {
                        float y = r + k * r * 1.9f;
                        if (conTronera && k == filas - 2)
                            c.Simetrico(sx => c.Barra(Mat.Acento, P(t, sx * 0.22f, y, 0f), P(t, sx * (l + 0.08f), y, 0f), r, 8));
                        else
                            c.Barra(Mat.Acento, P(t, -l - c.Rango(0.02f, 0.12f), y, 0f), P(t, l + c.Rango(0.02f, 0.12f), y, 0f), r, 8);
                    }
                    float hp = filas * r * 1.9f + 0.18f;
                    for (int sx = -1; sx <= 1; sx += 2)
                        for (int sz = -1; sz <= 1; sz += 2)
                            c.Barra(Mat.MaderaOscura, P(t, sx * l * 0.82f, 0f, sz * 0.15f), P(t, sx * l * 0.82f, hp, sz * 0.15f), 0.06f, 7);
                    alto = filas * r * 1.9f;
                }
                else // jersey
                {
                    int n = Mathf.Max(1, Mathf.RoundToInt(t.Largo / 1.2f));
                    float paso = t.Largo / n;
                    for (int i = 0; i < n; i++)
                    {
                        float x = -t.Largo * 0.5f + (i + 0.5f) * paso, w = paso - 0.06f;
                        c.Caja(Mat.Hormigon, P(t, x, 0.1f, 0f), new Vector3(w, 0.2f, 0.62f), 0.05f, giro);
                        c.Caja(Mat.Hormigon, P(t, x, 0.3f, 0f), new Vector3(w * 0.98f, 0.3f, 0.36f), 0.11f, giro);
                        c.Caja(Mat.Hormigon, P(t, x, alto * 0.5f + 0.2f, 0f), new Vector3(w, alto - 0.3f, 0.22f), 0.04f, giro);
                        c.Caja(Mat.Acento, P(t, x, alto + 0.01f, 0f), new Vector3(w * 0.86f, 0.14f, 0.24f), 0.03f, giro);
                        for (int sx = -1; sx <= 1; sx += 2) c.Caja(Mat.Negro, P(t, x + sx * w * 0.28f, 0.14f, 0.315f), new Vector3(0.2f, 0.09f, 0.02f), 0f, giro);
                    }
                    alto += 0.08f;
                }
            }

            var t0 = tramos[planta == "curvo" || planta == "anillo" ? tramos.Length / 2 : 0];
            string techo = f.Texto("techo", "ninguno");
            if (techo != "ninguno")
            {
                float yt = 1.75f, mx = planta == "ele" ? 0.9f : 1.0f;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    c.Barra(Mat.MaderaOscura, new Vector3(sx * mx, 0f, -0.24f), new Vector3(sx * mx, yt, -0.24f), 0.055f, 6);
                    c.Barra(Mat.MaderaOscura, new Vector3(sx * mx, 0f, -1.15f), new Vector3(sx * mx, yt - 0.18f, -1.15f), 0.055f, 6);
                }
                if (techo == "chapa")
                {
                    c.Caja(Mat.Metal, new Vector3(0f, yt - 0.04f, -0.6f), new Vector3(mx * 2f + 0.35f, 0.04f, 1.45f), 0f, new Vector3(-11f, 0f, 0f));
                    c.Repetir(5, i => c.Caja(Mat.Metal, new Vector3(-mx + i * mx / 2f, yt - 0.01f, -0.6f), new Vector3(0.07f, 0.05f, 1.46f), 0f, new Vector3(-11f, 0f, 0f)));
                }
                else
                    c.Repetir(6, i => { float z = -0.1f - i * 0.22f, y = yt - 0.035f * i; c.Barra(Mat.Madera, new Vector3(-mx - 0.2f, y, z), new Vector3(mx + 0.2f, y, z), 0.1f, 7); });
            }

            string frente = f.Texto("frente", "nada");
            if (frente == "estacas")
                c.Repetir(5, i =>
                {
                    float x = -1.0f + i * 0.5f;
                    var a = new Vector3(x, 0f, 0.42f); var b = new Vector3(x, 0.42f, 0.82f);
                    c.Barra(Mat.MaderaOscura, a, b, 0.045f, 6);
                    c.Revolucion(Mat.Madera, b, (b - a).normalized, 6, new Vector2(0.045f, 0f), new Vector2(0f, 0.18f));
                });
            else if (frente == "alambre")
            {
                c.Repetir(5, i => Aro(c, Mat.Metal, new Vector3(-1.0f + i * 0.5f, 0.27f, 0.72f), new Vector3(1f, 0f, i % 2 == 0 ? 0.35f : -0.35f), 0.26f, 0.025f, 7));
                c.Barra(Mat.MetalOscuro, new Vector3(-1.15f, 0.5f, 0.72f), new Vector3(1.15f, 0.5f, 0.72f), 0.012f, 5);
            }

            if (f.Si("bandera"))
            {
                var pie = P(t0, -t0.Largo * 0.5f - 0.05f, 0f, -0.3f);
                c.Barra(Mat.Metal, pie, pie + new Vector3(0f, 1.9f, 0f), 0.022f, 6);
                c.Caja(Mat.Rojo, pie + new Vector3(0.24f, 1.7f, 0f), new Vector3(0.46f, 0.3f, 0.02f), 0f);
            }

            // estado 1: reforzado con una hilera extra de sacos en la cresta
            var ref_ = c.NuevoGrupo("Refuerzo", t0.O, Mov.Muestra);
            c.En(ref_, () => c.Repetir(3, i => c.Caja(Mat.Tela, P(t0, (i - 1) * 0.5f, alto + 0.09f, 0f), new Vector3(0.48f, 0.18f, 0.3f), 0.06f, new Vector3(0f, t0.Yaw, 0f))));
            var roto = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(roto, () => c.Repetir(2, i => c.Caja(Mat.Acento, P(t0, (i * 2 - 1) * 0.55f, 0.09f, 0.55f), new Vector3(0.45f, 0.16f, 0.3f), 0.06f, new Vector3(0f, t0.Yaw + c.Rango(-40f, 40f), 0f))));
        }
    }
}
