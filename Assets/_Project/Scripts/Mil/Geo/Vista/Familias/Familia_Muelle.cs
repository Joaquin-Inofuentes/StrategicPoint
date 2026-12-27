using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Tramo de muelle sobre pilotes. E: planta (recta|te|ele|escalonada|flotante), mat de obra, equipo.
    [FamiliaMil("muelle", "puerto")]
    public sealed class Familia_Muelle : IFamiliaGeo
    {
        // Tabla de canto vivo (12 triángulos) para piezas chicas o repetidas.
        static void Liston(ConstructorGeo c, string mat, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string planta = f.S("planta", "recta"), equipo = f.S("equipo", "bolardos"), obra = f.S("obra", "madera");
            float w = f.Ancho, d = f.Fondo, y = f.F("cubierta", 1.6f);
            bool piedra = obra == "hormigon";
            string tabla = c.Mat("m1", piedra ? "hormigon" : "madera"), pilote = c.Mat("m2", piedra ? "hormigon_oscuro" : "madera_oscura"),
                   hierro = c.Mat("m3", "acero_oscuro"), acento = c.Mat("m4", equipo == "grua" ? "pintura_amarilla" : equipo == "casilla" ? "pintura_roja" : equipo == "carga" ? "pintura_verde" : equipo == "escalera" ? "lona" : "goma");

            // Cubierta rectangular (x,z centro) con sus pilotes, vigas y diagonales.
            void Tramo(float x, float z, float an, float la, float alt)
            {
                if (piedra) c.Caja(tabla, new Vector3(x, alt - 0.17f, z), new Vector3(an, 0.34f, la), 0.05f);
                else
                {
                    bool enX = an > la;
                    float largo = enX ? an : la;
                    int n = Mathf.Min(28, Mathf.RoundToInt(largo / 0.45f));
                    for (int i = 0; i < n; i++)
                    {
                        float t = -largo * 0.5f + largo * (i + 0.5f) / n;
                        Liston(c, tabla, new Vector3(x + (enX ? t : 0f), alt - 0.05f, z + (enX ? 0f : t)), enX ? new Vector3(largo / n - 0.04f, 0.1f, la) : new Vector3(an, 0.1f, largo / n - 0.04f));
                    }
                    for (int s = -1; s <= 1; s += 2)
                        Liston(c, pilote, new Vector3(x + (enX ? 0f : s * (an * 0.5f - 0.25f)), alt - 0.19f, z + (enX ? s * (la * 0.5f - 0.25f) : 0f)), enX ? new Vector3(an, 0.2f, 0.2f) : new Vector3(0.2f, 0.2f, la));
                }
                int nx = Mathf.Max(2, Mathf.RoundToInt(an / 3f) + 1), nz = Mathf.Max(2, Mathf.RoundToInt(la / 3f) + 1);
                for (int i = 0; i < nx; i++)
                    for (int k = 0; k < nz; k++)
                    {
                        if (i > 0 && i < nx - 1 && k > 0 && k < nz - 1) continue;
                        var p = new Vector3(x - an * 0.5f + 0.25f + (an - 0.5f) * i / (nx - 1), (alt - 0.1f) * 0.5f, z - la * 0.5f + 0.25f + (la - 0.5f) * k / (nz - 1));
                        c.Cilindro(pilote, p, piedra ? 0.25f : 0.17f, alt - 0.1f, default, 10);
                        using (c.Detalle())
                            if (k < nz - 1 && (i == 0 || i == nx - 1))
                                c.Tubo(pilote, new[] { new Vector3(p.x, 0.15f, p.z), new Vector3(p.x, alt - 0.3f, p.z + (la - 0.5f) / (nz - 1)) }, 0.06f, 6);
                    }
                c.ColisionCaja(new Vector3(x, alt - 0.17f, z), new Vector3(an, 0.34f, la));
            }
            void Bolardo(float x, float z, float alt)
            {
                c.Revolucion(hierro, new Vector3(x, alt - 0.02f, z), new[] { new Vector2(0.17f, 0f), new Vector2(0.11f, 0.08f), new Vector2(0.11f, 0.28f), new Vector2(0.19f, 0.36f), new Vector2(0.1f, 0.44f) }, default, 10);
            }
            void Neumatico(float x, float z, float alt) => c.Toro(equipo == "bolardos" || equipo == "barandas" || equipo == "nada" ? acento : hierro, new Vector3(x, alt - 0.48f, z), 0.3f, 0.12f, new Vector3(0f, 0f, 90f), 14, 6);
            void Baranda(Vector3 a, Vector3 b)
            {
                int n = Mathf.Max(2, Mathf.RoundToInt((b - a).magnitude / 1.6f));
                for (int i = 0; i <= n; i++) c.Cilindro(hierro, Vector3.Lerp(a, b, i / (float)n) + Vector3.up * 0.5f, 0.04f, 1f, default, 6);
                c.Tubo(hierro, new[] { a + Vector3.up, b + Vector3.up }, 0.045f, 6);
                using (c.Detalle()) c.Tubo(hierro, new[] { a + Vector3.up * 0.55f, b + Vector3.up * 0.55f }, 0.025f, 5);
            }

            float an0 = w, z1 = d * 0.5f;
            if (planta == "te")
            {
                an0 = w * 0.36f;
                Tramo(0f, -d * 0.18f, an0, d * 0.64f, y);
                Tramo(0f, d * 0.32f, w, d * 0.36f, y);
            }
            else if (planta == "ele")
            {
                an0 = w * 0.4f;
                Tramo(-w * 0.3f, -d * 0.15f, an0, d * 0.7f, y);
                Tramo(0f, d * 0.35f, w, d * 0.3f, y);
            }
            else if (planta == "escalonada")
            {
                Tramo(0f, -d * 0.25f, w, d * 0.5f, y);
                Tramo(0f, d * 0.25f, w * 0.8f, d * 0.5f, y * 0.55f);
                c.Escalera(tabla, new Vector3(0f, y * 0.55f - 0.05f, -d * 0.0f + 0.6f), w * 0.4f, y * 0.45f + 0.05f, 1.2f, 4, new Vector3(0f, 180f, 0f));
            }
            else if (planta == "flotante")
            {
                for (int i = 0; i < 4; i++)
                {
                    float z = -d * 0.5f + d * (i + 0.5f) / 4f;
                    c.Cilindro(c.Mat("m2", "pintura_azul"), new Vector3(0f, 0.34f, z), 0.34f, w * 0.96f, new Vector3(0f, 0f, 90f), 14);
                    for (int s = -1; s <= 1; s += 2) c.Toro(hierro, new Vector3(s * w * 0.3f, 0.34f, z), 0.35f, 0.025f, new Vector3(0f, 0f, 90f), 14, 5);
                }
                y = 0.78f;
                for (int i = 0; i < 18; i++) Liston(c, tabla, new Vector3(0f, y - 0.06f, -d * 0.5f + d * (i + 0.5f) / 18f), new Vector3(w, 0.11f, d / 18f - 0.04f));
                for (int s = -1; s <= 1; s += 2) Liston(c, tabla, new Vector3(s * w * 0.46f, y + 0.04f, 0f), new Vector3(0.16f, 0.1f, d));
                for (int s = -1; s <= 1; s += 2) c.Cilindro(hierro, new Vector3(s * (w * 0.5f + 0.18f), 1.1f, d * 0.28f * s), 0.14f, 2.2f, default, 10);
                for (int s = -1; s <= 1; s += 2) c.Toro(hierro, new Vector3(s * (w * 0.5f + 0.14f), y, d * 0.28f * s), 0.19f, 0.04f, default, 12, 5);
                c.ColisionCaja(new Vector3(0f, y * 0.5f, 0f), new Vector3(w, y, d));
            }
            else Tramo(0f, 0f, w, d, y);

            float bx = an0 * 0.5f - 0.3f;
            if (planta == "te" || planta == "ele") { Bolardo(-w * 0.45f, d * 0.45f, y); Bolardo(w * 0.45f, d * 0.45f, y); Neumatico(w * 0.5f + 0.1f, d * 0.35f, y); }

            if (equipo == "bolardos")
            {
                for (int i = 0; i < 3; i++) for (int s = -1; s <= 1; s += 2) Bolardo(s * (w * 0.5f - 0.3f), -d * 0.36f + d * 0.36f * i, planta == "escalonada" && i == 2 ? y * 0.55f : y);
                for (int i = 0; i < 4; i++) Neumatico(w * (planta == "escalonada" && i > 1 ? 0.4f : 0.5f) + 0.1f, -d * 0.36f + d * 0.24f * i, planta == "escalonada" && i > 1 ? y * 0.6f : y);
            }
            else if (equipo == "barandas")
            {
                float cx = planta == "ele" ? -w * 0.3f : 0f, fin = planta == "recta" || planta == "flotante" ? z1 - 0.1f : d * 0.12f;
                for (int s = -1; s <= 1; s += 2) Baranda(new Vector3(cx + s * bx, y - 0.02f, -z1 + 0.2f), new Vector3(cx + s * bx, y - 0.02f, fin));
                if (planta == "te" || planta == "ele") Baranda(new Vector3(-w * 0.48f, y - 0.02f, z1 - 0.15f), new Vector3(w * 0.48f, y - 0.02f, z1 - 0.15f));
                Neumatico(cx + an0 * 0.5f + 0.1f, -d * 0.2f, y);
            }
            else if (equipo == "grua")
            {
                string am = acento;
                var p = new Vector3(-w * 0.18f, y, planta == "te" || planta == "ele" ? d * 0.34f : d * 0.18f);
                c.Cilindro(hierro, p + Vector3.up * 0.12f, 0.55f, 0.28f, default, 14);
                c.Cilindro(am, p + Vector3.up * 1.6f, 0.2f, 3f, default, 12);
                c.Tubo(am, new[] { p + Vector3.up * 2.9f, p + new Vector3(w * 0.75f, 4.3f, 0f) }, 0.14f, 8);
                c.Tubo(hierro, new[] { p + Vector3.up * 2f, p + new Vector3(w * 0.4f, 3.6f, 0f) }, 0.07f, 6);
                c.Caja(am, p + new Vector3(-0.55f, 2.5f, 0f), new Vector3(0.8f, 0.6f, 0.6f), 0.06f);
                c.Tubo(hierro, new[] { p + new Vector3(w * 0.75f, 4.3f, 0f), p + new Vector3(w * 0.75f, 1.9f, 0f) }, 0.025f, 5);
                c.Caja(hierro, p + new Vector3(w * 0.75f, 1.6f, 0f), new Vector3(0.8f, 0.6f, 0.7f), 0.04f);
                if (planta == "recta") for (int i = 0; i < 2; i++) Bolardo(w * 0.5f - 0.3f, -d * 0.3f + d * 0.3f * i, y);
            }
            else if (equipo == "casilla")
            {
                float x = planta == "ele" ? -w * 0.3f : 0f, z = -d * 0.28f, an = an0 * 0.55f;
                string roja = acento;
                c.Caja(tabla, new Vector3(x - an0 * 0.15f, y + 1.1f, z), new Vector3(an, 2.2f, 2.2f), 0.04f);
                c.Extrusion(roja, new Vector3(x - an0 * 0.15f, y + 2.18f, z), new[] { new Vector2(-an * 0.62f, 0f), new Vector2(an * 0.62f, 0f), new Vector2(0f, 0.8f) }, 2.5f);
                Liston(c, hierro, new Vector3(x - an0 * 0.15f, y + 0.9f, z + 1.11f), new Vector3(an * 0.4f, 1.8f, 0.06f));
                c.Cilindro(hierro, new Vector3(x + an0 * 0.4f, y + 1.6f, d * 0.35f), 0.06f, 3.2f, default, 8);
                c.Esfera(roja, new Vector3(x + an0 * 0.4f, y + 3.25f, d * 0.35f), Vector3.one * 0.16f, default, 10);
                for (int i = 0; i < 3; i++) Neumatico(x + an0 * 0.5f + 0.1f, -d * 0.3f + d * 0.25f * i, y);
            }
            else if (equipo == "escalera")
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    float x = w * 0.5f + 0.12f, z = k * 0.3f - d * 0.15f;
                    c.Tubo(hierro, new[] { new Vector3(x, 0f, z), new Vector3(x, y + 0.7f, z), new Vector3(x - 0.45f, y + 0.7f, z), new Vector3(x - 0.45f, y - 0.05f, z) }, 0.04f, 6);
                }
                for (int i = 1; i <= 6; i++) c.Cilindro(hierro, new Vector3(w * 0.5f + 0.12f, i * y / 6.5f, -d * 0.15f), 0.028f, 0.6f, new Vector3(90f, 0f, 0f), 6);
                for (int i = 0; i < 3; i++) Bolardo(-w * 0.5f + 0.3f, -d * 0.36f + d * 0.36f * i, y);
                for (int i = 0; i < 3; i++) c.Toro(acento, new Vector3(-w * 0.15f, y + 0.04f + i * 0.08f, d * 0.25f), 0.45f - i * 0.04f, 0.055f, default, 16, 5);
            }
            else if (equipo == "carga")
            {
                string verde = acento;
                for (int i = 0; i < 7; i++)
                {
                    int fila = i / 3;
                    c.Caja(i % 3 == 1 ? verde : pilote, new Vector3(-w * 0.22f + (i % 3) * 0.95f, y + 0.45f + (i == 6 ? 0.9f : 0f), -d * 0.2f + fila % 2 * 1.1f), new Vector3(0.88f, 0.9f, 0.95f), 0.05f);
                }
                for (int i = 0; i < 4; i++) c.Cilindro(verde, new Vector3(-w * 0.3f + i * 0.68f, y + 0.5f, d * 0.22f), 0.31f, 1f, default, 12);
                for (int i = 0; i < 2; i++) { Bolardo(w * 0.5f - 0.3f, -d * 0.3f + d * 0.6f * i, y); Bolardo(-w * 0.5f + 0.3f, -d * 0.3f + d * 0.6f * i, y); }
            }
        }
    }
}
