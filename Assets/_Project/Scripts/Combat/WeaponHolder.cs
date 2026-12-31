using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Actors;

namespace SP.Combat
{
    // Un solo evento para "este soldado tiene otra arma puesta", sin
    // importar el camino (recogida del piso, ciclado 1/2/3, IA). Antes solo
    // existia WeaponPickedUpEvent (especifico de WeaponPickup), asi que
    // cualquier UI que quisiera enterarse de un cambio de arma via evento
    // se perdia los cambios que no vinieran de recoger algo del piso -- ver
    // RosterRowView, que necesita el arma actual de CUALQUIER soldado.
    public readonly struct WeaponChangedEvent
    {
        public readonly int SoldierId;
        public readonly WeaponKind Kind;
        public WeaponChangedEvent(int soldierId, WeaponKind kind)
        {
            SoldierId = soldierId;
            Kind = kind;
        }
    }

    // Arma en mano de un soldado: pide proyectiles al pool, nunca instancia.
    // Lee dueño y equipo de su propio Soldier — nunca los cachea por su cuenta,
    // así sobrevive a un domain reload sin que nadie tenga que recablearlo.
    public class WeaponHolder : MonoBehaviour, IWeapon
    {
        // El material compartido de cada color de arma se crea con el nivel: el primero de cada color pedia unos 13 KB en plena partida
        // (un refuerzo con un arma que todavia no habia salido).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void PrecalentarColores()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargarEscena;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargarEscena;
            AlCargarEscena(default, default);
        }

        static void AlCargarEscena(UnityEngine.SceneManagement.Scene escena, UnityEngine.SceneManagement.LoadSceneMode modo)
        {
            foreach (WeaponKind k in System.Enum.GetValues(typeof(WeaponKind))) SP.Presentation.SafeMaterial.Compartido(WeaponCatalog.Get(k).Color);
        }

        [SerializeField] float fireCooldown = 0.35f;
        [SerializeField] int damage = 34;
        [SerializeField] ProjectilePool pool;

        public Transform Muzzle;

        // Cubo chico pegado a la mano/arma del soldado: se ve tanto en FPS
        // (el jugador lo ve colgando adelante suyo) como en RTS (parte del
        // cuerpo), y se tiñe del color del arma equipada — así se nota a
        // simple vista con qué arma anda cada uno, sin abrir ningún menú.
        public Renderer WeaponVisualRenderer;

        // Modelo real (mallas de Assets/ARTS/SP_Arte/_FBX_Export/05_Armas,
        // armadas en prefab por WeaponPrefabBuilder) colgado como hijo del
        // cubo de siempre. Pedido explicito: "quiero que los enemigos, los
        // aliados y el jugador usen las geometrias correctas -- usa sus
        // geometrias". El cubo NO desaparece: sigue siendo el pivote que
        // ArmaEnLaMano cuelga de la mano y del que Muzzle saca su posicion
        // (ver ApplyWeaponVisualModel) -- solo se apaga su Renderer.
        // La reserva de soldados no los vuelve a la foto: el modelo colgado y de que molde salio van juntos.
        [SP.Tropa.SeConserva] GameObject visualModelInstance;
        [SP.Tropa.SeConserva] GameObject moldeDelModelo;

        Soldier owner;
        float cooldownTimer;
        bool bootstrapped;
        Color projectileColor = new Color(1f, 0.92f, 0.35f);

        int magazineSize = 8;
        float reloadDuration = 1.5f;
        float reloadTimer;

        // Dispersion real: antes la mirilla no comunicaba nada de la
        // precision real del arma, y el proyectil siempre salia
        // perfectamente derecho sin importar cuanto se disparara
        // seguido. Ahora cada tiro ensancha el cono de dispersion (mas
        // dificil acertar en rafaga sostenida) y decae solo al dejar de
        // disparar -- la mirilla en pantalla refleja este mismo valor,
        // no es un efecto puramente cosmetico separado de la puntería
        // real.
        float spreadDeg;
        const float MaxSpreadDeg = 6f;
        const float SpreadGrowthPerShot = 1.6f;
        // OJO: con un fireCooldown tipico de 0.3-0.35s entre disparos, un
        // decay de 10 grados/seg (probado primero) borraba 3-3.5 grados
        // entre CADA tiro -- mas de lo que un solo disparo hace crecer
        // (1.6), asi que la dispersion nunca llegaba a acumularse en
        // cadencia real, solo en pruebas con huecos artificialmente
        // largos entre tiros. Bajado a 3, para que la rafaga sostenida
        // realmente ensanche el cono y solo se recupere al soltar el
        // gatillo por un rato.
        const float SpreadDecayPerSec = 3f;

        // G2: agachado dispara mas preciso. spreadDeg (la racha acumulada)
        // no cambia por agacharse -- lo que cambia es CUANTO de esa racha
        // se aplica al tiro. Separado de SpreadFraction01/SpreadDegEfectivo
        // de abajo para que un test pueda leer el numero real sin depender
        // del azar de ApplySpread (Random.Range).
        const float FactorAgachado = 0.4f;
        float MultiplicadorPostura => (owner != null && owner.Motor != null && owner.Motor.IsCrouching) ? FactorAgachado : 1f;

        // RoleType.Sniper estaba declarado (Soldado_2_Kes nace con este rol
        // en SC_Gameplay) sin ningun efecto de juego -- disparaba identico
        // a Assault. El alcance extendido vive en AiBrain.EffectiveAttackRange;
        // esto es la otra mitad, la precision: un francotirador ensancha su
        // cono de dispersion mucho mas lento que el resto.
        const float FactorSniper = 0.35f;
        float MultiplicadorRol => (owner != null && owner.Role == RoleType.Sniper) ? FactorSniper : 1f;

        // Puntera fina ([Ctrl] sostenido apuntando): pedido explicito de
        // "mantener CTRL para apuntar debe ir reduciendo el spread
        // progresivamente cuanto mas tiempo se mantiene apretado". El
        // PROGRESO (0..1) lo calcula PlayerInputDriver (cuanto tiempo lleva
        // sostenido, si se esta apuntando de verdad y si no se movio
        // demasiado) -- ac es solo el efecto sobre la dispersion, para que
        // WeaponHolder no tenga que saber nada de teclado ni de camara.
        // Solo Asalto (incluye Explosivos: no existe un RoleType separado,
        // ver Demolicion.cs) y Francotirador la reciben -- Medico usa [Ctrl]
        // para curar/reanimar, no para apuntar mas fino.
        const float FactorEnfoqueMax = 0.5f;
        float enfoque01;
        public float Enfoque01 => enfoque01;
        public void SetEnfoque(float progreso01) => enfoque01 = Mathf.Clamp01(progreso01);
        bool ClaseConEnfoque => owner != null && (owner.Role == RoleType.Assault || owner.Role == RoleType.Sniper);
        float MultiplicadorEnfoque => ClaseConEnfoque ? Mathf.Lerp(1f, FactorEnfoqueMax, enfoque01) : 1f;

        // TorretaFija (ametralladora fija de defensa) es mucho mas estable que un
        // soldado de pie apuntando a mano: el arma esta montada sobre un pivote
        // fijo, no sobre el cuerpo. 1 = sin cambio (todo lo demas). TorretaFija.Ocupar
        // lo baja al montar y Liberar lo repone al bajar.
        public float MultiplicadorTorretaFija = 1f;

        // Ajuste del arma por modo de juego: 1 = sin cambio (la campana y todo lo demas). Las arenas de olas con la escuadra los
        // usan para que el fusil rinda como el de las olas de siempre (OlasDirector.AjustarArma). Siguen al soldado aunque cambie de arma.
        public float MultiplicadorDeDano = 1f, MultiplicadorDeCadencia = 1f, MultiplicadorDeModo = 1f;
        int DanoDeTiro => MultiplicadorDeDano == 1f ? damage : Mathf.Max(1, Mathf.RoundToInt(damage * MultiplicadorDeDano));

