using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Vehicles;
using SP.Presentation;

namespace SP.Combat
{
    // Viaja, comprueba su propio impacto por distancia (sin física) y
    // se devuelve solo al pool. Nunca lo instancia nadie salvo el pool.
    // [DefaultExecutionOrder(-50)]: los proyectiles tienen que evaluar su
    // impacto DESPUES de que WorldSimulationDriver mueva a todo el mundo en
    // este mismo frame (-100), no antes -- si no, el orden relativo entre
    // "el soldado se movio" y "la bala revisa que toco" quedaba librado al
    // orden interno no documentado de Unity.
    [DefaultExecutionOrder(-50)]
    public class Projectile : MonoBehaviour, IPoolable
    {
        // Del plan del usuario: "La velocidad de los proyectiles todos
        // deben ser rezonables rapidos. Ahora son muy lentos. Deben ser
        // casi instantaneos". Medido con la velocidad vieja (40 m/s): la
        // bala tardaba 1,25 s en cruzar 50 metros y 0,75 s en llegar a 30.
        // Se le ve el viaje: no es un disparo, es un proyectil lento.
        //
        // 160 m/s deja 50 m en 0,31 s y 30 m en 0,19 s -- se lee como
        // instantaneo y la trazadora todavia se ve. Mas rapido que esto la
        // trazadora deja de existir en pantalla y el tiro pierde la unica
        // lectura visual que tiene.
        //
        // Es const y publica porque TurretWeapon necesita EXACTAMENTE este
        // numero para predecir donde va a caer su tiro. Antes lo tenia
        // copiado a mano con un comentario pidiendo que se actualizaran
        // los dos a la vez: eso es justo lo que no pasa.
        public const float VelocidadBase = 260f;

        [SerializeField] float speed = VelocidadBase;
        [SerializeField] float lifetime = 3f;
        [SerializeField] float hitRadius = 1f;
        [SerializeField] float groundImpactHeight = 0.15f;
        internal float Lifetime => lifetime;
        internal float HitRadius => hitRadius;
        internal float GroundImpactHeight => groundImpactHeight;

        static int nextInstanceId = 1;

        internal int damage;
        internal int ownerId;
        internal TeamId ownerTeam;
        internal float age;
        internal bool active;
        internal ProjectilePool pool;
        int instanceId;
        internal Renderer cachedRenderer;
        internal bool ownMaterialReady;

        // BUG REAL de rendimiento con muchos disparos a la vez: estos dos
        // predicados eran lambdas creadas DENTRO de BuscarBlancoEnElTramo
        // (una por cada paso del muestreo, hasta 5 por bala por frame) y de
        // SuprimirCercanos (una por chequeo). Con varias balas en vuelo eso
        // es basura de GC constante en el camino mas caliente del juego.
        // ownerTeam no cambia en la vida del proyectil, asi que se arman
        // UNA sola vez por disparo (en Configure) y se reusan siempre.
        internal System.Func<SP.Actors.Soldier, bool> predicadoObjetivo;
        internal System.Func<SP.Actors.Soldier, bool> predicadoSupresion;
        // 0 = proyectil normal (solo le pega a lo que toca). >0 = granada
        // de tanque: al impactar, reparte daño a todo lo que esté en este
        // radio y dibuja la esfera de explosión (ImpactFx.SpawnExplosion)
        // en vez del impacto chico normal.
        internal float explosionRadius;

        // Caida por gravedad. 0 = trayectoria recta (armas de mano: el
        // proyectil viaja tan poco tiempo que un arco no aportaria nada y
        // volveria impredecible el tiro a quemarropa). >0 = arco de
        // tanque, que es lo que le da al artillero una habilidad propia
        // en vez de apuntar y listo.
        internal float gravity;
        internal Vector3 velocity;
        internal float effectiveSpeed;

