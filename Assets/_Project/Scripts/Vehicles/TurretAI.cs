using UnityEngine;
using SP.Core;
using SP.Actors;
using SP.Combat;

namespace SP.Vehicles
{
    // Apuntado automático de la torreta cuando no hay un artillero humano
    // adentro: busca al enemigo vivo más cercano en rango, gira el cañón
    // hacia él (con el mismo giro lento de TurretWeapon.AimAt) y dispara
    // apenas queda bien apuntado. Así el tanque también participa de la
    // batalla sin que el jugador tenga que estar manejando la torreta.
    public class TurretAI : MonoBehaviour
    {
        [SerializeField] float range = 40f;
        [SerializeField] float retargetInterval = 0.4f;
        // Bug #069: asiento que opera ESTA arma. Gunner = el canon (se aparta si hay alguien en ese asiento); Passenger1 = la
        // metralleta, que opera quien este en ese asiento si es IA (si es el jugador, manda el mouse).
        [SerializeField] VehicleSeatRole asiento = VehicleSeatRole.Gunner;
        public VehicleSeatRole Asiento => asiento;
        public void ConfigurarAsiento(VehicleSeatRole nuevo, float alcance)
        {
            asiento = nuevo;
            range = alcance;
        }
        bool EsMetralleta => asiento != VehicleSeatRole.Gunner;
        public int Disparos { get; private set; }
        // WP9b (#097): el jefe (TanqueJefe) maneja su canon por su cuenta (cañonazo con aviso en el piso): la IA generica no dispara ni apunta.
        public bool Silenciada { get; set; }

        // BALANCE: un canon enemigo perfecto (giro + linea de tiro = tiro instantaneo,
        // como era antes) no da tiempo a esquivar moviendose lateralmente. Ahora, apenas
        // queda bien apuntado y con linea de tiro, tiene que sostenerlo este tiempo ANTES
        // de gatillar -- si el blanco se mueve de costado en el medio, IsAimedAt deja de
        // cumplirse y el reloj se reinicia solo (ver Tick). El jugador (torreta con
        // artillero humano) y TorretaFija (ametralladora fija de defensa) no pasan por
        // este camino, asi que no los toca.
        const float RetardoDeDisparoEnemigo = 0.5f;
        // Cono de dispersion del canon enemigo, en grados (mismo mecanismo que
        // SP.Combat.WeaponHolder.SpreadDegEfectivo). 0 = tiro perfecto, que es lo que
        // se le saca aca a proposito.
        const float DispersionCanonEnemigo = 3.2f;
        float relojDeDisparo;

        TurretWeapon turret;
        Vehicle vehicle;
        Soldier target;
        float retargetTimer;
        bool bootstrapped;

        // Liderado de blanco: antes se apuntaba siempre a la posicion
        // ACTUAL del enemigo, sin importar que tan rapido se moviera --
        // contra un blanco corriendo, el tiro (que tarda en llegar, no es
        // instantaneo) sistematicamente caia atras. Se estima la
        // velocidad por diferencia de posicion entre ticks (no hay
        // Rigidbody: el soldado se mueve por transform directo) y se
        // apunta a donde va a ESTAR cuando el proyectil llegue, no a
        // donde esta ahora.
        Vector3 lastTargetPos;
        bool hasLastTargetPos;

        // VehicleBrain lo consulta para el otro lado de la misma regla:
        // con un solo tripulante, mientras la torreta esta trabada en un
        // blanco no hay que arrancar a manejar sola hacia una orden vieja
        // -- esa unica persona no puede estar disparando Y conduciendo a
        // la vez.
        public bool IsEngaging => (target != null && target.Health.IsAlive)
            || (targetVehicle != null && !targetVehicle.IsDestroyed);

        // Un tanque hostil tambien es blanco (el enemigo tiene los suyos): la
        // torreta le da prioridad sobre la infanteria porque es la amenaza
        // que puede destruir el vehiculo propio.
        Vehicle targetVehicle;
        public Vehicle TargetVehicle => targetVehicle;

        void Awake() => Bootstrap();

