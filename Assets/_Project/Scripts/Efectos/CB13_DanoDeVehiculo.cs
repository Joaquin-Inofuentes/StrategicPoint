using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // CB-13: dano progresivo (P2.8). <=75 % de vida: placas colgando; <=50 %: arcos electricos y luz que parpadea;
    // <=25 %: llamas en el motor y zona de fuego pegada al casco (7.C: dana a quien este a menos de 2 m).
    public sealed class CB13_DanoDeVehiculo : EfectoDeCampo
    {
        public const float MargenDeFuego = 2f;

        public override string Codigo => "CB-13";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(400, 32, 90f);
        public override int Instancias => estados.Count;

        sealed class Estado
        {
            public Vehicle Vehiculo;
            public Transform Raiz;
            public GameObject[] Placas;
            public Light Luz;
            public Vector3 Centro, Medio;
            public int Etapa, Zona;
            public float Arco, Llamas, Reloj;
        }

        readonly Dictionary<Vehicle, Estado> estados = new Dictionary<Vehicle, Estado>();
        readonly List<Vehicle> aSoltar = new List<Vehicle>(8);
        readonly System.Random azar = new System.Random(1301);
        PoolDeCampo<Estado> pool;
        EmisorDeVehiculo chispas, llamas, humo;
        static Mesh cubo;
        static Material matPlaca;

        // 0 sano, 1 (<=75 %), 2 (<=50 %), 3 (<=25 %).
        public static int EtapaDe(float fraccion) => fraccion <= 0.25f ? 3 : fraccion <= 0.5f ? 2 : fraccion <= 0.75f ? 1 : 0;

        public int EtapaActual(Vehicle v) => v != null && estados.TryGetValue(v, out var e) ? e.Etapa : 0;

        protected override void AlIniciar()
        {
            pool = new PoolDeCampo<Estado>(Tope.Instancias, CrearEstado,
                e => e.Raiz.gameObject.SetActive(true),
                e => { if (e.Raiz != null) e.Raiz.gameObject.SetActive(false); });
            chispas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Arcos", Maximo = 120, VidaMin = 0.12f, VidaMax = 0.3f, TamanoMin = 0.04f, TamanoMax = 0.09f, Color = new Color(0.75f, 0.88f, 1f), Aditivo = true, Estirada = true, Gravedad = 0.6f });
            llamas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "LlamasDeMotor", Maximo = 160, VidaMin = 0.3f, VidaMax = 0.7f, TamanoMin = 0.35f, TamanoMax = 0.75f, CrecimientoFinal = 0.3f, Color = PaletaDeCampo.Fuego, Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            humo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "HumoDeMotor", Maximo = 120, VidaMin = 1f, VidaMax = 1.8f, TamanoMin = 0.4f, TamanoMax = 0.7f, CrecimientoFinal = 2.2f, Color = Alfa(PaletaDeCampo.Humo, 0.55f), Textura = EmisorDeVehiculo.Disco });
            // El fuego se quita en el mismo evento: asi la zona propia no enciende el aceite que deja este mismo vehiculo.
            Escuchar<VehicleDestroyedEvent>(e => Soltar(e.Vehicle));
        }

        protected override void AlTick(float dt)
        {
            var todos = Vehicle.Todos;
            for (int i = 0; i < todos.Count; i++)
            {
                var v = todos[i];
                if (v == null || v.IsDestroyed || !v.Health.IsAlive || estados.ContainsKey(v)) continue;
                if (estados.Count >= pool.Tope || EtapaDe(Fraccion(v)) == 0 || !EnRango(v.transform.position)) continue;
                var nuevo = pool.Pedir();
                if (nuevo == null) break;
                Preparar(nuevo, v);
                estados[v] = nuevo;
                ContarDisparo();
            }

            aSoltar.Clear();
            foreach (var par in estados)
            {
                var v = par.Key;
                if (v == null || !v.gameObject.activeInHierarchy || v.IsDestroyed || !v.Health.IsAlive || EtapaDe(Fraccion(v)) == 0 || !EnRango(v.transform.position)) { aSoltar.Add(v); continue; }
                Actualizar(par.Value, v, dt);
            }
            for (int i = 0; i < aSoltar.Count; i++) Soltar(aSoltar[i]);
        }

        protected override void AlApagar()
        {
            foreach (var e in estados.Values)
                if (e.Zona != 0) InfluenciaDeCampo.Quitar(e.Zona);
            estados.Clear();
            pool.Vaciar();
        }

        static float Fraccion(Vehicle v) => v.Health.MaxHealth > 0 ? v.Health.Current / (float)v.Health.MaxHealth : 0f;

        void Soltar(Vehicle v)
        {
            if (ReferenceEquals(v, null) || !estados.TryGetValue(v, out var e)) return;
            if (e.Zona != 0) InfluenciaDeCampo.Quitar(e.Zona);
            e.Zona = 0;
            e.Vehiculo = null;
            estados.Remove(v);
            pool.Devolver(e);
        }

        Estado CrearEstado()
        {
            var e = new Estado { Raiz = new GameObject("SP_DanoDeVehiculo").transform, Placas = new GameObject[4] };
            e.Raiz.SetParent(Raiz, false);
            if (cubo == null) cubo = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            if (matPlaca == null) matPlaca = SafeMaterial.Create(new Color(0.12f, 0.11f, 0.1f));
            for (int i = 0; i < e.Placas.Length; i++)
            {
                var placa = new GameObject("SP_PlacaColgando");
                placa.transform.SetParent(e.Raiz, false);
                placa.AddComponent<MeshFilter>().sharedMesh = cubo;
                var r = placa.AddComponent<MeshRenderer>();
                r.sharedMaterial = matPlaca;
                r.shadowCastingMode = ShadowCastingMode.Off;
                e.Placas[i] = placa;
            }
            var luz = new GameObject("SP_LuzDeAveria");
            luz.transform.SetParent(e.Raiz, false);
            e.Luz = luz.AddComponent<Light>();
            e.Luz.type = LightType.Point;
            e.Luz.range = 5f;
            e.Luz.color = PaletaDeCampo.Objetivo;
            e.Luz.shadows = LightShadows.None;
            return e;
        }

        void Preparar(Estado e, Vehicle v)
        {
            e.Vehiculo = v;
            e.Etapa = 0;
            e.Zona = 0;
            e.Arco = e.Llamas = e.Reloj = 0f;
            Medidas(v, out e.Centro, out e.Medio);
            for (int i = 0; i < e.Placas.Length; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f;
                var t = e.Placas[i].transform;
                t.localPosition = e.Centro + new Vector3(lado * (e.Medio.x + 0.03f), -0.1f * e.Medio.y + Entre(-0.15f, 0.15f), Entre(-0.75f, 0.75f) * e.Medio.z);
                t.localRotation = Quaternion.Euler(Entre(-25f, 25f), 0f, lado * Entre(8f, 30f));
                t.localScale = new Vector3(0.07f, Entre(0.35f, 0.65f), Entre(0.5f, 1.1f));
            }
            e.Luz.transform.localPosition = e.Centro + new Vector3(0f, e.Medio.y + 0.3f, -e.Medio.z * 0.4f);
        }

        void Actualizar(Estado e, Vehicle v, float dt)
        {
            e.Etapa = EtapaDe(Fraccion(v));
            e.Reloj += dt;
            var t = v.transform;
            e.Raiz.SetPositionAndRotation(t.position, t.rotation);

            int placas = e.Etapa == 1 ? 2 : 4;
            for (int i = 0; i < e.Placas.Length; i++)
                if (e.Placas[i].activeSelf != (i < placas)) e.Placas[i].SetActive(i < placas);

            bool averia = e.Etapa >= 2;
            e.Luz.enabled = averia;
            if (averia)
            {
                e.Luz.intensity = Mathf.PerlinNoise(e.Reloj * 9f, 0.3f) > 0.5f ? 2.2f * Intensidad : 0.1f;
                e.Arco -= dt;
                if (e.Arco <= 0f)
                {
                    e.Arco = Entre(0.25f, 1.1f);
                    var p = t.TransformPoint(PuntoDelCasco(e));
                    for (int i = 0; i < 7; i++) chispas.Emitir(p, new Vector3(Entre(-2f, 2f), Entre(-0.5f, 2.5f), Entre(-2f, 2f)), 1);
                }
            }

            if (e.Etapa >= 3)
            {
                var motor = t.TransformPoint(e.Centro + new Vector3(0f, e.Medio.y, -e.Medio.z * 0.7f));
                e.Llamas += dt * 24f * Intensidad;
                while (e.Llamas >= 1f)
                {
                    e.Llamas -= 1f;
                    var desvio = new Vector3(Entre(-0.4f, 0.4f), 0f, Entre(-0.3f, 0.3f));
                    llamas.Emitir(motor + desvio, new Vector3(0f, Entre(0.7f, 1.6f), 0f), 1);
                    if (azar.Next(3) == 0) humo.Emitir(motor + desvio + Vector3.up * 0.6f, Contexto.Viento * 0.6f + Vector3.up * 1.3f, 1);
                }
                float radio = Mathf.Min(e.Medio.x, e.Medio.z) + MargenDeFuego;
                var centro = t.TransformPoint(e.Centro);
                if (e.Zona == 0 || !InfluenciaDeCampo.Mover(e.Zona, centro, radio))
                    e.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Fuego, centro, radio, 0f);
            }
            else if (e.Zona != 0)
            {
                InfluenciaDeCampo.Quitar(e.Zona);
                e.Zona = 0;
            }
        }

        Vector3 PuntoDelCasco(Estado e) => e.Centro + new Vector3((azar.Next(2) == 0 ? -1f : 1f) * e.Medio.x, Entre(-0.3f, 1f) * e.Medio.y, Entre(-1f, 1f) * e.Medio.z);

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        static Color Alfa(Color c, float a) { c.a = a; return c; }

        // Caja del casco en el espacio del vehiculo (sin escala de la raiz), a partir de su primer BoxCollider solido.
        internal static void Medidas(Vehicle v, out Vector3 centro, out Vector3 medio)
        {
            centro = new Vector3(0f, 1f, 0f);
            medio = new Vector3(1.4f, 0.8f, 2.4f);
            var raiz = v.transform;
            foreach (var caja in v.GetComponentsInChildren<BoxCollider>())
            {
                if (caja.isTrigger) continue;
                var t = caja.transform;
                centro = Quaternion.Inverse(raiz.rotation) * (t.TransformPoint(caja.center) - raiz.position);
                var s = Vector3.Scale(caja.size, t.lossyScale) * 0.5f;
                medio = new Vector3(Mathf.Clamp(Mathf.Abs(s.x), 0.5f, 4f), Mathf.Clamp(Mathf.Abs(s.y), 0.3f, 2.5f), Mathf.Clamp(Mathf.Abs(s.z), 0.6f, 7f));
                return;
            }
        }
    }

    // Un ParticleSystem compartido por efecto: cada particula se emite donde haga falta (sin un emisor por vehiculo).
    internal sealed class EmisorDeVehiculo
    {
        readonly ParticleSystem sistema;
        static Texture2D disco;

        public EmisorDeVehiculo(Transform padre, RecetaDeParticulas receta)
        {
            receta.Bucle = true;
            sistema = FabricaDeParticulas.Crear(padre, receta);
            sistema.Play();
        }

        public int Vivas => sistema != null ? sistema.particleCount : 0;

        // Color null: el de la receta. Respeta el presupuesto global.
        public void Emitir(Vector3 punto, Vector3 velocidad, int cantidad, Color? color = null)
        {
            if (sistema == null) return;
            int n = PresupuestoDeEfectos.Conceder(cantidad);
            if (n <= 0) return;
            var p = new ParticleSystem.EmitParams { position = punto, velocity = velocidad, applyShapeToPosition = false };
            if (color.HasValue) p.startColor = color.Value;
            sistema.Emit(p, n);
        }

        // Disco de borde suave generado por codigo (R8), compartido por humo, llamas y manchas.
        public static Texture2D Disco
        {
            get
            {
                if (disco != null) return disco;
                const int lado = 32;
                disco = new Texture2D(lado, lado, TextureFormat.RGBA32, false) { name = "SP_DiscoSuave", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                var px = new Color32[lado * lado];
                for (int y = 0; y < lado; y++)
                    for (int x = 0; x < lado; x++)
                    {
                        float dx = (x + 0.5f) / lado * 2f - 1f, dy = (y + 0.5f) / lado * 2f - 1f;
                        float a = Mathf.Clamp01((1f - Mathf.Sqrt(dx * dx + dy * dy)) * 1.8f);
                        px[y * lado + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                    }
                disco.SetPixels32(px);
                disco.Apply();
                return disco;
            }
        }
    }
}