        // BUG REAL encontrado al testear la balistica: el proyectil de la
        // torreta nace en la boca del cañon, que esta a menos de 2.5 m del
        // centro del chasis -- justo dentro del radio con el que el propio
        // proyectil detecta vehiculos. El tanque se pegaba un tiro a si
        // mismo en el PRIMER tick de cada disparo, sin salir nunca. Por eso
        // el vehiculo aparecia destruido una y otra vez en las pruebas y yo
        // lo atribuia a los enemigos.
        internal SP.Vehicles.Vehicle ignoreVehicle;
        internal float multiplicadorVsVehiculo = 1f;
        internal bool mataLivianos;   // Bug #25: el canon del tanque del jugador revienta de un tiro a los vehiculos livianos (sin subirle el dano al jefe)

        // Item 194: si ya sono el silbido de esta bala. Es UNA sola vez por
        // proyectil: sin esto, mientras la bala atraviesa la esfera de 3 m
        // se cumple la condicion en varios ticks seguidos y saldrian cuatro
        // o cinco silbidos superpuestos por bala -- que ademas se comerian
        // el pool de voces entero en un tiroteo. Se resetea en OnDespawn,
        // junto a gravity e ignoreVehicle, porque el pool REUSA la misma
        // instancia: sin resetear, cada objeto del pool silbaria una unica
        // vez en toda la partida y nunca mas.
        internal bool whizzPlayed;

        public float Gravity => gravity;
        public Vector3 Velocity => velocity;
        internal float vidaExtra;
        public void Durar(float segundosExtra) => vidaExtra = segundosExtra;   // tiros en arco alto
        public float RadioDeExplosion => explosionRadius;
        public int InstanciaId => instanceId;
        public TeamId BandoDelDueno => ownerTeam;

        // Gancho de SP.Efectos (CB-18/19/20): una bala comun (sin explosion) pego contra el escenario o el piso.
        // (punto, normal, direccion de la bala, collider o null si fue el piso, bando del que disparo)
        public static event System.Action<Vector3, Vector3, Vector3, Collider, TeamId> ImpactoEnEscenario;

        public static void AvisarImpacto(Vector3 punto, Vector3 normal, Vector3 direccion, Collider collider, TeamId bando)
        {
            try { ImpactoEnEscenario?.Invoke(punto, normal, direccion, collider, bando); }
            catch (System.Exception e) { Debug.LogException(e); }   // un efecto roto no puede dejar la bala viva
        }

        int poolGeneration;
        public int PoolGeneration { get => poolGeneration; set => poolGeneration = value; }

        internal const float RestScale = 0.2f; // debe coincidir con la escala del prefab (BuildAndSaveProjectilePrefab)
        internal const float TraceStretch = 4.5f;

        // Instancias actualmente en vuelo. Permite avanzar la simulación
        // manualmente (tests) sin depender del bucle de Update de Unity.
        public static readonly List<Projectile> ActiveInstances = new List<Projectile>();

        // Los estaticos sobreviven a "Enter Play Mode" sin domain reload: sin
        // este reset, ActiveInstances arrastraria referencias fake-null de
        // proyectiles de la sesion de Play ANTERIOR (mismo patron que
        // AlertQueue.ResetOnLoad), inflando el contador de PerfHudView y
        // arriesgando a que AutoDemoRunner agarre una referencia vieja.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetActiveInstancesOnLoad() => ActiveInstances.Clear();

        // Variante por arma y bando (EstiloDeFuego): forma, color, grosor, largo y halo. La llama quien sabe que arma disparo;
        // los vehiculos conservan su trazadora de contraste.
        public EstiloDeTrazadora Estilo { get; internal set; }
        public WeaponKind Arma { get; internal set; }
        public Color ColorVisible => cachedRenderer != null && cachedRenderer.sharedMaterial != null ? cachedRenderer.sharedMaterial.color : Color.white;
        public Vector3 OrigenDeVuelo => origenDeVuelo;

        public static readonly Color ColorDeTrazadoraEnemiga = new Color(1f, 0.14f, 0.04f, 1f);
        public static readonly Color ColorDeTrazadoraAliada = new Color(0.25f, 0.85f, 1f, 1f);
        internal bool esDeVehiculoEnemigo;
        public bool EsDeVehiculoEnemigo => esDeVehiculoEnemigo;
        internal Transform halo;
        internal SpriteRenderer haloSr;

