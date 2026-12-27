using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Dientes de dragón y bloques antitanque. E: modelo, filas, columnas, losa.
    [FamiliaMil("diente_dragon", "fortificacion")]
    public sealed class Familia_DienteDragon : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string modelo = f.S("modelo", "piramide");
            int filas = f.I("filas", 1), cols = f.I("columnas", 1);
            float t = f.F("tam", 1f), crece = f.F("crece", 0f);
            var azar = c.Azar(9);
            const float R2 = 1.41421356f;

            // Tronco de pirámide de lados 'b' (base) y 'tp' (tope).
            void Piramide(Vector3 p, float b, float tp, float alto, Vector3 giro = default)
            {
                using (c.Grupo(p, giro))
                    c.Tronco("hormigon", new Vector3(0f, alto * 0.5f, 0f), b * R2 * 0.5f, tp * R2 * 0.5f, alto, new Vector3(0f, 45f, 0f), 4, 0.03f);
            }
            void Argolla(Vector3 p, float r)
            {
                using (c.Detalle()) c.Toro("oxido", p, r, r * 0.22f, new Vector3(90f, azar.Azar(0f, 180f), 0f), 9, 4, 360f);
            }
            void Desconchado(Vector3 p, float r, int k)
            {
                using (c.Detalle()) c.Roca("hormigon_oscuro", p + Vector3.up * r * 0.3f, new Vector3(r, r * 0.7f, r), k, 0.35f, default, 0.4f, 1);
            }

            float paso = t * f.F("paso", 1.35f);
            float ancho = cols * paso, fondo = filas * paso;
            float piso = 0f;
            if (f.B("losa"))
            {
                c.Caja("hormigon_oscuro", new Vector3(0f, 0.09f, 0f), new Vector3(ancho + 0.25f, 0.18f, fondo + 0.25f), 0.04f);
                piso = 0.16f;
                c.ColisionCaja(new Vector3(0f, 0.09f, 0f), new Vector3(ancho + 0.25f, 0.18f, fondo + 0.25f));
            }

            if (modelo == "roto")
            {
                Piramide(new Vector3(-t, 0f, 0f), t, t * 0.3f, t * 1.15f);
                Piramide(new Vector3(t * 0.15f, 0f, 0.1f * t), t, t * 0.62f, t * 0.55f);
                Piramide(new Vector3(t * 1.35f, t * 0.39f, -0.1f * t), t * 0.85f, t * 0.3f, t, new Vector3(0f, 25f, 68f));
                using (c.Detalle())
                    for (int i = 0; i < 4; i++)
                    {
                        var q = new Vector3(t * 0.15f + (i % 2 - 0.5f) * t * 0.35f, t * 0.5f, 0.1f * t + (i / 2 - 0.5f) * t * 0.35f);
                        c.Tubo("oxido", new[] { q, q + Vector3.up * t * 0.22f, q + new Vector3(azar.Azar(-0.2f, 0.2f), t * 0.38f, azar.Azar(-0.2f, 0.2f)) }, 0.02f, 6);
                    }
                for (int i = 0; i < 7; i++) Desconchado(new Vector3(azar.Azar(-0.6f, 1.2f) * t, 0f, (i % 2 * 2 - 1) * azar.Azar(0.35f, 0.9f) * t), t * azar.Azar(0.08f, 0.2f), i);
                c.ColisionCaja(new Vector3(-t, t * 0.55f, 0f), new Vector3(t * 0.8f, t * 1.1f, t * 0.8f));
                c.ColisionCaja(new Vector3(t * 0.15f, t * 0.27f, 0f), new Vector3(t * 0.9f, t * 0.55f, t * 0.9f));
                c.ColisionCaja(new Vector3(t * 1.1f, t * 0.4f, 0f), new Vector3(t, t * 0.7f, t * 0.8f));
                return;
            }

            int k = 0;
            for (int z = 0; z < filas; z++)
                for (int x = 0; x < cols; x++)
                {
                    bool tresbolillo = f.B("tresbolillo");
                    var p = new Vector3((x - (cols - 1) * 0.5f) * paso + (tresbolillo ? (z % 2 - 0.5f) * paso * 0.5f : 0f), piso, (z - (filas - 1) * 0.5f) * paso);
                    float e = t * (1f + z * crece);
                    float alto = e;
                    k++;
                    if (modelo == "piramide")
                    {
                        alto = e * f.F("esbelto", 1.15f);
                        Piramide(p, e, e * 0.28f, alto);
                        c.Caja("hormigon", p + Vector3.up * 0.07f, new Vector3(e * 1.14f, 0.14f, e * 1.14f), 0.04f);
                        Argolla(p + Vector3.up * alto, e * 0.09f);
                        if (cols * filas == 1)
                        {
                            Desconchado(p + new Vector3(-e * 0.6f, 0f, e * 0.15f), e * 0.13f, k + 20);
                            Desconchado(p + new Vector3(e * 0.55f, 0f, -e * 0.4f), e * 0.07f, k + 40);
                        }
                        Desconchado(p + new Vector3(e * azar.Azar(-0.5f, 0.5f), 0f, e * 0.6f), e * 0.09f, k);
                        if (f.B("puas"))
                            using (c.Detalle()) c.Tubo("oxido", new[] { p + Vector3.up * (alto - 0.05f), p + new Vector3(0f, alto + e * 0.55f, e * 0.2f) }, 0.045f, 8, 0.02f);
                    }
                    else if (modelo == "bloque")
                    {
                        float giro = azar.Azar(-9f, 9f);
                        using (c.Grupo(p, new Vector3(0f, giro, 0f)))
                        {
                            c.Caja("hormigon", new Vector3(0f, e * 0.44f, 0f), new Vector3(e, e * 0.88f, e), 0.07f);
                            using (c.Detalle()) c.Caja("hormigon_oscuro", new Vector3(0f, e * 0.6f, 0f), new Vector3(e * 1.015f, e * 0.05f, e * 1.015f), 0.008f);
                            using (c.Detalle())
                                for (int s = -1; s <= 1; s += 2) c.Toro("oxido", new Vector3(s * e * 0.24f, e * 0.88f, 0f), e * 0.09f, 0.02f, new Vector3(90f, 0f, 0f), 9, 4);
                        }
                        alto = e * 0.88f;
                    }
                    else if (modelo == "bolardo")
                    {
                        alto = e * 1.05f;
                        c.Revolucion("hormigon", p, new[] { new Vector2(e * 0.46f, 0f), new Vector2(e * 0.46f, e * 0.1f), new Vector2(e * 0.36f, e * 0.16f), new Vector2(e * 0.27f, e * 0.75f), new Vector2(e * 0.33f, e * 0.82f), new Vector2(e * 0.28f, e * 0.96f), new Vector2(e * 0.15f, e * 1.04f), new Vector2(0f, e * 1.06f) }, default, 10);
                        using (c.Detalle()) c.Toro("pintura_amarilla", p + Vector3.up * e * 0.6f, e * 0.295f, 0.022f, default, 12, 4);
                    }
                    else if (modelo == "cuna")
                    {
                        alto = e * 0.95f;
                        var perfil = new[] { new Vector2(-e * 0.7f, 0f), new Vector2(e * 0.7f, 0f), new Vector2(e * 0.7f, e * 0.2f), new Vector2(e * 0.45f, alto), new Vector2(e * 0.15f, alto) };
                        c.Extrusion("hormigon", p, perfil, e * 0.55f, new Vector3(0f, 90f, 0f), 0.05f);
                        Argolla(p + new Vector3(0f, alto, -e * 0.3f), e * 0.09f);
                        using (c.Detalle()) c.Caja("hormigon_oscuro", p + new Vector3(0f, e * 0.08f, 0f), new Vector3(e * 0.62f, e * 0.16f, e * 1.48f), 0.03f);
                    }
                    else   // tetrapodo
                    {
                        float brazo = e * 0.72f, cy = brazo * 0.34f + e * 0.12f;
                        var centro = p + Vector3.up * cy;
                        float rumbo = azar.Azar(0f, 120f);
                        for (int i = 0; i < 4; i++)
                        {
                            var d = i == 3 ? Vector3.up : G.Eje(Vector3.up, rumbo + i * 120f) * new Vector3(0f, -0.334f, 0.943f);
                            c.Tubo("hormigon", new[] { centro, centro + d * brazo }, e * 0.24f, 9, e * 0.13f);
                            if (lod == 0) using (c.Detalle()) c.Esfera("hormigon", centro + d * brazo, Vector3.one * e * 0.13f, default, 9);
                        }
                        c.Esfera("hormigon", centro, Vector3.one * e * 0.25f, default, 10);
                        Desconchado(p + new Vector3(e * 0.55f, -piso * 0f, e * 0.2f), e * 0.09f, k);
                        alto = cy + brazo;
                    }
                    // Tres colisiones como máximo: una por fila.
                    if (x == 0 && z < (f.B("losa") ? 2 : 3))
                        c.ColisionCaja(new Vector3(0f, piso + alto * 0.45f, p.z), new Vector3(ancho - paso + e, alto * 0.9f, e * 0.9f));
                }
        }
    }
}
