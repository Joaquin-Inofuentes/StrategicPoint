using UnityEngine;
using SP.Core;

namespace SP.Combat
{
    // Única responsabilidad: llevar la cuenta de puntos de vida y avisar
    // cuando cambian o llegan a cero. No sabe que existe una barra de vida,
    // ni un sonido, ni una animación.
    [DisallowMultipleComponent]
    public class Health : MonoBehaviour
    {
        [SerializeField] int maxHealth = 100;

        public int MaxHealth => maxHealth;
        public int Current { get; private set; }
        public bool IsAlive => Current > 0;
        public int ActorId { get; private set; }

        // Pedido explicito del usuario: "pasado 3 segundos despues de
        // accion se empieza a curar automaticamente". "Accion" = el ultimo
        // golpe recibido -- el mismo gatillo que ya usa LastAttackerId.
        // Curarse a full de un tiro no es el objetivo (eso ya lo hace
        // Heal() para revivir o para un botiquin): esto es una regeneracion
        // LENTA que premia salir del tiroteo, no un boton de vida infinita
        // en medio del combate.
        //
        // En SEGUNDOS de dt acumulado, no Time.time: los mismos timers de
        // WeaponHolder (cooldownTimer, reloadTimer) usan este patron para
        // poder simularse a mano en la suite headless (SimStep/SimulateSeconds),
        // que corre en Edit mode con Time.time congelado.
        public const float SegundosSinDanoParaRegenerar = 9f;
        // El tutorial de CURAR la apaga: si el herido se regenera solo, el medico no tiene nada que hacer.
        public static bool RegeneracionPermitida = true;
        const float VidaPorSegundoRegenerando = 12f;

        // Arranca ya "afuera de combate": un soldado recien creado o recien
        // revivido no tiene por que esperar 3 s de gracia si por algun
        // motivo nace sin la vida llena.
        float segundosSinDano = SegundosSinDanoParaRegenerar;
        float regenAcumulada;

        // Verificable desde afuera (tests, UI) sin depender de leer el
        // Current dos frames seguidos para inferirlo.
        public bool IsRegenerating { get; private set; }

        // Quien pego el ultimo golpe. Sirve para atribuir la baja (¿la
        // hice yo o mi escuadra?) y para señalar a quien te mato durante
        // la camara de muerte -- que es justo lo que el jugador mas quiere
        // saber en ese momento.
        public int LastAttackerId { get; private set; } = -1;

        // Ronda 12: avisa a la presentacion que un caido volvio a la vida (el cuerpo se habia ocultado 2 s despues de morir y
        // nada lo volvia a mostrar: el aliado revivido quedaba invisible). Solo se dispara al pasar de muerto a vivo.
        public event System.Action Revivido;
        bool estuvoVivo;

        // Paso el tiempo de auxilio: ya no se lo puede reanimar. Solo un Initialize (soldado nuevo) lo borra.
        public bool MuerteDefinitiva { get; private set; }
        public int Vueltas { get; private set; }   // veces que volvio a la vida: distingue una caida de la siguiente
        public void MorirDeVerdad() { if (!IsAlive) MuerteDefinitiva = true; }
        public void PermitirAuxilio() => MuerteDefinitiva = false;   // vuelve en el punto de control o en el rescate

        // Restaura la vida exacta (cargar partida / volver a un bug): 0 = muerto, >0 = vivo con esa vida (revive si estaba muerto).
        public void RestaurarVida(int actual)
        {
            if (actual <= 0) { if (Current > 0) Ejecutar(-1, false); return; }
            if (Current <= 0) Initialize(ActorId, maxHealth);
            Current = Mathf.Clamp(actual, 1, maxHealth);
        }

        // Cliente en red: copia la vida que decidio el anfitrion, sin eventos.
        public void Replicar(int actual) => Current = Mathf.Clamp(actual, 0, maxHealth);

