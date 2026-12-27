using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Remolques, carros, curenas y trineos. E: modelo(carreta|militar|cisterna|casa|portabote|cocina|curena|tachanka|trineo|reflector),
    // ruedas(radios|goma|orugas_no), ejes(1|2), tiro(varas|enganche|motor|esquis), carga(ninguna|barriles|heno|cajas), armas(ninguna|metralleta|canon), faldon(0|1)
    [FamiliaMil("carros_y_remolques", "ruedas")]
    public sealed class Familia_CarrosYRemolques : IFamiliaDePieza
    {
        ConstructorDePieza c;

        void RuedaDe(string nombre, Vector3 p, float r, bool radios)
        {
            if (!radios) { c.Rueda(nombre, p, r, Mathf.Min(0.3f, r * 0.65f), Mat.Goma, Mat.Acero); return; }
            var g = c.NuevoGrupo(nombre, p, Mov.Rueda, Vector3.right);
            c.En(g, () =>
            {
                c.Tubo(Mat.MaderaOscura, p, r, r * 0.84f, 0.11f, Eje.X, 16);
                c.Tubo(Mat.MetalOscuro, p, r * 1.04f, r * 0.98f, 0.08f, Eje.X, 16);
                c.Cilindro(Mat.MaderaOscura, p, r * 0.2f, 0.22f, Eje.X, 10);
                c.Repetir(8, i => { float a = i * Mathf.PI / 4f; c.Barra(Mat.Madera, p, p + new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * r * 0.87f, r * 0.055f, 6); });
            });
        }

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            var chapa = Mat.Acento;
            string m = f.Texto("modelo", "militar"), tiro = f.Texto("tiro", "enganche"), carga = f.Texto("carga", "ninguna"), arma = f.Texto("armas", "ninguna");
            bool radios = f.Texto("ruedas", "goma") == "radios";
            float r = f.Num("rueda", 0.45f), L = f.Num("largo", 2.6f), ancho = f.Num("ancho", 1.6f);
            int ejes = f.Entero("ejes", 1);
            float hx = ancho * 0.5f, z0 = -L * 0.5f, zF = L * 0.5f;
            float yP = r + 0.18f, xR = hx + 0.14f;

            // chasis y ruedas
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * hx * 0.6f, yP - 0.08f, 0f), new Vector3(0.12f, 0.14f, L), 0.03f));
            c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, yP - 0.09f, z0 + 0.15f + i * (L - 0.3f) * 0.5f), new Vector3(ancho * 0.7f, 0.1f, 0.1f), 0.025f));
            float[] zs = ejes >= 2 ? new[] { r * 1.15f, -r * 1.15f } : new[] { -0.1f };
            if (m == "carreta" && ejes >= 2) zs = new[] { zF - 0.45f, z0 + 0.55f };
            for (int e = 0; e < zs.Length && m != "trineo"; e++) // el trineo va sobre patines, sin ruedas
            {
                float z = zs[e], rr = m == "carreta" && ejes >= 2 && e == 0 ? r * 0.72f : r;
                c.Barra(Mat.MetalOscuro, new Vector3(-xR, rr, z), new Vector3(xR, rr, z), 0.055f);
                c.Simetrico(s =>
                {
                    RuedaDe("Rueda_" + e + (s < 0 ? "I" : "D"), new Vector3(s * xR, rr, z), rr, radios);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * hx * 0.6f, rr, z), new Vector3(s * hx * 0.6f, yP, z), 0.05f);
                });
                if (!radios && (m == "militar" || m == "cisterna" || m == "cocina" || m == "reflector"))
                    c.Simetrico(s =>
                    {
                        float a = r + 0.07f;
                        c.Perfil(chapa, new[] { new Vector2(z - a - 0.08f, r + 0.08f), new Vector2(z - a * 0.55f, r + a), new Vector2(z + a * 0.55f, r + a), new Vector2(z + a + 0.08f, r + 0.08f), new Vector2(z + a, r + 0.08f), new Vector2(z + a * 0.5f, r + a - 0.06f), new Vector2(z - a * 0.5f, r + a - 0.06f), new Vector2(z - a, r + 0.08f) }, 0.3f, s * xR);
                    });
            }

            // lanza de tiro
            if (tiro == "enganche")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * hx * 0.6f, yP - 0.08f, zF - 0.05f), new Vector3(0f, yP - 0.08f, zF + 1.0f), 0.05f));
                c.Anillo(Mat.Acero, new Vector3(0f, yP - 0.08f, zF + 1.1f), 0.09f, 0.05f, Eje.Y, 12, 6);
                c.Barra(Mat.Metal, new Vector3(0f, yP, zF + 0.75f), new Vector3(0f, 0.05f, zF + 0.75f), 0.04f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.04f, zF + 0.75f), 0.11f, 0.08f, Eje.Y, 10);
            }
            else if (tiro == "varas")
            {
                c.Simetrico(s => c.Cable(Mat.Madera, 0.05f, 8, new Vector3(s * hx * 0.55f, yP - 0.06f, zF - 0.1f), new Vector3(s * 0.34f, yP + 0.05f, zF + 0.8f), new Vector3(s * 0.36f, yP + 0.12f, zF + 1.8f)));
                c.Barra(Mat.Madera, new Vector3(-0.36f, yP + 0.06f, zF + 1.0f), new Vector3(0.36f, yP + 0.06f, zF + 1.0f), 0.04f);
            }

            if (m == "carreta")
            {
                c.Caja(Mat.Madera, new Vector3(0f, yP + 0.03f, 0f), new Vector3(ancho, 0.09f, L), 0.02f);
                c.Simetrico(s =>
                {
                    c.Repetir(3, i => c.Caja(Mat.MaderaOscura, new Vector3(s * hx, yP + 0.33f, z0 + 0.08f + i * (L - 0.16f) * 0.5f), new Vector3(0.1f, 0.66f, 0.1f), 0.025f));
                    c.Repetir(2, i => c.Caja(chapa, new Vector3(s * (hx - 0.01f), yP + 0.22f + i * 0.26f, 0f), new Vector3(0.05f, 0.18f, L), 0.015f));
                });
                c.Caja(chapa, new Vector3(0f, yP + 0.3f, z0 + 0.03f), new Vector3(ancho, 0.44f, 0.06f), 0.02f);
                c.Caja(chapa, new Vector3(0f, yP + 0.3f, zF - 0.03f), new Vector3(ancho, 0.44f, 0.06f), 0.02f);
                c.Caja(Mat.Madera, new Vector3(0f, yP + 0.62f, zF - 0.2f), new Vector3(ancho * 0.95f, 0.08f, 0.32f), 0.025f);
                c.Asiento(new Vector3(0f, yP + 0.7f, zF - 0.2f));
            }
            else if (m == "militar")
            {
                c.Caja(chapa, new Vector3(0f, yP + 0.06f, 0f), new Vector3(ancho, 0.12f, L), 0.03f);
                c.Simetrico(s => { c.Caja(chapa, new Vector3(s * (hx - 0.04f), yP + 0.37f, 0f), new Vector3(0.09f, 0.52f, L), 0.025f); c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3(s * (hx + 0.01f), yP + 0.37f, z0 + 0.25f + i * (L - 0.5f) * 0.5f), new Vector3(0.03f, 0.48f, 0.08f), 0.01f)); });
                c.Caja(chapa, new Vector3(0f, yP + 0.37f, z0 + 0.04f), new Vector3(ancho - 0.14f, 0.52f, 0.08f), 0.025f);
                c.Caja(chapa, new Vector3(0f, yP + 0.37f, zF - 0.04f), new Vector3(ancho - 0.14f, 0.52f, 0.08f), 0.025f);
                c.Simetrico(s => c.Caja(Mat.LuzRoja, new Vector3(s * hx * 0.75f, yP + 0.15f, z0 - 0.006f), new Vector3(0.15f, 0.09f, 0.02f)));
                c.Asiento(new Vector3(0f, yP + 0.3f, 0f));
            }
            else if (m == "cisterna")
            {
                float rt = hx * 0.88f, y = yP + rt * 0.92f;
                c.Revolucion(chapa, new Vector3(0f, y, 0f), Eje.Z, 16, new Vector2(0f, z0 - 0.08f), new Vector2(rt * 0.7f, z0), new Vector2(rt, z0 + 0.18f), new Vector2(rt, zF - 0.18f), new Vector2(rt * 0.7f, zF), new Vector2(0f, zF + 0.08f));
                c.Repetir(3, i => c.Anillo(Mat.MetalOscuro, new Vector3(0f, y, z0 + 0.4f + i * (L - 0.8f) * 0.5f), rt + 0.01f, 0.06f, Eje.Z, 16, 6));
                c.Repetir(2, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, yP + 0.08f, (i == 0 ? -1f : 1f) * L * 0.28f), new Vector3(ancho * 0.8f, 0.24f, 0.18f), 0.04f));
                c.Cilindro(Mat.Acero, new Vector3(0f, y + rt + 0.05f, 0f), 0.2f, 0.14f, Eje.Y, 12);
                c.Cable(Mat.Negro, 0.045f, 8, new Vector3(0f, y - rt * 0.55f, z0), new Vector3(0f, yP, z0 - 0.2f), new Vector3(hx * 0.5f, yP - 0.15f, z0 - 0.15f));
                c.Cilindro(Mat.Rojo, new Vector3(0f, y - rt * 0.55f, z0 - 0.04f), 0.09f, 0.1f, Eje.Z, 8);
                c.Asiento(new Vector3(0f, y + rt, 0f));
            }
            else if (m == "casa")
            {
                c.Perfil(Mat.Blanco, new[] { new Vector2(z0, yP + 0.2f), new Vector2(z0 + 0.25f, yP), new Vector2(zF - 0.3f, yP), new Vector2(zF, yP + 0.35f), new Vector2(zF, yP + 1.1f), new Vector2(zF - 0.55f, yP + 1.8f), new Vector2(z0 + 0.35f, yP + 1.8f), new Vector2(z0, yP + 1.45f) }, ancho, 0f, 0.93f);
                c.Simetrico(s =>
                {
                    c.Caja(chapa, new Vector3(s * (hx + 0.004f), yP + 0.6f, 0f), new Vector3(0.016f, 0.3f, L - 0.2f));
                    c.Caja(Mat.Vidrio, new Vector3(s * (hx + 0.006f), yP + 1.18f, -L * 0.24f), new Vector3(0.018f, 0.45f, 0.75f));
                    Guarda(s * (hx + 0.02f), zs, r, chapa);
                });
                c.Caja(Mat.Vidrio, new Vector3(-hx - 0.01f, yP + 1.18f, L * 0.22f), new Vector3(0.018f, 0.45f, 0.55f));
                c.Caja(chapa, new Vector3(hx + 0.012f, yP + 0.8f, L * 0.18f), new Vector3(0.025f, 1.45f, 0.7f), 0.01f);
                c.Caja(Mat.MetalOscuro, new Vector3(hx + 0.22f, yP - 0.2f, L * 0.18f), new Vector3(0.36f, 0.07f, 0.65f), 0.02f);
                c.Caja(Mat.Gris, new Vector3(0f, yP + 1.88f, -0.4f), new Vector3(0.75f, 0.18f, 0.85f), 0.06f);
                c.Barra(Mat.Metal, new Vector3(0.3f, yP + 1.75f, 0.45f), new Vector3(0.3f, yP + 2.15f, 0.45f), 0.025f, 6);
                c.Caja(Mat.Metal, new Vector3(0.3f, yP + 2.15f, 0.45f), new Vector3(0.6f, 0.05f, 0.14f), 0.015f);
                c.Repetir(2, i => { float x = i == 0 ? -0.17f : 0.17f; c.Cilindro(Mat.Gris, new Vector3(x, yP + 0.24f, zF + 0.28f), 0.14f, 0.45f, Eje.Y, 10); c.Cupula(Mat.Rojo, new Vector3(x, yP + 0.46f, zF + 0.28f), 0.14f, 0.1f, 10, 3); });
                c.Asiento(new Vector3(0f, yP + 0.4f, 0f));
            }
            else if (m == "portabote")
            {
                c.Simetrico(s => { c.Caja(Mat.Acero, new Vector3(s * hx * 0.45f, yP + 0.1f, -0.1f), new Vector3(0.14f, 0.14f, L * 0.9f), 0.03f); Guarda(s * xR, zs, r, Mat.MetalOscuro); });
                c.Casco(chapa, 0f, (z0 - 0.4f, ancho * 0.96f, yP + 0.22f, yP + 0.76f, 0.2f), (L * 0.15f, ancho, yP + 0.18f, yP + 0.76f, 0.3f), (zF - 0.1f, ancho * 0.66f, yP + 0.32f, yP + 0.82f, 0.35f), (zF + 0.5f, 0.08f, yP + 0.66f, yP + 0.88f, 0.3f));
                c.Simetrico(s => c.Cable(Mat.Negro, 0.06f, 8, new Vector3(s * ancho * 0.48f, yP + 0.77f, z0 - 0.4f), new Vector3(s * ancho * 0.5f, yP + 0.77f, L * 0.15f), new Vector3(s * ancho * 0.33f, yP + 0.83f, zF - 0.1f), new Vector3(0f, yP + 0.89f, zF + 0.5f)));
                c.Repetir(3, i => c.Caja(Mat.Madera, new Vector3(0f, yP + 0.79f, z0 + 0.3f + i * 0.85f), new Vector3(ancho * 0.9f, 0.07f, 0.24f), 0.02f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yP + 0.9f, z0 - 0.48f), new Vector3(0.3f, 0.36f, 0.34f), 0.1f);
                c.Barra(Mat.Metal, new Vector3(0f, yP + 0.75f, z0 - 0.52f), new Vector3(0f, yP + 0.05f, z0 - 0.62f), 0.06f);
                c.Caja(Mat.Acero, new Vector3(0f, yP + 0.08f, z0 - 0.72f), new Vector3(0.36f, 0.08f, 0.02f));
                c.Caja(Mat.Acero, new Vector3(0f, yP + 0.08f, z0 - 0.72f), new Vector3(0.08f, 0.36f, 0.02f));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, yP, zF - 0.1f), new Vector3(0f, yP + 0.65f, zF + 0.35f), 0.05f);
                c.Asiento(new Vector3(0f, yP + 0.85f, z0 + 0.3f));
            }
            else if (m == "cocina")
            {
                c.Caja(chapa, new Vector3(0f, yP + 0.06f, 0f), new Vector3(ancho, 0.12f, L), 0.03f);
                c.Repetir(2, i =>
                {
                    float z = i == 0 ? 0.45f : -0.4f;
                    c.Cilindro(chapa, new Vector3(-0.2f, yP + 0.5f, z), 0.38f, 0.76f, Eje.Y, 16);
                    c.Cupula(Mat.Acero, new Vector3(-0.2f, yP + 0.88f, z), 0.4f, 0.18f, 16, 3);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(-0.2f, yP + 1.09f, z), 0.06f, 0.07f, Eje.Y, 8);
                    c.Caja(Mat.Negro, new Vector3(-0.585f, yP + 0.35f, z), new Vector3(0.03f, 0.24f, 0.3f), 0.008f);
                    c.Caja(Mat.LuzAmbar, new Vector3(-0.605f, yP + 0.32f, z), new Vector3(0.012f, 0.09f, 0.2f));
                });
                c.Tubo(Mat.MetalOscuro, new Vector3(0.45f, yP + 1.05f, -0.75f), 0.12f, 0.085f, 1.9f, Eje.Y, 10);
                c.Cono(Mat.MetalOscuro, new Vector3(0.45f, yP + 2.1f, -0.75f), 0.24f, 0.02f, 0.16f, Eje.Y, 10);
                c.Caja(Mat.Madera, new Vector3(0.45f, yP + 0.4f, 0.4f), new Vector3(0.55f, 0.56f, 0.9f), 0.04f);
                c.Cilindro(Mat.Acero, new Vector3(0.45f, yP + 0.83f, 0.55f), 0.18f, 0.3f, Eje.Y, 12);
                c.Cilindro(Mat.Acero, new Vector3(0.45f, yP + 0.76f, 0.15f), 0.13f, 0.18f, Eje.Y, 10);
                c.Asiento(new Vector3(0.5f, yP + 0.2f, -0.2f));
            }
            else if (m == "curena")
            {
                // curena autopropulsada: cola con motor auxiliar y asiento del artillero
                c.Caja(chapa, new Vector3(0f, yP + 0.05f, 0f), new Vector3(ancho * 0.8f, 0.24f, L * 0.55f), 0.07f);
                c.Simetrico(s =>
                {
                    c.Barra(chapa, new Vector3(s * 0.3f, yP, -0.4f), new Vector3(s * 0.95f, 0.14f, z0 - 0.75f), 0.09f);
                    c.Perfil(Mat.MetalOscuro, new[] { new Vector2(z0 - 0.95f, 0f), new Vector2(z0 - 0.65f, 0f), new Vector2(z0 - 0.65f, 0.28f), new Vector2(z0 - 0.82f, 0.28f) }, 0.34f, s * 0.95f);
                });
                c.Caja(Mat.Oliva, new Vector3(-0.55f, yP + 0.34f, z0 + 0.35f), new Vector3(0.45f, 0.42f, 0.6f), 0.1f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(-0.55f, yP + 0.65f, z0 + 0.3f), 0.06f, 0.25f, Eje.Y, 8);
                c.Caja(Mat.Cuero, new Vector3(0.55f, yP + 0.3f, z0 + 0.3f), new Vector3(0.36f, 0.09f, 0.36f), 0.035f);
                c.Barra(Mat.MetalOscuro, new Vector3(0.55f, yP, z0 + 0.3f), new Vector3(0.55f, yP + 0.28f, z0 + 0.3f), 0.05f);
                c.Asiento(new Vector3(0.55f, yP + 0.4f, z0 + 0.3f));
            }
            else if (m == "tachanka")
            {
                c.Perfil(chapa, new[] { new Vector2(z0, yP), new Vector2(zF, yP), new Vector2(zF + 0.15f, yP + 0.6f), new Vector2(zF - 0.45f, yP + 0.55f), new Vector2(zF - 0.6f, yP + 0.3f), new Vector2(z0 + 0.2f, yP + 0.3f), new Vector2(z0, yP + 0.55f) }, ancho);
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(z0, yP + 0.28f), new Vector2(zF - 0.55f, yP + 0.28f), new Vector2(zF - 0.55f, yP + 0.45f), new Vector2(0.1f, yP + 0.65f), new Vector2(z0, yP + 0.7f) }, 0.08f, s * (hx - 0.04f)));
                c.Caja(Mat.Cuero, new Vector3(0f, yP + 0.75f, zF - 0.35f), new Vector3(ancho * 0.8f, 0.12f, 0.36f), 0.04f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yP + 0.6f, zF - 0.35f), new Vector3(ancho * 0.6f, 0.22f, 0.2f), 0.03f);
                c.Asiento(new Vector3(0f, yP + 0.85f, zF - 0.35f));
            }
            else if (m == "trineo")
            {
                c.Simetrico(s =>
                {
                    float x = s * hx * 0.75f;
                    c.Cable(Mat.Acero, 0.06f, 8, new Vector3(x, 0.07f, z0 - 0.3f), new Vector3(x, 0.07f, zF + 0.2f), new Vector3(x, 0.2f, zF + 0.55f), new Vector3(x, 0.55f, zF + 0.7f), new Vector3(x, 0.8f, zF + 0.55f));
                    c.Repetir(3, i => c.Barra(Mat.MaderaOscura, new Vector3(x, 0.07f, z0 + i * L * 0.45f), new Vector3(x, yP + 0.2f, z0 + i * L * 0.45f), 0.05f));
                    c.Cable(chapa, 0.045f, 8, new Vector3(x, yP + 0.25f, z0), new Vector3(x, yP + 0.55f, z0 + 0.1f), new Vector3(x, yP + 0.55f, zF - 0.45f), new Vector3(x, yP + 0.25f, zF));
                });
                c.Repetir(5, i => c.Caja(Mat.Madera, new Vector3((i - 2) * hx * 0.4f, yP + 0.24f, 0.05f), new Vector3(hx * 0.34f, 0.07f, L + 0.1f), 0.02f));
                c.Cable(chapa, 0.045f, 8, new Vector3(-hx * 0.75f, yP + 0.25f, z0), new Vector3(-hx * 0.6f, yP + 1.0f, z0 - 0.2f), new Vector3(hx * 0.6f, yP + 1.0f, z0 - 0.2f), new Vector3(hx * 0.75f, yP + 0.25f, z0));
                c.Barra(Mat.Cuero, new Vector3(-hx * 0.75f, 0.55f, zF + 0.7f), new Vector3(hx * 0.75f, 0.55f, zF + 0.7f), 0.03f, 6);
                c.Asiento(new Vector3(0f, yP + 0.35f, -0.3f));
            }
            else // reflector con generador
            {
                c.Caja(chapa, new Vector3(0f, yP + 0.4f, -0.2f), new Vector3(ancho * 0.9f, 0.68f, L * 0.75f), 0.12f);
                c.Simetrico(s => c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(s * (ancho * 0.45f + 0.004f), yP + 0.4f, -0.7f + i * 0.17f), new Vector3(0.016f, 0.4f, 0.08f))));
                c.Caja(Mat.LuzVerde, new Vector3(0.3f, yP + 0.55f, z0 + 0.12f), new Vector3(0.14f, 0.1f, 0.03f));
                float z = 0.15f, y = yP + 2.25f;
                c.Barra(Mat.MetalOscuro, new Vector3(0f, yP + 0.7f, z), new Vector3(0f, yP + 1.6f, z), 0.1f);
                c.Barra(Mat.Acero, new Vector3(0f, yP + 1.55f, z), new Vector3(0f, y - 0.4f, z), 0.065f);
                var g = c.NuevoGrupo("Foco", new Vector3(0f, y - 0.4f, z), Mov.Giro, Vector3.up, 0.12f);
                c.En(g, () =>
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(-0.56f, y - 0.4f, z), new Vector3(0.56f, y - 0.4f, z), 0.05f);
                    c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.54f, y - 0.42f, z), new Vector3(s * 0.54f, y, z), 0.045f));
                    c.Revolucion(Mat.Gris, new Vector3(0f, y, z), Eje.Z, 16, new Vector2(0f, -0.35f), new Vector2(0.3f, -0.26f), new Vector2(0.5f, 0.18f), new Vector2(0.44f, 0.18f));
                    c.Cilindro(Mat.LuzAmbar, new Vector3(0f, y, z + 0.16f), 0.45f, 0.03f, Eje.Z, 16);
                    c.Anillo(Mat.MetalOscuro, new Vector3(0f, y, z + 0.19f), 0.49f, 0.06f, Eje.Z, 16, 6);
                });
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * hx * 0.6f, yP, z0 + 0.1f), new Vector3(s * (hx + 0.55f), 0.06f, z0 - 0.35f), 0.05f); c.Cilindro(Mat.MetalOscuro, new Vector3(s * (hx + 0.55f), 0.04f, z0 - 0.35f), 0.14f, 0.08f, Eje.Y, 10); });
                c.Asiento(new Vector3(0f, yP + 0.8f, -0.7f));
            }

            // carga suelta
            float yc = yP + 0.1f;
            if (carga == "barriles") c.Repetir(4, i => { float x = (i % 2 == 0 ? -1f : 1f) * ancho * 0.22f, z = i < 2 ? 0.45f : -0.45f; c.Revolucion(Mat.MaderaOscura, new Vector3(x, yc + 0.45f, z), Eje.Y, 12, new Vector2(0.24f, -0.42f), new Vector2(0.31f, 0f), new Vector2(0.24f, 0.42f)); c.Anillo(Mat.MetalOscuro, new Vector3(x, yc + 0.66f, z), 0.285f, 0.04f, Eje.Y, 12, 4); c.Anillo(Mat.MetalOscuro, new Vector3(x, yc + 0.24f, z), 0.285f, 0.04f, Eje.Y, 12, 4); });
            else if (carga == "heno")
            {
                c.Casco(Mat.Arena, 0f, (z0 + 0.1f, ancho * 0.85f, yc, yc + 0.75f, 0.3f), (-0.2f, ancho * 1.2f, yc, yc + 1.15f, 0.38f), (zF - 0.5f, ancho * 0.95f, yc, yc + 0.85f, 0.35f));
                c.Repetir(14, i => { var p = new Vector3(c.Rango(-0.5f, 0.5f), yc + 0.95f, c.Rango(z0 + 0.4f, zF - 0.6f)); c.Barra(Mat.Amarillo, p, p + new Vector3(c.Rango(-0.25f, 0.25f), c.Rango(0.15f, 0.38f), c.Rango(-0.2f, 0.2f)), 0.02f, 5); });
                c.Barra(Mat.MaderaOscura, new Vector3(0.3f, yc + 0.6f, -0.2f), new Vector3(0.65f, yc + 1.75f, -0.4f), 0.028f, 6);
                c.Repetir(3, i => c.Barra(Mat.MetalOscuro, new Vector3(0.58f + i * 0.07f, yc + 1.73f, -0.4f), new Vector3(0.62f + i * 0.08f, yc + 2.0f, -0.44f), 0.018f, 5));
            }
            else if (carga == "cajas")
            {
                c.Repetir(4, i => { var p = new Vector3((i % 2 == 0 ? -1f : 1f) * ancho * 0.21f, yc + 0.3f, i < 2 ? 0.42f : -0.42f); c.Caja(Mat.Oliva, p, new Vector3(0.55f, 0.42f, 0.7f), 0.04f); c.Caja(Mat.Amarillo, p + new Vector3(0f, 0.215f, 0f), new Vector3(0.56f, 0.02f, 0.14f)); });
                c.Caja(Mat.Oliva, new Vector3(0f, yc + 0.72f, 0f), new Vector3(0.6f, 0.4f, 1.0f), 0.05f, new Vector3(0f, c.Rango(-12f, 12f), 0f));
                c.Repetir(3, i => c.Cono(Mat.Laton, new Vector3(-0.2f + i * 0.2f, yc + 1.1f, 0f), 0.08f, 0.02f, 0.36f, Eje.Y, 10));
            }

            if (arma != "ninguna")
            {
                bool canon = arma == "canon";
                float za = canon ? 0f : -0.35f, yt = canon ? yP + 0.48f : yP + 1.0f;
                c.Cono(Mat.MetalOscuro, new Vector3(0f, yP + 0.24f, za), 0.3f, 0.18f, 0.22f, Eje.Y, 12);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, yP + 0.1f, za), new Vector3(0f, yt, za), 0.08f);
                var (pivote, cano) = c.Torreta(new Vector3(0f, yt, za), new Vector3(0f, yt + 0.18f, za + 0.3f), !canon);
                c.En(pivote, () =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, yt + 0.17f, za), new Vector3(canon ? 0.34f : 0.2f, canon ? 0.34f : 0.2f, canon ? 0.8f : 0.55f), 0.06f);
                    if (canon)
                        c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.52f, yt + 0.28f, za + 0.45f), new Vector3(0.7f, 0.85f, 0.06f), 0.02f, new Vector3(-10f, s * 14f, 0f)));
                    else
                    {
                        c.Caja(chapa, new Vector3(0f, yt + 0.28f, za + 0.34f), new Vector3(0.7f, 0.46f, 0.05f), 0.02f);
                        c.Caja(Mat.Verde, new Vector3(-0.21f, yt + 0.14f, za), new Vector3(0.18f, 0.22f, 0.3f), 0.03f);
                    }
                });
                float largo = canon ? 2.3f : 1.05f;
                c.En(cano, () =>
                {
                    float y = yt + 0.18f, z = za + 0.3f;
                    c.Tubo(Mat.Oliva, new Vector3(0f, y, z + largo * 0.5f), canon ? 0.1f : 0.055f, canon ? 0.065f : 0.022f, largo, Eje.Z, 12);
                    if (canon) { c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y, z + largo), 0.14f, 0.22f, Eje.Z, 12); c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y, z + 0.35f), 0.14f, 0.55f, Eje.Z, 12); }
                    else c.Cilindro(Mat.Negro, new Vector3(0f, y, z + largo), 0.07f, 0.1f, Eje.Z, 10);
                });
                c.Boca(new Vector3(0f, yt + 0.18f, za + 0.3f + largo + 0.12f));
            }
            // tantos puntos de asiento como declara la ficha
            int plazas = f.Entero("asientos", 1);
            while (c.Plano.Asientos.Count < plazas) { var a = c.Plano.Asientos[c.Plano.Asientos.Count % 2 == 0 && c.Plano.Asientos.Count > 1 ? c.Plano.Asientos.Count - 2 : c.Plano.Asientos.Count - 1]; c.Asiento(a + new Vector3(0f, 0f, -0.8f)); }
            while (c.Plano.Asientos.Count > plazas) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            c.Colision(new Vector3(0f, yP + 0.35f, 0f), new Vector3(ancho + 0.45f, 0.8f, L + 0.2f));
        }

        void Guarda(float x, float[] zs, float r, Mat m)
        {
            float a = r + 0.08f;
            foreach (var z in zs)
                c.Perfil(m, new[] { new Vector2(z - a - 0.07f, r + 0.1f), new Vector2(z - a * 0.55f, r + a), new Vector2(z + a * 0.55f, r + a), new Vector2(z + a + 0.07f, r + 0.1f), new Vector2(z + a, r + 0.1f), new Vector2(z + a * 0.5f, r + a - 0.07f), new Vector2(z - a * 0.5f, r + a - 0.07f), new Vector2(z - a, r + 0.1f) }, 0.28f, x);
        }
    }
}
