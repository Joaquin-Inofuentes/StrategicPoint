using UnityEngine;
using SP.Core;
using SP.Combat;
using SP.Ai;

namespace SP.Actors
{
    // Reúne las piezas del GameObject y las expone. No decide nada por sí mismo.
    // Se auto-inicializa en Awake a partir de sus propios campos serializados,
    // para que funcione igual recién construido en el editor o recargado
    // desde una escena guardada (Play mode hace un domain reload).
    public class Soldier : MonoBehaviour
    {
        [SerializeField] string displayName;
        [SerializeField] TeamId team;
        [SerializeField] RoleType role;
        [SerializeField] int maxHealth = 100;

        static int nextId = 1;

        // Solo para tests/reinicios de escena en Edit mode, donde no hay
        // domain reload entre corridas: sin esto, correr la suite dos
        // veces en la misma sesion de Editor da Id's que no arrancan en 1,
        // rompiendo cualquier comparacion "antes/despues" entre corridas
        // (ej. RunEquivalenceCheck) o cualquier aserción que asuma IDs bajos.
        public static void ResetIdCounterForTests() => nextId = 1;

        // Item 59: tiempo simulado que el WorldSimulationDriver le debe a este soldado por los frames que salteo por LOD.
        [System.NonSerialized] public float DtLodPendiente;

        // Bug #419 ("los enemigos deberian ignorar a los milicianos mientras estan encarcelados"): un prisionero de las celdas de la mansion
        // no es un blanco. La grilla espacial no lo indexa (asi ni la IA, ni las torretas, ni el resto de las busquedas lo ven) y los barridos
        // directos (francotirador, helicoptero) lo saltean. Lo prende PonerPrisioneros y lo apaga LiberarMilicianos.
        [System.NonSerialized] public bool Encarcelado;

        // Guardado en la reserva de soldados: apagado y fuera del juego; los barridos de la escena lo saltean.
        [System.NonSerialized] public bool EnReserva;

        // Apagado por un rato (en la reserva o arriba de un vehiculo): sus vistas dejan puestas las suscripciones.
        public bool ConservaSuscripciones => EnReserva || (aiBrain != null && aiBrain.MontadoEnVehiculo);

        // La clase con la que se lo recluto (CatalogoDeTropa). Sin definir: escenas viejas y especiales, que se visten por rol o por nombre.
        [System.NonSerialized] public SP.Tropa.ClaseDeTropa Clase;

        // Caido: segundos que le quedan para que lo levanten (-1 = sin reloj) y lo que falta para que el reloj
        // siga despues del ultimo auxilio. Los lleva CaidasDeTropa.
        [System.NonSerialized] public float RestoDeCaida = -1f;
        [System.NonSerialized] public float Auxilio;
        // Herido que puso la mision o el tutorial para que lo vayan a buscar: no se desangra hasta que lo levanten. Si vuelve a caer, es uno mas.
        [System.NonSerialized] public bool Estabilizado;

        bool bootstrapped;

        int id;
        // BUG REAL: a diferencia de Health/Motor/Weapon/Brain (todas se
        // auto-bootstrapean en el getter), Id era un auto-property que
        // devolvia 0 si se leia antes de que Awake/Bootstrap corriera --
        // exactamente el mismo riesgo que ya documenta el comentario de
        // arriba ("se leen desde muchos lugares... sin pasar por Awake
        // primero"). WeaponHolder.EquipWeapon/TryFire/TryMelee leen
        // owner.Id para publicar eventos o atribuir daño: sin este mismo
        // patron podian mandar id=0 en silencio en vez del id real.
        public int Id { get { if (!bootstrapped) Bootstrap(); return id; } }
        public string DisplayName => displayName;
        public TeamId Team => team;
        public RoleType Role => role;
        // Nombre de la clase para mostrar (ASALTO, FLANQUEADOR, MEDICO...).
        public string ClassName => SoldierClasses.NombreDe(this);
        // Titulo en vez de mayusculas: entra en la fila angosta del roster.
        public string ClassNameTitulo { get { var n = ClassName; return n.Length > 1 ? n[0] + n.Substring(1).ToLowerInvariant() : n; } }
        public void SetRole(RoleType r) => role = r;

        Health health;
        SoldierMotor motor;
        WeaponHolder weapon;
        // WorldSimulationDriver hacia GetComponent<AiBrain>() por soldado
        // en cada frame de Update -- con cincuenta soldados son tres mil
        // llamadas por segundo a una operacion que siempre devuelve lo
        // mismo. Mismo patron que Health/Motor/Weapon: se cachea una sola
        // vez en Bootstrap.
        AiBrain aiBrain;

