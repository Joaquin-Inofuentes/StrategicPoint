using System.Collections.Generic;
using SP.Combat;
using SP.Dominio;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // CB-34: mastil con tela ondeante, anillo del dueno en el radio de captura, arco de progreso y columna de luz visible de
    // lejos. P5.7.
    public sealed class CB34_Bandera : EfectoDeCampo
    {
        public const float AlturaDelMastil = 5f, AlturaDeColumna = 16f;
        const int Columnas = 10, Filas = 5;
        const float Ancho = 2.2f, Alto = 1.3f;

        public override string Codigo => "CB-34";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(100, 8, 300f);
        public override int Instancias => banderas.Count;

        sealed class Bandera
        {
            public Transform Mastil, Raiz;
            public Mesh Tela, Arco;
            public readonly Vector3[] Vertices = new Vector3[(Columnas + 1) * (Filas + 1)];
            public MeshRenderer Palo, Lienzo, Anillo, Progreso, Columna;
            public TeamId? Dueno;
            public float Avance, Reloj;
            public int[] Triangulos;
        }

        // Mastiles pedidos: sobreviven a apagar y encender el efecto (y a pedirlos antes de que exista el director).
        static readonly Dictionary<int, Transform> mastiles = new Dictionary<int, Transform>();
        static Mesh columna, palo;

        readonly Dictionary<int, Bandera> banderas = new Dictionary<int, Bandera>(8);

        public static void Crear(Transform mastil, int id)
        {
            if (mastil == null) return;
            mastiles[id] = mastil;
            DirectorDeEfectos.Efecto<CB34_Bandera>()?.Izar(mastil, id);
        }

        // dueno null = neutral; progreso de captura 0..1.
        public static void Estado(int id, TeamId? dueno, float progreso) => DirectorDeEfectos.Efecto<CB34_Bandera>()?.Actualizar(id, dueno, progreso);

        public static Color ColorDe(TeamId? dueno) =>
            dueno == null ? PaletaDeCampo.Ceniza : dueno == TeamId.Player ? PaletaDeCampo.Aliado : PaletaDeCampo.Enemigo;

        public Color ColorDeBandera(int id) => banderas.TryGetValue(id, out var b) ? ColorDe(b.Dueno) : Color.clear;
        public float AvanceDeBandera(int id) => banderas.TryGetValue(id, out var b) ? b.Avance : 0f;

        protected override void AlIniciar()
        {
            foreach (var par in mastiles)
                if (par.Value != null) Izar(par.Value, par.Key);
        }

        protected override void AlApagar()
        {
            foreach (var b in banderas.Values) Soltar(b);
            banderas.Clear();
        }

        static void Soltar(Bandera b)
        {
            if (b.Raiz != null) Destruir(b.Raiz.gameObject);
            Destruir(b.Tela);
            Destruir(b.Arco);
        }

        void Izar(Transform mastil, int id)
        {
            if (banderas.TryGetValue(id, out var vieja)) { Soltar(vieja); banderas.Remove(id); }
            if (banderas.Count >= Tope.Instancias) return;
            var b = new Bandera { Mastil = mastil, Raiz = new GameObject("SP_Bandera" + id).transform, Reloj = id * 1.7f };
            b.Raiz.SetParent(Raiz, false);
            b.Raiz.position = mastil.position;
            var opaco = FabricaDeParticulas.Material(false, null, (int)RenderQueue.Transparent - 40);

            var poste = MallasDeMando.Pieza(b.Raiz, "Mastil", Palo(), opaco, out b.Palo);
            poste.localScale = new Vector3(0.09f, AlturaDelMastil, 0.09f);
            MallasDeMando.Pintar(b.Palo, new Color(0.18f, 0.18f, 0.19f));

            b.Tela = new Mesh { name = "SP_Tela", hideFlags = HideFlags.HideAndDontSave };
            b.Tela.MarkDynamic();
            var colores = new Color[b.Vertices.Length];
            var tri = new int[Columnas * Filas * 12];   // las dos caras
            for (int i = 0; i < colores.Length; i++) colores[i] = Color.white;
            int n = 0;
            for (int y = 0; y < Filas; y++)
                for (int x = 0; x < Columnas; x++)
                {
                    int a = y * (Columnas + 1) + x, c = a + Columnas + 1;
                    tri[n++] = a; tri[n++] = c; tri[n++] = c + 1; tri[n++] = a; tri[n++] = c + 1; tri[n++] = a + 1;
                    tri[n++] = a; tri[n++] = c + 1; tri[n++] = c; tri[n++] = a; tri[n++] = a + 1; tri[n++] = c + 1;
                }
            Ondear(b);
            b.Tela.colors = colores;
            b.Tela.triangles = tri;
            b.Tela.bounds = new Bounds(new Vector3(Ancho * 0.5f, AlturaDelMastil - Alto * 0.5f, 0f), new Vector3(Ancho, Alto + 0.4f, 1f));
            MallasDeMando.Pieza(b.Raiz, "Tela", b.Tela, opaco, out b.Lienzo);

            var anillo = MallasDeMando.Pieza(b.Raiz, "AnilloDelDueno", MallasDeMando.Anillo, opaco, out b.Anillo);
            anillo.localPosition = Vector3.up * 0.05f;
            anillo.localScale = new Vector3(ReglasDeDominio.RadioDeCaptura, 1f, ReglasDeDominio.RadioDeCaptura);

            b.Arco = MallasDeMando.CrearAnillo(0.6f);
            b.Triangulos = b.Arco.triangles;
            var arco = MallasDeMando.Pieza(b.Raiz, "Progreso", b.Arco, opaco, out b.Progreso);
            arco.localPosition = Vector3.up * 0.08f;
            arco.localScale = new Vector3(2.4f, 1f, 2.4f);

            MallasDeMando.Pieza(b.Raiz, "Columna", Columna(), FabricaDeParticulas.Material(true), out b.Columna);

            banderas[id] = b;
            Pintar(b);
            ContarDisparo();
        }

        void Actualizar(int id, TeamId? dueno, float progreso)
        {
            if (!banderas.TryGetValue(id, out var b)) return;
            progreso = Mathf.Clamp01(progreso);
            if (b.Dueno == dueno && Mathf.Abs(b.Avance - progreso) < 0.005f) return;
            b.Dueno = dueno;
            b.Avance = progreso;
            Pintar(b);
        }

        void Pintar(Bandera b)
        {
            var color = ColorDe(b.Dueno);
            MallasDeMando.Pintar(b.Lienzo, color);
            var suave = color;
            suave.a = 0.6f;
            MallasDeMando.Pintar(b.Anillo, suave);
            suave.a = 0.22f;
            MallasDeMando.Pintar(b.Columna, suave);
            // Arco: con dueno, cuanto control le queda; neutral, cuanto lleva la toma.
            int cuadros = Mathf.RoundToInt(b.Avance * MallasDeMando.Segmentos);
            b.Progreso.enabled = cuadros > 0 && !(b.Dueno.HasValue && cuadros >= MallasDeMando.Segmentos);
            b.Arco.SetTriangles(b.Triangulos, 0, cuadros * 6, 0, false);
            MallasDeMando.Pintar(b.Progreso, b.Dueno.HasValue ? color : PaletaDeCampo.Objetivo);
        }

        protected override void AlTick(float dt)
        {
            foreach (var b in banderas.Values)
            {
                if (b.Mastil == null || b.Raiz == null) continue;
                b.Raiz.position = b.Mastil.position;
                if (!EnRango(b.Mastil.position)) continue;
                b.Reloj += dt;
                Ondear(b);
            }
        }

        static void Ondear(Bandera b)
        {
            for (int y = 0; y <= Filas; y++)
                for (int x = 0; x <= Columnas; x++)
                {
                    float u = (float)x / Columnas;
                    float onda = Mathf.Sin(u * 7f - b.Reloj * 5f + y * 0.5f) * 0.22f * u;
                    b.Vertices[y * (Columnas + 1) + x] = new Vector3(u * Ancho, AlturaDelMastil - Alto + (float)y / Filas * Alto - 0.12f * u * u, onda);
                }
            b.Tela.vertices = b.Vertices;
        }

        // Tubo de radio 1 y alto 1; la columna se desvanece hacia arriba.
        static Mesh Tubo(string nombre, int lados, float radio, float alto, bool desvanece)
        {
            var v = new Vector3[(lados + 1) * 2];
            var c = new Color[v.Length];
            var t = new int[lados * 12];
            for (int i = 0; i <= lados; i++)
            {
                float a = i * Mathf.PI * 2f / lados;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radio;
                v[i * 2] = dir;
                v[i * 2 + 1] = dir + Vector3.up * alto;
                c[i * 2] = Color.white;
                c[i * 2 + 1] = desvanece ? new Color(1f, 1f, 1f, 0f) : Color.white;
                if (i == lados) break;
                int b = i * 2, n = i * 12;
                t[n] = b; t[n + 1] = b + 1; t[n + 2] = b + 3; t[n + 3] = b; t[n + 4] = b + 3; t[n + 5] = b + 2;
                t[n + 6] = b; t[n + 7] = b + 3; t[n + 8] = b + 1; t[n + 9] = b; t[n + 10] = b + 2; t[n + 11] = b + 3;
            }
            var m = new Mesh { name = nombre, hideFlags = HideFlags.HideAndDontSave, vertices = v, colors = c, triangles = t };
            m.RecalculateBounds();
            return m;
        }

        static Mesh Columna() => columna != null ? columna : columna = Tubo("SP_ColumnaDeBandera", 16, 0.4f, AlturaDeColumna, true);
        static Mesh Palo() => palo != null ? palo : palo = Tubo("SP_Mastil", 8, 1f, 1f, false);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Olvidar() => mastiles.Clear();
    }
}
