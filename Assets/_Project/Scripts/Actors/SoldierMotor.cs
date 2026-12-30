using UnityEngine;
using SP.Core;

namespace SP.Actors
{
    // Mueve el transform. Lo usan por igual el jugador y la IA detrás de la
    // misma llamada, sin que a ninguno le importe quién conduce.
    //
    // BUG DE FONDO CORREGIDO ACA: esto hacia literalmente
    // "transform.position += dir * speed * dt" y nada mas. El cubo "Muro"
    // de la escena tiene su BoxCollider bien puesto (activo, no trigger,
    // capa Default) y aun asi TODO lo atravesaba: mover un transform a
    // mano no consulta fisica -- la fisica reacciona a un Rigidbody, y aca
    // no hay ninguno. El collider del Muro servia para los raycasts (mira,
    // proyectiles) y para nada mas. La solucion no es agregar Rigidbodies
    // (eso cambiaria el modelo de movimiento de todo el juego) sino
    // resolver la colision en el UNICO cuello de botella por donde ya
    // pasaban el jugador y la IA: este metodo.
    public class SoldierMotor : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 5f;
        [SerializeField] float turnSpeedDegPerSec = 220f;
        // G2, version cubo: cuanto quedaba de la altura de pie al agacharse.
        // ORIGINALMENTE esto encogia transform.localScale.y entero -- valia
        // porque el soldado ERA un cubo (mesh + collider + EyeAnchor, todo
        // bajo el mismo transform, sin animacion). Con el rig humanoide de
        // ArtBuilder eso ya NO es seguro: "Visual" cuelga del mismo
        // transform y hereda esa escala, y Unity no soporta un rig
        // humanoide bajo una cadena de escala no uniforme (el mismo bug que
        // ArtBuilder.NormalizarEscala documenta para el import -- ahi el
        // esqueleto explotaba, cabeza a metros de los pies). Escalar en
        // vivo cada vez que alguien se agacha habria reproducido ese
        // desastre en pleno Play mode. La pose de agachado ahora la da el
        // Animator (parametro "Agachado", ver SoldierAnimatorDriver); esto
        // solo baja la camara en primera persona.
        [SerializeField] float fraccionAlturaAgachado = 0.6f;

        Collider body;
        float bodyRadius = 0.4f;
        bool bodyResolved;

        // Salto (G3). Sin Rigidbody en este motor (ver el comentario de
        // arriba: mover a mano, no fisica de verdad), asi que la parabola
        // se integra a mano, igual de simple que cualquier otro
        // movimiento de este motor.
        // jumpSpeed/gravity elegidos para un salto corto y rapido (~0.45 m
        // de alto, ~0.4 s en el aire) -- esto es un shooter tactico, no un
        // plataformero, asi que un salto alto y lento (lo que da la
        // combinacion original, ~0.84 m) se sentia flotante y lento de
        // recuperar para volver a disparar.
        [SerializeField] float jumpSpeed = 4.5f;
        [SerializeField] float gravity = 22f;
        float verticalVelocity;
        float groundY;
        public bool IsJumping { get; private set; }
        float saltoPedidoHasta;

        // Lo lee AiBrain para acotar el paso cuando sigue la ruta del
        // NavMeshAgent (que solo planifica; este motor es quien camina).
        // Ronda 13 (punto 7): agachado se camina a la mitad. Antes se iba a la misma velocidad que de pie y los clips de
        // "walk crouching" (ciclo de ~1,5 m/s) patinaban sobre el piso.
        public const float FactorDeVelocidadAgachado = 0.5f;
        public float SpeedMultiplier = 1f;
        // Escudero (2026-11-13): demora en girar. 1 = normal; menor = gira mas lento (tambien frena cuanto tarda en encarar y disparar).
        public float FactorDeGiro = 1f;
        // Constante de la clase del soldado (pesado lento, escudero lento); el AiBrain pisa SpeedMultiplier en cada tick, esto no.
        public float FactorDeClase = 1f;
        // Bug #079: multiplicador de velocidad de la FURIA (RachaDeBajas). Aparte de SpeedMultiplier porque la IA lo pisa en cada tick.
        public float FactorDeBuff = 1f;
        public bool Atado { get; set; }
        public float MoveSpeed => Atado ? 0f : moveSpeed * SpeedMultiplier * FactorDeClase * FactorDeBuff * (Corriendo ? FactorDeCarrera * FactorDeCarreraDios : (IsCrouching ? FactorDeVelocidadAgachado : 1f)) * SP.Efectos.InfluenciaDeCampo.FactorDeVelocidadAPie(transform.position);
        // Bug #354: con el modo dios el soldado que maneja el jugador corre x2 (y la escena va a x2 aparte).
        Soldier yoSoldado;
        float FactorDeCarreraDios
        {
            get
            {
                if (!SP.Core.ModoDios.Activo || SP.Core.ModoDios.EnRts) return 1f;
                if (yoSoldado == null) yoSoldado = GetComponent<Soldier>();
                return yoSoldado != null && yoSoldado.Brain != null && yoSoldado.Brain.IsPossessedByPlayer ? SP.Core.ModoDios.FactorDeCarreraDelModoDios : 1f;
            }
        }

