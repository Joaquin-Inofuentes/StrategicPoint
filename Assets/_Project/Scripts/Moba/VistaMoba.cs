using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;
using SP.Tropa;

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
            public MeshFilter Soldado; public ClaseDeTropa Clase; public PoseHorneada Pose;
            public (TipoDeUnidad, int, Bando, int) Forma;
        }

        public readonly Dictionary<int, Cuerpo> Cuerpos = new Dictionary<int, Cuerpo>();
        public Texture2D Plano;      // el mapa visto de arriba (tambien fondo del minimapa)

        SimMoba sim;
        // Cuerpo propio para un tipo de neutral: recibe el nodo del modelo y devuelve true si lo armo.
        public static System.Func<Transform, NeutralMoba, bool> CuerpoDeNeutral;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => CuerpoDeNeutral = null;
        public Bando? Observador;    // con valor, lo que ese bando no ve no se dibuja
        sealed class Fx { public MeshRenderer Dibujo; public Transform T; public LineRenderer L; public float Queda, Dura, Radio; public Vector3 Vel; public bool Chispa; }
        readonly List<Fx> efectos = new List<Fx>();
        readonly Stack<Fx> anillos = new Stack<Fx>(), chispas = new Stack<Fx>();
        readonly Dictionary<Proyectil, (Transform t, int serie)> balas = new Dictionary<Proyectil, (Transform, int)>(160);
        readonly Stack<Transform> balasLibres = new Stack<Transform>(160);
        readonly Stack<LineRenderer> arosDeZona = new Stack<LineRenderer>(48);
        readonly Dictionary<Zona, (LineRenderer l, int serie)> zonas = new Dictionary<Zona, (LineRenderer, int)>(48);
        readonly List<int> sobran = new List<int>();
        readonly List<Proyectil> balasIdas = new List<Proyectil>();
        readonly List<Zona> zonasIdas = new List<Zona>();

        public static Vector3 V(Vector2 p, float y = 0f) => new Vector3(p.x, y, p.y);

        // sub06: la clave de texto se armaba en cada pieza y cada bala; ahora solo la primera vez de cada color.
        static readonly Dictionary<(Color, float), Material> materiales = new Dictionary<(Color, float), Material>();

        static Material Mat(Color c, float brillo = 0f)
        {
            if (materiales.TryGetValue((c, brillo), out var m) && m != null) return m;
            return materiales[(c, brillo)] = KitDeEnemigo.Material("moba_" + ColorUtility.ToHtmlStringRGB(c) + "_" + brillo, c, 0.2f, 0f, brillo > 0f ? c * brillo : (Color?)null);
        }

        readonly Dictionary<(TipoDeUnidad, int, Bando, int), Stack<Cuerpo>> reserva = new Dictionary<(TipoDeUnidad, int, Bando, int), Stack<Cuerpo>>();

        static (TipoDeUnidad, int, Bando, int) Forma(Unidad u)
            => (u.Tipo, u.Clase, u.Bando, u is UnidadHeroe h ? h.Indice : u.Neutral != null ? u.Neutral.Id.GetHashCode() : 0);

        Cuerpo Nuevo(Unidad u)
        {
            var c = new Cuerpo { Raiz = new GameObject("Cuerpo").transform, Forma = Forma(u) };
            c.Raiz.SetParent(transform, false);
            c.Modelo = KitDeEnemigo.Nodo(c.Raiz, "m", Vector3.zero);
            ArmarCuerpo(c, u);
            return c;
        }

        Stack<Cuerpo> Reserva((TipoDeUnidad, int, Bando, int) forma)
        {
            if (!reserva.TryGetValue(forma, out var p)) reserva[forma] = p = new Stack<Cuerpo>(40);
            return p;
        }

        // Cuerpos de tropa, balas, aros y chispas se crean ahora, no en combate.
        void Precalentar()
        {
            var molde = new Unidad();
            for (int b = 0; b < 2; b++)
                for (int clase = 0; clase < 3; clase++)
                {
                    molde.Tipo = TipoDeUnidad.Tropa; molde.Bando = (Bando)b; molde.Clase = clase;
                    for (int i = 0; i < (clase == 2 ? 8 : 18); i++) { var c = Nuevo(molde); c.Raiz.gameObject.SetActive(false); Reserva(c.Forma).Push(c); }
                }
            for (int i = 0; i < 96; i++) balasLibres.Push(NuevaBala());
            for (int i = 0; i < 24; i++) { var l = Aro("zona", Color.white); l.gameObject.SetActive(false); arosDeZona.Push(l); }
            for (int i = 0; i < 64; i++) { var f = new Fx { L = Aro("onda", Color.white) }; f.T = f.L.transform; f.L.gameObject.SetActive(false); anillos.Push(f); }
            for (int i = 0; i < 260; i++) { var f = new Fx { Chispa = true, T = NuevaChispa() }; f.Dibujo = f.T.GetComponent<MeshRenderer>(); f.T.gameObject.SetActive(false); chispas.Push(f); }
            efectos.Capacity = 512;
            // Materiales de todos los colores de efecto: crear uno en combate pide memoria.
            var colores = new List<Color> { Color.white, Color.red, new Color(1f, 0.82f, 0.25f), new Color(0.4f, 1f, 0.5f), new Color(1f, 0.8f, 0.3f), new Color(1f, 0.2f, 0.1f) };
            foreach (var h in DatosMoba.Heroes) colores.Add(h.Color);
            foreach (var c in DatosMoba.ColoresDeBando) colores.Add(c);
            foreach (var c in colores) foreach (var brillo in new[] { 2f, 2.2f, 2.6f, 2.8f }) Mat(c, brillo);
        }

        Transform NuevaBala()
        {
            var t = KitDeEnemigo.Pieza(transform, "bala", Bola(1f), Mat(Color.white, 2.6f), Vector3.zero).transform;
            t.gameObject.SetActive(false);
            return t;
        }

        Transform NuevaChispa() => KitDeEnemigo.Pieza(transform, "chispa", Caja(0.2f, 0.2f, 0.2f), Mat(Color.white, 2f), Vector3.zero).transform;

        public void Armar(SimMoba s)
        {
            sim = s;
            Terreno();
            Muros();
            Via();
            Precalentar();
        }

        // ------------------------------------------------------------ escenario
        void Terreno()
        {
            const int n = 600;
            Plano = new Texture2D(n, n, TextureFormat.RGB24, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 };
            var rutas = new Vector2[MapaMoba.Carriles][];
            for (int c = 0; c < MapaMoba.Carriles; c++) rutas[c] = MapaMoba.Ruta(c, Bando.Aurora);
            var pix = new Color[n * n];
            var pasto = new Color(0.30f, 0.30f, 0.20f); var selva = new Color(0.20f, 0.19f, 0.16f); var tierra = new Color(0.50f, 0.40f, 0.27f);
            var balasto = new Color(0.27f, 0.25f, 0.23f); var piedra = new Color(0.40f, 0.41f, 0.45f);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var p = new Vector2((x + 0.5f) * MapaMoba.Lado / n, (y + 0.5f) * MapaMoba.Lado / n);
                    float ruido = Mathf.PerlinNoise(p.x * 0.17f, p.y * 0.17f), grano = Mathf.PerlinNoise(p.x * 1.3f + 9f, p.y * 1.3f);
                    float carril = float.MaxValue;
                    for (int c = 0; c < MapaMoba.Carriles; c++)
                        for (int i = 1; i < rutas[c].Length; i++)
                        {
                            Vector2 a = rutas[c][i - 1], ab = rutas[c][i] - a;
                            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                            carril = Mathf.Min(carril, (a + ab * t - p).magnitude);
                        }
                    Color col = Color.Lerp(selva, pasto, Mathf.Clamp01((14f - carril) / 7f + (ruido - 0.5f)));
                    float borde = carril + (ruido - 0.5f) * 3f;
                    if (borde < 5.5f) col = Color.Lerp(tierra, col, Mathf.Clamp01((borde - 4f) / 1.5f));
                    // Balasto de la via: parte el mapa y cruza los dos carriles.
                    float riel = MapaMoba.DistanciaAVia(p) + (grano - 0.5f) * 1.2f;
                    if (riel < 4.4f) col = Color.Lerp(balasto, col, Mathf.Clamp01((riel - 3.4f)));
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
            // Patio de cargas: contenedores apilados y cajones donde no se puede pasar.
            var bloque = MallaProcedural.Caja(Vector3.one, 0.04f);
            Material[] chapas = { Mat(new Color(0.42f, 0.2f, 0.14f)), Mat(new Color(0.16f, 0.3f, 0.34f)), Mat(new Color(0.44f, 0.34f, 0.12f)) };
            foreach (var muro in MapaMoba.Muros)
            {
                float giro = azar.Next(4) * 45f;
                var centro = V(muro.Centro);
                float largo = muro.Radio * 1.5f, ancho = muro.Radio * 0.62f;
                for (int lado = -1; lado <= 1; lado += 2)
                {
                    var p = centro + Quaternion.Euler(0f, giro, 0f) * new Vector3(0f, 0f, lado * muro.Radio * 0.38f);
                    Poner(bloque, chapas[azar.Next(3)], p + Vector3.up * 0.9f, new Vector3(largo, 1.8f, ancho), giro);
                    if (azar.Next(2) == 0) Poner(bloque, chapas[azar.Next(3)], p + Vector3.up * 2.5f, new Vector3(largo * 0.7f, 1.3f, ancho), giro);
                }
                for (int i = 0; i < 4; i++)
                {
                    float a = R(0f, 6.28f);
                    Poner(bloque, madera, centro + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * muro.Radio * 0.8f + Vector3.up * 0.4f, Vector3.one * R(0.6f, 1f), R(0f, 90f));
                }
            }
            // Bosque fuera del mapa jugable.
            for (int i = 0; i < 900; i++)
            {
                var p = new Vector2(R(-30f, 180f), R(-30f, 180f));
                if (p.x > 0.5f && p.x < 149.5f && p.y > 0.5f && p.y < 149.5f) continue;
                if (MapaMoba.DistanciaAVia(p) < 7f) continue;
                Arbol(V(p), R(1.1f, 2f));
            }
            foreach (var par in lotes)
            {
                var malla = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                malla.CombineMeshes(par.Value.ToArray(), true, true);
                KitDeEnemigo.Pieza(transform, "Vegetacion", malla, par.Key, Vector3.zero);
            }
        }

        // ------------------------------------------------------------ via, tren, senales y convoy
        Transform tren, convoy;
        readonly List<Renderer> faroles = new List<Renderer>();
        readonly List<GameObject> bultos = new List<GameObject>();
        Material farolApagado, farolPrendido;

        void Via()
        {
            var acero = Mat(new Color(0.55f, 0.57f, 0.6f)); var durmiente = Mat(new Color(0.18f, 0.12f, 0.08f));
            var via = new GameObject("Via").transform;
            via.SetParent(transform, false);
            via.SetPositionAndRotation(V(MapaMoba.PuntoDeVia(MapaMoba.LargoDeVia * 0.5f)), Quaternion.Euler(0f, 135f, 0f));
            float largo = MapaMoba.LargoDeVia + 30f;
            for (int lado = -1; lado <= 1; lado += 2) KitDeEnemigo.Pieza(via, "Riel", MallaProcedural.Caja(new Vector3(0.22f, 0.14f, largo)), acero, new Vector3(lado * 1.1f, 0.14f, 0f));
            var tabla = MallaProcedural.Caja(new Vector3(3.2f, 0.1f, 0.45f));
            var durmientes = new List<CombineInstance>();
            for (float z = -largo * 0.5f; z < largo * 0.5f; z += 1.4f) durmientes.Add(new CombineInstance { mesh = tabla, transform = Matrix4x4.Translate(new Vector3(0f, 0.05f, z)) });
            var malla = new Mesh();
            malla.CombineMeshes(durmientes.ToArray(), true, true);
            KitDeEnemigo.Pieza(via, "Durmientes", malla, durmiente, Vector3.zero);

            farolApagado = Mat(new Color(0.3f, 0.05f, 0.04f)); farolPrendido = Mat(new Color(1f, 0.15f, 0.08f), 3f);
            var poste = Mat(new Color(0.8f, 0.78f, 0.7f));
            for (int c = 0; c < MapaMoba.Carriles; c++)
                for (int i = 0; i < 4; i++)
                {
                    Vector2 cruce = MapaMoba.Cruce(c), aLoLargo = new Vector2(0.7071f, -0.7071f);
                    var p = cruce + aLoLargo * (i % 2 == 0 ? -6.5f : 6.5f) + new Vector2(0.7071f, 0.7071f) * (i < 2 ? -4f : 4f);
                    var senal = KitDeEnemigo.Nodo(transform, "Senal", V(p));
                    KitDeEnemigo.Pieza(senal, "Poste", MallaProcedural.Cilindro(0.14f, 2.6f, 7), poste, new Vector3(0f, 1.3f, 0f));
                    faroles.Add(KitDeEnemigo.Pieza(senal, "Farol", Bola(0.42f), farolApagado, new Vector3(0f, 2.8f, 0f)));
                }

            tren = new GameObject("Tren").transform;
            tren.SetParent(transform, false);
            var casco = Mat(new Color(0.13f, 0.14f, 0.17f)); var franja = Mat(new Color(0.85f, 0.62f, 0.1f)); var luz = Mat(new Color(1f, 0.9f, 0.6f), 3f);
            const int vagones = 4;
            float paso = SimMoba.LargoDeTren / vagones;
            for (int i = 0; i < vagones; i++)
            {
                float z = -paso * (i + 0.5f);
                P(tren, Caja(3.4f, 2.4f, paso - 0.8f), i == 0 ? casco : Mat(new Color(0.36f, 0.18f, 0.13f)), 0f, 1.9f, z);
                P(tren, Caja(3.5f, 0.3f, paso - 0.8f), franja, 0f, 1.4f, z);
                for (int j = -1; j <= 1; j += 2) for (int k = -1; k <= 1; k += 2) P(tren, Palo(0.55f, 0.3f), casco, j * 1.2f, 0.55f, z + k * paso * 0.32f, 0f, 0f, 90f);
            }
            P(tren, Bola(0.3f), luz, -1f, 2.2f, -0.35f); P(tren, Bola(0.3f), luz, 1f, 2.2f, -0.35f);
            tren.gameObject.SetActive(false);

            convoy = new GameObject("Convoy").transform;
            convoy.SetParent(transform, false);
            var madera = Mat(new Color(0.45f, 0.3f, 0.14f));
            P(convoy, Caja(2.6f, 0.4f, 3.4f), casco, 0f, 0.7f, 0f);
            P(convoy, Caja(1.9f, 1.3f, 1.2f), madera, 0f, 1.55f, -0.8f); P(convoy, Caja(1.5f, 1f, 1.1f), madera, 0.2f, 1.4f, 0.7f);
            P(convoy, MallaProcedural.Anillo(SimMoba.RadioDeEscolta, 0.12f, 48), franja, 0f, 0.15f, 0f);
            for (int j = -1; j <= 1; j += 2) for (int k = -1; k <= 1; k += 2) P(convoy, Palo(0.45f, 0.3f), casco, j * 1.35f, 0.45f, k * 1.2f, 0f, 0f, 90f);
            convoy.gameObject.SetActive(false);
        }

        void Escenario()
        {
            bool prendido = sim.TrenCerca && Mathf.Repeat(sim.Tiempo, 0.5f) < 0.3f;
            foreach (var f in faroles) f.sharedMaterial = prendido ? farolPrendido : farolApagado;
            bool pasa = sim.Tren == FaseDeTren.Paso;
            tren.gameObject.SetActive(pasa);
            if (pasa)
            {
                float m = sim.TrenSentido > 0 ? sim.TrenCabeza : MapaMoba.LargoDeVia - sim.TrenCabeza;
                tren.SetPositionAndRotation(V(MapaMoba.PuntoDeVia(m)), Quaternion.Euler(0f, sim.TrenSentido > 0 ? 135f : -45f, 0f));
            }
            convoy.gameObject.SetActive(sim.ConvoyActivo);
            if (sim.ConvoyActivo) convoy.SetPositionAndRotation(V(sim.ConvoyPos), Quaternion.Euler(0f, 45f, 0f));
            while (bultos.Count < sim.Obstaculos.Count)
            {
                var g = KitDeEnemigo.Pieza(transform, "Bulto", MallaProcedural.Caja(new Vector3(1.4f, 1.3f, 1.4f), 0.1f), Mat(new Color(0.5f, 0.36f, 0.16f)), Vector3.zero).gameObject;
                bultos.Add(g);
            }
            for (int i = 0; i < bultos.Count; i++)
            {
                bool si = i < sim.Obstaculos.Count && (!Observador.HasValue || sim.Visible(sim.Obstaculos[i].Pos, Observador.Value));
                bultos[i].SetActive(si);
                if (si) { var o = sim.Obstaculos[i]; bultos[i].transform.position = V(o.Pos, 0.65f); bultos[i].transform.localScale = Vector3.one * Mathf.Clamp(o.Radio, 0.8f, 1.4f); }
            }
        }

        // ------------------------------------------------------------ cuerpos
        static void P(Transform t, Mesh m, Material mat, float x, float y, float z, float rx = 0f, float ry = 0f, float rz = 0f)
            => KitDeEnemigo.Pieza(t, "p", m, mat, new Vector3(x, y, z), new Vector3(rx, ry, rz));

        // Mallas compartidas por forma y medida.
        static readonly Dictionary<(int, float, float, float), Mesh> mallas = new Dictionary<(int, float, float, float), Mesh>();
        static Mesh Cacheada((int, float, float, float) clave, System.Func<Mesh> armar)
        {
            if (!mallas.TryGetValue(clave, out var m) || m == null) mallas[clave] = m = armar();
            return m;
        }
        static Mesh Bola(float r) => Cacheada((0, r, 0f, 0f), () => MallaProcedural.Revolucion(8, new Vector2(0f, -r), new Vector2(r * 0.75f, -r * 0.65f), new Vector2(r, 0f), new Vector2(r * 0.75f, r * 0.65f), new Vector2(0f, r)));
        static Mesh Cono(float r, float alto) => Cacheada((1, r, alto, 0f), () => MallaProcedural.TroncoDeCono(r, 0.02f, alto, 8));
        static Mesh Caja(float x, float y, float z) => Cacheada((2, x, y, z), () => MallaProcedural.Caja(new Vector3(x, y, z), Mathf.Min(x, Mathf.Min(y, z)) * 0.2f));
        static Mesh Palo(float r, float alto) => Cacheada((3, r, alto, 0f), () => MallaProcedural.Cilindro(r, alto, 7));

        static readonly ClaseDeTropa[] ClaseDeHeroe = { ClaseDeTropa.Explorador, ClaseDeTropa.Asalto, ClaseDeTropa.Explorador, ClaseDeTropa.Francotirador, ClaseDeTropa.Medico,
            ClaseDeTropa.Fusilero, ClaseDeTropa.Asalto, ClaseDeTropa.Asalto };

        // Cuerpo comun de tropa y heroes: las mallas horneadas del soldado original, cambiadas por cuadro segun lo caminado.
        static void Vestir(Cuerpo c, ClaseDeTropa clase, Color color, float ancho = 1f)
        {
            var quieto = HornoDeSoldados.Malla(clase, PoseHorneada.Quieto);
            if (quieto == null) return;
            c.Clase = clase;
            c.Soldado = KitDeEnemigo.Pieza(c.Modelo, "Soldado", quieto, HornoDeSoldados.Uniforme(Color.Lerp(color, Color.white, 0.35f)), Vector3.zero, null, new Vector3(ancho, 1f, ancho)).GetComponent<MeshFilter>();
            for (int i = 0; i < HornoDeSoldados.Pasos; i++) HornoDeSoldados.Malla(clase, PoseHorneada.Paso0 + i);   // se hornea al armar, no en combate
            HornoDeSoldados.Malla(clase, PoseHorneada.Golpe);
        }

        void ArmarHeroe(Cuerpo cuerpo, UnidadHeroe h)
        {
            var t = cuerpo.Modelo;
            var c = Mat(h.Datos.Color); var luz = Mat(h.Datos.Color, 2.2f);
            var hierro = Mat(new Color(0.4f, 0.43f, 0.48f)); var cuero = Mat(new Color(0.22f, 0.15f, 0.11f));
            float ancho = h.Indice == 1 || h.Indice == 6 ? 0.95f : h.Indice == 2 ? 0.55f : 0.68f;
            Vestir(cuerpo, ClaseDeHeroe[h.Indice % ClaseDeHeroe.Length], h.Datos.Color, ancho > 0.9f ? 1.25f : 1f);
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
                case 3: // Vigia: capucha, lanzabengalas y reflector a la espalda
                    P(t, Cono(0.36f, 0.6f), c, 0f, 2.05f, -0.08f, -20f);
                    P(t, Palo(0.14f, 0.7f), hierro, 0.55f, 1.1f, 0.45f, 90f); P(t, Bola(0.13f), luz, 0.55f, 1.1f, 0.85f);
                    P(t, Palo(0.05f, 1.1f), hierro, -0.3f, 1.9f, -0.35f); P(t, Palo(0.34f, 0.3f), cuero, -0.3f, 2.5f, -0.3f, 75f); P(t, Bola(0.2f), luz, -0.3f, 2.52f, -0.12f); break;
                case 4: // Savia: hojas y baston con brote
                    for (int i = 0; i < 5; i++) { float a = i * 1.2566f; P(t, Bola(0.19f), c, Mathf.Cos(a) * 0.27f, 1.98f, Mathf.Sin(a) * 0.27f); }
                    P(t, MallaProcedural.TroncoDeCono(0.55f, 0.32f, 0.7f, 9), c, 0f, 0.55f, 0f);
                    P(t, Palo(0.06f, 2.1f), cuero, 0.62f, 1.1f, 0.1f); P(t, Bola(0.24f), luz, 0.62f, 2.25f, 0.1f); break;
                case 5: // Aguja: gorra, chaleco, banderin y farol de senales
                    P(t, Palo(0.34f, 0.22f), cuero, 0f, 2.03f, 0f); P(t, Caja(0.4f, 0.06f, 0.26f), cuero, 0f, 1.95f, 0.3f);
                    P(t, Caja(ancho + 0.04f, 0.12f, 0.5f), luz, 0f, 1.28f, 0f); P(t, Caja(ancho + 0.04f, 0.12f, 0.5f), luz, 0f, 0.95f, 0f);
                    P(t, Palo(0.05f, 1.7f), cuero, -0.64f, 1.35f, 0.1f); P(t, Caja(0.06f, 0.45f, 0.7f), c, -0.64f, 2f, 0.45f);
                    P(t, Caja(0.3f, 0.42f, 0.3f), hierro, 0.66f, 0.82f, 0.2f); P(t, Bola(0.17f), luz, 0.66f, 0.84f, 0.2f); break;
                case 6: // Lastre: casco, arnes y un cajon a la espalda
                    P(t, Bola(0.3f), c, 0f, 1.93f, 0f); P(t, Palo(0.34f, 0.06f), c, 0f, 1.9f, 0f);
                    P(t, Caja(0.95f, 0.95f, 0.7f), cuero, 0f, 1.45f, -0.62f); P(t, Caja(1f, 0.1f, 0.74f), luz, 0f, 1.45f, -0.62f);
                    P(t, Caja(0.14f, 0.85f, 0.5f), hierro, -0.28f, 1.15f, 0.02f); P(t, Caja(0.14f, 0.85f, 0.5f), hierro, 0.28f, 1.15f, 0.02f);
                    P(t, Caja(0.3f, 0.3f, 0.3f), hierro, -0.62f, 0.8f, 0.15f); P(t, Caja(0.3f, 0.3f, 0.3f), hierro, 0.62f, 0.8f, 0.15f); break;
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
                    ArmarHeroe(c, (UnidadHeroe)u);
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
                        // El soldado de siempre: de choque con escudo, o tirador con fusil.
                        Vestir(c, u.Clase == 0 ? ClaseDeTropa.Asalto : ClaseDeTropa.Fusilero, bando);
                        if (u.Clase == 0) { P(t, Caja(0.62f, 0.95f, 0.07f), cb, -0.12f, 1.05f, 0.48f); P(t, Caja(0.3f, 0.08f, 0.05f), luz, -0.12f, 1.3f, 0.52f); }
                        else P(t, Caja(0.07f, 0.1f, 0.8f), oscuro, 0.08f, 1.28f, 0.5f);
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
                    if (CuerpoDeNeutral != null && CuerpoDeNeutral(t, u.Neutral)) break;
                    // Chatarrero: encorvado, con la carretilla de chapas que se le saca al vencerlo.
                    var trapo = Mat(new Color(0.45f, 0.38f, 0.22f)); var chapa = Mat(new Color(0.55f, 0.45f, 0.3f));
                    var ojos = Mat(new Color(1f, 0.75f, 0.1f), 2.5f);
                    P(t, Caja(0.9f, 1f, 0.6f), trapo, 0f, 1.05f, 0f, 18f); P(t, Bola(0.3f), oscuro, 0f, 1.75f, 0.2f);
                    P(t, Caja(0.34f, 0.08f, 0.06f), ojos, 0f, 1.78f, 0.48f);
                    P(t, Caja(0.26f, 0.6f, 0.3f), oscuro, -0.26f, 0.3f, 0f); P(t, Caja(0.26f, 0.6f, 0.3f), oscuro, 0.26f, 0.3f, 0f);
                    P(t, Caja(1f, 0.5f, 0.7f), oscuro, 0f, 0.55f, 1.05f); P(t, Palo(0.22f, 1.1f), piedra, 0f, 0.22f, 1.05f, 0f, 0f, 90f);
                    for (int i = 0; i < 4; i++) P(t, Caja(0.35f, 0.3f, 0.3f), chapa, -0.3f + i % 2 * 0.55f, 0.95f + i / 2 * 0.22f, 1.05f, 0f, i * 25f, i * 12f);
                    break;
                }
                case TipoDeUnidad.Ingenio:
                    if (u.Clase == 1)
                    {   // senuelo de lata
                        P(t, Palo(0.08f, 1f), oscuro, 0f, 0.5f, 0f); P(t, Palo(0.42f, 0.8f), cb, 0f, 1.3f, 0f);
                        P(t, Palo(0.26f, 0.4f), piedra, 0f, 1.95f, 0f); P(t, Caja(1.3f, 0.08f, 0.08f), oscuro, 0f, 1.45f, 0f); break;
                    }
                    for (int i = 0; i < 3; i++) { float a = i * 2.0944f; P(t, Palo(0.07f, 1f), oscuro, Mathf.Cos(a) * 0.35f, 0.42f, Mathf.Sin(a) * 0.35f, Mathf.Sin(a) * 28f, 0f, -Mathf.Cos(a) * 28f); }
                    P(t, Caja(0.6f, 0.45f, 0.7f), cb, 0f, 1.05f, 0f); P(t, Palo(0.11f, 0.8f), piedra, 0f, 1.1f, 0.65f, 90f); P(t, Bola(0.12f), luz, 0f, 1.4f, 0f);
                    break;
            }
            if (u.Tipo == TipoDeUnidad.Heroe)
                c.Anillo = KitDeEnemigo.Pieza(c.Raiz, "Anillo", MallaProcedural.Anillo(1.05f, 0.09f, 24), luz, new Vector3(0f, 0.08f, 0f)).transform;
        }

        // El jugador se distingue con un segundo aro blanco. Es uno solo: en un relevo cambia de heroe.
        Transform marca;
        public Transform Marca => marca;
        public void Marcar(Unidad u)
        {
            if (!Cuerpos.TryGetValue(u.Id, out var c)) return;
            if (marca == null) marca = KitDeEnemigo.Pieza(c.Raiz, "Yo", MallaProcedural.Anillo(1.4f, 0.07f, 28), Mat(Color.white, 1.5f), Vector3.zero).transform;
            marca.SetParent(c.Raiz, false);
            marca.localPosition = new Vector3(0f, 0.09f, 0f);
        }

        public bool Suave;   // en red la simulacion va a pasos fijos: el dibujo persigue la posicion
        public void Sincronizar(float dt)
        {
            foreach (var par in Cuerpos) par.Value.Usado = false;
            foreach (var u in sim.Unidades)
            {
                if (!Cuerpos.TryGetValue(u.Id, out var c))
                {
                    var libres = Reserva(Forma(u));
                    c = libres.Count > 0 ? libres.Pop() : Nuevo(u);
                    c.Golpe = c.Paso = 0f; c.Modelo.localPosition = Vector3.zero;
                    c.Raiz.position = c.Anterior = V(u.Pos);
                    c.Raiz.gameObject.SetActive(true);
                    Cuerpos[u.Id] = c;
                }
                c.Usado = true;
                bool visible = u.Viva && (!Observador.HasValue || sim.Visible(u, Observador.Value));
                if (c.Raiz.gameObject.activeSelf != visible) c.Raiz.gameObject.SetActive(visible);
                if (!visible) continue;
                var p = V(u.Pos);
                if (Suave && (p - c.Raiz.position).sqrMagnitude < 16f) p = Vector3.Lerp(c.Raiz.position, p, 1f - Mathf.Exp(-22f * dt));
                float movido = (p - c.Raiz.position).magnitude;
                c.Raiz.position = p;
                if (u.EsEstructura) continue;
                if (u.Mira.sqrMagnitude > 0.01f) c.Modelo.rotation = Quaternion.Slerp(c.Modelo.rotation, Quaternion.LookRotation(V(u.Mira)), Mathf.Clamp01(dt * 12f));
                c.Paso += movido * 3.2f;
                c.Golpe = Mathf.Max(0f, c.Golpe - dt * 5f);
                if (c.Soldado != null)
                {
                    var pose = c.Golpe > 0.25f ? PoseHorneada.Golpe : movido > 0.001f ? PoseHorneada.Paso0 + (int)Mathf.Repeat(c.Paso, HornoDeSoldados.Pasos) : PoseHorneada.Quieto;
                    if (pose != c.Pose) { c.Pose = pose; c.Soldado.sharedMesh = HornoDeSoldados.Malla(c.Clase, pose); }
                }
                c.Modelo.localPosition = new Vector3(0f, c.Soldado == null && movido > 0.001f ? Mathf.Abs(Mathf.Sin(c.Paso)) * 0.14f : 0f, 0f) + c.Raiz.InverseTransformDirection(c.Modelo.forward) * (c.Golpe * 0.35f);
            }
            sobran.Clear();
            foreach (var par in Cuerpos) if (!par.Value.Usado) sobran.Add(par.Key);
            foreach (var id in sobran)
            {
                var c = Cuerpos[id];
                Cuerpos.Remove(id);
                if (marca != null && marca.parent == c.Raiz) marca.SetParent(transform, false);
                c.Raiz.gameObject.SetActive(false);
                Reserva(c.Forma).Push(c);
            }
            Proyectiles();
            Zonas();
            Escenario();
            Animar(dt);
        }

        // Lo del otro bando que nadie propio alcanza a ver no se dibuja.
        public bool Oculto(Bando b, Vector2 p) => Observador.HasValue && b != Observador.Value && !sim.Visible(p, Observador.Value);

        void Proyectiles()
        {
            foreach (var p in sim.Proyectiles)
            {
                Transform t;
                if (!balas.TryGetValue(p, out var bala) || bala.serie != p.Serie)
                {
                    var color = p.Origen is UnidadHeroe h ? h.Datos.Color : DatosMoba.ColoresDeBando[(int)p.Bando];
                    float r = p.Habilidad != null ? Mathf.Max(0.35f, p.Radio * 0.6f) : p.Origen.Tipo == TipoDeUnidad.Torre ? 0.45f : p.Origen.Tipo == TipoDeUnidad.Heroe ? 0.22f : 0.14f;
                    t = bala.t != null ? bala.t : balasLibres.Count > 0 ? balasLibres.Pop() : NuevaBala();
                    t.GetComponent<MeshRenderer>().sharedMaterial = Mat(color, 2.6f);
                    t.localScale = Vector3.one * r;
                    balas[p] = (t, p.Serie);
                }
                else t = bala.t;
                float alto = p.Origen.Tipo == TipoDeUnidad.Torre ? Mathf.Lerp(0.9f, 5.8f, Mathf.Clamp01(Vector2.Distance(p.Pos, p.Sigue != null ? p.Sigue.Pos : p.Pos) / 10f)) : 1.1f;
                t.position = V(p.Pos, alto);
                t.gameObject.SetActive(!Oculto(p.Bando, p.Pos));
            }
            balasIdas.Clear();
            foreach (var par in balas) if (par.Key.Serie != par.Value.serie || par.Key.Muerto || par.Key.Resta <= 0.01f && par.Key.Sigue == null) balasIdas.Add(par.Key);
            foreach (var p in balasIdas) { var t = balas[p].t; t.gameObject.SetActive(false); balasLibres.Push(t); balas.Remove(p); }
        }

        void Zonas()
        {
            foreach (var z in sim.Zonas)
            {
                LineRenderer l;
                if (!zonas.TryGetValue(z, out var aro) || aro.serie != z.Serie)
                {
                    var color = z.Origen is UnidadHeroe h ? h.Datos.Color : Color.white;
                    l = aro.l != null ? aro.l : arosDeZona.Count > 0 ? arosDeZona.Pop() : Aro("zona", color);
                    l.sharedMaterial = Mat(color, 2.2f); l.gameObject.SetActive(true);
                    zonas[z] = (l, z.Serie);
                }
                else l = aro.l;
                // Mientras avisa, el aro se cierra hacia el radio real.
                float r = z.Demora > 0f ? z.Radio * (1f + z.Demora * 0.5f) : z.Trampa ? z.Radio * 0.6f : z.Radio * (0.94f + 0.06f * Mathf.Sin(sim.Tiempo * 12f));
                Trazar(l, z.Pos, r, z.Trampa ? 0.12f : z.Demora > 0f ? 0.18f : 0.45f);
                l.enabled = !Oculto(z.Bando, z.Pos);
            }
            zonasIdas.Clear();
            foreach (var par in zonas) if (par.Key.Muerta || par.Key.Serie != par.Value.serie) zonasIdas.Add(par.Key);
            foreach (var z in zonasIdas) { var l = zonas[z].l; l.gameObject.SetActive(false); arosDeZona.Push(l); zonas.Remove(z); }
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
                if (f.T == null) { f.T = NuevaChispa(); f.Dibujo = f.T.GetComponent<MeshRenderer>(); }
                f.T.gameObject.SetActive(true);
                f.Dibujo.sharedMaterial = Mat(color, 2f);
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