        // Publico e idempotente, igual que VehicleBrain/TurretWeapon: Awake
        // NO corre al hacer AddComponent en Edit mode (esta clase no tiene
        // [ExecuteAlways]), asi que WorldSystemsRegistry.EnsurePopulated
        // necesita poder llamar esto a mano durante la construccion de la
        // escena en la suite headless. Sin esto quedaba "registrado" con
        // turret/vehicle en null, y Tick() haria un no-op silencioso para
        // siempre por la guarda de la linea de abajo.
        public void Bootstrap()
        {
            if (bootstrapped) return;
            bootstrapped = true;
            turret = GetComponent<TurretWeapon>();
            vehicle = GetComponentInParent<Vehicle>();
            WorldSystemsRegistry.Register(this);
        }

        void OnDestroy() => WorldSystemsRegistry.Unregister(this);

        // Antes el traspaso de control era invisible: el jugador veia la
        // torreta moverse sola sin saber por que (o la veia quieta
        // esperando que la IA la usara). Se publica en los dos sentidos.
        bool? lastAiInControl;

        void PublishControlChange(bool aiInControl)
        {
            if (lastAiInControl == aiInControl) return;
            lastAiInControl = aiInControl;
            EventBus.Instance.Publish(new TurretControlChangedEvent(vehicle, aiInControl));
        }

