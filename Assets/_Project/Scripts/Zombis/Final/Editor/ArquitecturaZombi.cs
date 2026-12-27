using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;
using SP.Zombis;
using B = SP.EditorTools.BuilderZombiNivel1;
using D = SP.EditorTools.DecoradoZombi;

namespace SP.EditorTools
{
    // Arquitectura de los capitulos 6 y 7: bovedas, torres redondas, naves con arcos, rocas, silos, mastiles y canerias. Lo visible tiene
    // formas propias; para chocar y hornear el NavMesh se usan cajas (ocultas cuando la forma no es una caja).
    public static class ArquitecturaZombi
    {
        static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();
        public static void Reiniciar() => cache.Clear();

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float Azar(float a, float b) => a + (float)B.azar.NextDouble() * (b - a);
        static string F(float x) => x.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

        public static MeshRenderer Pieza(string nombre, Mesh m, Material mat, Vector3 pos, Vector3? giro = null, Transform padre = null, Vector3? escala = null) =>
            KitDeEnemigo.Pieza(padre != null ? padre : B.arena, nombre, m, mat, pos, giro, escala);

        // Caja que solo choca (la forma visible va aparte).
        public static GameObject Choque(string nombre, Vector3 centro, Vector3 tam, Vector3? giro = null)
        {
            var g = B.Solido(nombre, centro, tam, B.Oscuro);
            if (giro.HasValue) g.transform.localRotation = Quaternion.Euler(giro.Value);
            g.GetComponent<Renderer>().enabled = false;
            return g;
        }

        // ------------------------------------------------------------ mallas
        sealed class Armado
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<int> t = new List<int>();
            public void Cara(Vector3 dentro, params Vector3[] p)
            {
                var c = Vector3.zero; foreach (var q in p) c += q; c /= p.Length;
                var n = Vector3.zero;
                for (int i = 0; i < p.Length; i++) n += Vector3.Cross(p[i] - c, p[(i + 1) % p.Length] - c);
                if (n.sqrMagnitude < 1e-12f) return;
                bool invertir = Vector3.Dot(n, c - dentro) < 0f;
                int b = v.Count; v.AddRange(p);
                for (int i = 1; i < p.Length - 1; i++) { t.Add(b); t.Add(b + (invertir ? i + 1 : i)); t.Add(b + (invertir ? i : i + 1)); }
            }
            public Mesh Cerrar(string nombre)
            {
                var m = new Mesh { name = nombre };
                m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
                return m;
            }
        }

        // Prisma de base 'perfil' (convexo, en XY) estirado 'largo' metros sobre Z, centrado.
        static void Prisma(Armado a, float largo, params Vector2[] perfil)
        {
            float h = largo * 0.5f;
            var medio = Vector2.zero; foreach (var p in perfil) medio += p; medio /= perfil.Length;
            var dentro = V(medio.x, medio.y, 0f);
            var frente = new Vector3[perfil.Length]; var fondo = new Vector3[perfil.Length];
            for (int i = 0; i < perfil.Length; i++) { frente[i] = V(perfil[i].x, perfil[i].y, -h); fondo[i] = V(perfil[i].x, perfil[i].y, h); }
            a.Cara(dentro, frente); a.Cara(dentro, fondo);
            for (int i = 0; i < perfil.Length; i++)
            {
                int j = (i + 1) % perfil.Length;
                a.Cara(dentro, frente[i], frente[j], fondo[j], fondo[i]);
            }
        }

        public static Mesh Extruido(float largo, params Vector2[] perfil)
        {
            var sb = new System.Text.StringBuilder("ext:").Append(F(largo));
            foreach (var p in perfil) sb.Append(';').Append(F(p.x)).Append(',').Append(F(p.y));
            string clave = sb.ToString();
            if (cache.TryGetValue(clave, out var m) && m != null) return m;
            var a = new Armado(); Prisma(a, largo, perfil);
            return cache[clave] = a.Cerrar(clave);
        }

