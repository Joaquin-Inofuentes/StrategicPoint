using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;

namespace SP.Moba
{
    // El dibujo del mundo, todo por codigo: terreno pintado, muros de roca y arboles, y un cuerpo por unidad. No decide nada.
    public sealed class VistaMoba : MonoBehaviour
    {
        public sealed class Cuerpo
        {
            public Transform Raiz, Modelo, Anillo;
            public Vector3 Anterior;
            public float Golpe, Paso;
            public bool Usado;
        }

        public readonly Dictionary<int, Cuerpo> Cuerpos = new Dictionary<int, Cuerpo>();
        public Texture2D Plano;      // el mapa visto de arriba (tambien fondo del minimapa)

        SimMoba sim;
        public Bando? Observador;    // con valor, lo que ese bando no ve no se dibuja
        sealed class Fx { public Transform T; public LineRenderer L; public float Queda, Dura, Radio; public Vector3 Vel; public bool Chispa; }
        readonly List<Fx> efectos = new List<Fx>();
        readonly Stack<Fx> anillos = new Stack<Fx>(), chispas = new Stack<Fx>();
        readonly Dictionary<Proyectil, Transform> balas = new Dictionary<Proyectil, Transform>();
        readonly Dictionary<Zona, LineRenderer> zonas = new Dictionary<Zona, LineRenderer>();
        readonly List<int> sobran = new List<int>();
        readonly List<Proyectil> balasIdas = new List<Proyectil>();
        readonly List<Zona> zonasIdas = new List<Zona>();

        public static Vector3 V(Vector2 p, float y = 0f) => new Vector3(p.x, y, p.y);

        static Material Mat(Color c, float brillo = 0f)
            => KitDeEnemigo.Material("moba_" + ColorUtility.ToHtmlStringRGB(c) + "_" + brillo, c, 0.2f, 0f, brillo > 0f ? c * brillo : (Color?)null);

        public void Armar(SimMoba s)
        {
            sim = s;
            Terreno();
            Muros();
        }

        // ------------------------------------------------------------ escenario
        void Terreno()
        {
            const int n = 600;
            Plano = new Texture2D(n, n, TextureFormat.RGB24, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 };
            var rutas = new Vector2[3][];
            for (int c = 0; c < 3; c++) rutas[c] = MapaMoba.Ruta(c, Bando.Aurora);
            var pix = new Color[n * n];
            var pasto = new Color(0.20f, 0.33f, 0.17f); var selva = new Color(0.11f, 0.22f, 0.13f); var tierra = new Color(0.50f, 0.40f, 0.27f);
            var agua = new Color(0.13f, 0.34f, 0.45f); var piedra = new Color(0.40f, 0.41f, 0.45f);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var p = new Vector2((x + 0.5f) * MapaMoba.Lado / n, (y + 0.5f) * MapaMoba.Lado / n);
                    float ruido = Mathf.PerlinNoise(p.x * 0.17f, p.y * 0.17f), grano = Mathf.PerlinNoise(p.x * 1.3f + 9f, p.y * 1.3f);
                    float carril = float.MaxValue;
                    for (int c = 0; c < 3; c++)
                        for (int i = 1; i < rutas[c].Length; i++)
                        {
                            Vector2 a = rutas[c][i - 1], ab = rutas[c][i] - a;
                            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                            carril = Mathf.Min(carril, (a + ab * t - p).magnitude);
                        }
                    Color col = Color.Lerp(selva, pasto, Mathf.Clamp01((14f - carril) / 7f + (ruido - 0.5f)));
                    float rio = Mathf.Abs(p.x + p.y - MapaMoba.Lado) * 0.7071f + (ruido - 0.5f) * 4f;
                    if (rio < 6f) col = Color.Lerp(agua, col, Mathf.Clamp01(rio - 5f));
                    float borde = carril + (ruido - 0.5f) * 3f;
                    if (borde < 5.5f) col = Color.Lerp(tierra, col, Mathf.Clamp01((borde - 4f) / 1.5f));
                    for (int b = 0; b < 2; b++)
                    {
                        float d = (p - MapaMoba.Bases[b]).magnitude;
                        if (d < 17f) col = Color.Lerp(Color.Lerp(piedra, DatosMoba.ColoresDeBando[b], d > 15.8f || (d > 9.4f && d < 10.2f) ? 0.8f : 0.12f), col, Mathf.Clamp01(d - 16.4f));
                    }
                    pix[y * n + x] = col * (0.86f + 0.28f * grano);
                }
            Plano.SetPixels(pix); Plano.Apply(true, false);
            var m = new Material(KitDeEnemigo.Material("moba_suelo", Color.white, 0.02f));
            m.SetTexture("_BaseMap", Plano); m.mainTexture = Plano;
            var malla = new Mesh
            {
                vertices = new[] { new Vector3(0, 0, 0), new Vector3(0, 0, MapaMoba.Lado), new Vector3(MapaMoba.Lado, 0, MapaMoba.Lado), new Vector3(MapaMoba.Lado, 0, 0) },
                uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
            malla.RecalculateNormals(); malla.RecalculateTangents();
            KitDeEnemigo.Pieza(transform, "Suelo", malla, m, Vector3.zero);
            KitDeEnemigo.Pieza(transform, "Abismo", MallaProcedural.Caja(new Vector3(330f, 1f, 330f)), Mat(new Color(0.09f, 0.18f, 0.11f)), new Vector3(75f, -0.62f, 75f));
        }

