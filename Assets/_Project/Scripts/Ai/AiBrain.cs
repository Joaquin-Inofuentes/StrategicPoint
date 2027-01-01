using System;
using UnityEngine;
using UnityEngine.AI;
using SP.Core;
using SP.Actors;
using SP.Vehicles;

namespace SP.Ai
{
    // Postura de combate de una unidad. Libre es el comportamiento
    // historico y por defecto: las otras dos NO son un camino de codigo
    // alternativo, son modificadores que se aplican sobre las mismas tres
    // decisiones que ya existian (rango de vision, avanzar hacia el
    // objetivo, apretar el gatillo). Con Libre esos modificadores son
    // exactamente neutros: multiplicador 1f y guardas que devuelven true
    // antes de mirar cualquier otra cosa.
    public enum CombatStance
    {
        Libre,       // sin restricciones: identico al comportamiento de siempre
        Defensiva,   // ve menos lejos y no se despega de su puesto
        AltoElFuego  // detecta y encara, pero no dispara ni persigue
    }

    // Máquina de estados de un soldado no poseído. Sensa, persigue, ataca,
    // reacciona a que le disparen y a que le disparen a un aliado cercano,
    // y ejecuta órdenes explícitas del jugador (T). Cuando el soldado pasa
    // a ser poseído por el jugador, se suspende (IsPossessedByPlayer).
    public partial class AiBrain : MonoBehaviour
    {
        [SerializeField] float visionRange = 10f;
        internal float VisionRange => visionRange;
        [SerializeField] float attackRange = 6f;
        [SerializeField] float alertRadius = 30f;
        public const float RadioDeOidoEnemigo = 48f;   // bug #235
        [SerializeField] float arriveThreshold = 0.6f;
        internal float ArriveThreshold => arriveThreshold;

        // Tolerancia de apuntado antes de disparar en Attack (ver el gate
        // en el case Attack de Tick()): mas floja que los 4 grados del
        // cañon del tanque a proposito -- un soldado de infanteria
        // apuntando a ojo no es tan mecanicamente preciso, y una
        // tolerancia muy ajustada haria el combate humano se sienta lento.
        [SerializeField] float aimToleranceDeg = 15f;
        internal float AimToleranceDeg => aimToleranceDeg;

        // Modificadores de la postura Defensiva. En Libre no se leen: el
        // multiplicador efectivo es la constante 1f y la correa ni se
        // consulta (StanceAllowsPursuit sale por el return de arriba).
        [SerializeField] float defensiveVisionMultiplier = 0.6f;
        [SerializeField] float defensiveLeashRadius = 8f;
        internal float DefensiveLeashRadius => defensiveLeashRadius;

        // Item 224: cada cuantos ticks se rehace la consulta de sensado.
        // Con 1 el codigo queda literalmente en el comportamiento previo
        // (una consulta por tick); con 2 o 3 se reparte la carga.
        [SerializeField] int senseIntervalTicks = 3;
        internal int IntervaloDeSensado => senseIntervalTicks;

        // Tarea 2: tiempo maximo que persigue/ataca sin linea de tiro antes de
        // abandonar el target y volver a su patrulla u orden previa.
        [SerializeField] float tiempoMaximoSinVisibilidad = 5f;
        internal float segundosSinLineaDeTiro;

        // WP4 (#080): histeresis de Attack. No sale a Chase hasta pasar este tiempo SIN linea de tiro, y no reinicia la reaccion si vuelve
        // al mismo blanco antes de ReinicioDeReaccionSegundos.
        public const float HisteresisSinLineaSegundos = 0.6f;
        public const float ReinicioDeReaccionSegundos = 1.5f;
        // Sale de Attack recien un poco mas alla del alcance con el que entro (evita el vaiven en el borde del rango).
        public const float HisteresisDeAlcance = 1.08f;
        float sinLineaEnAttack, tSalidaDeAttack = -99f;
        int ultimoBlancoAttackId = -1;
        internal float relojAgachado; internal bool agachadoVeAlBlanco = true;

        // El NavMeshAgent es SOLO el planificador de ruta: updatePosition y
        // updateRotation quedan apagados y quien mueve el transform sigue
        // siendo SoldierMotor (colision con Deslizador, altura del pivote,
        // y el SoldierAnimatorDriver mide su desplazamiento). BUG REAL de
        // la primera version: con el agent moviendo el transform, apoyaba
        // el PIVOTE del soldado (0.8 m sobre los pies) en el suelo del
        // NavMesh -- todos quedaban enterrados -- y ademas peleaba con
        // Motor.Move/LookTowards de Attack/Follow/cobertura, que movian el
        // mismo transform por otro lado (tirones, animacion rota).
        internal NavMeshAgent agent;
        internal Vector3 agentDestino;
        internal bool agentTieneDestino;
        int agentNavVersion;   // version de NavMeshViva con la que el agent planeo su ruta (si cambia, se replanifica)

        float relojDeCadaver;
        internal Soldier self;
        internal Soldier target;
        Vector3 orderDestination;
        internal bool hasOrder;
        internal bool orderIsAttack;
        bool bootstrapped;
        internal Vehicle mountTarget;
        IDisposable damageSub;
        IDisposable shotSub;

        // Item pedido: "que le pueda decir a mis aliados que me sigan".
        // A quien sigo -- normalmente el soldado poseido por el jugador.
        // Separado de orderDestination porque ese es un punto FIJO
        // (MovingToOrder termina al llegar); Follow no termina nunca solo,
        // persigue una posicion que se mueve cada Tick hasta que lo
        // cancelen o lo interrumpa el combate.
        Soldier followTarget;

        // Ranura de formacion al seguir, en espacio LOCAL del lider (Z+ =
        // su frente): (0,0,0) por defecto, que preserva el comportamiento
        // historico (seguir pegado al lider mismo, a followStopDistance
        // de el). OrderService.IssueFollowOrderForSelection le asigna una
        // ranura distinta a cada aliado de una escuadra para que no
        // converjan todos al mismo punto -- ver comentario en Follow mas
        // abajo.
        Vector3 followOffsetLocal;

        // Attack-move: una orden de movimiento dada mientras el soldado ya
        // esta trabado en combate (Chase/Attack) NO corta el combate --
        // redirige el CAMINAR hacia este punto pero el apuntado y el
        // disparo (case Attack de Tick()) siguen atados al target de
        // siempre. Separado de orderDestination porque ese SI corta el
        // combate (ver IssueMoveOrder): dos campos, dos significados.
        Vector3? attackMoveDestination;

        // Distancia a la que se detiene detras del lider: 0 lo pegaria
        // encima del jugador (empujones, camara tapada); demasiado lejos
        // y "seguir" se ve identico a quedarse atras sin hacer nada.
        [SerializeField] float followStopDistance = 2.5f;
        // Ronda 13 (punto 4): "seguirme" a la mitad de distancia. Es un factor y no un cambio del campo porque
        // followStopDistance esta serializado en los prefabs y en las escenas (un default nuevo no lo pisa).
        public const float FactorDeCercaniaAlSeguir = 0.5f;
        // Bug #039/#040: el medico que va a curar "sigue" al herido, pero la distancia de seguimiento de la escena lo frenaba
        // a ~7,5 m (medido) y la curacion pide 2,5 m: no curaba nunca. > 0 pisa el umbral del seguimiento (lo pone el pedido).
        public float UmbralDeSeguimientoForzado = -1f;
        // Bug #042: guardia que arranca detras de una cobertura (lo pone Operacion.Atrincherar).
        public bool Atrincherado;

        // La postura NO se serializa a proposito, al reves que patrolRoute:
        // no se asigna al construir la escena sino en runtime (el jugador
        // la cambia durante la partida), y un valor guardado en la escena o
        // el prefab podria arrancar a un soldado en algo que no sea Libre
        // sin que nadie lo haya pedido. El default del campo es el default
        // del enum, asi que cualquier soldado nace en Libre.
        internal CombatStance stance = CombatStance.Libre;

        // "Puesto" de la postura Defensiva: el punto del que no se aleja.
        // Se fija al nacer y se re-ancla cuando le ponen Defensiva, porque
        // el origen que importa es donde estaba parado cuando le dieron la
        // orden, no donde spawneo diez minutos antes.
        internal Vector3 homePosition;

        // --- Cache del sensado repartido en el tiempo (item 224) ---
        internal Soldier sensedTarget;   // ultimo resultado de la consulta
        internal int tickCount;          // ticks simulados por ESTE cerebro
        internal int lastSenseTick;      // tick en que se calculo sensedTarget
        internal bool forceSense = true; // primer tick: sensar si o si