        // C2 (2026-12-14): vida escalada por la dificultad, idempotente. Se recuerda a que maximo y con que factor se escalo: si alguien
        // vuelve a inicializar con OTRO valor (pesado, perro, refuerzo clonado) el vigilante lo detecta y escala de nuevo desde la base.
        public int MaxEscalado { get; private set; }
        public float KEscalado { get; private set; } = 1f;
        public int VidaBase => KEscalado > 0f && MaxEscalado > 0 && MaxEscalado == maxHealth ? Mathf.Max(1, Mathf.RoundToInt(maxHealth / KEscalado)) : maxHealth;
        public void EscalarMaximo(int nuevoMax, float k)
        {
            nuevoMax = Mathf.Max(1, nuevoMax);
            float fr = maxHealth > 0 ? Mathf.Clamp01((float)Current / maxHealth) : 1f;
            maxHealth = nuevoMax;
            if (Current > 0) Current = Mathf.Clamp(Mathf.RoundToInt(nuevoMax * fr), 1, nuevoMax);
            MaxEscalado = nuevoMax; KEscalado = k;
        }

        public void Initialize(int actorId, int max)
        {
            bool revive = estuvoVivo && Current <= 0 && max > 0;
            ActorId = actorId;
            maxHealth = max;
            Current = max;
            // Revivir (HeadlessTestRunner y AutoDemoRunner llaman Initialize()
            // para esto) tiene que borrar tambien quien te mato la vez
            // anterior: si no, un soldado recien revivido queda con
            // LastAttackerId apuntando al verdugo de su muerte ANTERIOR hasta
            // que alguien le pegue de nuevo en esta vida.
            LastAttackerId = -1;
            MurioPorLaCabeza = false;
            segundosSinDano = SegundosSinDanoParaRegenerar;
            regenAcumulada = 0f;
            IsRegenerating = false;
            estuvoVivo = max > 0;
            MuerteDefinitiva = false;
            if (revive) { Vueltas++; Revivido?.Invoke(); }
        }

        // Llamado una vez por frame desde WorldSimulationDriver.Step, igual
        // que WeaponHolder.Tick -- el mismo camino de simulacion que corre
        // por igual el juego real y la suite headless (SimStep).
        public void Tick(float dt)
        {
            if (!IsAlive || !SP.Red.Sesion.TengoAutoridad) return;

            segundosSinDano += dt;

            if (Current >= maxHealth || segundosSinDano < SegundosSinDanoParaRegenerar || !RegeneracionPermitida)
            {
                IsRegenerating = false;
                regenAcumulada = 0f;
                return;
            }

            IsRegenerating = true;
            regenAcumulada += VidaPorSegundoRegenerando * dt;

            // Cura de a puntos enteros (Heal() ya descarta amount<=0, y un
            // HealedEvent por fraccion de punto no dice nada util). El
            // resto se guarda para el proximo tick en vez de perderse.
            int puntos = Mathf.FloorToInt(regenAcumulada);
            if (puntos <= 0) return;
            regenAcumulada -= puntos;
            Heal(puntos);

            // BUG REAL medido con la propia suite: si esta cura llega
            // justo al maximo, IsRegenerating se quedaba en true un tick
            // de mas -- el que curo, no el siguiente -- porque arriba se
            // pone en true ANTES de curar y nada lo baja despues en el
            // mismo Tick. SimulateUntil corta apenas ve el maximo, sin dar
            // un tick extra, y ahi quedaba en evidencia.
            if (Current >= maxHealth) IsRegenerating = false;
        }

        // Indestructible: nada le quita vida (balas, explosiones, atropello, caidas, cuchillo, headshot). Lo usa la mision con el
        // civil desde que aparece hasta que el jugador llega a el (MisionDirector.TickRescatar).
        public bool Invulnerable { get; set; }
        public System.Func<int, int, bool, int> FiltroDeDano;

        // WP10 (#101): multiplicador del dano recibido (1 = normal). El operador de la radio de campana recibe x0,5 mientras la usa.
        public float FactorDeDano { get; set; } = 1f;

        // R17: capas de cabeza (0 = normal). Mientras haya, un headshot NO mata: gasta una capa y hace dano normal x2 (mascara del pesado).
        // No lo reinicia Initialize: lo pone el dueno (EnemigoPesado) despues de Initialize.
        public int CapasDeCabeza { get; set; }
        public event System.Action CabezaExpuesta;
        // R17: la baja fue un headshot mortal (elige el clip de muerte "headshot" y lo lee la presentacion).
        public bool MurioPorLaCabeza { get; private set; }
        // R17: predicado PURO (sin efectos): true si un golpe de este atacante lo anula el escudo. Lo llena el escudero. Projectile lo consulta antes de
        // anunciar un HEADSHOT, para no mostrar el cartel de un golpe que el escudo absorbe.
        public System.Func<int, bool> BloqueaGolpeDe;