        // Arco de medio punto (o rebajado): anillo de ancho 'ancho' y flecha 'flecha', de 'grosor', estirado 'largo' sobre Z. Apoya en y = 0.
        public static Mesh Arco(float ancho, float flecha, float grosor, float largo, int tramos = 10)
        {
            string clave = "arco:" + F(ancho) + ":" + F(flecha) + ":" + F(grosor) + ":" + F(largo) + ":" + tramos;
            if (cache.TryGetValue(clave, out var m) && m != null) return m;
            var a = new Armado(); float r = ancho * 0.5f;
            for (int i = 0; i < tramos; i++)
            {
                float g0 = Mathf.PI * i / tramos, g1 = Mathf.PI * (i + 1) / tramos;
                Vector2 P(float g, float extra) => new Vector2(-Mathf.Cos(g) * (r + extra), Mathf.Sin(g) * (flecha + extra));
                Prisma(a, largo, P(g0, 0f), P(g1, 0f), P(g1, grosor), P(g0, grosor));
            }
            return cache[clave] = a.Cerrar(clave);
        }

        // Tapa de la boveda (media elipse).
        public static Mesh Timpano(float ancho, float flecha, float grosor, int tramos = 10)
        {
            var p = new Vector2[tramos + 1];
            for (int i = 0; i <= tramos; i++) { float g = Mathf.PI * i / tramos; p[i] = new Vector2(-Mathf.Cos(g) * ancho * 0.5f, Mathf.Sin(g) * flecha); }
            return Extruido(grosor, p);
        }

        // Piedra irregular de caras planas, radio 1 (se estira con la escala).
        public static Mesh Piedra(int variante)
        {
            string clave = "piedra:" + variante;
            if (cache.TryGetValue(clave, out var m) && m != null) return m;
            var r = new System.Random(77 + variante);
            const int lados = 8, anillos = 5;
            var p = new Vector3[anillos + 1][];
            for (int j = 0; j <= anillos; j++)
            {
                p[j] = new Vector3[lados];
                float lat = Mathf.PI * j / anillos - Mathf.PI * 0.5f, k = 0.75f + (float)r.NextDouble() * 0.45f;
                for (int i = 0; i < lados; i++)
                {
                    float g = Mathf.PI * 2f * i / lados, d = j == 0 || j == anillos ? k : 0.72f + (float)r.NextDouble() * 0.5f;
                    p[j][i] = V(Mathf.Sin(g) * Mathf.Cos(lat), Mathf.Sin(lat), Mathf.Cos(g) * Mathf.Cos(lat)) * d;
                }
            }
            var a = new Armado();
            for (int j = 0; j < anillos; j++)
                for (int i = 0; i < lados; i++)
                {
                    int s = (i + 1) % lados;
                    if (j > 0) a.Cara(Vector3.zero, p[j][i], p[j][s], p[j + 1][s]);
                    if (j < anillos - 1) a.Cara(Vector3.zero, p[j][i], p[j + 1][s], p[j + 1][i]);
                }
            return cache[clave] = a.Cerrar(clave);
        }

        // ------------------------------------------------------------ piezas
        public static void Roca(Vector3 pos, Vector3 tam, Material m) =>
            Pieza("Roca", Piedra(B.azar.Next(6)), m, pos, V(Azar(-12f, 12f), Azar(0f, 360f), Azar(-12f, 12f)), null, tam);