        // [SerializeField] NO es decorativo aca: la ruta se asigna por
        // codigo al construir la escena (HeadlessTestRunner.SetPatrolRoute)
        // y un campo privado sin serializar NO sobrevive el domain reload
        // al entrar a Play. Sin esto los 4 enemigos de patrulla quedaban
        // clavados de pie para siempre, en estado Patrol, mientras el
        // LineRenderer de sus rondas -- que si se serializa -- seguia
        // dibujando los circuitos naranjas en el mapa. Se leia como una IA
        // rota, y no daba ningun error: el case Patrol hace un no-op
        // silencioso cuando patrolRoute es null.
        //
        // patrolRoute (Vector3[]) es el camino VIEJO: una copia CONGELADA
        // de las posiciones en el momento en que se llamo SetPatrolRoute.
        // BUG REAL reportado: "movi los waypoints y no se corrigio, quiero
        // que siempre siga las posiciones reales del mundo, no las
        // relativas" -- mover la esfera de un waypoint en el editor (o en
        // runtime) no cambiaba nada, porque el soldado caminaba contra el
        // Vector3 copiado, no contra la esfera. patrolWaypoints (Transform[])
        // es el camino NUEVO: referencias reales a los marcadores (las
        // mismas esferas de PatrolRouteLine), asi que leer su .position
        // siempre da la posicion ACTUAL en el mundo, la mueva quien la
        // mueva. patrolRoute se mantiene solo como respaldo para la suite
        // headless, que construye la escena en Edit mode sin marcadores de
        // verdad.
        [SerializeField] Vector3[] patrolRoute;
        [SerializeField] Transform[] patrolWaypoints;
        int patrolIndex;

        public int PatrolCount => patrolWaypoints != null && patrolWaypoints.Length > 0
            ? patrolWaypoints.Length
            : (patrolRoute != null ? patrolRoute.Length : 0);

        // BUG REAL: si patrolWaypoints esta seteado (modo Transform) pero
        // el marcador de ESTE indice fue destruido en runtime, el operador
        // ?: caia a patrolRoute[i] -- y en este modo patrolRoute es SIEMPRE
        // null (ver SetPatrolWaypoints), asi que tiraba
        // NullReferenceException y abortaba el tick de IA de TODOS los
        // soldados de ese frame (WorldSimulationDriver.Step los recorre sin
        // try/catch). Si el marcador murio, quedarse en el lugar es mejor
        // que crashear la simulacion entera.
        Vector3 PatrolPointAt(int i) => patrolWaypoints != null && patrolWaypoints.Length > 0
            ? (patrolWaypoints[i] != null ? patrolWaypoints[i].position : transform.position)
            : patrolRoute[i];

        // Antes IssueMoveOrder reemplazaba el destino anterior, asi que no
        // se podian planificar rutas: cada orden borraba la anterior.
        readonly System.Collections.Generic.Queue<Vector3> orderQueue = new System.Collections.Generic.Queue<Vector3>();
        public int QueuedOrderCount => orderQueue.Count;
        public System.Collections.Generic.IEnumerable<Vector3> QueuedDestinations => orderQueue;

        // Ronda de patrulla: mientras no haya nada más que hacer (Patrol),
        // camina de waypoint en waypoint en loop. Se corta solo si el
        // sensado detecta un enemigo (como cualquier otra cosa en Patrol).
        public void SetPatrolRoute(Vector3[] points)
        {
            patrolRoute = points;
            patrolWaypoints = null;
            patrolIndex = 0;
        }

        // Camino nuevo (ver el comentario arriba de patrolWaypoints): la
        // ronda queda atada a los Transform reales, no a una copia.
        public void SetPatrolWaypoints(Transform[] waypoints)
        {
            patrolWaypoints = waypoints;
            patrolRoute = null;
            patrolIndex = 0;
        }

        public AiState State { get; private set; } = AiState.Patrol;

        // Pedido explicito: "quiero que se suba y quede inmovil arriba. Quedo
        // asociado pero no deberia poder moverse estando arriba" -- BUG REAL:
        // Vehicle.Mount ya apagaba brain.enabled, pero WorldSimulationDriver.
        // Step llama a Brain.Tick() para todo soldado activo SIN mirar
        // enabled (solo activeInHierarchy) -- para los asientos ocultos daba
        // igual porque el GameObject queda desactivado, pero el artillero de
        // la metralleta (Passenger1) queda de pie y VISIBLE, con su
        // GameObject activo, asi que su IA seguia corriendo completa: seguia
        // "caminando" hacia su vieja orden mientras estaba parado sobre el
        // "carrito" del tanque, deslizandose/temblando en vez de quedarse
        // quieto montado. Este flag lo pone/saca Vehicle.Mount/Dismount y
        // Tick() lo respeta de entrada, para cualquier asiento.
        public bool MontadoEnVehiculo { get; set; }

        // Fase zombis (cooperativo): que jugador es el dueno cuando esta poseido. Por defecto el local.
        public int IdDeJugador { get; set; } = SP.Red.IdsDeJugador.Local;

        bool isPossessedByPlayer;
        public bool IsPossessedByPlayer
        {
            get => isPossessedByPlayer;
            set
            {
                if (isPossessedByPlayer == value) return;
                isPossessedByPlayer = value;
                OnPossessionChanged(value);
            }
        }

        internal void EnsureAgent()
        {
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            // Bugs #043/#046: con el default (100 iteraciones de A* por frame para TODOS los agentes) las rutas largas de 40+
            // soldados tardaban varios segundos en salir de la cola. 2000 sigue siendo barato y las resuelve en 1-2 frames.
            if (NavMesh.pathfindingIterationsPerFrame < 2000) NavMesh.pathfindingIterationsPerFrame = 2000;
        }

        void SyncAgentSettings()
        {
            if (agent == null) return;
            agent.speed = 5f;
            agent.angularSpeed = 360f;
            agent.acceleration = 12f;
            agent.stoppingDistance = 0.1f;
            agent.autoBraking = true;
            // El agent solo planifica: no toca el transform (ver el comentario
            // de la declaracion del campo).
            agent.updatePosition = false;
            agent.updateRotation = false;
            // Los soldados siempre se atravesaron entre si; la evitacion del
            // agent los frenaria contra companeros que el motor no frena.
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
            // Distancia del pivote a los pies: con el pivote en el centro del
            // cuerpo (BoxCollider centrado) el agent tiene que saber que su
            // "suelo" queda por debajo del transform.
            var col = GetComponent<Collider>();
            if (col != null) agent.baseOffset = AlturaDelPivote(transform, col);
        }

        // Distancia del pivote a la base del collider. Para la caja se calcula desde el transform: col.bounds lo actualiza la fisica recien en
        // su proximo paso, y justo despues de un teletransporte daba la altura del piso anterior (A01: aliados con el agent 7 a 14 m abajo).
        public static float AlturaDelPivote(Transform t, Collider col)
        {
            float abajo = col is BoxCollider b ? t.TransformPoint(b.center - Vector3.up * (b.size.y * 0.5f)).y : col.bounds.min.y;
            return Mathf.Max(0f, t.position.y - abajo);
        }

        internal bool AgentActivo => agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;

        // Los ajustes van ANTES y DESPUES de habilitar: si updatePosition
        // quedara en true aunque sea un frame, el agent apoya el pivote en
        // el suelo del NavMesh y el soldado se hunde.
        void HabilitarAgente()
        {
            SyncAgentSettings();
            agent.enabled = true;
            SyncAgentSettings();
            SincronizarAgente();
        }

        // El motor es quien mueve el cuerpo; el agent tiene que saber donde
        // quedo para que su ruta y su remainingDistance partan de ahi. Se
        // llama todos los ticks, asi tambien cubre los movimientos que hace
        // AiBrain directo por el motor (Chase, strafing, Follow).
        //
        // BUG REAL ("mis aliados se quedan trabados al pasar del puesto 2 al 3"): nextPosition NO teletransporta. Si el cuerpo se
        // movio de golpe (salto de fase, bajar de un vehiculo, empujon de una explosion o de otro soldado) el agent se quedaba en su
        // posicion vieja -- MEDIDO: agent en z=-273 con el soldado en z=-165 -- y todas sus rutas partian de ahi: el soldado
        // caminaba hacia una esquina que no era la suya, empujando de costado contra una barrera para siempre. Ahora, si la
        // diferencia pasa de 1,5 m, se hace Warp (que si reubica el agent) y se descarta la ruta vieja.
        const float DesfaseMaximoDelAgente = 1.5f;
        internal void SincronizarAgente()
        {
            if (!AgentActivo) return;
            Vector3 pies = transform.position - Vector3.up * agent.baseOffset;
            var desfase = agent.nextPosition - pies; desfase.y = 0f;   // solo en el plano: una diferencia de altura sola no es motivo para reubicar al agent
            if (desfase.sqrMagnitude > DesfaseMaximoDelAgente * DesfaseMaximoDelAgente)
            {
                // Warp tambien escribe el transform aunque updatePosition este apagado (MEDIDO: los soldados quedaban en y=-6,4
                // porque el pivote bajaba a los pies): el cuerpo vuelve a donde estaba.
                Vector3 cuerpo = transform.position;
                bool ok = agent.Warp(pies);
                transform.position = cuerpo;
                if (ok) { agentTieneDestino = false; return; }
            }
            if (AgentActivo) agent.nextPosition = pies;   // un Warp fallido puede dejar al agent fuera del NavMesh
        }

