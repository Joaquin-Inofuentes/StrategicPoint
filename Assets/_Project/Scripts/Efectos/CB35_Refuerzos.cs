using SP.Mensajeria;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    public enum TipoDeRefuerzo { Soldados, Torreta, VehiculoLigero, Blindado }

    // CB-35: humo de senal del color del bando y, para torretas y vehiculos, caja en paracaidas que levanta polvo al tocar
    // suelo. Lo ven los dos bandos. P5.7.
    public sealed class CB35_Refuerzos : EfectoDeCampo
    {
        public const float Segundos = 8f, SegundosDeCaida = 3f, Altura = 18f;

        public override string Codigo => "CB-35";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 200f);
        public override int Instancias => pool != null ? pool.Activos : 0;
        public int Aterrizajes { get; private set; }

        sealed class Envio
        {
            public Transform Raiz, Carga;
            public MeshRenderer Caja, Tela;
            public Vector3 Suelo;
            public Color Color;
            public float Edad, Humo, Tamano;
            public bool EnElAire;
        }

        PoolDeCampo<Envio> pool;
        EmisorDeVehiculo humo, polvo;
        readonly System.Random azar = new System.Random(3501);
        static Mesh caja, campana;

        public static void Entregar(Vector3 punto, TipoDeRefuerzo tipo) => Entregar(punto, tipo, TeamId.Player);

        public static void Entregar(Vector3 punto, TipoDeRefuerzo tipo, TeamId bando) => DirectorDeEfectos.Efecto<CB35_Refuerzos>()?.Soltar(punto, tipo, bando);

        protected override void AlIniciar()
        {
            humo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "HumoDeSenal", Maximo = 220, VidaMin = 1.6f, VidaMax = 2.8f, TamanoMin = 0.5f, TamanoMax = 0.9f, CrecimientoFinal = 2.6f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            polvo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "PolvoDeEntrega", Maximo = 80, VidaMin = 0.8f, VidaMax = 1.6f, TamanoMin = 0.7f, TamanoMax = 1.4f, CrecimientoFinal = 2f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            pool = new PoolDeCampo<Envio>(Tope.Instancias, Crear,
                e => e.Raiz.gameObject.SetActive(true),
                e => { if (e.Raiz != null) e.Raiz.gameObject.SetActive(false); });
        }

        protected override void AlApagar() => pool?.Vaciar(e => { if (e.Raiz != null) Destruir(e.Raiz.gameObject); });

        Envio Crear()
        {
            var e = new Envio { Raiz = new GameObject("SP_Envio").transform };
            e.Raiz.SetParent(Raiz, false);
            var material = FabricaDeParticulas.Material(false, null, (int)RenderQueue.Transparent - 40);
            e.Carga = new GameObject("SP_Carga").transform;
            e.Carga.SetParent(e.Raiz, false);
            MallasDeMando.Pieza(e.Carga, "Caja", Caja(), material, out e.Caja);
            var tela = MallasDeMando.Pieza(e.Carga, "Paracaidas", Campana(), material, out e.Tela);
            tela.localPosition = Vector3.up * 2.2f;
            tela.localScale = new Vector3(1.8f, 0.9f, 1.8f);
            return e;
        }

        void Soltar(Vector3 punto, TipoDeRefuerzo tipo, TeamId bando)
        {
            if (!EnRango(punto)) return;
            var e = pool.Pedir();
            if (e == null) return;
            if (PisoReal.Altura(punto, out var y, out _, 3f, 30f)) punto.y = y;
            e.Suelo = punto;
            e.Color = bando == TeamId.Player ? PaletaDeCampo.Aliado : PaletaDeCampo.Enemigo;
            e.Color.a = 0.55f;
            e.Edad = 0f;
            e.Humo = 0f;
            e.Tamano = tipo == TipoDeRefuerzo.Blindado ? 2f : tipo == TipoDeRefuerzo.VehiculoLigero ? 1.6f : 0.9f;
            e.EnElAire = tipo != TipoDeRefuerzo.Soldados;
            e.Raiz.position = punto;
            e.Carga.gameObject.SetActive(e.EnElAire);
            e.Carga.localPosition = Vector3.up * Altura;
            e.Carga.localScale = Vector3.one * e.Tamano;
            e.Tela.enabled = true;
            MallasDeMando.Pintar(e.Caja, new Color(0.24f, 0.26f, 0.18f));
            MallasDeMando.Pintar(e.Tela, new Color(0.5f, 0.46f, 0.38f));
            ContarDisparo();
            if (Application.isPlaying)
                Suena.ClipEn(GenericSfx.Get(SfxKind.RefuerzoLlegando), punto, 0.7f, 0.6f, PerfilEspacial.Para(SfxKind.RefuerzoLlegando), 1f);
        }

        protected override void AlTick(float dt)
        {
            var e = pool.Primero();
            while (e != null)
            {
                var siguiente = pool.Siguiente(e);
                e.Edad += dt;
                if (e.Edad >= Segundos) pool.Devolver(e);
                else Avanzar(e, dt);
                e = siguiente;
            }
        }

        void Avanzar(Envio e, float dt)
        {
            if (e.Edad < Segundos - 2f)
            {
                e.Humo += dt * 14f * Intensidad;
                while (e.Humo >= 1f)
                {
                    e.Humo -= 1f;
                    humo.Emitir(e.Suelo + Vector3.up * 0.3f, new Vector3(Entre(-0.3f, 0.3f), Entre(1.6f, 2.8f), Entre(-0.3f, 0.3f)), 1, e.Color);
                }
            }
            if (!e.EnElAire) return;
            float k = e.Edad / SegundosDeCaida;
            if (k < 1f)
            {
                e.Carga.localPosition = Vector3.up * (Altura * (1f - k));
                e.Carga.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(e.Edad * 2.4f) * 7f * (1f - k));
                return;
            }
            // Toca suelo: polvo, se suelta el paracaidas y la caja queda hasta que la unidad la reemplaza.
            e.EnElAire = false;
            Aterrizajes++;
            e.Carga.localPosition = Vector3.zero;
            e.Carga.localRotation = Quaternion.identity;
            e.Tela.enabled = false;
            var color = PaletaDeCampo.Polvo;
            color.a = 0.4f;
            for (int i = 0; i < 18; i++)
            {
                var dir = Quaternion.Euler(0f, i * 20f, 0f) * Vector3.forward;
                polvo.Emitir(e.Suelo + dir * e.Tamano + Vector3.up * 0.2f, dir * Entre(2f, 4f) + Vector3.up * Entre(0.2f, 1f), 1, color);
            }
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        static Mesh Caja()
        {
            if (caja != null) return caja;
            var v = new Vector3[8];
            var c = new Color[8];
            for (int i = 0; i < 8; i++)
            {
                v[i] = new Vector3((i & 1) == 0 ? -0.6f : 0.6f, (i & 2) == 0 ? 0f : 0.8f, (i & 4) == 0 ? -0.6f : 0.6f);
                c[i] = (i & 2) == 0 ? new Color(0.65f, 0.65f, 0.65f) : Color.white;
            }
            var t = new[] { 0, 2, 3, 0, 3, 1, 1, 3, 7, 1, 7, 5, 5, 7, 6, 5, 6, 4, 4, 6, 2, 4, 2, 0, 2, 6, 7, 2, 7, 3, 4, 0, 1, 4, 1, 5 };
            caja = new Mesh { name = "SP_CajaDeEntrega", hideFlags = HideFlags.HideAndDontSave, vertices = v, colors = c, triangles = t };
            caja.RecalculateBounds();
            return caja;
        }

        // Campana de 12 gajos, a dos caras.
        static Mesh Campana()
        {
            if (campana != null) return campana;
            const int gajos = 12;
            var v = new Vector3[gajos + 1];
            var c = new Color[v.Length];
            var t = new int[gajos * 6];
            v[0] = Vector3.up * 0.6f;
            c[0] = Color.white;
            for (int i = 0; i < gajos; i++)
            {
                float a = i * Mathf.PI * 2f / gajos;
                v[i + 1] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                c[i + 1] = i % 2 == 0 ? Color.white : new Color(0.75f, 0.75f, 0.75f);
                int b = i + 1, s = (i + 1) % gajos + 1, n = i * 6;
                t[n] = 0; t[n + 1] = s; t[n + 2] = b; t[n + 3] = 0; t[n + 4] = b; t[n + 5] = s;
            }
            campana = new Mesh { name = "SP_Campana", hideFlags = HideFlags.HideAndDontSave, vertices = v, colors = c, triangles = t };
            campana.RecalculateBounds();
            return campana;
        }
    }
}