        // [Shift]: correr. El jugador lo pide a pie y los aliados libres corren con el
        // (AjustesDeEscuadra.Correr). No se corre agachado ni en el aire.
        public const float FactorDeCarrera = 1.7f;
        bool pideCorrer;
        public bool Corriendo => pideCorrer && !IsCrouching && !IsJumping;
        public void SetRunning(bool correr) => pideCorrer = correr;

        // Se guarda la altura de PISO al saltar (no 0 fijo): el terreno de
        // la escena no es perfectamente plano en todos lados (ver
        // ApoyoEnElPiso), asi que aterrizar tiene que volver a donde el
        // soldado estaba parado, no a un y=0 que podria quedar hundido o
        // flotando segun el lugar.
        public void Jump()
        {
            if (Vaulting) return;
            if (!IsJumping && TryVault()) return;   // item 53: contra un obstaculo bajo, saltar lo trepa
            if (IsJumping) { saltoPedidoHasta = Time.time + 0.12f; return; }   // buffer de salto
            if (IsCrouching) SetCrouching(false);   // item 52: saltar agachado primero te levanta, en vez de ignorar la tecla
            IsJumping = true;
            groundY = transform.position.y;
            // Cuanto sobra el pivote sobre el piso (0,8 en los soldados), para volver a apoyar los pies
            // en el terreno de DEBAJO, no en la altura a la que se despego.
            alturaDePivote = BuscarPiso(transform.position, out float piso) ? transform.position.y - piso : -1f;
            verticalVelocity = jumpSpeed;
        }

        // ---- Trepar obstaculos bajos (item 53): cajones, muretes, cobertura baja de 0,5 a 1,3 m de alto.
        public const float AlturaMinimaTrepable = 0.5f, AlturaMaximaTrepable = 1.3f, AlcanceDeTrepa = 1.1f, SegundosDeTrepa = 0.35f;   // MDA: antes 0,5
        public bool Vaulting { get; private set; }
        public string UltimoMotivoDeTrepa { get; private set; } = "";
        Vector3 vaultDesde, vaultHasta;
        float vaultT, vaultSeg = SegundosDeTrepa, vaultArco = 0.35f;

        // Mide el obstaculo de enfrente (rodilla libre = nada que trepar, cabeza libre = hay espacio arriba) y, si su
        // borde cae entre las alturas trepables, arranca el movimiento. Devuelve si trepo.
        public bool TryVault()
        {
            var adelante = transform.forward; adelante.y = 0f;
            if (adelante.sqrMagnitude < 0.01f) { UltimoMotivoDeTrepa = "1"; return false; }
            adelante.Normalize();
            // Sin piso detectable se asume el pivote a 0,8 m de los pies (como todos los soldados).
            float pies = BuscarPiso(transform.position, out float piso) ? piso : transform.position.y - 0.8f;
            var origenRodilla = new Vector3(transform.position.x, pies + 0.3f, transform.position.z);
            if (!SondearObstaculo(origenRodilla, adelante, AlcanceDeTrepa, out var golpe)) { UltimoMotivoDeTrepa = "3"; return false; }
            // Borde superior: rayo hacia abajo un poco mas alla de la pared, desde 1,6 m.
            var sobre = golpe.point + adelante * 0.45f; sobre.y = pies + 1.6f;
            if (!Physics.Raycast(sobre, Vector3.down, out var arriba, 1.7f, ~0, QueryTriggerInteraction.Ignore)) { UltimoMotivoDeTrepa = "4"; return false; }
            if (arriba.collider.GetComponentInParent<Soldier>() != null) { UltimoMotivoDeTrepa = "5"; return false; }
            float alto = arriba.point.y - pies;
            if (alto < AlturaMinimaTrepable || alto > AlturaMaximaTrepable) { UltimoMotivoDeTrepa = "6"; return false; }
            // Cabeza libre: nada a 1,5 m de altura entre el soldado y el borde.
            var cabeza = new Vector3(transform.position.x, pies + 1.5f, transform.position.z);
            if (SondearObstaculo(cabeza, adelante, AlcanceDeTrepa + 0.5f, out _)) { UltimoMotivoDeTrepa = "7"; return false; }
            Vaulting = true; vaultT = 0f; vaultSeg = SegundosDeTrepa; vaultArco = 0.35f;
            vaultDesde = transform.position;
            vaultHasta = new Vector3(sobre.x, arriba.point.y + (transform.position.y - pies), sobre.z);
            return true;
        }

