using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Semáforos y pórticos. E: tipo (poste|brazo|largo|portico|peatonal|horizontal|cuatro|colgante|reticulado|movil)
    [FamiliaMil("semaforo", "mobiliario")]
    public sealed class Familia_Semaforo : IFamiliaGeo
    {
        string m;

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "poste");
            float w = f.Ancho, h = f.Alto;
            m = c.Mat("m1", "acero_oscuro");

            if (tipo == "poste")
            {
                Poste(c, 0f, h - 0.9f, 0.08f);
                Cabeza(c, new Vector3(0f, h - 0.5f, 0f), 0f, 3, false);
            }
            else if (tipo == "brazo")
            {
                Poste(c, 0f, h, 0.11f);
                c.Tubo(m, new[] { new Vector3(0f, h - 0.3f, 0f), new Vector3(w * 0.3f, h, 0f), new Vector3(w, h, 0f) }, 0.07f, 8);
                Cabeza(c, new Vector3(w - 0.25f, h - 0.55f, 0f), 0f, 3, false);
                c.Tubo(m, new[] { new Vector3(w - 0.25f, h, 0f), new Vector3(w - 0.25f, h - 0.1f, 0f) }, 0.04f, 6);
                Cabeza(c, new Vector3(0f, 2.8f, 0.22f), 0f, 3, false);
            }
            else if (tipo == "largo")
            {
                Poste(c, 0f, h + 1f, 0.15f);
                c.Tubo(m, new[] { new Vector3(0f, h, 0f), new Vector3(w, h, 0f) }, 0.09f, 8, 0.05f);
                c.Tubo(m, new[] { new Vector3(0f, h + 0.95f, 0f), new Vector3(w * 0.7f, h, 0f) }, 0.025f, 6);
                for (int i = 0; i < 3; i++) Cabeza(c, new Vector3(w * (0.45f + 0.25f * i), h - 0.45f, 0.08f), 0f, 3, false);
                c.Caja(m , new Vector3(w * 0.22f, h - 0.3f, 0f), new Vector3(1.2f, 0.45f, 0.05f), 0.01f);
            }
            else if (tipo == "portico" || tipo == "reticulado")
            {
                bool ret = tipo == "reticulado";
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * w * 0.5f;
                    if (!ret) Poste(c, x, h, 0.14f);
                    else for (int k = -1; k <= 1; k += 2) { Poste(c, x + k * 0.3f, h + 0.7f, 0.07f, false); for (int i = 0; i < 4; i++) c.Tubo(m, new[] { new Vector3(x - 0.3f * k, h * i / 4f + 0.2f, 0f), new Vector3(x + 0.3f * k, h * (i + 1) / 4f, 0f) }, 0.025f, 4); }
                }
                if (ret) { for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * w * 0.5f, h * 0.5f, 0f), new Vector3(0.8f, h, 0.3f)); }
                c.Tubo(m, new[] { new Vector3(-w * 0.5f, h, 0f), new Vector3(w * 0.5f, h, 0f) }, ret ? 0.06f : 0.12f, 8);
                if (ret)
                {
                    c.Tubo(m, new[] { new Vector3(-w * 0.5f, h + 0.65f, 0f), new Vector3(w * 0.5f, h + 0.65f, 0f) }, 0.06f, 8);
                    for (int i = 0; i < 8; i++) c.Tubo(m, new[] { new Vector3(-w * 0.5f + i * w / 8f, i % 2 == 0 ? h : h + 0.65f, 0f), new Vector3(-w * 0.5f + (i + 1) * w / 8f, i % 2 == 0 ? h + 0.65f : h, 0f) }, 0.025f, 4);
                    for (int s = -1; s <= 1; s += 2) c.Extrusion(m, new Vector3(s * w * 0.2f, h + 0.35f, 0.1f), new[] { new Vector2(-w * 0.14f, -0.55f), new Vector2(w * 0.14f, -0.55f), new Vector2(w * 0.14f, 0.55f), new Vector2(-w * 0.14f, 0.55f) }, 0.07f, default, 0f);
                    for (int i = -1; i <= 1; i += 2) Cabeza(c, new Vector3(i * w * 0.2f, h - 0.6f, 0f), 0f, 3, false);
                }
                else for (int i = -1; i <= 1; i++) Cabeza(c, new Vector3(i * w * 0.27f, h - 0.55f, 0f), 0f, 3, false);
            }
            else if (tipo == "peatonal")
            {
                Poste(c, 0f, h - 0.5f, 0.07f);
                Cabeza(c, new Vector3(0f, h - 0.3f, 0f), 0f, 2, false);
                c.Caja(m, new Vector3(0.12f, 1.15f, 0.02f), new Vector3(0.14f, 0.24f, 0.12f), 0.03f);
                c.Esfera("luz_ambar", new Vector3(0.12f, 1.14f, 0.085f), new Vector3(0.035f, 0.035f, 0.02f), default, 8);
            }
            else if (tipo == "horizontal")
            {
                Poste(c, -w * 0.35f, h, 0.1f);
                c.Tubo(m, new[] { new Vector3(-w * 0.35f, h - 0.2f, 0f), new Vector3(w * 0.2f, h - 0.2f, 0f) }, 0.07f, 8);
                Cabeza(c, new Vector3(w * 0.2f, h - 0.2f, 0.08f), 0f, 3, true);
                c.Tubo(m, new[] { new Vector3(-w * 0.35f, h - 1.1f, 0f), new Vector3(-w * 0.05f, h - 0.2f, 0f) }, 0.035f, 6);
            }
            else if (tipo == "cuatro")
            {
                Poste(c, 0f, h - 1.1f, 0.12f);
                for (int i = 0; i < 4; i++) { var d = G.Eje(Vector3.up, i * 90f) * Vector3.forward; Cabeza(c, d * 0.2f + Vector3.up * (h - 0.65f), i * 90f, 3, false); }
                c.Cupula(m, new Vector3(0f, h - 0.15f, 0f), 0.34f, 0.22f, default, 10);
                c.Cilindro(m, new Vector3(0f, h - 0.65f, 0f), 0.11f, 1.05f, default, 10);
            }
            else if (tipo == "colgante")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Poste(c, s * w * 0.5f, h, 0.1f);
                    c.Tubo(m, new[] { new Vector3(s * w * 0.5f, h - 0.1f, 0f), new Vector3(s * (w * 0.5f + 0.9f), 0f, 0f) }, 0.02f, 5);
                }
                c.Tubo(m, new[] { new Vector3(-w * 0.5f, h - 0.1f, 0f), new Vector3(0f, h - 0.7f, 0f), new Vector3(w * 0.5f, h - 0.1f, 0f) }, 0.025f, 6);
                c.Tubo(m, new[] { new Vector3(0f, h - 0.7f, 0f), new Vector3(0f, h - 1f, 0f) }, 0.04f, 6);
                Cabeza(c, new Vector3(0f, h - 1.45f, 0f), 0f, 3, false);
            }
            else
            {
                c.Caja(m, new Vector3(0f, 0.55f, 0f), new Vector3(w, 0.5f, 0.7f), 0.08f);
                for (int s = -1; s <= 1; s += 2)
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var p = new Vector3(s * w * 0.3f, 0.25f, k * 0.4f);
                        c.Toro(m, p, 0.18f, 0.07f, new Vector3(90f, 0f, 0f), 10, 5);
                        c.Cilindro(m, p, 0.14f, 0.12f, new Vector3(90f, 0f, 0f), 8, 0f);
                    }
                c.Tubo(m, new[] { new Vector3(w * 0.5f, 0.5f, 0f), new Vector3(w * 0.5f + 0.6f, 0.35f, 0f) }, 0.04f, 6);
                c.Cilindro(m, new Vector3(0f, (h - 0.8f) * 0.5f + 0.4f, 0f), 0.07f, h - 1.3f, default, 10);
                Cabeza(c, new Vector3(0f, h - 0.55f, 0f), 0f, 3, false);
                c.Caja(m, new Vector3(-w * 0.25f, 0.95f, 0f), new Vector3(w * 0.55f, 0.04f, 0.7f), 0.008f, new Vector3(0f, 0f, 15f));
                c.Cilindro(m, new Vector3(-w * 0.25f, 0.85f, 0f), 0.04f, 0.2f, default, 6);
            }
        }

        void Poste(ConstructorGeo c, float x, float h, float r, bool colision = true)
        {
            c.Cilindro(m, new Vector3(x, 0.07f, 0f), r * 2.3f, 0.14f, default, 8, 0f);
            c.Cilindro(m, new Vector3(x, h * 0.5f, 0f), r, h, default, 10);
            if (colision) c.ColisionCapsula(new Vector3(x, h * 0.5f, 0f), r * 1.5f, h);
        }

        void Cabeza(ConstructorGeo c, Vector3 p, float rumbo, int n, bool horizontal)
        {
            string[] luces = n == 2 ? new[] { "luz_roja", "luz_cian" } : new[] { "luz_roja", "luz_ambar", "luz_cian" };
            using (c.Grupo(p, new Vector3(0f, rumbo, 0f)))
            {
                float l = n * 0.3f + 0.08f;
                c.Caja(m, Vector3.zero, horizontal ? new Vector3(l, 0.38f, 0.26f) : new Vector3(0.38f, l, 0.26f), 0.06f);
                for (int i = 0; i < n; i++)
                {
                    float o = ((n - 1) * 0.5f - i) * 0.3f;
                    var q = horizontal ? new Vector3(-o, 0f, 0.13f) : new Vector3(0f, o, 0.13f);
                    // Con 3 colores + el herraje ya son 4 materiales.
                    c.Cilindro(luces[i], q, 0.11f, 0.05f, new Vector3(90f, 0f, 0f), 8, 0f);
                    using (c.Detalle()) c.Toro(m, q + new Vector3(0f, 0f, 0.07f), 0.125f, 0.022f, new Vector3(90f, 0f, 0f), 5, 3, 190f);
                }
            }
        }
    }
}
