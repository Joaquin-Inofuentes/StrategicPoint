using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Barriles. E: cuerpo(metal|madera|plastico|industrial), arreglo(solo|duo|piramide|cuna|trio|pallet|patin|volcado|fogata),
    // tapa(plana|embudo|grifo|domo|valvula|abierta), simbolo(ninguno|fuego|veneno), charco.
    [FamiliaMil("barriles", "destructibles")]
    public sealed class Familia_Barriles : IFamiliaDePieza
    {
        ConstructorDePieza c;
        string cuerpo, tapa, simbolo;
        int lados = 12;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            cuerpo = f.Texto("cuerpo", "metal"); tapa = f.Texto("tapa", "plana"); simbolo = f.Texto("simbolo", "ninguno");
            string arreglo = f.Texto("arreglo", "solo");
            lados = arreglo == "pallet" ? 8 : arreglo == "trio" ? 9 : arreglo == "fogata" || arreglo == "piramide" ? 11 : 12;
            var sano = c.NuevoGrupo("Intacto", Vector3.zero, Mov.Oculta);
            var up = Vector3.up;
            if (arreglo == "solo") Parado(sano, Vector3.zero, 1f, tapa);
            else if (arreglo == "duo") { Parado(sano, new Vector3(-0.33f, 0f, 0f), 1f, tapa); Parado(sano, new Vector3(0.34f, 0f, 0.06f), 0.68f, "plana"); }
            else if (arreglo == "trio") { Parado(sano, new Vector3(-0.34f, 0f, -0.12f), 1.15f, "plana"); Parado(sano, new Vector3(0.34f, 0f, -0.1f), 0.95f, "plana"); Parado(sano, new Vector3(0.02f, 0f, 0.44f), 0.62f, tapa); }
            else if (arreglo == "piramide")
            {
                var d = Vector3.forward;
                c.En(sano, () => { Barril(new Vector3(-0.32f, 0.32f, 0f), d, 1f, tapa); Barril(new Vector3(0.32f, 0.32f, 0f), d, 1f, tapa); Barril(new Vector3(0f, 0.87f, 0f), d, 1f, tapa); });
                c.Simetrico(s => c.Perfil(Mat.Madera, new[] { new Vector2(-0.3f, 0f), new Vector2(0.3f, 0f), new Vector2(0.3f, 0.06f), new Vector2(-0.3f, 0.06f) }, 0.16f, s * 0.66f));
                c.Simetrico(s => c.Cuna(Mat.MaderaOscura, new Vector3(s * 0.67f, 0.14f, 0f), new Vector3(0.6f, 0.16f, 0.16f), new Vector3(0f, s * 90f, 0f)));
            }
            else if (arreglo == "cuna")
            {
                c.En(sano, () =>
                {
                    Barril(new Vector3(0f, 0.72f, 0f), Vector3.forward, 1.15f, "plana");
                    c.Cilindro(Mat.Laton, new Vector3(0f, 0.55f, 0.6f), 0.035f, 0.18f, Eje.Z, 8);
                    c.Barra(Mat.Laton, new Vector3(0f, 0.57f, 0.66f), new Vector3(0f, 0.45f, 0.68f), 0.025f, 6);
                    c.Caja(Mat.Rojo, new Vector3(0f, 0.63f, 0.65f), new Vector3(0.15f, 0.03f, 0.04f), 0.008f);
                });
                foreach (var z in new[] { -0.33f, 0.33f })
                {
                    c.Frente(Mat.MaderaOscura, new[] { new Vector2(-0.46f, 0f), new Vector2(0.46f, 0f), new Vector2(0.46f, 0.52f), new Vector2(0.3f, 0.52f), new Vector2(0.18f, 0.36f), new Vector2(0f, 0.3f), new Vector2(-0.18f, 0.36f), new Vector2(-0.3f, 0.52f), new Vector2(-0.46f, 0.52f) }, 0.12f, z);
                }
                c.Simetrico(s => c.Caja(Mat.Madera, new Vector3(s * 0.34f, 0.12f, 0f), new Vector3(0.08f, 0.1f, 0.8f), 0.015f));
                c.Cono(Mat.Metal, new Vector3(0f, 0.11f, 0.68f), 0.11f, 0.15f, 0.22f, Eje.Y, 10);
            }
            else if (arreglo == "pallet")
            {
                Pallet(0f, 1.3f, 1.3f);
                c.En(sano, () =>
                {
                    var sim = simbolo;
                    c.Simetrico(z => { simbolo = z > 0f ? sim : "ninguno"; c.Simetrico(x => Barril(new Vector3(x * 0.3f, 0.15f + 0.4f, z * 0.3f), Vector3.up, 0.88f, tapa)); });
                    simbolo = sim;
                    c.Simetrico(z => { c.Barra(Mat.Negro, new Vector3(-0.58f, 0.75f, z * 0.585f), new Vector3(0.58f, 0.75f, z * 0.585f), 0.022f, 6); c.Barra(Mat.Negro, new Vector3(z * 0.585f, 0.75f, -0.58f), new Vector3(z * 0.585f, 0.75f, 0.58f), 0.022f, 6); });
                });
            }
            else if (arreglo == "patin")
            {
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.48f, 0.05f, 0f), new Vector3(0.12f, 0.1f, 1.3f), 0.03f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.09f, 0f), new Vector3(1.0f, 0.04f, 0.95f), 0.01f);
                c.En(sano, () =>
                {
                    Barril(new Vector3(0f, 0.76f, 0f), up, 1.45f, tapa);
                    c.Simetrico(x => c.Simetrico(z => c.Barra(Mat.Amarillo, new Vector3(x * 0.48f, 0.1f, z * 0.48f), new Vector3(x * 0.48f, 1.55f, z * 0.48f), 0.03f, 6)));
                    c.Simetrico(s => { c.Barra(Mat.Amarillo, new Vector3(-0.48f, 1.55f, s * 0.48f), new Vector3(0.48f, 1.55f, s * 0.48f), 0.03f, 6); c.Barra(Mat.Amarillo, new Vector3(s * 0.48f, 1.55f, -0.48f), new Vector3(s * 0.48f, 1.55f, 0.48f), 0.03f, 6); });
                });
            }
            else if (arreglo == "volcado")
            {
                var d = new Vector3(0.1f, 0.06f, 1f).normalized;
                c.En(sano, () =>
                {
                    Barril(new Vector3(0f, 0.31f, -0.1f), d, 1f, "abierta");
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0.55f, 0.025f, 0.55f), 0.29f, 0.04f, Eje.Y, 12);
                });
            }
            else // fogata
            {
                c.En(sano, () =>
                {
                    Barril(new Vector3(0f, 0.56f, 0f), up, 1f, "abierta");
                    for (int i = 0; i < 6; i++) { float g = i * Mathf.PI / 3f; c.Caja(Mat.Negro, new Vector3(Mathf.Sin(g) * 0.295f, 0.33f, Mathf.Cos(g) * 0.295f), new Vector3(0.09f, 0.13f, 0.04f), 0.01f, new Vector3(0f, i * 60f, 0f)); }
                    for (int i = 0; i < 5; i++) { float g = i * Mathf.PI * 2f / 5f; var b = new Vector3(Mathf.Sin(g) * 0.14f, 0.95f, Mathf.Cos(g) * 0.14f); c.Barra(Mat.MaderaOscura, b, b + new Vector3(Mathf.Sin(g) * 0.2f, c.Rango(0.25f, 0.42f), Mathf.Cos(g) * 0.2f), 0.035f, 6); }
                    Llama(new Vector3(0f, 0.98f, 0f), 0.2f, 0.62f, Mat.Naranja); Llama(new Vector3(0.1f, 0.98f, 0.08f), 0.09f, 0.38f, Mat.LuzAmbar); Llama(new Vector3(-0.12f, 0.98f, -0.03f), 0.08f, 0.45f, Mat.LuzAmbar);
                });
                c.Simetrico(x => c.Simetrico(z => c.Caja(Mat.Hormigon, new Vector3(x * 0.2f, 0.06f, z * 0.2f), new Vector3(0.18f, 0.12f, 0.18f), 0.02f)));
            }
            if (f.Si("charco")) Charco(Mat.Verde, new Vector3(arreglo == "volcado" ? 0.15f : 0.25f, 0.012f, arreglo == "volcado" ? 0.65f : 0.25f), arreglo == "volcado" ? 0.6f : 0.5f);
            Restos(arreglo);
        }

        void Parado(Grupo g, Vector3 p, float e, string t) => c.En(g, () => Barril(p + new Vector3(0f, 0.45f * e, 0f), Vector3.up, e, t));

        // Barril centrado en 'o' a lo largo de 'd'; alto 0.9*e.
        void Barril(Vector3 o, Vector3 d, float e, string t)
        {
            float r = 0.29f * e, h = 0.45f * e;
            Vector2 P(float x, float y) => new Vector2(x * r, y * h);
            var mat = Mat.Acento;
            if (cuerpo == "madera")
            {
                c.Revolucion(mat, o, d, lados, P(0.86f, -1f), P(1.04f, -0.55f), P(1.14f, 0f), P(1.04f, 0.55f), P(0.86f, 1f));
                foreach (var y in new[] { -0.8f, -0.4f, 0.4f, 0.8f })
                {
                    float rr = Mathf.Abs(y) > 0.6f ? 0.99f : 1.11f;
                    c.Revolucion(Mat.MetalOscuro, o, d, lados, P(rr, y - 0.07f), P(rr, y + 0.07f));
                }
                c.Revolucion(Mat.MaderaOscura, o, d, lados, P(0.72f, 0.98f), P(0.72f, 1.025f));
                c.Revolucion(Mat.MaderaOscura, o, d, lados, P(0.72f, -1.025f), P(0.72f, -0.98f));
            }
            else if (cuerpo == "plastico")
            {
                c.Revolucion(mat, o, d, lados, P(0.8f, -1f), P(1.02f, -0.85f), P(1.02f, 0.55f), P(0.95f, 0.8f), P(0.6f, 1f));
                c.Revolucion(mat, o, d, lados, P(1.09f, 0.4f), P(1.09f, 0.52f));
                c.Revolucion(mat, o, d, lados, P(1.09f, -0.55f), P(1.09f, -0.43f));
            }
            else
            {
                if (t == "abierta")
                {
                    c.Revolucion(mat, o, d, lados, P(0.85f, -0.96f), P(0.98f, -0.96f), P(0.98f, 1f), P(0.88f, 1f), P(0.85f, 0.55f), P(0.001f, 0.55f));
                    c.Revolucion(Mat.Negro, o, d, lados, P(0.84f, 0.57f), P(0.84f, 0.6f));
                }
                else c.Revolucion(mat, o, d, lados, P(0.95f, -0.96f), P(0.95f, 0.96f));
                var aro = cuerpo == "industrial" ? Mat.Amarillo : Mat.MetalOscuro;
                foreach (var y in t == "abierta" ? new[] { -0.93f, -0.33f, 0.33f } : new[] { -0.93f, -0.33f, 0.33f, 0.93f })
                    c.Revolucion(aro, o, d, lados, P(1.04f, y - 0.065f), P(1.04f, y + 0.065f));
            }
            var lado = Vector3.Cross(d, Vector3.up).sqrMagnitude < 0.1f ? Vector3.right : Vector3.right;
            var n = Vector3.Cross(d, lado).normalized; if (n.y < -0.1f) n = -n;
            if (t == "plana" || t == "valvula" || t == "embudo")
            {
                c.Revolucion(Mat.Metal, o + d * (h * 1.0f) + lado * (r * 0.45f), d, 8, new Vector2(r * 0.14f, -0.01f), new Vector2(r * 0.14f, 0.03f));
            }
            if (t == "embudo")
                c.Revolucion(Mat.Metal, o + d * h, d, 10, new Vector2(r * 0.12f, 0f), new Vector2(r * 0.12f, 0.08f), new Vector2(r * 0.6f, 0.2f), new Vector2(r * 0.64f, 0.23f));
            if (t == "domo")
            {
                c.Revolucion(Mat.Negro, o + d * h, d, 10, new Vector2(r * 0.45f, -0.01f), new Vector2(r * 0.45f, 0.07f), new Vector2(r * 0.3f, 0.11f));
            }
            if (t == "valvula")
            {
                var top = o + d * h;
                c.Barra(Mat.Metal, top, top + d * 0.2f, 0.045f, 8);
                c.Cilindro(Mat.Rojo, top + d * 0.21f, 0.13f, 0.035f, Eje.Y, 10);
                c.Barra(Mat.Metal, top + d * 0.1f, top + d * 0.1f + Vector3.forward * 0.22f, 0.03f, 6);
                c.Cilindro(Mat.Blanco, top + d * 0.1f + Vector3.forward * 0.25f, 0.085f, 0.06f, Eje.Z, 10);
            }
            // simbolo en el frente (+Z) o arriba si esta acostado
            if (simbolo == "ninguno") return;
            bool acostado = Mathf.Abs(d.z) > 0.7f;
            var centro = acostado ? o + d * (h * 1.04f) : o + Vector3.forward * (r * (cuerpo == "madera" ? 1.14f : 1.02f));
            float s = r * 0.62f;
            if (acostado && t == "abierta")
            {
                float y = o.y + r * 1.06f;
                c.Planta(Mat.Amarillo, new[] { new Vector2(o.x - s, o.z - s * 0.7f), new Vector2(o.x + s, o.z - s * 0.7f), new Vector2(o.x, o.z + s) }, 0.03f, y);
                c.Cilindro(Mat.Negro, new Vector3(o.x, y + 0.015f, o.z - s * 0.1f), s * 0.3f, 0.025f, Eje.Y, 8);
                return;
            }
            if (simbolo == "fuego")
            {
                c.Frente(Mat.Amarillo, new[] { new Vector2(centro.x - s, centro.y), new Vector2(centro.x, centro.y - s), new Vector2(centro.x + s, centro.y), new Vector2(centro.x, centro.y + s) }, 0.03f, centro.z);
                c.Frente(Mat.Rojo, new[] { new Vector2(centro.x - s * 0.4f, centro.y - s * 0.2f), new Vector2(centro.x, centro.y - s * 0.55f), new Vector2(centro.x + s * 0.4f, centro.y - s * 0.2f), new Vector2(centro.x + s * 0.2f, centro.y + s * 0.15f), new Vector2(centro.x + s * 0.05f, centro.y + s * 0.6f), new Vector2(centro.x - s * 0.1f, centro.y + s * 0.1f) }, 0.05f, centro.z);
            }
            else
            {
                c.Frente(Mat.Amarillo, new[] { new Vector2(centro.x - s, centro.y - s * 0.7f), new Vector2(centro.x + s, centro.y - s * 0.7f), new Vector2(centro.x, centro.y + s) }, 0.03f, centro.z);
                c.Cilindro(Mat.Negro, centro + new Vector3(0f, 0f, 0.015f), s * 0.3f, 0.025f, Eje.Z, 8);
                c.Caja(Mat.Negro, centro + new Vector3(0f, -s * 0.42f, 0.015f), new Vector3(s * 0.28f, s * 0.22f, 0.025f));
            }
        }

        void Llama(Vector3 p, float r, float h, Mat m) =>
            c.Revolucion(m, p, Vector3.up, 7, new Vector2(r * 0.7f, 0f), new Vector2(r, h * 0.2f), new Vector2(r * 0.55f, h * 0.55f), new Vector2(0f, h));

        void Charco(Mat m, Vector3 p, float r)
        {
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++) { float g = i * Mathf.PI * 2f / 10f, k = r * c.Rango(0.65f, 1.2f); pts[i] = new Vector2(p.x + Mathf.Cos(g) * k, p.z + Mathf.Sin(g) * k); }
            c.Planta(m, pts, 0.024f, p.y);
        }

        void Pallet(float y, float ax, float az)
        {
            foreach (var x in new[] { -ax * 0.42f, 0f, ax * 0.42f }) c.Caja(Mat.MaderaOscura, new Vector3(x, y + 0.05f, 0f), new Vector3(0.14f, 0.1f, az));
            for (int i = 0; i < 5; i++) c.Caja(Mat.Madera, new Vector3(0f, y + 0.125f, -az * 0.5f + az * 0.09f + i * az * 0.205f), new Vector3(ax, 0.05f, az * 0.17f));
        }

        // Fondo reventado (queda dentro del cuerpo intacto) y esquirlas.
        void Restos(string arreglo)
        {
            float y0 = arreglo == "pallet" ? 0.15f : arreglo == "cuna" ? 0.3f : arreglo == "patin" ? 0.11f : 0f;
            float ancho = arreglo == "patin" || arreglo == "pallet" ? 0.4f : 0.24f;
            if (arreglo != "cuna") c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y0 + 0.03f, 0f), ancho * 0.9f, 0.04f, Eje.Y, 10);
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () =>
            {
                Charco(Mat.Negro, new Vector3(0f, 0.008f, 0f), 0.75f);
                for (int i = 0; i < 7; i++)
                {
                    float g = i * Mathf.PI * 2f / 7f;
                    var p = new Vector3(Mathf.Sin(g) * ancho * 0.9f, y0 + 0.03f, Mathf.Cos(g) * ancho * 0.9f);
                    c.Cuna(cuerpo == "madera" ? Mat.Madera : Mat.Acento, p + new Vector3(0f, c.Rango(0.07f, 0.16f), 0f), new Vector3(0.14f, 0.3f, 0.03f), new Vector3(c.Rango(-15f, 25f), g * Mathf.Rad2Deg, 0f));
                    float k = c.Rango(0.6f, 1.05f);
                    c.Caja(cuerpo == "madera" ? Mat.MaderaOscura : Mat.MetalOscuro, new Vector3(Mathf.Sin(g + 0.4f) * k, 0.04f, Mathf.Cos(g + 0.4f) * k), new Vector3(0.2f, 0.04f, 0.09f), 0f, new Vector3(0f, c.Rango(0f, 180f), c.Rango(-8f, 8f)));
                }
                Llama(new Vector3(0.05f, y0 + 0.04f, 0f), 0.13f, 0.45f, Mat.Naranja);
            });
        }
    }
}