        // Trepa guiada hasta un punto (escalera): sube/baja en linea recta, sin arco.
        public bool IniciarTrepaVertical(Vector3 hasta, float segundos)
        {
            if (Vaulting || IsJumping) return false;
            if (IsCrouching) SetCrouching(false);
            Vaulting = true; vaultT = 0f; vaultSeg = Mathf.Max(0.2f, segundos); vaultArco = 0f;
            vaultDesde = transform.position; vaultHasta = hasta;
            return true;
        }

        bool SondearObstaculo(Vector3 origen, Vector3 dir, float largo, out RaycastHit mejor)
        {
            mejor = default;
            int n = Physics.RaycastNonAlloc(origen, dir, SondeoPiso, largo, ~0, QueryTriggerInteraction.Ignore);
            float d = float.MaxValue; bool hay = false;
            for (int i = 0; i < n; i++)
            {
                var c = SondeoPiso[i].collider;
                if (c == null || c.transform.IsChildOf(transform) || c.GetComponentInParent<Soldier>() != null) continue;
                if (SondeoPiso[i].distance < d) { d = SondeoPiso[i].distance; mejor = SondeoPiso[i]; hay = true; }
            }
            return hay;
        }

        void TickTrepa()
        {
            vaultT += Time.deltaTime / vaultSeg;
            float t = Mathf.Clamp01(vaultT);
            var p = Vector3.Lerp(vaultDesde, vaultHasta, t);
            p.y += Mathf.Sin(t * Mathf.PI) * vaultArco;
            transform.position = p;
            if (t >= 1f) Vaulting = false;
        }

        float alturaDePivote = -1f;
        static readonly RaycastHit[] SondeoPiso = new RaycastHit[12];

        // Piso justo debajo de p: el punto mas alto que no sea el propio cuerpo ni un trigger. Un cuerpo
        // agachado o apilado sobre otro no cuenta como piso.
        bool BuscarPiso(Vector3 p, out float piso, float alcance = 6f)
        {
            piso = 0f;
            int n = Physics.RaycastNonAlloc(p + Vector3.up * 0.3f, Vector3.down, SondeoPiso, alcance, ~0, QueryTriggerInteraction.Ignore);
            bool hay = false;
            float mejor = float.NegativeInfinity;
            for (int i = 0; i < n; i++)
            {
                var c = SondeoPiso[i].collider;
                if (c == null || c.transform.IsChildOf(transform) || c.GetComponentInParent<Soldier>() != null) continue;
                if (SondeoPiso[i].point.y > mejor) { mejor = SondeoPiso[i].point.y; hay = true; }
            }
            piso = mejor;
            return hay;
        }

        // BUG REAL: a diferencia de IsCrouching (que todo llamador pone en
        // false explicitamente al morir/cambiar de estado/perder la
        // posesion), nada reseteaba IsJumping/verticalVelocity al revivir
        // a un soldado caido. Update() sigue integrando la parabola de
        // salto aunque Health.Current este en 0 (este motor no mira
        // Health), asi que si alguien moria EN el aire y lo revivian en el
        // mismo lugar (RescateAutomatico, el rescate manual), el salto
        // seguia su curso usando groundY de la vida ANTERIOR -- el
        // soldado podia aparecer cayendo o flotando en vez de parado.
        public void ResetMotionState()
        {
            // Agachado al morir: SetCrouching(false) devuelve tambien el EyeAnchor a su altura de pie (solo bajar IsCrouching lo dejaba abajo).
            SetCrouching(false);
            saltoPedidoHasta = 0f;
            IsJumping = false;
            Vaulting = false;
            cayendo = false;
            verticalVelocity = 0f;
            IsCrouching = false;
            pideCorrer = false;
        }

