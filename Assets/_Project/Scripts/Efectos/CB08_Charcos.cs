using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SP.Efectos
{
    // CB-08: charcos reactivos (P2.14). Los sitios los pone el vestido de contexto (P2.4) con AgregarSitio. Ondas por
    // parametros (SP_Charco), salpicadura y ruido al cruzarlos y reflejo de los fogonazos cercanos.
    public sealed class CB08_Charcos : EfectoDeCampo
    {
        public const float RadioDeRuido = 8f, RadioDeReflejo = 14f;
        public const int MaximoDeSitios = 64, Ondas = 4;

        public override string Codigo => "CB-08";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(120, 40, 60f);
        public override int Instancias => pool != null ? pool.Activos : 0;
        public int Cruces { get; private set; }
        public int Sitios => sitios.Count;

        struct Pedido
        {
            public Vector3 Centro;
            public float Radio;
            public Scene Escena;
        }

        sealed class Sitio
        {
            public Vector3 Centro, Normal;
            public float Radio, Giro, Destello, Llovizna;
            public int Zona, Proxima;
            public Charco Vista;
            public readonly Vector4[] Onda = new Vector4[Ondas];   // uv.x, uv.y, edad, fuerza
        }

        sealed class Charco
        {
            public GameObject Objeto;
            public MeshRenderer Render;
        }

        struct Paso
        {
            public Vector3 Ultimo;
            public float Ruido;
        }

        static readonly List<Pedido> pedidos = new List<Pedido>(MaximoDeSitios);
        static readonly int[] IdOnda = { Shader.PropertyToID("_Onda0"), Shader.PropertyToID("_Onda1"), Shader.PropertyToID("_Onda2"), Shader.PropertyToID("_Onda3") };
        static readonly int IdDestello = Shader.PropertyToID("_Destello");
        static readonly int IdColor = Shader.PropertyToID("_BaseColor");
        static Mesh disco;
        static Material material;

        readonly List<Sitio> sitios = new List<Sitio>(MaximoDeSitios);
        readonly Dictionary<Component, Paso> adentro = new Dictionary<Component, Paso>();
        readonly System.Random azar = new System.Random(801);
        readonly MaterialPropertyBlock bloque = new MaterialPropertyBlock();
        PoolDeCampo<Charco> pool;
        EmisorDeVehiculo salpicadura;
        int leidos;
        float hastaVer;

        // Se puede llamar en cualquier momento (tambien antes de que exista el director).
        public static void AgregarSitio(Vector3 centro, float radio)
        {
            var escena = SceneManager.GetActiveScene();
            // Los sitios de una escena anterior no se arrastran a la nueva (antes de que el efecto los lea).
            if (pedidos.Count > 0 && pedidos[0].Escena != escena) pedidos.Clear();
            if (pedidos.Count < MaximoDeSitios && radio > 0f) pedidos.Add(new Pedido { Centro = centro, Radio = radio, Escena = escena });
        }

        // Al cambiar de escena o rehacer el vestido.
        public static void QuitarSitios()
        {
            pedidos.Clear();
            DirectorDeEfectos.Efecto<CB08_Charcos>()?.Vaciar();
        }

        protected override void AlIniciar()
        {
            leidos = 0;
            hastaVer = 0f;
            pool = new PoolDeCampo<Charco>(Tope.Instancias, CrearCharco,
                c => c.Objeto.SetActive(true),
                c => { if (c.Objeto != null) c.Objeto.SetActive(false); });
            salpicadura = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Salpicadura", Maximo = 120, VidaMin = 0.25f, VidaMax = 0.55f, TamanoMin = 0.06f, TamanoMax = 0.14f, Color = new Color(0.5f, 0.6f, 0.68f, 0.8f), Gravedad = 1.2f });
            Escuchar<ShotFiredEvent>(AlDisparar);
        }

        protected override void AlTick(float dt)
        {
            while (leidos < pedidos.Count) Sumar(pedidos[leidos++]);
            if (sitios.Count == 0) return;
            hastaVer -= dt;
            if (hastaVer <= 0f)
            {
                hastaVer = 0.5f;
                Mostrar();
            }
            Cruzar(dt);
            bool llueve = Contexto.BiomaBase == BiomaDeCampo.Bosque;
            foreach (var s in sitios)
            {
                if (s.Vista == null) continue;
                for (int i = 0; i < Ondas; i++) s.Onda[i].z += dt;
                s.Destello = Mathf.Max(0f, s.Destello - dt * 6f);
                if (llueve)
                {
                    s.Llovizna -= dt;
                    if (s.Llovizna <= 0f)
                    {
                        s.Llovizna = Entre(0.4f, 1.1f);
                        Ondear(s, new Vector2(Entre(0.25f, 0.75f), Entre(0.25f, 0.75f)), 0.3f);
                    }
                }
                Pintar(s);
            }
        }

        void Sumar(Pedido p)
        {
            if (p.Escena != SceneManager.GetActiveScene()) return;
            var centro = p.Centro;
            var normal = Vector3.up;
            if (PisoReal.Altura(p.Centro, out var y, out var n, 1.5f, 12f)) { centro.y = y; normal = n; }
            sitios.Add(new Sitio
            {
                Centro = centro, Normal = normal, Radio = p.Radio, Giro = Entre(0f, 360f), Llovizna = Entre(0f, 1f),
                Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Charco, centro, p.Radio, 0f)
            });
            hastaVer = 0f;
            ContarDisparo();
        }

        // Solo hay quad para los sitios a la vista; el pool nunca se pide lleno (no roba a otro visible).
        void Mostrar()
        {
            foreach (var s in sitios)
                if (s.Vista != null && !EnRango(s.Centro))
                {
                    pool.Devolver(s.Vista);
                    s.Vista = null;
                }
            foreach (var s in sitios)
            {
                if (s.Vista != null || pool.Activos >= pool.Tope || !EnRango(s.Centro)) continue;
                s.Vista = pool.Pedir();
                if (s.Vista == null) continue;
                var t = s.Vista.Objeto.transform;
                t.SetPositionAndRotation(s.Centro + s.Normal * 0.025f, Quaternion.FromToRotation(Vector3.up, s.Normal) * Quaternion.Euler(0f, s.Giro, 0f));
                t.localScale = new Vector3(s.Radio * 2f, 1f, s.Radio * 2f);
                Pintar(s);
            }
        }

        void Cruzar(float dt)
        {
            var soldados = ActorRegistry.All;
            for (int i = 0; i < soldados.Count; i++)
            {
                var s = soldados[i];
                if (s != null && s.gameObject.activeInHierarchy && s.Health.IsAlive) Pisar(s, s.transform.position, false, dt);
            }
            var vehiculos = Vehicle.Todos;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                var v = vehiculos[i];
                if (v != null && !v.IsDestroyed) Pisar(v, v.transform.position, true, dt);
            }
        }

        void Pisar(Component quien, Vector3 p, bool vehiculo, float dt)
        {
            var sitio = SitioEn(p, vehiculo ? 1f : 0f);
            if (sitio == null)
            {
                adentro.Remove(quien);
                return;
            }
            bool estaba = adentro.TryGetValue(quien, out var paso);
            paso.Ruido -= dt;
            // Quieto no salpica: solo al entrar y cada 45 cm caminados.
            if (!estaba || (p - paso.Ultimo).sqrMagnitude >= 0.2f)
            {
                paso.Ultimo = p;
                Salpicar(sitio, p, vehiculo);
                if (paso.Ruido <= 0f)
                {
                    paso.Ruido = 0.6f;
                    InfluenciaDeCampo.Agregar(TipoDeInfluencia.Ruido, sitio.Centro, RadioDeRuido, 1.2f);
                }
            }
            adentro[quien] = paso;
        }

        Sitio SitioEn(Vector3 p, float margen)
        {
            foreach (var s in sitios)
            {
                float dx = p.x - s.Centro.x, dz = p.z - s.Centro.z, r = s.Radio + margen;
                if (dx * dx + dz * dz <= r * r && Mathf.Abs(p.y - s.Centro.y) < 2.5f) return s;
            }
            return null;
        }

        void Salpicar(Sitio s, Vector3 p, bool vehiculo)
        {
            Cruces++;
            if (!EnRango(s.Centro)) return;
            var local = Quaternion.Euler(0f, -s.Giro, 0f) * (p - s.Centro) / (s.Radio * 2f);
            Ondear(s, new Vector2(Mathf.Clamp01(local.x + 0.5f), Mathf.Clamp01(local.z + 0.5f)), vehiculo ? 1f : 0.6f);
            SP.Mensajeria.Suena.Golpe(SfxKind.Chapoteo, p, vehiculo ? 0.6f : 0.3f);
            var origen = new Vector3(p.x, s.Centro.y + 0.08f, p.z);
            int n = Mathf.RoundToInt((vehiculo ? 18 : 7) * Intensidad);
            float fuerza = vehiculo ? 2.6f : 1.3f;
            for (int i = 0; i < n; i++)
                salpicadura.Emitir(origen, new Vector3(Entre(-fuerza, fuerza), Entre(1f, 1f + fuerza), Entre(-fuerza, fuerza)), 1);
        }

        void Ondear(Sitio s, Vector2 uv, float fuerza)
        {
            s.Onda[s.Proxima] = new Vector4(uv.x, uv.y, 0f, fuerza);
            s.Proxima = (s.Proxima + 1) % Ondas;
        }

        void AlDisparar(ShotFiredEvent e)
        {
            var tirador = ActorRegistry.FindById(e.ShooterId);
            if (tirador != null) Destellar(tirador.transform.position);
        }

        // Reflejo de un fogonazo (tambien lo pueden pedir canones y explosiones).
        public void Destellar(Vector3 punto)
        {
            foreach (var s in sitios)
                if ((s.Centro - punto).sqrMagnitude <= RadioDeReflejo * RadioDeReflejo) s.Destello = 1f;
        }

        void Pintar(Sitio s)
        {
            if (s.Vista == null || s.Vista.Render == null) return;
            for (int i = 0; i < Ondas; i++) bloque.SetVector(IdOnda[i], s.Onda[i]);
            bloque.SetFloat(IdDestello, s.Destello);
            // Sin el shader propio (respaldo de particulas) el reflejo se nota aclarando el color.
            bloque.SetColor(IdColor, Color.Lerp(ColorDeAgua(), new Color(PaletaDeCampo.Objetivo.r, PaletaDeCampo.Objetivo.g, PaletaDeCampo.Objetivo.b, 0.85f), s.Destello * 0.6f));
            s.Vista.Render.SetPropertyBlock(bloque);
        }

        static Color ColorDeAgua()
        {
            var c = PaletaDeCampo.Agua;
            c.a = 0.72f;
            return c;
        }

        Charco CrearCharco()
        {
            var go = new GameObject("SP_Charco");
            go.transform.SetParent(Raiz, false);
            go.AddComponent<MeshFilter>().sharedMesh = Disco();
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = MaterialDeAgua();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return new Charco { Objeto = go, Render = r };
        }

        static Material MaterialDeAgua()
        {
            if (material != null) return material;
            var shader = RecursosCache.Cargar<Shader>("Shaders/SP_Charco");
            material = shader != null && shader.isSupported
                ? new Material(shader) { name = "SP_Charco", hideFlags = HideFlags.DontSave }
                : FabricaDeParticulas.Material(false, EmisorDeVehiculo.Disco, (int)RenderQueue.Transparent - 60);
            return material;
        }

        // Disco de borde irregular de 1x1 en XZ, compartido; el alfa del vertice baja a cero en la orilla.
        static Mesh Disco()
        {
            if (disco != null) return disco;
            const int lados = 24;
            var v = new Vector3[lados * 2 + 1];
            var uv = new Vector2[v.Length];
            var color = new Color[v.Length];
            var tri = new int[lados * 9];
            v[0] = Vector3.zero;
            uv[0] = new Vector2(0.5f, 0.5f);
            color[0] = Color.white;
            for (int i = 0; i < lados; i++)
            {
                float a = i / (float)lados * Mathf.PI * 2f;
                float borde = 0.44f + 0.06f * Mathf.Sin(a * 3f + 1f) * Mathf.Cos(a * 2f);
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                v[1 + i] = dir * borde * 0.75f;
                v[1 + lados + i] = dir * borde;
                uv[1 + i] = new Vector2(v[1 + i].x + 0.5f, v[1 + i].z + 0.5f);
                uv[1 + lados + i] = new Vector2(v[1 + lados + i].x + 0.5f, v[1 + lados + i].z + 0.5f);
                color[1 + i] = Color.white;
                color[1 + lados + i] = new Color(1f, 1f, 1f, 0f);
                int j = (i + 1) % lados, t = i * 9;
                tri[t] = 0; tri[t + 1] = 1 + j; tri[t + 2] = 1 + i;
                tri[t + 3] = 1 + i; tri[t + 4] = 1 + j; tri[t + 5] = 1 + lados + j;
                tri[t + 6] = 1 + i; tri[t + 7] = 1 + lados + j; tri[t + 8] = 1 + lados + i;
            }
            disco = new Mesh { name = "SP_DiscoDeCharco", hideFlags = HideFlags.HideAndDontSave };
            disco.vertices = v;
            disco.uv = uv;
            disco.colors = color;
            disco.triangles = tri;
            disco.RecalculateNormals();
            disco.RecalculateBounds();
            return disco;
        }

        void Vaciar()
        {
            foreach (var s in sitios) InfluenciaDeCampo.Quitar(s.Zona);
            sitios.Clear();
            adentro.Clear();
            pool?.DevolverTodos();
            leidos = 0;
        }

        protected override void AlApagar()
        {
            Vaciar();
            pool.Vaciar();
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            pedidos.Clear();
            material = null;
        }
    }
}
