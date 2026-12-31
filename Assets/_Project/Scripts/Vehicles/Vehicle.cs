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
        public bool IsDestroyed { get; private set; }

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

        // Ronda 13 (T4): de donde vino el golpe, para el anillo de impactos del HUD del tanque. Se fija solo durante la llamada a TakeDamage.
        Vector3 origenDelGolpe; bool tieneOrigenDelGolpe;
        public void TakeDamage(int amount, int attackerId, Vector3 origen)
        {
            origenDelGolpe = origen; tieneOrigenDelGolpe = true;
            try { TakeDamage(amount, attackerId); }
            finally { tieneOrigenDelGolpe = false; }
        }

        VehicleDamagedEvent EventoDeDano(int amount, int attackerId)
        {
            if (tieneOrigenDelGolpe) return new VehicleDamagedEvent(this, amount, Health.Current, Health.MaxHealth, origenDelGolpe, true);
            if (attackerId >= 0)
            {
                var atacante = SP.Core.ActorRegistry.FindById(attackerId);
                if (atacante != null) return new VehicleDamagedEvent(this, amount, Health.Current, Health.MaxHealth, atacante.transform.position, true);
            }
            return new VehicleDamagedEvent(this, amount, Health.Current, Health.MaxHealth);
        }

        public void TakeDamage(int amount, int attackerId)
        {
            if (!SP.Red.Sesion.TengoAutoridad) return;
            if (SP.Core.ModoDios.Protege(Health))   // [F4]
            {
                // #416: el tanque propio no pierde vida con el modo dios, pero el golpe se siente (viñeta, sonido, destello de la barra).
                if (Bando == SP.Combat.TeamId.Player && amount > 0 && Health.IsAlive) EventBus.Instance.Publish(EventoDeDano(amount, attackerId));
                return;
            }
            if (AjusteDeDano != null && amount > 0) amount = Mathf.Max(1, AjusteDeDano(amount));
            // Bug #359: cada EXPLOSION enemiga (cohete, obus del blindado) le saca al tanque del jugador al menos el 15 % de su vida maxima.
            if (Bando == SP.Combat.TeamId.Player && !SP.Combat.Projectile.BandosIguales && DanoDeExplosionEnCurso && amount > 0 && attackerId >= 0 && !IsDestroyed)
            {
                var atacante = SP.Core.ActorRegistry.FindById(attackerId);
                if (atacante == null || atacante.Team != SP.Combat.TeamId.Player) amount = Mathf.Max(amount, Mathf.CeilToInt(Health.MaxHealth * DanoMinimoDeExplosion01));
            }
            int piso = PisoDeVida;
            if (piso > 0 && Health.IsAlive)
            {
                // El piso se respeta antes de aplicar (no se baja del piso) y despues (la dificultad puede escalar el dano dentro de Health).
                if (Health.Current <= piso) return;
                amount = Mathf.Min(amount, Health.Current - piso);
                // La dificultad escala el dano DENTRO de Health (segun quien pega): se descuenta aca para que el golpe ya escalado no pase del piso.
                // Bug #282: lo mismo con el x3 del modo dios (#276): sin descontarlo, un golpe triplicado pasaba el piso y DESTRUIA al tanque jefe
                // (el que despues se repara y se monta), dejando la fase sin tanque.
                float k = 1f;
                if (SP.Core.Dificultad.Activa) k *= Mathf.Max(0.01f, SP.Core.Dificultad.MultiplicadorDeDano(attackerId, Health));
                if (SP.Core.ModoDios.Activo) k *= Mathf.Max(0.01f, SP.Core.ModoDios.MultiplicadorDeDano(attackerId));
                k *= Mathf.Max(0.01f, SP.Core.AjustesDeDano.Multiplicador(attackerId, Health));
                if (k != 1f) amount = Mathf.Max(1, Mathf.Min(amount, Mathf.FloorToInt((Health.Current - piso) / k)));
            }
            bool wasAlive = Health.IsAlive;
            Health.TakeDamage(amount, attackerId);
            if (piso > 0 && Health.IsAlive && Health.Current < piso) Health.Heal(piso - Health.Current);

            // El cacheo del color base tiene que pasar ANTES de publicar el
            // evento. El bus es sincrono: VehicleFxReactor pinta el chasis
            // del dorado de chispa dentro del Publish de abajo, y si
            // CacheColorIfNeeded corria recien despues (desde OnDestroyed)
            // se quedaba guardando ESE dorado como color base -- el tanque
            // destruido terminaba mostaza en vez de su color de equipo
            // oscurecido. Verificado: el chasis quemado daba (0.150,0.127,
            // 0.075) en vez del (0.147,0.098,0.023) que corresponde.
            CacheColorIfNeeded();

            // Antes un impacto en el vehiculo solo bajaba una barra --
            // ningun flash en el chasis, ningun sonido distinto al de un
            // soldado. Evento propio para que la reaccion visual/sonora
            // del vehiculo sea la suya, no la de carne y hueso.
            if (wasAlive) EventBus.Instance.Publish(EventoDeDano(amount, attackerId));
            if (wasAlive && !Health.IsAlive) OnDestroyed();
        }

        // Invitado de un cooperativo: copia la vida que mando el anfitrion; al llegar a cero revienta igual que alla.
        public void ReplicarVida(int vida)
        {
            if (Health.Current == vida) return;
            bool vivia = Health.IsAlive;
            Health.Replicar(vida);
            if (vivia && !Health.IsAlive && !IsDestroyed) OnDestroyed();
        }

        // WP9b: deja la vida en esa fraccion (0..1) de la maxima, sin pasar por el dano (reparacion, reinicios).
        public void PonerVida01(float f) => Health.RestaurarVida(Mathf.Clamp(Mathf.RoundToInt(Health.MaxHealth * Mathf.Clamp01(f)), 1, Health.MaxHealth));

        // WP9b (#097): destruccion de GUION (la cinematica final). No respeta el modo dios, el piso ni el filtro: pasa por el camino normal
        // (OnDestroyed: expulsa a los ocupantes, agonia, explosion final y torreta volando) pero con el bando del vehiculo neutralizado un instante.
        public void DestruirPorGuion()
        {
            if (IsDestroyed) return;
            PisoDeVida01 = 0f; AjusteDeDano = null;
            var bandoPrevio = Bando;
            Bando = SP.Combat.TeamId.Enemy;   // ModoDios.Protege solo cubre a los vehiculos del jugador
            Health.Invulnerable = false;
            // Ronda 13 (T3): la destruccion de guion es EXACTA: Health.Ejecutar lleva la vida a 0 sin coeficientes (antes TakeDamage la
            // escalaba por la dificultad y por AjustesDeDano.Propio, y con Propio < 0,38 el helicoptero sobrevivia al guion).
            bool estabaVivo = Health.IsAlive;
            int vidaPrevia = Health.Current;
            CacheColorIfNeeded();
            Health.Ejecutar(-1, false);
            Bando = bandoPrevio;
            if (estabaVivo)
            {
                EventBus.Instance.Publish(new VehicleDamagedEvent(this, vidaPrevia, Health.Current, Health.MaxHealth));
                if (!Health.IsAlive) OnDestroyed();
            }
        }

        // Antes esto apagaba todo y oscurecia el chasis en un SOLO frame:
        // la muerte del elemento mas poderoso del campo era visualmente
        // anticlimatica. Ahora son dos etapas con un intervalo entre
        // medio: agonia (sistemas caidos, humo, todavia reconocible) y
        // explosion final (torreta por el aire, casco quemado).
        public const float AgonySeconds = 1.2f;
        public bool IsInAgony { get; private set; }

        // Las dos torretas se resuelven UNA vez (antes UpdateInVehicle hacia dos Transform.Find por frame).
        // Cada una se busca por su pivote, sin adivinar (hay dos TurretWeapon: canon y metralleta).
        TurretWeapon torretaCanon, torretaMetralleta;
        Transform metralletaStandPoint;
        bool torretasResueltas;
        public TurretWeapon TorretaCanon { get { ResolverTorretas(); return torretaCanon; } }
        public TurretWeapon TorretaMetralleta { get { ResolverTorretas(); return torretaMetralleta; } }
        void ResolverTorretas()
        {
            if (torretasResueltas) return;
            torretasResueltas = true;
            var c = transform.Find("TurretMount/TurretPivot");
            torretaCanon = c != null ? c.GetComponent<TurretWeapon>() : null;
            var m = transform.Find("MetralletaMount/MetralletaPivot");
            torretaMetralleta = m != null ? m.GetComponent<TurretWeapon>() : null;
            // Mismo motivo que torretaCanon/torretaMetralleta: LateUpdate lo
            // consultaba con dos Transform.Find POR FRAME mientras alguien
            // esta parado en la torreta (ver mas abajo). Se resuelve aca, una
            // sola vez, junto con las torretas.
            var sp = c != null ? c.Find("MetralletaStandPoint") : null;
            metralletaStandPoint = sp != null ? sp : transform.Find("MetralletaStandPoint");
        }
        public bool FinalExplosionDone { get; private set; }

        // Vehiculo ligero de Dominio: saca el montaje entero del canon (TurretMount), no solo lo apaga.
        public void QuitarCanon()
        {
            ResolverTorretas();
            if (torretaCanon == null) return;
            DestroyImmediate(torretaCanon.transform.parent.gameObject);   // ya en este cuadro: nadie debe llegar a verlo
            torretaCanon = null;
            torretasResueltas = false;   // el punto de pie de la metralleta podia colgar del canon
        }

        // Bug #322 ("quita la metralleta que llevo encima, que no dispare: solo yo disparo"): el tanque de la fuga va sin ametralladora.
        // Se apaga el montaje entero (arma, modelo y asiento de tiro); quitar=false lo devuelve (el jefe enemigo si la usa).
        public bool SinMetralleta { get; private set; }
        public void QuitarMetralleta(bool quitar)
        {
            SinMetralleta = quitar;
            var mount = transform.Find("MetralletaMount");
            if (mount != null) mount.gameObject.SetActive(!quitar);
            if (quitar) { torretasResueltas = true; torretaMetralleta = null; }
            else torretasResueltas = false;
        }

        // Todos los vehiculos activos (para que la IA de las torretas pueda
        // elegir un tanque enemigo como blanco).
        public static readonly List<Vehicle> Todos = new List<Vehicle>();

        GameObject diamondMarker;
        Material diamondMaterial;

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
            if (diamondMarker == null)
            {
                diamondMaterial = SP.Presentation.DiamondGizmo.NuevoMaterial(SP.Presentation.DiamondGizmo.ColorVacio);
                // Pedido explicito: "los rombos de los tanques son enormes,
                // deberian ser del tamaño igual al resto" -- 1.8 (mas del
                // triple del TamanoBorde de UnitLocatorCylinder, 0.62, que
                // usan los soldados) se notaba desproporcionado contra el
                // resto de los marcadores del mundo.
                diamondMarker = SP.Presentation.DiamondGizmo.CrearCara("RomboTanque", transform, 0.62f, diamondMaterial);
                diamondMarker.transform.localPosition = new Vector3(0f, 4.5f, 0f);
            }
            RefreshOccupancyColor();
        }
        void OnDisable() { SP.Core.WorldSystemsRegistry.Unregister(this); Todos.Remove(this); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetTodos() => Todos.Clear();

        // Equipo "dueño" del vehiculo (el de su tripulacion original): sirve
        // para pintarlo y para que las torretas sepan si es hostil.
        public SP.Combat.TeamId Bando { get; private set; } = SP.Combat.TeamId.Player;

        // Tiñe el casco con el color del equipo (los tanques enemigos rojos).
        public void AsignarBando(SP.Combat.TeamId bando, Color tinte)
        {
            Bando = bando;
            CacheColorIfNeeded();
            baseColor = tinte;
            if (chassisRenderers != null)
                for (int i = 0; i < chassisRenderers.Length; i++)
                {
                    var r = chassisRenderers[i];
                    if (r == null || r.sharedMaterial == null) continue;
                    // El trimsheet ya trae su propio color: se le mezcla el del equipo a la mitad, no se lo reemplaza por un tinte plano.
                    baseColors[i] = TieneTextura(r) ? Color.Lerp(Color.white, tinte, 0.55f) : tinte;
                    SP.Presentation.SafeMaterial.PonerColor(r.sharedMaterial, baseColors[i]);
                }
            PintarElRombo();   // #417
        }

        // Solo el bando, sin teñir (bug #047: las camionetas enemigas ya vienen pintadas de rojo, pero quedaban como
        // "Player": sin anillo de vida en la mira del cañon, barra verde y rombo azul en el minimapa).
        public void RepintarRombo() => PintarElRombo();
        public void MarcarBando(SP.Combat.TeamId bando) { Bando = bando; PintarElRombo(); }   // #417: el rombo ya sale del color del bando

        static bool EsDelRombo(Transform t)
        {
            for (; t != null; t = t.parent) if (t.name == "RomboTanque") return true;
            return false;
        }

        static bool TieneTextura(Renderer r)
        {
            var m = r.sharedMaterial;
            return m != null && m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null;
        }

        void OnDestroyed()
        {
            IsDestroyed = true;
            IsInAgony = true;

            foreach (var occupant in new List<Soldier>(Occupants)) Dismount(occupant);

            var motor = GetComponent<VehicleMotor>();
            if (motor != null) motor.enabled = false;
            var vb = GetComponent<VehicleBrain>();
            if (vb != null) vb.enabled = false;
            foreach (var turret in GetComponentsInChildren<TurretWeapon>()) turret.enabled = false;
            foreach (var ai in GetComponentsInChildren<TurretAI>()) ai.enabled = false;

            // Etapa 1: se apaga, pero todavia con su color reconocible --
            // solo un poco apagado. El negro de carcasa quemada es de la
            // etapa 2, si no la explosion final no tendria nada que
            // cambiar visualmente.
            CacheColorIfNeeded();
            if (chassisRenderers != null)
                for (int i = 0; i < chassisRenderers.Length; i++) if (chassisRenderers[i] != null && chassisRenderers[i].sharedMaterial != null) SP.Presentation.SafeMaterial.PonerColor(chassisRenderers[i].sharedMaterial, Color.Lerp(baseColors[i], Color.black, 0.35f));

            EventBus.Instance.Publish(new VehicleDestroyedEvent(this));

            if (Application.isPlaying) Invoke(nameof(FinalExplosion), AgonySeconds);
            else FinalExplosion(); // en Edit mode (suite headless) no hay Invoke util
        }

        public void FinalExplosion()
        {
            if (FinalExplosionDone) return;
            FinalExplosionDone = true;
            IsInAgony = false;

            if (chassisRenderers != null)
                for (int i = 0; i < chassisRenderers.Length; i++) if (chassisRenderers[i] != null && chassisRenderers[i].sharedMaterial != null) SP.Presentation.SafeMaterial.PonerColor(chassisRenderers[i].sharedMaterial, Color.Lerp(baseColors[i], Color.black, 0.85f));

            // Bug #072: bola de fuego 1,5 veces mas grande (4 a 6 m) y, en el tanque, tres explosiones escalonadas con chapas volando. La
            // camioneta ya hace las suyas (OperacionAuto.Estallidos) y su crater, asi que aca no lo repite.
            SP.Presentation.ImpactFx.SpawnExplosion(transform.position + Vector3.up, 6f, !EsAutonomo);
            if (Application.isPlaying && !EsAutonomo)
            {
                SP.Presentation.DestruccionDeVehiculo.Chapas(transform.position + Vector3.up * 1.2f, UnityEngine.Random.Range(8, 11), 11f);
                StartCoroutine(ExplosionesEscalonadas(transform.position + Vector3.up));
            }
            // Bug #072: la explosion final era muda. Estruendo con graves + chapa que se retuerce y cae. La camioneta ya suena por
            // OperacionAuto.Estallidos (al morir), asi que no se duplica.
            if (Application.isPlaying && GetComponent<SP.Operacion.OperacionAuto>() == null)
            {
                var pe = transform.position + Vector3.up;
                SP.Presentation.AudioDirector.PlayAt(SP.Presentation.SfxKind.Explosion, pe, 1f, 1f);
                SP.Presentation.AudioDirector.PlayAt(SP.Presentation.SfxKind.DestruccionVehiculo, pe, 0.9f, 0.95f);
            }
            DetachTurret();
        }

        System.Collections.IEnumerator ExplosionesEscalonadas(Vector3 centro)
        {
            float[] esperas = { 0.18f, 0.16f };
            float[] radios = { 4.5f, 5.2f };
            for (int i = 0; i < esperas.Length; i++)
            {
                yield return new WaitForSeconds(esperas[i]);
                var p = centro + new Vector3(UnityEngine.Random.Range(-1.4f, 1.4f), UnityEngine.Random.Range(0.1f, 0.9f), UnityEngine.Random.Range(-1.8f, 1.8f));
                SP.Presentation.ImpactFx.SpawnExplosion(p, radios[i], false);
                SP.Presentation.AudioDirector.PlayAt(SP.Presentation.SfxKind.Explosion, p, 0.8f, 0.9f);
            }
        }

        // La destruccion del tanque no tenia una señal legible a
        // distancia: en vista RTS costaba saber si murio. Un cañon
        // volando por el aire se ve desde cualquier zoom.
        void DetachTurret()
        {
            // BUG REAL que esto corrige: GetComponentInChildren<TurretWeapon>()
            // devolvia CUALQUIERA de los dos TurretWeapon del tanque desde
            // que existe MetralletaPivot -- segun el orden de la jerarquia,
            // la explosion final podia terminar lanzando por el aire la
            // metralleta chica en vez del cañon grande, justo lo opuesto
            // de "se ve desde cualquier zoom" que pide el comentario de
            // arriba. Se busca la torreta del cañon por nombre, sin
            // adivinar.
            var turretPivotT = transform.Find("TurretMount/TurretPivot");
            var turret = turretPivotT != null ? turretPivotT.GetComponent<TurretWeapon>() : GetComponentInChildren<TurretWeapon>(true);
            if (turret == null) return;
            var t = turret.transform;
            if (t.parent == null) return;

            t.SetParent(null, true);
            var flier = t.gameObject.AddComponent<DetachedTurretFlight>();
            flier.Conservar = TryGetComponent<SP.Tropa.FotoDeSoldado>(out _);
            flier.Launch();
        }

        // Orden de asignación automática: pasajero antes que artillero, para
        // que ese asiento quede libre si el jugador quiere pasarse ahí (2).
        static readonly VehicleSeatRole[] AllRoles =
        {
            VehicleSeatRole.Driver, VehicleSeatRole.Passenger1, VehicleSeatRole.Passenger2, VehicleSeatRole.Gunner
        };

        readonly Dictionary<VehicleSeatRole, Soldier> seats = new Dictionary<VehicleSeatRole, Soldier>();
        readonly Dictionary<Soldier, Coroutine> mountAnimations = new Dictionary<Soldier, Coroutine>();
        readonly Dictionary<Soldier, Vector3> mountTrueScale = new Dictionary<Soldier, Vector3>();
        // Escala del soldado al subir, para devolversela al bajar. mountTrueScale no sirve para eso: la animacion de
        // subida la borra al terminar, y en Edit mode ni se llena.
        readonly Dictionary<Soldier, Vector3> escalaAlSubir = new Dictionary<Soldier, Vector3>();

        public bool IsMountAnimating(Soldier soldier) => mountAnimations.ContainsKey(soldier);

        // Feedback de color: el chasis se pone un poco más oscuro/saturado
        // cuando tiene gente adentro, y vuelve a su color de base al vaciarse.
        Renderer[] chassisRenderers;
        // BUG REAL ("el material del tanque esta roto"): baseColor salia del PRIMER renderer (el cubo gris 0,5 del blockout) y se
        // aplicaba a TODOS: los meshes del trimsheet (color blanco = la textura tal cual) quedaban multiplicados por gris 0,5 y por
        // el oscurecimiento de ocupado/danado: el tanque se veia casi negro. Las UV y la textura estaban bien. Ahora cada renderer
        // oscurece desde SU color, y el rombo del tanque (un Unlit propio) ya no se tine.
        Color[] baseColors;
        Color baseColor;
        bool colorCached;

        // Antes de retirar de la escena unos restos: los materiales clonados no se liberan solos.
        public void LiberarMateriales()
        {
            if (chassisRenderers != null && colorCached)
                foreach (var r in chassisRenderers) if (r != null && r.sharedMaterial != null) Soltar(r.sharedMaterial);
            if (diamondMaterial != null) Soltar(diamondMaterial);
        }

        static void Soltar(Material m) { if (Application.isPlaying) Destroy(m); else DestroyImmediate(m); }

        static readonly List<Renderer> todosLosDibujos = new List<Renderer>(256), lista = new List<Renderer>(256);
        static readonly Dictionary<Material, Material> copias = new Dictionary<Material, Material>();

        void CacheColorIfNeeded()
        {
            if (colorCached) return;
            colorCached = true;
            GetComponentsInChildren(todosLosDibujos);
            lista.Clear();
            foreach (var r in todosLosDibujos)
            {
                if (r == null || r.sharedMaterial == null) continue;
                if (EsDelRombo(r.transform)) continue;
                if (r.name.StartsWith(DesgasteVisual.Prefijo, StringComparison.Ordinal)) continue;   // las manchas y el fuego no se tiñen con el equipo
                lista.Add(r);
            }
            chassisRenderers = lista.ToArray();
            baseColors = new Color[chassisRenderers.Length];
            // Una copia por material de origen y por vehiculo (antes, una por pieza): el tinte sigue siendo de cada vehiculo.
            copias.Clear();
            for (int i = 0; i < chassisRenderers.Length; i++)
            {
                var r = chassisRenderers[i];
                var origen = r.sharedMaterial;
                if (!copias.TryGetValue(origen, out var copia)) copias[origen] = copia = new Material(origen);
                r.sharedMaterial = copia;
                baseColors[i] = SP.Presentation.SafeMaterial.LeerColor(copia, Color.white);
            }
            copias.Clear(); todosLosDibujos.Clear(); lista.Clear();
            if (chassisRenderers.Length > 0 && chassisRenderers[0].sharedMaterial != null) baseColor = SP.Presentation.SafeMaterial.LeerColor(chassisRenderers[0].sharedMaterial, Color.white);
        }

        public void RefreshOccupancyColor()
        {
            CacheColorIfNeeded();
            if (chassisRenderers != null && chassisRenderers.Length > 0)
            {
                for (int i = 0; i < chassisRenderers.Length; i++)
                {
                    if (chassisRenderers[i] == null || chassisRenderers[i].sharedMaterial == null) continue;   // el vehiculo ligero destruye el montaje del canon despues de cachear
                    SP.Presentation.SafeMaterial.PonerColor(chassisRenderers[i].sharedMaterial, seats.Count > 0 ? Color.Lerp(baseColors[i], Color.black, 0.28f) : baseColors[i]);
                }
            }

            PintarElRombo();
            var minimapIcon = SP.Presentation.MinimapIcon.BuscarPorTarget(transform);
            if (minimapIcon != null) minimapIcon.RepintarPorEquipo(true);
        }

        // Bug #417 ("se rompio la geometria del coche enemigo"): las camionetas y tanques enemigos de la Huida no llevan tripulacion (seats vacio), asi que su rombo
        // quedaba en el gris de "vehiculo vacio": un cubo blanco enorme flotando sobre el coche (el rombo mantiene su tamaño en pantalla). Un vehiculo del bando
        // enemigo se marca de rojo aunque nadie lo ocupe.
        void PintarElRombo()
        {
            if (diamondMaterial != null)
            {
                Color diamondTarget = Bando == SP.Combat.TeamId.Enemy ? SP.Presentation.DiamondGizmo.ColorEnemigo : SP.Presentation.DiamondGizmo.ColorVacio;
                if (seats.Count > 0)
                {
                    bool hasAllied = false;
                    bool hasEnemy = false;
                    foreach (var s in seats.Values)
                    {
                        if (s == null) continue;   // ocupante destruido: no cuenta (y no debe romper el rombo)
                        if (s.Team == SP.Combat.TeamId.Player) hasAllied = true;
                        if (s.Team == SP.Combat.TeamId.Enemy) hasEnemy = true;
                    }
                    if (hasAllied && hasEnemy) diamondTarget = SP.Presentation.DiamondGizmo.ColorMixto;
                    else if (hasAllied) diamondTarget = SP.Presentation.DiamondGizmo.ColorAliado;
                    else if (hasEnemy) diamondTarget = SP.Presentation.DiamondGizmo.ColorEnemigo;
                }
                // Rendido y en reparacion: se pide cuidarlo, no puede verse como enemigo.
                var rep = SP.Operacion.ReparacionDeTanque.Activa;
                if (rep != null && rep.Tanque == this) diamondTarget = new Color(1f, 0.72f, 0.15f, 1f);
                diamondMaterial.color = diamondTarget;
                if (diamondMaterial.HasProperty("_BaseColor")) diamondMaterial.SetColor("_BaseColor", diamondTarget);
            }
        }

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
        List<Soldier> ocupantes;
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

        Collider colliderPrincipal;
        Collider ColliderPrincipal()
        {
            if (colliderPrincipal == null)
                foreach (var c in GetComponentsInChildren<Collider>(true))
                    if (!c.isTrigger) { colliderPrincipal = c; break; }
            return colliderPrincipal;
        }

        // El punto del casco mas cercano (sobre la superficie, sin el margen).
        public Vector3 PuntoDelCasco(Vector3 desde)
        {
            var col = ColliderPrincipal();
            return col != null ? col.PuntoMasCercano(desde) : transform.position;
        }

        public Vector3 ClosestBoardingPoint(Vector3 desde)
        {
            var col = ColliderPrincipal();
            if (col == null) return transform.position;

            var puntoEnCaja = col.PuntoMasCercano(desde);
            // ClosestPoint devuelve un punto SOBRE la superficie (o adentro
            // si 'desde' ya estaba adentro) -- se empuja hacia afuera en la
            // direccion desde el centro del collider, para que el destino
            // de caminata quede fuera del casco y no justo pegado a él.
            var centro = col.bounds.center;
            var dir = puntoEnCaja - centro;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) dir = -transform.forward;
            dir.Normalize();
            var destino = puntoEnCaja + dir * margenAbordaje;
            destino.y = desde.y;
            return destino;
        }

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

        public bool Mount(Soldier soldier, VehicleSeatRole? preferredRole = null, bool instantaneo = false)
        {
            // BUG REAL: esto no chequeaba vida. Un muerto se montaba
            // igual (devolvia true, sumaba al conteo de ocupantes) porque
            // nada en el camino de Mount() miraba Health.IsAlive -- cada
            // llamador (el auto-mount de EnterVehicle, IssueMountOrder,
            // etc.) tenia que acordarse de filtrar por su cuenta, y no
            // todos lo hacian. La guarda va aca, en la fuente unica, para
            // que ningun camino futuro pueda repetir el olvido.
            if (soldier == null || IsDestroyed || soldier.Health == null || !soldier.Health.IsAlive) return false;
            if (!PuedeAbordar(soldier)) return false;   // ronda 13: un tanque enemigo no se aborda
            foreach (var kv in seats) if (kv.Value == soldier) return false; // ya está adentro
            if (SP.Red.CoopDeCampana.AsientoEnRed(this, soldier, preferredRole, false)) return false;   // invitado: lo sienta el anfitrion

            VehicleSeatRole role;
            if (preferredRole.HasValue && IsSeatFree(preferredRole.Value))
            {
                role = preferredRole.Value;
            }
            else
            {
                var free = FirstFreeSeat();
                if (free == null) return false;
                role = free.Value;
            }

            seats[role] = soldier; ocupantes = null;

            var brain = soldier.Brain;
            bool esJugador = brain != null && brain.IsPossessedByPlayer;
            if (brain != null) { brain.enabled = false; brain.MontadoEnVehiculo = true; }

            // Pedido explicito: un log legible de quien ocupa que asiento
            // de que vehiculo -- distinto segun sea el jugador (cambia de
            // camara, es la accion mas visible) o un aliado que sube por
            // su cuenta (orden de montaje, auto-mount). GameObject.name
            // (no solo DisplayName) porque el pedido explicito fue
            // "gameobject" -- para poder ubicar la instancia exacta en la
            // jerarquia si hace falta, no solo el nombre de fantasía.
            SP.Core.GameLog.Line(esJugador
                ? $"Usuario ocupó el asiento {RoleLabelEs(role)} del vehículo {gameObject.name}"
                : $"El aliado {soldier.DisplayName} se subió al vehículo {gameObject.name} como {RoleLabelEs(role)}");

            // Pedido explicito: una animacion real al subir, no el
            // desaparecer instantaneo de antes. En Play mode el soldado
            // se acerca al vehiculo y se achica hasta desaparecer; recien
            // ahi se desactiva. En Edit mode (la suite headless corre
            // Mount() sin Play) StartCoroutine no funciona -- se mantiene
            // el camino sincronico de siempre para no romper esos tests.
            if (!escalaAlSubir.ContainsKey(soldier)) escalaAlSubir[soldier] = soldier.transform.localScale;
            if (Application.isPlaying && !instantaneo)
            {
                if (!mountTrueScale.ContainsKey(soldier)) mountTrueScale[soldier] = soldier.transform.localScale;

                if (mountAnimations.TryGetValue(soldier, out var existingCo) && existingCo != null)
                {
                    StopCoroutine(existingCo);
                    soldier.transform.localScale = mountTrueScale[soldier];
                }

                mountAnimations[soldier] = StartCoroutine(PlayMountAnimation(soldier, role));
            }
            else
            {
                var agent = soldier.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
                {
                    agent.ResetPath();
                    agent.enabled = false;
                }
                soldier.gameObject.SetActive(false);
            }

            RefreshOccupancyColor();
            return true;
        }

        readonly Dictionary<Soldier, Transform> padreAnterior = new Dictionary<Soldier, Transform>();

        const float MountAnimationSeconds = 0.35f;

        Vector3 MountOffsetFor(VehicleSeatRole role) => DismountOffsetFor(role) * 0.4f;

        IEnumerator PlayMountAnimation(Soldier soldier, VehicleSeatRole role)
        {
            var startPos = soldier.transform.position;
            var startScale = mountTrueScale[soldier];

            // Metralleta ("de arriba"): pedido explicito -- a diferencia
            // del conductor y el cañon (van ADENTRO del casco, por eso se
            // esconden), el artillero de la metralleta esta de pie,
            // visible, asomando por la escotilla. No se achica ni
            // desaparece: camina/sube hasta el punto de pie y se queda
            // ahi visible, colgado del CHASIS (transform, para seguir al
            // tanque al andar) y no de MetralletaPivot -- ese gira con la
            // punteria, y colgarlo de ahi lo haria inclinarse con el cañon
            // cada vez que alguien apunta.
            if (role == VehicleSeatRole.Passenger1)
            {
                // BUG REAL: SwitchSeat (PlayerInputDriver) desactiva el
                // GameObject del soldado ANTES de llamar a Mount, asumiendo
                // que esta rama lo va a reactivar como cualquier otro
                // asiento -- pero esta rama nunca toca SetActive porque
                // asume que el soldado YA esta visible (el caso normal:
                // caminar hasta el vehiculo estando activo). Sin esto, subir
                // a la metralleta desde OTRO asiento del mismo vehiculo
                // dejaba al artillero invisible para siempre.
                soldier.gameObject.SetActive(true);
                var standPoint = transform.Find("MetralletaStandPoint");
                var startRot = soldier.transform.rotation;
                float tMg = 0f;
                while (tMg < MountAnimationSeconds)
                {
                    if (soldier == null) yield break;
                    if (RoleOf(soldier) == null)
                    {
                        mountAnimations.Remove(soldier);
                        mountTrueScale.Remove(soldier);
                        yield break;
                    }
                    tMg += Time.deltaTime;
                    float kMg = Mathf.Clamp01(tMg / MountAnimationSeconds);
                    float easedMg = 1f - (1f - kMg) * (1f - kMg);
                    Vector3 targetPosMg = standPoint != null ? standPoint.position : transform.position + MountOffsetFor(role);
                    Quaternion targetRotMg = standPoint != null ? standPoint.rotation : transform.rotation;
                    soldier.transform.position = Vector3.Lerp(startPos, targetPosMg, easedMg);
                    soldier.transform.rotation = Quaternion.Slerp(startRot, targetRotMg, easedMg);
                    yield return null;
                }
                if (soldier == null) yield break;
                if (RoleOf(soldier) == null)
                {
                    mountAnimations.Remove(soldier);
                    mountTrueScale.Remove(soldier);
                    yield break;
                }
                // BUG REAL: colgarlo directo del chasis (transform) con una
                // simple contra-escala arreglaba el TAMAÑO en el instante de
                // subir, pero no el andar/girar despues -- el chasis tiene
                // escala NO uniforme (2.2/1.4/3.6), y con una rotacion local
                // no identidad (la de standPoint) entre medio, escala no
                // uniforme + rotacion no conmutan: el resultado es una
                // MATRIZ CON SHEAR, no un cuerpo rigido. Se nota poco en un
                // caño de cañon (simetrico) pero mucho en un cuerpo humano
                // (se ve estirado/retorcido en cuanto el tanque gira).
                // La solucion real es un "carrito" intermedio con escala
                // uniforme (1,1,1) colgado del chasis en la posicion del
                // punto de pie: shear y rotacion SI conmutan con escala
                // uniforme, asi que lo que cuelgue de el rota rigido.
                if (standPoint != null)
                {
                    var carrito = ObtenerOCrearCarritoDeParado(standPoint);
                    // Se recuerda de quien colgaba para devolverlo ahi al bajar
                    // (antes quedaba suelto en la raiz de la escena).
                    if (soldier.transform.parent != carrito) padreAnterior[soldier] = soldier.transform.parent;
                    soldier.transform.SetParent(carrito, false);
                    soldier.transform.localPosition = Vector3.zero;
                    soldier.transform.localRotation = Quaternion.identity;
                    soldier.transform.localScale = startScale;
                }
                // Bug #42 (14/12): "hay un soldado encima del tanque". El artillero de la metralleta quedaba de pie SOBRE el casco
                // (feet a 1,3 m del origen). En un TANQUE el tirador va dentro de la escotilla: se oculta el cuerpo (la metralleta y el
                // fuego siguen funcionando); en vehiculos abiertos (camioneta, todoterreno) se sigue viendo asomado como antes.
                if (EsTanque) soldier.SetBodyVisible(false);
                mountAnimations.Remove(soldier);
                mountTrueScale.Remove(soldier);
                yield break;
            }

            float t = 0f;
            while (t < MountAnimationSeconds)
            {
                // Si en el medio lo bajaron (Dismount, o el vehiculo se
                // destruyo y expulso a todos) cortar aca y devolverle la
                // escala real: RoleOf devuelve null apenas Dismount() lo
                // saca de seats, ANTES de reposicionarlo -- sin este
                // chequeo, la corutina seguiria de largo y le pisaria la
                // posicion que Dismount le puso, para terminar
                // desactivandolo (invisible) a alguien que se acababa de
                // bajar y deberia seguir de pie afuera.
                if (soldier == null) yield break;
                if (RoleOf(soldier) == null) 
                { 
                    soldier.transform.localScale = startScale; 
                    mountAnimations.Remove(soldier);
                    mountTrueScale.Remove(soldier);
                    yield break; 
                }
                Vector3 targetPos = transform.position + MountOffsetFor(role);
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / MountAnimationSeconds);
                // Ease-out: rapido al principio, se frena justo antes de
                // desaparecer -- un lerp lineal se sentia mecanico para
                // algo tan corto.
                float eased = 1f - (1f - k) * (1f - k);
                soldier.transform.position = Vector3.Lerp(startPos, targetPos, eased);
                soldier.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, eased);
                yield return null;
            }

            if (soldier == null) yield break;
            // Restaura la escala ANTES de desactivar: Dismount() no la
            // toca, asi que si quedara en cero el soldado reapareceria
            // invisible la proxima vez que se baje.
            soldier.transform.localScale = startScale;
            var agentMount = soldier.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agentMount != null && agentMount.isActiveAndEnabled && agentMount.isOnNavMesh)
            {
                agentMount.ResetPath();
                agentMount.enabled = false;
            }
            soldier.gameObject.SetActive(false);
            
            mountAnimations.Remove(soldier);
            mountTrueScale.Remove(soldier);
        }

        const string NombreCarritoDeParado = "MetralletaStandCarrier";
        Transform carritoDeParado;

        // Carrito con escala uniforme (1,1,1) colgado del chasis en la
        // posicion/rotacion del punto de pie: ver el comentario en
        // PlayMountAnimation sobre por que hace falta (shear al girar).
        // Idempotente: se crea una sola vez y se reutiliza.
        Transform ObtenerOCrearCarritoDeParado(Transform standPoint)
        {
            if (carritoDeParado != null) return carritoDeParado;
            var existente = transform.Find(NombreCarritoDeParado);
            if (existente != null) { carritoDeParado = existente; return carritoDeParado; }

            var go = new GameObject(NombreCarritoDeParado);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = standPoint.localPosition;
            go.transform.localRotation = standPoint.localRotation;
            var chassisScale = transform.localScale;
            go.transform.localScale = new Vector3(
                1f / (Mathf.Abs(chassisScale.x) > 0.0001f ? chassisScale.x : 1f),
                1f / (Mathf.Abs(chassisScale.y) > 0.0001f ? chassisScale.y : 1f),
                1f / (Mathf.Abs(chassisScale.z) > 0.0001f ? chassisScale.z : 1f));
            carritoDeParado = go.transform;
            return carritoDeParado;
        }

        // Baja a un soldado y lo reaparece junto al vehículo.
        public bool Dismount(Soldier soldier)
        {
            VehicleSeatRole? foundRole = null;
            foreach (var kv in seats) if (kv.Value == soldier) { foundRole = kv.Key; break; }
            if (foundRole == null) return false;
            if (soldier != null && SP.Red.CoopDeCampana.AsientoEnRed(this, soldier, null, true)) return true;

            seats.Remove(foundRole.Value); ocupantes = null;
            // Ocupante destruido mientras estaba a bordo: se libera el asiento y no se lo reposiciona (SetActive sobre un
            // objeto destruido lanzaba excepcion y OnDestroyed del vehiculo quedaba a medias).
            if (soldier == null) { RefreshOccupancyColor(); return false; }

            soldier.gameObject.SetActive(true);
            if (EsTanque) soldier.SetBodyVisible(true);   // bug #42: vuelve a verse al bajar
            // El artillero de la metralleta quedo colgado del chasis
            // (transform) para seguir al tanque de pie y visible -- hay
            // que soltarlo antes de reposicionarlo, o se queda pegado al
            // tanque para siempre (siguiendolo incluso ya "afuera").
            // worldPositionStays=true porque la posicion de mundo actual
            // no importa: dos lineas mas abajo se pisa con el offset de
            // desmontaje de todas formas.
            if (soldier.transform.parent == transform || soldier.transform.parent == carritoDeParado)
            {
                padreAnterior.TryGetValue(soldier, out var padre);
                soldier.transform.SetParent(padre, true);
                padreAnterior.Remove(soldier);
            }
            // Se devuelve la escala que tenia al subir, no (1,1,1) fijo: los soldados del juego estan en 1, pero el cubo de
            // la suite headless (P_Soldier_Base) lleva su altura en la escala (0,9 x 1,6 x 0,9) y quedaba de 1 m de alto despues
            // de cada bajada -- con los pies 0,30 por encima del piso y las alturas de tiro corridas en todas las fases siguientes.
            soldier.transform.localScale = escalaAlSubir.TryGetValue(soldier, out var escala) ? escala : Vector3.one;
            escalaAlSubir.Remove(soldier);
            // Antes todos bajaban exactamente al mismo punto (derecha del
            // chasis), sin importar el asiento -- con varios ocupantes
            // quedaban superpuestos o dentro del chasis. Cada asiento
            // baja por su propio costado.
            var destinoBajada = transform.position + DismountOffsetFor(foundRole.Value);
            // Ronda 13 (punto 11): la tripulacion que sale de un tanque tiene que caer sobre la malla de navegacion (si no, queda
            // dentro de un muro/roca y su cerebro no puede moverse ni apuntar) y con el cerebro reiniciado para que combata.
            //
            // BUG REAL ("al salir del tanque quedas enterrado"): antes se
            // adoptaba tambien la ALTURA que devuelve SamplePosition -- pero
            // esa altura es la del nodo de malla horneado mas cercano en un
            // radio de 4 m, que con un chasis grande de por medio puede ser
            // un nodo de OTRO lado (una rampa, un pozo, un techo) a una
            // altura totalmente distinta a la del piso real bajo el tanque.
            // Con el soldado ya teletransportado ahi abajo, ApoyoEnElPiso
            // (que tira el rayo HACIA ABAJO desde su propia cabeza) nunca
            // podia encontrar el piso real si este quedaba POR ARRIBA del
            // punto de partida -- de ahi "enterrado" sin forma de corregirse
            // solo. La altura del VEHICULO es la referencia confiable (esta
            // parado sobre el terreno real ahora mismo): solo se toma X/Z
            // del muestreo de malla, para no bajar dentro de una roca/pared.
            if (UnityEngine.AI.NavMesh.SamplePosition(destinoBajada, out var golpeNav, 4f, UnityEngine.AI.NavMesh.AllAreas))
                destinoBajada = new Vector3(golpeNav.position.x, transform.position.y, golpeNav.position.z);
            soldier.transform.position = destinoBajada;
            soldier.transform.rotation = transform.rotation;
            // El muestreo del NavMesh da una posicion aproximada (la malla
            // horneada no es identica a la geometria real): sin este apoyo,
            // el soldado quedaba levemente hundido o flotando al bajar, y
            // como ApoyoEnElPiso.ApoyarATodos() solo corre una vez al
            // iniciar la partida, nadie lo corregia despues -- de ahi que
            // moverse despues de bajar del tanque se sintiera roto.
            SP.Core.ApoyoEnElPiso.Apoyar(soldier.transform);

            if (soldier.Brain != null) soldier.Brain.ReactivarNavegacion();

            var brain = soldier.Brain;
            if (brain != null) { brain.enabled = true; brain.MontadoEnVehiculo = false; }
            RefreshOccupancyColor();
            return true;
        }

        // Un soldado destruido (Destroy) estando a bordo dejaba su asiento ocupado para siempre.
        List<VehicleSeatRole> asientosAPurgar;
        void PurgarOcupantesDestruidos()
        {
            if (seats.Count == 0) return;
            foreach (var kv in seats)
                if (kv.Value == null) (asientosAPurgar ??= new List<VehicleSeatRole>()).Add(kv.Key);
            if (asientosAPurgar == null || asientosAPurgar.Count == 0) return;
            foreach (var r in asientosAPurgar) { seats.Remove(r); ocupantes = null; }
            asientosAPurgar.Clear();
            RefreshOccupancyColor();
        }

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
            if (diamondMarker != null)
            {
                var cam = SP.Core.CamaraPrincipal.Actual;
                if (cam != null)
                {
                    diamondMarker.transform.rotation = cam.transform.rotation;
                    // Pulido de UI: con la camara RTS casi encima del tanque el rombo se veia gigante y tapaba el HUD;
                    // por debajo de 20 m se achica en proporcion a la distancia (piso 0.4) y de ahi para arriba queda igual.
                    float dist = Vector3.Distance(cam.transform.position, diamondMarker.transform.position);
                    // Bug #377 (2026-11-08: "su rombo enemigo no se ve"): los vehiculos ENEMIGOS lejanos (camionetas a 80-150 m) tenian el rombo de 0,62 m
                    // fijo y desaparecia; ahora crece con la distancia hasta x4 (se ve a lo lejos igual que el de los soldados enemigos).
                    float tope = Bando == SP.Combat.TeamId.Enemy ? 4f : 1f;
                    float k = 0.62f * Mathf.Clamp(dist / 20f, 0.4f, tope);   // 0.62 = tamano base de CrearCara
                    // El casco del tanque esta escalado y no uniforme (~1.4 x 1.7 x 1.4): se compensa para que el rombo mida lo mismo que el de los soldados.
                    var ps = transform.lossyScale;
                    diamondMarker.transform.localScale = new Vector3(k / Mathf.Max(0.01f, ps.x), k / Mathf.Max(0.01f, ps.y), k / Mathf.Max(0.01f, ps.z));
                }
                // Bug #057: "veo el rombo mio, que molesta": yendo a bordo (en primera/tercera persona) el rombo del propio
                // vehiculo flotaba arriba de la mira. Solo se ve desde afuera o en RTS.
                var drv = SP.Player.PlayerInputDriver.Activo;
                var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
                bool aBordo = yo != null && RoleOf(yo) != null
                    && !(SP.CameraSystem.CameraRig.Instance != null && SP.CameraSystem.CameraRig.Instance.Mode == SP.CameraSystem.ControlMode.Rts);
                diamondMarker.SetActive(!IsDestroyed && !aBordo);
            }
        }

        // Intercambia los asientos de DOS ocupantes (el jugador que pide un
        // asiento ocupado por un aliado, y el aliado que pasa al asiento que
        // el jugador libero). Los baja a los dos y los vuelve a montar cada
        // uno en el asiento del otro, por el mismo camino de siempre, asi que
        // el que queda de pie en la metralleta se cuelga del chasis, el que
        // va adentro se esconde, y los Brain quedan apagados como corresponde.
        // Devuelve false sin tocar nada si alguno no esta a bordo o esta a
        // mitad de la animacion de subir.
        public bool SwapSeats(Soldier a, Soldier b)
        {
            if (a == null || b == null || a == b) return false;
            var roleA = RoleOf(a);
            var roleB = RoleOf(b);
            if (roleA == null || roleB == null) return false;
            if (IsMountAnimating(a) || IsMountAnimating(b)) return false;
            if (SP.Red.CampanaEnRed.EsDeOtroJugador(b)) return false;   // no se le saca el asiento a otra persona
            if (SP.Red.CoopDeCampana.AsientoEnRed(this, a, roleB, false)) return true;

            Dismount(a);
            Dismount(b);
            a.gameObject.SetActive(false);
            b.gameObject.SetActive(false);
            Mount(a, roleB.Value);
            Mount(b, roleA.Value);

            SP.Core.GameLog.Line($"{a.DisplayName} y {b.DisplayName} intercambian asiento en {gameObject.name}: {RoleLabelEs(roleB.Value)} <-> {RoleLabelEs(roleA.Value)}");
            return true;
        }

        // Pasa a un ocupante a OTRO asiento, que tiene que estar libre. Es el
        // mismo camino que SwapSeats (bajar y volver a montar), asi que el que
        // queda de pie en la metralleta se cuelga del chasis y los demas se
        // esconden, sin dejar un Brain encendido ni el soldado a mitad de
        // camino. Devuelve false sin tocar nada si no esta a bordo o el
        // asiento esta ocupado.
        public bool MoveToSeat(Soldier soldier, VehicleSeatRole role)
        {
            if (soldier == null || RoleOf(soldier) == null || !IsSeatFree(role)) return false;
            if (IsMountAnimating(soldier)) return false;
            if (SP.Red.CoopDeCampana.AsientoEnRed(this, soldier, role, false)) return true;
            Dismount(soldier);
            soldier.gameObject.SetActive(false);
            return Mount(soldier, role);
        }

        // Un costado y una distancia distinta por asiento: conductor a la
        // izquierda, artillero a la derecha, pasajeros atras a cada lado
        // -- para que cuatro ocupantes bajando a la vez no terminen los
        // cuatro en el mismo punto ni adentro del chasis.
        //
        // BUG REAL: los 2.5/2 m de antes eran fijos, tuneados para un
        // vehiculo mas chico que el tanque -- con un chasis real mas ancho
        // que eso, el punto de bajada caia DENTRO del propio collider solido
        // del vehiculo, y todo lo que viene despues (muestreo de NavMesh,
        // apoyo al piso) arranca de un punto ya invalido. Igual que
        // ClosestBoardingPoint (para SUBIR), la mitad real del casco +
        // el mismo margen de abordaje garantiza que el punto de BAJADA
        // tambien quede afuera del casco, sea cual sea su tamaño.
        Vector3 DismountOffsetFor(VehicleSeatRole role)
        {
            float mitadAncho = 2.5f, mitadLargo = 2f;
            var col = ColliderPrincipal();
            if (col != null)
            {
                var ext = col.bounds.extents;
                mitadAncho = ext.x + margenAbordaje;
                mitadLargo = ext.z + margenAbordaje;
            }
            switch (role)
            {
                case VehicleSeatRole.Driver: return -transform.right * mitadAncho;
                case VehicleSeatRole.Gunner: return transform.right * mitadAncho;
                case VehicleSeatRole.Passenger1: return -transform.right * mitadAncho - transform.forward * mitadLargo;
                case VehicleSeatRole.Passenger2: return transform.right * mitadAncho - transform.forward * mitadLargo;
                default: return transform.right * mitadAncho;
            }
        }

        public VehicleSeatRole? RoleOf(Soldier soldier)
        {
            foreach (var kv in seats) if (kv.Value == soldier) return kv.Key;
            return null;
        }

        // Gunner pasa de "torreta" a "cañón" y Passenger1 de "tripulante" a
        // "metralleta": pedido explicito ("ahora es cañon y metralleta y
        // conductor") -- el tanque tiene DOS armas montadas distintas
        // (TurretPivot=cañón, MetralletaPivot=metralleta) y el log tiene
        // que nombrar la que corresponde, no una etiqueta generica que las
        // mezclaba.
        static string RoleLabelEs(VehicleSeatRole role) => role switch
        {
            VehicleSeatRole.Driver => "conductor",
            VehicleSeatRole.Gunner => "cañón",
            VehicleSeatRole.Passenger1 => "metralleta",
            _ => "tripulante",
        };

        // Lo usa el HUD (VehicleStatusView) para mostrar la lista completa
        // de puestos ocupados, no solo el del jugador: seats es privado a
        // proposito (nadie de afuera deberia mutarlo), esto es la unica
        // puerta de lectura por asiento.
        public IReadOnlyList<VehicleSeatRole> AllSeatRoles => AllRoles;
        public Soldier SoldierInSeat(VehicleSeatRole role) => seats.TryGetValue(role, out var s) ? s : null;
    }
}
