using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Core;
using SP.Player;

namespace SP.Ai.Goap
{
    // Conducta GOAP opcional de UNA unidad, enganchada a su AiBrain. Solo toma el control en las conductas especiales
    // (cubrirse, flanquear, reanimar, pedir refuerzos, retirarse); para avanzar y disparar devuelve false y sigue la IA de
    // siempre. Sin este componente el cerebro no cambia en nada.
    public sealed class AgenteGoap : MonoBehaviour, IConductaDeIA
    {
        public PerfilGoap perfil = new PerfilGoap();

        const float SegundosEntrePercepciones = 0.3f;
        const float SegundosDeRadio = 1.2f;
        const float SegundosMaximosDeAccion = 9f;
        const float SegundosDeCombateDelegado = 4f;
        const float SegundosEntreReplanes = 2.5f;   // despues se replanifica con la situacion nueva
        const float DistanciaParaReanimar = 1.8f;

        Soldier self;
        AiBrain brain;
        float reloj, proximaPercepcion, inicioDeAccion, radio, progreso, proximosRefuerzos, ultimoDano = -99f, cubiertoHasta, flancoHasta, aSalvoHasta;
        int vidaAnterior = -1;
        Situacion situacion;
        ulong hechos;
        Soldier amenaza, caido;
        readonly int[] plan = new int[Planificador.LargoMaximoDePlan];
        int largo, paso;
        bool destinoListo;
        Vector3 destino;
        Collider duenoDeCobertura;
        readonly float[] costos = new float[16];
        Meta metaDelPlan, metaPedida;
        ulong hechosPedidos, actosAnotados;
        float pedidoEn;
        public float CostoDelPlan { get; private set; }

        // Para el visor y las pruebas.
        public Meta Meta => metaDelPlan;
        public ulong HechosActuales => hechos;
        public int LargoDelPlan => largo;
        public int PasoActual => paso;
        public Acto ActoDelPlan(int i) => (Acto)plan[i];
        public bool TienePlan => paso < largo;
        public bool TieneDestino => TienePlan && destinoListo;
        public Vector3 Destino => destino;
        public Soldier Soldado => self;
        public int Version { get; private set; }
        internal bool EsperandoPlan;
        public int Turno { get; internal set; }
        public float DesfaseDePercepcion => (Turno % 7) * 0.01f;

        public void Configurar(PerfilGoap p) => perfil = p;

        public void Enganchar()
        {
            if (self == null) self = GetComponent<Soldier>();
            if (self == null || self.Brain == null) return;
            brain = self.Brain;
            brain.Conducta = this;
            if (!ServicioGoap.Agentes.Contains(this)) ServicioGoap.Agentes.Add(this);
        }

        public void Soltar()
        {
            AbandonarPlan();
            if (brain != null && ReferenceEquals(brain.Conducta, this)) brain.Conducta = null;
            ServicioGoap.Agentes.Remove(this);
            EsperandoPlan = false;
        }

        void OnEnable() => Enganchar();
        void OnDisable() => Soltar();

        // El cerebro muerto no llega a Tick: se suelta el plan desde aca.
        void Update()
        {
            if (TienePlan && self != null && !self.Health.IsAlive) { AbandonarPlan(); vidaAnterior = -1; }
        }

        public bool Tick(float dt)
        {
            reloj += dt;
            int vida = self.Health.Current;
            if (vidaAnterior >= 0 && vida < vidaAnterior) ultimoDano = reloj;
            vidaAnterior = vida;
            if (!brain.GoapPuedeDecidir || ActivadorGoap.EstaOcupado(self)) { AbandonarPlan(); return false; }

            if (reloj >= proximaPercepcion)
            {
                proximaPercepcion = reloj + SegundosEntrePercepciones + DesfaseDePercepcion;
                Percibir();
                var meta = DominioDeSoldado.ElegirMeta(hechos, situacion, perfil);
                // Se replanifica sin plan, al cambiar la meta o un hecho, o cada SegundosEntreReplanes.
                if (meta != Meta.Ninguna && (!TienePlan || meta != metaDelPlan || hechos != hechosPedidos || reloj - pedidoEn >= SegundosEntreReplanes))
                { metaPedida = meta; hechosPedidos = hechos; pedidoEn = reloj; ServicioGoap.Pedir(this); }
                else if (meta == Meta.Ninguna && TienePlan) AbandonarPlan();
            }
            return TienePlan && Ejecutar(dt);
        }

