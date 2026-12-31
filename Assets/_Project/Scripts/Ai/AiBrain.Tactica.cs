using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Actors;
using SP.Combat;
using SP.Presentation;

namespace SP.Ai
{
    // Parte "tactica" del cerebro: coberturas (ordenadas por el jugador o
    // buscadas por el propio enemigo en combate), seguir al jugador cuando se
    // aleja, y eleccion DINAMICA del objetivo por distancia y vision.
    public partial class AiBrain
    {
        // ------------------------------------------------------------------
        // Cobertura
        // ------------------------------------------------------------------
        bool enCobertura;          // parado en su cobertura, agachado
        bool yendoACobertura;      // caminando hacia ella
        bool coberturaPorOrden;    // la pidio el jugador (el enemigo la decide solo)
        Vector3 coberturaPunto;
        Collider coberturaDueno;
        float relojVigilancia;
        float relojTactico;

        // El vehiculo al que este soldado esta yendo a subir (o null).
        public SP.Vehicles.Vehicle MountTargetVehicle => mountTarget;

        public bool EnCobertura => enCobertura;
        public bool YendoACobertura => yendoACobertura;
        public bool CoberturaPorOrden => coberturaPorOrden;
        public Vector3 CoberturaPunto => coberturaPunto;

        // Bug #061: "revisa que los aliados y enemigos usen coberturas". Antes solo los enemigos se cubrian solos (los aliados
        // unicamente con la dificultad humanizada y heridos: en la practica nunca). Ahora tambien los aliados que no maneja el
        // jugador; la decision de si conviene cubrirse sigue siendo la ponderada (CoberturasPuntuadas.Presion).
        // Bug #061: radio de la cobertura "a mano" que se toma aun sin presion (ver TickCoberturaTactica).
        // WP4 (#074/#081): era 8 m (const). Estatico para que el banco pueda medir un valor contra otro.
        // #227: cuanto mas lejos del blanco que hoy puede quedar la cobertura elegida (antes 1-2 m: descartaba coberturas utiles, medido en los blockouts 2 y 4).
        public const float MargenParaCubrirse = 4f;
        // La ultima busqueda de cobertura no encontro ninguna desde la que se pueda tirar: a cielo abierto se agacha mas seguido (ver Disparo).
        bool sinCoberturaAMano;
        public static float RadioDeCoberturaAMano = 18f;   // bug #227 ("que usen las coberturas"): antes 13 m; medido en el blockout, solo el 21 % de los soldados en combate estaba cubierto
        bool BuscaCoberturaSolo => self != null && !SinCobertura && (CoberturaPropia || self.Team == TeamId.Enemy
            || (self.Team == TeamId.Player && self.Role != RoleType.Civilian && !IsPossessedByPlayer && !Pasivo));

        // Version de la eleccion de cobertura: 0 = la vieja (la mas cercana con linea de tiro), 1..5 = puntuacion ponderada
        // (ver CoberturasPuntuadas). El banco de duelos (CoberturaBench) la cambia por soldado para comparar iteraciones.
        public static int DefaultVersionCobertura = CoberturasPuntuadas.VersionNueva;   // WP4: v5 + F_MULTITUD | F_SENTIDO (antes 5)
        public int VersionCobertura = -1;
        public int VersionDeCobertura => VersionCobertura >= 0 ? VersionCobertura : DefaultVersionCobertura;
        public bool SinCobertura;       // banco de pruebas: el rival "sin IA de cobertura"
        public bool CoberturaPropia;    // fuerza la busqueda autonoma de cobertura (banco de pruebas)
        public float UltimaPresion { get; private set; }
        public int CoberturasElegidas { get; private set; }
        public int CambiosDeCobertura { get; private set; }
        float relojReevaluar;

        float Vida01 => self != null && self.Health != null ? (float)self.Health.Current / Mathf.Max(1, self.Health.MaxHealth) : 1f;
        bool Recargando => self != null && self.Weapon != null && (self.Weapon.IsReloading || self.Weapon.CurrentAmmo <= 0);

        // El jugador manda a este soldado a cubrirse en 'punto': camina, se
        // agacha y se queda ahi hasta recibir otra orden.
        public void IssueCoverOrder(Vector3 punto, Collider dueno)
        {
            if (!bootstrapped) Bootstrap();
            if (SP.Red.CoopDeCampana.OrdenEnRed(self, SP.Red.CoopDeCampana.Orden.Cubrirse, punto)) return;
            // Una orden de cobertura corta el combate en curso: el soldado
            // obedece (IssueMoveOrder, en combate, solo redirige el camino).
            target = null;
            IssueMoveOrder(punto);   // libera cualquier cobertura previa
            coberturaPunto = punto;
            coberturaDueno = dueno;
            coberturaPorOrden = true;
            yendoACobertura = true;
            enCobertura = false;
        }

        // WP4 (#085): los guardias arrancan YA en su cobertura (Operacion.Atrincherar): marcados enCobertura, agachados y con el ciclo
        // oculto/asoma; en reposo se quedan ocultos (ver TickCicloCobertura).
        public void TomarCoberturaInicial(Vector3 punto, Collider dueno)
        {
            if (!bootstrapped) Bootstrap();
            coberturaPunto = punto;
            coberturaDueno = dueno;
            coberturaPorOrden = false;
            yendoACobertura = false;
            enCobertura = true;
            EntrarEnCoberturaBase();
            if (self.Motor != null) self.Motor.SetCrouching(true);
        }

