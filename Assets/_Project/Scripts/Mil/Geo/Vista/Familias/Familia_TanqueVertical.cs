using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Tanque de almacenamiento. E: tapa (domo|cono|plana|esfera), patas (0,3,4,6), aros, acceso (nada|escalera|pasarela|cano|torre)
    [FamiliaMil("tanque_vertical", "industrial")]
    public sealed class Familia_TanqueVertical : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tapa = f.S("tapa", "domo"), acceso = f.S("acceso", "escalera");
            int patas = f.I("patas", 0), aros = f.I("aros", 2);
            float r = f.Ancho * 0.5f, alto = f.Alto, zocalo = patas > 0 ? alto * 0.28f : 0.18f;
            string cuerpo = c.Mat("m1", "acero"), herraje = c.Mat("m2", "acero_oscuro"), pintura = c.Mat("m3", "oxido");
            float fuste = alto - zocalo;

            if (patas > 0)
                for (int i = 0; i < patas; i++)
                {
                    float a = i * 360f / patas + 45f;
                    var d = G.Eje(Vector3.up, a) * Vector3.forward;
                    c.Tubo(herraje, new[] { d * r * 1.02f, d * r * 0.8f + Vector3.up * (zocalo + 0.05f) }, 0.07f, 8);
                    var d2 = G.Eje(Vector3.up, a + 360f / patas) * Vector3.forward;
                    using (c.Detalle()) c.Tubo(herraje, new[] { d * r * 0.93f + Vector3.up * zocalo * 0.4f, d2 * r * 0.93f + Vector3.up * zocalo * 0.4f }, 0.03f, 6);
                }
            else c.Cilindro("hormigon", new Vector3(0f, zocalo * 0.5f, 0f), r * 1.08f, zocalo, default, 18);

            if (tapa == "esfera")
            {
                c.Esfera(cuerpo, new Vector3(0f, zocalo + r * 0.92f, 0f), Vector3.one * r, default, 18);
                using (c.Detalle())
                {
                    c.Toro(pintura, new Vector3(0f, zocalo + r * 0.92f, 0f), r, 0.04f, default, 22, 6);
                    c.Cilindro(herraje, new Vector3(0f, zocalo + r * 1.92f, 0f), r * 0.25f, 0.18f, default, 12);
                }
                if (acceso == "torre")
                {
                    // Torre de escalera al costado y puente hasta la boca.
                    float x = r + 0.9f, top = zocalo + r * 1.92f + 0.12f;
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = -1; k <= 1; k += 2) c.Tubo(herraje, new[] { new Vector3(x + s * 0.4f, 0f, k * 0.4f), new Vector3(x + s * 0.4f, top + 0.9f, k * 0.4f) }, 0.06f, 6);
                    c.Caja(herraje, new Vector3(x * 0.5f + 0.2f, top, 0f), new Vector3(x + 0.6f, 0.1f, 0.8f), 0.02f);
                    using (c.Detalle())
                    {
                        int tramos = 5;
                        for (int i = 0; i < tramos; i++)
                        {
                            float y0 = top * i / tramos, y1 = top * (i + 1) / tramos, s = i % 2 == 0 ? 0.4f : -0.4f;
                            c.Tubo(pintura, new[] { new Vector3(x - s, y0 + 0.05f, 0.4f), new Vector3(x + s, y1, 0.4f) }, 0.05f, 6);
                            c.Caja(herraje, new Vector3(x, y1, 0f), new Vector3(0.86f, 0.05f, 0.86f), 0.01f);
                        }
                        for (int k = -1; k <= 1; k += 2) c.Tubo(pintura, new[] { new Vector3(0f, top + 0.9f, k * 0.4f), new Vector3(x + 0.4f, top + 0.9f, k * 0.4f) }, 0.035f, 5);
                        for (int k = -1; k <= 1; k += 2) c.Tubo(herraje, new[] { new Vector3(0.3f, top, k * 0.4f), new Vector3(0.3f, top + 0.9f, k * 0.4f) }, 0.03f, 5);
                    }
                }
            }
            else
            {
                float cab = tapa == "domo" ? r * 0.45f : tapa == "cono" ? r * 0.55f : 0.08f;
                float h = fuste - cab;
                c.Cilindro(cuerpo, new Vector3(0f, zocalo + h * 0.5f, 0f), r, h, default, 20, 0.04f);
                if (tapa == "domo") c.Cupula(cuerpo, new Vector3(0f, zocalo + h - 0.02f, 0f), r * 0.98f, cab, default, 20);
                else if (tapa == "cono") c.Tronco(cuerpo, new Vector3(0f, zocalo + h + cab * 0.5f - 0.02f, 0f), r * 1.03f, r * 0.08f, cab, default, 20);
                else c.Cilindro(herraje, new Vector3(0f, zocalo + h + 0.03f, 0f), r * 1.04f, 0.1f, default, 20);
                for (int i = 0; i < aros; i++)
                    using (c.Detalle()) c.Toro(pintura, new Vector3(0f, zocalo + h * (i + 0.6f) / (aros + 0.2f), 0f), r + 0.01f, 0.035f, default, 20, 6);
                using (c.Detalle())
                {
                    if (acceso == "escalera")
                    {
                        for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { new Vector3(s * 0.2f, 0f, r + 0.11f), new Vector3(s * 0.2f, zocalo + h + 0.25f, r + 0.11f) }, 0.02f, 6);
                        int peld = Mathf.Min(14, Mathf.RoundToInt((zocalo + h) / 0.32f));
                        for (int i = 1; i <= peld; i++) c.Tubo(herraje, new[] { new Vector3(-0.2f, i * (zocalo + h) / (peld + 1), r + 0.11f), new Vector3(0.2f, i * (zocalo + h) / (peld + 1), r + 0.11f) }, 0.013f, 5);
                        c.Caja(herraje, new Vector3(0f, zocalo + h * 0.9f, r + 0.05f), new Vector3(0.44f, 0.05f, 0.14f), 0.01f);
                        c.Caja(herraje, new Vector3(0f, zocalo + h * 0.12f, r + 0.05f), new Vector3(0.44f, 0.05f, 0.14f), 0.01f);
                    }
                    else if (acceso == "pasarela")
                    {
                        float y = zocalo + h * 0.82f;
                        c.Toro(herraje, new Vector3(0f, y, 0f), r + 0.22f, 0.05f, default, 22, 6);
                        c.Toro(pintura, new Vector3(0f, y + 0.55f, 0f), r + 0.3f, 0.025f, default, 22, 5);
                        for (int i = 0; i < 6; i++)
                        {
                            var d = G.Eje(Vector3.up, i * 60f) * Vector3.forward;
                            c.Tubo(herraje, new[] { d * (r - 0.02f) + Vector3.up * y, d * (r + 0.3f) + Vector3.up * (y + 0.02f), d * (r + 0.3f) + Vector3.up * (y + 0.55f) }, 0.022f, 5);
                        }
                    }
                    else if (acceso == "cano")
                    {
                        var p = new List<Vector3> { new Vector3(0f, zocalo + h * 0.8f, r - 0.05f), new Vector3(0f, zocalo + h * 0.8f, r + 0.3f), new Vector3(0f, zocalo + h * 0.72f, r + 0.42f), new Vector3(0f, 0f, r + 0.42f) };
                        c.Tubo(pintura, p.ToArray(), 0.09f, 10);
                        c.Toro(herraje, new Vector3(0f, zocalo * 0.6f + 0.15f, r + 0.42f), 0.15f, 0.025f, default, 12, 6);
                    }
                }
            }
            c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), r, alto);
        }
    }
}
