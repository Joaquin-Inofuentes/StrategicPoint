using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Afloramiento de rocas. E: disposicion (bloque|pila|cresta|circulo|aguja), satelites (0..5), suelo (nada|musgo|cascajo)
    [FamiliaMil("roca_suelta", "rocas")]
    public sealed class Familia_RocaSuelta : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string disp = f.S("disposicion", "bloque"), suelo = f.S("suelo", "nada"), piedra = c.Mat("m1", "piedra");
            int sat = f.I("satelites", 2);
            float a = f.Ancho * 0.5f, h = f.Alto * 0.5f, z = f.Fondo * 0.5f;
            var azar = c.Azar(1);
            float Apoyo(float ry) => ry * 0.5f;   // altura del centro con la base achatada

            if (disp == "bloque")
            {
                c.Roca(piedra, new Vector3(0f, Apoyo(h * 1.3f), 0f), new Vector3(a, h * 1.3f, z), 1, 0.28f);
                c.Roca(piedra, new Vector3(a * 0.62f, Apoyo(h * 0.7f), z * 0.35f), new Vector3(a * 0.45f, h * 0.7f, z * 0.5f), 7, 0.3f, new Vector3(0f, 35f, 0f), 0.5f, 1);
                using (c.Detalle()) c.Roca(piedra, new Vector3(-a * 0.75f, Apoyo(h * 0.35f), -z * 0.5f), new Vector3(a * 0.28f, h * 0.35f, z * 0.3f), 8, 0.3f, default, 0.5f, 1);
            }
            else if (disp == "pila")
            {
                c.Roca(piedra, new Vector3(0f, Apoyo(h * 0.8f), 0f), new Vector3(a, h * 0.8f, z), 1, 0.22f);
                c.Roca(piedra, new Vector3(a * 0.1f, h * 0.95f, 0f), new Vector3(a * 0.65f, h * 0.55f, z * 0.65f), 2, 0.25f, new Vector3(0f, 40f, 8f), 0.8f);
                c.Roca(piedra, new Vector3(-a * 0.05f, h * 1.55f, z * 0.05f), new Vector3(a * 0.35f, h * 0.4f, z * 0.38f), 3, 0.25f, new Vector3(0f, 110f, -10f), 0.8f);
            }
            else if (disp == "cresta")
                for (int i = 0; i < 4; i++)
                {
                    float t = i / 3f, alto = h * (1.5f - Mathf.Abs(t - 0.4f) * 1.4f);
                    c.Roca(piedra, new Vector3(Mathf.Lerp(-a, a, t) * 0.75f, Apoyo(alto), azar.Azar(-0.15f, 0.15f) * z), new Vector3(a * 0.34f, alto, z * 0.6f), i + 1, 0.3f, new Vector3(0f, azar.Azar(-25f, 25f), azar.Azar(-10f, 10f)));
                }
            else if (disp == "circulo")
                for (int i = 0; i < 6; i++)
                {
                    var d = G.Eje(Vector3.up, i * 60f) * Vector3.forward;
                    float alto = h * azar.Azar(0.5f, 1f);
                    c.Roca(piedra, new Vector3(d.x * a * 0.72f, Apoyo(alto), d.z * z * 0.72f), new Vector3(a * 0.3f, alto, z * 0.3f), i + 1, 0.28f, new Vector3(0f, i * 57f, 0f), 0.5f, 1);
                }
            else
            {
                c.Roca(piedra, new Vector3(0f, h * 1.6f * 0.38f, 0f), new Vector3(a * 0.38f, h * 1.6f, z * 0.38f), 1, 0.22f, default, 0.62f, 2, 2.2f);
                c.Roca(piedra, new Vector3(a * 0.28f, h * 0.9f * 0.38f, z * 0.1f), new Vector3(a * 0.22f, h * 0.9f, z * 0.22f), 2, 0.25f, new Vector3(0f, 30f, -14f), 0.62f);
            }

            for (int i = 0; i < sat; i++)
            {
                var d = G.Eje(Vector3.up, i * (360f / Mathf.Max(1, sat)) + 30f) * Vector3.forward;
                float t = azar.Azar(0.16f, 0.3f);
                var radios = new Vector3(a * t, h * t * 1.6f, z * t);
                c.Roca(piedra, new Vector3(d.x * a * 0.98f, Apoyo(radios.y), d.z * z * 0.98f), radios, 20 + i, 0.3f, new Vector3(0f, i * 73f, 0f), 0.5f, 1);
            }
            using (c.Detalle())
            {
                if (suelo == "musgo") c.Esfera("musgo", new Vector3(0f, 0.02f, 0f), new Vector3(a * 1.05f, h * 0.16f, z * 1.05f), default, 14);
                if (suelo == "cascajo")
                    for (int i = 0; i < 9; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 40f + azar.Azar(0f, 25f)) * Vector3.forward;
                        float s = azar.Azar(0.05f, 0.11f);
                        c.Roca("piedra_oscura", new Vector3(d.x * a * 0.85f, s * 0.4f, d.z * z * 0.85f), Vector3.one * s, 40 + i, 0.25f, default, 0.5f, 0);
                    }
            }
        }
    }
}
