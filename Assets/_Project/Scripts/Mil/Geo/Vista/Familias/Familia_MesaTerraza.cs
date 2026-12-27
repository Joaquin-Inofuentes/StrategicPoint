using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Mobiliario de terraza. E: mesa (redonda|cuadrada|alta|larga|picnic|volcada|no), sillas, sombrilla (no|redonda|cuadrada|cerrada|lateral|pila)
    [FamiliaMil("mesa_terraza", "mobiliario")]
    public sealed class Familia_MesaTerraza : IFamiliaGeo
    {
        // Caja sin bisel (12 triángulos) para piezas delgadas.
        static void Chato(ConstructorGeo c, string mat, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        string metal, tabla, tela;
        bool simple;

        // Silla mirando a +Z (hacia la mesa); el respaldo queda en -Z.
        void Silla(ConstructorGeo c)
        {
            for (int x = -1; x <= 1; x += 2)
            {
                c.Tubo(metal, new[] { new Vector3(x * 0.2f, 0f, 0.21f), new Vector3(x * 0.19f, 0.45f, 0.19f) }, 0.018f, 4);
                c.Tubo(metal, new[] { new Vector3(x * 0.2f, 0f, -0.25f), new Vector3(x * 0.19f, 0.45f, -0.19f), new Vector3(x * 0.18f, 0.88f, -0.25f) }, 0.018f, 4);
            }
            Chato(c, tabla, new Vector3(0f, 0.46f, 0f), new Vector3(0.43f, 0.04f, 0.43f));
            Chato(c, tabla, new Vector3(0f, 0.81f, -0.24f), new Vector3(0.42f, 0.13f, 0.028f), new Vector3(-8f, 0f, 0f));
            if (!simple) Chato(c, tabla, new Vector3(0f, 0.64f, -0.215f), new Vector3(0.38f, 0.05f, 0.022f), new Vector3(-8f, 0f, 0f));
        }

        void SillaEn(ConstructorGeo c, float grados, float dist)
        {
            var d = G.Eje(Vector3.up, grados) * Vector3.forward;
            using (c.Grupo(d * dist, new Vector3(0f, grados + 180f, 0f))) Silla(c);
        }

        void PieCentral(ConstructorGeo c, float y)
        {
            c.Revolucion(metal, Vector3.zero, new[] { new Vector2(0.27f, 0f), new Vector2(0.27f, 0.025f), new Vector2(0.06f, 0.07f), new Vector2(0.035f, 0.2f), new Vector2(0.035f, y - 0.06f), new Vector2(0.14f, y), new Vector2(0f, y) }, default, 10);
        }

        void Sombrilla(ConstructorGeo c, float radio, float alto, int gajos, Vector3 pos)
        {
            using (c.Grupo(pos))
            {
                c.Cilindro(metal, new Vector3(0f, alto * 0.5f, 0f), 0.028f, alto, default, 8);
                c.Revolucion(tela, new Vector3(0f, alto - 0.45f, 0f), new[] { new Vector2(radio, 0f), new Vector2(radio * 0.62f, 0.27f), new Vector2(0.04f, 0.46f), new Vector2(0.01f, 0.47f), new Vector2(0.03f, 0.43f), new Vector2(radio * 0.6f, 0.23f), new Vector2(radio - 0.02f, -0.02f) }, new Vector3(0f, 180f / gajos, 0f), gajos);
                c.Esfera(metal, new Vector3(0f, alto + 0.05f, 0f), Vector3.one * 0.045f, default, 8);
                using (c.Detalle())
                    for (int i = 0; i < gajos; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 360f / gajos + 180f / gajos) * Vector3.forward;
                        c.Tubo(metal, new[] { Vector3.up * (alto - 0.75f), d * radio * 0.6f + Vector3.up * (alto - 0.22f) }, 0.009f, 3);
                    }
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string mesa = f.S("mesa", "redonda"), som = f.S("sombrilla", "no");
            int sillas = f.I("sillas", 2);
            simple = sillas > 2 || som == "pila";
            metal = c.Mat("m1", "acero_oscuro"); tabla = c.Mat("m2", "madera"); tela = c.Mat("m3", "pintura_roja");

            if (mesa == "redonda")
            {
                PieCentral(c, 0.73f);
                c.Cilindro(tabla, new Vector3(0f, 0.745f, 0f), 0.42f, 0.035f, default, 16, 0.01f);
                for (int i = 0; i < sillas; i++) SillaEn(c, i * 360f / sillas + 90f, 0.68f);
            }
            else if (mesa == "cuadrada")
            {
                PieCentral(c, 0.73f);
                c.Caja(tabla, new Vector3(0f, 0.745f, 0f), new Vector3(0.8f, 0.04f, 0.8f), 0.015f);
                for (int i = 0; i < sillas; i++) SillaEn(c, i * (sillas == 2 ? 180f : 90f), 0.66f);
            }
            else if (mesa == "alta")
            {
                PieCentral(c, 1.08f);
                c.Cilindro(tabla, new Vector3(0f, 1.1f, 0f), 0.34f, 0.04f, default, 18, 0.01f);
                using (c.Detalle()) c.Toro(metal, new Vector3(0f, 0.3f, 0f), 0.2f, 0.018f, default, 16, 6);
                for (int i = 0; i < sillas; i++)
                {
                    var d = G.Eje(Vector3.up, i * 360f / sillas + 60f) * Vector3.forward * 0.62f;
                    using (c.Grupo(d))
                    {
                        for (int k = 0; k < 4; k++)
                        {
                            var e = G.Eje(Vector3.up, k * 90f + 45f) * Vector3.forward;
                            c.Tubo(metal, new[] { e * 0.2f, e * 0.11f + Vector3.up * 0.76f }, 0.016f, 4);
                        }
                        c.Toro(metal, new Vector3(0f, 0.25f, 0f), 0.17f, 0.012f, default, 8, 4);
                        c.Cilindro(tela, new Vector3(0f, 0.775f, 0f), 0.17f, 0.06f, default, 10, 0.015f);
                    }
                }
            }
            else if (mesa == "larga")
            {
                for (int x = -1; x <= 1; x += 2)
                    for (int z = -1; z <= 1; z += 2) c.Caja(metal, new Vector3(x * 0.98f, 0.37f, z * 0.32f), new Vector3(0.06f, 0.74f, 0.06f), 0.01f);
                c.Caja(tabla, new Vector3(0f, 0.75f, 0f), new Vector3(2.2f, 0.05f, 0.82f), 0.015f);
                using (c.Detalle()) c.Caja(tela, new Vector3(0f, 0.779f, 0f), new Vector3(2.3f, 0.01f, 0.4f), 0.003f);
                int porLado = sillas / 2;
                for (int i = 0; i < porLado; i++)
                    for (int s = -1; s <= 1; s += 2)
                        using (c.Grupo(new Vector3((i - (porLado - 1) * 0.5f) * 0.68f, 0f, s * 0.62f), new Vector3(0f, s > 0 ? 180f : 0f, 0f))) Silla(c);
            }
            else if (mesa == "picnic")
            {
                for (int i = 0; i < 4; i++) c.Caja(tabla, new Vector3(0f, 0.75f, -0.3f + i * 0.2f), new Vector3(1.8f, 0.045f, 0.18f), 0.012f);
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int i = 0; i < 2; i++) c.Caja(tabla, new Vector3(0f, 0.45f, s * (0.62f + i * 0.14f)), new Vector3(1.8f, 0.04f, 0.13f), 0.012f);
                    float x = s * 0.68f;
                    for (int z = -1; z <= 1; z += 2) c.Tubo(metal, new[] { new Vector3(x, 0f, z * 0.56f), new Vector3(x, 0.74f, z * 0.24f) }, 0.035f, 8);
                    c.Caja(metal, new Vector3(x, 0.41f, 0f), new Vector3(0.07f, 0.05f, 1.62f), 0.01f);
                    c.Caja(metal, new Vector3(x, 0.71f, 0f), new Vector3(0.07f, 0.05f, 0.72f), 0.01f);
                }
            }
            else if (mesa == "volcada")
            {
                c.Cilindro(tabla, new Vector3(0f, 0.42f, 0f), 0.42f, 0.04f, new Vector3(90f, 0f, 0f), 20, 0.01f);
                using (c.Grupo(new Vector3(0f, 0.42f, -0.02f), new Vector3(-90f, 0f, 0f))) PieCentral(c, 0.73f);
                for (int i = 0; i < sillas; i++)
                    using (c.Grupo(new Vector3((i == 0 ? -1f : 1f) * 0.9f, 0.22f, 0.15f * i), new Vector3(0f, 25f + i * 70f, 0f)))
                    using (c.Grupo(new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 90f))) using (c.Grupo(new Vector3(0f, -0.42f, 0f))) Silla(c);
            }

            if (som == "redonda") Sombrilla(c, f.F("radio", 1.2f), 2.45f, 8, Vector3.zero);
            else if (som == "cuadrada") Sombrilla(c, f.F("radio", 1.3f), 2.5f, 4, Vector3.zero);
            else if (som == "cerrada")
            {
                using (c.Grupo(new Vector3(0f, 0f, mesa == "no" ? 0f : 0f)))
                {
                    c.Cilindro(metal, new Vector3(0f, 1.2f, 0f), 0.028f, 2.4f, default, 8);
                    c.Revolucion(tela, new Vector3(0f, 1.15f, 0f), new[] { new Vector2(0.04f, 0f), new Vector2(0.17f, 0.2f), new Vector2(0.11f, 0.55f), new Vector2(0.14f, 0.75f), new Vector2(0.02f, 1.3f) }, default, 9);
                    using (c.Detalle()) c.Toro(metal, new Vector3(0f, 1.7f, 0f), 0.115f, 0.014f, default, 12, 5);
                    c.Esfera(metal, new Vector3(0f, 2.46f, 0f), Vector3.one * 0.045f, default, 8);
                    c.Cilindro("hormigon", new Vector3(0f, 0.06f, 0f), 0.3f, 0.12f, default, 14, 0.03f);
                }
            }
            else if (som == "lateral")
            {
                float x = -1.35f;
                c.Caja("hormigon", new Vector3(x, 0.07f, 0f), new Vector3(0.6f, 0.14f, 0.6f), 0.04f);
                c.Tubo(metal, new[] { new Vector3(x, 0.1f, 0f), new Vector3(x, 2.2f, 0f), new Vector3(x + 0.35f, 2.7f, 0f), new Vector3(0.1f, 2.75f, 0f), new Vector3(0.1f, 2.6f, 0f) }, 0.04f, 8);
                c.Revolucion(tela, new Vector3(0.1f, 2.25f, 0f), new[] { new Vector2(1.25f, 0f), new Vector2(0.06f, 0.4f), new Vector2(0.01f, 0.4f), new Vector2(0.04f, 0.36f), new Vector2(1.23f, -0.02f) }, new Vector3(0f, 45f, 0f), 4);
                c.Tubo(metal, new[] { new Vector3(x, 1.5f, 0f), new Vector3(x + 0.55f, 2.65f, 0f) }, 0.02f, 6);
            }
            else if (som == "pila")
            {
                int n = f.I("pila", 6);
                for (int i = 0; i < n; i++)
                    using (c.Grupo(new Vector3(0f, i * 0.12f, i * 0.035f)))
                    {
                        if (i == 0) Silla(c);
                        else using (c.Detalle()) Silla(c);
                    }
            }

            if (som == "pila") c.ColisionCaja(new Vector3(0f, f.Alto * 0.5f, 0f), new Vector3(0.5f, f.Alto, 0.6f));
            else
            {
                if (mesa == "picnic" || mesa == "larga") c.ColisionCaja(new Vector3(0f, 0.4f, 0f), new Vector3(mesa == "larga" ? 2.2f : 1.8f, 0.8f, 1.5f));
                else if (mesa == "volcada") c.ColisionCaja(new Vector3(0f, 0.42f, 0f), new Vector3(0.84f, 0.84f, 0.2f));
                else if (mesa != "no") c.ColisionCaja(new Vector3(0f, (mesa == "alta" ? 1.12f : 0.77f) * 0.5f, 0f), new Vector3(0.8f, mesa == "alta" ? 1.12f : 0.77f, 0.8f));
                if (som != "no") c.ColisionCapsula(new Vector3(som == "lateral" ? -1.35f : 0f, 1.25f, 0f), 0.08f, 2.5f);
                else if (mesa == "no") c.ColisionCaja(new Vector3(0f, 0.4f, 0f), new Vector3(1f, 0.8f, 1f));
            }
        }
    }
}
