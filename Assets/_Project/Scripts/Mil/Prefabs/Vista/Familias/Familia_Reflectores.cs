using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Reflectores y torres de luz. E: soporte(base|tripode|pared|remolque|atalaya|bloque|globo|portico|cureña), cabezal(tambor|rect|campana|globo), lamparas.
    // Apagado: lente de vidrio (grupo Oculta). Encendido: lente y halo (grupo Muestra).
    [FamiliaMil("reflectores", "mecanismos")]
    public sealed class Familia_Reflectores : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            switch (f.Texto("soporte", "base"))
            {
                case "tripode": Tripode(c); break;
                case "pared": Pared(c); break;
                case "remolque": Remolque(c); break;
                case "atalaya": Atalaya(c); break;
                case "bloque": Bloque(c); break;
                case "globo": Globo(c); break;
                case "portico": Portico(c, f.Entero("lamparas", 5)); break;
                case "cureña": Curena(c); break;
                default: Base(c); break;
            }
        }

        // Lentes: un grupo apagado y uno encendido por cada padre.
        (Grupo off, Grupo on) Lentes(ConstructorDePieza c, string n, Grupo padre = null)
        {
            var p = padre != null ? padre.Pivote : Vector3.zero;
            return (c.NuevoGrupo("Apagado" + n, p, Mov.Oculta, padre: padre), c.NuevoGrupo("Encendido" + n, p, Mov.Muestra, padre: padre));
        }

        // Proyector redondo que mira hacia 'dir'.
        void Tambor(ConstructorDePieza c, (Grupo off, Grupo on) l, Vector3 p, Vector3 dir, float r, int lados = 12)
        {
            dir = dir.normalized;
            c.Revolucion(Mat.Acento, p, dir, lados, new Vector2(0f, -r * 0.9f), new Vector2(r * 0.6f, -r * 0.75f), new Vector2(r, -r * 0.2f), new Vector2(r, r * 0.6f), new Vector2(r * 1.12f, r * 0.6f), new Vector2(r * 1.12f, r * 0.8f), new Vector2(r * 0.9f, r * 0.8f), new Vector2(r * 0.9f, r * 0.62f), new Vector2(0f, r * 0.62f));
            c.En(l.off, () => c.Revolucion(Mat.Vidrio, p, dir, lados, new Vector2(r * 0.88f, r * 0.64f), new Vector2(0f, r * 0.74f)));
            c.En(l.on, () => c.Revolucion(Mat.LuzAmbar, p, dir, lados, new Vector2(r * 0.9f, r * 0.65f), new Vector2(r * 0.6f, r * 0.85f), new Vector2(0f, r * 0.9f)));
        }

        // Proyector rectangular que mira hacia +Z inclinado 'inc' grados hacia abajo.
        void Rect(ConstructorDePieza c, (Grupo off, Grupo on) l, Vector3 p, float an, float al, float inc)
        {
            var g = V(inc, 0f, 0f); var q = Quaternion.Euler(g);
            c.Caja(Mat.Acento, p, V(an, al, al * 0.45f), al * 0.1f, g);
            c.Caja(Mat.MetalOscuro, p + q * V(0f, 0f, -al * 0.3f), V(an * 0.7f, al * 0.6f, al * 0.2f), al * 0.05f, g);
            c.Caja(Mat.MetalOscuro, p + q * V(0f, al * 0.52f, al * 0.22f), V(an * 1.04f, al * 0.08f, al * 0.35f), 0f, g);
            c.En(l.off, () => c.Caja(Mat.Vidrio, p + q * V(0f, -al * 0.03f, al * 0.235f), V(an * 0.82f, al * 0.72f, 0.02f), 0f, g));
            c.En(l.on, () => c.Caja(Mat.LuzAmbar, p + q * V(0f, -al * 0.03f, al * 0.245f), V(an * 0.86f, al * 0.76f, 0.025f), 0.008f, g));
        }

        void Base(ConstructorDePieza c)
        {
            c.Cilindro(Mat.Hormigon, V(0f, 0.08f, 0f), 0.65f, 0.16f, Eje.Y, 14);
            c.Cilindro(Mat.MetalOscuro, V(0f, 0.3f, 0f), 0.3f, 0.3f, Eje.Y, 12);
            var giro = c.NuevoGrupo("Giro", V(0f, 0.45f, 0f), Mov.Rota, Vector3.up, 70f);
            var l = Lentes(c, "", giro);
            c.En(giro, () =>
            {
                c.Cilindro(Mat.Gris, V(0f, 0.5f, 0f), 0.34f, 0.12f, Eje.Y, 12);
                c.Simetrico(s => c.Caja(Mat.Gris, V(s * 0.59f, 0.86f, 0f), V(0.09f, 0.7f, 0.18f), 0.03f));
                c.Caja(Mat.Gris, V(0f, 0.55f, 0f), V(1.25f, 0.1f, 0.24f), 0.03f);
                c.Cilindro(Mat.MetalOscuro, V(0f, 1.15f, 0f), 0.07f, 1.34f, Eje.X, 8);
                Tambor(c, l, V(0f, 1.15f, 0f), V(0f, 0.25f, 1f), 0.5f, 16);
                for (int i = -1; i <= 1; i++) c.Caja(Mat.MetalOscuro, V(0f, 1.66f - Mathf.Abs(i) * 0.03f, -0.22f + i * 0.14f), V(0.3f, 0.07f, 0.07f), 0.015f);
                c.Barra(Mat.Rojo, V(0.66f, 1.15f, 0f), V(0.78f, 0.95f, -0.25f), 0.03f, 6);
            });
        }

        void Tripode(ConstructorDePieza c)
        {
            c.Repetir(3, i => { float g = i * 2.0944f; var d = V(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.MetalOscuro, d * 0.6f + V(0f, 0.03f, 0f), V(0f, 0.7f, 0f), 0.03f, 6); c.Barra(Mat.MetalOscuro, d * 0.33f + V(0f, 0.33f, 0f), V(0f, 0.33f, 0f), 0.014f, 5); c.Cilindro(Mat.Goma, d * 0.6f + V(0f, 0.03f, 0f), 0.055f, 0.06f, Eje.Y, 8); });
            c.Cilindro(Mat.Acero, V(0f, 1.15f, 0f), 0.035f, 1.0f, Eje.Y, 8);
            c.Cilindro(Mat.Negro, V(0f, 1.0f, 0f), 0.055f, 0.1f, Eje.Y, 8);
            c.Barra(Mat.MetalOscuro, V(-0.42f, 1.65f, 0f), V(0.42f, 1.65f, 0f), 0.035f, 6);
            var l = Lentes(c, "");
            c.Simetrico(s => { Rect(c, l, V(s * 0.34f, 1.88f, 0.03f), 0.5f, 0.36f, 12f); c.Barra(Mat.MetalOscuro, V(s * 0.34f, 1.65f, 0f), V(s * 0.34f, 1.75f, 0f), 0.025f, 6); });
            c.Cable(Mat.Naranja, 0.014f, 5, V(0f, 1.62f, -0.05f), V(0.05f, 0.9f, -0.12f), V(0.1f, 0.03f, -0.35f), V(0.5f, 0.03f, -0.55f));
        }

        void Pared(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 1.2f, -0.12f), V(0.9f, 2.4f, 0.2f), 0.03f);
            c.Caja(Mat.MetalOscuro, V(0f, 1.95f, 0f), V(0.24f, 0.34f, 0.05f), 0.01f);
            c.Barra(Mat.MetalOscuro, V(0f, 2.0f, 0f), V(0f, 2.2f, 0.45f), 0.035f, 6);
            c.Barra(Mat.MetalOscuro, V(0f, 1.82f, 0f), V(0f, 2.15f, 0.38f), 0.025f, 6);
            var l = Lentes(c, "");
            var p = V(0f, 2.08f, 0.55f);
            c.Revolucion(Mat.Acento, p, Eje.Y, 12, new Vector2(0.34f, -0.14f), new Vector2(0.24f, 0.08f), new Vector2(0.1f, 0.18f), new Vector2(0f, 0.22f));
            c.Anillo(Mat.MetalOscuro, p + V(0f, -0.14f, 0f), 0.34f, 0.035f, Eje.Y, 12, 4);
            c.En(l.off, () => c.Cupula(Mat.Vidrio, p + V(0f, -0.15f, 0f), 0.16f, -0.13f, 10, 3));
            c.En(l.on, () => c.Esfera(Mat.LuzAmbar, p + V(0f, -0.17f, 0f), 0.18f, 10, 6));
            c.Caja(Mat.Gris, V(-0.24f, 1.15f, 0.02f), V(0.22f, 0.3f, 0.1f), 0.02f);
            var p2 = V(-0.24f, 1.15f, 0.09f);
            var llave = c.NuevoGrupo("Llave", p2, Mov.Rota, Vector3.forward, 90f);
            c.En(llave, () => c.Caja(Mat.Rojo, p2 + V(0f, 0.04f, 0f), V(0.04f, 0.13f, 0.035f), 0.008f));
            c.Cable(Mat.Negro, 0.016f, 5, V(-0.24f, 1.3f, 0.02f), V(-0.24f, 1.82f, 0.02f), V(-0.05f, 1.92f, 0.02f));
        }

        void Remolque(ConstructorDePieza c)
        {
            c.Caja(Mat.Acento, V(0f, 0.75f, -0.1f), V(1.05f, 0.7f, 1.6f), 0.12f);
            for (int i = 0; i < 4; i++) c.Caja(Mat.Negro, V(0.53f, 0.6f + i * 0.11f, -0.35f), V(0.02f, 0.045f, 0.6f));
            c.Simetrico(s => c.Rueda(s < 0 ? "RuedaI" : "RuedaD", V(s * 0.66f, 0.32f, -0.2f), 0.32f, 0.2f, Mat.Goma, Mat.Acero, 10));
            c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.4f, 0.45f, 0.65f), V(0f, 0.45f, 1.45f), 0.045f, 6));
            c.Simetrico(s => { c.Barra(Mat.MetalOscuro, V(s * 0.4f, 0.45f, -0.75f), V(s * 1.0f, 0.04f, -1.05f), 0.04f, 6); c.Cilindro(Mat.Amarillo, V(s * 1.0f, 0.04f, -1.05f), 0.1f, 0.06f, Eje.Y, 8); });
            c.Barra(Mat.Metal, V(0f, 0f, 1.25f), V(0f, 0.45f, 1.25f), 0.04f, 6);
            c.Cilindro(Mat.Gris, V(0f, 2.0f, 0.4f), 0.09f, 1.9f, Eje.Y, 10);
            var mastil = c.NuevoGrupo("Mastil", V(0f, 2.9f, 0.4f), Mov.Desliza, Vector3.up, 1.2f);
            var l = Lentes(c, "", mastil);
            c.En(mastil, () =>
            {
                c.Cilindro(Mat.Acero, V(0f, 2.55f, 0.4f), 0.06f, 2.1f, Eje.Y, 8);
                c.Barra(Mat.MetalOscuro, V(-0.75f, 3.6f, 0.4f), V(0.75f, 3.6f, 0.4f), 0.05f, 6);
                c.Barra(Mat.MetalOscuro, V(-0.45f, 3.25f, 0.4f), V(0.45f, 3.25f, 0.4f), 0.04f, 6);
                c.Simetrico(s => { Rect(c, l, V(s * 0.52f, 3.8f, 0.46f), 0.48f, 0.34f, 18f); Rect(c, l, V(s * 0.34f, 3.12f, 0.46f), 0.44f, 0.3f, 24f); });
            });
        }

        void Atalaya(ConstructorDePieza c)
        {
            float h = 3.6f;
            Vector3 P(int i, float t) { float r = Mathf.Lerp(0.95f, 0.55f, t); return V((i == 0 || i == 3 ? -1 : 1) * r, h * t, (i < 2 ? -1 : 1) * r); }
            for (int i = 0; i < 4; i++)
            {
                c.Barra(Mat.Madera, P(i, 0f), P(i, 1f), 0.07f, 4);
                c.Barra(Mat.MaderaOscura, P(i, 0.05f), P((i + 1) % 4, 0.5f), 0.035f, 4);
                c.Barra(Mat.MaderaOscura, P(i, 0.5f), P((i + 1) % 4, 0.95f), 0.035f, 4);
            }
            c.Caja(Mat.MaderaOscura, V(0f, h + 0.06f, 0f), V(1.7f, 0.12f, 1.7f), 0.02f);
            for (int i = 0; i < 4; i++)
            {
                var q = Quaternion.Euler(0f, i * 90f, 0f);
                c.Barra(Mat.Madera, q * V(-0.8f, h + 0.1f, 0.8f), q * V(-0.8f, h + 0.75f, 0.8f), 0.04f, 4);
                if (i != 0) c.Barra(Mat.Madera, q * V(-0.8f, h + 0.7f, 0.8f), q * V(0.8f, h + 0.7f, 0.8f), 0.04f, 4);
            }
            c.Simetrico(s => c.Barra(Mat.Metal, V(s * 0.2f, 0f, -1.3f), V(s * 0.2f, h + 0.1f, -0.82f), 0.03f, 5));
            for (int i = 1; i < 9; i++) c.Barra(Mat.Metal, V(-0.2f, i * 0.4f, -1.3f + i * 0.052f), V(0.2f, i * 0.4f, -1.3f + i * 0.052f), 0.018f, 5);
            var giro = c.NuevoGrupo("Giro", V(0f, h + 0.1f, 0.5f), Mov.Rota, Vector3.up, 60f);
            var l = Lentes(c, "", giro);
            c.En(giro, () => { c.Cilindro(Mat.MetalOscuro, V(0f, h + 0.55f, 0.55f), 0.07f, 0.9f, Eje.Y, 8); Tambor(c, l, V(0f, h + 1.25f, 0.6f), V(0f, -0.25f, 1f), 0.36f); });
        }

        void Bloque(ConstructorDePieza c)
        {
            c.Caja(Mat.Acento, V(0f, 0.18f, 0f), V(0.6f, 0.28f, 0.4f), 0.05f);
            c.Simetrico(s => c.Caja(Mat.Goma, V(s * 0.24f, 0.025f, 0f), V(0.1f, 0.05f, 0.46f), 0.012f));
            c.Caja(Mat.LuzVerde, V(-0.16f, 0.2f, 0.205f), V(0.05f, 0.04f, 0.012f));
            c.Cilindro(Mat.Rojo, V(0.14f, 0.19f, 0.21f), 0.05f, 0.03f, Eje.Z, 8);
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 0.36f, 0.47f, 0f), V(0.05f, 0.4f, 0.09f), 0.012f));
            c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.28f, 0.22f, 0f), V(s * 0.36f, 0.32f, 0f), 0.03f, 6));
            var l = Lentes(c, "");
            Rect(c, l, V(0f, 0.58f, 0.02f), 0.66f, 0.46f, -12f);
            c.Cable(Mat.Negro, 0.025f, 6, V(-0.36f, 0.66f, 0f), V(-0.3f, 0.95f, -0.04f), V(0.3f, 0.95f, -0.04f), V(0.36f, 0.66f, 0f));
        }

        void Globo(ConstructorDePieza c)
        {
            c.Caja(Mat.Acento, V(0f, 0.3f, 0f), V(0.7f, 0.5f, 0.7f), 0.1f);
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 0.25f, 0.03f, 0f), V(0.12f, 0.06f, 0.8f), 0.015f));
            c.Caja(Mat.Negro, V(0f, 0.34f, 0.355f), V(0.34f, 0.2f, 0.012f));
            c.Caja(Mat.LuzVerde, V(-0.08f, 0.36f, 0.365f), V(0.05f, 0.05f, 0.008f));
            c.Cilindro(Mat.Gris, V(0f, 1.25f, 0f), 0.06f, 1.5f, Eje.Y, 8);
            var sube = c.NuevoGrupo("Mastil", V(0f, 2.0f, 0f), Mov.Desliza, Vector3.up, 0.7f);
            var l = Lentes(c, "", sube);
            c.En(sube, () =>
            {
                c.Cilindro(Mat.Acero, V(0f, 1.825f, 0f), 0.04f, 1.25f, Eje.Y, 8);
                c.Cilindro(Mat.MetalOscuro, V(0f, 2.45f, 0f), 0.2f, 0.12f, Eje.Y, 10);
                c.Cilindro(Mat.MetalOscuro, V(0f, 3.45f, 0f), 0.2f, 0.08f, Eje.Y, 10);
                c.En(l.off, () => c.Revolucion(Mat.Blanco, V(0f, 2.95f, 0f), Eje.Y, 14, new Vector2(0.18f, -0.48f), new Vector2(0.5f, -0.3f), new Vector2(0.62f, 0f), new Vector2(0.5f, 0.3f), new Vector2(0.18f, 0.48f)));
                c.En(l.on, () => c.Revolucion(Mat.LuzAmbar, V(0f, 2.95f, 0f), Eje.Y, 14, new Vector2(0.18f, -0.49f), new Vector2(0.52f, -0.31f), new Vector2(0.64f, 0f), new Vector2(0.52f, 0.31f), new Vector2(0.18f, 0.49f)));
            });
        }

        void Portico(ConstructorDePieza c, int n)
        {
            c.Simetrico(s =>
            {
                c.Caja(Mat.Hormigon, V(s * 1.7f, 0.12f, 0f), V(0.5f, 0.24f, 0.5f), 0.04f);
                c.Caja(Mat.Acento, V(s * 1.7f, 1.6f, 0f), V(0.14f, 2.8f, 0.14f), 0.02f);
                c.Barra(Mat.Acento, V(s * 1.7f, 2.4f, 0f), V(s * 1.15f, 2.95f, 0f), 0.04f, 4);
            });
            c.Caja(Mat.Acento, V(0f, 3.05f, 0f), V(3.7f, 0.16f, 0.16f), 0.02f);
            var l = Lentes(c, "");
            for (int i = 0; i < n; i++)
            {
                float x = n == 1 ? 0f : -1.4f + i * 2.8f / (n - 1);
                c.Barra(Mat.MetalOscuro, V(x, 3.0f, 0f), V(x, 2.78f, 0.1f), 0.028f, 5);
                Tambor(c, l, V(x, 2.66f, 0.14f), V(0f, -0.55f, 1f), 0.19f, 8);
            }
            c.Caja(Mat.Gris, V(1.7f, 1.1f, 0.14f), V(0.28f, 0.4f, 0.14f), 0.02f);
            c.Caja(Mat.Rojo, V(1.7f, 1.12f, 0.22f), V(0.09f, 0.09f, 0.04f), 0.01f);
        }

        void Curena(ConstructorDePieza c)
        {
            c.Simetrico(s => c.Rueda(s < 0 ? "RuedaI" : "RuedaD", V(s * 0.75f, 0.55f, 0f), 0.55f, 0.1f, Mat.MaderaOscura, Mat.Laton, 14));
            c.Barra(Mat.MetalOscuro, V(-0.75f, 0.55f, 0f), V(0.75f, 0.55f, 0f), 0.05f, 8);
            c.Simetrico(s => c.Barra(Mat.Madera, V(s * 0.3f, 0.62f, 0.45f), V(s * 0.12f, 0.05f, -1.55f), 0.07f, 6));
            c.Caja(Mat.Madera, V(0f, 0.64f, 0.1f), V(0.7f, 0.12f, 0.7f), 0.03f);
            c.Caja(Mat.MetalOscuro, V(0f, 0.55f, -0.62f), V(0.42f, 0.32f, 0.5f), 0.05f);
            c.Cilindro(Mat.Rojo, V(0f, 0.75f, -0.62f), 0.12f, 0.1f, Eje.Y, 8);
            var cab = c.NuevoGrupo("Cabezal", V(0f, 1.15f, 0.15f), Mov.Rota, Vector3.right, -30f);
            var l = Lentes(c, "", cab);
            c.Simetrico(s => c.Barra(Mat.Laton, V(s * 0.25f, 0.66f, 0.15f), V(s * 0.46f, 1.15f, 0.15f), 0.035f, 6));
            c.En(cab, () => { c.Cilindro(Mat.MetalOscuro, V(0f, 1.15f, 0.15f), 0.045f, 1.0f, Eje.X, 8); Tambor(c, l, V(0f, 1.15f, 0.15f), Vector3.forward, 0.4f, 14); });
            c.Cable(Mat.Negro, 0.025f, 5, V(0f, 0.7f, -0.45f), V(0.1f, 0.85f, -0.35f), V(0f, 1.05f, -0.18f));
        }
    }
}
