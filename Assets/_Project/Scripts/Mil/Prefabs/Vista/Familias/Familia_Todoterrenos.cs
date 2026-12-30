using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Todoterreno liviano. E: techo(abierto|lona|duro|jaula), ejes(2|3), arma(ninguna|metralleta|canon), carga(ninguna|cajon|camilla|antena|cisterna), snorkel, pala.
    [FamiliaMil("todoterrenos", "ruedas")]
    public sealed class Familia_Todoterrenos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float ancho = f.Num("ancho", 1.8f), rueda = f.Num("rueda", 0.42f);
            int ejes = f.Entero("ejes", 2);
            float zCola = ejes == 3 ? -2.6f : -1.75f, zFrente = 1.85f, yPiso = rueda + 0.15f;
            var chapa = Mat.Acento;
            // chasis, capot, cabina
            c.Casco(chapa, 0f, (zCola, ancho * 0.94f, yPiso, yPiso + 0.45f, 0.12f), (-0.2f, ancho, yPiso, yPiso + 0.55f, 0.1f), (0.55f, ancho, yPiso, yPiso + 0.55f, 0.1f));
            c.Casco(chapa, 0f, (0.55f, ancho * 0.82f, yPiso, yPiso + 0.60f, 0.15f), (1.5f, ancho * 0.74f, yPiso, yPiso + 0.52f, 0.18f), (zFrente, ancho * 0.70f, yPiso + 0.08f, yPiso + 0.40f, 0.2f));
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yPiso - 0.08f, (zCola + zFrente) * 0.5f), new Vector3(ancho * 0.6f, 0.16f, zFrente - zCola - 0.3f), 0.03f);
            // parrilla, faros, paragolpes
            c.Repetir(6, i => c.Caja(Mat.Negro, new Vector3(-0.3f + i * 0.12f, yPiso + 0.24f, zFrente + 0.012f), new Vector3(0.05f, 0.26f, 0.03f), 0.01f));
            c.Simetrico(s =>
            {
                c.Cilindro(Mat.LuzAmbar, new Vector3(s * ancho * 0.29f, yPiso + 0.34f, zFrente + 0.02f), 0.085f, 0.05f, Eje.Z, 12);
                c.Anillo(Mat.MetalOscuro, new Vector3(s * ancho * 0.29f, yPiso + 0.34f, zFrente + 0.04f), 0.095f, 0.028f, Eje.Z, 12, 6);
                c.Caja(Mat.LuzRoja, new Vector3(s * ancho * 0.40f, yPiso + 0.3f, zCola - 0.015f), new Vector3(0.12f, 0.08f, 0.03f), 0.01f);
            });
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yPiso + 0.02f, zFrente + 0.1f), new Vector3(ancho * 0.98f, 0.14f, 0.14f), 0.04f);
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yPiso + 0.02f, zCola - 0.08f), new Vector3(ancho * 0.9f, 0.12f, 0.12f), 0.035f);
            // ruedas y guardabarros
            float[] zs = ejes == 3 ? new[] { 1.25f, -0.9f, -1.95f } : new[] { 1.25f, -1.15f };
            for (int e = 0; e < zs.Length; e++)
            {
                float z = zs[e];
                c.Simetrico(s =>
                {
                    c.Rueda("Rueda_" + e + (s < 0 ? "I" : "D"), new Vector3(s * (ancho * 0.5f + 0.05f), rueda, z), rueda, 0.3f);
                    c.Perfil(Mat.MetalOscuro, new[]
                    {
                        new Vector2(z - rueda - 0.14f, rueda + 0.14f), new Vector2(z - rueda * 0.6f, rueda * 2f + 0.06f), new Vector2(z + rueda * 0.6f, rueda * 2f + 0.06f), new Vector2(z + rueda + 0.14f, rueda + 0.14f),
                        new Vector2(z + rueda + 0.04f, rueda + 0.14f), new Vector2(z + rueda * 0.5f, rueda * 2f - 0.02f), new Vector2(z - rueda * 0.5f, rueda * 2f - 0.02f), new Vector2(z - rueda - 0.04f, rueda + 0.14f)
                    }, 0.34f, s * (ancho * 0.5f + 0.03f));
                });
            }
            // parabrisas, volante, asientos
            float yb = yPiso + 0.55f;
            c.Simetrico(s => c.Barra(chapa, new Vector3(s * ancho * 0.42f, yb, 0.55f), new Vector3(s * ancho * 0.40f, yb + 0.52f, 0.42f), 0.035f));
            c.Barra(chapa, new Vector3(-ancho * 0.40f, yb + 0.52f, 0.42f), new Vector3(ancho * 0.40f, yb + 0.52f, 0.42f), 0.035f);
            c.Caja(Mat.Vidrio, new Vector3(0f, yb + 0.27f, 0.485f), new Vector3(ancho * 0.76f, 0.46f, 0.02f), 0f, new Vector3(-14f, 0f, 0f));
            c.Anillo(Mat.Goma, new Vector3(-ancho * 0.22f, yb + 0.1f, 0.2f), 0.17f, 0.04f, Eje.Z, 16, 6);
            c.Simetrico(s =>
            {
                c.Caja(Mat.Cuero, new Vector3(s * ancho * 0.23f, yb - 0.04f, -0.15f), new Vector3(0.44f, 0.12f, 0.42f), 0.05f);
                c.Caja(Mat.Cuero, new Vector3(s * ancho * 0.23f, yb + 0.22f, -0.38f), new Vector3(0.44f, 0.46f, 0.1f), 0.04f, new Vector3(-10f, 0f, 0f));
            });
            c.Asiento(new Vector3(-ancho * 0.23f, yb, -0.15f)); c.Asiento(new Vector3(ancho * 0.23f, yb, -0.15f));
            string techo = f.Texto("techo", "abierto");
            if (techo == "lona")
            {
                c.Casco(Mat.Tela, 0f, (zCola + 0.02f, ancho * 0.96f, yb - 0.1f, yb + 0.66f, 0.28f), (-0.1f, ancho * 0.96f, yb - 0.1f, yb + 0.7f, 0.25f), (0.42f, ancho * 0.86f, yb + 0.5f, yb + 0.6f, 0.2f));
            }
            else if (techo == "duro")
            {
                c.Caja(chapa, new Vector3(0f, yb + 0.60f, -0.45f), new Vector3(ancho * 0.92f, 0.09f, 1.9f), 0.04f);
                c.Simetrico(s => { c.Barra(chapa, new Vector3(s * ancho * 0.43f, yb, -1.35f), new Vector3(s * ancho * 0.42f, yb + 0.58f, -1.35f), 0.05f); c.Caja(Mat.Vidrio, new Vector3(s * ancho * 0.45f, yb + 0.32f, -0.9f), new Vector3(0.02f, 0.4f, 0.75f)); c.Caja(chapa, new Vector3(s * ancho * 0.45f, yb + 0.3f, -0.45f), new Vector3(0.04f, 0.55f, 0.1f), 0.015f); });
            }
            else if (techo == "jaula")
            {
                c.Simetrico(s =>
                {
                    var x = s * ancho * 0.45f;
                    c.Cable(Mat.MetalOscuro, 0.045f, 8, new Vector3(x, yb, -0.5f), new Vector3(x, yb + 0.75f, -0.55f), new Vector3(x, yb + 0.75f, -1.3f), new Vector3(x, yb - 0.1f, zCola + 0.1f));
                });
                c.Barra(Mat.MetalOscuro, new Vector3(-ancho * 0.45f, yb + 0.75f, -0.55f), new Vector3(ancho * 0.45f, yb + 0.75f, -0.55f), 0.045f);
                c.Barra(Mat.MetalOscuro, new Vector3(-ancho * 0.45f, yb + 0.75f, -1.3f), new Vector3(ancho * 0.45f, yb + 0.75f, -1.3f), 0.045f);
            }
            string arma = f.Texto("armas", "ninguna");
            if (arma != "ninguna")
            {
                float yt = yb + (techo == "abierto" ? 0.55f : 0.95f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, yPiso + 0.4f, -0.85f), new Vector3(0f, yt, -0.85f), 0.07f);
                var (pivote, cano) = c.Torreta(new Vector3(0f, yt, -0.85f), new Vector3(0f, yt + 0.16f, -0.6f), arma == "metralleta");
                bool canon = arma == "canon";
                c.En(pivote, () =>
                {
                    c.Caja(Mat.Oliva, new Vector3(0f, yt + 0.16f, -0.85f), new Vector3(canon ? 0.34f : 0.2f, canon ? 0.3f : 0.2f, canon ? 0.7f : 0.5f), 0.05f);
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (canon ? 0.34f : 0.25f), yt + 0.2f, -0.55f), new Vector3(0.22f, 0.4f, 0.04f), 0.012f));
                });
                float largo = canon ? 1.7f : 0.9f;
                c.En(cano, () =>
                {
                    c.Tubo(Mat.MetalOscuro, new Vector3(0f, yt + 0.16f, -0.55f + largo * 0.5f), canon ? 0.09f : 0.035f, canon ? 0.055f : 0.018f, largo, Eje.Z, 12);
                    c.Cilindro(Mat.Negro, new Vector3(0f, yt + 0.16f, -0.55f + largo), canon ? 0.11f : 0.05f, 0.12f, Eje.Z, 10);
                });
                c.Boca(new Vector3(0f, yt + 0.16f, -0.55f + largo + 0.1f));
                c.Asiento(new Vector3(0f, yb + 0.1f, -1.1f));
            }
            string carga = f.Texto("carga", "ninguna");
            float zc = (zCola + -0.55f) * 0.5f - 0.15f;
            if (carga == "cajon") c.Repetir(3, i => c.Caja(Mat.Madera, new Vector3((i - 1) * 0.5f, yb + 0.12f, zc), new Vector3(0.45f, 0.35f, 0.55f), 0.03f, new Vector3(0f, c.Rango(-8f, 8f), 0f)));
            else if (carga == "camilla")
            {
                // portacamillas: travesanos con postes hasta el piso
                c.Repetir(2, i => { float zr = zc + 0.05f + (i == 0 ? -0.55f : 0.55f); c.Barra(Mat.MetalOscuro, new Vector3(-ancho * 0.45f, yb + 0.07f, zr), new Vector3(ancho * 0.45f, yb + 0.07f, zr), 0.035f); c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.43f, yPiso, zr), new Vector3(s * ancho * 0.43f, yb + 0.08f, zr), 0.035f)); });
                c.Simetrico(s => { c.Caja(Mat.Blanco, new Vector3(s * 0.35f, yb + 0.14f, zc + 0.05f), new Vector3(0.55f, 0.1f, 1.4f), 0.04f); c.Caja(Mat.Rojo, new Vector3(s * 0.35f, yb + 0.2f, zc + 0.05f), new Vector3(0.12f, 0.02f, 0.4f)); c.Caja(Mat.Rojo, new Vector3(s * 0.35f, yb + 0.2f, zc + 0.05f), new Vector3(0.4f, 0.02f, 0.12f)); });
            }
            else if (carga == "antena") { c.Caja(Mat.MetalOscuro, new Vector3(-0.4f, yb + 0.18f, zc), new Vector3(0.5f, 0.4f, 0.7f), 0.05f); c.Barra(Mat.Metal, new Vector3(-0.4f, yb + 0.3f, zc), new Vector3(-0.4f, yb + 2.0f, zc - 0.2f), 0.02f, 6); c.Cono(Mat.Metal, new Vector3(0.45f, yb + 0.55f, zc), 0.05f, 0.42f, 0.18f, Eje.Y, 14); c.Barra(Mat.Metal, new Vector3(0.45f, yb, zc), new Vector3(0.45f, yb + 0.5f, zc), 0.035f); }
            else if (carga == "cisterna") { c.Cilindro(Mat.Gris, new Vector3(0f, yb + 0.35f, zc), 0.42f, Mathf.Abs(zCola) - 0.8f, Eje.Z, 16); c.Repetir(3, i => c.Anillo(Mat.MetalOscuro, new Vector3(0f, yb + 0.35f, zc - 0.35f + i * 0.35f), 0.43f, 0.05f, Eje.Z, 16, 6)); c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yb + 0.8f, zc), 0.12f, 0.1f, Eje.Y, 10); }
            else c.Cilindro(Mat.Goma, new Vector3(0f, yb + 0.0f, zCola - 0.16f), rueda * 0.85f, 0.22f, Eje.Z, 14);
            if (f.Si("snorkel")) { c.Cable(Mat.Negro, 0.06f, 8, new Vector3(ancho * 0.45f, yPiso + 0.45f, 1.0f), new Vector3(ancho * 0.49f, yb + 0.05f, 0.68f), new Vector3(ancho * 0.47f, yb + 0.85f, 0.46f)); c.Caja(Mat.Negro, new Vector3(ancho * 0.47f, yb + 0.9f, 0.52f), new Vector3(0.16f, 0.14f, 0.2f), 0.04f); }
            if (f.Si("pala")) { c.Caja(Mat.Amarillo, new Vector3(0f, rueda * 0.8f, zFrente + 0.45f), new Vector3(ancho * 1.25f, 0.55f, 0.1f), 0.03f, new Vector3(-12f, 0f, 0f)); c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.55f, yPiso, zFrente), new Vector3(s * 0.6f, rueda * 0.8f, zFrente + 0.42f), 0.05f)); }
            c.Colision(new Vector3(0f, yPiso + 0.3f, (zCola + zFrente) * 0.5f), new Vector3(ancho + 0.3f, 0.9f, zFrente - zCola + 0.3f));
        }
    }
}