        void OnDestroy() { if (halo != null) Destroy(halo.gameObject); }

        internal bool ocultaPorCamara;
        internal Vector3 escalaBase = Vector3.one, origenDeVuelo;

        // El material se garantiza al DESPERTAR, no solo al disparar. Los
        // proyectiles del pool nacen todos juntos al arrancar la partida y
        // se quedan esperando; hasta que a uno le tocaba su primer disparo
        // tenia el Renderer sin material, y un renderer sin material se
        // dibuja magenta. Bastaba con que algo lo activara antes de
        // llamarle Launch (o con que quedara guardado asi en la escena,
        // que es lo que le paso a los 108 clones que habia horneados en
        // SC_Gameplay) para tener cubos rosas por el mapa.
        void Awake() => AsegurarMaterial();

        // Las partes se arman una sola vez por bala: al despertar o, fuera de Play (sin Awake), en el primer uso.
        ProjectilePartes partes;
        ProjectilePartes Partes => partes ?? (partes = new ProjectilePartes(this));

        public void Configure(ProjectilePool owningPool, Vector3 position, Vector3 direction, int shooterId, TeamId shooterTeam, int dmg, Color? color = null, float explosionRadiusValue = 0f, float gravityValue = 0f, SP.Vehicles.Vehicle sourceVehicle = null, float speedMultiplier = 1f, float multiplicadorVsVehiculoValue = 1f, bool mataLivianosValue = false)
            => Partes.vuelo.Configure(owningPool, position, direction, shooterId, shooterTeam, dmg, color, explosionRadiusValue, gravityValue, sourceVehicle, speedMultiplier, multiplicadorVsVehiculoValue, mataLivianosValue);
        public void Tick(float dt) => Partes.vuelo.Tick(dt);
        public void PonerEstilo(WeaponKind arma) => Partes.trazadora.PonerEstilo(arma);
        void AsegurarMaterial() => Partes.trazadora.AsegurarMaterial();
        void OcultarSiPegadaALaCamara() => Partes.trazadora.OcultarSiPegadaALaCamara();   // un check la llama por reflexion
        void LateUpdate() => Partes.trazadora.LateUpdate();

        public static void ExplodeAt(Vector3 point, float radius, int damage, int ownerId, TeamId? spareTeam, SP.Vehicles.Vehicle ignoreVehicle = null, float multiplicadorVsVehiculo = 1f, SP.Vehicles.Vehicle impactoDirecto = null, bool mataLivianos = false, TipoDeExplosion tipo = TipoDeExplosion.Canon)
            => ProjectileExplosion.ExplodeAt(point, radius, damage, ownerId, spareTeam, ignoreVehicle, multiplicadorVsVehiculo, impactoDirecto, mataLivianos, tipo);
        public static void DestruirObstaculosEnRadio(Vector3 point, float radius, int ownerId = -1) => ProjectileExplosion.DestruirObstaculosEnRadio(point, radius, ownerId);
        // Una vez por frame (WorldSimulationDriver.Step).
        public static void BombearEfectosDeExplosion() => ProjectileEfectosExplosion.BombearEfectosDeExplosion();
        public static bool CruzaElCuerpo(Collider cuerpo, Vector3 previa, Vector3 muestra, out Vector3 punto) => ProjectileSoldados.CruzaElCuerpo(cuerpo, previa, muestra, out punto);

        public void OnSpawn()
        {
            age = 0f;
            vidaExtra = 0f;
            active = true;
            instanceId = nextInstanceId++;
            if (!ActiveInstances.Contains(this)) ActiveInstances.Add(this);
        }

        public void OnDespawn()
        {
            active = false;
            esDeVehiculoEnemigo = false;
            Estilo = default; Arma = WeaponKind.Rifle;
            if (ocultaPorCamara) { ocultaPorCamara = false; if (cachedRenderer != null) cachedRenderer.enabled = true; }
            if (halo != null) halo.gameObject.SetActive(false);
            gravity = 0f;
            ignoreVehicle = null;
            whizzPlayed = false;
            pendienteCol = null;
            ActiveInstances.Remove(this);
            // Vuelve a escala de reposo uniforme: sin esto, la proxima vez
            // que el pool reutilice este mismo objeto para un impacto (no
            // un vuelo), o si algo lo inspecciona en el pool, quedaria
            // con el estiramiento de la trazadora del disparo anterior.
            transform.localScale = Vector3.one * RestScale;
        }

