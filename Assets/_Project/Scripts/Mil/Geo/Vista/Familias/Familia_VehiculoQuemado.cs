using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Carcasa quemada, largo sobre X (frente en +X). E: tipo, pose (normal|caido|volcado|lado), capot (cerrado|abierto|sin), ruedas (goma|llanta|falta)
    [FamiliaMil("vehiculo_quemado", "ruinas")]
    public sealed class Familia_VehiculoQuemado : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "sedan"), pose = f.S("pose", "normal"), capot = f.S("capot", "cerrado"), ruedas = f.S("ruedas", "llanta");
            float L = f.Ancho, H = f.Alto, W = f.Fondo;
            string chapa = c.Mat("m1", "oxido"), negro = c.Mat("m2", "acero_oscuro");
            var azar = c.Azar(3);
            bool grande = tipo == "camion" || tipo == "cisterna" || tipo == "colectivo" || tipo == "blindado";
            float rr = grande ? 0.52f : tipo == "todoterreno" || tipo == "pickup" ? 0.42f : 0.33f;
            float piso = rr * 0.75f, xf = L * 0.5f - rr * 1.9f, xr = -L * 0.5f + rr * 1.9f;
            if (tipo == "colectivo") { xf -= 0.6f; xr += 0.8f; }

            // Perfil lateral con pasos de rueda.
            void Carroceria(float x0, float x1, float y0, float yCola, float yFrente, float ancho, params float[] ejes)
            {
                var p = new List<Vector2> { new Vector2(x0, y0) };
                foreach (var e in ejes)
                    for (int i = 0; i <= 6; i++) { float g = Mathf.PI * (1f - i / 6f); p.Add(new Vector2(e + Mathf.Cos(g) * rr * 1.2f, y0 + Mathf.Sin(g) * rr * 0.75f)); }
                p.Add(new Vector2(x1, y0));
                p.Add(new Vector2(x1, yFrente - 0.14f));
                p.Add(new Vector2(x1 - 0.18f, yFrente));
                p.Add(new Vector2(x0 + 0.12f, yCola));
                p.Add(new Vector2(x0, yCola - 0.12f));
                c.Extrusion(chapa, Vector3.zero, p.ToArray(), ancho, default, 0.06f);
            }
            // Cabina hueca: parantes y techo hundido.
            void Cabina(float a0, float a1, float t0, float t1, float yb, float yt, int parantes, float ancho)
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i < parantes; i++)
                    {
                        float k = i / (float)(parantes - 1);
                        c.Tubo(negro, new[] { new Vector3(Mathf.Lerp(a0, a1, k), yb - 0.05f, s * ancho * 0.47f), new Vector3(Mathf.Lerp(t0, t1, k), yt, s * ancho * 0.43f) }, grande ? 0.065f : 0.045f, 6);
                    }
                var techo = new[] { new Vector2(t0 - 0.08f, yt - 0.02f), new Vector2((t0 + t1) * 0.5f, yt - 0.09f), new Vector2(t1 + 0.08f, yt - 0.02f), new Vector2(t1, yt + 0.09f), new Vector2((t0 + t1) * 0.5f, yt + 0.01f), new Vector2(t0, yt + 0.09f) };
                c.Extrusion(chapa, Vector3.zero, techo, ancho * 0.92f, default, 0.035f);
                using (c.Detalle())
                    for (int i = 0; i < 2; i++)
                    {
                        float x = Mathf.Lerp(a0, a1, i == 0 ? 0.3f : 0.72f);
                        c.Caja(negro, new Vector3(x, yb + 0.14f, ancho * 0.2f * (i == 0 ? 1 : -1)), new Vector3(0.14f, 0.55f, 0.48f), 0.05f, new Vector3(0f, 0f, 9f));
                    }
            }

            float caida = pose == "caido" ? -5f : 0f;
            var giro = pose == "volcado" ? new Vector3(180f, 0f, 3f) : pose == "lado" ? new Vector3(88f, 0f, 0f) : new Vector3(0f, 0f, caida);
            using (c.Grupo(Vector3.zero, giro))
            {
                // Chasis y ejes
                c.Caja(negro, new Vector3(0f, piso + 0.04f, 0f), new Vector3(tipo == "camion" || tipo == "cisterna" ? L : L * 0.86f, 0.14f, W * 0.55f), 0.03f);
                var ejes = new List<float> { xr, xf };
                if (tipo == "camion" || tipo == "cisterna") ejes.Insert(1, xr + rr * 2.3f);
                if (tipo == "blindado") ejes.Insert(1, 0f);
                int n = 0;
                foreach (var x in ejes)
                {
                    c.Cilindro(negro, new Vector3(x, rr, 0f), 0.06f, W * 0.94f, new Vector3(90f, 0f, 0f), 8);
                    for (int s = -1; s <= 1; s += 2, n++)
                    {
                        var p = new Vector3(x, rr, s * W * 0.47f);
                        bool conGoma = ruedas == "goma" && n % 4 != 3;
                        if (!conGoma) p.y = rr * 0.66f;   // apoya sobre la llanta
                        if (ruedas == "falta" && n % 3 == 1) continue;
                        if (conGoma)
                        {
                            c.Toro("goma", p, rr * 0.7f, rr * 0.3f, new Vector3(90f, 0f, 0f), 14, 6);
                            c.Cilindro(chapa, p, rr * 0.45f, rr * 0.4f, new Vector3(90f, 0f, 0f), 10);
                        }
                        else
                        {
                            c.Cilindro(negro, p, rr * 0.66f, rr * 0.45f, new Vector3(90f, 0f, 0f), 12);
                            using (c.Detalle()) c.Toro(chapa, p + new Vector3(0f, 0f, s * rr * 0.2f), rr * 0.45f, rr * 0.09f, new Vector3(90f, 0f, 0f), 12, 5);
                        }
                    }
                }
                float xa = -L * 0.5f, xb = L * 0.5f, cintura = piso + (grande ? 0.75f : 0.55f);
                float frenteCapot = cintura;
                float capotX = 0f, capotY = cintura, capotL = 0f;
                if (tipo == "sedan" || tipo == "hatch" || tipo == "suv")
                {
                    Carroceria(xa, xb, piso, cintura, frenteCapot - 0.06f, W * 0.92f, xr, xf);
                    float a0 = tipo == "sedan" ? xa + L * 0.21f : xa + 0.12f, a1 = xb - L * 0.3f;
                    Cabina(a0, a1, a0 + (tipo == "sedan" ? L * 0.09f : 0.08f), a1 - L * (tipo == "suv" ? 0.07f : 0.13f), cintura, H, tipo == "suv" ? 4 : 3, W * 0.92f);
                    capotX = a1; capotL = xb - a1 - 0.2f;
                }
                else if (tipo == "pickup")
                {
                    Carroceria(xa, xb, piso, cintura - 0.1f, frenteCapot, W * 0.9f, xr, xf);
                    Cabina(-L * 0.08f, xb - L * 0.3f, -L * 0.06f, xb - L * 0.37f, cintura, H, 2, W * 0.9f);
                    for (int s = -1; s <= 1; s += 2) c.Caja(chapa, new Vector3(xa + L * 0.21f, cintura + 0.1f, s * W * 0.42f), new Vector3(L * 0.38f, 0.34f, 0.07f), 0.02f);
                    c.Caja(chapa, new Vector3(xa - 0.05f, cintura - 0.16f, 0f), new Vector3(0.06f, 0.4f, W * 0.86f), 0.02f, new Vector3(0f, 0f, 35f));
                    capotX = xb - L * 0.3f; capotL = L * 0.26f;
                }
                else if (tipo == "todoterreno")
                {
                    Carroceria(xa, xb, piso, cintura + 0.12f, cintura - 0.02f, W * 0.86f, xr, xf);
                    for (int s = -1; s <= 1; s += 2) c.Tubo(negro, new[] { new Vector3(xa + 0.3f, cintura, s * W * 0.4f), new Vector3(xa + 0.4f, H, s * W * 0.36f), new Vector3(-0.1f, H, s * W * 0.36f), new Vector3(0.1f, cintura, s * W * 0.4f) }, 0.05f, 6);
                    c.Tubo(negro, new[] { new Vector3(xa + 0.4f, H, -W * 0.36f), new Vector3(xa + 0.4f, H, W * 0.36f) }, 0.04f, 6);
                    c.Tubo(negro, new[] { new Vector3(L * 0.1f, cintura, -W * 0.4f), new Vector3(L * 0.07f, cintura + 0.5f, -W * 0.4f), new Vector3(L * 0.07f, cintura + 0.5f, W * 0.4f), new Vector3(L * 0.1f, cintura, W * 0.4f) }, 0.04f, 6);
                    c.Toro("goma", new Vector3(xa - 0.1f, cintura - 0.1f, 0f), 0.24f, 0.1f, new Vector3(0f, 0f, 90f), 14, 6);
                    capotX = L * 0.12f; capotL = xb - capotX - 0.2f;
                }
                else if (tipo == "furgon")
                {
                    Carroceria(xa, xb, piso, cintura, frenteCapot, W * 0.92f, xr, xf);
                    float corte = xb - L * 0.34f;
                    c.Caja(chapa, new Vector3((xa + corte) * 0.5f, (cintura + H) * 0.5f, 0f), new Vector3(corte - xa, H - cintura, W * 0.92f), 0.12f);
                    Cabina(corte, xb - L * 0.14f, corte, xb - L * 0.23f, cintura, H - 0.07f, 2, W * 0.9f);
                    capotX = xb - L * 0.14f; capotL = L * 0.1f;
                }
                else if (tipo == "colectivo")
                {
                    Carroceria(xa, xb, piso, cintura + 0.1f, cintura + 0.1f, W * 0.96f, xr, xf);
                    Cabina(xa + 0.12f, xb - 0.12f, xa + 0.16f, xb - 0.4f, cintura + 0.1f, H - 0.08f, 8, W * 0.96f);
                }
                else if (tipo == "blindado")
                {
                    var casco = new[] { new Vector2(xa, piso + 0.2f), new Vector2(xa + 0.5f, piso), new Vector2(xb - 0.7f, piso), new Vector2(xb, cintura), new Vector2(xb - 1.3f, H - 0.55f), new Vector2(xa + 0.2f, H - 0.55f) };
                    c.Extrusion(chapa, Vector3.zero, casco, W * 0.8f, default, 0.07f);
                    c.Tronco(chapa, new Vector3(-0.3f, H - 0.36f, 0f), W * 0.34f, W * 0.25f, 0.42f, default, 12);
                    c.Tubo(negro, new[] { new Vector3(0.2f, H - 0.34f, 0f), new Vector3(2.0f, H - 0.65f, 0.35f) }, 0.08f, 8);
                    c.Cilindro(negro, new Vector3(-0.55f, H - 0.12f, 0.1f), 0.3f, 0.07f, new Vector3(0f, 0f, 50f), 12);
                }
                else   // camion y cisterna
                {
                    float cab = xb - L * 0.28f;
                    Carroceria(cab, xb, piso, cintura, cintura, W * 0.9f, xf);
                    Cabina(cab + 0.1f, xb - 0.35f, cab + 0.12f, xb - 0.65f, cintura, tipo == "camion" ? H - 0.35f : H - 0.1f, 3, W * 0.9f);
                    float largo = cab - xa - 0.2f, cx = xa + largo * 0.5f, yc = rr * 2f + 0.08f;
                    c.Caja(negro, new Vector3(cx, (piso + yc) * 0.5f + 0.06f, 0f), new Vector3(largo * 0.9f, yc - piso, W * 0.4f), 0.04f);
                    if (tipo == "camion")
                    {
                        c.Caja(chapa, new Vector3(cx, yc + 0.08f, 0f), new Vector3(largo, 0.14f, W), 0.03f);
                        for (int s = -1; s <= 1; s += 2) c.Caja(chapa, new Vector3(cx, yc + 0.45f, s * (W * 0.5f - 0.05f)), new Vector3(largo, 0.66f, 0.07f), 0.02f);
                        using (c.Detalle())
                            for (int i = 0; i < 4; i++)
                            {
                                float x = xa + 0.15f + i * (largo - 0.3f) / 3f;
                                c.Tubo(negro, new[] { new Vector3(x, yc + 0.1f, -W * 0.47f), new Vector3(x, H - 0.15f, -W * 0.44f), new Vector3(x, H, 0f), new Vector3(x, H - 0.15f, W * 0.44f), new Vector3(x, yc + 0.1f, W * 0.47f) }, 0.04f, 6);
                            }
                    }
                    else
                    {
                        float r = W * 0.46f;
                        c.Cilindro(chapa, new Vector3(cx, yc + r * 0.9f, 0f), r, largo, new Vector3(0f, 0f, 90f), 16, 0.18f);
                        using (c.Detalle())
                        {
                            for (int i = 0; i < 3; i++) c.Toro(negro, new Vector3(xa + largo * (0.2f + 0.3f * i), yc + r * 0.9f, 0f), r, 0.045f, new Vector3(0f, 0f, 90f), 16, 5);
                            c.Cilindro(negro, new Vector3(cx, yc + r * 1.9f, 0f), 0.3f, 0.2f, default, 10);
                        }
                    }
                }
                if (capotL > 0.3f && capot != "cerrado")
                {
                    c.Caja(negro, new Vector3(capotX + capotL * 0.5f, capotY, 0f), new Vector3(capotL * 0.9f, 0.1f, W * 0.7f), 0.02f);
                    using (c.Detalle())
                    {
                        c.Cilindro(negro, new Vector3(capotX + capotL * 0.5f, capotY + 0.09f, 0f), 0.18f, 0.16f, default, 10);
                        if (capot == "abierto")
                            using (c.Grupo(new Vector3(capotX + 0.04f, capotY + 0.02f, 0f), new Vector3(0f, 0f, 58f)))
                                c.Caja(chapa, new Vector3(capotL * 0.55f, 0f, 0f), new Vector3(capotL * 1.1f, 0.04f, W * 0.84f), 0.012f);
                    }
                }
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                        c.Cilindro(negro, new Vector3(xb + 0.04f, piso + 0.12f, 0f) + new Vector3(s < 0 ? xa - xb - 0.08f : 0f, 0f, 0f), 0.065f, W * 0.9f, new Vector3(90f, 0f, 0f), 8);
            }
            // Escombro carbonizado en el suelo.
            float suelo = float.MaxValue;
            foreach (var pz in c.Piezas) suelo = Mathf.Min(suelo, pz.Min.y);
            using (c.Detalle())
                for (int i = 0; i < 4; i++)
                {
                    float x = azar.Azar(-L * 0.45f, L * 0.45f), z = (i % 2 == 0 ? 1f : -1f) * W * azar.Azar(0.6f, 0.85f);
                    c.Caja(negro, new Vector3(x, suelo + 0.027f, z), new Vector3(azar.Azar(0.2f, 0.55f), 0.05f, azar.Azar(0.15f, 0.4f)), 0.012f, new Vector3(0f, azar.Azar(0f, 180f), 0f));
                }
        }
    }
}