        // Ronda 13 (punto 10): apuntar (click derecho sostenido) tenia solo efecto visual (zoom): la dispersion era la misma que
        // a la cadera. Ahora el ADS es la forma MAS precisa de disparar: el cono se reduce a un 15 %, crece un 40 % por tiro y se
        // recupera al doble de velocidad. Lo fija PlayerInputDriver cada frame (0 = cadera, 1 = ADS completo) y caduca solo
        // (0,25 s) si nadie lo refresca, para que un soldado que el jugador suelta no quede "apuntando" para siempre.
        // #110: "mantener click derecho: mucha mas precision, casi absoluta": 0,15 -> 0,03 (la metralleta, de corta, queda en 0,06). La transicion
        // cadera->ADS ya es gradual (Rig.AdsBlendSuave alimenta SetApuntado).
        public const float FactorApuntando = 0.03f, FactorApuntandoSmg = 0.06f, CrecimientoApuntando = 0.4f, RecuperacionApuntando = 2f;
        float apuntado01, apuntadoHasta = -1f;
        public void SetApuntado(float a01) { apuntado01 = Mathf.Clamp01(a01); apuntadoHasta = Time.time + 0.25f; }
        public float Apuntado01 => Time.time <= apuntadoHasta ? apuntado01 : 0f;
        public float FactorApuntandoDelArma => CurrentWeaponKind == WeaponKind.Smg ? FactorApuntandoSmg : FactorApuntando;
        float MultiplicadorApuntando => Mathf.Lerp(1f, FactorApuntandoDelArma, Apuntado01);

        // Bug #195 ("al disparar no tiene nada de precision, deberia ser sobre donde apunto"): el soldado que MANEJA el jugador dispara a la cadera
        // con solo el 35 % del cono (la rafaga sigue ensanchandose, pero poco): la bala cae donde marca la mira. Aliados y enemigos no cambian.
        public const float FactorJugadorALaCadera = 0.35f;
        float MultiplicadorJugador { get { var d = SP.Player.PlayerInputDriver.Activo; return d != null && d.Brain != null && owner != null && d.Brain.Current == owner ? FactorJugadorALaCadera : 1f; } }

        public float SpreadDegEfectivo => spreadDeg * MultiplicadorJugador * MultiplicadorPostura * MultiplicadorRol * MultiplicadorEnfoque * MultiplicadorTorretaFija * MultiplicadorApuntando * MultiplicadorDeModo;
        public float SpreadFraction01 => Mathf.Clamp01(SpreadDegEfectivo / MaxSpreadDeg);

        public float CooldownRemaining => Mathf.Max(0f, cooldownTimer);
        public WeaponKind CurrentWeaponKind { get; private set; } = WeaponKind.Rifle;

        // Lista pública de armas a distancia disponibles para este soldado,
        // en el orden en que [Rueda del mouse] las cicla. Pedido explícito:
        // antes 1/2/3 saltaban directo al catálogo entero (cualquier arma,
        // la tuvieras o no) -- esto es lo que de verdad "tiene" este
        // soldado. Pública y de instancia (no static) porque cada soldado
        // podría terminar con un loadout distinto (recoger/perder armas),
        // aunque hoy todos arrancan con el mismo trío.
        public readonly List<WeaponKind> Loadout = new List<WeaponKind> { WeaponKind.Rifle, WeaponKind.Pistol, WeaponKind.Heavy };
        public int CurrentLoadoutIndex { get; private set; }

        // Para la barra de recarga/enfriamiento en la UI: 0 = recién
        // disparada (o recargando), 1 = lista para disparar de nuevo.
        public float ReadinessFraction01 => IsReloading
            ? (reloadDuration > 0f ? 1f - Mathf.Clamp01(reloadTimer / reloadDuration) : 1f)
            : (fireCooldown > 0f ? 1f - Mathf.Clamp01(cooldownTimer / fireCooldown) : 1f);

        public int CurrentAmmo { get; private set; } = 8;
        // Cargar partida / volver a un bug: deja el cargador como estaba.
        public void RestaurarMunicion(int cargador) { CurrentAmmo = Mathf.Max(0, cargador); }

