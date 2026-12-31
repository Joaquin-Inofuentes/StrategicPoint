using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Presentation;
using SP.UI;
using SP.Vehicles;

namespace SP.Operacion
{
    // WP9b (#097): H2 de la huida. Kes (el Flanqueador) dice "¡Puedo repararlo, cubrime!", recibe una orden forzada de ir al tanque y lo repara
    // 25 s con la animacion de reparar (AnimacionDeAccion.Reparar + engranajes de AccionesEnCurso, WP5b). El jugador tiene que cubrirla:
    //   * el progreso se pausa si Kes esta caida ("KES CAIDA") o si hay un enemigo a 4 m o menos de ella ("¡KES BAJO FUEGO!");
    //   * si el jugador ES Kes, el que repara es el Flanqueador poseido: mantener [E] pegado al tanque (mismo componente, mismo progreso);
    //   * la vida del tanque sube con el progreso (de 5 % a 100 %); al terminar el director lo pasa al bando del jugador.
    public class ReparacionDeTanque : MonoBehaviour
    {
        public const float SegundosDeReparacion = 25f;
        public const float RadioParaTrabajar = 4.3f, DistanciaDeEnemigo = 4f;
        // El tanque es mas largo que ancho: por la punta, 4,3 m del centro queda casi adentro. Tambien vale estar pegado al casco, por cualquier lado.
        public const float RadioDelCasco = 1.3f;
        public const float VidaInicial01 = 0.05f, VidaFinal01 = 1f;   // Bug #172: "la vida deberia estar al 100% desde el inicio de la huida e ir bajandose"
        public const string Verbo = "REPARANDO";
        public const string AvisoDeInicio = "¡Está casi entero! ¡Puedo repararlo, cubrime!";

        public static ReparacionDeTanque Activa { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Activa = null;

        public Vehicle Tanque { get; private set; }
        public Soldier Reparador { get; private set; }
        public float Progreso01 { get; private set; }
        public bool Pausada { get; private set; }
        public string MotivoDePausa { get; private set; } = "";
        public bool Completa { get; private set; }
        public bool ElJugadorRepara { get; private set; }
        public float SegundosPausados { get; private set; }
        public int AvisosBajoFuego { get; private set; }
        public int Intervalos { get; private set; }
        public string TextoDeBarra => $"REPARANDO EL BLINDADO · {Mathf.RoundToInt(Progreso01 * 100f)}%";
        public event Action AlCompletar;

        float proximaOrden, proximoAviso;
        bool trabajando;
        Soldier quietado;

        public static ReparacionDeTanque Iniciar(Vehicle tanque)
        {
            if (Activa != null) Destroy(Activa.gameObject);
            var go = new GameObject("ReparacionDeTanque");
            var r = go.AddComponent<ReparacionDeTanque>();
            r.Tanque = tanque;
            Activa = r;
            if (tanque != null) tanque.RepintarRombo();
            return r;
        }

        void OnDestroy()
        {
            SoltarReparador();
            if (Activa == this) Activa = null;
        }

        static Soldier Poseido()
        {
            var d = PlayerInputDriver.Activo;
            return d != null && d.Brain != null ? d.Brain.Current : null;
        }

        static Vector3 Plano(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return a - b; }

        // El Flanqueador vivo de la escuadra (poseido o no). null si no hay.
        public static Soldier BuscarFlanqueador()
        {
            Soldier mejor = null;
            bool cualquiera = SP.Interaction.RolRequerido.Vacante(RoleType.Flanker);   // murio de verdad: lo repara otro
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || s.Health == null || s.Health.MuerteDefinitiva || s.Role == RoleType.Civilian) continue;
                if (s.Role != RoleType.Flanker && !cualquiera) continue;
                if (!s.gameObject.activeInHierarchy) continue;
                if (s.Health.IsAlive) return s;
                mejor = s;   // caida: se queda como candidata (la reparacion espera a que la revivan)
            }
            return mejor;
        }

