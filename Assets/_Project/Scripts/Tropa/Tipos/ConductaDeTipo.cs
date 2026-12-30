using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Ai;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vehicles;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    // Une la clase de conducta con la fila del catalogo.
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ConductaDeAttribute : Attribute
    {
        public readonly ClaseDeTropa Clase;
        public ConductaDeAttribute(ClaseDeTropa clase) => Clase = clase;
    }

    // Hechos propios de los tipos: siguen a los de DominioDeSoldado (bits 0..13).
    public static class HechosTropa
    {
        public const ulong Enemigo = Hechos.HayAmenaza;
        public const ulong EnRango = 1UL << 14;
        public const ulong MuyCerca = 1UL << 15;
        public const ulong Listo = 1UL << 16;          // habilidad sin enfriamiento
        public const ulong Desplegado = 1UL << 17;
        public const ulong AliadoHerido = 1UL << 18;
        public const ulong JuntoAlAliado = 1UL << 19;
        public const ulong Hecho = 1UL << 20;          // la habilidad ya se hizo
        public const ulong BajoFuego = 1UL << 21;
        public const ulong ConCarga = 1UL << 22;
        public const ulong EnPuesto = 1UL << 23;
        public const ulong Observado = 1UL << 24;
    }

    // Lo que hace distinto cada tipo: se engancha a AiBrain.Conducta del soldado comun. Las ordenes, la posesion, los vehiculos y las
    // posturas mandan siempre (GoapPuedeDecidir); si Decidir devuelve false sigue la IA de todos.
    public abstract class ConductaDeTipo : IConductaDeIA
    {
        public SoldadoDeTipo Vivo { get; private set; }
        public Soldier Yo { get; private set; }
        public AiBrain Cerebro => Yo.Brain;
        public FichaDeTropa Tropa { get; private set; }
        public FichaDeTipo Ficha { get; private set; }
        public ArmaDeTropa Arma { get; private set; }
        public float Reloj { get; private set; }
        public string Estado { get; protected set; } = "guardia";
        public int Decisiones { get; private set; }     // cuadros en que mando la conducta: lo miran las pruebas de partida
        public readonly HashSet<string> Vistos = new HashSet<string>();   // estados por los que paso en esta vida

        protected abstract bool Decidir(float dt);
        protected virtual void Iniciar() { }
        // Los que tienen que hacer aunque no haya rivales cerca (curar, reparar, desminar).
        protected virtual bool TrabajaEnCalma => false;

        public void Enganchar(SoldadoDeTipo vivo, Soldier yo, FichaDeTropa tropa)
        {
            Vivo = vivo; Yo = yo; Tropa = tropa; Ficha = tropa.Tipo;
            if (Arma == null) Arma = new ArmaDeTropa();
            Arma.Empezar(yo, Ficha.Arma);
            Reloj = 0f; Estado = "guardia"; Decisiones = 0; Vistos.Clear();
            Alerta = default; AlertaHasta = -1f; UltimoDano = -99f; DistanciaDelPrimerDisparo = -1f;
            apuntandoDesde = -1f; ultimoApunte = -9f; proximoCalculo = 0f; largoDeCamino = 0; hastaMirarCombate = 0f; hayCombate = false; trabajando = 0f; descansoHasta = 0f; ultimaVez = ultimaDecision = -99f; libreDesde = -1f;
            for (int i = 0; i < memoria.Length; i++) memoria[i].Hasta = -1f;
            miradas.Clear();
            Iniciar();
        }

        // Sin rivales en este radio la conducta no se activa: sigue al jugador, cumple su ruta o patrulla como cualquiera.
        public const float RadioDeCombate = 60f, CorreaAlSeguir = 24f;
        const float TurnoMaximo = 14f, Descanso = 5f;
        float hastaMirarCombate, trabajando, descansoHasta, ultimaVez;
        // Vuelve a decidir despues de un rato sin hacerlo (termino una orden, bajo de un vehiculo, aparecio alguien): el puesto de antes ya no vale.
        protected bool Retoma { get; private set; }
        // Los modos que mandan a pelear solos (RTS) preguntan esto antes de dar la orden de ataque: con ella puesta la conducta no decide.
        // Si paso el margen y no hizo nada (o no esta libre), pelea como cualquiera.
        public bool PeleaASuModo => Cerebro.GoapPuedeDecidir && Reloj - Mathf.Max(ultimaDecision, libreDesde) < MargenParaDecidir;
        const float MargenParaDecidir = 2.5f;
        float libreDesde = -1f, ultimaDecision = -99f;
        bool hayCombate;

        public bool Tick(float dt)
        {
            Reloj += dt;
            if (Yo == null || !Yo.Health.IsAlive || !Cerebro.GoapPuedeDecidir) { libreDesde = -1f; return false; }
            if (libreDesde < 0f) libreDesde = Reloj;
            if (Reloj >= hastaMirarCombate) { hastaMirarCombate = Reloj + 0.4f; hayCombate = TrabajaEnCalma || Enemigos(RadioDeCombate) > 0 || VehiculoRival(RadioDeCombate) != null; }
            if (!hayCombate) { trabajando = 0f; return false; }
            var lider = Cerebro.FollowTarget;
            if (lider != null && Distancia(lider.transform.position) > CorreaAlSeguir) return false;
            // Con un destino pendiente no puede quedarse trabajando para siempre: cada tanto lo retoma (una bandera esperando).
            if (Cerebro.PendingMoveDestination.HasValue)
            {
                if (Reloj < descansoHasta) return false;
                if ((trabajando += dt) > TurnoMaximo) { trabajando = 0f; descansoHasta = Reloj + Descanso; return false; }
            }
            Retoma = Reloj - ultimaVez > 1.5f;
            ultimaVez = Reloj;
            if (!Decidir(dt)) return false;
            ultimaDecision = Reloj;
            Decisiones++;
            Vistos.Add(Estado);
            return true;
        }

        public Vector3 Alerta { get; private set; }
        public float AlertaHasta { get; private set; } = -1f;
        public bool Alertado => Reloj < AlertaHasta;
        public float UltimoDano { get; private set; } = -99f;
        public bool BajoFuego => Reloj - UltimoDano < 3f;

        public virtual void Estimular(Estimulo que, Vector3 origen, float intensidad)
        {
            Alerta = origen; AlertaHasta = Reloj + 4f;
            if (que == Estimulo.Dano) UltimoDano = Reloj;
        }

        public virtual void AlRecibirDano(int cantidad, int atacante) => Estimular(Estimulo.Dano, Yo.transform.position, cantidad);
        public virtual void AlMorir() { }
        // El cuerpo se retira o cambia de tipo: guardar lo que quede en el mundo a su nombre.
        public virtual void AlSoltar() { }

        public float DistanciaDelPrimerDisparo { get; private set; } = -1f;

        // ---------------------------------------------------------------- percepcion (sin asignaciones)
        // Vivo y parte de la pelea: ni civiles ni presos.
        public static bool Vivo_(Soldier s) => s != null && s.gameObject.activeInHierarchy && s.Health != null && s.Health.IsAlive && s.Role != RoleType.Civilian && !s.Encarcelado;

        public float Distancia(Vector3 p) { var d = p - Yo.transform.position; d.y = 0f; return d.magnitude; }

        public bool Ve(Vector3 punto, Transform salvo = null)
        {
            var ojo = Yo.transform.position + Vector3.up * 0.7f;
            var d = punto - ojo; float m = d.magnitude;
            if (m < 0.5f) return true;
            int n = Physics.RaycastNonAlloc(ojo, d / m, golpes, m - 0.3f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (golpes[i].collider.GetComponentInParent<Soldier>() == null && (salvo == null || !golpes[i].collider.transform.IsChildOf(salvo))) return false;
            return true;
        }
        static readonly RaycastHit[] golpes = new RaycastHit[12];

        // A un soldado se lo mira varias veces por instante (buscarlo, elegirlo, tirarle): el rayo se tira una vez y vale un ratito.
        readonly Dictionary<int, (float hasta, bool ve)> miradas = new Dictionary<int, (float, bool)>(32);
        public bool Ve(Soldier s)
        {
            if (miradas.TryGetValue(s.Id, out var m) && m.hasta >= Reloj) return m.ve;
            bool ve = Ve(Centro(s));
            if (miradas.Count >= 32) miradas.Clear();
            miradas[s.Id] = (Reloj + VigenciaDeLoVisto, ve);
            return ve;
        }

        // La misma pregunta (radio y vista) se contesta con lo mirado hace un instante: los rayos son lo caro.
        struct Recuerdo { public float Maximo, Minimo, Hasta; public bool ConVista; public Soldier Quien; }
        readonly Recuerdo[] memoria = new Recuerdo[4];
        int siguienteRecuerdo;
        const float VigenciaDeLoVisto = 0.15f;

        public Soldier Enemigo(float maximo = 60f, float minimo = 0f, bool conVista = true)
        {
            for (int i = 0; i < memoria.Length; i++)
            {
                ref var r = ref memoria[i];
                if (r.Hasta < Reloj || r.Maximo != maximo || r.Minimo != minimo || r.ConVista != conVista) continue;
                if (r.Quien == null || (Vivo_(r.Quien) && Distancia(r.Quien.transform.position) <= maximo)) return r.Quien;
            }
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = maximo;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d > d0 || d < minimo) continue;
                if (conVista && !Ve(s)) continue;
                mejor = s; d0 = d;
            }
            memoria[siguienteRecuerdo] = new Recuerdo { Maximo = maximo, Minimo = minimo, ConVista = conVista, Hasta = Reloj + VigenciaDeLoVisto, Quien = mejor };
            siguienteRecuerdo = (siguienteRecuerdo + 1) % memoria.Length;
            return mejor;
        }

        public int Enemigos(float radio)
        {
            var todos = ActorRegistry.All; int n = 0;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team && Distancia(todos[i].transform.position) <= radio) n++;
            return n;
        }

        public Vehicle VehiculoRival(float radio)
        {
            var todos = Vehicle.Todos; Vehicle mejor = null; float d0 = radio;
            for (int i = 0; i < todos.Count; i++)
            {
                var v = todos[i];
                if (v == null || !v.gameObject.activeInHierarchy || !v.Hostil(Yo.Team)) continue;
                float d = Distancia(v.transform.position);
                if (d <= d0) { d0 = d; mejor = v; }
            }
            return mejor;
        }

        public Soldier AliadoCercano(float radio)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = radio;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d <= d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        // ---------------------------------------------------------------- acciones
        public bool Ir(Vector3 destino, float umbral, float dt, bool correr = false)
        {
            destino.y = Yo.transform.position.y;
            if (Distancia(destino) <= umbral) { Yo.Motor.SetRunning(false); return true; }
            Yo.Motor.SetRunning(correr);
            var paso = Esquina(destino) - Yo.transform.position; paso.y = 0f;
            float dist = paso.magnitude;
            if (dist < 0.01f) return false;
            var u = paso / dist;
            Yo.Motor.Move(u * Mathf.Min(1f, dist / Mathf.Max(0.0001f, Yo.Motor.MoveSpeed * dt)), dt);
            Yo.Motor.LookTowards(Yo.transform.position + u, dt);
            return false;
        }

        // Camino propio sobre la malla (igual en edicion y en Play): devuelve la proxima esquina hacia el destino.
        NavMeshPath camino;
        readonly Vector3[] esquinas = new Vector3[8];
        Vector3 destinoCalculado;
        float proximoCalculo;
        int largoDeCamino;
        Vector3 Esquina(Vector3 destino)
        {
            if (camino == null) camino = new NavMeshPath();
            if (Reloj >= proximoCalculo || (destino - destinoCalculado).sqrMagnitude > 1f)
            {
                proximoCalculo = Reloj + 0.5f; destinoCalculado = destino; largoDeCamino = 0;
                var piso = Vector3.down * SoldierMotor.PivoteSobrePiso;
                if (NavMesh.CalculatePath(Yo.transform.position + piso, destino + piso, NavMesh.AllAreas, camino)) largoDeCamino = camino.GetCornersNonAlloc(esquinas);
            }
            for (int i = 1; i < largoDeCamino; i++)
                if (Distancia(esquinas[i]) > 0.4f) return esquinas[i];
            return destino;
        }

        public void Frenar() => Yo.Motor.SetRunning(false);
        public void Mirar(Vector3 p, float dt) => Yo.Motor.LookTowards(p, dt);
        public void Agacharse(bool si) { if (Yo.Motor.IsCrouching != si) Yo.Motor.SetCrouching(si); }
        // Las animaciones son las del soldado original; aca solo se elige cual.
        public void Apuntar() => Vivo.Pedir(GestoDeTropa.Apuntar);
        public void Golpear() => Vivo.Pedir(GestoDeTropa.Tajar);
        public void Gesticular() => Vivo.Pedir(Ficha.Gesto);
        public void SinGesto() => Vivo.Pedir(GestoDeTropa.Ninguno);

        public Vector3 Boca => Yo.transform.position + Vector3.up * (Yo.Motor.IsCrouching ? 0.15f : 0.5f) + Yo.transform.forward * 0.65f;
        public static Vector3 Centro(Soldier s) => s.transform.position + Vector3.up * 0.2f;

        float apuntandoDesde = -1f, ultimoApunte = -9f;
        // Encara, anuncia (apunta durante Ficha.Aviso) y dispara el arma del tipo. true = salio un disparo.
        public bool Disparar(Vector3 objetivo, float dt)
        {
            Mirar(objetivo, dt);
            if (Reloj - ultimoApunte > 0.5f) apuntandoDesde = Reloj;
            ultimoApunte = Reloj;
            Apuntar();
            if (Reloj - apuntandoDesde < Ficha.Aviso) return false;
            var plano = objetivo - Yo.transform.position; plano.y = 0f;
            if (Vector3.Angle(Yo.transform.forward, plano) > 12f) return false;
            var boca = Boca;
            if (!Arma.TryFire(boca, Arma.Apuntar(boca, objetivo))) return false;
            if (DistanciaDelPrimerDisparo < 0f) DistanciaDelPrimerDisparo = Distancia(objetivo);
            return true;
        }
        public bool Disparar(Soldier blanco, float dt) => Disparar(Centro(blanco), dt);

        // Punto a 'metros' de 'desde' en la direccion de alejarse de 'de' (sobre la malla de navegacion si la hay).
        public Vector3 Lejos(Vector3 de, float metros)
        {
            var u = Yo.transform.position - de; u.y = 0f;
            u = u.sqrMagnitude > 0.01f ? u.normalized : -Yo.transform.forward;
            var p = Yo.transform.position + u * metros;
            return NavMesh.SamplePosition(p, out var h, 4f, NavMesh.AllAreas) ? new Vector3(h.position.x, Yo.transform.position.y, h.position.z) : p;
        }

        // ---------------------------------------------------------------- planificacion
        static readonly Planificador planificador = new Planificador(128);
        // El plan depende solo de estos cuatro datos: cada situacion se planifica una vez.
        static readonly Dictionary<(AccionGoap[], ulong, ulong, ulong), int> planes = new Dictionary<(AccionGoap[], ulong, ulong, ulong), int>(512);
        // Primer acto del plan mas barato desde 'hechos' hasta (mascara, valor) con el dominio del tipo. -1 = no hay plan o ya esta.
        protected static int Planear(AccionGoap[] acciones, ulong hechos, ulong mascara, ulong valor)
        {
            var clave = (acciones, hechos, mascara, valor);
            if (planes.TryGetValue(clave, out int acto)) return acto;
            planificador.Empezar(hechos, new MetaGoap("meta", mascara, valor), acciones);
            while (planificador.Avanzar(64) == Busqueda.EnCurso) { }
            return planes[clave] = planificador.Estado == Busqueda.Exito && planificador.LargoDelPlan > 0 ? planificador.AccionDelPlan(0) : -1;
        }
        protected static AccionGoap Acto(string nombre, float costo) => new AccionGoap(nombre, costo);
    }
}
