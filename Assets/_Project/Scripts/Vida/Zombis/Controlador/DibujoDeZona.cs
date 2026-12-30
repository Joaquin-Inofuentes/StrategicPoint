using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Como se ve cada zona: borde del alcance (se ve durante el aviso) y relleno animado cuando actua.
    public static class DibujoDeZona
    {
        static Material Mat(Color c, float emision = 1f) =>
            KitDeEnemigo.Material("plaga_zona_" + ColorUtility.ToHtmlStringRGB(c) + emision.ToString("0.0"), c * 0.6f, 0.4f, 0f, c * emision);

        public static GameObject Armar(Zona z)
        {
            if (z.Aspecto == Aspecto.Nada) return null;
            var go = new GameObject("Zona_" + z.Aspecto);
            var borde = KitDeEnemigo.Nodo(go.transform, "Borde", Vector3.zero);
            var relleno = KitDeEnemigo.Nodo(go.transform, "Relleno", Vector3.zero);
            var m = Mat(z.Color);
            switch (z.Forma)
            {
                case Forma.Circulo: KitDeEnemigo.Pieza(borde, "a", MallaProcedural.Anillo(z.Radio, 0.12f, 24), m, new Vector3(0f, 0.06f, 0f)); break;
                case Forma.Anillo: KitDeEnemigo.Pieza(borde, "a", MallaProcedural.Anillo(1f, 0.08f, 28), m, new Vector3(0f, 0.15f, 0f)); break;
                case Forma.Linea:
                    for (int s = -1; s <= 1; s += 2) KitDeEnemigo.Pieza(borde, "l", MallaProcedural.Caja(new Vector3(0.08f, 0.04f, z.Radio)), m, new Vector3(s * z.Ancho * 0.5f, 0.05f, z.Radio * 0.5f));
                    break;
                case Forma.Cono:
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var q = Quaternion.Euler(0f, s * z.Angulo * 0.5f, 0f);
                        KitDeEnemigo.Pieza(borde, "c", MallaProcedural.Caja(new Vector3(0.08f, 0.04f, z.Radio)), m, q * new Vector3(0f, 0.05f, z.Radio * 0.5f), new Vector3(0f, s * z.Angulo * 0.5f, 0f));
                    }
                    break;
            }
            if (z.Aspecto != Aspecto.Onda)
            {
                int n = z.Aspecto == Aspecto.Nube ? 26 : 18;
                var malla = z.Aspecto == Aspecto.Nube ? MallaProcedural.Capsula(0.45f, 0.9f, 8, 2)
                    : z.Aspecto == Aspecto.Fuego ? MallaProcedural.TroncoDeCono(0.2f, 0.01f, 0.6f, 5)
                    : z.Aspecto == Aspecto.Bloques ? MallaProcedural.Caja(new Vector3(0.45f, 0.8f, 0.45f), 0.08f)
                    : z.Aspecto == Aspecto.Hilos ? MallaProcedural.Caja(new Vector3(0.9f, 0.02f, 0.03f))
                    : MallaProcedural.Cilindro(0.36f, 0.04f, 8);
                var pm = z.Aspecto == Aspecto.Nube ? Mat(z.Color * 0.8f, 0.25f) : m;
                for (int i = 0; i < n; i++)
                {
                    float a = i * 2.39996f, k = Mathf.Sqrt((i + 0.5f) / n);
                    Vector3 p;
                    if (z.Forma == Forma.Linea) p = new Vector3(Mathf.Sin(a) * z.Ancho * 0.35f, 0f, (i + 0.5f) / n * z.Radio);
                    else if (z.Forma == Forma.Cono) { float g = Mathf.Sin(a) * z.Angulo * 0.45f; p = Quaternion.Euler(0f, g, 0f) * new Vector3(0f, 0f, k * z.Radio * 0.95f); }
                    else p = new Vector3(Mathf.Cos(a) * k * z.Radio * 0.85f, 0f, Mathf.Sin(a) * k * z.Radio * 0.85f);
                    p.y = z.Aspecto == Aspecto.Nube ? 0.35f + (i % 4) * 0.4f : z.Aspecto == Aspecto.Fuego ? 0.3f : z.Aspecto == Aspecto.Bloques ? 0.4f : 0.04f;
                    KitDeEnemigo.Pieza(relleno, "r", malla, pm, p, new Vector3(0f, i * 47f, 0f));
                }
            }
            relleno.gameObject.SetActive(false);
            go.transform.SetPositionAndRotation(z.Pos, Quaternion.LookRotation(z.Dir));
            return go;
        }

        public static void Animar(Zona z)
        {
            if (z.Dibujo == null) return;
            var t = z.Dibujo.transform;
            t.SetPositionAndRotation(z.Pos, Quaternion.LookRotation(z.Dir));
            var borde = t.GetChild(0); var relleno = t.GetChild(1);
            if (z.Forma == Forma.Anillo) { float r = Mathf.Max(0.2f, z.Activa ? z.RadioDeOnda : z.Radio); borde.localScale = new Vector3(r, 1f, r); }
            relleno.gameObject.SetActive(z.Activa && z.Aspecto != Aspecto.Onda);
            if (!z.Activa) return;
            float s = z.Reloj;
            float crecer = Mathf.Clamp01((s - z.Demora) / 0.3f);
            for (int i = 0; i < relleno.childCount; i++)
            {
                var h = relleno.GetChild(i);
                if (z.Aspecto == Aspecto.Fuego) h.localScale = new Vector3(1f, 0.7f + 0.6f * Mathf.Abs(Mathf.Sin(s * 9f + i)), 1f) * crecer;
                else if (z.Aspecto == Aspecto.Nube) { h.localScale = Vector3.one * (crecer * (0.8f + 0.3f * Mathf.Sin(s * 2f + i))); h.localPosition += new Vector3(Mathf.Sin(s * 1.3f + i) * 0.004f, 0f, Mathf.Cos(s * 1.1f + i) * 0.004f); }
                else h.localScale = Vector3.one * crecer;
            }
        }
    }
}
