using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cisterna acostada (eje X). E: apoyo (silletas|patines|patas|cuna|berma), fondo_t (domo|plano|cono|esferico), n, disp (lado|apilado), acceso, extra
    [FamiliaMil("tanque_horizontal", "industrial")]
    public sealed class Familia_TanqueHorizontal : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string apoyo = f.S("apoyo", "silletas"), punta = f.S("punta", "domo"), disp = f.S("disp", "lado"), acceso = f.S("acceso", "nada");
            int n = f.I("n", 1), aros = f.I("aros", 2), bocas = f.I("bocas", 1);
            string cuerpo = c.Mat("m1", "metal_claro"), herraje = c.Mat("m2", "acero_oscuro"), pintura = c.Mat("m3", "oxido");
            float largo = f.Ancho, r = f.F("radio", 1f), zoc = f.F("zocalo", 0.6f);
            float cab = punta == "domo" ? r * 0.45f : punta == "cono" ? r * 0.8f : punta == "esferico" ? r * 0.95f : 0.08f;
            float cil = largo - cab * 2f, paso = r * 2.35f;
            var giro = new Vector3(0f, 0f, -90f);

            for (int k = 0; k < n; k++)
            {
                float z = disp == "lado" ? (k - (n - 1) * 0.5f) * paso : 0f;
                float y = zoc + r + (disp == "apilado" ? k * (r * 2f + 0.35f) : 0f);
                var o = new Vector3(0f, y, z);
                c.Cilindro(cuerpo, o, r, cil, giro, 22, 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    var p = o + new Vector3(s * (cil * 0.5f - 0.01f), 0f, 0f);
                    var gs = new Vector3(0f, 0f, -90f * s);
                    if (punta == "plano") c.Cilindro(herraje, p + new Vector3(s * 0.04f, 0f, 0f), r * 1.07f, 0.1f, giro, 22);
                    else if (punta == "cono") { c.Tronco(cuerpo, p + new Vector3(s * cab * 0.5f, 0f, 0f), r, r * 0.22f, cab, gs, 22); c.Cilindro(herraje, p + new Vector3(s * cab, 0f, 0f), r * 0.26f, 0.12f, giro, 12); }
                    else c.Cupula(cuerpo, p, r, cab, gs, 22);
                }
                using (c.Detalle())
                {
                    for (int i = 0; i < aros; i++)
                        c.Toro(pintura, o + new Vector3((aros == 1 ? 0f : (i / (aros - 1f) - 0.5f) * 0.92f) * cil, 0f, 0f), r + 0.01f, 0.04f, giro, 24, 6);
                    bool arriba = disp != "apilado" || k == n - 1;
                    if (arriba)
                        for (int i = 0; i < bocas; i++)
                        {
                            var p = o + new Vector3((i - (bocas - 1) * 0.5f) * cil / (bocas + 0.3f), r + 0.08f, 0f);
                            c.Cilindro(cuerpo, p, 0.28f, 0.24f, default, 14);
                            c.Cilindro(herraje, p + Vector3.up * 0.15f, 0.34f, 0.07f, default, 14);
                        }
                }

                if (apoyo == "silletas" || apoyo == "patas")
                    for (int s = -1; s <= 1; s += 2)
                    {
                        if (disp == "apilado" && k > 0)
                        {
                            c.Caja(herraje, new Vector3(s * cil * 0.33f, y - r - 0.17f, z), new Vector3(0.25f, 0.42f, r * 1.1f), 0.03f);
                            continue;
                        }
                        float x = s * cil * 0.33f;
                        if (apoyo == "silletas")
                            using (c.Grupo(new Vector3(x, 0f, z), new Vector3(0f, 90f, 0f)))
                                c.Extrusion("hormigon", Vector3.zero, new[] { new Vector2(-r * 0.95f, 0f), new Vector2(r * 0.95f, 0f), new Vector2(r * 0.8f, zoc + r * 0.45f), new Vector2(r * 0.45f, zoc + r * 0.14f), new Vector2(0f, zoc + 0.03f), new Vector2(-r * 0.45f, zoc + r * 0.14f), new Vector2(-r * 0.8f, zoc + r * 0.45f) }, 0.4f, default, 0.03f);
                        else
                        {
                            for (int q = -1; q <= 1; q += 2)
                            {
                                c.Tubo(herraje, new[] { new Vector3(x, 0f, z + q * r * 0.85f), new Vector3(x, y - r * 0.6f, z + q * r * 0.72f) }, 0.09f, 8);
                                c.Caja(herraje, new Vector3(x, 0.04f, z + q * r * 0.85f), new Vector3(0.35f, 0.08f, 0.35f), 0.02f);
                            }
                            using (c.Detalle()) c.Tubo(herraje, new[] { new Vector3(x, 0.15f, z - r * 0.84f), new Vector3(x, y - r * 0.8f, z + r * 0.73f) }, 0.04f, 6);
                        }
                    }
                else if (apoyo == "patines")
                {
                    for (int q = -1; q <= 1; q += 2) c.Caja(herraje, new Vector3(0f, 0.11f, z + q * r * 0.8f), new Vector3(largo + 0.3f, 0.22f, 0.18f), 0.04f);
                    for (int s = -1; s <= 1; s++)
                    {
                        c.Caja(herraje, new Vector3(s * cil * 0.4f, 0.2f, z), new Vector3(0.18f, 0.16f, r * 1.75f), 0.02f);
                        c.Caja(pintura, new Vector3(s * cil * 0.4f, zoc * 0.5f + 0.2f, z), new Vector3(0.22f, zoc - 0.1f, r * 0.9f), 0.03f);
                    }
                }
                else if (apoyo == "cuna")
                {
                    for (int q = -1; q <= 1; q += 2)
                        using (c.Grupo(new Vector3(0f, 0f, z), default))
                            c.Caja("hormigon", new Vector3(0f, (zoc + r * 0.35f) * 0.5f, q * r * 0.83f), new Vector3(cil + 0.2f, zoc + r * 0.35f, r * 0.35f), 0.06f);
                    c.Caja("hormigon", new Vector3(0f, zoc * 0.5f + 0.02f, z), new Vector3(cil, zoc + 0.04f, r * 1.4f), 0.04f);
                }
                else // berma de tierra
                {
                    using (c.Grupo(new Vector3(0f, 0f, z), new Vector3(0f, 90f, 0f)))
                        c.Extrusion("tierra", Vector3.zero, new[] { new Vector2(-r * 1.9f, 0f), new Vector2(r * 1.9f, 0f), new Vector2(r * 1.05f, zoc + r * 0.9f), new Vector2(r * 0.7f, zoc + r), new Vector2(-r * 0.7f, zoc + r), new Vector2(-r * 1.05f, zoc + r * 0.9f) }, cil * 0.86f, default, 0.12f);
                }
            }

            float frente = disp == "lado" ? (n - 1) * 0.5f * paso + r : r;
            float yTop = zoc + r * 2f + (disp == "apilado" ? (n - 1) * (r * 2f + 0.35f) : 0f);
            using (c.Detalle())
            {
                if (acceso == "escalera" || acceso == "pasarela")
                {
                    float x = cil * 0.18f, z = frente + 0.14f, h = yTop + 0.3f;
                    for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { new Vector3(x + s * 0.22f, 0f, z), new Vector3(x + s * 0.22f, h, z) }, 0.03f, 6);
                    int m = Mathf.RoundToInt(h / 0.32f);
                    for (int i = 1; i < m; i++) c.Tubo(herraje, new[] { new Vector3(x - 0.22f, i * h / m, z), new Vector3(x + 0.22f, i * h / m, z) }, 0.015f, 5);
                    c.Caja(herraje, new Vector3(x, yTop + 0.02f, frente * 0.5f), new Vector3(0.46f, 0.05f, frente + 0.3f), 0.01f);
                }
                if (acceso == "pasarela")
                {
                    float y = yTop + 0.05f;
                    c.Caja(herraje, new Vector3(0f, y, 0.3f), new Vector3(cil * 0.9f, 0.06f, 0.5f), 0.01f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            float x = (i / 4f - 0.5f) * cil * 0.88f;
                            c.Tubo(herraje, new[] { new Vector3(x, y - 0.2f, 0.3f + s * 0.24f), new Vector3(x, y + 0.9f, 0.3f + s * 0.24f) }, 0.022f, 5);
                        }
                        c.Tubo(pintura, new[] { new Vector3(-cil * 0.45f, y + 0.9f, 0.3f + s * 0.24f), new Vector3(cil * 0.45f, y + 0.9f, 0.3f + s * 0.24f) }, 0.03f, 6);
                    }
                }
                if (acceso == "cano")
                {
                    float x = largo * 0.5f + 0.35f, y = zoc + r;
                    c.Tubo(pintura, new[] { new Vector3(largo * 0.5f - 0.15f, y, 0f), new Vector3(x - 0.15f, y, 0f), new Vector3(x, y - 0.15f, 0f), new Vector3(x, 0f, 0f) }, 0.1f, 10);
                    c.Toro(herraje, new Vector3(x, y * 0.6f, 0f), 0.18f, 0.03f, new Vector3(0f, 0f, 90f), 14, 6);
                    c.Tubo(herraje, new[] { new Vector3(x, y * 0.6f, 0f), new Vector3(x + 0.18f, y * 0.6f, 0f) }, 0.025f, 6);
                }
                if (acceso == "venteo")
                {
                    float x = -cil * 0.36f;
                    c.Tubo(herraje, new[] { new Vector3(x, yTop - 0.05f, 0f), new Vector3(x, yTop + 1.3f, 0f), new Vector3(x - 0.2f, yTop + 1.45f, 0f), new Vector3(x - 0.3f, yTop + 1.25f, 0f) }, 0.08f, 8);
                }
            }
            c.ColisionCaja(new Vector3(0f, yTop * 0.5f, 0f), new Vector3(largo, yTop, frente * 2f));
        }
    }
}
