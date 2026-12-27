using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Objetos a recuperar.
    // E: objeto(maletin|capsula|idolo|caliz|tomo|orbe|craneo|corona|cofre|tubo), soporte(nada|atril|columna|cojin|horquillas|caja),
    //    extra(nada|cadena|balizas|campana|patas_rayos).
    [FamiliaMil("reliquias_y_maletines", "objetivos")]
    public sealed class Familia_ReliquiasYMaletines : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string objeto = f.Texto("objeto", "maletin"), soporte = f.Texto("soporte", "nada"), extra = f.Texto("extra", "nada");
            float y = 0f;
            if (soporte == "atril")
            {
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.04f, 0f), new Vector3(0.6f, 0.08f, 0.5f), 0.015f);
                c.Cilindro(Mat.Madera, new Vector3(0f, 0.45f, 0f), 0.07f, 0.8f, Eje.Y, 8);
                c.Caja(Mat.Madera, new Vector3(0f, 0.88f, 0f), new Vector3(0.66f, 0.07f, 0.5f), 0.02f);
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.93f, 0.23f), new Vector3(0.66f, 0.06f, 0.05f), 0.01f);
                y = 0.915f;
            }
            else if (soporte == "columna")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.07f, 0f), new Vector3(0.7f, 0.14f, 0.7f), 0.03f);
                c.Revolucion(Mat.Gris, new Vector3(0f, 0.14f, 0f), Eje.Y, 10, new Vector2(0.24f, 0f), new Vector2(0.17f, 0.1f), new Vector2(0.15f, 0.66f), new Vector2(0.23f, 0.76f));
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.93f, 0f), new Vector3(0.58f, 0.08f, 0.58f), 0.02f);
                y = 0.97f;
            }
            else if (soporte == "cojin")
            {
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.13f, 0f), new Vector3(0.7f, 0.26f, 0.6f), 0.04f);
                c.Caja(Mat.Rojo, new Vector3(0f, 0.31f, 0f), new Vector3(0.62f, 0.14f, 0.52f), 0.065f);
                c.Simetrico(s => c.Simetrico(t => c.Esfera(Mat.Laton, new Vector3(s * 0.31f, 0.29f, t * 0.26f), 0.04f, 6, 4)));
                y = 0.37f;
            }
            else if (soporte == "horquillas")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.04f, 0f), new Vector3(0.9f, 0.08f, 0.45f), 0.02f);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Metal, new Vector3(s * 0.22f, 0.06f, 0f), new Vector3(s * 0.22f, 0.4f, 0f), 0.035f, 6);
                    c.Simetrico(t => c.Barra(Mat.Metal, new Vector3(s * 0.22f, 0.37f, 0f), new Vector3(s * 0.22f, 0.54f, t * 0.15f), 0.028f, 6));
                });
                y = 0.42f;
            }
            else if (soporte == "caja")
            {
                c.Caja(Mat.Oliva, new Vector3(0f, 0.2f, 0f), new Vector3(0.85f, 0.4f, 0.6f), 0.03f);
                c.Simetrico(s => { c.Caja(Mat.MetalOscuro, new Vector3(s * 0.3f, 0.2f, 0f), new Vector3(0.07f, 0.43f, 0.63f), 0.008f); c.Caja(Mat.Metal, new Vector3(s * 0.45f, 0.27f, 0f), new Vector3(0.05f, 0.05f, 0.25f), 0.01f); });
                c.Caja(Mat.Amarillo, new Vector3(0f, 0.25f, 0.31f), new Vector3(0.24f, 0.16f, 0.02f), 0f);
                y = 0.4f;
            }
            float alto = 0.3f;
            var g = c.NuevoGrupo("Reliquia", new Vector3(0f, y, 0f), Mov.Oculta);
            c.En(g, () => alto = Objeto(c, objeto, y));
            if (extra == "cadena")
                c.Simetrico(s =>
                {
                    var a = new Vector3(s * 0.22f, y + 0.08f, 0.1f); var b = new Vector3(s * 0.62f, 0.04f, 0.35f);
                    for (int k = 0; k <= 4; k++) Aro(c, Mat.Acero, Vector3.Lerp(a, b, k / 4f), 0.075f, 0.032f, k % 2 == 0 ? Eje.Y : Eje.Z, 6);
                    c.Caja(Mat.MetalOscuro, b, new Vector3(0.14f, 0.08f, 0.14f), 0.02f);
                });
            else if (extra == "balizas")
            {
                // Losa ritual que une las balizas (y queda cuando se llevan la reliquia).
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.02f, 0f), 0.86f, 0.04f, Eje.Y, 14);
                c.Simetrico(s => c.Simetrico(t =>
                {
                    var p = new Vector3(s * 0.62f, 0f, t * 0.5f);
                    c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.2f, 0.045f, 0.4f, Eje.Y, 6);
                    c.Cupula(Mat.LuzCian, p + Vector3.up * 0.4f, 0.06f, 0.09f, 8, 2);
                }));            }

            else if (extra == "campana")
            {
                float top = y + alto + 0.12f;
                c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.Laton, new Vector3(s * 0.29f, y - 0.02f, t * 0.24f), new Vector3(s * 0.29f, top, t * 0.24f), 0.016f, 5)));
                c.Caja(Mat.Laton, new Vector3(0f, top + 0.02f, 0f), new Vector3(0.66f, 0.05f, 0.56f), 0.015f);
                c.Revolucion(Mat.Laton, new Vector3(0f, top + 0.04f, 0f), Eje.Y, 4, new Vector2(0.4f, 0f), new Vector2(0.05f, 0.18f), new Vector2(0f, 0.28f));
            }
            else if (extra == "patas_rayos")
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, i * 120f + 180f, 0f) * Vector3.forward;
                    c.Cable(Mat.Metal, 0.03f, 5, d * 0.62f + Vector3.up * 0.03f, d * 0.6f + Vector3.up * (y + 0.2f), d * 0.42f + Vector3.up * (y + alto + 0.1f));
                    c.Esfera(Mat.LuzAmbar, d * 0.42f + Vector3.up * (y + alto + 0.12f), 0.07f, 8, 4);
                }
        }

        // Dibuja el objeto apoyado en y; devuelve su alto.
        static float Objeto(ConstructorDePieza c, string objeto, float y)
        {
            Vector3 P(float x, float h, float z = 0f) => new Vector3(x, y + h, z);
            if (objeto == "maletin")
            {
                c.Caja(Mat.Acento, P(0f, 0.22f), new Vector3(0.66f, 0.42f, 0.18f), 0.05f);
                c.Caja(Mat.MetalOscuro, P(0f, 0.22f), new Vector3(0.68f, 0.05f, 0.2f), 0.01f);
                c.Simetrico(s => { c.Caja(Mat.Acero, P(s * 0.22f, 0.3f, 0.095f), new Vector3(0.09f, 0.1f, 0.03f), 0.008f); c.Caja(Mat.MetalOscuro, P(s * 0.32f, 0.22f), new Vector3(0.06f, 0.44f, 0.21f), 0.015f); });
                c.Cable(Mat.MetalOscuro, 0.028f, 6, P(-0.13f, 0.42f), P(-0.1f, 0.53f), P(0.1f, 0.53f), P(0.13f, 0.42f));
                c.Caja(Mat.LuzRoja, P(0f, 0.33f, 0.095f), new Vector3(0.08f, 0.04f, 0.02f), 0f);
                return 0.55f;
            }
            if (objeto == "capsula")
            {
                c.Cilindro(Mat.Vidrio, P(0f, 0.2f), 0.17f, 0.44f, Eje.X, 12);
                c.Cilindro(Mat.LuzVerde, P(0f, 0.2f), 0.075f, 0.5f, Eje.X, 8);
                c.Simetrico(s => { c.Cilindro(Mat.Acento, P(s * 0.3f, 0.2f), 0.2f, 0.16f, Eje.X, 12); c.Cono(Mat.MetalOscuro, P(s * 0.42f, 0.2f), s < 0 ? 0.08f : 0.18f, s < 0 ? 0.18f : 0.08f, 0.09f, Eje.X, 12); });
                for (int i = 0; i < 3; i++) { var d = Quaternion.Euler(i * 120f, 0f, 0f) * Vector3.up * 0.185f; c.Barra(Mat.Acero, P(-0.24f, 0.2f) + d, P(0.24f, 0.2f) + d, 0.02f, 5); }
                return 0.4f;
            }
            if (objeto == "idolo")
            {
                c.Caja(Mat.MaderaOscura, P(0f, 0.05f), new Vector3(0.36f, 0.1f, 0.3f), 0.02f);
                c.Revolucion(Mat.Acento, P(0f, 0.1f), Eje.Y, 8, new Vector2(0.15f, 0f), new Vector2(0.09f, 0.16f), new Vector2(0.13f, 0.28f), new Vector2(0.06f, 0.33f));
                c.Caja(Mat.Acento, P(0f, 0.55f), new Vector3(0.32f, 0.26f, 0.22f), 0.07f);
                c.Frente(Mat.Acento, new[] { new Vector2(-0.3f, y + 0.66f), new Vector2(-0.18f, y + 0.6f), new Vector2(0.18f, y + 0.6f), new Vector2(0.3f, y + 0.66f), new Vector2(0.24f, y + 0.92f), new Vector2(0.09f, y + 0.74f), new Vector2(0f, y + 0.96f), new Vector2(-0.09f, y + 0.74f), new Vector2(-0.24f, y + 0.92f) }, 0.08f, -0.03f);
                c.Simetrico(s => { c.Caja(Mat.LuzRoja, P(s * 0.075f, 0.58f, 0.115f), new Vector3(0.065f, 0.05f, 0.02f), 0f); c.Barra(Mat.Acento, P(s * 0.11f, 0.36f), P(s * 0.05f, 0.24f, 0.13f), 0.035f, 6); });
                c.Caja(Mat.Negro, P(0f, 0.48f, 0.115f), new Vector3(0.14f, 0.035f, 0.02f), 0f);
                return 0.96f;
            }
            if (objeto == "caliz")
            {
                c.Revolucion(Mat.Acento, P(0f, 0f), Eje.Y, 14, new Vector2(0.19f, 0f), new Vector2(0.17f, 0.04f), new Vector2(0.05f, 0.09f), new Vector2(0.04f, 0.24f), new Vector2(0.08f, 0.29f), new Vector2(0.04f, 0.34f), new Vector2(0.12f, 0.38f), new Vector2(0.22f, 0.5f), new Vector2(0.24f, 0.68f), new Vector2(0.21f, 0.68f), new Vector2(0.19f, 0.54f), new Vector2(0f, 0.48f));
                c.Cilindro(Mat.LuzRoja, P(0f, 0.62f), 0.2f, 0.02f, Eje.Y, 14);
                c.Simetrico(s => c.Cable(Mat.Acento, 0.024f, 5, P(s * 0.22f, 0.62f), P(s * 0.34f, 0.56f), P(s * 0.3f, 0.42f), P(s * 0.13f, 0.39f)));
                return 0.68f;
            }
            if (objeto == "tomo")
            {
                c.Simetrico(s =>
                {
                    var ang = new Vector3(0f, 0f, s * 12f);
                    c.Caja(Mat.Acento, P(s * 0.17f, 0.07f), new Vector3(0.34f, 0.04f, 0.44f), 0.012f, ang);
                    c.Caja(Mat.Blanco, P(s * 0.165f, 0.11f), new Vector3(0.3f, 0.06f, 0.4f), 0.015f, ang);
                    for (int i = 0; i < 4; i++) c.Caja(Mat.Negro, P(s * 0.17f, 0.143f, -0.12f + i * 0.08f), new Vector3(0.22f, 0.012f, 0.025f), 0f, ang);
                });
                c.Barra(Mat.Laton, P(0f, 0.06f, -0.22f), P(0f, 0.06f, 0.22f), 0.035f, 6);
                c.Caja(Mat.Rojo, P(0.03f, 0.03f, 0.27f), new Vector3(0.05f, 0.015f, 0.14f), 0f, new Vector3(25f, 0f, 0f));
                c.Revolucion(Mat.LuzCian, P(0f, 0.25f), Eje.Y, 4, new Vector2(0f, 0f), new Vector2(0.09f, 0.13f), new Vector2(0f, 0.3f));
                return 0.55f;
            }
            if (objeto == "orbe")
            {
                c.Revolucion(Mat.Laton, P(0f, 0f), Eje.Y, 10, new Vector2(0.18f, 0f), new Vector2(0.08f, 0.07f), new Vector2(0.14f, 0.15f));
                c.Esfera(Mat.Acento, P(0f, 0.36f), 0.23f, 14, 8);
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward;
                    c.Cable(Mat.Laton, 0.022f, 5, P(0f, 0.12f) + d * 0.11f, P(0f, 0.24f) + d * 0.25f, P(0f, 0.42f) + d * 0.26f);
                }
                return 0.6f;
            }
            if (objeto == "craneo")
            {
                c.Esfera(Mat.Acento, P(0f, 0.32f, -0.03f), 0.24f, 12, 8);
                c.Caja(Mat.Acento, P(0f, 0.13f, 0.1f), new Vector3(0.26f, 0.18f, 0.2f), 0.05f);
                c.Caja(Mat.Acento, P(0f, 0.03f, 0.08f), new Vector3(0.22f, 0.06f, 0.2f), 0.02f);
                c.Simetrico(s =>
                {
                    c.Cilindro(Mat.Negro, P(s * 0.09f, 0.3f, 0.19f), 0.065f, 0.05f, Eje.Z, 8);
                    c.Cilindro(Mat.LuzVerde, P(s * 0.09f, 0.3f, 0.215f), 0.028f, 0.01f, Eje.Z, 8);
                    c.Revolucion(Mat.Laton, P(s * 0.18f, 0.44f), new Vector3(s, 1f, 0f), 6, new Vector2(0.065f, 0f), new Vector2(0.04f, 0.18f), new Vector2(0f, 0.34f));
                });
                for (int i = -2; i <= 2; i++) c.Caja(Mat.Blanco, P(i * 0.045f, 0.075f, 0.195f), new Vector3(0.028f, 0.06f, 0.02f), 0f);
                return 0.7f;
            }
            if (objeto == "corona")
            {
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f;
                    var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 0.24f;
                    c.Caja(Mat.Acento, P(0f, 0.08f) + d, new Vector3(0.135f, 0.15f, 0.04f), 0.01f, new Vector3(0f, a, 0f));
                    if (i % 2 == 0)
                    {
                        c.Revolucion(Mat.Acento, P(0f, 0.14f) + d, Eje.Y, 4, new Vector2(0.06f, 0f), new Vector2(0f, 0.22f));
                        c.Esfera(i % 4 == 0 ? Mat.LuzRoja : Mat.LuzCian, P(0f, 0.08f) + d * 1.12f, 0.035f, 6, 4);
                    }
                }
                c.Cupula(Mat.Rojo, P(0f, 0.06f), 0.21f, 0.2f, 10, 3);
                return 0.38f;
            }
            if (objeto == "cofre")
            {
                c.Caja(Mat.Acento, P(0f, 0.15f), new Vector3(0.6f, 0.3f, 0.38f), 0.03f);
                c.Perfil(Mat.Acento, new[] { new Vector2(-0.19f, y + 0.3f), new Vector2(0.19f, y + 0.3f), new Vector2(0.16f, y + 0.42f), new Vector2(0.07f, y + 0.48f), new Vector2(-0.07f, y + 0.48f), new Vector2(-0.16f, y + 0.42f) }, 0.6f, 0f, 0.96f);
                c.Simetrico(s => { c.Caja(Mat.Laton, P(s * 0.2f, 0.16f), new Vector3(0.06f, 0.34f, 0.4f), 0.008f); c.Barra(Mat.Laton, P(s * 0.3f, 0.2f, -0.09f), P(s * 0.3f, 0.2f, 0.09f), 0.03f, 6); });
                c.Caja(Mat.Laton, P(0f, 0.28f, 0.2f), new Vector3(0.11f, 0.13f, 0.03f), 0.01f);
                c.Caja(Mat.Laton, P(0f, 0.56f), new Vector3(0.05f, 0.18f, 0.05f), 0.008f);
                c.Caja(Mat.Laton, P(0f, 0.58f), new Vector3(0.15f, 0.045f, 0.045f), 0.008f);
                return 0.66f;
            }
            // tubo portaplanos, parado
            c.Cilindro(Mat.MetalOscuro, P(0f, 0.04f), 0.17f, 0.08f, Eje.Y, 10);
            c.Cilindro(Mat.Acento, P(0f, 0.44f), 0.11f, 0.75f, Eje.Y, 10);
            c.Cilindro(Mat.Laton, P(0f, 0.3f), 0.125f, 0.07f, Eje.Y, 10);
            c.Cilindro(Mat.Laton, P(0f, 0.68f), 0.125f, 0.07f, Eje.Y, 10);
            c.Cilindro(Mat.MetalOscuro, P(0f, 0.86f), 0.14f, 0.1f, Eje.Y, 10);
            c.Cable(Mat.Cuero, 0.022f, 5, P(0.11f, 0.68f), P(0.24f, 0.6f), P(0.24f, 0.36f), P(0.11f, 0.3f));
            c.Caja(Mat.Blanco, P(0.04f, 0.98f), new Vector3(0.12f, 0.16f, 0.02f), 0f, new Vector3(0f, 25f, -15f));
            return 1.05f;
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
