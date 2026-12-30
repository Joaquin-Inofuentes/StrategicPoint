using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Pistolas semiautomaticas y revolveres. E: accion(corredera|revolver), cargador_ext, compensador, mira(hierro|punto|tubo), linterna, culatin.
    [FamiliaMil("pistolas", "ligeras")]
    public sealed class Familia_Pistolas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float largo = f.Num("largo", 0.19f);
            bool revolver = f.Texto("accion") == "revolver";
            var cuerpo = Mat.Acento; var metal = Mat.MetalOscuro;
            // empunadura inclinada y guardamonte
            c.Perfil(cuerpo, new[] { new Vector2(-0.045f, 0.075f), new Vector2(0.000f, 0.075f), new Vector2(-0.022f, -0.035f), new Vector2(-0.068f, -0.030f) }, 0.030f, 0f, 0.82f);
            c.Cable(metal, 0.0035f, 6, new Vector3(0f, 0.070f, 0.040f), new Vector3(0f, 0.040f, 0.030f), new Vector3(0f, 0.040f, 0.000f), new Vector3(0f, 0.052f, -0.010f));
            c.Barra(Mat.Metal, new Vector3(0f, 0.070f, 0.012f), new Vector3(0f, 0.050f, 0.008f), 0.0035f, 6);
            float frente = largo - 0.06f;
            if (revolver)
            {
                c.Perfil(metal, new[] { new Vector2(-0.050f, 0.072f), new Vector2(0.055f, 0.072f), new Vector2(0.055f, 0.092f), new Vector2(-0.030f, 0.115f), new Vector2(-0.052f, 0.100f) }, 0.026f, 0f, 0.85f);
                int camaras = f.Entero("camaras", 6);
                var tambor = c.NuevoGrupo("Tambor", new Vector3(0f, 0.095f, 0.022f));
                c.En(tambor, () =>
                {
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0.095f, 0.022f), 0.024f, 0.042f, Eje.Z, 14);
                    c.Repetir(camaras, i => { float g = i * Mathf.PI * 2f / camaras; c.Cilindro(metal, new Vector3(Mathf.Cos(g) * 0.015f, 0.095f + Mathf.Sin(g) * 0.015f, 0.022f), 0.0055f, 0.044f, Eje.Z, 6); });
                });
                c.Cilindro(metal, new Vector3(0f, 0.104f, 0.043f + frente * 0.5f), 0.0095f, frente, Eje.Z, 10);
                c.Caja(Mat.Metal, new Vector3(0f, 0.090f, 0.043f + frente * 0.4f), new Vector3(0.010f, 0.010f, frente * 0.8f), 0.002f);
                c.Caja(metal, new Vector3(0f, 0.122f, -0.052f), new Vector3(0.008f, 0.022f, 0.014f), 0.002f, new Vector3(-30f, 0f, 0f));
                c.Boca(new Vector3(0f, 0.104f, 0.043f + frente));
            }
            else
            {
                c.Caja(cuerpo, new Vector3(0f, 0.080f, -0.050f + largo * 0.5f), new Vector3(0.028f, 0.018f, largo - 0.01f), 0.004f);
                var corredera = c.NuevoGrupo("Corredera", new Vector3(0f, 0.102f, 0f), Mov.Retroceso, Vector3.back, 0.025f);
                c.En(corredera, () =>
                {
                    c.Caja(metal, new Vector3(0f, 0.102f, -0.055f + largo * 0.5f), new Vector3(0.030f, 0.028f, largo), 0.006f);
                    c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(0f, 0.102f, -0.045f + i * 0.008f), new Vector3(0.0315f, 0.022f, 0.0035f)));
                });
                c.Tubo(Mat.Metal, new Vector3(0f, 0.102f, largo - 0.050f), 0.0085f, 0.005f, 0.016f, Eje.Z, 10);
                c.Boca(new Vector3(0f, 0.102f, largo - 0.040f));
            }
            float tope = revolver ? 0.116f : 0.116f;
            string mira = f.Texto("mira", "hierro");
            if (mira == "hierro")
            {
                c.Caja(metal, new Vector3(0f, tope + 0.004f, largo - 0.070f), new Vector3(0.006f, 0.010f, 0.008f), 0.001f);
                c.Simetrico(s => c.Caja(metal, new Vector3(s * 0.008f, tope + 0.004f, -0.038f), new Vector3(0.006f, 0.010f, 0.008f), 0.001f));
            }
            else if (mira == "punto")
            {
                c.Caja(Mat.Negro, new Vector3(0f, tope + 0.006f, -0.005f), new Vector3(0.026f, 0.010f, 0.040f), 0.003f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.012f, tope + 0.022f, 0.008f), new Vector3(0.004f, 0.026f, 0.008f)));
                c.Caja(Mat.Negro, new Vector3(0f, tope + 0.036f, 0.008f), new Vector3(0.028f, 0.004f, 0.008f));
                c.Esfera(Mat.LuzRoja, new Vector3(0f, tope + 0.022f, 0.006f), 0.004f, 8, 4);
            }
            else
            {
                c.Tubo(Mat.Negro, new Vector3(0f, tope + 0.026f, 0.000f), 0.016f, 0.012f, 0.085f, Eje.Z, 14);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(0f, tope + 0.006f, s * 0.026f), new Vector3(0.012f, 0.016f, 0.010f), 0.002f));
                c.Cilindro(metal, new Vector3(0f, tope + 0.046f, 0.0f), 0.006f, 0.010f, Eje.Y, 8);
            }
            if (f.Si("compensador"))
            {
                float z = (revolver ? 0.043f + frente : largo - 0.042f) + 0.026f;
                float y = revolver ? 0.104f : 0.102f;
                c.Caja(metal, new Vector3(0f, y, z), new Vector3(0.030f, 0.032f, 0.052f), 0.007f);
                c.Repetir(3, i => c.Caja(Mat.Negro, new Vector3(0f, y + 0.0165f, z - 0.014f + i * 0.013f), new Vector3(0.016f, 0.003f, 0.006f)));
                c.Boca(new Vector3(0f, y, z + 0.028f));
            }
            if (f.Si("cargador_ext"))
                c.Perfil(Mat.Negro, new[] { new Vector2(-0.066f, -0.028f), new Vector2(-0.024f, -0.033f), new Vector2(-0.038f, -0.105f), new Vector2(-0.082f, -0.098f) }, 0.022f, 0f, 0.85f);
            else c.Caja(Mat.Negro, new Vector3(0f, -0.036f, -0.046f), new Vector3(0.026f, 0.008f, 0.050f), 0.002f, new Vector3(-6f, 0f, 0f));
            if (f.Si("linterna"))
            {
                c.Caja(Mat.Negro, new Vector3(0f, 0.060f, 0.075f), new Vector3(0.022f, 0.022f, 0.050f), 0.006f);
                c.Cilindro(Mat.LuzAmbar, new Vector3(0f, 0.060f, 0.102f), 0.008f, 0.005f, Eje.Z, 10);
            }
            if (f.Si("culatin"))
            {
                c.Barra(metal, new Vector3(0f, 0.045f, -0.055f), new Vector3(0f, 0.055f, -0.240f), 0.0055f, 8);
                c.Barra(metal, new Vector3(0f, -0.005f, -0.065f), new Vector3(0f, -0.010f, -0.240f), 0.0055f, 8);
                c.Caja(Mat.Goma, new Vector3(0f, 0.022f, -0.248f), new Vector3(0.028f, 0.095f, 0.018f), 0.005f);
            }
        }
    }
}