        static readonly int S_ProjTick = SP.Core.PerfSec.Id("Proj.Tick");
        void Update() { long tp = SP.Core.PerfSec.T(); Tick(Time.deltaTime); SP.Core.PerfSec.F(S_ProjTick, tp); }

        // R20 (#995): impacto contra un collider mas grande que su malla cuya malla queda mas alla de este cuadro: se cobra cuando el tramo llega.
        internal Collider pendienteCol; internal Vector3 pendientePunto, pendienteNormal;

        // R20 (#995): ultimo impacto de una bala contra el escenario (para los checks).
        public static int SerieDeImpactosDelMundo { get; internal set; }
        public static Collider UltimoColliderDelMundo { get; internal set; }
        public static Vector3 UltimoPuntoDelMundo { get; internal set; }
        public static GameObject UltimoDecal { get; internal set; }
        public static int InvisiblesAtravesados { get; internal set; }
        public static SP.Actors.Soldier UltimoSoldadoImpactado { get; internal set; }
        public static int SerieDeImpactosEnSoldado { get; internal set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarDiagnosticoDelMundo() { SerieDeImpactosDelMundo = 0; UltimoColliderDelMundo = null; UltimoDecal = null; InvisiblesAtravesados = 0; UltimoSoldadoImpactado = null; SerieDeImpactosEnSoldado = 0; ImpactoEnEscenario = null; }

        // Fuego de supresion: una bala que pasa a menos de 2 m de un soldado enemigo suyo lo agacha unos segundos.
        // Se revisa unas 12 veces por segundo por bala, contra la grilla espacial (no un barrido de todos los soldados).
        internal float proximaSupresion;
        public const float RadioDeSupresion = 2f;

        internal SP.Vehicles.Vehicle impactoDirecto;   // Ronda 13 (T2): vehiculo que el proyectil acaba de tocar (solo durante Explode)
        internal void Explode(Vector3 point) => ExplodeAt(point, explosionRadius, damage, ownerId, ownerTeam, ignoreVehicle, multiplicadorVsVehiculo, impactoDirecto, mataLivianos,
            ignoreVehicle != null ? TipoDeExplosion.Canon : TipoDeExplosion.Cohete);

        // G1: el barril explosivo (ObstacleMarker.Estallar) necesita la
        // MISMA explosión con caída de daño, línea de vista y feedback
        // (VFX/SFX/sacudida de cámara) que ya tiene la granada del tanque,
        // en vez de una copia que fuera divergiendo. Se extrajo a estática
        // con spareTeam NULLABLE porque el barril no tiene equipo propio
        // que perdonar -- a diferencia de un disparo, tiene que dañar a
        // los dos bandos por igual.
        // Las explosiones tambien rompen obstaculos destructibles (antes solo
        // las balas). Es lo que le da utilidad al cañon del tanque: derriba las
        // coberturas y las brechas del enemigo. Multiplicador sobre el daño de
        // una bala normal, con caida hacia el borde.
        public const float FactorDanoDeExplosionAObstaculos = 3f;
        // Bug #25/#34 (14/12): era 250, pero camionetas y helicopteros de descarga tienen 260: el cohete (95 x 2,5 = 237) los dejaba con ~20 de vida y el canon (45) ni los rozaba.
        public const int VidaMaximaDeVehiculoLiviano = 300;

        // WP8 (#078): las torres del cuartel (ObstacleMarker.SoloExplosiones) ignoran las balas y solo cobran esto. Vale mientras corre DanarObstaculos.
        public static bool DanoDeExplosionEnCurso { get; internal set; }
        // WP8 (#078): una explosion a menos de esta distancia rompe una luminaria (reflector del cuartel, farola con lampara).
        public const float AlcanceDeExplosionSobreLuminarias = 3.5f;

        // #57: la granada de mano no solo hace dano con caida: derriba de una vez todo lo destruible dentro de su radio de destruccion
        // (arboles, matorrales, muros segmentados, props). Lo marcado Indestructible (muros a trepar, escaleras, limites del mundo) NO cae.
        public static int DestruidosPorGranada { get; internal set; }

        public static System.Action<Vector3, float, TipoDeExplosion> AlExplotar;   // lo escucha el anfitrion de un cooperativo

        // Presupuesto de efectos de explosion (ver ExplodeAt). 3 por frame a 60 fps = 180/s: lo normal no se toca nunca; solo recorta rafagas.
        public static int MaxExplosionesVisualesPorFrame = 3;
        public const int MaxColaDeEfectos = 24;
        public static int ExplosionesConEfectoInmediato { get; internal set; }
        public static int ExplosionesDiferidas { get; internal set; }
        public static int ExplosionesSinEfectoPorCola { get; internal set; }
        public static int EfectosEnCola => ProjectileEfectosExplosion.colaDeEfectos.Count;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarEfectosDeExplosion() { ProjectileEfectosExplosion.colaDeEfectos.Clear(); ProjectileEfectosExplosion.frameDeEfectos = -1; ProjectileEfectosExplosion.efectosEnElFrame = 0; ExplosionesConEfectoInmediato = ExplosionesDiferidas = ExplosionesSinEfectoPorCola = 0; }

        // Alcance de la fase amplia (m desde el pivote del soldado) para que la caja de la cabeza entre en juego.
        public const float RangoAmpliadoParaCabeza = 1.7f;

        // Cuanto se le perdona a una bala. No es el tamaño del soldado:
        // es el margen del muestreo, que avanza a saltos de hitRadius por
        // el tramo y nunca cae exactamente sobre la superficie.
        public const float RadioDeBala = 0.12f;

        // BUG REAL, medido: el impacto se resolvia con la distancia al
        // CENTRO del soldado contra hitRadius (1 m), y el cuerpo mide 0,98
        // de ancho -- 0,49 de medio ancho. O sea que la caja de impacto era
        // el doble de ancha que el soldado. Barriendo el costado de a 10 cm:
        //
        //     de 0,0 a 0,9 m de costado   6 de 6 impactos
        //     de 1,0 m en adelante        0 de 6
        //
        // Una bala que pasa 41 cm POR FUERA del hombro hacia daño igual.
        // Del lado del jugador se siente como que el juego regala tiros; y
        // del otro lado, como que los enemigos te pegan por huecos por los
        // que claramente no pasaron.
        //
        // La grilla sigue siendo la fase amplia (barata, por celdas): lo
        // que cambia es que ahora la ultima palabra la tiene el collider
        // del soldado, que es la misma forma que se ve en pantalla.
        // FEATURE headshot: lo decide la caja de la cabeza (HitboxCabeza), pegada al hueso Head.
        internal bool ultimoImpactoFueCabeza;

        // #107/#108: el headshot del bando jugador sobre un enemigo mata al instante. Interruptor solo para los checks que miden varios tiros a la cabeza.
        public static bool HeadshotMataAlInstante = true;
        // Modos de dos bandos iguales (RTS): apaga las ventajas que la campana da solo al bando del jugador (la caja de cabeza,
        // el repliegue del herido en AiBrain y el multiplicador contra vehiculos en WeaponHolder).
        public static bool BandosIguales;
        public static int HeadshotsDelJugador { get; internal set; }
        public static Vector3 UltimoImpactoEnSoldado { get; internal set; }   // donde pego la ultima bala a un soldado (checks)
        public static bool UltimoImpactoFueCabeza { get; internal set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarHeadshots() { HeadshotsDelJugador = 0; HeadshotMataAlInstante = true; BandosIguales = false; }

        internal void Expire()
        {
            if (!active) return;
            active = false;
            EventBus.Instance.Publish(new ProjectileReturnedEvent(instanceId));
            pool?.Release(this);
        }
    }
}
