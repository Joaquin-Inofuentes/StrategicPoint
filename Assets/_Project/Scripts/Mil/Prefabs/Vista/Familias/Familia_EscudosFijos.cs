using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Escudos y mantas balisticas desplegables. E: cuerpo(plano|curvo|alas|manta|torre|proa|energia|pave|persiana|escalonado),
    // soporte(patas|ruedas|puntales|tripode|base|marco), visor(ninguno|mirilla|ventana|ranuras), extra(nada|faros|pinchos|franjas|bateria).
    [FamiliaMil("escudos_fijos", "desplegables")]
    public sealed class Familia_EscudosFijos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string cuerpo = f.Texto("cuerpo", "plano"), soporte = f.Texto("soporte", "patas"), visor = f.Texto("visor", "ninguno"), extra = f.Texto("extra", "nada");
            float w = f.Num("ancho", 1.1f), h = f.Num("alto", 1.3f);
            float y0 = soporte == "ruedas" ? 0.24f : soporte == "tripode" ? 0.4f : soporte == "base" ? 0.14f : 0.06f;

            // panel plano con marco, centrado en x, a la profundidad z y girado yaw
            void Panel(Vector3 o, float yaw, float an, float al, string vis)
            {
                var q = Quaternion.Euler(0f, yaw, 0f); var giro = new Vector3(0f, yaw, 0f);
                Vector3 P(float x, float y, float z) => o + q * new Vector3(x, y, z);
                void B(Mat m, float x, float y, float z, float sx, float sy, float sz, float bis) => c.Caja(m, P(x, y, z), new Vector3(sx, sy, sz), bis, giro);
                if (vis == "ninguno") B(Mat.Acento, 0f, al * 0.5f, 0f, an, al, 0.06f, 0.022f);
                else
                {
                    float hv = vis == "ventana" ? 0.24f : vis == "ranuras" ? 0.26f : 0.1f, av = vis == "ventana" ? an * 0.66f : vis == "ranuras" ? an * 0.6f : an * 0.34f;
                    float yv = al * 0.76f, bajo = yv - hv * 0.5f, lado = (an - av) * 0.5f;
                    B(Mat.Acento, 0f, bajo * 0.5f, 0f, an, bajo, 0.06f, 0.02f);
                    B(Mat.Acento, 0f, (al + yv + hv * 0.5f) * 0.5f, 0f, an, al - yv - hv * 0.5f, 0.06f, 0.02f);
                    for (int s = -1; s <= 1; s += 2) B(Mat.Acento, s * (av + lado) * 0.5f, yv, 0f, lado, hv, 0.06f, 0.01f);
                    if (vis == "ventana") B(Mat.Vidrio, 0f, yv, 0f, av, hv, 0.025f, 0f);
                    if (vis == "ranuras") for (int i = -1; i <= 1; i++) B(Mat.MetalOscuro, i * av * 0.25f, yv, 0f, av * 0.09f, hv, 0.05f, 0f);
                    B(Mat.MetalOscuro, 0f, yv + hv * 0.5f + 0.025f, 0.045f, av + 0.08f, 0.045f, 0.06f, 0.008f);
                    B(Mat.MetalOscuro, 0f, yv - hv * 0.5f - 0.025f, 0.045f, av + 0.08f, 0.045f, 0.06f, 0.008f);
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    B(Mat.MetalOscuro, s * (an * 0.5f - 0.02f), al * 0.5f, 0f, 0.055f, al + 0.02f, 0.09f, 0.012f);
                    B(Mat.Acero, s * (an * 0.5f - 0.02f), al * 0.25f, 0.05f, 0.03f, 0.03f, 0.02f, 0f);
                    B(Mat.Acero, s * (an * 0.5f - 0.02f), al * 0.65f, 0.05f, 0.03f, 0.03f, 0.02f, 0f);
                }
                if (extra == "franjas") for (int i = -1; i <= 1; i++) c.Caja(Mat.Amarillo, P(i * an * 0.28f, al * 0.3f, 0.034f), new Vector3(an * 0.1f, al * 0.34f, 0.012f), 0f, new Vector3(0f, yaw, -30f));
            }

            float frenteZ = 0.04f;
            if (cuerpo == "plano") { Panel(new Vector3(0f, y0, 0f), 0f, w, h, visor); }
            else if (cuerpo == "curvo")
            {
                Panel(new Vector3(0f, y0, 0.06f), 0f, w * 0.44f, h, visor);
                c.Simetrico(s => Panel(new Vector3(s * w * 0.4f, y0, -0.04f), s * 28f, w * 0.4f, h * 0.94f, "ninguno"));
                frenteZ = 0.1f;
            }
            else if (cuerpo == "alas")
            {
                Panel(new Vector3(0f, y0, 0f), 0f, w * 0.5f, h, visor);
                c.Simetrico(s =>
                {
                    var bisagra = new Vector3(s * w * 0.26f, y0, 0f);
                    var g = c.NuevoGrupo(s < 0 ? "AlaIzq" : "AlaDer", bisagra, Mov.Rota, Vector3.up, -s * 45f);
                    c.En(g, () => Panel(bisagra + Quaternion.Euler(0f, s * 30f, 0f) * new Vector3(s * w * 0.23f, 0f, 0f), s * 30f, w * 0.44f, h * 0.82f, "ninguno"));
                    c.Cilindro(Mat.Acero, bisagra + new Vector3(0f, h * 0.45f, 0f), 0.035f, h * 0.7f, Eje.Y, 8);
                });
            }
            else if (cuerpo == "torre")
            {
                Panel(new Vector3(0f, y0, 0f), 0f, w * 0.62f, h, visor);
                c.Caja(Mat.Acento, new Vector3(0f, y0 + h + 0.11f, -0.1f), new Vector3(w * 0.62f, 0.05f, 0.3f), 0.015f, new Vector3(-48f, 0f, 0f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + h * 0.45f, -0.09f), new Vector3(0.3f, 0.06f, 0.06f), 0.015f);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.14f, y0 + h * 0.45f, -0.055f), new Vector3(0.05f, 0.06f, 0.07f), 0f));
            }
            else if (cuerpo == "proa")
            {
                c.Simetrico(s => Panel(new Vector3(s * w * 0.24f, y0, 0f), s * 38f, w * 0.62f, h, s > 0 ? visor : "ninguno"));
                c.Barra(Mat.Acero, new Vector3(0f, y0 - 0.02f, w * 0.2f), new Vector3(0f, y0 + h + 0.08f, w * 0.2f), 0.045f, 8);
                frenteZ = w * 0.2f;
            }
            else if (cuerpo == "escalonado")
            {
                Panel(new Vector3(-w * 0.24f, y0, 0f), 0f, w * 0.52f, h, visor);
                Panel(new Vector3(w * 0.29f, y0, -0.09f), 0f, w * 0.56f, h * 0.62f, "ninguno");
                c.Barra(Mat.MetalOscuro, new Vector3(-w * 0.2f, y0 + h * 0.3f, -0.05f), new Vector3(w * 0.3f, y0 + h * 0.3f, -0.11f), 0.03f, 6);
                c.Caja(Mat.Goma, new Vector3(w * 0.29f, y0 + h * 0.62f + 0.04f, -0.09f), new Vector3(w * 0.5f, 0.08f, 0.14f), 0.035f);
            }
            else if (cuerpo == "pave")
            {
                // pabes de tablones con canto en punta
                int n = 5; float an = w / n;
                for (int i = 0; i < n; i++)
                {
                    float x = -w * 0.5f + an * (i + 0.5f), alt = h * (1f - 0.12f * Mathf.Abs(i - 2));
                    c.Frente(Mat.Acento, new[] { new Vector2(x - an * 0.47f, y0), new Vector2(x + an * 0.47f, y0), new Vector2(x + an * 0.47f, y0 + alt), new Vector2(x, y0 + alt + 0.13f), new Vector2(x - an * 0.47f, y0 + alt) }, 0.07f, 0f);
                }
                for (int k = 0; k < 2; k++)
                {
                    float y = y0 + h * (0.2f + 0.4f * k);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, y, 0.045f), new Vector3(w + 0.04f, 0.085f, 0.03f), 0.008f);
                    for (int i = 0; i < n; i++) c.Cupula(Mat.Acero, new Vector3(-w * 0.5f + an * (i + 0.5f), y, 0.062f), 0.026f, 0.02f, 6, 2);
                }
                c.Cilindro(Mat.Acero, new Vector3(0f, y0 + h * 0.42f, 0.085f), 0.15f, 0.06f, Eje.Z, 12);
                if (visor != "ninguno") c.Caja(Mat.Negro, new Vector3(0f, y0 + h * 0.8f, 0.04f), new Vector3(w * 0.3f, 0.06f, 0.012f), 0f);
            }
            else if (cuerpo == "manta")
            {
                // manta colgada de un marco de cano, con pliegues
                float xm = w * 0.5f + 0.06f, yt = y0 + h + 0.12f;
                c.Barra(Mat.Metal, new Vector3(-xm - 0.1f, yt, 0f), new Vector3(xm + 0.1f, yt, 0f), 0.04f, 8);
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * xm, 0f, 0f), new Vector3(s * xm, yt, 0f), 0.04f, 8));
                int n = 6; float an = w / n;
                for (int i = 0; i < n; i++)
                {
                    float x = -w * 0.5f + an * (i + 0.5f), z = i % 2 == 0 ? 0.035f : -0.015f;
                    c.Caja(Mat.Acento, new Vector3(x, y0 + 0.08f + h * 0.5f, z), new Vector3(an * 1.12f, h - 0.04f - (i % 2) * 0.05f, 0.08f), 0.034f);
                    c.Anillo(Mat.Cuero, new Vector3(x, yt, 0f), 0.062f, 0.028f, Eje.X, 8, 4);
                }
                for (int k = 0; k < 2; k++) c.Caja(Mat.Cuero, new Vector3(0f, y0 + h * (0.3f + 0.45f * k), 0.08f), new Vector3(w * 1.02f, 0.06f, 0.02f), 0f);
                frenteZ = 0.09f;
            }
            else if (cuerpo == "persiana")
            {
                // cajon en el suelo del que sube una cortina balistica
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.14f, 0f), new Vector3(w + 0.16f, 0.28f, 0.34f), 0.07f);
                var g = c.NuevoGrupo("Cortina", new Vector3(0f, y0 + 0.28f, 0f), Mov.Desliza, Vector3.up, 0.45f);
                c.En(g, () =>
                {
                    int n = 5; float al = (h - 0.28f) / n;
                    for (int i = 0; i < n; i++) c.Caja(Mat.Acento, new Vector3(0f, y0 + 0.28f + al * (i + 0.5f), i % 2 * 0.02f), new Vector3(w, al * 1.02f, 0.055f), 0.022f);
                    c.Caja(Mat.Acero, new Vector3(0f, y0 + h + 0.03f, 0.01f), new Vector3(w + 0.06f, 0.07f, 0.1f), 0.02f);
                });
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * (w * 0.5f + 0.04f), y0 + 0.25f, 0f), new Vector3(s * (w * 0.5f + 0.04f), y0 + h * 0.8f, 0f), 0.03f, 8));
                c.Cilindro(Mat.Rojo, new Vector3(w * 0.5f + 0.1f, y0 + 0.16f, 0f), 0.07f, 0.06f, Eje.X, 10);
                frenteZ = 0.18f;
            }
            else // energia
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.09f, 0f), new Vector3(w * 0.7f, 0.18f, 0.42f), 0.05f);
                c.Cupula(Mat.LuzCian, new Vector3(0f, y0 + 0.18f, 0f), 0.13f, 0.12f, 10, 3);
                c.Simetrico(s =>
                {
                    var a = new Vector3(s * w * 0.3f, y0 + 0.14f, 0f); var b = new Vector3(s * w * 0.55f, y0 + h * 0.55f, -0.04f); var d = new Vector3(s * w * 0.42f, y0 + h, 0f);
                    c.Barra(Mat.Acento, a, b, 0.055f, 8); c.Barra(Mat.Acento, b, d, 0.04f, 8);
                    c.Esfera(Mat.Acero, b, 0.075f, 8, 4); c.Esfera(Mat.LuzCian, d, 0.065f, 8, 4);
                });
                var campo = c.NuevoGrupo("Campo", new Vector3(0f, y0 + h * 0.6f, 0f), Mov.Muestra);
                c.En(campo, () =>
                {
                    for (int fila = 0; fila < 3; fila++)
                        for (int i = -1; i <= 1; i++)
                        {
                            if (fila % 2 == 1 && i == 1) continue;
                            float x = i * 0.29f + (fila % 2 == 1 ? 0.145f : 0f), y = y0 + h * 0.42f + fila * 0.25f;
                            c.Anillo(Mat.LuzCian, new Vector3(x, y, 0f), 0.155f, 0.022f, Eje.Z, 6, 4);
                        }
                });
            }

            if (soporte == "patas")
                c.Simetrico(s =>
                {
                    float x = s * w * 0.3f;
                    c.Caja(Mat.MetalOscuro, new Vector3(x, 0.035f, -0.14f), new Vector3(0.1f, 0.07f, 0.7f), 0.02f);
                    c.Barra(Mat.Metal, new Vector3(cuerpo == "energia" ? s * w * 0.55f : x, y0 + h * 0.55f, -0.04f), new Vector3(x, 0.05f, -0.46f), 0.03f, 6); // energia: hasta el codo del emisor
                });
            else if (soporte == "ruedas")
            {
                c.Barra(Mat.Metal, new Vector3(-w * 0.52f, 0.2f, -0.1f), new Vector3(w * 0.52f, 0.2f, -0.1f), 0.035f, 8);
                c.Simetrico(s =>
                {
                    c.Rueda(s < 0 ? "RuedaIzq" : "RuedaDer", new Vector3(s * w * 0.56f, 0.2f, -0.1f), 0.2f, 0.11f, Mat.Goma, Mat.Acero, 8);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * w * 0.18f, y0 + h * 0.7f, -0.05f), new Vector3(s * w * 0.18f, y0 + h * 0.55f, -0.5f), 0.025f, 6);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * w * 0.18f, 0.2f, -0.1f), new Vector3(s * w * 0.18f, y0 + h * 0.7f, -0.05f), 0.028f, 6);
                });
                c.Barra(Mat.Goma, new Vector3(-w * 0.22f, y0 + h * 0.55f, -0.5f), new Vector3(w * 0.22f, y0 + h * 0.55f, -0.5f), 0.035f, 8);
            }
            else if (soporte == "puntales")
                c.Simetrico(s =>
                {
                    var a = new Vector3(s * w * 0.18f, y0 + h * 0.6f, -0.04f); var b = new Vector3(s * w * 0.5f, 0.02f, -0.66f);
                    c.Barra(Mat.Metal, a, b, 0.03f, 6);
                    c.Cilindro(Mat.MetalOscuro, b, 0.09f, 0.04f, Eje.Y, 8);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(s * w * 0.2f, 0.03f, 0f), 0.08f, 0.06f, Eje.Y, 8);
                });
            else if (soporte == "tripode")
            {
                var nudo = new Vector3(0f, y0 + 0.14f, -0.14f);
                c.Barra(Mat.Metal, nudo, new Vector3(0f, y0 + h * 0.5f, -0.04f), 0.045f, 8);
                c.Esfera(Mat.MetalOscuro, nudo, 0.08f, 8, 4);
                c.Barra(Mat.MetalOscuro, nudo, new Vector3(0f, 0.02f, -0.7f), 0.035f, 6);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, nudo, new Vector3(s * 0.5f, 0.02f, 0.24f), 0.035f, 6));
            }
            else if (soporte == "base")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.07f, -0.04f), new Vector3(w * 0.98f, 0.14f, 0.6f), 0.045f);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * w * 0.3f, 0.18f, -0.14f), new Vector3(0.18f, 0.1f, 0.2f), 0.02f));
            }
            else // marco: pies transversales
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (w * 0.5f + 0.06f), 0.04f, 0f), new Vector3(0.11f, 0.08f, 0.7f), 0.025f));

            if (extra == "faros")
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * w * 0.3f, y0 + h + 0.1f, 0.06f);
                    c.Barra(Mat.MetalOscuro, new Vector3(p.x, y0 + h * 0.9f, 0f), p, 0.025f, 6);
                    c.Cono(Mat.MetalOscuro, p, 0.05f, 0.09f, 0.12f, Eje.Z, 7);
                    c.Cilindro(Mat.LuzAmbar, p + new Vector3(0f, 0f, 0.065f), 0.075f, 0.015f, Eje.Z, 7);
                });
            else if (extra == "pinchos")
                c.Repetir(4, i =>
                {
                    float x = -w * 0.36f + i * w * 0.24f;
                    c.Revolucion(Mat.Acero, new Vector3(x, y0 + h * 0.34f, frenteZ), new Vector3(0f, 0.25f, 1f), 6, new Vector2(0.05f, 0f), new Vector2(0f, 0.3f));
                });
            else if (extra == "bateria")
            {
                c.Caja(Mat.Amarillo, new Vector3(w * 0.22f, 0.16f, -0.42f), new Vector3(0.3f, 0.26f, 0.22f), 0.04f);
                c.Caja(Mat.MetalOscuro, new Vector3(w * 0.22f, 0.31f, -0.42f), new Vector3(0.2f, 0.05f, 0.08f), 0.01f);
                c.Cable(Mat.Negro, 0.018f, 5, new Vector3(w * 0.22f, 0.28f, -0.34f), new Vector3(w * 0.3f, 0.06f, -0.22f), new Vector3(w * 0.12f, y0 + 0.1f, -0.18f));
            }

            // piloto de anclado: baliza con pie apoyado en algo solido segun el cuerpo (nunca en el aire)
            var pie = cuerpo == "energia" ? new Vector3(-w * 0.22f, y0 + 0.18f, -0.12f)
                : cuerpo == "persiana" ? new Vector3(-w * 0.5f, y0 + 0.28f, 0.1f)
                : cuerpo == "proa" ? new Vector3(0f, y0 + h + 0.08f, w * 0.2f)
                : cuerpo == "escalonado" ? new Vector3(-w * 0.24f, y0 + h, 0f)
                : new Vector3(0f, y0 + h, 0f);
            var aviso = c.NuevoGrupo("Piloto", pie, Mov.Muestra);
            c.En(aviso, () =>
            {
                c.Cilindro(Mat.MetalOscuro, pie + Vector3.up * 0.02f, 0.045f, 0.09f, Eje.Y, 8);
                c.Esfera(Mat.LuzVerde, pie + Vector3.up * 0.095f, 0.055f, 8, 4);
            });
        }
    }
}