        public void Tick(float dt)
        {
            if (!bootstrapped) Bootstrap();
            if (SP.Ai.AiBrain.IAPausada) return; // cinematica de apertura en curso: ver AiBrain.Tick()
            if (turret == null || Silenciada) return;

            // BUG REAL: esto disparaba solo, sin nadie a bordo -- un
            // tanque vacio (sin conductor, artillero ni pasajero, de
            // ningun equipo) se comportaba como una torreta automatica
            // hostil a los enemigos del jugador aunque no lo tripulara
            // nadie. Sin tripulacion, ningun equipo lo controla: no
            // apunta, no dispara, y se limpia el blanco que tuviera para
            // no quedarselo apuntando de un tick al otro cuando alguien
            // suba despues.
            if (vehicle == null || vehicle.OccupantCount == 0)
            {
                PublishControlChange(false);
                target = null;
                relojDeDisparo = 0f;
                return;
            }

            // La metralleta la opera quien este en su asiento: si no hay nadie o es el jugador, la IA se aparta; si es un aliado
            // (o un enemigo), dispara sola. No pasa por las reglas del canon (artillero / un solo tripulante).
            Soldier operadorMg = null;
            if (EsMetralleta)
            {
                operadorMg = vehicle.SoldierInSeat(asiento);
                bool humano = operadorMg == null || (operadorMg.Brain != null && operadorMg.Brain.IsPossessedByPlayer)
                    || operadorMg.Health == null || !operadorMg.Health.IsAlive;
                if (humano) { target = null; targetVehicle = null; relojDeDisparo = 0f; return; }
            }

            // Si hay un artillero de carne y hueso adentro, la IA se
            // aparta: el mouse de quien lo maneje manda (jugador o, si
            // algun dia hay un enemigo humano-controlado, ese enemigo).
            bool hasHumanGunner = vehicle.Gunner != null && vehicle.Gunner.Brain != null && vehicle.Gunner.Brain.IsPossessedByPlayer;   // un aliado de IA sentado no deja mudo el canon
            if (!EsMetralleta)
            {
                PublishControlChange(!hasHumanGunner);
                if (hasHumanGunner)
                {
                    target = null;
                    relojDeDisparo = 0f;
                    return;
                }
            }

            // BUG REAL reportado: con UN solo tripulante (el conductor,
            // sin artillero) la IA solo se abstenia MIENTRAS el vehiculo
            // se movia (motor.IsStopped == false) -- apenas frenaba o se
            // quedaba quieto un instante, la torreta se "apropiaba" del
            // control solita y empezaba a apuntar y disparar automatico,
            // aunque el unico tripulante fuera el conductor sentado en
            // otro asiento. Eso es exactamente lo que este chequeo decia
            // evitar ("esa persona maneja O dispara") pero en los hechos
            // dejaba pasar el disparo automatico apenas se detenia.
            //
            // Con un solo tripulante no hay NADIE operando la torreta --
            // ni humano ni otra IA -- asi que no debe apuntar ni disparar
            // nunca, este el vehiculo parado o en movimiento. Si el
            // jugador quiere usarla, cambia de asiento a mano (SwitchSeat).
            if (!EsMetralleta && vehicle.OccupantCount == 1)
            {
                PublishControlChange(false);
                target = null;
                relojDeDisparo = 0f;
                return;
            }

            // A quien apunta la IA depende de QUIEN esta adentro, no de
            // que el tanque sea "siempre del jugador": la tripulacion
            // puede ser propia o enemiga (un vehiculo capturado), y tiene
            // que dispararle al equipo CONTRARIO al de su propia gente,
            // nunca a la propia -- amigo o enemigo lo decide la
            // tripulacion real, no una constante fija.
            var crewTeam = EsMetralleta ? operadorMg.Team : vehicle.Occupants[0].Team;
            var enemyTeam = crewTeam == TeamId.Player ? TeamId.Enemy : TeamId.Player;

            // Tanque hostil a la vista: se lo ataca primero.
            if (targetVehicle != null && !targetVehicle.Hostil(crewTeam)) targetVehicle = null;
            var previousTarget = target;
            retargetTimer -= dt;
            if (retargetTimer <= 0f || target == null || !target.Health.IsAlive || target.Team != enemyTeam)
            {
                retargetTimer = retargetInterval;
                target = ActorRegistry.FindNearestEnemyInRange(transform.position, crewTeam, range);
            }
            // Un blanco nuevo no tiene una posicion previa comparable: sin
            // este corte, la "velocidad" saldria de restar la posicion del
            // enemigo VIEJO contra la del nuevo -- un salto enorme y sin
            // sentido que mandaria el primer tiro a cualquier lado.
            if (target != previousTarget) hasLastTargetPos = false;

            if (retargetTimer >= retargetInterval - 0.0001f)
                targetVehicle = BuscarTanqueHostil(crewTeam);

            bool esEnemigo = Bandos.ComoRival(crewTeam);   // RTS y bandera: los dos apuntan y tiran igual
            turret.SpreadDeg = esEnemigo ? DispersionCanonEnemigo : (EsMetralleta ? 1.5f : 0f);

            if (targetVehicle != null)
            {
                var puntoTanque = targetVehicle.transform.position + Vector3.up * 0.9f;
                turret.AimAt(puntoTanque, dt);
                bool listo = turret.IsAimedAt(puntoTanque) && HayLineaDeTiro(puntoTanque, targetVehicle.transform);
                if (TicketDeDisparo(listo, esEnemigo, dt) && turret.TryFire()) Disparos++;
                return;
            }

            if (target == null || !target.Health.IsAlive) { relojDeDisparo = 0f; return; }

            var aimPoint = ComputeLeadAimPoint(target, dt);
            turret.AimAt(aimPoint, dt);
            // Mismo motivo que el gate de AiBrain: sin linea de tiro no se
            // gatilla. Antes la torreta elegia al enemigo mas cercano en 40
            // metros y disparaba, hubiera o no una pared en el medio --
            // invisible mientras los proyectiles atravesaban el escenario,
            // pero ahora seria el tanque bombardeando la barricada que
            // tiene adelante mientras el enemigo mira.
            bool listoInfanteria = turret.IsAimedAt(aimPoint) && HayLineaDeTiro(aimPoint);
            if (TicketDeDisparo(listoInfanteria, esEnemigo, dt) && turret.TryFire()) Disparos++;
        }

