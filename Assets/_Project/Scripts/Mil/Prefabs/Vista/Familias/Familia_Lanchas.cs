using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lanchas y patrulleras. E: casco(v|catamaran|trimaran|hidroala|carreras), cabina(consola|puente|doble|sigilo|burbuja|baja), mastil(ninguno|radar|antenas|arco),
    // motor(fuera1|fuera2|fuera3|chorro), armas(ninguna|metralleta|canon|ambas), extra(baranda|defensas|balsa|torpedos|cohetes|aleron).
    [FamiliaMil("lanchas", "agua")]
    public sealed class Familia_Lanchas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string casco = f.Texto("casco", "v"), cabina = f.Texto("cabina", "consola"), mastil = f.Texto("mastil", "ninguno");
            string motor = f.Texto("motor", "fuera1"), arma = f.Texto("armas", "ninguna"), extra = f.Texto("extra", "baranda");
            float l = f.Num("largo", 7f), a = f.Num("ancho", 2.4f);
            var chapa = Mat.Acento;
            float z0 = -l * 0.5f, yc = 1.05f;   // popa y cubierta

            // ---- cascos
            if (casco == "catamaran")
            {
                c.Simetrico(s => Casco(c, s * a * 0.32f, a * 0.34f, l, 0f, 0.85f));
                c.Casco(chapa, 0f, (z0, a * 0.98f, 0.75f, yc, 0.08f), (l * 0.25f, a * 0.98f, 0.75f, yc, 0.08f), (l * 0.37f, a * 0.8f, 0.82f, yc, 0.15f));
            }
            else if (casco == "trimaran")
            {
                Casco(c, 0f, a * 0.5f, l, 0f, yc);
                c.Simetrico(s =>
                {
                    Casco(c, s * a * 0.62f, a * 0.17f, l * 0.55f, 0.1f, 0.75f, -l * 0.18f);
                    c.Planta(chapa, new[] { new Vector2(s * a * 0.2f, -l * 0.42f), new Vector2(s * a * 0.68f, -l * 0.38f), new Vector2(s * a * 0.68f, -l * 0.1f), new Vector2(s * a * 0.2f, l * 0.18f) }, 0.16f, 0.84f, 0.97f);
                });
            }
            else if (casco == "hidroala")
            {
                yc = 1.75f;
                Casco(c, 0f, a * 0.85f, l, 0.75f, yc);
                c.Simetrico(t =>
                {
                    float z = t * l * 0.27f;
                    c.Caja(Mat.Metal, new Vector3(0f, 0.04f, z), new Vector3(a * 0.95f, 0.07f, 0.4f), 0.025f);
                    c.Simetrico(s =>
                    {
                        c.Barra(Mat.Metal, new Vector3(s * a * 0.22f, 0.04f, z), new Vector3(s * a * 0.2f, 1.0f, z), 0.07f);
                        c.Caja(Mat.Metal, new Vector3(s * a * 0.58f, 0.27f, z), new Vector3(0.65f, 0.07f, 0.36f), 0.025f, new Vector3(0f, 0f, s * 38f));
                    });
                });
            }
            else if (casco == "carreras")
            {
                yc = 0.8f;
                c.Casco(Mat.Blanco, 0f, (z0, a * 0.55f, 0.05f, 0.35f, 0.2f), (l * 0.2f, a * 0.55f, 0f, 0.35f, 0.3f), (l * 0.5f, a * 0.04f, 0.42f, 0.5f, 0.3f));
                c.Casco(chapa, 0f, (z0, a, 0.3f, yc, 0.15f), (0f, a * 0.96f, 0.3f, yc, 0.2f), (l * 0.3f, a * 0.55f, 0.35f, yc - 0.1f, 0.25f), (l * 0.56f, 0.06f, 0.48f, 0.58f, 0.3f));
                c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * a * 0.2f, yc + 0.0f, -l * 0.1f), new Vector3(0.16f, 0.04f, l * 0.5f), 0.01f));
            }
            else Casco(c, 0f, a, l, 0f, yc);

            float anchoCub = casco == "trimaran" ? a * 0.5f : casco == "hidroala" ? a * 0.85f : a;
            c.Colision(new Vector3(0f, yc * 0.5f + 0.1f, 0f), new Vector3(casco == "trimaran" ? a * 1.45f : a, yc, l));

            // cornamusas y luces de navegacion
            float bx = casco == "carreras" ? a * 0.36f : anchoCub * 0.4f;
            c.Simetrico(t =>
            {
                c.Repetir(3, i =>
                {
                    float z = -l * 0.44f + i * l * 0.27f;
                    c.Cilindro(Mat.Metal, new Vector3(t * bx, yc + 0.03f, z), 0.045f, 0.12f, Eje.Y, 8);
                    c.Barra(Mat.Metal, new Vector3(t * bx, yc + 0.09f, z - 0.13f), new Vector3(t * bx, yc + 0.09f, z + 0.13f), 0.03f, 8);
                });
                c.Esfera(Mat.Blanco, new Vector3(t * bx * 0.7f, yc + 0.07f, l * 0.3f), 0.09f, 10, 5);
            });

            // ---- cabina
            float zc = -l * 0.08f, techo = yc + 0.9f;
            if (cabina == "consola")
            {
                c.Caja(chapa, new Vector3(0f, yc + 0.35f, zc), new Vector3(0.7f, 0.75f, 0.65f), 0.12f);
                c.Caja(Mat.Vidrio, new Vector3(0f, yc + 0.92f, zc + 0.25f), new Vector3(0.68f, 0.42f, 0.05f), 0.015f, new Vector3(-22f, 0f, 0f));
                c.Caja(Mat.Goma, new Vector3(0f, yc + 0.78f, zc - 0.22f), new Vector3(0.34f, 0.28f, 0.06f), 0.02f);
                c.Caja(Mat.Blanco, new Vector3(0f, yc + 0.25f, zc - 1.0f), new Vector3(a * 0.55f, 0.5f, 0.55f), 0.12f);
                c.Asiento(new Vector3(-0.3f, yc + 0.5f, zc - 0.9f)); c.Asiento(new Vector3(0.3f, yc + 0.5f, zc - 0.9f));
                Butaca(c, new Vector3(0f, yc, zc - 0.55f));
                techo = yc + 0.8f;
            }
            else if (cabina == "puente" || cabina == "doble")
            {
                float w = anchoCub * 0.7f, lc = l * 0.27f;
                c.Casco(chapa, 0f, (zc - lc * 0.6f, w, yc - 0.02f, yc + 0.65f, 0.12f), (zc + lc * 0.55f, w, yc - 0.02f, yc + 0.65f, 0.12f), (zc + lc * 0.8f, w * 0.7f, yc - 0.02f, yc + 0.5f, 0.15f));
                c.Casco(Mat.Vidrio, 0f, (zc - lc * 0.45f, w * 0.93f, yc + 0.63f, yc + 1.1f, 0.12f), (zc + lc * 0.3f, w * 0.93f, yc + 0.63f, yc + 1.1f, 0.12f), (zc + lc * 0.52f, w * 0.8f, yc + 0.63f, yc + 0.75f, 0.12f));
                c.Caja(chapa, new Vector3(0f, yc + 1.16f, zc - lc * 0.08f), new Vector3(w, 0.13f, lc * 0.9f), 0.05f);
                c.Simetrico(s => c.Repetir(3, i => { float z = zc - lc * 0.45f + i * lc * 0.37f; c.Barra(chapa, new Vector3(s * w * 0.47f, yc + 0.6f, z), new Vector3(s * w * 0.45f, yc + 1.14f, z), 0.05f); }));
                techo = yc + 1.22f;
                if (cabina == "doble")
                {
                    c.Caja(chapa, new Vector3(0f, yc + 1.45f, zc - lc * 0.15f), new Vector3(w * 0.66f, 0.5f, lc * 0.5f), 0.1f);
                    c.Caja(Mat.Vidrio, new Vector3(0f, yc + 1.82f, zc - lc * 0.12f), new Vector3(w * 0.62f, 0.3f, lc * 0.45f), 0.04f);
                    c.Caja(chapa, new Vector3(0f, yc + 2.02f, zc - lc * 0.15f), new Vector3(w * 0.72f, 0.12f, lc * 0.58f), 0.04f);
                    c.Simetrico(s => c.Caja(Mat.Goma, new Vector3(s * w * 0.3f, yc + 0.34f, zc - lc * 0.62f), new Vector3(0.3f, 0.5f, 0.05f), 0.015f));
                    techo = yc + 2.08f;
                }
                c.Asiento(new Vector3(-0.35f, yc + 0.5f, zc)); c.Asiento(new Vector3(0.35f, yc + 0.5f, zc));
            }
            else if (cabina == "sigilo")
            {
                float w = a * 0.48f;
                c.Casco(chapa, 0f, (zc - l * 0.3f, w * 0.85f, yc - 0.02f, yc + 0.55f, 0.3f), (zc - l * 0.12f, w, yc - 0.02f, yc + 1.15f, 0.35f), (zc + l * 0.08f, w * 0.9f, yc - 0.02f, yc + 1.1f, 0.38f), (zc + l * 0.3f, w * 0.5f, yc - 0.02f, yc + 0.2f, 0.3f));
                c.Caja(Mat.Vidrio, new Vector3(0f, yc + 0.88f, zc + l * 0.14f), new Vector3(w * 0.45f, 0.06f, l * 0.09f), 0.02f, new Vector3(32f * 7f / l, 0f, 0f));
                c.Simetrico(s => c.Caja(Mat.Vidrio, new Vector3(s * w * 0.46f, yc + 0.72f, zc - l * 0.05f), new Vector3(0.05f, 0.22f, l * 0.14f), 0.015f));
                c.Asiento(new Vector3(-0.35f, yc + 0.4f, zc)); c.Asiento(new Vector3(0.35f, yc + 0.4f, zc));
                techo = yc + 1.12f;
            }
            else if (cabina == "burbuja")
            {
                c.Casco(Mat.Vidrio, 0f, (zc - 1.0f, a * 0.3f, yc - 0.05f, yc + 0.25f, 0.35f), (zc - 0.3f, a * 0.45f, yc - 0.05f, yc + 0.55f, 0.4f), (zc + 0.5f, a * 0.4f, yc - 0.05f, yc + 0.45f, 0.4f), (zc + 1.2f, a * 0.2f, yc - 0.08f, yc + 0.02f, 0.3f));
                c.Casco(chapa, 0f, (zc - 2.1f, a * 0.3f, yc - 0.05f, yc + 0.12f, 0.3f), (zc - 0.9f, a * 0.38f, yc - 0.05f, yc + 0.38f, 0.35f));
                c.Asiento(new Vector3(0f, yc + 0.1f, zc));
                techo = yc + 0.55f;
            }
            else   // baja: timonera chata con parabrisas
            {
                c.Caja(chapa, new Vector3(0f, yc + 0.22f, zc), new Vector3(a * 0.62f, 0.5f, 1.3f), 0.15f);
                c.Caja(Mat.Vidrio, new Vector3(0f, yc + 0.6f, zc + 0.55f), new Vector3(a * 0.58f, 0.34f, 0.05f), 0.015f, new Vector3(-30f, 0f, 0f));
                Butaca(c, new Vector3(-0.3f, yc + 0.3f, zc)); Butaca(c, new Vector3(0.3f, yc + 0.3f, zc));
                c.Asiento(new Vector3(-0.3f, yc + 0.5f, zc)); c.Asiento(new Vector3(0.3f, yc + 0.5f, zc));
                techo = yc + 0.45f;
            }

            // ---- mastil
            float zm = zc - (cabina == "puente" || cabina == "doble" ? l * 0.09f : cabina == "sigilo" ? l * 0.09f : 0.4f);
            if (mastil == "radar")
            {
                var p = new Vector3(0f, techo + 0.9f, zm);
                c.Barra(Mat.Metal, new Vector3(0f, techo - 0.15f, zm), p, 0.08f);
                c.Barra(Mat.Metal, new Vector3(-0.55f, techo + 0.5f, zm), new Vector3(0.55f, techo + 0.5f, zm), 0.035f);
                var g = c.NuevoGrupo("Radar", p, Mov.Giro, Vector3.up, 0.5f);
                c.En(g, () => { c.Caja(Mat.Blanco, p + new Vector3(0f, 0.13f, 0f), new Vector3(1.2f, 0.22f, 0.16f), 0.06f); c.Cilindro(Mat.MetalOscuro, p, 0.13f, 0.12f, Eje.Y, 10); });
                c.Esfera(Mat.Blanco, new Vector3(0.55f, techo + 0.62f, zm), 0.14f, 12, 6);
            }
            else if (mastil == "antenas")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.35f, techo - 0.15f, zm), new Vector3(s * 0.75f, techo + 1.9f, zm - 0.6f), 0.028f, 6));
                c.Barra(Mat.Metal, new Vector3(0f, techo - 0.15f, zm), new Vector3(0f, techo + 1.2f, zm), 0.06f);
                c.Caja(Mat.Metal, new Vector3(0f, techo + 0.9f, zm), new Vector3(0.9f, 0.06f, 0.06f), 0.015f);
                c.Esfera(Mat.Blanco, new Vector3(0f, techo + 1.3f, zm), 0.17f, 12, 6);
            }
            else if (mastil == "arco")
            {
                float x = anchoCub * 0.45f, h = techo + 0.55f, z = casco == "catamaran" ? -l * 0.33f : -l * 0.28f;
                c.Simetrico(s => { c.Barra(chapa, new Vector3(s * x, yc - 0.05f, z + 0.45f), new Vector3(s * x * 0.85f, h, z), 0.09f); c.Barra(chapa, new Vector3(s * x, yc - 0.05f, z - 0.25f), new Vector3(s * x * 0.85f, h, z), 0.09f); });
                c.Caja(chapa, new Vector3(0f, h, z), new Vector3(x * 1.85f, 0.14f, 0.42f), 0.05f);
                c.Simetrico(s => c.Cilindro(Mat.Blanco, new Vector3(s * 0.4f, h + 0.15f, z), 0.13f, 0.2f, Eje.Z, 12));
                c.Esfera(Mat.Blanco, new Vector3(0f, h + 0.2f, z), 0.22f, 14, 7);
            }

            // ---- propulsion
            if (motor == "chorro")
                c.Simetrico(s =>
                {
                    float x = s * (casco == "catamaran" ? a * 0.32f : anchoCub * 0.22f), y = casco == "hidroala" ? 1.05f : 0.42f;
                    c.Tubo(Mat.MetalOscuro, new Vector3(x, y, z0 - 0.18f), 0.25f, 0.16f, 0.45f, Eje.Z, 14);
                    c.Tubo(Mat.Metal, new Vector3(x, y, z0 - 0.43f), 0.19f, 0.12f, 0.14f, Eje.Z, 14);
                });
            else
            {
                int n = motor == "fuera3" ? 3 : motor == "fuera2" ? 2 : 1;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * (casco == "catamaran" ? a * 0.64f : 0.6f), y = casco == "hidroala" ? yc - 0.2f : yc - 0.05f;
                    float pie = casco == "hidroala" ? 0.55f : 0.14f, z = z0 - 0.3f;
                    c.Caja(Mat.Metal, new Vector3(x, y, z0 - 0.08f), new Vector3(0.22f, 0.18f, 0.3f), 0.04f);
                    c.Caja(Mat.Goma, new Vector3(x, y + 0.22f, z), new Vector3(0.42f, 0.55f, 0.55f), 0.16f);
                    c.Caja(Mat.Blanco, new Vector3(x, y + 0.24f, z), new Vector3(0.44f, 0.08f, 0.48f), 0.02f);
                    c.Barra(Mat.Metal, new Vector3(x, y, z), new Vector3(x, pie, z), 0.09f);
                    var p = new Vector3(x, pie, z - 0.17f);
                    var g = c.NuevoGrupo("Helice_" + i, p, Mov.Giro, Vector3.forward, 8f);
                    c.En(g, () => { c.Cilindro(Mat.Metal, p, 0.06f, 0.16f, Eje.Z, 8); for (int k = 0; k < 3; k++) { float an = k * 120f + 90f; c.Caja(Mat.Metal, p + Quaternion.Euler(0f, 0f, an) * Vector3.right * 0.1f, new Vector3(0.18f, 0.09f, 0.03f), 0.01f, new Vector3(0f, 0f, an)); } });
                    c.Caja(Mat.Metal, new Vector3(x, pie, z), new Vector3(0.1f, 0.14f, 0.3f), 0.04f);
                }
            }

            // ---- extras
            if (extra == "baranda" || extra == "balsa")
            {
                c.Simetrico(s =>
                {
                    float x = s * anchoCub * 0.47f, y = yc + 0.55f;
                    var pa = new Vector3(x, y, l * 0.12f); var pb = new Vector3(x * 0.7f, y + 0.05f, l * 0.34f); var pc = new Vector3(0f, y + 0.12f, l * 0.47f);
                    c.Cable(Mat.Metal, 0.035f, 8, pa, pb, pc);
                    c.Barra(Mat.Metal, new Vector3(x, yc - 0.05f, pa.z), pa, 0.03f); c.Barra(Mat.Metal, new Vector3(x * 0.7f, yc - 0.05f, pb.z), pb, 0.03f); c.Barra(Mat.Metal, new Vector3(0f, yc - 0.05f, l * 0.44f), pc, 0.03f);
                });
                if (extra == "balsa")
                {
                    c.Cilindro(Mat.Blanco, new Vector3(0f, yc + 0.32f, -l * 0.4f), 0.36f, a * 0.55f, Eje.X, 16);
                    c.Simetrico(s => c.Cilindro(Mat.Goma, new Vector3(s * a * 0.16f, yc + 0.32f, -l * 0.4f), 0.38f, 0.09f, Eje.X, 16));
                }
            }
            else if (extra == "defensas")
                c.Simetrico(s => c.Repetir(5, i =>
                {
                    float x = s * (anchoCub * 0.5f + 0.12f), z = -l * 0.38f + i * l * 0.13f;
                    c.Cilindro(Mat.Goma, new Vector3(x, yc - 0.32f, z), 0.15f, 0.55f, Eje.Y, 12);
                    c.Barra(Mat.Metal, new Vector3(x, yc - 0.1f, z), new Vector3(s * anchoCub * 0.44f, yc + 0.05f, z), 0.02f, 6);
                }));
            else if (extra == "torpedos")
                c.Simetrico(s =>
                {
                    float x = s * a * 0.4f, z = l * 0.04f;
                    c.Tubo(Mat.MetalOscuro, new Vector3(x, yc + 0.32f, z), 0.29f, 0.22f, l * 0.36f, Eje.Z, 14);
                    c.Revolucion(Mat.Blanco, new Vector3(x, yc + 0.32f, z + l * 0.18f), Eje.Z, 12, new Vector2(0.22f, -0.2f), new Vector2(0.2f, 0.12f), new Vector2(0.1f, 0.28f), new Vector2(0f, 0.32f));
                    c.Repetir(2, i => c.Caja(Mat.Metal, new Vector3(x, yc + 0.07f, z - l * 0.1f + i * l * 0.2f), new Vector3(0.45f, 0.16f, 0.16f), 0.03f));
                });
            else if (extra == "cohetes")
            {
                var p = new Vector3(0f, yc + 0.85f, -l * 0.35f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yc + 0.35f, p.z), 0.18f, 0.75f, Eje.Y, 12);
                c.Caja(Mat.MetalOscuro, p, new Vector3(a * 0.62f, 0.55f, 1.0f), 0.08f, new Vector3(-18f, 0f, 0f));
                var q = Quaternion.Euler(-18f, 0f, 0f);
                c.Repetir(8, i => c.Cilindro(Mat.Blanco, p + q * new Vector3(-a * 0.22f + (i % 4) * a * 0.147f, -0.12f + (i / 4) * 0.24f, 0.51f), 0.09f, 0.06f, Eje.Z, 10));
            }
            else if (extra == "aleron")
            {
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(z0 + 0.7f, yc - 0.05f), new Vector2(z0 + 0.2f, yc + 0.75f), new Vector2(z0 - 0.15f, yc + 0.75f), new Vector2(z0 + 0.15f, yc - 0.05f) }, 0.09f, s * a * 0.4f, 0.95f));
                c.Caja(chapa, new Vector3(0f, yc + 0.78f, z0 + 0.05f), new Vector3(a * 0.95f, 0.09f, 0.55f), 0.03f);
            }

            // ---- armas
            if (arma != "ninguna")
            {
                bool canon = arma != "metralleta";
                float zt = l * 0.27f;
                var piv = new Vector3(0f, yc + (canon ? 0.5f : 0.75f), zt);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, (yc - 0.05f + piv.y) * 0.5f, zt), canon ? 0.42f : 0.09f, piv.y - yc + 0.05f, Eje.Y, 14);
                var (pivote, cano) = c.Torreta(piv, piv + new Vector3(0f, 0.1f, 0.35f), !canon);
                Montar(c, pivote, cano, piv, canon);
                c.Boca(piv + new Vector3(0f, 0.1f, canon ? 2.1f : 1.45f));
                if (arma == "ambas")
                {
                    var p2 = new Vector3(0f, techo + 0.35f, zc + 0.25f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, techo - 0.12f, p2.z), p2, 0.09f);
                    var mo = c.NuevoGrupo("MetralletaMount", p2);
                    var pi = c.NuevoGrupo("MetralletaPivot", p2, padre: mo);
                    var ca = c.NuevoGrupo("MetralletaBarrel", p2 + new Vector3(0f, 0.1f, 0.35f), Mov.Retroceso, Vector3.back, 0.08f, pi);
                    Montar(c, pi, ca, p2, false);
                }
            }
        }

        static void Montar(ConstructorDePieza c, Grupo pivote, Grupo cano, Vector3 piv, bool canon)
        {
            c.En(pivote, () =>
            {
                if (canon)
                {
                    c.Casco(Mat.Acento, 0f, (piv.z - 0.55f, 0.95f, piv.y - 0.08f, piv.y + 0.42f, 0.2f), (piv.z + 0.15f, 0.9f, piv.y - 0.08f, piv.y + 0.42f, 0.22f), (piv.z + 0.55f, 0.6f, piv.y - 0.05f, piv.y + 0.22f, 0.25f));
                }
                else
                {
                    c.Caja(Mat.MetalOscuro, piv + new Vector3(0f, 0.1f, 0f), new Vector3(0.22f, 0.22f, 0.6f), 0.05f);
                    c.Caja(Mat.Acento, piv + new Vector3(0f, 0.15f, 0.3f), new Vector3(0.65f, 0.45f, 0.05f), 0.015f);
                    c.Caja(Mat.Metal, piv + new Vector3(0.2f, 0.06f, 0f), new Vector3(0.16f, 0.22f, 0.26f), 0.03f);
                }
            });
            float largo = canon ? 1.55f : 1.0f;
            c.En(cano, () =>
            {
                c.Tubo(Mat.MetalOscuro, piv + new Vector3(0f, 0.1f, 0.35f + largo * 0.5f), canon ? 0.1f : 0.045f, canon ? 0.06f : 0.022f, largo, Eje.Z, 10);
                c.Cilindro(Mat.Goma, piv + new Vector3(0f, 0.1f, 0.35f + largo), canon ? 0.13f : 0.065f, 0.15f, Eje.Z, 10);
            });
        }

        // casco en V: obra viva angosta y obra muerta ancha con proa lanzada
        static void Casco(ConstructorDePieza c, float x, float a, float l, float y0, float yc, float dz = 0f)
        {
            float z0 = -l * 0.5f + dz, h = yc - y0, ym = y0 + h * 0.45f;
            c.Casco(Mat.MetalOscuro, x, (z0, a * 0.82f, y0 + 0.08f, ym + 0.04f, 0.2f), (l * 0.18f + dz, a * 0.8f, y0, ym + 0.04f, 0.32f), (l * 0.36f + dz, a * 0.48f, y0 + h * 0.12f, ym + 0.04f, 0.32f), (l * 0.47f + dz, a * 0.06f, y0 + h * 0.45f, ym + 0.1f, 0.3f));
            c.Casco(Mat.Acento, x, (z0, a * 0.96f, ym, yc, 0.08f), (l * 0.15f + dz, a, ym, yc, 0.12f), (l * 0.36f + dz, a * 0.68f, ym, yc + h * 0.06f, 0.15f), (l * 0.52f + dz, a * 0.05f, ym + h * 0.1f, yc + h * 0.14f, 0.2f));
            c.Casco(Mat.Blanco, x, (z0 - 0.02f, a * 1.02f, yc - 0.14f, yc - 0.06f, 0f), (l * 0.15f + dz, a * 1.04f, yc - 0.14f, yc - 0.06f, 0f), (l * 0.36f + dz, a * 0.73f, yc - 0.12f, yc - 0.03f, 0f), (l * 0.515f + dz, a * 0.07f, yc - 0.06f, yc + 0.03f, 0f));
        }

        // butaca vacia (los tripulantes los pone el juego)
        static void Butaca(ConstructorDePieza c, Vector3 p)
        {
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.08f, 0f), new Vector3(0.38f, 0.14f, 0.38f), 0.05f);
            c.Caja(Mat.Goma, p + new Vector3(0f, 0.38f, -0.2f), new Vector3(0.4f, 0.5f, 0.11f), 0.04f, new Vector3(-10f, 0f, 0f));
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.68f, -0.26f), new Vector3(0.22f, 0.16f, 0.1f), 0.04f);
        }
    }
}