        // Lo llama Vehicle.Dismount: el agent se apago al subir (Mount) y
        // tiene que volver a encenderse con los mismos ajustes (updatePosition
        // apagado) que el resto de los casos.
        public void ReactivarNavegacion()
        {
            EnsureAgent();
            if (agent == null || IsPossessedByPlayer || !gameObject.activeInHierarchy) return;
            agentTieneDestino = false;
            HabilitarAgente();
        }

        void OnPossessionChanged(bool possessed)
        {
            EnsureAgent();
            if (agent == null) return;
            agentTieneDestino = false;
            if (possessed)
            {
                if (agent.isActiveAndEnabled && agent.isOnNavMesh)
                {
                    agent.ResetPath();
                }
                agent.enabled = false;
            }
            else
            {
                if (gameObject.activeInHierarchy)
                {
                    HabilitarAgente();
                }
            }
        }

        public Soldier CurrentTarget => target;

        // Para el reporte de bug ([U]): todo lo que hace falta para entender por que un soldado hace lo que hace.
        public bool TieneOrden => hasOrder;
        public string DescribirOrden()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(hasOrder ? (orderIsAttack ? "orden=ATACAR" : (followTarget != null && State == AiState.Follow ? "orden=SEGUIR" : "orden=IR")) : "orden=-");
            if (hasOrder && !orderIsAttack && State == AiState.MovingToOrder) sb.Append(System.FormattableString.Invariant($" destino=({orderDestination.x:0.0},{orderDestination.z:0.0})"));
            if (attackMoveDestination.HasValue) sb.Append(System.FormattableString.Invariant($" avanzarAtacando=({attackMoveDestination.Value.x:0.0},{attackMoveDestination.Value.z:0.0})"));
            if (followTarget != null) sb.Append(" sigueA=" + followTarget.name + (SiguiendoForzado ? "(forzado)" : ""));
            if (target != null) sb.Append(System.FormattableString.Invariant($" blanco={target.name}@{Vector3.Distance(self.transform.position, target.transform.position):0.0}m activo={target.gameObject.activeInHierarchy}"));
            sb.Append(" camino=" + RemainingPathPoints + " cola=" + orderQueue.Count);
            if (Pasivo) sb.Append(" PASIVO");
            if (Quieto) sb.Append(" QUIETO");
            if (MontadoEnVehiculo) sb.Append(" MONTADO");
            if (PatrolCount > 0) sb.Append(" patrulla=" + PatrolCount);
            return sb.ToString();
        }

        // ------------------------------------------------------------------
        // Item 212: postura de combate
        // ------------------------------------------------------------------
        // Setter publico: lo maneja la UI / las ordenes del jugador. Cambiar
        // de postura invalida el sensado cacheado y fuerza una consulta
        // nueva, porque el rango de vision efectivo acaba de cambiar y
        // servir el resultado calculado con el rango anterior seria mentir.
        public CombatStance Stance
        {
            get => stance;
            set
            {
                if (stance == value) return;
                stance = value;
                sensedTarget = null;
                forceSense = true;
                if (value == CombatStance.Defensiva) homePosition = transform.position;
            }
        }

        public Vector3 HomePosition => homePosition;

        // Alcances de vision y de ataque (los del nivel: aliados 20/12, enemigos 22/13). Los soldados
        // que aparecen en juego (oleadas, refuerzos) los reciben de aca, no del prefab (10/6).
        public void ConfigurarAlcances(float vision, float ataque)
        {
            visionRange = vision;
            attackRange = ataque;
            forceSense = true;
        }

        // Rango de vision que usa el sensado. En Libre y en AltoElFuego el
        // multiplicador es la constante 1f, y x * 1f es bit a bit el mismo
        // float que x: la consulta recibe exactamente visionRange, el mismo
        // valor que recibia antes de existir las posturas.
        public float EffectiveVisionRange => visionRange * StanceVisionMultiplier * AmpliacionDeVisionActual;

        // Ronda 11: solo en la partida principal (ver AiBrain.Disparo.cs). visionRange < 5 (enemigos dormidos del tutorial) no se toca.
        float AmpliacionDeVisionActual => !Humanizada || visionRange < 5f ? 1f : AmpliacionDeVision * (self != null && self.Role == SP.Combat.RoleType.Sniper ? sniperAttackRangeMultiplier : 1f);

        float StanceVisionMultiplier =>
            // Bug #190 ("mis soldados no disparan"): con 0,6 los que sostenian un sector en Defensiva veian a ~21 m mientras los enemigos los atacaban desde 30+;
            // el piso de 0,9 los deja ver (y devolver el fuego) hasta casi donde alcanza su arma.
            stance == CombatStance.Defensiva ? Mathf.Max(defensiveVisionMultiplier, 0.9f) : 1f;

        // RoleType.Sniper estaba declarado (Soldado_2_Kes nace con este rol
        // en SC_Gameplay) y no tenia NINGUN efecto de juego -- se comportaba
        // identico a Assault salvo por la etiqueta en el HUD. Mismo patron
        // que las posturas de arriba: un multiplicador que en el caso
        // neutro (cualquier otro rol) es la constante 1f. Un francotirador
        // ahora entra en combate y se sostiene en posicion desde mas lejos;
        // la precision extra (menos dispersion del arma) vive en
        // WeaponHolder.MultiplicadorRol, que lee el mismo Role.
        [SerializeField] float sniperAttackRangeMultiplier = 1.6f;

        // WP10 (#101): el campanario de la ciudad da alcance extra al soldado que esta arriba (1 = normal).
        public float BonusDeAlcance { get; set; } = 1f;
        public float EffectiveAttackRange => attackRange * RoleAttackRangeMultiplier * (Humanizada && visionRange >= 5f ? AmpliacionDeAtaque : 1f) * BonusDeAlcance;

        // Armas de corto alcance (metralleta, escopeta): el soldado se acerca a 70% del alcance normal,
        // que es donde su dispersion rinde. Sin esto se quedaban a 12 m disparando al aire y perdian
        // contra un fusil (medido en el banco de balance: flanqueador 0% vs fusilero a 12 m).
        public const float FactorDeAlcanceCorto = 0.7f;

        float RoleAttackRangeMultiplier
        {
            get
            {
                if (self == null) return 1f;
                if (self.Role == SP.Combat.RoleType.Sniper) return sniperAttackRangeMultiplier;
                var w = self.Weapon;
                if (w != null && w.CurrentWeaponKind == SP.Combat.WeaponKind.Shotgun && Humanizada) return FactorDeAlcanceEscopeta;
                if (w != null && (w.CurrentWeaponKind == SP.Combat.WeaponKind.Smg || w.CurrentWeaponKind == SP.Combat.WeaponKind.Shotgun)) return FactorDeAlcanceCorto;
                return 1f;
            }
        }

        // ------------------------------------------------------------------
        // Item 224: sensado repartido en el tiempo (verificable desde afuera)
        // ------------------------------------------------------------------
        public int SenseIntervalTicks
        {
            get => senseIntervalTicks;
            // Menos de 1 seria division por cero en el modulo del desfasaje.
            set => senseIntervalTicks = Mathf.Max(1, value);
        }

        // Antiguedad del objetivo cacheado, en ticks. Mientras el soldado
        // este en un estado que sensa (Patrol / Idle / orden de movimiento
        // simple) nunca supera SenseIntervalTicks - 1: ese es el tope de
        // obsolescencia que se puede verificar desde afuera. En Chase y
        // Attack sigue creciendo porque ahi no se sensa -- tampoco se
        // sensaba antes -- y el cache se revalida antes de volver a usarse.
        public int TicksSinceLastSense => tickCount - lastSenseTick;

        public Soldier LastSensedTarget => sensedTarget;

        // Para dibujar la linea de destino en RTS (punto 26 del backlog):
        // solo tiene sentido mientras hay una orden de movimiento simple
        // en curso, no durante una persecucion de combate.
        public Vector3? CurrentOrderDestination => hasOrder && State == AiState.MovingToOrder ? orderDestination : (Vector3?)null;

        // A donde va la orden de movimiento vigente aunque en este instante
        // el estado sea otro (Chase/Attack: el combate NO borra la orden, el
        // soldado la retoma al terminar). Lo usa la limpieza de marcadores
        // del recorrido: con CurrentOrderDestination un tiroteo a mitad de
        // camino hacia parecer "cumplido" el tramo y se borraba su marca.
        public Vector3? PendingMoveDestination =>
            hasOrder && !orderIsAttack && mountTarget == null ? orderDestination : (Vector3?)null;

        // Verificable desde afuera (tests, UI): a quien sigo mientras
        // realmente estoy en Follow. Null en cualquier otro estado, igual
        // que CurrentOrderDestination con MovingToOrder.
        public Soldier FollowTarget => State == AiState.Follow ? followTarget : null;

        void Awake() => Bootstrap();

        public void Bootstrap()
        {
            if (bootstrapped) return;
            bootstrapped = true;
            self = GetComponent<Soldier>();
            homePosition = transform.position;
            damageSub = EventBus.Instance.Subscribe<DamageTakenEvent>(OnAnyDamage);
            shotSub = EventBus.Instance.Subscribe<ShotFiredEvent>(OnShotFiredNearby);

            EnsureAgent();
            if (agent != null)
            {
                if (IsPossessedByPlayer) agent.enabled = false;
                else HabilitarAgente();
            }
        }