        public void TakeDamage(int amount, int attackerId) => TakeDamage(amount, attackerId, false);

        bool EsFuegoAmigoEnemigo(int attackerId)
        {
            if (attackerId == -1) return false;
            if (!TryGetComponent<SP.Actors.Soldier>(out var victima) || victima.Team != TeamId.Enemy && !Projectile.BandosIguales) return false;
            if (attackerId == -2 || attackerId == -3) return victima.Team == TeamId.Enemy;   // vehiculos enemigos (OperacionAuto, TanqueJefe, helicoptero)
            var atacante = attackerId >= 0 ? ActorRegistry.FindById(attackerId) : null;
            return atacante != null && atacante.Team == victima.Team && atacante.gameObject != gameObject;
        }

        // headshot: instakill SOLO lo decide el llamador (Projectile), que ya sabe si
        // quien pega es jugador/aliado (Team.Player) y a quien: pegarle en la cabeza a
        // un enemigo mata al toque; un enemigo pegandole en la cabeza al jugador/aliado
        // sigue siendo daño normal (Projectile nunca pasa headshot=true en ese caso).
        public void TakeDamage(int amount, int attackerId, bool headshot)
        {
            if (!IsAlive) return;

            // BUG REAL medido: con amount negativo esto CURABA. Con 70 de
            // vida, TakeDamage(-50) dejaba al soldado en 100 y ademas
            // publicaba un DamageTakenEvent de -50, que es lo que mueve el
            // numero flotante de daño, la viñeta roja y la flecha de
            // direccion: en pantalla se leia como un golpe mientras el
            // soldado se curaba. Curar tiene su propio metodo (Heal) y su
            // propio evento.
            //
            // El caso amount == 0 tambien se corta: cualquier calculo de
            // daño que redondee a cero (una caida por distancia, un
            // multiplicador chico) encendia todo el feedback de impacto
            // -- numero flotante, viñeta, flecha -- sin quitar un solo
            // punto de vida.
            if (amount <= 0) return;

            // Fase zombis: sin autoridad (cliente de una sesion en red) el dano lo decide el host; aca solo quedan los efectos.
            if (!SP.Red.Sesion.TengoAutoridad) return;

            // [F4] modo dios: el bando del jugador no recibe dano.
            if (Invulnerable || ModoDios.Protege(this)) return;
            // Escudero (2026-11-13): un filtro externo puede reducir o anular el golpe (el escudo frontal). Devuelve el dano que pasa.
            if (FiltroDeDano != null) { amount = FiltroDeDano(amount, attackerId, headshot); if (amount <= 0) return; }

            // Bug #394 (2026-11-08: "creo que los enemigos se disparan entre ellos"): lo que dispara un enemigo (soldado, vehiculo -2/-3) nunca
            // le saca vida a otro enemigo. Los barriles y explosiones sin duenio (id -1) siguen contando.
            if (EsFuegoAmigoEnemigo(attackerId)) return;

            if (FactorDeDano != 1f) amount = Mathf.Max(1, Mathf.RoundToInt(amount * FactorDeDano));
            // Agachado dentro de un crater se esta a cubierto.
            if (SP.Efectos.InfluenciaDeCampo.Total > 0 && TryGetComponent<SP.Actors.SoldierMotor>(out var piernas))
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * SP.Efectos.InfluenciaDeCampo.FactorDeDanoRecibido(transform.position, piernas.IsCrouching)));

            // Dificultad: potenciadores de dano segun quien pega y a quien (solo partida principal).
            if (Dificultad.Activa) amount = Mathf.Max(1, Mathf.RoundToInt(amount * Dificultad.MultiplicadorDeDano(attackerId, this)));
            if (ModoDios.Activo) amount = Mathf.Max(1, Mathf.RoundToInt(amount * ModoDios.MultiplicadorDeDano(attackerId)));   // #276: el modo dios triplica lo que pega tu bando
            // Configuraciones (2026-11-13): coeficientes globales de dano propio y enemigo
            { float kAjuste = AjustesDeDano.Multiplicador(attackerId, this); if (!Mathf.Approximately(kAjuste, 1f)) amount = Mathf.Max(1, Mathf.RoundToInt(amount * kAjuste)); }