        // Pared de roca o de sal de (x0,z0) a (x1,z1): choca como muro, se ve como farallon.
        public static void Farallon(float x0, float z0, float x1, float z1, float alto, Material m)
        {
            bool enX = Mathf.Abs(x1 - x0) > Mathf.Abs(z1 - z0);
            var c = V((x0 + x1) * 0.5f, alto * 0.5f, (z0 + z1) * 0.5f);
            float largo = enX ? Mathf.Abs(x1 - x0) : Mathf.Abs(z1 - z0);
            if (largo < 0.1f) return;
            Choque("Farallon", c, enX ? V(largo, alto, 0.8f) : V(0.8f, alto, largo));
            int n = Mathf.Max(1, Mathf.CeilToInt(largo / 2.4f));
            for (int i = 0; i < n; i++)
            {
                float k = (i + 0.5f) / n;
                var p = V(Mathf.Lerp(x0, x1, k), 0f, Mathf.Lerp(z0, z1, k));
                float h = alto * Azar(0.8f, 1.2f);
                Roca(p + V(0f, h * 0.36f, 0f), V(enX ? Azar(1.6f, 2.1f) : Azar(0.6f, 0.9f), h * 0.72f, enX ? Azar(0.6f, 0.9f) : Azar(1.6f, 2.1f)), m);
                if (B.azar.Next(2) == 0) Roca(p + V(0f, h * 0.95f, 0f), V(Azar(0.6f, 1f), Azar(0.5f, 1f), Azar(0.6f, 1f)), m);
            }
        }

        // Lateral con nichos en L, igual que en los otros capitulos: por ahi llega la horda sin aparecer a la vista.
        public static void LateralConNichos(float x, float z0, float z1, Material m, List<Vector3> apariciones, params float[] nichos)
        {
            float s = Mathf.Sign(x), desde = z0;
            foreach (var z in nichos)
            {
                Farallon(x, desde, x, z, 3.8f, m);
                Farallon(x, z, x + s * 6f, z, 3.8f, m);
                Farallon(x + s * 6f, z, x + s * 6f, z + 8f, 3.8f, m);
                Farallon(x, z + 8f, x + s * 6f, z + 8f, 3.8f, m);
                Farallon(x, z + 4f, x, z + 8f, 3.8f, m);
                Farallon(x + s * 2.6f, z + 4f, x, z + 4f, 3.8f, m);
                apariciones.Add(V(x + s * 2.6f, 0, z + 6.4f));
                desde = z + 8f;
            }
            Farallon(x, desde, x, z1, 3.8f, m);
        }

        public static void Ventana(Vector3 pos, float giro, float ancho, float alto, Material vidrio, Material marco)
        {
            var q = Quaternion.Euler(0f, giro, 0f);
            var g = V(0f, giro, 0f);
            Pieza("Vidrio", MallaProcedural.Caja(V(ancho, alto, 0.06f)), vidrio, pos, g);
            Pieza("VidrioAlto", Timpano(ancho, ancho * 0.5f, 0.06f, 8), vidrio, pos + V(0f, alto * 0.5f, 0f), g);
            Pieza("Dovelas", Arco(ancho, ancho * 0.5f, 0.12f, 0.16f, 8), marco, pos + V(0f, alto * 0.5f, 0f), g);
            Pieza("Alfeizar", MallaProcedural.Caja(V(ancho + 0.3f, 0.1f, 0.24f), 0.02f), marco, pos - V(0f, alto * 0.5f, 0f), g);
            Pieza("Parteluz", MallaProcedural.Cilindro(0.025f, alto + ancho * 0.4f, 6), marco, pos + V(0f, ancho * 0.2f, 0f) - q * V(0f, 0f, 0.05f), g);
        }