        void OnDestroy()
        {
            damageSub?.Dispose();
            shotSub?.Dispose();
        }

        internal void SetState(AiState next)
        {
            if (State == next) return;
            if (next == AiState.Attack && self != null) relojTactico = Mathf.Min(relojTactico, 0.05f + (self.Id % 10) * 0.03f);   // #227: al empezar a tirar decide su cobertura enseguida, escalonado por Id (no todos en el mismo frame)
            // La cobertura elegida vale para la persecucion en curso. Si el
            // soldado sale de Chase (llego, lo perdio, le dieron una orden),
            // arrastrarla al proximo combate lo mandaria a esconderse detras
            // de un obstaculo que ya no tiene nada que ver.
            if (next != AiState.Chase) SoltarCobertura();
            // Agachado (ver el case Attack de Tick()) solo tiene sentido
            // MIENTRAS se dispara: al salir de Attack por cualquier motivo
            // -- el objetivo murio, se perdio la linea de tiro, una orden
            // lo saco -- hay que pararse de nuevo, no dejarlo agachado
            // caminando o persiguiendo.
            if (State == AiState.Attack && next != AiState.Attack && self != null && self.Motor != null)
            {
                // La cobertura ORDENADA por el jugador mantiene al soldado
                // agachado aunque el combate termine; la que eligio el enemigo
                // por su cuenta vale solo mientras dura el ataque.
                if (!coberturaPorOrden)
                {
                    enCobertura = false;
                    yendoACobertura = false;
                    self.Motor.SetCrouching(false);
                }
            }
            // WP4 (#080): salir de Attack y volver al MISMO blanco en menos de 1,5 s no reinicia la reaccion (0,25-0,6 s sin disparar): con la
            // linea de tiro intermitente el soldado se quedaba reaccionando para siempre.
            if (State == AiState.Attack && next != AiState.Attack) { ultimoBlancoAttackId = target != null ? target.Id : -1; tSalidaDeAttack = Time.time; }
            if (next == AiState.Attack)
            {
                bool mismoBlanco = target != null && target.Id == ultimoBlancoAttackId && Time.time - tSalidaDeAttack < ReinicioDeReaccionSegundos;
                if (!mismoBlanco) ArmarReaccion();
                sinLineaEnAttack = 0f;
            }
            State = next;
            EventBus.Instance.Publish(new AiStateChangedEvent(self.Id, next.ToString()));
        }

        void OnAnyDamage(DamageTakenEvent evt)
        {
            if (self == null || Pasivo || !self.Health.IsAlive) return;

            var attacker = ActorRegistry.FindById(evt.AttackerId);
            if (attacker == null || !attacker.Health.IsAlive) return;
            // Auditoria A01: el dano de caida llega con el propio soldado como atacante y sus companeros lo tomaban de blanco.
            // El equipo propio nunca es blanco (tampoco una explosion propia).
            if (attacker == self || attacker.Team == self.Team) return;

            // Me dispararon a mí: reacciono aunque esté fuera de mi rango de visión normal.
            if (evt.TargetId == self.Id)
            {
                ultimoAtacanteId = attacker.Id;
                tiempoUltimoAtaque = Time.time;
                if (SiguiendoForzado) return;   // los primeros segundos del "siganme" se ignora el fuego enemigo
                if (State == AiState.Idle || State == AiState.Patrol || State == AiState.MovingToOrder || State == AiState.Follow)
                {
                    target = attacker;
                    if (State != AiState.MovingToOrder) hasOrder = false;
                    followTarget = null;
                    SetState(AiState.Chase);
                }
                return;
            }

            // Le dispararon a un aliado cerca de mí: me sumo a la pelea.
            var victim = ActorRegistry.FindById(evt.TargetId);
            if (victim == null || victim == self || victim.Team != self.Team) return;
            if (!LibreParaAyudar) return;

            float dist = Vector3.Distance(self.transform.position, victim.transform.position);
            if (dist > alertRadius) return;

            // BUG REAL: el radio se medía contra la VICTIMA y despues se
            // tomaba de objetivo al ATACANTE, sin acotar a que distancia
            // estaba ese atacante. O sea que si a un aliado a cinco metros
            // le disparaba un francotirador desde ochenta, este soldado
            // abandonaba su patrulla y se iba a cruzar medio mapa a
            // perseguir a alguien que nunca vio. Con un mapa de 160 metros
            // de largo y una torreta que alcanza 40, se llega solo.
            //
            // Escuchar el tiroteo tiene sentido; convertirlo en un objetivo
            // a cualquier distancia, no.
            if (Vector3.Distance(self.transform.position, attacker.transform.position) > alertRadius) return;

            target = attacker;
            hasOrder = false;
            followTarget = null;
            SetState(AiState.Chase);
            GameLog.Line($"{self.DisplayName} ayuda a {victim.DisplayName}: ataca a {attacker.DisplayName}");
        }

        // Pedido explicito: "si un aliado es atacado y otro aliado no tiene nada que hacer (no esta interactuando ni atacando a
        // nadie) que vaya a ayudarlo a atacar a quien ataca a su par". "Sin nada que hacer" = parado, patrullando o siguiendo
        // (no el seguimiento forzado del "siganme"), sin estar quieto por orden, sin estar curando/hackeando y sin orden propia.
        public bool LibreParaAyudar =>
            !Pasivo && !Quieto && mountTarget == null && !orderIsAttack && !(coberturaPorOrden)
            && (State == AiState.Idle || State == AiState.Patrol || (State == AiState.Follow && !SiguiendoForzado));

        // Pedido explicito ("zona de escucha de disparos aliados"): antes
        // SOLO se reaccionaba a OnAnyDamage, es decir, a un tiro que
        // CONECTA. Un enemigo tirandole a un aliado detras de una cobertura
        // -- disparo tras disparo sin acertar ni uno -- no atraia a nadie
        // mas a la pelea, por mas cerca que estuviera. Un tiroteo se OYE
        // aunque no le pegue a nadie: mismo radio que ya usaba el aviso por
        // impacto (alertRadius), asi que "que tan lejos se escucha" queda
        // definido en un solo numero para las dos señales.
        void OnShotFiredNearby(ShotFiredEvent evt)
        {
            if (self == null || Pasivo || !self.Health.IsAlive) return;
            // Mismo criterio que OnAnyDamage: si ya esta ocupado (Chase, Attack, con una orden propia) el tiro no lo
            // interrumpe; seguir al jugador (sin la parte forzada) cuenta como "sin nada que hacer".
            // Bug #190: el que esta cubierto por orden (parado en su cobertura, sin blanco) TAMBIEN responde al tiroteo: se queda en su puesto
            // (StanceAllowsPursuit lo frena) pero dispara apenas el enemigo entra en su alcance con linea de tiro.
            if (!LibreParaAyudar && !(coberturaPorOrden && !Quieto && !orderIsAttack && mountTarget == null && (State == AiState.Idle || State == AiState.Patrol))) return;

            var shooter = ActorRegistry.FindById(evt.ShooterId);
            if (shooter == null || !shooter.Health.IsAlive || shooter.Team == self.Team) return;

            // Bug #235 ("si un enemigo escucha disparos en su zona que vaya de donde escucho el disparo"): los enemigos libres OYEN mas lejos
            // (RadioDeOido) y van hacia donde sono el tiro aunque no vean a nadie; al llegar, la vista (Chase) hace el resto.
            float oido = self.Team == SP.Combat.TeamId.Enemy || SP.Combat.Projectile.BandosIguales ? RadioDeOidoEnemigo : alertRadius;
            if (!SP.Ambiente.Oido.Llega(self.transform.position, shooter.transform.position, oido)) return;

            target = shooter;
            hasOrder = false;
            SetState(AiState.Chase);
        }

        // queued=false (por defecto) es la orden de siempre: borra todo lo
        // planificado y va a este punto. queued=true encola este punto
        // detras de lo que ya haya, sin interrumpir el tramo en curso.
        public void IssueMoveOrder(Vector3 point, bool queued = false)
        {
            if (!bootstrapped) Bootstrap();
            if (SP.Red.CoopDeCampana.OrdenEnRed(self, queued ? SP.Red.CoopDeCampana.Orden.Encolar : SP.Red.CoopDeCampana.Orden.Mover, point)) return;
            NuevaOrden();

            if (queued && hasOrder && State == AiState.MovingToOrder && mountTarget == null)
            {
                orderQueue.Enqueue(point);
                return;
            }

            target = null;

            target = null;
            hasOrder = true;
            orderIsAttack = false;
            mountTarget = null;
            orderQueue.Clear();
            orderDestination = point;
            attackMoveDestination = null;
            PlanPathTo(point);
            SetState(AiState.MovingToOrder);
            // Pedido explicito ("usa mejor los estados"): una orden del
            // jugador corta el combate en curso (a proposito, ver el
            // comentario de arriba del metodo), pero antes el PROXIMO
            // sensado quedaba sujeto al intervalo repartido de siempre
            // (hasta senseIntervalTicks-1 ticks sirviendo el cache viejo).
            // Justo despues de una orden es cuando mas importa que la
            // proxima consulta sea fresca: si hay un enemigo encima, se
            // re-engancha en Chase en el tick que sigue, no unos ticks
            // despues.
            forceSense = true;
        }


