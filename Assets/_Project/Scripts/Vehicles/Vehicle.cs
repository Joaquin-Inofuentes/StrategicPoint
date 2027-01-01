using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;

namespace SP.Vehicles
{
    // Vehículo con 4 asientos: conductor, artillero y dos pasajeros. Los
    // soldados que suben quedan ocultos (su cuerpo se desactiva) y el
    // vehículo pasa a moverlos a todos con su propio transform.
    public class Vehicle : MonoBehaviour
    {
        // Reusa el mismo componente Health que los soldados (no se registra
        // en ActorRegistry: eso es solo para sensado de soldados, el
        // vehículo no lo necesita). Le da al tanque vida real -- antes un
        // proyectil que le pegaba solo disparaba el flash de la mirilla,
        // sin bajarle nada.
        [SerializeField] int maxHealth = 260;
        Health health;
        bool healthBootstrapped;

        public Health Health
        {
            get
            {
                if (!healthBootstrapped)
                {
                    healthBootstrapped = true;
                    health = GetComponent<Health>();
                    if (health == null) health = gameObject.AddComponent<Health>();
                    health.Initialize(-1, maxHealth);
                }
                return health;
            }
        }

        // Antes el tanque podía llegar a 0 de vida y seguir manejándose,
        // disparando y subiendo gente como si nada -- la barra de vida
        // bajaba pero no pasaba NADA. Ahora, al morir: expulsa a todos
        // los ocupantes, se apagan motor/torreta/IA, y el chasis queda
        // bien oscuro (carcasa quemada) en vez de su color normal.
        public bool IsDestroyed { get; internal set; }

        // Partes (Vehicle*.cs). El estado son campos de esta clase: la foto de ReservaDeVehiculos los restaura por reflexion.
        VehiclePartes partes;
        VehiclePartes P => partes ??= new VehiclePartes(this);

        // WP9b (#097): fraccion de la vida maxima por debajo de la cual el vehiculo NO baja nunca (el jefe "queda con poca vida y nunca baja
        // del 5 %"; el tanque de la carrera, del 20 %). 0 = sin piso. Reemplaza a la curacion "magica" que hacia el director.
        public float PisoDeVida01 { get; set; }
        public int PisoDeVida => PisoDeVida01 > 0f ? Mathf.CeilToInt(Health.MaxHealth * PisoDeVida01) : 0;

        // WP9b (#097): filtro opcional del dano que recibe (el jefe solo siente cohetes y explosivos: una bala hace 1). Recibe el dano ya
        // calculado por el proyectil y devuelve el que se aplica. null = sin filtro.
        public Func<int, int> AjusteDeDano { get; set; }
        // Verdadero mientras una EXPLOSION (cohete, granada, obus, carga) reparte dano a vehiculos: lo pone Projectile.ExplodeAt. Un golpe directo de bala no lo enciende.
        public static bool DanoDeExplosionEnCurso { get; set; }
        public const float DanoMinimoDeExplosion01 = 0.15f;

        public void TakeDamage(int amount, int attackerId, Vector3 origen) => P.dano.TakeDamage(amount, attackerId, origen);
        public void TakeDamage(int amount, int attackerId) => P.dano.TakeDamage(amount, attackerId);
        // Invitado de un cooperativo: copia la vida que mando el anfitrion; al llegar a cero revienta igual que alla.
        public void ReplicarVida(int vida) => P.dano.ReplicarVida(vida);

        // WP9b: deja la vida en esa fraccion (0..1) de la maxima, sin pasar por el dano (reparacion, reinicios).
        public void PonerVida01(float f) => Health.RestaurarVida(Mathf.Clamp(Mathf.RoundToInt(Health.MaxHealth * Mathf.Clamp01(f)), 1, Health.MaxHealth));

        // WP9b (#097): destruccion de GUION (la cinematica final).
        public void DestruirPorGuion() => P.dano.DestruirPorGuion();

        // Antes esto apagaba todo y oscurecia el chasis en un SOLO frame:
        // la muerte del elemento mas poderoso del campo era visualmente
        // anticlimatica. Ahora son dos etapas con un intervalo entre
        // medio: agonia (sistemas caidos, humo, todavia reconocible) y
        // explosion final (torreta por el aire, casco quemado).
        public const float AgonySeconds = 1.2f;
        public bool IsInAgony { get; internal set; }

        // Las dos torretas se resuelven UNA vez (antes UpdateInVehicle hacia dos Transform.Find por frame).
        // Cada una se busca por su pivote, sin adivinar (hay dos TurretWeapon: canon y metralleta).
        internal TurretWeapon torretaCanon, torretaMetralleta;
        internal Transform metralletaStandPoint;
        internal bool torretasResueltas;
        public TurretWeapon TorretaCanon { get { ResolverTorretas(); return torretaCanon; } }
        public TurretWeapon TorretaMetralleta { get { ResolverTorretas(); return torretaMetralleta; } }
        public bool FinalExplosionDone { get; internal set; }
        public void FinalExplosion() => P.destruccion.FinalExplosion();