        // ---------------------------------------------------------------- percepcion (sin asignaciones)
        void Percibir()
        {
            var yo = transform.position;
            amenaza = brain.GoapAmenaza();
            situacion = default;
            situacion.Vida01 = (float)self.Health.Current / Mathf.Max(1, self.Health.MaxHealth);
            situacion.BajoFuego = reloj - ultimoDano < 3f;

            Soldier mejorCaido = null;
            float mejor = perfil.radioDeReanimacion;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s == self || !s.gameObject.activeInHierarchy || s.Health == null) continue;
                float d = Vector3.Distance(yo, s.transform.position);
                if (s.Team == self.Team)
                {
                    if (s.Health.IsAlive)
                    {
                        if (d <= perfil.radioDePercepcion) situacion.Aliados++;
                        if (amenaza != null && s.Brain != null && s.Brain.CurrentTarget == amenaza) situacion.AliadosSobreLaAmenaza++;
                    }
                    else if (perfil.reanima && d <= mejor && Reanimacion.EstaCaido(s) && !OtroLoAtiende(s)) { mejor = d; mejorCaido = s; }
                }
                else if (s.Health.IsAlive && !s.Encarcelado && d <= perfil.radioDePercepcion) situacion.Enemigos++;
            }
            if (caido == null || !Reanimacion.EstaCaido(caido) || !TienePlan) caido = mejorCaido;
            if (caido != null) situacion.DistanciaAlCaido = Vector3.Distance(yo, caido.transform.position);

