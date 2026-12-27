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
    // Junta las muestras en la partida (campania, Dominio y zombis) y cada Periodo mueve el controlador. Un reintento de la misma
    // escena conserva el nivel; cambiar de escena lo vuelve a cero.
    public sealed class MedidorDeDesempeno : MonoBehaviour
    {
        public const float Periodo = 10f, CadaMuestra = 0.5f, CalmaEntreEncuentros = 8f;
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
        readonly List<IDisposable> subs = new List<IDisposable>();
        SupervivienteZombi superviviente;
        Soldier soldado;
        string escena = "", modo;
        int jugadorId = -1, tirosPrevios, muestras, caidas, caidasDeEscuadra, tiros, aciertos, municionMaxima, curaciones, botiquines, etapa;
        float danoRecibido, ritmoDeObjetivo, inicioDeEtapa;
        ArenaDeOlas olas;
        NivelZombi nivel;
        float sumaVida, sumaRecursos, reloj, proxima, ultimoDano;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; local = null; arenaAnotada = null; nivelAnotado = null; Adaptacion.Reiniciar(); Adaptacion.ForzadaEnBatch = false; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (Application.isBatchMode || instancia != null) return;
            var go = new GameObject("MedidorDeDesempeno");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<MedidorDeDesempeno>();
            DificultadAdaptativa.Habilitada = Adaptacion.Activada;
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += AlCargarEscena;
            subs.Add(EventBus.Instance.Subscribe<DamageTakenEvent>(e =>
            {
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
                bool companiero = superviviente != null ? e.ActorId >= SupervivienteZombi.PrimerId && e.ActorId < SupervivienteZombi.PrimerId + 4
                    : s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian;
                if (companiero) caidasDeEscuadra++;
            }));
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            foreach (var s in subs) s.Dispose();
            subs.Clear();
        }

        void AlCargarEscena(Scene s, LoadSceneMode m)
        {
            if (m != LoadSceneMode.Single) return;
            if (s.name != escena) { Adaptacion.Reiniciar(); escena = s.name; }
            superviviente = null; soldado = null; olas = null; nivel = null; etapa = -1; jugadorId = -1; reloj = ultimoDano = 0f;
            DificultadAdaptativa.Habilitada = Adaptacion.Activada;
            Vaciar();
        }

        void Vaciar() { muestras = caidas = caidasDeEscuadra = tiros = aciertos = botiquines = 0; sumaVida = sumaRecursos = danoRecibido = ritmoDeObjetivo = 0f; proxima = reloj + Periodo; }

        float acumulado;
        void Update()
        {
            if (!Adaptacion.Activada || Time.timeScale <= 0f) return;
            reloj += Time.deltaTime; acumulado += Time.deltaTime;
            if (acumulado < CadaMuestra) return;
            acumulado = 0f;
            if (!Muestrear()) { Vaciar(); return; }
            if (reloj - ultimoDano >= CalmaEntreEncuentros) Adaptacion.EntreEncuentros();
            if (reloj < proxima) return;
            if (muestras > 0)
            {
                var m = new Muestra
                {
                    Vida = sumaVida / muestras, Recursos = sumaRecursos / muestras, Caidas = caidas, CaidasDeEscuadra = caidasDeEscuadra,
                    Tiros = tiros, Aciertos = Mathf.Min(aciertos, tiros), SegundosSinDano = reloj - ultimoDano,
                    DanoPorMinuto = danoRecibido * 60f / Periodo, Botiquines = botiquines, RitmoDeObjetivo = ritmoDeObjetivo,
                };
                if (m.HayCombate(Periodo)) Adaptacion.Evaluar(modo, m);
            }
            Vaciar();
        }

        // False = no hay una partida que medir (menu, tutorial).
        bool Muestrear()
        {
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
                jugadorId = SupervivienteZombi.PrimerId + superviviente.Jugador;
                tiros += Mathf.Max(0, superviviente.Tiros - tirosPrevios); tirosPrevios = superviviente.Tiros;
                Sumar((float)superviviente.Salud.Current / SupervivienteZombi.VidaMaxima,
                    0.7f * superviviente.Reserva / SupervivienteZombi.ReservaMaxima + 0.3f * Mathf.Min(1, superviviente.Botiquines));
                return true;
            }

            bool dominio = SP.Dominio.DominioDirector.Activo != null;
            if (!Dificultad.Activa) return false;
            modo = dominio ? "dominio" : escena.Contains("Moba") || escena.Contains("Brecha") ? "moba" : "campania";
            if (soldado == null || !soldado.Health.IsAlive || soldado.Brain == null || !soldado.Brain.IsPossessedByPlayer)
            {
                soldado = null;
                foreach (var s in ActorRegistry.All)
                    if (s != null && s.Brain != null && s.Brain.IsPossessedByPlayer && s.Health != null && s.Health.IsAlive) { soldado = s; municionMaxima = 0; break; }
            }
            if (soldado == null) return true;   // entre una caida y el cambio de soldado: lo contado se conserva
            jugadorId = soldado.Id;
            int municion = soldado.Weapon != null ? soldado.Weapon.MunicionTotal : -1;
            municionMaxima = Mathf.Max(municionMaxima, municion);
            Sumar((float)soldado.Health.Current / Mathf.Max(1, soldado.Health.MaxHealth),
                municion >= 0 && municionMaxima > 0 ? (float)municion / municionMaxima : 0.5f);
            return true;
        }

        void Sumar(float vida, float recursos) { muestras++; sumaVida += vida; sumaRecursos += recursos; }
    }
}