        // Toda orden nueva del jugador suelta la cobertura y el "seguir solo".
        // "Todos quietos": no sigue al jugador ni se mueve hasta recibir otra orden.
        bool quieto;
        CombatStance posturaAntesDeQuieto = CombatStance.Libre;
        public bool Quieto
        {
            get => quieto;
            set
            {
                if (value == quieto) return;
                quieto = value;
                if (value)
                {
                    // Plantado: en Libre pasa a Defensiva (no persigue); en otra postura (p. ej. el
                    // alto el fuego del tutorial) se respeta.
                    posturaAntesDeQuieto = Stance;
                    if (Stance == CombatStance.Libre) Stance = CombatStance.Defensiva;
                }
                else Stance = posturaAntesDeQuieto;
            }
        }

        // Civil: no reacciona al combate (ni ve enemigos ni devuelve fuego), solo sigue ordenes.
        public bool Pasivo { get; set; }

        // R17 (pedidos 2/15): enemigos cuyo puesto lo define su rol (francotirador, emboscada de cohetes, pesado). ReaccionAlDano les cambia el blanco
        // pero NO los saca de Quieto: su propia maquina decide si avanzan.
        public bool PuestoFijoPorRol;
        // R17: segundos sin linea de tiro antes de soltar al blanco (los cazadores persiguen mas).
        public float SegundosSinVerParaSoltar { get => tiempoMaximoSinVisibilidad; set => tiempoMaximoSinVisibilidad = value; }

        // R17: "me pegaron": fija al atacante como blanco aun en Chase/Attack si el blanco actual no tiene linea de tiro y el atacante si.
        // Es el mismo bloque que OnAnyDamage (evt.TargetId == self.Id) pero se puede llamar desde afuera y no solo cuando estaba ocioso.
        public void ReaccionarAGolpe(Soldier atacante)
        {
            if (self == null || Pasivo || self.Health == null || !self.Health.IsAlive) return;
            if (atacante == null || atacante.Health == null || !atacante.Health.IsAlive || atacante == self || atacante.Team == self.Team) return;
            ultimoAtacanteId = atacante.Id;
            tiempoUltimoAtaque = Time.time;
            if (SiguiendoForzado) return;
            bool sinBlanco = target == null || target.Health == null || !target.Health.IsAlive;
            if (sinBlanco || (target != atacante && !TieneLineaDeTiro(target) && TieneLineaDeTiro(atacante))) target = atacante;
            if (State == AiState.Idle || State == AiState.Patrol || State == AiState.MovingToOrder || State == AiState.Follow)
            {
                if (State != AiState.MovingToOrder) hasOrder = false;
                followTarget = null;
                SetState(AiState.Chase);
            }
        }

        // Freeze global de IA (ambos equipos): pedido explicito "mientras este reproduciendose la
        // cinematica inicial no se muevan ni enemigos ni aliados ni dispare". A diferencia de
        // Pasivo (por-instancia, solo bloquea reaccion a combate), esto corta el Tick() entero
        // -- ni sensado, ni movimiento, ni disparo -- para TODOS los AiBrain a la vez. Lo
        // prende/apaga CinematicaDeIntro.
        public static bool IAPausada;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarPausaDeIA() => IAPausada = false;   // R4: sin recarga de dominio sobreviviria entre partidas

        void NuevaOrden()
        {
            // Bug #8: una orden del jugador (seguir, ir, atacar...) al medico que estaba con un pedido de curacion lo dejaba
            // atado al pedido viejo (y Pasivo: no peleaba) hasta 30 s. Cualquier orden que NO venga del propio pedido lo suelta.
            SP.Player.PedidoDeCuracion.SoltarSiEsElEnfermero(self);
            LiberarCobertura();
            seguirAuto = false;
            mantienePosicion = false;
            if (Quieto) Quieto = false;
        }

        // BUG REAL (RTS): una orden de mover a mas de DistanciaParaSeguir (12,5 m) del jugador se deshacia sola. Al llegar, el aliado
        // quedaba "libre" y TickSeguirAlJugador lo mandaba de vuelta con el lider: caminaba hasta el punto y volvia (medido en Play: ordenado
        // a 12 m, llegaba y regresaba a 4 m del lider en ~2 s). Ahora el punto al que lo mandaste es donde se queda, hasta una orden nueva
        // (cualquiera pasa por NuevaOrden) o hasta que el jugador se aleje mas que RadioDeRegresoForzado (45 m: ahi vuelve si o si).
        bool mantienePosicion;
        public bool MantienePosicion => mantienePosicion;

        // Feedback de deteccion: el enemigo que ve a la escuadra marca un "!"
        // rojo sobre su cabeza y suena un aviso (limitado para no saturar).
        static float ultimoAvisoDeteccion = -99f;
        float proximoAvisoPropio;

        void AvisarDeteccion(Soldier detectado)
        {
            if (self.Team != TeamId.Enemy) return;
            if (State == AiState.Chase || State == AiState.Attack) return;
            if (Time.time < proximoAvisoPropio || Time.unscaledTime - ultimoAvisoDeteccion < 0.5f) return;
            proximoAvisoPropio = Time.time + 6f;
            ultimoAvisoDeteccion = Time.unscaledTime;
            Feedback.Accion(SfxKind.EnemySpotted, "!", self.transform.position, Feedback.Bad, aviso: false, pulso: false, volumen: 0.45f);
        }

        void LiberarCobertura()
        {
            bool estaba = enCobertura || yendoACobertura;
            enCobertura = false;
            yendoACobertura = false;
            coberturaPorOrden = false;
            coberturaDueno = null;
            if (estaba && self != null && self.Motor != null) self.Motor.SetCrouching(false);
        }

        public enum CoverSubState { Hidden, Peeking }
        CoverSubState subStateCobertura;
        float relojSubStateCobertura;
        bool esCoberturaDeBorde;
        Vector3 lateralOffset;

