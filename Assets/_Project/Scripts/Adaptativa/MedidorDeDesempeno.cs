using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Zombis;

namespace SP.Adaptativa
{
    // Junta las muestras en la partida (campania, Dominio y zombis) y cada Periodo mueve el controlador. Un reintento de la misma
    // escena conserva el nivel; cambiar de escena lo vuelve a cero.
    public sealed class MedidorDeDesempeno : MonoBehaviour
    {
        public const float Periodo = 10f, CadaMuestra = 0.5f;

        static MedidorDeDesempeno instancia;
        readonly List<IDisposable> subs = new List<IDisposable>();
        SupervivienteZombi superviviente;
        Soldier soldado;
        string escena = "", modo;
        int jugadorId = -1, tirosPrevios, muestras, caidas, caidasDeEscuadra, tiros, aciertos, municionMaxima;
        float sumaVida, sumaRecursos, reloj, proxima, ultimoDano, proximaBusqueda;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; Adaptacion.Controlador.Reiniciar(); Adaptacion.ForzadaEnBatch = false; }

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
                if (e.TargetId == jugadorId) ultimoDano = reloj;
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
            if (s.name != escena) { Adaptacion.Controlador.Reiniciar(); escena = s.name; }
            superviviente = null; soldado = null; jugadorId = -1; proximaBusqueda = 0f; reloj = ultimoDano = 0f;
            DificultadAdaptativa.Habilitada = Adaptacion.Activada;
            Vaciar();
        }

        void Vaciar() { muestras = caidas = caidasDeEscuadra = tiros = aciertos = 0; sumaVida = sumaRecursos = 0f; proxima = reloj + Periodo; }

        float acumulado;
        void Update()
        {
            if (!Adaptacion.Activada || Time.timeScale <= 0f) return;
            reloj += Time.deltaTime; acumulado += Time.deltaTime;
            if (acumulado < CadaMuestra) return;
            acumulado = 0f;
            if (!Muestrear()) { Vaciar(); return; }
            if (reloj < proxima) return;
            if (muestras > 0)
            {
                var m = new Muestra
                {
                    Vida = sumaVida / muestras, Recursos = sumaRecursos / muestras, Caidas = caidas, CaidasDeEscuadra = caidasDeEscuadra,
                    Tiros = tiros, Aciertos = Mathf.Min(aciertos, tiros), SegundosSinDano = reloj - ultimoDano,
                };
                if (m.HayCombate(Periodo)) Adaptacion.Evaluar(modo, m);
            }
            Vaciar();
        }

        // False = no hay una partida que medir (menu, tutorial).
        bool Muestrear()
        {
            if (superviviente == null && soldado == null && reloj >= proximaBusqueda)
            {
                proximaBusqueda = reloj + 3f;
                foreach (var s in FindObjectsByType<SupervivienteZombi>(FindObjectsSortMode.None))
                    if (s.Jugador == SP.Red.IdsDeJugador.Local) { superviviente = s; tirosPrevios = s.Tiros; }
            }
            if (superviviente != null)
            {
                if (superviviente.Salud == null) return false;
                modo = "zombis";
                jugadorId = SupervivienteZombi.PrimerId + superviviente.Jugador;
                tiros += Mathf.Max(0, superviviente.Tiros - tirosPrevios); tirosPrevios = superviviente.Tiros;
                Sumar((float)superviviente.Salud.Current / SupervivienteZombi.VidaMaxima,
                    0.7f * superviviente.Reserva / SupervivienteZombi.ReservaMaxima + 0.3f * Mathf.Min(1, superviviente.Botiquines));
                return true;
            }

            bool dominio = SP.Dominio.DominioDirector.Activo != null;
            if (!Dificultad.Activa) return false;
            modo = dominio ? "Dominio" : "campania";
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
