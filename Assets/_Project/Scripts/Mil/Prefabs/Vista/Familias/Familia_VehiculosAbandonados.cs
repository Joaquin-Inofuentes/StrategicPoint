using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Restos de vehiculos rompibles. E: carroceria(sedan|hatch|pickup|furgon|camion|bus|tractor|rural), postura(normal|volcado|costado|hundido),
    // capo(cerrado|abierto), puerta(cerrada|abierta), ruedas(todas|sin_delanteras|falta_una), carga(ninguna|barriles|cajas|equipaje).
    [FamiliaMil("vehiculos_abandonados", "destructibles")]
    public sealed class Familia_VehiculosAbandonados : IFamiliaDePieza
    {
        ConstructorDePieza c;
        Grupo sano;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            string tipo = f.Texto("carroceria", "sedan"), postura = f.Texto("postura", "normal"), ruedas = f.Texto("ruedas", "todas"), carga = f.Texto("carga", "ninguna");
            bool capo = f.Texto("capo", "cerrado") == "abierto", puerta = f.Texto("puerta", "cerrada") == "abierta";
            sano = c.NuevoGrupo("Intacto", Vector3.zero, Mov.Oculta);
            if (tipo == "tractor") Tractor(); else Auto(tipo, capo, puerta, ruedas, carga);

            // postura: se gira todo lo dibujado; Cerrar() lo vuelve a apoyar
            if (postura != "normal")
            {
                var q = postura == "volcado" ? Quaternion.Euler(0f, 0f, 180f) : postura == "costado" ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.Euler(5f, 0f, 9f);
                foreach (var g in c.Plano.Grupos)
                    foreach (var m in g.PorMaterial.Values)
                        for (int i = 0; i < m.V.Count; i++) m.V[i] = q * m.V[i];
            }
            c.Plano.Limites(out var min, out var max);
            Restos(min, max, postura == "normal" || postura == "hundido");
        }

        void Auto(string tipo, bool capo, bool puerta, string ruedas, string carga)
        {
            float l = 4.2f, w = 1.75f, r = 0.36f, cintura = 0.98f, techo = 1.52f, frente = 0.8f;
            float cab0 = -1.15f, top0 = -0.75f, top1 = 0.3f, cab1 = 0.85f;
            if (tipo == "hatch") { l = 3.3f; w = 1.65f; r = 0.33f; cab0 = -1.6f; top0 = -1.45f; top1 = 0.15f; cab1 = 0.65f; techo = 1.55f; }
            else if (tipo == "rural") { l = 4.4f; cab0 = -2.14f; top0 = -2.02f; top1 = 0.35f; cab1 = 0.95f; techo = 1.55f; }
            else if (tipo == "pickup") { l = 4.7f; w = 1.85f; r = 0.43f; cintura = 1.12f; techo = 1.85f; cab0 = -0.35f; top0 = -0.3f; top1 = 0.65f; cab1 = 1.15f; }
            else if (tipo == "furgon") { l = 4.6f; w = 1.95f; r = 0.39f; cintura = 1.2f; techo = 2.3f; cab0 = -2.28f; top0 = -2.26f; top1 = 1.35f; cab1 = 1.85f; }
            else if (tipo == "camion") { l = 5.8f; w = 2.2f; r = 0.52f; cintura = 1.5f; techo = 2.5f; cab0 = 1.0f; top0 = 1.05f; top1 = 2.35f; cab1 = 2.6f; }
            else if (tipo == "bus") { l = 6.4f; w = 2.25f; r = 0.48f; cintura = 1.35f; techo = 2.5f; cab0 = -3.18f; top0 = -3.05f; top1 = 2.8f; cab1 = 3.1f; }
            float zd = l * 0.5f - r - (tipo == "camion" ? 0.35f : 0.42f), zt = -l * 0.5f + r + (tipo == "bus" ? 1.0f : 0.45f);
            float ra = r + 0.07f, yb = r - 0.07f;
            var pintura = Mat.Acento;
            bool sinDel = ruedas == "sin_delanteras", faltaUna = ruedas == "falta_una";

            // chasis, motor y asientos (quedan al destruirse)
            c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * w * 0.28f, r + 0.02f, 0f), new Vector3(0.12f, 0.14f, l * 0.86f), 0.02f));
            foreach (var z in new[] { zt, zd }) c.Barra(Mat.MetalOscuro, new Vector3(-w * 0.45f, r, z), new Vector3(w * 0.45f, r, z), 0.06f, 7);
            float zm = tipo == "camion" || tipo == "bus" || tipo == "furgon" ? l * 0.5f - 0.6f : zd;
            float ym = Mathf.Min(cintura - 0.34f, r + 0.28f);
            c.Caja(Mat.MetalOscuro, new Vector3(0f, ym, zm), new Vector3(w * 0.45f, 0.36f, 0.6f), 0.07f);
            for (int i = 0; i < 4; i++) c.Cilindro(Mat.Metal, new Vector3(0f, ym + 0.2f, zm - 0.2f + i * 0.13f), 0.07f, 0.08f, Eje.Y, 8);
            float za = tipo == "camion" ? 1.45f : tipo == "pickup" ? 0.1f : tipo == "bus" || tipo == "furgon" ? l * 0.5f - 1.35f : top1 - 0.5f;
            c.Simetrico(s =>
            {
                c.Caja(Mat.Cuero, new Vector3(s * w * 0.22f, cintura - 0.3f, za), new Vector3(0.4f, 0.12f, 0.45f), 0.04f);
                c.Caja(Mat.Cuero, new Vector3(s * w * 0.22f, cintura - 0.02f, za - 0.24f), new Vector3(0.4f, 0.55f, 0.11f), 0.04f);
            });
            c.Anillo(Mat.Negro, new Vector3(-w * 0.22f, cintura, za + 0.35f), 0.15f, 0.04f, Eje.Z, 10, 4);

            // esqueleto quemado de la cabina: oculto dentro de los parantes y el techo de la carroceria
            float xe = (w - 0.16f) * 0.5f;
            c.Simetrico(s =>
            {
                c.Barra(Mat.Negro, new Vector3(s * xe, cintura - 0.3f, cab1), new Vector3(s * xe, cintura, cab1), 0.035f, 5);
                c.Barra(Mat.Negro, new Vector3(s * xe, cintura, cab1), new Vector3(s * xe, techo, top1), 0.035f, 5);
                c.Barra(Mat.Negro, new Vector3(s * xe, cintura, cab0), new Vector3(s * xe, techo, top0), 0.035f, 5);
                c.Barra(Mat.Negro, new Vector3(s * xe, cintura - 0.3f, cab0), new Vector3(s * xe, cintura, cab0), 0.035f, 5);
                c.Barra(Mat.Negro, new Vector3(s * xe, cintura - 0.3f, cab0), new Vector3(s * xe, cintura - 0.3f, cab1), 0.035f, 5);
                c.Barra(Mat.Negro, new Vector3(s * xe, techo, top0), new Vector3(s * xe, techo, top1), 0.035f, 5);
            });
            foreach (var z in new[] { top0, top1 }) c.Barra(Mat.Negro, new Vector3(-xe, techo, z), new Vector3(xe, techo, z), 0.035f, 5);

            // ruedas
            foreach (var z in new[] { zt, zd })
                for (int s = -1; s <= 1; s += 2)
                {
                    bool falta = (sinDel && z == zd) || (faltaUna && z == zd && s == 1);
                    var p = new Vector3(s * (w * 0.5f - 0.11f), r, z);
                    if (!falta) Rueda(p, r, 0.24f, Vector3.right);
                    else
                    {
                        for (int k = 0; k < 2; k++) c.Caja(Mat.Hormigon, new Vector3(p.x, 0.06f + k * 0.12f, z), new Vector3(0.3f, 0.11f, k == 0 ? 0.42f : 0.28f), 0.02f);
                        c.Cilindro(Mat.Metal, new Vector3(p.x, r, z), 0.13f, 0.1f, Eje.X, 10);
                        c.Barra(Mat.MetalOscuro, new Vector3(p.x, 0.25f, z), new Vector3(p.x, r, z), 0.04f, 6);
                        if (s == 1 || sinDel) Rueda(new Vector3(s * (w * 0.5f + 0.4f), 0.12f, z + 0.4f * s), r, 0.24f, Vector3.up);
                    }
                }

            c.En(sano, () =>
            {
                // carroceria baja con pasos de rueda
                float zR = -l * 0.5f, zF = l * 0.5f;
                float yCapo = tipo == "bus" || tipo == "furgon" ? cintura : cintura - 0.03f;
                float yNariz = tipo == "bus" ? cintura : tipo == "camion" ? cintura - 0.05f : frente;
                float atras = tipo == "pickup" || tipo == "camion" ? 0.66f : cintura;
                if (tipo == "camion") atras = 0.8f;
                var pts = new[]
                {
                    new Vector2(zR, yb + 0.08f),
                    new Vector2(zt - ra, yb), new Vector2(zt - ra * 0.75f, r + ra * 0.65f), new Vector2(zt - ra * 0.3f, r + ra * 0.95f), new Vector2(zt + ra * 0.3f, r + ra * 0.95f), new Vector2(zt + ra * 0.75f, r + ra * 0.65f), new Vector2(zt + ra, yb),
                    new Vector2(zd - ra, yb), new Vector2(zd - ra * 0.75f, r + ra * 0.65f), new Vector2(zd - ra * 0.3f, r + ra * 0.95f), new Vector2(zd + ra * 0.3f, r + ra * 0.95f), new Vector2(zd + ra * 0.75f, r + ra * 0.65f), new Vector2(zd + ra, yb),
                    new Vector2(zF, yb + 0.08f), new Vector2(zF, yNariz), new Vector2(cab1, yCapo),
                    new Vector2(cab0, atras > cintura - 0.01f ? cintura : Mathf.Max(atras, r + ra + 0.02f)), new Vector2(zR, atras > cintura - 0.01f ? cintura - 0.08f : Mathf.Max(atras, r + ra + 0.02f))
                };
                c.Perfil(pintura, pts, w, 0f, 0.955f);

                // cabina vidriada, techo y parantes
                float wc = w - 0.16f;
                c.Perfil(Mat.Vidrio, new[] { new Vector2(cab0, cintura - 0.04f), new Vector2(cab1, cintura - 0.04f), new Vector2(top1, techo), new Vector2(top0, techo) }, wc);
                c.Perfil(pintura, new[] { new Vector2(top0 - 0.04f, techo - 0.03f), new Vector2(top1 + 0.05f, techo - 0.03f), new Vector2(top1 - 0.08f, techo + 0.09f), new Vector2(top0 + 0.07f, techo + 0.09f) }, wc + 0.08f, 0f, 0.94f);
                int tramos = tipo == "bus" ? 6 : tipo == "rural" ? 3 : tipo == "camion" || tipo == "pickup" || tipo == "furgon" ? 1 : 2;
                c.Simetrico(s =>
                {
                    float x = s * wc * 0.5f;
                    c.Barra(pintura, new Vector3(x, cintura, cab1), new Vector3(x, techo, top1), 0.05f, 6);
                    c.Barra(pintura, new Vector3(x, cintura, cab0), new Vector3(x, techo, top0), 0.06f, 6);
                    float desde = tipo == "furgon" ? top1 - 1.0f : top0, hasta = top1;
                    for (int i = 1; i <= tramos; i++)
                    {
                        float z = desde + (hasta - desde) * (i - (tipo == "furgon" ? 1f : 0f)) / (tramos + (tipo == "furgon" ? 0f : 0f));
                        if (i < tramos || tipo == "furgon") c.Barra(pintura, new Vector3(x, cintura, z), new Vector3(x, techo, z), 0.055f, 6);
                    }
                    if (tipo == "furgon") c.Caja(pintura, new Vector3(x, (cintura + techo) * 0.5f, (cab0 + top1 - 1.0f) * 0.5f), new Vector3(0.06f, techo - cintura, top1 - 1.0f - cab0), 0.015f);
                    // espejos, manijas y faros
                    c.Barra(Mat.Negro, new Vector3(s * w * 0.47f, cintura, cab1 - 0.1f), new Vector3(s * (w * 0.5f + 0.12f), cintura + 0.08f, cab1 - 0.12f), 0.02f, 5);
                    c.Caja(Mat.Negro, new Vector3(s * (w * 0.5f + 0.13f), cintura + 0.12f, cab1 - 0.12f), new Vector3(0.09f, tipo == "bus" || tipo == "camion" ? 0.34f : 0.15f, 0.06f), 0.015f);
                    c.Caja(Mat.Blanco, new Vector3(s * w * 0.31f, yNariz - 0.16f, zF), new Vector3(0.32f, 0.15f, 0.05f), 0.02f);
                    c.Caja(Mat.LuzRoja, new Vector3(s * w * 0.36f, Mathf.Max(atras, r + ra) - 0.14f, zR), new Vector3(0.18f, 0.14f, 0.05f), 0.015f);
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yb + 0.16f, zF + 0.02f), new Vector3(w * 0.98f, 0.18f, 0.16f), 0.045f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yb + 0.16f, zR - 0.02f), new Vector3(w * 0.98f, 0.18f, 0.16f), 0.045f);
                c.Caja(Mat.Negro, new Vector3(0f, yNariz - 0.17f, zF), new Vector3(w * 0.34f, 0.2f, 0.035f), 0.01f);

                if (capo)
                {
                    float largoCapo = zF - cab1 - 0.08f;
                    c.Caja(Mat.Negro, new Vector3(0f, (yCapo + yNariz) * 0.5f + 0.003f, cab1 + largoCapo * 0.5f), new Vector3(w * 0.72f, 0.012f, largoCapo * 0.85f), 0f, new Vector3(Mathf.Atan2(yCapo - yNariz, zF - cab1) * Mathf.Rad2Deg, 0f, 0f));
                    var q = Quaternion.Euler(-48f, 0f, 0f); var bisagra = new Vector3(0f, yCapo + 0.03f, cab1);
                    c.Caja(pintura, bisagra + q * new Vector3(0f, 0f, largoCapo * 0.5f), new Vector3(w * 0.82f, 0.06f, largoCapo), 0.02f, new Vector3(-48f, 0f, 0f));
                    c.Barra(Mat.Metal, new Vector3(w * 0.3f, yNariz - 0.05f, zF - 0.2f), bisagra + q * new Vector3(w * 0.3f, -0.03f, largoCapo * 0.75f), 0.018f, 5);
                }
                if (puerta)
                {
                    float z1 = tipo == "camion" ? cab1 - 0.3f : cab1 - 0.05f, ancho = 1.0f, alto = cintura - yb - 0.08f;
                    var q = Quaternion.Euler(0f, 62f, 0f); var h = new Vector3(-w * 0.5f, yb + 0.08f, z1);
                    c.Caja(Mat.Negro, new Vector3(-w * 0.485f, yb + 0.08f + alto * 0.5f, z1 - ancho * 0.5f), new Vector3(0.05f, alto, ancho), 0f);
                    c.Caja(pintura, h + q * new Vector3(0f, alto * 0.5f, -ancho * 0.5f), new Vector3(0.08f, alto, ancho), 0.025f, new Vector3(0f, 62f, 0f));
                    c.Barra(pintura, h + q * new Vector3(0f, alto, -0.08f), h + q * new Vector3(0.05f, alto + 0.45f, -0.45f), 0.035f, 6);
                    c.Barra(pintura, h + q * new Vector3(0.05f, alto + 0.45f, -0.45f), h + q * new Vector3(0.05f, alto + 0.45f, -ancho), 0.035f, 6);
                    c.Barra(pintura, h + q * new Vector3(0f, alto, -ancho), h + q * new Vector3(0.05f, alto + 0.45f, -ancho), 0.035f, 6);
                }

                if (tipo == "pickup")
                {
                    float z0 = -l * 0.5f, z1 = cab0 - 0.05f, y = r + ra + 0.14f, mz = (z0 + z1) * 0.5f;
                    c.Simetrico(s => c.Caja(pintura, new Vector3(s * (w * 0.5f - 0.06f), y + 0.12f, mz), new Vector3(0.11f, 0.42f, z1 - z0), 0.03f));
                    c.Caja(pintura, new Vector3(0f, y + 0.12f, z0 + 0.05f), new Vector3(w - 0.2f, 0.42f, 0.09f), 0.025f);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, y - 0.04f, mz), new Vector3(w - 0.2f, 0.06f, z1 - z0 - 0.1f));
                    c.Cable(Mat.MetalOscuro, 0.045f, 7, new Vector3(-w * 0.43f, y + 0.3f, z1 - 0.15f), new Vector3(-w * 0.4f, techo + 0.1f, z1 - 0.1f), new Vector3(w * 0.4f, techo + 0.1f, z1 - 0.1f), new Vector3(w * 0.43f, y + 0.3f, z1 - 0.15f));
                }
                if (tipo == "camion")
                {
                    float z0 = -l * 0.5f, z1 = cab0 - 0.15f, y = r + ra + 0.12f, mz = (z0 + z1) * 0.5f;
                    c.Caja(Mat.Madera, new Vector3(0f, y, mz), new Vector3(w, 0.14f, z1 - z0), 0.03f);
                    c.Simetrico(s =>
                    {
                        for (int i = 0; i < 4; i++) c.Caja(Mat.MetalOscuro, new Vector3(s * (w * 0.5f - 0.05f), y + 0.38f, z0 + 0.06f + i * (z1 - z0 - 0.12f) / 3f), new Vector3(0.09f, 0.7f, 0.09f), 0.015f);
                        for (int k = 0; k < 2; k++) c.Caja(Mat.Madera, new Vector3(s * (w * 0.5f - 0.02f), y + 0.3f + k * 0.34f, mz), new Vector3(0.05f, 0.18f, z1 - z0), 0.012f);
                    });
                    c.Caja(Mat.Madera, new Vector3(0f, y + 0.45f, z1), new Vector3(w, 0.8f, 0.08f), 0.02f);
                    c.Barra(Mat.Negro, new Vector3(w * 0.42f, 1.0f, cab0 - 0.06f), new Vector3(w * 0.42f, techo + 0.45f, cab0 - 0.06f), 0.08f, 8);
                }
                if (tipo == "furgon")
                {
                    // puertas traseras abiertas e interior
                    c.Caja(Mat.Negro, new Vector3(0f, (yb + 0.3f + techo - 0.1f) * 0.5f, cab0 - 0.012f), new Vector3(w * 0.78f, techo - yb - 0.45f, 0.03f));
                    c.Simetrico(s => c.Caja(pintura, new Vector3(s * (w * 0.5f + 0.26f), (yb + 0.3f + techo - 0.1f) * 0.5f, zR - 0.36f), new Vector3(0.07f, techo - yb - 0.42f, 0.95f), 0.025f, new Vector3(0f, -s * 42f, 0f)));
                }
                if (tipo == "bus")
                {
                    c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * (w * 0.5f - 0.005f), cintura - 0.18f, -0.05f), new Vector3(0.03f, 0.14f, l - 0.3f)));
                    c.Caja(Mat.Amarillo, new Vector3(0f, techo + 0.2f, top1 - 0.35f), new Vector3(1.2f, 0.24f, 0.2f), 0.04f);
                    c.Caja(Mat.Negro, new Vector3(w * 0.5f, 1.15f, 2.35f), new Vector3(0.03f, 1.55f, 0.72f));
                }
                if (carga == "barriles")
                {
                    float y = r + ra + 0.14f, z = (-l * 0.5f + cab0) * 0.5f;
                    var p = new[] { new Vector3(-0.42f, y + 0.4f, z - 0.45f), new Vector3(0.4f, y + 0.4f, z - 0.2f), new Vector3(-0.3f, y + 0.4f, z + 0.45f) };
                    foreach (var b in p)
                    {
                        c.Cilindro(Mat.Rojo, b, 0.3f, 0.85f, Eje.Y, 10);
                        foreach (var k in new[] { -0.2f, 0.2f }) c.Cilindro(Mat.MetalOscuro, b + Vector3.up * k, 0.32f, 0.06f, Eje.Y, 10);
                    }
                }
                if (carga == "cajas")
                {
                    float y = r + ra + 0.19f;
                    Cajon(new Vector3(-0.45f, y + 0.45f, -2.2f), 0.9f, 6f); Cajon(new Vector3(0.5f, y + 0.4f, -1.55f), 0.8f, -12f);
                    Cajon(new Vector3(-0.4f, y + 0.35f, -0.7f), 0.7f, -4f); Cajon(new Vector3(-0.3f, y + 1.2f, -2.05f), 0.6f, 25f);
                }
                if (carga == "equipaje")
                {
                    float y = techo + 0.17f, mz = (top0 + top1) * 0.5f, lz = top1 - top0 - 0.25f;
                    c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * w * 0.36f, y, mz - lz * 0.5f), new Vector3(s * w * 0.36f, y, mz + lz * 0.5f), 0.035f, 6));
                    foreach (var z in new[] { mz - lz * 0.45f, mz, mz + lz * 0.45f }) c.Barra(Mat.Metal, new Vector3(-w * 0.36f, y, z), new Vector3(w * 0.36f, y, z), 0.025f, 5);
                    c.Caja(Mat.Cuero, new Vector3(-0.15f, y + 0.19f, mz - 0.55f), new Vector3(1.0f, 0.32f, 0.65f), 0.07f, new Vector3(0f, 8f, 0f));
                    c.Caja(Mat.Rojo, new Vector3(0.22f, y + 0.16f, mz + 0.2f), new Vector3(0.6f, 0.26f, 0.5f), 0.06f, new Vector3(0f, -14f, 0f));
                    c.Caja(Mat.Tela, new Vector3(-0.1f, y + 0.45f, mz - 0.45f), new Vector3(0.6f, 0.24f, 0.45f), 0.08f, new Vector3(0f, -20f, 0f));
                    c.Cilindro(Mat.Verde, new Vector3(0f, y + 0.18f, mz + 0.72f), 0.15f, 1.1f, Eje.X, 9);
                }
            });
        }

        void Tractor()
        {
            var pintura = Mat.Acento;
            c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.65f, 0.1f), new Vector3(0.55f, 0.4f, 2.3f), 0.08f);
            c.Barra(Mat.MetalOscuro, new Vector3(-0.85f, 0.82f, -0.75f), new Vector3(0.85f, 0.82f, -0.75f), 0.1f, 8);
            c.Barra(Mat.MetalOscuro, new Vector3(-0.66f, 0.45f, 1.15f), new Vector3(0.66f, 0.45f, 1.15f), 0.07f, 8);
            c.Simetrico(s =>
            {
                Rueda(new Vector3(s * 0.88f, 0.82f, -0.75f), 0.82f, 0.42f, Vector3.right, Mat.Amarillo);
                Rueda(new Vector3(s * 0.68f, 0.42f, 1.15f), 0.42f, 0.24f, Vector3.right, Mat.Amarillo);
                for (int i = 0; i < 9; i++) { var q = Quaternion.Euler(i * 40f, 0f, 0f); c.Caja(Mat.Goma, new Vector3(s * 0.88f, 0.82f, -0.75f) + q * new Vector3(0f, 0.8f, 0f), new Vector3(0.43f, 0.1f, 0.16f), 0.02f, new Vector3(i * 40f, 0f, 0f)); }
            });
            c.En(sano, () =>
            {
                c.Casco(pintura, 0f, (0f, 0.78f, 0.75f, 1.55f, 0.2f), (1.2f, 0.66f, 0.72f, 1.4f, 0.25f), (1.5f, 0.56f, 0.75f, 1.3f, 0.25f));
                c.Caja(Mat.Negro, new Vector3(0f, 1.03f, 1.51f), new Vector3(0.4f, 0.4f, 0.04f), 0.015f);
                c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * 0.17f, 1.32f, 1.48f), new Vector3(0.13f, 0.1f, 0.07f), 0.02f));
                c.Barra(Mat.MetalOscuro, new Vector3(0.24f, 1.45f, 0.75f), new Vector3(0.24f, 2.3f, 0.75f), 0.07f, 8);
                c.Barra(Mat.Negro, new Vector3(0.24f, 2.25f, 0.75f), new Vector3(0.24f, 2.45f, 0.68f), 0.09f, 8);
                c.Simetrico(s =>
                {
                    c.Perfil(pintura, new[] { new Vector2(-1.55f, 1.35f), new Vector2(-1.25f, 1.82f), new Vector2(-0.3f, 1.82f), new Vector2(0.05f, 1.35f), new Vector2(-0.12f, 1.35f), new Vector2(-0.38f, 1.7f), new Vector2(-1.18f, 1.7f), new Vector2(-1.42f, 1.35f) }, 0.46f, s * 0.82f);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 0.55f, 1.4f, -1.2f), new Vector3(s * 0.5f, 2.55f, -1.0f), 0.045f, 7);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 0.5f, 1.55f, 0.02f), new Vector3(s * 0.5f, 2.55f, -0.15f), 0.04f, 7);
                });
                c.Caja(pintura, new Vector3(0f, 2.58f, -0.58f), new Vector3(1.3f, 0.12f, 1.25f), 0.05f);
                c.Caja(Mat.Cuero, new Vector3(0f, 1.25f, -0.8f), new Vector3(0.45f, 0.12f, 0.42f), 0.04f);
                c.Caja(Mat.Cuero, new Vector3(0f, 1.53f, -1.02f), new Vector3(0.45f, 0.48f, 0.1f), 0.04f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 1.3f, -0.05f), new Vector3(0f, 1.78f, -0.3f), 0.035f, 6);
                c.Anillo(Mat.Negro, new Vector3(0f, 1.8f, -0.31f), 0.2f, 0.05f, Eje.Y, 10, 4);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.9f, -0.7f), new Vector3(0.6f, 0.5f, 0.7f), 0.08f);
            });
        }

        void Rueda(Vector3 p, float r, float ancho, Vector3 eje, Mat llanta = Mat.Metal)
        {
            float h = ancho * 0.5f;
            c.Revolucion(Mat.Goma, p, eje, 13, new Vector2(r * 0.6f, -h), new Vector2(r * 0.9f, -h), new Vector2(r, -h * 0.55f), new Vector2(r, h * 0.55f), new Vector2(r * 0.9f, h), new Vector2(r * 0.6f, h));
            c.Revolucion(llanta, p, eje, 10, new Vector2(r * 0.56f, -h - 0.008f), new Vector2(r * 0.56f, h + 0.008f));
            c.Revolucion(Mat.MetalOscuro, p, eje, 6, new Vector2(r * 0.2f, -h - 0.04f), new Vector2(r * 0.2f, h + 0.04f));
        }

        void Cajon(Vector3 p, float t, float giro)
        {
            var e = new Vector3(0f, giro, 0f); var q = Quaternion.Euler(0f, giro, 0f);
            c.Caja(Mat.Madera, p, Vector3.one * t, 0.03f, e);
            for (int s = -1; s <= 1; s += 2)
            {
                c.Caja(Mat.MaderaOscura, p + Vector3.up * (s * t * 0.42f), new Vector3(t + 0.03f, t * 0.12f, t + 0.03f), 0f, e);
                c.Caja(Mat.MaderaOscura, p + q * new Vector3(s * t * 0.5f, 0f, 0f), new Vector3(0.025f, t * 0.75f, t * 0.12f), 0f, e);
            }
        }

        void Restos(Vector3 min, Vector3 max, bool derecho)
        {
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            var medio = (min + max) * 0.5f; var t = max - min;
            c.En(rotos, () =>
            {
                float y = min.y;
                var pts = new Vector2[12];
                for (int i = 0; i < 12; i++) { float g = i * Mathf.PI * 2f / 12f, k = c.Rango(0.85f, 1.2f); pts[i] = new Vector2(medio.x + Mathf.Cos(g) * t.x * 0.62f * k, medio.z + Mathf.Sin(g) * t.z * 0.55f * k); }
                c.Planta(Mat.Negro, pts, 0.02f, y + 0.01f);
                for (int i = 0; i < 14; i++)
                {
                    float g = i * Mathf.PI * 2f / 14f + c.Rango(-0.2f, 0.2f), k = c.Rango(0.95f, 1.35f);
                    var p = new Vector3(medio.x + Mathf.Sin(g) * t.x * 0.62f * k, y + 0.05f, medio.z + Mathf.Cos(g) * t.z * 0.52f * k);
                    c.Caja(i % 3 == 0 ? Mat.Vidrio : i % 3 == 1 ? Mat.Acento : Mat.MetalOscuro, p, new Vector3(c.Rango(0.2f, 0.6f), 0.04f, c.Rango(0.12f, 0.34f)), 0f, new Vector3(c.Rango(-7f, 7f), c.Rango(0f, 180f), c.Rango(-7f, 7f)));
                }
                // fuego sobre el motor (o sobre el centro si quedo dado vuelta)
                var foco = new Vector3(medio.x, y + (derecho ? 0.6f : 0.5f), derecho ? max.z - t.z * 0.2f : medio.z + t.z * 0.2f);
                for (int i = 0; i < 4; i++)
                {
                    var p = foco + new Vector3(c.Rango(-0.3f, 0.3f), 0f, c.Rango(-0.3f, 0.3f));
                    float h = c.Rango(0.6f, 1.1f);
                    c.Revolucion(i % 2 == 0 ? Mat.Naranja : Mat.LuzAmbar, p, Vector3.up, 7, new Vector2(0.14f, 0f), new Vector2(0.2f, h * 0.22f), new Vector2(0f, h));
                }
            });
        }
    }
}