        void EntrarEnCoberturaBase()
        {
            subStateCobertura = CoverSubState.Hidden;
            relojSubStateCobertura = DuracionOculto();
            esCoberturaDeBorde = false;
            lateralOffset = Vector3.zero;

            if (coberturaDueno != null)
            {
                if (coberturaDueno.bounds.size.y >= 1.4f)
                {
                    esCoberturaDeBorde = true;
                }
            }
        }

        // Ciclo oculto/asoma. Antes fijo (oculto 1.2-2.0 s, asoma 0.8-1.4 s: dispara ~40% del tiempo). Con F_CICLO depende de la vida:
        // sano asoma casi todo el tiempo, herido se esconde mas.
        float DuracionOculto()
        {
            if (!CoberturasPuntuadas.Usa(VersionDeCobertura, CoberturasPuntuadas.F_CICLO)) return UnityEngine.Random.Range(1.2f, 2.0f);
            return Mathf.Lerp(0.35f, 1.8f, 1f - Vida01) * UnityEngine.Random.Range(0.85f, 1.15f);
        }

        float DuracionAsomado()
        {
            if (!CoberturasPuntuadas.Usa(VersionDeCobertura, CoberturasPuntuadas.F_CICLO)) return UnityEngine.Random.Range(0.8f, 1.4f);
            return Mathf.Lerp(2.2f, 0.7f, 1f - Vida01) * UnityEngine.Random.Range(0.85f, 1.15f);
        }

        void TickCicloCobertura(float dt)
        {
            if (!enCobertura) return;

            bool isReloading = self.Weapon != null && self.Weapon.IsReloading;
            bool isMagazineEmpty = self.Weapon != null && self.Weapon.CurrentAmmo <= 0;

            // WP4 (#085): sin blanco (guardia atrincherado, aliado que ya termino el combate) la cobertura se queda oculta y quieta: no
            // sube y baja cada segundo. Vale tambien para la que ORDENO el jugador: antes se excluia, y sin nadie a quien tirarle el
            // aliado pasaba ~0,35 s agachado y ~2,2 s parado asomandose (con vida llena), contra el "se agacha y se queda ahi" de la orden
            // (y de #164). La vista de la IA no baja al agacharse, asi que oculto sigue detectando; con blanco el ciclo es el de siempre.
            bool reposo = target == null && State != AiState.Attack && State != AiState.Chase;
            // Bug #251 ("quiero que cada tanto se asomen para disparar"): el defensor de un sector sin blanco NO queda oculto para siempre: cada
            // 3-6 s se asoma ~1,5 s a vigilar (y dispara si ve algo). Los guardias atrincherados y las coberturas por orden siguen quietos.
            bool escanea = reposo && Stance == CombatStance.Defensiva;
            if (reposo && !escanea) { subStateCobertura = CoverSubState.Hidden; relojSubStateCobertura = 0.4f; }
            else relojSubStateCobertura -= dt;

            if (reposo && !escanea) { }
            else if (escanea)
            {
                if (relojSubStateCobertura <= 0f)
                {
                    if (subStateCobertura == CoverSubState.Hidden && !isReloading && !isMagazineEmpty)
                    {
                        subStateCobertura = CoverSubState.Peeking;
                        relojSubStateCobertura = UnityEngine.Random.Range(1.2f, 1.9f);
                        if (esCoberturaDeBorde)
                        {
                            Vector3 frente = Coberturas.FrenteDe(coberturaPunto, coberturaDueno);
                            lateralOffset = Vector3.Cross(Vector3.up, frente).normalized * (UnityEngine.Random.value < 0.5f ? 0.6f : -0.6f);
                        }
                    }
                    else
                    {
                        subStateCobertura = CoverSubState.Hidden;
                        relojSubStateCobertura = UnityEngine.Random.Range(3f, 6f);
                    }
                }
            }
            else if (subStateCobertura == CoverSubState.Peeking && isMagazineEmpty)
            {
                subStateCobertura = CoverSubState.Hidden;
                if (self.Weapon != null) self.Weapon.Reload();
                relojSubStateCobertura = (self.Weapon != null && self.Weapon.ReloadRemaining > 0f) ? self.Weapon.ReloadRemaining : 1.5f;
            }
            else if (relojSubStateCobertura <= 0f)
            {
                if (subStateCobertura == CoverSubState.Hidden)
                {
                    if (isReloading || isMagazineEmpty)
                    {
                        relojSubStateCobertura = 0.1f;
                    }
                    else
                    {
                        subStateCobertura = CoverSubState.Peeking;
                        relojSubStateCobertura = DuracionAsomado();
                        
                        if (esCoberturaDeBorde)
                        {
                            Vector3 frente = Coberturas.FrenteDe(coberturaPunto, coberturaDueno);
                            Vector3 derecha = Vector3.Cross(Vector3.up, frente).normalized;
                            if (target != null)
                            {
                                Vector3 toTarget = target.transform.position - coberturaPunto;
                                if (Vector3.Dot(toTarget, derecha) < 0) derecha = -derecha;
                            }
                            lateralOffset = derecha * 0.6f;
                        }
                    }
                }
                else
                {
                    subStateCobertura = CoverSubState.Hidden;
                    relojSubStateCobertura = DuracionOculto();
                }
            }

            Vector3 targetPos = coberturaPunto;
            if (subStateCobertura == CoverSubState.Peeking && esCoberturaDeBorde)
            {
                targetPos = coberturaPunto + lateralOffset;
            }

            Vector3 disp = targetPos - self.transform.position;
            disp.y = 0f;
            if (disp.sqrMagnitude > 0.01f && !(SeparandoseDeUnCompanero && disp.sqrMagnitude < 1f))   // WP4 (#086): sin tironear mientras se separa
            {
                self.Motor.Move(disp.normalized, dt);
            }

            if (State != AiState.Attack)
            {
                if (subStateCobertura == CoverSubState.Hidden)
                    self.Motor.SetCrouching(true);
                else
                    self.Motor.SetCrouching(esCoberturaDeBorde);
            }
        }