        void Update()
        {
            if (Vaulting) { TickTrepa(); return; }
            TickVertical(Time.deltaTime);
        }

        // ---- Caida (item 51): un soldado que camina hasta un borde (por ejemplo, bajando de un cajon al que trepo) ya no
        // se queda flotando: cae con la misma gravedad del salto. Hasta AlturaSinDanio no pasa nada; por encima, cada metro
        // resta DanioPorMetro de vida (con modo dios no hay dano). ApoyoEnElPiso solo corre una vez al empezar la partida,
        // y hasta ahora el motor nunca volvia a mirar el piso al caminar.
        public const float AlturaSinDanio = 3f, DanioPorMetro = 25f, PivoteSobrePiso = 0.8f, HuecoParaCaer = 0.5f;
        public float UltimaCaidaMetros { get; private set; }
        public int UltimoDanioDeCaida { get; private set; }
        float caidaDesdeY;
        bool cayendo;

        public static int DanioDeCaida(float metros) => metros <= AlturaSinDanio ? 0 : Mathf.CeilToInt((metros - AlturaSinDanio) * DanioPorMetro);

        // Despues de caminar: si el piso quedo mas de HuecoParaCaer por debajo de los pies, arranca la caida.
        // Bug #126: un soldado que quedaba apoyado entre 0,05 y HuecoParaCaer (0,5 m) mas alto que su piso (bajo de un objeto, una trepada o
        // una barricada) ni caia ni bajaba: levitaba para siempre a y=1,30. Ahora baja suave (descenso de escalon) hasta apoyarse.
        public const float VelocidadDeDescensoDeEscalon = 6f, HuecoMinimoDeDescenso = 0.05f;
        public static bool DescensoDeEscalonActivo = true;   // solo lo apagan los checks para reproducir el bug original

        void RevisarBorde(float dt = 0f)
        {
            if (IsJumping || Vaulting) return;
            if (!BuscarPiso(transform.position, out float piso, 40f)) return;
            float hueco = transform.position.y - piso - PivoteSobrePiso;
            // Terreno: cuesta arriba el motor tambien sube (en los niveles planos el piso nunca queda por encima de los pies).
            if (hueco < 0f && SueloDeTerreno.Activo != null) { transform.position += Vector3.down * hueco; return; }
            if (DescensoDeEscalonActivo && hueco > HuecoMinimoDeDescenso && hueco <= HuecoParaCaer)
            {
                float baja = Mathf.Min(hueco, VelocidadDeDescensoDeEscalon * Mathf.Max(dt, 0.02f));
                var p = transform.position; p.y -= baja; transform.position = p;
                return;
            }
            if (hueco <= HuecoParaCaer) return;
            IsJumping = true; cayendo = true;
            groundY = piso + PivoteSobrePiso;
            alturaDePivote = PivoteSobrePiso;
            verticalVelocity = 0f;
            caidaDesdeY = transform.position.y;
            if (IsCrouching) SetCrouching(false);
        }

        // Un paso de la parabola (salto o caida). Publico para poder medirlo desde la suite sin depender de Time.deltaTime.
        public void TickVertical(float dt)
        {
            if (!IsJumping) return;
            verticalVelocity -= gravity * dt;
            var pos = transform.position;
            pos.y += verticalVelocity * dt;
            // El suelo puede subir o bajar mientras se esta en el aire (cuesta, escalon, cajon): se aterriza
            // sobre el de ahora, no sobre el del despegue.
            float suelo = groundY;
            if (alturaDePivote >= 0f && verticalVelocity <= 0f && BuscarPiso(pos, out float pisoActual))
                suelo = pisoActual + alturaDePivote;
            // Terreno: saltando cuesta arriba el rayo puede quedar ya debajo del suelo.
            if (verticalVelocity <= 0f && SueloDeTerreno.Activo != null) suelo = Mathf.Max(suelo, SueloDeTerreno.Activo.Altura(pos) + PivoteSobrePiso);
            if (pos.y <= suelo && verticalVelocity <= 0f)
            {
                pos.y = suelo;
                IsJumping = false;
                verticalVelocity = 0f;
                transform.position = pos;
                if (cayendo) AplicarDanioDeCaida(caidaDesdeY - pos.y);
                if (saltoPedidoHasta > 0f && Time.time <= saltoPedidoHasta) { saltoPedidoHasta = 0f; Jump(); }
                return;
            }
            transform.position = pos;
        }