            ulong e = 0;
            if (amenaza != null)
            {
                e |= Hechos.HayAmenaza;
                if (brain.TieneLineaDeTiro(amenaza) && Vector3.Distance(yo, amenaza.transform.position) <= brain.EffectiveAttackRange) e |= Hechos.ConLineaDeTiro;
                if (reloj < cubiertoHasta || brain.GoapEnCobertura) e |= Hechos.EnCobertura;
                if (perfil.usaCobertura && Coberturas.Cantidad > 0) e |= Hechos.HayCobertura;
                if (reloj < flancoHasta) e |= Hechos.EnFlanco;
                else if (perfil.flanquea && situacion.AliadosSobreLaAmenaza > 0) e |= Hechos.PuedeFlanquear;
                if (reloj < aSalvoHasta) situacion.Vida01 = Mathf.Max(situacion.Vida01, perfil.vidaDeRetirada + 0.01f);   // recien retirado: vuelve a pelear
                if (perfil.pideRefuerzos && reloj >= proximosRefuerzos) e |= Hechos.PuedePedirRefuerzos;
            }
            if (caido != null)
            {
                e |= Hechos.HayCaido;
                if (situacion.DistanciaAlCaido <= DistanciaParaReanimar) e |= Hechos.JuntoAlCaido;
            }
            var arma = self.Weapon;
            if (arma != null && (arma.CurrentAmmo <= 0 || arma.IsReloading)) e |= Hechos.SinMunicion;
            hechos = e;
        }

        bool OtroLoAtiende(Soldier s)
        {
            var lista = ServicioGoap.Agentes;
            for (int i = 0; i < lista.Count; i++)
            {
                var a = lista[i];
                if (a != this && a.caido == s && a.TienePlan && a.metaDelPlan == Meta.Reanimar && a.self.Health.IsAlive) return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- planificacion
        internal void PrepararBusqueda(Planificador p, AccionGoap[] acciones)
        {
            DominioDeSoldado.Costos(acciones, situacion, perfil, costos);
            p.Empezar(hechos, DominioDeSoldado.Metas[(int)metaPedida], acciones, costos);
        }

        internal void RecibirPlan(Planificador p)
        {
            if (p.Estado != Busqueda.Exito) { AbandonarPlan(); return; }
            // Mismo primer paso que el que se esta ejecutando: no reinicia la accion.
            bool sigue = TienePlan && p.LargoDelPlan > 0 && p.AccionDelPlan(0) == plan[paso];
            if (!sigue && progreso > 0f) AccionesEnCurso.Terminar(self);
            largo = p.LargoDelPlan;
            ulong actos = (ulong)metaPedida;
            for (int i = 0; i < largo; i++) { plan[i] = p.AccionDelPlan(i); actos = actos * 16UL + (ulong)(plan[i] + 1); }
            paso = 0;
            metaDelPlan = metaPedida;
            CostoDelPlan = p.CostoDelPlan;
            Version++;
            if (actos != actosAnotados)   // plan distinto del anterior
            {
                actosAnotados = actos;
                ServicioGoap.Anotar(new ServicioGoap.PlanAnotado { Agente = this, Meta = metaDelPlan, Actos = actos, Largo = largo, Costo = CostoDelPlan });
            }
            if (!sigue) EmpezarPaso();
        }

        void EmpezarPaso()
        {
            destinoListo = false;
            inicioDeAccion = reloj;
            radio = 0f;
            progreso = 0f;
            if (TienePlan) ServicioGoap.Ejecuciones[plan[paso]]++;
        }

        void SiguientePaso() { paso++; Version++; EmpezarPaso(); }

        public void AbandonarPlan()
        {
            if (TienePlan) Version++;
            if (progreso > 0f && self != null) AccionesEnCurso.Terminar(self);
            largo = paso = 0;
            progreso = 0f;
            destinoListo = false;
            metaDelPlan = Meta.Ninguna;
        }

        // ---------------------------------------------------------------- ejecucion
        // true = este cuadro lo uso GOAP; false = que siga la IA de siempre.
        bool Ejecutar(float dt)
        {
            var acto = (Acto)plan[paso];
            bool delegado = acto == Acto.Avanzar || acto == Acto.Disparar || acto == Acto.DispararCubierto || acto == Acto.DispararDeFlanco;
            if (reloj - inicioDeAccion > (delegado ? SegundosDeCombateDelegado : SegundosMaximosDeAccion)) { AbandonarPlan(); return false; }
            bool necesitaAmenaza = acto != Acto.IrAlCaido && acto != Acto.Reanimar && acto != Acto.Recargar && acto != Acto.RecargarCubierto;
            if (necesitaAmenaza && (amenaza == null || !amenaza.Health.IsAlive || !amenaza.gameObject.activeInHierarchy)) { AbandonarPlan(); return false; }

            switch (acto)
            {
                case Acto.TomarCobertura:
                    if (!destinoListo)
                    {
                        if (!brain.GoapElegirCobertura(amenaza, out destino, out duenoDeCobertura)) { AbandonarPlan(); return false; }
                        destinoListo = true;
                    }
                    if (brain.GoapMover(destino, amenaza, 0.6f, dt))
                    {
                        brain.GoapOcuparCobertura(destino, duenoDeCobertura, amenaza);
                        cubiertoHasta = reloj + 8f;
                        SiguientePaso();
                    }
                    return true;

                case Acto.Flanquear:
                    if (!destinoListo)
                    {
                        if (!ElegirFlanco(out destino)) { flancoHasta = reloj + 2f; AbandonarPlan(); return false; }
                        destinoListo = true;
                    }
                    if (brain.GoapMover(destino, amenaza, 0.8f, dt)) { flancoHasta = reloj + 8f; brain.GoapAtacar(amenaza); SiguientePaso(); }
                    return true;

                case Acto.Retirarse:
                    if (!destinoListo) { destino = ElegirRetirada(); destinoListo = true; }
                    if (brain.GoapMover(destino, amenaza, 0.8f, dt))
                    {
                        aSalvoHasta = reloj + 6f;
                        self.Motor.SetCrouching(true);
                        SiguientePaso();
                    }
                    return true;

                case Acto.Recargar:
                case Acto.RecargarCubierto:
                    var arma = self.Weapon;
                    if (arma == null) { AbandonarPlan(); return false; }
                    self.Motor.SetCrouching(true);
                    if (amenaza != null) self.Motor.LookTowards(amenaza.transform.position, dt);
                    if (arma.IsReloading) return true;
                    if (arma.CurrentAmmo > 0) { self.Motor.SetCrouching(false); SiguientePaso(); return true; }
                    if (!arma.Reload()) { AbandonarPlan(); return false; }
                    return true;

                case Acto.PedirRefuerzos:
                    self.Motor.SetCrouching(true);
                    self.Motor.LookTowards(amenaza.transform.position, dt);
                    radio += dt;
                    if (radio >= SegundosDeRadio) { PedirRefuerzosYa(); self.Motor.SetCrouching(false); SiguientePaso(); }
                    return true;

                case Acto.IrAlCaido:
                    if (!Reanimacion.EstaCaido(caido)) { AbandonarPlan(); return false; }
                    destino = caido.transform.position; destino.y = transform.position.y; destinoListo = true;
                    self.Motor.SetCrouching(false);
                    if (brain.GoapMover(destino, null, DistanciaParaReanimar - 0.3f, dt)) SiguientePaso();
                    return true;

                case Acto.Reanimar:
                    if (!Reanimacion.EstaCaido(caido)) { AbandonarPlan(); return false; }
                    self.Motor.SetCrouching(true);
                    self.Motor.LookTowards(caido.transform.position, dt);
                    inicioDeAccion = reloj;
                    progreso += dt;
                    AccionesEnCurso.Reportar(self, "REVIVIENDO", caido.transform.position, progreso / PedidoDeCuracion.SegundosDeReanimar,
                        PedidoDeCuracion.SegundosDeReanimar - progreso, caido.transform);
                    if (progreso >= PedidoDeCuracion.SegundosDeReanimar)
                    {
                        Reanimacion.Ejecutar(caido, 0.5f);
                        self.Motor.SetCrouching(false);
                        caido = null;
                        AbandonarPlan();
                    }
                    return true;

                default:   // Avanzar y disparar (de pie, cubierto o de flanco): lo hace la IA de siempre
                    brain.GoapAtacar(amenaza);
                    return false;
            }
        }

        void PedirRefuerzosYa()
        {
            proximosRefuerzos = reloj + perfil.esperaEntreRefuerzos;
            var punto = amenaza.transform.position;
            var todos = ActorRegistry.All;
            int n = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s == self || s.Team != self.Team || !s.gameObject.activeInHierarchy || !s.Health.IsAlive || s.Brain == null) continue;
                if (Vector3.Distance(transform.position, s.transform.position) > perfil.radioDeRefuerzos) continue;
                if (s.Brain.GoapAcudirA(punto)) n++;
            }
            ServicioGoap.Pidio(self, punto);
            SP.Presentation.Feedback.Visual("¡REFUERZOS!", transform.position, SP.Presentation.Feedback.Warn, aviso: false, pulso: true);
            GameLog.Line($"[goap] {self.DisplayName} pide refuerzos ({n} acuden)");
        }

        // Un punto al costado del blanco (±80 grados), a distancia de tiro, con linea y del lado con menos compañeros.
        bool ElegirFlanco(out Vector3 punto)
        {
            var centro = amenaza.transform.position;
            var desde = transform.position - centro; desde.y = 0f;
            float radioDeTiro = Mathf.Clamp(brain.EffectiveAttackRange * 0.7f, 4f, 18f);
            var u = desde.sqrMagnitude > 0.01f ? desde.normalized : -transform.forward;
            int primero = Ocupacion(centro, u, 80f) <= Ocupacion(centro, u, -80f) ? 1 : -1;
            for (int intento = 0; intento < 2; intento++)
            {
                var p = centro + Quaternion.Euler(0f, 80f * (intento == 0 ? primero : -primero), 0f) * u * radioDeTiro;
                p.y = transform.position.y;
                if (NavMesh.SamplePosition(p, out var h, 2.5f, NavMesh.AllAreas)) p = new Vector3(h.position.x, p.y, h.position.z);
                if (Physics.Linecast(p + Vector3.up * 0.5f, centro + Vector3.up * 0.5f, out var golpe, ~0, QueryTriggerInteraction.Ignore)
                    && golpe.collider.GetComponentInParent<Soldier>() == null) continue;
                punto = p;
                return true;
            }
            punto = transform.position;
            return false;
        }

        int Ocupacion(Vector3 centro, Vector3 u, float grados)
        {
            var lado = Quaternion.Euler(0f, grados, 0f) * u;
            int n = 0;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s == self || s.Team != self.Team || !s.gameObject.activeInHierarchy || !s.Health.IsAlive) continue;
                var d = s.transform.position - centro; d.y = 0f;
                if (d.sqrMagnitude > 0.01f && Vector3.Dot(d.normalized, lado) > 0.5f) n++;
            }
            return n;
        }

        Vector3 ElegirRetirada()
        {
            var yo = transform.position;
            var lejos = yo - amenaza.transform.position; lejos.y = 0f;
            lejos = lejos.sqrMagnitude > 0.01f ? lejos.normalized : -transform.forward;
            for (int i = 0; i < 5; i++)
            {
                float giro = i == 0 ? 0f : (i % 2 == 1 ? 1f : -1f) * 35f * ((i + 1) / 2);
                var p = yo + Quaternion.Euler(0f, giro, 0f) * lejos * 12f;
                if (NavMesh.SamplePosition(p, out var h, 3f, NavMesh.AllAreas)) return new Vector3(h.position.x, yo.y, h.position.z);
            }
            return yo + lejos * 8f;
        }
    }
}
