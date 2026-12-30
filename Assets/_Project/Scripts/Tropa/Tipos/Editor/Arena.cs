using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;

namespace SP.Tropa.Tipos
{
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public sealed class HechoDeAttribute : System.Attribute
    {
        public readonly ClaseDeTropa Clase;
        public HechoDeAttribute(ClaseDeTropa clase) => Clase = clase;
    }

    // El hecho de arena de un tipo: un escenario chico y algo que solo la conducta de ese tipo logra en el.
    // Se corre igual en edicion (simulacion a mano) y en Play (banco).
    public abstract class HechoDeArena
    {
        public abstract string Texto { get; }
        public virtual float Segundos => 14f;
        public abstract void Montar(Arena a);
        public virtual void Paso(Arena a, float dt) { }
        public abstract bool Cumplido(Arena a);
        public virtual string Detalle(Arena a) => "";
    }

    // Escenario de prueba alrededor de un origen: el sujeto de la tropa, aliados, maniquies, muros y contadores.
    // Coordenadas relativas al origen: x a la derecha, z adelante (el sujeto mira a +z).
    public sealed class Arena
    {
        public readonly Vector3 Origen;
        readonly GameObject aliado, enemigo;
        readonly Transform raiz;
        public Soldier Sujeto { get; private set; }
        public SoldadoDeTipo Vivo { get; private set; }
        // Una clase comun puesta en el lugar no tiene conducta: se mide como quien no hizo nada de lo suyo.
        public ConductaDeTipo Conducta => Vivo != null && Vivo.Conducta != null ? Vivo.Conducta : nada ?? (nada = SinConducta.De(Sujeto));
        ConductaDeTipo nada;
        sealed class SinConducta : ConductaDeTipo
        {
            protected override bool Decidir(float dt) => false;
            public static SinConducta De(Soldier s) { var c = new SinConducta(); c.Enganchar(null, s, CatalogoDeTropa.Tipos[0]); return c; }
        }
        public float T { get; private set; }
        public readonly List<Soldier> Aliados = new List<Soldier>();
        public readonly List<Soldier> Enemigos = new List<Soldier>();
        readonly Dictionary<int, int> danoRecibido = new Dictionary<int, int>();
        readonly Dictionary<int, int> danoHecho = new Dictionary<int, int>();
        readonly Dictionary<int, int> bajasDe = new Dictionary<int, int>();
        sealed class Marcha { public Soldier s; public Vector3 destino; public float velocidad; }
        sealed class Tirador { public Soldier s; public Soldier blanco; public int dano; public float cada, reloj; }
        readonly List<Marcha> marchas = new List<Marcha>();
        readonly List<Tirador> tiradores = new List<Tirador>();
        System.IDisposable suscripcion;
        int numero;

        public static float Pivote => SoldierMotor.PivoteSobrePiso;

        public Arena(Vector3 origen, GameObject prefabAliado, GameObject prefabEnemigo, Transform raiz = null)
        {
            Origen = origen; aliado = prefabAliado; enemigo = prefabEnemigo;
            this.raiz = raiz != null ? raiz : new GameObject("Arena").transform;
            suscripcion = EventBus.Instance.Subscribe<DamageTakenEvent>(AlDano);
        }

        public Transform Raiz => raiz;
        // En Play la arena ya lleva segundos andando (caminar, correr) cuando empieza el hecho: su reloj arranca en 0 como en edicion.
        public void ReiniciarReloj() => T = 0f;
        public Vector3 P(float x, float z, float y = -1f) => Origen + new Vector3(x, y < 0f ? Pivote : y, z);

