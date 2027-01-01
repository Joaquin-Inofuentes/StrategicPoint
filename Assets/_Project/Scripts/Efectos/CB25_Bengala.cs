using SP.Mensajeria;
using SP.Presentation;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // CB-25: bengala que sube, abre el paracaidas y baja lenta alumbrando con sombras largas; deja estela y chispas. Bajo
    // ella hay zona de Luz (+40 % de deteccion para todos) que se corre con el viento. P3.12.
    public sealed class CB25_Bengala : EfectoDeCampo
    {
        public const float Altura = 26f, SegundosDeSubida = 1f, VelocidadDeCaida = 1.4f, RadioDeLuz = 18f;

        public override string Codigo => "CB-25";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 4, 200f);
        public override int Instancias => pool != null ? pool.Activos : 0;

        sealed class Bengala
        {
            public Transform Raiz, Paracaidas;
            public Light Luz;
            public Vector3 Suelo, Punta;
            public Color Color;
            public float Edad, Vida, Resto, Fase, Alto, Caida;
            public int Zona;
        }

        readonly System.Random azar = new System.Random(2501);
        PoolDeCampo<Bengala> pool;
        EmisorDeVehiculo llama, estela, chispas;
        static Mesh tela;
        static Material matTela;

        public static void Lanzar(Vector3 punto) => DirectorDeEfectos.Efecto<CB25_Bengala>()?.Soltar(punto);

        protected override void AlIniciar()
        {
            llama = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "LlamaDeBengala", Maximo = 50, VidaMin = 0.08f, VidaMax = 0.16f, TamanoMin = 0.9f, TamanoMax = 1.8f, Color = Color.white, Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            estela = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "EstelaDeBengala", Maximo = 100, VidaMin = 2.5f, VidaMax = 4f, TamanoMin = 0.3f, TamanoMax = 0.6f, CrecimientoFinal = 3f, Color = new Color(0.55f, 0.53f, 0.5f, 0.3f), Textura = EmisorDeVehiculo.Disco });
            chispas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "ChispasDeBengala", Maximo = 50, VidaMin = 0.5f, VidaMax = 1.2f, TamanoMin = 0.05f, TamanoMax = 0.12f, Color = Color.white, Aditivo = true, Estirada = true, Gravedad = 0.5f });
            pool = new PoolDeCampo<Bengala>(Tope.Instancias, Crear,
                b => b.Raiz.gameObject.SetActive(true),
                b =>
                {
                    if (b.Zona != 0) InfluenciaDeCampo.Quitar(b.Zona);
                    b.Zona = 0;
                    if (b.Raiz != null) b.Raiz.gameObject.SetActive(false);
                });
        }

        protected override void AlApagar() => pool?.Vaciar(b => { if (b.Raiz != null) Destruir(b.Raiz.gameObject); });

        Bengala Crear()
        {
            var b = new Bengala { Raiz = new GameObject("SP_Bengala").transform };
            b.Raiz.SetParent(Raiz, false);
            var luz = new GameObject("SP_LuzDeBengala");
            luz.transform.SetParent(b.Raiz, false);
            luz.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            b.Luz = luz.AddComponent<Light>();
            b.Luz.type = LightType.Spot;   // hacia abajo: una sola sombra en vez de las seis de una puntual
            b.Luz.spotAngle = 140f;
            b.Luz.innerSpotAngle = 70f;
            b.Luz.range = Altura * 2f;
            b.Luz.shadows = LightShadows.Hard;
            var paracaidas = new GameObject("SP_Paracaidas");
            paracaidas.transform.SetParent(b.Raiz, false);
            paracaidas.transform.localPosition = Vector3.up * 1.6f;
            paracaidas.AddComponent<MeshFilter>().sharedMesh = Tela();
            var r = paracaidas.AddComponent<MeshRenderer>();
            if (matTela == null) matTela = SafeMaterial.Create(new Color(0.5f, 0.46f, 0.38f));
            r.sharedMaterial = matTela;
            r.shadowCastingMode = ShadowCastingMode.Off;
            b.Paracaidas = paracaidas.transform;
            return b;
        }

        void Soltar(Vector3 punto)
        {
            if (!EnRango(punto)) return;
            var b = pool.Pedir();
            if (b == null) return;
            if (!SP.Core.PisoReal.Altura(punto, out var y, out _, 1.5f, 40f)) y = punto.y;
            b.Suelo = b.Punta = new Vector3(punto.x, y, punto.z);
            b.Edad = b.Resto = 0f;
            b.Fase = Entre(0f, 6.28f);
            b.Alto = Altura * Entre(0.9f, 1.15f);
            b.Caida = VelocidadDeCaida * Entre(0.8f, 1.2f);
            b.Vida = SegundosDeSubida + (b.Alto - 4f) / b.Caida;
            // Blanco calido o ambar.
            b.Color = Color.Lerp(new Color(1f, 0.95f, 0.82f), PaletaDeCampo.Objetivo, Entre(0f, 0.8f));
            b.Luz.color = b.Color;
            b.Luz.intensity = 0f;
            b.Raiz.position = b.Suelo + Vector3.up * 1.5f;
            b.Paracaidas.gameObject.SetActive(false);
            Suena.En(SfxKind.BengalaSilbido, b.Suelo, 0.9f, 0.8f);
            ContarDisparo();
        }

        protected override void AlTick(float dt)
        {
            var b = pool.Primero();
            while (b != null)
            {
                var siguiente = pool.Siguiente(b);
                Avanzar(b, dt);
                b = siguiente;
            }
        }

        void Avanzar(Bengala b, float dt)
        {
            b.Edad += dt;
            if (b.Edad >= b.Vida) { pool.Devolver(b); return; }
            var color = b.Color;
            if (b.Edad < SegundosDeSubida)
            {
                float k = b.Edad / SegundosDeSubida;
                b.Raiz.position = b.Suelo + Vector3.up * Mathf.Lerp(1.5f, b.Alto, 1f - (1f - k) * (1f - k));
                llama.Emitir(b.Raiz.position, Vector3.zero, 1, color);
                estela.Emitir(b.Raiz.position, Vector3.down * 2f, 1);
                return;
            }

            float bajando = b.Edad - SegundosDeSubida;
            b.Punta += Contexto.Viento * (0.5f * dt);
            var vaiven = new Vector3(Mathf.Sin(bajando * 1.3f + b.Fase), 0f, Mathf.Cos(bajando * 1.1f + b.Fase)) * 0.8f;
            var pos = b.Punta + vaiven + Vector3.up * (b.Alto - b.Caida * bajando);
            b.Raiz.position = pos;
            b.Paracaidas.gameObject.SetActive(true);
            b.Paracaidas.localRotation = Quaternion.Euler(vaiven.z * 12f, 0f, -vaiven.x * 12f);

            float queda = Mathf.Clamp01((b.Vida - b.Edad) / 2f);
            float titileo = 0.85f + 0.3f * Mathf.PerlinNoise(b.Edad * 9f, b.Fase);
            b.Luz.intensity = 600f * queda * titileo * Intensidad * Mathf.Clamp01(bajando * 3f);
            llama.Emitir(pos, Vector3.zero, 1, color * titileo);
            b.Resto += dt * 9f * Intensidad;
            while (b.Resto >= 1f)
            {
                b.Resto -= 1f;
                estela.Emitir(pos + Vector3.up * 0.4f, Contexto.Viento * 0.4f + Vector3.up * 0.5f, 1);
                chispas.Emitir(pos, new Vector3(Entre(-1.2f, 1.2f), Entre(-2f, 0.2f), Entre(-1.2f, 1.2f)), 1, color);
            }

            var centro = b.Punta + Vector3.up;
            if (b.Zona == 0) b.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Luz, centro, RadioDeLuz, 0f);
            else InfluenciaDeCampo.Mover(b.Zona, centro, RadioDeLuz);
        }

        // Cono bajo de 8 gajos, visible de ambos lados. Cada cara con sus PROPIOS vertices: compartidos, las normales opuestas se anulan
        // (normal cero -> NaN en el shader Lit -> mancha negra y el bloom tapando media pantalla durante toda la vida de la bengala).
        public static Mesh Tela()
        {
            if (tela != null) return tela;
            const int gajos = 8, n = gajos + 1;
            var v = new Vector3[n * 2];
            var t = new int[gajos * 6];
            v[0] = Vector3.up * 0.55f;
            for (int i = 0; i < gajos; i++)
            {
                float a = i / (float)gajos * Mathf.PI * 2f;
                v[i + 1] = new Vector3(Mathf.Cos(a) * 1.1f, i % 2 == 0 ? 0f : 0.1f, Mathf.Sin(a) * 1.1f);
            }
            for (int i = 0; i < n; i++) v[n + i] = v[i];
            for (int i = 0; i < gajos; i++)
            {
                int j = (i + 1) % gajos + 1;
                t[i * 6] = 0; t[i * 6 + 1] = j; t[i * 6 + 2] = i + 1;
                t[i * 6 + 3] = n; t[i * 6 + 4] = n + i + 1; t[i * 6 + 5] = n + j;
            }
            tela = new Mesh { name = "SP_TelaDeParacaidas", hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = t };
            tela.RecalculateNormals();
            tela.RecalculateBounds();
            return tela;
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