        public void IssueMountOrder(Vehicle vehicle)
        {
            if (vehicle == null) return;
            if (!vehicle.PuedeAbordar(self)) return;   // ronda 13 (punto 12): tanque enemigo / destruido: no se ordena subir
            if (!bootstrapped) Bootstrap();
            if (SP.Red.CoopDeCampana.OrdenEnRed(self, SP.Red.CoopDeCampana.Orden.Subir, default, vehicle)) return;
            NuevaOrden();
            target = null;
            hasOrder = true;
            orderIsAttack = false;
            mountTarget = vehicle;
            orderQueue.Clear();
            orderDestination = vehicle.transform.position;
            PlanPathTo(orderDestination);
            SetState(AiState.MovingToOrder);
            forceSense = true;
        }

        // "Que me sigan": a diferencia de IssueMoveOrder, no hay un punto
        // fijo que borrar/reemplazar -- Follow se re-evalua cada Tick
        // contra la posicion ACTUAL de leader. Pisa cualquier orden previa
        // (mueve, ataca, montar) igual que las demas Issue*.
        // Pedido explicito: "seguirme: omiten contra quien esten luchando y te siguen durante 2 segundos si o si, y luego se
        // dispersan si ven enemigos". forzarSegundos > 0: durante ese lapso el soldado NO reacciona al combate (ni sensa, ni
        // devuelve fuego, ni se engancha por un disparo); pasado el lapso la IA vuelve a su comportamiento normal y, si ve
        // enemigos, pelea (y retoma el seguimiento al terminar, como siempre).
        float seguirForzadoHasta;
        public bool SiguiendoForzado => State == AiState.Follow && Time.time < seguirForzadoHasta;

        public void IssueFollowOrder(Soldier leader, Vector3 formationOffsetLocal = default, float forzarSegundos = 0f)
        {
            if (leader == null || leader == self) return;
            if (!bootstrapped) Bootstrap();
            if (SP.Red.CoopDeCampana.OrdenEnRed(self, SP.Red.CoopDeCampana.Orden.Seguir, default, leader, formationOffsetLocal, forzarSegundos)) return;
            NuevaOrden();
            seguirForzadoHasta = forzarSegundos > 0f ? Time.time + forzarSegundos : 0f;
            if (forzarSegundos > 0f && self != null && self.Motor != null) self.Motor.SetCrouching(false);
            target = null;
            hasOrder = true;
            orderIsAttack = false;
            mountTarget = null;
            orderQueue.Clear();
            ClearPath();
            followTarget = leader;
            followOffsetLocal = formationOffsetLocal;
            SetState(AiState.Follow);
            forceSense = true;
        }

        public void IssueAttackOrder(Soldier enemy)
        {
            if (!bootstrapped) Bootstrap();
            if (SP.Red.CoopDeCampana.OrdenEnRed(self, SP.Red.CoopDeCampana.Orden.Atacar, default, enemy)) return;
            NuevaOrden();
            target = enemy;
            hasOrder = true;
            orderIsAttack = true;
            mountTarget = null;
            orderQueue.Clear();
            orderDestination = self.transform.position;
            ClearPath();
            SetState(AiState.MovingToAttackOrder);
        }

        // Una orden dada por error no se podia deshacer: el soldado
        // caminaba hasta el destino equivocado y habia que esperar a que
        // llegara para recien ahi poder redirigirlo. No cancela Chase ni
        // Attack (esos son reacciones al combate, no una orden que el
        // jugador pueda simplemente retirar) ni al vehiculo objetivo de un
        // Mount ya en curso a mitad de camino, que se maneja aparte.
        public void CancelOrder()
        {
            if (!bootstrapped) Bootstrap();
            if (SP.Red.CoopDeCampana.OrdenEnRed(self, SP.Red.CoopDeCampana.Orden.Cancelar)) return;
            NuevaOrden();
            hasOrder = false;
            orderIsAttack = false;
            mountTarget = null;
            followTarget = null;
            followOffsetLocal = Vector3.zero;
            attackMoveDestination = null;
            orderQueue.Clear();
            ClearPath();
            SoltarCobertura();
            target = null;
            SetState(AiState.Patrol);
            forceSense = true;
        }

        // Los aliados libres corren cuando el jugador corre ([Shift]) y ellos van hacia una
        // orden, siguen al lider o se retiran. En combate o quietos caminan normal.
        public const float DistanciaParaAlcanzarAlLider = 14f;
        void ActualizarCarrera()
        {
            bool propio = SP.Combat.Bandos.ComoPropio(self.Team);
            bool correr = self.Team == SP.Combat.TeamId.Player && AjustesDeEscuadra.Correr && !IsPossessedByPlayer
                && (State == AiState.MovingToOrder || State == AiState.Follow);
            // Bug #283 ("mis aliados se traban al seguirme"): con la misma velocidad que el jugador un aliado que se queda atras (tras un combate,
            // un atasco) nunca lo alcanza y quedaba a 45-80 m con regresos forzados repetidos. Si sigue al lider y esta lejos, corre hasta alcanzarlo.
            if (!correr && propio && !IsPossessedByPlayer && State == AiState.Follow && followTarget != null)
            {
                var haciaLider = followTarget.transform.position - self.transform.position; haciaLider.y = 0f;
                if (haciaLider.magnitude > DistanciaParaAlcanzarAlLider) correr = true;
            }
            self.Motor.SetRunning(correr);
            self.Motor.SpeedMultiplier = (!correr && State == AiState.Follow && propio) ? 1.15f : 1f;
        }

