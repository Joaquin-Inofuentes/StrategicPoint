using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Nucleos, cristales y reactores.
    // E: nucleo(cristal|racimo|esfera|columna|toro|cubo|huevo), soporte(pedestal|garras|jaula|pilares|portico|tanques|cuna),
    //    anillos(0..3), conductos(0..4), corona(nada|tapa|puas|chimenea).
    [FamiliaMil("nucleos_y_reactores", "objetivos")]
    public sealed class Familia_NucleosYReactores : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string nucleo = f.Texto("nucleo", "cristal"), soporte = f.Texto("soporte", "pedestal"), corona = f.Texto("corona", "nada");
            float h = f.Num("alto", 2.4f);
            var brillo = nucleo == "esfera" || nucleo == "toro" ? Mat.LuzCian : nucleo == "columna" ? Mat.LuzVerde : Mat.Acento;
            float yc = h * 0.6f, rn = h * 0.2f;
            var centro = new Vector3(0f, yc, 0f);
            float top = yc + rn * 1.5f;
            if (soporte == "pedestal")
            {
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 8, new Vector2(h * 0.36f, 0f), new Vector2(h * 0.3f, h * 0.12f), new Vector2(h * 0.16f, h * 0.18f), new Vector2(h * 0.2f, h * 0.3f), new Vector2(h * 0.24f, h * 0.34f));
                Aro(c, Mat.Laton, new Vector3(0f, h * 0.34f, 0f), h * 0.2f, h * 0.035f, Eje.Y, 14, 4);
            }
            else if (soporte == "garras")
            {
                c.Cilindro(Mat.Hormigon, new Vector3(0f, h * 0.05f, 0f), h * 0.42f, h * 0.1f, Eje.Y, 14);
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward * h;
                    c.Cable(Mat.Metal, h * 0.04f, 6, d * 0.34f + Vector3.up * h * 0.1f, d * 0.42f + Vector3.up * h * 0.42f, d * 0.31f + Vector3.up * h * 0.68f, d * 0.16f + Vector3.up * h * 0.74f);
                    c.Caja(Mat.MetalOscuro, d * 0.36f + Vector3.up * h * 0.14f, new Vector3(h * 0.14f, h * 0.12f, h * 0.14f), h * 0.02f, new Vector3(0f, i * 90f + 45f, 0f));
                }
                c.Cono(Mat.MetalOscuro, new Vector3(0f, h * 0.2f, 0f), h * 0.18f, h * 0.08f, h * 0.2f, Eje.Y, 10);
            }
            else if (soporte == "jaula")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h * 0.1f, 0f), h * 0.36f, h * 0.2f, Eje.Y, 12);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h * 0.92f, 0f), h * 0.3f, h * 0.1f, Eje.Y, 12);
                for (int i = 0; i < 6; i++)
                {
                    var d = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * h * 0.29f;
                    c.Barra(Mat.Amarillo, d + Vector3.up * h * 0.18f, d + Vector3.up * h * 0.9f, h * 0.022f, 6);
                }
                top = h * 0.97f;
            }
            else if (soporte == "pilares")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, h * 0.06f, 0f), new Vector3(h * 0.95f, h * 0.12f, h * 0.95f), h * 0.02f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h * 0.2f, 0f), h * 0.17f, h * 0.18f, Eje.Y, 10);
                c.Simetrico(sx => c.Simetrico(sz =>
                {
                    var p = new Vector3(sx * h * 0.37f, 0f, sz * h * 0.37f);
                    c.Caja(Mat.Gris, p + Vector3.up * h * 0.45f, new Vector3(h * 0.13f, h * 0.7f, h * 0.13f), h * 0.02f);
                    c.Cupula(Mat.LuzAmbar, p + Vector3.up * h * 0.8f, h * 0.06f, h * 0.07f, 8, 2);
                    c.Barra(Mat.Acero, p + Vector3.up * h * 0.7f, new Vector3(sx * h * 0.14f, yc, sz * h * 0.14f), h * 0.018f, 6);
                }));
            }
            else if (soporte == "portico")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, h * 0.06f, 0f), new Vector3(h * 1.1f, h * 0.12f, h * 0.45f), h * 0.02f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Metal, new Vector3(s * h * 0.46f, h * 0.55f, 0f), new Vector3(h * 0.12f, h * 0.9f, h * 0.2f), h * 0.02f);
                    c.Barra(Mat.Metal, new Vector3(s * h * 0.46f, h * 0.55f, 0f), new Vector3(s * h * 0.55f, h * 0.1f, 0f), h * 0.04f, 6);
                    c.Cono(Mat.Laton, new Vector3(s * h * 0.34f, yc, 0f), s > 0 ? h * 0.02f : h * 0.07f, s > 0 ? h * 0.07f : h * 0.02f, h * 0.14f, Eje.X, 8);
                });
                c.Caja(Mat.Amarillo, new Vector3(0f, h * 1.02f, 0f), new Vector3(h * 1.05f, h * 0.12f, h * 0.22f), h * 0.02f);
                c.Barra(Mat.Acero, new Vector3(0f, h * 0.98f, 0f), new Vector3(0f, yc + rn, 0f), h * 0.03f, 6);
                top = h * 1.08f;
            }
            else if (soporte == "tanques")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, h * 0.05f, 0f), new Vector3(h * 1.3f, h * 0.1f, h * 0.7f), h * 0.02f);
                c.Simetrico(s =>
                {
                    float x = s * h * 0.46f;
                    c.Cilindro(Mat.Gris, new Vector3(x, h * 0.4f, 0f), h * 0.17f, h * 0.62f, Eje.Y, 12);
                    c.Cupula(Mat.Gris, new Vector3(x, h * 0.71f, 0f), h * 0.17f, h * 0.1f, 12, 3);
                    c.Cilindro(Mat.Amarillo, new Vector3(x, h * 0.5f, 0f), h * 0.18f, h * 0.07f, Eje.Y, 12);
                    c.Cable(Mat.Acero, h * 0.035f, 6, new Vector3(x, h * 0.8f, 0f), new Vector3(x, h * 0.92f, 0f), new Vector3(x * 0.3f, h * 0.92f, 0f), new Vector3(x * 0.2f, yc + rn * 0.5f, 0f));
                });
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h * 0.25f, 0f), h * 0.2f, h * 0.3f, Eje.Y, 10);
                top = h * 0.95f;
            }
            else
            {
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, h * 0.05f, s * h * 0.25f), new Vector3(h * 0.9f, h * 0.1f, h * 0.12f), h * 0.02f);
                    c.Frente(Mat.Metal, new[] { new Vector2(-h * 0.36f, h * 0.08f), new Vector2(h * 0.36f, h * 0.08f), new Vector2(h * 0.36f, h * 0.55f), new Vector2(h * 0.24f, h * 0.55f), new Vector2(h * 0.14f, h * 0.36f), new Vector2(-h * 0.14f, h * 0.36f), new Vector2(-h * 0.24f, h * 0.55f), new Vector2(-h * 0.36f, h * 0.55f) }, h * 0.1f, s * h * 0.25f);
                });
                c.Caja(Mat.Amarillo, new Vector3(0f, h * 0.18f, 0f), new Vector3(h * 0.3f, h * 0.16f, h * 0.45f), h * 0.02f);
                yc = h * 0.58f; centro.y = yc; top = yc + rn * 1.4f;
            }
            // nucleo en su grupo (gira) + restos al destruirse
            var g = c.NuevoGrupo("Nucleo", centro, Mov.Giro, Vector3.up, f.Num("giro", 0.2f));
            c.En(g, () =>
            {
                if (nucleo == "cristal") c.Revolucion(brillo, centro, Eje.Y, 6, new Vector2(0f, -rn * 1.6f), new Vector2(rn, -rn * 0.5f), new Vector2(rn * 0.85f, rn * 0.6f), new Vector2(0f, rn * 1.6f));
                else if (nucleo == "racimo")
                {
                    for (int i = 0; i < 6; i++)
                    {
                        var d = i == 0 ? Vector3.up : Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 0.55f, 0.85f);
                        float l = rn * (i == 0 ? 2f : 1.4f + (i % 3) * 0.3f);
                        c.Revolucion(i % 2 == 0 ? brillo : Mat.LuzCian, centro - Vector3.up * rn * 0.6f, d, 5, new Vector2(rn * 0.2f, 0f), new Vector2(rn * 0.36f, l * 0.7f), new Vector2(0f, l));
                    }
                }
                else if (nucleo == "esfera") { c.Esfera(brillo, centro, rn, 14, 8); Aro(c, Mat.MetalOscuro, centro, rn, rn * 0.2f, Eje.Y, 14, 4); Aro(c, Mat.MetalOscuro, centro, rn, rn * 0.2f, Eje.Z, 14, 4); }
                else if (nucleo == "columna")
                {
                    c.Cilindro(brillo, centro, rn * 0.6f, rn * 2.6f, Eje.Y, 10);
                    for (int i = -1; i <= 1; i++) c.Cilindro(Mat.Acento, centro + Vector3.up * i * rn * 1.05f, rn * 0.9f, rn * 0.3f, Eje.Y, 12);
                }
                else if (nucleo == "toro")
                {
                    Aro(c, Mat.Acento, centro, rn * 1.15f, rn * 0.75f, Eje.Z, 14, 8);
                    for (int i = 0; i < 6; i++) c.Caja(Mat.MetalOscuro, centro + Quaternion.Euler(0f, 0f, i * 60f) * Vector3.up * rn * 1.15f, new Vector3(rn * 0.35f, rn * 0.95f, rn * 0.95f), rn * 0.08f, new Vector3(0f, 0f, i * 60f));
                    c.Esfera(brillo, centro, rn * 0.38f, 10, 5);
                }
                else if (nucleo == "cubo")
                {
                    var q = new Vector3(45f, 0f, 35f);
                    c.Caja(Mat.MetalOscuro, centro, Vector3.one * rn * 1.5f, rn * 0.15f, q);
                    for (int i = 0; i < 3; i++) { var t = Vector3.one * rn * 0.9f; t[i] = rn * 1.62f; c.Caja(brillo, centro, t, 0f, q); }
                }
                else
                {
                    c.Revolucion(brillo, centro, Eje.Y, 12, new Vector2(0f, -rn * 1.3f), new Vector2(rn * 0.8f, -rn), new Vector2(rn * 1.02f, -rn * 0.2f), new Vector2(rn * 0.75f, rn * 0.8f), new Vector2(0f, rn * 1.4f));
                    Aro(c, Mat.Laton, centro - Vector3.up * rn * 0.2f, rn * 1.03f, rn * 0.18f, Eje.Y, 12, 4);
                }
            });
            int anillos = f.Entero("anillos", 0);
            for (int i = 0; i < anillos; i++)
            {
                var a = c.NuevoGrupo("Aro" + i, centro, Mov.Giro, i == 1 ? Vector3.forward : Vector3.right, 0.3f + i * 0.15f);
                c.En(a, () => Aro(c, i == 1 ? Mat.Laton : Mat.Acero, centro, rn * (1.65f + i * 0.22f), rn * 0.14f, i == 0 ? Eje.Y : i == 1 ? Eje.Z : Eje.X, 18, 4));
            }
            int conductos = f.Entero("conductos", 0);
            for (int i = 0; i < conductos; i++)
            {
                var d = Quaternion.Euler(0f, 90f + i * (conductos == 2 ? 180f : 360f / conductos), 0f) * Vector3.forward * h;
                c.Cable(Mat.Negro, h * 0.04f, 6, d * 0.2f + Vector3.up * h * 0.16f, d * 0.46f + Vector3.up * h * 0.3f, d * 0.6f + Vector3.up * h * 0.05f);
                c.Caja(Mat.Metal, d * 0.62f + Vector3.up * h * 0.07f, new Vector3(h * 0.14f, h * 0.14f, h * 0.14f), h * 0.02f, new Vector3(0f, 90f + i * (conductos == 2 ? 180f : 360f / conductos), 0f));
            }
            if (corona == "tapa")
            {
                c.Revolucion(Mat.MetalOscuro, new Vector3(0f, top, 0f), Eje.Y, 10, new Vector2(h * 0.26f, 0f), new Vector2(h * 0.3f, h * 0.06f), new Vector2(h * 0.1f, h * 0.18f), new Vector2(0f, h * 0.19f));
                if (soporte == "pedestal" || soporte == "cuna") c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * h * 0.26f, soporte == "cuna" ? h * 0.5f : h * 0.3f, -h * 0.05f), new Vector3(s * h * 0.24f, top + h * 0.04f, 0f), h * 0.03f, 6));
            }
            else if (corona == "puas")
                for (int i = 0; i < 5; i++)
                {
                    var d = Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 0f, h * 0.24f);
                    c.Barra(Mat.MetalOscuro, d + Vector3.up * (top - h * 0.04f), d * 1.5f + Vector3.up * (top + h * 0.22f), h * 0.028f, 5);
                    c.Barra(Mat.MetalOscuro, d + Vector3.up * (top - h * 0.04f), Vector3.up * (top - h * 0.04f), h * 0.02f, 5);
                }
            else if (corona == "chimenea")
            {
                c.Revolucion(Mat.Gris, new Vector3(0f, top, 0f), Eje.Y, 12, new Vector2(h * 0.3f, 0f), new Vector2(h * 0.18f, h * 0.2f), new Vector2(h * 0.23f, h * 0.42f), new Vector2(h * 0.18f, h * 0.42f), new Vector2(h * 0.13f, h * 0.2f));
                Aro(c, Mat.Rojo, new Vector3(0f, top + h * 0.34f, 0f), h * 0.215f, h * 0.05f, Eje.Y, 12, 4);
            }
            var restos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(restos, () => { for (int i = 0; i < 7; i++) c.Caja(i % 2 == 0 ? Mat.MetalOscuro : brillo, new Vector3(c.Rango(-0.45f, 0.45f) * h, h * 0.05f, c.Rango(-0.45f, 0.45f) * h), Vector3.one * c.Rango(0.07f, 0.14f) * h, 0f, new Vector3(c.Rango(0f, 45f), c.Rango(0f, 90f), c.Rango(0f, 45f))); });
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
