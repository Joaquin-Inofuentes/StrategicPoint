using System;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Autos civiles. E: carroceria(sedan|compacto|familiar|cupe|deportivo|convertible|limusina|todocamino|clasico|burbuja),
    // aleron(no|bajo|alto), techo(liso|taxi|policia|barras|equipaje), capo(liso|toma|motor), faros(redondos|rasgados|escamoteables), escape(simple|doble|lateral)
    [FamiliaMil("autos_civiles", "ruedas")]
    public sealed class Familia_AutosCiviles : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("carroceria", "sedan"), aleron = f.Texto("aleron", "no"), techo = f.Texto("techo", "liso"), capo = f.Texto("capo", "liso"), faros = f.Texto("faros", "redondos"), escape = f.Texto("escape", "simple");
            var chapa = Mat.Acento;
            float ancho = f.Num("ancho", 1.8f), r = f.Num("rueda", 0.36f);
            float L = 4.5f, yB = 0.24f, yC = 0.92f, yT = 1.42f, yNariz = 0.68f, yCola = 0.9f;
            float zf0 = 0.8f, zf1 = 0.2f, zr1 = -0.8f, zr0 = -1.35f;
            switch (tipo)
            {
                case "compacto": L = 3.5f; yT = 1.5f; yNariz = 0.7f; zf0 = 0.7f; zf1 = 0.15f; zr1 = -1.35f; zr0 = -1.7f; break;
                case "familiar": L = 4.8f; zr1 = -2.15f; zr0 = -2.33f; break;
                case "cupe": L = 4.4f; yT = 1.34f; zf0 = 0.55f; zf1 = -0.05f; zr1 = -0.65f; zr0 = -1.85f; break;
                case "deportivo": L = 4.3f; yB = 0.16f; yC = 0.74f; yT = 1.08f; yNariz = 0.38f; yCola = 0.82f; zf0 = 0.85f; zf1 = 0.05f; zr1 = -0.45f; zr0 = -1.35f; break;
                case "convertible": L = 4.3f; yNariz = 0.66f; break;
                case "limusina": L = 6.4f; zf0 = 1.7f; zf1 = 1.15f; zr1 = -1.75f; zr0 = -2.3f; break;
                case "todocamino": L = 4.4f; yB = 0.46f; yC = 1.2f; yT = 1.9f; yNariz = 1.02f; yCola = 1.18f; zf0 = 0.85f; zf1 = 0.45f; zr1 = -1.95f; zr0 = -2.14f; break;
                case "clasico": L = 4.4f; yC = 1.02f; yT = 1.66f; yB = 0.4f; zf0 = 0.35f; zf1 = 0.15f; zr1 = -1.15f; zr0 = -1.45f; break;
                case "burbuja": L = 2.6f; yC = 0.86f; yT = 1.5f; yNariz = 0.6f; yCola = 0.7f; break;
            }
            float zF = L * 0.5f, z0 = -L * 0.5f, hx = ancho * 0.5f;
            float zRd = zF - (tipo == "burbuja" ? 0.5f : tipo == "compacto" ? 0.65f : 0.85f);
            float zRt = z0 + (tipo == "burbuja" ? 0.5f : tipo == "compacto" ? 0.6f : 0.9f);

            if (tipo == "clasico") Clasico(c, chapa, ancho, r, yB, yC, zF, z0, zRd, zRt, zf0);
            else if (tipo == "burbuja")
            {
                c.Casco(chapa, 0f, (z0, ancho * 0.6f, yB + 0.14f, yC - 0.22f, 0.3f), (z0 + 0.35f, ancho * 0.96f, yB, yC, 0.22f), (zF - 0.4f, ancho * 0.96f, yB, yC - 0.02f, 0.22f), (zF, ancho * 0.56f, yB + 0.14f, yNariz, 0.3f));
                c.Casco(Mat.Vidrio, 0f, (z0 + 0.3f, ancho * 0.72f, yC - 0.05f, yC + 0.2f, 0.3f), (-0.5f, ancho * 0.86f, yC - 0.05f, yT - 0.06f, 0.3f), (0.3f, ancho * 0.86f, yC - 0.05f, yT - 0.08f, 0.3f), (zF - 0.35f, ancho * 0.68f, yC - 0.05f, yC + 0.1f, 0.3f));
                c.Casco(chapa, 0f, (-0.6f, ancho * 0.7f, yT - 0.14f, yT + 0.01f, 0.35f), (0.34f, ancho * 0.7f, yT - 0.14f, yT - 0.01f, 0.35f));
                c.Simetrico(s => c.Cable(chapa, 0.04f, 8, new Vector3(s * ancho * 0.45f, yC, -0.15f), new Vector3(s * ancho * 0.34f, yT - 0.1f, -0.15f)));
            }
            else
            {
                // carroceria baja con pasos de rueda recortados
                float a = r + 0.06f;
                Vector2 P(float z, float y) => new Vector2(z, y);
                c.Perfil(chapa, new[]
                {
                    P(z0, yB + 0.14f), P(z0 + 0.12f, yB),
                    P(zRt - a, yB), P(zRt - a * 0.72f, r + a * 0.72f), P(zRt - a * 0.3f, r + a), P(zRt + a * 0.3f, r + a), P(zRt + a * 0.72f, r + a * 0.72f), P(zRt + a, yB),
                    P(zRd - a, yB), P(zRd - a * 0.72f, r + a * 0.72f), P(zRd - a * 0.3f, r + a), P(zRd + a * 0.3f, r + a), P(zRd + a * 0.72f, r + a * 0.72f), P(zRd + a, yB),
                    P(zF - 0.12f, yB), P(zF, yB + 0.14f), P(zF, yNariz - 0.1f), P(zF - 0.14f, yNariz), P(zf0 + 0.05f, yC), P(Mathf.Min(zr0, -0.9f), yC), P(z0 + 0.06f, yCola), P(z0, yCola - 0.14f)
                }, ancho, 0f, 0.94f);
                c.Caja(Mat.Negro, new Vector3(0f, r + 0.02f, (zRt + zRd) * 0.5f), new Vector3(ancho * 0.62f, r * 1.2f, zRd - zRt + r * 2f), 0.04f);
            }

            if (tipo == "convertible")
            {
                c.Caja(Mat.Negro, new Vector3(0f, yC + 0.004f, -0.45f), new Vector3(ancho * 0.8f, 0.02f, 1.75f));
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Acero, new Vector3(s * ancho * 0.44f, yC, zf0), new Vector3(s * ancho * 0.42f, yT - 0.05f, zf1 + 0.1f), 0.035f);
                    c.Caja(Mat.Cuero, new Vector3(s * ancho * 0.22f, yC + 0.2f, -0.55f), new Vector3(0.46f, 0.52f, 0.16f), 0.07f, new Vector3(-10f, 0f, 0f));
                    c.Casco(chapa, s * ancho * 0.22f, (-1.55f, 0.2f, yC - 0.02f, yC + 0.04f, 0.3f), (-0.75f, 0.4f, yC - 0.02f, yC + 0.3f, 0.35f), (-0.68f, 0.4f, yC - 0.02f, yC + 0.3f, 0.35f));
                });
                c.Barra(Mat.Acero, new Vector3(-ancho * 0.42f, yT - 0.05f, zf1 + 0.1f), new Vector3(ancho * 0.42f, yT - 0.05f, zf1 + 0.1f), 0.035f);
                c.Caja(Mat.Vidrio, new Vector3(0f, (yC + yT) * 0.5f, (zf0 + zf1 + 0.1f) * 0.5f), new Vector3(ancho * 0.8f, (yT - yC) * 0.95f, 0.02f), 0f, new Vector3(-Mathf.Atan2(zf0 - zf1 - 0.1f, yT - yC) * Mathf.Rad2Deg, 0f, 0f));
                c.Anillo(Mat.Negro, new Vector3(-ancho * 0.22f, yC + 0.12f, 0.2f), 0.17f, 0.04f, Eje.Z, 14, 6);
            }
            else if (tipo != "burbuja")
            {
                float w = ancho * 0.9f;
                c.Perfil(chapa, new[] { new Vector2(zr0, yC - 0.03f), new Vector2(zf0, yC - 0.03f), new Vector2(zf1, yT), new Vector2(zr1, yT) }, w, 0f, 0.93f);
                float h = yT - yC;
                float Zf(float t) => Mathf.Lerp(zf0, zf1, t);
                float Zr(float t) => Mathf.Lerp(zr0, zr1, t);
                c.Perfil(Mat.Vidrio, new[] { new Vector2(Zr(0.12f) + 0.1f, yC + h * 0.12f), new Vector2(Zf(0.12f) - 0.09f, yC + h * 0.12f), new Vector2(Zf(0.84f) - 0.08f, yC + h * 0.84f), new Vector2(Zr(0.84f) + 0.1f, yC + h * 0.84f) }, w + 0.012f);
                int pilares = tipo == "limusina" ? 3 : tipo == "familiar" || tipo == "todocamino" ? 2 : 1;
                c.Repetir(pilares, i => c.Simetrico(s => c.Caja(chapa, new Vector3(s * (w * 0.5f + 0.006f), yC + h * 0.48f, Mathf.Lerp(zr1, zf1, (i + 1f) / (pilares + 1f))), new Vector3(0.016f, h * 0.76f, 0.09f))));
                void Luna(float za, float zb, float sent)
                {
                    float ang = Mathf.Atan2(za - zb, h) * Mathf.Rad2Deg, largo = Mathf.Sqrt(h * h + (za - zb) * (za - zb));
                    c.Caja(Mat.Vidrio, new Vector3(0f, yC + h * 0.5f, (za + zb) * 0.5f + sent * 0.014f), new Vector3(w * 0.84f, largo * 0.78f, 0.022f), 0f, new Vector3(-ang, 0f, 0f));
                }
                Luna(zf0, zf1, 1f); Luna(zr0, zr1, -1f);
            }
            c.Asiento(new Vector3(-ancho * 0.22f, yC - 0.3f, zf1 - 0.2f)); c.Asiento(new Vector3(ancho * 0.22f, yC - 0.3f, zf1 - 0.2f));

            // puertas, espejos, paragolpes, luces
            float xm = tipo == "clasico" ? ancho * 0.39f : tipo == "burbuja" ? ancho * 0.48f : hx;
            c.Simetrico(s =>
            {
                c.Caja(Mat.MetalOscuro, new Vector3(s * (xm + 0.002f), (yB + yC) * 0.5f + 0.05f, zf0 - 0.15f), new Vector3(0.012f, (yC - yB) * 0.72f, 0.022f));
                c.Caja(Mat.Acero, new Vector3(s * (xm + 0.012f), yC - 0.14f, zf0 - 0.85f), new Vector3(0.03f, 0.04f, 0.13f), 0.012f);
                c.Barra(Mat.MetalOscuro, new Vector3(s * (xm - 0.08f), yC, zf0 - 0.1f), new Vector3(s * (xm + 0.1f), yC + 0.08f, zf0 - 0.14f), 0.018f, 6);
                c.Caja(chapa, new Vector3(s * (xm + 0.13f), yC + 0.11f, zf0 - 0.14f), new Vector3(0.1f, 0.11f, 0.16f), 0.04f);
            });
            float yFar = tipo == "deportivo" ? yB + 0.17f : tipo == "clasico" ? 0.86f : yNariz - 0.16f;
            var mParag = tipo == "clasico" || tipo == "limusina" || tipo == "convertible" ? Mat.Acero : Mat.MetalOscuro;
            c.Caja(mParag, new Vector3(0f, yB + 0.08f, zF + 0.02f), new Vector3(ancho * (tipo == "burbuja" ? 0.6f : 0.95f), 0.12f, 0.12f), 0.045f);
            c.Caja(mParag, new Vector3(0f, yB + 0.14f, z0 - 0.02f), new Vector3(ancho * (tipo == "burbuja" ? 0.6f : 0.95f), 0.12f, 0.12f), 0.045f);
            if (tipo != "clasico") c.Caja(Mat.Negro, new Vector3(0f, yFar - (tipo == "deportivo" ? 0.02f : 0.04f), zF + 0.008f), new Vector3(ancho * (tipo == "burbuja" ? 0.24f : 0.4f), 0.14f, 0.03f), 0.008f);
            c.Simetrico(s =>
            {
                float x = s * ancho * (tipo == "clasico" ? 0.36f : tipo == "burbuja" ? 0.2f : 0.35f);
                float z = tipo == "clasico" ? zRd + 0.34f : zF + 0.005f;
                if (faros == "rasgados") c.Caja(Mat.LuzCian, new Vector3(x, yFar + 0.03f, z), new Vector3(0.32f, 0.07f, 0.04f), 0.02f, new Vector3(0f, 0f, s * 12f));
                else if (faros == "escamoteables")
                {
                    float zz = zF - 0.45f, y = yNariz + 0.11f;
                    c.Caja(chapa, new Vector3(x, y, zz), new Vector3(0.32f, 0.16f, 0.2f), 0.04f);
                    c.Caja(Mat.LuzAmbar, new Vector3(x, y + 0.005f, zz + 0.102f), new Vector3(0.24f, 0.09f, 0.02f));
                }
                else { c.Cilindro(Mat.LuzAmbar, new Vector3(x, yFar, z + 0.01f), 0.095f, 0.05f, Eje.Z, 12); c.Anillo(Mat.Acero, new Vector3(x, yFar, z + 0.035f), 0.105f, 0.028f, Eje.Z, 12, 6); }
                c.Caja(Mat.LuzRoja, new Vector3(s * ancho * (tipo == "clasico" || tipo == "burbuja" ? 0.22f : 0.36f), tipo == "clasico" ? 0.82f : yCola - 0.24f, (tipo == "clasico" ? zRt - 0.5f : z0) - 0.006f), new Vector3(0.22f, 0.09f, 0.03f), 0.01f);
            });

            // ruedas
            c.Simetrico(s =>
            {
                string l = s < 0 ? "I" : "D";
                float x = tipo == "clasico" ? ancho * 0.48f : hx - 0.1f;
                c.Rueda("Rueda_D" + l, new Vector3(s * x, r, zRd), r, tipo == "deportivo" ? 0.3f : 0.25f, Mat.Goma, Mat.Acero);
                c.Rueda("Rueda_T" + l, new Vector3(s * x, r, zRt), r, tipo == "deportivo" ? 0.34f : 0.25f, Mat.Goma, Mat.Acero);
            });

            // capo
            float yCapo = Mathf.Lerp(yNariz, yC, 0.5f), zCapo = (zF - 0.14f + zf0) * 0.5f;
            if (capo == "toma") c.Casco(Mat.Negro, 0f, (zCapo - 0.35f, 0.4f, yCapo - 0.05f, yCapo + 0.1f, 0.25f), (zCapo + 0.25f, 0.5f, yCapo - 0.1f, yCapo + 0.14f, 0.2f));
            else if (capo == "motor")
            {
                c.Caja(Mat.Acero, new Vector3(0f, yCapo + 0.08f, zCapo), new Vector3(0.44f, 0.24f, 0.6f), 0.05f);
                c.Repetir(3, i => c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.045f, 6, new Vector3(s * 0.2f, yCapo + 0.1f, zCapo - 0.2f + i * 0.2f), new Vector3(s * 0.4f, yCapo + 0.14f, zCapo - 0.24f + i * 0.2f), new Vector3(s * 0.45f, yCapo - 0.1f, zCapo - 0.34f + i * 0.2f))));
                c.Caja(Mat.Rojo, new Vector3(0f, yCapo + 0.32f, zCapo + 0.06f), new Vector3(0.34f, 0.24f, 0.36f), 0.09f);
            }
            // aleron
            float zA = z0 + 0.2f;
            if (aleron == "bajo") c.Perfil(chapa, new[] { new Vector2(zA - 0.18f, yCola + 0.12f), new Vector2(zA + 0.18f, yCola - 0.05f), new Vector2(zA - 0.16f, yCola - 0.05f) }, ancho * 0.86f);
            else if (aleron == "alto")
            {
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.3f, yCola - 0.08f, zA + 0.08f), new Vector3(s * ancho * 0.3f, yCola + 0.42f, zA - 0.08f), 0.035f); c.Caja(chapa, new Vector3(s * ancho * 0.52f, yCola + 0.43f, zA - 0.1f), new Vector3(0.04f, 0.2f, 0.42f), 0.012f); });
                c.Caja(chapa, new Vector3(0f, yCola + 0.43f, zA - 0.1f), new Vector3(ancho * 1.02f, 0.06f, 0.34f), 0.02f, new Vector3(-7f, 0f, 0f));
            }
            // escape
            if (escape == "lateral") c.Simetrico(s => c.Tubo(Mat.Acero, new Vector3(s * (hx + 0.02f), yB + 0.04f, (zRt + zRd) * 0.5f), 0.085f, 0.055f, zRd - zRt - r * 2.2f, Eje.Z, 10));
            else
            {
                c.Tubo(Mat.Acero, new Vector3(-ancho * 0.28f, yB + 0.02f, z0 - 0.04f), 0.065f, 0.045f, 0.22f, Eje.Z, 10);
                if (escape == "doble") c.Tubo(Mat.Acero, new Vector3(ancho * 0.28f, yB + 0.02f, z0 - 0.04f), 0.065f, 0.045f, 0.22f, Eje.Z, 10);
            }
            // techo
            float zt = (zf1 + zr1) * 0.5f;
            if (techo == "taxi")
            {
                c.Caja(Mat.Amarillo, new Vector3(0f, yT + 0.11f, zt), new Vector3(0.6f, 0.18f, 0.22f), 0.06f);
                c.Simetrico(s => c.Repetir(7, i => c.Caja(Mat.Negro, new Vector3(s * (hx + 0.004f), yC - 0.2f + (i % 2) * 0.07f, -1.0f + i * 0.2f), new Vector3(0.014f, 0.07f, 0.2f))));
            }
            else if (techo == "policia")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yT + 0.04f, zt), new Vector3(ancho * 0.72f, 0.07f, 0.3f), 0.02f);
                c.Simetrico(s => c.Caja(s < 0 ? Mat.LuzRoja : Mat.LuzCian, new Vector3(s * ancho * 0.22f, yT + 0.14f, zt), new Vector3(ancho * 0.24f, 0.15f, 0.26f), 0.06f));
                c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * (hx + 0.004f), yC - 0.28f, -0.2f), new Vector3(0.016f, 0.4f, 1.3f)));
                c.Cable(Mat.Acero, 0.035f, 8, new Vector3(-0.4f, yB, zF + 0.1f), new Vector3(-0.4f, yNariz, zF + 0.14f), new Vector3(0.4f, yNariz, zF + 0.14f), new Vector3(0.4f, yB, zF + 0.1f));
            }
            else if (techo == "barras")
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.34f, yT + 0.1f, zr1), new Vector3(s * ancho * 0.34f, yT + 0.1f, zf1), 0.03f, 6); c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.34f, yT + 0.04f, zr1 + 0.1f), new Vector3(0.07f, 0.11f, 0.1f), 0.02f); c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.34f, yT + 0.04f, zf1 - 0.1f), new Vector3(0.07f, 0.11f, 0.1f), 0.02f); });
            else if (techo == "equipaje")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yT + 0.05f, zt), new Vector3(ancho * 0.76f, 0.06f, (zf1 - zr1) * 0.95f), 0.02f);
                c.Caja(Mat.Cuero, new Vector3(-0.18f, yT + 0.24f, zt + 0.1f), new Vector3(0.75f, 0.32f, 0.6f), 0.08f);
                c.Caja(Mat.Tela, new Vector3(0.3f, yT + 0.2f, zt - 0.35f), new Vector3(0.5f, 0.24f, 0.5f), 0.08f);
                c.Cilindro(Mat.Verde, new Vector3(0f, yT + 0.46f, zt - 0.05f), 0.13f, ancho * 0.7f, Eje.X, 10);
            }
            // tantos puntos de asiento como declara la ficha
            int plazas = f.Entero("asientos", 1);
            while (c.Plano.Asientos.Count < plazas) { var a = c.Plano.Asientos[c.Plano.Asientos.Count % 2 == 0 && c.Plano.Asientos.Count > 1 ? c.Plano.Asientos.Count - 2 : c.Plano.Asientos.Count - 1]; c.Asiento(a + new Vector3(0f, 0f, -0.8f)); }
            while (c.Plano.Asientos.Count > plazas) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            c.Colision(new Vector3(0f, (yB + yC) * 0.5f, 0f), new Vector3(ancho + 0.1f, yC - yB, L));
            c.Colision(new Vector3(0f, (yC + yT) * 0.5f, (zf0 + zr0) * 0.5f), new Vector3(ancho * 0.85f, yT - yC, Math.Max(0.6f, zf0 - zr0 - 0.4f)));
        }

        // Carroceria de antano: capot angosto, guardabarros sueltos y estribos.
        static void Clasico(ConstructorDePieza c, Mat chapa, float ancho, float r, float yB, float yC, float zF, float z0, float zRd, float zRt, float zf0)
        {
            c.Casco(chapa, 0f, (z0 + 0.3f, ancho * 0.6f, yB + 0.1f, yC - 0.14f, 0.3f), (zRt, ancho * 0.78f, yB, yC, 0.15f), (zf0, ancho * 0.78f, yB, yC, 0.12f));
            c.Casco(chapa, 0f, (zf0 - 0.02f, ancho * 0.6f, yB, yC + 0.02f, 0.28f), (zRd + 0.3f, ancho * 0.46f, yB, yC - 0.06f, 0.3f));
            c.Caja(Mat.Acero, new Vector3(0f, (yB + yC) * 0.5f + 0.03f, zRd + 0.31f), new Vector3(ancho * 0.36f, yC - yB - 0.1f, 0.05f), 0.02f);
            c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(-0.2f + i * 0.1f, (yB + yC) * 0.5f + 0.03f, zRd + 0.34f), new Vector3(0.035f, yC - yB - 0.2f, 0.02f)));
            c.Simetrico(s =>
            {
                c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.22f, yB + 0.08f, zRd), new Vector3(s * ancho * 0.3f, yB + 0.08f, zF + 0.02f), 0.035f, 6);
                c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.22f, yB + 0.14f, z0 + 0.4f), new Vector3(s * ancho * 0.3f, yB + 0.14f, z0 - 0.02f), 0.035f, 6);
                c.Barra(chapa, new Vector3(s * ancho * 0.2f, 0.82f, zRd + 0.22f), new Vector3(s * ancho * 0.36f, 0.86f, zRd + 0.22f), 0.04f);
                foreach (var z in new[] { zRd, zRt })
                {
                    float a = r + 0.05f, b = r + 0.17f;
                    c.Perfil(chapa, new[]
                    {
                        new Vector2(z - b, r * 0.9f), new Vector2(z - b * 0.7f, r + b * 0.75f), new Vector2(z - b * 0.28f, r + b), new Vector2(z + b * 0.28f, r + b), new Vector2(z + b * 0.7f, r + b * 0.75f), new Vector2(z + b, r * 0.9f),
                        new Vector2(z + a, r * 0.9f), new Vector2(z + a * 0.65f, r + a * 0.75f), new Vector2(z + a * 0.25f, r + a * 0.96f), new Vector2(z - a * 0.25f, r + a * 0.96f), new Vector2(z - a * 0.65f, r + a * 0.75f), new Vector2(z - a, r * 0.9f)
                    }, 0.34f, s * ancho * 0.48f, 0.82f);
                }
                c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.46f, r * 0.9f, (zRd + zRt) * 0.5f), new Vector3(0.28f, 0.07f, zRd - zRt - (r + 0.12f) * 2f), 0.02f);
            });
        }
    }
}