        public bool Anulado;
        [System.NonSerialized] public bool CuerpoDeGoap;   // estado de ejecucion (no va al prefab): Anulado, pero tickeado como cuerpo de su agente GOAP (Ai/Goap/Modos)
        public void Tick(float dt)
        {
            if (!bootstrapped) Bootstrap();
            if (!SP.Red.Sesion.TengoAutoridad) return;   // invitado: la IA corre en el anfitrion
            if (IsPossessedByPlayer || self == null || (Anulado && !CuerpoDeGoap)) return;   // Anulado: lo maneja otro componente (el perro enemigo)
            if (IAPausada) return; // cinematica de apertura en curso: nadie se mueve, sensa ni dispara
            if (MontadoEnVehiculo) return;
            if (!self.gameObject.activeInHierarchy) return;

            SincronizarAgente();
            ActualizarCarrera();

            // BUG REAL: Tick() no tenia ningun case Dead ni ninguna
            // transicion de SALIDA de Dead -- una vez que IsAlive pasaba a
            // false, State quedaba en Dead para siempre y el switch de mas
            // abajo hacia no-op cada tick. RescateAutomatico y
            // PlayerInputDriver.TryRevivir revivien con Health.Initialize
            // (full HP, IsAlive=true) pero jamas tocan AiState: sin esto un
            // aliado revivido quedaba vivo pero catatonico -- no patrullaba,
            // no volvia a su puesto, no reaccionaba a nada -- hasta que el
            // sensado encontraba un enemigo de pura casualidad. Mismo
            // reseteo de estado por-vida que CancelOrder: lo que estuviera
            // persiguiendo/siguiendo/cubriendose ANTES de morir no tiene
            // sentido despues de revivir.
            if (State == AiState.Dead && self.Health.IsAlive)
            {
                target = null;
                hasOrder = false;
                orderIsAttack = false;
                mountTarget = null;
                followTarget = null;
                followOffsetLocal = Vector3.zero;
                attackMoveDestination = null;
                orderQueue.Clear();
                ClearPath();
                SoltarCobertura();
                SetState(AiState.Patrol);
                forceSense = true;
            }

            if (!self.Health.IsAlive)
            {
                SetState(AiState.Dead);
                // Bug #207: un cuerpo cuyo piso desaparecio (la torre se derrumbo debajo) no queda flotando en el aire: se lo apoya donde hay suelo.
                relojDeCadaver += dt;
                if (relojDeCadaver >= 0.5f) { relojDeCadaver = 0f; SP.Core.ApoyoEnElPiso.Apoyar(self.transform); }
                return;
            }

            // Reloj propio de este cerebro (item 224). Cuenta solo los ticks
            // que realmente simula: si esta poseido, inactivo o muerto sale
            // antes y no avanza, asi que el intervalo de sensado se mide en
            // ticks de IA reales y no en frames de reloj de pared.
            tickCount++;

            if (TickPeligro(dt)) return;   // fuego o municion estallando: primero salir

            // Tactica: vigilar la cobertura, seguir al jugador si se aleja,
            // revisar si hay un blanco mejor.
            TickCobertura(dt);
            TickSeguirAlJugador(dt);
            TickAgachadoContagio();
            TickRetarget(dt);
            TickCicloCobertura(dt);
            if (TickGranadas(dt)) return;   // huyendo de una granada viva: este tick no hace nada mas
            if (TickAtaqueAVehiculo(dt)) return;   // sin blanco de carne y hueso: le tira a un vehiculo hostil ocupado cerca

            // BUG REAL: solo se chequeaba IsAlive. Un soldado que sube a un
            // vehiculo sigue vivo pero Vehicle.Mount lo desactiva
            // (gameObject.SetActive(false)) -- sin este chequeo, quien lo
            // tenia de target quedaba trabado persiguiendo/atacando a un
            // objetivo invisible e inalcanzable para siempre, porque el
            // re-sensado esta apagado mientras State es Chase o Attack.
            if (target != null && (!target.Health.IsAlive || !target.gameObject.activeInHierarchy))
                target = null;

            // Tarea 2: Si pierde la línea de tiro durante combate/persecución,
            // cuenta el tiempo continuo sin visión. Al superar el umbral, suelta el objetivo.
            bool enCombateConTarget = State == AiState.Chase || State == AiState.Attack || State == AiState.MovingToAttackOrder;
            if (target != null && enCombateConTarget)
            {
                if (VeFisicamente(target))   // no TieneLineaDeTiro: salir del monte no cuenta como "perdi de vista"
                {
                    segundosSinLineaDeTiro = 0f;
                }
                else
                {
                    segundosSinLineaDeTiro += dt;
                    if (segundosSinLineaDeTiro >= tiempoMaximoSinVisibilidad)
                    {
                        target = null;
                        segundosSinLineaDeTiro = 0f;
                    }
                }
            }
            else
            {
                segundosSinLineaDeTiro = 0f;
            }

            if (target == null && (State == AiState.Chase || State == AiState.Attack || State == AiState.MovingToAttackOrder))
            {
                if (orderIsAttack) { hasOrder = false; orderIsAttack = false; }
                // El objetivo murio/desaparecio a mitad de un attack-move:
                // el destino pedido sigue en pie, se convierte en una
                // orden de movimiento normal en vez de perderse.
                if (attackMoveDestination.HasValue)
                {
                    orderDestination = attackMoveDestination.Value;
                    attackMoveDestination = null;
                    PlanPathTo(orderDestination);
                    hasOrder = true;
                    SetState(AiState.MovingToOrder);
                }
                else if (hasOrder)
                {
                    PlanPathTo(orderDestination);
                    SetState(followTarget != null ? AiState.Follow : AiState.MovingToOrder);
                }
                else if (orderQueue.Count > 0)
                {
                    orderDestination = orderQueue.Dequeue();
                    hasOrder = true;
                    PlanPathTo(orderDestination);
                    SetState(AiState.MovingToOrder);
                }
                else
                {
                    SetState(AiState.Patrol);
                }
            }

            // El sensado puede interrumpir una patrulla u orden de movimiento
            // simple, pero no una orden de ataque ni una de subir a un
            // vehículo ya en curso: esas son deliberadas.
            //
            // BUG REAL reportado jugando: "los aliados no disparan/no
            // reaccionan". Toda la escuadra arranca la mision en Follow
            // (MisionDirector llama IssueFollowOrderForSelection apenas
            // empieza), y Follow estaba en esta lista de estados
            // "protegidos" -- asi el sensado de enemigos se saltaba por
            // completo mientras un aliado te seguia, que es la inmensa
            // mayoria del tiempo de juego. Un aliado siguiendote no eligio
            // eso con la misma deliberacion que una orden de ataque o de
            // subirse a un vehiculo: no tiene sentido que por eso ignore
            // que le estan disparando.
            bool onProtectedOrder = State == AiState.MovingToAttackOrder ||
                State == AiState.MovingToOrder;
            if (State != AiState.Chase && State != AiState.Attack && !onProtectedOrder && !SiguiendoForzado)
            {
                // Misma guarda de sensado de siempre; lo unico que cambia es
                // de donde sale el resultado: la consulta ahora pasa por el
                // cache repartido en el tiempo y por el rango efectivo de la
                // postura (en Libre, visionRange tal cual).
                var sensed = SenseNearestEnemy();
                if (sensed != null)
                {
                    AvisarDeteccion(sensed);
                    target = sensed;
                    if (State != AiState.MovingToOrder) hasOrder = false;
                    SetState(AiState.Chase);
                }
            }

            // Bug #042: guardia atrincherado (Operacion.Atrincherar) -- mientras espera sin blanco, agachado detras de su cobertura.
            if (Atrincherado && target == null && (State == AiState.Patrol || State == AiState.Idle) && self.Motor != null && !self.Motor.IsCrouching)
                self.Motor.SetCrouching(true);

            TickOido(dt);

            // Conducta GOAP opcional (ver AiBrain.Goap.cs).
            if (TickConducta(dt)) { TickSeparacion(dt); return; }

            // WP4 (#087): el aliado herido en combate se repliega (cobertura / medico) disparando; mientras lo hace no persigue ni ataca.
            if (TickHerido(dt)) { TickSeparacion(dt); return; }

            switch (State)
            {
                case AiState.Patrol:
                    // BUG REAL: el civil (Pasivo=true, "no reacciona a nada,
                    // solo sigue ordenes") arranca en este mismo estado por
                    // default (AiState.Patrol es el valor inicial de State
                    // para cualquier AiBrain) y este caso jamas miraba
                    // Pasivo -- deambulaba solo por sus puntos de patrulla
                    // apenas se revelaba, antes de que el jugador se
                    // acercara. Pasivo ya bloquea la reaccion a combate;
                    // ahora tambien bloquea esta patrulla "de fabrica" para
                    // que un Pasivo se quede quieto hasta recibir una orden
                    // explicita (ver MisionDirector.SeguirAlJugador).
                    int patrolCount = PatrolCount;
                    if (Pasivo)
                    {
                        // El NavMeshAgent sigue caminando solo hacia un
                        // destino que haya quedado seteado de ANTES de que
                        // Pasivo se pusiera en true (por ejemplo, el primer
                        // Tick de este mismo frame en Configure(), un
                        // instante antes de que MisionDirector.SpawnCivilOculto
                        // le ponga Pasivo=true) -- Unity no necesita que se
                        // lo llame de nuevo cada frame para seguir moviendose.
                        // Sin este ClearPath() el civil terminaba caminando
                        // solo unos metros aunque este caso ya no volviera a
                        // llamar a AvanzarConRodeo.
                        ClearPath();
                        break;
                    }
                    if (Investigar(dt)) break;
                    if (patrolCount > 0 && !enCobertura)
                    {
                        if (AvanzarConRodeo(PatrolPointAt(patrolIndex), 1f, dt, ref destinoPatrulla, ref tienePatrulla, ref relojDePatrulla))
                            patrolIndex = (patrolIndex + 1) % patrolCount;
                    }
                    break;

                case AiState.Idle:
                    Investigar(dt);
                    break;

                case AiState.MovingToOrder:
                    if (mountTarget != null && (mountTarget.gameObject == null || mountTarget.IsDestroyed))
                    {
                        hasOrder = false;
                        mountTarget = null;
                        SetState(AiState.Patrol);
                        break;
                    }

                    // Apuntar al PIVOTE del vehiculo (adentro del chasis)
                    // solo funcionaba porque el chasis era atravesable para
                    // el movimiento. Ahora que NavService.BlocksMovement
                    // trata al vehiculo como pared solida (el soldado ya no
                    // lo atraviesa caminando), el destino real de la
                    // caminata es el punto abordable mas cercano DEL LADO
                    // DE AFUERA del casco (Vehicle.ClosestBoardingPoint) --
                    // si no, el soldado quedaria empujado contra el casco
                    // sin poder acercarse lo suficiente al pivote como para
                    // disparar arriveThreshold.
                    Vector3 moveTarget = mountTarget != null ? mountTarget.ClosestBoardingPoint(self.transform.position) : orderDestination;
                    float umbralLlegada = mountTarget != null ? Mathf.Max(arriveThreshold, 1.0f) : arriveThreshold;
                    if (AdvanceTo(moveTarget, umbralLlegada, dt))
                    {
                        if (mountTarget != null)
                        {
                            hasOrder = false;
                            bool subio = mountTarget.Mount(self);
                            mountTarget = null;
                            if (subio) return; // el GameObject quedó inactivo: no tocar más estado.

                            // BUG REAL: Mount() devuelve false si el vehiculo se
                            // lleno mientras caminaba (o se destruyo), y aca se
                            // hacia "return" igual: el soldado quedaba en
                            // MovingToOrder sin orden, empujando el casco. Ahora
                            // suelta la orden y vuelve a lo suyo.
                            GameLog.Line($"{self.DisplayName} no pudo subir: el vehiculo esta lleno");
                            ClearPath();
                            SetState(AiState.Patrol);
                            forceSense = true;
                            break;
                        }

                        // Orden de cobertura cumplida: se agacha y se queda.
                        if (coberturaPorOrden && yendoACobertura && orderQueue.Count == 0)
                        {
                            EntrarEnCobertura();
                            break;
                        }

                        if (orderQueue.Count > 0)
                        {
                            orderDestination = orderQueue.Dequeue();
                            PlanPathTo(orderDestination);
                            break;
                        }

                        EventBus.Instance.Publish(new OrderCompletedEvent(self.Id));
                        hasOrder = false;
                        mantienePosicion = SP.Combat.Bandos.ComoPropio(self.Team) && !orderIsAttack;   // ver TickSeguirAlJugador: el punto ordenado se respeta
                        SetState(AiState.Patrol);
                    }
                    break;

                case AiState.Follow:
                    // El lider murio, se desactivo (subio a un vehiculo) o
                    // se cancelo por otro lado: no hay a quien seguir, se
                    // suelta la orden en vez de quedarse persiguiendo un
                    // punto viejo para siempre.
                    if (followTarget == null || !followTarget.Health.IsAlive || !followTarget.gameObject.activeInHierarchy)
                    {
                        hasOrder = false;
                        followTarget = null;
                        SetState(AiState.Patrol);
                        break;
                    }
                    // A diferencia de MovingToOrder, el destino se
                    // recalcula CADA tick contra la posicion actual del
                    // lider: por eso Follow nunca "llega" y termina solo,
                    // solo se corta si lo cancelan o el combate lo saca.
                    //
                    // BUG REAL: sin ranura, TODOS los aliados de una orden
                    // de seguir en grupo apuntaban al mismo punto (el
                    // lider) con el mismo followStopDistance -- llegaban
                    // al mismo circulo alrededor de el y quedaban parados
                    // unos encima de otros. Con una ranura asignada
                    // (OrderService.IssueFollowOrderForSelection reparte
                    // una por soldado, en formacion) cada uno persigue un
                    // punto DISTINTO relativo al lider, expresado en su
                    // espacio local para que rote con el.
                    bool tieneRanura = followOffsetLocal.sqrMagnitude > 0.0001f;
                    Vector3 puntoASeguir = followTarget.transform.position;
                    if (tieneRanura)
                    {
                        puntoASeguir += followTarget.transform.TransformDirection(followOffsetLocal);
                        if (SP.Core.NavService.IsReady && SP.Core.NavService.Graph.IsBlockedAt(puntoASeguir))
                        {
                            puntoASeguir = followTarget.transform.position + followTarget.transform.TransformDirection(new Vector3(0f, 0f, followOffsetLocal.z));
                        }
                    }
                    float umbralSeguimiento = UmbralDeSeguimientoForzado > 0f ? UmbralDeSeguimientoForzado
                        : tieneRanura ? Mathf.Max(arriveThreshold, 0.5f) : followStopDistance * FactorDeCercaniaAlSeguir;
                    SeguirHasta(puntoASeguir, umbralSeguimiento, dt);
                    break;

                case AiState.Chase:
                case AiState.MovingToAttackOrder:
                    // Si el sensado interrumpio un Follow (ver mas arriba), al
                    // perder el objetivo se vuelve a seguir al lider en vez de
                    // quedar patrullando solo -- lo mismo que ya hacia el
                    // arranque de Tick con followTarget != null mas arriba.
                    if (target == null) { SetState(followTarget != null ? AiState.Follow : AiState.Patrol); break; }
                    float d = Vector3.Distance(self.transform.position, target.transform.position);

                    // Enemigo dentro de un arbusto o del bosque: primero sale al claro (solo pelea afuera).
                    // (Solo si lo ve de verdad: si hay una pared en medio, el rodeo de abajo puede cruzar un matorral.)
                    if (VeFisicamente(target) && SalirDeLaVegetacion(dt)) break;

                    // La linea de tiro se pregunta ACA, no solo al gatillar.
                    // Sin esta mitad, el gate de disparo hacia oscilar el
                    // estado: Chase veia al enemigo en rango y pasaba a
                    // Attack, Attack no tenia linea y volvia a Chase, y asi
                    // en cada tick. MEDIDO: 300 cambios de estado en 300
                    // ticks, o sea sesenta AiStateChangedEvent por segundo
                    // por soldado, cada uno repintando el indicador de
                    // estado de la escuadra.
                    //
                    // Preguntando aca el estado queda quieto: sin linea se
                    // sigue en Chase (acercandose o buscando el angulo), y
                    // recien se entra en Attack cuando de verdad se puede
                    // disparar.
                    if (d <= EffectiveAttackRange && TieneLineaDeTiro(target)) SetState(AiState.Attack);
                    // Attack-move con el objetivo todavia fuera de rango:
                    // camina hacia el punto pedido (no hacia el enemigo) --
                    // en cuanto entra en rango, el caso de arriba lo manda
                    // a Attack igual, este destino ya no importa mas ahi.
                    else if (attackMoveDestination.HasValue)
                    {
                        if (AdvanceTo(attackMoveDestination.Value, arriveThreshold, dt))
                            attackMoveDestination = null;
                    }
                    // En Libre StanceAllowsPursuit devuelve true de entrada,
                    // asi que este else-if ejecuta el MISMO MoveTowards de
                    // antes y la rama de abajo es inalcanzable.
                    else if (StanceAllowsPursuit(target.transform.position))
                    {
                        // Del plan del usuario: "Si hay un obstaculo entre
                        // enemigo y aliado. Ninguno de los 2 se asoma para
                        // disparar. Si hay obstaculo no deben disparar deben
                        // seguir acercandose hasta disparar".
                        //
                        // Pasaba por dos motivos a la vez, y hacia falta
                        // arreglar los dos:
                        //
                        //   1. Se caminaba en LINEA RECTA al enemigo
                        //      (Motor.MoveTowards), sin usar el A* que este
                        //      mismo componente ya usa para las ordenes de
                        //      movimiento. Contra el Muro eso es empujar
                        //      contra la pared para siempre.
                        //
                        //   2. Se frenaba al 85% del alcance de tiro. Con un
                        //      obstaculo en medio, "en rango" no quiere decir
                        //      "puedo disparar": el soldado llegaba a esa
                        //      distancia, se paraba, y ahi se quedaba.
                        //
                        // Medido con el Muro justo en medio, tras 15
                        // segundos y en las tres separaciones probadas
                        // (6, 10 y 16 m): CERO de daño hecho, y el soldado
                        // clavado a 5,1 / 6,5 / 9,5 m.
                        //
                        // Sin linea de tiro se rodea por la ruta y se sigue
                        // acercando hasta tenerla. Con linea, el
                        // acercamiento de siempre.
                        if (TieneLineaDeTiro(target))
                        {
                            chaseSinLineaT = 0f;
                            // WP4 (#074/#081): "todos deben buscar cobertura para disparar". Antes de avanzar a cielo abierto se busca una
                            // cobertura a mano desde la que se pueda tirar y que no aleje del blanco (el herido si puede alejarse).
                            if (BuscaCoberturaSolo && CubrirseDe(target, dt, RadioDeCoberturaAMano, Herido ? float.MaxValue : d + MargenParaCubrirse - 1f, 0.9f)) break;
                            // Con linea de tiro, el acercamiento de siempre. WP4 (#086): cada soldado se acerca por SU rumbo (abanico de
                            // +-30 grados segun su Id) y no todos al mismo punto.
                            Vector3 puntoDeAtaque = PuntoDeAtaque(target);
                            if (!EnemigoNoEntraAlMonte(puntoDeAtaque, dt))
                                self.Motor.MoveTowards(puntoDeAtaque, 0.4f, dt);
                        }
                        else
                        {
                            // Sin linea de tiro hay que RODEAR. Caminar
                            // derecho contra el obstaculo no sirve: el
                            // empuje es perpendicular a la cara y la
                            // proyeccion del deslizamiento da cero, asi que
                            // el soldado se queda pegado a la pared para
                            // siempre. Medido, empujando derecho: llegaba a
                            // 1,5 m del muro y ahi se quedaba, 0 de daño en
                            // 15 segundos.
                            // F3: primero se busca una cobertura desde la
                            // que SI se pueda disparar. Solo si no hay
                            // ninguna a mano se cae al rodeo de siempre,
                            // que es lo que arreglo el caso del Muro.
                            if (VigilarInalcanzable(d, dt)) break;   // el blanco esta del otro lado de algo que no se puede cruzar: se lo suelta
                            if (!CubrirseDe(target, dt, RadioDeBusquedaDeCobertura, Herido ? float.MaxValue : d + MargenParaCubrirse))   // WP4 (#081): sin alejarse
                                RodearHasta(target.transform.position, dt);
                        }
                    }
                    else HoldStancePosition(dt);
                    break;

                case AiState.Attack:
                    // Un objetivo vivo pero INACTIVO (oculto: montado en un vehiculo o reserva apagada) no se puede atacar: antes el aliado
                    // quedaba clavado en Attack mirando a la nada, sin seguir al lider (bug "aliados que no avanzan").
                    if (target == null || !target.Health.IsAlive || !target.gameObject.activeInHierarchy) { SetState(followTarget != null ? AiState.Follow : AiState.Patrol); break; }
                    float dd = Vector3.Distance(self.transform.position, target.transform.position);
                    if (dd > EffectiveAttackRange * HisteresisDeAlcance) { SetState(hasOrder ? AiState.MovingToAttackOrder : AiState.Chase); break; }

                    // Enemigo: busca una cobertura desde la que seguir
                    // disparando (ver AiBrain.Tactica). Corriendo hacia ella no
                    // dispara este tick.
                    if (TickCoberturaTactica(dt)) break;
                    // Sin cobertura, un crater cercano sirve de parapeto (cuerpo a tierra adentro).
                    if (!enCobertura && BuscaCoberturaSolo && TickCrater(dt)) break;

                    // Pedido explicito ("se agachan y disparan?"): mismo
                    // SetCrouching de G2 que ya usa el jugador con Ctrl --
                    // WeaponHolder.MultiplicadorPostura ya lee
                    // owner.Motor.IsCrouching sin importar si el dueño es
                    // el jugador o la IA, solo que del lado de la IA nadie
                    // lo llamaba nunca. Agachado TODO el tiempo que dura
                    // Attack, haya cobertura cerca o no: presentar menos
                    // blanco mientras se dispara vale hasta a cielo abierto.
                    if (enCobertura && subStateCobertura == CoverSubState.Peeking && !esCoberturaDeBorde)
                        self.Motor.SetCrouching(false);
                    else if (enCobertura)
                        self.Motor.SetCrouching(true);
                    else
                        self.Motor.SetCrouching(EnCrater || AgachadoTactico(dt) || PuedeDispararAgachado(dt));   // WP4 (#080): a cielo abierto agachado solo si desde agachado se ve al blanco; #227: ademas al recargar y al azar entre rafagas

                    self.Motor.LookTowards(target.transform.position, dt);
                    self.Weapon.Tick(dt);
                    // BUG REAL: antes se disparaba en el MISMO tick en que se
                    // entraba en Attack, sin importar hacia donde mirara
                    // todavia el cuerpo -- LookTowards gira gradual
                    // (turnSpeedDegPerSec), pero TryFire calcula su propia
                    // direccion al target de forma independiente, asi que el
                    // proyectil salia perfecto mientras el arma en pantalla
                    // seguia apuntando para otro lado. Se veia como "dispara
                    // para cualquier lado", sobre todo al arrancar la
                    // partida: varios aliados sensan un enemigo ya dentro de
                    // rango en el mismo tick (Patrol/Idle -> Attack directo,
                    // sin haber girado nunca hacia el). Mismo gate que ya
                    // usa TurretAI (IsAimedAt) antes de su propio TryFire.
                    Vector3 flatDir = target.transform.position - self.transform.position;
                    flatDir.y = 0f;
                    float aimAngleDeg = flatDir.sqrMagnitude < 0.0001f ? 0f : Vector3.Angle(self.transform.forward, flatDir);
                    bool aimedAtTarget = flatDir.sqrMagnitude < 0.0001f || aimAngleDeg <= aimToleranceDeg;

                    // Sin linea de tiro no se gatilla: se vuelve a Chase para
                    // buscar el angulo. Quedarse quieto disparandole a la
                    // pared es lo que hacia antes.
                    // WP4 (#080): histeresis. Un parpadeo de la linea de tiro (el blanco cruza un arbol, se asoma el borde de una barricada)
                    // ya no saca al soldado de Attack: recien pasados 0,6 s seguidos sin linea vuelve a Chase.
                    bool hayLinea = TieneLineaDeTiro(target);
                    if (!hayLinea)
                    {
                        sinLineaEnAttack += dt;
                        if (sinLineaEnAttack >= HisteresisSinLineaSegundos)
                        {
                            SetState(hasOrder ? AiState.MovingToAttackOrder : AiState.Chase);
                            break;
                        }
                    }
                    else sinLineaEnAttack = 0f;
                    // En Libre StanceAllowsFire es true y el TryFire es el
                    // mismo de siempre. AltoElFuego encara y sigue al
                    // enemigo con la mira, pero no aprieta el gatillo.
                    if (hayLinea && StanceAllowsFire && aimedAtTarget && (!enCobertura || subStateCobertura != CoverSubState.Hidden))
                    {
                        // BUG REAL, mismo que ya se encontro y arreglo del
                        // lado del jugador (ver PlayerBrain.Fire): el
                        // proyectil nace en la boca del arma (WeaponHolder.
                        // TryFire usa Muzzle.position para el spawn), pero
                        // ANTES la direccion se calculaba desde el CENTRO
                        // DEL CUERPO -- dos origenes distintos para el mismo
                        // disparo. Con el canio a varias decenas de cm de
                        // altura/costado respecto del pivote del soldado, la
                        // trazadora salia de la boca del arma pero volaba en
                        // paralelo a esa direccion, no realmente hacia
                        // adelante del cañon: se veia "torcida" cada vez que
                        // disparaba un aliado o un enemigo, que es la
                        // inmensa mayoria de los tiros que el jugador ve en
                        // pantalla. Ahora la direccion sale de la MISMA boca
                        // del arma que usa el spawn.
                        var muzzle = self.Weapon.Muzzle;
                        Vector3 origenDisparo = muzzle != null ? muzzle.position : self.transform.position;
                        Vector3 direccionDisparo = target.transform.position - origenDisparo;
                        if (direccionDisparo.sqrMagnitude < 0.0001f) direccionDisparo = self.transform.forward;
                        DispararConRafagas(direccionDisparo.normalized, dt);
                    }

                    // Attack-move: se traslada hacia el destino pedido SIN
                    // reorientar el cuerpo (Motor.Move, no MoveTowards) --
                    // LookTowards ya giro el torso hacia el target unas
                    // lineas arriba, y girarlo de nuevo hacia el destino
                    // aca rompería el angulo de apuntado que el gate de
                    // arriba acaba de validar.
                    if (attackMoveDestination.HasValue)
                    {
                        if (AdvanceTo(attackMoveDestination.Value, arriveThreshold, dt, false))
                            attackMoveDestination = null;
                    }
                    break;
            }

            // WP4 (#086): ningun soldado se queda encima de otro del mismo bando.
            TickSeparacion(dt);
        }