        void AplicarDanioDeCaida(float metros)
        {
            cayendo = false;
            UltimaCaidaMetros = metros;
            UltimoDanioDeCaida = DanioDeCaida(metros);
            if (UltimoDanioDeCaida <= 0) return;
            var soldado = GetComponent<Soldier>();
            if (soldado == null || soldado.Health == null || !soldado.Health.IsAlive) return;
            soldado.Health.TakeDamage(UltimoDanioDeCaida, soldado.Id);
            GameLog.Line($"[CAIDA] {soldado.DisplayName} cae {metros:0.0} m: {UltimoDanioDeCaida} de dano");
        }

        Soldier soldierCacheado;
        float alturaOjoDePie;
        bool ojoCacheado;

        public bool IsCrouching { get; private set; }

        // BUG REAL: la camara por-encima-del-hombro (CameraRig.
        // FollowOverShoulder, la que de verdad usa el jugador a pie) pivotea
        // sobre "target.position + altura FIJA" -- nunca lee EyeAnchor. Al
        // agacharse, el Animator SI baja la pose del cuerpo pero la camara
        // se quedaba clavada a la misma altura de siempre: cuanto mas
        // agachado, mas "flotaba" la camara por encima de la cabeza del
        // soldado. Este offset es cuanto bajo el ojo ahora mismo respecto de
        // pie (0 si no esta agachado); FollowOverShoulder lo resta de su
        // altura fija para que la vista baje junto con el cuerpo.
        public float EyeHeightDrop => IsCrouching ? alturaOjoDePie * (1f - fraccionAlturaAgachado) : 0f;

        // Ronda 13 (punto 7): la camara seguia el agachado con un salto seco (el ancla bajaba de golpe 0,64 m) mientras el cuerpo
        // tardaba 0,15 s en cruzar de pose. Esta version llega al mismo valor en ~0,15 s; se usa para la camara. Fuera de Play
        // (suite headless) devuelve el valor exacto.
        int cuadroOjoSuave = -1;
        float ojoSuave;
        public float EyeHeightDropSuave
        {
            get
            {
                if (!Application.isPlaying) return EyeHeightDrop;
                if (cuadroOjoSuave != Time.frameCount)
                {
                    cuadroOjoSuave = Time.frameCount;
                    float tope = Mathf.Max(0.5f, alturaOjoDePie * (1f - fraccionAlturaAgachado));
                    ojoSuave = Mathf.MoveTowards(ojoSuave, EyeHeightDrop, tope / 0.15f * Time.unscaledDeltaTime);
                }
                return ojoSuave;
            }
        }

        void EnsureBody()
        {
            if (bodyResolved) return;
            bodyResolved = true;

            body = GetComponent<Collider>();
            bodyRadius = Deslizador.RadioDe(body, transform, 0.4f);
        }

        // Se resuelve recien al primer agachado (no en Awake): ArtBuilder
        // agrega/reubica EyeAnchor sobre el prefab en tiempo de edicion, y
        // cachear antes de tiempo se arriesgaria a guardar una referencia a
        // un GameObject que ArtBuilder todavia va a mover.
        void EnsureOjo()
        {
            if (ojoCacheado) return;
            ojoCacheado = true;
            soldierCacheado = GetComponent<Soldier>();
            if (soldierCacheado != null && soldierCacheado.EyeAnchor != null)
                alturaOjoDePie = soldierCacheado.EyeAnchor.localPosition.y;
        }