        // Llegada a la cobertura ordenada.
        void EntrarEnCobertura()
        {
            enCobertura = true;
            yendoACobertura = false;
            hasOrder = false;
            ClearPath();
            SetState(AiState.Idle);
            EntrarEnCoberturaBase();
            self.Motor.SetCrouching(true);
            // Mira hacia afuera del obstaculo (hacia donde vendria el enemigo).
            if (coberturaDueno != null)
            {
                var c = coberturaDueno.bounds.center;
                var f = coberturaPunto - new Vector3(c.x, coberturaPunto.y, c.z);
                f.y = 0f;
                // R19 (punto 9 / bug994o E4): el "dt" de 10 s giraba en el acto; ahora respeta el giro de clase (el escudero, x0,14, ya no encara de golpe
                // al llegar a una cobertura: con x0,14 el paso queda en ~6 grados y el resto lo gira su motor lento). Los demas (x1) siguen encarando al instante.
                if (f.sqrMagnitude > 0.01f) self.Motor.LookTowards(coberturaPunto + f.normalized * 5f, 10f * Mathf.Min(1f, self.Motor.FactorDeGiro * self.Motor.FactorDeGiro));
            }
            Feedback.Accion(SfxKind.CoverTake, null,
                self.transform.position, Feedback.Cover, aviso: false, pulso: true, volumen: 0.5f);
        }

        // Vigila que el obstaculo que lo cubre siga en pie. Barato: cuatro
        // veces por segundo.
        void TickCobertura(float dt)
        {
            if (!enCobertura && !yendoACobertura) return;
            relojVigilancia += dt;
            if (relojVigilancia < 0.25f) return;
            relojVigilancia = 0f;
            if (coberturaDueno == null || Coberturas.Vigente(coberturaDueno)) return;
            PerderCobertura();
        }

        // "Se dio cuenta": la cobertura se destruyo. Busca otra cerca; si no
        // hay, pelea de pie.
        void PerderCobertura()
        {
            bool ordenada = coberturaPorOrden;
            var donde = self.transform.position;
            enCobertura = false;
            yendoACobertura = false;
            coberturaDueno = null;
            Feedback.Accion(SfxKind.CoverLost,
                ordenada ? $"¡{self.DisplayName.ToUpperInvariant()}: COBERTURA DESTRUIDA!" : "¡COBERTURA DESTRUIDA!",
                donde, Feedback.Warn, aviso: ordenada, pulso: false, volumen: 0.6f);
            self.Motor.SetCrouching(false);

            if (Coberturas.TryCercano(donde, 14f, out var nuevo, out var dueno) && (nuevo - donde).sqrMagnitude > 0.5f)
            {
                if (ordenada) IssueCoverOrder(nuevo, dueno);
                else
                {
                    coberturaPunto = nuevo;
                    coberturaDueno = dueno;
                    yendoACobertura = true;
                    PlanPathTo(nuevo);
                }
            }
            else coberturaPorOrden = false;
        }

