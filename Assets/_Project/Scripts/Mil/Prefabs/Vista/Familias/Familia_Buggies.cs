using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Arenero tubular. E: jaula(arco|cerrada|fastback|baja|torre), morro(punta|recto|cuna|defensa), motor(expuesto|tapado|turbo|delantero),
    // rodado(iguales|traseras|seis), paneles, extra(ninguno|aleron|auxilio|faros|bandera|bultos|bidones), asientos, armas.
    [FamiliaMil("buggies", "ruedas")]
    public sealed class Familia_Buggies : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string jaula = f.Texto("jaula", "cerrada"), morro = f.Texto("morro", "punta"), motor = f.Texto("motor", "expuesto");
            string rodado = f.Texto("rodado", "traseras"), extra = f.Texto("extra", "ninguno"), arma = f.Texto("armas", "ninguna");
            int asientos = f.Entero("asientos", 2);
            float rd = f.Num("rueda", 0.4f), rt = rodado == "iguales" ? rd : rd * 1.3f;
            float ancho = f.Num("ancho", 1.9f), xr = ancho * 0.5f, hw = asientos == 1 ? 0.36f : 0.52f;
            float y0 = rd * 0.85f, y1 = y0 + 0.38f;
            float zd = 1.25f, zt = asientos > 2 ? -1.6f : -1.15f, zCola = zt - 0.35f;
            var chapa = Mat.Acento; var tubo = Mat.Acento;
            Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            void T(Vector3 a, Vector3 b, float r = 0.04f) => c.Barra(tubo, a, b, r, 8);
            void Cruz(float y, float z, float w, float r = 0.04f) => T(V(-w, y, z), V(w, y, z), r);

            // bastidor: piso, largueros y travesanos
            c.Caja(Mat.MetalOscuro, V(0, y0, (zCola + 0.7f) * 0.5f), V(hw * 1.9f, 0.05f, 0.7f - zCola), 0.015f);
            c.Simetrico(s =>
            {
                T(V(s * hw, y0, zCola), V(s * hw, y0, 0.65f), 0.05f);
                T(V(s * hw, y1, zCola), V(s * hw, y1, 0.65f));
                T(V(s * hw, y0, 0.65f), V(s * hw, y1, 0.65f));
                T(V(s * hw, y0, zCola), V(s * hw, y1, zCola));
                T(V(s * hw, y0, -0.45f), V(s * hw, y1, -0.45f), 0.03f);
                T(V(s * hw, y0, -0.45f), V(s * hw, y1, 0.65f), 0.025f);
            });
            Cruz(y0, zCola, hw); Cruz(y1, zCola, hw); Cruz(y0, 0.65f, hw);
            // morro
            float zm = zd + 0.3f;
            if (morro == "punta")
            {
                c.Simetrico(s => { T(V(s * hw, y1, 0.65f), V(s * 0.12f, y0 + 0.16f, zm + 0.25f)); T(V(s * hw, y0, 0.65f), V(s * 0.12f, y0, zm + 0.25f), 0.05f); T(V(s * 0.12f, y0, zm + 0.25f), V(s * 0.12f, y0 + 0.16f, zm + 0.25f)); });
                Cruz(y0 + 0.16f, zm + 0.25f, 0.12f); Cruz(y0, zm + 0.25f, 0.12f);
            }
            else if (morro == "recto")
            {
                c.Simetrico(s => { T(V(s * hw, y1, 0.65f), V(s * hw, y1 - 0.08f, zm)); T(V(s * hw, y0, 0.65f), V(s * hw, y0, zm), 0.05f); T(V(s * hw, y0, zm), V(s * hw, y1 - 0.08f, zm)); });
                Cruz(y1 - 0.08f, zm, hw); Cruz(y0, zm, hw);
                c.Caja(chapa, V(0, y1 - 0.05f, (zm + 0.65f) * 0.5f), V(hw * 1.7f, 0.05f, zm - 0.7f), 0.02f, V(4, 0, 0));
            }
            else if (morro == "cuna")
            {
                c.Casco(chapa, 0, (0.62f, hw * 2.1f, y0, y1 + 0.08f, 0.14f), (1.15f, hw * 1.7f, y0, y1 - 0.08f, 0.18f), (zm + 0.3f, hw * 0.8f, y0, y0 + 0.13f, 0.25f));
                c.Caja(Mat.Negro, V(0, y1 - 0.01f, 0.95f), V(0.14f, 0.03f, 0.55f), 0.008f, V(16, 0, 0));
            }
            else
            {
                c.Simetrico(s => { T(V(s * hw, y1, 0.65f), V(s * hw * 0.7f, y1 - 0.1f, zm)); T(V(s * hw, y0, 0.65f), V(s * hw * 0.7f, y0, zm), 0.05f); T(V(s * hw * 0.7f, y0, zm), V(s * hw * 0.7f, y1 - 0.1f, zm)); });
                Cruz(y1 - 0.1f, zm, hw * 0.7f);
                c.Cable(Mat.MetalOscuro, 0.055f, 8, V(-xr * 0.75f, y0, zm), V(-hw * 0.8f, y1 + 0.18f, zm + 0.22f), V(hw * 0.8f, y1 + 0.18f, zm + 0.22f), V(xr * 0.75f, y0, zm));
                Cruz(y0 + 0.04f, zm + 0.12f, xr * 0.75f, 0.05f);
                c.Repetir(4, i => c.Barra(Mat.MetalOscuro, V(-0.27f + i * 0.18f, y0, zm + 0.1f), V(-0.27f + i * 0.18f, y1 + 0.18f, zm + 0.22f), 0.025f));
            }
            // faros delanteros
            float zf = morro == "cuna" ? 1.05f : zm - 0.04f, yf = morro == "cuna" ? y1 + 0.02f : y1 - 0.08f;
            c.Simetrico(s =>
            {
                float x = s * (morro == "punta" ? 0.24f : hw * 0.55f), z = morro == "punta" ? 1.2f : zf, y = morro == "punta" ? y0 + 0.3f : yf + 0.05f;
                c.Cilindro(Mat.MetalOscuro, V(x, y, z), 0.085f, 0.11f, Eje.Z, 10);
                c.Cilindro(Mat.LuzAmbar, V(x, y, z + 0.065f), 0.065f, 0.02f, Eje.Z, 10);
            });

            // ruedas y suspension
            void Eje_(string n, float z, float r, float w)
            {
                c.Simetrico(s =>
                {
                    var p = V(s * xr, r, z);
                    Rueda(c, n + (s < 0 ? "I" : "D"), p, r, w);
                    var hub = V(s * (xr - w * 0.4f), r, z);
                    c.Barra(Mat.MetalOscuro, V(s * hw * 0.55f, y0, z - 0.22f), hub, 0.04f);
                    c.Barra(Mat.MetalOscuro, V(s * hw * 0.55f, y0, z + 0.22f), hub, 0.04f);
                    var arriba = V(s * hw * 0.7f, y1 + 0.12f, z);
                    c.Barra(Mat.Acero, V(s * (xr - w * 0.7f), r, z), arriba, 0.028f, 6);
                    c.Barra(Mat.Rojo, Vector3.Lerp(V(s * (xr - w * 0.7f), r, z), arriba, 0.3f), Vector3.Lerp(V(s * (xr - w * 0.7f), r, z), arriba, 0.75f), 0.06f, 8);
                    T(arriba, V(s * hw, y1, z + (z > 0 ? -0.6f : 0.35f)), 0.03f);
                });
                Cruz(y1 + 0.12f, z, hw * 0.7f, 0.035f);
                Cruz(y0, z, hw * 0.6f, 0.035f);
            }
            Eje_("RuedaD", zd, rd, 0.26f);
            Eje_("RuedaT", zt, rt, rodado == "iguales" ? 0.28f : 0.38f);
            if (rodado == "seis") Eje_("RuedaM", zt + rt * 2.15f, rt, 0.34f);

            // puesto de manejo
            float[] xs = asientos == 1 ? new[] { 0f } : new[] { -0.25f, 0.25f };
            for (int i = 0; i < asientos; i++)
            {
                float x = xs[i % xs.Length], z = i < 2 ? -0.15f : -0.85f;
                c.Caja(Mat.Cuero, V(x, y0 + 0.14f, z), V(0.4f, 0.12f, 0.42f), 0.05f);
                c.Caja(Mat.Cuero, V(x, y0 + 0.45f, z - 0.25f), V(0.4f, 0.62f, 0.12f), 0.05f, V(-14, 0, 0));
                c.Asiento(V(x, y0 + 0.22f, z));
            }
            float xv = xs[0];
            c.Anillo(Mat.Goma, V(xv, y1 + 0.14f, 0.28f), 0.16f, 0.045f, Eje.Z, 14, 6);
            c.Barra(Mat.Metal, V(xv, y1 + 0.14f, 0.28f), V(xv, y1 - 0.05f, 0.6f), 0.025f, 6);
            c.Caja(chapa, V(0, y1 - 0.04f, 0.62f), V(hw * 2f, 0.14f, 0.12f), 0.04f);

            // jaula
            float alto = y1 + (jaula == "torre" ? 1.15f : 0.82f), hj = hw * 0.92f;
            float zatras = asientos > 2 ? -1.2f : -0.55f;
            float yTecho = alto;
            if (jaula == "arco")
            {
                c.Cable(tubo, 0.055f, 8, V(-hw, y1, zatras), V(-hj, alto, zatras - 0.05f), V(hj, alto, zatras - 0.05f), V(hw, y1, zatras));
                c.Simetrico(s => T(V(s * hj, alto, zatras - 0.05f), V(s * hw, y1, zCola), 0.04f));
            }
            else if (jaula == "cerrada" || jaula == "torre")
            {
                c.Simetrico(s =>
                {
                    c.Cable(tubo, 0.05f, 8, V(s * hw, y1, 0.65f), V(s * hj, alto, 0.15f), V(s * hj, alto, zatras), V(s * hw, y1, zCola));
                    T(V(s * hw, y1, zatras), V(s * hj, alto, zatras));
                });
                Cruz(alto, 0.15f, hj, 0.05f); Cruz(alto, zatras, hj, 0.05f);
                if (jaula == "torre")
                {
                    c.Caja(chapa, V(0, alto + 0.05f, (0.15f + zatras) * 0.5f), V(hj * 2.2f, 0.07f, 0.2f - zatras), 0.03f);
                    Cruz(y1 + 0.55f, zatras, hj, 0.03f);
                    c.Simetrico(s => T(V(s * hj, y1 + 0.5f, zatras), V(-s * hj, alto, zatras), 0.025f));
                }
                else { T(V(-hj, alto, 0.15f), V(hj, alto, zatras), 0.03f); T(V(hj, alto, 0.15f), V(-hj, alto, zatras), 0.03f); }
            }
            else if (jaula == "fastback")
            {
                c.Simetrico(s => c.Cable(tubo, 0.05f, 8, V(s * hw, y1, 0.65f), V(s * hj * 0.85f, alto - 0.08f, -0.15f), V(s * hj * 0.85f, alto - 0.08f, -0.5f), V(s * hw * 0.6f, y1 + 0.1f, zCola - 0.15f)));
                Cruz(alto - 0.08f, -0.15f, hj * 0.85f); Cruz(alto - 0.08f, -0.5f, hj * 0.85f); Cruz(y1 + 0.1f, zCola - 0.15f, hw * 0.6f);
                c.Caja(chapa, V(0, alto - 0.05f, -0.33f), V(hj * 1.75f, 0.05f, 0.42f), 0.02f);
                yTecho = alto - 0.08f;
            }
            else // baja
            {
                c.Caja(chapa, V(0, y1 + 0.18f, zatras - 0.25f), V(hw * 1.8f, 0.3f, 0.4f), 0.12f);
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, V(s * 0.25f, y1 + 0.3f, zatras - 0.2f), V(s * 0.25f, y1 + 0.62f, zatras - 0.1f), 0.05f); T(V(s * hw, y1, 0.65f), V(s * hw * 0.9f, y1 + 0.3f, 0.45f), 0.03f); });
                Cruz(y1 + 0.3f, 0.45f, hw * 0.9f, 0.03f);
                c.Caja(Mat.Vidrio, V(0, y1 + 0.2f, 0.53f), V(hw * 1.6f, 0.24f, 0.02f), 0, V(-32, 0, 0));
                yTecho = y1 + 0.45f;
            }
            if (f.Si("paneles"))
                c.Simetrico(s =>
                {
                    c.Perfil(chapa, new[] { new Vector2(zCola + 0.05f, y0), new Vector2(0.65f, y0), new Vector2(0.65f, y1 + 0.02f), new Vector2(0.1f, y1 - 0.08f), new Vector2(-0.55f, y1 + 0.1f), new Vector2(zCola + 0.05f, y1 + 0.04f) }, 0.07f, s * (hw + 0.04f), 0.93f);
                    c.Caja(Mat.Blanco, V(s * (hw + 0.085f), y0 + 0.2f, -0.2f), V(0.012f, 0.18f, 0.3f));
                });

            // motor
            float ym = y0 + 0.2f, zmo = zt - 0.05f;
            if (motor == "delantero")
            {
                c.Caja(chapa, V(0, y1 - 0.08f, 0.98f), V(hw * 1.1f, 0.32f, 0.6f), 0.09f);
                c.Repetir(4, i => c.Caja(Mat.Negro, V(0, y1 + 0.085f, 0.8f + i * 0.12f), V(hw * 0.7f, 0.02f, 0.05f)));
                c.Simetrico(s => c.Cable(Mat.Acero, 0.045f, 8, V(s * hw * 0.55f, y1 - 0.1f, 0.9f), V(s * (hw + 0.14f), y1 - 0.18f, 0.6f), V(s * (hw + 0.14f), y0, zt + 0.5f)));
                c.Caja(Mat.MetalOscuro, V(0, ym, zmo), V(0.4f, 0.28f, 0.35f), 0.08f);
            }
            else
            {
                c.Caja(Mat.MetalOscuro, V(0, ym, zmo), V(0.55f, 0.38f, 0.55f), 0.07f);
                if (motor == "tapado")
                {
                    c.Casco(chapa, 0, (zCola - 0.12f, hw * 1.2f, y0 + 0.2f, y1 + 0.08f, 0.2f), (zt + 0.45f, hw * 1.95f, y0 + 0.3f, y1 + 0.22f, 0.2f));
                    c.Repetir(3, i => c.Caja(Mat.Negro, V(0, y1 + 0.13f + i * 0.03f, zt - 0.2f + i * 0.17f), V(hw * 1.1f, 0.05f, 0.07f)));
                    c.Simetrico(s => c.Tubo(Mat.Acero, V(s * 0.2f, y0 + 0.14f, zCola - 0.16f), 0.075f, 0.05f, 0.25f));
                }
                else
                {
                    c.Simetrico(s => c.Repetir(3, i => c.Cilindro(Mat.Acero, V(s * 0.19f, ym + 0.27f, zmo - 0.17f + i * 0.17f), 0.075f, 0.18f, Eje.Y, 8)));
                    c.Cilindro(Mat.Naranja, V(0, ym + 0.25f, zmo), 0.07f, 0.45f, Eje.Z, 10);
                    if (motor == "turbo")
                        c.Simetrico(s => c.Cable(Mat.Acero, 0.07f, 10, V(s * 0.26f, ym + 0.1f, zmo + 0.1f), V(s * 0.3f, ym + 0.15f, zCola - 0.05f), V(s * 0.32f, y1 + 0.55f, zCola - 0.3f)));
                    else
                        c.Cable(Mat.Acero, 0.055f, 8, V(0.28f, ym, zmo), V(0.36f, ym - 0.05f, zCola - 0.05f), V(0.36f, ym + 0.06f, zCola - 0.3f));
                }
            }
            c.Simetrico(s => c.Caja(Mat.LuzRoja, V(s * hw * 0.8f, y1, zCola - 0.04f), V(0.12f, 0.08f, 0.04f), 0.012f));

            // guardabarros livianos
            if (f.Si("aletas"))
                c.Simetrico(s => { foreach (var z in new[] { zd, zt }) { float r = z > 0 ? rd : rt; c.Perfil(chapa, new[] { new Vector2(z - r * 0.9f, r * 1.75f), new Vector2(z - r * 0.4f, r * 2.12f), new Vector2(z + r * 0.4f, r * 2.12f), new Vector2(z + r * 0.9f, r * 1.75f), new Vector2(z + r * 0.35f, r * 2.03f), new Vector2(z - r * 0.35f, r * 2.03f) }, 0.34f, s * xr); c.Barra(Mat.MetalOscuro, V(s * hw, y1, z), V(s * xr, r * 2.06f, z), 0.02f, 6); } });

            if (extra == "aleron")
            {
                c.Simetrico(s => { T(V(s * hw * 0.7f, y1, zCola), V(s * hw * 0.8f, y1 + 0.85f, zCola - 0.25f), 0.03f); c.Caja(chapa, V(s * xr * 0.82f, y1 + 0.88f, zCola - 0.3f), V(0.04f, 0.3f, 0.45f), 0.012f); });
                c.Caja(chapa, V(0, y1 + 0.9f, zCola - 0.3f), V(xr * 1.64f, 0.05f, 0.38f), 0.02f, V(-10, 0, 0));
            }
            else if (extra == "auxilio")
            {
                c.Barra(Mat.MetalOscuro, V(0, y1, zCola), V(0, y1 + 0.3f, zCola - 0.1f), 0.05f);
                c.Tubo(Mat.Goma, V(0, y1 + 0.45f, zCola - 0.14f), rd * 0.95f, rd * 0.5f, 0.22f, Eje.Z, 16);
                c.Cilindro(Mat.Acero, V(0, y1 + 0.45f, zCola - 0.14f), rd * 0.52f, 0.14f, Eje.Z, 12);
            }
            else if (extra == "faros")
            {
                Cruz(yTecho + 0.1f, 0.15f, hj, 0.03f);
                c.Repetir(4, i => { float x = -hj * 0.8f + i * hj * 0.533f; c.Cilindro(Mat.MetalOscuro, V(x, yTecho + 0.17f, 0.17f), 0.1f, 0.1f, Eje.Z, 10); c.Cilindro(Mat.LuzAmbar, V(x, yTecho + 0.17f, 0.23f), 0.08f, 0.025f, Eje.Z, 10); });
                c.Simetrico(s => T(V(s * hj, yTecho, 0.15f), V(s * hj, yTecho + 0.1f, 0.15f), 0.03f));
            }
            else if (extra == "bandera")
            {
                float top = yTecho + 1.3f;
                c.Barra(Mat.Metal, V(-hw, y1, zCola), V(-hw, top, zCola - 0.2f), 0.018f, 6);
                c.Perfil(Mat.Naranja, new[] { new Vector2(zCola - 0.2f, top), new Vector2(zCola - 0.75f, top - 0.17f), new Vector2(zCola - 0.19f, top - 0.36f) }, 0.025f, -hw);
            }
            else if (extra == "bultos")
            {
                float y = yTecho + 0.07f;
                c.Simetrico(s => T(V(s * hj, y, zatras - 0.2f), V(s * hj, y, 0.25f), 0.03f));
                Cruz(y, zatras - 0.2f, hj, 0.03f); Cruz(y, 0.25f, hj, 0.03f);
                c.Caja(Mat.Tela, V(-0.14f, y + 0.18f, zatras * 0.5f), V(hj, 0.3f, 0.55f), 0.1f);
                c.Caja(Mat.Madera, V(hj * 0.55f, y + 0.14f, zatras * 0.5f + 0.1f), V(0.3f, 0.24f, 0.4f), 0.03f);
                c.Cilindro(Mat.Oliva, V(0, y + 0.1f, zatras - 0.05f), 0.12f, hj * 1.7f, Eje.X, 10);
            }
            else if (extra == "bidones")
                c.Simetrico(s => c.Repetir(2, i =>
                {
                    float z = zt + 0.62f + i * 0.26f;
                    c.Caja(Mat.Rojo, V(s * (hw + 0.17f), y0 + 0.24f, z), V(0.17f, 0.45f, 0.23f), 0.05f);
                    c.Cilindro(Mat.Negro, V(s * (hw + 0.17f), y0 + 0.5f, z), 0.035f, 0.08f, Eje.Y, 8);
                }));

            if (arma != "ninguna")
            {
                bool canon = arma == "canon";
                float zg = zatras - 0.15f, yg = yTecho + 0.2f;
                c.Barra(Mat.MetalOscuro, V(0, y0, zg), V(0, yg, zg), 0.06f);
                var (piv, cano) = c.Torreta(V(0, yg, zg), V(0, yg + 0.14f, zg + 0.2f), !canon);
                float largo = canon ? 1.5f : 0.95f;
                c.En(piv, () =>
                {
                    c.Cilindro(Mat.MetalOscuro, V(0, yg, zg), 0.17f, 0.07f, Eje.Y, 12);
                    c.Caja(Mat.Oliva, V(0, yg + 0.14f, zg), V(canon ? 0.34f : 0.18f, canon ? 0.26f : 0.18f, 0.5f), 0.05f);
                    c.Caja(Mat.Laton, V(-0.22f, yg + 0.1f, zg), V(0.14f, 0.18f, 0.24f), 0.03f);
                });
                c.En(cano, () =>
                {
                    c.Tubo(Mat.MetalOscuro, V(0, yg + 0.14f, zg + 0.2f + largo * 0.5f), canon ? 0.1f : 0.04f, canon ? 0.06f : 0.02f, largo, Eje.Z, 10);
                    c.Cilindro(Mat.Negro, V(0, yg + 0.14f, zg + 0.2f + largo), canon ? 0.13f : 0.06f, 0.14f, Eje.Z, 10);
                });
                c.Boca(V(0, yg + 0.14f, zg + 0.3f + largo));
            }
            c.Colision(V(0, y1, (zm + zCola) * 0.5f), V(ancho + 0.3f, 0.8f, zm - zCola));
            c.Colision(V(0, y1 + 0.6f, -0.4f), V(hw * 2f, 0.5f, 1.2f));
        }

        static void Rueda(ConstructorDePieza c, string n, Vector3 p, float r, float w)
        {
            c.Rueda(n, p, r, w, Mat.Goma, Mat.Acero, 14);
            c.En(c.Plano.Buscar(n), () => c.Repetir(12, i =>
            {
                float a = i * 30f, g = a * Mathf.Deg2Rad;
                c.Caja(Mat.Goma, p + new Vector3(0, Mathf.Cos(g) * r, Mathf.Sin(g) * r), new Vector3(w * 0.95f, r * 0.12f, r * 0.22f), 0f, new Vector3(a, 0, 0));
            }));
        }
    }
}
