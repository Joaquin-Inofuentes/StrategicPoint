using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Armas rotativas. E: canos(3..8), envoltura(anillos|carcasa|media|cono), cuerpo(motor|caja|turbina),
    // municion(tambor|caja|mochila|cargador|barril), agarre(asa|palas|culata|empunaduras), montaje(mano|tripode|pedestal|bipode), escudo, mira.
    [FamiliaMil("rotativas", "pesadas")]
    public sealed class Familia_Rotativas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float canon = f.Num("canon_largo", 0.55f);
            int canos = f.Entero("canos", 6);
            var cuerpo = Mat.Acento; var osc = Mat.MetalOscuro;
            string tipo = f.Texto("cuerpo", "motor");
            // cuerpo trasero
            if (tipo == "motor")
            {
                c.Cilindro(cuerpo, new Vector3(0f, 0f, -0.02f), 0.095f, 0.26f, Eje.Z, 14);
                c.Cilindro(osc, new Vector3(0f, 0f, -0.175f), 0.070f, 0.07f, Eje.Z, 12);
                c.Cilindro(osc, new Vector3(0.10f, -0.035f, -0.04f), 0.048f, 0.18f, Eje.Z, 10);
            }
            else if (tipo == "caja")
            {
                c.Caja(cuerpo, new Vector3(0f, 0f, -0.05f), new Vector3(0.18f, 0.19f, 0.34f), 0.028f);
                c.Caja(osc, new Vector3(0f, 0.102f, -0.05f), new Vector3(0.12f, 0.022f, 0.24f), 0.006f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.092f, 0f, -0.08f), new Vector3(0.008f, 0.09f, 0.16f)));
            }
            else
            {
                c.Revolucion(cuerpo, new Vector3(0f, 0f, 0f), Eje.Z, 16, new Vector2(0.04f, -0.30f), new Vector2(0.09f, -0.24f), new Vector2(0.135f, -0.10f), new Vector2(0.135f, 0.05f), new Vector2(0.10f, 0.11f));
                c.Repetir(3, i => c.Anillo(osc, new Vector3(0f, 0f, -0.11f + i * 0.065f), 0.135f, 0.022f, Eje.Z, 16, 5));
            }
            c.Cilindro(osc, new Vector3(0f, 0f, 0.135f), 0.082f, 0.06f, Eje.Z, 14);
            // canos giratorios
            float z0 = 0.16f, z1 = z0 + canon;
            float r = canos <= 3 ? 0.040f : canos <= 4 ? 0.047f : canos <= 6 ? 0.058f : 0.074f;
            float rc = canos <= 3 ? 0.026f : canos <= 6 ? 0.019f : 0.017f;
            string env = f.Texto("envoltura", "anillos");
            var rotor = c.NuevoGrupo("Canos", new Vector3(0f, 0f, z0), Mov.Giro, Vector3.forward, 6f);
            c.En(rotor, () =>
            {
                c.Repetir(canos, i =>
                {
                    float g = i * Mathf.PI * 2f / canos + Mathf.PI * 0.5f;
                    var p = new Vector3(Mathf.Cos(g) * r, Mathf.Sin(g) * r, (z0 + z1) * 0.5f);
                    c.Tubo(Mat.Metal, p, rc, rc * 0.55f, canon, Eje.Z, 8);
                });
                c.Cilindro(osc, new Vector3(0f, 0f, (z0 + z1) * 0.5f), 0.012f, canon, Eje.Z, 6);
                c.Cilindro(osc, new Vector3(0f, 0f, z1 - 0.04f), r + rc + 0.006f, 0.030f, Eje.Z, 14);
                if (env == "anillos") c.Cilindro(osc, new Vector3(0f, 0f, z0 + canon * 0.48f), r + rc + 0.006f, 0.035f, Eje.Z, 14);
            });
            float rext = r + rc + 0.018f;
            if (env == "carcasa")
            {
                c.Tubo(cuerpo, new Vector3(0f, 0f, z0 + canon * 0.36f), rext + 0.008f, rext - 0.008f, canon * 0.70f, Eje.Z, 14);
                c.Repetir(3, i => c.Tubo(osc, new Vector3(0f, 0f, z0 + canon * (0.06f + i * 0.30f)), rext + 0.016f, rext, 0.035f, Eje.Z, 14));
            }
            else if (env == "media")
            {
                c.Casco(cuerpo, 0f, (z0, rext * 2.2f, -rext - 0.045f, -rext + 0.012f, 0.3f), (z0 + canon * 0.55f, rext * 2.0f, -rext - 0.035f, -rext + 0.012f, 0.3f), (z0 + canon * 0.70f, rext, -rext - 0.012f, -rext + 0.012f, 0.3f));
            }
            else if (env == "cono")
                c.Revolucion(cuerpo, new Vector3(0f, 0f, 0f), Eje.Z, 14, new Vector2(rext + 0.075f, z0 - 0.02f), new Vector2(rext + 0.008f, z0 + canon * 0.45f), new Vector2(rext - 0.008f, z0 + canon * 0.45f), new Vector2(rext + 0.055f, z0 - 0.02f));
            c.Boca(new Vector3(0f, r, z1));
            // agarre
            string agarre = f.Texto("agarre", "asa");
            float tope = tipo == "turbina" ? 0.135f : 0.095f;
            if (agarre == "asa")
            {
                c.Cable(osc, 0.016f, 8, new Vector3(0f, tope - 0.02f, -0.12f), new Vector3(0f, tope + 0.11f, -0.08f), new Vector3(0f, tope + 0.11f, 0.09f), new Vector3(0f, 0.06f, 0.14f));
                c.Cilindro(Mat.Goma, new Vector3(0f, tope + 0.11f, 0.005f), 0.024f, 0.11f, Eje.Z, 8);
                c.Perfil(Mat.Negro, new[] { new Vector2(-0.14f, -0.07f), new Vector2(-0.09f, -0.07f), new Vector2(-0.13f, -0.21f), new Vector2(-0.185f, -0.20f) }, 0.042f, 0f, 0.82f);
            }
            else if (agarre == "palas")
            {
                c.Barra(osc, new Vector3(-0.14f, 0f, -0.24f), new Vector3(0.14f, 0f, -0.24f), 0.015f);
                c.Barra(osc, new Vector3(0f, 0f, -0.14f), new Vector3(0f, 0f, -0.24f), 0.030f);
                c.Simetrico(s => c.Cilindro(Mat.Goma, new Vector3(s * 0.14f, 0f, -0.29f), 0.024f, 0.11f, Eje.Z, 8));
            }
            else if (agarre == "culata")
            {
                c.Perfil(Mat.Negro, new[] { new Vector2(-0.14f, -0.07f), new Vector2(-0.09f, -0.07f), new Vector2(-0.13f, -0.21f), new Vector2(-0.185f, -0.20f) }, 0.042f, 0f, 0.82f);
                c.Barra(osc, new Vector3(0f, 0.04f, -0.16f), new Vector3(0f, 0.04f, -0.44f), 0.020f);
                c.Barra(osc, new Vector3(0f, -0.06f, -0.17f), new Vector3(0f, -0.11f, -0.44f), 0.017f);
                c.Caja(Mat.Goma, new Vector3(0f, -0.035f, -0.455f), new Vector3(0.06f, 0.21f, 0.035f), 0.01f);
            }
            else
            {
                c.Perfil(Mat.Negro, new[] { new Vector2(-0.14f, -0.07f), new Vector2(-0.09f, -0.07f), new Vector2(-0.13f, -0.21f), new Vector2(-0.185f, -0.20f) }, 0.042f, 0f, 0.82f);
                c.Barra(osc, new Vector3(0f, -0.07f, 0.13f), new Vector3(0f, -0.14f, 0.20f), 0.016f);
                c.Cilindro(Mat.Goma, new Vector3(0f, -0.18f, 0.20f), 0.026f, 0.11f, Eje.Y, 8);
            }
            // municion
            string mun = f.Texto("municion", "tambor");
            var cargador = c.NuevoGrupo("Cargador", new Vector3(-0.15f, -0.06f, -0.02f));
            c.En(cargador, () =>
            {
                if (mun == "tambor")
                {
                    c.Cilindro(cuerpo, new Vector3(0f, -0.19f, -0.01f), 0.11f, 0.20f, Eje.Z, 16);
                    c.Cilindro(osc, new Vector3(0f, -0.19f, -0.01f), 0.038f, 0.22f, Eje.Z, 10);
                    c.Caja(osc, new Vector3(0f, -0.09f, -0.01f), new Vector3(0.07f, 0.06f, 0.12f), 0.01f);
                }
                else if (mun == "caja")
                {
                    c.Caja(cuerpo, new Vector3(-0.23f, -0.08f, -0.03f), new Vector3(0.16f, 0.22f, 0.24f), 0.02f);
                    c.Caja(osc, new Vector3(-0.13f, -0.09f, -0.03f), new Vector3(0.09f, 0.04f, 0.12f), 0.006f);
                    c.Cable(Mat.Laton, 0.022f, 6, new Vector3(-0.22f, 0.02f, -0.03f), new Vector3(-0.17f, 0.09f, -0.03f), new Vector3(-0.07f, 0.04f, -0.03f));
                }
                else if (mun == "mochila")
                {
                    c.Caja(cuerpo, new Vector3(-0.09f, -0.04f, -0.46f), new Vector3(0.28f, 0.36f, 0.16f), 0.045f);
                    c.Caja(osc, new Vector3(-0.09f, 0.15f, -0.46f), new Vector3(0.20f, 0.04f, 0.12f), 0.01f);
                    c.Barra(osc, new Vector3(-0.03f, -0.02f, -0.40f), new Vector3(-0.03f, -0.02f, -0.18f), 0.024f);
                    c.Cable(Mat.Laton, 0.026f, 6, new Vector3(-0.19f, 0.12f, -0.40f), new Vector3(-0.24f, 0.13f, -0.22f), new Vector3(-0.19f, -0.02f, -0.09f), new Vector3(-0.07f, -0.02f, -0.06f));
                }
                else if (mun == "cargador")
                {
                    c.Caja(cuerpo, new Vector3(0f, tope + 0.11f, -0.14f), new Vector3(0.09f, 0.20f, 0.12f), 0.018f, new Vector3(-10f, 0f, 0f));
                    c.Caja(osc, new Vector3(0f, tope + 0.01f, -0.12f), new Vector3(0.11f, 0.04f, 0.15f), 0.008f);
                }
                else
                {
                    c.Cilindro(cuerpo, new Vector3(-0.19f, -0.04f, -0.05f), 0.11f, 0.30f, Eje.Y, 14);
                    c.Simetrico(s => c.Cilindro(osc, new Vector3(-0.19f, -0.04f + s * 0.10f, -0.05f), 0.118f, 0.025f, Eje.Y, 14));
                    c.Cable(Mat.Laton, 0.022f, 6, new Vector3(-0.19f, 0.11f, -0.05f), new Vector3(-0.14f, 0.15f, -0.05f), new Vector3(-0.07f, 0.05f, -0.05f));
                }
            });
            // montaje
            string montaje = f.Texto("montaje", "mano");
            if (montaje == "tripode")
            {
                c.Cilindro(osc, new Vector3(0f, -0.14f, 0.09f), 0.045f, 0.12f, Eje.Y, 10);
                var pies = new[] { new Vector3(-0.34f, -0.46f, 0.36f), new Vector3(0.34f, -0.46f, 0.36f), new Vector3(0f, -0.46f, -0.34f) };
                foreach (var p in pies)
                {
                    c.Barra(osc, new Vector3(0f, -0.18f, 0.09f), p, 0.022f);
                    c.Cilindro(osc, p, 0.042f, 0.028f, Eje.Y, 8);
                }
            }
            else if (montaje == "pedestal")
            {
                c.Caja(osc, new Vector3(0f, -0.12f, 0.02f), new Vector3(0.16f, 0.05f, 0.14f), 0.01f);
                c.Cilindro(cuerpo, new Vector3(0f, -0.33f, 0.02f), 0.055f, 0.40f, Eje.Y, 12);
                c.Cilindro(osc, new Vector3(0f, -0.54f, 0.02f), 0.24f, 0.05f, Eje.Y, 14);
                c.Repetir(4, i => c.Cuna(cuerpo, new Vector3(0f, -0.46f, 0.02f) + Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, 0f, 0.11f), new Vector3(0.03f, 0.12f, 0.13f), new Vector3(0f, i * 90f + 45f, 0f)));
            }
            else if (montaje == "bipode")
            {
                c.Cilindro(osc, new Vector3(0f, 0f, z1 - 0.10f), rext + 0.006f, 0.04f, Eje.Z, 12);
                c.Simetrico(s =>
                {
                    var pie = new Vector3(s * 0.24f, -0.34f, z1 - 0.06f);
                    c.Barra(osc, new Vector3(s * rext * 0.6f, -rext * 0.6f, z1 - 0.10f), pie, 0.017f);
                    c.Caja(Mat.Goma, pie, new Vector3(0.05f, 0.025f, 0.10f), 0.008f);
                });
            }
            if (f.Si("escudo"))
            {
                c.Simetrico(s => c.Caja(cuerpo, new Vector3(s * (rext + 0.14f), 0.03f, 0.19f), new Vector3(0.25f, 0.36f, 0.025f), 0.008f, new Vector3(0f, s * 14f, 0f)));
                c.Simetrico(s => c.Barra(osc, new Vector3(s * 0.05f, 0f, 0.14f), new Vector3(s * (rext + 0.05f), 0f, 0.19f), 0.016f));
            }
            if (f.Texto("mira") == "tubo")
            {
                c.Tubo(Mat.Negro, new Vector3(0.11f, tope + 0.05f, 0.0f), 0.036f, 0.027f, 0.18f, Eje.Z, 12);
                c.Barra(osc, new Vector3(0.05f, 0.05f, 0f), new Vector3(0.11f, tope + 0.02f, 0f), 0.014f);
            }
            else if (f.Texto("mira") == "aro")
            {
                c.Barra(osc, new Vector3(0.08f, 0.05f, 0.11f), new Vector3(0.13f, tope + 0.06f, 0.11f), 0.009f);
                c.Anillo(osc, new Vector3(0.13f, tope + 0.12f, 0.11f), 0.065f, 0.012f, Eje.Z, 16, 5);
                c.Barra(osc, new Vector3(0.065f, tope + 0.12f, 0.11f), new Vector3(0.195f, tope + 0.12f, 0.11f), 0.005f, 5);
            }
        }
    }
}
