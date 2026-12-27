using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Jaulas, celdas y sillas de rehen.
    // E: tipo(jaula|redonda|muro|colgante|silla|contenedor|cepo|poste|pozo), techo(plano|punta|cupula|abierto|puas),
    //    rehen(nadie|sentado|parado|arrodillado), extra(nada|candado|cadenas|reflector|bomba).
    [FamiliaMil("celdas_y_rehenes", "objetivos")]
    public sealed class Familia_CeldasYRehenes : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "jaula"), techo = f.Texto("techo", "plano"), rehen = f.Texto("rehen", "sentado"), extra = f.Texto("extra", "nada");
            float w = f.Num("ancho", 1.8f), h = f.Num("alto", 2.2f), a = w * 0.5f;
            var hierro = Mat.MetalOscuro;
            float piso = 0.14f, frente = a;
            var asiento = new Vector3(0f, piso, 0f);
            Grupo baja = null;   // la jaula colgante desciende con el rehen adentro
            if (tipo == "jaula")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.07f, 0f), new Vector3(w, 0.14f, w), 0.03f);
                Reja(c, hierro, new Vector3(-a + 0.05f, piso, -a + 0.05f), new Vector3(a - 0.05f, piso, -a + 0.05f), h, 6);
                c.Simetrico(s => Reja(c, hierro, new Vector3(s * (a - 0.05f), piso, -a + 0.05f), new Vector3(s * (a - 0.05f), piso, a - 0.05f), h, 6));
                Puerta(c, hierro, a - 0.05f, piso, h, a - 0.05f, 6);
                Techo(c, techo, a, a, piso + h);
            }
            else if (tipo == "redonda")
            {
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.07f, 0f), a * 1.08f, 0.14f, Eje.Y, 14);
                var g = c.NuevoGrupo("Puerta", new Vector3(-a * 0.5f, piso, a * 0.86f), Mov.Rota, Vector3.up, -100f);
                for (int i = 0; i < 14; i++)
                {
                    var d = Quaternion.Euler(0f, i * 25.714f, 0f) * Vector3.forward * a;
                    if (d.z > a * 0.8f) c.En(g, () => c.Barra(Mat.Metal, d + Vector3.up * piso, d + Vector3.up * (piso + h), 0.028f, 5));
                    else c.Barra(hierro, d + Vector3.up * piso, d + Vector3.up * (piso + h), 0.028f, 5);
                }
                c.En(g, () =>
                {
                    var p = Quaternion.Euler(0f, 25.714f, 0f) * Vector3.forward * a;
                    foreach (var y in new[] { piso + h * 0.3f, piso + h - 0.08f })
                        c.Barra(Mat.Metal, new Vector3(-p.x, y, a * 0.95f), new Vector3(p.x, y, a * 0.95f), 0.034f, 4);
                });
                Aro(c, hierro, new Vector3(0f, piso + h * 0.55f, 0f), a, 0.06f, Eje.Y, 12);
                Aro(c, Mat.Arena, new Vector3(0f, piso + h, 0f), a, 0.1f, Eje.Y, 12);
                if (techo == "cupula")
                {
                    for (int i = 0; i < 6; i++)
                    {
                        var d = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward;
                        c.Cable(Mat.Arena, 0.03f, 5, d * a + Vector3.up * (piso + h), d * a * 0.72f + Vector3.up * (piso + h + a * 0.5f), Vector3.up * (piso + h + a * 0.72f));
                    }
                    Aro(c, Mat.Arena, new Vector3(0f, piso + h + a * 0.9f, 0f), 0.14f, 0.05f, Eje.Z, 10);
                }
                else Techo(c, techo, a, a, piso + h);
            }
            else if (tipo == "muro")
            {
                piso = 0.1f; asiento.y = piso;
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), new Vector3(w * 1.3f, 0.1f, w), 0.02f);
                c.Caja(Mat.Hormigon, new Vector3(0f, h * 0.5f + 0.2f, -a + 0.1f), new Vector3(w * 1.3f, h + 0.3f, 0.2f), 0.03f);
                c.Simetrico(s => c.Caja(Mat.Hormigon, new Vector3(s * w * 0.58f, h * 0.5f + 0.1f, 0.05f), new Vector3(0.22f, h + 0.1f, w - 0.1f), 0.03f));
                c.Caja(Mat.Acento, new Vector3(0f, h + 0.2f, a - 0.1f), new Vector3(w * 1.3f, 0.3f, 0.24f), 0.04f);
                Reja(c, Mat.Metal, new Vector3(-w * 0.5f, piso, a - 0.1f), new Vector3(-w * 0.08f, piso, a - 0.1f), h, 3);
                Puerta(c, hierro, w * 0.5f, piso, h - 0.08f, a - 0.1f, 6, -w * 0.08f);
                c.Caja(Mat.Madera, new Vector3(-w * 0.3f, 0.45f, -a + 0.45f), new Vector3(w * 0.45f, 0.08f, 0.5f), 0.015f);
                if (techo == "puas") Techo(c, techo, w * 0.62f, a, h + 0.35f);
                frente = a;
            }
            else if (tipo == "colgante")
            {
                piso = 0.6f; asiento.y = piso;
                c.Caja(Mat.Madera, new Vector3(0f, 0.08f, -a - 0.35f), new Vector3(0.5f, 0.16f, 1.2f), 0.02f);
                float yt = piso + h + a * 0.55f + 0.4f;
                c.Caja(Mat.Madera, new Vector3(0f, yt * 0.5f, -a - 0.35f), new Vector3(0.22f, yt, 0.22f), 0.03f);
                c.Caja(Mat.Madera, new Vector3(0f, yt, -a * 0.5f - 0.1f), new Vector3(0.18f, 0.18f, a + 0.7f), 0.02f);
                c.Barra(Mat.Madera, new Vector3(0f, yt - 0.7f, -a - 0.3f), new Vector3(0f, yt - 0.05f, -a * 0.4f), 0.07f, 6);
                const float caida = 0.38f;
                c.Barra(hierro, new Vector3(0f, yt, 0f), new Vector3(0f, piso + h + a * 0.55f - caida, 0f), 0.035f, 5);
                baja = c.NuevoGrupo("Jaula", Vector3.zero, Mov.Desliza, Vector3.down, caida);
                c.En(baja, () =>
                {
                    c.Cilindro(Mat.Acento, new Vector3(0f, piso - 0.07f, 0f), a, 0.14f, Eje.Y, 10);
                    for (int i = 0; i < 10; i++)
                    {
                        var d = Quaternion.Euler(0f, i * 36f, 0f) * Vector3.forward * (a - 0.05f);
                        c.Barra(hierro, d + Vector3.up * piso, d + Vector3.up * (piso + h), 0.026f, 5);
                        c.Barra(hierro, d + Vector3.up * (piso + h), Vector3.up * (piso + h + a * 0.55f), 0.026f, 5);
                    }
                    Aro(c, hierro, new Vector3(0f, piso + h, 0f), a - 0.05f, 0.08f, Eje.Y, 10);
                });
                frente = a;
            }
            else if (tipo == "silla")
            {
                piso = 0.06f; asiento.y = piso;
                c.Caja(Mat.Acento, new Vector3(0f, 0.03f, 0f), new Vector3(w, 0.06f, w), 0.02f);
                c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.Madera, new Vector3(s * 0.25f, piso, t * 0.22f), new Vector3(s * 0.25f, 0.55f, t * 0.22f), 0.04f, 6)));
                c.Caja(Mat.Madera, new Vector3(0f, 0.55f, 0f), new Vector3(0.62f, 0.09f, 0.56f), 0.02f);
                c.Simetrico(s => c.Caja(Mat.Madera, new Vector3(s * 0.27f, 0.98f, -0.25f), new Vector3(0.08f, 0.85f, 0.08f), 0.015f));
                c.Caja(Mat.Madera, new Vector3(0f, 1.3f, -0.25f), new Vector3(0.62f, 0.18f, 0.07f), 0.02f);
                asiento.z = 0.02f; frente = 0.3f;
                if (extra != "cadenas") Atadura(c, new Vector3(0f, 0.93f, -0.03f), 0.24f, 1, piso, "");
            }
            else if (tipo == "contenedor")
            {
                float l = w * 1.6f, al = a * 0.9f;
                frente = al;
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.07f, 0f), new Vector3(l, 0.14f, al * 2f), 0.02f);
                c.Caja(Mat.Acento, new Vector3(0f, piso + h * 0.5f, -al + 0.04f), new Vector3(l, h, 0.08f), 0.01f);
                c.Caja(Mat.Acento, new Vector3(0f, piso + h + 0.05f, 0f), new Vector3(l, 0.1f, al * 2f), 0.02f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Acento, new Vector3(s * (l * 0.5f - 0.04f), piso + h * 0.5f, 0f), new Vector3(0.08f, h, al * 2f), 0.01f);
                    for (int i = 0; i < 5; i++) c.Caja(Mat.Acento, new Vector3(s * (l * 0.5f + 0.01f), piso + h * 0.5f, -al + 0.2f + i * (al * 2f - 0.4f) / 4f), new Vector3(0.05f, h - 0.15f, 0.09f), 0f);
                });
                Reja(c, hierro, new Vector3(-l * 0.5f + 0.1f, piso, al - 0.06f), new Vector3(0f, piso, al - 0.06f), h, 6);
                var bis = new Vector3(l * 0.5f, piso + h * 0.5f, al);
                var g = c.NuevoGrupo("Puerta", bis, Mov.Rota, Vector3.up, -20f);
                var ang = new Vector3(0f, 115f, 0f); var q = Quaternion.Euler(ang);
                c.En(g, () => c.Caja(Mat.Acento, bis + q * new Vector3(-l * 0.24f, 0f, 0f), new Vector3(l * 0.48f, h, 0.07f), 0.015f, ang));
                asiento.x = -l * 0.2f;
                if (techo == "puas") Techo(c, techo, l * 0.5f, al, piso + h + 0.1f);
            }
            else if (tipo == "cepo")
            {
                piso = 0.3f; asiento.y = piso;
                c.Caja(Mat.Madera, new Vector3(0f, 0.15f, 0f), new Vector3(w, 0.3f, w * 0.8f), 0.04f);
                for (int i = 0; i < 3; i++) c.Caja(Mat.Madera, new Vector3(0f, 0.08f + i * 0.02f, w * 0.4f + 0.15f), new Vector3(0.7f - i * 0.02f, 0.1f, 0.3f), 0.02f);
                c.Simetrico(s => c.Caja(Mat.Madera, new Vector3(s * w * 0.42f, piso + 0.62f, 0.28f), new Vector3(0.14f, 1.24f, 0.16f), 0.02f));
                c.Caja(Mat.Acento, new Vector3(0f, piso + 0.82f, 0.28f), new Vector3(w * 0.95f, 0.22f, 0.12f), 0.03f);
                var bis = new Vector3(-w * 0.45f, piso + 1.06f, 0.28f);
                var g = c.NuevoGrupo("Tabla", bis, Mov.Rota, Vector3.forward, 80f);
                c.En(g, () => c.Caja(Mat.Acento, bis + Vector3.right * w * 0.45f, new Vector3(w * 0.95f, 0.22f, 0.12f), 0.03f));
                frente = 0.38f;
            }
            else if (tipo == "poste")
            {
                piso = 0.1f; asiento.y = piso;
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), a, 0.1f, Eje.Y, 12);
                c.Cilindro(Mat.Madera, new Vector3(0f, piso + h * 0.5f, -0.3f), 0.13f, h, Eje.Y, 9);
                c.Caja(Mat.Madera, new Vector3(0f, piso + h * 0.85f, -0.3f), new Vector3(w * 0.75f, 0.14f, 0.14f), 0.02f);
                Atadura(c, new Vector3(0f, piso + 0.62f, -0.12f), 0.3f, 3, piso, "");
                asiento.z = -0.02f; frente = 0.3f;
            }
            else
            {
                piso = 0.1f; asiento.y = piso;
                c.Caja(Mat.Madera, new Vector3(0f, 0.05f, 0f), new Vector3(w, 0.1f, w), 0.01f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Arena, new Vector3(s * a, 0.72f, 0f), new Vector3(0.45f, 1.44f, w + 0.45f), 0.18f);
                    c.Caja(Mat.Arena, new Vector3(0f, s < 0f ? 0.72f : 0.25f, s * a), new Vector3(w, s < 0f ? 1.44f : 0.5f, 0.45f), 0.18f);
                });
                Reja(c, hierro, new Vector3(-a + 0.25f, 0.45f, a), new Vector3(a - 0.25f, 0.45f, a), 1f, 5);
                var bis = new Vector3(-a, 1.48f, 0f);
                var g = c.NuevoGrupo("Tapa", bis, Mov.Rota, Vector3.forward, 95f);
                c.En(g, () =>
                {
                    for (int i = 0; i < 7; i++) c.Barra(hierro, new Vector3(-a, 1.48f, -a + i * w / 6f), new Vector3(a, 1.48f, -a + i * w / 6f), 0.028f, 5);
                    c.Simetrico(s => c.Barra(Mat.Acento, new Vector3(s * a, 1.49f, -a), new Vector3(s * a, 1.49f, a), 0.05f, 6));
                });
                frente = a + 0.22f;
            }
            if (rehen != "nadie")
            {
                if (baja != null) c.En(baja, () => Persona(c, rehen, asiento));
                else Persona(c, rehen, asiento);
            }
            if (extra == "candado")
            {
                var p = new Vector3(tipo == "contenedor" ? -0.02f : a * 0.55f, piso + 0.95f, frente + 0.05f);
                c.Caja(Mat.Arena, p, new Vector3(0.3f, 0.3f, 0.12f), 0.04f);
                Aro(c, Mat.Metal, p + Vector3.up * 0.18f, 0.1f, 0.05f, Eje.Z, 10);
                c.Caja(Mat.Negro, p + new Vector3(0f, -0.02f, 0.07f), new Vector3(0.05f, 0.11f, 0.02f), 0f);
            }
            else if (extra == "cadenas")
                c.Simetrico(s =>
                {
                    var a0 = new Vector3(s * 0.28f, piso + 0.75f, asiento.z); var a1 = new Vector3(s * (frente + 0.35f), 0.08f, frente + 0.2f);
                    for (int i = 0; i <= 3; i++) Aro(c, Mat.Metal, Vector3.Lerp(a0, a1, i / 3f), 0.1f, 0.028f, i % 2 == 0 ? Eje.Z : Eje.Y, 6);
                    c.Caja(Mat.Hormigon, a1, new Vector3(0.22f, 0.16f, 0.22f), 0.04f);
                });
            else if (extra == "reflector")
            {
                var p = new Vector3(a + 0.55f, 0f, a);
                c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.05f, 0.25f, 0.1f, Eje.Y, 8);
                c.Barra(Mat.Metal, p, p + Vector3.up * (h + 0.5f), 0.045f, 6);
                var q = new Vector3(20f, -35f, 0f);
                c.Caja(Mat.Metal, p + Vector3.up * (h + 0.55f), new Vector3(0.45f, 0.35f, 0.25f), 0.06f, q);
                c.Caja(Mat.LuzAmbar, p + Vector3.up * (h + 0.55f) + Quaternion.Euler(q) * Vector3.forward * 0.13f, new Vector3(0.35f, 0.25f, 0.03f), 0f, q);
            }
            else if (extra == "bomba")
            {
                var p = new Vector3(a * 0.6f, 0.02f, frente + 0.4f);
                for (int i = -1; i <= 1; i++) c.Cilindro(Mat.Rojo, p + new Vector3(i * 0.13f, 0.16f, 0f), 0.065f, 0.34f, Eje.Y, 8);
                c.Caja(Mat.Negro, p + Vector3.up * 0.16f, new Vector3(0.44f, 0.08f, 0.16f), 0.01f);
                // Desarmada: la luz pasa a verde y el cable queda cortado.
                var fin = new Vector3(0.2f, piso + 0.5f, asiento.z);
                c.En(c.NuevoGrupo("Armada", Vector3.zero, Mov.Oculta), () =>
                {
                    c.Caja(Mat.LuzRoja, p + new Vector3(0f, 0.16f, 0.09f), new Vector3(0.16f, 0.06f, 0.02f), 0f);
                    c.Cable(Mat.Amarillo, 0.015f, 5, p + Vector3.up * 0.34f, p + new Vector3(-0.2f, 0.45f, -0.15f), fin);
                });
                c.En(c.NuevoGrupo("Desarmada", Vector3.zero, Mov.Muestra), () =>
                {
                    c.Caja(Mat.LuzVerde, p + new Vector3(0f, 0.16f, 0.09f), new Vector3(0.16f, 0.06f, 0.02f), 0f);
                    c.Cable(Mat.Amarillo, 0.015f, 5, p + Vector3.up * 0.34f, p + new Vector3(-0.02f, 0.48f, 0.05f), p + new Vector3(0.14f, 0.3f, 0.12f));
                    c.Cable(Mat.Amarillo, 0.015f, 5, fin, fin + new Vector3(0.12f, -0.25f, 0.2f), new Vector3(fin.x + 0.2f, 0.08f, frente + 0.15f));
                });
            }
        }

        // Cuerdas que sujetan al rehen: al soltarlo desaparecen y quedan enrolladas en el piso.
        static void Atadura(ConstructorDePieza c, Vector3 o, float radio, int vueltas, float piso, string sufijo)
        {
            c.En(c.NuevoGrupo("Atado" + sufijo, Vector3.zero, Mov.Oculta), () =>
            {
                for (int i = 0; i < vueltas; i++) Aro(c, Mat.Arena, o + Vector3.up * (i * 0.2f), radio, 0.055f, Eje.Y, 10);
            });
            c.En(c.NuevoGrupo("Suelto" + sufijo, Vector3.zero, Mov.Muestra), () =>
            {
                for (int i = 0; i < 2; i++) Aro(c, Mat.Arena, new Vector3(0.38f + i * 0.09f, piso + 0.03f + i * 0.05f, 0.42f - i * 0.06f), 0.17f, 0.05f, Eje.Y, 8);
            });
        }

        static void Reja(ConstructorDePieza c, Mat m, Vector3 a, Vector3 b, float h, int n)
        {
            for (int i = 0; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); c.Barra(m, p, p + Vector3.up * h, 0.026f, 5); }
            for (int k = 1; k <= 2; k++) c.Barra(m, a + Vector3.up * h * k * 0.48f, b + Vector3.up * h * k * 0.48f, 0.03f, 5);
        }

        // Puerta enrejada con bisagra a la derecha; va de x0 a x1 sobre el plano z.
        static void Puerta(ConstructorDePieza c, Mat m, float x1, float piso, float h, float z, int n, float x0 = float.NaN)
        {
            if (float.IsNaN(x0)) x0 = -x1;
            var g = c.NuevoGrupo("Puerta", new Vector3(x1, piso, z), Mov.Rota, Vector3.up, 100f);
            c.En(g, () =>
            {
                Reja(c, m, new Vector3(x0, piso, z), new Vector3(x1, piso, z), h, n);
                c.Caja(Mat.Metal, new Vector3((x0 + x1) * 0.5f, piso + h * 0.48f, z + 0.02f), new Vector3(0.24f, 0.2f, 0.09f), 0.02f);
            });
        }

        static void Techo(ConstructorDePieza c, string techo, float ax, float az, float y)
        {
            if (techo == "plano") c.Caja(Mat.Acento, new Vector3(0f, y + 0.06f, 0f), new Vector3(ax * 2.08f, 0.14f, az * 2.08f), 0.04f);
            else if (techo == "punta") c.Revolucion(Mat.Acento, new Vector3(0f, y, 0f), Eje.Y, 4, new Vector2(ax * 1.55f, 0f), new Vector2(0.08f, ax * 0.9f), new Vector2(0f, ax * 1.05f));
            else if (techo == "abierto")
                c.Simetrico(s => { c.Barra(Mat.Metal, new Vector3(s * ax, y, -az), new Vector3(s * ax, y, az), 0.05f, 6); c.Barra(Mat.Metal, new Vector3(-ax, y, s * az), new Vector3(ax, y, s * az), 0.05f, 6); });
            else if (techo == "cupula") c.Cupula(Mat.Acento, new Vector3(0f, y, 0f), ax * 1.1f, ax * 0.6f, 14, 4);
            else
            {
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(-ax, y, s * az), new Vector3(ax, y, s * az), 0.035f, 5));
                c.Simetrico(s =>
                {
                    for (int i = 0; i <= 6; i++)
                        c.Revolucion(Mat.Metal, new Vector3(-ax + i * ax / 3f, y, s * az), Eje.Y, 4, new Vector2(0.05f, 0f), new Vector2(0f, 0.3f));
                });
                for (int i = 0; i < 12; i++) Aro(c, Mat.Metal, new Vector3(-ax + (i + 0.5f) * ax / 6f, y + 0.14f, az), 0.13f, 0.022f, Eje.X, 6);
            }
        }

        static void Persona(ConstructorDePieza c, string pose, Vector3 p)
        {
            var piel = Mat.Cuero; var ropa = Mat.Tela; var pant = Mat.Negro;
            float cadera = pose == "parado" ? 0.85f : pose == "sentado" ? 0.62f : 0.42f;
            c.Simetrico(s =>
            {
                var cad = p + new Vector3(s * 0.11f, cadera, -0.08f);
                if (pose == "parado") c.Barra(pant, cad, p + new Vector3(s * 0.13f, 0.02f, -0.05f), 0.085f, 6);
                else if (pose == "sentado")
                {
                    var rod = p + new Vector3(s * 0.15f, cadera, 0.3f);
                    c.Barra(pant, cad, rod, 0.09f, 6); c.Barra(pant, rod, p + new Vector3(s * 0.15f, 0.02f, 0.34f), 0.075f, 6);
                }
                else
                {
                    var rod = p + new Vector3(s * 0.13f, 0.09f, 0.15f);
                    c.Barra(pant, cad, rod, 0.09f, 6); c.Barra(pant, rod, p + new Vector3(s * 0.13f, 0.09f, -0.28f), 0.08f, 6);
                }
                var hombro = p + new Vector3(s * 0.22f, cadera + 0.48f, -0.08f);
                var codo = p + new Vector3(s * 0.28f, cadera + 0.2f, -0.1f);
                c.Barra(ropa, hombro, codo, 0.062f, 6);
                c.Barra(piel, codo, p + new Vector3(s * 0.05f, cadera + 0.1f, -0.2f), 0.05f, 6);
            });
            c.Caja(ropa, p + new Vector3(0f, cadera + 0.28f, -0.08f), new Vector3(0.4f, 0.56f, 0.24f), 0.08f);
            var cab = p + new Vector3(0f, cadera + 0.75f, -0.06f);
            c.Esfera(piel, cab, 0.15f, 10, 6);
            c.Cilindro(Mat.Negro, cab + Vector3.up * 0.02f, 0.155f, 0.07f, Eje.Y, 10);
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