        // true = el canon dispara este tick. Tripulacion PROPIA (jugador): tiro
        // instantaneo apenas queda apuntado, como siempre. Tripulacion ENEMIGA: hay
        // que sostener la puntada RetardoDeDisparoEnemigo segundos seguidos antes de
        // gatillar -- si el blanco se corre de costado y deja de estar "listo" en el
        // medio, el reloj se reinicia y el tanque vuelve a esperar desde cero.
        bool TicketDeDisparo(bool listo, bool esEnemigo, float dt)
        {
            if (!listo) { relojDeDisparo = 0f; return false; }
            if (!esEnemigo) return true;
            relojDeDisparo += dt;
            return relojDeDisparo >= RetardoDeDisparoEnemigo;
        }

        Vector3 ComputeLeadAimPoint(Soldier t, float dt)
        {
            var pos = t.transform.position;
            Vector3 velocity = Vector3.zero;
            if (hasLastTargetPos && dt > 0.0001f) velocity = (pos - lastTargetPos) / dt;
            lastTargetPos = pos;
            hasLastTargetPos = true;

            float dist = Vector3.Distance(transform.position, pos);
            float projectileSpeed = TurretWeapon.ProjectileSpeed * TurretWeapon.SpeedMultiplier;
            float leadTime = projectileSpeed > 0.01f ? dist / projectileSpeed : 0f;
            // Tope de 1.5s: mas alla de eso la prediccion lineal (un
            // blanco puede girar o frenar en el medio) ya acumula mas
            // error del que corrige, y liderar de mas es peor que no
            // liderar.
            leadTime = Mathf.Min(leadTime, 1.5f);
            return pos + velocity * leadTime;
        }

        static readonly RaycastHit[] BufferVision = new RaycastHit[32];   // RaycastNonAlloc no ordena: con 8 la pared podia no entrar

        // Rayo desde la boca del cañon (o desde la torreta si no hay boca)
        // hasta el punto al que se apunta, con la MISMA definicion de pared
        // que usan SoldierMotor, Projectile y AiBrain.
        Vehicle BuscarTanqueHostil(TeamId crewTeam)
        {
            Vehicle mejor = null;
            float mejorD = range * range;
            for (int i = 0; i < Vehicle.Todos.Count; i++)
            {
                var v = Vehicle.Todos[i];
                if (v == null || v == vehicle || !v.Hostil(crewTeam)) continue;
                float d = (v.transform.position - transform.position).sqrMagnitude;
                if (d <= mejorD) { mejorD = d; mejor = v; }
            }
            return mejor;
        }

        bool HayLineaDeTiro(Vector3 punto, Transform ignorar = null)
        {
            var desde = turret != null && turret.Muzzle != null
                ? turret.Muzzle.position
                : transform.position;

            var delta = punto - desde;
            float dist = delta.magnitude;
            if (dist < 0.0001f) return true;
            if (SP.Efectos.InfluenciaDeCampo.TapaLaVision(desde, punto)) return false;   // D6: humo

            int n = Physics.RaycastNonAlloc(desde, delta / dist, BufferVision, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = BufferVision[i].collider;
                if (c == null) continue;
                // El propio vehiculo no se tapa a si mismo.
                if (c.transform.IsChildOf(transform.root)) continue;
                if (ignorar != null && c.transform.IsChildOf(ignorar)) continue;
                if (!SP.Core.NavService.BlocksMovement(c)) continue;
                return false;
            }
            return true;
        }

        // Mismo criterio que AiBrain.OnDrawGizmos: solo Scene view, nunca
        // Game view ni build (asi es OnDrawGizmos por definicion de Unity).
        void OnDrawGizmosSelected()
        {
            Vector3 pos = transform.position;
            Gizmos.color = new Color(1f, 0.15f, 0.15f, 0.6f);
            const int segmentos = 32;
            Vector3 anterior = pos + new Vector3(range, 0f, 0f);
            for (int i = 1; i <= segmentos; i++)
            {
                float ang = (i / (float)segmentos) * Mathf.PI * 2f;
                Vector3 actual = pos + new Vector3(Mathf.Cos(ang) * range, 0f, Mathf.Sin(ang) * range);
                Gizmos.DrawLine(anterior, actual);
                anterior = actual;
            }

            if (target != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(pos + Vector3.up * 1f, target.transform.position + Vector3.up * 1f);
            }
        }
    }
}