        void Muros()
        {
            var azar = new System.Random(5);
            var lotes = new Dictionary<Material, List<CombineInstance>>();
            float R(float a, float b) => a + (float)azar.NextDouble() * (b - a);
            void Poner(Mesh malla, Material mat, Vector3 pos, Vector3 escala, float giro)
            {
                if (!lotes.TryGetValue(mat, out var l)) lotes[mat] = l = new List<CombineInstance>();
                l.Add(new CombineInstance { mesh = malla, transform = Matrix4x4.TRS(pos, Quaternion.Euler(0f, giro, 0f), escala) });
            }
            var roca = MallaProcedural.Revolucion(6, new Vector2(1f, 0f), new Vector2(0.85f, 0.7f), new Vector2(0.35f, 1.15f), new Vector2(0f, 1.25f));
            var copa = MallaProcedural.Revolucion(7, new Vector2(1f, 0f), new Vector2(0.55f, 0.9f), new Vector2(0.75f, 0.9f), new Vector2(0f, 2.1f));
            var tronco = MallaProcedural.TroncoDeCono(0.22f, 0.16f, 1.2f, 6);
            var piedra = Mat(new Color(0.34f, 0.35f, 0.38f)); var madera = Mat(new Color(0.24f, 0.16f, 0.10f));
            Material[] hojas = { Mat(new Color(0.08f, 0.24f, 0.14f)), Mat(new Color(0.13f, 0.31f, 0.15f)), Mat(new Color(0.26f, 0.33f, 0.11f)) };
            void Arbol(Vector3 p, float k)
            {
                Poner(tronco, madera, p + Vector3.up * 0.6f * k, Vector3.one * k, 0f);
                Poner(copa, hojas[azar.Next(3)], p + Vector3.up * k, Vector3.one * (k * R(0.9f, 1.3f)), R(0f, 360f));
            }
            foreach (var muro in MapaMoba.Muros)
            {
                int n = Mathf.RoundToInt(muro.Radio * muro.Radio * 0.55f) + 3;
                for (int i = 0; i < n; i++)
                {
                    float a = i * 2.39996f, d = muro.Radio * 0.82f * Mathf.Sqrt((i + 0.5f) / n);
                    var p = V(muro.Centro + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d);
                    if (i % 3 == 0) Arbol(p, R(0.8f, 1.15f));
                    else Poner(roca, piedra, p, new Vector3(R(0.8f, 1.5f), R(0.6f, 1.6f), R(0.8f, 1.5f)), R(0f, 360f));
                }
            }
            // Bosque fuera del mapa jugable.
            for (int i = 0; i < 900; i++)
            {
                var p = new Vector2(R(-30f, 180f), R(-30f, 180f));
                if (p.x > 0.5f && p.x < 149.5f && p.y > 0.5f && p.y < 149.5f) continue;
                Arbol(V(p), R(1.1f, 2f));
            }
            foreach (var par in lotes)
            {
                var malla = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                malla.CombineMeshes(par.Value.ToArray(), true, true);
                KitDeEnemigo.Pieza(transform, "Vegetacion", malla, par.Key, Vector3.zero);
            }
        }