        // El sujeto nace por la misma fabrica que usan los modos.
        public Soldier PonerSujeto(ClaseDeTropa clase, float x = 0f, float z = 0f, TeamId bando = TeamId.Player)
        {
            Sujeto = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = bando == TeamId.Player ? aliado : enemigo, Padre = raiz, Nombre = "Sujeto_" + clase, Bando = bando, Clase = clase,
                Vida = SP.Dominio.TiendaDeUnidades.VidaDe(clase, 1f), Punto = P(x, z, 0f), Rumbo = Quaternion.identity });
            Vivo = Sujeto.GetComponent<SoldadoDeTipo>();
            return Sujeto;
        }

        Soldier Maniqui(GameObject prefab, TeamId bando, float x, float z, int vida, string nombre)
        {
            var go = Object.Instantiate(prefab, P(x, z), Quaternion.Euler(0f, bando == TeamId.Enemy ? 180f : 0f, 0f), raiz);
            go.name = nombre + "_" + (++numero);
            var s = go.GetComponent<Soldier>();
            s.Configure(go.name, bando, RoleType.Assault, vida);
            s.Bootstrap();
            ActorRegistry.Register(s);
            if (s.Brain != null) { s.Brain.enabled = false; s.Brain.Anulado = true; }
            if (s.Weapon != null && ProjectilePool.Activo != null) s.Weapon.SetPool(ProjectilePool.Activo);
            return s;
        }

        // Aliado quieto (maniqui con vida). herido01 < 1 lo deja lastimado.
        public Soldier Aliado(float x, float z, int vida = 100, float herido01 = 1f)
        {
            var s = Maniqui(aliado, Sujeto != null ? Sujeto.Team : TeamId.Player, x, z, vida, "Maniqui_Aliado");
            if (herido01 < 1f) s.Health.RestaurarVida(Mathf.Max(0, Mathf.RoundToInt(vida * herido01)));
            Aliados.Add(s);
            return s;
        }

        public Soldier Enemigo(float x, float z, int vida = 200)
        {
            var bando = Sujeto != null && Sujeto.Team == TeamId.Enemy ? TeamId.Player : TeamId.Enemy;
            var s = Maniqui(bando == TeamId.Enemy ? enemigo : aliado, bando, x, z, vida, "Maniqui_Enemigo");
            Enemigos.Add(s);
            return s;
        }

        public void Caminar(Soldier s, float x, float z, float velocidad = 2f) => marchas.Add(new Marcha { s = s, destino = P(x, z), velocidad = velocidad });

        // El maniqui 'tirador' le pega a 'blanco' cada tanto (dano directo, sin bala): mete fuego enemigo sin azar.
        public void Disparale(Soldier tirador, Soldier blanco, int dano = 6, float cada = 1f) => tiradores.Add(new Tirador { s = tirador, blanco = blanco, dano = dano, cada = cada });

        public GameObject Muro(float x, float z, float ancho, float alto, float fondo)
        {
            var go = ObrasDeTropa.Bloque("Muro", Origen + new Vector3(x, alto * 0.5f, z), new Vector3(ancho, alto, fondo), Tinta.Gris, true);
            go.transform.SetParent(raiz, true);
            Physics.SyncTransforms();
            return go;
        }

        void AlDano(DamageTakenEvent e)
        {
            danoRecibido.TryGetValue(e.TargetId, out var r); danoRecibido[e.TargetId] = r + e.Amount;
            danoHecho.TryGetValue(e.AttackerId, out var h); danoHecho[e.AttackerId] = h + e.Amount;
            if (e.RemainingHealth <= 0) { bajasDe.TryGetValue(e.AttackerId, out var b); bajasDe[e.AttackerId] = b + 1; }
        }

        public int DanoA(Soldier s) => s != null && danoRecibido.TryGetValue(s.Id, out var v) ? v : 0;
        public int DanoDelSujeto() => Sujeto != null && danoHecho.TryGetValue(Sujeto.Id, out var v) ? v : 0;
        public int DanoDe(Soldier s) => s != null && danoHecho.TryGetValue(s.Id, out var v) ? v : 0;
        public int BajasDelSujeto() => Sujeto != null && bajasDe.TryGetValue(Sujeto.Id, out var v) ? v : 0;
        public int Obras(string tipo) => ObrasDeTropa.Contar(tipo, Sujeto != null ? Sujeto.Id : -1);
        public float DistanciaDelSujeto(Vector3 p) { var d = Sujeto.transform.position - p; d.y = 0f; return d.magnitude; }

        // Lo que corre en cada cuadro antes de la simulacion del juego (Play) o junto con ella (edicion).
        public void Avanzar(float dt)
        {
            T += dt;
            for (int i = 0; i < marchas.Count; i++)
            {
                var m = marchas[i];
                if (m.s == null || !m.s.Health.IsAlive) continue;
                var d = m.destino - m.s.transform.position; d.y = 0f;
                float paso = m.velocidad * dt;
                if (d.magnitude <= paso) continue;
                m.s.transform.position += d.normalized * paso;
                m.s.transform.rotation = Quaternion.LookRotation(d.normalized);
            }
            for (int i = 0; i < tiradores.Count; i++)
            {
                var t = tiradores[i];
                if (t.s == null || t.blanco == null || !t.s.Health.IsAlive || !t.blanco.Health.IsAlive) continue;
                t.reloj += dt;
                if (t.reloj >= t.cada) { t.reloj = 0f; t.blanco.Health.TakeDamage(t.dano, t.s.Id); }
            }
        }

        public void Desmontar()
        {
            suscripcion?.Dispose(); suscripcion = null;
            foreach (var s in Aliados) if (s != null) ActorRegistry.Unregister(s);
            foreach (var s in Enemigos) if (s != null) ActorRegistry.Unregister(s);
            if (Sujeto != null) FabricaDeSoldados.Retirar(Sujeto);
            ObrasDeTropa.Limpiar();
            if (raiz != null) { if (Application.isPlaying) Object.Destroy(raiz.gameObject); else Object.DestroyImmediate(raiz.gameObject); }
        }
    }

    // Piso y malla de navegacion para una arena (en edicion y en Play).
    public sealed class SueloDeArena
    {
        NavMeshDataInstance malla;
        public readonly GameObject Piso;

        public SueloDeArena(Transform padre, Vector3 centro, float lado, Color color)
        {
            Piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Piso.name = "Piso";
            Piso.transform.SetParent(padre, false);
            Piso.transform.position = centro + Vector3.down * 0.5f;
            Piso.transform.localScale = new Vector3(lado, 1f, lado);
            Piso.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("tropa_piso", color, 0.08f);
            Physics.SyncTransforms();
            var fuentes = new List<NavMeshBuildSource>
            {
                new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(lado, 1f, lado), transform = Matrix4x4.Translate(centro + Vector3.down * 0.5f), area = 0 }
            };
            var datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(Vector3.zero, new Vector3(lado, 12f, lado)), centro, Quaternion.identity);
            malla = NavMesh.AddNavMeshData(datos);
        }

        public void Quitar() => malla.Remove();
    }
}
