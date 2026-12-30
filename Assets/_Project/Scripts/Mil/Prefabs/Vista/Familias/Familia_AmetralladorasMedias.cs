using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Ametralladoras medias sobre tripode corto. E: tripode(clasico|bajo|alto|trineo|pivote), canon(agua|perforado|aletas|pesado),
    // escudo(no|plano|alas|redondo), agarre(palas|culata|mariposa), caja(lateral|tambor|balde|canasta), mira(alza|tubo|aro), deposito.
    [FamiliaMil("ametralladoras_medias", "pesadas")]
    public sealed class Familia_AmetralladorasMedias : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float canon = f.Num("canon_largo", 0.55f);
            var cuerpo = Mat.Acento; var osc = Mat.MetalOscuro;
            string tri = f.Texto("tripode", "clasico");
            float y = tri == "bajo" ? 0.28f : tri == "alto" ? 0.66f : tri == "trineo" ? 0.30f : 0.42f;   // eje del canon
            float cabeza = y - 0.10f;
            // soporte
            if (tri == "trineo")
            {
                c.Simetrico(s =>
                {
                    c.Cable(osc, 0.020f, 8, new Vector3(s * 0.17f, 0.11f, 0.42f), new Vector3(s * 0.17f, 0.02f, 0.30f), new Vector3(s * 0.17f, 0.02f, -0.45f));
                    c.Barra(osc, new Vector3(s * 0.17f, 0.02f, 0.18f), new Vector3(0f, cabeza, 0f), 0.017f);
                    c.Barra(osc, new Vector3(s * 0.17f, 0.02f, -0.28f), new Vector3(0f, cabeza, 0f), 0.017f);
                });
                c.Barra(osc, new Vector3(-0.17f, 0.02f, -0.45f), new Vector3(0.17f, 0.02f, -0.45f), 0.018f);
                c.Barra(osc, new Vector3(-0.17f, 0.02f, 0.30f), new Vector3(0.17f, 0.02f, 0.30f), 0.018f);
            }
            else if (tri == "pivote")
            {
                c.Cilindro(osc, new Vector3(0f, 0.025f, 0f), 0.22f, 0.05f, Eje.Y, 14);
                c.Cono(cuerpo, new Vector3(0f, cabeza * 0.5f + 0.02f, 0f), 0.10f, 0.045f, cabeza - 0.04f, Eje.Y, 12);
            }
            else
            {
                float abre = tri == "bajo" ? 0.46f : tri == "alto" ? 0.34f : 0.34f;
                var pies = new[] { new Vector3(-abre, 0.015f, 0.22f), new Vector3(abre, 0.015f, 0.22f), new Vector3(0f, 0.015f, -abre - 0.18f) };
                foreach (var p in pies)
                {
                    c.Barra(osc, new Vector3(0f, cabeza, 0f), p, 0.022f);
                    c.Cilindro(osc, p, 0.045f, 0.028f, Eje.Y, 8);
                }
                if (tri == "alto")
                {
                    c.Repetir(3, i => c.Barra(Mat.Metal, pies[i] * 0.5f + new Vector3(0f, cabeza * 0.5f, 0f), pies[(i + 1) % 3] * 0.5f + new Vector3(0f, cabeza * 0.5f, 0f), 0.009f, 6));
                }
                if (tri == "clasico")
                {
                    var atras = pies[2] * 0.55f + new Vector3(0f, cabeza * 0.45f, 0f);
                    c.Caja(Mat.Cuero, atras + new Vector3(0f, 0.03f, 0f), new Vector3(0.16f, 0.04f, 0.14f), 0.015f);
                }
            }
            c.Cilindro(Mat.Metal, new Vector3(0f, cabeza, 0f), 0.055f, 0.06f, Eje.Y, 10);
            c.Simetrico(s => c.Caja(osc, new Vector3(s * 0.058f, y - 0.05f, 0f), new Vector3(0.018f, 0.11f, 0.06f), 0.005f));
            c.Caja(osc, new Vector3(0f, y - 0.085f, 0f), new Vector3(0.13f, 0.03f, 0.06f), 0.006f);
            // receptor
            c.Caja(cuerpo, new Vector3(0f, y, -0.02f), new Vector3(0.095f, 0.12f, 0.40f), 0.014f);
            c.Caja(osc, new Vector3(0f, y + 0.07f, 0.02f), new Vector3(0.085f, 0.028f, 0.22f), 0.008f);
            // canon
            float z0 = 0.18f, z1 = z0 + canon;
            c.Cilindro(Mat.Metal, new Vector3(0f, y, (z0 + z1) * 0.5f), 0.022f, canon, Eje.Z, 10);
            string tipo = f.Texto("canon", "pesado");
            if (tipo == "agua")
            {
                c.Cilindro(cuerpo, new Vector3(0f, y, z0 + canon * 0.44f), 0.078f, canon * 0.82f, Eje.Z, 16);
                c.Simetrico(s => c.Cilindro(osc, new Vector3(0f, y, z0 + canon * (0.44f + s * 0.39f)), 0.085f, 0.035f, Eje.Z, 16));
                c.Cable(Mat.Goma, 0.014f, 6, new Vector3(0.04f, y - 0.06f, z1 - 0.12f), new Vector3(0.20f, 0.06f, z1 - 0.15f), new Vector3(0.25f, 0.05f, 0.25f));
                c.Caja(cuerpo, new Vector3(0.27f, 0.075f, 0.18f), new Vector3(0.11f, 0.15f, 0.15f), 0.03f);
            }
            else if (tipo == "perforado")
            {
                c.Tubo(osc, new Vector3(0f, y, z0 + canon * 0.36f), 0.052f, 0.038f, canon * 0.70f, Eje.Z, 10);
                c.Repetir(5, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.049f, y, z0 + canon * (0.08f + i * 0.13f)), new Vector3(0.007f, 0.030f, canon * 0.07f))));
            }
            else if (tipo == "aletas")
            {
                c.Repetir(10, i => c.Cilindro(osc, new Vector3(0f, y, z0 + 0.02f + i * canon * 0.055f), 0.060f - i * 0.0018f, canon * 0.025f, Eje.Z, 12));
                c.Cilindro(cuerpo, new Vector3(0f, y, z0 + canon * 0.60f), 0.032f, 0.06f, Eje.Z, 10);
            }
            else
            {
                c.Cilindro(osc, new Vector3(0f, y, z0 + canon * 0.18f), 0.040f, canon * 0.36f, Eje.Z, 10);
                c.Cable(Mat.Negro, 0.012f, 6, new Vector3(0f, y + 0.02f, z0 + 0.08f), new Vector3(0f, y + 0.13f, z0 + 0.12f), new Vector3(0f, y + 0.13f, z0 + 0.24f), new Vector3(0f, y + 0.02f, z0 + 0.27f));
            }
            c.Cono(osc, new Vector3(0f, y, z1 + 0.035f), 0.026f, 0.046f, 0.08f, Eje.Z, 10);
            c.Boca(new Vector3(0f, y, z1 + 0.075f));
            // agarre trasero
            string agarre = f.Texto("agarre", "palas");
            if (agarre == "palas")
            {
                c.Simetrico(s => c.Cable(osc, 0.010f, 6, new Vector3(s * 0.035f, y + 0.03f, -0.22f), new Vector3(s * 0.075f, y + 0.035f, -0.29f), new Vector3(s * 0.075f, y - 0.075f, -0.29f), new Vector3(s * 0.035f, y - 0.04f, -0.22f)));
                c.Simetrico(s => c.Cilindro(Mat.Madera, new Vector3(s * 0.075f, y - 0.02f, -0.29f), 0.022f, 0.09f, Eje.Y, 8));
            }
            else if (agarre == "culata")
            {
                c.Perfil(Mat.Madera, new[] { new Vector2(-0.21f, y + 0.035f), new Vector2(-0.50f, y + 0.040f), new Vector2(-0.51f, y - 0.13f), new Vector2(-0.45f, y - 0.13f), new Vector2(-0.30f, y - 0.035f), new Vector2(-0.21f, y - 0.035f) }, 0.06f, 0f, 0.82f);
                c.Perfil(Mat.Negro, new[] { new Vector2(-0.16f, y - 0.055f), new Vector2(-0.11f, y - 0.055f), new Vector2(-0.145f, y - 0.17f), new Vector2(-0.20f, y - 0.16f) }, 0.04f, 0f, 0.82f);
            }
            else
            {
                c.Barra(osc, new Vector3(0f, y, -0.21f), new Vector3(0f, y, -0.30f), 0.022f);
                c.Barra(osc, new Vector3(-0.19f, y, -0.30f), new Vector3(0.19f, y, -0.30f), 0.016f);
                c.Simetrico(s => c.Cilindro(Mat.Goma, new Vector3(s * 0.19f, y, -0.30f), 0.028f, 0.09f, Eje.Y, 10));
            }
            // municion y cinta (lado izquierdo)
            string caja = f.Texto("caja", "lateral");
            var cargador = c.NuevoGrupo("Cargador", new Vector3(-0.14f, y - 0.05f, 0.02f));
            c.En(cargador, () =>
            {
                float yc = y - 0.055f;
                if (caja == "lateral")
                {
                    c.Caja(cuerpo, new Vector3(-0.135f, yc, 0.03f), new Vector3(0.11f, 0.15f, 0.19f), 0.014f);
                    c.Caja(osc, new Vector3(-0.09f, y - 0.08f, 0.03f), new Vector3(0.06f, 0.02f, 0.12f), 0.004f);
                }
                else if (caja == "tambor")
                {
                    c.Cilindro(cuerpo, new Vector3(-0.145f, yc, 0.03f), 0.125f, 0.085f, Eje.X, 16);
                    c.Cilindro(osc, new Vector3(-0.145f, yc, 0.03f), 0.045f, 0.10f, Eje.X, 10);
                    c.Caja(osc, new Vector3(-0.075f, yc + 0.02f, 0.03f), new Vector3(0.07f, 0.04f, 0.08f), 0.006f);
                }
                else if (caja == "canasta")
                {
                    c.Caja(cuerpo, new Vector3(0f, y + 0.165f, 0.02f), new Vector3(0.12f, 0.11f, 0.15f), 0.022f);
                    c.Caja(osc, new Vector3(0f, y + 0.10f, 0.02f), new Vector3(0.05f, 0.04f, 0.09f), 0.006f);
                }
                else
                {
                    var suelo = new Vector3(-0.30f, 0.09f, 0.06f);
                    c.Caja(cuerpo, suelo, new Vector3(0.16f, 0.18f, 0.24f), 0.018f);
                    c.Cable(Mat.Laton, 0.018f, 6, suelo + new Vector3(0.02f, 0.08f, 0f), new Vector3(-0.22f, y - 0.02f, 0.03f), new Vector3(-0.13f, y + 0.05f, 0.03f), new Vector3(-0.045f, y + 0.04f, 0.03f));
                }
                if (caja == "lateral" || caja == "tambor")
                    c.Cable(Mat.Laton, 0.018f, 6, new Vector3(-0.14f, yc + 0.06f, 0.03f), new Vector3(-0.11f, y + 0.055f, 0.03f), new Vector3(-0.045f, y + 0.045f, 0.03f));
            });
            string escudo = f.Texto("escudo", "no");
            if (escudo == "plano")
            {
                c.Simetrico(s => c.Caja(cuerpo, new Vector3(s * 0.17f, y + 0.02f, 0.23f), new Vector3(0.24f, 0.36f, 0.022f), 0.006f));
                c.Caja(cuerpo, new Vector3(0f, y + 0.145f, 0.23f), new Vector3(0.11f, 0.05f, 0.022f), 0.004f);
                c.Caja(cuerpo, new Vector3(0f, y - 0.11f, 0.23f), new Vector3(0.11f, 0.09f, 0.022f), 0.004f);
            }
            else if (escudo == "alas")
            {
                c.Simetrico(s =>
                {
                    c.Caja(cuerpo, new Vector3(s * 0.14f, y + 0.03f, 0.24f), new Vector3(0.17f, 0.30f, 0.022f), 0.006f, new Vector3(0f, s * 12f, 0f));
                    c.Caja(cuerpo, new Vector3(s * 0.31f, y + 0.03f, 0.16f), new Vector3(0.20f, 0.24f, 0.022f), 0.006f, new Vector3(0f, s * 42f, 0f));
                });
                c.Caja(cuerpo, new Vector3(0f, y - 0.105f, 0.245f), new Vector3(0.12f, 0.07f, 0.022f), 0.004f);
            }
            else if (escudo == "redondo")
            {
                c.Tubo(cuerpo, new Vector3(0f, y, 0.23f), 0.25f, 0.055f, 0.028f, Eje.Z, 18);
                c.Tubo(osc, new Vector3(0f, y, 0.235f), 0.265f, 0.235f, 0.035f, Eje.Z, 18);
            }
            string mira = f.Texto("mira", "alza");
            if (mira == "alza")
            {
                c.Caja(osc, new Vector3(0f, y + 0.14f, -0.13f), new Vector3(0.014f, 0.13f, 0.02f), 0.003f);
                c.Caja(osc, new Vector3(0f, y + 0.19f, -0.13f), new Vector3(0.06f, 0.025f, 0.018f), 0.003f);
            }
            else if (mira == "tubo")
            {
                c.Tubo(Mat.Negro, new Vector3(-0.085f, y + 0.13f, -0.06f), 0.038f, 0.028f, 0.22f, Eje.Z, 12);
                c.Caja(osc, new Vector3(-0.055f, y + 0.08f, -0.06f), new Vector3(0.05f, 0.08f, 0.04f), 0.005f);
                c.Cilindro(Mat.Vidrio, new Vector3(-0.085f, y + 0.13f, 0.035f), 0.030f, 0.008f, Eje.Z, 12);
            }
            else
            {
                c.Barra(osc, new Vector3(0f, y + 0.08f, -0.10f), new Vector3(0f, y + 0.18f, -0.10f), 0.008f);
                c.Anillo(osc, new Vector3(0f, y + 0.26f, -0.10f), 0.085f, 0.013f, Eje.Z, 18, 5);
                c.Anillo(osc, new Vector3(0f, y + 0.26f, -0.10f), 0.035f, 0.010f, Eje.Z, 10, 5);
                c.Barra(osc, new Vector3(-0.085f, y + 0.26f, -0.10f), new Vector3(0.085f, y + 0.26f, -0.10f), 0.005f, 5);
            }
        }
    }
}