        // ------------------------------------------------------------ cuerpos
        static void P(Transform t, Mesh m, Material mat, float x, float y, float z, float rx = 0f, float ry = 0f, float rz = 0f)
            => KitDeEnemigo.Pieza(t, "p", m, mat, new Vector3(x, y, z), new Vector3(rx, ry, rz));

        static Mesh Bola(float r) => MallaProcedural.Revolucion(8, new Vector2(0f, -r), new Vector2(r * 0.75f, -r * 0.65f), new Vector2(r, 0f), new Vector2(r * 0.75f, r * 0.65f), new Vector2(0f, r));
        static Mesh Cono(float r, float alto) => MallaProcedural.TroncoDeCono(r, 0.02f, alto, 8);
        static Mesh Caja(float x, float y, float z) => MallaProcedural.Caja(new Vector3(x, y, z), Mathf.Min(x, Mathf.Min(y, z)) * 0.2f);
        static Mesh Palo(float r, float alto) => MallaProcedural.Cilindro(r, alto, 7);

        void ArmarHeroe(Transform t, UnidadHeroe h)
        {
            var c = Mat(h.Datos.Color); var luz = Mat(h.Datos.Color, 2.2f);
            var piel = Mat(new Color(0.78f, 0.58f, 0.42f)); var hierro = Mat(new Color(0.4f, 0.43f, 0.48f)); var cuero = Mat(new Color(0.22f, 0.15f, 0.11f));
            float ancho = h.Indice == 1 || h.Indice == 6 ? 0.95f : h.Indice == 2 ? 0.55f : 0.68f;
            P(t, Caja(0.24f, 0.7f, 0.28f), cuero, -0.2f, 0.35f, 0f); P(t, Caja(0.24f, 0.7f, 0.28f), cuero, 0.2f, 0.35f, 0f);
            P(t, Caja(ancho, 0.8f, 0.45f), c, 0f, 1.1f, 0f);
            P(t, Bola(0.27f), piel, 0f, 1.76f, 0f);
            P(t, Caja(0.18f, 0.66f, 0.2f), c, -ancho * 0.5f - 0.11f, 1.12f, 0f); P(t, Caja(0.18f, 0.66f, 0.2f), c, ancho * 0.5f + 0.11f, 1.12f, 0f);
            switch (h.Indice)
            {
                case 0: // Brasa: tunica, sombrero y brasa en la mano
                    P(t, MallaProcedural.TroncoDeCono(0.62f, 0.34f, 0.9f, 9), c, 0f, 0.5f, 0f);
                    P(t, Palo(0.46f, 0.07f), cuero, 0f, 1.98f, 0f); P(t, Cono(0.3f, 0.75f), c, 0f, 2.36f, -0.05f, -12f);
                    P(t, Bola(0.22f), luz, 0.65f, 1.05f, 0.3f); break;
                case 1: // Muralla: hombreras y escudo torre
                    P(t, Caja(0.42f, 0.3f, 0.55f), hierro, -0.6f, 1.5f, 0f); P(t, Caja(0.42f, 0.3f, 0.55f), hierro, 0.6f, 1.5f, 0f);
                    P(t, Caja(0.46f, 0.36f, 0.46f), hierro, 0f, 1.92f, 0f);
                    P(t, Caja(1.05f, 1.45f, 0.14f), hierro, -0.25f, 0.95f, 0.55f); P(t, Caja(0.2f, 0.9f, 0.06f), luz, -0.25f, 0.95f, 0.65f); break;
                case 2: // Lince: orejas, capa y dos hojas
                    P(t, Cono(0.11f, 0.34f), c, -0.17f, 2.08f, 0f, 0f, 0f, 14f); P(t, Cono(0.11f, 0.34f), c, 0.17f, 2.08f, 0f, 0f, 0f, -14f);
                    P(t, Caja(0.7f, 1f, 0.08f), cuero, 0f, 0.95f, -0.32f, 14f);
                    P(t, Caja(0.06f, 0.1f, 0.95f), luz, -0.45f, 0.85f, 0.5f, 10f); P(t, Caja(0.06f, 0.1f, 0.95f), luz, 0.45f, 0.85f, 0.5f, 10f); break;
                case 3: // Vigia: capucha y ballesta larga
                    P(t, Cono(0.36f, 0.6f), c, 0f, 2.05f, -0.08f, -20f);
                    P(t, Caja(0.12f, 0.14f, 1.5f), cuero, 0.3f, 1.15f, 0.55f); P(t, Caja(1.1f, 0.08f, 0.12f), hierro, 0.3f, 1.18f, 1.15f);
                    P(t, Bola(0.09f), luz, 0.3f, 1.18f, 1.34f); P(t, Palo(0.16f, 0.7f), cuero, -0.25f, 1.35f, -0.35f, 0f, 0f, 30f); break;
                case 4: // Savia: hojas y baston con brote
                    for (int i = 0; i < 5; i++) { float a = i * 1.2566f; P(t, Bola(0.19f), c, Mathf.Cos(a) * 0.27f, 1.98f, Mathf.Sin(a) * 0.27f); }
                    P(t, MallaProcedural.TroncoDeCono(0.55f, 0.32f, 0.7f, 9), c, 0f, 0.55f, 0f);
                    P(t, Palo(0.06f, 2.1f), cuero, 0.62f, 1.1f, 0.1f); P(t, Bola(0.24f), luz, 0.62f, 2.25f, 0.1f); break;
                case 5: // Trueno: aros flotantes y antenas
                    P(t, MallaProcedural.Anillo(0.75f, 0.07f, 16), luz, 0f, 1.25f, 0f, 12f);
                    P(t, MallaProcedural.Anillo(0.45f, 0.05f, 14), luz, 0f, 2.15f, 0f, -10f);
                    P(t, Cono(0.14f, 0.55f), hierro, -0.5f, 1.72f, 0f, 0f, 0f, 30f); P(t, Cono(0.14f, 0.55f), hierro, 0.5f, 1.72f, 0f, 0f, 0f, -30f); break;
                case 6: // Ancla: ancla a la espalda y cadena
                    P(t, Palo(0.11f, 1.8f), hierro, 0f, 1.45f, -0.45f); P(t, Caja(1.1f, 0.16f, 0.16f), hierro, 0f, 2.05f, -0.45f);
                    P(t, MallaProcedural.Anillo(0.2f, 0.06f, 10), hierro, 0f, 2.55f, -0.45f, 90f);
                    P(t, Caja(0.75f, 0.18f, 0.18f), luz, -0.25f, 0.65f, -0.45f, 0f, 0f, -35f); P(t, Caja(0.75f, 0.18f, 0.18f), luz, 0.25f, 0.65f, -0.45f, 0f, 0f, 35f); break;
                default: // Fragua: mochila, antiparras y maza
                    P(t, Caja(0.7f, 0.7f, 0.4f), hierro, 0f, 1.25f, -0.42f); P(t, Palo(0.09f, 0.6f), cuero, -0.22f, 1.85f, -0.45f); P(t, Bola(0.11f), luz, -0.22f, 2.2f, -0.45f);
                    P(t, Caja(0.44f, 0.1f, 0.12f), luz, 0f, 1.82f, 0.24f);
                    P(t, Palo(0.07f, 1.2f), cuero, 0.66f, 1.1f, 0.35f, 40f); P(t, Caja(0.34f, 0.34f, 0.55f), hierro, 0.66f, 1.55f, 0.75f, 40f); break;
            }
            t.localScale = Vector3.one * 1.18f;
        }

