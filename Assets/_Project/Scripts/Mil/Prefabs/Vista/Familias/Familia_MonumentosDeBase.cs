using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Monumentos centrales de base (MOBA/RTS).
    // E: base(escalonada|redonda|octogonal|fortin), centro(cristal|obelisco|guardian|torre|arco|arbol|forja|piramide|trono),
    //    pilares(0|2|4|6), adorno(nada|braseros|estandartes|muros|cristales).
    [FamiliaMil("monumentos_de_base", "objetivos")]
    public sealed class Familia_MonumentosDeBase : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string bas = f.Texto("base", "escalonada"), centro = f.Texto("centro", "cristal"), adorno = f.Texto("adorno", "nada");
            float r = f.Num("ancho", 6f) * 0.5f, h = f.Num("alto", 5f);
            var piedra = Mat.Hormigon; float y = 0.9f;
            if (bas == "escalonada")
                for (int i = 0; i < 3; i++) c.Caja(i == 1 ? Mat.Gris : piedra, new Vector3(0f, 0.15f + i * 0.3f, 0f), new Vector3(r * 2f - i * 0.9f, 0.3f, r * 2f - i * 0.9f), 0.06f);
            else if (bas == "redonda")
            {
                c.Cilindro(piedra, new Vector3(0f, 0.2f, 0f), r, 0.4f, Eje.Y, 20);
                c.Cilindro(Mat.Gris, new Vector3(0f, 0.55f, 0f), r * 0.72f, 0.3f, Eje.Y, 20);
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.75f, 0f), r * 0.6f, 0.1f, Eje.Y, 20);
                y = 0.8f;
            }
            else if (bas == "octogonal")
            {
                c.Revolucion(Mat.Gris, Vector3.zero, Eje.Y, 8, new Vector2(r * 1.08f, 0f), new Vector2(r * 0.8f, 0.8f));
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.84f, 0f), r * 0.7f, 0.1f, Eje.Y, 8);
            }
            else
            {
                c.Caja(piedra, new Vector3(0f, 0.6f, 0f), new Vector3(r * 1.7f, 1.2f, r * 1.7f), 0.12f);
                c.Simetrico(s => c.Simetrico(t => { c.Cilindro(Mat.Gris, new Vector3(s * r * 0.85f, 0.75f, t * r * 0.85f), r * 0.19f, 1.5f, Eje.Y, 8); c.Revolucion(Mat.Acento, new Vector3(s * r * 0.85f, 1.5f, t * r * 0.85f), Eje.Y, 8, new Vector2(r * 0.23f, 0f), new Vector2(0f, 0.5f)); }));
                for (int i = 0; i < 4; i++) c.Caja(Mat.Gris, new Vector3(0f, 0.15f + i * 0.3f, r * 0.85f + 0.85f - i * 0.25f), new Vector3(1.4f, 0.3f, 0.3f), 0f);
                y = 1.2f;
            }
            var o = new Vector3(0f, y, 0f);
            if (centro == "cristal")
            {
                c.Revolucion(Mat.MetalOscuro, o, Eje.Y, 8, new Vector2(1.1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0.8f, 1f));
                var g = c.NuevoGrupo("Cristal", o + Vector3.up * h * 0.6f, Mov.Giro, Vector3.up, 0.08f);
                c.En(g, () => c.Revolucion(Mat.Acento, o + Vector3.up * 1.4f, Eje.Y, 6, new Vector2(0f, 0f), new Vector2(h * 0.22f, h * 0.3f), new Vector2(h * 0.18f, h * 0.55f), new Vector2(0f, h * 0.85f)));
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward;
                    c.Cable(Mat.Laton, 0.13f, 6, o + d * 0.9f, o + d * 1.6f + Vector3.up * 1.1f, o + d * 1.25f + Vector3.up * 2.1f);
                }
            }
            else if (centro == "obelisco")
            {
                c.Caja(Mat.Gris, o + Vector3.up * 0.3f, new Vector3(1.8f, 0.6f, 1.8f), 0.08f);
                c.Revolucion(piedra, o + Vector3.up * 0.6f, Eje.Y, 4, new Vector2(1f, 0f), new Vector2(0.55f, h * 0.85f), new Vector2(0f, h));
                c.Revolucion(Mat.Laton, o + Vector3.up * (0.6f + h * 0.83f), Eje.Y, 4, new Vector2(0.61f, 0f), new Vector2(0f, h * 0.2f));
                c.Simetrico(s => c.Caja(Mat.Acento, o + new Vector3(0f, h * 0.45f, s * 0.6f), new Vector3(0.28f, h * 0.55f, 0.1f), 0.03f, new Vector3(-s * 3.5f, 0f, 0f)));
            }
            else if (centro == "guardian")
            {
                c.Caja(Mat.Gris, o + Vector3.up * 0.35f, new Vector3(2f, 0.7f, 1.6f), 0.1f);
                float k = h / 5f; var p = o + Vector3.up * 0.7f;
                c.Simetrico(s => { c.Caja(piedra, p + new Vector3(s * 0.45f, 0.8f, 0f) * k, new Vector3(0.5f, 1.6f, 0.6f) * k, 0.1f); c.Caja(Mat.Acento, p + new Vector3(s * 1.05f, 2.9f, 0f) * k, new Vector3(0.75f, 0.6f, 0.9f) * k, 0.2f); c.Barra(piedra, p + new Vector3(s * 1.05f, 2.8f, 0f) * k, p + new Vector3(s * 0.45f, 2.1f, 0.65f) * k, 0.22f * k, 8); });
                c.Perfil(piedra, new[] { new Vector2(-0.4f * k, p.y + 1.5f * k), new Vector2(0.4f * k, p.y + 1.5f * k), new Vector2(0.55f * k, p.y + 3.1f * k), new Vector2(-0.5f * k, p.y + 3.1f * k) }, 1.5f * k, 0f, 0.9f);
                c.Caja(piedra, p + Vector3.up * 3.6f * k, new Vector3(0.75f, 0.8f, 0.7f) * k, 0.2f * k);
                c.Caja(Mat.LuzCian, p + new Vector3(0f, 3.65f, 0.36f) * k, new Vector3(0.45f, 0.12f, 0.03f) * k, 0f);
                c.Frente(Mat.Acento, new[] { new Vector2(-0.45f * k, p.y + 3.95f * k), new Vector2(0.45f * k, p.y + 3.95f * k), new Vector2(0f, p.y + 4.7f * k) }, 0.2f * k);
                c.Barra(Mat.Acero, p + new Vector3(0f, 0.05f, 0.75f) * k, p + new Vector3(0f, 2.3f, 0.75f) * k, 0.16f * k, 6);
                c.Caja(Mat.Laton, p + new Vector3(0f, 2.3f, 0.75f) * k, new Vector3(1.2f, 0.18f, 0.25f) * k, 0.05f);
                c.Esfera(Mat.Laton, p + new Vector3(0f, 2.65f, 0.75f) * k, 0.2f * k, 8, 5);
            }
            else if (centro == "torre")
            {
                c.Revolucion(piedra, o, Eje.Y, 10, new Vector2(1.45f, 0f), new Vector2(1.05f, h * 0.65f), new Vector2(1.5f, h * 0.7f), new Vector2(1.5f, h * 0.8f));
                for (int i = 0; i < 8; i++) c.Caja(Mat.Gris, o + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 1.3f + Vector3.up * (h * 0.8f + 0.2f), new Vector3(0.5f, 0.45f, 0.3f), 0.05f, new Vector3(0f, i * 45f, 0f));
                c.Revolucion(Mat.Acento, o + Vector3.up * h * 0.8f, Eje.Y, 10, new Vector2(1f, 0f), new Vector2(0f, h * 0.4f));
                c.Caja(Mat.MaderaOscura, o + new Vector3(0f, 0.7f, 1.34f), new Vector3(0.8f, 1.4f, 0.25f), 0.08f);
                for (int i = 0; i < 3; i++) c.Caja(Mat.LuzAmbar, o + Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 1.13f + Vector3.up * h * 0.48f, new Vector3(0.25f, 0.6f, 0.15f), 0.03f, new Vector3(0f, i * 120f, 0f));
            }
            else if (centro == "arco")
            {
                c.Simetrico(s =>
                {
                    c.Caja(piedra, o + new Vector3(s * 1.8f, h * 0.3f, 0f), new Vector3(0.9f, h * 0.6f, 1.1f), 0.12f);
                    c.Caja(Mat.Gris, o + new Vector3(s * 1.8f, h * 0.62f, 0f), new Vector3(1.15f, 0.25f, 1.35f), 0.06f);
                    c.Cable(piedra, 0.42f, 8, o + new Vector3(s * 1.8f, h * 0.65f, 0f), o + new Vector3(s * 1.25f, h * 0.9f, 0f), o + new Vector3(0f, h, 0f));
                });
                c.Caja(Mat.Acento, o + Vector3.up * h, new Vector3(0.9f, 0.9f, 1.2f), 0.2f, new Vector3(0f, 0f, 45f));
                var g = c.NuevoGrupo("Portal", o + Vector3.up * h * 0.45f, Mov.Giro, Vector3.forward, 0.2f);
                c.En(g, () =>
                {
                    Aro(c, Mat.LuzCian, o + Vector3.up * h * 0.45f, 1.1f, 0.14f, Eje.Z, 18);
                    c.Revolucion(Mat.Acento, o + Vector3.up * h * 0.45f, Eje.Z, 8, new Vector2(0f, -0.12f), new Vector2(0.75f, 0f), new Vector2(0f, 0.12f));
                });
            }
            else if (centro == "arbol")
            {
                c.Revolucion(Mat.Madera, o, Eje.Y, 8, new Vector2(1f, 0f), new Vector2(0.45f, 0.6f), new Vector2(0.35f, h * 0.55f));
                for (int i = 0; i < 5; i++)
                {
                    var d = Quaternion.Euler(0f, i * 72f, 0f) * Vector3.forward;
                    var punta = o + d * 1.7f + Vector3.up * (h * 0.7f + (i % 2) * 0.35f);
                    c.Cable(Mat.Madera, 0.17f, 6, o + Vector3.up * h * 0.42f, o + d * 0.9f + Vector3.up * h * 0.52f, punta);
                    c.Esfera(Mat.Acento, punta, 0.95f, 8, 5);
                    c.Cable(Mat.Madera, 0.2f, 5, o + d * 0.5f + Vector3.up * 0.4f, o + d * 1.7f + Vector3.up * 0.03f);
                }
                c.Esfera(Mat.Acento, o + Vector3.up * h * 0.85f, 1.35f, 10, 6);
                c.Esfera(Mat.LuzAmbar, o + new Vector3(0f, h * 0.35f, 0.42f), 0.22f, 8, 4);
            }
            else if (centro == "forja")
            {
                c.Caja(Mat.Gris, o + new Vector3(0f, 0.9f, -0.3f), new Vector3(3f, 1.8f, 2f), 0.2f);
                c.Caja(Mat.Negro, o + new Vector3(0f, 0.7f, 0.72f), new Vector3(1.4f, 1.1f, 0.1f), 0f);
                c.Caja(Mat.Naranja, o + new Vector3(0f, 0.45f, 0.78f), new Vector3(1.2f, 0.55f, 0.08f), 0f);
                c.Cuna(Mat.Acento, o + new Vector3(0f, 2.1f, -0.3f), new Vector3(3.3f, 0.6f, 2.3f));
                c.Simetrico(s => c.Revolucion(Mat.MetalOscuro, o + new Vector3(s * 0.95f, 1.8f, -0.8f), Eje.Y, 8, new Vector2(0.45f, 0f), new Vector2(0.3f, h * 0.6f), new Vector2(0.45f, h * 0.65f)));
                c.Caja(Mat.MetalOscuro, o + new Vector3(0f, 0.3f, 1.5f), new Vector3(0.5f, 0.6f, 0.4f), 0.08f);
                c.Perfil(Mat.Acero, new[] { new Vector2(1.25f, y + 0.6f), new Vector2(1.7f, y + 0.6f), new Vector2(2.05f, y + 0.95f), new Vector2(1.25f, y + 0.95f) }, 0.9f, 0f, 0.9f);
            }
            else if (centro == "piramide")
            {
                for (int i = 0; i < 5; i++)
                {
                    float w = 3.8f - i * 0.65f, al = h / 7f;
                    c.Caja(i % 2 == 0 ? piedra : Mat.Gris, o + Vector3.up * al * (i + 0.5f), new Vector3(w, al, w), 0.08f);
                }
                for (int i = 0; i < 10; i++) c.Caja(Mat.MaderaOscura, o + new Vector3(0f, (i + 0.5f) * h / 14f, 2.15f - (i / 2) * 0.325f - (i % 2) * 0.16f), new Vector3(0.8f, h / 14f, 0.35f), 0f);
                var p = o + Vector3.up * h * 5f / 7f;
                c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.Laton, p + new Vector3(s * 0.4f, 0f, t * 0.4f), p + new Vector3(s * 0.4f, 0.8f, t * 0.4f), 0.08f, 6)));
                c.Revolucion(Mat.Acento, p + Vector3.up * 0.8f, Eje.Y, 4, new Vector2(0.95f, 0f), new Vector2(0f, 0.9f));
                c.Esfera(Mat.LuzAmbar, p + Vector3.up * 0.4f, 0.3f, 10, 5);
            }
            else
            {
                c.Caja(Mat.Gris, o + Vector3.up * 0.45f, new Vector3(2f, 0.9f, 1.5f), 0.12f);
                c.Caja(Mat.Rojo, o + new Vector3(0f, 0.95f, 0.1f), new Vector3(1.3f, 0.18f, 1.2f), 0.06f);
                c.Frente(Mat.Acento, new[] { new Vector2(-1f, y + 0.9f), new Vector2(1f, y + 0.9f), new Vector2(1.25f, y + h * 0.75f), new Vector2(0.55f, y + h * 0.7f), new Vector2(0f, y + h), new Vector2(-0.55f, y + h * 0.7f), new Vector2(-1.25f, y + h * 0.75f) }, 0.4f, -0.6f, 0.95f);
                c.Simetrico(s => { c.Caja(piedra, o + new Vector3(s * 1.05f, 1.15f, 0.05f), new Vector3(0.35f, 0.7f, 1.4f), 0.1f); c.Esfera(Mat.Laton, o + new Vector3(s * 1.05f, 1.6f, 0.7f), 0.24f, 8, 5); });
                c.Cilindro(Mat.LuzCian, o + new Vector3(0f, h * 0.65f, -0.35f), 0.35f, 0.12f, Eje.Z, 10);
            }
            int pilares = f.Entero("pilares", 0);
            for (int i = 0; i < pilares; i++)
            {
                float ang = pilares == 2 ? 90f + i * 180f : i * 360f / pilares + (pilares == 4 ? 45f : 0f);
                var p = Quaternion.Euler(0f, ang, 0f) * Vector3.forward * r * 1.15f;
                c.Caja(Mat.Gris, p + Vector3.up * 0.2f, new Vector3(0.8f, 0.4f, 0.8f), 0.08f, new Vector3(0f, ang, 0f));
                c.Cilindro(piedra, p + Vector3.up * 1.6f, 0.26f, 2.6f, Eje.Y, 8);
                c.Revolucion(Mat.Acento, p + Vector3.up * 2.9f, Eje.Y, 4, new Vector2(0.45f, 0f), new Vector2(0.45f, 0.18f), new Vector2(0f, 0.75f));
            }
            if (adorno == "braseros")
                c.Simetrico(s => c.Simetrico(t =>
                {
                    var p = new Vector3(s * r * 0.95f, 0f, t * r * 0.95f);
                    for (int i = 0; i < 3; i++) c.Barra(Mat.MetalOscuro, p + Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 0.4f, p + Vector3.up * 1.3f, 0.07f, 5);
                    c.Cono(Mat.MetalOscuro, p + Vector3.up * 1.45f, 0.18f, 0.45f, 0.35f, Eje.Y, 8);
                    c.Revolucion(Mat.Naranja, p + Vector3.up * 1.6f, Eje.Y, 6, new Vector2(0.34f, 0f), new Vector2(0.24f, 0.3f), new Vector2(0f, 0.85f));
                }));
            else if (adorno == "estandartes")
                c.Simetrico(s => c.Simetrico(t =>
                {
                    var p = new Vector3(s * r * 1.02f, 0f, t * r * 0.75f);
                    c.Barra(Mat.MaderaOscura, p, p + Vector3.up * 3.8f, 0.09f, 6);
                    c.Barra(Mat.Laton, p + new Vector3(-0.5f, 3.6f, 0f), p + new Vector3(0.5f, 3.6f, 0f), 0.06f, 6);
                    c.Frente(Mat.Acento, new[] { new Vector2(p.x - 0.42f, 3.55f), new Vector2(p.x + 0.42f, 3.55f), new Vector2(p.x + 0.42f, 1.8f), new Vector2(p.x, 2.2f), new Vector2(p.x - 0.42f, 1.8f) }, 0.08f, p.z);
                }));
            else if (adorno == "muros")
                for (int lado = 1; lado < 4; lado++)
                {
                    var ang = new Vector3(0f, lado * 90f, 0f); var q = Quaternion.Euler(ang);
                    c.Caja(piedra, q * new Vector3(0f, 0.7f, r * 1.2f), new Vector3(r * 1.9f, 1.4f, 0.4f), 0.07f, ang);
                    for (int i = -2; i <= 2; i++) c.Caja(Mat.Gris, q * new Vector3(i * r * 0.4f, 1.6f, r * 1.2f), new Vector3(r * 0.22f, 0.4f, 0.45f), 0.05f, ang);
                }
            else if (adorno == "cristales")
                for (int i = 0; i < 7; i++)
                {
                    var d = Quaternion.Euler(0f, i * 51.4f + 20f, 0f) * Vector3.forward;
                    float l = c.Rango(1.1f, 2.1f);
                    c.Revolucion(Mat.Acento, d * r * 1.05f, d * 0.4f + Vector3.up, 5, new Vector2(0.28f, 0f), new Vector2(0.38f, l * 0.7f), new Vector2(0f, l));
                    c.Revolucion(Mat.LuzCian, d * r * 1.05f + Quaternion.Euler(0f, 90f, 0f) * d * 0.45f, d * 0.6f + Vector3.up, 5, new Vector2(0.18f, 0f), new Vector2(0.2f, l * 0.4f), new Vector2(0f, l * 0.6f));
                }
            // estado activado: aro de energia sobre la base y orbes que se encienden
            var activo = c.NuevoGrupo("Activo", new Vector3(0f, y, 0f), Mov.Muestra);
            c.En(activo, () =>
            {
                Aro(c, Mat.LuzAmbar, new Vector3(0f, y + 0.12f, 0f), r * 0.78f, 0.18f, Eje.Y, 20);
                for (int i = 0; i < 4; i++) c.Esfera(Mat.LuzAmbar, Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * r * 0.78f + Vector3.up * (y + 0.9f), 0.22f, 8, 5);
                for (int i = 0; i < 4; i++) c.Barra(Mat.LuzAmbar, Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * r * 0.78f + Vector3.up * (y + 0.1f), Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * r * 0.78f + Vector3.up * (y + 0.9f), 0.05f, 5);
            });
            var restos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(restos, () => { for (int i = 0; i < 8; i++) c.Caja(i % 2 == 0 ? piedra : Mat.Gris, new Vector3(c.Rango(-r, r), y + 0.2f, c.Rango(-r, r)), Vector3.one * c.Rango(0.35f, 0.8f), 0f, new Vector3(c.Rango(0f, 45f), c.Rango(0f, 90f), c.Rango(0f, 45f))); });
            c.Colision(new Vector3(0f, y * 0.5f, 0f), new Vector3(r * 2f, y, r * 2f));
            c.Colision(new Vector3(0f, y + h * 0.5f, 0f), new Vector3(r, h, r));
        }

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