        // ------------------------------------------------------------------
        // Gizmos de depuracion: radios de deteccion/ataque y hacia donde
        // apunta o va cada unidad, aliada o enemiga. Pedido explicito:
        // "solo visibles en escena, NO en gameplay". OnDrawGizmos es
        // exactamente eso por definicion de Unity -- se dibuja en la vista
        // Scene del editor (con Gizmos activado) y NUNCA en Game view, ni
        // en un build final, sin necesidad de ningun #if ni chequeo de
        // Application.isPlaying: Unity ni siquiera llama a este metodo
        // fuera del editor. No usa Debug.DrawLine (eso SI queda dibujado
        // sobre Game view mientras Gizmos este activado ahi) ni ningun
        // LineRenderer/mesh real (eso SI seria visible en gameplay/build).
        // ------------------------------------------------------------------
        void OnDrawGizmosSelected()
        {
            if (self == null) self = GetComponent<Soldier>();
            if (self == null) return;

            bool esAliado = self.Team == SP.Combat.TeamId.Player;
            Color colorDeteccion = esAliado ? new Color(0.3f, 0.7f, 1f, 0.6f) : new Color(1f, 0.55f, 0.15f, 0.6f);
            Color colorAtaque = new Color(1f, 0.15f, 0.15f, 0.7f);

            Vector3 pos = transform.position;

            Gizmos.color = colorDeteccion;
            DibujarCirculo(pos, EffectiveVisionRange, colorDeteccion);

            Gizmos.color = colorAtaque;
            DibujarCirculo(pos, EffectiveAttackRange, colorAtaque);

            // Linea hacia el objetivo trabado (a donde "apunta"/pelea).
            if (target != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(pos + Vector3.up * 1.5f, target.transform.position + Vector3.up * 1.5f);
            }

            // Linea hacia adonde va caminando (orden de movimiento o
            // abordaje de vehiculo en curso).
            if (hasOrder && State == AiState.MovingToOrder)
            {
                Vector3 destino = mountTarget != null ? mountTarget.ClosestBoardingPoint(pos) : orderDestination;
                Gizmos.color = Color.green;
                Gizmos.DrawLine(pos + Vector3.up * 0.1f, destino + Vector3.up * 0.1f);
                Gizmos.DrawWireSphere(destino, 0.3f);
            }
        }

        // Circulo PLANO (en XZ) de radio dado, aproximado con segmentos --
        // Gizmos.DrawWireSphere dibuja una esfera completa (3 anillos), que
        // en una vista de arriba se lee peor que un solo anillo en el
        // plano del piso.
        static void DibujarCirculo(Vector3 centro, float radio, Color color)
        {
            if (radio <= 0f) return;
            Gizmos.color = color;
            const int segmentos = 32;
            Vector3 anterior = centro + new Vector3(radio, 0f, 0f);
            for (int i = 1; i <= segmentos; i++)
            {
                float ang = (i / (float)segmentos) * Mathf.PI * 2f;
                Vector3 actual = centro + new Vector3(Mathf.Cos(ang) * radio, 0f, Mathf.Sin(ang) * radio);
                Gizmos.DrawLine(anterior, actual);
                anterior = actual;
            }
        }
    }
}