            // Cualquier golpe de verdad reinicia la cuenta de "sin accion":
            // la regeneracion se corta del todo, no sigue de donde iba.
            segundosSinDano = 0f;
            regenAcumulada = 0f;
            IsRegenerating = false;

            if (headshot && CapasDeCabeza > 0)
            {
                // R17 (pedido 5): el 1.er headshot al pesado rompe la mascara: dano normal doble, no mata. Va DESPUES del filtro del escudo
                // (un golpe anulado no gasta la capa) y de los coeficientes de dano (arriba).
                CapasDeCabeza--;
                headshot = false;
                // (Projectile ya duplico el dano del headshot: aca queda tal cual.)
                GameLog.Line("MASCARA ROTA");
                CabezaExpuesta?.Invoke();
            }
            if (headshot)
            {
                amount = Current;   // instakill: se lleva toda la vida que quede
                MurioPorLaCabeza = true;
                GameLog.Line("HEADSHOT");
            }

            amount = ModoDios.TopeDeDano(this, amount);   // [F4]: el tanque propio baja pero no pasa de 1
            if (amount <= 0) return;
            AplicarRestaFinal(amount, attackerId);
        }

        // Cola comun de TakeDamage / Ejecutar / AplicarDanoDeGuion: resta, atribucion y eventos.
        void AplicarRestaFinal(int amount, int attackerId)
        {
            segundosSinDano = 0f;
            regenAcumulada = 0f;
            IsRegenerating = false;
            Current = Mathf.Clamp(Current - amount, 0, maxHealth);
            LastAttackerId = attackerId;
            EventBus.Instance.Publish(new DamageTakenEvent(ActorId, attackerId, amount, Current));

            if (Current <= 0)
                EventBus.Instance.Publish(new EntityDiedEvent(ActorId));
        }

        // Ronda 13 (T1): lleva la vida a 0 SIN coeficientes (dificultad, modo dios, ajustes). Respeta invulnerabilidad, modo dios,
        // fuego amigo enemigo y, si respetarEscudo, el filtro frontal del escudero. Devuelve true si el golpe se aplico.
        public bool Ejecutar(int attackerId, bool respetarEscudo)
        {
            if (!IsAlive || !SP.Red.Sesion.TengoAutoridad) return false;
            if (Invulnerable || ModoDios.Protege(this)) return false;
            if (respetarEscudo && FiltroDeDano != null && FiltroDeDano(Current, attackerId, false) <= 0) return false;
            if (EsFuegoAmigoEnemigo(attackerId)) return false;
            AplicarRestaFinal(Current, attackerId);
            return true;
        }

        // Ronda 13 (T1/T3): resta una cantidad fija por la cola comun, sin coeficientes (heridas de guion, ids de sistema).
        // Respeta Invulnerable y modo dios. Devuelve true si resto.
        public bool AplicarDanoDeGuion(int amount, int attackerId = -1)
        {
            if (!IsAlive || amount <= 0 || !SP.Red.Sesion.TengoAutoridad) return false;
            if (Invulnerable || ModoDios.Protege(this)) return false;
            AplicarRestaFinal(Mathf.Min(amount, Current), attackerId);
            return true;
        }

        // Ronda 13 (T1): deja la vida en como mucho 'tope' (golpe parcial del cuchillo al pesado), por la cola comun y sin coeficientes.
        public bool RecortarVidaA(int tope, int attackerId, bool respetarEscudo)
        {
            if (!IsAlive || tope < 1 || Current <= tope || !SP.Red.Sesion.TengoAutoridad) return false;
            if (Invulnerable || ModoDios.Protege(this)) return false;
            if (respetarEscudo && FiltroDeDano != null && FiltroDeDano(Current - tope, attackerId, false) <= 0) return false;
            if (EsFuegoAmigoEnemigo(attackerId)) return false;
            AplicarRestaFinal(Current - tope, attackerId);
            return true;
        }

        public void Heal(int amount)
        {
            if (!IsAlive || amount <= 0) return;

            int before = Current;
            Current = Mathf.Min(maxHealth, Current + amount);

            // Solo se avisa si la vida cambio DE VERDAD: curar a alguien que
            // ya esta lleno no es un evento, y publicarlo igual encenderia
            // las cincuenta barras de vida a la vez sin que pasara nada.
            if (Current == before) return;
            EventBus.Instance.Publish(new HealedEvent(ActorId, Current - before, Current));
        }
    }
}
