using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.Adaptativa
{
    // Junta las muestras en la partida (campania, Dominio, zombis, olas y MOBA) y cada Periodo mueve el controlador. Un reintento de la misma
    // escena conserva el nivel; cambiar de escena lo vuelve a cero.
    public sealed class MedidorDeDesempeno : MonoBehaviour
    {
        public const float Periodo = 10f, PeriodoEnApuros = 4f, CadaMuestra = 0.5f, CalmaEntreEncuentros = 8f;
        // Tiempos de referencia por objetivo: una ola y una etapa de capitulo.
        public const float SegundosPorOla = 90f, SegundosPorEtapa = 150f;

        static MedidorDeDesempeno instancia;
        // Los modos de zombis se anotan solos al armarse (nada de busquedas globales).
        static SupervivienteZombi local;
        static ArenaDeOlas arenaAnotada;
        static NivelZombi nivelAnotado;
        public static void Anotar(SupervivienteZombi s) { if (s.Jugador == SP.Red.IdsDeJugador.Local) local = s; }
        public static void Anotar(ArenaDeOlas a) => arenaAnotada = a;
        public static void Anotar(NivelZombi n) => nivelAnotado = n;
        static IPartidaMedible externa;
        public static void Anotar(IPartidaMedible m) => externa = m;
        static void Olvidar() { local = null; arenaAnotada = null; nivelAnotado = null; externa = null; }
        // El soldado a medir cuando nadie lo posee (pruebas sin jugador).
        public Soldier Manejado;
        Lectura previa;
        IPartidaMedible medida;
        readonly List<IDisposable> subs = new List<IDisposable>();
        SupervivienteZombi superviviente;
        Soldier soldado;
        string escena = "", modo;
        int jugadorId = -1, tirosPrevios, muestras, caidas, caidasDeEscuadra, tiros, aciertos, municionMaxima, curaciones, botiquines, etapa;
        float danoRecibido, ritmoDeObjetivo, inicioDeEtapa;
        ArenaDeOlas olas;
        NivelZombi nivel;
        float sumaVida, sumaRecursos, reloj, proxima, ultimoDano, ultimoCombate, golpeALaEscuadra = -100f;
        int combatePrevio;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; Olvidar(); Adaptacion.Reiniciar(); Adaptacion.ForzadaEnBatch = false; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (Application.isBatchMode || instancia != null) return;
            var go = new GameObject("MedidorDeDesempeno");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<MedidorDeDesempeno>();
            go.AddComponent<EngancheMoba>();
            DificultadAdaptativa.Habilitada = Adaptacion.Activada;
        }

        // Sin Play (pruebas y bots): se crea antes de armar la partida y se avanza a mano con Paso.
        public static MedidorDeDesempeno ParaPrueba()
        {
            Olvidar(); Adaptacion.Reiniciar(); ReposicionDeCampana.Olvidar();
            var m = new GameObject("MedidorDeDesempeno").AddComponent<MedidorDeDesempeno>();
            m.Suscribir();
            m.Vaciar();   // como al cargar la escena: la primera evaluacion recien al cumplirse un periodo
            return m;
        }

        public void Cerrar()
        {
            Soltar(); Olvidar();
            if (this != null) DestroyImmediate(gameObject);
        }

        void OnEnable() => Suscribir();
        void OnDisable() => Soltar();

        void Suscribir()
        {
            if (subs.Count > 0) return;
            SceneManager.sceneLoaded += AlCargarEscena;
            subs.Add(EventBus.Instance.Subscribe<DamageTakenEvent>(e =>
            {
                var herido = ActorRegistry.FindById(e.TargetId);
                if (herido != null && herido.Team == TeamId.Player && herido.Role != RoleType.Civilian) golpeALaEscuadra = reloj;
                if (jugadorId < 0) return;
                if (e.TargetId == jugadorId)
                {
                    ultimoDano = reloj;
                    float maxima = superviviente != null ? SupervivienteZombi.VidaMaxima : soldado != null ? soldado.Health.MaxHealth : 0f;
                    if (maxima > 0f) danoRecibido += e.Amount / maxima;
                }
                else if (e.AttackerId == jugadorId) aciertos++;
            }));
            subs.Add(EventBus.Instance.Subscribe<ShotFiredEvent>(e => { if (superviviente == null && e.ShooterId == jugadorId) tiros++; }));
            subs.Add(EventBus.Instance.Subscribe<EntityDiedEvent>(e =>
            {
                if (jugadorId < 0) return;
                if (e.ActorId == jugadorId) { caidas++; return; }
                var s = ActorRegistry.FindById(e.ActorId);
                bool companiero = superviviente != null && !superviviente.EsSoldado ? e.ActorId >= SupervivienteZombi.PrimerId && e.ActorId < SupervivienteZombi.PrimerId + 4
                    : s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian;
                if (companiero) caidasDeEscuadra++;
            }));
        }

        void Soltar()
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            foreach (var s in subs) s.Dispose();
            subs.Clear();
        }

        // Los capitulos de una misma campania comparten nivel; la pantalla de carga no cuenta; el menu u otro modo lo borran.
        public static string Familia(string escena)
        {
            if (escena == "SC_Loading") return null;
            if (escena.StartsWith("SC_Zombi_N", StringComparison.Ordinal)) return "zombis";
            if (escena.StartsWith("SC_Nivel", StringComparison.Ordinal) || escena == "SC_Gameplay" || escena == "SC_Operacion") return "campania";
            return escena;
        }

        void AlCargarEscena(Scene s, LoadSceneMode m)
        {
            if (m != LoadSceneMode.Single) return;
            var f = Familia(s.name);
            if (f != null && f != escena) { Adaptacion.Reiniciar(); escena = f; }
            else Adaptacion.EntreEncuentros();   // capitulo siguiente o reintento: el nivel sigue
            superviviente = null; soldado = null; olas = null; nivel = null; externa = medida = null; etapa = -1; jugadorId = -1; reloj = ultimoDano = ultimoCombate = 0f; golpeALaEscuadra = -100f;
            ReposicionDeCampana.Olvidar();
            DificultadAdaptativa.Habilitada = Adaptacion.Activada;
            Vaciar();
        }

        void Vaciar() { muestras = caidas = caidasDeEscuadra = tiros = aciertos = botiquines = 0; sumaVida = sumaRecursos = danoRecibido = ritmoDeObjetivo = 0f; proxima = reloj + Periodo; combatePrevio = 0; }

        float acumulado;
        void Update() { if (Time.timeScale > 0f) Paso(Time.deltaTime); }

        public void Paso(float dt)
        {
            if (!Adaptacion.Activada) return;
            reloj += dt; acumulado += dt;
            if (acumulado < CadaMuestra) return;
            acumulado = 0f;
            if (!Muestrear()) { Vaciar(); return; }
            if (modo == "campania" || modo == "dominio") ReponerEscuadra();
            ReposicionDeCampana.Anunciar();
            // Calma de verdad: estar 8 s a cubierto tirando no es "entre encuentros".
            if (tiros + aciertos > combatePrevio) { combatePrevio = tiros + aciertos; ultimoCombate = reloj; }
            // En las olas el hueco entre encuentros lo marca la arena: una pausa en plena ola no cambia la cantidad (A06-11).
            bool enPlenaOla = superviviente != null && olas != null && olas.Estado == EstadoDeOlas.Ola;
            if (!enPlenaOla && reloj - Mathf.Max(ultimoDano, ultimoCombate) >= CalmaEntreEncuentros) Adaptacion.EntreEncuentros();
            // En apuros se evalua antes: ayudar no puede esperar el periodo entero.
            float pasado = reloj - (proxima - Periodo);
            bool apuro = caidas > 0 || caidasDeEscuadra > 0 || danoRecibido > 0.35f;
            if (reloj < proxima && !(apuro && pasado >= PeriodoEnApuros)) return;
            if (muestras > 0)
            {
                var m = new Muestra
                {
                    Vida = sumaVida / muestras, Recursos = sumaRecursos / muestras, Caidas = caidas, CaidasDeEscuadra = caidasDeEscuadra,
                    Tiros = tiros, Aciertos = Mathf.Min(aciertos, tiros), SegundosSinDano = reloj - ultimoDano,
                    DanoPorMinuto = danoRecibido * 60f / Mathf.Max(PeriodoEnApuros, pasado), Botiquines = botiquines, RitmoDeObjetivo = ritmoDeObjetivo,
                };
                if (m.HayCombate(Periodo)) Adaptacion.Evaluar(modo, m);
            }
            Vaciar();
        }

        void ReponerEscuadra()
        {
            float fraccion = ReposicionDeCampana.PorSegundo(reloj - golpeALaEscuadra) * CadaMuestra;
            if (fraccion <= 0f) return;
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.gameObject.activeInHierarchy) ReposicionDeCampana.Reponer(s, fraccion);
        }

        // Vida del que se maneja o la media de la escuadra (los caidos cuentan 0), la que este peor: la partida se pierde por la escuadra.
        static float VidaDeLaEscuadra(Soldier manejado)
        {
            float propia = (float)manejado.Health.Current / Mathf.Max(1, manejado.Health.MaxHealth), suma = 0f;
            int n = 0;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || s.Health == null) continue;
                n++;
                if (s.Health.IsAlive) suma += (float)s.Health.Current / Mathf.Max(1, s.Health.MaxHealth);
            }
            return n > 0 ? Mathf.Min(propia, suma / n) : propia;
        }

        // False = no hay una partida que medir (menu, tutorial).
        bool Muestrear()
        {
            if (externa != null) return MuestrearExterna();
            if (superviviente == null && local != null)
            {
                superviviente = local; tirosPrevios = local.Tiros; curaciones = local.Curaciones;
                olas = arenaAnotada; nivel = nivelAnotado;
            }
            if (superviviente != null)
            {
                if (superviviente.Salud == null) return false;
                modo = olas != null ? "olas" : "zombis";
                botiquines += Mathf.Max(0, superviviente.Curaciones - curaciones); curaciones = superviviente.Curaciones;
                int ahora = olas != null ? olas.Ola : nivel != null ? (int)nivel.Fase : -1;
                if (ahora != etapa)
                {
                    if (etapa >= 0 && ahora > etapa) ritmoDeObjetivo = (olas != null ? SegundosPorOla : SegundosPorEtapa) / Mathf.Max(1f, reloj - inicioDeEtapa);
                    etapa = ahora; inicioDeEtapa = reloj;
                }
                jugadorId = superviviente.Salud.ActorId;
                tiros += Mathf.Max(0, superviviente.Tiros - tirosPrevios); tirosPrevios = superviviente.Tiros;
                Sumar((float)superviviente.Salud.Current / SupervivienteZombi.VidaMaxima,
                    0.7f * superviviente.Reserva / SupervivienteZombi.ReservaMaxima + 0.3f * Mathf.Min(1, superviviente.Botiquines));
                return true;
            }

            bool dominio = SP.Dominio.DominioDirector.Activo != null;
            if (!Dificultad.Activa) return false;
            modo = dominio ? "dominio" : "campania";
            if (Manejado != null) soldado = Manejado.Health.IsAlive ? Manejado : null;
            else if (soldado == null || !soldado.Health.IsAlive || soldado.Brain == null || !soldado.Brain.IsPossessedByPlayer)
            {
                soldado = null;
                foreach (var s in ActorRegistry.All)
                    if (s != null && s.Brain != null && s.Brain.IsPossessedByPlayer && s.Health != null && s.Health.IsAlive) { soldado = s; municionMaxima = 0; break; }
            }
            // Sin soldado poseido (vista de mando, piloto automatico) se mide al primero de la escuadra en pie.
            if (soldado == null)
                foreach (var s in ActorRegistry.All)
                    if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) { soldado = s; municionMaxima = 0; break; }
            if (dominio)
            {
                var t = SP.Dominio.DominioDirector.Activo.Tablero;
                if (t != null) ritmoDeObjetivo = (t.Puntos(TeamId.Player) + 200f) / (t.Puntos(TeamId.Enemy) + 200f);
            }
            if (soldado == null) return true;   // entre una caida y el cambio de soldado: lo contado se conserva
            jugadorId = soldado.Id;
            int municion = soldado.Weapon != null ? soldado.Weapon.MunicionTotal : -1;
            municionMaxima = Mathf.Max(municionMaxima, municion);
            Sumar(dominio ? (float)soldado.Health.Current / Mathf.Max(1, soldado.Health.MaxHealth) : VidaDeLaEscuadra(soldado),
                municion >= 0 && municionMaxima > 0 ? (float)municion / municionMaxima : 0.5f);
            return true;
        }

        bool MuestrearExterna()
        {
            if (!externa.Leer(out var l)) return false;
            if (medida != externa) { medida = externa; previa = l; }
            modo = externa.Modo;
            if (l.DanoRecibido > previa.DanoRecibido) ultimoDano = reloj;
            danoRecibido += l.DanoRecibido - previa.DanoRecibido;
            caidas += l.Caidas - previa.Caidas; caidasDeEscuadra += l.CaidasDeEscuadra - previa.CaidasDeEscuadra;
            tiros += l.Tiros - previa.Tiros; aciertos += l.Aciertos - previa.Aciertos;
            botiquines += l.Botiquines - previa.Botiquines;
            previa = l;
            Sumar(l.Vida, l.Recursos);
            return true;
        }

        void Sumar(float vida, float recursos) { muestras++; sumaVida += vida; sumaRecursos += recursos; }
    }
}