        // Vehiculo ligero de Dominio: saca el montaje entero del canon (TurretMount), no solo lo apaga.
        public void QuitarCanon() => P.torretas.QuitarCanon();
        // Bug #322 ("quita la metralleta que llevo encima, que no dispare: solo yo disparo"): el tanque de la fuga va sin ametralladora.
        // Se apaga el montaje entero (arma, modelo y asiento de tiro); quitar=false lo devuelve (el jefe enemigo si la usa).
        public bool SinMetralleta { get; internal set; }
        public void QuitarMetralleta(bool quitar) => P.torretas.QuitarMetralleta(quitar);

        // Todos los vehiculos activos (para que la IA de las torretas pueda
        // elegir un tanque enemigo como blanco).
        public static readonly List<Vehicle> Todos = new List<Vehicle>();

        internal GameObject diamondMarker;
        internal Material diamondMaterial;

        bool esferasApagadas;

        void OnEnable() 
        { 
            SP.Core.WorldSystemsRegistry.Register(this); 
            if (!Todos.Contains(this)) Todos.Add(this); 
            if (!esferasApagadas)   // una vez: leer el nombre de cada pieza pide memoria, y el vehiculo de reserva se enciende muchas veces
            {
                esferasApagadas = true;
                foreach (var r in GetComponentsInChildren<MeshRenderer>(true))
                    if (r.name.Contains("Sphere") || r.GetComponent<SphereCollider>() != null) r.enabled = false;
            }
            P.pintura.CrearRombo();
            RefreshOccupancyColor();
        }
        void OnDisable() { SP.Core.WorldSystemsRegistry.Unregister(this); Todos.Remove(this); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetTodos() => Todos.Clear();

        // Equipo "dueño" del vehiculo (el de su tripulacion original): sirve
        // para pintarlo y para que las torretas sepan si es hostil.
        public SP.Combat.TeamId Bando { get; internal set; } = SP.Combat.TeamId.Player;

        // Tiñe el casco con el color del equipo (los tanques enemigos rojos).
        public void AsignarBando(SP.Combat.TeamId bando, Color tinte) => P.pintura.AsignarBando(bando, tinte);

        // Solo el bando, sin teñir (bug #047: las camionetas enemigas ya vienen pintadas de rojo, pero quedaban como
        // "Player": sin anillo de vida en la mira del cañon, barra verde y rombo azul en el minimapa).
        public void RepintarRombo() => PintarElRombo();
        public void MarcarBando(SP.Combat.TeamId bando) { Bando = bando; PintarElRombo(); }   // #417: el rombo ya sale del color del bando

        // Orden de asignación automática: pasajero antes que artillero, para
        // que ese asiento quede libre si el jugador quiere pasarse ahí (2).
        internal static readonly VehicleSeatRole[] AllRoles =
        {
            VehicleSeatRole.Driver, VehicleSeatRole.Passenger1, VehicleSeatRole.Passenger2, VehicleSeatRole.Gunner
        };

        internal readonly Dictionary<VehicleSeatRole, Soldier> seats = new Dictionary<VehicleSeatRole, Soldier>();
        internal readonly Dictionary<Soldier, Coroutine> mountAnimations = new Dictionary<Soldier, Coroutine>();
        internal readonly Dictionary<Soldier, Vector3> mountTrueScale = new Dictionary<Soldier, Vector3>();
        // Escala del soldado al subir, para devolversela al bajar. mountTrueScale no sirve para eso: la animacion de
        // subida la borra al terminar, y en Edit mode ni se llena.
        internal readonly Dictionary<Soldier, Vector3> escalaAlSubir = new Dictionary<Soldier, Vector3>();

        public bool IsMountAnimating(Soldier soldier) => mountAnimations.ContainsKey(soldier);

        // Antes de retirar de la escena unos restos: los materiales clonados no se liberan solos.
        public void LiberarMateriales() => P.pintura.LiberarMateriales();
        public void RefreshOccupancyColor() => P.pintura.RefreshOccupancyColor();

        // Feedback de color: el chasis se pone un poco más oscuro/saturado
        // cuando tiene gente adentro, y vuelve a su color de base al vaciarse.
        internal Renderer[] chassisRenderers;
        // BUG REAL ("el material del tanque esta roto"): baseColor salia del PRIMER renderer (el cubo gris 0,5 del blockout) y se
        // aplicaba a TODOS: los meshes del trimsheet (color blanco = la textura tal cual) quedaban multiplicados por gris 0,5 y por
        // el oscurecimiento de ocupado/danado: el tanque se veia casi negro. Las UV y la textura estaban bien. Ahora cada renderer
        // oscurece desde SU color, y el rombo del tanque (un Unlit propio) ya no se tine.
        internal Color[] baseColors;
        internal Color baseColor;
        internal bool colorCached;

        // Lo pone/saca PlayerInputDriver al entrar/salir de un asiento
        // (cualquiera, no solo artillero). Mismo patron que
        // VehicleBrain.IsPlayerDriving: barato de mantener porque solo
        // cambia en esos dos puntos, y evita que quien necesite saber
        // "esta el jugador ADENTRO de este vehiculo" (la vibracion del
        // cañon, item pedido explicito) tenga que salir a buscar al
        // PlayerInputDriver con un Find por disparo.
        public bool PlayerAboard { get; set; }

        public int Capacity => AllRoles.Length;
        public int OccupantCount => seats.Count;

        // Bug #069/#071: la camioneta de la Operacion se mueve sola y no tiene tripulacion (OccupantCount == 0), asi que todos los
        // buscadores la descartaban y los aliados no le disparaban. Un vehiculo es BLANCO HOSTIL para 'para' si es de otro bando,
        // esta entero y tiene tripulacion real o es un auto autonomo de la Operacion.
        int autonomo = -1;   // -1 sin resolver, 0 no, 1 si
        public bool EsAutonomo
        {
            get
            {
                if (autonomo < 0) autonomo = GetComponent<SP.Operacion.OperacionAuto>() != null || GetComponent<SP.Operacion.HelicopteroEnemigo>() != null ? 1 : 0;
                return autonomo == 1;
            }
        }
        public bool Hostil(SP.Combat.TeamId para) => Bando != para && !IsDestroyed && (seats.Count > 0 || EsAutonomo);
        public bool HasAnyRoom => seats.Count < Capacity;
        public Soldier Driver => seats.TryGetValue(VehicleSeatRole.Driver, out var s) ? s : null;
        // Bug #42: los tanques (nombre Tanque*) llevan al tirador de la metralleta dentro de la escotilla, sin cuerpo visible.
        public bool EsTanque => name.StartsWith("Tanque") || (Bando == TeamId.Player && TorretaCanon != null);
        public Soldier Gunner => seats.TryGetValue(VehicleSeatRole.Gunner, out var s) ? s : null;

        // Se pide varias veces por cuadro (minimapa, HUD): la lista se arma solo cuando cambian los asientos. Al cambiar se
        // hace una nueva (no se toca la anterior), asi que recorrerla mientras alguien baja sigue siendo seguro.
        internal List<Soldier> ocupantes;
        public IReadOnlyList<Soldier> Occupants
        {
            get
            {
                if (ocupantes == null)
                {
                    ocupantes = new List<Soldier>();
                    foreach (var role in AllRoles) if (seats.TryGetValue(role, out var s)) ocupantes.Add(s);
                }
                return ocupantes;
            }
        }

        // A donde debe CAMINAR un soldado para subir, ahora que el chasis
        // del vehiculo es solido para el movimiento (ver NavService.
        // BlocksMovement) -- antes AiBrain apuntaba directo a
        // transform.position (el pivote, adentro del chasis) porque total
        // el vehiculo no frenaba a nadie; con el chasis solido, apuntar al
        // pivote dejaria al soldado empujado contra el casco para siempre,
        // sin llegar nunca al arriveThreshold. El punto mas cercano de la
        // caja de colision, empujado un poco hacia afuera, es a donde de
        // verdad se puede LLEGAR caminando.
        [SerializeField] float margenAbordaje = 0.5f;
        internal float MargenAbordaje => margenAbordaje;

        // El punto del casco mas cercano (sobre la superficie, sin el margen).
        public Vector3 PuntoDelCasco(Vector3 desde) => P.abordaje.PuntoDelCasco(desde);
        public Vector3 ClosestBoardingPoint(Vector3 desde) => P.abordaje.ClosestBoardingPoint(desde);

        internal Collider colliderPrincipal;

        public bool IsSeatFree(VehicleSeatRole role) => !seats.ContainsKey(role);

        public VehicleSeatRole? FirstFreeSeat()
        {
            foreach (var role in AllRoles) if (!seats.ContainsKey(role)) return role;
            return null;
        }

        // Tripulacion de arranque (tanques enemigos): los soldados y su rol se
        // guardan en la escena y se suben al empezar Play, sin animacion. Los
        // asientos NO se serializan (viven en un diccionario), asi que subirlos
        // en el editor se perderia al entrar en Play.
        [SerializeField] Soldier[] tripulacionInicial;
        [SerializeField] VehicleSeatRole[] rolesIniciales;
        [SerializeField] bool esTanqueEnemigo;
        public bool EsTanqueEnemigo => esTanqueEnemigo;

        public void ConfigurarTripulacion(Soldier[] tripulantes, VehicleSeatRole[] roles, bool enemigo)
        {
            tripulacionInicial = tripulantes;
            rolesIniciales = roles;
            esTanqueEnemigo = enemigo;
        }

        void Start()
        {
            if (!Application.isPlaying) return;
            if (esTanqueEnemigo) AsignarBando(TeamId.Enemy, new Color(0.55f, 0.13f, 0.11f));
            SP.Presentation.BarraDeVidaVehiculo.Asegurar(this);   // ronda 13 (punto 9): barra de vida flotante
            // Desgaste visible (manchas, humo, chispas, fuego) segun la vida: propios, aliados y enemigos.
            DesgasteVisual.Precargar(transform).Fuente = () => Health.MaxHealth > 0 ? (float)Health.Current / Health.MaxHealth : 1f;
            if (tripulacionInicial == null) return;
            for (int i = 0; i < tripulacionInicial.Length; i++)
            {
                var s = tripulacionInicial[i];
                if (s == null) continue;
                var rol = rolesIniciales != null && i < rolesIniciales.Length ? rolesIniciales[i] : VehicleSeatRole.Driver;
                Mount(s, rol, instantaneo: true);
            }
        }

        // Ronda 13 (punto 12): FUENTE UNICA de "este soldado puede subir". Un tanque enemigo (con o sin tripulacion viva) NO
        // se aborda ni se puede mandar a abordar: solo se destruye. Lo usan Mount, las ordenes de montaje (IA, [G]/[U], RTS,
        // radial), el indicador de montaje, los carteles y la posesion desde RTS.
        public const string MotivoEnemigo = "TANQUE ENEMIGO: SOLO SE PUEDE DESTRUIR";
        public bool PuedeAbordar(Soldier soldier, out string motivo)
        {
            motivo = null;
            if (soldier == null) { motivo = "NADIE PARA SUBIR"; return false; }
            if (IsDestroyed) { motivo = "VEHICULO DESTRUIDO"; return false; }
            if (Bando == TeamId.Enemy && soldier.Team != TeamId.Enemy) { motivo = MotivoEnemigo; return false; }
            return true;
        }
        public bool PuedeAbordar(Soldier soldier) => PuedeAbordar(soldier, out _);

        internal readonly Dictionary<Soldier, Transform> padreAnterior = new Dictionary<Soldier, Transform>();
        internal Transform carritoDeParado;

        public bool Mount(Soldier soldier, VehicleSeatRole? preferredRole = null, bool instantaneo = false) => P.asientos.Mount(soldier, preferredRole, instantaneo);
        // Baja a un soldado y lo reaparece junto al vehículo.
        public bool Dismount(Soldier soldier) => P.asientos.Dismount(soldier);
        // Intercambia los asientos de dos ocupantes; false sin tocar nada si alguno no puede.
        public bool SwapSeats(Soldier a, Soldier b) => P.asientos.SwapSeats(a, b);
        // Pasa a un ocupante a otro asiento libre; false sin tocar nada si no puede.
        public bool MoveToSeat(Soldier soldier, VehicleSeatRole role) => P.asientos.MoveToSeat(soldier, role);

        void LateUpdate()
        {
            // Los montados estan inactivos y se quedaban en el punto donde subieron: los enemigos que cazan al escuadron caminaban hacia
            // ese punto viejo en vez de hacia el tanque. Se los lleva pegados al vehiculo.
            foreach (var o in seats.Values) if (o != null && !o.gameObject.activeSelf) o.transform.position = transform.position;
            PurgarOcupantesDestruidos();
            if (carritoDeParado != null)
            {
                ResolverTorretas();
                if (metralletaStandPoint != null)
                {
                    carritoDeParado.position = metralletaStandPoint.position;
                    carritoDeParado.rotation = metralletaStandPoint.rotation;
                }
            }
            P.pintura.SeguirRombo();
        }

        public VehicleSeatRole? RoleOf(Soldier soldier)
        {
            foreach (var kv in seats) if (kv.Value == soldier) return kv.Key;
            return null;
        }

        // Lo usa el HUD (VehicleStatusView) para mostrar la lista completa
        // de puestos ocupados, no solo el del jugador: seats es privado a
        // proposito (nadie de afuera deberia mutarlo), esto es la unica
        // puerta de lectura por asiento.
        public IReadOnlyList<VehicleSeatRole> AllSeatRoles => AllRoles;
        public Soldier SoldierInSeat(VehicleSeatRole role) => seats.TryGetValue(role, out var s) ? s : null;

        void ResolverTorretas() => P.torretas.ResolverTorretas();
        void PurgarOcupantesDestruidos() => P.asientos.PurgarOcupantesDestruidos();
        void PintarElRombo() => P.pintura.PintarElRombo();
    }
}
