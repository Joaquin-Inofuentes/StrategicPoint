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

        static int nextInstanceId = 1;

        int damage;
        int ownerId;
        TeamId ownerTeam;
        float age;
        bool active;
        ProjectilePool pool;
        int instanceId;
        Renderer cachedRenderer;
        bool ownMaterialReady;

        // BUG REAL de rendimiento con muchos disparos a la vez: estos dos
        // predicados eran lambdas creadas DENTRO de BuscarBlancoEnElTramo
        // (una por cada paso del muestreo, hasta 5 por bala por frame) y de
        // SuprimirCercanos (una por chequeo). Con varias balas en vuelo eso
        // es basura de GC constante en el camino mas caliente del juego.
        // ownerTeam no cambia en la vida del proyectil, asi que se arman
        // UNA sola vez por disparo (en Configure) y se reusan siempre.
        System.Func<SP.Actors.Soldier, bool> predicadoObjetivo;
        System.Func<SP.Actors.Soldier, bool> predicadoSupresion;
        // 0 = proyectil normal (solo le pega a lo que toca). >0 = granada
        // de tanque: al impactar, reparte daño a todo lo que esté en este
        // radio y dibuja la esfera de explosión (ImpactFx.SpawnExplosion)
        // en vez del impacto chico normal.
        float explosionRadius;

        // Caida por gravedad. 0 = trayectoria recta (armas de mano: el
        // proyectil viaja tan poco tiempo que un arco no aportaria nada y
        // volveria impredecible el tiro a quemarropa). >0 = arco de
        // tanque, que es lo que le da al artillero una habilidad propia
        // en vez de apuntar y listo.
        float gravity;
        Vector3 velocity;
        float effectiveSpeed;

        // BUG REAL encontrado al testear la balistica: el proyectil de la
        // torreta nace en la boca del cañon, que esta a menos de 2.5 m del
        // centro del chasis -- justo dentro del radio con el que el propio
        // proyectil detecta vehiculos. El tanque se pegaba un tiro a si
        // mismo en el PRIMER tick de cada disparo, sin salir nunca. Por eso
        // el vehiculo aparecia destruido una y otra vez en las pruebas y yo
        // lo atribuia a los enemigos.
        SP.Vehicles.Vehicle ignoreVehicle;
        float multiplicadorVsVehiculo = 1f;
        bool mataLivianos;   // Bug #25: el canon del tanque del jugador revienta de un tiro a los vehiculos livianos (sin subirle el dano al jefe)

        // Item 194: si ya sono el silbido de esta bala. Es UNA sola vez por
        // proyectil: sin esto, mientras la bala atraviesa la esfera de 3 m
        // se cumple la condicion en varios ticks seguidos y saldrian cuatro
        // o cinco silbidos superpuestos por bala -- que ademas se comerian
        // el pool de voces entero en un tiroteo. Se resetea en OnDespawn,
        // junto a gravity e ignoreVehicle, porque el pool REUSA la misma
        // instancia: sin resetear, cada objeto del pool silbaria una unica
        // vez en toda la partida y nunca mas.
        bool whizzPlayed;

        public float Gravity => gravity;
        public Vector3 Velocity => velocity;
        float vidaExtra;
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

        const float RestScale = 0.2f; // debe coincidir con la escala del prefab (BuildAndSaveProjectilePrefab)
        const float TraceStretch = 4.5f;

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

        // speedMultiplier: 1f para todo lo que ya existia (armas de mano,
        // que no lo pasan). El cañon del tanque pide 2f para que su
        // proyectil viaje al doble de la velocidad base sin tocar el
        // campo serializado que comparte el resto del pool.
        public void Configure(ProjectilePool owningPool, Vector3 position, Vector3 direction, int shooterId, TeamId shooterTeam, int dmg, Color? color = null, float explosionRadiusValue = 0f, float gravityValue = 0f, SP.Vehicles.Vehicle sourceVehicle = null, float speedMultiplier = 1f, float multiplicadorVsVehiculoValue = 1f, bool mataLivianosValue = false)
        {
            mataLivianos = mataLivianosValue;
            gravity = gravityValue;
            ignoreVehicle = sourceVehicle;
            multiplicadorVsVehiculo = multiplicadorVsVehiculoValue;
            pool = owningPool;
            transform.position = position;
            transform.rotation = Quaternion.LookRotation(direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward);
            // Trazadora: a la velocidad real del proyectil, una esfera de
            // 0.2 unidades es practicamente invisible a simple vista. Se
            // estira en Z local (que ya coincide con la direccion de
            // vuelo por el LookRotation de arriba) para que se lea la
            // trayectoria, no solo el punto de impacto.
            transform.localScale = new Vector3(RestScale, RestScale, RestScale * TraceStretch);
            // Pedido: "los disparos de los vehiculos enemigos quiero verlos con mucho contraste". Trazadora al doble de gruesa, de un
            // rojo-naranja saturado y con un halo grande que se lee de noche y de dia (ver ConfigurarHalo).
            esDeVehiculoEnemigo = shooterTeam == TeamId.Enemy && (sourceVehicle != null || shooterId < 0);
            if (esDeVehiculoEnemigo) transform.localScale = new Vector3(RestScale * 2.2f, RestScale * 2.2f, RestScale * TraceStretch * 1.6f);
            // Obus (con explosion): bloque 2x mas grueso y con halo, antes era una caja naranja de 0,2 m casi invisible y sin estela.
            bool esObus = explosionRadiusValue > 0f && !esDeVehiculoEnemigo;
            if (esObus) transform.localScale = new Vector3(RestScale * 2f, RestScale * 2f, RestScale * TraceStretch * 1.3f);
            ownerId = shooterId;
            ownerTeam = shooterTeam;
            // Una vez por proyectil del pool (leen ownerTeam): armarlos en cada disparo pedia memoria.
            if (predicadoObjetivo == null)
            {
                predicadoObjetivo = s => s.Health != null && s.Health.IsAlive && s.Team != ownerTeam && s.gameObject.activeInHierarchy;
                predicadoSupresion = s => s != null && s.Health != null && s.Team != ownerTeam && s.Health.IsAlive;
            }
            // Bug #079: la FURIA (5 bajas seguidas) duplica el dano de TODO lo que dispare el soldado que la tiene (balas y explosiones).
            damage = SP.Presentation.RachaDeBajas.MultiplicadorPara(shooterId) > 1f ? Mathf.RoundToInt(dmg * SP.Presentation.RachaDeBajas.MultiplicadorPara(shooterId)) : dmg;
            explosionRadius = explosionRadiusValue;
            effectiveSpeed = VelocidadBase * speedMultiplier;
            velocity = (direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward) * effectiveSpeed;

            // BUG REAL: este bloque vivia entero adentro de "if (color.HasValue)".
            // Un llamador que dispara sin pasar color (ej. pruebas que solo
            // piden daño) dejaba el Renderer SIN material asignar -- nunca,
            // ni una vez, en toda la vida del objeto pooleado -- y Unity
            // dibuja eso en el magenta de "sin material". El material ahora
            // se garantiza SIEMPRE (con blanco de base si no vino color),
            // y el tinte pedido se aplica encima si vino.
            AsegurarMaterial();
            // Etapa A: una trazadora por bando (enemigo rojo-naranja, aliado cian); los obuses conservan el color de su arma.
            Color elegido = color ?? Color.white;
            if (esDeVehiculoEnemigo) elegido = ColorDeTrazadoraEnemiga;
            else if (!esObus && shooterTeam == TeamId.Enemy) elegido = ColorDeTrazadoraEnemiga;
            else if (!esObus && shooterTeam == TeamId.Player) elegido = ColorDeTrazadoraAliada;
            if (color.HasValue && cachedRenderer != null) cachedRenderer.sharedMaterial.color = elegido;
            ConfigurarHalo(esDeVehiculoEnemigo || esObus);
            ocultaPorCamara = false;
            if (cachedRenderer != null) cachedRenderer.enabled = true;
            escalaBase = transform.localScale; origenDeVuelo = transform.position;
            OcultarSiPegadaALaCamara();
        }

        // Variante por arma y bando (EstiloDeFuego): forma, color, grosor, largo y halo. La llama quien sabe que arma disparo;
        // los vehiculos conservan su trazadora de contraste.
        public EstiloDeTrazadora Estilo { get; private set; }
        public WeaponKind Arma { get; private set; }
        public Color ColorVisible => cachedRenderer != null && cachedRenderer.sharedMaterial != null ? cachedRenderer.sharedMaterial.color : Color.white;
        public Vector3 OrigenDeVuelo => origenDeVuelo;
        public void PonerEstilo(WeaponKind arma)
        {
            Arma = arma;
            var e = EstiloDeFuego.Trazadora(arma, ownerTeam);
            Estilo = e;
            AsegurarMaterial();
            if (cachedRenderer != null) cachedRenderer.sharedMaterial.color = e.Color;
            transform.localScale = escalaBase = new Vector3(RestScale * e.Grosor, RestScale * e.Grosor, RestScale * TraceStretch * e.Largo);
            ConfigurarHalo(e.Halo > 0f, e.SpriteDeHalo, e.ColorDeHalo, e.Halo);
            OcultarSiPegadaALaCamara();
        }

        public static readonly Color ColorDeTrazadoraEnemiga = new Color(1f, 0.14f, 0.04f, 1f);
        public static readonly Color ColorDeTrazadoraAliada = new Color(0.25f, 0.85f, 1f, 1f);
        bool esDeVehiculoEnemigo;
        public bool EsDeVehiculoEnemigo => esDeVehiculoEnemigo;
        Transform halo; SpriteRenderer haloSr;

        // Halo billboard (sprite "flare_01") que sigue a la bala: SIN padre (la bala tiene escala no uniforme y el halo gira hacia la camara).
        void ConfigurarHalo(bool activo, string sprite = "flare_01", Color? tinte = null, float tamano = 2.6f)
        {
            if (!activo) { if (halo != null && halo.gameObject.activeSelf) halo.gameObject.SetActive(false); return; }
            if (halo == null)
            {
                var g = new GameObject("HaloDeTrazadora");
                halo = g.transform; haloSr = g.AddComponent<SpriteRenderer>();
                haloSr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; haloSr.receiveShadows = false; haloSr.sortingOrder = 9;
            }
            haloSr.sprite = SP.Presentation.SpritesReales.Obtener(sprite);
            haloSr.color = tinte ?? new Color(1f, 0.22f, 0.06f, 0.95f);
            halo.localScale = Vector3.one * tamano;
            halo.position = transform.position;
            halo.gameObject.SetActive(haloSr.sprite != null);
        }

        void LateUpdate()
        {
            if (halo == null || !halo.gameObject.activeSelf) return;
            halo.position = transform.position;
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null) halo.rotation = cam.transform.rotation;
        }

        void OnDestroy() { if (halo != null) Destroy(halo.gameObject); }

        // Primera persona: la trazadora nace en el canon, a un paso de la camara, y su cola estirada hacia atras (y el halo) se veian
        // como una barra gigante pegada al lente. Mientras la bala esta a menos de DistanciaMinimaVisible de la camara no se dibuja.
        const float DistanciaMinimaVisible = 2.2f;
        bool ocultaPorCamara;
        Vector3 escalaBase = Vector3.one, origenDeVuelo;
        // La barra de la trazadora es un cubo centrado en su pivote: nacia con media barra DETRAS de la boca del arma (hacia el lente) y,
        // con zoom, esa barra se veia 3-6 veces mas grande entrando por el borde de la mira ("se ve el spawn, la parte de atras").
        // Ahora (1) el largo crece con lo recorrido: la cola nunca queda detras del punto de disparo; (2) cerca de la camara no se corta
        // de golpe: se afina y se desvanece segun la distancia, y esa distancia crece con el zoom (el aumento agranda lo que esta cerca).
        void OcultarSiPegadaALaCamara()
        {
            var cam = SP.Core.CamaraPrincipal.Actual;
            float recorrido = (transform.position - origenDeVuelo).magnitude;
            float largoMax = escalaBase.z;
            float largo = Mathf.Min(largoMax, Mathf.Max(0.02f, recorrido * 2f));   // cola (mitad del largo) <= recorrido: nunca detras del origen
            float grosor = 1f;
            bool cerca = false;
            if (cam != null)
            {
                float zoom = Mathf.Max(1f, 60f / Mathf.Max(8f, cam.fieldOfView));
                float dMin = DistanciaMinimaVisible * zoom;
                float d = (transform.position - cam.transform.position).magnitude;
                grosor = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(dMin, dMin * 1.8f, d));
                cerca = grosor < 0.02f;
            }
            // Trazadora punteada (subfusil): se corta a tramos de 6 m.
            if (Estilo.Forma == FormaDeTrazadora.Punteada && Mathf.Repeat(recorrido, 6f) > 3.6f) largo *= 0.25f;
            if (!cerca && escalaBase.z > 0.0001f) transform.localScale = new Vector3(escalaBase.x * grosor, escalaBase.y * grosor, largo);
            if (cerca == ocultaPorCamara) return;
            ocultaPorCamara = cerca;
            if (cachedRenderer != null) cachedRenderer.enabled = !cerca;
            if (halo != null && cerca) halo.gameObject.SetActive(false);
            else if (halo != null && haloSr != null && haloSr.sprite != null && (esDeVehiculoEnemigo || explosionRadius > 0f || Estilo.Halo > 0f)) halo.gameObject.SetActive(true);
        }

        // El material se garantiza al DESPERTAR, no solo al disparar. Los
        // proyectiles del pool nacen todos juntos al arrancar la partida y
        // se quedan esperando; hasta que a uno le tocaba su primer disparo
        // tenia el Renderer sin material, y un renderer sin material se
        // dibuja magenta. Bastaba con que algo lo activara antes de
        // llamarle Launch (o con que quedara guardado asi en la escena,
        // que es lo que le paso a los 108 clones que habia horneados en
        // SC_Gameplay) para tener cubos rosas por el mapa.
        void Awake() => AsegurarMaterial();

        void AsegurarMaterial()
        {
            if (ownMaterialReady) return;

            if (cachedRenderer == null) cachedRenderer = GetComponent<Renderer>();
            if (cachedRenderer == null)
            {
                Debug.LogWarning($"[Projectile] {name}: no tiene Renderer, no se puede pintar.");
                return;
            }

            var baseMat = cachedRenderer.sharedMaterial;
            cachedRenderer.sharedMaterial = baseMat != null
                ? new Material(baseMat)
                : SP.Presentation.SafeMaterial.Create(Color.white);
            ownMaterialReady = true;
        }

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

        public void Tick(float dt)
        {
            if (!active) return;

            var posPrevia = transform.position;

            // Viento de huracanes y tornados (SP.Ambiente): empuja la trayectoria.
            var deriva = SP.Ambiente.Viento.DerivaDeBala(posPrevia);
            if (deriva != Vector3.zero)
            {
                if (gravity != 0f) velocity += deriva * dt;
                else transform.rotation = Quaternion.LookRotation(transform.forward * effectiveSpeed + deriva * dt);
            }

            if (gravity != 0f)
            {
                // Integracion exacta para aceleracion constante (velocity
                // Verlet): pos += v*dt + 0.5*a*dt^2. Con el Euler simple
                // de antes, la trayectoria real dependia del tamaño del
                // paso, asi que la marca de impacto previsto no podia
                // coincidir salvo que simulara con EXACTAMENTE el mismo dt
                // -- que es variable. Asi las dos describen la misma
                // parabola sin importar los fps.
                transform.position += velocity * dt + new Vector3(0f, -0.5f * gravity * dt * dt, 0f);
                velocity.y -= gravity * dt;
                // La trazadora tiene que seguir mirando hacia donde va
                // realmente, no hacia donde salio: si no, el arco se ve
                // como un proyectil recto desplazandose de costado.
                if (velocity.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(velocity.normalized);
            }
            else
            {
                transform.position += transform.forward * effectiveSpeed * dt;
            }
            age += dt;
            OcultarSiPegadaALaCamara();

            // Un soldado montado en un vehículo queda inactivo (oculto); no
            // debe poder recibir impactos mientras está ahí adentro.
            //
            // SpatialGrid y no ActorRegistry.FindNearest: esa version
            // barria linealmente a TODOS los soldados vivos, por bala y por
            // frame. El benchmark del proyecto lo dejaba a la vista -- con
            // N=200 el peor paso eran 20,7 ms totales de los cuales 16,9 ms
            // (el 81%) se los llevaban los proyectiles, mas que la IA, los
            // vehiculos y la grilla juntos. Es exactamente el mismo O(n*m)
            // que SpatialGrid vino a resolver para el sensado, solo que
            // este camino nunca se habia pasado a la grilla.
            //
            // La grilla ya esta reconstruida: WorldSimulationDriver tiene
            // orden de ejecucion -100 y la rehace al principio del tick,
            // antes de que ningun proyectil actualice.
            // Se barre el TRAMO, igual que ya se hacia contra el mundo
            // solido. Antes esto era un test PUNTUAL en la posicion del
            // frame y colaba de casualidad: a 40 m/s la bala avanzaba
            // 66 cm por frame, menos que hitRadius (1 m), asi que ningun
            // soldado cabia entero en el hueco entre dos muestras. Al
            // cuadruplicar la velocidad el paso pasa a 2,7 m y una bala
            // apuntada al centro del pecho atraviesa al soldado sin
            // tocarlo. Sin esto, subir la velocidad es cambiar un defecto
            // por otro mucho peor.
            var puntoDeImpacto = transform.position;
            // R20 (#995): los soldados se buscan solo HASTA la primera pared del tramo (un enemigo pegado a la pared sigue recibiendo el tiro).
            bool hayMundo = BuscarChoqueDelMundo(posPrevia, out var puntoMundo, out var normalMundo, out var colMundo);
            // Bestias neutrales del bestiario (apagadas de fabrica: sin ellas devuelve false).
            if (SP.Bestiario.NeutralesDeBestiario.Bala(posPrevia, transform.position, damage, ownerId, hayMundo ? puntoMundo : (Vector3?)null)) { Expire(); return; }
            var hit = BuscarBlancoEnElTramo(posPrevia, hayMundo ? puntoMundo : transform.position, ref puntoDeImpacto);

            if (hit != null)
            {
                if (explosionRadius > 0f) Explode(puntoDeImpacto);
                else
                {
                    bool headshot = ultimoImpactoFueCabeza;
                    // R17: un headshot de frente contra el escudero lo absorbe el escudo: ni cartel ni sangre de headshot mortal.
                    if (headshot && hit.Health.BloqueaGolpeDe != null && hit.Health.BloqueaGolpeDe(ownerId)) headshot = false;
                    UltimoImpactoEnSoldado = puntoDeImpacto; UltimoImpactoFueCabeza = headshot; UltimoSoldadoImpactado = hit; SerieDeImpactosEnSoldado++;   // R20 (#995)   // para los checks (#094)
                    // #107/#108: el headshot del bando jugador sobre un enemigo humano MATA al toque (Health.TakeDamage(..., true) se lleva
                    // toda la vida). Solo llega aca como headshot si el tirador es del bando jugador y la victima enemiga (ver LeDioAlCuerpo);
                    // los vehiculos y torretas no pasan por este camino. Un enemigo pegandole a la cabeza del jugador sigue siendo dano normal.
                    bool instakill = headshot && HeadshotMataAlInstante && ownerTeam == TeamId.Player && hit.Team == TeamId.Enemy && !hit.Health.Invulnerable;
                    int finalDamage = headshot ? damage * 2 : damage;
                    // R17 (pedido 5): con mascara puesta el headshot no mata (Health gasta la capa): ni "mortal" ni efecto de muerte.
                    bool mascara = instakill && hit.Health.CapasDeCabeza > 0;
                    if (headshot)
                    {
                        EventBus.Instance.Publish(new HeadshotEvent(ownerId, hit.Id, puntoDeImpacto));
                        // Bug #044: el tiro a la cabeza del soldado que maneja el jugador se anuncia.
                        var poseido = SP.Player.PlayerInputDriver.Activo != null && SP.Player.PlayerInputDriver.Activo.Brain != null ? SP.Player.PlayerInputDriver.Activo.Brain.Current : null;
                        if (poseido != null && poseido.Id == ownerId) AnunciarHeadshot(puntoDeImpacto, !mascara && (instakill || hit.Health.Current <= finalDamage));
                        if (instakill && !mascara) EfectoDeHeadshotMortal(puntoDeImpacto);
                    }
                    // En cooperativo el acierto de un invitado lo ve su maquina (aca el blanco ya se movio) y lo cobra el anfitrion.
                    if (ignoreVehicle != null || !SP.Red.CoopDeCampana.GolpeEnRed(ownerId, hit, finalDamage, instakill)) hit.Health.TakeDamage(finalDamage, ownerId, instakill);
                    ImpactCubes.Spawn(puntoDeImpacto, -transform.forward, ImpactSurface.Soldier, finalDamage);
                }
                Expire();
                return;
            }

            // MUNDO SOLIDO. Hasta aca el proyectil solo sabia de soldados,
            // vehiculos y obstaculos REGISTRADOS, todos por distancia a su
            // origen: nunca consultaba fisica. O sea que las balas
            // atravesaban el Muro, los arboles, las barricadas y los
            // barriles como si no existieran. Justo despues de dejar el
            // Muro solido para caminar, seguia sin serlo para disparar:
            // el jugador se cubria detras de una barricada y le pegaban
            // igual.
            //
            // Se barre el TRAMO recorrido este frame, no la posicion
            // puntual: a 40 m/s y 60 fps la bala avanza 66 cm por frame, y
            // un chequeo puntual se saltea cualquier pared mas fina que
            // eso. Va DESPUES del chequeo de soldados a proposito: un
            // enemigo pegado a la pared tiene que seguir recibiendo el
            // tiro, no que se lo coma el muro que tiene atras.
            if (hayMundo && CobrarChoqueDelMundo(puntoMundo, normalMundo, colMundo)) return;

            // Los barridos por distancia al ORIGEN del vehiculo y del
            // obstaculo que habia aca se fueron enteros: los dos estan
            // resueltos arriba contra el collider real, en el mismo
            // barrido del tramo. Eran la version que le pegaba al tanque
            // por afuera del casco y que solo dañaba la barricada cerca
            // de su pivote.

            // Suelo: el proyectil no tiene gravedad (viaja recto), así que
            // esto solo dispara si se apunta hacia abajo o desde baja
            // altura -- pero cuando pasa, tiene que avisar igual que
            // cualquier otro impacto (antes lo atravesaba sin más).
            if (transform.position.y <= groundImpactHeight)
            {
                if (explosionRadius > 0f) Explode(transform.position);
                else
                {
                    AvisarImpacto(transform.position, Vector3.up, transform.forward, null, ownerTeam);
                    EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, EnvironmentHitKind.Ground, transform.position));
                    PlayImpactSfx(EnvironmentHitKind.Ground, transform.position, 0.45f);
                    if (esDeVehiculoEnemigo) ImpactFx.SpawnImpactoDeMetralla(transform.position, Vector3.up);   // bug #187
                    else ImpactCubes.Spawn(transform.position, Vector3.up, ImpactSurface.Ground, damage);
                    EstiloDeFuego.DibujarImpacto(transform.position, Vector3.up, EstiloDeFuego.SuperficieEn(transform.position, null), Arma);
                    // Bug #238: el decal se apoya sobre el piso real (los pisos miden 5-9 cm: a 0,02 la marca quedaba enterrada).
                    DecalPool.Spawn(DecalKind.BulletHole, new Vector3(transform.position.x, DestruccionDeVehiculo.AlturaDelPiso(transform.position) + 0.03f, transform.position.z), Vector3.up, 0.34f);
                }
                Expire();
                return;
            }

            // Item 194: va DESPUES de todos los chequeos de impacto y de
            // los return tempranos que traen. Una bala que te acaba de
            // pegar (o que pego al lado) ya no "pasa cerca": el silbido es
            // el sonido de la que FALLA, y sonarlo en el mismo tick del
            // impacto se leeria como que erraron cuando en realidad
            // acertaron.
            TryPlayNearMissWhizz();
            SuprimirCercanos();

            if (age >= lifetime + vidaExtra) Expire();
        }

        // Buffer compartido: un barrido por bala por frame no puede estar
        // asignando un array cada vez.
        static readonly RaycastHit[] BufferBarrido = new RaycastHit[16];

        // R20 (#995): impacto contra un collider mas grande que su malla cuya malla queda mas alla de este cuadro: se cobra cuando el tramo llega.
        Collider pendienteCol; Vector3 pendientePunto, pendienteNormal;

        // R20 (#995): ultimo impacto de una bala contra el escenario (para los checks).
        public static int SerieDeImpactosDelMundo { get; private set; }
        public static Collider UltimoColliderDelMundo { get; private set; }
        public static Vector3 UltimoPuntoDelMundo { get; private set; }
        public static GameObject UltimoDecal { get; private set; }
        public static int InvisiblesAtravesados { get; private set; }
        public static SP.Actors.Soldier UltimoSoldadoImpactado { get; private set; }
        public static int SerieDeImpactosEnSoldado { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarDiagnosticoDelMundo() { SerieDeImpactosDelMundo = 0; UltimoColliderDelMundo = null; UltimoDecal = null; InvisiblesAtravesados = 0; UltimoSoldadoImpactado = null; SerieDeImpactosEnSoldado = 0; ImpactoEnEscenario = null; }

        // Devuelve true si la bala se murio contra el escenario.
        bool ChocoContraElMundo(Vector3 desde) => BuscarChoqueDelMundo(desde, out var p, out var n, out var c) && CobrarChoqueDelMundo(p, n, c);

        // R20 (#995): primero se BUSCA el choque contra el escenario (sin efectos) y despues se cobra. Tick lo usa para que la busqueda de soldados
        // se corte en la pared: con el tramo de un cuadro largo (260 m/s, 4-80 m por cuadro segun los fps) un enemigo DETRAS de una pared que
        // quedaba dentro del mismo tramo recibia el tiro a traves de ella.
        bool BuscarChoqueDelMundo(Vector3 desde, out Vector3 puntoReal, out Vector3 normalReal, out Collider colImpacto)
        {
            puntoReal = default; normalReal = default; colImpacto = null;
            var tramo = transform.position - desde;
            float largo = tramo.magnitude;
            if (largo < 0.00001f) return false;

            var dir = tramo / largo;
            int n = Physics.RaycastNonAlloc(desde, dir, BufferBarrido, largo, ~0, QueryTriggerInteraction.Ignore);

            float mejor = float.MaxValue;
            RaycastHit impacto = default;
            bool hay = false;
            // Impacto diferido del cuadro anterior (ver abajo): si este tramo pasa por el punto, gana salvo que haya algo antes.
            if (pendienteCol != null)
            {
                float s = Vector3.Dot(pendientePunto - desde, dir);
                if (!pendienteCol.enabled || !pendienteCol.gameObject.activeInHierarchy || s < -0.05f) pendienteCol = null;
                else if (s <= largo)
                {
                    mejor = Mathf.Max(0f, s); hay = true;
                    puntoReal = pendientePunto; normalReal = pendienteNormal;
                    impacto = default;
                }
            }
            Collider colDiferido = hay ? pendienteCol : null;
            for (int i = 0; i < n; i++)
            {
                var h = BufferBarrido[i];
                // Paredes (misma definicion que usa SoldierMotor para no
                // atravesar el Muro: si algo frena a un soldado, frena una
                // bala) MAS vehiculos, que para el movimiento no son pared
                // -- hay que poder caminar hasta el tanque para montarlo --
                // pero para una bala si lo son.
                //
                // Los soldados quedan afuera: tienen su propio camino unas
                // lineas mas arriba, con su daño y sus efectos, y su
                // radio de impacto propio.
                bool esPared = SP.Core.NavService.BlocksMovement(h.collider) && !NoFrenaBalas.Tiene(h.collider);   // #409/#410: la reja invisible no frena balas
                bool esVehiculo = false;
                bool esLuminaria = false;
                if (!esPared && !h.collider.isTrigger)
                {
                    var v = h.collider.GetComponentInParent<SP.Vehicles.Vehicle>();
                    esVehiculo = v != null && v != ignoreVehicle;
                    if (!esVehiculo)
                    {
                        var lum = h.collider.GetComponentInParent<SP.Presentation.Luminaria>();
                        esLuminaria = lum != null;
                    }
                }
                if (!esPared && !esVehiculo && !esLuminaria) continue;
                if (h.distance >= mejor) continue;
                float dReal = h.distance; Vector3 nReal = h.normal;
                // R20 (#995): la pared tiene que tener una superficie que se vea donde la bala la toca. Sin malla en el alcance la bala sigue de
                // largo (collider invisible); con la malla un poco mas alla (collider mas grande que la pieza), el impacto va sobre la malla.
                if (esPared && !SuperficieVisible.Exento(h.collider)
                    && !SuperficieVisible.Impacto(h.collider, desde, dir, h.distance, h.point, h.normal, out dReal, out nReal)) { InvisiblesAtravesados++; continue; }
                if (dReal >= mejor) continue;
                if (dReal > largo + 0.001f)
                {
                    // la malla queda mas alla de este cuadro: el tiro recto se cobra en el proximo tramo; el de arco (obus) revienta en el collider
                    if (gravity == 0f) { pendienteCol = h.collider; pendientePunto = desde + dir * dReal; pendienteNormal = nReal; continue; }
                    dReal = h.distance; nReal = h.normal;
                }
                mejor = dReal;
                impacto = h;
                puntoReal = dReal == h.distance ? h.point : desde + dir * dReal; normalReal = nReal;
                colDiferido = null;
                hay = true;
            }

            if (!hay) return false;
            colImpacto = colDiferido != null ? colDiferido : impacto.collider;
            return colImpacto != null;
        }

        bool CobrarChoqueDelMundo(Vector3 puntoReal, Vector3 normalReal, Collider colImpacto)
        {
            pendienteCol = null;
            if (colImpacto == null) return false;
            transform.position = puntoReal;

            if (explosionRadius > 0f)
            {
                // Ronda 13 (T2): si lo tocado es un vehiculo, el impacto directo cuenta como cercania maxima (no se mide contra su pivote).
                var vehTocado = colImpacto != null ? colImpacto.GetComponentInParent<SP.Vehicles.Vehicle>() : null;
                impactoDirecto = vehTocado != null && vehTocado != ignoreVehicle ? vehTocado : null;
                SP.Operacion.PuntoDebilDelHalcon.EnCurso = colImpacto.GetComponent<SP.Operacion.PuntoDebilDelHalcon>();   // bug #033: lateral del Halcon
                try { Explode(puntoReal); } finally { impactoDirecto = null; SP.Operacion.PuntoDebilDelHalcon.EnCurso = null; }
                Expire();
                return true;
            }

            // VEHICULO. Antes esto se resolvia por distancia al ORIGEN del
            // vehiculo (hitRadius + 1.5 = una esfera de 2,5 m), y el casco
            // mide 1,1 m de medio ancho: se le pegaba al tanque disparando
            // hasta 1,4 metros al costado, con la bala pasando a la vista
            // por afuera. Ahora manda el collider de verdad.
            var vehiculo = colImpacto.GetComponentInParent<SP.Vehicles.Vehicle>();
            if (vehiculo != null)
            {
                int danoDirecto = Mathf.Max(1, Mathf.RoundToInt(damage * multiplicadorVsVehiculo));   // la trazadora de adorno (dano 0) no cobra
                if (mataLivianos && vehiculo.Health != null && vehiculo.Health.MaxHealth <= VidaMaximaDeVehiculoLiviano) danoDirecto = Mathf.Max(danoDirecto, vehiculo.Health.Current);   // Bug #25: el AP del canon tambien
                SP.Operacion.PuntoDebilDelHalcon.EnCurso = colImpacto.GetComponent<SP.Operacion.PuntoDebilDelHalcon>();   // bug #033: lateral del Halcon
                try { if (damage > 0) vehiculo.TakeDamage(danoDirecto, ownerId, velocity.sqrMagnitude > 1e-4f ? puntoReal - velocity.normalized * 5f : origenDeVuelo); }   // Ronda 13 (T4): origen del golpe para el anillo del HUD
                finally { SP.Operacion.PuntoDebilDelHalcon.EnCurso = null; }
                AvisarImpacto(puntoReal, normalReal, transform.forward, colImpacto, ownerTeam);
                EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, EnvironmentHitKind.Vehicle, puntoReal));
                PlayImpactSfx(EnvironmentHitKind.Vehicle, puntoReal, 0.55f);
                ImpactFx.SpawnArmorSparks(puntoReal, normalReal);
                EstiloDeFuego.DibujarImpacto(puntoReal, normalReal, SP.Efectos.SuperficieDeCampo.Metal, Arma);
                Expire();
                return true;
            }

            // Si lo que frena la bala es un obstaculo destructible, cobra
            // el daño. Antes esto dependia de estar a menos de 1 metro del
            // ORIGEN del obstaculo, que con una barricada de casi 6 metros
            // de largo significaba que solo le pegabas cerca del pivote.
            var marca = colImpacto.GetComponentInParent<SP.Presentation.ObstacleMarker>();
            var luminaria = colImpacto.GetComponentInParent<SP.Presentation.Luminaria>();
            
            if (luminaria != null)
            {
                luminaria.TakeDamage(damage, puntoReal);
                Expire();
                return true;
            }

            var clase = marca != null ? EnvironmentHitKind.Obstacle : EnvironmentHitKind.Ground;
            var tImpacto = colImpacto.transform; var posAntes = tImpacto.position; var escalaAntes = tImpacto.lossyScale;
            if (marca != null) marca.TakeDamage(DanoAPropio(marca, damage, ownerId), puntoReal);
            // R20 (#995): si ESTE tiro derrumbo la cobertura o la aplasto de etapa, el punto ya no esta sobre nada: sin decal.
            bool sinSoporte = colImpacto == null || !colImpacto.enabled || !colImpacto.gameObject.activeInHierarchy || (marca != null && marca.IsCollapsed)
                || (tImpacto.position - posAntes).sqrMagnitude > 0.0025f || (tImpacto.lossyScale - escalaAntes).sqrMagnitude > 0.0025f;

            AvisarImpacto(puntoReal, normalReal, transform.forward, colImpacto, ownerTeam);
            EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, clase, puntoReal));
            PlayImpactSfx(clase, puntoReal, 0.5f);
            if (esDeVehiculoEnemigo) ImpactFx.SpawnImpactoDeMetralla(puntoReal, normalReal);   // bug #187
            else ImpactCubes.Spawn(puntoReal, normalReal,
                marca != null ? ImpactSurface.Obstacle : ImpactSurface.Ground, damage);
            if (colImpacto != null) EstiloDeFuego.DibujarImpacto(puntoReal, normalReal, EstiloDeFuego.SuperficieEn(puntoReal, colImpacto), Arma);
            // R20 (#995): el decal queda anclado a la pieza tocada: si la pieza se retira, se apaga o se mueve, la marca se va con ella.
            UltimoDecal = sinSoporte ? null : DecalPool.Spawn(DecalKind.BulletHole, puntoReal, normalReal, 0.34f, colImpacto);
            UltimoColliderDelMundo = colImpacto; UltimoPuntoDelMundo = puntoReal; SerieDeImpactosDelMundo++;

            Expire();
            return true;
        }

        // ------------------------------------------------------------------
        // Item 192: cola de impacto por material
        // ------------------------------------------------------------------

        // Hasta ahora EnvironmentHitEvent solo movia particulas: pegarle al
        // blindaje de un tanque, a una pared o al piso producia tres
        // efectos visuales distintos y CERO sonido. Con la camara mirando
        // para otro lado el jugador no se enteraba de nada.
        //
        // Prioridad media-baja por defecto: los impactos son el suceso mas
        // frecuente del juego y no pueden ganarle en el pool a un disparo
        // ni a una muerte. Si el limite de voces los descarta, se descartan
        // -- para eso esta.
        static void PlayImpactSfx(EnvironmentHitKind kind, Vector3 point, float volume, float priority = 0.4f)
        {
            // La suite headless corre en Edit mode. AudioDirector lo
            // vuelve a chequear, pero salir antes evita hasta generar el
            // clip la primera vez.
            if (!Application.isPlaying) return;

            SfxKind sfx;
            switch (kind)
            {
                // Blindaje: multi-parcial agudo, "tink".
                case EnvironmentHitKind.Vehicle: sfx = SfxKind.ImpactMetal; break;
                // Los obstaculos de este juego son cobertura solida
                // (ObstacleMarker: bloques que bloquean el paso), asi que
                // suenan a piedra y no a chapa ni a tierra.
                case EnvironmentHitKind.Obstacle: sfx = SfxKind.ImpactStone; break;
                default: sfx = SfxKind.ImpactDirt; break;
            }

            // Estatico y con Instance null-safe: si todavia no hay
            // director (Edit mode, o antes de que se construya) devuelve
            // false en silencio en vez de tirar.
            AudioDirector.PlayAt(sfx, point, volume, priority);
            // Capa extra de "tac" + ping de rebote contra blindaje: el impacto contra un vehiculo sonaba plano.
            if (kind == EnvironmentHitKind.Vehicle) AudioDirector.PlayAt(SfxKind.BalaImpacto, point, volume * 0.8f, priority);
        }

        // ------------------------------------------------------------------
        // Item 194: silbido de bala cercana
        // ------------------------------------------------------------------

        // A que distancia del oido pasa a ser "cerca". Tres metros es el
        // radio pedido y es coherente con hitRadius (1): mas ancho y
        // silbaria cualquier bala del tiroteo, mas angosto y solo silbarian
        // las que igual te iban a pegar.
        const float WhizzRadius = 3f;

        // Solo para el camino de respaldo por camara (ver abajo): a la
        // velocidad de un proyectil de mano, en 0.12 s ya recorrio varios
        // metros y salio de la esfera. Sirve para que las balas PROPIAS,
        // que nacen justo encima del jugador, no silben al salir.
        const float WhizzFallbackMinAge = 0.12f;

        // Fuego de supresion: una bala que pasa a menos de 2 m de un soldado enemigo suyo lo agacha unos segundos.
        // Se revisa unas 12 veces por segundo por bala, contra la grilla espacial (no un barrido de todos los soldados).
        float proximaSupresion;
        static readonly System.Collections.Generic.List<SP.Actors.Soldier> bufferSupresion = new System.Collections.Generic.List<SP.Actors.Soldier>();
        public const float RadioDeSupresion = 2f;
        void SuprimirCercanos()
        {
            if (!Application.isPlaying || Time.time < proximaSupresion || age < 0.05f) return;
            proximaSupresion = Time.time + 0.08f;
            bufferSupresion.Clear();
            SpatialGrid.QueryInRange(transform.position, RadioDeSupresion, bufferSupresion, predicadoSupresion);
            for (int i = 0; i < bufferSupresion.Count; i++)
            {
                var b = bufferSupresion[i].Brain;
                if (b != null) b.RecibirSupresion(2.5f);
            }
        }

        void TryPlayNearMissWhizz()
        {
            if (whizzPlayed) return;
            if (!Application.isPlaying) return;

            // COMO SE SABE QUIEN ES EL POSEIDO SIN ACOPLAR ESTO AL INPUT:
            // PlayerBrain no tiene ningun accesor estatico (hay que buscarlo
            // con FindAnyObjectByType, que es exactamente lo prohibido:
            // esto corre por proyectil y por frame). Pero KillFeedbackDirector
            // SI es un singleton estatico y YA tiene el PlayerBrain cableado
            // desde el constructor de escena, porque lo necesita para saber
            // si una baja fue tuya. Son dos derreferencias de campo, cero
            // barridos, y no le agrega ninguna dependencia nueva al
            // proyecto: SP.Combat ya usa SP.Presentation.
            var director = SP.Presentation.KillFeedbackDirector.Instance;
            var possessed = director != null && director.Brain != null ? director.Brain.Current : null;

            Vector3 earPos;
            if (possessed != null)
            {
                // El silbido es de las balas ENEMIGAS. Las propias, y las
                // de tu escuadra, no producen esa sensacion -- y en un
                // tiroteo con cincuenta aliados sonarian todo el tiempo.
                if (possessed.Team == ownerTeam) return;
                earPos = possessed.transform.position;
            }
            else
            {
                // RESPALDO DOCUMENTADO: sin poseido resuelto (Edit mode, o
                // el director todavia sin construir) se usa la camara como
                // aproximacion de "donde esta el jugador". Es honesto:
                // ahi vive el AudioListener, o sea es literalmente el punto
                // desde el que se escucha.
                //
                // Lo que se PIERDE es el filtro por equipo: sin soldado no
                // hay equipo del jugador contra el cual comparar ownerTeam.
                // Por eso este camino exige ademas una edad minima: en FPS
                // la camara esta encima del soldado poseido y sus propias
                // balas nacen dentro de la esfera de 3 m, asi que sin el
                // gate cada disparo tuyo se silbaria a si mismo.
                var cam = SP.Core.CamaraPrincipal.Actual;
                if (cam == null) return;
                if (age < WhizzFallbackMinAge) return;
                earPos = cam.transform.position;
            }

            // sqrMagnitude y no Distance: esto corre por proyectil y por
            // frame, y la raiz cuadrada no aporta nada para comparar.
            if ((transform.position - earPos).sqrMagnitude > WhizzRadius * WhizzRadius) return;

            whizzPlayed = true;
            // Prioridad BAJA a proposito (item 194): es ambientacion, no
            // informacion accionable. Si el pool esta saturado por disparos
            // e impactos, este es el primero que sobra.
            AudioDirector.PlayAt(SfxKind.BulletWhizz, transform.position, 0.4f, 0.2f);
        }

        // Granada del tanque: reparte daño a todo lo que esté adentro del
        // radio (soldados enemigos Y vehículos), y dibuja la esfera de
        // explosión que pide el jugador -- crece rápido y se achica de
        // golpe, representando visualmente la zona de daño real.
        // Fraccion de daño que conserva la explosion en el borde del radio.
        // No es 0 a proposito: una esquirla en el limite tiene que doler
        // algo, y con 0 el ultimo metro del radio no haria nada.
        const float DanoMinimoEnElBorde = 0.3f;

        // Buffer del chequeo de cobertura contra la explosion.
        static readonly RaycastHit[] BufferExplosion = new RaycastHit[8];

        // La onda no dobla esquinas: si entre el centro de la explosion y
        // la victima hay un solido, no le llega.
        static bool LaExplosionAlcanza(Vector3 centro, Vector3 victima, Transform ignorar = null)
        {
            var delta = victima - centro;
            float dist = delta.magnitude;
            if (dist < 0.0001f) return true;

            int n = Physics.RaycastNonAlloc(centro, delta / dist, BufferExplosion, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = BufferExplosion[i].collider;
                if (c == null) continue;
                if (ignorar != null && c.transform.IsChildOf(ignorar)) continue;
                if (!SP.Core.NavService.BlocksMovement(c) || NoFrenaBalas.Tiene(c)) continue;
                return false;
            }
            return true;
        }

        // Bug #047: contra un vehiculo la linea de vista iba al PIVOTE, que en las camionetas esta a ras del piso: el rayo
        // chocaba con el suelo (o con el propio casco) y un obus que reventaba pegado a la camioneta no le hacia nada.
        // Se apunta al centro de su caja y se ignoran sus propios colliders.
        static bool LaExplosionAlcanzaVehiculo(Vector3 centro, SP.Vehicles.Vehicle v)
        {
            var col = v.GetComponentInChildren<Collider>();
            var destino = col != null && col.enabled ? col.bounds.center : v.transform.position + Vector3.up * 0.8f;
            return LaExplosionAlcanza(centro, destino, v.transform);
        }

        // Ronda 13 (T3, D5): el coeficiente de dano propio vale tambien contra las torres destruibles (no contra luminarias, barriles ni coberturas),
        // solo cuando pega tu bando.
        static int DanoAPropio(SP.Presentation.ObstacleMarker marca, int amount, int duenoId)
        {
            if (marca == null || duenoId < 0 || marca.GetComponentInParent<SP.Operacion.TorreDestruible>() == null) return amount;
            var atacante = ActorRegistry.FindById(duenoId);
            if (atacante == null || atacante.Team != TeamId.Player) return amount;
            float k = SP.Core.AjustesDeDano.Propio;
            return Mathf.Approximately(k, 1f) ? amount : Mathf.Max(1, Mathf.RoundToInt(amount * k));
        }

        // Ronda 13 (T2): distancia de un punto al casco del vehiculo = la del collider solido mas cercano (ClosestPoint). Sin colliders,
        // cae al pivote. Los MeshCollider no convexos no soportan ClosestPoint: se usa su caja.
        static readonly System.Collections.Generic.List<Collider> bufferCascos = new System.Collections.Generic.List<Collider>(8);
        static float DistanciaAlCasco(SP.Vehicles.Vehicle v, Vector3 punto)
        {
            float pivote = Vector3.Distance(v.transform.position, punto);
            if (pivote > 40f) return pivote;
            v.GetComponentsInChildren(false, bufferCascos);
            float mejor = float.MaxValue;
            for (int i = 0; i < bufferCascos.Count; i++)
            {
                var c = bufferCascos[i];
                if (c == null || !c.enabled || c.isTrigger) continue;
                Vector3 p = c.PuntoMasCercano(punto);
                float d = Vector3.Distance(p, punto);
                if (d < mejor) mejor = d;
            }
            bufferCascos.Clear();
            return mejor == float.MaxValue ? pivote : Mathf.Min(mejor, pivote);
        }

        // Salpicadura de sangre al impactar un soldado: cubitos chicos que
        // se dispersan y caen con gravedad, igual que el resto de los
        // escombros del juego (chispas de blindaje, restos de explosion).
        // Reusa DebrisPool en vez de armar un pool nuevo -- ya hace
        // exactamente esto (spawn con presupuesto fijo, gravedad, un
        // rebote y encogido al expirar), solo que hasta ahora nadie lo
        // llamaba con un color de sangre.
        static readonly Color ColorSangre = new Color(0.5f, 0.02f, 0.02f);

        // #107/#108: el headshot mortal se tiene que NOTAR: chorro de sangre x3 con piezas mas grandes, destello blanco en la cabeza y un golpe
        // seco y agudo (el ImpactoPesado de siempre con el tono subido).
        static void EfectoDeHeadshotMortal(Vector3 punto)
        {
            int cantidad = Random.Range(14, 19);
            for (int i = 0; i < cantidad; i++)
            {
                var dir = Random.insideUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.8f + 0.4f;
                DebrisPool.Spawn(punto, dir.normalized * Random.Range(1.5f, 4.5f), ColorSangre, Random.Range(0.05f, 0.09f), Random.Range(1.2f, 2f));
            }
            SP.Presentation.ImpactFx.Spawn(punto, Color.white, 0.9f, 0.18f);
            SP.Presentation.AudioDirector.PlayAt(SP.Presentation.SfxKind.ImpactoPesado, punto, 0.9f, 1f, SP.Presentation.PerfilEspacial.Disparo, 1.5f);
        }

        static void SpawnSangre(Vector3 punto)
        {
            int cantidad = Random.Range(4, 7);
            for (int i = 0; i < cantidad; i++)
            {
                // Mismo criterio que el empuje de granada de mas abajo:
                // se fuerza una componente vertical positiva para que la
                // salpicadura salte y caiga, en vez de arrastrarse por el
                // piso si Random.insideUnitSphere sale con Y negativo.
                var dir = Random.insideUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.7f + 0.3f;
                var velocidad = dir.normalized * Random.Range(1.2f, 3f);
                float size = Random.Range(0.035f, 0.06f);
                DebrisPool.Spawn(punto, velocidad, ColorSangre, size, Random.Range(1f, 1.6f));
            }
        }

        SP.Vehicles.Vehicle impactoDirecto;   // Ronda 13 (T2): vehiculo que el proyectil acaba de tocar (solo durante Explode)
        void Explode(Vector3 point) => ExplodeAt(point, explosionRadius, damage, ownerId, ownerTeam, ignoreVehicle, multiplicadorVsVehiculo, impactoDirecto, mataLivianos,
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
        static readonly Collider[] bufferExplosion = new Collider[160];
        static readonly HashSet<SP.Presentation.ObstacleMarker> marcasGolpeadas = new HashSet<SP.Presentation.ObstacleMarker>();

        // WP8 (#078): las torres del cuartel (ObstacleMarker.SoloExplosiones) ignoran las balas y solo cobran esto. Vale mientras corre DanarObstaculos.
        public static bool DanoDeExplosionEnCurso { get; private set; }
        // WP8 (#078): una explosion a menos de esta distancia rompe una luminaria (reflector del cuartel, farola con lampara).
        public const float AlcanceDeExplosionSobreLuminarias = 3.5f;

        static void DanarObstaculos(Vector3 point, float radius, int damage, int ownerId = -1)
        {
            // Sin los trozos en vuelo (capa de fragmentos): son hasta 256 colliders que no son obstaculos y llenaban el buffer.
            int n = Physics.OverlapSphereNonAlloc(point, radius, bufferExplosion, ~(1 << SP.Presentation.Fragmentador.LayerSinRayos), QueryTriggerInteraction.Ignore);
            marcasGolpeadas.Clear();
            DanoDeExplosionEnCurso = true;
            try
            {
                for (int i = 0; i < n; i++)
                {
                    var c = bufferExplosion[i];
                    if (c == null) continue;
                    var luminaria = c.GetComponentInParent<SP.Presentation.Luminaria>();
                    if (luminaria != null)
                    {
                        if (Vector3.Distance(c.PuntoMasCercano(point), point) <= AlcanceDeExplosionSobreLuminarias) luminaria.TakeDamage(1000, point);
                        continue;
                    }
                    var marca = c.GetComponentInParent<SP.Presentation.ObstacleMarker>();
                    if (marca == null || marca.IsCollapsed || !marcasGolpeadas.Add(marca)) continue;
                    float d = Vector3.Distance(c.PuntoMasCercano(point), point);
                    float k = 1f - Mathf.Clamp01(d / Mathf.Max(0.1f, radius));
                    marca.TakeDamage(DanoAPropio(marca, Mathf.Max(1, Mathf.RoundToInt(damage * FactorDanoDeExplosionAObstaculos * Mathf.Lerp(0.35f, 1f, k))), ownerId), point);
                }
            }
            finally { DanoDeExplosionEnCurso = false; }
        }

        // #57: la granada de mano no solo hace dano con caida: derriba de una vez todo lo destruible dentro de su radio de destruccion
        // (arboles, matorrales, muros segmentados, props). Lo marcado Indestructible (muros a trepar, escaleras, limites del mundo) NO cae.
        public static int DestruidosPorGranada { get; private set; }
        static readonly List<SP.Presentation.ObstacleMarker> pendientesDeGranada = new List<SP.Presentation.ObstacleMarker>();
        public static void DestruirObstaculosEnRadio(Vector3 point, float radius, int ownerId = -1)
        {
            // Primero se JUNTAN las marcas y despues se derriban: derribar una (un barril que estalla, un arbol que contagia) reutiliza bufferExplosion.
            int n = Physics.OverlapSphereNonAlloc(point, radius, bufferExplosion, ~0, QueryTriggerInteraction.Ignore);
            pendientesDeGranada.Clear();
            for (int i = 0; i < n; i++)
            {
                var c = bufferExplosion[i];
                if (c == null) continue;
                var marca = c.GetComponentInParent<SP.Presentation.ObstacleMarker>();
                if (marca == null || marca.IsCollapsed || !marca.EsDestruible || pendientesDeGranada.Contains(marca)) continue;
                if (Vector3.Distance(c.PuntoMasCercano(point), point) > radius) continue;
                pendientesDeGranada.Add(marca);
            }
            var lista = pendientesDeGranada.ToArray();
            DanoDeExplosionEnCurso = true;
            try
            {
                foreach (var marca in lista)
                {
                    if (marca == null || marca.IsCollapsed) continue;
                    marca.TakeDamage(Mathf.Max(1, marca.CurrentHealth), point);
                    DestruidosPorGranada++;
                }
            }
            finally { DanoDeExplosionEnCurso = false; }
        }

        public static System.Action<Vector3, float, TipoDeExplosion> AlExplotar;   // lo escucha el anfitrion de un cooperativo
        public static void ExplodeAt(Vector3 point, float radius, int damage, int ownerId, TeamId? spareTeam, SP.Vehicles.Vehicle ignoreVehicle = null, float multiplicadorVsVehiculo = 1f, SP.Vehicles.Vehicle impactoDirecto = null, bool mataLivianos = false, TipoDeExplosion tipo = TipoDeExplosion.Canon)
        {
            // En red las explosiones las decide el anfitrion: el invitado muestra las que le avisan.
            if (SP.Red.CampanaEnRed.SoyInvitado && !SP.Red.CoopDeCampana.Copiando && SP.Red.CoopDeCampana.Activo != null) return;
            AlExplotar?.Invoke(point, radius, tipo);
            long pTot = SP.Core.PerfSec.T(), pT = pTot;
            SP.Efectos.InfluenciaDeCampo.Explosion(point, radius);   // D6: prende aceite, levanta polvo y hace ruido
            SP.Enemigos.MinaDeZapador.Explosion(point, radius);   // una explosion cercana hace estallar las minas del zapador
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Obstaculos");
            DanarObstaculos(point, radius, damage, ownerId);
            UnityEngine.Profiling.Profiler.EndSample();
            SP.Core.PerfSec.F(S_ExpObst, pT); pT = SP.Core.PerfSec.T();
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Actores");
            // for por indice y no foreach: TakeDamage publica EntityDiedEvent y cualquier suscriptor que cree o de de baja un soldado modifica
            // la lista mientras se la recorre (InvalidOperationException). El contador se relee cada vuelta.
            var actoresExplosion = ActorRegistry.All;
            for (int ia = 0; ia < actoresExplosion.Count; ia++)
            {
                var s = actoresExplosion[ia];
                if (s == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                bool amigo = spareTeam.HasValue && s.Team == spareTeam.Value;
                if (amigo && !(spareTeam.Value == TeamId.Player && Dificultad.FuegoAmigoExplosivo)) continue;
                float dist = Vector3.Distance(s.transform.position, point);
                if (dist > radius) continue;

                // BUG REAL 1: la onda atravesaba las paredes. Reparte por
                // distancia pura, sin mirar que hay en el medio, asi que
                // un cañonazo del tanque de un lado del Muro mataba a los
                // que estaban del otro. Con el escenario ya solido para
                // balas y para caminar, la cobertura frenaba todo menos lo
                // que mas deberia frenar.
                if (!LaExplosionAlcanza(point, s.transform.position)) continue;

                // BUG REAL 2: el daño era PLANO en todo el radio. El
                // empujon si tenia caida (strength, unas lineas mas
                // abajo), pero el daño no: estar rozando el borde de la
                // explosion dolia exactamente igual que estar sentado en
                // el epicentro. Ahora cae linealmente del centro al borde,
                // con un piso para que el ultimo metro siga contando.
                float cercania = 1f - Mathf.Clamp01(dist / radius);
                int danoReal = Mathf.Max(1, Mathf.RoundToInt(damage * Mathf.Lerp(DanoMinimoEnElBorde, 1f, cercania)));
                if (amigo) danoReal = Mathf.Max(1, danoReal / 2);   // fuego amigo: la mitad
                s.Health.TakeDamage(danoReal, ownerId);
                // Item 55: quien muere por la explosion sale despedido como muneco articulado.
                if (!s.Health.IsAlive) SP.Presentation.RagdollDeExplosion.Lanzar(s, point, SP.Presentation.RagdollDeExplosion.FuerzaBase * Mathf.Lerp(0.6f, 1.3f, cercania));

                // Antes el daño en area no movia a nadie: una granada se
                // veia igual que un disparo puntual. El empuje es
                // proporcional a la cercania al centro y no toca el
                // estado de la IA -- el soldado sigue bajo su control
                // normal en el frame siguiente, solo cambio de lugar.
                Vector3 away = s.transform.position - point;
                away.y = 0f;
                if (away.sqrMagnitude < 0.0001f)
                {
                    // Mismo criterio que el vector principal (arriba): el empuje de
                    // una granada es lateral, nunca vertical. Random.insideUnitSphere
                    // tenia componente Y y podia lanzar al soldado para arriba si
                    // caia justo en el epicentro.
                    var randomXZ = Random.insideUnitCircle;
                    away = new Vector3(randomXZ.x, 0f, randomXZ.y);
                    if (away.sqrMagnitude < 0.0001f) away = Vector3.forward; // caso degenerado de insideUnitCircle (~(0,0)): direccion fija
                }
                float strength = 1f - Mathf.Clamp01(dist / radius);
                s.transform.position += away.normalized * strength * 2.2f;
            }

            // Tercer barrido por frame que tambien se va: la explosion si
            // reparte a TODOS los vehiculos en radio, asi que aca el orden
            // no importa y la semantica queda identica.
            UnityEngine.Profiling.Profiler.EndSample();   // Exp.Actores
            SP.Core.PerfSec.F(S_ExpAct, pT); pT = SP.Core.PerfSec.T();
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Vehiculos");
            var explosionVehicles = SP.Core.WorldSystemsRegistry.Vehicles;
            for (int i = 0; i < explosionVehicles.Count; i++)
            {
                var vehicle = explosionVehicles[i];
                if (vehicle == null || vehicle == ignoreVehicle) continue;
                if (spareTeam.HasValue && vehicle.Bando == spareTeam.Value && !(spareTeam.Value == TeamId.Player && Dificultad.FuegoAmigoExplosivo)) continue;   // mismo criterio que con los soldados
                // Ronda 13 (T2): la distancia va al punto MAS CERCANO del casco (no al pivote: en el helicoptero la cola quedaba a >5 m y la nariz a ~0,4).
                float distV = vehicle == impactoDirecto ? 0f : DistanciaAlCasco(vehicle, point);
                if (distV > radius) continue;
                if (vehicle != impactoDirecto && !LaExplosionAlcanzaVehiculo(point, vehicle)) continue;
                float cercaniaV = 1f - Mathf.Clamp01(distV / radius);
                int danoV = Mathf.Max(1, Mathf.RoundToInt(damage * multiplicadorVsVehiculo * Mathf.Lerp(DanoMinimoEnElBorde, 1f, cercaniaV)));
                // Bug #055: "el vehiculo tras recibir un proyectil de estos sea destruido". Un arma antivehiculo (lanzacohetes,
                // multiplicador >= 2) revienta de un impacto a cualquier vehiculo liviano (camionetas: <= 250 de vida).
                if ((multiplicadorVsVehiculo >= 2f || mataLivianos) && vehicle.Health != null && vehicle.Health.MaxHealth <= VidaMaximaDeVehiculoLiviano)
                    danoV = Mathf.Max(danoV, vehicle.Health.Current);
                SP.Vehicles.Vehicle.DanoDeExplosionEnCurso = true;   // WP9b: el jefe solo siente explosiones (una bala directa hace 1)
                try { vehicle.TakeDamage(danoV, ownerId, point); }   // Ronda 13 (T4): origen = punto de la explosion
                finally { SP.Vehicles.Vehicle.DanoDeExplosionEnCurso = false; }
            }

            UnityEngine.Profiling.Profiler.EndSample();   // Exp.Vehiculos
            SP.Core.PerfSec.F(S_ExpVeh, pT);
            // 2026-12-15 (bug #80 "se traba con muchas explosiones"): el DANO ya se aplico arriba y siempre es inmediato; lo VISUAL y SONORO
            // (sprites, crater, polvo, escombros, audio, sacudida de camara) tiene presupuesto por frame. Si caen mas de MaxExplosionesVisualesPorFrame
            // en el mismo frame, el resto se muestra en los frames siguientes (cola); si la cola se llena, las mas viejas se descartan.
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Fx");
            if (Time.frameCount != frameDeEfectos) { frameDeEfectos = Time.frameCount; efectosEnElFrame = 0; }
            if (!Application.isPlaying || efectosEnElFrame < MaxExplosionesVisualesPorFrame) { efectosEnElFrame++; EfectosDeExplosion(point, radius, ownerId, spareTeam, tipo); ExplosionesConEfectoInmediato++; }
            else
            {
                if (colaDeEfectos.Count >= MaxColaDeEfectos) { colaDeEfectos.Dequeue(); ExplosionesSinEfectoPorCola++; }
                colaDeEfectos.Enqueue(new EfectoPendiente { Punto = point, Radio = radius, Dueno = ownerId, Bando = spareTeam, Tipo = tipo });
                ExplosionesDiferidas++;
            }
            UnityEngine.Profiling.Profiler.EndSample();   // Exp.Fx
            SP.Core.PerfSec.F(S_ExpTotal, pTot);
        }
        static readonly int S_ExpObst = SP.Core.PerfSec.Id("Expl.Obstaculos"), S_ExpAct = SP.Core.PerfSec.Id("Expl.Actores"), S_ExpVeh = SP.Core.PerfSec.Id("Expl.Vehiculos"), S_ExpTotal = SP.Core.PerfSec.Id("Expl.TOTAL");
        static readonly int S_FxAudio = SP.Core.PerfSec.Id("Expl.Fx.Audio"), S_FxSprites = SP.Core.PerfSec.Id("Expl.Fx.Sprites"), S_FxBando = SP.Core.PerfSec.Id("Expl.Fx.Bando"), S_FxCamara = SP.Core.PerfSec.Id("Expl.Fx.Camara");

        // Presupuesto de efectos de explosion (ver ExplodeAt). 3 por frame a 60 fps = 180/s: lo normal no se toca nunca; solo recorta rafagas.
        public static int MaxExplosionesVisualesPorFrame = 3;
        public const int MaxColaDeEfectos = 24;
        struct EfectoPendiente { public Vector3 Punto; public float Radio; public int Dueno; public TeamId? Bando; public TipoDeExplosion Tipo; }
        static readonly Queue<EfectoPendiente> colaDeEfectos = new Queue<EfectoPendiente>();
        static int frameDeEfectos = -1, efectosEnElFrame;
        public static int ExplosionesConEfectoInmediato { get; private set; }
        public static int ExplosionesDiferidas { get; private set; }
        public static int ExplosionesSinEfectoPorCola { get; private set; }
        public static int EfectosEnCola => colaDeEfectos.Count;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarEfectosDeExplosion() { colaDeEfectos.Clear(); frameDeEfectos = -1; efectosEnElFrame = 0; ExplosionesConEfectoInmediato = ExplosionesDiferidas = ExplosionesSinEfectoPorCola = 0; }

        // Una vez por frame (WorldSimulationDriver.Step): muestra las explosiones que no entraron en el presupuesto del frame anterior.
        public static void BombearEfectosDeExplosion()
        {
            if (colaDeEfectos.Count == 0) return;
            if (Time.frameCount != frameDeEfectos) { frameDeEfectos = Time.frameCount; efectosEnElFrame = 0; }
            while (colaDeEfectos.Count > 0 && efectosEnElFrame < MaxExplosionesVisualesPorFrame)
            {
                var e = colaDeEfectos.Dequeue(); efectosEnElFrame++;
                EfectosDeExplosion(e.Punto, e.Radio, e.Dueno, e.Bando, e.Tipo);
            }
        }

        static void EfectosDeExplosion(Vector3 point, float radius, int ownerId, TeamId? spareTeam, TipoDeExplosion tipo)
        {
            long tfx = SP.Core.PerfSec.T();
            EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, EnvironmentHitKind.Ground, point));
            // Mas fuerte y mas prioritario que el impacto puntual: es una
            // granada, no una bala. Sigue siendo la cola de tierra y no un
            // sonido de explosion propio -- el evento que publica la
            // explosion ES Ground, y inventarle un SfxKind aparte seria
            // diseño nuevo, no el item 192.
            // Ronda 7: la explosion tiene estruendo propio (trueno grave + crack + escombros que caen).
            SP.Presentation.AudioDirector.PlayAt(SP.Presentation.SfxKind.Explosion, point, 1f, 1f);
            // Obus de tanque (radio grande): golpe seco y trueno extra, para que se sienta el peso del cañon.
            if (radius >= 4.5f) SP.Presentation.AudioDirector.PlayAt(SP.Presentation.SfxKind.ImpactoPesado, point, 1f, 1f);
            SP.Core.PerfSec.F(S_FxAudio, tfx); tfx = SP.Core.PerfSec.T();
            ImpactFx.SpawnExplosion(point, radius, true, EstiloDeFuego.Explosion(tipo, EstiloDeFuego.SuperficieEn(point, null), spareTeam));
            SP.Core.PerfSec.F(S_FxSprites, tfx); tfx = SP.Core.PerfSec.T();
            ImpactFx.MarcarBando(point, radius, spareTeam);   // bug #162: celeste = mia, roja = del enemigo
            SP.Core.PerfSec.F(S_FxBando, tfx); tfx = SP.Core.PerfSec.T();

            // Una explosion cerca se veia pero no se SENTIA: la camara
            // quedaba perfectamente quieta al lado de una granada. La
            // sacudida cae con la distancia y el tope global del rig
            // garantiza que nunca se pase, aunque exploten varias juntas.
            // Instance y no FindAnyObjectByType: Explode corre muy seguido.
            var rig = SP.CameraSystem.CameraRig.Instance;
            if (rig != null)
            {
                float dist = Vector3.Distance(rig.transform.position, point);
                float falloff = 1f - Mathf.Clamp01(dist / Mathf.Max(0.01f, radius * 4f));
                if (falloff > 0f)
                {
                    Vector3 away = rig.transform.position - point;
                    if (away.sqrMagnitude < 0.0001f) away = Vector3.up;
                    rig.KickDirectional(away.normalized, falloff * 0.35f);

                    // 181: fogonazo + sordera momentanea si la explosion
                    // fue MUY cerca. La sacudida sola no transmite que casi
                    // te alcanza; el destello si.
                    float veryClose = 1f - Mathf.Clamp01(dist / Mathf.Max(0.01f, radius * 1.5f));
                    if (veryClose > 0f)
                    {
                        SP.UI.ScreenFlashView.Explosion(veryClose);
                        SP.Presentation.AudioDucking.Duck(veryClose);
                    }
                }
            }
            SP.Core.PerfSec.F(S_FxCamara, tfx);
        }

        // Muestrea el segmento recorrido con paso <= hitRadius: asi no
        // hay hueco por el que quepa un soldado, sea cual sea la
        // velocidad. Devuelve tambien DONDE se lo alcanzo, para que el
        // efecto de impacto (y el centro de una explosion) caigan en el
        // punto real y no al final del salto del frame.
        SP.Actors.Soldier BuscarBlancoEnElTramo(Vector3 desde, Vector3 hasta, ref Vector3 punto)
        {
            float largo = Vector3.Distance(desde, hasta);
            int pasos = Mathf.Max(1, Mathf.CeilToInt(largo / Mathf.Max(0.05f, hitRadius)));
            // Bug #094: contra enemigos la fase amplia mira mas lejos: la cabeza queda ~1 m ARRIBA del pivote del soldado y con
            // hitRadius (1 m) una bala al casco no lo "veia" cerca. El cuerpo sigue decidiendo con su propio collider.
            float rango = ownerTeam == TeamId.Player || BandosIguales ? Mathf.Max(hitRadius, RangoAmpliadoParaCabeza) : hitRadius;
            var previa = desde;
            for (int i = 1; i <= pasos; i++)
            {
                var muestra = Vector3.Lerp(desde, hasta, i / (float)pasos);
                var s = SpatialGrid.FindNearestInRange(muestra, rango, predicadoObjetivo);
                // La grilla es la fase AMPLIA: dice "hay alguien cerca".
                // Quien decide si le dio es la cabeza o el cuerpo.
                if (s != null)
                {
                    var puntoDeTiro = muestra;
                    if (LeDioAlCuerpo(s, previa, muestra, ref puntoDeTiro)) { punto = puntoDeTiro; return s; }
                }
                previa = muestra;
            }
            return null;
        }

        // Alcance de la fase amplia (m desde el pivote del soldado) para que la caja de la cabeza entre en juego.
        public const float RangoAmpliadoParaCabeza = 1.7f;
        // Cuanto se sigue el rayo mas alla de la muestra que entro al cuerpo para ver si cruza la cabeza (grosor del soldado).
        const float ProfundidadDelCuerpo = 1.0f;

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
        bool ultimoImpactoFueCabeza;

        // #107/#108: el headshot del bando jugador sobre un enemigo mata al instante. Interruptor solo para los checks que miden varios tiros a la cabeza.
        public static bool HeadshotMataAlInstante = true;
        // Modos de dos bandos iguales (RTS): apaga las ventajas que la campana da solo al bando del jugador (la caja de cabeza,
        // el repliegue del herido en AiBrain y el multiplicador contra vehiculos en WeaponHolder).
        public static bool BandosIguales;
        public static int HeadshotsDelJugador { get; private set; }
        public static Vector3 UltimoImpactoEnSoldado { get; private set; }   // donde pego la ultima bala a un soldado (checks)
        public static bool UltimoImpactoFueCabeza { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarHeadshots() { HeadshotsDelJugador = 0; HeadshotMataAlInstante = true; BandosIguales = false; }

        static void AnunciarHeadshot(Vector3 punto, bool mata)
        {
            HeadshotsDelJugador++;
            // Sonido + pulso; el texto va en pantalla bajo la mira (la etiqueta en el mundo era ilegible a distancia).
            // Bug #095: el golpe del headshot salia 2D (PlayUi2D). Ahora suena 3D en el punto del impacto (la posicion no agrega
            // etiqueta ni pulso: texto null y pulso apagado, igual que antes).
            SP.Presentation.Feedback.Accion(SP.Presentation.SfxKind.ImpactoPesado, null, punto,
                new Color(1f, 0.25f, 0.2f), aviso: false, pulso: false, volumen: 0.8f);
            SP.UI.HeadshotPopup.Mostrar(mata);
        }

        // Bug #094: se prueba el TRAMO (previa->muestra), no solo la muestra. Primero la cabeza: si el rayo cruza su caja es
        // impacto Y headshot aunque el cuerpo no se toque (el casco sobresale por encima del collider del cuerpo). Despues el
        // cuerpo como siempre, y ahi nunca es headshot: un tiro al pecho no cruza la caja de la cabeza.
        bool LeDioAlCuerpo(SP.Actors.Soldier victima, Vector3 previa, Vector3 muestra, ref Vector3 punto)
        {
            ultimoImpactoFueCabeza = false;
            if (victima == null) return false;
            if (!BandosIguales && victima.Team == TeamId.Enemy && ownerTeam == TeamId.Player)
            {
                var cabeza = HitboxCabeza.De(victima);
                if (cabeza != null)
                {
                    var dir = muestra - previa;
                    var fin = dir.sqrMagnitude > 0.0001f ? muestra + dir.normalized * ProfundidadDelCuerpo : muestra;
                    if (cabeza.Cruza(previa, fin, HitboxCabeza.MargenDeBala, out var pc)) { ultimoImpactoFueCabeza = true; punto = pc; return true; }
                }
            }
            if (LeDioAlCuerpo(victima, muestra)) return true;
            // El tramo entre las dos muestras, no solo la muestra. Las muestras van cada 1 m (hitRadius) y la bala "toca" a 12 cm:
            // un cuerpo de 0,98 m de ancho (el soldado) siempre queda a tiro de alguna, pero uno angosto no. El infectado mide 0,6 m:
            // entre dos muestras le quedaba un hueco de 16 cm y, con el tirador y el blanco quietos, las muestras caian siempre en el
            // mismo lugar (medido en las arenas: un infectado a 2 m, a la vista, y 250 balas seguidas al piso de atras).
            var cuerpo = victima.GetComponent<Collider>();
            if (cuerpo != null && CruzaElCuerpo(cuerpo, previa, muestra, out var cruce)) { punto = cruce; return true; }
            return false;
        }

        // Donde el tramo previa->muestra entra al cuerpo (false si no lo cruza). Publico para las pruebas.
        public static bool CruzaElCuerpo(Collider cuerpo, Vector3 previa, Vector3 muestra, out Vector3 punto)
        {
            punto = muestra;
            var d = muestra - previa;
            float largo = d.magnitude;
            if (cuerpo == null || !cuerpo.enabled || largo < 0.0001f) return false;
            if (!cuerpo.Raycast(new Ray(previa, d / largo), out var h, largo)) return false;
            punto = h.point;
            return true;
        }

        bool LeDioAlCuerpo(SP.Actors.Soldier victima, Vector3 punto)
        {
            ultimoImpactoFueCabeza = false;
            if (victima == null) return false;
            var cuerpo = victima.GetComponent<Collider>();
            // Sin collider no hay con que afinar: se conserva el
            // comportamiento viejo en vez de volverlo invulnerable.
            if (cuerpo == null) return true;
            var cercano = cuerpo.PuntoMasCercano(punto);
            if ((cercano - punto).sqrMagnitude > RadioDeBala * RadioDeBala) return false;

            // El headshot ya NO se decide aca (Bug #094): lo resuelve la caja de la cabeza contra el tramo, arriba. Este es solo el
            // cuerpo. (Historia: contra el 18% superior de Collider.bounds, cuyo AABB cachea PhysX y queda viejo si el soldado se
            // movio a mano sin paso de fisica, CUALQUIER tiro al pecho salia headshot el 100% de las veces en la suite headless.)
            return true;
        }

        void Expire()
        {
            if (!active) return;
            active = false;
            EventBus.Instance.Publish(new ProjectileReturnedEvent(instanceId));
            pool?.Release(this);
        }
    }
}