        // Enemigo en combate: va a una cobertura desde la que pueda seguir
        // disparando, se agacha y dispara. Devuelve true mientras esta
        // CORRIENDO hacia ella (ese tick no dispara).
        bool TickCoberturaTactica(float dt)
        {
            if (!BuscaCoberturaSolo || target == null) return false;

            if (yendoACobertura)
            {
                self.Motor.SetCrouching(false);
                if (FuegoDeCoberturaHerido(dt)) return true;
                if (AdvanceTo(coberturaPunto, 0.6f, dt)) EntrarEnCoberturaTactica();
                else return true;
            }

            int version = VersionDeCobertura;
            if (enCobertura)
            {
                // v5: ya cubierto, pero si cambio la situacion (se hirio, recargo, hay otra claramente mejor) se muda.
                if (CoberturasPuntuadas.Usa(version, CoberturasPuntuadas.F_MUDARSE) && !coberturaPorOrden)
                {
                    relojReevaluar -= dt;
                    if (relojReevaluar <= 0f)
                    {
                        relojReevaluar = 2.5f;
                        if (CoberturasPuntuadas.TryElegir(self.transform.position, target, self, 12f, EffectiveAttackRange, Vida01, version, Recargando, coberturaPunto, out var otra)
                            && (otra.punto - coberturaPunto).sqrMagnitude > 2f * 2f)
                        {
                            // Puntaje de la actual: se re-evalua restringido a ella con la histeresis ya sumada.
                            if (CoberturasPuntuadas.TryElegir(coberturaPunto, target, self, 1.2f, EffectiveAttackRange, Vida01, version, Recargando, coberturaPunto, out var actualE)
                                ? otra.puntaje > actualE.puntaje + 0.5f : true)
                            {
                                CambiosDeCobertura++;
                                coberturaPunto = otra.punto; coberturaDueno = otra.dueno;
                                enCobertura = false; yendoACobertura = true;
                                PlanPathTo(otra.punto);
                                return true;
                            }
                        }
                    }
                }
                return false;
            }

            relojTactico -= dt;
            if (relojTactico > 0f) return false;
            if (!CoberturasPuntuadas.PuedeBuscar()) { relojTactico = 0.02f; return false; }   // sin presupuesto este frame (busquedas con raycasts): reintenta el proximo
            relojTactico = 0.5f + (self.Id % 5) * 0.08f;   // #227: antes 1,2 s + 0,15 por Id: tardaban en decidir cubrirse

            float dActual = Vector3.Distance(self.transform.position, target.transform.position);
            // Decision ponderada: sano y sin presion NO se cubre (cubrirse cuesta fuego: solo dispara mientras asoma)...
            bool sinPresion = false;
            if (CoberturasPuntuadas.Usa(version, CoberturasPuntuadas.F_DECIDIR))
            {
                int amenazas = CoberturasPuntuadas.AmenazasSobre(self);
                UltimaPresion = CoberturasPuntuadas.Presion(Vida01, Recargando, amenazas, dActual, EffectiveAttackRange);
                sinPresion = UltimaPresion <= CoberturasPuntuadas.UmbralDeCubrirse;
            }
            Vector3 punto; Collider dueno;
            if (sinPresion)
            {
                // ...salvo (bug #061) una cobertura A MANO desde la que sigue disparando: cuesta poco y es lo que haria
                // cualquiera. Medido en la ciudad: con 26 enemigos peleando se cubria 1, porque la escuadra (3) no alcanza
                // para "presionar" a un enemigo sano.
                if (!CoberturasPuntuadas.TryElegir(self.transform.position, target, self, RadioDeCoberturaAMano, EffectiveAttackRange, Vida01, version, Recargando, null, out var cerca, Herido ? float.MaxValue : dActual + MargenParaCubrirse)
                    || !cerca.puedeDisparar) { sinCoberturaAMano = true; return false; }
                punto = cerca.punto; dueno = cerca.dueno;
            }
            else if (version >= 1)
            {
                // WP4: un sano no se aleja del blanco para cubrirse (el herido si: se protege); el filtro va DENTRO de la eleccion para que
                // no descarte la mejor por una peor que si sirve.
                float tope = Herido ? float.MaxValue : dActual + MargenParaCubrirse;
                if (!CoberturasPuntuadas.TryElegir(self.transform.position, target, self, RadioDeCoberturaAMano, EffectiveAttackRange, Vida01, version, Recargando, null, out var el, tope)) { sinCoberturaAMano = true; return false; }
                punto = el.punto; dueno = el.dueno;
            }
            else if (!Coberturas.TryCoberturaDeTiro(self.transform.position, target, self, 12f,
                    EffectiveAttackRange * 0.45f, EffectiveAttackRange * 0.9f, out punto, out dueno)) return false;
            sinCoberturaAMano = false;
            CoberturasElegidas++;
            // Solo si de verdad cambia algo: no correr 1 m, ni alejarse.
            if ((punto - self.transform.position).sqrMagnitude < 1.5f * 1.5f)
            {
                // WP4: ya esta parado en la cobertura que eligio (la tomo en el camino o es su puesto): la ocupa de verdad (agachado y con el
                // ciclo oculto/asoma) en vez de quedarse al descubierto a un paso de ella.
                coberturaPunto = punto; coberturaDueno = dueno; coberturaPorOrden = false;
                EntrarEnCoberturaTactica();
                return false;
            }
            if (!Herido && Vector3.Distance(punto, target.transform.position) > dActual + MargenParaCubrirse) return false;   // WP4: el herido si puede alejarse

            coberturaPunto = punto;
            coberturaDueno = dueno;
            coberturaPorOrden = false;
            yendoACobertura = true;
            PlanPathTo(punto);
            // Un solo grito por escuadra cada 6 s (sonaba 37 veces en 2 min), y con su sonido, no el de "enemigo a la vista".
            if (Time.time >= proximoGrito || proximoGrito - Time.time > SegundosEntreGritos + 0.1f)   // lo segundo: partida nueva (con margen: el redondeo lo gritaba dos veces)
            {
                proximoGrito = Time.time + SegundosEntreGritos;
                Feedback.Accion(SfxKind.CoverTake, "¡A CUBIERTO!", self.transform.position, Feedback.Bad, aviso: false, pulso: false, volumen: 0.45f);
            }
            return true;
        }

        const float SegundosEntreGritos = 6f;
        static float proximoGrito;

        void EntrarEnCoberturaTactica()
        {
            enCobertura = true;
            yendoACobertura = false;
            EntrarEnCoberturaBase();
            self.Motor.SetCrouching(true);
        }

        // ------------------------------------------------------------------
        // Seguir al jugador cuando se aleja
        // ------------------------------------------------------------------
        bool seguirAuto;
        static float ultimoAvisoDeSeguir = -99f;
        // Mas alla de esto el aliado "se fue del minimapa" y vuelve si o si (bug #16).
        public static float RadioDeRegresoForzado = 45f;
        public static float RadioDeSeguirEnCombateCubierto = 25f;
        float proximoRegresoForzado, ultimoAvisoRegreso = -99f;
        public int RegresosForzados { get; private set; }

        public bool SiguiendoAlJugador => seguirAuto;

        // Velocidad del lider medida entre ticks (solo horizontal). Por encima de esto se lo considera "en marcha".
        const float VelocidadDeLiderEnMarcha = 0.5f;
        Vector3 posLiderAnterior;
        Soldier liderMedido;

        float atascadoSeg;