        void ArmarCuerpo(Cuerpo c, Unidad u)
        {
            var bando = DatosMoba.ColoresDeBando[(int)u.Bando];
            var cb = Mat(bando); var luz = Mat(bando, 2f);
            var piedra = Mat(new Color(0.45f, 0.45f, 0.5f)); var oscuro = Mat(new Color(0.16f, 0.17f, 0.21f));
            var t = c.Modelo;
            switch (u.Tipo)
            {
                case TipoDeUnidad.Heroe:
                    ArmarHeroe(t, (UnidadHeroe)u);
                    break;
                case TipoDeUnidad.Tropa:
                    if (u.Clase == 2)
                    {
                        P(t, Caja(1.3f, 0.6f, 1.8f), oscuro, 0f, 0.65f, 0f);
                        for (int i = -1; i <= 1; i += 2) for (int j = -1; j <= 1; j += 2) P(t, Palo(0.4f, 0.2f), piedra, i * 0.75f, 0.4f, j * 0.65f, 0f, 0f, 90f);
                        P(t, Palo(0.2f, 1.5f), cb, 0f, 1.2f, 0.5f, 72f); P(t, Caja(0.5f, 0.35f, 0.5f), luz, 0f, 1.15f, -0.4f);
                    }
                    else
                    {
                        P(t, MallaProcedural.TroncoDeCono(0.42f, 0.24f, 0.75f, 7), cb, 0f, 0.38f, 0f);
                        P(t, Bola(0.22f), oscuro, 0f, 0.95f, 0f); P(t, Caja(0.24f, 0.07f, 0.06f), luz, 0f, 0.97f, 0.2f);
                        if (u.Clase == 0) { P(t, Caja(0.5f, 0.55f, 0.08f), piedra, -0.3f, 0.55f, 0.3f); P(t, Caja(0.07f, 0.07f, 0.75f), piedra, 0.38f, 0.55f, 0.35f); }
                        else { P(t, Palo(0.04f, 1.3f), oscuro, 0.34f, 0.65f, 0f); P(t, Bola(0.13f), luz, 0.34f, 1.35f, 0f); }
                    }
                    break;
                case TipoDeUnidad.Torre:
                    P(t, MallaProcedural.Revolucion(8, new Vector2(2f, 0f), new Vector2(1.75f, 0.6f), new Vector2(1.1f, 0.9f), new Vector2(0.85f, 4.2f), new Vector2(1.45f, 4.6f), new Vector2(1.45f, 5.1f)), piedra, 0f, 0f, 0f);
                    P(t, MallaProcedural.Anillo(1.25f, 0.18f, 14), cb, 0f, 2.6f, 0f);
                    for (int i = 0; i < 4; i++) { float a = i * 1.5708f; P(t, Caja(0.35f, 0.7f, 0.35f), cb, Mathf.Cos(a) * 1.2f, 5.35f, Mathf.Sin(a) * 1.2f); }
                    P(t, MallaProcedural.Revolucion(4, new Vector2(0f, -0.9f), new Vector2(0.62f, 0f), new Vector2(0f, 0.9f)), luz, 0f, 6.2f, 0f);
                    break;
                case TipoDeUnidad.Nucleo:
                    P(t, MallaProcedural.Revolucion(10, new Vector2(4.2f, 0f), new Vector2(3.8f, 0.8f), new Vector2(2.6f, 1f), new Vector2(2.4f, 1.8f)), piedra, 0f, 0f, 0f);
                    P(t, MallaProcedural.Revolucion(6, new Vector2(0f, -2.2f), new Vector2(1.8f, 0f), new Vector2(0f, 2.6f)), luz, 0f, 4.6f, 0f);
                    P(t, MallaProcedural.Anillo(2.7f, 0.2f, 20), cb, 0f, 4f, 0f, 14f); P(t, MallaProcedural.Anillo(3.2f, 0.14f, 20), cb, 0f, 4.8f, 0f, -18f);
                    for (int i = 0; i < 6; i++) { float a = i * 1.0472f; P(t, Cono(0.45f, 2.6f), oscuro, Mathf.Cos(a) * 3.3f, 1.9f, Mathf.Sin(a) * 3.3f); }
                    break;
                case TipoDeUnidad.Monstruo:
                {
                    var lomo = u.Clase == 1 ? Mat(new Color(0.42f, 0.2f, 0.55f)) : Mat(new Color(0.45f, 0.38f, 0.22f));
                    var ojos = Mat(new Color(1f, 0.75f, 0.1f), 2.5f);
                    P(t, Bola(1f), lomo, 0f, 1f, -0.2f); P(t, Bola(0.62f), lomo, 0f, 1.35f, 0.75f);
                    P(t, Bola(0.11f), ojos, -0.24f, 1.5f, 1.3f); P(t, Bola(0.11f), ojos, 0.24f, 1.5f, 1.3f);
                    for (int i = 0; i < 4; i++)
                    {   // patas con pie, para que no parezcan ruedas
                        float px = i % 2 == 0 ? -0.75f : 0.75f, pz = i < 2 ? 0.45f : -0.75f;
                        P(t, Caja(0.34f, 0.9f, 0.34f), lomo, px, 0.5f, pz); P(t, Caja(0.5f, 0.2f, 0.7f), oscuro, px, 0.1f, pz + 0.15f);
                    }
                    for (int i = 0; i < 4; i++) P(t, Cono(0.2f, 0.75f), piedra, 0f, 2f - i * 0.08f, 0.35f - i * 0.4f, -15f);
                    if (u.Clase == 1) { P(t, Cono(0.22f, 1.3f), ojos, -0.55f, 2f, 0.8f, 20f, 0f, 35f); P(t, Cono(0.22f, 1.3f), ojos, 0.55f, 2f, 0.8f, 20f, 0f, -35f); t.localScale = Vector3.one * 1.9f; }
                    break;
                }
                case TipoDeUnidad.Ingenio:
                    for (int i = 0; i < 3; i++) { float a = i * 2.0944f; P(t, Palo(0.07f, 1f), oscuro, Mathf.Cos(a) * 0.35f, 0.42f, Mathf.Sin(a) * 0.35f, Mathf.Sin(a) * 28f, 0f, -Mathf.Cos(a) * 28f); }
                    P(t, Caja(0.6f, 0.45f, 0.7f), cb, 0f, 1.05f, 0f); P(t, Palo(0.11f, 0.8f), piedra, 0f, 1.1f, 0.65f, 90f); P(t, Bola(0.12f), luz, 0f, 1.4f, 0f);
                    break;
            }
            if (u.Tipo == TipoDeUnidad.Heroe)
                c.Anillo = KitDeEnemigo.Pieza(c.Raiz, "Anillo", MallaProcedural.Anillo(1.05f, 0.09f, 24), luz, new Vector3(0f, 0.08f, 0f)).transform;
        }

