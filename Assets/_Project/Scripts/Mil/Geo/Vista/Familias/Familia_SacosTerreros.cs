using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Parapeto de bolsas trabadas. E: planta (recta|curva|ele), hileras, por (bolsas por hilera), remate (nada|estacas|chapa|tronera)
    [FamiliaMil("sacos_terreros", "fortificacion")]
    public sealed class Familia_SacosTerreros : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string planta = f.S("planta", "recta"), remate = f.S("remate", "nada");
            int hileras = f.I("hileras", 3), por = f.I("por", 5);
            const float largo = 0.62f, alto = 0.21f, hondo = 0.34f;
            var azar = c.Azar(1);
            float total = por * largo * 0.96f, radio = total / 1.6f;

            // Punto y rumbo sobre la planta para una distancia s desde el extremo izquierdo.
            void En(float s, out Vector3 p, out float rumbo)
            {
                if (planta == "curva") { float a = (s - total * 0.5f) / radio; p = new Vector3(Mathf.Sin(a) * radio, 0f, Mathf.Cos(a) * radio - radio); rumbo = a * Mathf.Rad2Deg; }
                else if (planta == "ele" && s > total * 0.6f) { p = new Vector3(total * 0.1f, 0f, -(s - total * 0.6f)); rumbo = 90f; }
                else { p = new Vector3(s - total * 0.5f, 0f, 0f); rumbo = 0f; }
            }

            for (int h = 0; h < hileras; h++)
            {
                int n = h % 2 == 0 ? por : por - 1;
                for (int i = 0; i < n; i++)
                {
                    bool tronera = remate == "tronera" && h == hileras - 1 && i == n / 2;
                    if (tronera) continue;
                    En((i + 0.5f + (h % 2) * 0.5f) * largo * 0.96f, out var p, out var rumbo);
                    var tam = new Vector3(largo * azar.Azar(0.94f, 1.03f), alto, hondo * azar.Azar(0.92f, 1.05f));
                    c.Bolsa("lona", p + Vector3.up * (alto * 0.5f + h * alto * 0.9f), tam, new Vector3(0f, rumbo + azar.Azar(-4f, 4f), 0f));
                }
            }
            float tope = hileras * alto * 0.9f + alto * 0.1f;
            using (c.Detalle())
            {
                if (remate == "estacas")
                    for (int i = 0; i <= 2; i++) { En(total * (0.1f + 0.4f * i), out var p, out _); c.Tronco("madera", p + new Vector3(0f, (tope + 0.35f) * 0.5f, -hondo * 0.55f), 0.055f, 0.04f, tope + 0.35f, default, 8); }
                if (remate == "chapa")
                    {
                        En(total * 0.5f, out var p, out var r);
                        using (c.Grupo(p, new Vector3(0f, r, 0f)))
                        {
                            c.Caja("oxido", new Vector3(0f, tope + 0.19f, 0f), new Vector3(total * 0.45f, 0.4f, 0.03f), 0.008f, new Vector3(-8f, 0f, 0f));
                            // Dos estacas clavadas detrás que sostienen la chapa.
                            for (int s = -1; s <= 1; s += 2) c.Tronco("madera", new Vector3(s * total * 0.17f, (tope + 0.3f) * 0.5f, -0.07f), 0.045f, 0.035f, tope + 0.3f, default, 8);
                        }
                    }
                if (remate == "tronera")
                    {
                        // Centrada sobre el hueco: la bolsa que falta no está justo en la mitad si la hilera va trabada.
                        int h = hileras - 1, n = h % 2 == 0 ? por : por - 1;
                        En((n / 2 + 0.5f + (h % 2) * 0.5f) * largo * 0.96f, out var p, out var r);
                        using (c.Grupo(p, new Vector3(0f, r, 0f))) c.Caja("madera_oscura", new Vector3(0f, tope + 0.04f, 0f), new Vector3(largo * 1.5f, 0.09f, hondo), 0.015f);
                    }
            }
        }
    }
}