        // Estas propiedades se leen desde muchos lugares (PlayerBrain,
        // tests, IA) sin pasar por Awake primero cuando el objeto se creó
        // por script de editor fuera de Play mode, así que cada una se
        // asegura de haber corrido Bootstrap antes de responder.
        public Health Health { get { if (!bootstrapped) Bootstrap(); return health; } }
        public SoldierMotor Motor { get { if (!bootstrapped) Bootstrap(); return motor; } }
        public WeaponHolder Weapon { get { if (!bootstrapped) Bootstrap(); return weapon; } }
        public AiBrain Brain { get { if (!bootstrapped) Bootstrap(); return aiBrain; } }

        public Transform EyeAnchor;

        Renderer[] bodyRenderers;

        // Oculta la propia malla en primera persona: la cámara vive a
        // ~0.5m del centro del cuerpo (EyeAnchor), muy dentro del near
        // clip plane, así que sin esto se ve un triángulo gigante
        // recortado tapando la pantalla apenas alguien se posee a sí
        // mismo. No toca colliders ni el GameObject: solo el renderizado.
        public void SetBodyVisible(bool visible)
        {
            if (bodyRenderers == null) bodyRenderers = GetComponentsInChildren<Renderer>(true);
            var pivote = PivoteDelArma();
            foreach (var r in bodyRenderers) if (r != null) r.enabled = visible && r.transform != pivote;
        }

        // El cubo "WeaponVisual" es solo el pivote del arma y nunca se dibuja (WeaponHolder lo apaga). Prenderlo con el resto del
        // cuerpo lo dejaba a centimetros del ojo al apuntar: una barra enorme de color junto al arma.
        Transform PivoteDelArma()
        {
            var wh = GetComponent<SP.Combat.WeaponHolder>();
            Transform arma = wh != null && wh.WeaponVisualRenderer != null ? wh.WeaponVisualRenderer.transform : null;
            return arma != null ? arma : transform.Find("WeaponVisual");
        }

        // Primera persona apuntando: se oculta el cuerpo (la camara esta en la cabeza) pero
        // el arma de la mano ("WeaponVisual") sigue a la vista, como el arma del jugador.
        public void SetBodyVisible(bool visible, bool conservarArma)
        {
            if (!conservarArma) { SetBodyVisible(visible); return; }
            if (bodyRenderers == null) bodyRenderers = GetComponentsInChildren<Renderer>(true);
            var arma = PivoteDelArma();
            foreach (var r in bodyRenderers)
            {
                if (r == null) continue;
                if (r.transform == arma) { r.enabled = false; continue; }
                bool esArma = arma != null && r.transform.IsChildOf(arma);
                r.enabled = esArma || visible;
            }
        }

        // Fija identidad y equipo. Se llama una vez al construir la escena.
        //
        // BUG CRITICO CORREGIDO: Awake() ya corre Bootstrap() (que a su vez
        // llama Health.Initialize(Id, maxHealth)) en el mismo instante en que
        // Unity instancia el prefab -- ANTES de que este metodo tenga chance
        // de correr. El "max" que se pasa aca antes se guardaba en el campo
        // maxHealth pero jamas volvia a llegar a Health, que ya habia quedado
        // inicializado con el default del prefab (100). Un enemigo "creado con
        // 180 de vida" en realidad nacia con 100, sin ningun error ni log.
        // Ahora, si el bootstrap ya corrio, se vuelve a sincronizar Health con
        // el valor real pedido.
        public void Configure(string name, TeamId t, RoleType r, int max)
        {
            displayName = name;
            team = t;
            role = r;
            maxHealth = max;

            if (bootstrapped && health != null)
                health.Initialize(Id, maxHealth);
        }

        void Awake() => Bootstrap();

        public void Bootstrap()
        {
            if (bootstrapped) return;
            bootstrapped = true;

            id = nextId++;
            health = GetComponent<Health>();
            motor = GetComponent<SoldierMotor>();
            weapon = GetComponent<WeaponHolder>();
            aiBrain = GetComponent<AiBrain>();

            if (health == null)
            {
                Debug.LogError($"Soldier '{name}' no tiene un componente Health adjunto: no se puede inicializar.", this);
                return; // deja bootstrapped=true para no reintentar en bucle, pero sin tocar un health nulo
            }

            health.Initialize(Id, maxHealth);
            ActorRegistry.Register(this);

            // En juego, todo soldado se viste segun su clase (los enemigos
            // instanciados por script tambien, sin tener que cablearlo).
            // El que presta solo el blanco (un infectado, ver FabricaDeSoldados.Anfitrion) no tiene cuerpo que vestir.
            if (Application.isPlaying && motor != null && GetComponent<SoldierLook>() == null) gameObject.AddComponent<SoldierLook>();
        }

        void OnDestroy() => ActorRegistry.Unregister(this);
    }
}