        // P10 (guardar partida): ranura equipada, armas del loadout y reserva/cargador de cada una. Formato: "ranura|Rifle,Pistol,Heavy|k:ini:reserva:cargador;..."
        // El cargador del arma equipada va aparte (CurrentAmmo, lo guarda SesionLog como "municion").
        public string CapturarEstadoDeArmas()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(CurrentLoadoutIndex).Append('|');
            for (int i = 0; i < Loadout.Count; i++) { if (i > 0) sb.Append(','); sb.Append(Loadout[i]); }
            sb.Append('|');
            foreach (var k in Loadout)
            {
                int i = (int)k;
                if (i < 0 || i >= reservaPorArma.Length) continue;
                sb.Append(i).Append(':').Append(reservaInicializada[i] ? 1 : 0).Append(':').Append(reservaPorArma[i]).Append(':').Append(cargadorPorArma[i]).Append(';');
            }
            return sb.ToString();
        }

        public void RestaurarEstadoDeArmas(string s)
        {
            if (string.IsNullOrEmpty(s)) return;
            var partes = s.Split('|');
            if (partes.Length < 3) return;
            if (!int.TryParse(partes[0], out int ranura)) ranura = 0;
            // 1) el loadout (los milicianos y quien recogio un arma lo tienen distinto del prefab) y el arma de la mano.
            var kinds = new List<WeaponKind>();
            foreach (var n in partes[1].Split(',')) if (System.Enum.TryParse(n, out WeaponKind k)) kinds.Add(k);
            if (kinds.Count > 0) { Loadout.Clear(); Loadout.AddRange(kinds); }
            if (Loadout.Count > 0) EquipFromLoadout(Mathf.Clamp(ranura, 0, Loadout.Count - 1));
            // 2) reservas y cargadores guardados de cada arma (despues de equipar: equipar archiva el cargador del arma anterior).
            foreach (var par in partes[2].Split(';'))
            {
                var c = par.Split(':');
                if (c.Length < 4 || !int.TryParse(c[0], out int i) || i < 0 || i >= reservaPorArma.Length) continue;
                int.TryParse(c[2], out int res); int.TryParse(c[3], out int carg);
                reservaInicializada[i] = c[1] == "1";
                reservaPorArma[i] = res;
                cargadorPorArma[i] = carg;
            }
        }

        public void RestaurarGranadas(int n) => Granadas = Mathf.Clamp(n, 0, GranadasMaximas);

        // Solo para los checks: deja la reserva de un arma en un valor conocido.
        public void FijarReservaParaPrueba(WeaponKind k, int balas) { int i = (int)k; InicializarReserva(k); reservaPorArma[i] = Mathf.Max(0, balas); }
        public int ReservaDe(WeaponKind k) { int i = (int)k; InicializarReserva(k); return reservaPorArma[i]; }
        public int MagazineSize => magazineSize;
        public bool IsReloading { get; private set; }
        public float ReloadRemaining => IsReloading ? Mathf.Max(0f, reloadTimer) : 0f;

        // ---- Reservas de municion. Antes la municion era infinita. Ahora, en las misiones, el soldado que
        // maneja el jugador lleva 3 cargadores de reserva por arma; las cajas de suministros los reponen.
        // Los aliados/enemigos de la IA y las escenas de prueba/tutorial siguen con municion ilimitada.
        // Bug #095: la Operacion arranca con 4 (OperacionDirector); las demas misiones y el tutorial con 3.
        public const int CargadoresPorDefecto = 3;
        public static int CargadoresDeReserva = CargadoresPorDefecto;
        public static bool ReservasActivas;                       // lo enciende CajaDeSuministros.CrearEnMision
        [System.NonSerialized] public bool LimitaMunicion;        // lo marca PlayerBrain.Possess
        readonly int[] reservaPorArma = new int[16];
        readonly int[] cargadorPorArma = new int[16];
        bool[] reservaInicializada = new bool[16];
        public bool UsaReservas => ReservasActivas && LimitaMunicion;
        public int ReservaActual { get { if (!UsaReservas) return -1; InicializarReserva(CurrentWeaponKind); return reservaPorArma[(int)CurrentWeaponKind]; } }
        public static bool MunicionInfinitaConModoDios = true;   // bug #324; los checks de combate largo lo apagan para medir con municion real
        public bool MunicionInfinitaPorModoDios => MunicionInfinitaConModoDios && ModoDios.Activo && owner != null && owner.Team == TeamId.Player && owner.Brain != null && owner.Brain.IsPossessedByPlayer;   // solo el soldado que manejas
        public bool SinMunicionTotal => UsaReservas && CurrentAmmo <= 0 && ReservaActual <= 0;

        void InicializarReserva(WeaponKind k)
        {
            int i = (int)k;
            if (i < 0 || i >= reservaPorArma.Length || reservaInicializada[i]) return;
            reservaInicializada[i] = true;
            reservaPorArma[i] = WeaponCatalog.Get(k).MagazineSize * CargadoresDeReserva;
            cargadorPorArma[i] = -1;   // -1: cargador lleno la primera vez
        }

        // Caja de suministros: todas las armas del loadout vuelven a tener sus cargadores de reserva.
        public void ReponerMunicion()
        {
            foreach (var k in Loadout)
            {
                int i = (int)k;
                reservaInicializada[i] = true;
                reservaPorArma[i] = WeaponCatalog.Get(k).MagazineSize * CargadoresDeReserva;
                if (k == CurrentWeaponKind && !IsReloading) CurrentAmmo = magazineSize;
                else if (k != CurrentWeaponKind) cargadorPorArma[i] = -1;
            }
        }
        // Pickup de municion soltado por un enemigo al morir (item nuevo): suma
        // cargadores de reserva al arma EQUIPADA, sin tocar las demas del
        // loadout -- distinto de ReponerMunicion (caja de suministros), que
        // repone todo el arsenal de una. Sin reservas activas (fuera de
        // mision) no hay nada que sumar: la municion ya es ilimitada.
        // Bug #095: las otras armas del loadout tambien se alimentan (un cargador cada una; antes solo la equipada, y el
        // jugador volvia a la pistola o al cohete con la reserva en cero). Tope de 2x la reserva inicial para no acumular sin fin.
        public void AgregarMunicion(int cargadores = 1)
        {
            if (!UsaReservas) return;
            foreach (var k in Loadout)
            {
                InicializarReserva(k);
                int i = (int)k;
                int mag = WeaponCatalog.Get(k).MagazineSize;
                int sumar = k == CurrentWeaponKind ? mag * Mathf.Max(1, cargadores) : mag;
                int tope = mag * CargadoresDeReserva * 2;
                reservaPorArma[i] = Mathf.Max(reservaPorArma[i], Mathf.Min(tope, reservaPorArma[i] + sumar));
            }
        }

        // Municion total del arma equipada (cargador + reserva) para el HUD; -1 si la municion es ilimitada.
        public int MunicionTotal => UsaReservas ? CurrentAmmo + ReservaActual : -1;

        public bool MunicionCompleta()
        {
            if (!UsaReservas) return true;
            foreach (var k in Loadout)
            {
                InicializarReserva(k);
                if (reservaPorArma[(int)k] < WeaponCatalog.Get(k).MagazineSize * CargadoresDeReserva) return false;
            }
            return CurrentAmmo >= magazineSize;
        }

        void Awake() => Bootstrap();

        public void Bootstrap()
        {
            // BUG REAL: owner se resolvia UNA sola vez, adentro de la
            // guarda de bootstrapped. Si ese primer llamado ocurria antes
            // de que GetComponent<Soldier>() pudiera devolver algo (orden
            // de inicializacion raro), owner quedaba en null PARA SIEMPRE:
            // el "bootstrap defensivo" que EquipWeapon/TryFire/TryMelee
            // llaman con "if (owner == null) Bootstrap()" no hacia nada,
            // porque Bootstrap salia en la primera linea sin reintentar
            // GetComponent. Ahora se reintenta resolver owner en cada
            // llamada mientras siga null, bootstrapped o no.
            if (owner == null) owner = GetComponent<Soldier>();
            if (bootstrapped) return;
            bootstrapped = true;
            CurrentAmmo = magazineSize;

            // BUG REAL: el cubo del arma nace con un Material creado en
            // tiempo de Editor y guardado adentro del prefab (mismo caso
            // documentado en Projectile.cs) -- esa referencia no sobrevive
            // instanciar el prefab, y el Renderer queda con sharedMaterial
            // null hasta que alguien llame EquipWeapon(). Como eso solo
            // pasa al recoger un arma del piso o con las teclas 1/2/3 del
            // jugador, CUALQUIER soldado de IA que nunca cambia de arma
            // (o sea, casi todos) se quedaba con el cubo del arma en el
            // magenta de "sin material" toda la partida. Se autocura acá
            // con el color de catálogo del arma con la que ya arranca.
            ApplyWeaponVisualColor(WeaponCatalog.Get(CurrentWeaponKind).Color);
            ApplyWeaponVisualModel(CurrentWeaponKind);
        }

        public void SetPool(ProjectilePool projectilePool) => pool = projectilePool;

        public void SetTuning(int weaponDamage, float cooldown)
        {
            damage = weaponDamage;
            fireCooldown = cooldown;
        }

        // Cambiar de arma (recogida en el mundo) es cambiar estos tres
        // números y el color de lo que dispara. Nada más.
        public void EquipWeapon(WeaponKind kind, int weaponDamage, float cooldown, Color color)
        {
            bool cambioDeArma = kind != CurrentWeaponKind;
            if (UsaReservas && cambioDeArma) { InicializarReserva(CurrentWeaponKind); cargadorPorArma[(int)CurrentWeaponKind] = CurrentAmmo; }
            CurrentWeaponKind = kind;
            damage = weaponDamage;
            fireCooldown = cooldown;
            projectileColor = color;
            // Cambiar de arma no debería dejarte esperando el enfriamiento
            // del arma anterior: se puede disparar de una con la nueva.
            cooldownTimer = 0f;

            var catalogSpec = WeaponCatalog.Get(kind);
            magazineSize = catalogSpec.MagazineSize;
            reloadDuration = catalogSpec.ReloadDuration;
            CurrentAmmo = magazineSize;
            if (UsaReservas && cambioDeArma)
            {
                InicializarReserva(kind);
                int guardado = cargadorPorArma[(int)kind];
                if (guardado >= 0) CurrentAmmo = Mathf.Min(guardado, magazineSize);
            }
            IsReloading = false;
            reloadTimer = 0f;
            CortarAnimacionDeRecarga();

            ApplyWeaponVisualColor(color);
            // Cada arma tiene su propia forma (chica/larga/gruesa), no solo
            // color: así se distingue de un vistazo cuál está equipada. El
            // cuerpo del soldado tiene escala no uniforme (0.9/1.6/0.9): hay
            // que compensarla para que el cubo del arma no salga deformado.
            if (WeaponVisualRenderer != null)
            {
                // La escala a compensar es la del PADRE DEL ARMA, no la de
                // la raiz del soldado. Daban lo mismo mientras el arma
                // colgaba de la raiz; desde que SP.Presentation.ArmaEnLaMano
                // la cuelga del hueso de la mano, usar la de la raiz le
                // aplicaba dos veces la escala del rig y el rifle salia
                // deformado o enorme.
                var padre = WeaponVisualRenderer.transform.parent;
                var escalaPadre = padre != null ? padre.lossyScale : Vector3.one;
                // Un eje en cero convertiria la division en infinito y la
                // malla desapareceria sin ningun error en consola.
                if (Mathf.Abs(escalaPadre.x) < 0.0001f) escalaPadre.x = 1f;
                if (Mathf.Abs(escalaPadre.y) < 0.0001f) escalaPadre.y = 1f;
                if (Mathf.Abs(escalaPadre.z) < 0.0001f) escalaPadre.z = 1f;
                var wanted = WeaponCatalog.Get(kind).VisualScale;
                WeaponVisualRenderer.transform.localScale = new Vector3(wanted.x / escalaPadre.x, wanted.y / escalaPadre.y, wanted.z / escalaPadre.z);
            }

            ApplyWeaponVisualModel(kind);

            // BUG REAL: EquipFromLoadout actualiza CurrentLoadoutIndex,
            // pero EquipWeapon (el camino que usan WeaponPickup.EquipOn y
            // la IA/tests) nunca lo tocaba. Resultado: agarrar un arma del
            // piso cambiaba CurrentWeaponKind sin mover el indice, asi que
            // el proximo CycleNext/CyclePrevious (rueda del mouse) calculaba
            // el "siguiente" arma relativo a un indice viejo que ya no
            // coincidia con lo que el jugador tenia en la mano -- podia
            // re-equipar el arma que ya estaba usando o saltearse la que de
            // verdad seguia en el loadout.
            int loadoutIdx = Loadout.IndexOf(kind);
            if (loadoutIdx >= 0) CurrentLoadoutIndex = loadoutIdx;

            // Bootstrap defensivo (mismo patron que TryMelee/TryFire): un
            // enemigo de IA puede llamar EquipWeapon antes de que Awake
            // termine de correr Bootstrap en algun orden de inicializacion
            // raro, y sin owner no hay a quien avisarle este evento.
            if (owner == null) Bootstrap();
            if (owner != null) EventBus.Instance.Publish(new WeaponChangedEvent(owner.Id, kind));
            // El desenfunde suena solo para el arma que el JUGADOR cambia (no cuando la IA arma su loadout).
            if (cambioDeArma && owner != null && owner.Brain != null && owner.Brain.IsPossessedByPlayer) SonarDesenfunde();
        }

        // Cuelga la malla REAL (multi-parte: cañon, cuerpo, culata, etc.)
        // como hijo del cubo, y apaga el Renderer del cubo -- el cubo sigue
        // vivo como pivote (Muzzle y ArmaEnLaMano dependen de su transform),
        // solo deja de dibujarse. Si el prefab no esta (Resources.Load
        // devolvio null) no toca nada y se queda con el cubo de color de
        // siempre: mismo respaldo silencioso que ya usa ApplyWeaponVisualColor.
        void ApplyWeaponVisualModel(WeaponKind kind)
        {
            if (WeaponVisualRenderer == null) return;

            // BUG REAL (el "cubito" visible en juego): este return temprano
            // vivia DESPUES del if de abajo, asi que si WeaponModels.Get
            // fallaba (Resources.Load sin encontrar el prefab), el metodo
            // se iba antes de apagar el Renderer del cubo -- quedaba el
            // cubo de color plano flotando junto al arma real (o solo, si
            // el arma real nunca llego a cargar). El cubo es un pivote
            // puro (Muzzle y ArmaEnLaMano cuelgan de el): nunca debe
            // dibujarse, haya o no malla real disponible.
            WeaponVisualRenderer.enabled = false;

            var prefab = WeaponModels.Get(kind);
            if (prefab == null)
            {
                Debug.LogWarning($"[WeaponHolder] No se encontro el modelo real de {kind}: el arma se queda sin malla visible (el cubo permanece oculto a proposito).");
                return;
            }

            // BUG REAL: Destroy() no hace nada util fuera de Play mode --
            // Unity tira "Destroy may not be called from edit mode" y NO
            // destruye el objeto (queda huerfano colgando del cubo para
            // siempre). La suite headless corre sus fases en Edit mode
            // (HeadlessTestRunner prueba equipar las 3 armas una tras otra
            // sobre el mismo soldado), asi que cada cambio de arma dejaba
            // un "RealModel" viejo acumulado en vez de reemplazarlo.
            // El mismo modelo ya colgado: rehacerlo en cada equipo pedia memoria.
            if (visualModelInstance != null && ReferenceEquals(moldeDelModelo, prefab)) return;
            moldeDelModelo = prefab;

            if (visualModelInstance != null)
            {
                if (Application.isPlaying) Destroy(visualModelInstance);
                else DestroyImmediate(visualModelInstance);
            }

            visualModelInstance = Instantiate(prefab, WeaponVisualRenderer.transform);
            visualModelInstance.name = "RealModel";
            visualModelInstance.transform.localPosition = Vector3.zero;
            visualModelInstance.transform.localRotation = Quaternion.identity;

            // El cubo (padre) puede llevar una escala no uniforme -- el
            // VisualScale de mas arriba, pensado para que un cubo sin
            // textura se distinga por forma -- que deformaria el modelo
            // real si se le dejara heredarla. Se cancela con la escala
            // MUNDO efectiva del cubo (incluye la compensacion del hueso
            // de la mano, no solo el VisualScale), asi que el arma real
            // siempre sale a su tamaño natural sin importar que escala
            // tenga el cubo en ese momento.
            var padreEscala = WeaponVisualRenderer.transform.lossyScale;
            float cancelaX = Mathf.Abs(padreEscala.x) > 0.0001f ? 1f / padreEscala.x : 1f;
            float cancelaY = Mathf.Abs(padreEscala.y) > 0.0001f ? 1f / padreEscala.y : 1f;
            float cancelaZ = Mathf.Abs(padreEscala.z) > 0.0001f ? 1f / padreEscala.z : 1f;

            // Pedido explicito: "las armas sean representadas con prismas y
            // siempre siempre el arma debe entrar en ese prisma" -- cada
            // WeaponKind tiene ahora una caja limite (WeaponModels.Prisma,
            // ancho x alto x largo a escala 1) y esto mide el modelo real
            // (WeaponModels.MeasuredNaturalSize, medido una sola vez y
            // cacheado) contra esa caja. Si al escalarse a tamaño natural
            // se pasa de la caja en cualquier eje, se lo achica de forma
            // UNIFORME (un solo factor para los tres ejes, nunca por eje
            // separado) lo suficiente para entrar entero -- uniforme para
            // no deformar el modelo, y solo hacia abajo (nunca agranda un
            // arma que ya entraba de sobra).
            float factorPrisma = 1f;
            var medido = WeaponModels.MeasuredNaturalSize(kind);
            var prisma = WeaponModels.Prisma(kind);
            if (medido.x > 0.0001f) factorPrisma = Mathf.Min(factorPrisma, prisma.x / medido.x);
            if (medido.y > 0.0001f) factorPrisma = Mathf.Min(factorPrisma, prisma.y / medido.y);
            if (medido.z > 0.0001f) factorPrisma = Mathf.Min(factorPrisma, prisma.z / medido.z);

            visualModelInstance.transform.localScale = new Vector3(
                cancelaX * factorPrisma, cancelaY * factorPrisma, cancelaZ * factorPrisma);

            // El modelo real ya trae su propio material (el trimsheet
            // compartido de WeaponPrefabBuilder): antes se lo pisaba aca con
            // un SafeMaterial.Create(tint) por renderer -- un Material
            // CLONADO por cada arma de cada soldado, ninguno compartible
            // entre si (rompe SRP/static batching) y encima tapaba la
            // textura real con un color solido. Pedido explicito: usar el
            // material nuevo del trimsheet. La forma de cada arma (rifle
            // flaco y largo, pistola chica, pesada gruesa) ya distingue cual
            // esta equipada; no hace falta ademas un tinte por tipo.
            foreach (var r in visualModelInstance.GetComponentsInChildren<MeshRenderer>())
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Cada arma tiene un largo real distinto (la pistola cabe casi
            // sobre el puño, el rifle y la pesada necesitan adelantarse
            // mas o la culata queda enterrada en el torso) -- ver
            // ArmaEnLaMano.Reposicionar. No-op silencioso si el arma
            // todavia no se colgo de la mano (soldado sin Animator humano,
            // como los cubos de la suite headless) o si este soldado no
            // tiene ArmaEnLaMano (nunca deberia faltar, es RequireComponent,
            // pero GetComponent nunca revienta si falta).
            GetComponent<SP.Presentation.ArmaEnLaMano>()?.Reposicionar(kind);
        }

        // Cambia al arma en la posición `index` del Loadout público y la
        // deja como CurrentWeaponKind, leyendo sus stats del catálogo --
        // mismo camino que EquipWeapon (recogida del piso), para que no
        // existan dos formas distintas de "tener puesta" un arma.
        public void EquipFromLoadout(int index)
        {
            if (Loadout.Count == 0) return;
            index = ((index % Loadout.Count) + Loadout.Count) % Loadout.Count;
            CurrentLoadoutIndex = index;
            var kind = Loadout[index];
            var spec = WeaponCatalog.Get(kind);
            EquipWeapon(kind, spec.Damage, spec.Cooldown, spec.Color);
        }

        // Cinta de balas de una ametralladora fija: cargador y recarga propios, sin tocar el catalogo.
        public void ConfigurarCargador(int tamano, float segundosDeRecarga)
        {
            magazineSize = Mathf.Max(1, tamano);
            reloadDuration = segundosDeRecarga;
            CurrentAmmo = magazineSize;
            IsReloading = false;
            reloadTimer = 0f;
            CortarAnimacionDeRecarga();
        }

        // Arsenal (item 43): en una caja de suministros se puede cambiar el arma de la ranura 1 por otra del arsenal.
        // Las ranuras 2 y 3 (pistola y arma pesada) no se tocan y no se repite un arma que ya llevas.
        public static readonly WeaponKind[] Arsenal = { WeaponKind.Rifle, WeaponKind.Smg, WeaponKind.Shotgun, WeaponKind.Sniper, WeaponKind.Heavy, WeaponKind.Rocket };

        public bool CambiarArmaPrincipal(int direccion)
        {
            if (Loadout.Count == 0) return false;
            int n = Arsenal.Length;
            int i = System.Array.IndexOf(Arsenal, Loadout[0]);
            if (i < 0) i = 0;
            for (int paso = 1; paso <= n; paso++)
            {
                var candidata = Arsenal[(((i + direccion * paso) % n) + n) % n];
                if (candidata == Loadout[0]) continue;
                if (Loadout.IndexOf(candidata) > 0) continue;   // ya la llevas en otra ranura
                Loadout[0] = candidata;
                reservaInicializada[(int)candidata] = false;
                EquipFromLoadout(0);
                return true;
            }
            return false;
        }

        public void CycleNext() => EquipFromLoadout(CurrentLoadoutIndex + 1);
        public void CyclePrevious() => EquipFromLoadout(CurrentLoadoutIndex - 1);

        // Municion de una ranura del loadout SIN equiparla: mira el cargador
        // guardado (o el tamano completo si nunca se toco) mas la reserva.
        // Sin reservas activas, cualquier arma "tiene" municion (ilimitada).
        bool RanuraTieneMunicion(int index)
        {
            if (!UsaReservas) return true;
            if (index < 0 || index >= Loadout.Count) return false;
            var k = Loadout[index];
            if (k == CurrentWeaponKind) return CurrentAmmo > 0 || ReservaActual > 0;
            InicializarReserva(k);
            int i = (int)k;
            int enCargador = cargadorPorArma[i] >= 0 ? cargadorPorArma[i] : WeaponCatalog.Get(k).MagazineSize;
            return enCargador > 0 || reservaPorArma[i] > 0;
        }

        // Feedback de gatillo vacio (item nuevo): si el arma actual se quedo
        // sin nada, cambia sola a la primera del loadout (en orden, arrancando
        // por la siguiente) que SI tenga con que disparar. Si ninguna tiene,
        // no cambia nada -- el aviso en pantalla es todo el feedback que hay.
        public bool CambiarASiguienteConMunicion()
        {
            for (int paso = 1; paso <= Loadout.Count; paso++)
            {
                int idx = (CurrentLoadoutIndex + paso) % Loadout.Count;
                if (RanuraTieneMunicion(idx)) { EquipFromLoadout(idx); return true; }
            }
            return false;
        }

        // --------------------------------------------------------------
        // Cuchillo: golpe rápido cuerpo a cuerpo. Pedido explícito ([V] =
        // "ataque de cuchillo rapido"). Independiente del arma a distancia
        // equipada -- no la reemplaza ni la toca -- con su propio
        // enfriamiento corto, sin munición ni recarga. No usa
        // WeaponCatalog: no es un arma del loadout, es una acción aparte
        // siempre disponible.
        // --------------------------------------------------------------
        const float KnifeRange = 2.2f;
        const float KnifeArcDeg = 70f;
        const int KnifeDamage = 55;
        const float KnifeCooldown = 0.55f;
        float knifeCooldownTimer;
        public float KnifeCooldownRemaining => Mathf.Max(0f, knifeCooldownTimer);

        // Busca el enemigo vivo más cercano dentro del arco/alcance del
        // cuchillo. ActorRegistry.All (mismo patrón que NearbySquadListView)
        // en vez de SpatialGrid: el cuchillo es de uso ocasional, no un
        // disparo por frame -- no justifica la complejidad de la grilla que
        // sí paga Projectile por volumen.
        public bool TryMelee()
        {
            if (owner == null) Bootstrap();
            if (owner == null || knifeCooldownTimer > 0f || Trabada) return false;
            knifeCooldownTimer = KnifeCooldown;

            var best = BuscarObjetivoDeCuchillo();
            bool tapado = false, matado = false, conecto = false;
            int vidaAntes = best != null ? best.Health.Current : 0;
            int pesadoGolpes = 0;
            SP.Presentation.ObstacleMarker obstaculo = null;
            if (best == null)
            {
                tapado = UltimoBlancoTapado;
                // #86 (15/12): con UN solo [F] el cuchillo derriba un obstaculo destructible que tenga delante (sin enemigo a tiro).
                obstaculo = BuscarObstaculoDeCuchillo();
                if (obstaculo != null)
                {
                    GameLog.Line($"cuchillo: obstaculo={obstaculo.name} destruido de un golpe");
                    if (obstaculo.EsExplosivo) obstaculo.TakeDamage(100000, owner.transform.position); else obstaculo.Demoler(owner.transform.position, 6f);
                    conecto = true;
                }
            }
            else
            {
                // Ronda 13 (T1): el cuchillo es letal. Una cuchillada mata (sin coeficientes de dificultad ni ajustes); el pesado cae en dos
                // dentro de 4 s (la 1.a lo deja a media vida). El escudero bloquea de frente (D2): Ejecutar respeta su filtro.
                var pesado = best.GetComponent<SP.Operacion.EnemigoPesado>();
                if (pesado != null)
                {
                    if (Time.time - pesado.UltimoGolpeDeCuchillo > SP.Operacion.EnemigoPesado.VentanaEntreCuchilladas) pesado.GolpesDeCuchillo = 0;
                    if (pesado.GolpesDeCuchillo <= 0)
                    {
                        int tope = Mathf.Max(1, Mathf.Max(best.Health.MaxHealth, pesado.VidaMaxima) / 2);
                        // si ya estaba por debajo de la mitad (la cuchillada anterior quedo fuera de la ventana) igual cuenta como 1.er golpe
                        conecto = best.Health.RecortarVidaA(tope, owner.Id, true) || best.Health.Current <= tope;
                        if (conecto) { pesado.GolpesDeCuchillo = 1; pesado.UltimoGolpeDeCuchillo = Time.time; }
                    }
                    else
                    {
                        conecto = best.Health.Ejecutar(owner.Id, true);
                        if (conecto) { pesado.GolpesDeCuchillo = 2; pesado.UltimoGolpeDeCuchillo = Time.time; }
                    }
                    pesadoGolpes = pesado.GolpesDeCuchillo;
                }
                else conecto = best.Health.Ejecutar(owner.Id, true);
                matado = !best.Health.IsAlive;
            }
            GameLog.Line($"cuchillo: blanco={(best != null ? best.name : "-")} vida_antes={vidaAntes} matado={matado} pesado_golpes={pesadoGolpes} tapado={tapado}");
            EventBus.Instance.Publish(new MeleeAttackEvent(owner.Id, conecto));
            SP.Presentation.CuchilloFx.Tajo(owner, conecto ? best : null);
            return true;
        }

        // Ronda 13 (T1): linea de vista del cuchillo (mismo criterio que Projectile.LaExplosionAlcanza: solidos que bloquean el movimiento).
        static readonly RaycastHit[] bufferCuchillo = new RaycastHit[16];
        bool CuchilloTapado(Soldier s)
        {
            var desde = owner.transform.position + Vector3.up * 1.2f;
            var hasta = s.transform.position + Vector3.up * 1.0f;
            var delta = hasta - desde; float dist = delta.magnitude;
            if (dist < 0.05f) return false;
            int n = Physics.RaycastNonAlloc(desde, delta / dist, bufferCuchillo, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = bufferCuchillo[i].collider;
                if (c == null) continue;
                if (c.transform.IsChildOf(owner.transform) || c.transform.IsChildOf(s.transform)) continue;
                if (!SP.Core.NavService.BlocksMovement(c) || SP.Combat.NoFrenaBalas.Tiene(c)) continue;
                return true;
            }
            return false;
        }

        // True si en el ultimo barrido habia un enemigo al alcance pero tapado por un solido.
        bool UltimoBlancoTapado;

        Soldier BuscarObjetivoDeCuchillo()
        {
            Soldier best = null;
            float bestDist = KnifeRange;
            UltimoBlancoTapado = false;
            foreach (var s in ActorRegistry.All)
            {
                // BUG REAL: faltaba el mismo chequeo que ya tienen
                // Projectile.BuscarBlancoEnElTramo y Projectile.ExplodeAt --
                // un soldado montado en un vehiculo queda inactivo (oculto)
                // y no deberia poder recibir impactos desde afuera. Sin
                // esto, el cuchillo SI podia "apuñalar" a traves del casco
                // a alguien escondido adentro, inconsistente con las balas
                // y las explosiones.
                if (s == null || s == owner || s.Team == owner.Team || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                var to = s.transform.position - owner.transform.position;
                to.y = 0f;
                float dist = to.magnitude;
                if (dist > KnifeRange) continue;
                if (dist > 0.05f && Vector3.Angle(owner.transform.forward, to) > KnifeArcDeg) continue;
                if (dist < bestDist)
                {
                    if (CuchilloTapado(s)) { UltimoBlancoTapado = true; continue; }
                    bestDist = dist; best = s;
                }
            }
            return best;
        }

        // Mejora pedida: "si te acercas a un enemigo q aparezca para apretar F".
        // Solo lectura (no gasta el enfriamiento ni golpea a nadie) -- AimUI la usa
        // para decidir si muestra el cartel "[F] CUCHILLO", con el MISMO alcance y
        // arco que TryMelee realmente usa, para que el cartel nunca prometa un golpe
        // que despues no conecta.
        public bool HayObjetivoDeCuchilloCerca()
        {
            if (owner == null) Bootstrap();
            return owner != null && (BuscarObjetivoDeCuchillo() != null || BuscarObstaculoDeCuchillo() != null);
        }

        // #86: obstaculo destructible al alcance y de frente (el mismo alcance/arco del cuchillo). Excluye lo indestructible por diseno (casas, muros de objetivo,
        // celdas), las torres que solo caen con explosivos y lo ya colapsado.
        static readonly Collider[] bufferObstaculos = new Collider[48];
        SP.Presentation.ObstacleMarker BuscarObstaculoDeCuchillo()
        {
            if (owner == null) return null;
            var centro = owner.transform.position + Vector3.up * 1.0f + owner.transform.forward * (KnifeRange * 0.5f);
            int n = Physics.OverlapSphereNonAlloc(centro, KnifeRange * 0.75f, bufferObstaculos, ~0, QueryTriggerInteraction.Ignore);
            SP.Presentation.ObstacleMarker mejor = null; float mejorDist = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var c = bufferObstaculos[i];
                if (c == null || c.transform.IsChildOf(owner.transform)) continue;
                var m = c.GetComponentInParent<SP.Presentation.ObstacleMarker>();
                if (m == null || m.IsCollapsed || m.SoloExplosiones) continue;
                if (SP.Presentation.DestructibilidadDelNivel.PorDiseno(c) != null) continue;
                var to = c.PuntoMasCercano(owner.transform.position + Vector3.up) - owner.transform.position; to.y = 0f;
                float d = to.magnitude;
                if (d > KnifeRange) continue;
                if (d > 0.3f && Vector3.Angle(owner.transform.forward, to) > KnifeArcDeg) continue;
                if (d < mejorDist) { mejorDist = d; mejor = m; }
            }
            return mejor;
        }

        // Igual que con el material de Projectile: un Material creado en
        // runtime y guardado dentro de un prefab (PrefabUtility.SaveAsPrefabAsset)
        // puede quedar null en la instancia — se recrea sola si hace falta.
        void ApplyWeaponVisualColor(Color color)
        {
            if (WeaponVisualRenderer == null) return;
            var actual = WeaponVisualRenderer.sharedMaterial;
            if (actual == null || SP.Presentation.SafeMaterial.EsCompartido(actual))
                WeaponVisualRenderer.sharedMaterial = SP.Presentation.SafeMaterial.Compartido(color);
            else actual.color = color;   // material propio de la escena o del prefab: se pinta como siempre
        }

        public void Tick(float dt)
        {
            if (knifeCooldownTimer > 0f) knifeCooldownTimer -= dt;
            spreadDeg = Mathf.MoveTowards(spreadDeg, 0f, SpreadDecayPerSec * Mathf.Lerp(1f, RecuperacionApuntando, Apuntado01) * dt);

            // El enfriamiento corre SIEMPRE, tambien durante la recarga.
            // Antes esto estaba despues del return de abajo, asi que el
            // cooldown quedaba congelado mientras se recargaba: al
            // terminar la recarga todavia faltaba esperar el enfriamiento
            // del ultimo tiro. MEDIDO: una recarga de 1,50 s tardaba en
            // realidad 1,80 s hasta poder volver a disparar (18 ticks
            // extra). El arma mentia sobre su propia estadistica en un
            // 20%, y de paso hacia que recargar a proposito (Reload())
            // costara mas de lo que dice la UI.
            if (cooldownTimer > 0f) cooldownTimer -= dt;

            if (IsReloading)
            {
                reloadTimer -= dt;
                // #132: la animacion sigue el progreso real de la recarga.
                if (Application.isPlaying && owner != null && reloadDuration > 0f)
                    SP.Presentation.AnimacionDeAccion.ProgresoDeRecarga(owner, 1f - Mathf.Clamp01(reloadTimer / reloadDuration), transform.position + transform.forward);
                if (reloadTimer <= 0f)
                {
                    IsReloading = false;
                    CortarAnimacionDeRecarga();
                    if (UsaReservas)
                    {
                        InicializarReserva(CurrentWeaponKind);
                        int i = (int)CurrentWeaponKind;
                        int toma = Mathf.Min(magazineSize - CurrentAmmo, reservaPorArma[i]);
                        CurrentAmmo += toma;
                        reservaPorArma[i] -= toma;
                    }
                    else CurrentAmmo = magazineSize;
                }
                return;
            }
        }

        // Para la ocultacion: el que acaba de tirar se delata.
        public float TiempoDelUltimoDisparo { get; private set; } = -100f;

        // dispersionMinima (grados): piso de dispersion para la IA (Ronda 11); 0 = solo la del arma. Se atenua igual por el rol (francotirador).
        public bool TryFire(Vector3 origin, Vector3 direction) => TryFire(origin, direction, 0f);

        public bool TryFire(Vector3 origin, Vector3 direction, float dispersionMinima) => TryFire(origin, direction, dispersionMinima, null);

        // bocaForzada (bug #234): punto de salida de la bala cuando la boca del arma quedo tapada por una cobertura baja que la camara no ve.
        public bool TryFire(Vector3 origin, Vector3 direction, float dispersionMinima, Vector3? bocaForzada)
        {
            if (owner == null) Bootstrap();
            if (IsReloading || cooldownTimer > 0f || owner == null || Trabada) return false;
            // Regla dura: un soldado ENEMIGO dentro de un arbusto o del bosque no dispara nunca (ver Vegetacion).
            if (Bandos.ComoRival(owner.Team) && Vegetacion.Dentro(owner.transform.position)) return false;
            // Ronda 13 (punto 11): 20 soldados de mision (tripulaciones de tanque enemigo, fortines, patrullas) quedaban con el pool
            // sin cablear en la escena y NUNCA disparaban. Se autocura igual que TurretWeapon: un unico ProjectilePool por escena.
            if (pool == null) pool = ProjectilePool.Activo;
            if (pool == null) return false;

            if (CurrentAmmo <= 0)
            {
                if (SinMunicionTotal) return false;   // sin balas y sin cargadores: clic seco hasta reponer
                StartReload();
                return false;
            }

            // El desvio se calcula con la dispersion ANTES de este tiro
            // (el patron acumulado hasta ahora), y recien despues crece
            // para el proximo -- si no, hasta el primer disparo de una
            // rafaga saldria desviado por su propio impacto.
            float dispersionTiro = Mathf.Max(SpreadDegEfectivo, dispersionMinima * MultiplicadorRol);
            // WP8 (#078): el enemigo que le tira a alguien que un reflector esta alumbrando apunta mejor (x0,75 de dispersion).
            if (owner.Team == SP.Combat.TeamId.Enemy) dispersionTiro *= SP.Operacion.ReflectorVigia.FactorDeDispersionContraIluminado(owner.transform.position, direction);
            // Oficial Inhibidor vivo a menos de 15 m: los suyos apuntan mejor.
            if (owner.Team == SP.Combat.TeamId.Enemy) dispersionTiro *= SP.Enemigos.EnemigoOficial.FactorDeDispersion(owner.transform.position);
            // D6: bajo supresion (o el lavado de un rotor) se apunta peor y se dispara mas lento.
            float supresion = SP.Efectos.InfluenciaDeCampo.FactorDeCombate(owner.transform.position);
            if (supresion < 1f) dispersionTiro = Mathf.Max(dispersionTiro, 1f) / supresion;
            dispersionTiro *= SP.Tropa.Tipos.ObrasDeTropa.FactorDeDispersion(owner);   // abanderado, telemetro, supresion: 1 si nadie lo afecta
            var spreadDir = ApplySpread(direction, dispersionTiro);
            spreadDeg = Mathf.Min(MaxSpreadDeg, spreadDeg + SpreadGrowthPerShot * Mathf.Lerp(1f, CrecimientoApuntando, Apuntado01));

            var spawnPos = bocaForzada ?? (Muzzle != null ? Muzzle.position : origin);
            var espec = WeaponCatalog.Get(CurrentWeaponKind);
            UltimaBoca = spawnPos; UltimaDireccion = spreadDir;
            LanzarSegunEspec(espec, spawnPos, spreadDir);
            cooldownTimer = fireCooldown * MultiplicadorDeCadencia / supresion;
            if (!MunicionInfinitaPorModoDios) CurrentAmmo--;   // bug #324: con [F4] la municion no baja; sin [F4] es la de siempre
            if (CurrentAmmo <= 0 && !SinMunicionTotal) StartReload();
            TiempoDelUltimoDisparo = Time.time;
            EventBus.Instance.Publish(new ShotFiredEvent(owner.Id));
            return true;
        }

        // Por donde salio el ultimo tiro: lo que viaja por la red.
        [System.NonSerialized] public bool Trabada;   // manos ocupadas o inmovilizado: ni dispara ni acuchilla
        public Vector3 UltimaBoca { get; private set; }
        public Vector3 UltimaDireccion { get; private set; } = Vector3.forward;

        // En red: un tiro que ya decidio otra maquina. Sale por la misma ruta que el propio, sin mirar enfriamiento, municion ni dispersion.
        public bool DispararReplicado(Vector3? boca, Vector3 direccion)
        {
            if (owner == null) Bootstrap();
            if (pool == null) pool = ProjectilePool.Activo;
            if (owner == null || pool == null) return false;
            UltimaBoca = boca ?? (Muzzle != null ? Muzzle.position : transform.position); UltimaDireccion = direccion;
            LanzarSegunEspec(WeaponCatalog.Get(CurrentWeaponKind), UltimaBoca, direccion);
            TiempoDelUltimoDisparo = Time.time;
            EventBus.Instance.Publish(new ShotFiredEvent(owner.Id));
            return true;
        }

        // Ronda 13 (T2): la salida del proyectil segun la especificacion del arma, UNICA para el disparo real y para el ayudante de pruebas.
        void LanzarSegunEspec(WeaponCatalog.Spec espec, Vector3 spawnPos, Vector3 spreadDir)
        {
            if (espec.Pellets > 1)
            {
                // Escopeta: un cono de perdigones por disparo.
                for (int p = 0; p < espec.Pellets; p++)
                    pool.Spawn(spawnPos, ApplySpread(spreadDir, espec.PelletSpreadDeg), owner.Id, owner.Team, DanoDeTiro, projectileColor)?.PonerEstilo(CurrentWeaponKind);
            }
            else if (espec.ExplosionRadius > 0f)
            {
                // Lanzacohetes: proyectil lento con explosion de area. El multiplicador contra vehiculos (2,5) solo lo aplica el bando del jugador:
                // asi los cohetes del pesado enemigo no pegan de golpe 2,5 veces mas fuerte al tanque propio.
                float mVeh = owner.Team == TeamId.Player && !Projectile.BandosIguales ? espec.MultiplicadorVsVehiculo : 1f;
                pool.Spawn(spawnPos, spreadDir, owner.Id, owner.Team, DanoDeTiro, projectileColor, espec.ExplosionRadius, espec.ProjectileGravity, null, espec.ProjectileSpeed, mVeh)?.PonerEstilo(WeaponKind.Rocket);
            }
            else
                pool.Spawn(spawnPos, spreadDir, owner.Id, owner.Team, DanoDeTiro, projectileColor)?.PonerEstilo(CurrentWeaponKind);
        }

        // Ronda 13 (T2): ayudante de PRUEBAS. Dispara 'espec' por la misma ruta que el arma real (LanzarSegunEspec), sin gastar municion ni
        // enfriamiento y sin dispersion. El check Bug958a lo usa para medir cuantos cohetes hacen falta contra el helicoptero jefe.
        public bool DispararEspecPrueba(WeaponCatalog.Spec espec, Vector3 boca, Vector3 dir)
        {
            if (owner == null) Bootstrap();
            if (owner == null) return false;
            if (pool == null) pool = ProjectilePool.Activo;
            if (pool == null) return false;
            LanzarSegunEspec(espec, boca, dir.normalized);
            return true;
        }

        // Direccion de salida para que un proyectil con gravedad (cohete) pase por 'objetivo': arco bajo de tiro parabolico, con la misma
        // integracion que Projectile.Tick (vy -= g*dt). Fuera de alcance cae a 45 grados; sin gravedad o muy cerca devuelve 'respaldo'.
        public static Vector3 DireccionBalistica(Vector3 desde, Vector3 objetivo, float velocidad, float gravedad, Vector3 respaldo)
        {
            var delta = objetivo - desde;
            var plano = new Vector3(delta.x, 0f, delta.z);
            float d = plano.magnitude;
            if (gravedad <= 0f || velocidad <= 0f || d < 1.5f) return respaldo;
            float v2 = velocidad * velocidad;
            float disc = v2 * v2 - gravedad * (gravedad * d * d + 2f * delta.y * v2);
            float tan = disc >= 0f ? (v2 - Mathf.Sqrt(disc)) / (gravedad * d) : 1f;
            return (plano / d + Vector3.up * tan).normalized;
        }

        // Publico: TurretWeapon (canon de vehiculo) reusa exactamente el mismo cono de
        // dispersion que las armas de mano, en vez de duplicar la matematica aparte
        // (item de normalizacion de precision jugador/aliado/enemigo/torreta/canon).
        public static Vector3 ApplySpread(Vector3 direction, float maxDeg)
        {
            if (maxDeg <= 0f) return direction;
            if (direction.sqrMagnitude < 0.000001f) return direction;

            // BUG REAL: esto giraba sobre Vector3.up y Vector3.right, que
            // son ejes del MUNDO, mientras el comentario decia -- y el
            // juego necesitaba -- ejes perpendiculares AL DISPARO. La
            // diferencia se nota segun hacia donde mire el soldado:
            // disparando hacia el norte los dos ejes desviaban de verdad,
            // pero disparando hacia el este el giro sobre Vector3.right
            // era un ROLL sobre el propio eje de tiro, que no mueve la
            // bala ni un grado. La dispersion valia la mitad en unas
            // direcciones y entera en otras, y el arma se sentia mas
            // precisa mirando para un lado que para el otro.
            //
            // Ahora los ejes se construyen contra la direccion real.
            var adelante = direction.normalized;
            var derecha = Vector3.Cross(Vector3.up, adelante);
            // Disparo casi vertical: 'up' y la direccion son paralelos y el
            // producto cruz se va a cero. Cualquier perpendicular sirve.
            if (derecha.sqrMagnitude < 0.000001f) derecha = Vector3.Cross(Vector3.forward, adelante);
            derecha.Normalize();
            var arriba = Vector3.Cross(adelante, derecha);

            float yaw = UnityEngine.Random.Range(-maxDeg, maxDeg);
            float pitch = UnityEngine.Random.Range(-maxDeg, maxDeg);
            var rot = Quaternion.AngleAxis(yaw, arriba) * Quaternion.AngleAxis(pitch, derecha);
            return rot * adelante;
        }

        // #132: el sonido de recarga tiene que ACOMPANAR a la animacion. La animacion dura lo mismo que la recarga (antes 0,4 s contra 1,5-2,8 s) y
        // el clip sintetico de cada arma (SfxSintetico.Recarga) ya esta armado en golpes (sacar cargador, meter, cerrojo) que terminan justo
        // cuando el arma queda lista. El soldado que manejas lo oye en 2D y mas fuerte (antes 3D desde la boca del arma a 0,75: se oia poco en
        // primera persona); el resto suena 3D como siempre.
        public const float VolumenDeRecargaPropia = 0.95f, VolumenDeRecargaAjena = 0.75f;
        public static string UltimoClipDeRecarga { get; private set; } = "";
        public static bool UltimaRecargaFue2D { get; private set; }

        void StartReload()
        {
            IsReloading = true;
            reloadTimer = reloadDuration;
            // Bug #067: animacion de recargar (la mano izquierda va al cargador). #132: dura toda la recarga.
            if (Application.isPlaying && owner != null)
                SP.Presentation.AnimacionDeAccion.Iniciar(owner, SP.Presentation.TipoAccion.Recargar, transform.position + transform.forward, reloadDuration);
            // Cada arma suena distinto al recargar (cargador, cerrojo, cartuchos, tapa de la caja...).
            if (Application.isPlaying)
            {
                var clip = SP.Presentation.GenericSfx.GetWeaponReload(CurrentWeaponKind);
                bool propia = owner != null && owner.Brain != null && owner.Brain.IsPossessedByPlayer;
                UltimoClipDeRecarga = clip != null ? clip.name : "";
                UltimaRecargaFue2D = propia;
                float fuerte = CurrentWeaponKind == WeaponKind.Sniper ? 1.7f : 1f;   // bug #241: la recarga del francotirador suena fuerte
                if (propia) SP.Presentation.AudioDirector.PlayClipAt(clip, transform.position, Mathf.Min(1f, VolumenDeRecargaPropia * fuerte), 0.55f, SP.Presentation.PerfilEspacial.Ui);
                else SP.Presentation.AudioDirector.PlayClipAt(clip, Muzzle != null ? Muzzle.position : transform.position, Mathf.Min(1f, VolumenDeRecargaAjena * fuerte), 0.55f);
            }
        }

        // Cambiar de arma o reconfigurar el cargador corta la recarga: tambien la animacion.
        void CortarAnimacionDeRecarga()
        {
            if (Application.isPlaying && owner != null && SP.Presentation.AnimacionDeAccion.TipoActivo(owner) == SP.Presentation.TipoAccion.Recargar)
                SP.Presentation.AnimacionDeAccion.Terminar(owner);
        }

        // Sacar el arma (1/2/3, rueda o recoger una): roce de correa y el "clac" propio de cada una.
        public void SonarDesenfunde()
        {
            if (!Application.isPlaying) return;
            SP.Presentation.AudioDirector.PlayClipAt(SP.Presentation.GenericSfx.GetWeaponDraw(CurrentWeaponKind), Muzzle != null ? Muzzle.position : transform.position, 0.7f, 0.6f);
        }

        // Gatillo apretado sin balas: clic seco, distinto segun el arma.
        public void SonarGatilloVacio()
        {
            if (!Application.isPlaying) return;
            SP.Presentation.AudioDirector.PlayClipAt(SP.Presentation.GenericSfx.GetWeaponDry(CurrentWeaponKind), Muzzle != null ? Muzzle.position : transform.position, 0.7f, 0.7f);
        }

        // Granadas de mano ([G]): tres por soldado.
        public const int GranadasMaximas = 3;
        public int Granadas { get; private set; } = GranadasMaximas;
        public bool ConsumirGranada()
        {
            if (Granadas <= 0) return false;
            if (!MunicionInfinitaPorModoDios) Granadas--;
            return true;
        }
        public void ReponerGranadas(int cantidad = GranadasMaximas) => Granadas = Mathf.Clamp(cantidad, 0, GranadasMaximas);

        // Antes solo se recargaba solo al vaciar el cargador del todo. No
        // habia forma de rellenar un cargador a medias antes de entrar en
        // combate, que es una decision tactica basica en cualquier shooter.
        public bool Reload()
        {
            if (IsReloading || CurrentAmmo >= magazineSize) return false;
            if (UsaReservas && ReservaActual <= 0) return false;   // no queda con que recargar
            StartReload();
            return true;
        }

        // Prueba visual del prisma (WeaponModels.Prisma): dibuja la caja
        // limite del arma equipada alrededor de su pivote. OnDrawGizmos es
        // exclusivo de la Scene View -- Unity nunca lo llama en Game View
        // ni en un build -- asi que esto no aparece en gameplay, solo
        // sirve para confirmar a ojo en el editor que el modelo real
        // siempre entra adentro.
        void OnDrawGizmosSelected()
        {
            if (WeaponVisualRenderer == null) return;
            var prisma = WeaponModels.Prisma(CurrentWeaponKind);
            Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.9f);
            Gizmos.matrix = WeaponVisualRenderer.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, prisma);
        }
    }
}