        // El jugador se distingue con un segundo aro blanco.
        public void Marcar(Unidad u)
        {
            if (!Cuerpos.TryGetValue(u.Id, out var c)) return;
            KitDeEnemigo.Pieza(c.Raiz, "Yo", MallaProcedural.Anillo(1.4f, 0.07f, 28), Mat(Color.white, 1.5f), new Vector3(0f, 0.09f, 0f));
        }

        public void Sincronizar(float dt)
        {
            foreach (var par in Cuerpos) par.Value.Usado = false;
            foreach (var u in sim.Unidades)
            {
                if (!Cuerpos.TryGetValue(u.Id, out var c))
                {
                    c = new Cuerpo { Raiz = new GameObject(u.Tipo + "_" + u.Id).transform };
                    c.Raiz.SetParent(transform, false);
                    c.Modelo = KitDeEnemigo.Nodo(c.Raiz, "m", Vector3.zero);
                    c.Raiz.position = c.Anterior = V(u.Pos);
                    ArmarCuerpo(c, u);
                    Cuerpos[u.Id] = c;
                }
                c.Usado = true;
                bool visible = u.Viva && (!Observador.HasValue || sim.Visible(u, Observador.Value));
                if (c.Raiz.gameObject.activeSelf != visible) c.Raiz.gameObject.SetActive(visible);
                if (!visible) continue;
                var p = V(u.Pos);
                float movido = (p - c.Raiz.position).magnitude;
                c.Raiz.position = p;
                if (u.EsEstructura) continue;
                if (u.Mira.sqrMagnitude > 0.01f) c.Modelo.rotation = Quaternion.Slerp(c.Modelo.rotation, Quaternion.LookRotation(V(u.Mira)), Mathf.Clamp01(dt * 12f));
                c.Paso += movido * 3.2f;
                c.Golpe = Mathf.Max(0f, c.Golpe - dt * 5f);
                c.Modelo.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(c.Paso)) * (movido > 0.001f ? 0.14f : 0f), 0f) + c.Raiz.InverseTransformDirection(c.Modelo.forward) * (c.Golpe * 0.35f);
            }
            sobran.Clear();
            foreach (var par in Cuerpos) if (!par.Value.Usado) sobran.Add(par.Key);
            foreach (var id in sobran) { Destroy(Cuerpos[id].Raiz.gameObject); Cuerpos.Remove(id); }
            Proyectiles();
            Zonas();
            Animar(dt);
        }

        void Proyectiles()
        {
            foreach (var p in sim.Proyectiles)
            {
                if (!balas.TryGetValue(p, out var t))
                {
                    var color = p.Origen is UnidadHeroe h ? h.Datos.Color : DatosMoba.ColoresDeBando[(int)p.Bando];
                    float r = p.Habilidad != null ? Mathf.Max(0.35f, p.Radio * 0.6f) : p.Origen.Tipo == TipoDeUnidad.Torre ? 0.45f : p.Origen.Tipo == TipoDeUnidad.Heroe ? 0.22f : 0.14f;
                    t = KitDeEnemigo.Pieza(transform, "bala", Bola(1f), Mat(color, 2.6f), V(p.Pos), null, Vector3.one * r).transform;
                    balas[p] = t;
                }
                float alto = p.Origen.Tipo == TipoDeUnidad.Torre ? Mathf.Lerp(0.9f, 5.8f, Mathf.Clamp01(Vector2.Distance(p.Pos, p.Sigue != null ? p.Sigue.Pos : p.Pos) / 10f)) : 1.1f;
                t.position = V(p.Pos, alto);
            }
            balasIdas.Clear();
            foreach (var par in balas) if (par.Key.Muerto || par.Key.Resta <= 0.01f && par.Key.Sigue == null) balasIdas.Add(par.Key);
            foreach (var p in balasIdas) { Destroy(balas[p].gameObject); balas.Remove(p); }
        }

        void Zonas()
        {
            foreach (var z in sim.Zonas)
            {
                if (!zonas.TryGetValue(z, out var l))
                {
                    var color = z.Origen is UnidadHeroe h ? h.Datos.Color : Color.white;
                    l = Aro("zona", color);
                    zonas[z] = l;
                }
                // Mientras avisa, el aro se cierra hacia el radio real.
                float r = z.Demora > 0f ? z.Radio * (1f + z.Demora * 0.5f) : z.Trampa ? z.Radio * 0.6f : z.Radio * (0.94f + 0.06f * Mathf.Sin(sim.Tiempo * 12f));
                Trazar(l, z.Pos, r, z.Trampa ? 0.12f : z.Demora > 0f ? 0.18f : 0.45f);
            }
            zonasIdas.Clear();
            foreach (var par in zonas) if (par.Key.Muerta) zonasIdas.Add(par.Key);
            foreach (var z in zonasIdas) { Destroy(zonas[z].gameObject); zonas.Remove(z); }
        }

        LineRenderer Aro(string nombre, Color color)
        {
            var l = new GameObject(nombre).AddComponent<LineRenderer>();
            l.transform.SetParent(transform, false);
            l.sharedMaterial = Mat(color, 2.2f);
            l.useWorldSpace = true; l.loop = true; l.positionCount = 40; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return l;
        }

        static void Trazar(LineRenderer l, Vector2 c, float r, float ancho)
        {
            l.widthMultiplier = ancho;
            for (int i = 0; i < l.positionCount; i++)
            {
                float a = i * Mathf.PI * 2f / l.positionCount;
                l.SetPosition(i, V(c, 0.25f) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r);
            }
        }

        public void Onda(Vector2 centro, float radio, Color color, float dura = 0.45f)
        {
            var f = anillos.Count > 0 ? anillos.Pop() : new Fx();
            if (f.L == null) { f.L = Aro("onda", color); f.T = f.L.transform; }
            f.L.sharedMaterial = Mat(color, 2.2f); f.L.gameObject.SetActive(true); f.L.loop = true; f.L.positionCount = 40;
            f.Queda = f.Dura = dura; f.Radio = radio; f.T.position = V(centro);
            efectos.Add(f);
        }

        public void Rayo(Vector2 a, Vector2 b, Color color)
        {
            var f = anillos.Count > 0 ? anillos.Pop() : new Fx();
            if (f.L == null) { f.L = Aro("rayo", color); f.T = f.L.transform; }
            f.L.sharedMaterial = Mat(color, 2.8f); f.L.gameObject.SetActive(true); f.L.loop = false; f.L.positionCount = 7; f.L.widthMultiplier = 0.22f;
            for (int i = 0; i < 7; i++)
            {
                var p = V(Vector2.Lerp(a, b, i / 6f), 1.2f);
                if (i > 0 && i < 6) p += Random.insideUnitSphere * 0.5f;
                f.L.SetPosition(i, p);
            }
            f.Queda = f.Dura = 0.22f; f.Radio = -1f;
            efectos.Add(f);
        }

        public void Chispas(Vector2 p, Color color, int cuantas, float fuerza, float alto = 1f)
        {
            for (int i = 0; i < cuantas && efectos.Count < 500; i++)
            {
                var f = chispas.Count > 0 ? chispas.Pop() : new Fx { Chispa = true };
                if (f.T == null) f.T = KitDeEnemigo.Pieza(transform, "chispa", Caja(0.2f, 0.2f, 0.2f), Mat(color, 2f), Vector3.zero).transform;
                f.T.gameObject.SetActive(true);
                f.T.GetComponent<MeshRenderer>().sharedMaterial = Mat(color, 2f);
                f.T.position = V(p, alto);
                var d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) + 0.4f;
                f.Vel = d * fuerza; f.Queda = f.Dura = Random.Range(0.25f, 0.6f);
                efectos.Add(f);
            }
        }

        public void Golpeo(Unidad u) { if (u != null && Cuerpos.TryGetValue(u.Id, out var c)) c.Golpe = 1f; }

        void Animar(float dt)
        {
            for (int i = efectos.Count - 1; i >= 0; i--)
            {
                var f = efectos[i];
                f.Queda -= dt;
                float k = 1f - Mathf.Clamp01(f.Queda / f.Dura);
                if (f.Chispa)
                {
                    f.Vel.y -= 14f * dt;
                    f.T.position += f.Vel * dt;
                    f.T.localScale = Vector3.one * (1f - k);
                }
                else if (f.Radio >= 0f) Trazar(f.L, new Vector2(f.T.position.x, f.T.position.z), Mathf.Max(0.3f, f.Radio * Mathf.Sqrt(k)), Mathf.Lerp(0.6f, 0.05f, k));
                if (f.Queda > 0f) continue;
                f.T.gameObject.SetActive(false);
                (f.Chispa ? chispas : anillos).Push(f);
                efectos.RemoveAt(i);
            }
        }
    }
}