        void TickSeguirAlJugador(float dt)
        {
            // BUG REAL: el civil (Pasivo=true, "no reacciona a nada, solo
            // sigue ordenes") quedaba afuera de este chequeo -- este
            // llamado auto-sigue-al-lider corre para CUALQUIER aliado
            // libre que este lejos, sin mirar Pasivo. Resultado: el civil
            // arrancaba a caminar hacia el jugador desde su escondite ni
            // bien aparecia, en vez de esperar a que el jugador se acerque
            // (la mecanica real de rescate en MisionDirector.TickRescatar).
            // La orden explicita de seguir que llega despues del rescate
            // (MisionDirector.SeguirAlJugador -> OrderService.IssueFollowOrder)
            // no pasa por aca, asi que este guard no la afecta.
            if (self.Team != TeamId.Player || Quieto || Pasivo) return;
            if (mantienePosicion && SP.Dominio.DominioDirector.Activo != null) return;   // Dominio: quien sostiene una bandera no vuelve solo
            if (SP.Dominio.DominioDirector.TropaAutonoma) return;   // fase 4 (F): la tropa actua sola; sigue solo quien recibe la orden
            var lider = AjustesDeEscuadra.Lider;
            if (lider == null || lider == self || lider.Health == null || !lider.Health.IsAlive || !lider.gameObject.activeInHierarchy)
            {
                if (seguirAuto) DejarDeSeguirAuto();
                return;
            }

            var d = lider.transform.position - self.transform.position;
            d.y = 0f;
            float dist = d.magnitude;

            var paso = lider.transform.position - posLiderAnterior;
            paso.y = 0f;
            bool liderEnMarcha = liderMedido == lider && dt > 0f && paso.magnitude / dt > VelocidadDeLiderEnMarcha;
            posLiderAnterior = lider.transform.position;
            liderMedido = lider;

            // Perro guardian anti-trabado (bug "aliados no avanzan / NavMesh"): lejos del lider, en Follow y sin avanzar durante 3 s ->
            // se reordena el seguimiento; si pasan 6 s trabado y esta muy lejos, se lo reubica en el NavMesh cerca del lider.
            if (State == AiState.Follow && dist > 12f && agent != null && agent.enabled && agent.isOnNavMesh && agent.velocity.sqrMagnitude < 0.01f)
            {
                atascadoSeg += dt;
                if (atascadoSeg > 3f && atascadoSeg - dt <= 3f) IssueFollowOrder(lider, default, 4f);
                if (atascadoSeg > 6f)
                {
                    atascadoSeg = 0f;
                    var cerca = lider.transform.position - lider.transform.forward * 4f;
                    if (dist > 30f && UnityEngine.AI.NavMesh.SamplePosition(cerca, out var nv, 6f, UnityEngine.AI.NavMesh.AllAreas))
                    {
                        // Warp tambien escribe el transform (a los PIES): sin devolverle el pivote queda hundido baseOffset (ver SincronizarAgente).
                        if (agent.Warp(nv.position))
                        {
                            transform.position = nv.position + Vector3.up * agent.baseOffset;
                            agentTieneDestino = false;
                        }
                    }
                }
            }
            else atascadoSeg = 0f;

            // Bug #16: "si los aliados desaparecen de la visibilidad del minimapa, si o si vienen hacia mi; les costo mucho venir y
            // se distraen con un enemigo". Mas lejos que RadioDeRegresoForzado vuelven SI O SI: seguimiento forzado (no se
            // enganchan con ningun enemigo durante el lapso), renovado mientras sigan lejos. Solo se respeta lo que el jugador
            // fijo a proposito: ALTO (Quieto), montar un vehiculo, una cobertura ordenada, una orden explicita de IR/ATACAR, o que
            // este atendiendo un pedido de curacion.
            if (dist > RadioDeRegresoForzado && mountTarget == null && !coberturaPorOrden && !MontadoEnVehiculo
                && !(hasOrder && State != AiState.Follow) && SP.Player.PedidoDeCuracion.Enfermero != self)
            {
                if (Time.time >= proximoRegresoForzado)
                {
                    proximoRegresoForzado = Time.time + 3.5f;
                    IssueFollowOrder(lider, default, 4f);
                    seguirAuto = true;
                    RegresosForzados++;
                    if (Time.time - ultimoAvisoRegreso > 8f)
                    {
                        ultimoAvisoRegreso = Time.time;
                        SP.Core.SesionLog.Evento(System.FormattableString.Invariant($"{self.DisplayName} estaba a {dist:0} m (fuera del minimapa): vuelve SI O SI con {lider.DisplayName}"));
                    }
                }
                return;
            }

            if (seguirAuto)
            {
                bool enCombate = State == AiState.Chase || State == AiState.Attack || State == AiState.MovingToAttackOrder;
                if (State != AiState.Follow && !enCombate) { seguirAuto = false; return; }
                // Se suelta al llegar cerca SOLO si el lider esta quieto. BUG REAL: la ranura de la formacion (al costado, a
                // DistanciaLateralFormacion = 2,5 m) cae dentro de DistanciaParaDetenerse (4 m): el aliado llegaba a su lugar,
                // se soltaba ahi mismo, quedaba parado mientras el jugador seguia caminando y recien volvia a seguirlo a 12,5 m.
                // Nunca iba "a mis lados, visible" (pedido de la formacion lateral); medido en Play: 4 a 8 m atras.
                if (State == AiState.Follow && dist <= AjustesDeEscuadra.DistanciaParaDetenerse && !liderEnMarcha) DejarDeSeguirAuto();
                return;
            }

            // Pedido explicito: "si me alejo mucho no importa si estan
            // atacando o siendo atacados, vuelven a seguirme si no estan
            // fijados o sobre algo". Antes "libre" exigia Idle/Patrol Y
            // target==null: un soldado que estaba peleando (o que se fue
            // solo a una cobertura de tiro lejana persiguiendo a un enemigo
            // que ve de lejos, como el francotirador) nunca calificaba para
            // el llamado automatico, sin importar cuanto se alejara. Ahora
            // Chase/Attack SIN orden explicita de ataque tambien cuentan
            // como "libre": si el jugador se aleja lo suficiente el soldado
            // corta lo que esta haciendo y vuelve. Lo que SI lo "fija" y
            // sigue respetandose: una orden explicita (hasOrder/orderIsAttack),
            // estar montando un vehiculo, o una cobertura pedida a mano
            // (coberturaPorOrden) -- eso solo se suelta con otra orden.
            bool enCombateSinOrden = (State == AiState.Chase || State == AiState.Attack) && !orderIsAttack;
            bool libre = (State == AiState.Idle || State == AiState.Patrol || enCombateSinOrden) && !hasOrder && mountTarget == null && !mantienePosicion;
            if (!libre || yendoACobertura) return;
            if (enCobertura && (coberturaPorOrden || !AjustesDeEscuadra.SeguirDesdeCobertura)) return;
            // WP4 (#074): un aliado que pelea desde SU cobertura no la suelta por seguir al jugador mientras este no se aleje de verdad
            // (antes, a mas de 12,5 m, salia corriendo a juntarse y se lanzaba al descubierto).
            if (enCobertura && enCombateSinOrden && dist <= RadioDeSeguirEnCombateCubierto) return;
            // Herido y replegandose (#087): no se lo arrastra de vuelta al lider hasta que termine el repliegue (salvo el regreso forzado).
            if (enRepliegue) return;
            if (dist <= AjustesDeEscuadra.DistanciaParaSeguir) return;

            ComenzarSeguirAlJugador(lider);
        }