        // Nave con techo de cañon: muros con contrafuertes, ventanas en arco y timpanos. Los lados largos corren sobre Z.
        public static void Nave(float x, float z, float ancho, float largo, float alto, Material muro, Material techo, bool maciza = true)
        {
            var c = V(x, 0f, z);
            if (maciza) B.Solido("Nave", c + V(0, alto * 0.5f, 0), V(ancho, alto, largo), muro);
            Pieza("Boveda", Arco(ancho, ancho * 0.28f, 0.22f, largo + 0.6f, 12), techo, c + V(0, alto, 0));
            foreach (var lado in new[] { -1f, 1f })
                Pieza("Timpano", Timpano(ancho, ancho * 0.28f, 0.3f, 12), muro, c + V(0, alto, lado * (largo * 0.5f - 0.15f)));
            Pieza("Lomo", MallaProcedural.Capsula(0.22f, largo + 0.4f, 8, 2), B.Metal, c + V(0, alto + ancho * 0.28f + 0.2f, 0), V(90, 0, 0));
            int n = Mathf.Max(1, Mathf.FloorToInt(largo / 3.2f));
            for (int i = 0; i <= n; i++)
                foreach (var lado in new[] { -1f, 1f })
                {
                    var p = c + V(lado * (ancho * 0.5f + 0.1f), 0f, -largo * 0.5f + largo * i / n);
                    Pieza("Contrafuerte", Extruido(0.45f, new Vector2(-0.3f, 0f), new Vector2(0.3f, 0f), new Vector2(0.1f, alto), new Vector2(-0.1f, alto)), muro, p);
                    if (i < n) Ventana(p + V(lado * -0.02f, alto * 0.5f, largo / n * 0.5f), 90f, 1f, alto * 0.34f, B.azar.Next(4) == 0 ? B.VentanaEncendida : B.Oscuro, B.Blanco);
                }
            Ventana(c + V(0, alto * 0.42f, -largo * 0.5f - 0.03f), 0f, Mathf.Min(3f, ancho * 0.4f), alto * 0.5f, B.Oscuro, B.Amarillo);
        }

        // Torre de 'lados' caras con zocalo, cornisa, ventanas y remate conico o cupula.
        public static void Torre(Vector3 p, float radio, float alto, int lados, Material muro, Material techo, bool cupula = false, bool choca = true)
        {
            if (choca) Choque("Torre", p + V(0, alto * 0.5f, 0), V(radio * 1.5f, alto, radio * 1.5f));
            var giro = V(0, 180f / lados, 0);
            Pieza("Cuerpo", MallaProcedural.Revolucion(lados, new Vector2(radio * 1.18f, 0f), new Vector2(radio * 1.02f, 0.7f), new Vector2(radio, 1f),
                new Vector2(radio * 0.9f, alto - 0.4f), new Vector2(radio * 1.12f, alto - 0.15f), new Vector2(radio * 1.12f, alto)), muro, p, giro);
            if (cupula) Pieza("Cupula", MallaProcedural.Cupula(radio * 1.02f, lados, 4), techo, p + V(0, alto, 0), giro);
            else Pieza("Capitel", MallaProcedural.TroncoDeCono(radio * 1.25f, 0.06f, radio * 1.3f, lados), techo, p + V(0, alto + radio * 0.65f, 0), giro);
            Pieza("Aguja", MallaProcedural.TroncoDeCono(0.07f, 0.01f, 1.2f, 5), B.Metal, p + V(0, alto + (cupula ? radio : radio * 1.3f) + 0.55f, 0));
            for (float y = 2.2f; y < alto - 1f; y += 2.4f)
                for (int i = 0; i < 4; i++)
                {
                    var q = Quaternion.Euler(0f, i * 90f, 0f);
                    float r = Mathf.Lerp(radio, radio * 0.9f, y / alto) * Mathf.Cos(Mathf.PI / lados) + 0.02f;
                    Ventana(p + V(0, y, 0) + q * V(0, 0, -r), i * 90f, 0.5f, 0.6f, B.azar.Next(5) == 0 ? B.VentanaEncendida : B.Oscuro, B.Blanco);
                }
        }

