using SP.Mensajeria;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // CB-06: casquillos con balistica simple y rebote; montones bajo las ametralladoras (de mano y coaxiales).
    public sealed class CB06_Casquillos : EfectoDeCampo
    {
        const float Vida = 20f, Encogido = 2f, Gravedad = 9.8f;
        const int TirosPorMonton = 10, MaxMontones = 16;

        sealed class Casquillo
        {
            public Transform T;
            public MeshRenderer Render;
            public Vector3 Velocidad, Escala, EjeDeGiro;
            public float Piso, Edad, Giro;
            public bool Quieto;
        }

        struct Puesto
        {
            public int Tirador, Tiros, Monton;
            public Vector3 Punto;
        }

        static readonly Color Laton = new Color(0.62f, 0.47f, 0.18f);
        static readonly Color LatonViejo = new Color(0.45f, 0.33f, 0.13f);
        static readonly int ColorBase = Shader.PropertyToID("_BaseColor");
        static readonly int ColorViejo = Shader.PropertyToID("_Color");
        static Mesh prisma;

        readonly System.Random azar = new System.Random(606);
        readonly Puesto[] puestos = new Puesto[MaxMontones];
        readonly RastreoDeVehiculos vehiculos = new RastreoDeVehiculos();
        PoolDeCampo<Casquillo> pool;
        SelloDeSuelo montones;
        MaterialPropertyBlock bloque;
        int proximoPuesto, cantidadDeMontones;

        public override string Codigo => "CB-06";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 300, 35f);
        public override int Instancias => (pool != null ? pool.Activos : 0) + (montones != null ? montones.Activos : 0);
        public int Montones => cantidadDeMontones;

        protected override void AlIniciar()
        {
            bloque = new MaterialPropertyBlock();
            var material = FabricaDeParticulas.Material(false, null, (int)RenderQueue.Transparent - 40);
            var raiz = Raiz;
            pool = new PoolDeCampo<Casquillo>(Mathf.Max(1, Tope.Instancias - MaxMontones), () =>
            {
                var go = new GameObject("SP_Casquillo");
                go.transform.SetParent(raiz, false);
                go.AddComponent<MeshFilter>().sharedMesh = Prisma();
                var render = go.AddComponent<MeshRenderer>();
                render.sharedMaterial = material;
                render.shadowCastingMode = ShadowCastingMode.Off;
                render.receiveShadows = false;
                return new Casquillo { T = go.transform, Render = render };
            },
            c => { if (c.T != null) c.T.gameObject.SetActive(true); },
            c => { if (c.T != null) c.T.gameObject.SetActive(false); });
            montones = Propio(new SelloDeSuelo(Raiz, MaxMontones, TexturasDeRastro.Monton(), "MontonDeCasquillos"));
            Escuchar<ShotFiredEvent>(AlDisparar);
        }

        protected override void AlApagar()
        {
            pool?.Vaciar(c => { if (c.T != null) Destruir(c.T.gameObject); });
            pool = null;
            montones = null;
            vehiculos.Limpiar();
            System.Array.Clear(puestos, 0, puestos.Length);
            proximoPuesto = cantidadDeMontones = 0;
        }

        static bool EsAutomatica(WeaponKind k) =>
            k == WeaponKind.Rifle || k == WeaponKind.Smg || k == WeaponKind.Heavy || k == WeaponKind.Minigun;

        void AlDisparar(ShotFiredEvent e)
        {
            var s = ActorRegistry.FindById(e.ShooterId);
            if (s == null) return;
            var arma = s.Weapon != null ? s.Weapon.CurrentWeaponKind : WeaponKind.Rifle;
            if (!EsAutomatica(arma) || !EnRango(s.transform.position)) return;
            var t = s.transform;
            var boca = s.Weapon != null && s.Weapon.Muzzle != null ? s.Weapon.Muzzle.position - t.forward * 0.45f : t.position + Vector3.up * 0.4f + t.right * 0.3f;
            Expulsar(boca, t.right, t.forward, arma);
            if (arma == WeaponKind.Heavy || arma == WeaponKind.Minigun) Amontonar(e.ShooterId, t.position);
            ContarDisparo();
        }

        // Largo y grosor por arma: corto el subfusil, grueso el pesado, fino el de la minigun (salen de a dos).
        void Expulsar(Vector3 boca, Vector3 derecha, Vector3 frente, WeaponKind arma)
        {
            float largo = arma == WeaponKind.Heavy ? 0.13f : arma == WeaponKind.Smg ? 0.055f : arma == WeaponKind.Minigun ? 0.09f : 0.085f;
            float grosor = arma == WeaponKind.Heavy ? 0.04f : 0.025f;
            int n = arma == WeaponKind.Minigun ? AzarDeCampo.Cantidad(2, Intensidad) : AzarDeCampo.Cantidad(1, Intensidad);
            for (int i = 0; i < n; i++)
            {
                var c = pool.Pedir();
                if (c == null || c.T == null) return;
                c.Edad = 0f;
                c.Quieto = false;
                c.Velocidad = derecha * azar.Entre(1.4f, 2.8f) + Vector3.up * azar.Entre(1.4f, 2.8f) + frente * azar.Entre(-0.6f, 0.4f);
                c.Escala = new Vector3(grosor, grosor, largo);
                c.EjeDeGiro = new Vector3(azar.Entre(-1f, 1f), azar.Entre(-1f, 1f), azar.Entre(-1f, 1f)).normalized;
                c.Giro = azar.Entre(360f, 1100f);
                c.Piso = PisoReal.Altura(boca, out var y, out _, 0.5f, 10f) ? y + grosor * 0.5f : boca.y - 1.2f;
                c.T.position = boca;
                c.T.rotation = Quaternion.Euler(0f, azar.Entre(0f, 360f), 0f);
                c.T.localScale = c.Escala;
                var color = azar.Matiz(azar.NextDouble() < 0.75 ? Laton : LatonViejo, 0.15f, 1f);
                bloque.SetColor(ColorBase, color);
                bloque.SetColor(ColorViejo, color);
                c.Render.SetPropertyBlock(bloque);
            }
        }

        // Varios tiros desde el mismo lugar dejan un monton que crece.
        void Amontonar(int tirador, Vector3 punto)
        {
            int i = 0;
            while (i < puestos.Length && !(puestos[i].Tiros > 0 && puestos[i].Tirador == tirador && (puestos[i].Punto - punto).sqrMagnitude < 2.25f)) i++;
            if (i == puestos.Length)
            {
                i = proximoPuesto;
                proximoPuesto = (proximoPuesto + 1) % puestos.Length;
                puestos[i] = new Puesto { Tirador = tirador, Punto = punto };
            }
            puestos[i].Tiros++;
            if (puestos[i].Tiros % TirosPorMonton != 0 || puestos[i].Monton >= 3) return;
            float lado = 0.35f + 0.2f * puestos[i].Monton++;
            var lugar = puestos[i].Punto + new Vector3(azar.Entre(0.2f, 0.5f), 0f, azar.Entre(-0.3f, 0.3f));
            var color = azar.Matiz(LatonViejo, 0.15f, 0.9f);
            if (!montones.PonerEnElPiso(lugar, lado, lado, azar.Entre(0f, 360f), color, Vida * 2f, Encogido))
                montones.Poner(lugar + Vector3.down * 0.8f, Vector3.up, lado, lado, 0f, color, Vida * 2f, Encogido);
            cantidadDeMontones++;
        }

        protected override void AlTick(float dt)
        {
            montones.Tick(dt);
            TorretasDeVehiculo(dt);
            var c = pool.Primero();
            while (c != null)
            {
                var siguiente = pool.Siguiente(c);
                Mover(c, dt);
                c = siguiente;
            }
        }

        // Las torretas no publican ShotFiredEvent: se detecta la coaxial por la caida de su recarga.
        void TorretasDeVehiculo(float dt)
        {
            vehiculos.Actualizar(dt);
            for (int i = 0; i < vehiculos.Cantidad; i++)
            {
                var v = vehiculos[i];
                var mg = v.Vehiculo.TorretaMetralleta;
                if (mg == null) continue;
                float carga = mg.CooldownFraction01;
                bool disparo = DisparoDeTorreta(v.Previo, carga);
                v.Previo = carga;
                if (!disparo || !EnRango(v.Posicion)) continue;
                var t = mg.transform;
                Expulsar(t.position, t.right, t.forward, WeaponKind.Heavy);
                Amontonar(-1000 - i, v.Posicion);
                ContarDisparo();
            }
        }

        // La fraccion de recarga vuelve a cero justo despues de disparar.
        public static bool DisparoDeTorreta(float antes, float ahora) => antes - ahora > 0.3f;

        void Mover(Casquillo c, float dt)
        {
            c.Edad += dt;
            if (c.T == null || c.Edad >= Vida) { pool.Devolver(c); return; }
            if (c.Edad > Vida - Encogido) c.T.localScale = c.Escala * ((Vida - c.Edad) / Encogido);
            if (c.Quieto) return;
            float paso = Mathf.Min(dt, 0.05f);
            c.Velocidad.y -= Gravedad * paso;
            var p = c.T.position + c.Velocidad * paso;
            if (p.y <= c.Piso)
            {
                p.y = c.Piso;
                // Solo tintinea el golpe con fuerza; el tope de voces descarta el resto de la lluvia de vainas.
                if (c.Velocidad.y < -2f) Suena.Golpe(SfxKind.CasquilloSuelo, p, 0.2f);
                if (c.Velocidad.y > -0.8f)
                {
                    c.Quieto = true;
                    c.T.rotation = Quaternion.Euler(0f, c.T.eulerAngles.y, 0f);
                }
                else c.Velocidad = new Vector3(c.Velocidad.x * 0.5f, -c.Velocidad.y * 0.35f, c.Velocidad.z * 0.5f);
            }
            c.T.position = p;
            if (!c.Quieto) c.T.Rotate(c.EjeDeGiro, c.Giro * paso, Space.World);
        }

        // Prisma hexagonal de 1x1x1 a lo largo de Z.
        static Mesh Prisma()
        {
            if (prisma != null) return prisma;
            var v = new Vector3[14];
            var t = new int[72];
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f, x = Mathf.Cos(a) * 0.5f, y = Mathf.Sin(a) * 0.5f;
                v[i] = new Vector3(x, y, -0.5f);
                v[i + 6] = new Vector3(x, y, 0.5f);
                int j = (i + 1) % 6, k = i * 12;
                t[k] = i; t[k + 1] = j; t[k + 2] = i + 6;
                t[k + 3] = j; t[k + 4] = j + 6; t[k + 5] = i + 6;
                t[k + 6] = 12; t[k + 7] = j; t[k + 8] = i;
                t[k + 9] = 13; t[k + 10] = i + 6; t[k + 11] = j + 6;
            }
            v[12] = new Vector3(0f, 0f, -0.5f);
            v[13] = new Vector3(0f, 0f, 0.5f);
            var colores = new Color[14];
            for (int i = 0; i < colores.Length; i++) colores[i] = Color.white * (i < 6 ? 1f : 0.75f) + new Color(0f, 0f, 0f, i < 6 ? 0f : 0.25f);
            prisma = new Mesh { name = "SP_Casquillo", hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = t, colors = colores };
            prisma.RecalculateNormals();
            prisma.RecalculateBounds();
            return prisma;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => prisma = null;
    }
}