        // Ctrl (mantenido) agacha en FPS. Ya no toca transform.localScale
        // (ver el comentario de arriba): solo baja el ancla de la camara en
        // primera persona la misma fraccion que antes, y deja la pose
        // visible (piernas, silueta) enteramente al Animator.
        public void SetCrouching(bool agachado)
        {
            // No se puede agachar en el aire: Jump() ya rechaza saltar
            // estando agachado, y esto cierra el otro sentido -- si no, el
            // jugador podia mantener Ctrl a mitad de salto y el Animator
            // intentaria mezclar la pose de agachado con la de salto.
            if (agachado && IsJumping) return;
            EnsureOjo();
            if (IsCrouching == agachado) return;
            IsCrouching = agachado;

            if (soldierCacheado == null || soldierCacheado.EyeAnchor == null) return;
            float y = alturaOjoDePie * (agachado ? fraccionAlturaAgachado : 1f);
            var p = soldierCacheado.EyeAnchor.localPosition;
            soldierCacheado.EyeAnchor.localPosition = new Vector3(p.x, y, p.z);
        }

        // Bug #039/#040: un aliado de IA al que el medico esta curando seguia caminando/persiguiendo, el medico nunca llegaba
        // a quedar en rango y la curacion arrancaba y se cortaba en bucle. Retenido = no se desplaza (sigue girando y disparando).
        // Lo prende y apaga PedidoDeCuracion.
        public bool Retenido;

        public void Move(Vector3 worldDirection, float dt)
        {
            if (Vaulting || Retenido) return;
            if (worldDirection.sqrMagnitude > 1f) worldDirection.Normalize();
            if (SP.Efectos.InfluenciaDeCampo.Total > 0) worldDirection = AplicarInfluencia(worldDirection, dt);
            transform.position += Resolve(worldDirection * MoveSpeed * dt);
            if (!SP.Operacion.RampaCaminable.AjustarAlMoverse(transform, this)) RevisarBorde(dt);   // #418: sobre una rampa la altura la fija la rampa
        }

        float relojDeChapoteo;
        float relojDeCrujido;

        // D6: la IA bordea el fuego y el peligro (el jugador pisa donde quiere); los aliados del jugador que cruzan un charco de pie hacen ruido.
        Vector3 AplicarInfluencia(Vector3 rumbo, float dt)
        {
            if (soldierCacheado == null) soldierCacheado = GetComponent<Soldier>();
            if (soldierCacheado == null) return rumbo;
            if (soldierCacheado.Team == SP.Combat.TeamId.Player)
            {
                if (!IsCrouching) SP.Efectos.InfluenciaDeCampo.Chapotear(transform.position, dt, ref relojDeChapoteo);
                SP.Efectos.InfluenciaDeCampo.PisarVidrio(transform.position, IsCrouching, dt, ref relojDeCrujido);
            }
            var cerebro = soldierCacheado.Brain;
            return cerebro != null && !cerebro.IsPossessedByPlayer ? SP.Efectos.InfluenciaDeCampo.Rodear(transform.position, rumbo) : rumbo;
        }

        // Para los checks: corre solo la revision de borde/escalon.
        public void RevisarBordeParaPrueba(float dt) => RevisarBorde(dt);

        public void RotateYaw(float yawDeltaDegrees)
        {
            transform.Rotate(Vector3.up, yawDeltaDegrees, Space.World);
        }

        public void LookTowards(Vector3 worldPoint, float dt)
        {
            Vector3 dir = worldPoint - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;
            var targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeedDegPerSec * FactorDeGiro * dt);
        }

        // Avanza hacia el punto y gira para mirarlo. Devuelve true al llegar.
        public bool MoveTowards(Vector3 worldPoint, float arriveThreshold, float dt)
        {
            Vector3 delta = worldPoint - transform.position;
            delta.y = 0f;
            float dist = delta.magnitude;
            if (dist <= arriveThreshold) return true;

            LookTowards(worldPoint, dt);
            Move(delta.normalized, dt);
            return false;
        }

        // ------------------------------------------------------------------
        // Colision
        // ------------------------------------------------------------------
        // La resolucion vive en SP.Core.Deslizador: la necesitan este motor
        // Y el del vehiculo, y dos copias se habrian ido separando.
        Vector3 Resolve(Vector3 delta)
        {
            EnsureBody();
            if (soldierCacheado == null) soldierCacheado = GetComponent<Soldier>();
            return Deslizador.Resolver(transform, body, delta, bodyRadius, soldierCacheado != null && soldierCacheado.Team == SP.Combat.TeamId.Enemy);
        }
    }
}
