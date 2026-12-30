using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Aerodeslizadores y aerodinos. E: casco(ovalado|rect|redondo|pantano|cuadri|disco|birrotor), ventiladores(1..4), disposicion(popa|lados|rotor),
    // cabina(abierta|cerrada|burbuja|puente|alta), armas(ninguna|metralleta|canon), extra(ninguno|timones|rampa|radar|aletas|faros).
    [FamiliaMil("aerodeslizadores", "agua")]
    public sealed class Familia_Aerodeslizadores : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string casco = f.Texto("casco", "ovalado"), disp = f.Texto("disposicion", "popa"), cabina = f.Texto("cabina", "abierta");
            string extra = f.Texto("extra", "ninguno"), arma = f.Texto("armas", "ninguna");
            int nv = f.Entero("ventiladores", 1);
            float l = f.Num("largo", 5f), a = f.Num("ancho", 2.8f);
            var chapa = Mat.Acento;
            float yc;   // cubierta
            float zCab = l * 0.04f, zArma = l * 0.3f;

            if (casco == "ovalado" || casco == "rect" || casco == "redondo")
            {
                var borde = casco == "rect" ? Rect(a * 0.5f, l * 0.5f, 0.45f) : casco == "redondo" ? Ovalo(a * 0.5f, l * 0.5f, 20) : Ovalo(a * 0.5f, l * 0.5f, 14);
                c.Planta(Mat.Goma, Escalar(borde, 0.93f), 0.3f, 0.15f, 0.88f);
                c.Planta(Mat.Goma, borde, 0.36f, 0.43f, 0.86f);
                c.Planta(Mat.MetalOscuro, Escalar(borde, 0.93f), 0.1f, 0.63f);
                c.Planta(chapa, Escalar(borde, 0.86f), 0.34f, 0.82f, 0.92f);
                yc = 0.99f;
                // gajos del faldon
                for (int i = 0; i < borde.Length; i++)
                {
                    var p = borde[i] * 0.975f; var q = borde[(i + 1) % borde.Length] * 0.975f;
                    c.Barra(Mat.MetalOscuro, new Vector3(p.x, 0.18f, p.y), new Vector3(p.x * 0.95f, 0.62f, p.y * 0.95f), 0.035f, 6);
                    c.Barra(Mat.Metal, new Vector3(p.x * 0.86f, yc + 0.06f, p.y * 0.86f), new Vector3(q.x * 0.86f, yc + 0.06f, q.y * 0.86f), 0.025f, 6);
                }
                c.Colision(new Vector3(0f, 0.55f, 0f), new Vector3(a, 1.1f, l));
            }
            else if (casco == "pantano")
            {
                c.Casco(Mat.Metal, 0f, (-l * 0.5f, a * 0.92f, 0.05f, 0.5f, 0.15f), (l * 0.2f, a, 0f, 0.5f, 0.2f), (l * 0.42f, a * 0.8f, 0.12f, 0.58f, 0.2f), (l * 0.55f, a * 0.45f, 0.38f, 0.64f, 0.2f));
                c.Simetrico(s => { c.Caja(chapa, new Vector3(s * a * 0.46f, 0.55f, -l * 0.08f), new Vector3(0.18f, 0.2f, l * 0.82f), 0.06f); c.Caja(Mat.MetalOscuro, new Vector3(s * a * 0.25f, 0.02f, -0.1f), new Vector3(0.14f, 0.08f, l * 0.75f), 0.02f); });
                c.Repetir(5, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.5f, l * 0.1f + i * 0.28f), new Vector3(a * 0.62f, 0.035f, 0.08f), 0.01f));
                yc = 0.5f;
                c.Colision(new Vector3(0f, 0.4f, 0f), new Vector3(a, 0.8f, l));
            }
            else if (casco == "cuadri")
            {
                yc = 0.95f;
                c.Casco(chapa, 0f, (-l * 0.34f, a * 0.25f, 0.6f, 0.9f, 0.3f), (-l * 0.12f, a * 0.42f, 0.4f, 1.0f, 0.3f), (l * 0.2f, a * 0.42f, 0.4f, 0.95f, 0.3f), (l * 0.45f, a * 0.12f, 0.6f, 0.75f, 0.3f));
                c.Simetrico(sx => c.Simetrico(sz =>
                {
                    var p = new Vector3(sx * a * 0.55f, 0.85f, sz * l * 0.34f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.75f, sz * l * 0.1f), p, 0.09f);
                    Conducto(c, chapa, "Rotor" + (sx < 0 ? "I" : "D") + (sz < 0 ? "A" : "F"), p, 0.72f, true);
                }));
                Patines(c, a * 0.2f, l * 0.28f, 0.5f);
                c.Colision(new Vector3(0f, 0.7f, 0f), new Vector3(a + 1.4f, 1.0f, l));
            }
            else if (casco == "disco")
            {
                yc = 1.1f;
                c.Revolucion(chapa, new Vector3(0f, 0.8f, 0f), Eje.Y, 20, new Vector2(0.4f, -0.4f), new Vector2(a * 0.33f, -0.2f), new Vector2(a * 0.36f, 0.05f), new Vector2(a * 0.24f, 0.3f), new Vector2(0f, 0.38f));
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.8f, 0f), a * 0.36f, 0.14f, Eje.Y, 24, 6);
                for (int i = 0; i < nv; i++)
                {
                    var d = Quaternion.Euler(0f, 180f + i * 360f / nv, 0f) * Vector3.forward;
                    var p = d * (a * 0.36f + 0.85f) + new Vector3(0f, 0.8f, 0f);
                    c.Barra(Mat.MetalOscuro, d * (a * 0.3f) + new Vector3(0f, 0.8f, 0f), p - d * 0.6f, 0.13f);
                    Conducto(c, chapa, "Rotor" + i, p, 0.7f, true);
                    var pie = d * (a * 0.28f);
                    c.Barra(Mat.Metal, pie + new Vector3(0f, 0.65f, 0f), pie * 1.35f + new Vector3(0f, 0.08f, 0f), 0.06f);
                    c.Cilindro(Mat.Goma, pie * 1.35f + new Vector3(0f, 0.05f, 0f), 0.17f, 0.1f, Eje.Y, 10);
                }
                c.Colision(new Vector3(0f, 0.7f, 0f), new Vector3(a + 2f, 1.2f, a + 2f));
            }
            else   // birrotor
            {
                yc = 1.0f;
                c.Casco(chapa, 0f, (-l * 0.5f, 0.15f, 0.9f, 1.05f, 0.3f), (-l * 0.2f, a * 0.3f, 0.45f, 1.0f, 0.3f), (l * 0.22f, a * 0.36f, 0.4f, 0.95f, 0.3f), (l * 0.5f, a * 0.14f, 0.55f, 0.75f, 0.3f));
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * (a * 0.18f + 1.3f), 0.95f, -0.1f);
                    c.Caja(chapa, new Vector3(s * (a * 0.18f + 0.3f), 0.9f, -0.1f), new Vector3(0.7f, 0.14f, 0.55f), 0.05f);
                    Conducto(c, chapa, s < 0 ? "RotorI" : "RotorD", p, 1.0f, true);
                    c.Perfil(chapa, new[] { new Vector2(-l * 0.33f, 0.9f), new Vector2(-l * 0.48f, 1.8f), new Vector2(-l * 0.57f, 1.8f), new Vector2(-l * 0.5f, 0.9f) }, 0.08f, s * 0.14f, 0.95f);
                });
                Patines(c, a * 0.22f, l * 0.25f, 0.5f);
                c.Colision(new Vector3(0f, 0.8f, 0f), new Vector3(a + 3.6f, 1.2f, l));
            }

            // ---- ventiladores de empuje
            if (disp == "popa" && casco != "disco" && casco != "cuadri")
            {
                float r = casco == "pantano" ? a * 0.45f : nv == 1 ? Mathf.Min(1.0f, a * 0.36f) : nv == 2 ? a * 0.2f : a * 0.14f;
                for (int i = 0; i < nv; i++)
                {
                    float x = nv == 1 ? 0f : (i - (nv - 1) * 0.5f) * (r * 2f + 0.16f);
                    float z = casco == "redondo" ? -l * 0.28f : -l * 0.33f;
                    var p = new Vector3(x, yc + r + (casco == "pantano" ? 0.25f : 0.12f), z);
                    if (casco == "pantano")
                    {
                        // jaula abierta
                        Aro(c, Mat.MetalOscuro, p + new Vector3(0f, 0f, -0.2f), r + 0.04f, r - 0.04f, 0.07f, Eje.Z, 20);
                        Aro(c, Mat.MetalOscuro, p + new Vector3(0f, 0f, 0.25f), r + 0.04f, r - 0.04f, 0.07f, Eje.Z, 20);
                        for (int k = 0; k < 10; k++) { var d = Quaternion.Euler(0f, 0f, k * 36f) * Vector3.right * r; c.Barra(Mat.Metal, p + d + new Vector3(0f, 0f, -0.2f), p + d + new Vector3(0f, 0f, 0.25f), 0.025f, 6); c.Barra(Mat.Metal, p + new Vector3(0f, 0f, 0.25f), p + d + new Vector3(0f, 0f, 0.25f), 0.015f, 6); }
                        c.Caja(Mat.MetalOscuro, new Vector3(0f, p.y - 0.35f, z + 0.35f), new Vector3(0.45f, 0.5f, 0.5f), 0.1f);
                        c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * 0.55f, yc, z + 0.2f), new Vector3(s * 0.15f, p.y - 0.1f, z + 0.2f), 0.06f));
                        Aspas(c, "Ventilador" + i, p, r * 0.93f, false);
                    }
                    else
                    {
                        Conducto(c, chapa, "Ventilador" + i, p, r, false);
                        c.Caja(Mat.MetalOscuro, new Vector3(x, yc + 0.1f, z), new Vector3(r * 1.1f, 0.24f, 0.45f), 0.06f);
                    }
                }
            }
            else if (disp == "lados")
            {
                float r = a * 0.24f;
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * (a * 0.5f - r * 0.35f), yc + r + 0.3f, -l * 0.22f);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * a * 0.22f, yc, p.z), p + new Vector3(-s * r * 0.3f, -r, 0f), 0.11f);
                    Conducto(c, chapa, s < 0 ? "VentiladorI" : "VentiladorD", p, r, false);
                });
                c.Caja(chapa, new Vector3(0f, yc + 0.2f, -l * 0.3f), new Vector3(a * 0.32f, 0.45f, l * 0.2f), 0.12f);
                c.Simetrico(s => c.Caja(Mat.Goma, new Vector3(s * a * 0.1f, yc + 0.45f, -l * 0.3f), new Vector3(0.14f, 0.07f, l * 0.13f), 0.02f));
            }

            // ---- cabina
            if (cabina == "abierta")
            {
                float y = yc + 0.05f;
                c.Simetrico(s => { Silla(c, new Vector3(s * 0.34f, y, zCab)); c.Asiento(new Vector3(s * 0.34f, y + 0.25f, zCab)); });
                c.Caja(chapa, new Vector3(0f, y + 0.2f, zCab + 0.75f), new Vector3(1.2f, 0.4f, 0.35f), 0.1f);
                c.Caja(Mat.Vidrio, new Vector3(0f, y + 0.55f, zCab + 0.78f), new Vector3(1.1f, 0.34f, 0.04f), 0.012f, new Vector3(-28f, 0f, 0f));
                Aro(c, Mat.Goma, new Vector3(-0.34f, y + 0.45f, zCab + 0.48f), 0.18f, 0.13f, 0.045f, Eje.Z, 14);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.34f, y + 0.45f, zCab + 0.48f), new Vector3(-0.34f, y + 0.3f, zCab + 0.68f), 0.035f);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.49f, y + 0.45f, zCab + 0.48f), new Vector3(-0.19f, y + 0.45f, zCab + 0.48f), 0.02f);
            }
            else if (cabina == "cerrada")
            {
                float w = a * 0.64f;
                c.Casco(chapa, 0f, (zCab - l * 0.2f, w, yc - 0.05f, yc + 0.5f, 0.15f), (zCab + l * 0.28f, w, yc - 0.05f, yc + 0.5f, 0.15f));
                c.Casco(Mat.Vidrio, 0f, (zCab - l * 0.17f, w * 0.95f, yc + 0.48f, yc + 0.9f, 0.15f), (zCab + l * 0.17f, w * 0.95f, yc + 0.48f, yc + 0.9f, 0.15f), (zCab + l * 0.27f, w * 0.85f, yc + 0.48f, yc + 0.58f, 0.15f));
                c.Caja(chapa, new Vector3(0f, yc + 0.93f, zCab - 0.05f), new Vector3(w * 0.95f, 0.1f, l * 0.36f), 0.04f);
                c.Simetrico(s => c.Repetir(3, i => c.Barra(chapa, new Vector3(s * w * 0.48f, yc + 0.48f, zCab - 0.65f + i * 0.65f), new Vector3(s * w * 0.46f, yc + 0.92f, zCab - 0.65f + i * 0.65f), 0.045f)));
                c.Asiento(new Vector3(-0.35f, yc + 0.3f, zCab)); c.Asiento(new Vector3(0.35f, yc + 0.3f, zCab));
            }
            else if (cabina == "burbuja")
            {
                float y = casco == "disco" ? 1.1f : yc;
                float z = casco == "disco" ? 0f : casco == "cuadri" || casco == "birrotor" ? l * 0.08f : zCab + l * 0.1f;
                c.Revolucion(Mat.Vidrio, new Vector3(0f, y - 0.05f, z), Eje.Y, 18, new Vector2(0.72f, 0f), new Vector2(0.68f, 0.3f), new Vector2(0.5f, 0.55f), new Vector2(0.25f, 0.68f), new Vector2(0f, 0.72f));
                Aro(c, Mat.MetalOscuro, new Vector3(0f, y, z), 0.8f, 0.68f, 0.1f, Eje.Y, 20);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, y + 0.66f, z - 0.3f), new Vector3(0f, y + 0.66f, z + 0.3f), 0.04f);
                c.Asiento(new Vector3(0f, y, z));
            }
            else if (cabina == "puente")
            {
                float x = casco == "rect" && arma == "ninguna" ? a * 0.26f : 0f;
                float z = arma == "canon" ? -l * 0.05f : zCab - l * 0.08f;
                c.Caja(chapa, new Vector3(x, yc + 0.45f, z), new Vector3(a * 0.36f, 0.95f, l * 0.24f), 0.12f);
                c.Caja(Mat.Vidrio, new Vector3(x, yc + 1.15f, z + 0.05f), new Vector3(a * 0.34f, 0.45f, l * 0.2f), 0.05f);
                c.Caja(chapa, new Vector3(x, yc + 1.45f, z), new Vector3(a * 0.4f, 0.14f, l * 0.26f), 0.05f);
                c.Barra(Mat.Metal, new Vector3(x, yc + 1.5f, z - 0.3f), new Vector3(x, yc + 2.3f, z - 0.45f), 0.045f);
                c.Caja(Mat.Metal, new Vector3(x, yc + 2.05f, z - 0.4f), new Vector3(0.7f, 0.05f, 0.05f), 0.01f);
                c.Asiento(new Vector3(x - 0.25f, yc + 0.9f, z)); c.Asiento(new Vector3(x + 0.25f, yc + 0.9f, z));
            }
            else   // alta: butaca elevada sobre caballete
            {
                float z = -l * 0.1f, y = yc + 0.75f;
                c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.Metal, new Vector3(s * 0.45f, yc, z + t * 0.4f), new Vector3(s * 0.3f, y, z + t * 0.25f), 0.05f)));
                c.Caja(chapa, new Vector3(0f, y, z), new Vector3(0.8f, 0.1f, 0.65f), 0.04f);
                Silla(c, new Vector3(0f, y + 0.05f, z));
                c.Barra(Mat.MetalOscuro, new Vector3(-0.45f, yc, z + 0.55f), new Vector3(-0.45f, y + 0.65f, z + 0.3f), 0.035f);
                c.Asiento(new Vector3(0f, y + 0.3f, z)); c.Asiento(new Vector3(0f, yc + 0.3f, l * 0.15f));
            }

            // ---- extras
            if (extra == "timones")
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-l * 0.42f, yc), new Vector2(-l * 0.46f, yc + 1.5f), new Vector2(-l * 0.54f, yc + 1.5f), new Vector2(-l * 0.5f, yc) }, 0.09f, s * a * 0.24f, 0.95f));
            else if (extra == "rampa")
            {
                c.Caja(Mat.Metal, new Vector3(0f, yc + 0.3f, l * 0.47f), new Vector3(a * 0.5f, 0.1f, 1.1f), 0.03f, new Vector3(-38f, 0f, 0f));
                c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, yc + 0.09f + i * 0.16f, l * 0.415f + i * 0.2f), new Vector3(a * 0.46f, 0.04f, 0.06f), 0.01f, new Vector3(-38f, 0f, 0f)));
                c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(-a * 0.16f + (i / 2) * 0.62f, yc + 0.27f, l * 0.05f + (i % 2) * 0.75f), new Vector3(0.55f, 0.5f, 0.65f), 0.06f, new Vector3(0f, c.Rango(-7f, 7f), 0f)));
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * a * 0.4f, yc + 0.22f, l * 0.12f), new Vector3(0.14f, 0.45f, l * 0.52f), 0.05f));
            }
            else if (extra == "radar")
            {
                var p = new Vector3(0f, yc + 1.75f, -l * 0.3f);
                c.Barra(Mat.Metal, new Vector3(0f, yc + 0.3f, p.z), p, 0.07f);
                var g = c.NuevoGrupo("Radar", p, Mov.Giro, Vector3.up, 0.5f);
                c.En(g, () => { c.Caja(Mat.Metal, p + new Vector3(0f, 0.14f, 0f), new Vector3(1.3f, 0.24f, 0.12f), 0.05f); c.Cilindro(Mat.MetalOscuro, p, 0.11f, 0.14f, Eje.Y, 10); });
            }
            else if (extra == "aletas")
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * a * 0.52f, yc + 0.05f, -l * 0.12f), new Vector3(0.8f, 0.1f, l * 0.34f), 0.04f, new Vector3(0f, 0f, s * 22f)));
            else if (extra == "faros")
            {
                float y = casco == "disco" ? 0.9f : yc + 0.1f, z = casco == "disco" ? a * 0.34f : l * 0.33f;
                c.Simetrico(s => { c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.4f, y + 0.08f, z), 0.15f, 0.22f, Eje.Z, 12); c.Cilindro(Mat.Blanco, new Vector3(s * 0.4f, y + 0.08f, z + 0.12f), 0.12f, 0.04f, Eje.Z, 12); });
            }

            // ---- armas
            if (arma != "ninguna")
            {
                bool canon = arma == "canon";
                float z = casco == "birrotor" ? l * 0.36f : zArma;
                float yb = casco == "birrotor" ? 0.85f : yc;
                var piv = new Vector3(0f, yb + (canon ? 0.5f : 0.75f), z);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, (yb + piv.y) * 0.5f, z), canon ? 0.4f : 0.08f, piv.y - yb, Eje.Y, 14);
                var (pivote, cano) = c.Torreta(piv, piv + new Vector3(0f, 0.08f, 0.3f), !canon);
                c.En(pivote, () =>
                {
                    c.Caja(canon ? chapa : Mat.MetalOscuro, piv + new Vector3(0f, 0.1f, 0f), canon ? new Vector3(0.85f, 0.42f, 0.8f) : new Vector3(0.2f, 0.2f, 0.55f), 0.09f);
                    if (!canon) c.Caja(chapa, piv + new Vector3(0f, 0.14f, 0.3f), new Vector3(0.6f, 0.42f, 0.05f), 0.015f);
                });
                float largo = canon ? 1.6f : 0.95f;
                c.En(cano, () =>
                {
                    c.Tubo(Mat.MetalOscuro, piv + new Vector3(0f, 0.1f, 0.3f + largo * 0.5f), canon ? 0.09f : 0.04f, canon ? 0.05f : 0.02f, largo, Eje.Z, 10);
                    c.Cilindro(Mat.Goma, piv + new Vector3(0f, 0.1f, 0.3f + largo), canon ? 0.12f : 0.06f, 0.14f, Eje.Z, 10);
                });
                c.Boca(piv + new Vector3(0f, 0.1f, 0.4f + largo));
            }
        }

        // aro abierto de seccion rectangular (sin tapas)
        static void Aro(ConstructorDePieza c, Mat mat, Vector3 centro, float ext, float inte, float largo, Eje eje, int n)
        {
            var m = c.Actual.De(mat);
            Vector3 w = eje == Eje.Y ? Vector3.up : eje == Eje.X ? Vector3.right : Vector3.forward;
            Vector3 u = eje == Eje.Y ? Vector3.right : Vector3.up, v = Vector3.Cross(w, u);
            float h = largo * 0.5f;
            for (int i = 0; i < n; i++)
            {
                float g = i * Mathf.PI * 2f / n, g2 = (i + 1) * Mathf.PI * 2f / n;
                Vector3 d = u * Mathf.Cos(g) + v * Mathf.Sin(g), e = u * Mathf.Cos(g2) + v * Mathf.Sin(g2), medio = (d + e) * 0.5f;
                Vector3 P(Vector3 r, float radio, float z) => centro + r * radio + w * z;
                void Q(Vector3 a, Vector3 b, Vector3 cc, Vector3 dd, Vector3 fuera) { m.Tri(a, b, cc, fuera); m.Tri(a, cc, dd, fuera); }
                Q(P(d, ext, -h), P(e, ext, -h), P(e, ext, h), P(d, ext, h), medio);
                Q(P(d, inte, -h), P(e, inte, -h), P(e, inte, h), P(d, inte, h), medio * -1f);
                Q(P(d, inte, h), P(e, inte, h), P(e, ext, h), P(d, ext, h), w);
                Q(P(d, inte, -h), P(e, inte, -h), P(e, ext, -h), P(d, ext, -h), w * -1f);
            }
        }

        // ventilador entubado; horizontal = eje vertical (sustentacion)
        static void Conducto(ConstructorDePieza c, Mat mat, string nombre, Vector3 p, float r, bool horizontal)
        {
            var eje = horizontal ? Eje.Y : Eje.Z;
            float fondo = horizontal ? 0.34f : 0.55f;
            Aro(c, mat, p, r, r * 0.84f, fondo, eje, 20);
            Aro(c, Mat.MetalOscuro, p + (horizontal ? Vector3.up : Vector3.back) * (fondo * 0.5f), r * 0.98f, r * 0.86f, 0.08f, eje, 20);
            var u = Vector3.right; var v = horizontal ? Vector3.forward : Vector3.up;
            var atras = (horizontal ? Vector3.down : Vector3.back) * (fondo * 0.3f);
            c.Barra(Mat.MetalOscuro, p + atras - u * r * 0.9f, p + atras + u * r * 0.9f, 0.04f, 6);
            c.Barra(Mat.MetalOscuro, p + atras - v * r * 0.9f, p + atras + v * r * 0.9f, 0.04f, 6);
            c.Cilindro(Mat.MetalOscuro, p + atras * 0.6f, r * 0.2f, fondo * 0.5f, eje, 10);
            Aspas(c, nombre, p, r * 0.82f, horizontal);
        }

        static void Aspas(ConstructorDePieza c, string nombre, Vector3 p, float r, bool horizontal)
        {
            var g = c.NuevoGrupo(nombre, p, Mov.Giro, horizontal ? Vector3.up : Vector3.forward, 5f);
            c.En(g, () =>
            {
                c.Revolucion(Mat.Metal, p, horizontal ? Eje.Y : Eje.Z, 10, new Vector2(r * 0.18f, -0.08f), new Vector2(r * 0.16f, 0.1f), new Vector2(0f, 0.18f));
                for (int i = 0; i < 5; i++)
                {
                    var rot = horizontal ? new Vector3(0f, i * 72f, 0f) : new Vector3(0f, 0f, i * 72f + 18f);
                    var d = Quaternion.Euler(rot.x, rot.y, rot.z) * Vector3.right;
                    c.Caja(Mat.Metal, p + d * (r * 0.55f), horizontal ? new Vector3(r * 0.9f, 0.04f, r * 0.24f) : new Vector3(r * 0.9f, r * 0.24f, 0.04f), 0.012f, rot);
                }
            });
        }

        static void Patines(ConstructorDePieza c, float x, float largo, float y)
        {
            c.Simetrico(s =>
            {
                c.Barra(Mat.Metal, new Vector3(s * (x + 0.3f), 0.06f, -largo), new Vector3(s * (x + 0.3f), 0.06f, largo), 0.06f);
                c.Barra(Mat.Metal, new Vector3(s * (x + 0.3f), 0.06f, largo), new Vector3(s * (x + 0.3f), 0.24f, largo + 0.25f), 0.06f);
                c.Simetrico(t => c.Barra(Mat.Metal, new Vector3(s * (x + 0.3f), 0.06f, t * largo * 0.6f), new Vector3(s * x * 0.7f, y, t * largo * 0.6f), 0.045f));
            });
        }

        static void Silla(ConstructorDePieza c, Vector3 p)
        {
            c.Caja(Mat.Goma, p + new Vector3(0f, 0.18f, 0f), new Vector3(0.45f, 0.14f, 0.45f), 0.05f);
            c.Caja(Mat.Goma, p + new Vector3(0f, 0.55f, -0.24f), new Vector3(0.45f, 0.65f, 0.12f), 0.05f, new Vector3(-10f, 0f, 0f));
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.06f, 0f), new Vector3(0.25f, 0.14f, 0.25f), 0.03f);
        }

        static Vector2[] Ovalo(float x, float z, int n)
        {
            var p = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float g = i * Mathf.PI * 2f / n, cs = Mathf.Cos(g), sn = Mathf.Sin(g);
                p[i] = new Vector2(Mathf.Sign(cs) * Mathf.Pow(Mathf.Abs(cs), 0.8f) * x, Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), 0.8f) * z);
            }
            return p;
        }

        static Vector2[] Rect(float x, float z, float ch) => new[]
        {
            new Vector2(-x + ch, -z), new Vector2(0f, -z), new Vector2(x - ch, -z), new Vector2(x, -z + ch), new Vector2(x, 0f), new Vector2(x, z - ch),
            new Vector2(x - ch, z), new Vector2(0f, z), new Vector2(-x + ch, z), new Vector2(-x, z - ch), new Vector2(-x, 0f), new Vector2(-x, -z + ch)
        };

        static Vector2[] Escalar(Vector2[] p, float k)
        {
            var r = new Vector2[p.Length];
            for (int i = 0; i < p.Length; i++) r[i] = p[i] * k;
            return r;
        }
    }
}