        void TickAgachadoContagio()
        {
            if (self.Team != TeamId.Player) return;
            var playerBrain = SP.Player.PlayerBrain.Activo;
            if (playerBrain == null || playerBrain.Current == null) return;
            
            var possessed = playerBrain.Current;
            if (possessed == self) return;

            if (State != AiState.Follow || followTarget != possessed) return;

            float dist = Vector3.Distance(transform.position, possessed.transform.position);
            if (dist <= 8f)
            {
                bool crouch = possessed.Motor.IsCrouching;
                if (!crouch && enCobertura) return;
                self.Motor.SetCrouching(crouch);
            }
        }

        void ComenzarSeguirAlJugador(Soldier lider)
        {
            LiberarCobertura();
            target = null;
            hasOrder = true;
            orderIsAttack = false;
            mountTarget = null;
            orderQueue.Clear();
            orderDestination = self.transform.position;   // si el combate lo desvia, no vuelve a un punto viejo
            ClearPath();
            followTarget = lider;

            int idx = 0;
            foreach (var s in SP.Core.ActorRegistry.All)
            {
                if (s == self) continue;
                if (s.Brain != null && s.Brain.FollowTarget == lider) idx++;
            }
            int row = (idx / 2) + 1;
            float sign = (idx % 2 == 0) ? 1f : -1f;
            float px = sign * row * AjustesDeEscuadra.DistanciaLateralFormacion;
            // BUG REAL reportado jugando: la primer fila (los dos aliados
            // mas comunes, escuadra chica) iba en cuña BEHIND -- en la
            // camara en primera persona del jugador quedaban fuera de
            // cuadro, detras del hombro, invisibles mientras caminabas.
            // Pedido explicito: "que vayan a mis lados, visibles". La
            // primera fila ahora va EXACTO al costado (pz=0); solo si hay
            // mas de dos aliados siguiendote, las filas siguientes se caen
            // un poco hacia atras para no pisar a la fila de adelante.
            float pz = -(row - 1) * AjustesDeEscuadra.DistanciaAtrasFormacion;
            followOffsetLocal = new Vector3(px, 0f, pz);

            seguirAuto = true;
            SetState(AiState.Follow);
            forceSense = true;

            if (Time.unscaledTime - ultimoAvisoDeSeguir > 4f)
            {
                ultimoAvisoDeSeguir = Time.unscaledTime;
                // Pedido explicito: quitar el cartel "ALIADOS TE SIGUEN" -- molesta.
                // Se deja solo el sonido (sin texto no hay WorldTag ni AlertQueue,
                // ver Feedback.Accion) como confirmacion de que la orden llego.
                Feedback.Accion(SfxKind.FollowCall, null, self.transform.position, Feedback.Ok, aviso: true, pulso: true, volumen: 0.5f);
            }
        }

        void DejarDeSeguirAuto()
        {
            seguirAuto = false;
            if (State != AiState.Follow) return;
            hasOrder = false;
            followTarget = null;
            followOffsetLocal = Vector3.zero;
            ClearPath();
            SetState(AiState.Idle);
        }

        // ------------------------------------------------------------------
        // Objetivo dinamico: distancia + vision
        // ------------------------------------------------------------------
        // Antes: "el enemigo mas cercano en el radio de vision", y una vez
        // elegido se lo perseguia hasta perderlo. Ahora se pondera:
        //   - distancia (mas cerca = mejor)
        //   - vision: dentro del radio de vision se lo "siente" (como
        //     siempre); mas alla, hasta 1,6x, solo si esta DENTRO DEL CONO
        //     frontal y con LINEA DE TIRO
        //   - sin linea de tiro pesa mas (mejor uno que se ve que uno
        //     detras de una pared)
        //   - quien acaba de dispararme pesa mas; el herido, un poco mas
        //   - el objetivo actual tiene ventaja (histeresis): no salta de uno
        //     a otro por diferencias minimas
        public const float AlcanceExtendido = 1.6f;
        public const float SemiconoDeVision = 100f;
        readonly List<Soldier> candidatos = new List<Soldier>(16);
        int ultimoAtacanteId = -1;
        float tiempoUltimoAtaque = -99f;
        float relojRetarget;