        // Cuantos enemigos vivos hay a menos de "radio" metros de un punto.
        public static int EnemigosCerca(Vector3 punto, float radio)
        {
            int n = 0;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Enemy || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if (Plano(s.transform.position, punto).magnitude <= radio) n++;
            }
            return n;
        }

        static float AlCasco(Vehicle t, Vector3 p) => Plano(p, t.PuntoDelCasco(p)).magnitude;

        public static bool Alcanza(Vehicle t, Vector3 p) => Plano(p, t.transform.position).magnitude <= RadioParaTrabajar || AlCasco(t, p) <= RadioDelCasco;

        // Fase 4: el punto mas cercano puede estar tapado (por ejemplo, por el soldado que manejas) y la orden se repetia para siempre hacia ahi.
        // Se elige el lugar libre y alcanzable mas cercano alrededor del casco; "descartados" son los que ya se probaron sin avanzar.
        public static bool ElegirPunto(Vehicle t, Soldier s, List<Vector3> descartados, out Vector3 punto)
        {
            var desde = s.transform.position;
            punto = t.ClosestBoardingPoint(desde);
            if (Sirve(t, s, punto, descartados)) return true;
            float mejor = float.MaxValue;
            for (int i = 0; i < 16; i++)
            {
                var p = t.ClosestBoardingPoint(new Vector3(t.transform.position.x, desde.y, t.transform.position.z) + Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward * 12f);
                float d = Camino(desde, p);
                if (d < mejor && Sirve(t, s, p, descartados)) { mejor = d; punto = p; }
            }
            return mejor < float.MaxValue;
        }

        static bool Sirve(Vehicle t, Soldier s, Vector3 p, List<Vector3> descartados)
        {
            if (descartados != null) foreach (var x in descartados) if (Plano(x, p).magnitude < 0.8f) return false;
            if (Tapado(p, s)) return false;
            if (!NavMesh.SamplePosition(s.transform.position, out _, 4f, NavMesh.AllAreas)) return true;   // sin malla no hay como saberlo
            return NavMesh.SamplePosition(p, out var h, 1.5f, NavMesh.AllAreas) && Alcanza(t, h.position) && Camino(s.transform.position, h.position) < float.MaxValue;
        }

        static bool Tapado(Vector3 p, Soldier menos)
        {
            foreach (var o in ActorRegistry.All)
                if (o != null && o != menos && o.gameObject.activeInHierarchy && o.Health != null && o.Health.IsAlive && Plano(o.transform.position, p).magnitude < 0.9f) return true;
            return false;
        }

        // Metros que faltan caminando; sin malla, en linea recta; MaxValue si no hay camino.
        static NavMeshPath ruta;
        static float Camino(Vector3 a, Vector3 b)
        {
            if (!NavMesh.SamplePosition(a, out var ha, 4f, NavMesh.AllAreas)) return Plano(a, b).magnitude;
            if (!NavMesh.SamplePosition(b, out var hb, 1.5f, NavMesh.AllAreas)) return float.MaxValue;
            if (ruta == null) ruta = new NavMeshPath();
            if (!NavMesh.CalculatePath(ha.position, hb.position, NavMesh.AllAreas, ruta) || ruta.status != NavMeshPathStatus.PathComplete) return float.MaxValue;
            float m = 0f; var c = ruta.corners;
            for (int i = 1; i < c.Length; i++) m += Vector3.Distance(c[i - 1], c[i]);
            return m;
        }

        const float SegundosSinAvanzar = 3f;
        readonly List<Vector3> descartados = new List<Vector3>();
        Vector3 destino; bool hayDestino; float faltaba, ultimoAvance;
        public int CambiosDeLado { get; private set; }

        Vector3 PuntoDeTrabajo(Soldier s)
        {
            if (hayDestino)
            {
                float falta = Camino(s.transform.position, destino);
                if (falta < faltaba - 0.3f) { faltaba = falta; ultimoAvance = Time.time; }
                bool trabado = Time.time - ultimoAvance > SegundosSinAvanzar;
                bool sirve = Alcanza(Tanque, destino);   // el tanque se corrio: ese punto ya no es del tanque
                if (sirve && !trabado && !Tapado(destino, s)) return destino;
                if (sirve && trabado) descartados.Add(destino);
                CambiosDeLado++;
            }
            if (!ElegirPunto(Tanque, s, descartados, out destino)) descartados.Clear();   // se probaron todos: se vuelve a empezar
            hayDestino = true; faltaba = Camino(s.transform.position, destino); ultimoAvance = Time.time;
            return destino;
        }

        void Update()
        {
            if (Tanque == null || Completa) return;
            float dt = Time.deltaTime;
            var kes = BuscarFlanqueador();
            if (kes != Reparador) { SoltarReparador(); Reparador = kes; }
            if (Reparador == null) { Pausar("NO HAY FRANCOTIRADOR"); return; }

            bool vivo = Reparador.Health != null && Reparador.Health.IsAlive;
            if (!vivo) { SoltarReparador(); Pausar("KES CAIDA · REVIVILA"); return; }

            ElJugadorRepara = Poseido() == Reparador;
            bool cerca = Alcanza(Tanque, Reparador.transform.position);
            bool quiere;
            if (ElJugadorRepara)
            {
                // Mantener [E] pegado al tanque.
                quiere = cerca && OperacionTerminal.EMantenida();
                var hud = OperacionHud.Instancia;
                if (hud != null && !quiere) hud.Prompt(cerca ? "MANTENÉ [E] PARA REPARAR EL BLINDADO" : "ACERCATE AL BLINDADO PARA REPARARLO");
                trabajando = quiere;
            }
            else
            {
                // Orden forzada: ir al tanque (se reemite aunque el jugador le haya dado otra) y quedarse trabajando.
                if (!cerca)
                {
                    trabajando = false;
                    SoltarQuieto();
                    SepararHasta(0.9f);
                    if (Time.time >= proximaOrden)
                    {
                        proximaOrden = Time.time + 1.2f;
                        OrderService.IssueMoveOrder(Reparador, PuntoDeTrabajo(Reparador));
                    }
                }
                else if (!trabajando)
                {
                    trabajando = true;
                    hayDestino = false; descartados.Clear();
                    SepararHasta(0f);
                    anclaje = Reparador.transform.position;
                    if (Reparador.Brain != null) { Reparador.Brain.CancelOrder(); Reparador.Brain.Quieto = true; quietado = Reparador; }
                }
                else BloquearAlReparador();   // R14 (#5): "quiero que el aliado se bloquee reparando el tanque"
                quiere = cerca;
                if (cerca)
                {
                    var dirT = Tanque.transform.position - Reparador.transform.position; dirT.y = 0f;
                    if (dirT.sqrMagnitude > 0.01f) Reparador.transform.rotation = Quaternion.Slerp(Reparador.transform.rotation, Quaternion.LookRotation(dirT.normalized), 1f - Mathf.Exp(-8f * dt));
                }
            }
            if (!quiere) { Pausada = !ElJugadorRepara && !cerca; MotivoDePausa = ElJugadorRepara ? "" : (cerca ? "" : "KES VA AL BLINDADO"); return; }

            // Hay un enemigo pegado a ella: no avanza.
            if (EnemigosCerca(Reparador.transform.position, DistanciaDeEnemigo) > 0)
            {
                Pausar("¡KES BAJO FUEGO!");
                if (Time.time >= proximoAviso)
                {
                    proximoAviso = Time.time + 1.5f;
                    AvisosBajoFuego++;
                    AvisoCentral.Mostrar("¡KES BAJO FUEGO!", 1.4f, new Color(0.55f, 0.07f, 0.05f, 0.92f));
                }
                return;
            }
            Pausada = false; MotivoDePausa = "";
            Progreso01 = Mathf.Clamp01(Progreso01 + dt / SegundosDeReparacion);
            Tanque.PonerVida01(Mathf.Lerp(VidaInicial01, VidaFinal01, Progreso01));
            AccionesEnCurso.Reportar(Reparador, Verbo, Tanque.transform.position, Progreso01, (1f - Progreso01) * SegundosDeReparacion, Tanque.transform);
            if (Progreso01 >= 1f) Terminar();
        }

        // R14 (#5): mientras repara, el aliado queda BLOQUEADO en su puesto: el cerebro sigue en "quieto" cada cuadro (una orden del jugador o un reflejo de la IA
        // no lo saca del trabajo) y, si algo lo empuja mas de 0,3 m (otro soldado, una explosion), vuelve a su lugar. El jugador lo ve en el aviso de la barra.
        Vector3 anclaje;
        public bool Bloqueado => trabajando && !ElJugadorRepara && Reparador != null;
        public int Reposiciones { get; private set; }
        void BloquearAlReparador()
        {
            if (Reparador == null) return;
            if (Reparador.Brain != null && !Reparador.Brain.Quieto) { Reparador.Brain.CancelOrder(); Reparador.Brain.Quieto = true; quietado = Reparador; }
            if (Plano(Reparador.transform.position, anclaje).sqrMagnitude > 0.09f)
            {
                var ag = Reparador.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (ag != null && ag.enabled && ag.isOnNavMesh) ag.Warp(anclaje);
                Reparador.transform.position = anclaje;   // el agente solo planifica: moverlo a el no mueve al soldado
                Reposiciones++;
            }
        }

        void Pausar(string motivo)
        {
            if (!Pausada) Intervalos++;
            Pausada = true; MotivoDePausa = motivo;
            SegundosPausados += Time.deltaTime;
        }

        // El empuje entre companeros no la frena camino al tanque ni la corre mientras trabaja.
        Soldier sinEmpuje;
        void SepararHasta(float radio)
        {
            if (Reparador == null || Reparador.Brain == null) return;
            Reparador.Brain.TopeDeSeparacion = radio; sinEmpuje = Reparador;
        }

        void SoltarQuieto()
        {
            if (quietado != null && quietado.Brain != null) quietado.Brain.Quieto = false;
            quietado = null;
        }

        void SoltarReparador()
        {
            SoltarQuieto();
            trabajando = false; hayDestino = false; descartados.Clear();
            if (sinEmpuje != null && sinEmpuje.Brain != null) sinEmpuje.Brain.TopeDeSeparacion = float.MaxValue;
            sinEmpuje = null;
            if (Reparador != null) AccionesEnCurso.Terminar(Reparador);
        }

        // Para las pruebas: da la reparacion por terminada ya.
        public void CompletarYa()
        {
            if (Completa) return;
            Progreso01 = 1f;
            Terminar();
        }

        // Restauraciones de sesion: retoma el progreso donde estaba.
        public void FijarProgreso(float p)
        {
            if (Completa) return;
            Progreso01 = Mathf.Clamp01(p);
            if (Tanque != null) Tanque.PonerVida01(Mathf.Lerp(VidaInicial01, VidaFinal01, Progreso01));
        }

        void Terminar()
        {
            if (Completa) return;
            Completa = true;
            if (Tanque != null) Tanque.PonerVida01(VidaFinal01);
            SoltarReparador();
            AlCompletar?.Invoke();
        }
    }
}