        public static void Silo(Vector3 p, float radio, float alto, Material m)
        {
            Choque("Silo", p + V(0, alto * 0.5f, 0), V(radio * 1.6f, alto, radio * 1.6f));
            for (int i = 0; i < 4; i++)
                D.Vara(p + V((i % 2 == 0 ? -1 : 1) * radio * 0.7f, 0, (i < 2 ? -1 : 1) * radio * 0.7f), p + V((i % 2 == 0 ? -1 : 1) * radio * 0.6f, 1.8f, (i < 2 ? -1 : 1) * radio * 0.6f), 0.12f, B.Metal);
            Pieza("Embudo", MallaProcedural.TroncoDeCono(radio * 0.25f, radio, 1.3f, 14), B.Metal, p + V(0, 1.45f, 0));
            Pieza("Silo", MallaProcedural.Cilindro(radio, alto - 2.1f, 14), m, p + V(0, 2.1f + (alto - 2.1f) * 0.5f, 0));
            for (float y = 2.6f; y < alto; y += 1.5f) Pieza("Aro", MallaProcedural.Anillo(radio + 0.02f, 0.1f, 14), B.Metal, p + V(0, y, 0));
            Pieza("Domo", MallaProcedural.Cupula(radio, 14, 4), m, p + V(0, alto, 0));
            for (float y = 0.3f; y < alto; y += 0.35f) Pieza("Peldano", MallaProcedural.Cilindro(0.02f, 0.5f, 5), B.Oscuro, p + V(0, y, -radio - 0.14f), V(0, 0, 90));
            foreach (var x in new[] { -0.27f, 0.27f }) D.Vara(p + V(x, 0, -radio - 0.14f), p + V(x, alto, -radio - 0.14f), 0.025f, B.Oscuro);
        }

        // Mastil reticulado que se afina hacia arriba.
        public static void Mastil(Vector3 p, float alto, float baseAncho, Material m)
        {
            Choque("Mastil", p + V(0, 1f, 0), V(baseAncho * 0.8f, 2f, baseAncho * 0.8f));
            Vector3 Esquina(int i, float y)
            {
                float a = Mathf.Lerp(baseAncho, baseAncho * 0.25f, y / alto) * 0.5f;
                return p + V((i == 0 || i == 3 ? -a : a), y, (i < 2 ? -a : a));
            }
            const int tramos = 5;
            for (int i = 0; i < 4; i++)
            {
                D.Vara(Esquina(i, 0f), Esquina(i, alto), 0.06f, m, 0.6f);
                for (int t = 0; t < tramos; t++)
                {
                    float y0 = alto * t / tramos, y1 = alto * (t + 1) / tramos;
                    D.Vara(Esquina(i, y0), Esquina((i + 1) % 4, y1), 0.022f, m);
                    D.Vara(Esquina(i, y1), Esquina((i + 1) % 4, y1), 0.022f, m);
                }
            }
        }

        public static void Caneria(float radio, Material m, params Vector3[] codos)
        {
            for (int i = 0; i < codos.Length; i++)
            {
                Pieza("Codo", MallaProcedural.Capsula(radio * 1.3f, radio * 2.6f, 10, 3), B.Metal, codos[i]);
                if (i == 0) continue;
                D.Vara(codos[i - 1], codos[i], radio, m);
                Vector3 medio = (codos[i - 1] + codos[i]) * 0.5f;
                Pieza("Brida", MallaProcedural.Cilindro(radio * 1.35f, 0.14f, 12), B.Metal, medio).transform.localRotation = Quaternion.FromToRotation(Vector3.up, (codos[i] - codos[i - 1]).normalized);
            }
        }

        // Bandera o manga de viento que flamea.
        public static void Bandera(Vector3 p, float alto, Material tela)
        {
            D.Vara(p, p + V(0, alto, 0), 0.07f, B.Metal, 0.6f);
            var g = KitDeEnemigo.Nodo(B.arena, "Bandera", p + V(0, alto - 0.45f, 0), V(0, 12, 0));
            KitDeEnemigo.Pieza(g, "Pano", Extruido(0.04f, new Vector2(0f, -0.4f), new Vector2(1.7f, -0.15f), new Vector2(1.7f, 0.15f), new Vector2(0f, 0.4f)), tela, Vector3.zero);
            var v = g.gameObject.AddComponent<Vaiven>();
            v.Grados = 16f; v.Velocidad = 6f; v.Desfase = Azar(0f, 6f);
        }
    }
}