        public float PuntajeDeObjetivo(Soldier s)
        {
            if (s == null || self == null) return float.MaxValue;
            var pos = self.transform.position;
            float dist = Vector3.Distance(pos, s.transform.position);
            bool linea = TieneLineaDeTiro(s);
            float p = dist;
            if (!linea) p += 12f;
            if (s.Id == ultimoAtacanteId && Time.time - tiempoUltimoAtaque < 4f) p -= 10f;
            if (s.Health != null && s.Health.MaxHealth > 0 && s.Health.Current < s.Health.MaxHealth * 0.4f) p -= 3f;
            if (s == target) p -= 5f;
            return p;
        }

        bool EnElCono(Soldier s)
        {
            var d = s.transform.position - self.transform.position;
            d.y = 0f;
            if (d.sqrMagnitude < 0.0001f) return true;
            return Vector3.Angle(self.transform.forward, d) <= SemiconoDeVision;
        }

        Soldier MejorObjetivoVisible()
        {
            float vision = EffectiveVisionRange * SP.Efectos.InfluenciaDeCampo.VisionEfectiva;
            // D6: a quien esta bajo una bengala o un reflector se lo ve un 40% mas lejos.
            float extraPorLuz = SP.Efectos.InfluenciaDeCampo.Hay(SP.Efectos.TipoDeInfluencia.Luz) ? SP.Efectos.InfluenciaDeCampo.FactorDeDeteccionConLuz : 1f;
            var equipo = self.Team;
            // BUG REAL ("perdes porque murio el rehen sin haber hecho nada raro"): el civil (Role ==
            // Civilian) es un no-combatiente Pasivo -- no ve enemigos ni devuelve fuego (ver
            // Pasivo mas arriba) -- pero antes de este chequeo SI calificaba como blanco valido para
            // cualquier enemigo que lo viera, igual que un soldado mas. Como queda visible desde el
            // arranque de la mision (SpawnCivilOculto en MisionDirector.Start), bastaba que un
            // enemigo de patrulla le tuviera linea de vision en cualquier momento de Infiltrar o
            // Resistir para matarlo sin que el jugador pudiera hacer nada -- y TickRescatar/
            // TickEscapar pierden la mision apenas Civil.Health.IsAlive da false. Un rehen indefenso
            // no deberia ser un objetivo militar prioritario: se lo excluye del sensado de enemigos.
            SpatialGrid.QueryInRange(self.transform.position, vision * AlcanceExtendido * extraPorLuz, candidatos,
                s => s.Health != null && s.Health.IsAlive && s.Team != equipo && s.Role != RoleType.Civilian);

            Soldier mejor = null;
            float mejorPuntaje = float.MaxValue;
            for (int i = 0; i < candidatos.Count; i++)
            {
                var s = candidatos[i];
                if (Ignorando(s)) continue;   // descartado por inalcanzable (ver VigilarInalcanzable)
                // Un enemigo INACTIVO (oculto o apagado) no se puede ni ver ni alcanzar: los aliados lo elegian igual, entraban en Attack,
                // volvian a Patrol y lo re-sensaban en bucle, quedando clavados lejos del lider (bug "aliados que no avanzan").
                if (!s.gameObject.activeInHierarchy) continue;   // el soldado montado esta inactivo: al tanque lo ataca TickAtaqueAVehiculo, no se lo "ve" en el punto donde subio
                float dist = Vector3.Distance(self.transform.position, s.transform.position);
                // De noche un enemigo ve a distancia completa solo a quien esta iluminado (ver IluminacionTactica).
                bool alumbrado = extraPorLuz > 1f && SP.Efectos.InfluenciaDeCampo.Consultar(SP.Efectos.TipoDeInfluencia.Luz, s.transform.position);
                if (extraPorLuz > 1f && !alumbrado && dist > vision * AlcanceExtendido) continue;
                // El fuego tambien ilumina: quien esta junto a el no se beneficia de la oscuridad.
                if (Bandos.ComoRival(equipo) && !alumbrado && !SP.Efectos.InfluenciaDeCampo.Consultar(SP.Efectos.TipoDeInfluencia.Fuego, s.transform.position)
                    && dist > IluminacionTactica.VisionContra(s.transform.position, vision)) continue;
                // Vegetacion alta y crater: agachado adentro cuesta mas verlo (salvo que acabe de disparar o este encima).
                if (!alumbrado && dist > 2.5f) { float oculto = OcultacionDe(s); if (oculto < 1f && dist > vision * oculto) continue; }
                if (dist > (alumbrado ? vision * extraPorLuz : vision))
                {
                    // Vision extendida: cono + linea de tiro.
                    if (!EnElCono(s) || !TieneLineaDeTiro(s)) continue;
                }
                else if (dist > 2.5f && !VeFisicamente(s)) continue;   // bug #145: "me ven a traves de obstaculos": sin pared en el medio, si no, no se lo detecta
                float p = PuntajeDeObjetivo(s);
                if (p < mejorPuntaje) { mejorPuntaje = p; mejor = s; }
            }
            return mejor;
        }

        // En pleno combate: cada 0.5 s se revisa si aparecio un blanco
        // claramente mejor que el actual (una orden de atacar explicita no se
        // cambia).
        void TickRetarget(float dt)
        {
            if (orderIsAttack || target == null) return;
            if (State != AiState.Chase && State != AiState.Attack) return;
            relojRetarget += dt;
            if (relojRetarget < 0.5f) return;
            relojRetarget = 0f;

            var mejor = MejorObjetivoVisible();
            if (mejor == null || mejor == target) return;
            if (PuntajeDeObjetivo(mejor) + 4f >= PuntajeDeObjetivo(target)) return;
            target = mejor;
            segundosSinLineaDeTiro = 0f;
        }
    }
}
